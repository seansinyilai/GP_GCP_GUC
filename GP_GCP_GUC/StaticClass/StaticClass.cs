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
            { $"{TempControllers.TempController1}_{TempControllerStatusValue.SV}", "D800" },
            { $"{TempControllers.TempController1}_{TempControllerStatusValue.PV}", "D900" },
            { $"{TempControllers.TempController2}_{TempControllerStatusValue.SV}", "D801" },
            { $"{TempControllers.TempController2}_{TempControllerStatusValue.PV}", "D901" },
            { $"{TempControllers.TempController3}_{TempControllerStatusValue.SV}", "D802" },
            { $"{TempControllers.TempController3}_{TempControllerStatusValue.PV}", "D902" },
            { $"{TempControllers.TempController4}_{TempControllerStatusValue.SV}", "D803" },
            { $"{TempControllers.TempController4}_{TempControllerStatusValue.PV}", "D903" },
            { $"{TempControllers.TempController5}_{TempControllerStatusValue.SV}", "D804" },
            { $"{TempControllers.TempController5}_{TempControllerStatusValue.PV}", "D904" },
            { $"{TempControllers.TempController6}_{TempControllerStatusValue.SV}", "D805" },
            { $"{TempControllers.TempController6}_{TempControllerStatusValue.PV}", "D905" },
            { $"{TempControllers.TempController7}_{TempControllerStatusValue.SV}", "D806" },
            { $"{TempControllers.TempController7}_{TempControllerStatusValue.PV}", "D906" },
            { $"{TempControllers.TempController8}_{TempControllerStatusValue.SV}", "D807" },
            { $"{TempControllers.TempController8}_{TempControllerStatusValue.PV}", "D907" },
            { $"{TempControllers.TempController9}_{TempControllerStatusValue.SV}", "D808" },
            { $"{TempControllers.TempController9}_{TempControllerStatusValue.PV}", "D908" },
            { $"{TempControllers.TempController10}_{TempControllerStatusValue.SV}", "D809" },
            { $"{TempControllers.TempController10}_{TempControllerStatusValue.PV}", "D909" },
            { $"{TempControllers.TempController11}_{TempControllerStatusValue.SV}", "D810" },
            { $"{TempControllers.TempController12}_{TempControllerStatusValue.SV}", "D811" },
            { $"{TempControllers.TempController11}_{TempControllerStatusValue.PV}", "D910" },
            { $"{TempControllers.TempController12}_{TempControllerStatusValue.PV}", "D911" },
            { $"{UVControllers.UVController1}_{UVControllerStatusValue.PowerOn}", "M395" },
            { $"{UVControllers.UVController1}_{UVControllerStatusValue.UVPower}", "D310" },
            { $"{UVControllers.UVController2}_{UVControllerStatusValue.PowerOn}", "M396" },
            { $"{UVControllers.UVController2}_{UVControllerStatusValue.UVPower}", "D311" },
            { $"{UVControllers.UVController3}_{UVControllerStatusValue.PowerOn}", "M397" },
            { $"{UVControllers.UVController3}_{UVControllerStatusValue.UVPower}", "D312" },
            { $"{UVControllers.UVController4}_{UVControllerStatusValue.PowerOn}", "M398" },
            { $"{UVControllers.UVController4}_{UVControllerStatusValue.UVPower}", "D313" },
        #endregion "畫面描述代碼設定區段"
        };
    }
}
