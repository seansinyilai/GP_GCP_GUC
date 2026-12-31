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
        public string CCode { get; set; }
        public string DefaultValue { get; set; }

        public string Max { get; set; }
        public string Min { get; set; }

        public string TickFrequency { get; set; }
        public PPAttribute(string cCode, string defaultValue)
        {
            CCode = cCode;
            DefaultValue = defaultValue;
            Max = string.Empty;
            Min = string.Empty;
            TickFrequency = "1";
        }
    }
}
