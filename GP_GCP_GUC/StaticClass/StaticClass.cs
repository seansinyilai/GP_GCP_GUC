using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary> 烤箱裝置描述</summary>
    public static class OvenDeviceDictionary
    {
        /// <summary> 烤箱裝置描述</summary>
        public static readonly Dictionary<string, string> DeviceDictionary = new Dictionary<string, string>{
            #region "畫面描述代碼設定區段"      
            //溫度設定 SV 是 PLC 目前採用的值（唯讀），寫入用另一組位址，見 RecipePoint
            { $"{TempControllers.TempController1}_{TempControllerStatusValue.SV}", "D9150" },
            { $"{TempControllers.TempController1}_{TempControllerStatusValue.PV}", "D9200" },
            { $"{TempControllers.TempController2}_{TempControllerStatusValue.SV}", "D9151" },
            { $"{TempControllers.TempController2}_{TempControllerStatusValue.PV}", "D9201" },
            { $"{TempControllers.TempController3}_{TempControllerStatusValue.SV}", "D9152" },
            { $"{TempControllers.TempController3}_{TempControllerStatusValue.PV}", "D9202" },
            { $"{TempControllers.TempController4}_{TempControllerStatusValue.SV}", "D9153" },
            { $"{TempControllers.TempController4}_{TempControllerStatusValue.PV}", "D9203" },
            { $"{TempControllers.TempController5}_{TempControllerStatusValue.SV}", "D9154" },
            { $"{TempControllers.TempController5}_{TempControllerStatusValue.PV}", "D9204" },
            { $"{TempControllers.TempController6}_{TempControllerStatusValue.SV}", "D9155" },
            { $"{TempControllers.TempController6}_{TempControllerStatusValue.PV}", "D9205" },
            { $"{TempControllers.TempController7}_{TempControllerStatusValue.SV}", "D9156" },
            { $"{TempControllers.TempController7}_{TempControllerStatusValue.PV}", "D9206" },
            { $"{TempControllers.TempController8}_{TempControllerStatusValue.SV}", "D9157" },
            { $"{TempControllers.TempController8}_{TempControllerStatusValue.PV}", "D9207" },
            { $"{TempControllers.TempController9}_{TempControllerStatusValue.SV}", "D9158" },
            { $"{TempControllers.TempController9}_{TempControllerStatusValue.PV}", "D9208" },
            { $"{TempControllers.TempController10}_{TempControllerStatusValue.SV}", "D9159" },
            { $"{TempControllers.TempController10}_{TempControllerStatusValue.PV}", "D9209" },
            { $"{TempControllers.TempController11}_{TempControllerStatusValue.SV}", "D9160" },
            { $"{TempControllers.TempController12}_{TempControllerStatusValue.SV}", "D9161" },
            { $"{TempControllers.TempController11}_{TempControllerStatusValue.PV}", "D9210" },
            { $"{TempControllers.TempController12}_{TempControllerStatusValue.PV}", "D9211" },
            //燈 1、2、3、4 依序為下1、下2、上1、上2
            { $"{UVControllers.UVController1}_{UVControllerStatusValue.PowerOn}", "M390" },
            { $"{UVControllers.UVController1}_{UVControllerStatusValue.UVPower}", "D310" },
            { $"{UVControllers.UVController2}_{UVControllerStatusValue.PowerOn}", "M391" },
            { $"{UVControllers.UVController2}_{UVControllerStatusValue.UVPower}", "D311" },
            { $"{UVControllers.UVController3}_{UVControllerStatusValue.PowerOn}", "M394" },
            { $"{UVControllers.UVController3}_{UVControllerStatusValue.UVPower}", "D314" },
            { $"{UVControllers.UVController4}_{UVControllerStatusValue.PowerOn}", "M395" },
            { $"{UVControllers.UVController4}_{UVControllerStatusValue.UVPower}", "D315" },
        #endregion "畫面描述代碼設定區段"
        };
    }
}
