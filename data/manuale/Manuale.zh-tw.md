# YA-CONTEST - 使用手冊

## 1. YA-CONTEST 簡介

YA-CONTEST（"Yet Another CONTEST logger"）是由 IC8TEM 編寫的 HF 和 VHF 業餘無線電競賽日誌軟體。它執行於 Windows（從 Windows 7 SP1 到 Windows 11）、Linux 和 macOS，使用 C#、.NET 8 和 Avalonia 編寫。它是自由軟體，採用 GNU General Public License v3.0 或更高版本。

程式**只有一個視窗**，會自動適應螢幕：從 1024×768 的筆記型電腦到 1920×1080 及以上的顯示器。視窗中包括日誌、呼號欄和交換資訊、F1–F12 巨集、部分呼號檢查、得分、叢集、地圖、RTTY 和 CW 的接收文字及其瀑布圖，以及 WAE 中的 QTC 面板。

功能概覽：

| 部分 | 內容 |
|---|---|
| 競賽 | `data/contests/` 中有 303 個競賽定義（CQ WW、WPX、ARRL、IARU、ARI DX、IOTA、帶 QTC 的 WAE、RTTY 競賽、IARU 和 ARI 的 VHF 競賽、QSO Party…）；也可匯入 N1MM 的 UDC 定義 |
| 得分 | 即時計算：重複、乘數、呼號在各波段的狀態、距離和方位角、速率、ODX |
| 輸入 | 與 N1MM 相同的 Enter ESM，或 CT/QARTest 方式；部分呼號檢查（Master.dta、MASTER.SCP）、N+1、呼號歷史、網格座標、記錄前檢查交換資訊 |
| 電台 | 透過 Hamlib 的 CAT（帶內部橋接的 COM/USB 連線埠，或 rigctld），帶 LAN 音訊的 Icom 和 Kenwood TS-890/TS-990 網路電台，PTT，TUNE |
| CW | WinKeyer、DTR/RTS 線、音訊音調或經 CAT 的 CW；帶水平瀑布圖的 CW 解碼器和 DeepCW；CW 鍵盤 |
| RTTY | 使用 IonoTTY 引擎接收（解碼器 A、B 和 C = DeepRTTY），類似 MMTTY 的垂直瀑布圖，AFC，ATC，單音靜音，Repeat Match；AFSK 或 FSK 發射 |
| SSB | 按 WavPTT 方式處理的 WAV 語音訊息（音量、濾波器、壓縮器），逐字母拼合的語音，TCI |
| 周邊裝置 | 放大器（Italab、ACOM、SPE、Elecraft、PowerGenius XL），天線旋轉器（Hamlib、GS-232、SPID、EasyComm、Prosistel、DCU-1、UDP） |
| 網路 | 帶 Skimmer 的 telnet 叢集，與 N1MM 相同的 UDP，WSJT-X/JTDX/MSHV，線上得分，Club Log，QRZ.com，帶互鎖的多人操作 |
| 匯出 | Cabrillo 3、ADIF、EDI（每個波段一個檔案）、CSV、QSL 標籤、彙總；匯入 Cabrillo 和 ADIF |
| 日誌安全 | 每個 QSO 立即寫入磁碟，復原，備份到資料夾 |

**主要致謝。** RTTY 引擎：OK2ZAW 的 IonoTTY（GPL-3）。解碼器 C：e04 的 DeepRTTY。CW 解碼器：IZ0JNY 的 CWKey（GPL-3），與 IC8TEM 共同開發；e04 的 DeepCW（MIT），使用 ONNX Runtime。CAT 和旋轉器：Hamlib（LGPL）。旋轉器協定和 CALL3 來自 IC8TEM 的 YA-ROT。Icom 網路連線：移植自 wfview。國家/實體：AD1C 的 cty.dat。CQ 和 ITU 分區邊界：HB9HIL（MIT）。介面：Avalonia；字型 Inter 和 Roboto Mono。靈感來源：QARTest（IK3QAR）、N1MM Logger+、CT（K1EA）。完整清單見第 19 章。

> ⚠ 注意: 競賽清單中標有 «da verificare»（待核實）的競賽規則，須在比賽前與官方規則核對。

## 2. 安裝與首次啟動

### 安裝套件

無需安裝 .NET：每個安裝套件都已包含所需的一切。

| 安裝套件 | 系統 | 說明 |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 位 | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 位 | 同一安裝套件的安裝程式 |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 位 | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 及以上，32 位 | .NET 6，含 Hamlib，**不含 DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 及以上 | 同一安裝套件的安裝程式 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 及以上，64 位 | .NET 6，含 Hamlib，**不含 DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 位 | Hamlib 來自 `libhamlib4` 套件 |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib 來自 `libhamlib4` 套件 |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib 來自 `libhamlib4` 套件, **不含 DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **不含 DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib 來自 Homebrew；應用未簽名 |

安裝套件位於 GitHub 專案的 *Releases* 頁面。

**Windows。** 使用 zip：解壓資料夾並執行 `YA-CONTEST.exe`。使用安裝程式：按頁面提示操作（義大利語、英語或西班牙語）；可以選擇是否建立桌面圖示。安裝程式會請求管理員許可權，或詢問是否只為當前使用者安裝。

**Linux。** 解壓後執行 `./YA-CONTEST`。控制電台需要 `libhamlib4` 套件；使用序列埠時，你的使用者必須屬於 `dialout` 群組。

**macOS。** 解壓即可；應用未簽名，因此首次開啟時系統會要求確認。Hamlib 用 Homebrew 安裝。 `.dmg` → YA-CONTEST.app → `/Applications`.

### 資料資料夾

設定、日誌和資料庫不儲存在程式資料夾中，而是儲存在設定檔資料夾中：

| 系統 | 設定檔資料夾 |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux 和 macOS | `~/.config/YA-CONTEST` |
| 可攜版 | 程式資料夾內的 `profilo` |

設定檔資料夾中包括：

| 檔案或資料夾 | 內容 |
|---|---|
| `impostazioni.json` | 全部設定 |
| `log` | 日誌（`.yalog`）和當天的解碼文字（`decodifica_AAAAMMGG.txt`） |
| `dati` | 資料庫：Master.dta、MASTER.SCP、呼號歷史、CALL3、VHF 檔案 |
| `voce` | 用於拼合語音的字母和數字錄音 |
| `WAV` | 語音訊息檔案 |
| `contest` | 匯入的競賽定義（UDC） |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | 下載的 cty.dat（優先於程式自帶的版本） |
| `regolamenti.json` | 最近一次規則檢查的結果 |

**可攜版。** 安裝套件中有 `portable.txt.esempio` 檔案。將其重新命名為 `portable.txt`：此後設定和日誌都儲存在程式旁邊的 `profilo` 資料夾中，例如放在 USB 隨身碟上。安裝程式不會複製 `portable.txt`。

### 首次啟動

1. 如果尚未設定呼號，會自動開啟 **Stazione**（電台資訊）視窗：填寫呼號和網格座標（第 15 章）。
2. **File › Nuovo contest…**（檔案 › 新增競賽…）：選擇競賽（第 4 章）。
3. **Impostazioni › Radio, keyer e audio…**（設定 › 電台、電鍵器和音訊…）：電台連線、PTT、CW、RTTY、音訊。
4. **Impostazioni › Rete…**（設定 › 網路…）：叢集、UDP、線上得分。
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**（設定 › 資料庫 › 下載最新的 cty.dat 和 MASTER.SCP）。
6. 話音模式：**Impostazioni › Macro e messaggi vocali…**（設定 › 巨集和語音訊息…）。

### 更新資料庫

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** 從 country-files.com（AD1C）下載 `cty.dat`，從 supercheckpartial.com 下載 `MASTER.SCP`。檔案儲存在設定檔資料夾中；程式會立即重新讀取並重新開啟競賽，從而重新計算國家/實體和得分。底部狀態列會顯示更新了哪些內容。

**程式更新。** 每次啟動時（15 秒後）以及之後每 6 小時，YA-CONTEST 在 GitHub 上檢查是否有更新的版本。預設情況下一切自動完成，且**絕不在競賽期間進行**：在背景下載新版本，檢查檔案與發布的檔案完全一致（GitHub 宣告的 SHA-256），在底部顯示一行提示，並在**你關閉程式時**安裝；下次開啟時就已經是新版本。日誌、設定和可攜設定檔都會保留。更新方式取決於你的安裝方式：

| 安裝方式 | 如何更新 |
|---|---|
| Windows 安裝程式 | 關閉時新的安裝程式靜默執行（如果當初為所有使用者安裝，Windows 會請求管理員許可權）。 |
| Linux 的 .deb 套件 | 與系統其他部分一樣透過 apt：套件會自動新增 YA-CONTEST 的簽名軟體源，因此更新透過**軟體更新器**或 `sudo apt update && sudo apt upgrade` 到來；如果系統開啟了自動更新（unattended-upgrades），也會自動安裝。此時程式只做提示。 |
| Linux: `.rpm`, Arch, Slackware | 由 rpm、Arch 或 Slackware 套件安裝：請從發行頁面下載新套件並覆蓋安裝。 |
| 可攜資料夾（Windows 的 zip、Linux 的 tar.gz、macOS 的 zip）, `.AppImage`, `YA-CONTEST.app` | 關閉時新套件複製覆蓋到資料夾上：你自己的檔案（設定檔、portable.txt）不會被改動。資料夾必須可寫；否則會打開發布頁面。 |

**Aiuto › Aggiornamenti del programma**（說明 › 程式更新）包括：**Controlla adesso**（立即檢查）；**Installa ora l'aggiornamento scaricato (e riapri)**（立即安裝已下載的更新並重新開啟）；**Controllo automatico all'avvio e ogni 6 ore**（啟動時及每 6 小時自動檢查）是／否；**Scarica da solo e installa alla chiusura**（自動下載並在關閉時安裝）是／否（選「否」時會彈出視窗詢問：**Installa ora e riapri**（立即安裝並重新開啟）、**Alla chiusura**（關閉時）、**Più tardi**（稍後）、**Salta questa versione**（跳過此版本））；**Anche le versioni di prova**（也包括測試版）是／否（選「否」時只接收正式版本）。

在 Linux 上用 apt 安裝（只需一次；之後更新會自動到來）：

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

或者從發布頁面下載 `ya-contest_<versione>_amd64.deb`，用 `sudo apt install ./ya-contest_<versione>_amd64.deb` 安裝：軟體源會自動新增。命令為 `ya-contest` 和 `ya-contest-vhf`，兩個條目都在應用程式選單中（業餘無線電）。要全部刪除：`sudo apt purge ya-contest`。

**內建資料庫。** 安裝套件已在程式的 `data/db` 資料夾中包含 `Master.dta`、`MasterVHF.dta`、`MASTER.SCP`、`vhf.csv`（VHF 網格座標）和 `vhfdb_eme_ghz.txt`（EME 和 GHz）：check partial、N+1 和網格座標立即可用。設定檔 `dati` 資料夾中的同名檔案會取代內建檔案。首次啟動時以及之後每 7 天，程式會自動下載最新的 `cty.dat` 和 `MASTER.SCP`（靜默進行；只有有新內容時才顯示訊息）。IARU 機器人的 VHF 網格座標不會自動下載，因為該網站不允許程式下載：在你把新檔案放入 `dati` 資料夾之前，一直使用內建副本。如果 check partial 找不到任何資料庫，面板中會出現附解決辦法的提示。

**Impostazioni › Banche dati › Apri cartella banche dati…**（設定 › 資料庫 › 開啟資料庫資料夾…）開啟 `dati` 資料夾。可以手動複製以下檔案：

| 檔案 | 用途 |
|---|---|
| `*.dta` (Master.dta) | 部分呼號檢查；檔名含 «VHF» 的作為 VHF 資料庫 |
| `*.scp` (MASTER.SCP) | 部分呼號檢查和 N+1；RTTY 解碼器 C 用它校正呼號 |
| `*history*.txt` | 呼號歷史：呼號已知的交換資訊。如果檔名以競賽代碼開頭（例如 `CQWWCW_history.txt`），則只對該競賽有效 |
| `CALL3*` | 呼號對應的網格座標（VHF） |
| `*VHF*.csv` | 呼號對應的網格座標（VHF） |
| `*EME*.txt` | EME 電台的網格座標 |
| `groups.json`, `dxcc_matches_one_iota.json` | IOTA 官方清單：群組名稱、編號檢查、建議編號（見下文） |

資料庫在啟動時於後台讀取；**Impostazioni › Banche dati › Ricarica le banche dati**（設定 › 資料庫 › 重新載入資料庫）不必重新啟動即可重新讀取。

**IOTA 清單。** iota-world.org 的官方檔案僅供個人非商業使用，因此不包含在安裝套件中，程式也不會自動下載。請自行從 iota-world.org 的 **Downloads** 頁面下載（**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**）：需要 `groups.json` 和 `dxcc_matches_one_iota.json`。把它們放入 `dati` 資料夾（**Elenco IOTA: apri la cartella dove metterlo…**，IOTA 清單：開啟存放的資料夾），然後重新載入資料庫。如果缺少這些檔案，開啟帶 IOTA 欄的競賽時會顯示一次警告和解決方法；程式仍可正常運作，只是沒有群組名稱，也不檢查編號。

## 3. 主視窗

從上到下：

| 區域 | 內容 |
|---|---|
| 選單列 | File、Modifica、Impostazioni、Aiuto（檔案、編輯、設定、說明）；右側為競賽名稱、呼號和 UTC 時鐘 |
| 電台條 | 頻率、模式按鈕、RUN/S&P、TUNE、電台狀態；右側為競賽波段 |
| 面板區 | 日誌、接收文字、QTC、部分呼號檢查、得分、叢集、地圖 |
| 輸入行 | 呼號、交換資訊欄、三行資訊；右側為 3 行 × 4 欄的 F1–F12 巨集 |
| 狀態列 | QSO、分數、乘數、QTC、ODX、速率；總分；放大器；右側為發射文字和訊息 |

### 電台條

- **頻率**，單位 kHz，從電台讀取。
- **模式按鈕**。按一下：切換到競賽允許的下一個模式；在 HF 上，即使競賽不包含 RTTY，也會經過 RTTY（會有提示說明 QSO 計 0 分）。右鍵：所有模式（CW、SSB、RTTY、PSK、FT8、FT4、FM）。規則不允許的模式會標註 «non previsto dal regolamento: QSO a 0 punti»（規則未規定：QSO 計 0 分）。
- **RUN / S&P**。按一下：在兩者間切換（也可用 Alt+U）。RUN 時按鈕為黃色。
- **TUNE**：用於調諧的載波（第 10 章）。調諧時按鈕變色並計秒。
- **− 28 WPM +**（僅限 CW，在 TUNE 旁邊）：用滑鼠改變 CW 速度，每按一下或滾動滾輪改變 1 WPM；PgUp / PgDn 每次 2。
- **電台站面板**（可選）：電台條下方的一行，僅在有旋轉器（第 10 章「旋轉器」）或使用 IP-TRX-CTRL 的遠端電台時顯示。
- **電台狀態**：電台名稱和連線狀態、異頻、RIT、電鍵器和 CW 速度、旋轉器方位角、RTTY 錯誤。
- **競賽波段**（右側，最多 10 個）。當前波段醒目顯示；對於正在輸入的呼號，其他波段用顏色標示：乘數、新的、重複（刪除線）。按一下某波段：QSY 到當前模式下該波段最後使用的頻率，否則到一個典型頻率。

### 狀態列

左側：`QSO`、`Punti`（分數）、`Molt.`（乘數）、`QTC`、`ODX`（VHF）、最近 10 個 QSO 的 `Rate`（速率）；然後是大字顯示的總分、放大器狀態，以及（開啟時）降噪 `NR 1,2 %`（所用 CPU；按一下 = 開/關）。右側：最近一次發射的文字（`TX: …`，話音時為 `▶ F1 …`）和程式訊息，訊息 8 秒後消失。

### 自動佈局

當 **Visualizza › Disposizione pannelli…**（檢視 › 面板佈局…）為 «automatica»（自動，預設）時，佈局取決於視窗寬度除以 Caratteri e dimensione（字型和大小）中所選的縮放比例：

| 寬度 | 佈局 |
|---|---|
| 小於 1200 px（緊湊） | 左側為頻段圖；其後為日誌，數字模式下其下方為接收文字；右側為索引標籤：Check、QTC、Punti、Mappa（檢查、QTC、得分、地圖） |
| 1200–1700 px（中等） | 左側為頻段圖；日誌、固定的 Check partial（部分呼號檢查）、索引標籤（Mappa、QTC、Punti） |
| 大於 1700 px（寬） | 左側為頻段圖；中間為日誌，其下方並排接收文字和 QTC；右側上方為 Check，下方為索引標籤（在使用地圖的 VHF 競賽中：右上方為大地圖，其下的索引標籤中為 Check 和 Punti） |

在 VHF 競賽中地圖為選用：**Visualizza › Mappa nei contest VHF: sì/no — cambia**（檢視 › VHF 競賽中的地圖：是／否 — 變更）（預設為是）。

欄與欄之間有分隔條，可用滑鼠拖曳來加寬或縮窄各欄（band map、日誌、check、分數/地圖）；所選寬度會依每種版面配置分別儲存。

**Testo ricevuto**（接收文字）面板只在數字模式（RTTY、PSK、FT8、FT4）和開啟解碼器的 CW 中出現。**QTC** 面板只在有 QTC 的競賽（WAE）中出現。在使用網格座標的競賽中，地圖為網格地圖。網格地圖可用滑鼠拖曳來移動；滾輪改變縮放（滑鼠下的點保持不動）；按兩下 = 重新以你的網格座標為中心。按一下某個圓點會顯示該 QSO 的詳細資料 15 秒：呼號、時間、波段、模式、發送和接收的交換資訊、公里數、分數和加分。地圖標題中有 **Etichette**（標籤）（有空間時顯示網格名稱）和 **Confini**（邊界）（海岸線和國界，分區地圖上也有）；所選內容會儲存。選擇 **Stati USA**（美國各州）顯示 50 個州（阿拉斯加和夏威夷在下方的框中）：已聯絡的州（根據收到的交換資訊）顯示為綠色，下方顯示數量。

**得分列。** 在電台列下方，用大字顯示：QSO、分數、乘數（如果競賽有）、QTC 和速率。在電台列中電台狀態旁邊：VHF 競賽顯示 **ODX**（呼號和公里數），得分顯示在列的右側；HF 顯示**得分**。日誌的最後一欄顯示新的乘數，在有加分的競賽中（IAC：新網格）還顯示該 QSO 獲得的加分（例如 «bonus +500 JN61»）。

**日誌行數。** 在日誌的某一列按右鍵會開啟該 QSO 的編輯視窗（確定儲存，取消保持原狀；無論哪種情況，分數都會從頭重新計算）。在日誌的空白處按右鍵會開啟選單，可選擇顯示幾列（全部、最近 5、10、15、20 列）。 **Visualizza › Righe del log: … — cambia**（檢視 › 日誌行數：… — 切換）依次在全部、最近 5、10、15、20 行之間切換。選擇數字後，日誌高度為相應行數，其餘空間留給接收文字和瀑布圖。

### 自訂分區佈局

在 **Visualizza › Disposizione pannelli…** 中勾選 **Personalizzata**（自訂），併為每個面板選擇分區：

| 分區 | 位置 |
|---|---|
| Sinistra（左） | 左欄 |
| Centro（中） | 中間上部 |
| Centro in basso（中下） | 中間下部 |
| Destra in alto（右上） | 右欄上方 |
| Destra in basso（右下） | 右欄下方 |
| Nascosto（隱藏） | 不顯示該面板 |

| 面板 | 預設分區 |
|---|---|
| Log（日誌） | Centro |
| Testo RTTY/CW（RTTY/CW 文字） | Centro in basso |
| QTC | Centro in basso |
| Check partial（部分呼號檢查） | Destra in alto |
| Punti（得分） | Destra in basso |
| Cluster（叢集） | Sinistra |
| Mappa（地圖） | Destra in basso |

同一分區中的多個面板會成為索引標籤。空分區會消失；沒有中間分區時，最後一欄佔用剩餘空間。分區之間的分隔條可用滑鼠拖動，尺寸在下次啟動時保留。**Ripristina le zone di serie**（恢復預設分區）恢復為上表。

> ℹ 說明: 如果把 QTC 設為 «Nascosto»（隱藏），在 WAE 中按 Ctrl+Z 會將其恢復到預設分區。

### 字型和大小

**Visualizza › Caratteri e dimensione…**（檢視 › 字型和大小…）：

| 選項 | 作用 |
|---|---|
| Interfaccia（介面） | 選單、面板、按鈕和視窗的字型。預設 Inter（內建，帶斜線的零）；也可選系統字型 |
| Spaziatura fissa（等寬） | 呼號、交換資訊欄、日誌、接收文字的字型。預設 Roboto Mono（內建，帶斜線的零） |
| Dimensione（大小） | 80、90、100、110、125、140、160 %：放大或縮小整個視窗，包括文字 |
| Anteprima（預覽） | 用等寬字型顯示的一行測試文字 |

介面字型在下次啟動後完全生效；大小和等寬字型立即生效（部分欄位在下次啟動後生效）。

**依視窗部分設定。** 在整體選項下方有一個表格，視窗的每個部分一列：日誌、Bandmap 和 cluster、Check partial、接收文字（RTTY/CW）、分數、QTC、地圖和輸入列（呼號、交換資訊欄位及其下方的資訊列；不包括 F1–F12 鍵）。為每一部分選擇**字型**（«come il resto»（與其他相同）= 整體字型）和以點為單位的**大小**，大小針對該部分的主要文字（例如 check partial 中的呼號或呼號欄位）；«auto» = 預設大小，寫在括號中。該部分的其餘內容（標題、表頭、欄位）按比例放大或縮小，包括 bandmap 中繪製的呼號和地圖上的文字。預覽顯示所選效果；**Ripristina**（重設）把一列恢復為 «come il resto / auto»，**Ripristina tutte le sezioni**（重設所有部分）全部恢復。所選內容在按 OK 後立即生效，無需重新啟動，並與整體大小（%）疊加。

**Tema**（Visualizza › Tema 選單，檢視 › 主題）從 NBMODES-IC8TEM 的六個主題中選擇一個：**Chiaro**（淺色）、**Notte**（夜間）、**Nero**（黑色）、**Pastello azzurro**（淡藍色）、**Malva**（錦葵紫）和 **Scia meteorica**（流星餘跡）（Notte、Nero 和 Scia meteorica 為深色），或在分隔線之後，選擇 YA-CONTEST 自己的三個主題之一，皆為深色，專為長時間操作設計：**Arancione**（橙色：暖棕色背景，控制項為橙色，警告為金黃色）、**Verde**（綠色：深綠色控制台，第二組乘數為萊姆綠）和 **Rosso**（紅色：近黑背景配紅色點綴，藍光很少：適合夜間）。在這三個主題中，狀態顏色仍清楚可辨：新呼號為淺藍色（Rosso 中為淡金色），新乘數為紅色，重複為加刪除線的灰色。圓點標示目前使用的主題；切換立即生效，不必重新啟動，band map、地圖和對話方塊也一併生效，並會儲存。預設主題為 Notte；原本使用舊深色主題的會得到 Notte，使用淺色主題的會得到 Chiaro。

### 面板

**日誌。** 欄：UTC、Banda（波段）、Modo（模式）、Nominativo（呼號，重複的帶 «(dupe)»）、Inviato（發出的交換資訊），然後每個接收欄位一欄（使用競賽的標籤），Pt（分數）和 Molt.（新乘數；一個 QSO 帶來多個時顯示 «×2»、«×3»）。按兩下某行：編輯該 QSO。Del：刪除所選 QSO。按一下日誌後直接輸入即可：字母、數字和 Enter 會回到呼號欄。

**部分呼號檢查。** 四組：MASTER.SCP/Master.dta 中包含你所輸入內容的呼號（完全相同的以顏色顯示），**N+1**（相差一個字元的呼號，按該模式的典型錯誤排序），**Nel log**（日誌中：呼號相似的最近 QSO；當前波段的為灰色），**Call history / locatore**（呼號歷史 / 網格座標）。按一下某呼號：填入呼號欄。

**依波段和模式的乘數**（**Visualizza › Moltiplicatori per banda e per modo…**（檢視 › 依波段和模式的乘數…）或 **Ctrl+M**）：一個視窗，每種乘數（國家/地區、分區、IOTA、省份…）一張表；每個已聯絡的值在你已聯絡過的波段和模式（CW、SSB、DIG）欄中打勾，底部為合計。每次 QSO 後自動更新；**Cerca**（搜尋）框用於篩選（例如 DL、14、EU-031）。每張表下方有摘要：已聯絡數與可能總數，以及集合已知時尚缺項目的清單（省份、美國州、分部及競賽的其他清單；CQ 分區 1–40 和 ITU 分區 1–90）；IOTA 在載入官方清單後依洲別計數（EU、AF、AS、NA、OC、SA、AN）。對於按波段計算的乘數（例如 SP DX RTTY 的 powiat，共 380 個代碼），每個波段還有一行，«20 m: lavorati 12 su 380, mancano 368»（已聯絡 380 個中的 12 個，還缺 368 個）：按一下即可開啟該波段所缺項目的清單。在地圖中，選項 **Isole IOTA**（IOTA 島嶼）在清單所有群組之上以橙色顯示已聯絡的群組。

**Andamento del rate**（速率走勢）（**Visualizza › Andamento del rate…**（檢視 › 速率走勢…）或 **Ctrl+R**）：一個在每個 QSO 之後自動更新的視窗（另外每 30 秒更新一次，因為即使沒有新 QSO，最近幾分鐘的速率也會變化）。重複不計。

- 頂部是以 QSO/小時為單位的速率：**ultimi 10 QSO**（最近 10 個 QSO）和 **ultimi 100 QSO**（最近 100 個 QSO）（與狀態列相同：QSO 數除以從其中最早一個到現在的時間）、**ultimi 60 minuti**（最近 60 分鐘）、**ultimi 10 minuti**（最近 10 分鐘），以及本次競賽的 **migliori 60 minuti**（最佳 60 分鐘）和 **migliori 10 minuti**（最佳 10 分鐘），並附上其結束時間。
- 上方的圖表：每個 UTC 小時的 QSO，依**波段**、依**模式**或依 **run / S&P** 劃分（選項 **Barre**（柱狀））。顏色固定，色覺不佳的人也能區分；超過八個波段或模式時，最後的歸入«其他»。滑鼠移到某個小時上會顯示詳情：QSO、分數、新乘數、按波段/模式的劃分、run 和 S&P、累計值，以及（如有）上一份日誌在同一小時的資料。
- 下方的圖表，使用相同的時間軸：累計的 **QSO**、**QSO 分數**或**得分**（選項 **Cumulato**（累計））。虛線以最近 60 分鐘的速率延續到競賽結束。
- **Confronta con**（與…比較）：日誌資料夾中同一競賽的日誌（通常是上一年的），或 **Altro file…**（其他檔案…）；以虛線顯示，從開始按小時對齊，顯示累計 QSO 或分數。**Togli**（移除）將其隱藏。
- **Per banda**（依波段）和 **Per modo**（依模式）表格：QSO、分數、新乘數、佔總數的比例以及最近一小時的 QSO。
- **Proiezione a fine contest**（競賽結束預測）：開始（第一個 QSO 所在的整點）和結束（根據規則規定的時長，如果定義中註明），平均速率和目前速率，以目前速率和平均速率在比賽結束時能達到多少 QSO，以及按目前乘數估算的得分（實際上乘數還會增加：這是保守估計）。
- **Obiettivo**（目標）：輸入 QSO 數或分數；視窗會顯示還差多少以及到結束需要多高的速率，並與目前速率比較。目標會儲存。

**得分。** 按波段的表格，含 QSO、分數和每種乘數一欄，然後是合計、總分、公式、（50 MHz 及以上）**Media pt**（平均分）（每個 QSO 的分數，依規則計算）和 **Media km**（平均公里）（真實的平均距離，不含乘數和加分）欄、重複數、最近 10 和 100 個 QSO 的速率以及持續時間。

**頻段圖和叢集。** 顯示當前波段最近 30 分鐘的報告（spot），顯示在可點按的頻率標尺上（第 11 章）。

**地圖。** 透過面板的下拉選單選擇三種檢視：**Locatori (VHF)**（網格）、**Zone CQ**（CQ 分區）、**Zone ITU**（ITU 分區）。初始檢視取決於競賽。

- 網格：已通聯的網格為綠色，250、500、750 和 1000 km 的圓，每個 QSO 一條線（最長的 ODX 為黃色），旋轉器扇區，正在查詢的電台顯示為紫色小方塊，底部顯示 ODX。需要在 Stazione（電台資訊）中填寫你的網格座標。
- 分區：世界地圖，已通聯的分區為綠色，當前呼號的分區為黃色；底部顯示 «zone lavorate: n/40»（已通聯分區，或 n/90）。

## 4. 開啟競賽與 Cabrillo 標頭

### 新增競賽

**File › Nuovo contest…**（檔案 › 新增競賽…）開啟競賽清單。在 **Cerca**（搜尋）框中輸入名稱或 Cabrillo 代碼的一部分。清單是一張表格，每個競賽一行：**Data**（日期，即下一次舉行的日期）、**Contest**（競賽）、**Cabrillo / titolo EDI**（Cabrillo / EDI 標題，即寫入日誌檔案的名稱）、**Modi**（模式）、**Bande**（波段）、**Ore**（時數）。按一下欄標題排序，再按一下反向；預設從今天起按日期排序，所選排序會儲存。以一般字體顯示的日期是已公布的日期；**≈** 表示根據競賽規則推算（例如「三月的第二個完整週末」），有待確認；斜體表示只知道月份的競賽（«giorno da fissare»，即日期待定），以及排在最後的、只知道往屆日期的競賽。滑鼠停在某一行上會顯示規則文字。右側可選擇範圍（**Tutti**（全部）、**HF**、**VHF / UHF / SHF**）和日期（**Tutte le date**（所有日期）、**Solo date accertate**（僅已確認的日期）、**Prossimi 30 giorni**（未來 30 天））。僅限其他國家電台參加的競賽，或從你的國家參加不得分的競賽，以**灰色**顯示，並在名稱旁註明原因（例如 «in classifica solo stazioni in Germania»，即僅德國電台參加排名；«da fuori W/VE non si fanno punti»，即 W/VE 以外不得分）；國家取自 **Stazione**（電台）中的呼號。這些競賽仍可選擇。

啟動時程式會重新開啟上次的競賽和日誌。如果開啟競賽時未指定日誌，檔案為 `CODICE_AAAA.yalog`。

**開始之前的基本資料。** 選好競賽並按 **Avanti**（下一步）（或按兩下）後，會開啟一個表單，填寫將寫入 Cabrillo 或 EDI 的資料：呼號、網格座標、分區、功率、天線、地址、本競賽交換資訊中用到的資料（省份、分部、IOTA、會員編號）、波段和模式、姓名、電子郵件、俱樂部、操作員、類別或 EDI 組別。其中已填好你上次在該競賽中使用的值，若沒有則為通用值；**Rimetti i dati di Impostazioni › Stazione**（還原 設定 › 電台資訊 中的資料）可還原為通用值。變更呼號（例如 EA8/IC8XYZ）後，分區會重新計算。將要建立的檔案名稱顯示在網格座標下方。**Apri il contest**（開啟競賽）建立日誌；按 **Annulla**（取消）則保持原來的競賽開啟。

**File › Apri log…**（檔案 › 開啟日誌…）開啟既有的 `.yalog` 日誌：競賽、呼號、網格座標和類別都會恢復為製作該日誌時的內容，因為它們寫在日誌裡。

開啟競賽時：

- 如果當前模式不在競賽模式中，切換到競賽的第一個模式；
- 如果當前波段不屬於競賽，切換到競賽的某個波段；
- 交換資訊欄和日誌欄按規則設定；
- 標頭資料和類別恢復為該競賽儲存的值。

### 日誌檔案

`.yalog` 日誌是隻追加的文字檔案：每次輸入、修改、刪除和 QTC 都作為一行立即寫入磁碟。檔案名稱為 `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`，例如 `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog`（「/」變為「-」）：同一競賽的兩個日誌，一個在家操作、一個攜帶式運作，從檔名就能區分。如果在日誌開啟時更正呼號或網格座標，檔案名稱也會隨之改變（多人操作時除外）。第一行是日誌的基本資料。用以前版本製作的日誌保留原來的名稱，並在你第一次開啟時寫入這些資料。即使電腦斷電，最多隻丟失正在進行的 QSO；崩潰後寫了一半的行在重新讀取時會被跳過。**File › Apri cartella dei log**（檔案 › 開啟日誌資料夾）開啟該資料夾。

### 本競賽的資料和類別

**Impostazioni › Dati e categoria di questo contest…**（設定 › 本競賽的資料和類別…）包含 Cabrillo、EDI 和線上得分的標頭。最上方是 **Stazione in questo contest**（本競賽中的電台）：只在本競賽中使用的呼號和網格座標（預設為 **Impostazioni › Stazione**（設定 › 電台資訊）中的通用值；例如特殊呼號或攜帶式運作時的網格座標）。在電台列中，頻率之前顯示目前開啟競賽的呼號和網格座標。這些資料與新增競賽前開啟的表單相同，並且**屬於目前開啟的日誌**：變更它們不會影響其他日誌。與通用值相同的項目，會在你變更 **Impostazioni › Stazione** 時隨之改變。

| 選項 | 作用 |
|---|---|
| Nome, Email, Club（姓名、電子郵件、俱樂部） | 日誌標頭 |
| Operatori (multi-op)（操作員，多人操作） | 操作員的呼號 |
| Operatore（操作員） | SINGLE-OP、MULTI-OP、CHECKLOG |
| Assistenza（輔助） | NON-ASSISTED、ASSISTED（如使用叢集、RBN 或 Skimmer） |
| Banda（波段） | ALL 或單一波段（也可為 VHF/UHF/SHF，例如 20M、2M、432） |
| Potenza（功率） | HIGH、LOW、QRP（限制見規則） |
| Modo（模式） | MIXED、CW、SSB、RTTY、DIGI、FM；在單一模式的競賽中始終以競賽模式為準 |
| Trasmettitori（發射機） | ONE（多人單機）、TWO（多人雙機）、LIMITED、UNLIMITED（多人多機）、SWL |
| Stazione（電台） | FIXED、PORTABLE、MOBILE、ROVER、ROVER-LIMITED、ROVER-UNLIMITED、EXPEDITION、HQ、SCHOOL、EXPLORER |
| Overlay（附加組別） | —、CLASSIC、ROOKIE、YOUTH、TB-WIRES、NOVICE-TECH、OVER-50 |
| Tempo（時間） | —、6-HOURS、8-HOURS、12-HOURS、24-HOURS（僅當規則有規定時） |

類別還用於多人操作時選擇發射規則（第 12 章）。使用 **CLASSIC** 附加類別（CQ WW 和 CQ WPX）時，程式會在正常得分旁自動計算 Classic 得分（第 5 章，*活動時間和休息*）；類別中沒有 CLASSIC 一詞則不計算。Cabrillo 中寫入你所選的類別。在 IOTA 中，已儲存的 DXPEDITION 一詞會保留。

**電台日誌。** **File › Log di stazione**（檔案 › 電台日誌）開啟競賽之外日常使用的日誌：只有一個檔案 `STATION_log.yalog`，永不結束。它沒有得分、乘數，也沒有重複。可輸入呼號、訊號報告、姓名、QTH 和備註；輸入欄下方顯示 «Mai collegato»（從未通聯），或你與該電台通聯過幾次、在什麼時候。

**File › Copia questo contest nel log di stazione**（檔案 › 將本競賽複製到電台日誌）加入目前競賽的 QSO，並跳過已有的 QSO。

## 5. 輸入 QSO

### 呼號欄和交換資訊

輸入呼號：全部自動轉為大寫。輸入 3 個字元後，輸入欄下方出現三行：

1. 國家/實體、大洲、CQ 分區、距離（km）和方位角；
2. **DOPPIO su questa banda**（本波段重複，灰色），或 **Nuovo moltiplicatore: …**（新乘數），或 **Nuovo · n punti**（新 · n 分）。呼號的顏色與 N1MM 相同：值至少兩個不同乘數時（例如 CQ 分區和國家）為**綠色**，值一個時為**紅色**，重複時加刪除線；
3. 啟用 QRZ.com 時，顯示姓名、城市、網格座標、QSL 管理員和 LoTW（第 13 章）。

交換資訊欄隨競賽而變；如果規則有規定，也隨呼號而變（例如 W/VE 或 DX）。在輸入列中，呼號之後先是你發送的內容：**RST tx**（可以修改，例如在 CW/SSB 混合 QSO 中），以及競賽需要時以粗體顯示的**序號**和其他發送資料；然後是你接收的內容（**RST rx**、序號、網格座標、乘數）。RST 欄自動填入 599（話音為 59），並隨模式切換而變化：從 CW 切換到 SSB 時 599 變為 59，反之亦然（你自己寫的、不是 59/599 的報告會保留）。CQ 和 ITU 分區欄根據 cty.dat 填寫；如果你修改了分區，將保留你的值。呼號歷史會用已知的交換資訊填充空欄。程式建議的值（呼號歷史、分區、IOTA、網格定位）會以**灰色斜體**顯示，直到你在欄位中用空白鍵、Tab 或 Enter 確認，或重新輸入：這樣就能分辨你聽到的內容和程式預期的內容。記錄不會被阻止；如果你更改呼號，未確認的值會更新或移除。

**在欄位間移動。** Space 或 Tab：下一欄；向前移動時跳過已填寫的 RST 欄。Shift+Tab：上一欄。

**縮寫數字。** 開啟 **Numeri abbreviati**（縮寫數字，預設開啟，第 15 章）時，在序號中可以輸入 N = 9、T 或 O = 0、A = 1：«1TN» 在輸入時即變為 109。日誌中記錄的是數字。

### Enter：ESM 或 CT/QARTest 方式

在 **Impostazioni › Radio, keyer e audio… › Tasto Invio**（設定 › 電台、電鍵器和音訊… › Enter 鍵）中選擇。預設為 ESM。

操作時開關此功能，可用 RUN 旁的 **ESM** 按鈕：綠色 = 開啟。ESM 開啟時，下一次按 Enter 將傳送的 F 按鈕帶有外框。適用於 CW、RTTY 和話音。

**ESM（與 N1MM 相同）**，RUN 時：

| 情況 | Enter 的動作 |
|---|---|
| 呼號欄為空 | F1（CQ） |
| 呼號重複 | F6（QSO B4） |
| 交換資訊不完整 | F5 + F2（對方呼號和交換資訊），焦點移到下一欄 |
| 你已回覆該呼號，游標停在仍空白的交換資訊欄 | F8（AGN）：請求重發 |
| 交換資訊完整 | F3（TU）並記錄 QSO |
| 交換資訊完整，但你在回覆之後改過呼號 | F5 + F3（正確的呼號和 TU）並記錄 QSO |

S&P 時：

| 情況 | Enter 的動作 |
|---|---|
| 呼號欄為空 | 無動作 |
| 交換資訊不完整 | F4（我的呼號），焦點移到下一欄 |
| 交換資訊完整 | F2（交換資訊）並記錄 |

話音模式下，F5 + F2 是兩條語音訊息，在 PTT 按下的狀態下連續發出。

**CT/QARTest 方式**：交換資訊完整時，Enter 記錄 QSO；Ins = 對方呼號和交換資訊；+ = F3（TU）並記錄。

**Ins** 鍵在 ESM 方式下也傳送«對方呼號 + 交換資訊»。

### 記錄前的檢查

記錄之前，程式會檢查各欄：

| 欄位 | 檢查 |
|---|---|
| 網格座標 | 6 個字元（或 8 個；規則允許時 4 個），且有效 |
| 4 字元網格 | 有效（例如 JN61） |
| 序號 | 只能是數字，最多 5 位 |
| CQ 分區 | 1–40 |
| ITU 分區 | 1–90 |
| 帶清單的欄位 | 值在允許的清單中（省、州、分部…） |

在 UBA 競賽（UBA DX、PSK63、Spring、ON Contest）中，**不在清單中的 UBA 分區**不會阻止記錄：QSO 按輸入內容記錄，輸入欄下方顯示 «⚠ sezione … non in elenco — accettata come scritta»（分區 … 不在清單中——按輸入接受）；該 QSO 也會列入待複查的 QSO（File › Verifica del regolamento）。«XXX»（非會員）在清單中：沒有警告，但在 UBA DX 中不算乘數。比利時特殊呼號（OR、OS、OQ、OP0…）按單獨字首計算，演算法與 WPX 相同（OR50UBA → OR50，OS0S → OS0）。

如果某欄不合格，QSO 不會被記錄：訊息說明問題所在，焦點移到該欄。**Ctrl+Enter** 強制記錄。

另外還有**軟警告**，針對日誌稽核中最常見的錯誤：

- 呼號不在資料庫中，但有相似的呼號（«forse …»，即「也許是…」）；
- 網格座標與該呼號已知的不同（VHF 競賽除外；VHF 見下文）；
- 序號遠高於最近兩小時內收到的序號（至少需要 10 個 QSO）。

- IOTA：編號不在清單中、與呼號屬於不同的 DXCC 國家/地區，或與該呼號已知的編號不同（來自日誌、call history、叢集 spot 或國家/地區）。

第一次按 Enter 時出現警告（黃色，帶 «Invio di nuovo per registrare»，即「再按 Enter 記錄」）；第二次按 Enter 時記錄 QSO。

**VHF 競賽：確認網格座標。** 在交換網格座標的競賽中（50 MHz 及以上），如果收到的網格座標與本日誌中同一電台上一個 QSO、call history 或資料庫（MasterVHF.dta、CALL3、EME/GHz、vhf.csv）中的不一致，記錄前會彈出一個小問題，例如 «JN61FW atteso (call history): registro JN61FX?»（預期為 JN61FW（call history）：記錄 JN61FX 嗎？）。**Enter** = 是，QSO 以輸入的網格座標記錄；**Esc** = 否，返回網格座標欄進行改正。如果該電台已知位於多個方格，而輸入的網格座標是其中之一，則不詢問。異常距離在通聯過程中不提示，只在規則檢查中提示。

### IOTA：群組名稱與另一模式下的乘數

在帶 IOTA 欄的競賽中（RSGB IOTA）：

- 當該欄有編號時，各欄下方第一列顯示 **riferimento · nome del gruppo**（編號 · 群組名稱）（例如 «EU-017 · Eolie (Aeolian) Islands»）；需要 `dati` 資料夾中有 IOTA 清單（第 2 章）；
- 輸入呼號後，空的 IOTA 欄會自動填入預期編號：先取競賽日誌中的，然後是 call history，再是評論中帶編號的最近一筆叢集 spot，最後是 DXCC 國家/地區（如果它只對應一個 IOTA 群組，例如 G = EU-005）。如果你修改了它，則保留你的；
- 黃色為警告：編號不存在、屬於其他 DXCC 國家/地區、與預期不同；
- 在同一乘數依波段**和依模式**計算的競賽中（IOTA：CW 和 SSB），如果該編號已在一種模式下聯絡而另一種沒有，會顯示例如 «IOTA EU-005 lavorata in CW su 20 m, manca in SSB»（IOTA EU-005 已在 20 m CW 聯絡，SSB 尚缺）：這正是請求 QSY 到話音的時機，或在對方轉到 SSB 時記得此事。

### 呼號欄中的命令

輸入後按 Enter：

| 輸入 | 結果 |
|---|---|
| 以 kHz 表示的頻率（例如 `14025.3`） | QSY 到該頻率 |
| 小於 1000 的頻率（例如 `025.3`） | 在同一波段內 QSY：保留當前的 MHz 部分 |
| `CW`、`SSB`、`USB`、`LSB`、`RTTY`、`FT8`、`FT4`、`PSK` | 切換模式 |

### 重複、乘數和得分

每次 QSO、修改或刪除後，得分都會自動重新計算。重複的 QSO 以 «(dupe)» 留在日誌中，計 0 分。

**CQ WW 中的 /MM 電台（CW、SSB 和 RTTY）。** 海上移動電台沒有國家：只算分區乘數，從不算國家，也沒有警告。分區就是你收到的分區（不建議使用本地呼號的分區，也不與 cty.dat 比較）；分數按該分區所在的大洲計算（I2XYZ/MM 在第 15 區，對義大利人算 1 分，而不是像同一國家那樣算 0 分）。跨兩個大洲的分區（20、28、40）以及沒有分區的 /MM 算作其他大洲。在 WPX 中 /MM 不改變字首。發出的序號是已發出的最大值 + 1，因此刪除後也不會重複。序號是全程連續還是每個波段從 001 開始，由競賽規則決定（IARU R1 VHF/UHF/µW 以及幾乎所有按公里計分的 VHF 競賽：按波段；Field Day di Ferragosto：全程連續）：可在 **Impostazioni › Dati e categoria di questo contest**（設定 › 本競賽的資料和類別）的«Progressivo»（序號）一行中檢視。

### 修改日誌

| 操作 | 方法 |
|---|---|
| 修改 QSO | 按兩下該行，或 **Modifica › Modifica QSO selezionato (o l'ultimo)**（編輯 › 修改所選 QSO（或最後一筆）） |
| 刪除 QSO | 在該行按 Del，或 **Modifica › Cancella QSO selezionato**（編輯 › 刪除所選 QSO） |
| 復原最後一次修改 | **Ctrl+Shift+Z**，或 **Modifica › Annulla ultima modifica al log**（編輯 › 復原對日誌的最後修改） |
| 清空輸入行 | **Alt+W** |

**Modifica QSO**（修改 QSO）視窗：

| 選項 | 作用 |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss)（UTC 時間） | QSO 時間 |
| Frequenza (kHz)（頻率） | 波段根據頻率重新計算 |
| Modo（模式） | QSO 的模式 |
| Nominativo（呼號） | |
| Ricevuto: RST, Ricevuto: Locatore, …（收到：RST、收到：網格座標、…） | 競賽交換資訊的每一項各一個框（如同 ADIF 的獨立欄位：RST_RCVD、SRX、GRIDSQUARE…）；如果 QSO 有多餘的值，會出現 **Ricevuto: altro**（收到：其他） |
| RST inviato（發送的 RST） | 如果修改它而不改動發送的交換資訊，交換資訊也會隨之更新（ADIF 中的 RST_SENT） |
| Progressivo inviato（發出的序號） | 如果修改了號碼而未改動發出的交換資訊，交換資訊也會隨之更新 |
| Scambio inviato（發出的交換資訊） | 與 Cabrillo 中的格式相同（例如 599 015） |

修改在副本上進行：只有按 OK 後日志中的 QSO 才會改變。復原對日誌開啟以來的輸入、修改和刪除有效。**Non contare (X-QSO)**（不計入）：編輯視窗中的核取方塊（在該列按右鍵）或 Modifica 選單中的項目，會把 QSO 保留在日誌中，計 0 分且不計乘數；該列顯示 «(non conta)»，在 Cabrillo 中輸出為 `X-QSO:`，這樣對方電台就不會變成「不在日誌中」。該電台可以再次通聯。匯入的 Cabrillo 中的 `X-QSO:` 列也不計入。EDI 檔案沒有 X-QSO，QSO 以 0 分輸出。

### 活動時間和休息（Ctrl+O）

許多規則限制單人操作員的活動時間：CQ WPX 48 小時中 36 小時，WAE 48 中 36，ARRL 10 m 48 中 36，Sweepstakes 30 中 24（所有電台），ARRL RTTY Roundup 30 中 24 且最多兩次休息，NAQP 12 中 10，IOTA 12 小時類別 24 中 12，CQ WW 和 WPX «Classic» 48 中 24，VHF «6 小時» 最多分兩個時段。CQ WW、ARRL DX 和 IARU HF 沒有限制。**Visualizza › Ore di attività e pause**（檢視 › 活動時間和休息）（Ctrl+O）針對在 *Dati e categoria di questo contest*（本競賽的資料和類別）中選擇的類別顯示：

- 規則：最長時間、最短休息、最多休息次數或時段數、10 分鐘規則以及多人類別每小時的換波段次數，並附規則出處（尚未確認的限制標為暫定）；
- 以大字顯示已用時間、剩餘時間（綠色，不足 30 分鐘時橙色，用完時紅色）、正在進行的休息，以及到結束前你還需要休息多久；
- 競賽時間線：活動為藍色，有效休息為綠色，過短的間隔（計為活動）為橙色，宣告的休息在條形上方，«現在»為紅色；
- 無 QSO 時段列表，標明哪些算作休息、哪些不算；
- 建議：如果不停地操作，時間會在何時用完，還剩幾次休息，到目前為止 QSO 最少的時段（最適合停下來）。

**如何計算。** 與日誌檢查程式的做法相同，每個至少有一個 QSO（或 WAE 中的一個 QTC）的分鐘都算活動；連續無 QSO 的分鐘只有達到最短時長才是有效休息，否則算作活動。因此兩個 QSO 之間要比最短時長多留一分鐘：要休息 60 分鐘，12:00 的 QSO 之後，下一個應在 13:01 或更晚（12:00 → 13:00 只留出 59 分鐘空閒）。第一個 QSO 之前和最後一個之後的時間算休息；在 Stew Perry 中，如果間隔短於 30 分鐘，這些分鐘也算活動。ARRL RTTY Roundup 中只計最長的兩次休息。如果超過限制，程式會告訴你從幾點開始、有多少 QSO 可能不被計入（許多規則只計算最初的若干小時）。這只是警告：你可以繼續記錄，多出的 QSO 仍保留在日誌和得分中（Sweepstakes 也一樣，30 小時中的 24 小時）：由 log checker 決定。

**Classic 得分。** 如果類別中有 CLASSIC 附加類別（CQ WW、CQ WPX），得分下方會顯示 «Classic (prime 24 h di attività)»（Classic，前 24 小時活動），給出僅前 24 小時活動的得分，按上文方法計算，休息至少 60 分鐘：規則規定，如果日誌超過 24 小時，只計前 24 小時。如果你已超過，這一行會說明從幾點起的 QSO 不計入 Classic；正常得分仍為整個日誌的得分。同一行也出現在彙總和規則檢查中。

**FT4 Field Day 12 小時組別。** 在「時間」中選擇 12-HOURS：程式會自動計入得分最多的 12 個 UTC 整點小時，即使不連續；分數旁會顯示例如「(12/20 h)」。

**宣告的休息。** «Inizio pausa»（開始休息）和 «Fine pausa»（結束休息）標記你正在進行的休息；«Aggiungi pausa…»（新增休息…）手動寫入一次休息（`gg/mm hh:mm - gg/mm hh:mm`，也可以只寫 `hh:mm - hh:mm`，分號後可加備註）。程式會告訴你它是否有效、是否過短或其中是否有 QSO。始終以日誌中無 QSO 的分鐘為準：宣告休息是為了跟蹤它。競賽的開始時間由規則和第一個 QSO 得出；用 «Cambia inizio…»（更改開始…）可以自行選擇。**測試 QSO。** 到了開始時間，如果日誌中有少量 QSO（最多 30 個）是在之前三小時內完成的，程式會詢問是否將其封存並從 001 重新開始；日誌的完整副本保留在日誌資料夾的 `.prova-….yalog` 檔案中。該視窗不會搶走焦點，因此你可以繼續輸入。如果規則沒有註明時間，只有在用 «Cambia inizio…» 選擇時間後才會出現這個問題。

**CQ Bande Basse Italia, 160 m.** 規則允許在 160 上自第一個 QSO 起最多 10 分鐘，然後暫停 10 分鐘；在其他波段的 QSO 會結束本時段。時鐘旁有倒數計時（「160 m：到 18:42 為止」或「160 m：暫停到 18:53」），結束前 2 分鐘發出提醒。暫停期間的 QSO 可以記錄，但程式會發出警告。收到的 MDXC 號碼填在第三個欄位：計 10 分（IQ 和 IY 計 20 分）。

當活動時間剩下 30 分鐘和 10 分鐘時，以及用完時，底部欄會出現警告（在同一視窗中關閉）。

**時鐘。** 啟動時程式向 NTP 伺服器（pool.ntp.org，然後 time.google.com）請求時間，如果電腦時鐘誤差超過 2 秒就發出警告並說明相差多少：應在競賽前於 Windows 中校正，因為 QSO 的時間來自電腦。程式不會更改電腦的時間。該檢查可在活動時間視窗中關閉或立即重做；如果沒有網路或 UDP 埠 123 被關閉，則什麼也不會發生。

### 規則檢查和待複查的 QSO

**File › Verifica del regolamento**（檔案 › 規則檢查）在提交前檢查日誌：類別、交換資訊中傳送的功率超過類別上限（W/VE 以外的 ARRL DX：«Potenza inviata 1000 W, categoria LOW (max 100 W)»）、不允許或在頻段外的 QSO、活動時間和休息、已宣告的 Classic 得分、多人類別中的 10 分鐘規則和波段切換、不遞增的序號、日誌的提交地址和時間。下方是 **QSO da rivedere**（待複查的 QSO）清單，每行一個並附原因：

- 不在 MASTER.SCP 中的呼號（對於 /P、/MM 等也查本地呼號）：如果只聯絡過一次，顯示 «unico, non in MASTER.SCP»（唯一，不在 MASTER.SCP 中），否則顯示次數；
- 未載入 MASTER.SCP 時，所有只出現一次的呼號；
- 與預期不同的 CQ 或 ITU 分區：來自 call history，或在只有一個分區的國家來自 cty.dat（美國、加拿大、亞洲俄羅斯、澳大利亞、巴西以及其他多分區國家只來自 call history）。CQ WW 的 /MM 不作比較。
- VHF 競賽：距離超過該波段和模式的合理上限，«spesso un locatore copiato male»（往往是網格座標抄錯）。話音和 CW 的上限：4 m 6000 km、2 m 2000、70 cm 1500、23 cm 1200、13 和 9 cm 1000、6 和 3 cm 900、24 GHz 600、毫米波 400–200；FT8/FT4 和流星散射（MSK144、JT6M、FSK441）略高（2 m：2500 和 2400 km）。6 m（Es、F2）不檢查。
- ARRL 160 m：ARRL/RAC 分區與呼號所在區域不符（例如 W1ABC 傳送 STX；KH6 = PAC，KL7 = AK，KP4 = PR 或 VI，VE3 = ONE/ONN/ONS/GH）。QSO 過程中同樣的警告顯示在輸入欄下方（«— accettata come scritta»，按輸入接受），QSO 照原樣記錄：在美國可以在自己區域之外操作，可攜的 «W1ABC/5» 算第 5 區。
- 清單外被接受的值（例如 UBA 競賽中的 «sezione QQQ non in elenco»，或不在官方清單中的 SP DX RTTY powiat）。
- 分區、省、社團分會、島嶼或網格座標與同一電台在其他 QSO 中傳送的不同：«Zona 04，其他 QSO 中為 05»；
- 只通聯過一次、且與另一個多次通聯的呼號幾乎相同的呼號：«與 K5ZD 相似，已通聯 3 次»。

**ARRL 10 m，混合交換資訊。** W/VE 和 XE（以及 KH6 和 KL7）傳送州或省，DX 電台傳送序號。如果 DX 傳送了代碼，或 W/VE/XE 傳送了數字，QSO 按輸入記錄，並在輸入欄下方顯示不阻止記錄的警告（«… — accettato come scritto»，按輸入接受）；規則檢查會給出這類 QSO 的數量。QSO 照常得分；用數字代替州不給乘數，而 DX 的乘數無論如何都來自呼號。

**雙擊**一行開啟 **Modifica QSO**（修改 QSO）；確定後清單更新。正確的呼號保持不變：清單用於重新核對，不會刪除任何內容。

在 WAE 中，接下來是 **QTC da rivedere**（待複查的 QTC）清單，每組一行：時間在競賽期間之外；收到的某行中的呼號不在 MASTER.SCP 中（如已載入）；組不完整（行數少於 «n/m» 中宣告的）或某行缺少時間、呼號或編號；自己發出的組編號跳號、重複或倒退，以及同一電台的組被接收兩次；與同一電台的 QTC 超過 10 個；QSO 被報告給該電台自己；QTC 方向不被允許（EU-EU，或 CW/SSB 中的 DX-DX）。

## 6. F1–F12 巨集

F1–F12 鍵（或輸入行右側的按鈕）傳送當前模式的巨集：CW、RTTY（也包括 PSK 和其他數字模式），或在 SSB、FM 和 AM 中傳送語音訊息。按鈕上顯示巨集的標籤。

**按右鍵按鈕**：開啟 **Macro e messaggi vocali**（巨集和語音訊息），並直接定位到該鍵和該模式的欄位。

### 預設巨集

| 鍵 | CW | RTTY | SSB（標籤） |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio（交換資訊） |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call（我的呼號） |
| F5 | `!` | `!` | Suo call（對方呼號） |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### 變數

| 變數 | 替換為 |
|---|---|
| `*` 或 `{MYCALL}` | 你的呼號 |
| `!` 或 `{CALL}` | 呼號欄中的呼號 |
| `#` 或 `{NR}` | 要發出的序號（3 位） |
| `{EXCH}` | 按競賽規則要發出的交換資訊 |
| `{LOC}` | 你的網格座標 |
| `{WIPE}` | 不發射：清空輸入行 |
| `{SPOT}` | 不發射：將呼號欄中的呼號以當前頻率報告到叢集 |
| `{LOG}` | 在訊息之後記錄 QSO，適用於 CW、RTTY 和話音。交換資訊不完整時不發射並提示；呼號欄空白時只傳送訊息 |
| `<` 和 `>`（僅 CW） | 從該處起速度 +2 或 −2 WPM；訊息結束時恢復原速度 |
| `{CR}`（僅 RTTY） | 在該處換行 |

在 CW 中 599 總是變為 5NN；序號中的 0 和 9 按 **Numeri tagliati in CW**（CW 縮寫數字）的設定縮寫（第 15 章）。分區和其他欄位始終用數字傳送：CQ WW 中傳送 «5NN 15»，即使該 QSO 的序號與分區號相同也是如此。在 W/VE 以外參加 ARRL DX 時，功率完全按你在電台資料的 *Potenza (W)*（功率（W））中填寫的內容傳送（«5NN 100»、«5NN 1000»）：不會自動變成 1K 或 KW，也不縮寫數字；如果你更喜歡 «KW» 或 «1TT»，請寫在巨集裡。

原廠巨集不含 `{LOG}`：要使用它，請寫在結束語訊息的末尾，例如 F3 = `TU * {LOG}`。即使 ESM 開啟，QSO 也只記錄一次。

### RTTY 自動換行

巨集視窗的 RTTY 部分有 **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**（自動換行 — 每個 RTTY 巨集前後換行（推薦）），預設開啟。每個巨集從新行開始並以換行結束，與 MMTTY 和競賽軟體相同：對方會看到每次傳送單獨佔一行。關閉後，只發送文字並在後面加一個空格。

### 匯入 N1MM 巨集

**File › Importa › Macro N1MM (.mc)…**（檔案 › 匯入 › N1MM 巨集 (.mc)…）讀取一個或多個 `.mc` 檔案。使用第一部分（RUN）的 F1–F12 鍵；其後的 S&P 巨集不讀取。分組規則如下：含 WAV 或檔名中含 «SSB» 的 → 語音訊息；檔名中含 «Digi» 或 «RTTY»，或文字中含 `{TX}` 的 → RTTY；其他 → CW。N1MM 的變數會被轉換（`{SENTRST}` → 599，`#` → `{NR}`）；YA-CONTEST 不認識的變數會被刪除。

## 7. CW

### 發射

電鍵器在 **Impostazioni › Radio, keyer e audio › Manipolazione CW**（設定 › 電台、電鍵器和音訊 › CW 鍵控）中選擇：

| 選項 | 發射方式 |
|---|---|
| none | 無電鍵器 |
| winkeyer | 所選連線埠上的 WinKeyer；速度、權重和 PTT 時間由 YA-CONTEST 設定 |
| dtr / rts | 序列埠的 DTR 或 RTS 線（藉助內部橋接，也可與 CAT 使用同一連線埠） |
| audio | 向電台音訊輸入傳送 CW 音調，電台保持 USB/AM/FM |
| cat | 如果 Hamlib 支援，由電台透過 CAT 產生 CW |

使用 DTR/RTS 時，如果 PTT 與電鍵器使用同一條線，則不使用單獨的 PTT。

**速度。** PgUp / PgDn：±2 WPM，立即同步到電鍵器（10 至 60 WPM）。速度會被儲存。巨集中的 `<` 和 `>` 可暫時改變速度。

**經 CAT 的 CW。** 如果電台接受該命令，YA-CONTEST 的速度也會用於電台的電鍵器；否則保持電台上設定的速度。**Yaesu**（例如 FTDX10、FT-891）只能發送整個單字：在 CW 鍵盤上輸入的內容在按空白鍵或短暫停頓後發出，每個單字都要等前一個單字發完。Icom、Kenwood 和 Elecraft 也可以逐個字母接收。**經 CAT 的 CW 鍵盤**（設定 › 電台、電鍵器和音訊）可選擇：自動、逐個字母、整個單字。如果有問題，請開啟**詳細記錄**：diagnosi 資料夾中的 `dettaglio.log` 檔案會記錄發出了什麼、何時發出以及出現了什麼錯誤。

**權重。** **Peso del CW**（CW 權重）：50 = 正常（劃 = 3 點），越高符號越重，範圍 25 至 75。對 DTR/RTS、WinKeyer 和 audio 有效。

**Esc** 立即停止發射，無論焦點在何處。

發射的文字以紅色顯示在 **Testo ricevuto**（接收文字）面板中，另起一行，**隨傳送逐字顯示**（使用 WinKeyer 和 DTR/RTS 電鍵器時；經 CAT 的 CW 在開始時一次顯示全部），前提是該面板可見（CW 且解碼器開啟）。如果用 **Esc** 中斷，可以看到發到了哪裡。

### CW 鍵盤（Ctrl+K 或 Alt+K）

僅限 CW。**Ctrl+K** 或 **Alt+K** 開啟小視窗 **Tastiera CW**（CW 鍵盤）：

- 開啟時按下 PTT（在多人操作和放大器檢查之後）；
- 輸入的每個字元立即發出（Yaesu 經 CAT 的 CW 則為每個單字）；刪除無法撤回已發出的字元；
- **Enter**，或再次按 **Ctrl+K** / **Alt+K**，在佇列中最後一個字元發出後關閉小視窗並釋放 PTT；
- **Esc** 立即停止發射並關閉，在等待最後一個單字時也一樣；
- 發出的文字隨傳送以紅色顯示在接收文字中。

在 RTTY 中，**Ctrl+K** / **Alt+K** 則把游標移到自由文字框（見 RTTY 一章）。

需要已設定的 CW 電鍵器；在其他模式下程式會提示 «Tastiera CW: passa prima in CW»（CW 鍵盤：請先切換到 CW）。

### 接收：解碼器和瀑布圖

**Decodificatore CW**（CW 解碼器）開啟時（預設），在 CW 模式下 **Testo ricevuto** 面板顯示從電台音訊輸入解碼的文字，上方是**水平瀑布圖**。解碼器來自 IZ0JNY 的 CWKey。

- 解碼器在從電台讀取的 CW 濾波器（如果電台不提供，則用 **Filtro CW della radio**（電台 CW 濾波器，預設 500 Hz）中填寫的值）範圍內、圍繞 **Pitch CW**（CW 音調，預設 600 Hz）鎖定訊號並追蹤。
- **DeepCW**（e04 的神經網路，IZ0JNY 移植）對弱訊號和有 QSB 的訊號抄收效果好得多，文字約延遲 2 秒；速度和鎖定仍使用傳統解碼器。Windows 7 安裝套件中沒有。
- 面板的狀態行顯示速度（未鎖定時帶 «~»）、解碼頻率、音調、SNR 以及 DeepCW 是否啟用。

**CW 瀑布圖。** 時間從左向右流動（當前時刻在右側），頻率為縱向。正在解碼的訊號帶被醒目顯示，下方顯示解碼出的字母，與符號對齊。

| 滑鼠 | 效果 |
|---|---|
| 按一下某條訊號軌跡 | 連接電台時，電台會移到該訊號，使訊號落在 pitch 上（零拍）；沒有電台時，解碼器移到該頻率 |
| 在訊號軌跡上按右鍵 | split：發射頻率移到所點的訊號，接收保持不動；在 pitch 線上按右鍵 = 關閉 split |
| 滾輪 | 可見秒數（3 至 20）：秒數越少滾動越快，符號越寬 |
| Ctrl + 滾輪 | 強度 |
| Shift + 滾輪 | 強訊號的白色：為 0 時色階止於綠色 |

面板標題中的下拉選單選擇可見秒數：3、5、8、10、15、20 s（預設 10）；選擇會被儲存。

解碼文字不顯示時間；帶 UTC 時間的文字儲存在 `log/decodifica_AAAAMMGG.txt` 檔案中。

**來自解碼器的呼號。** 程式讀取解碼文字並擷取呼號，即使呼號像實際訊號中那樣「黏在一起」：在 «CQCQW3RJ W3R J W3RJ» 中，它會分開黏在前面的 CQ，把斷開的片段重新接上（«W3R J» → W3RJ），並採用重複次數最多的形式。呼號收到兩次，或出現在 CQ、TEST、DE 或 QRZ 之後才有效；MASTER.SCP、call history 和日誌用於確認（資料庫不認識的呼號必須既重複又出現在 CQ 之後）。辨識後，該呼號在接收文字中變為**綠色**（按一下 «CQCQW3RJ» 會把 W3RJ 放入呼號欄），呼號欄下方和 check partial 頂部顯示 **«Dal decodificatore: W3RJ (CQ)»**（來自解碼器；按一下 = 放入呼號欄），band map 中在其頻率上產生一個 **SKM** spot。在 **S&P** 中，如果呼號欄為空，呼號會自動填入（核取方塊 **Nominativo dal decodificatore**（來自解碼器的呼號），預設開啟；重複的永不填入）；在 **RUN** 中不更動呼號欄：按一下即可。QSY 超過 150 Hz 後從頭開始。

**音訊解碼器（接收機通帶）。** 核取方塊開啟時（預設），電台的同一路音訊也送到一個解碼器，它**同時解碼濾波器內的所有 CW**（音調 200 到 3200 Hz，最多 8 個訊號，最強的優先，間隔僅 70 Hz 也可），而不只是 pitch 上的那個。呼叫 **CQ 或 TEST** 的呼號（例如 «CQ IZ0JNY»、«TEST IZ0JNY»）或重複出現的呼號，會作為 **SKM** spot（淺藍色菱形，«SKM nn wpm»）以真實頻率進入 band map：dial +（音調 − pitch），CW-R 時反向。想看到更多，宜用寬濾波器（2,4–3 kHz）：CW 專用濾波器預設為 600 Hz，可用 Ctrl+Shift+F 或在設定中加寬（第 10 章）；發射時解碼器不監聽，每次 QSY 後重新開始。面板的狀態列顯示開啟了多少通道、給出了多少 spot。對於 500 Hz 頻寬內高出雜訊約 5 dB 的乾淨訊號（在其 31 Hz 通道內約 10 dB）可以很好地解碼，即使是 38 WPM；在有 QRM、強 QSB 或不規則手鍵時可能遺失或弄錯字元，因此只採用重複出現或跟在 CQ/TEST 之後的內容。

**由 MASTER.SCP 和 call history 引導的解碼。** 該核取方塊預設開啟（Impostazioni › Radio, keyer e audio，適用於 CW 和 RTTY），解碼器和 skimmer 得到的呼號會與預期會聽到的呼號比較：MASTER.SCP/Master.dta、call history、日誌中已有的呼號以及 band map 中的呼號（後兩者權重更高）。比較考慮了各模式的典型錯誤：CW 中點劃互換、丟失或多出（E↔T、S↔H、H↔5），前後多出一個 E 或 T，一個字元被拆開或兩個字元粘連（W → AT），無法識別的字元 «*»；RTTY 中丟失字母/數字切換（DLQABC → DL1ABC）以及代碼的錯誤位；兩種模式中都有因丟失空格而粘在一起的詞（«DL1ABCTEST»）。同一呼號帶不同錯誤的多個副本會累加。規則：讀到的呼號如果已在某個清單中，**不會被改動**，除非有強得多的證據；形式正確但不在任何清單中的呼號（**新電台**）保持原樣，帶 **«?»**，只有當候選已在日誌或 band map 中時才會改正；不是呼號的文字（«TDL1ABC»、«W*WP»）只有在候選明顯最可能時才會改正。**收到的文字永不改寫**：面板中保留解碼出的文字；提示 «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» 在旁邊顯示讀到的文字；**不確定**的呼號帶 **«?»** 並以較淡的顏色顯示，在 S&P 中只有在多次收到相同內容且未經改正時（新電台）才會自動填入欄中，若是不確定的改正則絕不自動填入；在 band map 中，不確定的 SKM spot 以斜體顯示，帶 «?» 和 «forse …»（也許是 …，最可能的替代），改正過的在註釋中帶 «letto …»（讀到 …）。在 RTTY 中，在 CQ/TEST/DE/QRZ 之後被呼叫或重複出現的呼號（包括 Repeat Match 的 { } 詞中）會高亮並像 CW 一樣提示，但不會自動填入欄中。在禁止使用資料庫的競賽中（例如 WRTC）只使用日誌中的呼號。測試臺上的測量（`YaBench calls`，使用 MASTER.SCP 中真實呼號的合成音訊，每五個中有一個作為新電台從清單中刪除）：CW 中正確呼號從 52 % 提高到 55 %（使用 band map 時 58 %），RTTY 使用 DeepRTTY 從 66 % 提高到 68 %（使用 band map 時 73 %；−12 dB 時從 24 % 到 34 %，使用 band map 時 48 %），沒有正確的呼號被改成錯誤的，也沒有新電台被改壞；詳情見 tools/bench/README.md。

## 8. RTTY

### 發射

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**（設定 › 電台、電鍵器和音訊 › RTTY 發射）：

| 選項 | 發射方式 |
|---|---|
| afsk | 從音效卡、LAN 音訊或 TCI 向電台傳送音訊音調（mark 和 space） |
| fsk-dtr | 在序列埠的 DTR 線上進行 FSK |
| fsk-rts | 在 RTS 線上進行 FSK |
| fsk-uart | 從序列埠以 45.45 鮑進行 FSK |

**Tono mark**（mark 音調，預設 2125 Hz；老式電台可用 1275）和 **Shift**（頻移，預設 170 Hz）同時用於 AFSK 發射和接收。也可以在 RTTY 欄中變更（見下文「接收」）。Hamlib 不提供電台的 mark 音調：使用 FSK 時，請在這裡填寫與電台選單相同的值。

**DTR/RTS 上的 FSK 和共用連線埠。** FSK 連線埠是在 **Porta FSK**（FSK 連線埠）中選擇的連線埠；如果為空，則使用線控 PTT 的連線埠，否則使用 DTR/RTS CW 的連線埠（例如 COM2 上的介面），再否則使用 CAT 連線埠。這樣 FSK、CW 和 PTT 可以使用同一連線埠。如果選擇了 FSK 但線或連線埠不可用，程式**不會發射**並給出提示：電台處於 RTTY 模式時，AFSK 音訊只會發出 mark。

**Ritardo PTT → RTTY**（PTT → RTTY 延遲，預設 150 ms）：第一個字元之前的等待。AFSK 時傳送 mark 音調，FSK 時 PTT 保持按下並處於 mark；接收方得以同步，不會丟失開頭的字母。

發射的文字以紅色顯示在 **Testo ricevuto**（接收文字）面板中，另起一行，**隨傳送顯示**：FSK 時按電鍵器傳送的節奏逐字顯示，AFSK 時跟隨發射的時間（PTT 延遲、mark 音調、45.45 鮑下每字元約 165 ms）。按 **Esc** 後，回顯停在發射停止的位置。在 `decodifica_AAAAMMGG.txt` 檔案中標記為 `[TX]`。

### RTTY 自由文字

在接收文字下方，僅在 RTTY 時，有一個 2–3 行的輸入框用於輸入自由文字，類似 MMTTY 的發射視窗（小螢幕上只有一行）：

| 鍵 | 作用 |
|---|---|
| Enter，或面板中的紅色 **TX** 按鈕 | 傳送所輸入的文字（若 RTTY 巨集的自動換行開啟，則前後加換行）並清空輸入框 |
| Shift+Enter | 在輸入框內換行，不發射 |
| Esc | 清空輸入框 |
| Ctrl+K、Alt+K | 在 RTTY 中把游標移到輸入框 |

**邊輸入邊發射**（可選，巨集視窗的 RTTY 部分）：輸入第一個字元時 PTT 按下，字母立即發出，無需等待 Enter。**Enter**（或 **TX**）在最後一個字母後結束，**Esc** 停止一切；20 秒沒有輸入時發射自動結束。刪除無法撤回已發出的字元。在 FSK 中，不輸入時會傳送閒置字元，使接收方保持同步；在 AFSK 中，文字成組發出，停頓時沒有音調。

### 接收

在 RTTY 中，**Testo ricevuto**（接收文字）面板左側顯示 OK2ZAW 的 IonoTTY 引擎的文字，右側是**一欄**，包含頻譜和**垂直瀑布圖**、**調諧十字圖**、RTTY 設定以及**電台調諧**控制項（位於十字圖下方，面板較矮時位於旁邊）。狀態行在面板標題中。

| 控制元件 | 作用 |
|---|---|
| 狀態行 | 頻移、音調對中心（含 AFC 偏移）、SNR、已鎖定 / 搜尋中、反相、被排除的音調 |
| decoder: C (DeepRTTY) / A / B | 顯示哪個解碼器；選擇在下次啟動時保留（預設 C） |
| AFC | 解碼器在 ±60 Hz 內追蹤音調對中心（關閉時 ±20 Hz）。預設開啟 |
| ATC | 平衡兩個音調的電平：選擇性衰落（一個音調消失）時不丟字元。預設開啟 |
| { } | 開關 Repeat Match。預設開啟 |
| mark / shift | 音調（Hz）：輸入數值後按 Enter 確認，或用上/下方向鍵和滑鼠滾輪調整（±5 Hz）。解碼器、瀑布圖、十字圖和電台濾波器都會隨之改變 |
| 濾波器（例如 250 Hz） | 從電台讀取的寬度；按一下 = 窄 / 寬 |
| Altre…（其他…） | 開啟 Impostazioni › Radio, keyer e audio（設定 › 電台、電鍵器和音訊） |

AFC、ATC、{ }、mark 和 shift 立即生效並被儲存。

**調諧十字圖。** 與 MMTTY 的 XY scope 相同：mark 畫出水平橢圓（M），space 畫出垂直橢圓（S）。調諧正確時，兩個橢圓端正並交叉成十字；如果橢圓傾斜並變短，表示訊號沒有調準；如果其中一個消失，表示頻移不同或缺少該音調。十字圖使用設定的音調，而不是 AFC 追蹤到的音調，因此可以看出還差多少。

**電台調諧。** 供遠端使用電台、手邊沒有調諧旋鈕的人使用：**−** 和 **+** 使電台頻率移動 1 kHz、100 Hz 或 10 Hz（按住則連續移動），在面板上捲動滑鼠滾輪每次移動 10 Hz（按住 Shift 為 100 Hz）；RIT 一行只移動接收頻率，每次 10 Hz，按一下 «RIT» 可將其歸零。**Centra**（置中）會移動電台頻率，直到已鎖定的 RTTY 訊號落在設定的音調上。在所有模式下，滾輪在上方的頻率顯示上也有效：改變的是滑鼠所指的那一位數字。發射期間電台頻率不會移動。如果面板太小，按鈕不會顯示，只能在頻率顯示上使用滾輪。

### 三個解碼器

| 解碼器 | 說明 |
|---|---|
| A | IonoTTY 解碼器，使用 **raised cosine**（升餘弦）音調濾波器（−6 dB = 鮑率），與 2Tone 相同 |
| B | IonoTTY 解碼器，使用滑動求和、ATC 和貝葉斯定時；更能承受顫動和衰落 |
| C | **DeepRTTY**，e04 的神經網路：在 45.45 Bd、170 Hz 下遙遙領先 |

解碼器 C 只在 45.45 Bd、頻移 170 Hz 時工作。如果它不能執行（頻移不同）或某個音調被排除，即使選擇了 C 也會顯示 A。如果有 MASTER.SCP，解碼器 C 會用它校正呼號。在沒有 AVX2 且只有 1–2 個處理器的電腦上，解碼器 C 以輕量模式執行（文字約延遲 4 秒）。

測試台測量結果（2026 年 12 月，字元錯誤率）：在白噪聲中，C 在 −6 dB 以內無錯誤，−9 dB 時錯誤 2 %；而 A 和 B 即使訊號很強也會丟失 4–14 %。A 唯一勝過 C 的情況是訊號旁邊 60 Hz 處有 CW。升餘弦把 A 的平均錯誤率從 16.1 % 降到 15.4 %；用在 B 上反而變差，因此只用於 A。

### RTTY 瀑布圖

頻率為橫向。上方是頻譜（每格 10 dB），下方是瀑布圖，最新的行在最上面。橙色線為 mark（實線）和 space（虛線），帶 ±0.8 鮑的條帶；綠色三角表示 AFC 實際追蹤訊號的位置（已鎖定且 SNR 至少 6 dB 時）。滑鼠下方有兩條虛線，顯示按一下後 mark 和 space 將移到的位置，並顯示頻率（Hz）。右下角：AFC、SNR、訊號反相時顯示 REV、寬度。

**寬度。** 使用音效卡或 LAN 音訊時，顯示範圍為**圍繞音調對的 600 Hz**（滾輪：600、500、350 Hz）：電台已經濾過波，RTTY 濾波器很窄。完整的 0–3000 Hz 頻帶將用於 SDR，但 SDR 目前還不是接收源。

| 滑鼠 | 效果 |
|---|---|
| 在兩條軌跡中間按一下 | 調諧：mark 和 space 移到所點位置兩側 |
| 按一下某個音調（mark 或 space） | **排除**該音調（2Tone 式靜音），在某個音調有 QRM 時有用：用另一個音調解碼 |
| 再次按一下被排除的音調，或按一下音調對中心 | 恢復該音調：重新用兩個音調解碼 |
| 按右鍵 | HAM 音調：恢復設定中的 mark 和頻移 |
| 滾輪 | 寬度（向上 = 更窄） |
| Ctrl + 滾輪 | 亮度 |
| Shift + 滾輪 | 對比度 |

寬度、亮度和對比度會被儲存。被排除的音調顯示為灰色遮罩，標籤上帶 «✕»；靜音對解碼器 A 和 B 有效。

### Repeat Match

源自 2Tone（G3YYD）的思路。競賽中呼號和交換資訊會重複（«IC8TEM IC8TEM»、«599 123 123»）。當一個詞再次出現時，多個副本會合並：A 和 B **逐位**合併（位元的 LLR），C **逐字元**合併（網路置信度）。如果合併後的詞與剛收到的不同，它以淺藍色、**放在 { } 中**顯示在該詞末尾。只處理至少 3 個字元的詞，在最近 12 個詞中查詢。

### 可按一下的文字、數字和字母

| 滑鼠在文字上 | 效果 |
|---|---|
| 按一下一個詞 | 填入呼號欄 |
| Ctrl + 按一下呼號 | 等候：目前的 QSO 之後再通聯（見下文） |
| Shift + 按一下 | 該行的全部交換資訊（見下文）；如果該行沒有交換資訊，則把該詞填入交換資訊欄 |
| 按一下數字、6 位網格座標，或僅由字母 Q…P 組成的詞；已輸入呼號時，也可按一下不含數字的代碼（KR、MA） | 該行的全部交換資訊，同 Shift + 按一下 |
| 拖動 | 選擇；按一下時使用所選內容 |
| 按右鍵一個詞 | 字母 ↔ 數字（例如 «TOO» → «599»，«QPQ» → «101»）；再點一次恢復為接收時的樣子 |

右鍵轉換過的詞以橙色顯示。

**清除文字。** 在 CW 中於接收文字上按**右鍵**，或在 RTTY 中於遠離單字的位置按右鍵，會開啟選單**清除文字**。

**等候中的呼號。** 正在通聯一個電台時，對另一個呼號 **Ctrl + 按一下** 會讓它等候，顯示在自由文字上方的一行，顏色與波段圖相同。在 RUN 中，記錄 QSO 後下一個呼號會自動進入輸入欄；按 Enter（ESM）時只發送一則訊息代替 F3：`DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`。按一下等候中的呼號：立即進入輸入欄；按右鍵：移除。已通聯的電台不會加入；變更模式，或頻率變更超過 1 kHz 時，該行會清空。

**整行交換資訊。** 按一下交換資訊會一次填好所有欄位，重複的值只取一次：«599 123 123» → 599 和 123；«599 KR KR» → 599 和 KR；«599 05 MA 05 MA» → 599、05 和 MA。呼號、TU、DE、BK 和其他業務用詞會被跳過。如果重複的內容不一致（«599 123 128»），欄中填入最可能的值（清單中的值，其次是重複最多的值，再其次是最接近已從同一電台收到的序號的值），輸入欄下方顯示 **«scambio incerto: Nr 123/128 — controlla»**（交換資訊不確定：請檢查），直到你修改欄位為止。適用於所有 RTTY 競賽和其他數字模式。

**數字丟失（FIGS 丟失）。** 在 RTTY 中數字可能以字母形式到達：鍵盤上排的十個字母（Q W E R T Y U I O P）對應數字 1…0。傳送到數字欄（RST、序號、分區…）的值會自動轉換，但只在結果對該欄合理時（RST 5x9、CQ 分區 1–40…）。字母欄和呼號欄不做任何改變。該值填入第一個空的（或為 599/59 的）交換資訊欄，跳過 RST。

### WAE RTTY 中的 QTC

QTC 工作階段（Ctrl+Z）處於接收狀態時，接收文字中的各行會自動填入表格，無論用空格（`0000 IC8TEM 999`）、連字號（`0000-IC8TEM-999`）還是斜線分隔；組頭 `QTC 43/8` 會填寫組資訊。

這些行由一個在電腦本機執行、無需網際網路的小型**神經網路**尋找：即使某個字元損壞或周圍有其他文字，它也能辨識時間、呼號和號碼。它有把握的行變為綠色，其餘變為**黃色**：請查看文字，然後按 **OK** 確認，或請求 **AGN**。如果同一行收到兩次而內容不同，則保持黃色，直到兩份一致為止。

> ⚠ 注意: 接收錯誤較多時，綠色的行也可能有誤：一個字元變成另一個同樣可能的字元（DL5JS → DL6JS），從文字中看不出來。有疑問時請求 AGN。該網路是用電腦產生的 RTTY 文字訓練的，而不是用實際空中訊號的錄音。

## 9. SSB、語音訊息和 QTC

### 類似 WavPTT 的語音訊息

在 SSB、FM 和 AM 中，F1–F12 鍵各播放一個 WAV 檔案，PTT 處於按下狀態。發射期間按下的鍵進入**佇列**：間隔 50 ms，PTT 保持按下。**Esc** 中斷並清空佇列。

在 **Impostazioni › Macro e messaggi vocali…**（設定 › 巨集和語音訊息…）的 Fonia（話音）部分：

| 選項 | 作用 |
|---|---|
| Volume（音量） | 對數刻度：0 = 靜音，1 ≈ 檔案原樣（預設），50 ≈ ×32，100 = ×1000；超過最大值的峰值會被限幅 |
| Filtro（濾波器） | 無、300–2700 Hz（預設）、500–2400 Hz、500–2100 Hz：4 階巴特沃斯帶通，位於壓縮器之後 |
| Compressore（壓縮器） | Spento（關）、3（預設）… 13 dB：2:1，最強的峰值降低相應 dB，然後補償同樣的 dB |
| Ritardo PTT → voce (ms)（PTT → 語音延遲） | 從按下 PTT 到訊息開始的等待，0–300（預設 100） |

每個鍵有一行 **SSB F1…F12**：

| 元素 | 作用 |
|---|---|
| Etichetta（標籤） | 按鈕上的文字 |
| Testo（文字） | 提示訊息說了什麼 |
| File WAV（WAV 檔案） | 檔案；用 **…** 選擇後會複製到設定檔資料夾的 `WAV` 資料夾 |
| ▶ | 在預設音效卡上試聽，不按 PTT，使用所選的音量、濾波器和壓縮器 |
| ■ | 停止試聽 |
| composta（拼合） | 在檔案之後，逐字母讀出呼號 |
| 記錄 | 該鍵同時記錄 QSO，等同 `{LOG}`；即使沒有 WAV 檔也有效，例如結束語由你口說時 |

**拼合語音。** 在設定檔資料夾的 `voce` 資料夾（**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**，即設定 › 巨集和語音訊息… › 拼合語音 › 開啟資料夾）中放入每個字母和數字的錄音：`a.wav` … `z.wav`、`0.wav` … `9.wav`，以及用於斜槓 «/» 的 `stroke.wav`。標記為 «composta» 的訊息會用這些錄音讀出呼號欄中的呼號。

> ℹ 說明: 在 Linux 和 macOS 上檔名區分大小寫：請使用小寫（`a.wav`）。

**TCI。** 使用 **Audio e PTT via TCI**（經 TCI 的音訊和 PTT，第 10 章）時，訊息透過 TCI 傳送到 SunSDR/ExpertSDR 電台（包括 PTT），而不是從音效卡發出。

發射期間，右下角顯示 `▶ Fn etichetta`。如果檔案不存在，程式會提示。

### QSO 錄音器

在 **設定 › 電台、電鍵器和音訊… › 音訊** 中，**QSO 錄音器** 為每個 QSO 儲存一段音訊：預設從記入日誌前 10 秒到之後 15 秒。在你開啟之前它是關閉的。它從同一頁面中選擇的輸入取音，網路電台則從網路取音。

WAV 檔存放在日誌旁的資料夾中，每個 QSO 約 0.4 MB。超過最大空間（預設每個日誌 2 GB）時刪除最舊的檔案。重播方法：在日誌中的 QSO 上按右鍵，選擇 **▶ 重播此 QSO**。重播聲音送到電腦耳機，絕不送到電台，開始發射時即停止。

### 接收降噪（RNNoise）

> **重要——從電腦收聽，而不是從電台收聽。** 降噪後的音訊**只從連線電腦的耳機或揚聲器輸出**（在 **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto**（設定 › 電台、電鍵器和音訊 › 音訊 › 收聽輸出）中選擇的輸出）。**電台的**揚聲器和耳機插孔仍然輸出帶有全部噪聲的原始音訊：程式無法改變它。請調低電台的音量（或把耳機改插到電腦上），否則你會同時聽到兩路音訊，相差幾十毫秒。第一次開啟時程式會用警告提醒這一點。

在 SSB、AM 和 FM 中，程式可以用 **RNNoise** 清理接收音訊，這是一個用於去除語音中噪聲的小型神經網路（Xiph.Org，BSD 許可證）。這是一項試驗功能，**預設關閉**。

音訊路徑為：電台音訊（與解碼器相同的 **Ingresso (dalla radio)**（輸入（來自電台）），或透過 **Audio dalla rete**（網路音訊）獲得的電台網路音訊）→ 48 kHz → RNNoise 按 10 ms 分塊處理 → 與原始音訊混合 → 電腦的 **Uscita per l'ascolto**（收聽輸出）。

| 核取方塊（Impostazioni › Radio, keyer e audio › Audio） | 預設 | 作用 |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise)（SSB 降噪，RNNoise 神經網路） | 關 | 在電腦耳機上開啟降噪收聽 |
| Uscita per l'ascolto (cuffie del PC)（收聽輸出，電腦耳機） | 預設 | 電腦的音效卡或耳機；**不是**連線電台的音效卡（那塊音效卡用於發射） |
| Miscela (% di audio ripulito)（混合，降噪音訊 %） | 70 | 100 = 只有降噪音訊；70 = 70 % 降噪音訊加 30 % 原始音訊；0 = 只有原始音訊 |
| Riserva audio (ms)（音訊緩衝（ms）） | 30 | 輸入與輸出之間的餘量：越大斷續越少但延遲越大（使用電台網路音訊時至少 60） |

**Ctrl+Shift+N**（或按一下底部欄中的 `NR`，或 **Visualizza › Riduzione del rumore in SSB**（檢視 › SSB 降噪））開啟和關閉降噪。

**僅限話音。** 在 CW、RTTY 和數字模式中，音訊**原樣**通過：神經網路會把固定音調當成噪聲去掉（測試中視電平不同在 0 到 −50 dB 之間，因此不可預測）。電腦耳機照常發聲。

> ℹ 說明: 輸入音效卡同時也被 CW 和 RTTY 解碼器開啟：Windows 和 macOS 始終允許這樣做；在 Linux 上需要 PulseAudio 或 PipeWire（或帶 dsnoop 的 ALSA «default» 裝置），否則兩者之一無法開啟音效卡，程式會給出提示。

**效果預期**（用 300–2700 Hz 濾波的合成語音和同頻帶的嘶聲測量）：

| 訊雜比 | 混合 70 % | 混合 100 % |
|---|---|---|
| 20 dB | 詞間嘶聲 −9 dB，語音不變 | 嘶聲 −16 dB，語音不變，有少量失真 |
| 10 dB | 嘶聲 −10 dB，語音 −2 dB，可懂度不變 | 嘶聲 −26 dB，語音 −2 dB，可懂度略低 |
| 5 dB | 嘶聲 −10 dB，語音 −4 dB | 語音 −6 dB：會丟失部分詞語 |
| 0 dB | 沒有好處 | 連語音也去掉（−14 dB） |

實際使用中：對**強和中等**訊號，收聽會輕鬆得多（詞間的嘶聲消失）；對**臨界**訊號，請降低混合比例或關閉降噪，因為神經網路也可能去掉微弱的語音。因此預設混合比例為 70 %。

**延遲和 CPU。** 從輸入到耳機約 60–70 ms（音效卡 10 ms，神經網路 20 ms，緩衝，輸出 10 ms）。RNNoise 佔用一個核心約 1–2 %（在 2.3 GHz 的 Xeon 上每 10 ms 音訊耗時 0.12 ms），記憶體不到 1 MB。底部欄中的 `NR 1,2 %` 顯示所用 CPU；滑鼠懸停可看到延遲、峰值、語音機率和音訊斷續（出錯時也會寫入診斷檔案）。

**為什麼用 2018 年的模型。** RNNoise 最新的模型（2025）在 250–300 Hz 以下的低音被切除時會去掉 SSB 語音，而每個 SSB 濾波器都會這樣切除（即使是乾淨的語音也會 −20 dB）；2018 年的模型（RNNoise 0.1.1）則保持語音完好。詳見 `native/rnnoise/README.md`。

### QTC（WAE）

在 WAE 競賽中，用 **Ctrl+Z** 開啟 **QTC 工作階段**；關閉時其面板不顯示。每按一次 Ctrl+Z 就進入下一個狀態：**接收**、**傳送**、關閉。規則不允許的方向會被跳過：在 CW 和 SSB 中，歐洲電台只有接收，歐洲以外的電台只有傳送。用滑鼠時，輸入欄旁有兩個按鈕 **Ricevi QTC**（接收 QTC）和 **Trasmetti QTC**（傳送 QTC），僅在 WAE 競賽中出現；已開啟的按鈕為綠色，再按一下則關閉。

你從哪個電台接收、或向哪個電台傳送，由左下方 **Nominativo**（呼號）欄中的電台決定。

**組。** `QTC 43/8` 表示：第 43 組，含 8 個 QTC。第一個數字是從 1 開始遞增的組號，由傳送方給出；它與 QSO 的序號無關。傳送時由程式填寫，接收時由你輸入（或由程式從 RTTY 文字中讀取）。

**顏色。** 每個格子在缺少內容時為紅色，不合理或需要檢查時為黃色，**資料合理時為綠色**：時間在 0000 到 2359 之間，呼號看起來合理，號碼為 1 到 4 位。綠色表示「寫法上可能」，而不是「抄收正確」：把 5 抄成 6 仍然是綠色。接收時，既不在 MASTER.SCP 也不在日誌中的呼號保持黃色；如果它是正確的，該行照樣可以儲存。

**接收**

| 按鈕 | 作用 |
|---|---|
| Pronto（準備好） | 告訴對方你可以接收（`QRV`） |
| Intest. AGN（組頭 AGN） | 請求重發組頭，即組號和 QTC 數量 |
| AGN 1 … AGN 10 | 請求重發該行；重新收到後取代原來的行 |
| AGN mancanti（缺少的行 AGN） | 一次請求重發所有缺少或黃色的行；也可用左側的編號自行選擇 |
| Tutto AGN（全部 AGN） | 請求重發整組 |
| Roger（確認收到） | 確認收到該行；在 CW 和 SSB 中，在號碼上按 Enter 時自動發出 |
| OK | RTTY 中：黃色的行無誤，予以確認 |
| Salva（儲存） | 將 QTC 寫入日誌 |

在 **CW** 和 **SSB** 中，輸入對方口述的行，並在號碼上按 **Enter**：隨即發出確認（CW 中只發 `R`），游標移到下一行。在 SSB 中可用口頭確認，也可播放在按鈕上按右鍵選定的 WAV 檔案。在 **RTTY** 中，各行由接收文字自動填寫（見 RTTY 一章）。

**傳送。** 開啟時各行已經準備好，取自尚未傳出的最早的 QSO：每個電台最多 10 個，絕不包括與該電台本身的 QSO。

| 按鈕 | 作用 |
|---|---|
| Pronto?（準備好了嗎？） | 詢問對方是否準備好（`QRV QTC?`，RTTY 中為 `R U QRV BK`） |
| Manda intest.（傳送組頭） | 傳送或重發組頭 |
| Manda 1 … Manda 10（傳送 1 … 10） | 傳送或重發該行；✓ = 已傳送 |
| Manda tutto（全部傳送） | 僅限 RTTY：傳送組頭、所有行和確認請求 |
| Manda scelte（傳送所選行） | 重發用左側編號選取的行 |
| Prepara dal log（從日誌準備） | 重新編排該組 |
| Salva（儲存） | 將 QTC 寫入日誌 |

在 CW 和 SSB 中逐行進行：按 Enter 傳送該行並移到下一行，你等待對方確認。在 SSB 中由你口頭唸出；如果有字母和數字的 WAV 檔案，則由程式播報。

在 RTTY 中，每個 QTC **單獨占一行**發出：

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**儲存。** 只有按 «Salva»（儲存）後，QTC 才會寫入日誌並增加得分：每個 QTC 雙方各得 1 分。儲存前會檢查呼號、組、時間、號碼、重複項以及每個電台 10 個的上限。如果行數少於對方所報的數量，程式會提示；再按一次 «Salva» 即可保留已抄收的行。在 Cabrillo 中它們輸出為 `QTC:` 行。

確認、AGN、準備好和結束的文字，可在相應按鈕上按右鍵修改。

**日誌中的 QTC。** 每則 QTC 在日誌中單獨占一行，按時間順序排列，並以不同顏色顯示：Modo（模式）欄顯示 «RQTC»（收到）或 «SQTC»（送出），與 N1MM 相同，Nominativo（呼號）欄顯示與你交換該 QTC 的電台，交換資訊各欄顯示組號、時間、呼號和號碼，行末顯示 «QTC ricevuto»（收到的 QTC）或 «QTC mandato»（送出的 QTC）。按兩下或按右鍵可修改，按 Del 可刪除；Ctrl+Shift+Z 可復原。

**QTC 視窗（Alt+Q）。** 為呼號欄中的呼號（若為空則為最後一個 QSO）開啟一個單獨的視窗。歐洲電台開啟時處於 **Ricezione**（接收）狀態：組中已有可能的行數（例如 «/10»，如果你已收到 7 個則為 «/3»），游標停在組編號上，該編號由傳送方給出；超出每個電台 10 個 QTC 上限的行被停用。在 CW 和 SSB 中輸入對方口述的各行（在編號上按 Enter = 下一行）；在 RTTY 中按一下收到文字中的行，或把它們貼上到 «Riga»（行）欄中。**Ctrl+Enter** 記錄該組。在歐洲以外（或選擇 «Invio»（傳送）時），視窗從尚未傳出的 QSO **佇列**中準備下一組：最多 10 個，絕不包括與該電台本身的 QSO，在與該電台剩餘的 QTC 數量之內，組編號接在最後發出的編號之後；**Trasmetti serie**（傳送該組）將其發出（`QTC 3/10 3/10 1234 DL1ABC 567 …`），**Segna come passati**（標記為已傳出）將其記錄並準備下一組。

**提醒。** 與仍可給你 QTC 的電台完成 QSO 後，會顯示 «QTC? 3 ancora possibili con W1AW»（與 W1AW 還可再交換 3 個）；**Shift+Alt+Q** 在 CW 或 RTTY 中傳送 «QTC?»（話音中口頭詢問）。輸入呼號時，輸入欄下方的一行顯示 «QTC: 7 ricevuti, 3 ancora possibili»（已收 7 個，還可再交換 3 個）。

**QTC 方向。** CW 和 SSB：只能由歐洲以外的電台發給歐洲電台。RTTY：DARC 規則（§12）規定 «Only QTC traffic must be performed between different continents»，即在不同大洲的電台之間；對歐洲電台來說就等於「只能與世界其他地區」。因此歐洲電台可以在 RTTY 中與歐洲以外的全世界交換 QTC，但規則也允許例如日本與美國之間交換：程式遵循規則。

**乘數權重。** 在 WAE 中，新國家在 80 m 上算 ×4，在 40 m 上算 ×3，在 20、15 和 10 m 上算 ×2：輸入欄下方的一行和 band map 會顯示（«+4 molt.»）。對歐洲電台來說，W、VE、VK、ZL、ZS、JA、BY、PY 和亞洲俄羅斯按呼號區計算：可攜的 K1ABC/6 按斜槓後的區（W6）計算。

## 10. 電台、PTT、TUNE、網路電台、放大器、天線旋轉器

全部在 **Impostazioni › Radio, keyer e audio…**（設定 › 電台、電鍵器和音訊…）中設定；按 OK 後連線立即重新建立。每個選項的說明見第 15 章。

### 電台連線

| 連線 | 用途 |
|---|---|
| nessuna radio（無電台） | 頻率和模式手動更改 |
| porta COM / USB (Hamlib)（COM / USB 連線埠） | YA-CONTEST 內建的 Hamlib。開啟 **Porta condivisa**（共用連線埠）時，由 YA-CONTEST 開啟連線埠，Hamlib 經內部橋接通訊：CAT、PTT、CW 和 FSK 可以使用同一連線埠（例如 IC-7300） |
| Icom in rete LAN（區域網路 Icom） | RS-BA1 協定，與 wfview 相同：YA-CONTEST 進行 UDP 登入，Hamlib 經本地橋接使用 CI-V |
| Kenwood TS-890 / TS-990 in rete LAN（區域網路 Kenwood） | KNS：YA-CONTEST 登入，Hamlib 經本地橋接使用 CAT |
| rigctld esterno（外部 rigctld） | Hamlib 常駐程式，使用所填位址（預設 127.0.0.1:4532） |
| IP-TRX-CTRL (server remoto)（遠端伺服器） | 透過電台旁邊的 IP-TRX-CTRL 伺服器使用電台站的電台：CAT、PTT、CW 和音訊在網路上加密傳輸（見«用 IP-TRX-CTRL 搭建遠端電台站»） |

電台清單來自已載入的 Hamlib 函式庫（否則來自 `data/hamlib_rigs.csv`）：Icom、Kenwood、Yaesu、Elecraft、FlexRadio、Apache 在前，然後是其他品牌。輸入前幾個字母即可搜尋。括號中的數字是 Hamlib 型號編號。

如果電台沒有回應，程式會自動重試。讀取的頻率顯示在電台條中；電台的模式會改變程式的模式（在僅 FT8/FT4 的競賽中，或 WSJT-X 啟用時，DATA/USB 視為 FT8/FT4）。程式會記住每個波段和模式最後使用的頻率。

**RIT。** Ctrl+PgUp / Ctrl+PgDn：RIT ±100 Hz（最多 ±9900 Hz），顯示在電台狀態中。

**每種模式的專用濾波器。** 無論從程式還是從電台切換模式，YA-CONTEST 都會把該模式的濾波器寬度傳送給電台：預設 CW 為 600 Hz，RTTY 為 250 Hz，SSB 為 2400 Hz。按 **Ctrl+Shift+F**（或按一下底部列中的 «Filtro … Hz»（濾波器 … Hz））可在窄和寬之間切換；如果在電台上變更了濾波器，您的選擇會一直保留到下次切換模式。每部電台可用的寬度不同：如果電台選用的寬度比所要求的窄，程式會嘗試下一檔更寬的。發射時不會更動濾波器；AM 和 FM 保持電台自己的濾波器。只要電台支援，透過 Hamlib（線纜和網路）、rigctld 和 IP-TRX-CTRL 均可使用。

**RTTY 濾波器和音調。** 使用 FSK（電台處於 RTTY 模式）時，電台會依自己的 mark 設定濾波器中心。使用 AFSK 時，電台處於 LSB 數據模式，其濾波器中心在 1500 Hz：mark 為 2125 時，250 Hz 的濾波器會把音調切掉，因此程式會要求能容納兩個音調的寬度（1700 Hz）。要在 AFSK 中真正使用 250 Hz，請將 mark 設為 **1415**、頻移設為 170：這樣音調正好落在濾波器中央。

### 帶 LAN 音訊的網路電台

對於網路連線的 Icom 和 Kenwood，填寫 IP 位址、連線埠（0 = 標準：Icom 50001，Kenwood 60000）以及電台的使用者名稱和密碼。開啟 **Audio dalla rete**（網路音訊）後，接收（CW、RTTY、瀑布圖）以及 AFSK、語音訊息和 TUNE 的發射都透過 LAN 傳輸，無需音效卡。Icom：電台的音訊串流（連線埠 50003）。Kenwood：KNS VoIP（UDP 連線埠 60001；在電台選單中將調變源設為 LAN）。

> ⚠ 注意: 網路音訊仍在測試中：格式取自 wfview 和 open890。對於 Kenwood，如果另一個程式（ARCP-890）已連線到電台，電台會拒絕連線。

**與 IP-TRX-CTRL 相同的做法。** 直接連線網路電台時採用了 IP-TRX-CTRL（IC8TEM 編寫）中的幾項方案：
- Icom：請求資料流時總是帶上電台的完整標識（16 位元組），與 IP-TRX-CTRL 和 MSHV-IC8TEM 一樣：IC-7300MK2 需要這樣做；
- Icom：從不請求 24 kHz 的音訊（電台接受這種組合，但之後不傳送音訊）：使用 16 或 48 kHz；
- Icom：**電台的頻譜示波器**（CI-V 命令 27 00，IC-9700、IC-7610、IC-7760、IC-7300MK2、IC-705）經網路 CI-V 資料流到達，成為全景顯示：在 **Impostazioni › Radio › Panadapter › Sorgente**（設定 › 電台 › 全景顯示 › 來源）中選擇«Spettro della radio»（電台頻譜）。示波器資料行不會傳給 Hamlib。如果電台不再傳送（更改了示波器設定），程式會在 5 秒後重新開啟；
- Kenwood TS-890S：發往電台的音訊先做衰減（0.09，open890rc 的測量值，IP-TRX-CTRL 也採用），因為電台遠在 PCM 滿幅之前就達到滿刻度。第一次使用時檢查 ALC。

### 用 IP-TRX-CTRL 搭建遠端電台站

使用 **IP-TRX-CTRL**（IC8TEM 的程式）時，電台旁邊的一台電腦充當**伺服器**：控制電台（Hamlib、網路 Icom 或 Kenwood、TCI）並傳送電台音訊。選擇 **IP-TRX-CTRL (server remoto)**（遠端伺服器）連線後，YA-CONTEST 取代 IP-TRX-CTRL 的圖形用戶端：直接使用其協議，因此**不需要虛擬序列埠**，也不需要中間程式。日誌程式在操作員的電腦上，電台在家裡或俱樂部。

**傳輸的內容。**
- **CAT**：頻率、模式、split（VFO B）。遠端電台的頻率就是程式的普通頻率：band map、日誌、叢集以及發給波段解碼器的 RadioInfo UDP 都跟隨遠端電台。
- **PTT**：來自程式（巨集、語音訊息、TUNE、手動 PTT）；YA-CONTEST 每 250 ms 重新整理一次，伺服器在 1 秒內未收到重新整理時自行釋放（發射中連線中斷）。電腦的 PTT 方式（DTR/RTS、VOX）在這裡不起作用：PTT 總是經過伺服器。
- **CW**：巨集和鍵入的文字以文字形式傳送，使用 YA-CONTEST 的速度。伺服器按其上選定的方式發射（透過 CAT 用電台的電鍵器，或在 DTR/RTS 上鍵控）：YA-CONTEST 無需知道。在底部狀態列（«Remoto…» 的提示）和設定中可以看到伺服器的工作方式，例如«PTT CAT · CW via CAT»。
- **耳機音訊**：接收音訊經壓縮傳來（Opus，16 kbit/s，8 kHz），送往 CW 和 RTTY 解碼器、瀑布圖以及**連線電腦的耳機**（Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — 設定 › 電台 › IP-TRX-CTRL › 電腦耳機）。開啟降噪（Ctrl+Shift+N）時，在 SSB、AM 和 FM 中經過 RNNoise。
- **話筒和訊息**：在 SSB、AM 和 FM 中，PTT 期間電腦話筒的聲音送往電台；語音訊息（WAV）、AFSK 和 TUNE 經網路音訊傳送，並優先於話筒。
- **全景顯示**（寬頻資料流，可選）：電台的頻譜，前提是伺服器提供（在伺服器上：Impostazioni › Panadapter）。全景顯示的來源：«Spettro della radio»（電台頻譜）。

> ⚠ 重要: 遠端電台的音訊只能從**連線電腦的**耳機或揚聲器聽到。電台在遠處：它的耳機插孔和揚聲器都在電台站。

**遠端電台的控制。** 與伺服器保持連線時，電台條下方的面板中有：
- **ATU**：電台的天線調諧器，接入或斷開（伺服器 0.6.3 或更新版本；電台未宣告此功能時不可用）；
- **FIL**：電台實際的濾波器頻寬；按一下可變更；
- **解除駐波比鎖定**：伺服器因駐波比過高停止發射時出現。請先檢查天線，再解除鎖定。

如果天線調諧器可用，**TUNE** 按鈕會啟動遠端電台的調諧。使用伺服器 **0.6.3** 時，調諧可能使發射被鎖住幾分鐘：請將伺服器更新到 0.6.4。遠端電台站的旋轉器見「旋轉器」一節（伺服器 0.6.5 或更新版本）。

**發射時不能 QSY。** 發射期間（程式的 PTT，或伺服器報告電台正在發射），頻率、模式和 split 不會改變：程式會給出提示。伺服器也會拒絕（IP-TRX-CTRL 的«發射時不改變頻率»選項）。

**準備伺服器（一次）。**
1. 在電台的電腦上安裝 IP-TRX-CTRL（0.3.6 或更高版本；已用 0.5.4 測試），設為帶電台和音訊的**伺服器**。
2. 在 **Impostazioni › PORTE APERTE SUL ROUTER**（設定 › 路由器上開放的連線埠）中選擇兩個固定連線埠：**Controllo**（控制，TCP）和 **Audio**（音訊，TCP 和 UDP），然後按 **Usa queste porte**（使用這些連線埠）。沒有固定連線埠時，伺服器每次啟動都會選新連線埠，YA-CONTEST 無從得知。
3. 從外部連線：在電台站的路由器上把這兩個連線埠轉發到伺服器電腦（或使用 VPN）。在區域網路內無需任何設定。

**連線 YA-CONTEST。**
1. **Impostazioni › Radio, keyer e audio › Collegamento**（設定 › 電台、電鍵器和音訊 › 連線）：«IP-TRX-CTRL (server remoto)»。
2. **IP-TRX-CTRL** 索引標籤：伺服器位址（IP、主機名或 VPN 位址）、控制連線埠和音訊連線埠。
3. **Abbinamento**（配對），只需一次：在伺服器上開啟«Abbina un nuovo client»（配對新用戶端），在 YA-CONTEST 中輸入 **10 位數字**（10 分鐘內有效），然後按 **Abbina**（配對）。也可以使用伺服器的 **12 位固定代碼**（如果已啟用；這樣配對的用戶端通常以**僅收聽**模式開始：需在伺服器上授權）。核對顯示的指紋（例如«BA7E 5C3B AB82 5F24»）與伺服器上的是否一致，然後按 **OK**。
4. 選擇電腦的耳機和話筒，以及 **Flusso a banda larga**（寬頻資料流）。

IP-TRX-CTRL 圖形用戶端的 MQTT 代理自動發現伺服器、連線埠輪換和 UPnP，在 YA-CONTEST 中都沒有：位址和連線埠需手動填寫。

**Flusso a banda larga: Automatico / Sempre / Mai.**（寬頻資料流：自動 / 總是 / 從不）命令和耳機音訊總是傳送；全景顯示（以及稍好的發往電台的音訊，Opus 24 而不是 16 kbit/s）只在線路承受得住時傳送。
- **Automatico**（自動，推薦）：程式每 2 秒測量一次延遲（ping）、抖動、音訊丟包以及預期音訊實際到達的比例。如果連續兩次測量中丟包超過 3 %、抖動超過 40 ms、延遲超過 400 ms，或到達的音訊少於 85 %，寬頻就會**暫停**：只保留命令和耳機音訊。線路良好 10 秒後恢復（丟包低於 1 %、抖動低於 20 ms、延遲低於 250 ms）；每次新的暫停都會把等待時間加倍（最長 2 分鐘），以免全景顯示時有時無。這些閾值與 IP-TRX-CTRL 0.6.0 相同。
- **Sempre**（總是）：線路差時全景顯示也傳送（可能擠佔音訊頻寬）。
- **Mai**（從不）：只有命令和耳機音訊（慢速、按流量計費的行動線路）。

**底部狀態列**顯示«Remoto: banda larga»（寬頻）或«Remoto: solo comandi e audio»（僅命令和音訊，突出顯示），測量值在提示中；全景顯示中，在頻譜到達之前顯示原因（«banda larga sospesa, collegamento instabile»：寬頻已暫停，連線不穩定）。

**其他用戶端。** IP-TRX-CTRL 伺服器一次只允許一名操作員發射。如果已有人在用，YA-CONTEST 會收到«server occupato»（伺服器忙），並每 30 秒自動重試，或進入**僅收聽**模式（音訊和電台，不發射）。如果本地操作員在電台上發射，伺服器會在幾分鐘內阻止遠端發射並給出說明。

**安全。**
- 所有流量（命令、音訊、頻譜）都用 **AES-256-GCM** 加密；每個會話使用新金鑰（用配對金鑰認證的 ECDH P-256 交換：即使有人竊取金鑰，也無法解密之前錄下的會話）。
- **配對金鑰**與電台和服務的密碼一樣儲存在 YA-CONTEST 的設定中（impostazioni.json）：不要把這個檔案交給別人。撤銷存取：在伺服器上對該用戶端執行«togli l'accesso»（撤銷存取），在 YA-CONTEST 中執行«Dimentica»（忘記）。
- 數字和金鑰絕不會寫入記錄：`diagnosi/remoto.log` 中只有線路的狀態和測量值。
- 伺服器的**固定代碼**方便，但不如臨時數字安全：只給信得過的人。錯誤代碼太多時，伺服器會暫停配對。
- 伺服器開放到網際網路的連線埠只接受已配對的用戶端；使用 VPN 時無需開放。
- CW 和 PTT 始終由伺服器決定：最長發射時間、駐波保護（駐波高時阻止發射，在伺服器上解除）、本地操作員優先。

### CW 接收中的 SDRplay 和 diversity

與 NBMODES-IC8TEM 一樣，SDRplay 接收機（RSP1A、RSPdx、RSPduo…）可以在 CW 接收中配合電台使用。需要 SDRplay 的 API，從 SDRplay 網站安裝：YA-CONTEST 不包含它。在 **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW**（設定 › 電台、電鍵器和音訊… › CW 接收中的 SDRplay） 中開啟，同時 CW 解碼器需開啟。

- SDR 自動跟隨電台的頻率。它的中心位於訊號旁 25 kHz 處，這樣中心的干擾不會蓋住訊號。
- **LO lock**（預設開啟，與 SDRuno 的 LO LOCK 按鈕相同）：SDR 的中心（LO）保持不動，只有通道移動；只有當頻率離開接收頻寬時才重新置中。關閉：當訊號接近中心時也會重新置中。
- 從 IQ 中取出 CW 通道，濾波器寬度與電台相同，音調（pitch）也相同。
- **Diversity** 開啟：電台和 SDR 一起工作。程式持續測量兩者之間的延遲（音效卡對 USB）並加以補償；每 10 ms 解碼器收聽訊號較好的接收機，當其中一個出現衰落時在不到五分之一秒內切換。CW 行中顯示哪一個在接收、兩者的訊雜比和延遲。
- Diversity 關閉：解碼器只收聽 SDR。

> ℹ 說明: Diversity 使用來自音效卡的電台音訊。對於網路電台（LAN 音訊），可以單獨使用 SDR。

**TCI 和 ExtIO。** 全景顯示和 skimmer 的 I/Q 訊號源有四種：SDRplay、IC-7610（見下文）、TCI 和 ExtIO。在 **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q**（設定 › 電台、電鍵器和音訊… › 全景顯示 › I/Q 訊號源）中選擇。

- **TCI（SunSDR 及相容設備）**：I/Q 由 ExpertSDR 經網路送來，不需要其他程式。在 ExpertSDR 中啟用 TCI，檢查 **Indirizzo TCI**（TCI 位址），然後選擇 **TCI: ricevitore**（TCI：接收機，0 = 第一個）和 **TCI: larghezza dell'I/Q**（TCI：I/Q 頻寬，48、96、192 或 384 kHz）。頻譜的中心就是 ExpertSDR 的中心；只有當電台頻率超出接收頻段時，YA-CONTEST 才會移動它。連線中斷時會自動重試。
- **ExtIO（Winrad/HDSDR 的 DLL，僅限 Windows）**：在 **ExtIO: DLL del ricevitore**（ExtIO：接收機 DLL）中填寫廠商提供的 DLL 的路徑，32 位元或 64 位元均可。YA-CONTEST 不附帶該 DLL，它在獨立的程式中執行：即使它當掉，日誌也照常運作。**ExtIO: finestra della DLL**（ExtIO：DLL 視窗）顯示它的控制介面（增益、天線、取樣率）；它的設定會儲存下來供下次使用。

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…**（檢視 › 全景顯示（SDRplay / IC-7610）…）開啟一個單獨的視窗（可移到另一個螢幕），顯示 SDR 接收的整個頻段（預設 192 kHz）的頻譜（上）和瀑布圖（下），在 CW 之外也可使用：如果 SDR 尚未開啟，會為全景顯示而開啟。視窗只在您選擇時才開啟：如果所選的訊號源不存在，就使用電台的頻譜；連頻譜也沒有時，則使用電台的音訊。

- 上方的刻度是真實頻率，使用變頻器（電台的或 SDR 的）時也一樣；
- **橙色線**是電台的頻率；滑鼠下的虛線顯示該點的頻率；
- **點按**某個訊號：電台轉到該頻率（使用電台的變頻器時，轉到正確的中頻）；
- **縮放**：頻譜寬度選單（**全部**、100、50、20、10、5 或 **3 kHz**）把頻譜收窄到電台頻率周圍；也可以用 **+ / −** 或 **Ctrl + 滾輪**。大約 30 kHz 以下，使用 SDR 或 IC-7610 的 I/Q 時，頻譜會重新以更高解析度計算，相距 50 Hz 的兩個 CW 電台可以分開看到；如果收到的是電台已經做好的頻譜，則只放大圖形。畫面跟隨電台，所選寬度保持不變；
- **滾輪**：刻度的動態範圍（20 到 100 dB）；**Shift + 滾輪**：基準電平；
- **LO lock** 開啟時，電台在接收頻段內移動期間視窗保持不動；只有當頻率超出邊緣時才移動。

**從全景顯示進行異頻（split）。** 在頻譜的某一點上**按右鍵**：電台在該頻率發射，接收仍保持在原處（使用 VFO B 的 split，透過 Hamlib 或 rigctld）。發射頻率是**紅色虛線**（下方和頂部列中顯示 «TX» 和頻率）。關閉 split：**在紅線上按右鍵**或按 **Split off** 按鈕。如果禁止在信標頻段內發射（**Impostazioni › Radio, keyer e audio… › Transverter › Beacon**（設定 › 電台、電鍵器和音訊… › 變頻器 › 信標）），在這些頻段內的 split 會被拒絕並提示；split 時信標禁發檢查的是發射頻率而不是接收頻率。發射期間不能 split。

**頻譜上的 spot。** 叢集的 spot 顯示在頻譜上方其頻率處，與 band map 中相同：呼號依狀態著色（乘數、重複加刪除線、新），標籤分多行排列以免重疊（放不下的在頻率處留一短橫）。**按一下呼號** = QSY、呼號填入輸入欄位並進入 S&P，與 band map 中相同；滑鼠停在標籤上會顯示發 spot 的人和備註。列中的 **Spot** 框可將其隱藏。

**VHF 競賽：ON4KST 聊天和叢集。** 當 **YA-CONTEST-VHF** 模組開啟並連線到 ON4KST 聊天時，包含競賽波段頻率的訊息（«QRV 144.300»、«cq 144,050 cw»、«144300»，以及在目前波段有效的縮寫 «.370»）會傳到全景顯示：該電台以**紫色**標籤和邊框顯示在頻譜上。在 VHF 競賽中（50 MHz 及以上波段），右側有一**欄**顯示帶頻率的 ON4KST 訊息（標為 KST）和該波段的叢集 spot，最新的在上方；按一下一行 = QSY 並把呼號填入輸入欄位。**Elenco**（清單）框可顯示或隱藏該欄。如果不希望聊天文字移動電台，請在 VHF 模組的設定中關閉 **識別訊息中公布的頻率**。

**速度、平均和顏色。** 在全景顯示的列中，以及在 **Impostazioni › Radio, keyer e audio… › Panadapter**（設定 › 電台、電鍵器和音訊… › 全景顯示）中：

- **righe/s**（行/秒）：瀑布圖速度（每秒 2 到 40 行）；
- **media**（平均）：頻譜在約 N 行上取平均（1 = 不平均）：更平穩的曲線更容易看出弱訊號；
- 瀑布圖**colori**（顏色）：**blu notte**（夜藍）（預設）和 **NBMODES default**，與 NBMODES-IC8TEM 相同，然後是經典、火焰、灰階、螢光、彩虹；頻譜曲線與 NBMODES-IC8TEM 一樣為綠色。
- **scala fissa**（固定刻度）（不會自動調整）：**基準電平**（dB）是瀑布圖最暗的顏色和頻譜的底部，**動態範圍**（dB）從基準電平到最亮的顏色。**base − / base +**（或 **Shift + 滾輪**）移動基準電平，**滾輪**改變動態範圍；**base = rumore**（基準 = 雜訊）把基準電平一次性設在目前雜訊略下方，之後保持固定。**Auto** 框（預設關閉）讓基準電平跟隨雜訊。電平和動態範圍會儲存。

開啟時瀑布圖從上往下填滿：在歷史紀錄到達底部之前，下方顯示調色盤中最低的顏色。勾選**永遠可見**後，全景顯示會隨程式在原位置自動重新開啟，並保持在主視窗之上。**檢視 › 日誌在上，頻譜在下**將兩個視窗上下排列占滿整個螢幕（需要高度至少 1000 點的螢幕）。

**CW 解碼器（skimmer）。** 無論 HF 還是 VHF，在包含 CW 的競賽中，四種 I/Q 訊號源都可使用：只要 SDR 在接收（全景顯示開啟或從 SDR 接收 CW），YA-CONTEST 就會自動解碼整個接收頻段內的 CW：找出雜訊之上的窄載波（最強的優先，預設最多同時 24 個），用經典解碼器分別解碼並從中擷取呼號。**對方不必在呼叫 CQ：** 在通聯過程中讀到的呼號也會標出，即使天線朝向別處、你只能聽到其中一方。這樣你就可以轉動天線，嘗試與其中一方通聯。呼叫 CQ 的電台帶**實心**菱形和 «CQ» 字樣；正在通聯的電台帶**空心**菱形和 «in QSO»（通聯中）字樣（並不總能知道兩者中誰在發射：«IK1ABC 599012» 是由 IK1ABC 的對方發出的）。每個呼號都會經過**驗證**：如果是已知呼號（MASTER.SCP、網格座標資料庫、日誌、band map、ON4KST 聊天），立即進入；如果是未知呼號，只有讀到過兩次或正在呼叫 CQ 時才進入，並帶 «?»，直到相隔一分鐘以上再次聽到它為止。同一頻率上對已驗證電台的錯誤抄收會被捨棄。緊接著發送的網格座標放在旁邊（SKM JN45）。skimmer 的 spot 在呼號前有一個**淺藍色菱形**（實心或空心），右側有 «SKM» 和速度；在全景顯示中標籤帶虛線框，側邊欄中標為 SKM。頻率是載波的真實頻率（含變頻器）。以 **/B** 結尾的呼號是**信標**，信標頻段（144,400–144,500、432,400–432,490、1296,800–1296,994 MHz）中的所有解碼也都是：以**琥珀色**斜體顯示，並帶 «beacon» 字樣；它們既不是新的也不是乘數，Ctrl+上/下會跳過它們，按一下只讓電台過去收聽，不會把呼號填入輸入欄位。如果它處於關閉狀態，當頻譜上出現 CW 訊號時會**自動開啟**（設定中的 **CW Skimmer 自動開啟**）；若手動關閉，則直到下次啟動前保持關閉。全景顯示列中的 **Skimmer CW**（CW 解碼器）框用於開啟或關閉（旁邊顯示：開啟的通道數和找到的呼號數）；在 **Impostazioni › Radio, keyer e audio… › Panadapter**（設定 › 電台、電鍵器和音訊… › 全景顯示）中還有**通道**數和**最小 SNR**（預設 10 dB，在約 100 Hz 的通道內測量）。在 500 Hz 頻寬內高出雜訊約 6 dB 的訊號可以很好地解碼；更弱時，或在強 QSB 和不規則手鍵時，可能遺失或弄錯字元：band map 中帶 «?» 的呼號可能有誤（它不在 MASTER.SCP 中，但有相似的呼號）。

**SSB 語音。** 在有 SSB 的競賽中開啟全景顯示時，程式會從頻譜識別出哪裡有人講話（不收聽語音），並在頻段圖的該頻率上放置 **SSB?**。如果佔用寬度達到 1500 Hz，該頻率即歸為 SSB：標記變為 **SSB**，旁邊標出寬度，並在頻譜上顯示佔用的區段。按一下（或 Ctrl+Up/Down）即可將電台調到那裡，欄位中不填寫任何內容。標記不表明是誰：在已通聯電台的頻率上也會出現，因為可能是另一個電台。最後一次語音 20 秒後消失，有人再次講話時重新出現。可在 **篩選 › 標示全景顯示上看到的語音 (SSB?)** 中關閉；秒數在 **設定 › 網路… › 頻段圖** 中修改。需要訊號高出雜訊約 6–10 dB，且頻譜寬度至少 12 kHz；頻率誤差約在 100–200 Hz 以內。也可從 VHF 模組的全景顯示使用。

**RTTY 解碼器（skimmer）。** 使用同樣的四種訊號源，在包含 RTTY 的競賽中，它會找出間隔 170 Hz 的音調對，並以 45.45 Bd 同時解碼最多 8 個電台。呼號按與 CW skimmer 相同的規則進入 band map，備註為 «RTTY»。spot 的頻率是 **mark** 的頻率：無論是 FSK 還是 LSB 上的 AFSK，按一下後電台都會調到正確的位置。它用 **Skimmer RTTY**（RTTY 解碼器）框單獨開啟或關閉，該框位於全景顯示列和設定中。

**Kenwood 和 Yaesu 的電台頻譜。** 來源選擇«Spettro della radio»（電台頻譜）時，這些機型的頻譜示波器也能顯示在全景顯示中。CAT 照常運作。

- **Kenwood TS-890S 和 TS-990S 經網路**：只需 LAN 連線。這是最快的方式。
- **Kenwood TS-890S 和 TS-990S 經 USB**：需要共用連線埠（內部橋接），電台和設定中都要設為 115200 鮑。TS-890S 每秒大約只送一行：用來觀察波段沒問題，但不適合 skimmer。電台上的頻譜必須處於開啟狀態；在 TS-890S 上請關閉 EXPAND。
- **Yaesu FT-710**：頻譜從同一條 USB 線輸出，但需要 FTDI 的 **D2XX** 和 **LibFT4222** 函式庫。請從 FTDI 網站下載（YA-CONTEST 不附帶），並把所在資料夾填入 **Yaesu FT-710: librerie FTDI**（Yaesu FT-710：FTDI 函式庫）。在電台上把 **SCU-LAN10** 設為 ON（OPERATION SETTING › GENERAL），關機再開機，然後拔下並重新插上 USB 線。每秒大約收到 11 行。
- **Yaesu FTDX10 和 FTDX101**：USB 線上不輸出頻譜。需要接在後面板 ACC 插座上的轉接器，例如 MM5AGM 的 Yaesu_ACC_Spectrum 專案中的那種。在 **Yaesu: porta dell'adattatore**（Yaesu：轉接器連接埠）中選擇它的連接埠：它與 CAT 的連接埠不同。每秒收到 25 行；FTDX101 顯示的是 Main 接收機。
- **Yaesu FTX-1 和 FT-991**、**Kenwood TS-590**：不向電腦傳送頻譜。不支援網路盒 SCU-LAN10。

> ⚠ 注意: 這些訊號源只用模擬電台測試過，Yaesu 的還用真實電台的錄製資料測試過，尚未在實際連接的電台上測試。請檢查頻率已知的訊號是否顯示在正確位置。

**利用頻譜示波器的 CW 解碼器（測試版）。** 適用於能顯示頻譜但無法讓你收聽該頻譜的電台，例如 IC-7300。不需要 SDR，它從頻譜示波器的資料行中讀出 CW：經 USB 輸出示波器資料的 Icom（IC-7300、IC-7300MK2、IC-705、IC-7610、IC-7760、IC-7850/7851、IC-9700、IC-905、IC-R8600）、連網的 Icom、IP-TRX-CTRL，或上面列出的 Kenwood 和 Yaesu 電台。來源選擇«Spettro della radio»（電台頻譜）：當頻譜寬於 3 kHz 時解碼器會自行開啟，可用 **Skimmer CW dallo scopio (beta)**（利用頻譜示波器的 CW 解碼器（測試版））框將其關閉。Icom 經 USB 使用時，需要共用連線埠（內部橋接）、115200 鮑，並在電台上把 **CI-V USB Port** 設為 «Unlink from [REMOTE]»。使用 DeepCW 時，可讀的最高速度約為每秒每一行對應每分鐘一個詞（25 行時約每分鐘 25 個詞）；使用經典解碼器（Windows 7 上唯一可用的解碼器）時約為其一半。框旁邊顯示每秒收到的行數和最高速度。

**SDR sulla presa IF della radio**（電台 IF 輸出上的 SDR）。有些電台帶有供 SDR 使用的 IF 輸出：Elecraft K3 在 8215 kHz。訊號源選擇 SDRplay 或 ExtIO，勾選 **SDR sulla presa IF della radio**（電台 IF 輸出上的 SDR），並在 **IF della radio (kHz)**（電台的 IF，kHz）中填入頻率。即使你 QSY，SDR 也停在 IF 上不動：真實頻率由程式計算。在頻譜上按一下會讓電台移動正確的差值，skimmer 的 spot 帶有各電台的真實發射頻率。

- **Verso dello spettro sulla IF**（IF 上的頻譜方向）：如果比電台頻率高的電台顯示在下方，請選擇相反的方向；
- **Tara qui**（在此校準）：電台會隨模式和濾波器把 IF 稍微移動一點。把一個強電台調準（SSB 和 RTTY 中用載波，調到零拍），然後按全景顯示列中的 **Tara qui**：程式測量差值，並為該模式儲存。修正值也可以在設定中手動填寫。

**Icom 的 12 kHz IF（測試版）。** IC-7300、IC-7300MK2、IC-705 和 IC-9700 可以在 USB 線上輸出 12 kHz 的 IF 來代替音訊。使用訊號源«IF 12 kHz di una Icom sul cavo USB»（USB 線上 Icom 的 12 kHz IF）時，可以看到並解碼電台周圍約 10 kHz。這個輸出位於濾波器之後，而 CW 下濾波器很窄：因此電台以 **AM** 接收，每次發送訊息時回到 **CW**，之後再回到 AM。所以訊息開始時會略有延遲。CW 從電腦的耳機收聽，而不是從電台。離開 CW 或關閉全景顯示後，電台恢復原狀。

**IF 隨模式自動開關。** 切換到 CW 時，程式先從電台讀取 USB 輸出是否已經是 IF，只在需要時才變更。離開 CW 時，它把輸出恢復為音訊（AF），並確認電台確實已執行。回到 CW 時 IF 會自動重新開啟。如果程式異常關閉而電台停留在 AM，下次啟動時會把它恢復到 CW 並給出提示。啟用 **Icom IF 12 kHz: anche in RTTY (beta)** 後，以上各項同樣適用於 RTTY。

**異頻時誰在呼叫你。** 在 HF 的 RUN 狀態下開啟異頻時，全景儀的 **Elenco** 欄顯示誰在呼叫你：呼號、頻率和強度。倍數台和新台排在前面；已通聯的以灰色排在最後。按一下即可在那裡收聽，呼號填入欄位；發射頻率不變。必須開啟 skimmer。

**電台的音訊。** 只顯示濾波器的約 3 kHz。當其他訊號源全都沒有時，它是備用方式；此時由音訊 skimmer 工作（第 7 章）。

**如果所選的訊號源不存在或停止**，全景顯示會自行切換到備用方式。當訊號源恢復時，程式會發出提示並停止全景顯示：方便時按列中的 **Riapri con…**（重新開啟，使用…）。

> ⚠ 注意: IF 輸出和 12 kHz IF 僅用模擬的訊號和電台測試過。第一次試用時，請確認一個頻率已知的電台出現在正確的位置。

關閉視窗時，如果 CW 不需要，SDR 會關閉。

### IC-7610：用於全景顯示和解碼器的 USB 3 連接埠 I/Q

IC-7610 背面有一個 **USB 3** 插座，輸出接收機的 I/Q：每秒 1,92 百萬個取樣，即電台頻率兩側約 **±960 kHz**。YA-CONTEST 可以用它取代 SDRplay 作為**全景顯示**以及 **CW 和 RTTY 解碼器**的訊號源：同樣的頻譜、瀑布圖、spot 標籤，按一下 = QSY，右鍵 = split，縮放。在 HF 上幾乎可以看到整個波段；在 VHF 上，電台工作在轉頻器的中頻時，藉助電台的轉頻器設定（**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio**，設定 › 電台、電鍵器和音訊… › 轉頻器 › 在電台上），刻度顯示真實頻率（144 MHz，而不是 28 MHz）。使用 IC-7610 時，解碼器的工作範圍為電台頻率兩側約 ±200 kHz（供解碼器使用的 I/Q 降為 480 kS/s，以免加重電腦負擔）。diversity 中的 CW 通道仍只屬於 SDRplay。

**需要什麼。**

- **FTDI 的 D3XX 驅動程式**（IC-7610 的 USB 3 插座是一顆 FTDI FT60x 晶片，«IC-7610 SuperSpeed-FIFO Bridge»，USB 0c26:0029）。由使用者從 FTDI 網站（«D3XX drivers» 頁面）自行安裝：Windows 上為 FTD3XX.dll，Linux 上為 libftd3xx.so，macOS 上為 libftd3xx.dylib。**它不包含在 YA-CONTEST 中**，程式只在其存在時才載入；沒有它時，IC-7610 全景顯示會提示缺少，程式其餘部分照常運作。Icom 也在其用於 HDSDR 的 I/Q 套件中提供該驅動程式（需以已安裝的版本核實）。
- 一條**好的 USB 3 纜線**，**直接**連到電腦，不經集線器。如果裝置過一會兒消失，請重新插拔纜線，或關閉再開啟電台。
- 電台的 CAT 照常連接（USB 2、LAN 或 COM）：頻譜中心是透過 CAT 讀取的頻率。
- 不得有其他程式（HDSDR 或類似程式）同時占用 I/Q 連接埠。

**設定**（**Impostazioni › Radio, keyer e audio… › Panadapter**）：

- **Sorgente I/Q**（I/Q 訊號源）：選擇 **IC-7610 (USB 3 I/Q)**；
- **IC-7610: libreria D3XX**（IC-7610：D3XX 程式庫）：留空 = 在標準路徑中尋找該程式庫；否則填寫檔案（例如 `C:\Program Files\FTDI\FTD3XX.dll`、`/usr/local/lib/libftd3xx.so`）或包含它的資料夾。旁邊會顯示是否找到了該程式庫；
- **IC-7610: spostamento del centro (Hz)**（IC-7610：中心偏移）和 **IC-7610: spettro invertito**（IC-7610：頻譜反轉）：見下文。

開啟全景顯示時，YA-CONTEST 開啟 USB 3 插座，開啟電台的 I/Q 輸出（CI-V 指令 1A 0B 01），並在關閉時總是將其關閉（1A 0B 00），結束程式時也是如此。如果沒有電台或纜線脫落，全景顯示會提示並每 3 秒自動重試。電台改變頻率時，頻譜中心隨之移動，瀑布圖橫向滑動而不是重新開始。

**首次接電台試用時需核實。** 有兩件事在沒有 IC-7610 的情況下無法測試：

1. **中心在哪裡。** YA-CONTEST 把透過 CAT 讀取的電台頻率（VFO MAIN）當作 I/Q 的中心。調諧一個已知訊號（信標、校準器載波、零差拍的 CW 電台），看電台的橙色線是否落在訊號上。如果訊號偏移了一個固定量，把差值填入 **spostamento del centro (Hz)**（I/Q 中心高於電台頻率時為正）。也要檢查 I/Q 跟隨的是 MAIN 還是 SUB 接收機，以及電台顯示的頻率（例如在 CW 或使用 RIT 時）；如果跟隨 SUB，請把工作頻率放在 MAIN 上。
2. **頻譜反轉。** 把電台頻率調高幾 kHz：頻譜上的訊號應向左移動。或者把電台調到已知訊號下方幾 kHz：訊號應出現在橙色線右側。如果相反，請勾選 **spettro invertito**。

**Linux：USB 裝置的權限。** 沒有權限時 IC-7610 會出現但無法開啟（全景顯示會提示）。以系統管理員身分建立檔案 `/etc/udev/rules.d/60-ic7610.rules`，寫一行只給你的使用者所屬群組存取權限，而不是給所有人（不要用 `0666`）：

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

然後執行 `sudo udevadm control --reload-rules && sudo udevadm trigger`，檢查你是否在該群組中（`groups`；如果不在：`sudo usermod -aG plugdev $USER` 並重新登入），再重新插上纜線。也可以不用 `plugdev`，而用一個只有你的使用者所屬的專用群組。

> ℹ 說明: USB 3 插座的協定（CI-V 指令走管道 0x02，回應走 0x82，16 位元 I/Q 走 0x84）出自 Christoph Berg DF7CB 的 ic7610ftdi 文件（MIT 授權）。在環境變數中設定 YA_FAKE_IC7610=1 時，IC-7610 全景顯示使用模擬電台，以便在沒有電台的情況下試用介面。

### 變頻器（Transverter）

在 **Impostazioni › Radio, keyer e audio… › Transverter**（設定 › 電台、電鍵器和音訊… › 變頻器） 中：

- **Sulla radio**（在電台上）：電台工作在中頻（例如 28 MHz），變頻器轉換到波段（例如以 116 MHz 本振得到 144 MHz）。程式顯示、記錄並向叢集傳送真實頻率；當你改變頻率（頻段圖、呼號欄、巨集）時，電台收到正確的中頻。
- **SDR sulla IF della radio**（電台中頻上的 SDR）（預設開啟）：接在電台變頻器中頻上的 SDR 做同樣的減法，RF − 本振：144.350 MHz、本振 116 MHz 時 SDR 調到 28.350 MHz，而不是 144.350。
- **Sull'SDR**（在 SDR 上）：在自己的變頻器後面接收的 SDR（優先於上面的核取方塊）。
- **Oscillatore sopra**（本振在上）：用於真實頻率為本振減中頻的變頻器。

### 信標

在 **Impostazioni › Radio, keyer e audio…**（設定 › 電台、電鍵器和音訊…） 中，**Beacon** 核取方塊（預設開啟）禁止在信標頻段內發射：144.400–144.500、432.400–432.490 和 1296.800–1296.994 MHz（真實頻率，使用變頻器時也一樣）。可以去那裡收聽以檢驗頻率；如果試圖發射（巨集、CW、語音、TUNE），會出現警告，電台不會進入發射。

### PTT 和延遲

| PTT | 方式 |
|---|---|
| cat | 向電台傳送 CAT 命令 |
| dtr / rts | **Porta PTT**（PTT 連線埠）的線；為空時，若 CW 使用 DTR/RTS 則用 CW 的連線埠（例如 DTR = CW，RTS = PTT），否則用 CAT 連線埠 |
| vox | 程式不傳送任何命令 |

| 延遲 | 預設 | 作用 |
|---|---|---|
| Ritardo PTT → CW（PTT → CW 延遲） | 50 ms | PTT 與第一個 CW 符號之間的等待（電台和放大器繼電器） |
| Ritardo PTT → RTTY（PTT → RTTY 延遲） | 150 ms | 第一個字元前的 mark 音調（AFSK）或 PTT 保持在 mark（FSK） |
| Ritardo PTT → voce（PTT → 語音延遲） | 100 ms | 在巨集視窗中設定；只計算 PTT 尚未等待的部分 |
| Coda del PTT（PTT 拖尾） | 30 ms | 訊息結束後 PTT 保持按下的時間 |

### TUNE

**TUNE** 按鈕發射載波，持續 **TUNE (secondi)**（TUNE 秒數，預設 5，1 至 60）設定的秒數。再次按 TUNE 或按 Esc 停止。

| 模式 | 發射內容 |
|---|---|
| CW、SSB | 電台切到 CW 並按下電鍵；使用 audio 電鍵器時傳送 CW 音調的連續音，電台保持 SSB |
| 只有經 CAT 的 CW | 在 RTTY 中以 mark 發固定載波，使用 PTT |
| RTTY | AFSK 時只發 mark 音調；FSK 時 PTT 按下，線保持在 mark |

調諧結束後電台恢復原來的模式。

### 放大器

電台視窗的 **Amplificatore**（放大器）部分：

| 型號 | 連線 |
|---|---|
| Italab (Silent Remote Control ITB) | COM，115200 |
| ACOM S 系欄（500S…2020S） | COM，9600 |
| ACOM 2000A | COM，1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200，或網路 |
| Elecraft KPA500 | COM，38400 |
| Elecraft KPA1500 | COM 38400，或網路 |
| FlexRadio PowerGenius XL | 網路 |

狀態顯示在底部狀態列：OPER/STBY/TX、波段、功率、駐波比、溫度以及可能的故障（帶 ⚠，以警報色顯示）。**按一下**狀態：OPER/STBY。**Ctrl+按一下**：重設警報。開啟 **Banda automatica**（自動波段）時放大器跟隨電台波段，發射期間不切換。

> ⚠ 注意: 放大器協定是用依據官方文件建構的模擬器測試的，沒有在真實放大器上測試。詳情見 `docs/AMPLIFICATORI.md`、`docs/ITALAB.md`、`docs/ACOM.md`。

#### 功率放大器的波段

功率放大器只在**允許的**波段上工作：型號支援的波段，減去你在 **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli**（設定 › 電台、電鍵器和音訊… › 功率放大器 › 功率放大器排除的波段） 中排除的波段（例如沒有天線的 6 m，或你不想在那裡用功率放大器的 60 m：在 Italab 上 60 m 經過 40 m 的濾波器，由你決定）。

| 型號 | 支援的波段 |
|---|---|
| ACOM S 系列、KPA500、KPA1500、SPE Expert、Italab | 160–6 m，含 60 m |
| ACOM 2000A | 160–10 m，不含 60 m 和 6 m |
| PowerGenius XL | 160–6 m，不含 60 m |

當電台轉到不允許的波段時，依照 **Fuori dalle bande ammesse**（允許波段之外）的設定：

- **STBY automatico**（自動 STBY）（預設）：功率放大器進入 STBY，不經功率放大器發射；不向該波段傳送任何波段命令。程式每次發射（CW、RTTY、語音、CW 鍵盤）之前，都會等待功率放大器確認 STBY：如果一秒內沒有確認，就不發射。
- **Blocca la trasmissione del programma**（禁止程式發射）：在你回到允許的波段之前沒有 PTT。
- **Solo avviso**（僅警告）。

開啟 **Rimetti OPER**（恢復 OPER）後，回到允許的波段時功率放大器會自動回到 OPER，但僅限於 STBY 是由程式設定的、沒有警報、且功率放大器已確認正確波段之後。發射期間從不傳送波段、STBY 或 OPER 命令。

競賽的波段**從不阻止**功率放大器：競賽之外也可以為獎狀通聯，包括 WARC 和 60 m。開啟 **Avvisa quando la banda non è del contest aperto**（波段不屬於已開啟的競賽時警告）時只顯示警告。

> ⚠ 注意: 程式只控制經過它的發射。腳踏開關 PTT、VOX 或接在電台上的電鍵，以及自行跟隨電台的功率放大器（CAT、BCD、Flex），都不在控制之內：程式只能把功率放大器置於 STBY。要可靠地阻止需要硬體（例如 KPA500 和 KPA1500 的 INHIBIT 線）。

#### ACOM 2000A：預熱、高壓和«non risponde»（無響應）

開機時 2000A 的電子管要預熱 **2 分半鐘**（ACOM 手冊第 4.1 節；如果關機後一分鐘內再開機則更短）。這段時間功率放大器保持在 STBY，只能用電台本身發射。

- 底部狀態列顯示 **RISCALDAMENTO 2:13**（預熱）並倒計時。倒計時從功率放大器的«accensione eseguita»（已開機）訊息開始，或從程式發出的開機脈衝開始。
- **OPER 保持鎖定**，直到功率放大器確認高壓：«HV ON» 訊息、切換到 OPERATE，或測得高壓超過 1000 V。如果倒計時到零仍未確認，狀態列顯示 **RISCALDAMENTO: attesa alta tensione**（預熱：等待高壓），OPER 仍鎖定。按一下 OPER 會顯示原因。
- 如果程式連線的是已開機的 2000A，高壓會在幾秒內從測量值得到（預設測量值中的«pl»對）。在得到之前，狀態列顯示 **HV non confermata**（高壓未確認）。
- 關機後（命令或遙控器按鈕），顯示 **RAFFREDDAMENTO**（冷卻）及已過的分鐘數：風扇一直運轉，直到功率放大器自行關閉。

**Amplificatore non risponde: è acceso?**（功率放大器無響應：是否已開機？）如果功率放大器（ACOM S 或 2000A）5 秒內沒有傳送任何資料，就會出現此提示。如果程式能為它開機（DTR/RTS 線，預設兩條都用），提示中有 **Accendi**（開機）按鈕：在連線埠的 DTR/RTS 線上傳送脈衝（2000A 為 3 秒，S 系列為 1 秒）。2000A 的協議沒有開機命令：需要一根把 DTR/RTS 接到開機輸入的電纜。功率放大器靜默期間，**按一下功率放大器狀態**也會為它開機，而不是切換 OPER/STBY。用命令關機後不會出現提示，但按一下開機仍然有效。

**2000A 的錯誤訊息。** 功率放大器以編號（Exx）和引數傳送錯誤。協議和官方手冊都沒有說明每個編號對應什麼文字，因此狀態列顯示«Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM»（錯誤 Exx，引數 yy：訊息在 ACOM 遙控器的顯示屏上）。真正的文字在顯示屏上。下表是 ACOM 2000A 手冊（2020 年 7 月）表 8-1 中的訊息及其譯文和建議的處理方法。V1–V4 警告（撤除激勵、激勵過大、使用者資料丟失、電池警告）已有各自的名稱。

| 顯示屏上的訊息 | 中文 | 處理方法 |
|---|---|---|
| ADC - OVERFLOW | A/D 轉換器超量程 | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | 天線控制單元故障 | 檢查 INTERFACE 插座與天線單元之間的電纜 |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | 天線繼電器在不應閉合（或斷開）時閉合（或斷開） | CTR |
| ARC FAULT | 放電（打火） | 重試；檢查電纜、切換器、天線和接地（觸點鬆動、絕緣） |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | 自動保護：已撤除激勵 | 在«REMOVE AND REDUCE DRIVE POWER»之後 10 s 內未撤除激勵 |
| BAND SWITCH SYSTEM MALFUNCTION | 波段開關故障 | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | 偏壓故障或偏壓過低 | SP5; CTR |
| CAT CONNECTION FAULT | CAT 連線故障 | 檢查 CAT 電纜以及功率放大器和電台的 CAT 設定 |
| COVER INTERLOCK OPEN | 機蓋安全開關斷開 | 檢查機蓋；SP5 |
| DETECTED RF POWER AT WRONG TIME | 在錯誤時刻出現射頻 | 附近發射機感應的功率？CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | 激勵頻率超出範圍 | 檢查電台頻率；SP5 |
| DRIVE POWER TOO HIGH | 激勵過大 | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | 簾柵極 / 屏極電流過大 | RPA |
| FREQUENCY VIOLATION | 不允許的頻率 | 該波段需要經銷商開通（執照） |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | 前 / 後電子管排風溫度過高 | 保持進風口（後部）和出風口（電子管上方）通暢；RPA |
| G1: EXCESSIVE GRID CURRENT | 控制柵極電流過大 | RPA |
| G2: CURRENT TOO HIGH | 簾柵極電流過高 | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | 簾柵極電路故障 | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | 簾柵極電壓過高 / 過低 | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | 燈絲電流 / 電壓超限 | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | 等待時間開始前燈絲已通電 | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | 高壓過高 / 過低 | RETE |
| HV TOO LOW AT POWER ON | 開機時高壓過低 | 檢查變壓器接線（ACOM 手冊第 2.3 節）；RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | 應為零時出現簾柵極 / 控制柵極 / 屏極電流 | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | 輸入繼電器應斷開時閉合 | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE 電容故障 | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | 儲存資料丟失：檢查電池 | ACOM 手冊第 8.2 節 |
| LOW BATTERY DATA IS IN DANGER | 電池電量低，資料有風險 | ACOM 手冊第 8.2 節 |
| LOW AIRFLOW | 風量不足 | 保持進風口通暢；RPA |
| LOW GAIN | 增益低 | RPA；檢查電台輸出與功率放大器輸入之間的電纜 |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | 微處理器衝突 / QSK 故障 | SP5（QSK 還需 CTR） |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | 電機電壓過高 / 過低 | RETE（過低時也檢查變壓器） |
| REFLECTED POWER TOO HIGH | 反射功率過高 | 檢查電纜、切換器、天線和接地；把天線調到駐波最小或使用天線調諧器；換一副天線試試；附近發射機感應的射頻？ |
| REMOVE AND REDUCE DRIVE POWER | 撤除並減小激勵 | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | 應為零時屏極 / 柵極上有射頻 | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | 等待結束前簾柵電壓已加上 | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | 內部電源超限 | RETE |

縮寫：**SP5** = 關閉功率放大器 5 分鐘後重試；**RPA** = 減小電台激勵並執行 AUTO TUNE；**RETE** = 檢查市電電壓，以及是否與電壓選擇器一致；**CTR** = 檢查從電台到 KEY-IN 輸入的控制電纜。


### 天線旋轉器

在 **設定 › 天線旋轉器…** 中可設定一到四個旋轉器。舊版本中設定的旋轉器會自動成為旋轉器 1。沒有旋轉器時，主視窗保持原樣。

| 類型 | 連線 |
|---|---|
| 這台電腦上的 YA-ROT | 透過連線埠 12000 傳送 UDP 命令，透過 12001 回傳位置（YA-ROT 中必須開啟 «PstRotator» 監聽） |
| 網路上的 YA-ROT 伺服器 | rotctld 協定：第一個旋轉器用連線埠 4533，第二個用 4534…… |
| 遠端電台站 (IP-TRX-CTRL) | 伺服器的旋轉器 1–4，或全部同時，使用與電台相同的連線（伺服器 0.6.5 或更新版本） |
| Hamlib | 旋轉器的 Hamlib 型號和連線埠 |
| GS-232、SPID、EasyComm、Prosistel、DCU-1 | 序列埠 |
| PstRotator | UDP 命令（預設 127.0.0.1:12000） |
| N1MM 格式 | UDP，連線埠 12040 |

**每個旋轉器的設定**：名稱、顏色（地圖上的指針和波瓣）、**適用波段**（全部不勾選 = 所有波段）、波瓣寬度、雙向天線、讀數校正，以及同時轉動時的**偏移**（180 = 天線反向安裝）、俯仰（如果旋轉器支援）。**緩啟緩停**讓旋轉器平緩啟動和停止：先以 50% 速度，再到 75%，然後 100%，到位前依相反順序減速，每一段的秒數可自行設定。適用於 Yaesu GS-232B 和 rotctld（YA-ROT server）：其他控制器沒有速度指令。

**面板。** 電台條下方的一行：左側是所控制的旋轉器（**全部** = 目前波段的旋轉器）、手動輸入度數的欄位（帶俯仰時：`120/35`）、**±°**（兩個方向 1、2、5、10 度步進：連續點擊會累加）、**→ DX**、**LP**（長路徑）、**⟲** 和 **⟳**（自由旋轉）和 **STOP**；然後每個旋轉器有一個框，顯示方位盤、位置、目標，如果有多個旋轉器，還有各自的 **→ DX** 和 **STOP**。可在**選項**索引標籤中關閉。使用**自由旋轉**時，天線沿該方向轉動，直到按 STOP，或到達行程終點或禁區邊界；需要能回報位置的旋轉器。50 MHz 及以上，當輸入的電台在波束外時，STOP 旁會出現提示，或顯示 VHF 模組建議的方向：**轉動**將天線轉到那裡。開啟選項中的**強風**（預設關閉）後，程式每一刻鐘從 Open-Meteo 讀取風況，超過門檻時建議將天線順風擺放；天線不會自行轉動。

| 鍵 | 作用 |
|---|---|
| Alt+L / Alt+Shift+L | 將本波段的旋轉器轉向呼號欄中的電台 / 長路徑 |
| Ctrl+Shift+B | **停止所有旋轉器** |

**禁區。** 以度為單位按順時針方向書寫，用「;」分隔：`300-20; 90-110`。旋轉器不會轉到禁區；直接控制時，會選擇不穿過禁區的路徑；如果沒有這樣的路徑，則不轉動，程式會給出提示。使用 YA-ROT、PstRotator、N1MM 格式和遠端伺服器時只檢查目標，因為路徑由它們決定。

**安全。** 如果旋轉器已收到命令而位置在 10 秒內沒有變化，或轉動超過 120 秒，程式會將其停止並提示（**旋轉器卡住**和**最長轉動時間**，0 = 關閉檢查）。需要能回報位置的旋轉器。

如果旋轉器完全沒有轉動，可能是命令遺失了：程式會先提示並重送兩次，然後才將其停止。停止前的總時間維持不變。

> ⚠ 重要: 程式的 STOP 和檢查不能取代旋轉器的限位開關。

**自動轉動**（**選項**索引標籤）：可分別為 HF、50 和 70 MHz、144 MHz 及以上在**從不**、**僅在波束外時**和**總是**之間選擇。HF 預設為**從不**，之前啟用過它的使用者在 50 MHz 及以上仍維持啟用。當呼號欄中電台的網格座標已知時（手動輸入、來自呼號歷史或 KST 聊天），停止輸入 1.2 秒後旋轉器會轉向該電台；差值小於 3° 時不轉動。在經月面反射的競賽中，它從不自行轉動：這時旋轉器面板上有**月球**按鈕。按一下後天線在方位和俯仰（如果旋轉器支援）上追蹤月球，每 2° 移動一次（步進和最小仰角在選項中設定）；月球過低時會等它升起。按 STOP 或對旋轉器下達任何其他指令即停止追蹤。名稱中帶 EME 或 MOON 的競賽（如 ARRL EME）會顯示此按鈕。

**行程和 overlap。** 行程的起點和終點預設為 0 到 360°。有些旋轉器可以轉過一整圈，最多到 450°（例如帶 GS-232 的 Yaesu G-450/G-800/G-1000、許多 SPID）：**行程終點**超過 360 時，程式從目前位置走**最短路徑**。如果天線在 400°（即 overlap 中的 40°），要求轉到 30°，旋轉器會轉到 390°，而不是倒轉 370°；從 350° 轉向 10° 時經過正北，停在 370°。適用於 GS-232、SPID、EasyComm 和 Hamlib（請確認該型號接受大於 359° 的值）。**行程限位在南方**用於可越過正北的旋轉器。YA-ROT、PstRotator 和遠端伺服器自行管理行程。

### SO2R：OTRSP 裝置

YA-CONTEST 用 **OTRSP** 協議（K1XM 的 Open Two Radio Switching Protocol）控制 SO2R 切換器：YCCC SO2R Box、SO2RDuino、PIEXX SO2RXlate、SO2R MINI 等。在 **Impostazioni › Radio, keyer e audio › SO2R**（設定 › 電台、電鍵器和音訊 › SO2R）中設定。

| 核取方塊 | 預設 | 作用 |
|---|---|---|
| Dispositivo（裝置） | 無 | OTRSP |
| Porta COM del dispositivo（裝置的 COM 連線埠） | | 切換器的序列埠（也可以是虛擬序列埠） |
| Velocità（速率） | 9600 | 按協議為 9600 8N1 |
| Cuffie（耳機） | 只聽有焦點的電台 | 單聲道（RX1/RX2）、電台 1 在左的立體聲（RX1S/RX2S）、反向立體聲（RX1R/RX2R） |
| Banda al dispositivo（波段發給裝置） | 關 | 每次換波段時傳送 BAND1 和 AUX1，帶 Yaesu BCD 碼（160 m = 1，80 = 2，40 = 3，30 = 4，20 = 5，17 = 6，15 = 7，12 = 8，10 = 9，6 m = 10），供用作波段解碼器的輔助輸出使用 |

程式做的事：

- 啟動時詢問名稱和韌體（**?NAME**、**?FW**）並顯示在狀態列；有些裝置不回答，命令照樣傳送。然後傳送 **TX1** 以及為有焦點的電台選擇的耳機方式。
- 程式**每次發射之前**（CW、RTTY、語音、TUNE）把發射焦點切到要發射的電台（TX1/TX2），並等待繼電器 20 ms。**發射期間絕不切換**：命令會被拒絕。
- 耳機按所選方式跟隨有焦點的電台。如果裝置不支援立體聲或反向立體聲，就用它支援的方式（協議規定）。
- 如果裝置要求中斷發射（**$AB** 事件，例如你在 PTT 期間在其面板上換了電台），程式會中斷發射。
- PTT 和 CW 可以經同一連線埠的 RTS（PTT）和 DTR（CW）線：在 **Trasmissione**（發射）索引標籤中為 PTT（rts）和 CW（dtr）選擇該連線埠。

**Prova manuale**（手動測試）：**Prova manuale…**（手動測試…）按鈕開啟一個面板，有 TX1、TX2、RX1、RX2、RX1S、RX2S、RX1R、RX2R、AUX1 輸出，以及查詢«?»（ping）、?NAME、?FW、?TX 和 ?RX。下方是連線埠收發內容的記錄。它使用已開啟的裝置，或開啟視窗中選擇的連線埠。

> ⚠ 注意: 目前 YA-CONTEST 只控制**一部電台**：焦點總在電台 1，電台 2 只能從手動面板測試。完整的 SO2R 還缺少第二部電台（CAT）、第二個輸入行、切換焦點和立體聲的按鍵（如 DXLog 的 Ctrl+Alt）以及兩部電台交替 CQ。協議是用模擬裝置測試的，沒有用真實的切換器測試。

## 11. 叢集和報告

在 **Impostazioni › Rete…**（設定 › 網路…）的 **Cluster / RBN / skimmer**（叢集 / RBN / Skimmer）部分，從清單中選擇一個節點：58 個帶 CW/RTTY Skimmer 的公共節點（檔案 `data/clusters.csv`），依次為 RBN 伺服器、義大利節點、歐洲節點和世界其他地區節點。名稱旁註明 Skimmer 類型。也可以選擇兩個**自訂位址**（host:port）之一。開啟 **Connetti all'avvio**（啟動時連線）後，程式用你的呼號登入；預設關閉。

| 活動 | 推薦節點 |
|---|---|
| CW 競賽 | 帶 CW Skimmer 的就近節點 |
| RTTY 競賽 | `telnet.reversebeacon.net:7000`，或啟用 RTTY 的叢集（CC Cluster `SET/SKIMMER`，DXSpider `SET/SKIMMER CW RTTY`） |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

競賽期間 RBN 報告每分鐘達數百條：最好使用在伺服器端設定了過濾的就近節點。過濾命令見 `docs/CLUSTER.md`。

### 頻段圖

**Bandmap e cluster**（頻段圖和叢集）面板顯示當前波段最近 30 分鐘的報告（最多 200 條），像 QARTest 一樣顯示在直立標尺上各自的頻率處：

- **左側標尺**標有頻率；**點按標尺**：電台轉到該頻率（滑鼠下的提示會說明去往何處）；
- **橙色線**：電台的頻率；頻段圖跟隨它；
- **滾輪**：捲動波段；**Ctrl + 滾輪**或標題中的 **+ / −** 按鈕：縮放（選擇會保留）；
- 相鄰的標籤不會重疊：它們下移一行，並以一條短線指向真實頻率；
- 在所有自動版面中，頻段圖都是左側第一欄；
- **Ctrl+A**：顯示或隱藏頻段圖（在大版面中該欄關閉，日誌變寬）；
- 在 **Impostazioni › Rete…**（設定 › 網路…） 的 **Band map** 部分：**順序**（由上而下頻率遞增或遞減）和**空閒區段**：勾選後，距離任何報告至少 500 Hz（CW、RTTY、數位模式）或 3.5 kHz（SSB、AM、FM）的波段區域會以所選顏色著色（預設透明綠色，#3338B000）；這兩個數值也在那裡修改。它們只根據收到的報告計算：沒有報告的區段在空中不一定真的空閒；

- 顏色與 N1MM 相同：值至少兩個不同乘數的為綠色，值一個乘數的為紅色，新的為淺藍色，重複的為灰色並加刪除線；規則不允許你聯絡的電台以淺灰色顯示（不加刪除線）（從義大利參加 ARRL DX：所有非 W/VE 電台）。它們仍然可見，在為 CQ 尋找空閒頻率時算作已佔用頻率，Ctrl+上/下會跳過它們；每次日誌變化時依波段和模式重新計算狀態；.倍數電台會突出顯示：呼號帶有實心綠色或紅色底色。
- **spot 的評論有用**：程式從中讀取目前競賽所需的交換資料，並據此判斷該 spot 是否為乘數。它能辨識 IOTA 編號（«IOTA EU-123»、«EU123»、«EU-123 Isle of X»）、網格座標（«JN61FW»；以 «IO91<ES>JN70» 形式出現兩個網格時取第二個，即被 spot 電台的）、CQ 分區（«Z14»、«zone 14»、«CQZ 14»）和 ITU 分區（«ITU 28»），以及競賽清單中的代碼（省份、美國州、VE 省份、分部…），條件是評論中只有一個代碼或帶有關鍵字（«PROV NA»、«STATE IN»、«DOK P03»）。看起來像代碼的常用字（IN、OR、ME、NA、TO…）只在關鍵字之後才有效。一筆 spot 說過的內容會為該電台保留，即使之後來了沒有評論的 spot（例如來自 RBN）；評論沒有資訊時，使用日誌、call history、國家/地區（IOTA）和已知網格；
- 在 IOTA 競賽中，呼號旁顯示讀到的編號；如果該乘數已在 spot 的模式下聯絡，但在同一波段的另一模式下尚缺，會顯示 **→SSB**（或 **→CW**），spot 到達時底部會出現一則簡短訊息（«Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»）。適用於所有乘數依模式計算的競賽；
- 競賽以外波段的報告不接收；競賽以外模式的報告不顯示（模式取報告中宣告的，否則根據頻率推斷）；
- **按一下**某條報告：QSY，呼號填入呼號欄並切換到 S&P，與 N1MM 相同；
- **Ctrl+Up / Ctrl+Down**：本波段上一條或下一條報告，跳過重複和被篩選隱藏的報告；
- **發射期間**（CW、RTTY 或語音訊息、CW 鍵盤、PTT 按下，或電台報告處於 TX），按一下報告和標尺、Ctrl+Up/Down、按一下全景顯示的標籤和頻譜，以及 VHF 模組請求的 QSY **都不會改變電台頻率**：只顯示提示«In trasmissione: QSY bloccato»（發射中：QSY 已鎖定）。這樣，射頻輸出時誤點一下不會改變頻率（以及功率放大器或波段解碼器的波段）。

**篩選。** band map 標題中的 **Filtri**（篩選）按鈕開啟一個選單；所選項在每次啟動之間保留，也適用於全景顯示的標籤（以及 VHF 模組的全景顯示）和 Ctrl+Up/Down：

- **在其頻率上顯示已通聯電台**：以 S&P 通聯的電台會保留在頻段圖上您通聯它們的位置，保留時間在 **已通聯電台保留時間** 中選擇（預設 1 小時）。如果叢集 spot 顯示它們在別處，會立即移動。Run 中的 QSO 不做標記：那裡的頻率是您自己的；
- **標示全景顯示上看到的語音 (SSB?)**：參見全景顯示；
- **捨棄 FT8 和 FT4 spot**：預設開啟，去除某些叢集的 FT8 Skimmer 在同一頻率上大量發送的 spot。依模式、註解或頻率識別。如果您正在使用 FT8 或 FT4，或參加純數位模式競賽，則不適用；
- **Nascondi i doppi**（隱藏重複）；
- **Nascondi i già collegati (banda e modo)**（隱藏已聯絡的，按波段和模式）：包括規則允許再次聯絡的電台；
- **Solo moltiplicatori**（只顯示乘數）；
- **Punti minimi**（最低分數）：只顯示至少值這麼多分的報告（無法聯絡的電台會消失）；
- **來源**：叢集報告、叢集的 RBN 和 skimmer、本機 skimmer、ON4KST 聊天（僅全景顯示）；
- **Mostra tutto**（全部顯示）取消篩選。
- **有人 spot 我時提醒**：當你在呼叫 CQ、你的呼號出現在叢集上時提示，頻率或呼號有誤時尤其提醒。預設開啟。如果你所屬類別的規則禁止使用叢集，請不要使用。

篩選開啟時按鈕變為粗體，並顯示隱藏了多少條報告，例如«Filtri (12)»。灰色的無法聯絡電台會一直顯示，直到被篩選去掉。隱藏的報告在 CQ 空閒頻點中**仍算作**佔用的頻率：隱藏的重複報告不會在空中有人的地方造出空閒頻點。

沒有叢集時，面板顯示 «Cluster non collegato: Impostazioni › Rete.»（叢集未連線：設定 › 網路）。

**傳送報告。** 巨集 `{SPOT}`（預設為 CW F10）為呼號欄中的呼號傳送 `DX frequenza nominativo`。

### 波段開通情況（來自 spot）

**檢視 › 波段開通情況（來自 spot）…** 依每個 HF 波段和大洲顯示最近 10 分鐘內從你所在大洲聽到多少個不同電台，以及最近 3 小時的變化。達到至少 5 個電台時該波段醒目標示：波段已開通。按一下波段即可讓電台切換過去。需要連線叢集，最好含 RBN。

### 哪裡能聽到我（RBN）

**檢視 › 哪裡能聽到我（RBN）…** 顯示哪些 Skimmer 聽到了你的 CQ：依每個波段和大洲列出最近 15 分鐘內的數量、中位訊號強度以及最近 3 小時的變化。下方是 Skimmer 清單，訊號最強的在前。可用來選擇波段和天線，或判斷是否值得換頻率。Skimmer 只能聽到 CW 和 RTTY，並且需要一個傳送 RBN spot 的叢集節點。

## 12. 多人操作

網路上的多個 YA-CONTEST 副本共享日誌，並帶有發射互鎖。在 **Impostazioni › Rete…**（設定 › 網路…）的 **Multi-operatore (più PC in rete)**（多人操作（網路上的多台電腦））部分設定。

1. 所有工作站開啟同一個競賽。
2. 在一個工作站上：開啟 **Collega più postazioni**（連線多個工作站），**Questa postazione**（本工作站）= principale（主工作站）。
3. 在其他工作站上：secondaria（從工作站），並填寫 **Indirizzo della principale**（主工作站位址，例如 192.168.1.10）。
4. 每個工作站的 **Nome della postazione**（工作站名稱）各不相同（例如 RUN1、MULT；為空 = 電腦名）。
5. 所有工作站使用相同的 **Porta TCP**（TCP 連線埠，預設 12070）和相同的 **Parola segreta**（通關密語）。
6. **Trasmettitore**（發射機）：1（run）或 2（mult / TX2）。

每個工作站的 QSO 都會進入其他工作站的日誌；修改和刪除也一樣。已有內容的日誌從第一次同步開始。連線狀態和收到的聊天訊息顯示在底部狀態列。日誌旁有 `.multiop.json` 檔案，記錄共享狀態。在使用序號的競賽中，當你發送交換資訊時（語音模式為從呼號移到交換資訊時），號碼會**向主站預留**：寫入日誌的就是這個號碼，兩位操作員絕不會發出相同的號碼。如果 QSO 未完成，該號碼會成為序列中的空號。如果主站沒有回應，會有警告說明正在使用該電腦自己的計數器。

### 發射規則

當 **Regole di trasmissione**（發射規則）設為 «Automatica (dal contest e dalla categoria)»（自動（根據競賽和類別））時，規則來自所開啟競賽的規則和類別（第 4 章）：

| 類別 | 競賽 | 規則 |
|---|---|---|
| single-op | 全部 | 多人單機（10 分鐘）：同一時間一個訊號 |
| MULTI-OP、LIMITED 或 UNLIMITED | 全部 | 無限制（多人多機）：每個波段一個訊號 |
| MULTI-OP、TWO | CQ WW、CQ WPX | 該競賽的多人雙機：兩個訊號在不同波段，每台發射機每個整點小時最多換波段 8 次 |
| MULTI-OP、TWO | 其他 | 通用多人雙機（每台發射機每小時 8 次） |
| MULTI-OP、ONE | CQ WW、CQ WPX、ARRL DX | 多人單機，乘數工作站只能為新乘數在另一波段工作，10 分鐘規則 |
| MULTI-OP、ONE | IARU HF、WAE、All Asian | 同一時間一個訊號，每個波段 10 分鐘，無乘數工作站 |
| MULTI-OP、ONE | WW Digi | 同一時間一個訊號，每小時最多換波段 8 次 |
| MULTI-OP、ONE | 其他 | 多人單機（10 分鐘） |

視窗會顯示所開啟競賽適用的規則。清單中的其他選項強制使用某一規則。

每次發射之前（巨集、語音、TUNE、CW 鍵盤），工作站都會請求許可；如果規則不允許，發射不會開始，底部狀態列會說明原因。在規則要求時，TX2 工作站只在當前呼號為新乘數時發射。

> ⚠ 注意: ARRL DX、WAE、All Asian 和 WW Digi 的規則在程式碼中標記為需按現行規則核實。

## 13. 網路：Club Log、QRZ、QLog、線上得分、WSJT-X

全部在 **Impostazioni › Rete…**（設定 › 網路…）中設定；按 OK 後連線重新建立。

### 其他程式（UDP）

**Messaggi UDP come N1MM**（N1MM 式 UDP 訊息）（發往 127.0.0.1:12060）：RadioInfo 和報告，供 HamContestMap、旋轉器、統計和**網路波段解碼器**等程式使用。QSO 透過傳送通道發出。多個目標用空格分隔，例如 `127.0.0.1:12060 192.168.1.255:12060`（第二個是家庭網路的廣播位址）。

**RadioInfo** 在每次改變波段、模式、發射狀態（TX 開始和結束）、split 或發射頻率、Run/S&P 時**立即**傳送，頻率移動超過 **RadioInfo subito oltre (Hz)**（超過此值立即傳送 RadioInfo，Hz）閾值時也立即傳送（預設 1000 Hz；小的移動會累加）。頻繁的變化，例如快速轉動 VFO，會合並處理：每秒最多 5 個資料包，並且總是傳送最後的狀態。沒有變化時也每 10 秒傳送一次，與 N1MM 相同。資料包含有 N1MM 文件中的欄位：`Freq` 和 `TXFreq` 以**十赫茲**為單位（14025.37 kHz = 1402537）、`Mode`（CW、USB、LSB、RTTY…）、`RadioNr`、`ActiveRadioNr` 和 `FocusRadioNr`（目前為 1）、`IsTransmitting`、`IsRunning`（Run = True，S&P = False）、`IsSplit`、`OpCall`（當班操作員）、`FunctionKeyCaption`（最後使用的 F 鍵）、`RadioName` 和 `IsConnected`（電台透過 CAT 連線）。

**網路波段解碼器。** 讀取 N1MM RadioInfo 的波段解碼器，例如 HRS（Ham Radio Server）的 **StationLink 8** 和 **GhostBD**，根據 `Freq` 和 `RadioNr` 切換天線和濾波器：在目標中加入波段解碼器的位址（或網路廣播位址）及其監聽連線埠，通常為 12060。StationLink 中的比例為«Hz per unit = 10»。立即傳送時，波段解碼器在換波段後馬上切換，而不是最多 10 秒之後。

**Vie d'invio dei QSO**（QSO 傳送通道）：每個記錄的 QSO 都從所有開啟的通道送出，數量不限，每個通道有自己的格式、位址和連接埠（多個目標用 «;» 分隔）：

| 格式 | 用於 | 說明 |
|---|---|---|
| N1MM (XML) | HamAward 的 HamConnect（127.0.0.1:12060）、N1MM 及讀取它的程式 | 也傳送 QSO 的修改和刪除 |
| WSJT-X ADIF | 從 WSJT-X 接收 QSO 的電台日誌（例如 2237 上的 Log4OM）、其他日誌執行個體 | 與 WSJT-X 的 «Logged ADIF» 訊息相同 |
| ADIF | 透過 UDP 接收 ADIF 格式 QSO 的日誌 | 純 ADIF 文字 |

通道的 **nominativo di stazione**（電台呼號）在該通道上取代你的呼號：用於 HamAward 上需要特殊電台呼號的 Award。預設有兩個通道：HamConnect/N1MM 和 2237 上的電台日誌（關閉）。

> ⚠ 注意: 不要把通道傳往 YA-CONTEST 接收 WSJT-X 資料的同一個連接埠：同一台機器上的兩個程式不能監聽同一個連接埠（多點傳播除外）。YA-CONTEST 自己送出又返回的 QSO 無論如何都會被忽略。

**WSJT-X / JTDX / MSHV / NBMODES**（預設關閉，連線埠 2237）：解碼結果顯示在接收文字中，WSJT-X 記錄的 QSO 會自動進入日誌（«Registrato da …»，即「由 … 記錄」）；如果交換資訊中沒有網格座標，則使用解碼得到的網格座標；同一 QSO 收到兩次時丟棄。模式跟隨 WSJT-X。如果連線埠已被其他程式（JTAlert、GridTracker、其他日誌軟體）佔用，請使用 **Indirizzo multicast**（群播位址）224.0.0.1，並在 WSJT-X 中設定相同位址（Settings › Reporting › UDP Server）：這樣大家都能收到。

### 線上得分

線上得分會在競賽進行期間把你申報的得分發布到實時排行榜上。**預設關閉**：在你開啟之前，YA-CONTEST 不會傳送任何內容。

**如何開啟。** 兩種方式任選：

- 僅針對一個競賽：**Impostazioni › Dati e categoria di questo contest… › Invia il punteggio**（設定 › 本競賽的資料和類別… › 傳送得分），或 **Impostazioni › Rete… › Questo contest**（設定 › 網路… › 本競賽）；
- 針對所有競賽：**Impostazioni › Rete… › Tutti i contest**（設定 › 網路… › 所有競賽）。

新競賽始終以關閉狀態開始，除非你選擇了 **Tutti i contest**（所有競賽）。

**傳送什麼、發給誰。** 每 **n 分鐘**（預設 5，2 至 60）發出一條 XML 訊息 `<dynamicresults>`，格式與 N1MM、Win-Test、DXLog 和 QARTest 相同。內容包括：

- 呼號、操作員（僅呼號）和俱樂部；
- 競賽類別：操作員、輔助（ASSISTED 或 NON-ASSISTED）、波段、功率、模式、發射機、電台、時間和 overlay；
- CQ 和 ITU 分割槽、分會或省份、DXCC 字首和網格座標；
- 每個波段的 QSO、分數和乘數；然後是合計和得分。

日誌不會被傳送：沒有通聯過的呼號，沒有電子郵件，沒有地址。選擇伺服器：

| 伺服器 | 傳送方式 | 帳戶 |
|---|---|---|
| **contestonlinescore.com**（COSB） | POST 到 `https://contestonlinescore.com/post/`，UTF-8 的 XML，HTTP Basic 認證 | 在 contestonlinescore.com/profile 免費註冊：**Nominativo COSB**（COSB 呼號）和 **Password COSB**（COSB 密碼）。主呼號也可認證該資料中的其他呼號。 |
| **contestscope.com**（ContestScope） | 無需單獨傳送：ContestScope 顯示已到達 COSB 的得分 | 勾選它會開啟 COSB。ContestScope 帳戶只用於個人檢視（MY RACE、Cockpit）。 |
| **contest.run**（R4WW 的 Live Score） | POST 到 `http://contest.run`，相同的 XML | 可選。沒有 **utente**（使用者）和 **password**（密碼）時為匿名傳送，比賽期間呼號會部分隱藏。使用註冊使用者（免費，必須與競賽中的呼號一致）時得分受到保護。文件中的地址未加密。 |
| **Altri server**（其他伺服器） | 每行一個，相同的 XML（例如 `https://hamscore.com/postxml/`），使用共同的 **Utente**（使用者）和 **Password**（密碼） | 視伺服器而定。 |

有些競賽在不同伺服器上的名稱不同，YA-CONTEST 會自動轉換。例如 Contest delle Sezioni ARI 會變為 ARI-SEZIONI。IARU R1 VHF 在 COSB 上變為 VHF-REG-1，在 contest.run 上根據類別的波段變為 REG1-50、REG1-145 或 REG1-432-UP。

**錯誤和重試。** 只有結果變化時，狀態列才顯示警告。警告為義大利語：呼號或密碼不被接受、競賽已關閉或無法識別、類別被拒絕、伺服器無法訪問。沒有網路或伺服器暫時不可用時，會在 1、2、4… 分鐘後重試，但絕不比所選間隔更頻繁。不會自行解決的錯誤（如密碼錯誤或競賽已關閉）只在下一個間隔重試。只有最新的得分有意義：未傳送的中間得分會被丟棄。**Ultimo invio**（上次傳送）顯示結果，**Invia ora**（立即傳送）使用已儲存的設定立即傳送。

> ℹ 提示: 與以前的版本相比，傳送已改為 contestonlinescore.com 文件規定的格式：帶呼號和密碼的原始 XML。以前傳送的是一個不帶認證的表單欄位。如果你曾開啟 **Invia il punteggio**（傳送得分），該選擇會保留並適用於所有競賽。首次啟動時會有警告提醒你輸入 COSB 呼號和密碼。如果你未曾開啟，則保持關閉。

> ⚠ 注意: 有些規則限制 NON-ASSISTED 電台在比賽期間可以檢視的內容。例如 ContestScope 會根據申報的類別隱藏各波段的詳情。請查閱競賽規則。

### 備份

**Cartella di copia (anche cloud)**（備份資料夾（也可為雲端硬碟））：例如 OneDrive 或 Dropbox 資料夾。日誌每 10 個 QSO 和每 10 分鐘複製一次。

### Club Log

開啟 **Invia i QSO a Club Log**（將 QSO 傳送到 Club Log）後，在 **DXpedition** 競賽中每個剛記錄的 QSO 會發送到 clublog.org；開啟 **Anche nei contest**（競賽中也傳送）則在所有競賽中傳送。沒有網路時 QSO 留在佇列中，網路恢復後發出。需要 **E-mail**、**Password**（最好使用 Club Log 的 «Application Password»）、**Nominativo del log**（日誌呼號，為空 = 電台呼號）和 **Chiave API**（API 金鑰），後者需向 Club Log 服務台申請。

**File › Invia tutto il log a Club Log**（檔案 › 將整個日誌傳送到 Club Log）以一個檔案傳送整個日誌：用於第一次上傳或長時間斷線之後。

### QRZ.com

**Cerca i nominativi su QRZ**（在 QRZ 查詢呼號）：輸入稍作停頓後，呼號欄下方顯示姓名、城市、網格座標、QSL 管理員和 LoTW。完整資料需要 QRZ 的 XML 訂閱；沒有訂閱只有部分資料。**Invia i QSO al logbook QRZ**（將 QSO 傳送到 QRZ 日誌簿，用於 DXpedition，也可用於競賽）使用 **Chiave API del logbook**（日誌簿 API 金鑰），該金鑰從 qrz.com 的日誌簿設定中複製。

> ℹ 說明: 在禁止使用呼號資料庫的競賽（WRTC）中，部分呼號檢查只使用已通聯的呼號，N+1 和 QRZ 關閉。

**競賽結束後的 LoTW 和 QRZ。** **File › Invia i QSO a LoTW e QRZ…**（檔案 › 將 QSO 傳送到 LoTW 和 QRZ…）把目前日誌中尚未傳送的 QSO 傳送到這兩個平台。適用於所有競賽和電台日誌。勾選要傳送到哪裡，然後按 **Invia**（傳送）；每一項下方會顯示結果，已傳送的內容會在日誌中留下標記。

- **LoTW** 透過 ARRL 的 **TQSL** 傳送，你必須已安裝 TQSL 和自己的憑證。請選擇 **Station Location**（必須屬於日誌中使用的呼號）。如果憑證設有密碼，由 TQSL 詢問。
- **QRZ.com** 需要 **Chiave API del logbook**（日誌簿 API 金鑰），可在 qrz.com 的日誌簿設定中找到。QSO 逐個傳送，每秒約兩個：1000 個 QSO 約需十分鐘。**Ferma**（停止）可中斷；下次會從上次停下的地方繼續。

重複的 QSO 和標為 «Non contare»（不計入）的 QSO 不會傳送。傳送後修改過的 QSO 會重新列入待傳送。**Invia di nuovo anche i QSO già inviati**（已傳送的 QSO 也重新傳送）會從頭開始：QRZ 和 LoTW 能辨識重複項。

### QLog

[QLog](https://github.com/foldynl/QLog) 是 OK1MLG 的電台日誌簿。開啟 **Invia i QSO a QLog**（將 QSO 傳送到 QLog）（Impostazioni › Rete › QLog — 設定 › 網路 › QLog）後，每個記錄的 QSO 也會進入 QLog 的日誌，適用於所有競賽（重複的不傳送）。**File › Invia tutto il log a QLog**（檔案 › 將整個日誌傳送到 QLog）傳送整個日誌，並跳過 QLog 中已有的 QSO（相同呼號、波段、模式和分鐘）：可以重複執行而不會產生重複記錄。有兩種**方法**：

- **Database (qlog.db)**（資料庫）：YA-CONTEST 直接寫入 QLog 的檔案。**File qlog.db**（qlog.db 檔案）留空 = 預設檔案：Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`，Linux `~/.local/share/hamradio/QLog/qlog.db`（Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`），macOS `~/Library/Application Support/hamradio/QLog/qlog.db`；**Sfoglia…**（瀏覽…）選擇其他檔案。寫入前 YA-CONTEST 會檢查日誌結構的版本（已測試到 45）和所需的列：如果無法識別就不寫入，並給出說明。開啟 **Copia di sicurezza**（安全副本）時，每個會話第一次寫入前會把 qlog.db 複製到原檔案旁邊（`qlog.db.yacontest-data-ora.bak`，保留最近 5 個）。**Prova**（測試）以只讀方式開啟檔案並顯示其結構。
- **UDP (WSJT-X Logged ADIF)**：YA-CONTEST 像 WSJT-X 那樣把每個 QSO 傳送到 **Indirizzo UDP di QLog**（QLog 的 UDP 位址）（預設 127.0.0.1:2237；在 QLog 中：設定 › WSJT-X）。QLog 開啟時這是最安全的方法：QLog 用自己的電台配置自行記錄 QSO。如果 YA-CONTEST 也在 2237 連線埠接收 WSJT-X 的資料，請更改兩個連線埠之一。

傳輸的內容：呼號、日期和時間、頻率、波段、模式和子模式、訊號報告、傳送和接收的交換資訊（STX/SRX 和 STX_STRING/SRX_STRING）、網格座標和距離（如有）、CONTEST_ID（競賽的 Cabrillo 名稱）、操作員、電台的呼號和網格座標、DXCC 國家、大洲、CQ 和 ITU 分割槽（來自 cty.dat）、功率、備註。QLog 中沒有對應列的 ADIF 欄位（例如 YA-CONTEST 的完整交換資訊）放入 QLog 的«fields»欄位，並會在其 ADIF 匯出中重新輸出。

> ⚠ 注意: 使用 Database 方法且 QLog 已開啟時，QSO 會立即寫入檔案，但 QLog 的日誌表格不會自動重新整理：QLog 在你更換篩選或搜尋、在 QLog 中記錄 QSO 或重新啟動時才重新讀取表格。YA-CONTEST 只寫入新行，從不改動 QLog 的行：**在 YA-CONTEST 中所做的修改和刪除不會傳到 QLog**（兩種方法都不會）；需要在 QLog 中再做一次。

## 14. 匯出和提交日誌

**File › Esporta**（檔案 › 匯出）選單：

| 選單項 | 檔案 |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log`（DATA = 第一個 QSO 的日期），Cabrillo 3，含競賽的標頭和類別、申報得分和 QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | 每個波段一個檔案（REG1TEST），不同波段絕不放在同一檔案中：`NOMINATIVO_LOCATORE_DATA_145MHz.edi`、`…_435MHz.edi`、`…_1_3GHz.edi`…，儲存在你選擇的資料夾中；SSB/CW 中每個 QSO 的模式由兩個報告推出（2 位 = 話音，3 位 = CW）：1 SSB，2 CW，3 發 SSB 收 CW，4 發 CW 收 SSB。混合 QSO 只需改正收到的報告 |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)…（QSL 標籤，用於列印的 CSV） | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio…（得分彙總） | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`：按波段的 QSO、分數和乘數，重複，QTC，ODX，總分 |

Cabrillo 的特殊之處（依各競賽規則）：

- LOCATION：美國和加拿大填州或分部，其他填 «DX»；ARI Sezioni 和 40/80 填 ASC 代碼（或 NM）；
- 交換資訊中的 RST 僅在競賽有規定時出現；
- 收到的序號為 3 位（«7» → «007»）；
- 在有 IOTA 欄的競賽中，IOTA 編號使用帶連字元的格式（EU-031）；
- WRTC 和多人雙機有發射機欄；
- CQ WW RTTY：美國和加拿大以外的電台填 «DX»；IOTA：CATEGORY-DXPEDITION。

**匯入。** **File › Importa › Log Cabrillo o ADIF…**（檔案 › 匯入 › Cabrillo 或 ADIF 日誌…）將 QSO 新增到當前競賽，跳過已存在的（相同呼號、波段、模式和時間）。在 WAE 競賽中，還會從 Cabrillo（包括 N1MM 的 Cabrillo）匯入收到和送出的 **QTC**，已有的不會重複。**File › Importa › Definizione di contest N1MM (.udc)…**（檔案 › 匯入 › N1MM 競賽定義 (.udc)…）新增一個競賽（儲存在設定檔資料夾的 `contest` 中）：請核對分數和乘數，UDC 並不能描述全部規則。

向主辦方提交日誌透過其網站或電子郵件進行，使用匯出的 Cabrillo（或 EDI）檔案。

### 準備提交的 EDI 日誌

**File › Prepara i log EDI per l'invio…**（檔案 › 準備提交的 EDI 日誌…）立即為每個已工作的波段在 `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` 中寫入一個 EDI 檔案（用 **Cambia cartella…**（變更資料夾…）可選擇其他資料夾），另加報告 `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`，並像日誌審核機器人（IARU/ARI 機器人、VHFcc、UBN 報告）那樣檢查它們。上方是依波段的彙總：QSO、重複、分數、總分、ODX、組別和類別。下方是提示，依波段排列，錯誤在前：缺少、無效或只有 4 位的網格座標；與資料庫（呼號歷史、MasterVHF、CALL3、vhf.csv：兩者都會顯示）中的不同，或與同一電台在另一波段給出的不同的網格座標；與你相同的網格座標；超出檔案所屬波段的頻率；未標記的重複；超出日期範圍或長於競賽時長的 QSO；缺少、非數字、重複或有缺口的 RST 和序號；與 RST 不符的模式代碼；無效呼號；不完整的標頭（PCall、PWWLo、PSect、PBand、RName、RHBBS 中的電子郵件、多人操作的操作員、TName）；重新計算的分數、合計和 ODX；微波波段上不尋常的距離。在歐洲，競賽期間不變更網格座標：用另一個網格座標發送的 QSO，或 PWWLo 不同的不同波段檔案，都是錯誤。按一下某條提示會在日誌中選取該 QSO（按兩下日誌進行修改）；然後按 **Ricontrolla e riscrivi**（重新檢查並重寫）。如果尚未選擇規則中的組別，視窗會提示，並可透過 **Dati e categoria…**（資料和類別…）選擇。**Apri cartella**（開啟資料夾）顯示可上傳到競賽網站的檔案。

核對還會指出：從未見過、且與來自同一網格座標的已知呼號幾乎相同的呼號；與某電台慣用網格座標不同的網格座標；超過 14 個字元的呼號；超過 75 個字元的行；帶重音的字母；標頭中重複或順序錯誤的項目。

### 日誌統計和核對

**檔案 › 日誌統計和核對…** 建立可發布的網頁：得分、依小時和依波段的 QSO、大洲、乘數、國家，以及一張可縮放的地圖，含 DXCC 國家、呼號分區、方格和 IOTA 群組。在交換網格座標的競賽中還有距離和最遠的 QSO。頁面不需網際網路即可開啟，可原樣複製到任何網路空間。

**目前開啟的競賽**：你自己日誌的頁面。

**日誌資料夾**：多個電台的 Cabrillo、EDI 或 `.yalog` 日誌，例如比賽主辦者收到的日誌。程式辨識競賽、重新計算得分，並在對方日誌中查找每個 QSO。結果如下：

| 結果 | 意義 |
|---|---|
| 已確認 | 兩份日誌一致 |
| 無法查證 | 對方未提交日誌：QSO 有效 |
| 呼號錯誤 | 該 QSO 出現在呼號幾乎相同的電台日誌中：作廢 |
| 交換資訊錯誤 | 記錄的交換資訊與實際傳送的不符：作廢 |
| 對方日誌中沒有 | 對方提交了日誌，但其中沒有該 QSO：作廢 |
| 波段不一致 | 雙方記錄的波段不同：作廢 |
| 時間不一致 | 雙方時間相差過大：QSO 有效，但會提示 |
| 不允許 | 超出時間、波段未包含或規則不允許：作廢 |

允許的時間差和罰分在視窗中設定。RST 不做比對。WAE 的 QTC 行不做交叉核對。排名是程式計算的結果，不是競賽的官方成績。

**同一競賽的 2–4 份日誌比較**：一個頁面，列出逐小時的得分和 QSO、各波段的 QSO 和乘數、休息時間以及只有一方通聯到的電台。對每個電台列出其漏掉的乘數，並附通聯到該乘數的電台呼號和時間。也可以用你自己不同年份的日誌。頁面包含所有比較日誌的 QSO：須經日誌作者同意才能發布。

在每個電台的地圖下方，**重播競賽** 依發生順序顯示通聯；用滑桿可跳到指定時間。

在 CW 競賽中，日誌核對還會列出最常抄收錯誤的字元，例如 5 記成 H：每個電台自己的列在個別報告裡，所有電台的彙總列在首頁。

結果寫入 `Documenti/YA-CONTEST/statistiche`：`sito` 資料夾用於發布；`rapporti-privati` 資料夾中每個電台有一個列出其錯誤的檔案，**不得公開**：只把各自的檔案寄給本人。頁面中沒有姓名、電子郵件、地址或電台的精確網格座標，只有方格 (JN70)。

如果已下載清單（**設定 › 資料庫**），地圖上會顯示 IOTA 群組：在所選波段已通聯的為實心，在其他波段通聯過的僅顯示外框。頁面中只包含已通聯的群組，不包含整個清單。

不開啟視窗、從命令列完成同樣的操作：

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

第一個命令只需要 `--statistiche`，第二個需要兩份日誌；其餘可以省略。

## 15. 設定（逐個視窗說明）

### Stazione（電台資訊）

| 選項 | 作用 |
|---|---|
| Nominativo（呼號） | 你的呼號 |
| Locatore (6 caratteri)（網格座標，6 個字元） | 用於距離、方位角和 VHF 競賽 |
| Zona CQ, Zona ITU（CQ 分區、ITU 分區） | 每次修改時根據呼號（cty.dat）得出；只有在另一分區操作時才修改 |
| Sezione / stato (ARRL, RAC…)（分部 / 州） | 美國和加拿大填州或分部；其他一律為 «DX»，自動填寫 |
| Provincia（省） | 省的縮寫（例如 NA）：ARI DX、40/80、義大利競賽 |
| Codice ASC Sezione ARI（ARI 分部 ASC 代碼） | 例如 C08：用於 ARI Sezioni 和 40/80 的 LOCATION 欄；為空 = 非會員（NM） |
| Club e numero socio（俱樂部和會員號） | 用於俱樂部競賽（例如 INORC 123、MF 456）；為空 = 序號 |
| Riferimento IOTA（IOTA 編號） | 僅在從島嶼發射時（例如 EU-031） |
| Potenza (W)（功率） | |
| Antenna（天線） | |

按 OK 後競賽重新開啟，分數重新計算。

### Radio, keyer e audio（電台、電鍵器和音訊）

**Radio (CAT con Hamlib)**（電台（透過 Hamlib 的 CAT））

| 選項 | 預設 | 作用 |
|---|---|---|
| Collegamento（連線） | nessuna radio（無電台） | 第 10 章 |
| Radio（電台） | | Hamlib 清單中的型號 |
| Porta COM del CAT（CAT 的 COM 連線埠） | | 僅用於 COM/USB 連線埠 |
| Indirizzo IP della radio（電台 IP 位址） | | 僅用於區域網路 |
| Porta di rete（網路連線埠） | 0 | 0 = 標準（Icom 50001，Kenwood 60000） |
| Utente della radio（電台使用者） | | Icom：電台網路選單中的使用者；Kenwood：管理員或 KNS 使用者 |
| Password della radio（電台密碼） | | |
| Audio dalla rete（網路音訊） | 關 | 經 LAN 接收和發射音訊 |
| Account Kenwood（Kenwood 賬戶） | 管理員 | 取消勾選 = KNS 註冊使用者（TS-990S 只有一個賬戶） |
| Velocità（速率） | 19200 | CAT 連線埠的鮑率 |
| Porta condivisa (ponte interno)（共用連線埠（內部橋接）） | 開 | CAT、PTT 和鍵控在同一連線埠時必需 |
| Indirizzo rigctld（rigctld 位址） | 127.0.0.1:4532 | |
| Cartella di Hamlib（Hamlib 資料夾） | 空 | 空 = 程式資料夾和標準路徑中的 libhamlib |

**Trasmissione**（發射）

| 選項 | 預設 | 作用 |
|---|---|---|
| PTT | cat | cat、dtr、rts、vox |
| Ritardo PTT → CW (ms)（PTT → CW 延遲） | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms)（PTT → RTTY 延遲） | 150 | 0–2000 |
| Coda del PTT (ms)（PTT 拖尾） | 30 | 0–2000 |
| Porta PTT (DTR/RTS)（PTT 連線埠） | 空 | 第 10 章 |
| Manipolazione CW（CW 鍵控） | none | none、winkeyer、dtr、rts、audio、cat |
| Porta CW / Winkeyer（CW / WinKeyer 連線埠） | 空 | 空 = 如果 PTT 在另一連線埠的 DTR/RTS 上則為 PTT 連線埠（雙線介面：DTR = CW，RTS = PTT），否則為 CAT 連線埠 |
| Velocità CW (WPM)（CW 速度） | 28 | 10–60；之後用 PgUp/PgDn 調整 |
| Peso del CW（CW 權重） | 50 | 25–75 |
| Audio e PTT via TCI（經 TCI 的音訊和 PTT） | 關 | SunSDR / ExpertSDR：語音訊息、AFSK 和 RTTY 的 TUNE 經 TCI，包括 PTT |
| Indirizzo TCI (host:porta)（TCI 位址） | 127.0.0.1:40001 | |
| TUNE (secondi)（TUNE 秒數） | 5 | 1–60 |
| Numeri tagliati in CW（CW 縮寫數字） | solo 5NN | 發出的序號使用 «solo 5NN»（僅 5NN）、«5NN, 0 → T»、«5NN, 0 → T, 9 → N»（例如 001 → TT1） |
| Trasmissione RTTY（RTTY 發射） | afsk | afsk、fsk-dtr、fsk-rts、fsk-uart |
| Porta FSK（FSK 連線埠） | 空 | 第 8 章 |
| Tono mark (Hz)（mark 音調） | 2125 | 300–3000 |
| Shift (Hz)（頻移） | 170 | 50–1000 |

**Filtri della radio**（電台濾波器）

| 選項 | 預設 | 作用 |
|---|---|---|
| Filtro per ogni modo（每種模式的濾波器） | 開 | 每次切換模式時，電台改用該模式的濾波器 |
| CW, stretto / largo (Hz)（CW，窄 / 寬） | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz)（RTTY，窄 / 寬） | 250 / 500 | 200–3000，以音調為中心 |
| SSB, stretto / largo (Hz)（SSB，窄 / 寬） | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW**（CW 接收）

| 選項 | 預設 | 作用 |
|---|---|---|
| Decodificatore CW（CW 解碼器） | 開 | 從音訊輸入解碼 CW 文字 |
| DeepCW | 可用時開 | 缺少模型或 ONNX Runtime 時為灰色（Windows 7 安裝套件） |
| Numeri abbreviati（縮寫數字） | 開 | 收到的序號中 N = 9、T = 0、A = 1 |
| Filtro CW della radio (Hz)（電台 CW 濾波器） | 500 | 電台不提供濾波器寬度時使用的寬度：解碼器在此範圍內搜尋，瀑布圖顯示此範圍 |
| Pitch CW (Hz)（CW 音調） | 600 | 電台上設定的 CW 接收音調 |
| Nominativo dal decodificatore（來自解碼器的呼號） | 開 | S&P 時辨識出的呼號自動填入空的呼號欄；RUN 時僅作提示 |
| Decodifica guidata da MASTER.SCP e call history（由 MASTER.SCP 和 call history 引導的解碼） | 開 | 解碼器和 skimmer（CW 和 RTTY）的呼號與 MASTER.SCP、call history、日誌和 band map 比較；不確定的帶 «?»，收到的文字永不改寫 |
| Skimmer audio (banda passante del ricevitore)（音訊解碼器，接收機通帶） | 開 | 同時解碼電台濾波器內的所有 CW，並放入 band map（SKM） |
| Canali dello skimmer audio（音訊解碼器通道數） | 8 | 同時解碼的訊號數（1–16） |
| SNR minimo dello skimmer audio (dB)（音訊解碼器最小 SNR） | 10 | 4–30；越低 = 弱訊號越多，但錯誤也越多 |

**Audio**（音訊）：**Ingresso (dalla radio)**（輸入（來自電台））和 **Uscita (verso la radio)**（輸出（送往電台）），預設為系統預設音效卡。然後是 **SSB 降噪**（RNNoise，預設關閉）、**Uscita per l'ascolto**（收聽輸出：**電腦的**耳機或揚聲器；降噪後的音訊只能在那裡聽到，而不是從電台聽到）、**Miscela**（混合，70 %）和 **Riserva audio**（音訊緩衝，30 ms）：第 9 章。

**Schermo**（螢幕）：**Disegno software**（軟體繪製）用於舊顯示卡驅動下出現黑視窗、閃爍或卡死的情況；下次啟動後生效。

**Amplificatore**（放大器）：Modello（型號）、Porta COM dell'ampli（放大器 COM 連線埠）、Velocità（速率，0 = 該型號標準值）、Indirizzo IP（IP 位址，網路放大器；為空 = COM 連線埠）、Porta di rete（網路連線埠，0 = 標準）、Banda automatica（自動波段，預設開）。

**SO2R (dispositivo OTRSP)**（SO2R，OTRSP 裝置）：Dispositivo（裝置，預設無）、Porta COM del dispositivo（裝置的 COM 連線埠）、Velocità（速率，9600）、Cuffie（耳機，預設只聽有焦點的電台）、Banda al dispositivo（波段發給裝置，關）以及 **Prova manuale…**（手動測試…）按鈕。詳見第 10 章«SO2R：OTRSP 裝置»。

**天線旋轉器**：獨立視窗（**設定 › 天線旋轉器…**），有一個「選項」索引標籤和四個「旋轉器」索引標籤（第 10 章）。

### Rete（網路）

| 部分 | 選項 |
|---|---|
| Cluster / RBN / skimmer（叢集 / RBN / Skimmer） | Cluster（叢集：清單或自訂位址）、Indirizzo tuo n. 1 e n. 2（自訂位址 1 和 2）、Connetti all'avvio（啟動時連線） |
| Altri programmi（其他程式） | Messaggi UDP come N1MM（與 N1MM 相同的 UDP 訊息）、Destinazione（目標）和 RadioInfo subito oltre (Hz)（超過此值立即傳送 RadioInfo，Hz）；WSJT-X / JTDX / MSHV / NBMODES、Porta UDP（UDP 連線埠）、Indirizzo multicast（組播位址） |
| Punteggio online（線上得分） | Questo contest（本競賽）、Tutti i contest（所有競賽）、Ogni (minuti)（間隔，分鐘）、contestonlinescore.com 及 Nominativo 和 Password COSB（COSB 呼號和密碼）、contestscope.com、contest.run 及 Utente 和 Password（使用者和密碼）、Altri server（其他伺服器）及 Utente 和 Password、Ultimo invio（上次傳送）和 Invia ora（立即傳送） |
| Backup（備份） | Cartella di copia（備份資料夾） |
| Club Log | Invia i QSO（傳送 QSO）、Anche nei contest（競賽中也傳送）、E-mail、Password、Nominativo del log（日誌呼號）、Chiave API（API 金鑰） |
| QRZ.com | Cerca i nominativi（查詢呼號）、Utente（使用者）、Password、Invia i QSO al logbook（將 QSO 傳送到日誌簿）、Anche nei contest（競賽中也傳送）、Chiave API del logbook（日誌簿 API 金鑰） |
| QLog | Invia i QSO a QLog（將 QSO 傳送到 QLog）、Metodo（方法：Database 或 UDP）、File qlog.db（qlog.db 檔案）和 Sfoglia（瀏覽）、Copia di sicurezza（安全副本）、Schemi più recenti（更新的結構版本）、Indirizzo UDP di QLog（QLog 的 UDP 位址）、Prova（測試） |
| Multi-operatore（多人操作） | Collega più postazioni（連線多個工作站）、Questa postazione（本工作站）、Nome（名稱）、Indirizzo della principale（主工作站位址）、Porta TCP（TCP 連線埠）、Parola segreta（通關密語）、Regole di trasmissione（發射規則）、Trasmettitore（發射機） |

含義見第 11、12 和 13 章。

### Macro e messaggi vocali（巨集和語音訊息）

**Macro CW**（CW 巨集）和 **Macro RTTY**（RTTY 巨集）部分（各 12 行；RTTY 部分還有 **A capo automatico**（自動換行））以及 **Fonia (SSB)**（話音（SSB））部分：見第 6 和第 9 章。按右鍵 F 按鈕也可開啟此視窗。

### 選單一覽

| 選單 | 選單項 |
|---|---|
| File（檔案） | 新增競賽、開啟日誌、開啟日誌資料夾；**Esporta**（匯出：Cabrillo、ADIF、EDI、CSV、QSL 標籤、摘要）；**Importa**（匯入：Cabrillo 或 ADIF 日誌、N1MM 定義、N1MM 巨集）；將整個日誌傳送到 Club Log；將整個日誌傳送到 QLog；準備 EDI 日誌以便提交；規則檢查；結束（Alt+E）; 日誌統計和核對 |
| Modifica（編輯） | 復原對日誌的最後一次修改（Ctrl+Maiusc+Z）；修改所選或最後一筆 QSO（Ctrl+Maiusc+S）；刪除所選 QSO（Canc）；不計入／重新計入所選 QSO（X-QSO）；目前 QSO 的備註（Alt+N） |
| Visualizza（檢視） | 依波段和模式的乘數（Ctrl+M）；活動時間和休息（Ctrl+O）；速率走勢（Ctrl+R）；得分（Alt+S）；顯示/隱藏 band map（Ctrl+A）；全景顯示（SDRplay / IC-7610）；電台濾波器 窄／寬（Ctrl+Shift+F）；VHF 競賽中的地圖 是／否；日誌行數（全部、最近 5、10、15、20 行）；面板佈局；字型和大小；**Tema**（NBMODES 的六個主題以及 Arancione、Verde 和 Rosso）; 波段開通情況（來自 spot）; 哪裡能聽到我（RBN） |
| Impostazioni（設定） | 電台；本競賽的資料和類別；電台、電鍵器和音訊；網路；巨集和語音訊息（帶 `voce` 資料夾按鈕）；**Banche dati**（資料庫：下載 cty.dat 和 MASTER.SCP、開啟 `dati` 資料夾、IOTA 清單：下載頁面和資料夾、重新載入資料庫） |
| Aiuto（說明） | 使用手冊（Maiusc+F1；全文搜尋 Ctrl+F，下一個結果 F3）、PDF 手冊、快速鍵（Alt+H）；規則變更、立即檢查規則；程式更新（立即檢查、立即安裝、自動檢查、關閉時安裝、測試版）；診斷檔案；關於與致謝; 詳細記錄 |

## 16. 快捷鍵

| 鍵 | 作用 |
|---|---|
| Enter | ESM 或 CT 方式記錄（第 5 章）；按一下日誌後回到呼號欄 |
| Ctrl+Enter | 即使某欄未通過檢查也記錄 |
| Space、Tab | 下一欄（跳過已填寫的 RST） |
| Shift+Tab | 上一欄 |
| Ins | 對方呼號 + 交換資訊（話音時為 F5 + F2） |
| + | CT 方式：F3（TU）並記錄 |
| F1–F12 | CW/RTTY 巨集或語音訊息 |
| Esc | 停止發射（包括 TUNE 和語音訊息佇列），無論焦點在何處 |
| Ctrl+F1 / Ctrl+F2 | 在競賽的模式中切換到下一個 / 上一個模式（與 QARTest 相同） |
| Alt+F1 / Alt+F2 | 在競賽的波段中切換到下一個 / 上一個波段 |
| Alt+F9 / Alt+F10 | CW 速度 −2 / +2 WPM |
| Ctrl+T | tune（僅 CW） |
| Ctrl+Home / Ctrl+End | 日誌的第一個 / 最後一個 QSO |
| Alt+E | 結束程式 |
| Ctrl+A | 顯示或隱藏頻段圖 / 叢集 |
| Ctrl+O | 活動時間和休息（第 5 章） |
| Ctrl+B / Ctrl+Shift+B | 將本波段的旋轉器轉向該電台 / 停止所有旋轉器 |
| Ctrl+Shift+F | 在 CW、RTTY 和 SSB 中切換電台濾波器的窄 / 寬（第 10 章） |
| Ctrl+Shift+N | 開啟 / 關閉 SSB 降噪（RNNoise）；只能從連線電腦的耳機中聽到（第 9 章） |
| Alt+F3 | 將呼號欄中的呼號（或最後一個 QSO）報告到叢集 |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot：在目前頻率報告自己的呼號（請確認規則允許） |
| Alt+T | 傳送命令到叢集 |
| Alt+N | 目前 QSO 的備註（保留在日誌中） |
| Ctrl+Shift+S | 編輯選取的或最後一個 QSO（送出的序號） |
| Alt+R / Alt+S / Alt+Z / Alt+M | 將 Punti（得分） 面板調到前面（速率、彙總、分區、乘數） |
| Ctrl+R | «Andamento del rate»（速率走勢）視窗（每小時 QSO、最佳 60/10 分鐘、預測、目標） |
| Ctrl+M | 依波段和模式的乘數視窗 |
| Alt+W | 清空輸入行 |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | 復原對日誌的最後修改 |
| Ctrl+Z | QTC 工作階段（WAE 競賽）：先接收，再傳送，然後關閉 |
| Alt+Q | WAE 的 QTC 視窗：接收，或在歐洲以外發送一組 |
| Shift+Alt+Q | 在 CW 或 RTTY 中詢問 «QTC?» |
| Ctrl+K、Alt+K | CW 中為 CW 鍵盤；RTTY 中為自由文字框 |
| Ctrl+Up / Ctrl+Down | 上一條 / 下一條非重複且未被篩選隱藏的報告（切換到 S&P；發射期間無效） |
| PgUp / PgDn | CW 速度 ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | 旋轉器轉向對方電台 |
| Alt+Shift+L | 旋轉器，長路徑 |
| Del（在日誌上） | 刪除所選 QSO |
| Alt+H | 快捷鍵視窗（也可用 **Aiuto › Tasti rapidi**，即說明 › 快捷鍵） |

**Comandi nel campo nominativo**（呼號欄中的命令）（與 QARTest 相同：輸入後按 Enter 確認）：

| 命令 | 作用 |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | 切換模式 |
| BM | 顯示或隱藏頻段圖（= Ctrl+A） |
| RPT / NORPT | 自動 CQ 開 / 關：RPT 開啟時，在 RUN 中按 F1（或在呼號欄為空時按 Enter）開始 CQ，訊息結束後停頓 3 s 自動重複；一旦輸入呼號、按 Esc、使用其他巨集、切換到 S&P 或輸入 NORPT 即停止 |
| RPTn | 與 RPT 相同，但停頓 n 秒（例如 RPT5），並作為設定保留 |
| CWABBREV 或 CWA | CW 序號中的縮寫數字，每次命令進入下一步：無 → 0 = T → 0 = T 和 9 = N |
| NOCWABBREV 或 NOCWA | CW 序號使用數字（599 仍為 5NN） |
| LEADINGZERO 或 LZ / NOLEADINGZERO 或 NOLZ | CW 序號帶或不帶前導零（001 / 1） |
| IMPORTCAB | 匯入 Cabrillo 或 ADIF 日誌 |
| RUN / MULT | 多操作員：本機為 RUN（TX1）或 MULT（TX2） |
| OPON | 變更目前操作員（寫入 QSO） |
| CLEARLOG | 輸入 CANCELLA 確認後刪除日誌中的全部 QSO |
| SAVELOGX | 將日誌複製到磁碟機 X 的根目錄（僅 Windows），例如 SAVELOGE |
| 一個數字 | QSY：以 kHz 為單位的頻率（或僅目前波段內的 kHz） |

| 滑鼠 | 位置 | 作用 |
|---|---|---|
| 按一下 / 右鍵 | 模式按鈕 | 下一個模式（HF 上還包括 RTTY） / 所有模式 |
| 右鍵 | F 按鈕 | 開啟該鍵的巨集 |
| 按一下 | 電台條中的波段 | QSY 到該波段 |
| 按一下 / Ctrl+按一下 | 放大器狀態 | OPER/STBY / 重設警報 |
| 按兩下 | 日誌行 | 修改 QSO |
| 按一下 | Check partial（部分呼號檢查）中的呼號 | 填入呼號欄 |
| 按一下 | 報告 | QSY、呼號、S&P |
| 按一下 / Shift+按一下 / 右鍵 | Testo ricevuto（接收文字） | 呼號 / 交換資訊 / 字母 ↔ 數字 |
| 右鍵 | CW 中的接收文字，或 RTTY 中遠離單字的位置 | 選單「清除文字」 |
| 右鍵 | 頻段圖 | 刪除滑鼠下的 spot、本波段的 spot 或所有 spot |
| 按一下 − 和 +，滾輪 | TUNE 旁的 CW 速度 | ±1 WPM |
| 按一下、滾輪 | 瀑布圖 | 第 7 和第 8 章 |

## 17. 競賽規則：每月檢查和內建競賽

### 內建競賽

競賽定義為 `data/contests/` 中的 303 個 JSON 檔案；包含 Cabrillo 代碼、模式和規則狀態的完整清單見 `docs/CONTEST.md`。每個定義都來自官方規則；標有 «da verificare»（待核實）的（約五十個）須在比賽前與規則核對。允許值清單（省、州、分部、縣…）位於 `data/lists/`；可在同一資料夾中新增 N1MM 的 `.sec` 檔案和 QARTest 的 `.mlt` 檔案。

### 每月檢查

每月一次，在啟動兩分鐘後且不打擾操作的情況下，程式下載規則的官方頁面（301 個競賽有網址）並與上次比較。第一次檢查只記錄初始狀態。

- **Aiuto › Controlla adesso i regolamenti**（說明 › 立即檢查規則）：立即檢查（幾分鐘）。
- **Aiuto › Regolamenti cambiati…**（說明 › 已變更的規則…）：上次檢查的日期以及頁面發生變化的競賽；按一下某行開啟官方頁面。請重新核對規則，必要時核對分數和乘數。

如果有規則變化，底部狀態列會顯示訊息。

## 18. 故障和診斷檔案

### 錯誤

錯誤寫入設定檔資料夾 `diagnosi` 資料夾中的 `errori.log`（**Aiuto › Apri cartella della diagnosi**，即說明 › 開啟診斷資料夾）。超過 2 MB 時檔案改名為 `errori.log.1` 並新增一個。

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…**（說明 › 建立診斷檔案（傳送給開發者）…）在你選擇的位置儲存一個 zip，內含：

- `sistema.txt`：版本、系統、處理器、AVX2、音訊、DeepRTTY、DeepCW、競賽、QSO、資料庫、電台；
- `errori.log`（及 `errori.log.1`）, `dettaglio.log`, `dettaglio-vhf.log`；
- `impostazioni-senza-password.json`：去掉密碼、金鑰、電子郵件、使用者名稱和位址後的設定。

不會自動傳送任何內容：如有需要，由你自己傳送 zip。

### 詳細記錄

**Aiuto › Registro dettagliato › Acceso** (說明 › 詳細記錄 › 開啟)會把程式所做的事連同時間與錯誤寫入 `dettaglio.log`（`diagnosi` 資料夾）。預設為關閉：請開啟它、重現問題，再建立診斷檔案。在同一選單中可選擇主題（電台、音訊、網路、全景接收、競賽）並刪除記錄。

主題 **所有 spot 和頻段圖** 會記錄叢集的每一行、被捨棄的 spot 及原因、移動的電台、SSB? 標記和點按。行數很多：不需要時請關閉。

時間為 UTC，相近的相同行只計次數。最多保留 4 個 5 MB 的檔案。密碼、金鑰與電子郵件會移除，網格定位縮短為 6 個字元；呼號與已發送的訊息會保留。

如果程式無法開啟，請加上 `--verboso` 啟動：僅在該次從第一刻起記錄一切。VHF 模組寫入 `dettaglio-vhf.log`。

### 常見問題

| 問題 | 解決辦法 |
|---|---|
| «Hamlib non trovata»（找不到 Hamlib） | Windows：Hamlib 已含在安裝套件中；Linux：安裝 `libhamlib4`；macOS：用 Homebrew 安裝 Hamlib；或填寫 **Cartella di Hamlib**（Hamlib 資料夾） |
| «La porta del CAT è aperta da Hamlib»（CAT 連線埠已被 Hamlib 開啟） | 開啟 **Porta condivisa (ponte interno)**（共用連線埠（內部橋接））以在同一連線埠使用 DTR/RTS |
| Linux 上序列埠無法開啟 | 將使用者加入 `dialout` 群組 |
| FSK 方式的 RTTY 不發射 | 檢查 FSK 連線埠和線，或選擇 AFSK |
| «WSJT-X non collegato»（WSJT-X 未連線） | 連線埠 2237 被其他程式佔用：使用群播位址 224.0.0.1 |
| CW 解碼器不可用 | 音訊輸入可能被佔用：程式會重試 5 次；檢查音訊 **Ingresso**（輸入） |
| 黑視窗、閃爍、卡死 | 在 Radio, keyer e audio（電台、電鍵器和音訊）中開啟 **Disegno software**（軟體繪製）；或以 `--render=software` 啟動（OpenGL 用 `--render=wgl`） |
| 使用解碼器 C 時電腦變慢 | 在無 AVX2 且 1–2 個處理器的電腦上會自動啟用輕量模式；環境變數 `YA_DEEPRTTY=low` 強制啟用，`full` 取消 |
| «Nessuna banca dati»（無資料庫） | 將 Master.dta、MASTER.SCP 或呼號歷史複製到 `dati` 資料夾，或從選單下載 MASTER.SCP |
| «Cluster non collegato»（叢集未連線） | 選擇一個節點並開啟 **Connetti all'avvio**（啟動時連線）；需要在 Stazione（電台資訊）中填寫呼號 |

### 無電台測試

環境變數 `YA_RTTY_WAV` 和 `YA_CW_WAV` 設為 WAV 檔案路徑時，該檔案會作為電台音訊即時重複播放：用於在沒有電台的情況下測試 RTTY 和 CW 解碼器。

## 19. 授權條款和致謝

YA-CONTEST 是自由軟體：GNU General Public License v3.0 或更高版本（檔案 `LICENSE`）。不提供任何擔保。作者：IC8TEM。

| 部分 | 致謝 |
|---|---|
| RTTY 引擎 | OK2ZAW 的 IonoTTY（GPL-3） |
| 解碼器 C | e04 的 DeepRTTY，執行方式與 IonoSpotter 相同 |
| CW 解碼器和瀑布圖 | IZ0JNY 的 CWKey（GPL-3），與 IC8TEM 共同開發；調色盤來自 IC8TEM 的 IP-TRX-CTRL |
| DeepCW | e04 的網路（deepcw-engine，MIT），由 IZ0JNY 移植到 C#，使用 ONNX Runtime（MIT，Microsoft） |
| CAT 和旋轉器 | Hamlib（LGPL-2.1） |
| 旋轉器和 CALL3 | 思路和驅動來自 IC8TEM 的 YA-ROT |
| Icom 網路連線 | 移植自 wfview（GPL-3），wfview 又基於 kappanhang（HA2NON、ES1AKOS、W6EL） |
| Kenwood 和 Yaesu 頻譜示波器 | Kenwood 命令手冊；資料格式（僅資料）取自 wfview 和 N0RC 的 n1mm-scope-bridge（GPL-3）、MM5AGM 的 Yaesu_ACC_Spectrum（GPL-3）、open890 以及 G4IVV 的 ts890-n1mm-spectrum（MIT） |
| IP-TRX-CTRL 遠端電台站 | 協議、加密、配對、編解碼器和 Icom 頻譜示波器取自 IC8TEM 的 IP-TRX-CTRL（AGPL-3.0，作者以 GPL-3.0 在 YA-CONTEST 中重新使用） |
| Opus | Concentus（BSD-3-Clause，Logan Stromberg），源自 Xiph.Org 等的 libopus |
| Italab | 來自 IC8TEM 的 PC Controller 1K |
| 致謝 | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| 音訊 | miniaudio |
| SSB 降噪 | Jean-Marc Valin、Xiph.Org 和 Mozilla 的 RNNoise 0.1.1（BSD-3-Clause，檔案 `RNNOISE-BSD.txt`） |
| 國家/實體 | AD1C 的 cty.dat（country-files.com） |
| CQ 和 ITU 分區 | HB9HIL/hamradio-zones-geojson（MIT） |
| 統計地圖 | 海岸線和邊界 Natural Earth（公有領域）；地圖樣式和呼號分區來自 IC8TEM 的 YA-PROP（GPL-3），分區範圍取自 Tim Makins EI8IC 的網站 |
| 傳送到 QLog | 資料庫和 UDP 訊息格式取自 OK1MLG 的 QLog 程式碼（GPL-3） |
| 介面 | Avalonia（MIT）；字型 Inter 和 Roboto Mono（SIL Open Font License） |
| RTTY 思路 | MMTTY（AFC、ATC、瀑布圖），G3YYD 的 2Tone（升餘弦、單音靜音、Repeat Match） |
| 語音訊息 | 與 WavPTT 相同 |
| VHF 模組 | ON4KST 聊天和 aircraft scatter 來自 NBMODES-IC8TEM（GPL-3，IC8TEM）；ON4KST 協定格式來自 DO5AMF 的 KST4Contest（GPL-3）；AirScout 的 UDP 格式來自 DL2ALF；從聊天名稱識別波段，構想和範例來自 DL2ALF 與 DL8AAU 的 wtKST（GPL-3）；地形 Copernicus DEM（DLR、Airbus、歐盟/ESA） |
| 靈感來源 | QARTest（IK3QAR）、N1MM Logger+、CT（K1EA） |
| 競賽規則 | 來自主辦方的官方規則 |

**Aiuto › Informazioni e crediti**（說明 › 關於和致謝）在程式內顯示版本和致謝。

## 20. VHF 模組：ON4KST 聊天和 aircraft scatter

VHF 模組是第二個程式 **YA-CONTEST-VHF**，用於 VHF/UHF 競賽期間的第二個螢幕。它與 YA-CONTEST 一起安裝（開始功能表中：«YA-CONTEST VHF»），但只有在 YA-CONTEST 已經執行時才會啟動：否則顯示警告並關閉。這樣主程式保持輕巧。

> ℹ 說明: 兩個程式之間的連線是本機的（127.0.0.1，連接埠 12071）。在 **Impostazioni › Rete e cluster… › Collegamento modulo VHF**（設定 › 網路和叢集… › VHF 模組連線）中開啟（預設開啟）。

### 從 YA-CONTEST 取得的內容

- 你的呼號和網格座標、競賽及其波段；
- 日誌：已經與誰通聯、在哪些波段；
- 電台的波段；
- 你正在呼號欄中輸入的呼號：如果它在聊天中，就成為所選電台。

在模組中可以把所選呼號傳送給 YA-CONTEST（**Metti nel campo**（放入呼號欄），或按兩下該使用者），並把旋轉器轉向它（**Gira il rotore**（轉動旋轉器））；從約定（sked）還可傳送頻率和模式（見下文 **Sked**）。

### ON4KST 聊天

需要 on4kst.org 的帳戶（呼號和密碼）。在模組的 **Impostazioni…**（設定…）中填寫；密碼以明文傳輸，所以請使用僅用於聊天的密碼。聊天室依波段自動選擇（50/70 MHz、144/432 MHz、微波…），也可手動選擇。

- 左側是訊息：給你的為橙色，所選電台的為黃色，你自己的為灰色。
- 右側是使用者清單，含網格座標、IARU 距離（km）、方位角、下一個 aircraft scatter 視窗（✈）和已通聯的波段。在目前波段還需通聯的為**綠色**，已通聯的為**灰色**；不在的為斜體。**Nascondi già collegati**（隱藏已通聯）把他們從清單中移除。許多人把波段寫在名稱裡（«Ronny 2m-9cm»、«23/13/6/3»、«SWL»）：模組會在「+」之後顯示這些波段，並用**淺藍色**標示只宣告其他波段的人。在清單上方可以選擇排序（呼號、方位角、距離）、最大距離（km）、**Nascondi assenti**（隱藏離開者）和 **Solo questa banda**（僅此波段）；沒有宣告波段的人始終保留在清單中。
- **Enter** 傳送訊息；開啟 **Diretto alla stazione scelta**（直接傳給所選電台）時，它變成只傳給該電台的 «/cq 呼號 …»。

> ⚠ 注意: 模組從不自行在聊天中發言：每則訊息都由你送出。

### Sked

使用者清單下方是 **Sked** 面板。模組讀取你與另一電台之間的訊息（私訊，或帶有你呼號的公開訊息），辨識帶頻率和時間的約定（sked）提議，例如 «sked 144.360 at 2130»、«QRV 432.200 in 5 min»、«pse sked 2m 144300 now»、«1296.200 20:45z»、«ok 144.370 cw 21.30»。它能理解英語、義大利語、德語（包括瑞士、奧地利和盧森堡德語）、法語（包括比利時法語）、荷蘭語/佛蘭德語、丹麥語、瑞典語、挪威語、冰島語、芬蘭語、愛沙尼亞語、拉脫維亞語、立陶宛語、波蘭語、捷克語、斯洛伐克語、斯洛維尼亞語、克羅埃西亞語、塞爾維亞語、波士尼亞語、蒙特內哥羅語、馬其頓語、保加利亞語、俄語、烏克蘭語、白俄羅斯語、羅馬尼亞語、匈牙利語、阿爾巴尼亞語、希臘語、土耳其語、西班牙語、加泰隆尼亞語、加利西亞語、巴斯克語、葡萄牙語、馬爾他語、愛爾蘭語、威爾斯語、喬治亞語和亞美尼亞語（包括以拉丁字母書寫及不帶重音符號的）中有關約定的用語（提議、確認、«感謝 QSO»、取消、«5 分鐘後»、«現在»）。每個約定顯示：UTC 時間、呼號、網格座標（來自訊息或使用者清單）、頻率、波段、模式和狀態。

| 狀態 | 何時 |
|---|---|
| proposto（已提議） | 兩個電台中的一方提出了頻率和時間 |
| confermato（已確認） | 收到 «ok»、«cfm»、«rr»、«va bene»…（也可在提議的同一則訊息中） |
| fatto（已完成） | 與該電台在該波段的 QSO 已在 YA-CONTEST 的日誌中，或聊天中收到 «tnx qso» |
| scaduto（已逾期） | 約定時間過去 15 分鐘仍無 QSO |

- 約定時間前一分鐘該列變為**橙色**，到時變為**紫色**（持續兩分鐘）；清單上方和 YA-CONTEST 的訊息列會出現提醒。開啟 **Suono**（聲音）時還會播放系統提示音。
- **Vai**（前往；或按兩下該列，或按 Enter）：YA-CONTEST 切換到約定頻率（真實頻率：轉頻器由程式處理），把模式、呼號和網格座標放入呼號欄，並在 **Gira il rotore**（轉動旋轉器）開啟且已設定旋轉器時把天線轉向該電台。在 Vai 上 **Maiusc+按一下**（或右鍵選單中的對應項目）則依長路徑轉動。
- **Nuovo…**（新增…）、**Modifica…**（修改…）和 **Elimina**（刪除；或按 Canc 鍵）用於口頭、電話或其他聊天中約好的約定。按右鍵還可以變更狀態。
- 約定依工作階段儲存在設定檔資料夾的 `sked` 資料夾中：重新開啟同一日誌時清單仍在。

> ℹ 說明: 辨識是謹慎的：訊息中沒有競賽波段內的頻率，或沒有時間或約定用語（sked、QRV、pse、try、ok…），就不會建立任何約定。如果漏了某個約定，請用 **Nuovo…**（新增…）新增。

### Aircraft scatter

選定電台後，模組會尋找在接下來 15 分鐘內從雙方無線電視距上方、靠近路徑（25 km 走廊）經過的飛機。對每架飛機顯示開始時間、持續時間、航班、飛行高度層、與路徑的距離，以及從你和從 DX 看去的仰角。現在開啟的視窗為紫色，3 分鐘內開啟的為紅色。**Testo AS in chat**（AS 文字到聊天）用下一個視窗準備一則訊息，供你檢查後傳送。

**Zona forte** 表示飛機非常靠近兩台連線的秒數，在那裡反射強得多：在 650 km 路徑的中點，144 MHz 為每側約 5 km，432 MHz 為 1.7 km。**Riflessi laterali (beta)** 在設定中開啟，用於山體擋住直線路徑的情況：它列出偏離直線但兩台都能看到的飛機。雙方都必須對準飛機，而不是對方電台；按一下該列會轉動你的天線。由於還缺少實測資料，損耗給出樂觀和謹慎兩個估計值。只有使用 Copernicus 地形時才會考慮山體；AirScout 運作時不顯示此清單。

飛機資料來源，依以下順序嘗試：

| 來源 | 需要什麼 |
|---|---|
| VRS 伺服器（Virtual Radar Server） | 位址、使用者名稱和密碼；**Importa il file .feed di AirScout**（匯入 AirScout 的 .feed 檔案）可從你已在 AirScout 中使用的檔案讀取 |
| airplanes.live | 一個 API 金鑰（目前的方案需付費） |
| adsb.fi | 不需要：開放資料，僅限個人使用 |
| OpenSky | 你帳戶的 client_id 和 client_secret；請求會消耗每日額度 |

憑證保存在這台電腦上你的設定檔中的 `modulo-vhf.json` 檔案裡：不會進入日誌或診斷檔案。

### AirScout

如果你使用 DL2ALF 的 AirScout，請在 AirScout 的選項中開啟其伺服器（UDP，連接埠 9872）：模組向它請求到所選電台的路徑，並顯示最近的飛機及其«潛力»（100 = 現在可用，50 = 可能變得可用）。**Mostra in AirScout**（在 AirScout 中顯示）在其地圖上開啟該路徑。如果 AirScout 30 秒沒有回應，模組使用內部計算。

### 地形（Copernicus）

沒有 AirScout 時，模組也能用 Copernicus 數位模型（GLO-90，約 90 m；可依需求使用 GLO-30）檢查你和 DX 到飛機越過地形的視線。只有開啟 **Scarica il terreno Copernicus**（下載 Copernicus 地形）時才會下載圖塊，而且只沿路徑下載；它們保存在設定檔的 `dem` 資料夾中。在 **Impostazioni…**（設定…）中還可設定你的天線高度和 k 係數（預設 4/3）。

> ℹ 說明: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF 工具：Tropo、Nel fascio、Multibanda、MS / EME

在底部 **Aircraft scatter** 標籤旁邊，有五個輔助競賽的標籤。其設定位於模組 **Impostazioni…**（設定…）的末尾，«Strumenti VHF»（VHF 工具）部分。第一個 **指向**指出天線往哪裡轉最合適：它累加各方向仍待通聯電台的公里數（ON4KST 聊天、cluster、未來 10 分鐘的約定，以及權重很小的網格座標資料庫），並把最近收聽過的方向排名下調。**轉動**或按一下方向圖即可將天線轉到那裡。**輪聽**依你填寫的時間依序從一個方向轉到下一個（方位角/秒數，例如 `325/60, 0/60`），也可使用**取自最佳方向**或**取自台站最密的子網格**產生的時間表：發射時或輸入欄位中有呼號時它會等待，若以其他方式轉動天線則暫停。每一站旁邊顯示該方向上的城市和電台最多的 6 位子網格（例如「Roma JN61FU 23, JN61GV 23」），依 IARU robot 資料庫（iaru.oevsv.at）統計，範圍是距你 750 km 以內；距離可在**子網格範圍 km** 中修改。**全部子網格**開啟完整清單，依網格列出，涵蓋所有國家：按一下即可將天線轉到那裡。下方有 **±1、±2、±5、±10** 度步進、兩個方向的**自由旋轉**和 **STOP**。勾選**計入對流層預報**後，在對流層通道開啟的方向，超過 200 km 的電台權重更高。適用於 144 MHz 及以上；50 和 70 MHz 需勾選相應的方塊；HF 上關閉。沒有旋轉器時，它仍可作為手動轉動天線的提醒。

**Tropo**（對流層）— 未來 72 小時的對流層傳播預報，使用 IC8TEM 的 **LIVETROPOVHF** 引擎計算（GPL-3.0，github.com/ic8tem/LIVETROPOVHF）：逐色讀取 William Hepburn（dxinfocentre.com）和 F5LEN（tropo.f5len.org）的對流層指數地圖，並沿從你的網格座標到主要國家的大圓路徑取樣（I、9A、S5、OE、HA、YU、OK、OM、SP、YO、LZ、SV、HB9、F、DL、G、EA、CT、9H、北非…）。在**重新整理**旁邊的方塊中選擇來源：兩張地圖或其中一張，或者**自有 (GFS)**，即 LIVETROPOVHF 的「自有」預報，由模組依 GFS 模式（NOAA）剖面計算。它涵蓋你所在 4 位網格周圍約 1000 km，每 3 小時一個時次，共 3 天，使用同樣的 0 到 10 指數，針對 144 MHz。僅在選擇它時下載，每次新的模式運算（每天四次）約 1.5 MB，費時約一分半鐘；如果 NOAA 沒有回應則改用 Open-Meteo。貼近地面的薄波導層可能被漏掉。

- 表格中每個方向（方位角和距離）一行，每 6 小時一列；數字是路徑上的平均指數，使用 Hepburn 圖例的顏色。«Fino a»（直到）是平均值保持在 3 及以上的距離。
- 左側的方向玫瑰圖顯示在 **Ora**（時間）中所選時刻的相同方向：彩色射線延伸到波導仍然開放的地方。
- 頂部是預計最佳的開通，附有天線應轉向的方位角和值得嘗試的波段（指數 2–4：144；4–6：還有 432；6–8：還有 1296；8 以上：波導，還有微波），限於競賽的波段。
- 按一下某行（或射線）：顯示詳情，並可 **Gira il rotore**（轉動旋轉器）到該方向。
- 地圖的下載方式與 LIVETROPOVHF 相同（相同的頁面、相同的檔案，每 6 小時一次），儲存在設定檔的 `tropo` 資料夾中：6 小時內重新開啟模組不會重新下載。如果你指定了已安裝的 **LIVETROPOVHF** 的資料夾，且其中有最近的地圖（`Dati` 資料夾），模組會直接使用它們而不下載；**Apri LIVETROPOVHF**（開啟 LIVETROPOVHF）啟動該程式，檢視完整地圖和實時 spot。

> ℹ 提示: 該指數是模型預報：務必用信標和叢集 spot 進行確認。

**Nel fascio**（波束內）— 此刻誰在天線波瓣內。方位角來自 YA-CONTEST 的旋轉器（使用 **Segui il rotore**（跟隨旋轉器））；沒有旋轉器時手動選擇。各波段的波束寬度在 **Impostazioni…**（設定…）中設定（預設 144 為 30°，432 為 20°，1296 為 12°）。

- 來源：ON4KST 聊天的使用者（粗體）、50 MHz 及以上帶網格座標的叢集 spot（來自註解或資料庫）、網格座標資料庫（MasterVHF.dta、CALL3.TXT、vhf.csv、EME/GHz、call history，來自與 YA-CONTEST 相同的資料夾）。
- 灰色為你已在目前波段通聯過的電台，橙色加 ★ 為新方格；底部是該方向上新方格的列表。按分數（新的在前）或按距離排序。
- 按一下某行會把呼號和網格座標填入 YA-CONTEST 的輸入欄。

**Multibanda**（多波段）— 每個 QSO 之後顯示與該電台在競賽中更高的波段：已完成或待完成、在哪裡顯示為活躍（目前 ON4KST 聊天、EME/GHz 資料庫、日誌資料夾中以往競賽的日誌）以及分數（km IARU）。按一下某個波段可準備訊息（預設 «QSY 432.200?»，可修改）。**Invia in chat e crea gli sked**（傳送到聊天並建立約定）在 ON4KST 聊天中私訊傳送，併為每個待完成的波段在 Sked 列表中新增一項（第一項在 3 分鐘後，之後每 3 分鐘一項）；**Solo sked**（僅約定）不在聊天中發言。電台在聊天名稱中宣告的波段會標示 «dichiarata in chat»（已在聊天中宣告）。

**MS / EME** — 輸入對方的網格座標（或在聊天中選擇一個電台）。

- 左側是主要流星雨的下一次極大（象限儀座、天琴座、寶瓶座 η、白晝白羊座和英仙座 ζ、南寶瓶座 δ、英仙座、天龍座、獵戶座、獅子座、雙子座、小熊座），日期每年根據太陽黃經計算，ZHR 取自 IMO（International Meteor Organization）的日曆。按一下某個流星雨即可選擇。
- 中間逐小時顯示從通聯中點看到的輻射點位置以及效果估計（黃色為最佳時段）：輻射點必須在地平線以上，最好在中等高度並位於路徑側面。側面說明天線應向哪一側偏轉幾度。
- 右側是月球（從你和對方看到的方位角和仰角）以及未來 48 小時的 EME 視窗，即月球在兩個電台處都高於最低仰角（預設 5°）的時段。月球位置來自 LIVETROPOVHF（精度約 0,3°）。上方還有自身回波的都卜勒和與對方之間的都卜勒，以及**追蹤月球**，讓 YA-CONTEST 的旋轉器追蹤月球（第 10 章「旋轉器」）。

### VHF 模組中的全景顯示

**Panadapter**（全景顯示）標籤（在底部，**Aircraft scatter** 旁邊）顯示與 YA-CONTEST 相同的全景顯示 — 頻譜、瀑布圖、縮放、固定刻度、顏色、叢集標籤、ON4KST 聊天（紫色）和 skimmer — 但在第二個螢幕上，與聊天放在一起。**Stacca in una finestra**（分離為視窗）將其移到單獨的視窗；關閉該視窗後它會回到標籤中。

- **同一時間只有一個程式使用 SDR。** **Apri il panadapter**（開啟全景顯示）向 YA-CONTEST 請求 SDR：那裡的全景顯示（以及來自 SDR 的 CW 接收）會關閉，SDR 在模組中開啟。如果你在 YA-CONTEST 中重新開啟全景顯示，模組會關閉自己的全景顯示，SDR 回到主程式；關閉模組時 SDR 被釋放。要讓 SDR 始終留在主程式中，請在 **Impostazioni › Radio, keyer e audio… › Panadapter**（設定 › 電台、電鍵器和音訊… › 全景顯示）中取消勾選 **Panadapter nel modulo VHF**（VHF 模組中的全景顯示）：模組會收到拒絕及原因。
- **訊號源和設定**（SDRplay、IC-7610、TCI 或 ExtIO、增益、變頻器、電台的 IF 輸出、IC-7610 的偏移和反轉、skimmer 的通道和閾值）保持為 YA-CONTEST 的設定：模組在連線時接收它們。在模組中只能選擇瀑布圖速度、平均、顏色、刻度、spot 和 skimmer。
- **按一下的動作由 YA-CONTEST 執行**：按一下 = QSY，右鍵 = split（在所按的頻率上 TX；在紅線上右鍵 = 關閉 split），按一下標籤 = QSY 並像在 band map 中一樣把呼號填入輸入欄。規則與主程式相同：在信標頻段內不發射，發射期間不執行任何命令。
- **CW 和 RTTY skimmer**：在模組中對模組收到的 I/Q 執行，各有一個核取方塊；呼號進入 YA-CONTEST 的 band map（SKM，信標為琥珀色），並作為標籤回到全景顯示上。

**IC-7610 在 50 MHz 以上。** IC-7610 可接收到 60 MHz（HF 和 6 m）。從 4 m 起（70、144、432 MHz…）需要使用電台的變頻器（**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio**（設定 › 電台、電鍵器和音訊… › 變頻器 › 在電台上））：這時刻度顯示真實頻率（IF + 本振），按一下會換算回 IF。如果沒有變頻器，或其本振不能把該波段帶入電台的覆蓋範圍，刻度處會顯示警告 «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …»（IC-7610 在 50 MHz 以上：該波段需要變頻器…）以及按鈕 **Apri le impostazioni…**（開啟設定…）（在 YA-CONTEST 中開啟 Transverter 標籤）；在刻度為真實頻率之前 skimmer 會停止。同樣的規則也適用於 YA-CONTEST 的全景顯示。
