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
        public String Description { get; set; }
        public Operator Operator { get; set; }
        public String OperatorA { get; set; }
        public String OperatorB { get; set; }
        public String InOut { get; set; }

        public String LoggedActionPoint { get; set; }

        public PointInfoAttribute(Device device, String description)
        {
            Device = device;
            Description = description;
            InOut = string.Empty;
        }
    }
}
