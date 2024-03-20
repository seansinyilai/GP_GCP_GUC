using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 用作判別PLC類別的Attribute</summary>
    public class PLCTypeAttribute : Attribute
    {
        public PLCTypeEnum PLCType { get; set; }
    }
    /// <summary> PLCTypeEnum</summary>
    public enum PLCTypeEnum
    {
        GCPPLC = 1,
        GUCPLC = 2,
    }
}
