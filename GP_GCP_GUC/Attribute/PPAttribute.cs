using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 配方資訊</summary>
    public class PPAttribute : Attribute
    {
        public String CCode { get; set; }
        public String DefaultValue { get; set; }

        public String Max { get; set; }
        public String Min { get; set; }

        public String TickFrequency { get; set; }
        public PPAttribute(String cCode, String defaultValue)
        {
            CCode = cCode;
            DefaultValue = defaultValue;
            Max = String.Empty;
            Min = String.Empty;
            TickFrequency = "1";
        }
    }
}
