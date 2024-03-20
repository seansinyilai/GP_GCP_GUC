using GP_SECS_GEM;
using GPCore;
using MongoDB.Bson.Serialization.Attributes;
using MongodbConnect.DataClass;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace GP_GCP_GUC
{
    public class ProcessProgram : INotifyPropertyChanged
    {
        #region "Property Region"
        /// <summary> 配方所有參數</summary>
        private List<ProcessProgramItem> _ProcessProgramItems;
        /// <summary> 配方所有參數</summary>
        public List<ProcessProgramItem> ProcessProgramItems
        {
            set
            {
                _ProcessProgramItems = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _ProcessProgramItems;
            }
        }
        /// <summary> 取得輸送帶速度</summary>
        public ProcessProgramItem ConveyorSpeed
        {
            get
            {
                return _ProcessProgramItems.Find(o => o.CCode.Equals("ConveyorSpeed"));
            }
        }
        //public IEnumerable<ProcessProgramItem> UVControlItems
        //{
        //    get
        //    {
        //        return _ProcessProgramItems.Where(o => o.Ccode.StartsWith("UVController"));
        //    }
        //}
        #endregion "Property Region"
        /// <summary> ProcessProgram 集合</summary>
        public ProcessProgram()
        {
            IniNewProcess();
            IniProcessProgramItemsMinMaxValue();
        }
        /// <summary> ProcessProgram 集合</summary>
        public ProcessProgram(StreamReaderIni ini)
        {
            InitProcessProgram(ini);
            IniProcessProgramItemsMinMaxValue();
        }
        private void InitProcessProgram(StreamReaderIni ini)
        {
            ProcessProgramItems = new List<ProcessProgramItem>();
            //IniNewProcess();
            ini.Sections.ToList().ForEach(
                Section =>
                {
                    ProcessProgramItem P = new ProcessProgramItem(Section.Key);
                    var cCodeDocumentSection = SECSTool.GEM.CCodeDocument.CCodeStructs.Find(o => o.CCodeName.Equals(Section.Key)) as CCodeStruct;
                    foreach (var Tmp in Section.Value.ItemElements)
                    {
                        var cCodeParameter = cCodeDocumentSection.PParmStructs?.Find(o => o.PParamName.Equals(Tmp.Key)) as PParmStruct;
                        P.ProcessProgramItemParameters.Add(new ProcessProgramItemParameter(Tmp.Key, new SECSMObject() { ObjectData = Tmp.Value.StringToObjectData(cCodeParameter.Type), ObjectLength = 1, ObjectType = cCodeParameter.Type }));
                    }
                    ProcessProgramItems.Add(P);
                }
                );
            NotifyPropertyChanged(nameof(ProcessProgramItems));
        }
        /// <summary> 輸出PP txt Or ini</summary>
        /// <param name="Path"> 輸出位置</param>
        public void LayOutPP(String Path)
        {
            UpdateProcessProgram().EncodindIni(Path);
        }
        /// <summary> 可能會需要修改更新配方</summary>
        private StreamReaderIni UpdateProcessProgram()
        {
            StreamReaderIni Tmp = new StreamReaderIni();
            //更新到Ini
            ProcessProgramItems.ForEach(
                o =>
                {
                    var Tmp2 = Tmp.AddIniSection(o.CCode.ToString());
                    o.ProcessProgramItemParameters.ForEach(
                        parm =>
                        {
                            Tmp2.ItemElements.Add($"{parm.PParamName}", $"{parm.Value.ObjectData.ToString()}");
                        }
                        );
                }
                );
            return Tmp;
        }
        /// <summary> 新增設定一堆參數沒事隱藏</summary>
        public void IniNewProcess()
        {
            ProcessProgramItems = new List<ProcessProgramItem>();
            SECSTool.GEM.CCodeDocument.CCodeStructs.ForEach(
                cCode =>
                {
                    ProcessProgramItem P = new ProcessProgramItem(cCode.CCodeName);
                    cCode.PParmStructs.ForEach(
                        pparm =>
                        {
                            P.ProcessProgramItemParameters.Add(new ProcessProgramItemParameter(pparm.PParamName, new SECSMObject() { ObjectData = pparm.Min.Trim().StringToObjectData(pparm.Type), ObjectLength = 1, ObjectType = pparm.Type }));
                        }
                        );
                    ProcessProgramItems.Add(P);
                }
                );
        }
        /// <summary> 重新開始驗證該PP所有最大最小值</summary>
        public void IniProcessProgramItemsMinMaxValue()
        {
            ProcessProgramItems.ForEach(
                o =>
                {
                    SetValueMinMax(o);
                }
                );
        }
        /// <summary>
        /// SetValueMin
        /// </summary>
        private void SetValueMinMax(ProcessProgramItem P)
        {
            P.SetValueMinMax();
        }
        /// <summary> 初始化Action</summary>
        public void InitialAction()
        {
            ProcessProgramItems.ForEach(
                t =>
                {
                    t.ProcessProgramItemParameters.ForEach(
                        p =>
                        {
                            p.ValueChange += propertychange;
                            p.Value.ValueChange += p.propertychange;
                        }
                        );
                }
                );
        }
        /// <summary> 配方必須連動的Action </summary>
        /// <param name="E"></param>
        public void propertychange(ProcessProgramItemParameter E)
        {
            //NotifyPropertyChanged(nameof(ProcessTime));
        }

        /// <summary> 新增設定一堆參數沒事隱藏</summary>
        public void IniNewProcessIFNotHave()
        {
            //ProcessProgramItems = new List<ProcessProgramItem>();
            SECSTool.GEM.CCodeDocument.CCodeStructs.ForEach(
                cCode =>
                {
                    ProcessProgramItem P = ProcessProgramItems.Find(o => o.CCode.Equals(cCode.CCodeName));
                    if (P is null)
                    {
                        P = new ProcessProgramItem(cCode.CCodeName);
                        ProcessProgramItems.Add(P);
                    }

                    cCode.PParmStructs.ForEach(
                        pparm =>
                        {
                            if (P.ProcessProgramItemParameters.Where(o => o.PParamName.Equals(pparm.PParamName)).Count().Equals(0))
                            {
                                P.ProcessProgramItemParameters.Add(new ProcessProgramItemParameter(pparm.PParamName, new SECSMObject() { ObjectData = pparm.Min.StringToObjectData(pparm.Type), ObjectLength = 1, ObjectType = pparm.Type }));
                            }
                        }
                        );

                }
                );
        }
        /// <summary>
        /// 確認Recipe內容正確
        /// </summary>
        /// <returns></returns>
        public Boolean CheckRecipeCCAmount(int amount)
        {
            //if (ProcessProgramItems.Count.Equals(12))
            if (ProcessProgramItems.Count.Equals(amount))
                return true;
            else
                return false;
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
    /// <summary> ProcessProgram 各Item資料</summary>
    public class ProcessProgramItem : INotifyPropertyChanged
    {
        /// <summary>
        /// CCode
        /// </summary>
        public String CCode { get; set; }
        public List<ProcessProgramItemParameter> ProcessProgramItemParameters { get; set; }
        /// <summary> 設定最大最小值 </summary>
        public void SetValueMinMax()
        {
            ProcessProgramItemParameters.ForEach(
                par =>
                {
                    try
                    {
                        String min = SECSTool.GEM.CCodeDocument.CCodeStructs.First(o => o.CCodeName.Equals(CCode)).PParmStructs.First(o => o.PParamName.Equals(par.PParamName)).Min;
                        String max = SECSTool.GEM.CCodeDocument.CCodeStructs.First(o => o.CCodeName.Equals(CCode)).PParmStructs.First(o => o.PParamName.Equals(par.PParamName)).Max;
                        //String comment = SECSTool.GEM.CCodeDocument.CCodeStructs.First(o => o.CCodeName.Equals(Ccode)).PParmStructs.First(o => o.PParamName.Equals(par.PParamName)).Comment;
                        par.SetValueMinMax(min, max);
                        //par.SetComment(comment)
                    }
                    catch (Exception ex)
                    {
                        Log.Logger.Error(ex, "ProcessProgramItem.SetValueMinMax");
                    }
                }
                );
        }
        /// <summary> ProcessProgram 各Item資料</summary>
        public ProcessProgramItem(String ccode)
        {
            CCode = ccode;
            ProcessProgramItemParameters = new List<ProcessProgramItemParameter>();
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
    /// <summary> ProcessProgram 各Item資料</summary>
    public class ProcessProgramItemParameter : INotifyPropertyChanged
    {
        /// <summary> ProcessProgram 各Item資料</summary>
        public ProcessProgramItemParameter(String pParamName, SECSMObject value)
        {
            PParamName = pParamName;
            Value = value;
        }
        private String _PParamName;
        /// <summary> PParamName</summary>
        public String PParamName
        {
            set
            {
                _PParamName = value;
                NotifyPropertyChanged();
            }
            get
            {
                return _PParamName;
            }
        }
        [BsonIgnore]
        public Action<ProcessProgramItemParameter> _ValueChange;
        [BsonIgnore]
        public Action<ProcessProgramItemParameter> ValueChange
        {
            get { return _ValueChange; }
            set
            {
                _ValueChange = value;
                NotifyPropertyChanged();
            }
        }
        /// <summary>
        /// 判斷是否需要寫入PLC
        /// </summary>
        [BsonIgnore]
        public bool IsPLCValue
        {
            get
            {
                if (true
                    //PParamName.Contains("UVSwitch")
                    //|| PParamName.Contains("UVPower")
                    //||PParamName.Contains("ConveyorSpeed")
                    //|| PParamName.Contains("Width")
                    //|| PParamName.Contains("Length")
                    ) return true;
                else return false;
            }
        }
        private SECSMObject _Value;
        public SECSMObject Value
        {
            get { return _Value; }
            set
            {

                _Value = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(PParamName));
                ValueChange?.Invoke(this);
            }
        }
        /// <summary> ValueMin </summary>
        private String _ValueMin;
        /// <summary> ValueMax </summary>
        private String _ValueMax;
        /// <summary> Comment </summary>
        private String _Comment;
        /// <summary> 設定最大值最小值</summary>
        /// <param name="MinV"></param>
        public void SetValueMinMax(String MinV, String MaxV)
        {
            if (_ValueMin == null || _ValueMax == null || !_ValueMin.Equals(MinV) || !_ValueMax.Equals(MaxV))
            {
                _ValueMax = MaxV;
                _ValueMin = MinV;
                NotifyPropertyChanged(nameof(Max));
                NotifyPropertyChanged(nameof(Min));
            }
        }
        /// <summary> 設定comment</summary>
        public void SetComment(String comment)
        {
            _Comment = comment;
        }
        /// <summary> 拉霸每格設定值</summary>
        public String TickFrequency { get { return GetTickFrequency(); } }
        /// <summary> Get Min </summary>
        public String Min { get { return _ValueMin; } }
        /// <summary> Get Min </summary>
        public bool IsInt { get { return GetIsInt(); } }
        /// <summary> Get Max </summary>
        public String Max { get { return _ValueMax; } }
        /// <summary> 對應參數的註解</summary>
        public String Comment { get { return _Comment; } }
        /// <summary>
        /// 拉霸每格設定值
        /// </summary>
        /// <returns></returns>
        public string GetTickFrequency()
        {
            string Tmp = String.Empty;
            if (PParamName.StartsWith("Power"))
                Tmp = "1";
            else if (PParamName.StartsWith("Energe"))
                Tmp = "1";
            return Tmp;
        }
        /// <summary>
        /// 是否為整數
        /// </summary>
        /// <returns></returns>
        public bool GetIsInt()
        {
            string Tmp = String.Empty;
            if (Value.ObjectType.Equals(QSACTIVEXLib.SECSII_DATA_TYPE.FT_4_TYPE))
                return false;
            else
                return true;
        }
        /// <summary> 配方必須連動的Action </summary>
        /// <param name="E"></param>
        public void propertychange(SECSMObject E)
        {
            ValueChange?.Invoke(this);
        }
        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        public void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
