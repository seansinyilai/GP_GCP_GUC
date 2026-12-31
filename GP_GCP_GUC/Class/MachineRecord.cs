using MongodbConnect.DataClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> Machine Record</summary>
    public class MachineRecord : MongodbDataBaseClass
    {
        /// <summary> 紀錄站別 </summary>
        public PLCStation PLCStation { get; set; }

        /// <summary> 紀錄時間 </summary>
        public DateTime TimeStamp { get; set; }

        /// <summary> 記錄機器讀值 </summary>
        public List<MachineData> MachineDataList { get; set; }

        /// <summary> 初始化紀錄資料</summary>
        public MachineRecord(PLCStation P)
        {
            PLCStation = P;
            MachineDataList = new List<MachineData>();
        }
    }
    /// <summary> 機器資料</summary>
    public class MachineData
    {
        /// <summary> 紀錄值</summary>
        public string Data { get; set; }
        /// <summary> 描述</summary>
        public string Description { get; set; }

        public MachineData()
        {
            Description = string.Empty;
            Data = string.Empty;
        }
    }
}
