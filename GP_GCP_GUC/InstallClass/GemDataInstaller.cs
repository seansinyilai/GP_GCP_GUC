using GP_SECS_GEM;
using MongoDB.Bson;
using MongoDB.Bson.Serialization;
using MongoDB.Driver;
using MongodbConnect;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace GP_GCP_GUC.InstallClass
{
    /// <summary> 匯入失敗時資料的狀態</summary>
    public enum GemImportFailure
    {
        /// <summary> 匯入檔有問題，資料庫沒有變更</summary>
        InvalidFile,
        /// <summary> 匯入失敗，資料庫沒有變更</summary>
        Unchanged,
        /// <summary> 匯入失敗，已從備份還原</summary>
        Restored,
        /// <summary> 無法確認資料庫的狀態</summary>
        Unknown,
        /// <summary> 資料庫已匯入，但 EqpInitData 的定義檔沒有全部更新</summary>
        Files
    }

    public class GemImportException : Exception
    {
        public GemImportFailure Failure { get; }
        public GemImportException(GemImportFailure failure, string message, Exception inner = null) : base(message, inner)
        {
            Failure = failure;
        }
    }

    /// <summary>
    /// 把 GCP.bson、GUCF.bson 匯入 GPSECS.MutiEqpBase，取代同名站別的資料，其他站別保留；缺少 Main 時補上空白的一站。
    /// 先寫入暫存集合並核對，備份原本的集合後，再以一次 rename 換上
    /// </summary>
    public static class GemDataInstaller
    {
        public const string Database = "GPSECS";
        public const string Collection = "MutiEqpBase";
        public const string BackupSuffix = "_backup";
        private const string StagingSuffix = "_import_";

        /// <summary> 匯入的站別，檔名與 StationNO 相同</summary>
        public static readonly string[] Stations = { "GCP", "GUCF" };

        /// <summary> 批號與板件的 SV 使用的站別，沒有時新增或移除批號會出錯。資料庫已有的不覆蓋</summary>
        private const string MainStation = "Main";

        /// <summary> 匯入來源固定為程式目錄的檔案；C:\ITRIinit 可能留有舊檔</summary>
        public static IEnumerable<string> SourceFiles => Stations.Select(SourceOf);
        private static string SourceOf(string station) => Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Document", station + ".bson");

        /// <summary> 匯入資料庫並更新 EqpInitData 的定義檔。失敗時丟出 <see cref="GemImportException"/></summary>
        public static void Install()
        {
            List<BsonDocument> incoming = SourceFiles.Select(o => ReadStation(o)).ToList();
            BsonDocument main = ReadStation(SourceOf(MainStation), false);
            try
            {
                MongoClientSettings settings = DBConnect.SetClientSettings().Clone();
                settings.ServerSelectionTimeout = settings.ConnectTimeout = settings.SocketTimeout = TimeSpan.FromSeconds(5);
                using (MongoClient client = new MongoClient(settings))
                    Overwrite(client.GetDatabase(Database), Collection, incoming, main);
            }
            catch (GemImportException) { throw; }
            catch (Exception e) { throw Unknown(e); }

            try
            {
                Log.Logger.Information($"已更新 EqpInitData 的定義檔：{ItriInitialization.InstallDefinitions()} 個");
            }
            catch (Exception e)
            {
                throw new GemImportException(GemImportFailure.Files, "Could not update the definition files in EqpInitData.", e);
            }
        }

        /// <summary> 讀取一個站別的匯入檔，並確認內容完整、站別與檔名相同</summary>
        /// <param name="complete"> 是否要求五組資料都存在。空白的 Main 只有部分</param>
        public static BsonDocument ReadStation(string path, bool complete = true)
        {
            try
            {
                BsonDocument document = BsonDocument.Parse(File.ReadAllText(path, new UTF8Encoding(true, true)));
                EqpBase eqp = BsonSerializer.Deserialize<EqpBase>(document);
                if (eqp.StationNO != Path.GetFileNameWithoutExtension(path))
                    throw new InvalidDataException($"StationNO is '{eqp.StationNO}'.");
                if (!complete)
                    return document;
                //EqpBase 會自行補上空集合，要看原始檔才知道是否缺少
                foreach (string name in new[] { nameof(eqp.EqpAlarmViewModel), nameof(eqp.EqpDVViewModel), nameof(eqp.EqpECViewModel), nameof(eqp.EqpEventViewModel), nameof(eqp.EqpSVViewModel) })
                {
                    if (!document[name]["DataCollection"].IsBsonArray)
                        throw new InvalidDataException($"{name} is incomplete.");
                }
                return document;
            }
            catch (Exception e)
            {
                throw new GemImportException(GemImportFailure.InvalidFile, $"Cannot import {path}. Database unchanged.", e);
            }
        }

        /// <param name="main"> 資料庫沒有這一站時才加入</param>
        /// <param name="rename"> 測試用，模擬換上時中斷</param>
        public static void Overwrite(IMongoDatabase db, string collection, IReadOnlyList<BsonDocument> incoming, BsonDocument main = null, Action<string, string, RenameCollectionOptions> rename = null)
        {
            List<BsonDocument> original;
            try { original = Read(db, collection); }
            catch (Exception e) { throw Unknown(e); }
            string staging = collection + StagingSuffix + Guid.NewGuid().ToString("N");
            bool cleanup = false;
            try
            {
                List<BsonDocument> target = Merge(original, incoming, main);
                if (Matches(target, original))//重複匯入相同內容時，保留真正的上一版備份
                    return;
                cleanup = true;
                if (original != null)
                    CopySchema(db, collection, staging);
                db.GetCollection<BsonDocument>(staging).InsertMany(target);
                if (!Matches(target, Read(db, staging)))
                    throw new InvalidDataException("Staged GEM documents differ from the import files.");
                if (original != null)
                    Backup(db, collection, staging + BackupSuffix, original);

                RenameCollectionOptions options = new RenameCollectionOptions { DropTarget = original != null };
                try
                {
                    if (rename == null)
                        db.RenameCollection(staging, collection, options);
                    else
                        rename(staging, collection, options);
                }
                catch (Exception e)
                {
                    CheckSwap(db, collection, target, original, e);
                }
                cleanup = false;
            }
            catch (GemImportException) { throw; }
            catch (Exception e)
            {
                throw new GemImportException(GemImportFailure.Unchanged, "GEM data import or verification failed. Original data kept.", e);
            }
            finally
            {
                if (cleanup)
                    TryDrop(db, staging);
            }
        }

        /// <summary> 匯入後的完整內容。舊版安裝檔每次都是新增，同一站可能有多份，這裡只留匯入的一份</summary>
        private static List<BsonDocument> Merge(List<BsonDocument> original, IReadOnlyList<BsonDocument> incoming, BsonDocument main)
        {
            List<BsonDocument> current = original ?? new List<BsonDocument>();
            HashSet<string> stations = new HashSet<string>(incoming.Select(StationOf));
            List<BsonDocument> result = current.Where(o => !stations.Contains(StationOf(o))).ToList();
            if (main != null && !result.Any(o => StationOf(o) == StationOf(main)))
                incoming = incoming.Append(main).ToList();
            foreach (BsonDocument document in incoming)
            {
                BsonDocument old = current.FirstOrDefault(o => StationOf(o) == StationOf(document));
                BsonDocument added = new BsonDocument("_id", old == null ? ObjectId.GenerateNewId() : old["_id"]);
                added.AddRange(document.Where(o => o.Name != "_id"));
                result.Add(added);
            }
            return result;
        }

        private static string StationOf(BsonDocument document)
        {
            return document.TryGetValue("StationNO", out BsonValue station) && station.IsString ? station.AsString : string.Empty;
        }

        /// <summary> 另做一份備份，核對後才取代上一份備份</summary>
        private static void Backup(IMongoDatabase db, string collection, string candidate, List<BsonDocument> original)
        {
            try
            {
                CopySchema(db, collection, candidate);
                db.GetCollection<BsonDocument>(collection).Aggregate().Out(candidate);
                if (!Matches(original, Read(db, candidate)) || !Matches(original, Read(db, collection)))
                    throw new InvalidDataException("GEM backup or current data differs from the original collection.");
                db.RenameCollection(candidate, collection + BackupSuffix, new RenameCollectionOptions { DropTarget = true });
            }
            catch
            {
                TryDrop(db, candidate);
                throw;
            }
        }

        private static void TryDrop(IMongoDatabase db, string collection)
        {
            try { db.DropCollection(collection); }
            catch (Exception e) { Log.Logger.Warning(e, $"無法移除暫存集合 {collection}"); }
        }

        /// <summary> 新集合沿用原集合的選項與索引，換上後才不會遺失</summary>
        private static void CopySchema(IMongoDatabase db, string source, string target)
        {
            BsonDocument metadata = db.ListCollections(new ListCollectionsOptions { Filter = new BsonDocument("name", source) }).Single();
            db.RunCommand<BsonDocument>(new BsonDocument("create", target).AddRange(metadata["options"].AsBsonDocument));
            BsonArray indexes = new BsonArray();
            foreach (BsonDocument index in db.GetCollection<BsonDocument>(source).Indexes.List().ToList().Where(o => o["name"] != "_id_"))
            {
                index.Remove("ns");
                indexes.Add(index);
            }
            if (indexes.Count > 0)
                db.RunCommand<BsonDocument>(new BsonDocument { { "createIndexes", target }, { "indexes", indexes } });
        }

        /// <summary> rename 回報失敗時，以實際內容判斷是否已換上。不重送，也不直接用備份蓋過可能已生效的資料</summary>
        private static void CheckSwap(IMongoDatabase db, string collection, List<BsonDocument> target, List<BsonDocument> original, Exception error)
        {
            try
            {
                List<BsonDocument> current = Read(db, collection);
                if (Matches(target, current))
                {
                    Log.Logger.Warning(error, "GEM 資料已換上，但沒有收到資料庫的回覆");
                    return;
                }
                if (Matches(original, current))
                    throw new GemImportException(GemImportFailure.Unchanged, "Replacing GEM data failed. Original data kept.", error);
                if (current == null && original != null && Matches(original, Read(db, collection + BackupSuffix)))
                {
                    db.RenameCollection(collection + BackupSuffix, collection);
                    if (Matches(original, Read(db, collection)))
                        throw new GemImportException(GemImportFailure.Restored, "Replacing GEM data failed. The backup was restored.", error);
                }
                throw Unknown(error);
            }
            catch (GemImportException) { throw; }
            catch (Exception e) { throw Unknown(new AggregateException(error, e)); }
        }

        private static GemImportException Unknown(Exception e)
        {
            return new GemImportException(GemImportFailure.Unknown, "Cannot verify the GEM data in MongoDB.", e);
        }

        private static bool Exists(IMongoDatabase db, string collection)
        {
            return db.ListCollectionNames(new ListCollectionNamesOptions { Filter = new BsonDocument("name", collection) }).Any();
        }

        /// <summary> 集合不存在時為 null</summary>
        private static List<BsonDocument> Read(IMongoDatabase db, string collection)
        {
            return Exists(db, collection) ? db.GetCollection<BsonDocument>(collection).Find(FilterDefinition<BsonDocument>.Empty).ToList() : null;
        }

        private static bool Matches(List<BsonDocument> expected, List<BsonDocument> actual)
        {
            if (expected == null || actual == null)
                return expected == actual;
            if (expected.Count != actual.Count)
                return false;
            Dictionary<BsonValue, BsonDocument> byId = actual.ToDictionary(o => o["_id"]);
            return expected.All(o => byId.TryGetValue(o["_id"], out BsonDocument found) && o.Equals(found));
        }
    }
}
