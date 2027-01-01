# GP_GCP_GUC

群翊工業 GCP(烤箱)+ GUC(UV 機)連線設備的上位監控程式(WPF,.NET Framework 4.8)。

程式透過 PLC 閘道服務讀寫兩台三菱 PLC,提供現場操作畫面、配方與批號管理、歷史紀錄,並以 SECS/GEM 與工廠 Host 通訊。

> 目前進度、已知問題與待確認事項請看 [HANDOFF.md](HANDOFF.md)。

## 系統架構

```mermaid
flowchart LR
    Host[工廠 Host / EAP] <-->|SECS/GEM| GEM[GP_SECS_GEM.KCC<br/>套件]
    GEM <--> App[GP_GCP_GUC.exe]
    App <-->|WCF 雙向回呼| Gate[PLC 閘道服務<br/>不在本 repo]
    Gate <--> P1[站號 1:GUCF<br/>UV 機 PLC]
    Gate <--> P2[站號 2:GCP<br/>烤箱 PLC]
    App <--> DB[(MongoDB<br/>localhost:27017)]
    App --> CSV[C:\Layout CSV<br/>C:\GP 日誌]
```

- `App.xaml` 以資源方式建立 `GCPGUCClass`([GP_GCP_GUCClass.cs](GP_GCP_GUCClass.cs)),它是整個程式的核心:建立 PLC 物件、SECS、各頁 ViewModel、批號佇列與計時器。
- 閘道服務每次回報點位變化時呼叫 `SearchACT`,再由各站的 `StationSearchACT` 更新點位值並觸發後續動作。
- 程式每秒檢查一次閘道連線,斷線會自動重連並重新註冊點位。
- 以 Mutex 限制只能開啟一個執行個體。
- 關閉主視窗時會先詢問,再要求登入(操作員以上),都通過才結束程式,並記錄到今日事件;Windows 關機或登出時不詢問。

## 環境需求

| 項目 | 說明 |
|---|---|
| Windows + .NET Framework 4.8 | |
| Visual Studio 2022 以上 | 需含 .NET 桌面開發;要編譯安裝檔需另裝 *Microsoft Visual Studio Installer Projects* 擴充 |
| QuickGEM / QuickSECS(ITRI) | 本分支改用 `GP_SECS_GEM.KCC`,不再需要安裝與註冊 |
| MongoDB | 本機 `localhost:27017`(預設位址寫在 `MongodbConnect` 套件內) |
| PLC 閘道服務 | 另一支程式,連線細節在 `GPCore` 套件的 `GPPLCGate` 內 |
| NuGet 私有來源 | `https://nuget.pkg.github.com/GroupUpTeam/index.json`,需要有讀取權限的 GitHub 帳號與 token |

主要套件:`GPCore`、`GPMVVM`、`GP_SECS_GEM.KCC`(以上為公司私有)、`OxyPlot.Wpf`(nuget.org)。版本以 [GP_GCP_GUC.csproj](GP_GCP_GUC.csproj) 為準。

## 建置

**請使用 x86。** 換套件後已沒有 32 位元 COM 的限制,但目前只測過 x86。

在 Visual Studio 開啟上一層的 `GP_GCP_GUC.sln`,選 `Debug | x86` 或 `Release | x86` 後建置。

命令列(在本資料夾執行,MSBuild 路徑依安裝版本調整):

```powershell
& "C:\Program Files\Microsoft Visual Studio\18\Community\MSBuild\Current\Bin\MSBuild.exe" GP_GCP_GUC.csproj -restore -p:Configuration=Debug -p:Platform=x86
```

輸出在 `bin\x86\Debug\net48\`。

本 repo 沒有自動化測試。

## 安裝與部署

安裝專案在上一層的 `GP_GCP_GUCInstall`,在 Visual Studio 建置後產生 `.msi`。它會:

1. 安裝主程式,並把 `Document` 內的 SECS/GEM 設定與 `ITRIInstallSetting.ini` 放到 `C:\ITRIinit`。
2. 替安裝時登入的 Windows 帳號,把主程式設為「以系統管理員身分執行」。

安裝檔不會動資料庫,GEM 資料改由程式啟動時匯入([App.xaml.cs](App.xaml.cs)):

1. 補上 `C:\ITRIinit` 缺少的資料夾與檔案,已有的不變。
2. `C:\ITRIinit\ITRIInstallSetting.ini` 的 `[IfToInstall] YesOrNo` 為 `1` 時,開啟 [ITRISelection.xaml](View/ITRISelection.xaml) 詢問是否匯入。需要系統管理員權限,不是的話會跳出 UAC 重新啟動。

| 選擇 | 結果 |
|---|---|
| 是 | 以程式目錄的 `Document\GCP.bson`、`GUCF.bson` 取代 MongoDB `GPSECS.MutiEqpBase` 的 GCP、GUCF 兩站,原資料備份在 `MutiEqpBase_backup`(只留一份);並覆蓋 `C:\ITRIinit\EqpInitData` 的 9 個定義檔(含配方定義 `DefineProcessProgram.txt`),內容不同的舊檔備份成 `.bak-日期時間`。其他站別不變。沒有 `Main` 站時,以 `Document\Main.bson` 補上空白的一站 |
| 否,或直接關閉視窗 | 保留現有資料 |

完成後 `YesOrNo` 會改為 `0`,之後不再詢問;匯入失敗後關閉視窗則維持 `1`,下次啟動再問。要重新匯入時,把它改回 `1` 再開程式。升級安裝不一定會改回 `1`,請自行確認。

`MutiEqpBase` 被清空或刪除時,匯入視為全新資料庫,不會自動還原 `MutiEqpBase_backup`;需要時請手動還原。

> `GPSECS.MutiEqpBase` 由同一台電腦上的各專案共用,「參數設定」頁會列出所有專案的站別。

> 選「是」會取代現場調整過的站別定義。匯入前仍請先備份現場的 `C:\ITRIinit` 與 MongoDB。

## 操作畫面

操作手冊放在 `Document/Manuals`，有繁體中文、英文、韓文三種，各有 Word 與 PDF 檔。

| 頁面 | 功能 | 按鈕所需權限 |
|---|---|---|
| 主頁 | 今日事件、SECS 通訊控制、產線摘要、投產列表、產線總覽(UV 燈設定與實際點燈狀態、烤箱狀態、模式、件數、產能、用電與 12 段溫度;點選烤箱圖卡會開啟設備監控)、選配方、開始/停止、UV 燈點燈/熄燈(UV ON/UV OFF)、新增/移除批號、Host 訊息(終端訊息與操作員呼叫) | 無限制 |
| 設備監控 | 烤箱的格位圖、運轉狀態、12 段的溫度／偏差／電流／壓差／風門、生產／配方／電力／保養數值、警報(發生中排最上面)與其他訊號。只讀取,不寫入 PLC | 無限制;爐內格數只有系統管理員可以設定 |
| 生產紀錄 / 警報歷史 / 溫度歷史 | 依時間查詢 | 無限制 |
| 參數設定 | 各站的 SV、DV、事件、警報定義 | Manager 以上 |
| P.P. Manager | 配方編輯 | Manager 以上 |
| EAP 通訊 | SECS 連線參數與 GEM 設定 | Administrator |
| 人員管理 | 帳號與權限 | 按鈕無限制,頁內依登入者權限控管 |

右側功能表下方有中文、EN、한국어三個按鈕,直接切換語言。字串集中在 [LanguagesControl.cs](ConstClass/LanguagesControl.cs)。

主畫面的版型與配色和 GSPC-6-GCP-75A 相同,主題為 `Brushes_Material`,樣式在 [LiveStyles.xaml](Resource/LiveStyles.xaml)。

- PLC 未連線或數值還沒讀到時顯示「—」,不沿用舊值。
- **今日事件**由 [EventLog.cs](Class/EventLog.cs) 記錄:連線、警報、機台與點燈狀態、批號、人員登入登出、操作員命令、Host 命令與訊息。每天一個檔案,存在 `C:\GP\Events\yyyy-MM-dd.jsonl`,**不會自動刪除**。雙擊事件可展開內容。
- 事件檔只存文字代碼,顯示時才依目前語言轉換。新增事件時,文字要加在 [LanguagesControl.cs](ConstClass/LanguagesControl.cs) 的中、英、韓三份字典。

## SECS/GEM

實作在 [GCPGUCSECS.cs](Class/GCPGUCSECS.cs),`MDLN` 為 `GP_GUC`(最長 6 字),`SOFTREV` 取自組件版本。

### 遠端命令(S2F41)

| RCMD | 參數 | 行為 |
|---|---|---|
| `PP_SELECT` | `PPID` | 下載配方到兩台 PLC。需 PC 可控、兩台 PLC 都連線,且沒有批號在生產中(暫停也算,同名配方也不行)。佇列中有等待的批號時,只能選目前的配方、上次沒寫完的配方,或下一批由 Host 指定的配方 |
| `START` | – | 開始或恢復生產。任一台 PLC 未連線、配方正在寫入或沒有完整寫入、下一批由 Host 指定的配方尚未選好時回 `CantPerform` |
| `ADDLOT` | `LOTID`、`COUNT` | 新增批號。數量要大於 0 |
| `REMOVELOT` | `LOTID` | 移除批號 |
| `GO_LOCAL` / `GO_REMOTE` | – | 切換 Online Local / Remote |
| `STOP` | – | 停止進板(`M8700` 寫 0)。原本未在生產時回 `Already`;PLC 未連線或寫入失敗時回 `CantPerform` |
| `LIGHT_ON` | – | 啟動 UV 機輸送並點燈,燈亮後才回成功,最長約 30 秒。未連線、冷卻中、急停或輸送異常、沒有選用任何燈、正在寫配方,或燈沒有亮時回 `CantPerform` |
| `LIGHT_OFF` | – | 熄燈,輸送不停。燈亮著而且可能正在進板,或無法確認已熄燈時回 `CantPerform` |
| `WARM_UP` | – | **只回覆 Acknowledge,不會動作**(見 HANDOFF 2.1) |

### 訊息格式(KCC)

訊息格式由 `GP_SECS_GEM.KCC` 套件轉換,本程式不再自行處理 S1F3 與 S6F11。

- **設備 ID(`EQPID`)**:存在 MongoDB 系統參數 `EquipmentID`(`GCP_GUC` / `SYS`),最長 30 字。首次啟動會建立空白項目;空白時改送 `MDLN`。設定在啟動時讀取,修改後需重開程式。
- **配方下載與建立**:一次可收多筆。每筆都要存進程式才回覆成功,任何一筆失敗則整體回覆失敗。
- 套件送出前會呼叫 `GEM_QGEvent`,此時內容**已是 KCC 格式**,回覆碼是 ASCII,請解析欄位後再判斷,不要用位元組位置。

### KCC 流程

命令與事件的處理集中在 [KccHost.cs](Class/KccHost.cs),批號動作在 [GP_GCP_GUCClass.cs](GP_GCP_GUCClass.cs) 的 `HostLotReceived` 與 `RunHostLotCommand`。機台做不到的命令一律回覆無法執行。

| 項目 | 行為 |
|---|---|
| 批次資料下發 | 加入批號佇列,等待開始命令。同一批號再次下發時,整批資料會取代原本的,逐片資料則累加。生產中不可改配方,數量也不可減到已進板的片數以下 |
| 批次命令 | 開始、結束、取消、中止、暫停、繼續,完成後上報同編號的事件。只有正在進板的批號可以暫停或繼續。移動載具回覆無法執行 |
| 開始批次 | 只能開始佇列中的下一批,且要先由操作員選好 Host 指定的配方。Host 的批次不會自動開始,要由 Host 下命令或操作員按「開始」 |
| 配方已選好 | 兩台 PLC 都寫入,且 5 秒後回讀相同才算,`SV 42` 也在此時更新。寫入失敗後所有批號都不能開始或恢復,要重新選擇。程式重啟、寫入失敗,或配方內容之後被 Host 或操作員修改,都要重新選擇 |
| 操作員呼叫 | 顯示在「Host 訊息」視窗;等級 2 以上會停止進板並蜂鳴,等級不是 1 到 3 時拒絕。程式無法讓整機立即停止 |
| 模式與狀態切換 | 只接受與目前相同的值;設備狀態由 PLC 決定 |
| 設備狀態 | PLC 製程狀態改變時上報,依客戶的切換順序補上中間狀態;故障時附上造成停機的嚴重警報 |
| 操作員登入 | 登入時上報工號(可用中文、韓文,超過 30 bytes 時送空白);登出後清空 |
| 配方 | 新增、刪除會上報;修改後送 Host 確認,被拒絕時通知操作員 |

操作員自行輸入的批號沒有 Host 資料,不會上報批次事件;Host 之後下發同一批號時,會補報就緒,已開始或暫停的也一併補報。

畫面、Host 與 PLC 訊號都會操作批號佇列,程式以 `LotLock` 確保同時只有一方在處理。新增會用到 `LotQueue` 的程式時,也要先取得這個鎖;持有鎖時不可直接寫資料庫,請用 `BackgroundSave`([Lot.cs](Class/Lot.cs)),否則資料庫沒有回應時會擋住停止進板。

**定義檔**:`EqpEvent.csv`、`EqpDV.csv`、`EqpAlarm.csv`、`EqpSV.csv` 也內嵌在程式中。啟動時 [KccDefinitions.cs](Class/KccDefinitions.cs) 會替 `C:\ITRIinit\EqpInitData` 補上缺少的列與欄位,不覆蓋現場已填的內容;有變更時先備份成 `.bak-日期時間`。只有本機型的設定檔才會處理。警報輕重與事件欄位以現場的檔案為準,修改後需重開程式。

尚未完成的項目見 [HANDOFF.md](HANDOFF.md)。

## PLC 點位

點位以列舉加上 `[PointInfo]` 屬性定義:列舉名稱是 PLC 位址,`Description` 是程式內與 SECS 使用的名稱。`DivisionC` / `"10"` 表示 PLC 值為實際值的 10 倍。

> 溫度、步進時間、設備狀態、警報與 UV 燈的位址依本機台的 PLC 點位表;標示「待確認」的在表中沒有明確對應,見 [HANDOFF.md](HANDOFF.md) 2.0。

| 內容 | 位址 | 定義位置 |
|---|---|---|
| 溫控 1–12 段 SV / PV(讀取) | D9150–D9161 / D9200–D9211(×10) | [StaticClass.cs](StaticClass/StaticClass.cs) |
| 溫控 1–12 段設定(寫入) | D9650–D9661(×10) | [RecipePoint.cs](Enum/GCP/RecipePoint.cs) |
| UV 燈 1–4(下1、下2、上1、上2)選用 / 功率 | M390、M391、M394、M395 / D310、D311、D314、D315 | [StaticClass.cs](StaticClass/StaticClass.cs) |
| 烤箱步進時間 | 寫入 D9690、讀取 D9190(×10) | [RecipePoint.cs](Enum/GCP/RecipePoint.cs) |
| UV 輸送速度(m/min) | D290(×10) | [GUCRecipePoint.cs](Enum/GUCRecipePoint.cs) |
| 設備狀態(0 停止、1 運轉、2 閒置、3 故障)/ 批號管理啟用 | D9031 / M5010(待確認) | [StatusPoint.cs](Enum/GCP/StatusPoint.cs) |
| 烤箱設備監控 | M9001–M9036(已註解,機台上讀不到)、D9030–D9062、D9100、D9192–D9198;各段 D9250／D9300／D9350／D9400／D9450 起 | [StatusPoint.cs](Enum/GCP/StatusPoint.cs) |
| PC 可控(`0` = 可控) | M130,待確認 | [ControlPoint.cs](Enum/GCP/ControlPoint.cs) |
| 進板許可 / 配方下載完成脈波(2 秒) | M8700 / M8701,待確認 | [GP_GCP_GUCClass.cs](GP_GCP_GUCClass.cs) |
| PC 心跳(每 2 秒切換) | M9111 | [GP_GCP_GUCClass.cs](GP_GCP_GUCClass.cs) |
| 烤箱警報(ALID 4000–4146) | F 開頭;21 個待確認的仍為 M2047–M2143 | [AlarmPoint.cs](Enum/GCP/AlarmPoint.cs) |
| UV 機警報(ALID 4147–4186) | M0–M60;11 個沒有對應的已停用 | [GUCFAlarmPoint.cs](Enum/GUCFAlarmPoint.cs) |
| UV 燈狀態(0 熄燈、1 點燈中、2 完成、3 冷卻中) | D30 | [GUCStatusPoint.cs](Enum/GUCStatusPoint.cs) |
| UV 機輸送啟動、點燈啟動(持續為 1,停止寫 0) | M630、M632 | [GUCControlPoint.cs](Enum/GUCControlPoint.cs) |
| UV 燈使用時數 | D180–D187、D280–D287,待確認 | [GUCStatusPoint.cs](Enum/GUCStatusPoint.cs) |

## 資料與日誌位置

**MongoDB**

- `GCP_GUC`:`ProcessProgram`(配方)、`Staff`、`AlarmRecord`、`MachineRecord`、`TemperatureRecord`、`LotProduct`、`Product`,以及系統參數(語言、設備 ID)
- `GPSECS.MutiEqpBase`:各站 SV / DV / 事件 / 警報定義

**檔案**

| 路徑 | 內容 |
|---|---|
| `C:\Layout\TemperatureRecord\<站別>\yyyyMMdd.csv` | 溫度,每 30 秒一筆 |
| `C:\Layout\MachineRecord\<站別>\yyyyMMdd.csv` | 機台參數,有變動時記錄 |
| `C:\LayoutCSV` | 警報歷史頁匯出 |
| `C:\GP\Error` | 程式錯誤與警告(查問題先看這裡) |
| `C:\GP\OPCommand`、`C:\GP\RemoteCommand` | 操作員按鈕、Host 遠端命令 |
| `C:\GP\Events` | 主頁今日事件，每天一個檔案，不會自動刪除 |
| `C:\GP\OvenCapacity.txt` | 爐內格數,在設備監控頁設定 |
| `C:\GP\HostMessage\History.txt` | 已確認的 Host 訊息(最近 1000 筆) |
| `C:\GP\PLCSighn` | 板架條碼讀取紀錄 |
| `C:\GP\PP` | 被覆蓋、刪除或拒收的配方備份,資料夾不存在時自動建立 |
| `C:\ITRIinit` | SECS/GEM 設定;配方檔在 `ProcessJob\*.pjb` |
| `C:\ITRIinit\ITRIInstallSetting.ini` | 啟動時是否詢問匯入 GEM 資料(見「安裝與部署」) |
| `C:\ITRIinit\Log` | SECS 拒收訊息、配方與 EC 的原因(保留 30 天) |
| 程式目錄 `HSMS_Log` | HSMS 收發內容(保留 30 天) |

## 專案結構

```
GP_GCP_GUCClass.cs   核心類別:初始化、命令、批號流程、WCF 回呼
AbstractClass/       PLC 站別與控制器基底
Attribute/           點位與站別的自訂屬性
Class/               SECS、配方、批號、基板、紀錄等資料類別
ConstClass/          語系、登入、資料紀錄與 CSV 輸出
Enum/                PLC 點位、站別、溫控與 UV 清單
ViewModel/           各頁邏輯;GCPPLC.cs(烤箱)、GUCJPLC.cs(UV 機)
View/ MyUserControl/ WPF 畫面與彈出視窗
Document/            SECS/GEM 初始設定與 MongoDB 匯入檔
  Manuals/           操作手冊（中、英、韓）
InstallClass/        啟動時準備 C:\ITRIinit 與匯入 GEM 資料
```
