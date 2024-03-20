using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> PLC站別資訊</summary>
    public enum PLCStation
    {
        [Description("GUCStaion")]
        [PLCType(PLCType = PLCTypeEnum.GUCPLC)]
        GUCF = 1,
        [Description("GCPStaion")]
        [PLCType(PLCType = PLCTypeEnum.GCPPLC)]
        GCP = 2,
        //[Description("GUCStaion")]
        //[PLCType(PLCType = PLCTypeEnum.GUCPLC)]
        //GUCR = 3,
    }
}
