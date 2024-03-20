using MongodbConnect;
using Serilog;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GP_GCP_GUC
{
    /// <summary>
    /// 紀錄資料靜態方法
    /// </summary>
    public static class DataRecords
    {
        /// <summary> Debug用紀錄器</summary>
        private static readonly ILogger I = new LoggerConfiguration().WriteTo.File("D:\\Trace.txt").CreateLogger();
        /// <summary> 電機資料輸出</summary>
        public static ILogger ServomechanismLog = new LoggerConfiguration().WriteTo.File($@"C:\GP\Servomechanism\ErrorLog.txt", rollingInterval: RollingInterval.Day, shared: true, encoding: System.Text.Encoding.UTF8).MinimumLevel.Debug().CreateLogger();
        /// <summary> Debug用計數器</summary>
        private static int count = 0;

        private static readonly TaskFactory TemperatureWriteTask = new TaskFactory(new GPCore.LimitedConcurrencyLevelTaskScheduler(1));
        private static readonly TaskFactory MachineWriteTask = new TaskFactory(new GPCore.LimitedConcurrencyLevelTaskScheduler(1));
        private static readonly TaskFactory AlarmWriteTask = new TaskFactory(new GPCore.LimitedConcurrencyLevelTaskScheduler(1));
        /// <summary> 記錄溫度資料</summary>
        public static TemperatureRecord RecordTemperature(PLCStationBase pLC)
        {

            FieldInfo fi = pLC.PLCStation.GetType().GetField(pLC.PLCStation.ToString());
            PLCTypeAttribute[] PLCTypeAttribute = (PLCTypeAttribute[])fi.GetCustomAttributes(typeof(PLCTypeAttribute), false);
            TemperatureRecord T = new TemperatureRecord(pLC.PLCStation)
            {
                TimeStamp = DateTime.Now
            };
            if (PLCTypeAttribute != null && PLCTypeAttribute.Length > 0)
            {
                // 儲存資料站別
                if (PLCTypeAttribute[0].PLCType == PLCTypeEnum.GCPPLC)
                {
                    if (pLC is GCPPLC Tmp)
                    {
                        Tmp.TempControllers.ForEach(
                            o =>
                            {
                                T.TemperatureList.Add(new TemperatureData() { Description = o.ControllerName, Data = o.TemperaturePVValue });
                            }
                            );
                    }
                    DBConnect.InsertData("GCP_GUC", "TemperatureRecord", T);
                    OutputTemperatureDataToCsv(pLC.PLCStation, T);
                }
                //if (PLCTypeAttribute[0].PLCType == PLCTypeEnum.GCFPLC)
                //{
                //    if (pLC is GCFPLC Tmp)
                //    {
                //        Tmp.GPPLCInfoList.Where(o => o.Description.StartsWith("TemperaturePV")).ToList().ForEach(s =>
                //        {
                //            T.TemperatureList.Add(new TemperatureData() { Description = s.Description, Data = s.DemoVal });
                //        });
                //    }

                //}

            }
            return T;
        }

        /// <summary> 紀錄機器讀值Function</summary>
        /// <param name="pLC"> PLC Base</param>
        /// <param name="CmpT"> 比較對象可能有變化但不紀錄(因為改用Timer)</param>
        public static MachineRecord MachineDataRecord(PLCStationBase pLC, MachineRecord CmpT)
        {
            FieldInfo fi = pLC.PLCStation.GetType().GetField(pLC.PLCStation.ToString());
            PLCTypeAttribute[] PLCTypeAttribute = (PLCTypeAttribute[])fi.GetCustomAttributes(typeof(PLCTypeAttribute), false);
            MachineRecord T = new MachineRecord(pLC.PLCStation)
            {
                TimeStamp = DateTime.Now
            };
            try
            {
                if (PLCTypeAttribute != null && PLCTypeAttribute.Length > 0)
                {
                    // 儲存資料站別
                    T.PLCStation = pLC.PLCStation;
                    pLC.GPPLCInfoList.Where(o => o.LoggedActionPoint != null && o.LoggedActionPoint.Equals("TRUE")).ToList().ForEach(s =>
                    {
                        T.MachineDataList.Add(new MachineData() { Description = s.Description, Data = s.DemoVal });
                    });
                }
                if (!T.Equals(CmpT))
                {
                    DBConnect.InsertData("GCP_GUC", "MachineRecord", T);
                    OutputMachineDataToCsv(pLC.PLCStation, T);
                }
            }
            catch (Exception ex)
            {
                Log.Logger.Error(ex, $@"MachineData LayOut");
            }
            return T;
        }
        /// <summary> 紀錄Alarm資料 </summary>
        /// <param name="Alid">Alarm ID</param>
        /// <param name="Status"> Alarm狀態</param>
        public static void AlarmRecord(String Alid, Boolean Status)
        {
            var T = new AlarmRecord(Alid, Status, String.Empty);
            DBConnect.InsertData("GCP_GUC", "AlarmRecord", T);
            if (int.TryParse(Alid.Substring(0, 1), out int Tmp))
                OutputAlarmDataToCsv(((PLCStation)(Tmp - 1)), T);
        }
        ///// <summary> 紀錄Alarm資料 </summary>
        ///// <param name="Alid">Alarm ID</param>
        ///// <param name="Status"> Alarm狀態</param>
        //public static void AlarmRecord_2(String Alid, Boolean Status, int machineStatus)
        //{
        //    var T = new AlarmRecord(Alid, Status, String.Empty, machineStatus);
        //    DBConnect.InsertData("GCP_GUC", "AlarmRecord", T);
        //    if (int.TryParse(Alid.Substring(0, 1), out int Tmp))
        //        OutputAlarmDataToCsv((PLCStation)(Tmp - 3), T);
        //}

        /// <summary> 儲存輸入資料 </summary>
        public static void OPInputDataRecord(PLCStation P, OPInputData OPInputData)
        {
            FieldInfo fi = P.GetType().GetField(P.ToString());
            PLCTypeAttribute[] PLCTypeAttribute = (PLCTypeAttribute[])fi.GetCustomAttributes(typeof(PLCTypeAttribute), false);
            //var T = new PanelInfo(pLC.PLCStation)
            //{
            //    TimeStamp = DateTime.Now
            //};
            //try
            //{
            //    if (PLCTypeAttribute != null && PLCTypeAttribute.Length > 0)
            //    {
            //        T.SetOilWeight(
            //            pLC.GCFPLCInfoList.Find(o => o.Description.Equals("EmptyPanelWeight")).DemoVal,
            //            pLC.GCFPLCInfoList.Find(o => o.Description.Equals("AfterCoaterWeight")).DemoVal,
            //            pLC.GCFPLCInfoList.Find(o => o.Description.Equals("OilWeight")).DemoVal
            //            );
            //    }

            //}
            //catch (Exception ex)
            //{
            //    Log.Logger.Error(ex, $@"PanelRecordData LayOut");
            //}
            DBConnect.InsertData("GCP_GUC", "OPInputData", OPInputData);
            OutputOPInputDataToCsv(PLCTypeAttribute[0].PLCType, OPInputData);

        }
        /// <summary> 儲存輸入資料 </summary>
        public static void ProductDataRecord(PLCStation P, Substrate productRecord)
        {
            //FieldInfo fi = P.GetType().GetField(P.ToString());
            //PLCTypeAttribute[] PLCTypeAttribute = (PLCTypeAttribute[])fi.GetCustomAttributes(typeof(PLCTypeAttribute), false);
            DBConnect.InsertData("GCP_GUC", "ProductData", productRecord);
            ProductDataToCsv(productRecord);

        }
        /// <summary> 輸出溫度資料至Csv </summary>
        public static void OutputTemperatureDataToCsv(PLCStation pLCStation, TemperatureRecord T, String FileName = "")
        {

            TemperatureWriteTask.StartNew(() =>
            {
                try
                {
                    if (FileName == "")
                        FileName = DateTime.Now.ToString("yyyyMMdd");
                    String strFilePath = $@"D:\Layout\TemperatureRecord\{pLCStation}";
                    if (!Directory.Exists(strFilePath))
                    {
                        Directory.CreateDirectory(strFilePath);
                    }
                    strFilePath = $@"D:\Layout\TemperatureRecord\{pLCStation}\{FileName}.csv";
                    if (!File.Exists(strFilePath))
                    {
                        using (StreamWriter sw = new StreamWriter(strFilePath))
                        {
                            sw.Write("TimeStamp");
                            T.TemperatureList.ForEach(o =>
                            {
                                sw.Write($",{o.Description}");
                            });
                            sw.Flush();
                            sw.Close();
                        }
                    }

                    using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
                    {

                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            sw.Write(sw.NewLine);
                            sw.Write($"{T.TimeStamp:yyyy/MM/dd HH:mm:ss}");
                            T.TemperatureList.ForEach(o =>
                            {
                                sw.Write($",{o.Data}");
                            });
                            sw.Flush();
                            sw.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "OutputTemperatureDataToCsv");
                    //OutputTemperatureDataToCsv(PLCType, T, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                }
            }
            );
        }

        /// <summary> 輸出機器資料至Csv </summary>
        public static void OutputMachineDataToCsv(PLCStation pLCStation, MachineRecord T, String FileName = "")
        {
            MachineWriteTask.StartNew(() =>
            {
                try
                {
                    if (FileName == "")
                        FileName = DateTime.Now.ToString("yyyyMMdd");
                    String strFilePath = $@"D:\Layout\MachineRecord\{pLCStation}";
                    if (!Directory.Exists(strFilePath))
                    {
                        Directory.CreateDirectory(strFilePath);
                    }
                    strFilePath = $@"D:\Layout\MachineRecord\{pLCStation}\{FileName}.csv";
                    if (!File.Exists(strFilePath))
                    {
                        using (StreamWriter sw = new StreamWriter(strFilePath))
                        {
                            sw.Write("TimeStamp");
                            T.MachineDataList.ForEach(o =>
                            {
                                sw.Write($",{o.Description}");
                            });
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    int t = count++;
                    I.Debug($"test{t}");
                    I.Warning($"test{t}");
                    using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            sw.Write(sw.NewLine);
                            sw.Write($"{T.TimeStamp:yyyy/MM/dd HH:mm:ss}");
                            T.MachineDataList.ForEach(o =>
                            {
                                sw.Write($",{o.Data}");
                            });
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    I.Warning($"test{t}");
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "OutputMachineDataToCsv");
                    //OutputMachineDataToCsv(PLCType, T, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                }

            });
        }
        /// <summary> 輸出Alarm資料至Csv </summary>
        public static void OutputAlarmDataToCsv(PLCStation pLCStation, AlarmRecord Alarm, String FileName = "")
        {
            AlarmWriteTask.StartNew(() =>
            {
                try
                {
                    if (FileName == "")
                        FileName = DateTime.Now.ToString("yyyyMMdd");
                    String strFilePath = $@"D:\Layout\Alarm\{pLCStation}";
                    if (!Directory.Exists(strFilePath))
                    {
                        Directory.CreateDirectory(strFilePath);
                    }
                    strFilePath = $@"D:\Layout\Alarm\{pLCStation}\{FileName}.csv";
                    if (!File.Exists(strFilePath))
                    {
                        using (StreamWriter sw = new StreamWriter(strFilePath))
                        {
                            sw.Write("TimeStamp");
                            sw.Write(",Alid");
                            sw.Write(",Status");
                            sw.Write(",Description");
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            sw.Write(sw.NewLine);
                            sw.Write($"{Alarm.AlarmTime:yyyy/MM/dd HH:mm:ss}");
                            sw.Write($",{Alarm.Alid}");
                            sw.Write($",{Alarm.StatusView}");
                            //var lan = Application.Current.FindResource("LanguagesControl") as LanguagesControl;
                            //sw.Write($",{lan.MonitorTextDictionaryWithLanguage[Alarm.Alid]}");
                            sw.Write($",{PLCDescripCollectionGCFModle.GetPLCDescriptionDesc(Alarm.Alid)}");
                            sw.Flush();
                            sw.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    //Log.Error(ex, "OutputAlarmDataToCsv");
                    //OutputAlarmDataToCsv(PLCType, Alarm, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                }
            }

                );
        }

        /// <summary>
        /// 輸出輸入資料
        /// </summary>
        /// <param name="PLCType"></param>
        /// <param name="OPInputData"></param>
        /// <param name="FileName"></param>
        public static void OutputOPInputDataToCsv(PLCTypeEnum PLCType, OPInputData OPInputData, String FileName = "")
        {
            AlarmWriteTask.StartNew(() =>
            {
                try
                {
                    if (FileName == "")
                        FileName = DateTime.Now.ToString("yyyyMMdd");
                    String strFilePath = $@"D:\Layout\OPInputData\{PLCType}";
                    if (!Directory.Exists(strFilePath))
                    {
                        Directory.CreateDirectory(strFilePath);
                    }
                    strFilePath = $@"D:\Layout\OPInputData\{PLCType}\{FileName}.csv";
                    if (!File.Exists(strFilePath))
                    {
                        using (StreamWriter sw = new StreamWriter(strFilePath))
                        {
                            sw.Write("InputTime");
                            sw.Write(",PartId");
                            sw.Write(",LotId");
                            //sw.Write(",Amount");
                            //sw.Write(",StartTime");
                            //sw.Write(",EndTime");
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            sw.Write(sw.NewLine);
                            sw.Write($"{OPInputData.InputTime:yyyy/MM/dd HH:mm:ss}");
                            sw.Write($",{OPInputData.PartId}");
                            sw.Write($",{OPInputData.LotId}");
                            //sw.Write($",{OPInputData.Amount}");
                            //sw.Write($",{OPInputData.StartTime.ToString("yyyy/MM/dd HH:mm:ss")}");
                            //sw.Write($",{OPInputData.EndTime.ToString("yyyy/MM/dd HH:mm:ss")}");
                            //var lan = Application.Current.FindResource("LanguagesControl") as LanguagesControl;
                            //sw.Write(lan.MonitorTextDictionaryWithLanguage[Alarm.Alid]);
                            sw.Flush();
                            sw.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "OutputPanelDataToCsv");
                    //OutputPanelDataToCsv(PLCType, panelInfo, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                }
            });
        }
        public static void ProductDataToCsv(/*PLCTypeEnum PLCType, */Substrate productRecord, String FileName = "")
        {
            AlarmWriteTask.StartNew(() =>
            {
                try
                {
                    if (FileName == "")
                        FileName = DateTime.Now.ToString("yyyyMMdd");
                    String strFilePath = $@"D:\Layout\ProductData";/*\{PLCType.ToString()}*/
                    if (!Directory.Exists(strFilePath))
                    {
                        Directory.CreateDirectory(strFilePath);
                    }
                    strFilePath = $@"D:\Layout\ProductData\{FileName}.csv";/*\{ PLCType.ToString()}*/
                    if (!File.Exists(strFilePath))
                    {
                        using (StreamWriter sw = new StreamWriter(strFilePath))
                        {
                            sw.Write("PartId");
                            sw.Write(",LotId");
                            sw.Write(",SubstrateId");
                            sw.Write(",StartTime");
                            sw.Write(",EndTime");
                            sw.Flush();
                            sw.Close();
                        }
                    }
                    using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
                    {
                        using (StreamWriter sw = new StreamWriter(fs))
                        {
                            sw.Write(sw.NewLine);
                            sw.Write($"{productRecord.PartId}");
                            sw.Write($",{productRecord.LotId}");
                            sw.Write($",{productRecord.Barcode}");
                            sw.Write($",{productRecord.TimeSpan:yyyy/MM/dd HH:mm:ss}");
                            sw.Write($",{productRecord.EndTimeSpan:yyyy/MM/dd HH:mm:ss}");
                            //var lan = Application.Current.FindResource("LanguagesControl") as LanguagesControl;
                            //sw.Write(lan.MonitorTextDictionaryWithLanguage[Alarm.Alid]);
                            sw.Flush();
                            sw.Close();
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error(ex, "OutputPanelDataToCsv");
                    //OutputPanelDataToCsv(PLCType, panelInfo, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
                }
            });
        }
        ///// <summary> 輸出溫度資料至Excel </summary>
        //public static void OutputExcell(PLCTypeEnum PLCType, TemperatureRecord T)
        //{
        //    //await Task.Factory.StartNew(() =>
        //    //{
        //    String strFilePath = @"C:\LayoutExcel\TemperatureData\" + DateTime.Now.ToString("ddMMyyyy") + @".xlsx";
        //    //檔案已存在 
        //    try
        //    {
        //        if (!File.Exists(strFilePath))
        //        {
        //            //刪除檔案
        //            //File.Delete(strFilePath);
        //            using (FileStream fs = new FileStream(strFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
        //            {
        //                ExcelPackage ep = new ExcelPackage(fs);
        //                //加入一個Sheet
        //                ExcelWorksheet Sheet1 = ep.Workbook.Worksheets.Add(PLCType.ToString());
        //                //取得剛剛加入的Sheet(實體Sheet就叫MySheet)
        //                Sheet1 = ep.Workbook.Worksheets[PLCType.ToString()];//取得Sheet1 
        //                Sheet1.Cells[1, 1].Value = "TimeStamp";//加入標頭
        //                Sheet1.Cells[1, 2].Value = "TemperaturePV1";//同上
        //                Sheet1.Cells[1, 3].Value = "TemperaturePV2";//同上
        //                Sheet1.Cells[1, 4].Value = "TemperaturePV3";//同上
        //                Sheet1.Cells[1, 5].Value = "TemperaturePV4";//同上
        //                Sheet1.Cells[1, 6].Value = "TemperaturePV5";//同上
        //                Sheet1.Cells[1, 7].Value = "TemperaturePV6";//同上
        //                //把剛剛的Excel物件真實存進檔案裡
        //                ep.Save();
        //            }
        //        }
        //    }
        //    catch (Exception)
        //    {
        //        strFilePath = @"C:\LayoutExcel\TemperatureData\" + DateTime.Now.ToString("ddMMyyyyhhmmssfff") + @".xlsx";
        //    }
        //    try
        //    {
        //        //using (FileStream fs = new FileStream(strFilePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite))
        //        //{
        //        FileInfo info = new FileInfo(strFilePath);
        //        using (ExcelPackage ep = new ExcelPackage(info))
        //        {
        //            //加入一個Sheet
        //            //ep.Load(fs);
        //            ExcelWorksheet Sheet1 = ep.Workbook.Worksheets[PLCType.ToString()];//取得Sheet1
        //            if (Sheet1 == null)
        //            {
        //                //加入一個Sheet
        //                ep.Workbook.Worksheets.Add(PLCType.ToString());
        //                //取得剛剛加入的Sheet(實體Sheet就叫MySheet)
        //                Sheet1 = ep.Workbook.Worksheets[PLCType.ToString()];//取得Sheet1 
        //                Sheet1.Cells[1, 1].Value = "TimeStamp";//加入標頭
        //                Sheet1.Cells[1, 2].Value = "TemperaturePV1";//同上
        //                Sheet1.Cells[1, 3].Value = "TemperaturePV2";//同上
        //                Sheet1.Cells[1, 4].Value = "TemperaturePV3";//同上
        //                Sheet1.Cells[1, 5].Value = "TemperaturePV4";//同上
        //                Sheet1.Cells[1, 6].Value = "TemperaturePV5";//同上
        //                Sheet1.Cells[1, 7].Value = "TemperaturePV6";//同上

        //            }
        //            int i = Sheet1.Dimension.End.Row;//結束列編號，從1算起,若空Cell會回傳NULL 馬的
        //                                             //if (PLCType == PLCTypeEnum.CoaterThird)
        //                                             //{

        //            Sheet1.Cells[i + 1, 1].Value = T.TimeStamp;
        //            int j = 2;
        //            T.TemperatureList.ForEach(o =>
        //           {
        //               Sheet1.Cells[i + 1, j++].Value = o.Data;
        //           });


        //            //}
        //            //把剛剛的Excel物件真實存進檔案裡
        //            ep.Save();
        //        }
        //        //}
        //    }
        //    catch (Exception ex)
        //    {
        //        ErrorRecoder.RecordError(ex);

        //    }
        //}
    }
}
