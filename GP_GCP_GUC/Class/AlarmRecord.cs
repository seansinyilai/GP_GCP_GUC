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
        public string Alid { get; set; }

        /// <summary> 警報</summary>
        public string Description { get; set; }

        /// <summary> 狀態Clear ,Set</summary>
        public bool Status { get; set; }

        /// <summary> 類型</summary>
        public string AlarmType { get; set; }

        /// <summary> 顯示狀態字串Clear ,Set </summary>
        [MongoDB.Bson.Serialization.Attributes.BsonIgnore]
        public string StatusView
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
        public AlarmRecord(string alid, bool status, string alarmType)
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
