using GPCore;
using MongodbConnect.DataClass;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 人員基本資料</summary>
    public class StaffInfo : MongodbDataBaseClass, INotifyPropertyChanged
    {
        /// <summary> 人員Id </summary>
        private String _Op_Id;
        /// <summary> 人員權限 </summary>
        private SysPriority _Priority;
        /// <summary> 人員密碼 </summary>
        private String _PassWord;
        /// <summary> 人員Id </summary>
        public String Op_Id
        {
            get { return _Op_Id; }
            set
            {
                _Op_Id = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 人員權限 </summary>
        public SysPriority Priority
        {
            get { return _Priority; }
            set
            {
                _Priority = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 人員密碼 </summary>
        public String PassWord
        {
            get { return _PassWord; }
            set
            {
                _PassWord = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary> 新Staff</summary>
        public StaffInfo()
        {
            Op_Id = "---";
            PassWord = "1234";
            Priority = SysPriority.Passenger;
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
