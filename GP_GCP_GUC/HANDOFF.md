# HANDOFF — GP_GCP_GUC 交接文件

更新日期:2026-12-28|分支:`GCP-712A+GDFUV4-26060033-KCC`|基準 commit:`dc08e6e`

系統介紹、建置與點位表請看 [README.md](README.md)。本文件只寫目前狀態、風險與待辦。

> 內容整理自程式碼、設定檔與 git 紀錄,並未在實機或現場資料庫上驗證。標示「待確認」的項目需要由熟悉現場的人回答。

## 1. 目前狀態

- 本分支由 `GCP-712A+GDFUV4-26060033` 分出,SECS 套件改為 `GP_SECS_GEM.KCC` 2.0.7.1。兩個分支都尚未合併到 `master`。
- KCC 流程(批次、操作員呼叫、設備狀態、登入、配方、警報等級)已參考 GSPC-6 專案的作法加入。
- 只以自製的模擬主機測過,PLC 寫入以替身代替;**尚未接實際 PLC、KCC 模擬器或現場資料庫**。
- 分支名稱推測為機型 GCP-712A + GDFUV4、製令 26060033(待確認)。
- `OxyPlot.Wpf` 已由 2.1.2 升為 2.2.1。
- `Debug | x86` 可成功編譯(2.1.2 與 2.2.1 都試過,只有警告)。圖表畫面在 2.2.1 下是否正常尚未確認。

### 本分支改了什麼

| Commit | 作者 | 內容 |
|---|---|---|
| `4a1946f` | Hades Hsu | 烤箱溫控改為 12 段(原本只啟用 3 段):點位 D811 / D911、SVID 1011 / 1023、主頁改兩列顯示、隱藏板架資訊列 |
| `d7ac116` | Hades Hsu | 新增韓文介面與韓文警報說明 |
| `ddda668` | seansinyilai | S1F3 擴充格式、ASCII SVID 轉 U4、S6F11 客戶格式;修正 S7F4 重複回覆 |
| `d886960` | seansinyilai | Host 的 `STOP` 改為實際停止進板 |
| 本分支 | seansinyilai | 換成 KCC 套件、`EquipmentID` 改作 `EQPID`、配方與 EC 回覆改為解析欄位判斷;移除自製的 S1F3 / S6F11 轉換;加入 KCC 流程、Host 訊息視窗與定義檔自動補齊 |

`master` 之前的主要維護者是 yang00023。

## 2. 風險與已知問題

### 高:影響設備動作或 Host 對接

**2.1 Host 下 `LIGHT_OFF` 等燈控命令會收到成功,但設備不會動作**
`WARM_UP`、`LIGHT_ON`、`LIGHT_OFF` 的實作都被註解,只回 `Acknowledge`([GP_GCP_GUCClass.cs:472](GP_GCP_GUCClass.cs#L472))。Host 會誤以為燈已開啟或關閉。
→ 接上實際動作,或改回 `CantPerform`。

`STOP` 原本也有相同問題,已在 `d886960` 修正:現在會把 `M8700` 寫 0 停止進板。它只停止進板,不會停止輸送、加熱或 UV 燈,已在機內的板子預期會繼續走完(由 PLC 決定)。PLC 閘道的寫入沒有回傳結果,所以 `Acknowledge` 只代表已送出寫入,需在實機確認。

**2.2 批號數量可能不會遞減,也不會自動結批**
計數靠 `PanelIn` / `PanelOut`,它們只由夾板、讀碼等 PLC 訊號觸發,但 [ControlPoint.cs](Enum/GCP/ControlPoint.cs) 目前只剩 `M130`,其餘點位全部註解。照程式碼推論:

- 批號開始後會維持在生產中,`M8700` 不會因數量做完而關閉。
- 不會因做完而自動上報批次結束;要由 Host 下結束命令,或由操作員移除批號(此時上報的是中止或取消)。
- 批次事件中的已生產片數會是空白。
- 「生產紀錄」頁不會有新資料。

→ 待確認:這台設備是否本來就不需要板件追蹤?若需要,要向 PLC 端取得對應點位。

**2.3 批次事件的時機與內容**
- 批次開始事件在開放進板時送出,不是第一片實際進板時;要更準確需有板件訊號(2.2)。
- PLC 斷線時仍會接受批次資料與取消命令,其他批次命令回覆無法執行。
- Host 指定的配方不會自動下載到 PLC,由操作員先選好配方才能開始。是否改為自動切換,待與客戶確認。
- 判定為不良的個別產品無法由程式擋下。

原本以名稱尋找事件、找不到就丟例外的程式已移除,新增與移除批號不再依賴資料庫 `Main` 站的事件定義。移除尚未開始的批號時,也不會再誤把它啟動。

**2.4 repo 內的配方範本與程式不相容**
[DefineProcessProgram.txt](Document/ITRIinit/EqpInitData/DefineProcessProgram.txt) 仍是舊格式:只有 1 個 CCODE、3 段溫控,參數名稱是 `GCP1_…`,與程式的 `GCP_TempController1_SV`、`GUCF_UVController1_PowerOn` 等名稱對不上。直接使用會造成:

- 選配方時沒有任何參數寫入 PLC,**卻仍回報成功**。
- Host 下載配方一律被拒,因為 [PPManager.cs:123](ViewModel/PPManager.cs#L123) 要求正好 12 個 CCODE。

改成 12 段後,若每個參數一個 CCODE,共需 22 個(12 溫控 + 步進時間 + 8 個 UV + 輸送速度),這個 `12` 也可能要跟著改。
→ 取得現場正在使用的檔案,更新 repo,並確認正確的 CCODE 數量。

**2.5 KCC 尚待確認或未完成**

- **警報輕重名單是依說明文字推定**([EqpAlarm.csv](Document/ITRIinit/EqpInitData/EqpAlarm.csv) 的 `ALCD` 欄),需要設備端與客戶確認;它也決定故障時上報哪一筆原因。
- 板件進出、BCR、孔檢、製程資料上報尚未實作,需先確認 PLC 訊號。
- 移動載具、由 Host 切換模式或狀態做不到,目前回覆無法執行。保養與換料沒有操作按鈕。
- 部分 SV 送給 Host 的名稱已縮短(編號不變),請提供客戶新的清單。
- 配方範本的 CCODE 名稱 `TempController` 超過 KCC 長度上限,Host 要用代號 `101`。
- PLC 程式中仍會送事件 `502`–`507`,設定檔沒有定義;這是原有程式,未更動。
- `C:\ITRIinit\Log` 每次啟動會提醒批次事件少一個產品清單欄位,這是刻意不送,可忽略。

### 中

**2.6 換 KCC 套件後的注意事項**
- **S1F3 不再檢查設備 ID**:Host 送來的 ID 與本機不同時,套件仍會回覆資料(舊版回 `S9F7`)。是否需要拒絕,待與客戶確認。
- **MongoDB 驅動由 2.20 升為 3.5**:本機 MongoDB 8.2 可讀取;現場的伺服器版本與既有資料尚未驗證。
- 套件會自動刪除超過 30 天的 HSMS 與 ITRI 紀錄,需要保留請先備份。
- 套件與規格屬客戶機密,只能放在公司內部來源;推送本分支前先確認 repo 已改為私有。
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
換套件後已沒有 32 位元 COM 的限制,但只測過 x86。安裝專案打包的是目前選取的組態,**產生安裝檔前仍要先切到 x86**。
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
- [ ] 比對現場的配方範本(2.4)
- [ ] 實機測試批次開始、暫停、繼續、結束、中止、取消,以及操作員呼叫等級 2、3(確認 `M8700` 與蜂鳴)
- [ ] 確認 PLC 製程狀態與上報的設備狀態相符
- [ ] 請設備端與客戶確認警報輕重名單(2.5)
- [ ] 第一次啟動後檢查 `C:\ITRIinit\EqpInitData` 補上的內容與 `.bak-*` 備份
- [ ] 確認是否需要板件追蹤(2.2)
- [ ] 用 KCC 模擬器或客戶 Host 實測收發,並確認設備 ID 不符時的處理方式(2.6)
- [ ] 在現場設定 MongoDB 的 `EquipmentID`(即 KCC 的 `EQPID`)
- [ ] 確認並補上其餘 KCC 項目(2.3、2.5)
- [ ] 以現場資料庫備份測試新的 MongoDB 驅動
- [ ] 實機確認第 12 段溫控 D811 / D911 的讀寫
- [ ] 請韓文使用者校對介面與警報文字
- [ ] 確認 OxyPlot 2.2.1 的溫度曲線正常;若異常則還原為 2.1.2
- [ ] 更新版本號,以 x86 重新產生安裝檔,並確認包含 `GPSecsGem.Core.dll`

> 目前 `GP_GCP_GUCInstall\Debug` 內的 `.msi` 產生於 12/28 09:59,早於 OxyPlot 升版與換套件;請勿直接當作出貨版本。

**之後**

- [ ] 決定 KCC 分支與 `master` 的關係;KCC 套件不適用其他客戶
- [ ] 移除寫死的密碼,人員密碼改為雜湊儲存

## 4. 常見修改怎麼做

**調整溫控段數**(可參考 `4a1946f` 的差異)

1. [TempControllers.cs](Enum/TempControllers.cs) 新增列舉值
2. [StaticClass.cs](StaticClass/StaticClass.cs) 加上 SV / PV 的 PLC 位址
3. [GCPPLC.cs:424](ViewModel/GCPPLC.cs#L424) 的迴圈上限
4. `Document/GCP.bson` 與 `EqpSV.csv` 加上 SVID
5. [LanguagesControl.cs](ConstClass/LanguagesControl.cs) 各語系字串
6. 配方範本與 CCODE 數量檢查(見 2.4,`4a1946f` 沒有改到這部分)

**新增 PLC 點位**:在 `Enum/` 對應的列舉加一個 `[PointInfo]` 成員。`Description` 不可重複,否則該站所有點位都不會註冊,而且只在偵錯輸出中提示。

**新增遠端命令**:在 `RemoteCommandControl`([GCPGUCSECS.cs:323](Class/GCPGUCSECS.cs#L323))加 `case`,再於 `GCPGUCClass` 建構子掛上處理函式。KCC 的命令改加在 [KccHost.cs](Class/KccHost.cs) 的 `Execute`。

**新增上報給 Host 的事件**:在 repo 的 `EqpEvent.csv` 加一列,第 4 欄填要帶的 DV 編號,缺少的 DV 加到 `EqpDV.csv`;程式啟動時會補到現場。

**修改 SV / 事件 / 警報定義**:現場實際生效的是 MongoDB,改 repo 的 `.bson` 不會影響已安裝的機台;可由「參數設定」頁修改或重新匯入。`BsonImport` 對既有資料是覆蓋還是新增,請先在測試環境確認。

## 5. 問題排查

| 現象 | 先看 |
|---|---|
| 程式一開就關閉或無法啟動 | MongoDB 是否執行、`C:\ITRIinit` 是否存在、是否為 x86 版 |
| 兩台 PLC 都顯示斷線 | PLC 閘道服務是否執行 |
| 只有一台斷線 | 該 PLC 的網路;點位是否有重複的 `Description` 或位址 |
| 選配方失敗 | 兩台 PLC 是否都連線、(Host 下達時)M130 是否為 `0`、佇列中是否還有批號;寫入後 5 秒會比對回讀值 |
| 選配方成功但參數沒變 | 配方參數名稱是否與點位 `Description` 一致(2.4) |
| Host 要求開始批次卻被拒 | 是否為佇列中的下一批、指定的配方是否已選好、PLC 是否連線、是否已有批號在生產 |
| Host 命令異常 | `C:\GP\RemoteCommand` 與 `C:\GP\Error` |
| Host 收到 S9F7 | 訊息結構是否符合 KCC 規格、ID 是否為數字;原因記在 `C:\ITRIinit\Log` |

## 6. 交接時需要補齊的資訊

以下無法從 repo 得知:

- 客戶名稱、出貨與驗收時程、Host 端窗口與 SECS 規格書版本
- PLC 程式版本與點位表,以及 PLC 端負責人
- PLC 閘道服務的原始碼位置與部署方式
- 現場 `C:\ITRIinit` 與 MongoDB 的備份
- `GroupUpTeam` NuGet 套件的讀取權限申請方式
- KCC 套件與規格的窗口
