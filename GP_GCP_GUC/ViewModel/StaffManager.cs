using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GP_GCP_GUC
{
    /// <summary> 人員管理</summary>
    public class StaffManager : DataManager<StaffInfo>
    {

        /// <summary> 全版彈跳視窗繫結</summary>
        public IDialogService CheckPopUp
        {
            get;
        }
        /// <summary> 人員管理</summary>
        public StaffManager() : base("GCP_GUC", "Staff")
        {
            //建立提示共用物件
            CheckPopUp = Application.Current.FindResource("CheckPopUp") as CheckPopUp;
        }
        /// <summary> 判斷是否儲存或是其他動作</summary>
        public override Boolean BeforeSaveData()
        {
            if ((base.DataCollection.GroupBy(o => o.Op_Id).Count() != base.DataCollection.Count()))
            {
                CheckPopUp.Show("StaffCountError", new TimeSpan(10000000));
                return false;
            }
            return true;
        }

        /// <summary> 複寫存檔事件 </summary>
        public override void AfterSaveData(Boolean Result)
        {
            if (Result.Equals(true))
            {
                CheckPopUp.Show("Save OK", new TimeSpan(10000000));

            }
            else
            {
                CheckPopUp.Show("Save Fail", new TimeSpan(10000000));
            }
        }

    }
}
