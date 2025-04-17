using System.ComponentModel;
using MongodbConnect;

namespace GP_GCP_GUC.InstallClass
{
    [RunInstaller(true)]
    public partial class ITRISet : System.Configuration.Install.Installer
    {
        public ITRISet()
        {
            InitializeComponent();
        }

        public override void Install(System.Collections.IDictionary stateSaver)
        {
            base.Install(stateSaver);
            string param1 = Context.Parameters["CON"];
            if (param1.Equals("1"))
            {
                //DBConnect.DeleteData("GPSECS", "MutiEqpBase", DBConnect.FindData<EqpBase>("GPSECS", "MutiEqpBase"));
                CollectionPort.BsonImport("C:\\ITRIinit\\" + "GCP.bson", @"GPSECS", @"MutiEqpBase");
                CollectionPort.BsonImport("C:\\ITRIinit\\" + "GUCF.bson", @"GPSECS", @"MutiEqpBase");
                //CollectionPort.BsonImport("C:\\ITRIinit\\" + "GUCR.bson", @"GPSECS", @"MutiEqpBase");
                //CollectionPort.BsonImport("C:\\ITRIinit\\" + "Main.bson", @"GPSECS", @"MutiEqpBase");
            }
            ////取得使用者輸入的參數值(這邊的Parameter名稱很重要喔，後面的Custom Action還要用到)
            //string param1 = Context.Parameters["Param1"];

            //string param2 = Context.Parameters["Param2"];

            //string param3 = Context.Parameters["Param3"];

            ////尋找安裝路徑中的App.config檔
            //var exeConfigurationFileMap = new ExeConfigurationFileMap();

            //exeConfigurationFileMap.ExeConfigFilename = Context.Parameters["assemblypath"] + ".config";

            //var config = ConfigurationManager.OpenMappedExeConfiguration(exeConfigurationFileMap, ConfigurationUserLevel.None);

            ////將參數值寫回App.config檔
            //config.AppSettings.Settings["Config1"].Value = param1;

            //config.AppSettings.Settings["Config2"].Value = param2;

            //config.AppSettings.Settings["Config3"].Value = param3;

            //config.Save();
        }
    }
}

