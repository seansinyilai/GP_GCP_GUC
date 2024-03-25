using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 查詢資料Filter</summary>
    public interface IFindFilterInterface
    {
        /// <summary> 查詢資料Filter</summary>
        bool FindfilterSort<T>(T filter);
        /// <summary> 查詢資料Sort</summary>
        object Sortby<T>(T filter);
    }
}
