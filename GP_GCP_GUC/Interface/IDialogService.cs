using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace GP_GCP_GUC
{
    /// <summary> 全版確認框框服務</summary>
    public interface IDialogService
    {
        Task<bool> Show(string msg, Boolean support_cancel);

        Task Show(string msg, TimeSpan delay);
    }
}
