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
            if (!DataCollection[SelectIndex].ProcessProgram.CheckRecipeCCAmount(12))
            {
                //CheckPopUp.Show("Recipe Data CC Amount Error", TimeSpan.FromSeconds(3));
                //return false;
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
                    //String Tmp = $"C:\\GP\\PP\\{DateTime.Now.ToString("yyyymmddHHmmssfff")}";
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
            //套件上報時會讀取配方檔的參數，所以刪除要在移走檔案前上報，新增與修改要在寫入檔案後上報
            if (PPState == SecsState.Delting)
                ReportPPState(PP.ProcessProgramName, PPState);
            try
            {
                String Tmp2 = $"C:\\GP\\PP\\{PP.ProcessProgramName}{DateTime.Now:yyyyMMddHHmmssfff}.pjb";
                Directory.Move($"C:\\ITRIinit\\ProcessJob\\{PP.ProcessProgramName}.pjb", Tmp2);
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
            //DeletePP(P.ProcessProgramName);
            var Tmp = DataCollection.Where(o => o.ProcessProgramName.Equals(P.ProcessProgramName));
            bool result = true;
            if (!P.ProcessProgram.CheckRecipeCCAmount(12))
            {
                result = false;
                if (Tmp.Count().Equals(0))
                {
                    String Tmp2 = $"C:\\GP\\PP\\{P.ProcessProgramName}{DateTime.Now:yyyyMMddHHmmssfff}.pjb";
                    Directory.Move($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb", Tmp2);
                }
            }
            else
            {
                if (Tmp.Count() > 0)
                {
                    try
                    {
                        String Tmp2 = $"C:\\GP\\PP\\{P.ProcessProgramName}{DateTime.Now:yyyyMMddHHmmssfff}.pjb";
                        Directory.Move($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb", Tmp2);
                        if (Tmp.First().ProcessProgramState.Equals(ProcessProgramState.Editing) || Tmp.First().ProcessProgramState.Equals(ProcessProgramState.New))
                        {
                            result = false;
                        }
                        else
                        {
                            Tmp.First().ProcessProgram = P.ProcessProgram.Copy();
                        }
                    }
                    catch (Exception ex)
                    {
                        Log.Logger.Warning(ex, "PPManager.InsertData");
                    }

                }
                else
                {
                    AddData(P);
                    P.ProcessProgramState = ProcessProgramState.Query;
                }
                P.ProcessProgram.LayOutPP($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb");
                if (result.Equals(true))
                {
                    SaveData();
                    NotifyPropertyChanged(nameof(DataCollection));
                }
            }
            return result;
        }
        /// <summary> 刪除該PP名稱(僅適用於傳遞S7F19) </summary>
        /// <param name="P"></param>
        public void DeletePP(String PPName)
        {

            try
            {
                //PPBase<ProcessProgram> P = MongodbConnect.DBConnect.FindDataOne<PPBase<ProcessProgram>>(_DataBase, _Collection, o => o.ProcessProgramName.Equals(PPName));
                PPBase<ProcessProgram> P = DataCollection.Where(o => o.ProcessProgramName.Equals(PPName)).First();
                P.ProcessProgramState = ProcessProgramState.Delting;
                //DelDataCollection.Add(P);
                SaveData();

                String Tmp = $"C:\\GP\\PP\\{P.ProcessProgramName}{DateTime.Now.ToString("yyyymmddHHmmssfff")}";
                Directory.Move($"C:\\ITRIinit\\ProcessJob\\{P.ProcessProgramName}.pjb", Tmp);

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
