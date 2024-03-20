using MongodbConnect.DataClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> Alarm資料紀錄</summary>
    public class AlarmRecord : MongodbDataBaseClass, IFindFilterInterface
    {
        /// <summary> Alarm發生時間</summary>
        public DateTime AlarmTime { get; set; }

        /// <summary> Alarm Id</summary>
        public String Alid { get; set; }

        /// <summary> 警報</summary>
        public String Description { get; set; }

        /// <summary> 狀態Clear ,Set</summary>
        public Boolean Status { get; set; }

        /// <summary> 類型</summary>
        public String AlarmType { get; set; }

        /// <summary> 顯示狀態字串Clear ,Set </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonIgnore]
        public String StatusView
        {
            get
            {
                if (Status.Equals(true))
                    return "255";
                else
                {
                    return "0";
                }
            }
        }

        /// <summary> Alarm資料紀錄</summary>
        public AlarmRecord(String alid, Boolean status, string alarmType)
        {
            AlarmTime = DateTime.Now;
            Alid = alid;
            Status = status;
            AlarmType = alarmType;
        }
        public bool FindfilterSort<T>(T filter)
        {
            throw new NotImplementedException();
        }

        public object Sortby<T>(T filter)
        {
            return AlarmTime;
        }
    }
}
