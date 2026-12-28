# HANDOFF — GP_GCP_GUC 交接文件

更新日期:2026-12-28|分支:`GCP-712A+GDFUV4-26060033`|基準 commit:`d886960`

系統介紹、建置與點位表請看 [README.md](README.md)。本文件只寫目前狀態、風險與待辦。

> 內容整理自程式碼、設定檔與 git 紀錄,並未在實機或現場資料庫上驗證。標示「待確認」的項目需要由熟悉現場的人回答。

## 1. 目前狀態

- 本分支尚未合併到 `master`。
- 分支名稱推測為機型 GCP-712A + GDFUV4、製令 26060033(待確認)。
- 有一項**未提交**的修改:
  - `GP_GCP_GUC.csproj` 的 `OxyPlot.Wpf` 由 2.1.2 升為 2.2.1。
- `Debug | x86` 可成功編譯(2.1.2 與 2.2.1 都試過,只有警告)。圖表畫面在 2.2.1 下是否正常尚未確認。

### 本分支改了什麼

| Commit | 作者 | 內容 |
|---|---|---|
| `4a1946f` | Hades Hsu | 烤箱溫控改為 12 段(原本只啟用 3 段):點位 D811 / D911、SVID 1011 / 1023、主頁改兩列顯示、隱藏板架資訊列 |
| `d7ac116` | Hades Hsu | 新增韓文介面與韓文警報說明 |
| `ddda668` | seansinyilai | S1F3 擴充格式、ASCII SVID 轉 U4、S6F11 客戶格式;修正 S7F4 重複回覆 |
| `d886960` | seansinyilai | Host 的 `STOP` 改為實際停止進板 |

`master` 之前的主要維護者是 yang00023。

## 2. 風險與已知問題

### 高:影響設備動作或 Host 對接

**2.1 Host 下 `LIGHT_OFF` 等燈控命令會收到成功,但設備不會動作**
`WARM_UP`、`LIGHT_ON`、`LIGHT_OFF` 的實作都被註解,只回 `Acknowledge`([GP_GCP_GUCClass.cs:461](GP_GCP_GUCClass.cs#L461))。Host 會誤以為燈已開啟或關閉。
→ 接上實際動作,或改回 `CantPerform`。

`STOP` 原本也有相同問題,已在 `d886960` 修正:現在會把 `M8700` 寫 0 停止進板。它只停止進板,不會停止輸送、加熱或 UV 燈,已在機內的板子預期會繼續走完(由 PLC 決定)。PLC 閘道的寫入沒有回傳結果,所以 `Acknowledge` 只代表已送出寫入,需在實機確認。

**2.2 批號數量可能不會遞減,也不會自動結批**
計數靠 `PanelIn` / `PanelOut`,它們只由夾板、讀碼等 PLC 訊號觸發,但 [ControlPoint.cs](Enum/GCP/ControlPoint.cs) 目前只剩 `M130`,其餘點位全部註解。照程式碼推論:

- 批號開始後會維持在生產中,`M8700` 不會因數量做完而關閉。
- 不會送出 PanelIn、PanelOut、批開始與批完成事件。
- 「生產紀錄」頁不會有新資料。

→ 待確認:這台設備是否本來就不需要板件追蹤?若需要,要向 PLC 端取得對應點位。

**2.3 事件名稱與設定檔不一致,可能丟出例外**
程式以名稱在 `Main` 站的事件清單中尋找 CEID,找不到會直接丟例外:

| 程式使用 | repo 設定檔中的名稱 |
|---|---|
| `LotStart` | `LotStarted`(404) |
| `LotCompleted` | `LotComplete`(405) |
| `PanelIn`、`PanelOut` | 無 |
| `LotAdded`、`LotRemoved` | 有(406、407),但定義在 `GCP` 站 |

`Main.bson` 沒有任何事件定義,安裝程式也不會匯入它。若現場資料庫的 `Main` 站沒有補上 `LotAdded`,新增批號時批號會先加入佇列,接著就丟例外,不會往下啟動。
另外,製程狀態變化送出的 CEID `1001` 也不在設定檔中(設定檔是 `EQP_ProcessState_CHANGED` = 3000)。
→ 匯出現場 `GPSECS.MutiEqpBase` 的 `Main` 站比對。

**2.4 repo 內的配方範本與程式不相容**
[DefineProcessProgram.txt](Document/ITRIinit/EqpInitData/DefineProcessProgram.txt) 仍是舊格式:只有 1 個 CCODE、3 段溫控,參數名稱是 `GCP1_…`,與程式的 `GCP_TempController1_SV`、`GUCF_UVController1_PowerOn` 等名稱對不上。直接使用會造成:

- 選配方時沒有任何參數寫入 PLC,**卻仍回報成功**。
- Host 下載配方一律被拒,因為 [PPManager.cs:112](ViewModel/PPManager.cs#L112) 要求正好 12 個 CCODE。

改成 12 段後,若每個參數一個 CCODE,共需 22 個(12 溫控 + 步進時間 + 8 個 UV + 輸送速度),這個 `12` 也可能要跟著改。
→ 取得現場正在使用的檔案,更新 repo,並確認正確的 CCODE 數量。

**2.5 S6F11 一律改為客戶格式,沒有開關**
所有 S6F11 都會去掉 DATAID 並把 CEID 轉成 ASCII([GCPGUCSECS.cs:507](Class/GCPGUCSECS.cs#L507))。若合併回 `master` 給其他客戶使用,標準 Host 會無法解析。
→ 合併前建議改成可設定。

### 中

**2.6 S1F3 擴充依賴套件內部實作**
以反射取代 `GP_SECS_GEM` 的私有方法 `AxQSWrapper_QSEvent`([GCPGUCSECS.cs:320](Class/GCPGUCSECS.cs#L320))。升級套件後若名稱改變,S1F3 擴充會停用,但程式其他功能照常,不容易察覺。
→ 每次升級 `GP_SECS_GEM` 後都要重測 S1F3。

程式雖然會記錄「S1F3 擴充格式已啟用 / 未啟用」,但 SECS 物件在主視窗載入完成前就建立,而 `Log.Logger` 要到載入後才設定([MainWindow.xaml.cs](MainWindow.xaml.cs)),所以這行訊息預期不會寫進 `C:\GP\Error`。請以實際收發 S1F3 來判斷。

**2.7 帳號安全**
- [StaffLogIn.cs:135](ConstClass/StaffLogIn.cs#L135) 寫死了一組最高權限密碼,可從原始碼或反組譯取得,且已存在 git 歷史中。
- 人員密碼以明碼存在 MongoDB,新帳號有固定的預設密碼。
- 遠端 repo 在個人 GitHub 帳號下,且 2026-12-28 查詢時為**公開**,任何人都能看到上述密碼。請改為私有並更換密碼,再評估是否移到公司組織。

**2.8 版本號沒有更新**
組件版本仍是 `25.10.29.0`,與本分支改動前相同;它也是回報給 Host 的 `SOFTREV`。安裝檔版本固定為 `1.0.0`。目前無法從版本號分辨現場裝的是哪一版。
→ 出貨前更新 `AssemblyVersion`、`FileVersion` 與安裝專案的 `ProductVersion`。

**2.9 UV 機狀態 SV 名稱不符**
程式更新的是 `GUCF_UV_LampState`、`GUCF_UV_MachineState`,設定檔中卻是 `UV_LampState`、`UV_MachineState`(且放在 GCP 站),因此這兩個 SV 預期不會更新。

**2.10 Any CPU 建置**
QuickGEM / QuickSECS 只有 32 位元元件,`Any CPU` 版本在 64 位元 Windows 上預期無法載入。安裝專案打包的是目前選取的組態,**產生安裝檔前要先切到 x86**。

### 低

- 警報、生產與 OP 輸入的 CSV 輸出函式目前沒有被呼叫,所以主畫面的「生產資料」、「警報資料」按鈕開啟的 `C:\Layout` 子資料夾可能不存在。
- `AlarmState` 以 ALID 開頭 `2` / `3` 篩選,但實際警報都是 `4xxx`,預期永遠顯示正常;目前沒有畫面使用它。
- [DataRecords.cs:20](ConstClass/DataRecords.cs#L20) 仍有除錯用紀錄寫到 `C:\Trace.txt`,不會輪替。
- Release 安裝檔輸出名稱仍是舊機型的 `GP_GCF_GUCJInstall.msi`。
- 多處 `catch` 直接吞掉例外,例如 PLC 初始資料載入失敗時不會留下任何紀錄。

## 3. 待辦

**出貨前**

- [ ] 實機測試 Host `STOP`:生產中、未生產、PC 不可控、PLC 斷線四種情況,確認 `M8700` 與回覆碼
- [ ] 決定 2.1 的燈控命令行為,並與客戶確認
- [ ] 比對現場 `Main` 站事件定義(2.3)與配方範本(2.4)
- [ ] 確認是否需要板件追蹤(2.2)
- [ ] 與客戶 Host 實測 S1F3(含設備 ID 不符的情況)與 S6F11
- [ ] 在現場設定 MongoDB 的 `EquipmentID`
- [ ] 實機確認第 12 段溫控 D811 / D911 的讀寫
- [ ] 請韓文使用者校對介面與警報文字
- [ ] 確認 OxyPlot 2.2.1 的溫度曲線正常後提交,或還原
- [ ] 更新版本號,以 x86 重新產生安裝檔

> 目前 `GP_GCP_GUCInstall\Debug` 內的 `.msi` 產生於 12/28 09:59,早於 OxyPlot 升版;請勿直接當作出貨版本。

**之後**

- [ ] S6F11 格式改為可設定,再合併回 `master`
- [ ] 移除寫死的密碼,人員密碼改為雜湊儲存
- [ ] 為 `S1F3Extension`、`S6F11Extension` 補單元測試(純函式,容易測)

## 4. 常見修改怎麼做

**調整溫控段數**(可參考 `4a1946f` 的差異)

1. [TempControllers.cs](Enum/TempControllers.cs) 新增列舉值
2. [StaticClass.cs](StaticClass/StaticClass.cs) 加上 SV / PV 的 PLC 位址
3. [GCPPLC.cs:420](ViewModel/GCPPLC.cs#L420) 的迴圈上限
4. `Document/GCP.bson` 與 `EqpSV.csv` 加上 SVID
5. [LanguagesControl.cs](ConstClass/LanguagesControl.cs) 各語系字串
6. 配方範本與 CCODE 數量檢查(見 2.4,`4a1946f` 沒有改到這部分)

**新增 PLC 點位**:在 `Enum/` 對應的列舉加一個 `[PointInfo]` 成員。`Description` 不可重複,否則該站所有點位都不會註冊,而且只在偵錯輸出中提示。

**新增遠端命令**:在 `RemoteCommandControl`([GCPGUCSECS.cs:416](Class/GCPGUCSECS.cs#L416))加 `case`,再於 `GCPGUCClass` 建構子掛上處理函式。

**修改 SV / 事件 / 警報定義**:現場實際生效的是 MongoDB,改 repo 的 `.bson` 不會影響已安裝的機台;可由「參數設定」頁修改或重新匯入。`BsonImport` 對既有資料是覆蓋還是新增,請先在測試環境確認。

## 5. 問題排查

| 現象 | 先看 |
|---|---|
| 程式一開就關閉或無法啟動 | MongoDB 是否執行、QuickGEM / QuickSECS 是否已安裝並註冊、是否為 x86 版 |
| 兩台 PLC 都顯示斷線 | PLC 閘道服務是否執行 |
| 只有一台斷線 | 該 PLC 的網路;點位是否有重複的 `Description` 或位址 |
| 選配方失敗 | 兩台 PLC 是否都連線、(Host 下達時)M130 是否為 `0`、佇列中是否還有批號;寫入後 5 秒會比對回讀值 |
| 選配方成功但參數沒變 | 配方參數名稱是否與點位 `Description` 一致(2.4) |
| Host 命令異常 | `C:\GP\RemoteCommand` 與 `C:\GP\Error` |
| Host 收到 S9F7 | S1F3 的設備 ID 與本機 `EquipmentID` 是否相同、SVID 是否為數字 |

## 6. 交接時需要補齊的資訊

以下無法從 repo 得知:

- 客戶名稱、出貨與驗收時程、Host 端窗口與 SECS 規格書版本
- PLC 程式版本與點位表,以及 PLC 端負責人
- PLC 閘道服務的原始碼位置與部署方式
- 現場 `C:\ITRIinit` 與 MongoDB 的備份
- `GroupUpTeam` NuGet 套件的讀取權限申請方式
- QuickGEM / QuickSECS 授權
