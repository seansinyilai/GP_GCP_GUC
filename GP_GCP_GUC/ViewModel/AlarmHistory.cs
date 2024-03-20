using GPCore;
using MongodbConnect;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GP_GCP_GUC
{
    /// <summary> 警告歷史集合</summary>
    public class AlarmHistory : INotifyPropertyChanged
    {
        /// <summary> 每頁可顯示的最多筆數</summary>
        private const int PageRecordCount = 14;
        /// <summary> 查詢按鈕</summary>
        public ICommand ButtonAlarmSearch { get; set; }
        /// <summary> 上一頁</summary>
        public ICommand ButtonPreviousPage { get; set; }
        /// <summary> 下一頁</summary>
        public ICommand ButtonNextPage { get; set; }
        /// <summary> 上一筆</summary>
        public ICommand ButtonLast { get; set; }
        /// <summary> 下一筆</summary>
        public ICommand ButtonNext { get; set; }
        /// <summary> Default</summary>
        public ICommand ButtonDefault { get; set; }

        /// <summary> LayOut</summary>
        public ICommand ButtonLayOut { get; set; }
        /// <summary> 判斷是否正在查詢資料</summary>
        public Boolean _Standby;
        /// <summary> 判斷是否正在查詢資料</summary>
        public Boolean Standby
        {
            get
            {
                return _Standby;
            }
            set
            {
                _Standby = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 烤箱錯誤歷史資料集合</summary>
        private List<AlarmRecord> _AlarmRecordCollection;
        /// <summary> 烤箱錯誤歷史資料集合(特定資料)</summary>
        public List<AlarmRecord> AlarmRecordCollection => new List<AlarmRecord>(_AlarmRecordCollection.FindAll(o => true).OrderByDescending(o => o.Sortby(o.AlarmTime)));
        public List<AlarmRecord> AlarmRecordCollectionView => AlarmRecordCollection.GetRange(PageRecordCount * CurrentPage, GetRecordCount());


        /// <summary> 所有頁面</summary>
        private int TotalPage
        {
            get
            {
                return ((AlarmRecordCollection.Count() - 1) / PageRecordCount);
            }
        }

        /// <summary> 所有頁面(View用)</summary>
        public int TotalPageView
        {
            get
            {
                return TotalPage + 1;
            }
        }
        /// <summary> 目前所在頁面</summary>
        private int _CurrentPage;
        /// <summary> 目前所在頁面</summary>
        private int CurrentPage
        {
            get
            {
                return _CurrentPage;
            }
        }
        /// <summary> 目前所在頁面View用</summary>
        public int CurrentPageView
        {
            get
            {
                return _CurrentPage + 1;
            }
        }
        /// <summary> 目前所在頁面</summary>
        private void SetCurrentPage(int value)
        {
            _CurrentPage = value;
            NotifyPropertyChanged(nameof(AlarmRecordCollectionView));
            NotifyPropertyChanged(nameof(CurrentPageView));
            NotifyPropertyChanged(nameof(TotalPageView));//沒差吧多更新幾次而已
            CurrentRecordSite = 0;
        }
        /// <summary> 可以顯示筆數</summary>
        private int GetRecordCount()
        {
            if (AlarmRecordCollection.Count() < PageRecordCount * (CurrentPage + 1))
            {
                return AlarmRecordCollection.Count() - PageRecordCount * CurrentPage;
            }
            else
            {
                return PageRecordCount;
            }
        }
        /// <summary> 目前所在資料</summary>
        private int _CurrentRecordSite;

        /// <summary> 目前所在資料</summary>
        public int CurrentRecordSite
        {
            get
            {
                return _CurrentRecordSite;
            }
            set
            {
                _CurrentRecordSite = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 查詢開始日期</summary>
        private DateTime _StartDate;
        /// <summary> 查詢開始日期</summary>
        public DateTime StartDate
        {
            get { return _StartDate; }
            set
            {
                _StartDate = value;
                if (_EndDate < _StartDate)
                {
                    _EndDate = _StartDate;
                    NotifyPropertyChanged(nameof(EndDate));
                }
                //ReFresh();
            }
        }
        /// <summary> 查詢結束日期</summary>
        private DateTime _EndDate;
        /// <summary> 查詢結束日期</summary>
        public DateTime EndDate
        {
            get { return _EndDate; }
            set
            {
                _EndDate = value;
                if (_EndDate < _StartDate)
                {
                    _StartDate = _EndDate;
                    NotifyPropertyChanged(nameof(StartDate));
                }
                //ReFresh();
            }
        }

        /// <summary> Alid</summary>
        private String _Alid;
        /// <summary> Alid</summary>
        public String Alid
        {
            get
            {
                return _Alid;
            }
            set
            {
                _Alid = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 查詢委派語法</summary>
        Expression<Func<AlarmRecord, bool>> expr;

        public AlarmHistory()
        {
            Standby = true;
            StartDate = DateTime.Now.Date.AddDays(-6);
            EndDate = DateTime.Now.Date;
            _Alid = String.Empty;
            ReFresh();
            ButtonDefault = new RelayCommand(o => {
                StartDate = DateTime.Now.Date.AddDays(-6);
                EndDate = DateTime.Now.Date;
                Alid = String.Empty;
                NotifyPropertyChanged(nameof(StartDate));
                NotifyPropertyChanged(nameof(EndDate));
                NotifyPropertyChanged(nameof(Alid));
                ReFresh();
            }, parm => true);
            ButtonAlarmSearch = new RelayCommand(o =>
            {
                ReFresh();
            }, parm => true);
            ButtonPreviousPage = new RelayCommand(o =>
            {
                if (CurrentPage > 0)
                    SetCurrentPage(CurrentPage - 1);
            }, parm => true);
            ButtonLast = new RelayCommand(o =>
            {
                if (CurrentRecordSite > 0)
                    CurrentRecordSite--;
                else
                {
                    if (CurrentPage > 0)
                    {
                        SetCurrentPage(CurrentPage - 1);
                        CurrentRecordSite = GetRecordCount() - 1;
                    }
                }
            }, parm => true);
            ButtonNext = new RelayCommand(o =>
            {
                if (CurrentRecordSite < GetRecordCount() - 1)
                    CurrentRecordSite++;
                else
                {
                    if (AlarmRecordCollection.Count() > PageRecordCount * CurrentPage + GetRecordCount())
                    {
                        SetCurrentPage(CurrentPage + 1);
                    }
                }
            }, parm => true);
            ButtonNextPage = new RelayCommand(o =>
            {
                if (AlarmRecordCollection.Count() > PageRecordCount * CurrentPage + GetRecordCount())
                {
                    SetCurrentPage(CurrentPage + 1);
                }
            }, parm => true);
            ButtonLayOut = new RelayCommand(o =>
            {
                CSVLayOut();
            }, parm => true);
        }

        /// <summary> 重整資料</summary>
        public void ReFresh()
        {
            Standby = false;
            _AlarmRecordCollection = null;
            expr = n => n.AlarmTime >= StartDate.Date && n.AlarmTime < EndDate.Date.AddDays(1)
            && (n.Alid.Equals(Alid) || Alid == null || Alid.Equals(String.Empty) || Alid.Equals(""));
            //expr = n => true;
            Task.Factory.StartNew(() =>
            {
                try
                {
                    _AlarmRecordCollection = new List<AlarmRecord>(DBConnect.FindData("GCP_GUC", "AlarmRecord", expr));
                }
                catch (Exception ex)
                {
                    ex.ToString();
                }
                finally {
                    Standby = true;
                    SetCurrentPage(0);
                    CurrentRecordSite = 0;
                }
                
            });
        }
        /// <summary>
        /// 輸出csv
        /// </summary>
        public void CSVLayOut()
        {
            Standby = false;
            Task.Factory.StartNew(() =>
            {


                String FileName = "Alarm";
                if (FileName == "")
                    FileName = DateTime.Now.ToString("yyyyMMdd");
                String strFilePath = $@"D:\LayoutCSV"; //\{PLCType.ToString()}
                if (!Directory.Exists(strFilePath))
                {
                    Directory.CreateDirectory(strFilePath);
                }
                strFilePath = $@"D:\LayoutCSV\{FileName}.csv"; //\{PLCType.ToString()}
                if (File.Exists(strFilePath))
                {
                    //刪除檔案
                    File.Delete(strFilePath);
                }
                if (!File.Exists(strFilePath))
                {
                    using (StreamWriter sw = new StreamWriter(strFilePath))
                    {

                        sw.Write("ALID,");
                        sw.Write("Time,");
                        sw.Write("Status,");
                        sw.Write("Description");
                        sw.Flush();
                        sw.Close();
                    }
                }
                AlarmRecordCollection.ForEach(
       A =>
       {
           try
           {
               using (FileStream fs = new FileStream(strFilePath, FileMode.Append))
               {
                   using (StreamWriter sw = new StreamWriter(fs))
                   {

                       sw.Write(sw.NewLine);
                       sw.Write($"{A.Alid},");
                       sw.Write($"{A.AlarmTime},");
                       sw.Write($"{A.Status},");
                       //sw.Write($"{PLCDescripCollectionGUCJModle.GetPLCDescriptionDescCollection(Languages.EN)[A.Alid]}");
                       sw.Write($"{PLCDescripCollectionGCFModle.GetPLCDescriptionDescCollection(Languages.ZH_TW)[A.Alid]}");
                       sw.Flush();
                       sw.Close();
                   }
               }
           }
           catch (Exception ex)
           {
               Log.Error(ex, "AlarmHistory.CSVLayOut");
               //OutputMachineDataToCsv(PLCType, T, DateTime.Now.ToString("yyyyMMddHHmmssfff"));
           }
           finally
           {
               Standby = true;
           }
       });
            });
            string myPath = @"D:\LayoutCSV";
            System.Diagnostics.Process prc = new System.Diagnostics.Process();
            prc.StartInfo.FileName = myPath;
            prc.Start();
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
