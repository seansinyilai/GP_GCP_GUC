using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> GCFGUCJ暫存器狀況</summary>
    public enum GCPGUCProcessState
    {
        //Maintain = 0,
        //Idle = 1,
        //Warmup = 2,
        //Ready = 3,
        //Running = 4,
        //Error
        INIT = 1,
        IDLE = 2,
        READY = 3,
        EXECUTING = 4,
        FINISHED = 5,
        MAINTENANCE = 6,
        ERROR = 7,
    }
}
