using GPCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    /// <summary>
    /// UV 機警報，依本機台的 PLC 點位表。註解掉的在表中沒有對應，且原位址已是其他用途或未使用，等 PLC 端確認
    /// </summary>
    public enum GUCFAlarmPoint
    {
        [PointInfo(Device.M, "4147")]M0 =4147,
        [PointInfo(Device.M, "4148")]M1 =4148,
        [PointInfo(Device.M, "4149")]M2 =4149,
        [PointInfo(Device.M, "4150")]M3 =4150,
        [PointInfo(Device.M, "4151")]M4 =4151,
        [PointInfo(Device.M, "4152")]M5 =4152,
        //[PointInfo(Device.M, "4153")]M7 =4153,
        [PointInfo(Device.M, "4154")]M7 =4154,
        [PointInfo(Device.M, "4155")]M20 =4155,
        [PointInfo(Device.M, "4156")]M28 =4156,
        [PointInfo(Device.M, "4157")]M30 =4157,
        [PointInfo(Device.M, "4158")]M32 =4158,
        [PointInfo(Device.M, "4159")]M34 =4159,
        [PointInfo(Device.M, "4160")]M11 =4160,
        [PointInfo(Device.M, "4161")]M24 =4161,
        [PointInfo(Device.M, "4162")]M18 =4162,
        [PointInfo(Device.M, "4163")]M10 =4163,
        [PointInfo(Device.M, "4164")]M8 =4164,
        [PointInfo(Device.M, "4165")]M9 =4165,
        //[PointInfo(Device.M, "4166")]M20 =4166,
        [PointInfo(Device.M, "4167")]M54 =4167,
        //[PointInfo(Device.M, "4168")]M22 =4168,
        //[PointInfo(Device.M, "4169")]M23 =4169,
        //[PointInfo(Device.M, "4170")]M24 =4170,
        //[PointInfo(Device.M, "4171")]M25 =4171,
        //[PointInfo(Device.M, "4172")]M26 =4172,
        [PointInfo(Device.M, "4173")]M29 =4173,
        [PointInfo(Device.M, "4174")]M31 =4174,
        [PointInfo(Device.M, "4175")]M33 =4175,
        [PointInfo(Device.M, "4176")]M35 =4176,
        //[PointInfo(Device.M, "4177")]M31 =4177,
        [PointInfo(Device.M, "4178")]M56 =4178,
        [PointInfo(Device.M, "4179")]M57 =4179,
        [PointInfo(Device.M, "4180")]M58 =4180,
        [PointInfo(Device.M, "4181")]M59 =4181,
        [PointInfo(Device.M, "4182")]M48 =4182,
        //[PointInfo(Device.M, "4183")]M37 =4183,
        //[PointInfo(Device.M, "4184")]M38 =4184,
        //[PointInfo(Device.M, "4185")]M39 =4185,
        [PointInfo(Device.M, "4186")]M60 =4186,
    }
}
