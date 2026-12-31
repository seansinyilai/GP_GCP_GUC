using MongodbConnect.DataClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 溫度資料紀錄</summary>
    public class TemperatureRecord : MongodbDataBaseClass
    {
        /// <summary> 紀錄站別 </summary>
        public PLCStation PLCStation { get; set; }

        /// <summary> 紀錄時間 </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary> 記錄溫度 </summary>
        public List<TemperatureData> TemperatureList { get; set; }

        /// <summary> 初始化紀錄資料</summary>
        public TemperatureRecord(PLCStation P)
        {
            PLCStation = P;
            TemperatureList = new List<TemperatureData>();
        }
    }
    /// <summary> 溫度資料</summary>
    public class TemperatureData
    {
        /// <summary> 溫度值</summary>
        public string Data { get; set; }
        /// <summary> 描述</summary>
        public string Description { get; set; }

        public TemperatureData()
        {
        }
    }
}
