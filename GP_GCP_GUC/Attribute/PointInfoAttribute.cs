using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 點的資訊</summary>
    public class PointInfoAttribute : Attribute
    {
        public Device Device { get; set; }
        public string Description { get; set; }
        public Operator Operator { get; set; }
        public string OperatorA { get; set; }
        public string OperatorB { get; set; }
        public string InOut { get; set; }

        public string LoggedActionPoint { get; set; }

        public PointInfoAttribute(Device device, string description)
        {
            Device = device;
            Description = description;
            InOut = string.Empty;
        }
    }
}
