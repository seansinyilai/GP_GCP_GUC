using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 條列現有UV燈 </summary>
    public enum UVControllers
    {
        UVController1 = 1,
        UVController2 = 2,
        UVController3 = 3,
        UVController4 = 4,
        //UVController5 = 5,
        //UVController6 = 6,
    }
    /// <summary> 溫控器有的SV與PV</summary>
    public enum UVControllerStatusValue
    {
        PowerOn = 0,
        UVPower = 1,
    }
}
