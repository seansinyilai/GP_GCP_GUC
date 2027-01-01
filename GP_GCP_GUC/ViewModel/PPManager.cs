using GPCore.ClassObjectCopy;
using GPCore.ProcessProgram;
using Serilog;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GP_GCP_GUC
{
    public class PPManager : GPPPManager<ProcessProgram>
    {
        /// <summary> 配方內容已存檔或刪除（配方名稱）。每個畫面各有自己的 PPManager，所以是靜態事件</summary>
        public static event Action<string> RecipeModified;
        /// <summary> 將PP內容寫入PLC</summary>
        public Action<ProcessProgram> PPWritePLC;
        /// <summary> 全版彈跳視窗繫結</summary>
        public CheckPopUp CheckPopUp
        {
            get;
        }
        /// <summary> 管理P.P.的工具</summary>
        public PPManager() : base("GCP_GUC", "ProcessProgram")
        {
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
        }
        /// <summary> 判斷是否儲存或是其他動作</summary>
        public override bool BeforeSaveData()
        {
            if ((base.DataCollection.GroupBy(o => o.ProcessProgramName).Count() != base.DataCollection.Count()))
            {
                CheckPopUp.Show("Recipe Name Error", TimeSpan.FromSeconds(3));
                return false;
            }
            if (base.DataCollection.Where(o => o.ProcessProgramName.Length > 20).Count() > 0)
            {
                //CheckPopUp.Show("Recipe Name Error. Length should be <= 20", TimeSpan.FromSeconds(3));
                //return false;
            }
            //刪除時不檢查內容，舊格式的配方才能刪除
            if (!DataCollection[SelectIndex].ProcessProgramState.Equals(ProcessProgramState.Delting) && !DataCollection[SelectIndex].ProcessProgram.CheckRecipeComplete())
            {
                CheckPopUp.Show("Recipe Data CC Amount Error", TimeSpan.FromSeconds(3));
                return false;
            }
            var reg1 = new System.Text.RegularExpressions.Regex(@"^[A-Za-z0-9_]+$");
            if (!reg1.IsMatch(DataCollection[SelectIndex].ProcessProgramName))
            {
                CheckPopUp.Show("Recipe Name Error", TimeSpan.FromSeconds(3));
                return false;
            }
            return true;
        }
        /// <summary>
        /// 複寫存檔後動作
        /// </summary>
        /// <param name="Result"></param>
        public override void AfterSaveData(bool Result)
        {
            try
            {
                if (Result.Equals(true))
                {
                    //string Tmp = $"C:\\GP\\PP\\{DateTime.Now.ToString("yyyymmddHHmmssfff")}";
                    //Directory.Move("C:\\ITRIinit\\ProcessJob", Tmp);
                    //Directory.CreateDirectory("C:\\ITRIinit\\ProcessJob");
                    //DataCollection.ToList().ForEach(o =>
                    //{
                    //    o.ProcessProgram.LayOutPP($"C:\\ITRIinit\\ProcessJob\\{o.ProcessProgramName}.pjb"); ;
                    //}
                    //    );
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "PPManager AfterSaveData");
            }
        }
        /// <summary>
        /// 複寫PP
        /// </summary>
        /// <param name="PP"></param>
        public override void PPChange(PPBase<ProcessProgram> PP, SecsState PPState)
        {
            RecipeModified?.Invoke(PP.ProcessProgramName);
            //套件上報時會讀取配方檔的參數，所以刪除要在移走檔案前上報，新增與修改要在寫入檔案後上報
            if (PPState == SecsState.Delting)
                ReportPPState(PP.ProcessProgramName, PPState);
            try
            {
                Directory.Move($"C:\\ITRIinit\\ProcessJob\\{PP.ProcessProgramName}.pjb", BackupPath(PP.ProcessProgramName));
            }
            catch (Exception ex)
            {
                Log.Logger.Warning(ex, "PPManager.PPChange");
            }
            if (PPState != SecsState.Delting)
            {
                PP.ProcessProgram.LayOutPP($"C:\\ITRIinit\\ProcessJob\\{PP.ProcessProgramName}.pjb");
                if (PPState == SecsState.Changed)
                    KccHost.Current?.RecipeChanged(PP.ProcessProgramName);
                else
                    ReportPPState(PP.ProcessProgramName, PPState);
            }
        }
        /// <summary> 上報配方新增或刪除（套件轉成 KCC 事件）</summary>
        private static void ReportPPState(string name, SecsState state)
        {
            GP_SECS_GEM.SECSTool.GEM?.AxQGWrapper.UpdateSV(9, name);
            GP_SECS_GEM.SECSTool.GEM?.AxQGWrapper.UpdateSV(10, state);
            GP_SECS_GEM.SECSTool.GEM?.AxQGWrapper.EventReportSend(3);
        }
        /// <summary>
        /// 插入被新增的PP
        /// </summary>
        /// <param name="P"></param>
        public bool InsertData(PPBase<ProcessProgram> P)
        {
            var current = DataCollection.FirstOrDefault(o => o.ProcessProgramName.Equals(P.ProcessProgramName));
            bool editing = current != null && (current.ProcessProgramState.Equals(ProcessProgramState.Editing) || current.ProcessProgramState.Equals(ProcessProgramState.New));
            if (editing || !P.ProcessProgram.CheckRecipeComplete())
            {
                RestoreFile(P.ProcessProgramName, current);
                return false;
            }
            try
            {
                //套件通知時已用新內容覆寫配方檔，所以由程式內的內容備份舊版
                current?.ProcessProgram.LayOutPP(BackupPath(P.ProcessProgramName));
                P.ProcessProgram.LayOutPP($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb");
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, "PPManager.InsertData");
                RestoreFile(P.ProcessProgramName, current);
                return false;
            }
            if (current != null)
            {
                current.ProcessProgram = P.ProcessProgram.Copy();
            }
            else
            {
                P.ProcessProgramState = ProcessProgramState.Query;
                //配方頁綁定這個清單，只能在畫面執行緒加入
                var dispatcher = Application.Current?.Dispatcher;
                if (dispatcher == null)
                    AddData(P);
                else
                    dispatcher.Invoke(() => AddData(P));
            }
            SaveData();
            RecipeModified?.Invoke(P.ProcessProgramName);
            NotifyPropertyChanged(nameof(DataCollection));
            return true;
        }
        /// <summary> 不接受 Host 的配方時，把套件已覆寫的配方檔還原，否則檔案會與程式、資料庫的內容不同</summary>
        private void RestoreFile(string name, PPBase<ProcessProgram> current)
        {
            try
            {
                string file = $"C:\\ITRIinit\\ProcessJob\\{name}.pjb";
                if (current == null || current.ProcessProgramState.Equals(ProcessProgramState.New))//沒有存過的配方
                    Directory.Move(file, BackupPath(name));
                else if (current.ProcessProgramState.Equals(ProcessProgramState.Editing))//程式內是還沒存檔的草稿
                    SavedRecipe(name)?.LayOutPP(file);
                else
                    current.ProcessProgram.LayOutPP(file);
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, $"配方檔 {name} 還原失敗");
            }
        }
        /// <summary> 資料庫中的配方內容</summary>
        private static ProcessProgram SavedRecipe(string name)
        {
            return new PPManager().DataCollection.FirstOrDefault(o => o.ProcessProgramName.Equals(name))?.ProcessProgram;
        }
        /// <summary> 配方備份的檔名，資料夾不存在時建立</summary>
        private static string BackupPath(string name)
        {
            Directory.CreateDirectory("C:\\GP\\PP");
            return $"C:\\GP\\PP\\{name}{DateTime.Now:yyyyMMddHHmmssfff}.pjb";
        }
        /// <summary> 刪除該PP名稱(僅適用於傳遞S7F19) </summary>
        /// <param name="P"></param>
        public void DeletePP(string PPName)
        {

            try
            {
                //PPBase<ProcessProgram> P = MongodbConnect.DBConnect.FindDataOne<PPBase<ProcessProgram>>(_DataBase, _Collection, o => o.ProcessProgramName.Equals(PPName));
                PPBase<ProcessProgram> P = DataCollection.Where(o => o.ProcessProgramName.Equals(PPName)).First();
                P.ProcessProgramState = ProcessProgramState.Delting;
                //DelDataCollection.Add(P);
                SaveData();
                RecipeModified?.Invoke(PPName);

                Directory.Move($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb", BackupPath(P.ProcessProgramName));

            }
            catch (Exception)
            {

            }
            InitialData();
            NotifyPropertyChanged(nameof(DataCollection));
        }
        /// <summary> 結束查詢後</summary>
        protected override void AfterQreryData()
        {
            var Tmp = new ObservableCollection<ProcessProgram>();
            List<ProcessProgramItem> ProcessProgramItems = new List<ProcessProgramItem>();
            DataCollection.ToList().ForEach(
                o =>
                {
                    o.ProcessProgram.IniNewProcessIFNotHave();
                    o.ProcessProgram.IniProcessProgramItemsMinMaxValue();
                    o.ProcessProgram.InitialAction();
                }
                );
            NotifyPropertyChanged(nameof(DataCollection));
        }

    }
}
