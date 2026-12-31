using GPCore;
using MongodbConnect;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace GP_GCP_GUC
{
    /// <summary> 登入事件</summary>
    public class StaffLogIn : INotifyPropertyChanged
    {
        /// <summary> 顯示登入視窗並等待操作，回傳是否成功、工號與權限</summary>
        /// <param name="msg">標題，LanguagesControl 的文字名稱；空白時為一般登入標題</param>
        public async Task<Tuple<Boolean, string, SysPriority>> Show(string msg, Boolean support_cancel)
        {
            //清除上一次殘留的訊號與結果，否則可能沒有輸入就直接結束等待
            Lock.Reset();
            Result = false;
            Password = string.Empty;
            StaffPriority = SysPriority.Passenger;
            if (support_cancel == false)
            {
                SupportCancel = Visibility.Hidden;
            }
            else
            {
                SupportCancel = Visibility.Visible;
            }
            Message = msg;
            IsShown = Visibility.Visible;

            await Task.Factory.StartNew(() =>
            {
                Lock.WaitOne();
            }, TaskCreationOptions.LongRunning);

            IsShown = Visibility.Collapsed;

            return new Tuple<Boolean, string, SysPriority>(Result, StaffId, StaffPriority);
        }

        private readonly AutoResetEvent Lock;
        private Visibility _IsShown = Visibility.Collapsed;
        private string _Message = string.Empty;
        /// <summary> 正在比對帳號密碼</summary>
        private bool Verifying;
        /// <summary> 登入人員</summary>
        private string _StaffId;
        /// <summary> 登入權限</summary>
        private SysPriority _StaffPriority;
        /// <summary> 登入密碼</summary>
        private string _Password;
        private bool _Result;
        private Visibility _SupportCancel;
        public RelayCommand OkayCommand { get; }
        public RelayCommand CancelCommand { get; }
        //public RelayCommand NumberButtonCommand { get; }
        /// <summary> 全版彈跳視窗繫結</summary>
        public IDialogService CheckPopUp
        {
            get;
        }
        public bool Result
        {
            get => _Result;
            set
            {
                _Result = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 標題的文字名稱，空白時為一般登入標題</summary>
        public string Message
        {
            get => _Message;
            private set
            {
                _Message = value;
                NotifyPropertyChanged();
            }
        }

        /// <summary> 登入人員</summary>
        public string StaffId
        {
            get => _StaffId;
            set
            {
                _StaffId = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 登入權限</summary>
        public SysPriority StaffPriority
        {
            get => _StaffPriority;
            set
            {
                _StaffPriority = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 登入密碼</summary>
        public string Password
        {
            get => _Password;
            set
            {
                _Password = value;
                NotifyPropertyChanged();
            }
        }
        public Visibility IsShown
        {
            get => _IsShown;
            set
            {
                _IsShown = value;
                NotifyPropertyChanged();
            }
        }

        public Visibility SupportCancel
        {
            get => _SupportCancel;
            set
            {
                _SupportCancel = value;
                NotifyPropertyChanged();
            }
        }

        public StaffLogIn()
        {
            Lock = new AutoResetEvent(false);
            //建立提示共用物件
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
            StaffId = string.Empty;
            Password = string.Empty;
            OkayCommand = new RelayCommand(async e =>
            {
                if (Verifying)
                    return;
                PasswordBox passwordBox = e as PasswordBox;
                Password = passwordBox.Password;
                passwordBox.Password = null;
                if (Password.Equals("23555277"))
                {
                    StaffPriority = SysPriority.Administrator;
                    StaffId = "Administrator";
                    Result = true;
                }
                else
                {
                    string id = StaffId;
                    string password = Password;
                    string error = "WrongPassword";
                    StaffInfo staff = null;
                    Verifying = true;
                    try
                    {
                        //資料庫沒有回應時要等很久，不可佔住畫面
                        staff = await Task.Run(() => DBConnect.FindData<StaffInfo>("GCP_GUC", "Staff").FirstOrDefault(o => o.Op_Id == id && o.PassWord == password));
                    }
                    catch (Exception ex)
                    {
                        Log.Logger.Error(ex, "登入時無法讀取人員資料庫");
                        error = "Staff Database Error";
                    }
                    finally
                    {
                        Verifying = false;
                    }
                    if (staff != null)
                    {
                        StaffPriority = staff.Priority;
                        Result = true;
                    }
                    else
                    {
                        _ = CheckPopUp.Show(error, new TimeSpan(10000000));
                        Result = false;
                    }
                }
                Lock.Set();
            }, param => true);

            CancelCommand = new RelayCommand(e =>
            {
                if (Verifying)
                    return;
                Result = false;
                Lock.Set();
            }, param => true);

            //NumberButtonCommand = new RelayCommand(e =>
            //{
            //    Result = false;
            //    Lock.Set();
            //}, param => true);
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
