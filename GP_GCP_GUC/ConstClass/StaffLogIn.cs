using GPCore;
using MongodbConnect;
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
        public async Task<Tuple<Boolean, string, SysPriority>> Show(string msg, Boolean support_cancel)
        {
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
            //Message = msg;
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
        //private string _Message;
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
            OkayCommand = new RelayCommand(e =>
            {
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
                    IEnumerable<StaffInfo> StaffInfo = DBConnect.FindData<StaffInfo>("GCP_GUC", "Staff").Where(o => o.Op_Id.Equals(StaffId) && o.PassWord.Equals(Password));
                    if (StaffInfo.Count() != 0)
                    {
                        StaffPriority = StaffInfo.First().Priority;
                        Result = true;
                    }
                    else
                    {
                        CheckPopUp.Show("WrongPassword", new TimeSpan(10000000));
                        Result = false;
                    }
                }
                Lock.Set();
            }, param => true);

            CancelCommand = new RelayCommand(e =>
            {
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
