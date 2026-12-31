using GP_GCP_GUC.InstallClass;
using GPCore;
using Serilog;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace GP_GCP_GUC
{
    /// <summary> 啟動時的 GEM 資料匯入選擇。使用者選「是」並按確定才會覆寫</summary>
    public class ITRISelectionViewModel : INotifyPropertyChanged
    {
        private readonly Action Install;
        private readonly Action MarkInstalled;
        private readonly Action<string> ShowError;
        private bool? Import;
        private bool Imported;
        private bool Failed;
        /// <summary> 上次匯入做到一半或無法確認結果，只有重試成功才算完成</summary>
        private bool Unverified;
        private bool Finished;

        /// <param name="install"> 執行匯入，失敗時丟出例外</param>
        /// <param name="markInstalled"> 記錄已詢問過</param>
        /// <param name="showError"> 顯示錯誤，參數為 LanguagesControl 的字串名稱</param>
        public ITRISelectionViewModel(Action install, Action markInstalled, Action<string> showError)
        {
            Install = install;
            MarkInstalled = markInstalled;
            ShowError = showError;
            ConfirmCommand = new RelayCommand(async o => await Confirm(), o => Import.HasValue && !IsBusy);
        }

        public IEnumerable<string> SourceFiles => GemDataInstaller.SourceFiles;
        public string Target => $"{GemDataInstaller.Database}.{GemDataInstaller.Collection}（{string.Join(", ", GemDataInstaller.Stations)}）";

        public bool SelectYes
        {
            get => Import == true;
            set { if (value) Select(true); }
        }
        public bool SelectNo
        {
            get => Import == false;
            set { if (value) Select(false); }
        }

        private bool _IsBusy;
        /// <summary> 匯入中</summary>
        public bool IsBusy
        {
            get => _IsBusy;
            private set
            {
                _IsBusy = value;
                NotifyPropertyChanged();
                NotifyPropertyChanged(nameof(CanChoose));
                CommandManager.InvalidateRequerySuggested();
            }
        }
        public bool CanChoose => !IsBusy && !Imported;

        public RelayCommand ConfirmCommand { get; }
        /// <summary> 要求關閉畫面</summary>
        public event Action RequestClose;

        private void Select(bool import)
        {
            Import = import;
            NotifyPropertyChanged(nameof(SelectYes));
            NotifyPropertyChanged(nameof(SelectNo));
        }

        public async Task Confirm()
        {
            if (!Import.HasValue || IsBusy)
                return;
            if (Import == true && !Imported)
            {
                IsBusy = true;
                try
                {
                    Log.Logger.Information($"開始匯入 GEM 資料：{Target}");
                    await Task.Run(Install);
                    Imported = true;
                    Unverified = false;
                    Log.Logger.Information("GEM 資料匯入完成");
                }
                catch (Exception e)
                {
                    Failed = true;
                    GemImportFailure failure = (e as GemImportException)?.Failure ?? GemImportFailure.Unknown;
                    Unverified |= failure == GemImportFailure.Unknown || failure == GemImportFailure.Files;
                    Log.Logger.Error(e, $"GEM 資料匯入失敗（{failure}）");
                    ShowError($"ITRIFail{failure}");
                    return;
                }
                finally
                {
                    IsBusy = false;
                }
            }
            Failed = false;
            RequestClose?.Invoke();
        }

        /// <summary>
        /// 關閉畫面前呼叫，回傳是否可以關閉。
        /// 沒有匯入就關閉視為略過；匯入失敗後直接關閉，或結果無法確認時不記錄，下次啟動再詢問
        /// </summary>
        public bool TryFinish()
        {
            if (IsBusy)
                return false;
            if (Finished)
                return true;
            if (Failed || Unverified)
            {
                Log.Logger.Warning("ITRI 初始化沒有完成，下次啟動會再詢問");
                return Finished = true;
            }
            try
            {
                MarkInstalled();
            }
            catch (Exception e)
            {
                Log.Logger.Error(e, "無法寫入 ITRIInstallSetting.ini");
                ShowError("ITRIFailSetting");
                return false;
            }
            Log.Logger.Information(Imported ? "ITRI 初始化完成" : "略過 GEM 資料匯入，保留現有資料");
            return Finished = true;
        }

        #region PropertyChangedEventHandler
        public event PropertyChangedEventHandler PropertyChanged;

        private void NotifyPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        #endregion PropertyChangedEventHandler
    }
}
