# YA-CONTEST - 使用手册

## 1. YA-CONTEST 简介

YA-CONTEST（"Yet Another CONTEST logger"）是由 IC8TEM 编写的 HF 和 VHF 业余无线电竞赛日志软件。它运行于 Windows（从 Windows 7 SP1 到 Windows 11）、Linux 和 macOS，使用 C#、.NET 8 和 Avalonia 编写。它是自由软件，采用 GNU General Public License v3.0 或更高版本。

程序**只有一个窗口**，会自动适应屏幕：从 1024×768 的笔记本电脑到 1920×1080 及以上的显示器。窗口中包括日志、呼号栏和交换信息、F1–F12 宏、部分呼号检查、得分、集群、地图、RTTY 和 CW 的接收文本及其瀑布图，以及 WAE 中的 QTC 面板。

功能概览：

| 部分 | 内容 |
|---|---|
| 竞赛 | `data/contests/` 中有 435 个竞赛定义（CQ WW、WPX、ARRL、IARU、ARI DX、IOTA、带 QTC 的 WAE、RTTY 竞赛、IARU 和 ARI 的 VHF 竞赛、QSO Party…）；也可导入 N1MM 的 UDC 定义 |
| 得分 | 实时计算：重复、乘数、呼号在各波段的状态、距离和方位角、速率、ODX |
| 输入 | 与 N1MM 相同的 Enter ESM，或 CT/QARTest 方式；部分呼号检查（Master.dta、MASTER.SCP）、N+1、呼号历史、网格坐标、记录前检查交换信息 |
| 电台 | 通过 Hamlib 的 CAT（带内部桥接的 COM/USB 端口，或 rigctld），带 LAN 音频的 Icom 和 Kenwood TS-890/TS-990 网络电台，PTT，TUNE |
| CW | WinKeyer、DTR/RTS 线、音频音调或经 CAT 的 CW；带水平瀑布图的 CW 解码器和 DeepCW；CW 键盘 |
| RTTY | 使用 IonoTTY 引擎接收（解码器 A、B 和 C = DeepRTTY），类似 MMTTY 的垂直瀑布图，AFC，ATC，单音静音，Repeat Match；AFSK 或 FSK 发射 |
| SSB | 按 WavPTT 方式处理的 WAV 语音消息（音量、滤波器、压缩器），逐字母拼合的语音，TCI |
| 外设 | 功放（Italab、ACOM、SPE、Elecraft、PowerGenius XL），天线旋转器（Hamlib、GS-232、SPID、EasyComm、Prosistel、DCU-1、UDP） |
| 网络 | 带 Skimmer 的 telnet 集群，与 N1MM 相同的 UDP，WSJT-X/JTDX/MSHV，在线得分，Club Log，QRZ.com，带互锁的多人操作 |
| 导出 | Cabrillo 3、ADIF、EDI（每个波段一个文件）、CSV、QSL 标签、汇总；导入 Cabrillo、ADIF 和 EDI |
| 日志安全 | 每个 QSO 立即写入磁盘，撤销，备份到文件夹 |

**主要致谢。** RTTY 引擎：OK2ZAW 的 IonoTTY（GPL-3）。解码器 C：e04 的 DeepRTTY。CW 解码器：IZ0JNY 的 CWKey（GPL-3），与 IC8TEM 共同开发；e04 的 DeepCW（MIT），使用 ONNX Runtime。CAT 和旋转器：Hamlib（LGPL）。旋转器协议和 CALL3 来自 IC8TEM 的 YA-ROT。Icom 网络连接：移植自 wfview。国家/实体：AD1C 的 cty.dat。CQ 和 ITU 分区边界：HB9HIL（MIT）。界面：Avalonia；字体 Inter 和 Roboto Mono。灵感来源：QARTest（IK3QAR）、N1MM Logger+、CT（K1EA）。完整列表见第 19 章。

> ⚠ 注意: 竞赛列表中标有 «da verificare»（待核实）的竞赛规则，须在比赛前与官方规则核对。

## 2. 安装与首次启动

### 安装包

无需安装 .NET：每个安装包都已包含所需的一切。

| 安装包 | 系统 | 说明 |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 位 | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 位 | 同一安装包的安装程序 |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 位 | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | 含 Hamlib，含 DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 及以上，32 位 | .NET 6，含 Hamlib，**不含 DeepCW**。互联网连接使用 TLS 1.2：未在 Windows 7 上测试 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 及以上 | 同一安装包的安装程序。互联网连接使用 TLS 1.2：未在 Windows 7 上测试 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 及以上，64 位 | .NET 6，含 Hamlib，**不含 DeepCW**。互联网连接使用 TLS 1.2：未在 Windows 7 上测试 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 位 | Hamlib 来自 `libhamlib4` 软件包 |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib 来自 `libhamlib4` 软件包 |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib 来自 `libhamlib4` 软件包, **不含 DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **不含 DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib 来自 Homebrew；应用未签名 |

安装包位于 GitHub 项目的 *Releases* 页面。

**Windows。** 使用 zip：解压文件夹并运行 `YA-CONTEST.exe`。使用安装程序：按页面提示操作（意大利语、英语或西班牙语）；可以选择是否创建桌面图标。安装程序会请求管理员权限，或询问是否只为当前用户安装。

**首次安装时的 Windows 警告。** Windows 版 YA-CONTEST 没有付费的数字签名。第一次运行时，Windows 可能显示«Windows 已保护你的电脑»和«未知发布者»。请只从官方页面 `https://github.com/ic8tem/YA-CONTEST/releases` 下载程序。如果你是从那里下载的，请单击**更多信息**，然后单击**仍要运行**。要确认文件就是所发布的那个文件，请在文件所在的文件夹中打开命令提示符，输入 `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`：得到的数字必须与同一页面 `SHA256SUMS.txt` 中该文件名旁的数字相同。如果不同，请不要打开，重新下载。

**Linux。** 解压后运行 `./YA-CONTEST`。控制电台需要 `libhamlib4` 软件包；使用串口时，你的用户必须属于 `dialout` 组。

**macOS。** 解压即可；应用未签名，因此首次打开时系统会要求确认。Hamlib 用 Homebrew 安装。 `.dmg` → YA-CONTEST.app → `/Applications`.

### 数据文件夹

设置、日志和数据库不保存在程序文件夹中，而是保存在配置文件夹中：

| 系统 | 配置文件夹 |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux 和 macOS | `~/.config/YA-CONTEST` |
| 便携版 | 程序文件夹内的 `profilo` |

配置文件夹中包括：

| 文件或文件夹 | 内容 |
|---|---|
| `impostazioni.json` | 全部设置 |
| `impostazioni.buona.json` | 上次成功启动时保存的设置副本：设置文件损坏时自动使用 |
| `impostazioni.illeggibile-DATA.json` | 另行保存的损坏文件 |
| `edi-scritti.json` | 用于识别被手动更改过的 EDI 文件 |
| `log` | 日志（`.yalog`）和当天的解码文本（`decodifica_AAAAMMGG.txt`） |
| `dati` | 数据库：Master.dta、MASTER.SCP、呼号历史、CALL3、VHF 文件 |
| `voce` | 用于拼合语音的字母和数字录音 |
| `WAV` | 语音消息文件 |
| `contest` | 导入的竞赛定义（UDC） |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | 下载的 cty.dat（优先于程序自带的版本） |
| `regolamenti.json` | 最近一次规则检查的结果 |
| `eccezioni-nominativi.txt` | 你自己为呼号指定的国家（«… è di…»，即“… 属于…”，第 5 章） |

**便携版。** 安装包中有 `portable.txt.esempio` 文件。将其重命名为 `portable.txt`：此后设置和日志都保存在程序旁边的 `profilo` 文件夹中，例如放在 U 盘上。安装程序不会复制 `portable.txt`。

### 首次启动

1. 在每台电脑上第一次运行时会打开 **Bande di questa postazione**（本工位的波段）：勾选你在这里可以使用的波段。然后，如果是全新安装，会打开 **Verifica guidata**（设置检查向导）：一步一步检查呼号、电台、发射、音频和其他内容（第 15 章）。如果你关闭了向导而又没有设置呼号，会打开 **Stazione**（电台信息）窗口：填写呼号和网格坐标。
2. **File › Nuovo contest…**（文件 › 新建竞赛…）：选择竞赛（第 4 章）。
3. **Impostazioni › Radio, keyer e audio…**（设置 › 电台、电键器和音频…）：电台连接、PTT、CW、RTTY、音频。
4. **Impostazioni › Rete…**（设置 › 网络…）：集群、UDP、在线得分。
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**（设置 › 数据库 › 下载最新的 cty.dat 和 MASTER.SCP）。
6. 话音模式：**Impostazioni › Macro e messaggi vocali…**（设置 › 宏和语音消息…）。

### 更新数据库

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** 从 country-files.com（AD1C）下载 `cty.dat`，从 supercheckpartial.com 下载 `MASTER.SCP`。文件保存在配置文件夹中；程序会立即重新读取，比赛期间也是如此：国家/实体和得分会重新计算，打开的日志保持原样，撤销功能也保留。底部状态栏会显示更新了哪些内容。你自己更正过的国家（«… è di…»，即“… 属于…”）会保留。

**程序更新。** 每次启动时（15 秒后）以及之后每 6 小时，YA-CONTEST 在 GitHub 上检查是否有更新的版本。默认情况下一切自动完成，且**绝不在竞赛期间进行**：比赛中既不查找也不下载任何内容，而是等到比赛结束（**Controlla adesso**（立即检查）始终可用）。然后在后台下载新版本，检查文件与发布的文件完全一致（GitHub 声明的 SHA-256），在底部显示一行提示，并在**你关闭程序时**安装；下次打开时就已经是新版本。如果已打开日志的竞赛正在进行，或最后一个 QSO 距今不到一小时，则不安装任何内容，等到下一次关闭时再装。正在关闭电脑时也是如此。如果同一文件夹中还打开着另一个 YA-CONTEST 副本，或打开着你自己启动的 VHF 模块，更新也会等到下一次关闭：遇到后一种情况，请先关闭模块，再关闭程序。由程序打开的模块会自动关闭。日志、设置和便携配置都会保留。同样的选项也在 **Impostazioni › Rete… › Aggiornamento automatico**（设置 › 网络… › 自动更新）中，那里还显示安装类型和上次检查的日期。更新方式取决于你的安装方式：

| 安装方式 | 如何更新 |
|---|---|
| Windows 安装程序 | 关闭时新的安装程序静默运行（如果当初为所有用户安装，Windows 会请求管理员权限）。 |
| Linux 的 .deb 软件包 | 与系统其他部分一样通过 apt：软件包会自动添加 YA-CONTEST 的签名软件源，因此更新通过**软件更新器**或 `sudo apt update && sudo apt upgrade` 到来。系统的自动更新（unattended-upgrades）不会动它，这样就不会在比赛中途更换版本。此外程序自己也会更新：下载新软件包并在关闭时安装；系统会要求你输入密码。如果 apt 已经更新过，则什么也不问。 |
| Linux: `.rpm`, Arch, Slackware | 程序下载新软件包并在关闭时安装；系统会要求你输入密码。 |
| 便携文件夹（Windows 的 zip、Linux 的 tar.gz、macOS 的 zip）, `.AppImage`, `YA-CONTEST.app` | 关闭时新版本取代旧版本：你自己的文件（配置、portable.txt、日志）不会被改动。如果出现问题，会自动恢复到之前的版本。使用 `.AppImage` 和 `YA-CONTEST.app` 时，旧版本会留在旁边，名称以 `.vecchio` 结尾，直到新版本成功打开：如果新版本无法启动，请将其删除，并从旧版本的名称中去掉 `.vecchio`。文件夹必须可写；否则会打开发布页面。 |

**需要多长时间。** 替换文件通常只需几秒；在较慢或负载较高的电脑上可能需要一两分钟。如果在此期间双击 YA-CONTEST，它不会立即打开：会等到替换结束后自动打开，且只打开一次。

**如果更新中断**（停电、杀毒软件），无论是文件夹方式还是 Windows 安装程序，YA-CONTEST 在第一次启动时会恢复之前的版本，重新打开并告诉你。如果程序根本打不开，在它的文件夹中可以找到 `RIPRISTINA-YA-CONTEST.cmd`（Linux 和 Mac 上为 `ripristina-ya-contest.sh`）：双击即可恢复之前的版本。该文件只在新版本尚未成功打开过时存在。使用安装程序时，Windows 也会在你下次登录时自动恢复之前的版本；如果当初是为所有用户安装的，可能会要求管理员权限。

> ℹ 提示: 如果 Windows 的路径中有带重音符号的字母（例如用户名«Nicolò»），在 0.9.9 及更早的版本中自动更新无法安装：这个版本请手动下载，以后的版本会自动到来。

**Aiuto › Aggiornamenti del programma**（帮助 › 程序更新）包括：**Controlla adesso**（立即检查）；**Installa ora l'aggiornamento scaricato (e riapri)**（立即安装已下载的更新并重新打开）；**Torna alla versione precedente…**（恢复到上一版本…）；**Controllo automatico all'avvio e ogni 6 ore**（启动时及每 6 小时自动检查）是／否；**Scarica da solo e installa alla chiusura**（自动下载并在关闭时安装）是／否（选«否»时会弹出窗口询问：**Installa ora e riapri**（立即安装并重新打开）、**Alla chiusura**（关闭时）、**Più tardi**（稍后）、**Salta questa versione**（跳过此版本））；**Anche le versioni di prova**（也包括测试版）是／否（选«否»时只接收正式版本）。

**恢复到上一版本。** 如果新版本不合你意，**Aiuto › Aggiornamenti del programma › Torna alla versione precedente…**（帮助 › 程序更新 › 恢复到上一版本…）会下载你之前使用的版本，检查后装回；日志和设置都会保留。被你放弃的版本不会再自动安装：程序等待下一个版本。需要联网，并且不能退回到 0.9.5 以前。如果你用新版本打开过日志，请先备份这些日志。对于 Linux 软件包，程序下载文件并给出需要输入的命令。

**Linux 软件包。** 要求输入密码的是系统（polkit，命令 `pkexec`），而不是 YA-CONTEST。如果你取消、密码错误或系统正忙，则保留之前的版本，程序会提示一次；该版本不会再自动提出安装。在 **Impostazioni › Rete… › Aggiornamento automatico**（设置 › 网络… › 自动更新）中可以看到原因和需要手动执行的命令；要重试：**Aiuto › Aggiornamenti del programma › Controlla adesso**（帮助 › 程序更新 › 立即检查）。如果没有 `pkexec`，软件包会被下载，由你用该命令安装。在不能这样安装软件包的系统上（例如 Fedora Silverblue），会打开发布页面。

> ℹ 提示: 对于 `.rpm`、Arch 和 Slackware，自动更新从包含此功能的版本开始：该版本需手动安装，以后的版本会自动到来。由程序安装 Linux 软件包的功能尚未在真实系统上测试过。

在 Linux 上用 apt 安装（只需一次；之后更新会自动到来）：

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

或者从发布页面下载 `ya-contest_<versione>_amd64.deb`，用 `sudo apt install ./ya-contest_<versione>_amd64.deb` 安装：软件源会在第一次安装时自动添加；如果你之后将其移除，它不会再回来。命令为 `ya-contest` 和 `ya-contest-vhf`，两个条目都在应用程序菜单中（业余无线电）。要全部删除：`sudo apt purge ya-contest`。

**内置数据库。** 安装包已在程序的 `data/db` 文件夹中包含 `Master.dta`、`MasterVHF.dta`、`MASTER.SCP`、`vhf.csv`（VHF 网格坐标）和 `vhfdb_eme_ghz.txt`（EME 和 GHz）：check partial、N+1 和网格坐标立即可用。`vhf.csv` 和 `MasterVHF.dta` 来自 IARU 1 区欧洲 VHF 竞赛的数据库。配置文件 `dati` 文件夹中的同名文件会取代内置文件。首次启动时以及之后每 7 天，程序会自动下载最新的 `cty.dat` 和 `MASTER.SCP`（静默进行；只有有新内容时才显示消息）。IARU 机器人的 VHF 网格坐标不会自动下载，因为该网站不允许程序下载：在你把新文件放入 `dati` 文件夹之前，一直使用内置副本。如果 check partial 找不到任何数据库，面板中会出现带解决办法的提示。

**Impostazioni › Banche dati › Apri cartella banche dati…**（设置 › 数据库 › 打开数据库文件夹…）打开 `dati` 文件夹。可以手动复制以下文件：

| 文件 | 用途 |
|---|---|
| `*.dta` (Master.dta) | 部分呼号检查；文件名含 «VHF» 的作为 VHF 数据库 |
| `*.scp` (MASTER.SCP) | 部分呼号检查和 N+1；RTTY 解码器 C 用它校正呼号 |
| `*history*.txt` | 呼号历史：呼号已知的交换信息。如果文件名以竞赛代码开头（例如 `CQWWCW_history.txt`），则只对该竞赛有效 |
| `CALL3*` | 呼号对应的网格坐标（VHF） |
| `*VHF*.csv` | 呼号对应的网格坐标（VHF） |
| `*EME*.txt` | EME 电台的网格坐标 |
| `groups.json`, `dxcc_matches_one_iota.json` | IOTA 官方列表：组名、编号检查、建议编号（见下文） |

数据库在启动时于后台读取；**Impostazioni › Banche dati › Ricarica le banche dati**（设置 › 数据库 › 重新载入数据库）无需重启即可重新读取。

**IOTA 列表。** iota-world.org 的官方文件仅供个人非商业使用，因此不包含在安装包中，程序也不会自动下载。请自行从 iota-world.org 的 **Downloads** 页面下载（**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**）：需要 `groups.json` 和 `dxcc_matches_one_iota.json`。把它们放入 `dati` 文件夹（**Elenco IOTA: apri la cartella dove metterlo…**，IOTA 列表：打开存放文件夹），然后重新载入数据库。如果缺少这些文件，打开带 IOTA 栏的竞赛时会提示一次警告和解决办法；程序仍可正常运行，只是没有组名，也不检查编号。

## 3. 主窗口

从上到下：

| 区域 | 内容 |
|---|---|
| 菜单栏 | File、Modifica、Visualizza、Impostazioni、Aiuto（文件、编辑、视图、设置、帮助）；右侧为竞赛名称、呼号和 UTC 时钟；旁边在需要时显示正在进行的休息、波段计时和比赛结束倒计时（第 5 章） |
| 电台条 | 频率、模式按钮、RUN/S&P、TUNE、电台状态；右侧为竞赛波段中本工位使用的波段 |
| 面板区 | 日志、接收文本、QTC、部分呼号检查、得分、集群、地图 |
| 输入行 | 呼号、交换信息栏、三行信息，以及在需要时显示的警告和«Da finire»（待完成）的 QSO；右侧为 3 行 × 4 列的 F1–F12 宏 |
| 状态栏 | QSO、分数、乘数、QTC、ODX、速率；总分；功放；右侧为发射文本和消息 |

### 电台条

- **频率**，单位 kHz，从电台读取。电台不再响应时变为红色，并显示«CAT perso»（CAT 已断开）（第 10 章）。旁边可能以红色显示«PTT non rilasciato: controlla la radio»（PTT 未释放：请检查电台）（第 10 章）。使用 IC-9700 时，如果电台上选中的是 SUB，下面一行会显示 **ascolto 432,200 ⇄**（收听 432,200 ⇄）：日志、号码和旋转器仍留在 MAIN，单击可将两者互换。末尾带«?»时，程序还不知道两个接收机中是哪一个换了波段（第 10 章）。
- **模式按钮**。单击：切换到竞赛允许的下一个模式；在 HF 上，即使竞赛不包含 RTTY，也会经过 RTTY（会有提示说明 QSO 计 0 分）。右键：所有模式（CW、SSB、RTTY、PSK、FT8、FT4、FM、MSK144、JT6M、FSK441）。规则不允许的模式会标注 «non previsto dal regolamento: QSO a 0 punti»（规则未规定：QSO 计 0 分）：这些 QSO 不给乘数，该电台可以用正确的模式再次通联。只在当前波段不允许的模式旁会注明«solo un avviso»（仅为警告）：QSO 仍会记录。FM 和 AM 按 SSB 计算。
- **RUN / S&P**。单击：在两者间切换（也可用 Alt+U）。RUN 时按钮为黄色。在 HF 上它也会自动切换：F1 进入 RUN，转动 VFO 离开 CQ 频率则切换到 S&P。**Ctrl+Q** 返回 CQ 的频率和模式，并进入 RUN（第 5 章）。
- **TUNE**：用于调谐的载波（第 10 章）。调谐时按钮变色并计秒。
- **− 28 WPM +**（仅限 CW，在 TUNE 旁边）：用鼠标改变 CW 速度，每次单击或滚动滚轮改变 1 WPM；PgUp / PgDn 每次 2。
- **台站面板**（可选）：电台条下方的一行，仅在有旋转器（第 10 章“旋转器”）或使用 IP-TRX-CTRL 的远程电台时显示。
- **电台状态**：电台名称和连接状态、异频、RIT、电键器和 CW 速度、旋转器方位角、RTTY 错误。
- **竞赛波段**（右侧，最多 10 个），限于本工位使用的波段（第 15 章）。当前波段高亮显示；对于正在输入的呼号，其他波段用颜色标示：乘数、新的、重复（删除线）。单击某波段：QSY 到当前模式下该波段最后使用的频率，否则到一个典型频率。

### 状态栏

左侧：`QSO`、`Punti`（分数）、`Molt.`（乘数）、`QTC`、`ODX`（VHF）、最近 10 个 QSO 的 `Rate`（速率）；然后是大字显示的总分、功放状态，以及（开启时）降噪 `NR 1,2 %`（所用 CPU；单击 = 开/关）。开启回放时还有 **↺ 30 s**（第 9 章）。右侧：最近一次发射的文本（`TX: …`，话音时为 `▶ F1 …`）和程序消息，消息 8 秒后消失。

### 自动布局

当 **Visualizza › Disposizione pannelli…**（视图 › 面板布局…）为 «automatica»（自动，默认）时，布局取决于窗口宽度除以 Caratteri e dimensione（字体和大小）中所选的缩放比例：

| 宽度 | 布局 |
|---|---|
| 小于 1200 px（紧凑） | 左侧为频段图；其后为日志，数字模式下其下方为接收文本；右侧为选项卡：Check、QTC、Punti、Mappa（检查、QTC、得分、地图） |
| 1200–1700 px（中等） | 左侧为频段图；日志、固定的 Check partial（部分呼号检查）、选项卡（Mappa、QTC、Punti） |
| 大于 1700 px（宽） | 左侧为频段图；中间为日志，其下方并排接收文本和 QTC；右侧上方为 Check，下方为选项卡（在使用地图的 VHF 竞赛中：右上方为大地图，其下的选项卡中为 Check 和 Punti） |

在 VHF 竞赛中地图为可选：**Visualizza › Mappa nei contest VHF: sì/no — cambia**（视图 › VHF 竞赛中的地图：是／否 — 更改）（默认为是）。

列与列之间有分隔条，可用鼠标拖动来加宽或缩窄各列（band map、日志、check、分数/地图）；所选宽度会按每种布局分别保存。

**Testo ricevuto**（接收文本）面板只在数字模式（RTTY、PSK、FT8、FT4）和开启解码器的 CW 中出现。**QTC** 面板只在有 QTC 的竞赛（WAE）中出现。在使用网格坐标的竞赛中，地图为网格地图。网格地图可用鼠标拖动来移动；滚轮改变缩放（鼠标下的点保持不动）；双击 = 重新以你的网格坐标为中心。单击某个圆点会显示该 QSO 的详情 15 秒：呼号、时间、波段、模式、发送和接收的交换信息、公里数、分数和奖励分。地图标题中有 **Etichette**（标签）（有空间时显示方格名称）和 **Confini**（边界）（海岸线和国界，分区地图上也有）；所选内容会保存。选择 **Stati USA**（美国各州）显示 50 个州（阿拉斯加和夏威夷在下方的框中）：已联络的州（根据收到的交换信息）显示为绿色，下方显示数量。

**得分栏。** 在电台栏下方，用大字显示：QSO、分数、乘数（如果竞赛有）、QTC 和速率。在电台栏中电台状态旁边：VHF 竞赛显示 **ODX**（呼号和公里数），得分显示在栏的右侧；HF 显示**得分**。日志的最后一列显示新的乘数，在有奖励分的竞赛中（IAC：新方格）还显示该 QSO 获得的奖励分（例如«bonus +500 JN61»）。

**不允许的模式或波段。** 如果规则不允许在该波段使用你当前的模式，各栏下方会出现一行带边框的文字并说明原因，例如«⚠ 2 m FM: …»。这只是警告：QSO 仍会记录。在允许 10 GHz 及以上使用 FM 的竞赛中，在这些波段上不警告。可在 **Tasto Invio**（Enter 键）中关闭（第 15 章）。

**比赛结束。** 在最后 15 分钟内，时钟旁显示«Fine fra 12 min»（12 分钟后结束），然后显示«GARA FINITA»（比赛结束）。之后进行的 QSO 保留在日志中，带«(dopo la fine)»（比赛结束后），计 0 分。只有在竞赛日期和时长确定时才会这样；开始时间可在活动时间窗口（Ctrl+O）中更正。可在 **Tasto Invio**（Enter 键）中关闭（第 15 章）。

**日志行数。** 在日志的某一行上右键单击会打开该 QSO 的编辑窗口（确定保存，取消保持原样；无论哪种情况，分数都会从头重新计算）。在日志的空白处右键单击会打开菜单，可选择显示几行（全部、最近 5、10、15、20 行），其中还有针对所选 QSO 的菜单项；在某一行上 **Ctrl+右键单击**则为该 QSO 打开此菜单。 **Visualizza › Righe del log: … — cambia**（视图 › 日志行数：… — 切换）依次在全部、最近 5、10、15、20 行之间切换。选择数字后，日志高度为相应行数，其余空间留给接收文本和瀑布图。

### 自定义分区布局

在 **Visualizza › Disposizione pannelli…** 中勾选 **Personalizzata**（自定义），并为每个面板选择分区：

| 分区 | 位置 |
|---|---|
| Sinistra（左） | 左列 |
| Centro（中） | 中间上部 |
| Centro in basso（中下） | 中间下部 |
| Destra in alto（右上） | 右列上方 |
| Destra in basso（右下） | 右列下方 |
| Nascosto（隐藏） | 不显示该面板 |

| 面板 | 默认分区 |
|---|---|
| Log（日志） | Centro |
| Testo RTTY/CW（RTTY/CW 文本） | Centro in basso |
| QTC | Centro in basso |
| Check partial（部分呼号检查） | Destra in alto |
| Punti（得分） | Destra in basso |
| Cluster（集群） | Sinistra |
| Mappa（地图） | Destra in basso |

同一分区中的多个面板会成为选项卡。空分区会消失；没有中间分区时，最后一列占用剩余空间。分区之间的分隔条可用鼠标拖动，尺寸在下次启动时保留。**Ripristina le zone di serie**（恢复默认分区）恢复为上表。

> ℹ 提示: 如果把 QTC 设为 «Nascosto»（隐藏），在 WAE 中按 Ctrl+Z 会将其恢复到默认分区。

### 字体和大小

**Visualizza › Caratteri e dimensione…**（视图 › 字体和大小…）：

| 选项 | 作用 |
|---|---|
| Interfaccia（界面） | 菜单、面板、按钮和窗口的字体。默认 Inter（内置，带斜线的零）；也可选系统字体 |
| Spaziatura fissa（等宽） | 呼号、交换信息栏、日志、接收文本的字体。默认 Roboto Mono（内置，带斜线的零） |
| Dimensione（大小） | 80、90、100、110、125、140、160 %：放大或缩小整个窗口，包括文字 |
| Anteprima（预览） | 用等宽字体显示的一行测试文字 |

界面字体在下次启动后完全生效；大小和等宽字体立即生效（部分栏位在下次启动后生效）。

**按窗口部分设置。** 在总体选项下方有一个表格，窗口的每个部分一行：日志、Bandmap 和 cluster、Check partial、接收文本（RTTY/CW）、分数、QTC、地图和输入行（呼号、交换信息栏及其下方的信息行；不包括 F1–F12 键）。为每一部分选择**字体**（«come il resto»（与其他相同）= 总体字体）和以磅为单位的**大小**，大小针对该部分的主要文字（例如 check partial 中的呼号或呼号栏）；«auto»= 默认大小，写在括号中。该部分的其余内容（标题、表头、输入栏）按比例放大或缩小，包括 bandmap 中绘制的呼号和地图上的文字。预览显示所选效果；**Ripristina**（重置）把一行恢复为«come il resto / auto»，**Ripristina tutte le sezioni**（重置所有部分）全部恢复。所选内容在按 OK 后立即生效，无需重启，并与总体大小（%）叠加。

**Tema**（Visualizza › Tema 菜单，视图 › 主题）从 NBMODES-IC8TEM 的六个主题中选择一个：**Chiaro**（浅色）、**Notte**（夜间）、**Nero**（黑色）、**Pastello azzurro**（淡蓝色）、**Malva**（锦葵紫）和 **Scia meteorica**（流星余迹）（Notte、Nero 和 Scia meteorica 为深色），或者在分隔线之后，选择 YA-CONTEST 自己的三个主题之一，均为深色，专为长时间操作设计：**Arancione**（橙色：暖棕色背景，控件为橙色，警告为金黄色）、**Verde**（绿色：深绿色控制台，第二组乘数为青柠绿）和 **Rosso**（红色：近黑背景配红色点缀，蓝光很少：适合夜间）。在这三个主题中，状态颜色仍然清晰可辨：新呼号为浅蓝色（Rosso 中为淡金色），新乘数为红色，重复为带删除线的灰色。圆点标示当前使用的主题；切换立即生效，无需重启，band map、地图和对话框也一并生效，并会保存。默认主题为 Notte；原来使用旧深色主题的会得到 Notte，使用浅色主题的会得到 Chiaro。

### 面板

**日志。** 列：UTC、Banda（波段）、Modo（模式）、Nominativo（呼号，重复的带 «(dupe)»）、Inviato（发出的交换信息），然后每个接收字段一列（使用竞赛的标签），Pt（分数）和 Molt.（新乘数；一个 QSO 带来多个时显示 «×2»、«×3»）。Banda 列中的«⚠»表示 CAT 断开时记录的 QSO；«(da completare)»（待补全）表示交换信息不完整时保存的 QSO；«(dopo la fine)»（比赛结束后）表示比赛结束后进行的 QSO，计 0 分；«(loc. non confermato)»（网格坐标未确认）表示网格坐标由程序建议、从未听到。双击某行：编辑该 QSO。右键单击某行：同样。Del：经询问后删除所选 QSO。其他操作，包括 **Locatore confermato**（网格坐标已确认）和 **… è di…**（… 属于…；指定正确的国家，第 5 章），请在该行上 Ctrl+右键单击。单击日志后直接输入即可：字母、数字和 Enter 会回到呼号栏。

**部分呼号检查。** 四组：MASTER.SCP/Master.dta 中包含你所输入内容的呼号（完全相同的以颜色显示），**N+1**（相差一个字符的呼号，按该模式的典型错误排序），**Nel log**（日志中：呼号相似的最近 QSO；当前波段的为灰色），**Call history / locatore**（呼号历史 / 网格坐标）。单击某呼号：填入呼号栏。

**按波段和模式的乘数**（**Visualizza › Moltiplicatori per banda e per modo…**（视图 › 按波段和模式的乘数…）或 **Ctrl+M**）：一个窗口，每种乘数（国家/地区、分区、IOTA、省份…）一张表；每个已联络的值在你已联络过的波段和模式（CW、SSB、DIG）列中打勾，底部为合计。在乘数按波段**和**模式分别计算的竞赛中，波段格内显示模式字母：**C** = CW，**S** = SSB，**R** = RTTY（**D** = 数字模式，如果竞赛允许多种数字模式）；实色 = 已完成，淡色 = 尚缺。鼠标移到上面可看到完整说明。ARI DX 中也有这些字母（C、S、R），但那里每个波段的乘数只算一次。每次 QSO 后自动更新；**Cerca**（搜索）框用于筛选（例如 DL、14、EU-031）。每张表下方有汇总：已联络数与可能总数，以及集合已知时尚缺项的列表（省份、美国州、分部及竞赛的其他列表；CQ 分区 1–40 和 ITU 分区 1–90）；IOTA 在载入官方列表后按大洲计数（EU、AF、AS、NA、OC、SA、AN）。对于按波段计算的乘数（例如 SP DX RTTY 的 powiat，共 380 个代码），每个波段还有一行，«20 m: lavorati 12 su 380, mancano 368»（已联络 380 个中的 12 个，还缺 368 个）：单击即可打开该波段所缺项目的列表。在地图中，选项 **Isole IOTA**（IOTA 岛屿）在列表全部组之上以橙色显示已联络的组。

**Andamento del rate**（速率走势）（**Visualizza › Andamento del rate…**（视图 › 速率走势…）或 **Ctrl+R**）：一个在每个 QSO 之后自动更新的窗口（另外每 30 秒更新一次，因为即使没有新 QSO，最近几分钟的速率也会变化）。重复不计。

- 顶部是以 QSO/小时为单位的速率：**ultimi 10 QSO**（最近 10 个 QSO）和 **ultimi 100 QSO**（最近 100 个 QSO）（与状态栏相同：QSO 数除以从其中最早一个到现在的时间）、**ultimi 60 minuti**（最近 60 分钟）、**ultimi 10 minuti**（最近 10 分钟），以及本次竞赛的 **migliori 60 minuti**（最佳 60 分钟）和 **migliori 10 minuti**（最佳 10 分钟），并附上其结束时间。
- 上方的图表：每个 UTC 小时的 QSO，按**波段**、按**模式**或按 **run / S&P** 划分（选项 **Barre**（柱状））。颜色固定，色觉不佳的人也能区分；超过八个波段或模式时，最后的归入«其他»。鼠标移到某个小时上会显示详情：QSO、分数、新乘数、按波段/模式的划分、run 和 S&P、累计值，以及（如有）上一份日志在同一小时的数据。
- 下方的图表，使用相同的时间轴：累计的 **QSO**、**QSO 分数**或**得分**（选项 **Cumulato**（累计））。虚线以最近 60 分钟的速率延续到竞赛结束。
- **Confronta con**（与…比较）：日志文件夹中同一竞赛的日志（通常是上一年的），或 **Altro file…**（其他文件…）；以虚线显示，从开始按小时对齐，显示累计 QSO 或分数。**Togli**（移除）将其隐藏。
- **Per banda**（按波段）和 **Per modo**（按模式）表格：QSO、分数、新乘数、占总数的比例以及最近一小时的 QSO。
- **Proiezione a fine contest**（竞赛结束预测）：开始（第一个 QSO 所在的整点）和结束（根据规则规定的时长，如果定义中注明），平均速率和当前速率，以当前速率和平均速率在比赛结束时能达到多少 QSO，以及按目前乘数估算的得分（实际上乘数还会增加：这是保守估计）。
- **Obiettivo**（目标）：输入 QSO 数或分数；窗口会显示还差多少以及到结束需要多高的速率，并与当前速率比较。目标会保存。

**得分。** 按波段的表格，含 QSO、分数和每种乘数一列，然后是合计、总分、公式、（50 MHz 及以上）**Media pt**（平均分）（每个 QSO 的分数，按规则计算）和 **Media km**（平均公里）（真实的平均距离，不含乘数和奖励分）列、重复数、最近 10 和 100 个 QSO 的速率以及持续时间。

**频段图和集群。** 显示当前波段的报告（spot；默认为最近 30 分钟），显示在可单击的频率标尺上（第 11 章）。

**地图。** 通过面板的下拉菜单选择三种视图：**Locatori (VHF)**（网格）、**Zone CQ**（CQ 分区）、**Zone ITU**（ITU 分区）。初始视图取决于竞赛。

- 网格：已通联的网格为绿色，250、500、750 和 1000 km 的圆，每个 QSO 一条线（最长的 ODX 为黄色），旋转器扇区，正在查找的电台显示为紫色小方块，底部显示 ODX。需要在 Stazione（电台信息）中填写你的网格坐标。
- 分区：世界地图，已通联的分区为绿色，当前呼号的分区为黄色；底部显示 «zone lavorate: n/40»（已通联分区，或 n/90）。

## 4. 打开竞赛与 Cabrillo 文件头

### 新建竞赛

**File › Nuovo contest…**（文件 › 新建竞赛…）打开竞赛列表。在 **Cerca**（搜索）框中输入名称或 Cabrillo 代码的一部分。列表是一张表格，每个竞赛一行：**Data**（日期，即下一次举行的日期）、**Contest**（竞赛）、**Cabrillo / titolo EDI**（Cabrillo / EDI 标题，即写入日志文件的名称）、**Modi**（模式）、**Bande**（波段）、**Ore**（小时数）。单击列标题排序，再单击一次反向；默认从今天起按日期排序，所选排序会保存。以普通字体显示的日期是已公布的日期；**≈** 表示根据竞赛规则推算（例如«三月的第二个完整周末»），有待确认；斜体表示只知道月份的竞赛（«giorno da fissare»，即日期待定），以及排在最后的、只知道往届日期的竞赛。鼠标停在某一行上会显示规则文本。右侧可选择范围（**Tutti**（全部）、**HF**、**VHF / UHF / SHF**）和日期（**Tutte le date**（所有日期）、**Solo date accertate**（仅已确认的日期）、**Prossimi 30 giorni**（未来 30 天））。仅限其他国家电台参加的竞赛，或从你的国家参加不得分的竞赛，以**灰色**显示，并在名称旁注明原因（例如 «in classifica solo stazioni in Germania»，即仅德国电台参加排名；«da fuori W/VE non si fanno punti»，即 W/VE 以外不得分）；国家取自 **Stazione**（电台）中的呼号。这些竞赛仍可选择。

启动时程序会重新打开上次的竞赛和日志。如果打开竞赛时未指定日志，文件为 `CODICE_AAAA.yalog`。如果找不到该日志（U 盘、网络磁盘或云端尚未就绪），程序会停下来询问：**Riprova**（重试）、**Scegli il log**（选择日志）或 **Comincia un log nuovo**（新建日志）。如果你新建日志，之前的日志不会被忘记：它重新出现时，程序会建议你打开它。

**分场次或分晚进行的竞赛。** 如果启动时已打开日志的场次已经结束，而同一竞赛的另一场次正在进行或将在 6 小时内开始，程序会自动用相同的数据打开一个新日志，并告诉你。之前的日志保持原样：可在 **File › Apri log…**（文件 › 打开日志…）中找到。如果日志是你在最近 24 小时内自己打开的，则不会这样；在多人操作中，或日期不确定时，只给出提示。可在 **Dati e categoria**（数据和类别）的 **Contest a tappe**（分场次竞赛）一项中关闭。

**开始之前的基本数据。** 选好竞赛并按 **Avanti**（下一步）（或双击）后，会打开一个表单，填写将写入 Cabrillo 或 EDI 的数据：呼号、网格坐标、分区、功率、天线、地址、本竞赛交换信息中用到的数据（省份、分部、IOTA、会员号）、波段和模式、姓名、电子邮件、俱乐部、操作员、类别或 EDI 组别。其中已填好你上次在该竞赛中使用的值，若没有则为通用值；**Rimetti i dati di Impostazioni › Stazione**（恢复 设置 › 电台信息 中的数据）可恢复为通用值。更改呼号（例如 EA8/IC8XYZ）后，分区会重新计算。将要创建的文件名显示在网格坐标下方。**Apri il contest**（打开竞赛）创建日志；按 **Annulla**（取消）则保持原来的竞赛打开。紧接着会打开 **Controlla i messaggi**（检查消息）（第 6 章）。

**File › Apri log…**（文件 › 打开日志…）打开已有的 `.yalog` 日志：竞赛、呼号、网格坐标和类别都会恢复为制作该日志时的内容，因为它们写在日志里。

打开竞赛时：

- 如果当前模式不在竞赛模式中，切换到竞赛的第一个模式；
- 如果当前波段不属于竞赛，切换到竞赛的某个波段；
- 交换信息栏和日志列按规则设置；
- 文件头数据和类别恢复为该竞赛保存的值。

### 日志文件

`.yalog` 日志是只追加的文本文件：每次输入、修改、删除和 QTC 都作为一行立即写入磁盘。文件名为 `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`，例如 `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog`（«/» 变为 «-»）：同一竞赛的两个日志，一个在家操作、一个便携操作，从文件名就能区分。如果在日志打开时更正呼号或网格坐标，文件名也会随之改变（多人操作时除外）。第一行是日志的基本数据。用以前版本制作的日志保留原来的名称，并在你第一次打开时写入这些数据。即使电脑断电，最多只丢失正在进行的 QSO；崩溃后写了一半的行在重新读取时会被跳过。**File › Apri cartella dei log**（文件 › 打开日志文件夹）打开该文件夹。

**同一日志被打开两次。** 如果该日志已在另一个 YA-CONTEST 副本中打开（在本机或网络上的另一台电脑上），这里将以**只读**方式打开，顶部显示一条红色横条：可以查看和导出，但不能记录、修改或删除。这样流水号就不会重复。要在这里写入，请关闭另一个副本，然后按横条中的 **Rileggi il log**（重新读取日志）。在只读副本中更改的设置也不会保存。如果两个副本打开的是不同的日志，每个副本只保存你在其中更改的内容。

**用较新版本创建的日志。** 从 1.0 起，每个日志都记有创建它的 YA-CONTEST 版本。如果你打开较新版本的日志，例如在一台未更新的第二台电脑上，程序会先在日志旁创建一个副本 `…_versione-1-2-0.copia-data-ora.yalog`，然后在顶部的黄色横条中说明并给出副本的路径。你可以立即继续操作：本版本不认识的数据不会显示，但在修改 QSO 或 QTC 时它们仍保留在日志中。每个日志和版本只创建一个副本。如果创建副本失败，横条会说明原因，日志仍会打开。只有日志格式确实改变时才出现此警告，并非每个版本都有；可在 **Impostazioni › Rete › Backup**（设置 › 网络 › 备份）的 **Log di una versione più nuova**（较新版本的日志）框中关闭，但副本仍会创建。

### 本竞赛的数据和类别

**Impostazioni › Dati e categoria di questo contest…**（设置 › 本竞赛的数据和类别…）包含 Cabrillo、EDI 和在线得分的文件头。最上方是 **Stazione in questo contest**（本竞赛中的电台）：只在本竞赛中使用的呼号和网格坐标（默认为 **Impostazioni › Stazione**（设置 › 电台信息）中的通用值；例如特殊呼号或便携运行时的网格坐标）。在电台栏中，频率之前显示当前打开竞赛的呼号和网格坐标。这些数据与新建竞赛前打开的表单相同，并且**属于当前打开的日志**：更改它们不会影响其他日志。与通用值相同的项目，会在你更改 **Impostazioni › Stazione** 时随之改变。

如果功率超过所选类别的上限，窗口会提示：«⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.»（1000 W 超过类别 LOW 的上限（100 W）：如果有误，请更正类别或功率。）这只是警告。如果在已有 QSO 时更改功率、分区或省份，另一条警告会说明有多少 QSO 仍使用之前的交换信息：日志不会自动更改。

| 选项 | 作用 |
|---|---|
| Nome, Email, Club（姓名、邮箱、俱乐部） | 日志文件头 |
| Operatori (multi-op)（操作员，多人操作） | 操作员的呼号 |
| Operatore（操作员） | SINGLE-OP、MULTI-OP、CHECKLOG |
| Assistenza（辅助） | NON-ASSISTED、ASSISTED（如使用集群、RBN 或 Skimmer） |
| Banda（波段） | ALL 或单一波段（也可为 VHF/UHF/SHF，例如 20M、2M、432） |
| Potenza（功率） | HIGH、LOW、QRP（限制见规则） |
| Modo（模式） | MIXED、CW、SSB、RTTY、DIGI、FM；在单一模式的竞赛中始终以竞赛模式为准 |
| Trasmettitori（发射机） | ONE（多人单机）、TWO（多人双机）、LIMITED、UNLIMITED（多人多机）、SWL |
| Stazione（电台） | FIXED、PORTABLE、MOBILE、ROVER、ROVER-LIMITED、ROVER-UNLIMITED、EXPEDITION、HQ、SCHOOL、EXPLORER |
| Overlay（附加组别） | —、CLASSIC、ROOKIE、YOUTH、TB-WIRES、NOVICE-TECH、OVER-50 |
| Tempo（时间） | —、6-HOURS、8-HOURS、12-HOURS、24-HOURS（仅当规则有规定时） |
| Progressivo（流水号） | 只读：根据竞赛和类别，全程连续，或每个波段从 001 开始 |
| Controllo della categoria（类别检查） | **Prima dell'invio controlla i QSO fuori dalla categoria**（提交前检查类别之外的 QSO）：默认开启，适用于所有竞赛。开启时，Cabrillo 中申报的得分是你所在类别的得分；关闭时，是整个日志的得分（第 14 章） |
| Promemoria d'invio（提交提醒） | **All'avvio ricordami i log ancora da mandare**（启动时提醒我尚未提交的日志）：默认开启，适用于所有竞赛（第 14 章） |
| Contest a tappe（分场次竞赛） | **All'avvio apri un log nuovo se ne comincia un'altra**（启动时如有新场次开始，则打开新日志）：默认开启，适用于所有分场次或分晚进行的竞赛 |

类别还用于多人操作时选择发射规则（第 12 章）。使用 **CLASSIC** 附加类别（CQ WW 和 CQ WPX）时，程序会在正常得分旁自动计算 Classic 得分（第 5 章，*活动时间和休息*）；类别中没有 CLASSIC 一词则不计算。Cabrillo 中写入你所选的类别。在 IOTA 中，已保存的 DXPEDITION 一词会保留。

**电台日志。** **File › Log di stazione**（文件 › 电台日志）打开竞赛之外日常使用的日志：只有一个文件 `STATION_log.yalog`，永不结束。它没有得分、乘数，也没有重复。可输入呼号、信号报告、姓名、QTH 和备注；输入栏下方显示 «Mai collegato»（从未通联），或你与该电台通联过几次、在什么时候。

**File › Copia questo contest nel log di stazione**（文件 › 将本竞赛复制到电台日志）添加当前竞赛的 QSO，并跳过已有的 QSO。

## 5. 输入 QSO

### 呼号栏和交换信息

输入呼号：全部自动转为大写。输入 3 个字符后，输入栏下方出现三行：

1. 国家/实体、大洲、CQ 分区、距离（km）和方位角；
2. **DOPPIO su questa banda**（本波段重复，灰色），或 **Nuovo moltiplicatore: …**（新乘数），或 **Nuovo · n punti**（新 · n 分）。呼号的颜色与 N1MM 相同：值至少两个不同乘数时（例如 CQ 分区和国家）为**绿色**，值一个时为**红色**，重复时加删除线；
3. 启用 QRZ.com 时，显示姓名、城市、网格坐标、QSL 管理员和 LoTW（第 13 章）。

交换信息栏随竞赛而变；如果规则有规定，也随呼号而变（例如 W/VE 或 DX）。在输入行中，呼号之后先是你发送的内容：**RST tx**（可以修改，例如在 CW/SSB 混合 QSO 中），以及竞赛需要时以粗体显示的**序号**和其他发送数据；然后是你接收的内容（**RST rx**、序号、网格坐标、乘数）。RST 栏自动填入 599（话音为 59），并随模式切换而变化：从 CW 切换到 SSB 时 599 变为 59，反之亦然（你自己写的、不是 59/599 的报告会保留）。程序按以下顺序建议已知的交换信息：**本竞赛的日志**（与该电台最近的一个 QSO）、**呼号历史**（call history），CQ 和 ITU 分区则还有 **cty.dat**。如果你修改了分区，将保留你的值。对于移动中的电台（/M、/MM、/AM、/R），不会从日志中再次建议其位置。在 IARU HF 中，各协会的电台发送缩写（DARC、R1…）：该栏接受它来代替 ITU 分区，并且对 DA0HQ 等电台不建议任何分区。程序建议的值（日志、呼号历史、分区、IOTA、网格坐标）会以**灰色斜体**显示，直到你在字段中用空格键、Tab 或 Enter 确认，或重新输入：这样就能分辨你听到的内容和程序预期的内容。记录不会被阻止；如果你更改呼号，未确认的值会更新或移除。

**在栏位间移动。** Space 或 Tab：下一栏，依次经过所有栏：呼号、RST tx、RST rx、号码、网格坐标。Shift+Tab：上一栏。在两个信号报告栏中，第二位数字已被选中：按 `2`，59 就变为 52。如果你希望直接跳到号码，请在 **Impostazioni › Radio, keyer e audio… › Tasto Invio**（设置 › 电台、电键器和音频… › Enter 键）中开启 **Con Spazio: Salta i rapporti già scritti**（按空格时：跳过已填写的信号报告）；Tab 始终经过所有栏。

**更改信号报告。** 在任何一栏中，**Alt+V** 跳到收到的信号报告，**Alt+Shift+V** 跳到发出的信号报告，第二位数字已被选中；Enter、Space 或 Tab 让你回到原来的位置。在信号报告末尾可以加上 **s**（scatter，散射）、**a**（aurora，极光）或 **m**（multipath，多径）：`59s`。

**更换电台。** 如果你选择另一个电台（一条 spot、接收文本或部分呼号检查中的一个呼号），输入行会清空并重新开始；如果你只是在更正呼号，已填写的交换信息会保留。一个已完整但尚未记录的 QSO 不会因为一次单击而丢失：第一次会显示«⚠ QSO con … completo ma non registrato»（与 … 的 QSO 已完整但未记录），只有在 5 秒内重复同一命令才会离开。

**缩写数字。** 开启 **Numeri abbreviati**（缩写数字，默认开启，第 15 章）时，在流水号中可以输入 N = 9、T 或 O = 0、A = 1：«1TN» 在输入时即变为 109。日志中记录的是数字。

### 自由输入：在一行中输入整个 QSO

如果你喜欢像 TACLog 那样把所有内容写在一行中，请在 **Impostazioni › Radio, keyer e audio… › Tasto Invio**（设置 › 电台、电键器和音频… › Enter 键）中开启 **Scrittura libera**（自由输入）（默认关闭）。在呼号栏中以任意顺序输入各项，用空格分隔：`IK1ABC JN45OM 59R 014`。下方会显示每一项归入哪里：橙色为存疑的，红色为无法识别的。

- **Space** 分隔各项；**Tab** 把它们放入各栏并移到那里；**Enter** 把每一项放入对应的栏，QSO 照常继续。
- 无法识别的项会留在输入行中，QSO 不会被记录，即使按 Ctrl+Enter 也不行。要更正，请重新输入该项。
- 如果某一项存疑，需要再按一次 Enter 才能记录。

| 输入 | 含义 |
|---|---|
| `59R` | 收到的信号报告 59 |
| `59SR`, `59AR`, `59MR` | 收到的信号报告，经散射、极光或多径 |
| `59SS`, `59AS`, `59MS` | 发出的信号报告，经散射、极光或多径 |
| `59S` | 收到的信号报告，经散射；在 5 GHz 以下存疑，因为也可能表示“发出” |
| `45` | 号码；如果是信号报告，请输入 `45R` |

### Enter：ESM 或 CT/QARTest 方式

在 **Impostazioni › Radio, keyer e audio… › Tasto Invio**（设置 › 电台、电键器和音频… › Enter 键）中选择。默认为 ESM。

操作时开关此功能，可用 RUN 旁边的 **ESM** 按钮：绿色 = 开启。ESM 开启时，下一次按 Enter 将发送的 F 按钮带有边框。适用于 CW、RTTY 和话音。

**自动从 RUN 切换到 S&P**（仅 HF；用 **Run/S&P automatico**（自动 Run/S&P）关闭，第 15 章）。F1 进入 RUN 并记住 CQ 频率，每个波段一个。如果在 CW 和 RTTY 中转动 VFO 超过 300 Hz，或在话音中超过 1 kHz，则切换到 S&P；split 不计。**Ctrl+Q**，或单击频段图上的 **CQ** 标记，返回 CQ 的频率和模式，并进入 RUN。如果你自己用按钮或 Alt+U 切换，则由你决定，直到再次按 F1。频率改变时，自动 CQ 停止。

**ESM（与 N1MM 相同）**，RUN 时：

| 情况 | Enter 的动作 |
|---|---|
| 呼号栏为空 | F1（CQ） |
| 呼号重复 | 与其他电台相同：再次呼叫你的人，日志中往往没有你。关闭 **Lavora i doppi in RUN**（在 RUN 中通联重复电台，第 15 章）时：发送含«QSO B4»的键（默认 F7） |
| 交换信息不完整 | F5 + F2（对方呼号和交换信息），焦点移到下一栏 |
| 你已回复该呼号，光标停在仍为空的交换信息栏 | F8（AGN）：请求重发 |
| 同上，但在使用网格坐标的竞赛中只缺网格坐标，或只缺号码 | «LOC?»，或消息文本或标签中含«NR?»的键（默认 F9）：只询问所缺的那一项 |
| 交换信息完整 | F3（TU）并记录 QSO |
| 交换信息完整，但你在回复之后改过呼号 | F5 + F3（正确的呼号和 TU）并记录 QSO |
| 你在前一个电台的呼号上输入了另一个电台 | 对新电台发送 F5 + F2；前一个电台的交换信息被清除 |

S&P 时：

| 情况 | Enter 的动作 |
|---|---|
| 呼号栏为空 | 无动作 |
| 光标在呼号栏 | F4（我的呼号），每次按下都发送；光标留在原处 |
| 光标在交换信息栏，交换信息尚不完整 | F4（我的呼号） |
| 光标在交换信息栏，交换信息完整（即使只是建议值） | F2（交换信息）并记录 |
| 交换信息完整时按 Ctrl+Enter | F2（交换信息）并记录，在任何一栏都可以 |

对方电台应答你时，用 Space 或 Tab 进入交换信息栏。因此得到应答后只有在你决定时才会继续，由程序建议的交换信息不会自行记录任何内容。

**S&P 中转动 VFO**（仅 HF）。如果你离开一个已输入但尚未呼叫的电台，呼号会从栏中移除，这样就不会把一个电台记录在另一个电台的频率上。它仍留在频段图上原来的位置，带一个淡色标记«non chiamata»（未呼叫）。如果你已经填写了交换信息，则不作任何改动。可用 **Cambio di stazione in S&P**（S&P 中更换电台）关闭（第 15 章）。

**QSO 何时写入日志。** 当结束 QSO 的那条消息真正发出时，QSO 才被记录。如果消息没有发出（电台或端口未连接、PTT 未就绪、不允许发射、在开始之前按了 Esc），各栏保持已填写状态，并显示«⚠ … non registrato, il messaggio non è partito»（… 未记录，消息未发出）：再按一次 Enter，或按 **Ctrl+Enter** 仍然记录。如果消息已在发射时按 Esc，QSO 已在日志中，程序会说明这一点。如果没有任何内容需要发射，则立即记录。

话音模式下，F5 + F2 是两条语音消息，在 PTT 按下的状态下连续发出。

**LOC? 和 NR?** 在话音中，如果该消息没有 WAV 文件，或没有任何键的标签为«NR?»，则不发射任何内容，并有提示要求你口头询问：«Manca il numero: chiedilo a voce»（缺少号码：请口头询问）。要让程序代你询问，请选择一个 WAV 文件，并在其标签中写入 `NR?`。在 CW 和 RTTY 中，如果«LOC?»消息为空，或没有任何键含«NR?»，则发送 AGN。如果希望始终发送 AGN，请关闭 **Manca un pezzo**（缺少一项）（第 15 章）。

**CT/QARTest 方式**：交换信息完整时，Enter 记录 QSO；Ins = 对方呼号和交换信息；+（包括数字小键盘上的 +）= F3（TU）并记录。如果缺少某一栏：«⚠ manca …: QSO non registrato»（缺少 …：QSO 未记录）。

**Ins** 键在 ESM 方式下也发送«对方呼号 + 交换信息»。

**记录之后收到«NR?»。** 呼号栏为空时，F2、Ins 以及其他含流水号的消息会重发你最后记录的那个 QSO 的交换信息，使用它的号码（F1 和 F3 除外）。在话音中，底部状态栏会显示需要口头重复的号码：«Ripeto 123 a …»（向 … 重发 123）。

### 等候中的呼号（Alt+A）

你在 RUN 中，有两个电台同时呼叫你：输入第一个呼号，然后按 **Alt+A**（或 **Modifica › Metti in attesa il nominativo scritto**（编辑 › 将输入的呼号放入等候））。该呼号进入«In attesa»（等候）一行，呼号栏腾空，你先通联另一个。记录 QSO 后，等候中的第一个呼号会**自动进入呼号栏**：不发射任何内容，由你按 Enter 应答。适用于 CW、SSB 和 RTTY；在 CW 和 RTTY 中，也可以对接收文本中的呼号 **Ctrl + 单击**。

- **单击**等候中的呼号：立即进入呼号栏；**右键单击**：移除。颜色与频段图相同。
- 已通联的电台加入时会有提示；关闭 **Lavora i doppi in RUN**（在 RUN 中通联重复电台，第 15 章）时则不加入。
- 如果你已经填写了该电台的交换信息，呼号会留在呼号栏中。
- 改变模式、频率移动超过 1 kHz 或切换到 S&P 时，该行清空。

**只发一条消息。** 在 RTTY 中，有呼号等候时，结束 QSO 的 Enter 会用一条同时呼叫下一个电台的消息代替 F3：`DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`。在 CW 中，只有开启 **Nominativi in attesa in CW**（CW 中等候的呼号，第 15 章）时才这样：`DL1ABC TU NOW OK2XYZ 5NN 124`。话音中从不这样。

**VHF 未完成的 QSO。** 50 MHz 及以上，如果你已经回复某个电台或抄收了部分内容而信号消失，**Alt+A** 会把它放入各栏下方 **Da finire**（待完成）的 QSO 中。在 S&P 中总是放到那里。号码重新空出：如果该电台再次呼叫，会得到一个新号码。

- **单击**某个呼号：频率、模式以及你已抄收的内容恢复原位，包括程序未能识别的各项。
- **右键单击**：**Gira l'antenna a …°**（将天线转到 …°），转向当时的方向，或 **Togli dall'elenco**（从列表中移除）。天线只有从这里操作时才会转动。
- 显示六个；其余的在 **altri … ▾**（另外 … 个 ▾）中。
- 关闭程序后列表仍会保留。当你在该波段记录与该电台的 QSO 时，即使呼号经过更正，它也会从列表中移除；如果你撤销该次记录，只要日志仍打开着，它就会回到列表中。在 IAC 小组操作中，每人只看到自己的。

### 记录前的检查

记录之前，程序会检查各栏：

| 栏位 | 检查 |
|---|---|
| 网格坐标 | 6 个字符（或 8 个；规则允许时 4 个），且有效 |
| 4 字符网格 | 如果竞赛要求网格，则须有效（例如 JN61）；如果要求 6 个字符，QSO 只能用 Ctrl+Enter 记录，并在你补全之前计 0 分。在 50 MHz，对于第一区以外的电台，4 个字符即可 |
| 流水号 | 只能是数字，最多 5 位 |
| CQ 分区 | 1–40 |
| ITU 分区 | 1–90（在 IARU HF 中也可以是协会的缩写） |
| 带列表的栏位 | 值在允许的列表中（省、州、分部…） |

在 UBA 竞赛（UBA DX、PSK63、Spring、ON Contest）中，**不在列表中的 UBA 分区**不会阻止记录：QSO 按输入内容记录，输入栏下方显示 «⚠ sezione … non in elenco — accettata come scritta»（分区 … 不在列表中——按输入接受）；该 QSO 也会列入待复查的 QSO（File › Verifica del regolamento）。«XXX»（非会员）在列表中：没有警告，但在 UBA DX 中不算乘数。比利时特殊呼号（OR、OS、OQ、OP0…）按单独前缀计算，算法与 WPX 相同（OR50UBA → OR50，OS0S → OS0）。

ARRL 竞赛（10 m、160 m、DX、Field Day、RTTY Roundup、Rookie Roundup、Sweepstakes）、CQ 160、CQ WW RTTY、NAQP、North American Sprint、RAC、Russian DX、Winter Field Day 以及各 QSO Party 中的州、省和分部也是如此：列表外的代码按输入内容记录并给出警告，但在你更正之前**不给乘数**。表示同一地点的代码算作一个：PQ 和 QC、PEI 和 PE、NWT 和 NT，以及几乎所有竞赛中的 NL 和 NF。

如果某栏不合格，QSO 不会被记录：消息说明问题所在，焦点移到该栏。**Ctrl+Enter** 强制记录。

如果**交换信息不完整**，按 Ctrl+Enter 会打开«QSO incompleto»（不完整的 QSO）窗口：说明缺少什么，以及这样的 QSO 计 0 分。**Salvalo lo stesso (S)**（仍然保存 (S)）把它写入日志并标注«(da completare)»（待补全），**Non salvarlo (N)**（不保存 (N)）放弃它，Esc 返回各栏。在 **Impostazioni › Radio, keyer e audio… › QSO incompleto**（设置 › 电台、电键器和音频… › 不完整的 QSO）中可以选择 **Salva e consuma il numero**（保存并占用号码）：立即保存，不再询问。两种情况下都不发射。待补全的 QSO 不会使之后完成的有效 QSO 成为重复；补全后恢复得分。

**可疑的呼号。** 如果呼号不在数据库中，但有一个相似的呼号，在你停止输入（或离开该栏）后，各栏下方立即显示«… non è nel database; forse …»（… 不在数据库中；可能是 …）。这只是警告：不会阻止 Enter。

**未知国家和便携电台。** 各栏下方还可能显示«paese sconosciuto: controlla il nominativo»（未知国家：请检查呼号），即 cty.dat 无法识别该呼号时；以及«già collegato come IK1ABC alle 12:34»（已于 12:34 以 IK1ABC 通联），即该电台已经以带或不带 /P、/QRP、/M 或 /A 的形式在日志中时。可在 **Tasto Invio**（Enter 键）中关闭（第 15 章）。

另外还有**软警告**，需要再按一次 Enter：

- 网格坐标与该呼号已知的不同（VHF 竞赛除外；VHF 见下文）；
- 流水号远高于最近两小时内收到的流水号（至少需要 10 个 QSO）；
- 频率不在任何波段内（«… kHz è fuori da ogni banda: nel log andrebbe nei …»，即“… kHz 不在任何波段内：在日志中会归入 …”）。
- 不可能的信号报告（例如 95）；
- 呼号只输入了一半（例如 «IK8?»）；

- IOTA：编号不在列表中、与呼号属于不同的 DXCC 国家/地区，或与该呼号已知的编号不同（来自日志、call history、集群 spot 或国家/地区）。

第一次按 Enter 时出现警告（黄色，带 «Invio di nuovo per registrare»，即“再按 Enter 记录”）；第二次按 Enter 时记录 QSO。

**VHF 竞赛：确认网格坐标。** 在交换网格坐标的竞赛中（50 MHz 及以上），如果收到的网格坐标与本日志中同一电台上一个 QSO、call history 或数据库（MasterVHF.dta、CALL3、EME/GHz、vhf.csv）中的不一致，记录前会弹出一个小问题，例如 «JN61FW atteso (call history): registro JN61FX?»（预期为 JN61FW（call history）：记录 JN61FX 吗？）。**Enter** = 是，QSO 以输入的网格坐标记录；**Esc** = 否，返回网格坐标栏进行改正。如果该电台已知位于多个方格，而输入的网格坐标是其中之一，则不询问。异常距离在通联过程中不提示，只在规则检查中提示。

**网格坐标与国家。** 如果该网格中没有已知的该国电台，各栏下方会显示例如 «JN41: qui non si conoscono stazioni DL»（JN41：该网格中没有已知的 DL 电台）。不会阻止 Enter；在经月面反射的竞赛中没有此警告。

**从未听到的网格坐标。** 如果记录时网格坐标仍为灰色，即由程序建议，QSO 会带有标记«(loc. non confermato)»（网格坐标未确认）。要确认它，请在记录之前用 Space、Tab 或 Enter 经过该栏；之后可使用 **Locatore confermato**（网格坐标已确认；在该 QSO 上 Ctrl+右键单击），或在 **Modifica QSO**（修改 QSO）中去掉标记。该标记只保留在你的日志中：不会写入要提交的文件。

### IOTA：组名与另一模式下的乘数

在带 IOTA 栏的竞赛中（RSGB IOTA）：

- 当该栏有编号时，各栏下方第一行显示 **riferimento · nome del gruppo**（编号 · 组名）（例如 «EU-017 · Eolie (Aeolian) Islands»）；需要 `dati` 文件夹中有 IOTA 列表（第 2 章）；
- 输入呼号后，空的 IOTA 栏会自动填入预期编号：先取竞赛日志中的，然后是 call history，再是评论中带编号的最近一条集群 spot，最后是 DXCC 国家/地区（如果它只对应一个 IOTA 组，例如 G = EU-005）。如果你修改了它，则保留你的；
- 黄色为警告：编号不存在、属于其他 DXCC 国家/地区、与预期不同；
- 在同一乘数按波段**和按模式**计算的竞赛中（IOTA：CW 和 SSB），如果该编号已在一种模式下联络而另一种没有，会显示例如 «IOTA EU-005 lavorata in CW su 20 m, manca in SSB»（IOTA EU-005 已在 20 m CW 联络，SSB 尚缺）：这正是请求 QSY 到话音的时机，或在对方转到 SSB 时记得此事。

### 呼号栏中的命令

输入后按 Enter：

| 输入 | 结果 |
|---|---|
| 以 kHz 表示的频率（例如 `14025.3`） | QSY 到该频率 |
| 小于 1000 的频率（例如 `025.3`） | 在同一波段内 QSY：保留当前的 MHz 部分 |
| `CW`、`SSB`、`USB`、`LSB`、`RTTY`、`FT8`、`FT4`、`PSK` | 切换模式 |

### 重复、乘数和得分

每次 QSO、修改或删除后，得分都会自动重新计算。重复的 QSO 以 «(dupe)» 留在日志中，计 0 分。

**CQ WW 中的 /MM 电台（CW、SSB 和 RTTY）。** 海上移动电台没有国家：只算分区乘数，从不算国家，也没有警告。分区就是你收到的分区（不建议使用本地呼号的分区，也不与 cty.dat 比较）；分数按该分区所在的大洲计算（I2XYZ/MM 在第 15 区，对意大利人算 1 分，而不是像同一国家那样算 0 分）。跨两个大洲的分区（20、28、40）以及没有分区的 /MM 算作其他大洲。在 WPX 中 /MM 不改变前缀。发出的流水号是已发出的最大值 + 1，因此删除后也不会重复。流水号是全程连续还是每个波段从 001 开始，由竞赛规则决定（IARU R1 VHF/UHF/µW 以及几乎所有按公里计分的 VHF 竞赛：按波段；Field Day di Ferragosto：全程连续）。在某些竞赛中取决于**类别**：CQ WPX 的 multi-two 和 multi-multi、ARI DX 和 Russian DX 的 multi-multi、OK-OM DX 的 multi-two 以及 Trans-Tasman 的 multi-multi，每个波段都从 001 重新开始，其他类别则全程连续。可在 **Impostazioni › Dati e categoria di questo contest**（设置 › 本竞赛的数据和类别）的«Progressivo»（流水号）一行中查看。

### 修改日志

| 操作 | 方法 |
|---|---|
| 修改 QSO | 双击该行，或 **Modifica › Modifica QSO selezionato (o l'ultimo)**（编辑 › 修改所选 QSO（或最后一个）） |
| 删除 QSO | 在该行按 Del，或 **Modifica › Cancella QSO selezionato**（编辑 › 删除所选 QSO）；程序会要求确认 |
| 撤销最后一次修改 | **Ctrl+Shift+Z**，或 **Modifica › Annulla ultima modifica al log**（编辑 › 撤销对日志的最后修改） |
| 清空输入行 | **Alt+W** |
| 为呼号指定正确的国家 | 在日志中该 QSO 上 Ctrl+右键单击，选择 **… è di…**（… 属于…） |

**删除之前**，一个窗口会说明是哪个 QSO 以及你将失去什么（乘数和分数）：**Cancella (C)**（删除 (C)）、**Non contare, X-QSO (N)**（不计入，X-QSO (N)）、**Annulla (A)**（取消 (A)）。Enter 和 Esc 均为取消。可在 **Modifica › Chiedi prima di cancellare**（编辑 › 删除前询问）中关闭此询问。

**Modifica QSO**（修改 QSO）窗口：

| 选项 | 作用 |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss)（UTC 时间） | QSO 时间 |
| Frequenza（频率） | 以 kHz（14025.0）或 MHz（14.025）为单位；波段根据频率重新计算 |
| Modo（模式） | QSO 的模式；从 CW 改为 SSB 时，默认的信号报告 599 变为 59，反之亦然，发出的交换信息中也是如此 |
| Nominativo（呼号） | |
| Ricevuto: RST, Ricevuto: Locatore, …（收到：RST、收到：网格坐标、…） | 竞赛交换信息的每一项各一个框（如同 ADIF 的独立字段：RST_RCVD、SRX、GRIDSQUARE…）；如果 QSO 有多余的值，会出现 **Ricevuto: altro**（收到：其他） |
| RST inviato（发送的 RST） | 如果修改它而不改动发送的交换信息，交换信息也会随之更新（ADIF 中的 RST_SENT） |
| Progressivo inviato（发出的流水号） | 如果修改了号码而未改动发出的交换信息，交换信息也会随之更新 |
| Scambio inviato（发出的交换信息） | 与 Cabrillo 中的格式相同（例如 599 015） |
| Trasmettitore（发射机） | 仅在有两个信号的类别中：由谁完成该 QSO，TX1 或 TX2（run 或 mult）；在 Cabrillo 中为最后一列 |
| Registrato col CAT perso（CAT 断开时记录） | 仅出现在此类 QSO 中：核对波段和频率后去掉标记 |
| Locatore non confermato（未确认的网格坐标） | 仅出现在此类 QSO 中：如果你确实听到了，请去掉标记；更改网格坐标时标记自动去掉 |

修改在副本上进行：只有按 OK 后日志中的 QSO 才会改变。如果时间、频率或流水号无效，窗口保持打开并说明问题所在；不可能的数据（分区 82、不存在的省份）可以用 **Salva lo stesso**（仍然保存）保留。撤销对日志打开以来的输入、修改和删除有效；一起保存的一组 QTC 一次即可全部撤销，导入也是如此。在多人操作中，只撤销你在本机上所做的内容，并会传送到其他工位。**Non contare (X-QSO)**（不计入）：编辑窗口中的复选框（在该行点右键）或 Modifica 菜单中的项目，会把 QSO 保留在日志中，计 0 分且不计乘数；该行显示 «(non conta)»，在 Cabrillo 中输出为 `X-QSO:`，这样对方电台就不会变成“不在日志中”。该电台可以再次通联。导入的 Cabrillo 中的 `X-QSO:` 行也不计入。在 EDI 文件中输出为 `ERROR` 行：0 分，保留时间和你发出的号码。

**此呼号属于…** 如果 cty.dat 给某个电台指定了错误的国家（远征、特殊呼号），请右键单击该 spot 并选择 **… è di…**（… 属于…），或在日志中该 QSO 上 Ctrl+右键单击：查找国家，必要时填写 CQ 和 ITU 分区。带 /P、/M 和 /QRP 时也有效，并适用于所有竞赛；分数和乘数立即重新计算。用 **Togli l'eccezione**（移除例外）恢复为 cty.dat 的结果。

### 活动时间和休息（Ctrl+O）

许多规则限制单人操作员的活动时间：CQ WPX 48 小时中 36 小时，WAE 48 中 36，ARRL 10 m 48 中 36，Sweepstakes 30 中 24（所有电台），ARRL RTTY Roundup 30 中 24 且最多两次休息，NAQP 12 中 10，IOTA 12 小时类别 24 中 12，CQ WW 和 WPX «Classic» 48 中 24，VHF «6 小时» 最多分两个时段。CQ WW、ARRL DX 和 IARU HF 没有限制。**Visualizza › Ore di attività e pause**（视图 › 活动时间和休息）（Ctrl+O）针对在 *Dati e categoria di questo contest*（本竞赛的数据和类别）中选择的类别显示：

- 规则：最长时间、最短休息、最多休息次数或时段数、10 分钟规则以及多人类别每小时的换波段次数，并附规则出处（尚未确认的限制标为暂定）；
- 以大字显示已用时间、剩余时间（绿色，不足 30 分钟时橙色，用完时红色）、正在进行的休息，以及到结束前你还需要休息多久；
- 竞赛时间线：活动为蓝色，有效休息为绿色，过短的间隔（计为活动）为橙色，声明的休息在条形上方，«现在»为红色；
- 无 QSO 时段列表，标明哪些算作休息、哪些不算；
- 建议：如果不停地操作，时间会在何时用完，还剩几次休息，到目前为止 QSO 最少的时段（最适合停下来）。

**如何计算。** 与日志检查程序的做法相同，每个至少有一个 QSO（或 WAE 中的一个 QTC）的分钟都算活动；连续无 QSO 的分钟只有达到最短时长才是有效休息，否则算作活动。因此两个 QSO 之间要比最短时长多留一分钟：要休息 60 分钟，12:00 的 QSO 之后，下一个应在 13:01 或更晚（12:00 → 13:00 只留出 59 分钟空闲）。第一个 QSO 之前和最后一个之后的时间算休息；在 Stew Perry 中，如果间隔短于 30 分钟，这些分钟也算活动。ARRL RTTY Roundup 中只计最长的两次休息。如果超过限制，程序会告诉你从几点开始、有多少 QSO 可能不被计入（许多规则只计算最初的若干小时）。除 VHF 6 小时类别（见下文）外，这只是警告：你可以继续记录，多出的 QSO 仍保留在日志和得分中（Sweepstakes 也一样，30 小时中的 24 小时）：由 log checker 决定。

**VHF 6 小时类别**（Trofeo ARI 59 和 60、Marconi 59、IARU 6H 等）。计时从第一个 QSO 开始，不能选择：以第一次足够长的休息为准，从一个 QSO 量到下一个 QSO。在这些类别中，6 小时之后进行的 QSO 保留在日志中，但计 0 分。在 Marconi 中，6 小时是连续的，包括休息。在按波段分别计时的竞赛中（Trofeo ARI、Marconi、IARU 6H），窗口和警告也对每个波段单独计算：窗口显示当前波段，或最后一个 QSO 的波段，并注明是哪一个。在规则检查中，波段写在行首，例如«2 m: …»。

**Classic 得分。** 如果类别中有 CLASSIC 附加类别（CQ WW、CQ WPX），得分下方会显示 «Classic (prime 24 h di attività)»（Classic，前 24 小时活动），给出仅前 24 小时活动的得分，按上文方法计算，休息至少 60 分钟：规则规定，如果日志超过 24 小时，只计前 24 小时。如果你已超过，这一行会说明从几点起的 QSO 不计入 Classic；正常得分仍为整个日志的得分。同一行也出现在汇总和规则检查中。

**FT4 Field Day 12 小时组别。** 在“时间”中选择 12-HOURS：程序会自动计入得分最多的 12 个 UTC 整点小时，即使不连续；分数旁会显示例如“(12/20 h)”。

**声明的休息。** «Inizio pausa»（开始休息）和 «Fine pausa»（结束休息）标记你正在进行的休息；«Aggiungi pausa…»（添加休息…）手动写入一次休息（`gg/mm hh:mm - gg/mm hh:mm`，也可以只写 `hh:mm - hh:mm`，分号后可加备注）。程序会告诉你它是否有效、是否过短或其中是否有 QSO。始终以日志中无 QSO 的分钟为准：声明休息是为了跟踪它。竞赛的开始时间由规则和第一个 QSO 得出；用 «Cambia inizio…»（更改开始…）可以自行选择。在分场次或分晚进行的竞赛中，手动填写的开始时间只对它所属的场次有效，即当天时间最接近的那一场：其他波段和其他晚上保持各自的时间。**测试 QSO。** 到了开始时间，如果日志中有少量 QSO（最多 30 个）是在之前三小时内完成的，程序会询问是否将其归档并从 001 重新开始；日志的完整副本保留在日志文件夹的 `.prova-….yalog` 文件中。该窗口不会抢走焦点，因此你可以继续输入。如果规则没有注明时间，只有在用 «Cambia inizio…» 选择时间后才会出现这个问题。

**正在休息。** 在有活动时间限制的竞赛中，10 分钟没有 QSO 后，时钟旁会显示例如«Pausa 0:42, valida alle 04:01»（休息 0:42，04:01 起有效）；达到有效时长后变为«già valida»（已有效）。如果你在生效前的最后 20 分钟内恢复操作，而你又需要这次休息，程序会发出警告，命令不执行：重复该命令即恢复操作，按 Esc 则继续休息。如果你已经在呼叫，则不询问。

**波段计时。** 如果你的类别有 10 分钟规则或每小时最多更换次数，时钟旁会显示«20 m: libero alle 14:13»（20 m：14:13 起可用）和«cambi 9/10»（更换 9/10）：单人操作员也适用（例如在 EUHFC 中，更换模式也计入）。橙色表示已到上限，红色表示现在做 QSO 就违反规则；如果你换得太早，会有警告说明原因。只有一台电脑时不会阻止发射；网络上有多个工位时会阻止，话筒除外（第 12 章，**TX VIETATO**（禁止发射））。

这两种计时及其警告可在活动时间窗口（Ctrl+O）中关闭。

**CQ Bande Basse Italia, 160 m.** 规则允许在 160 上自第一个 QSO 起最多 10 分钟，然后暂停 10 分钟；在其他波段的 QSO 会结束本时段。时钟旁有倒计时（“160 m：到 18:42 为止”或“160 m：暂停到 18:53”），结束前 2 分钟发出提醒。暂停期间的 QSO 可以记录，但程序会发出警告；如果你在暂停结束之前切换到 160 m，程序也会提示。收到的 MDXC 号码填在第三个字段：计 10 分（IQ 和 IY 计 20 分）。

当活动时间剩下 30 分钟和 10 分钟时，以及用完时，底部栏会出现警告（在同一窗口中关闭）。

**保持电脑唤醒。** 比赛期间，在日志打开时，电脑不进入睡眠，屏幕保持点亮；比赛结束或关闭程序后，一切恢复原样。默认开启，可在此窗口中关闭。在 Linux 上需要 `systemd-inhibit`，在 Mac 上需要 `caffeinate`，通常系统已自带；在 Linux 和 Mac 上尚未测试过。

**时钟。** 启动时以及之后每小时，程序向 NTP 服务器（pool.ntp.org，然后 time.google.com）请求时间，如果电脑时钟误差超过 2 秒就发出警告并说明相差多少：请在操作系统中同步时间，最好在竞赛之前，因为 QSO 的时间来自电脑。程序不会更改电脑的时间。该检查可在活动时间窗口中关闭或立即重做；如果没有网络或 UDP 端口 123 被关闭，程序会提示一次：请手动核对时间。

### 规则检查和待复查的 QSO

**File › Verifica del regolamento**（文件 › 规则检查）在提交前检查日志：类别、交换信息中发送的功率超过类别上限（W/VE 以外的 ARRL DX：«Potenza inviata 1000 W, categoria LOW (max 100 W)»）、不允许或在频段外的 QSO、活动时间和休息、已声明的 Classic 得分、10 分钟规则和波段切换（按发射机计数，规则有规定时也按模式计数）、不递增的流水号、日志的提交地址和时间。下方是 **QSO da rivedere**（待复查的 QSO）列表，每行一个并附原因：

- 不在 MASTER.SCP 中的呼号（对于 /P、/MM 等也查本地呼号）：如果只联络过一次，显示 «unico, non in MASTER.SCP»（唯一，不在 MASTER.SCP 中），否则显示次数；
- 未载入 MASTER.SCP 时，所有只出现一次的呼号；
- 与预期不同的 CQ 或 ITU 分区：来自 call history，或在只有一个分区的国家来自 cty.dat（美国、加拿大、亚洲俄罗斯、澳大利亚、巴西以及其他多分区国家只来自 call history）。CQ WW 的 /MM 不作比较。
- VHF 竞赛（经月面反射的除外）：距离超过该波段和模式的合理上限，«spesso un locatore copiato male»（往往是网格坐标抄错）。话音和 CW 的上限：4 m 6000 km、2 m 2000、70 cm 1500、23 cm 1200、13 和 9 cm 1000、6 和 3 cm 900、24 GHz 600、毫米波 400–200；FT8/FT4 和流星散射（MSK144、JT6M、FSK441）略高（2 m：2500 和 2400 km）。6 m（Es、F2）不检查。
- ARRL 160 m：ARRL/RAC 分区与呼号所在区域不符（例如 W1ABC 发送 STX；KH6 = PAC，KL7 = AK，KP4 = PR 或 VI，VE3 = ONE/ONN/ONS/GH）。QSO 过程中同样的警告显示在输入栏下方（«— accettata come scritta»，按输入接受），QSO 照原样记录：在美国可以在自己区域之外操作，便携的 «W1ABC/5» 算第 5 区。
- 列表外被接受的值（例如 «sezione QQQ non in elenco»，或不在官方列表中的 SP DX RTTY powiat）；
- CAT 断开时记录的 QSO：«controlla banda e frequenza»（请检查波段和频率）；
- 多人操作中在规则禁止发射时进行的 QSO：«controlla i cambi di banda»（请检查换波段情况）（第 12 章）；
- 竞赛不允许的模式：0 分；
- 规则不允许的波段，或该波段上不允许的模式；
- 待补全的 QSO，并注明缺少什么，以及比赛结束后进行的 QSO；
- 未确认的网格坐标，以及与国家不符的网格坐标；
- 不可能的信号报告和不完整的呼号；
- 未知国家，以及带和不带 /P、/QRP、/M 或 /A 都通联过的同一电台；
- 分区、省、俱乐部分部、岛屿或网格坐标与同一电台在其他 QSO 中发送的不同：«Zona 04，其他 QSO 中为 05»；
- 只通联过一次、且与另一个多次通联的呼号几乎相同的呼号：«与 K5ZD 相似，已通联 3 次»。

**ARRL 10 m，混合交换信息。** W/VE 和 XE（以及 KH6 和 KL7）发送州或省，DX 电台发送流水号。如果 DX 发送了代码，或 W/VE/XE 发送了数字，QSO 按输入记录，并在输入栏下方显示不阻止记录的警告（«… — accettato come scritto»，按输入接受）；规则检查会给出这类 QSO 的数量。QSO 照常得分；用数字代替州不给乘数，而 DX 的乘数无论如何都来自呼号。

**WAE 的 QTC。** 规则检查和 Cabrillo 检查还会指出：你发出的某条 QTC 是否与日志中该 QSO 现在的内容不同（«mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»»，即“已发出 «0648 DL1ABC 12»，日志中现在为 «0648 DL1ABD 12»”），或该 QSO 是否已不存在。文件中保留的是实际发出的 QTC。

**双击**一行打开 **Modifica QSO**（修改 QSO）；确定后列表更新。正确的呼号保持不变：列表用于重新核对，不会删除任何内容。

在 WAE 中，接下来是 **QTC da rivedere**（待复查的 QTC）列表，每组一行：时间在竞赛期间之外；收到的某行中的呼号不在 MASTER.SCP 中（如已载入）；组不完整（行数少于 «n/m» 中声明的）或某行缺少时间、呼号或编号；自己发出的组编号跳号、重复或倒退，以及同一电台的组被接收两次；与同一电台的 QTC 超过 10 个；QSO 被报告给该电台自己；QTC 方向不被允许（EU-EU，或 CW/SSB 中的 DX-DX）。

## 6. F1–F12 宏

F1–F12 键（或输入行右侧的按钮）发送当前模式的宏：CW、RTTY（也包括 PSK 和其他数字模式），或在 SSB、FM 和 AM 中发送语音消息。按钮上显示宏的标签。

**右键单击按钮**：打开一个小窗口，显示该键在当前模式和当前消息组中的消息；**Tutte le macro…**（所有宏…）打开完整窗口。

**S&P 中使用不同的消息。** 每个键都可以有一条 S&P 专用的消息，适用于 CW、RTTY 和话音。这是可选的：如果为空，S&P 中使用 RUN 的消息；默认全部为空。要编写它，请切换到 S&P 并右键单击按钮：**Messaggio di RUN…**（RUN 消息…）打开 RUN 的消息，**Togli la versione S&P**（移除 S&P 版本）恢复为共用消息。有 S&P 消息的按钮显示为*斜体*。如果 S&P 中 F1 的消息不含«CQ»（例如 `QRL?`），则不会进入 RUN。QTC 的消息只有一组。

### 默认宏

| 键 | CW | RTTY | SSB（标签） |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio（交换信息） |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call（我的呼号） |
| F5 | `!` | `!` | Suo call（对方呼号） |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** 是一条没有对应按键的消息：只缺网格坐标时由 ESM 发送。在 CW 和 RTTY 中，可在 **Controlla i messaggi**（检查消息，见下文）或消息窗口的 **ESM: manca il locatore**（ESM：缺少网格坐标）一行中编写；在话音中它是一个 WAV 文件，也在那里选择。

### 检查消息

每次开始一个新竞赛时，在填写基本数据之后，会打开 **Controlla i messaggi**（检查消息）。竞赛的每种模式有一个选项卡：左侧是每条消息的写法，右侧是它以一个示例呼号实际发射的内容。这里不发射任何内容。

- 问题以 ⚠ 标出：CQ 为空或不含你的呼号、交换信息为空或缺失、花括号中的命令无法识别、WAV 文件已不存在。
- 在 CW 和 RTTY 中可直接在那里修改文本；在话音中，**▶** 播放该文件，不按下 PTT。
- 在使用网格坐标的竞赛中，最后一行 **ESM** 是«LOC?»消息。
- **Vanno bene, comincia**（没问题，开始；也可按 Enter）保存；**Tutte le macro…**（所有宏…）打开完整窗口；**Chiudi senza cambiare**（关闭而不更改）保持一切原样。

### 变量

| 变量 | 替换为 |
|---|---|
| `*` 或 `{MYCALL}` | 你的呼号 |
| `!` 或 `{CALL}` | 呼号栏中的呼号 |
| `#` 或 `{NR}` | 要发出的流水号（3 位） |
| `{EXCH}` | 按竞赛规则要发出的交换信息；信号报告取自 **RST tx** 栏 |
| `{LOC}` | 你的网格坐标 |
| `{WIPE}` | 不发射：清空输入行 |
| `{SPOT}` | 不发射：将呼号栏中的呼号以当前频率报告到集群 |
| `{LOG}` | 在消息之后记录 QSO，适用于 CW、RTTY 和话音。交换信息不完整时不发射并给出提示；呼号栏为空时只发送消息 |
| `<` 和 `>`（仅 CW） | 从该处起速度 +2 或 −2 WPM；消息结束时恢复为用 PgUp / PgDn 选择的速度，即使你在此期间改变过它 |
| `{CR}`（仅 RTTY） | 在该处换行 |

在 CW 中 599 总是变为 5NN；流水号中的 0 和 9 按 **Numeri tagliati in CW**（CW 缩写数字）的设置缩写（第 15 章）。分区和其他字段始终用数字发送：CQ WW 中发送 «5NN 15»，即使该 QSO 的流水号与分区号相同也是如此。在 W/VE 以外参加 ARRL DX 时，功率完全按你在电台数据的 *Potenza (W)*（功率（W））中填写的内容发送（«5NN 100»、«5NN 1000»）：不会自动变成 1K 或 KW，也不缩写数字；如果你更喜欢 «KW» 或 «1TT»，请写在宏里。

出厂宏不含 `{LOG}`：要使用它，请写在结束语消息的末尾，例如 F3 = `TU * {LOG}`。即使 ESM 开启，QSO 也只记录一次。

### RTTY 自动换行

宏窗口的 RTTY 部分有 **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**（自动换行 — 每个 RTTY 宏前后换行（推荐）），默认开启。每个宏从新行开始并以换行结束，与 MMTTY 和竞赛软件相同：对方会看到每次发送单独占一行。关闭后，只发送文本并在后面加一个空格。

### 导入 N1MM 宏

**File › Importa › Macro N1MM (.mc)…**（文件 › 导入 › N1MM 宏 (.mc)…）读取一个或多个 `.mc` 文件。使用 RUN 和 S&P 两个部分的 F1–F12 键；与 RUN 相同的 S&P 键不复制。分组规则如下：含 WAV 或文件名中含 «SSB» 的 → 语音消息；文件名中含 «Digi» 或 «RTTY»，或文本中含 `{TX}` 的 → RTTY；其他 → CW。N1MM 的变量会被转换（`{SENTRST}` → 599，`#` → `{NR}`）；YA-CONTEST 不认识的变量会被删除。

## 7. CW

### 发射

电键器在 **Impostazioni › Radio, keyer e audio › Manipolazione CW**（设置 › 电台、电键器和音频 › CW 键控）中选择：

| 选项 | 发射方式 |
|---|---|
| none | 无电键器 |
| winkeyer | 所选端口上的 WinKeyer；速度、权重和 PTT 时间（当前波段的）由 YA-CONTEST 设置 |
| dtr / rts | 串口的 DTR 或 RTS 线（借助内部桥接，也可与 CAT 使用同一端口） |
| audio | 向电台音频输入发送 CW 音调，电台保持 USB/AM/FM；连续按下的消息会依次排队 |
| cat | 如果 Hamlib 支持，由电台通过 CAT 产生 CW |

使用 DTR/RTS 时，如果 PTT 与电键器使用同一条线，则不使用单独的 PTT。

**速度。** PgUp / PgDn：±2 WPM，立即同步到电键器（10 至 60 WPM）。速度会被保存。宏中的 `<` 和 `>` 可临时改变速度；如果在这段期间按 PgUp 或 PgDn，所改变的差值会保留。

**经 CAT 的 CW。** 如果电台接受该命令，YA-CONTEST 的速度也会用于电台的电键器；否则保持电台上设置的速度。**Yaesu**（例如 FTDX10、FT-891）只能发送整个单词：在 CW 键盘上输入的内容在按空格或短暂停顿后发出，每个单词都要等前一个单词发完。Icom、Kenwood 和 Elecraft 也可以逐个字母接收。**经 CAT 的 CW 键盘**（设置 › 电台、电键器和音频）可选择：自动、逐个字母、整个单词。如果有问题，请开启**详细记录**：diagnosi 文件夹中的 `dettaglio.log` 文件会记录发出了什么、何时发出以及出现了什么错误。

**权重。** **Peso del CW**（CW 权重）：50 = 正常（划 = 3 点），越高符号越重，范围 25 至 75。对 DTR/RTS、WinKeyer 和 audio 有效。

**Esc** 立即停止发射，无论焦点在何处。

发射的文本以红色显示在 **Testo ricevuto**（接收文本）面板中，另起一行，**随发送逐字显示**（使用 WinKeyer 和 DTR/RTS 电键器时；经 CAT 的 CW 在开始时一次显示全部），前提是该面板可见（CW 且解码器开启）。如果用 **Esc** 中断，可以看到发到了哪里。

### CW 键盘（Ctrl+K 或 Alt+K）

仅限 CW。**Ctrl+K** 或 **Alt+K** 打开小窗口 **Tastiera CW**（CW 键盘）：

- 打开时按下 PTT（在多人操作和功放检查之后）；
- 输入的每个字符立即发出（Yaesu 经 CAT 的 CW 则为每个单词）；删除无法撤回已发出的字符；
- **Enter**，或再次按 **Ctrl+K** / **Alt+K**，在队列中最后一个字符发出后关闭小窗口并释放 PTT；
- **Esc** 立即停止发射并关闭，在等待最后一个单词时也一样；
- 发出的文本随发送以红色显示在接收文本中。

在 RTTY 中，**Ctrl+K** / **Alt+K** 则把光标移到自由文本框（见 RTTY 一章）。

需要已配置的 CW 电键器；在其他模式下程序会提示 «Tastiera CW: passa prima in CW»（CW 键盘：请先切换到 CW）。

### 接收：解码器和瀑布图

**Decodificatore CW**（CW 解码器）开启时（默认），在 CW 模式下 **Testo ricevuto** 面板显示从电台音频输入解码的文本，上方是**水平瀑布图**。解码器来自 IZ0JNY 的 CWKey。

- 解码器在从电台读取的 CW 滤波器（如果电台不提供，则用 **Filtro CW della radio**（电台 CW 滤波器，默认 500 Hz）中填写的值）范围内、围绕 **Pitch CW**（CW 音调，默认 600 Hz）锁定信号并跟踪。
- **DeepCW**（e04 的神经网络，IZ0JNY 移植）对弱信号和有 QSB 的信号抄收效果好得多，文本约延迟 2 秒；速度和锁定仍使用传统解码器。Windows 7 安装包中没有。
- 面板的状态行显示速度（未锁定时带 «~»）、解码频率、音调、SNR 以及 DeepCW 是否启用。

**CW 瀑布图。** 时间从左向右流动（当前时刻在右侧），频率为纵向。正在解码的信号带被高亮，下方显示解码出的字母，与符号对齐。

| 鼠标 | 效果 |
|---|---|
| 单击某条信号轨迹 | 连接电台时，电台会移到该信号，使信号落在 pitch 上（零拍）；没有电台时，解码器移到该频率 |
| 在信号轨迹上右键单击 | split：发射频率移到所点的信号，接收保持不动；在 pitch 线上右键单击 = 关闭 split |
| 滚轮 | 可见秒数（3 至 20）：秒数越少滚动越快，符号越宽 |
| Ctrl + 滚轮 | 强度 |
| Shift + 滚轮 | 强信号的白色：为 0 时色阶止于绿色 |

面板标题中的下拉菜单选择可见秒数：3、5、8、10、15、20 s（默认 10）；选择会被保存。

解码文本不显示时间；带 UTC 时间的文本保存在 `log/decodifica_AAAAMMGG.txt` 文件中。

**来自解码器的呼号。** 程序读取解码文本并提取呼号，即使呼号像实际信号中那样“粘连”在一起：在 «CQCQW3RJ W3R J W3RJ» 中，它会分开粘在前面的 CQ，把断开的片段重新连接（«W3R J» → W3RJ），并采用重复次数最多的形式。呼号收到两次，或出现在 CQ、TEST、DE 或 QRZ 之后才有效；MASTER.SCP、call history 和日志用于确认（数据库不认识的呼号必须既重复又出现在 CQ 之后）。识别后，该呼号在接收文本中变为**绿色**（点击 «CQCQW3RJ» 会把 W3RJ 放入呼号栏），呼号栏下方和 check partial 顶部显示 **«Dal decodificatore: W3RJ (CQ)»**（来自解码器；点击 = 放入呼号栏），band map 中在其频率上生成一个 **SKM** spot。在 **S&P** 中，如果呼号栏为空，呼号会自动填入（复选框 **Nominativo dal decodificatore**（来自解码器的呼号），默认开启；重复的永不填入）；在 **RUN** 中不改动呼号栏：点击一下即可。QSY 超过 150 Hz 后从头开始。

**音频解码器（接收机通带）。** 复选框开启时（默认），电台的同一路音频也送到一个解码器，它**同时解码滤波器内的所有 CW**（音调 200 到 3200 Hz，最多 8 个信号，最强的优先，间隔仅 70 Hz 也可），而不只是 pitch 上的那个。呼叫 **CQ 或 TEST** 的呼号（例如 «CQ IZ0JNY»、«TEST IZ0JNY»）或重复出现的呼号，会作为 **SKM** spot（浅蓝色菱形，«SKM nn wpm»）以真实频率进入 band map：dial +（音调 − pitch），CW-R 时反向。在 HF 上，正在应答另一电台的呼号不会进入；可在 **Filtri › Skimmer: anche chi è in QSO**（筛选 › Skimmer：也包括正在通联的电台）中更改（第 11 章）。想看到更多，宜用宽滤波器（2,4–3 kHz）：CW 专用滤波器默认为 600 Hz，可用 Ctrl+Shift+F 或在设置中加宽（第 10 章）；发射时解码器不监听，每次 QSY 后重新开始。面板的状态行显示打开了多少通道、给出了多少 spot。对于 500 Hz 带宽内高出噪声约 5 dB 的干净信号（在其 31 Hz 通道内约 10 dB）可以很好地解码，即使是 38 WPM；在有 QRM、强 QSB 或不规则手键时可能丢失或弄错字符，因此只采用重复出现或跟在 CQ/TEST 之后的内容。

**由 MASTER.SCP 和 call history 引导的解码。** 该复选框默认开启（Impostazioni › Radio, keyer e audio，适用于 CW 和 RTTY），解码器和 skimmer 得到的呼号会与预期会听到的呼号比较：MASTER.SCP/Master.dta、call history、日志中已有的呼号以及 band map 中的呼号（后两者权重更高）。比较考虑了各模式的典型错误：CW 中点划互换、丢失或多出（E↔T、S↔H、H↔5），前后多出一个 E 或 T，一个字符被拆开或两个字符粘连（W → AT），无法识别的字符 «*»；RTTY 中丢失字母/数字切换（DLQABC → DL1ABC）以及代码的错误位；两种模式中都有因丢失空格而粘在一起的词（«DL1ABCTEST»）。同一呼号带不同错误的多个副本会累加。规则：读到的呼号如果已在某个列表中，**不会被改动**，除非有强得多的证据；形式正确但不在任何列表中的呼号（**新电台**）保持原样，带 **«?»**，只有当候选已在日志或 band map 中时才会改正；不是呼号的文本（«TDL1ABC»、«W*WP»）只有在候选明显最可能时才会改正。**收到的文本永不改写**：面板中保留解码出的文本；提示 «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» 在旁边显示读到的文本；**不确定**的呼号带 **«?»** 并以较淡的颜色显示，在 S&P 中只有在多次收到相同内容且未经改正时（新电台）才会自动填入栏中，若是不确定的改正则绝不自动填入；在 band map 中，不确定的 SKM spot 以斜体显示，带 «?» 和 «forse …»（也许是 …，最可能的替代），改正过的在注释中带 «letto …»（读到 …）。在 RTTY 中，在 CQ/TEST/DE/QRZ 之后被呼叫或重复出现的呼号（包括 Repeat Match 的 { } 词中）会高亮并像 CW 一样提示，但不会自动填入栏中。在禁止使用数据库的竞赛中（例如 WRTC）只使用日志中的呼号。测试台上的测量（`YaBench calls`，使用 MASTER.SCP 中真实呼号的合成音频，每五个中有一个作为新电台从列表中删除）：CW 中正确呼号从 52 % 提高到 55 %（使用 band map 时 58 %），RTTY 使用 DeepRTTY 从 66 % 提高到 68 %（使用 band map 时 73 %；−12 dB 时从 24 % 到 34 %，使用 band map 时 48 %），没有正确的呼号被改成错误的，也没有新电台被改坏；详情见 tools/bench/README.md。

## 8. RTTY

### 发射

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**（设置 › 电台、电键器和音频 › RTTY 发射）：

| 选项 | 发射方式 |
|---|---|
| afsk | 从声卡、LAN 音频或 TCI 向电台发送音频音调（mark 和 space） |
| fsk-dtr | 在串口的 DTR 线上进行 FSK |
| fsk-rts | 在 RTS 线上进行 FSK |
| fsk-uart | 从串口以 45.45 波特进行 FSK |

**Tono mark**（mark 音调，默认 2125 Hz；老式电台可用 1275）和 **Shift**（频移，默认 170 Hz）同时用于 AFSK 发射和接收。也可以在 RTTY 栏中更改（见下文“接收”）。Hamlib 不提供电台的 mark 音调：使用 FSK 时，请在这里填写与电台菜单相同的值。

**DTR/RTS 上的 FSK 和共用端口。** FSK 端口是在 **Porta FSK**（FSK 端口）中选择的端口；如果为空，则使用线控 PTT 的端口，否则使用 DTR/RTS CW 的端口（例如 COM2 上的接口），再否则使用 CAT 端口。这样 FSK、CW 和 PTT 可以使用同一端口。如果选择了 FSK 但线或端口不可用，程序**不会发射**并给出提示：电台处于 RTTY 模式时，AFSK 音频只会发出 mark。

**Ritardo PTT → RTTY**（PTT → RTTY 延迟，默认 150 ms）：第一个字符之前的等待。AFSK 时发送 mark 音调，FSK 时 PTT 保持按下并处于 mark；接收方得以同步，不会丢失开头的字母。在使用桅顶前置放大器的波段，延迟不会低于所选的最小值（第 10 章）。FSK 时，PTT 一按下电台就发出信号：此时需要时序控制器（sequencer）。

发射的文本以红色显示在 **Testo ricevuto**（接收文本）面板中，另起一行，**随发送显示**：FSK 时按电键器发送的节奏逐字显示，AFSK 时跟随发射的时间（PTT 延迟、mark 音调、45.45 波特下每字符约 165 ms）。在另一条消息正在发射时触发的 AFSK 消息会排队等候。按 **Esc** 后一切停止，包括等候中的消息，回显停在发射停止的位置。在 `decodifica_AAAAMMGG.txt` 文件中标记为 `[TX]`。

### RTTY 自由文本

在接收文本下方，仅在 RTTY 时，有一个 2–3 行的输入框用于输入自由文本，类似 MMTTY 的发射窗口（小屏幕上只有一行）：

| 键 | 作用 |
|---|---|
| Enter，或面板中的红色 **TX** 按钮 | 发送所输入的文本（若 RTTY 宏的自动换行开启，则前后加换行）并清空输入框 |
| Shift+Enter | 在输入框内换行，不发射 |
| Esc | 清空输入框 |
| Ctrl+K、Alt+K | 在 RTTY 中把光标移到输入框 |

**边输入边发射**（可选，宏窗口的 RTTY 部分）：输入第一个字符时 PTT 按下，字母立即发出，无需等待 Enter。**Enter**（或 **TX**）在最后一个字母后结束，**Esc** 停止一切；20 秒没有输入时发射自动结束。删除无法撤回已发出的字符。在 FSK 中，不输入时会发送空闲字符，使接收方保持同步；在 AFSK 中，文本成组发出，停顿时没有音调。

### 接收

在 RTTY 中，**Testo ricevuto**（接收文本）面板左侧显示 OK2ZAW 的 IonoTTY 引擎的文本，右侧是**一栏**，包含频谱和**垂直瀑布图**、**调谐十字图**、RTTY 设置以及**电台调谐**控件（位于十字图下方，面板较矮时位于旁边）。状态行在面板标题中。

| 控件 | 作用 |
|---|---|
| 状态行 | 频移、音调对中心（含 AFC 偏移）、SNR、已锁定 / 搜索中、反相、被排除的音调 |
| decoder: C (DeepRTTY) / A / B | 显示哪个解码器；选择在下次启动时保留（默认 C） |
| AFC | 解码器在 ±60 Hz 内跟踪音调对中心（关闭时 ±20 Hz）。默认开启 |
| ATC | 平衡两个音调的电平：选择性衰落（一个音调消失）时不丢字符。默认开启 |
| { } | 开关 Repeat Match。默认开启 |
| mark / shift | 音调（Hz）：输入数值后按 Enter 确认，或用上/下方向键和鼠标滚轮调整（±5 Hz）。解码器、瀑布图、十字图和电台滤波器都会随之改变 |
| 滤波器（例如 250 Hz） | 从电台读取的宽度；单击 = 窄 / 宽 |
| Altre…（其他…） | 打开 Impostazioni › Radio, keyer e audio（设置 › 电台、电键器和音频） |

AFC、ATC、{ }、mark 和 shift 立即生效并被保存。

**调谐十字图。** 与 MMTTY 的 XY scope 相同：mark 画出水平椭圆（M），space 画出垂直椭圆（S）。调谐正确时，两个椭圆端正并交叉成十字；如果椭圆倾斜并变短，说明信号没有调准；如果其中一个消失，说明频移不同或缺少该音调。十字图使用设定的音调，而不是 AFC 跟踪到的音调，因此可以看出还差多少。

**电台调谐。** 供远程使用电台、手边没有调谐旋钮的人使用：**−** 和 **+** 使电台频率移动 1 kHz、100 Hz 或 10 Hz（按住则连续移动），在面板上滚动鼠标滚轮每次移动 10 Hz（按住 Shift 为 100 Hz）；RIT 一行只移动接收频率，每次 10 Hz，点击 «RIT» 可将其归零。**Centra**（居中）会移动电台频率，直到已锁定的 RTTY 信号落在设定的音调上。在所有模式下，滚轮在上方的频率显示上也有效：改变的是鼠标所指的那一位数字。发射期间电台频率不会移动。如果面板太小，按钮不会显示，只能在频率显示上使用滚轮。

### 三个解码器

| 解码器 | 说明 |
|---|---|
| A | IonoTTY 解码器，使用 **raised cosine**（升余弦）音调滤波器（−6 dB = 波特率），与 2Tone 相同 |
| B | IonoTTY 解码器，使用滑动求和、ATC 和贝叶斯定时；更能承受颤动和衰落 |
| C | **DeepRTTY**，e04 的神经网络：在 45.45 Bd、170 Hz 下遥遥领先 |

解码器 C 只在 45.45 Bd、频移 170 Hz 时工作。如果它不能运行（频移不同）或某个音调被排除，即使选择了 C 也会显示 A。如果有 MASTER.SCP，解码器 C 会用它校正呼号。在没有 AVX2 且只有 1–2 个处理器的电脑上，解码器 C 以轻量模式运行（文本约延迟 4 秒）。

测试台测量结果（2026 年 12 月，字符错误率）：在白噪声中，C 在 −6 dB 以内无错误，−9 dB 时错误 2 %；而 A 和 B 即使信号很强也会丢失 4–14 %。A 唯一胜过 C 的情况是信号旁边 60 Hz 处有 CW。升余弦把 A 的平均错误率从 16.1 % 降到 15.4 %；用在 B 上反而变差，因此只用于 A。

### RTTY 瀑布图

频率为横向。上方是频谱（每格 10 dB），下方是瀑布图，最新的行在最上面。橙色线为 mark（实线）和 space（虚线），带 ±0.8 波特的条带；绿色三角表示 AFC 实际跟踪信号的位置（已锁定且 SNR 至少 6 dB 时）。鼠标下方有两条虚线，显示单击后 mark 和 space 将移到的位置，并显示频率（Hz）。右下角：AFC、SNR、信号反相时显示 REV、宽度。

**宽度。** 使用声卡或 LAN 音频时，显示范围为**围绕音调对的 600 Hz**（滚轮：600、500、350 Hz）：电台已经滤过波，RTTY 滤波器很窄。目前 SDR 在 RTTY 中只供 skimmer 使用（第 10 章），不用于此瀑布图。

| 鼠标 | 效果 |
|---|---|
| 在两条轨迹中间单击 | 调谐：mark 和 space 移到所点位置两侧 |
| 单击某个音调（mark 或 space） | **排除**该音调（2Tone 式静音），在某个音调有 QRM 时有用：用另一个音调解码 |
| 再次单击被排除的音调，或单击音调对中心 | 恢复该音调：重新用两个音调解码 |
| 右键单击 | HAM 音调：恢复设置中的 mark 和频移 |
| 滚轮 | 宽度（向上 = 更窄） |
| Ctrl + 滚轮 | 亮度 |
| Shift + 滚轮 | 对比度 |

宽度、亮度和对比度会被保存。被排除的音调显示为灰色遮罩，标签上带 «✕»；静音对解码器 A 和 B 有效。

### Repeat Match

源自 2Tone（G3YYD）的思路。竞赛中呼号和交换信息会重复（«IC8TEM IC8TEM»、«599 123 123»）。当一个词再次出现时，多个副本会合并：A 和 B **逐位**合并（比特的 LLR），C **逐字符**合并（网络置信度）。如果合并后的词与刚收到的不同，它以浅蓝色、**放在 { } 中**显示在该词末尾。只处理至少 3 个字符的词，在最近 12 个词中查找。

### 可单击的文本、数字和字母

| 鼠标在文本上 | 效果 |
|---|---|
| 单击一个词 | 填入呼号栏 |
| Ctrl + 单击呼号 | 等候：当前 QSO 之后再通联（见下文） |
| Shift + 单击 | 该行的全部交换信息（见下文）；如果该行没有交换信息，则把该词填入交换信息栏 |
| 单击数字、6 位网格坐标，或仅由字母 Q…P 组成的词；已输入呼号时，也可单击不含数字的代码（KR、MA） | 该行的全部交换信息，同 Shift + 单击 |
| 拖动 | 选择；单击时使用所选内容 |
| 右键单击一个词 | 字母 ↔ 数字（例如 «TOO» → «599»，«QPQ» → «101»）；再点一次恢复为接收时的样子 |

右键转换过的词以橙色显示。

**清除文本。** 在 CW 中对接收文本单击**右键**，或在 RTTY 中在远离单词的位置单击右键，会打开菜单**清除文本**。

**等候中的呼号。** 正在通联一个电台时，对另一个呼号 **Ctrl + 单击** 会让它等候；在 RTTY 中，该行显示在自由文本上方。工作方式见第 5 章«等候中的呼号（Alt+A）»。

**整行交换信息。** 单击交换信息会一次填好所有字段，重复的值只取一次：«599 123 123» → 599 和 123；«599 KR KR» → 599 和 KR；«599 05 MA 05 MA» → 599、05 和 MA。呼号、TU、DE、BK 和其他业务用词会被跳过。如果重复的内容不一致（«599 123 128»），栏中填入最可能的值（列表中的值，其次是重复最多的值，再其次是最接近已从同一电台收到的流水号的值），输入栏下方显示 **«scambio incerto: Nr 123/128 — controlla»**（交换信息不确定：请检查），直到你修改字段为止。适用于所有 RTTY 竞赛和其他数字模式。

**数字丢失（FIGS 丢失）。** 在 RTTY 中数字可能以字母形式到达：键盘上排的十个字母（Q W E R T Y U I O P）对应数字 1…0。发送到数字栏（RST、流水号、分区…）的值会自动转换，但只在结果对该栏合理时（RST 5x9、CQ 分区 1–40…）。字母栏和呼号栏不做任何改变。该值填入第一个空的（或为 599/59 的）交换信息栏，跳过 RST。

### WAE RTTY 中的 QTC

QTC 会话（Ctrl+Z）处于接收状态时，接收文本中的各行会自动填入表格，无论用空格（`0000 IC8TEM 999`）、连字符（`0000-IC8TEM-999`）还是斜杠分隔；组头 `QTC 43/8` 会填写组信息。

这些行由一个在电脑本地运行、无需互联网的小型**神经网络**查找：即使某个字符损坏或周围有其他文本，它也能识别时间、呼号和号码。它有把握的行变为绿色，其余变为**黄色**：请查看文本，然后按 **OK** 确认，或请求 **AGN**。如果同一行收到两次而内容不同，则保持黄色，直到两份一致为止。

> ⚠ 注意: 接收错误较多时，绿色的行也可能有误：一个字符变成另一个同样可能的字符（DL5JS → DL6JS），从文本中看不出来。有疑问时请求 AGN。该网络是用计算机生成的 RTTY 文本训练的，而不是用实际空中信号的录音。

## 9. SSB、语音消息和 QTC

### 类似 WavPTT 的语音消息

在 SSB、FM 和 AM 中，F1–F12 键各播放一个 WAV 文件，PTT 处于按下状态。发射期间按下的键进入**队列**：间隔 50 ms，PTT 保持按下。**Esc** 中断并清空队列。

在 **Impostazioni › Macro e messaggi vocali…**（设置 › 宏和语音消息…）的 Fonia（话音）部分：

| 选项 | 作用 |
|---|---|
| Volume（音量） | 对数刻度：0 = 静音，1 ≈ 文件原样（默认），50 ≈ ×32，100 = ×1000；超过最大值的峰值会被限幅 |
| Filtro（滤波器） | 无、300–2700 Hz（默认）、500–2400 Hz、500–2100 Hz：4 阶巴特沃斯带通，位于压缩器之后 |
| Compressore（压缩器） | Spento（关）、3（默认）… 13 dB：2:1，最强的峰值降低相应 dB，然后补偿同样的 dB |
| Ritardo PTT → voce (ms)（PTT → 语音延迟） | 从按下 PTT 到消息开始的等待，0–300（默认 100） |

每个键有一行 **SSB F1…F12**：

| 元素 | 作用 |
|---|---|
| Etichetta（标签） | 按钮上的文字 |
| Testo（文本） | 提示消息说了什么 |
| File WAV（WAV 文件） | 文件；用 **…** 选择后会复制到配置文件夹的 `WAV` 文件夹 |
| ▶ | 在默认声卡上试听，不按 PTT，使用所选的音量、滤波器和压缩器 |
| ■ | 停止试听 |
| composta（拼合） | 在文件之后，逐字母读出呼号 |
| 记录 | 该键同时记录 QSO，相当于 `{LOG}`；即使没有 WAV 文件也有效，例如结束语由你口头说出时 |

**拼合语音。** 在配置文件夹的 `voce` 文件夹（**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**，即设置 › 宏和语音消息… › 拼合语音 › 打开文件夹）中放入每个字母和数字的录音：`a.wav` … `z.wav`、`0.wav` … `9.wav`，以及用于斜杠 «/» 的 `stroke.wav`。标记为 «composta» 的消息会用这些录音读出呼号栏中的呼号。

> ℹ 提示: 在 Linux 和 macOS 上文件名区分大小写：请使用小写（`a.wav`）。

**TCI。** 使用 **Audio e PTT via TCI**（经 TCI 的音频和 PTT，第 10 章）时，消息通过 TCI 发送到 SunSDR/ExpertSDR 电台（包括 PTT），而不是从声卡发出。

发射期间，右下角显示 `▶ Fn etichetta`。如果文件不存在，程序会提示。

### QSO 录音器

在 **设置 › 电台、电键器和音频… › 音频** 中，**QSO 录音器** 为每个 QSO 保存一段音频：默认从记入日志前 10 秒到之后 15 秒。在你开启之前它是关闭的。它从同一页面中选择的输入取音，网络电台则从网络取音。

WAV 文件存放在日志旁边的文件夹中，每个 QSO 约 0.4 MB。超过最大空间（默认每个日志 2 GB）时删除最早的文件。回放方法：在日志中的 QSO 上 Ctrl+右键单击，选择 **▶ 回放此 QSO**。回放声音送到电脑耳机，绝不送到电台，开始发射时即停止；如果没有开始播放，请选择 **Uscita per l'ascolto**（收听输出，见下文）。

### 最近 30 秒回放

没听清呼号或号码？在 **Impostazioni › Radio, keyer e audio… › Audio**（设置 › 电台、电键器和音频… › 音频）中开启 **Riascolto degli ultimi 30 secondi**（最近 30 秒回放）（默认关闭）后，按 **Alt+Y** 可重听刚刚接收到的内容；再按一次即停止。**Alt+Shift+Y** 将其保存为文件。也可使用底部状态栏中的 **↺ 30 s** 标记：单击回放，右键单击保存。

- 在你保存之前，音频只存在于内存中。文件 `ascolto_…wav` 带有日期、时间、呼号、波段和模式，存放在日志旁的音频文件夹中，不会自动删除。
- 其中不包含你自己的发射。开始发射时回放即停止。
- 声音从 **Uscita per l'ascolto**（收听输出）即电脑耳机播放：请在同一 **Audio**（音频）部分中选择。如果该输出与 **Uscita (verso la radio)**（输出（到电台））都设为«predefinito»（默认），或两者是同一块声卡或名称相同，或所选声卡已不存在，则不会开始回放。消息«Riascolto fermo: …»（回放已停止：…）会说明原因。对已录音的 QSO 也同样适用。
- 使用来自声卡的 12 kHz 中频时，没有可供回放的音频。

### 接收降噪（RNNoise）

> **重要——从电脑收听，而不是从电台收听。** 降噪后的音频**只从连接电脑的耳机或扬声器输出**（在 **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto**（设置 › 电台、电键器和音频 › 音频 › 收听输出）中选择的输出）。**电台的**扬声器和耳机插孔仍然输出带有全部噪声的原始音频：程序无法改变它。请调低电台的音量（或把耳机改插到电脑上），否则你会同时听到两路音频，相差几十毫秒。第一次开启时程序会用警告提醒这一点。

在 SSB、AM 和 FM 中，程序可以用 **RNNoise** 清理接收音频，这是一个用于去除语音中噪声的小型神经网络（Xiph.Org，BSD 许可证）。这是一项试验功能，**默认关闭**。

音频路径为：电台音频（与解码器相同的 **Ingresso (dalla radio)**（输入（来自电台）），或通过 **Audio dalla rete**（网络音频）获得的电台网络音频）→ 48 kHz → RNNoise 按 10 ms 分块处理 → 与原始音频混合 → 电脑的 **Uscita per l'ascolto**（收听输出）。

| 复选框（Impostazioni › Radio, keyer e audio › Audio） | 默认 | 作用 |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise)（SSB 降噪，RNNoise 神经网络） | 关 | 在电脑耳机上开启降噪收听 |
| Uscita per l'ascolto (cuffie del PC)（收听输出，电脑耳机） | 默认 | 电脑的声卡或耳机；**不是**连接电台的声卡（那块声卡用于发射）。要使用回放功能，必须选定它，不能留为默认 |
| Miscela (% di audio ripulito)（混合，降噪音频 %） | 70 | 100 = 只有降噪音频；70 = 70 % 降噪音频加 30 % 原始音频；0 = 只有原始音频 |
| Riserva audio (ms)（音频缓冲（ms）） | 30 | 输入与输出之间的余量：越大断续越少但延迟越大（使用电台网络音频时至少 60） |

**Ctrl+Shift+N**（或单击底部栏中的 `NR`，或 **Visualizza › Riduzione del rumore in SSB**（视图 › SSB 降噪））开启和关闭降噪。

**仅限话音。** 在 CW、RTTY 和数字模式中，音频**原样**通过：神经网络会把固定音调当成噪声去掉（测试中视电平不同在 0 到 −50 dB 之间，因此不可预测）。电脑耳机照常发声。

> ℹ 提示: 输入声卡同时也被 CW 和 RTTY 解码器打开：Windows 和 macOS 始终允许这样做；在 Linux 上需要 PulseAudio 或 PipeWire（或带 dsnoop 的 ALSA «default» 设备），否则两者之一无法打开声卡，程序会给出提示。

**效果预期**（用 300–2700 Hz 滤波的合成语音和同频带的嘶声测量）：

| 信噪比 | 混合 70 % | 混合 100 % |
|---|---|---|
| 20 dB | 词间嘶声 −9 dB，语音不变 | 嘶声 −16 dB，语音不变，有少量失真 |
| 10 dB | 嘶声 −10 dB，语音 −2 dB，可懂度不变 | 嘶声 −26 dB，语音 −2 dB，可懂度略低 |
| 5 dB | 嘶声 −10 dB，语音 −4 dB | 语音 −6 dB：会丢失部分词语 |
| 0 dB | 没有好处 | 连语音也去掉（−14 dB） |

实际使用中：对**强和中等**信号，收听会轻松得多（词间的嘶声消失）；对**临界**信号，请降低混合比例或关闭降噪，因为神经网络也可能去掉微弱的语音。因此默认混合比例为 70 %。

**延迟和 CPU。** 从输入到耳机约 60–70 ms（声卡 10 ms，神经网络 20 ms，缓冲，输出 10 ms）。RNNoise 占用一个核心约 1–2 %（在 2.3 GHz 的 Xeon 上每 10 ms 音频耗时 0.12 ms），内存不到 1 MB。底部栏中的 `NR 1,2 %` 显示所用 CPU；鼠标悬停可看到延迟、峰值、语音概率和音频断续（出错时也会写入诊断文件）。

**为什么用 2018 年的模型。** RNNoise 最新的模型（2025）在 250–300 Hz 以下的低音被切除时会去掉 SSB 语音，而每个 SSB 滤波器都会这样切除（即使是干净的语音也会 −20 dB）；2018 年的模型（RNNoise 0.1.1）则保持语音完好。详见 `native/rnnoise/README.md`。

### QTC（WAE）

在 WAE 竞赛中，用 **Ctrl+Z** 打开 **QTC 会话**；关闭时其面板不显示。每按一次 Ctrl+Z 就进入下一个状态：**接收**、**发送**、关闭。规则不允许的方向会被跳过：在 CW 和 SSB 中，欧洲电台只有接收，欧洲以外的电台只有发送。用鼠标时，输入栏旁有两个按钮 **Ricevi QTC**（接收 QTC）和 **Trasmetti QTC**（发送 QTC），仅在 WAE 竞赛中出现；已开启的按钮为绿色，再单击一次则关闭。

你从哪个电台接收、或向哪个电台发送，由左下方 **Nominativo**（呼号）栏中的电台决定。

**组。** `QTC 43/8` 表示：第 43 组，含 8 个 QTC。第一个数字是从 1 开始递增的组号，由发送方给出；它与 QSO 的序号无关。发送时由程序填写，接收时由你输入（或由程序从 RTTY 文本中读取）。

**颜色。** 每个格子在缺少内容时为红色，不合理或需要检查时为黄色，**数据合理时为绿色**：时间在 0000 到 2359 之间，呼号看起来合理，号码为 1 到 4 位。绿色表示«写法上可能»，而不是«抄收正确»：把 5 抄成 6 仍然是绿色。接收时，既不在 MASTER.SCP 也不在日志中的呼号保持黄色；如果它是正确的，该行照样可以保存。

**接收**

| 按钮 | 作用 |
|---|---|
| Pronto（准备好） | 告诉对方你可以接收（`QRV`） |
| Intest. AGN（组头 AGN） | 请求重发组头，即组号和 QTC 数量 |
| AGN 1 … AGN 10 | 请求重发该行；重新收到后取代原来的行 |
| AGN mancanti（缺少的行 AGN） | 一次请求重发所有缺少或黄色的行；也可用左侧的编号自行选择 |
| Tutto AGN（全部 AGN） | 请求重发整组 |
| Roger（确认收到） | 确认收到该行；在 CW 和 SSB 中，在号码上按 Enter 时自动发出 |
| OK | RTTY 中：黄色的行无误，予以确认 |
| Salva（保存） | 将 QTC 写入日志并关闭 |

在 **CW** 和 **SSB** 中，输入对方口述的行，并在号码上按 **Enter**：随即发出确认（CW 中只发 `R`），光标移到下一行。在 SSB 中可用口头确认，也可播放在按钮上点击右键选定的 WAV 文件。在 **RTTY** 中，各行由接收文本自动填写（见 RTTY 一章）。

**发送。** 打开时各行已经准备好，取自尚未传出的最早的 QSO：每个电台最多 10 个，绝不包括与该电台本身的 QSO。已作为 QTC 发出的 QSO 不会再次发送，即使你之后更正了它的呼号、时间或号码；但在用旧版本创建的日志和导入的日志中，更正可能使它重新进入待发送之列：请在那里核对。

| 按钮 | 作用 |
|---|---|
| Pronto?（准备好了吗？） | 询问对方是否准备好（`QRV QTC?`，RTTY 中为 `R U QRV BK`） |
| Manda intest.（发送组头） | 发送或重发组头 |
| Manda 1 … Manda 10（发送 1 … 10） | 发送或重发该行；✓ = 已发送 |
| Manda tutto（全部发送） | 仅限 RTTY：发送组头、所有行和确认请求 |
| Manda scelte（发送所选行） | 重发用左侧编号选中的行 |
| Prepara dal log（从日志准备） | 重新编排该组 |
| Salva（保存） | 将 QTC 写入日志 |

在 CW 和 SSB 中逐行进行：按 Enter 发送该行并移到下一行，你等待对方确认。在 SSB 中由你口头念出；如果有字母和数字的 WAV 文件，则由程序播报。

在 RTTY 中，每个 QTC **单独占一行**发出：

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**保存收到的 QTC。** 当你按«Salva»（保存）、关闭面板或转到另一个电台时，程序会检查该组：

- 如果**完整且清晰**（行数与组头所报的数量相同，没有黄色），则自动记录；
- 如果**缺少内容**，则会询问，例如«Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?»（已从 W1AW 收到 10 行中的 5 行：保存还是删除？），并说明原因：**Salva**（保存）保留完整的行，**Cancella**（删除）丢弃它们，**Continua a copiare**（继续抄收；也可按 Enter 和 Esc）返回该组。

各行始终属于发送它们的电台：如果你更正它的呼号，这些行随之更改；如果你输入另一个电台，则先处理这些行。如果程序在一组尚未完成时关闭，这些行不会丢失：重新打开时会显示«… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle»（… 的 … 行 QTC 尚未保存：按 Ctrl+Z 继续）。

只有保存后，QTC 才会写入日志并增加得分：每个 QTC 双方各得 1 分。发送时，«Salva»（保存）会检查呼号、组、时间、号码以及每个电台 10 个的上限。规则不允许的方向会给出提示，但不会禁止。在 Cabrillo 中它们输出为 `QTC:` 行。

确认、AGN、准备好和结束的文本，可在相应按钮上点击右键修改。

**日志中的 QTC。** 每条 QTC 在日志中单独占一行，按时间顺序排列，并以不同颜色显示：Modo（模式）列显示 «RQTC»（收到）或 «SQTC»（发出），与 N1MM 相同，Nominativo（呼号）列显示与你交换该 QTC 的电台，交换信息各列显示组号、时间、呼号和号码，行末显示 «QTC ricevuto»（收到的 QTC）或 «QTC mandato»（发出的 QTC）。双击或点击右键可修改，按 Del 可删除（会要求确认）；Ctrl+Shift+Z 可撤销，并可一次去掉一起保存的整组。

**QTC 窗口（Alt+Q）。** 为呼号栏中的呼号（若为空则为最后一个 QSO）打开一个单独的窗口。欧洲电台打开时处于 **Ricezione**（接收）状态：组中已有可能的行数（例如 «/10»，如果你已收到 7 个则为 «/3»），光标停在组编号上，该编号由发送方给出；超出每个电台 10 个 QTC 上限的行被禁用。在 CW 和 SSB 中输入对方口述的各行（在编号上按 Enter = 下一行）；在 RTTY 中单击收到文本中的行，或把它们粘贴到 «Riga»（行）栏中。**Ctrl+Enter** 记录该组；关闭窗口时适用与面板相同的规则。在欧洲以外（或选择 «Invio»（发送）时），窗口从尚未传出的 QSO **队列**中准备下一组：最多 10 个，绝不包括与该电台本身的 QSO，在与该电台剩余的 QTC 数量之内，组编号接在最后发出的编号之后；**Trasmetti serie**（发送该组）将其发出（`QTC 3/10 3/10 1234 DL1ABC 567 …`），**Segna come passati**（标记为已传出）将其记录并准备下一组。

**提醒。** 与仍可给你 QTC 的电台完成 QSO 后，会显示 «QTC? 3 ancora possibili con W1AW»（与 W1AW 还可再交换 3 个）；**Shift+Alt+Q** 在 CW 或 RTTY 中发送 «QTC?»（话音中口头询问）。输入呼号时，输入栏下方的一行显示 «QTC: 7 ricevuti, 3 ancora possibili»（已收 7 个，还可再交换 3 个）。

**QTC 方向。** CW 和 SSB：只能由欧洲以外的电台发给欧洲电台。RTTY：DARC 规则（§12）规定 «Only QTC traffic must be performed between different continents»，即在不同大洲的电台之间；对欧洲电台来说就等于«只能与世界其他地区»。因此欧洲电台可以在 RTTY 中与欧洲以外的全世界交换 QTC，但规则也允许例如日本与美国之间交换：程序遵循规则。

**乘数权重。** 在 WAE 中，新国家在 80 m 上算 ×4，在 40 m 上算 ×3，在 20、15 和 10 m 上算 ×2：输入栏下方的一行和 band map 会显示（«+4 molt.»）。对欧洲电台来说，W、VE、VK、ZL、ZS、JA、BY、PY 和亚洲俄罗斯按呼号区计算：便携的 K1ABC/6 按斜杠后的区（W6）计算。

## 10. 电台、PTT、TUNE、网络电台、功放、天线旋转器

全部在 **Impostazioni › Radio, keyer e audio…**（设置 › 电台、电键器和音频…）中设置；按 OK 后连接立即重新建立。每个选项的说明见第 15 章。

### 电台连接

| 连接 | 用途 |
|---|---|
| nessuna radio（无电台） | 频率和模式手动更改 |
| porta COM / USB (Hamlib)（COM / USB 端口） | YA-CONTEST 内置的 Hamlib。开启 **Porta condivisa**（共用端口）时，由 YA-CONTEST 打开端口，Hamlib 经内部桥接通信：CAT、PTT、CW 和 FSK 可以使用同一端口（例如 IC-7300） |
| Icom in rete LAN（局域网 Icom） | RS-BA1 协议，与 wfview 相同：YA-CONTEST 进行 UDP 登录，Hamlib 经本地桥接使用 CI-V |
| Kenwood TS-890 / TS-990 in rete LAN（局域网 Kenwood） | KNS：YA-CONTEST 登录，Hamlib 经本地桥接使用 CAT |
| rigctld esterno（外部 rigctld） | Hamlib 守护进程，使用所填地址（默认 127.0.0.1:4532） |
| IP-TRX-CTRL (server remoto)（远程服务器） | 通过电台旁边的 IP-TRX-CTRL 服务器使用电台站的电台：CAT、PTT、CW 和音频在网络上加密传输（见«用 IP-TRX-CTRL 搭建远程电台站»） |

电台列表来自已加载的 Hamlib 库（否则来自 `data/hamlib_rigs.csv`）：Icom、Kenwood、Yaesu、Elecraft、FlexRadio、Apache 在前，然后是其他品牌。输入前几个字母即可搜索。括号中的数字是 Hamlib 型号编号。

如果电台没有响应，或 USB 电缆脱落，程序会自动重试：恢复后无需重新打开设置。读取的频率显示在电台条中；电台的模式会改变程序的模式（在仅 FT8/FT4 的竞赛中，或 WSJT-X 启用时，DATA/USB 视为 FT8/FT4）。程序会记住每个波段和模式最后使用的频率。如果电台拒绝某个频率（没有该波段、超出范围），屏幕和日志会恢复为真实频率。

**DATA 表示。** 许多电台在 RTTY 和来自电脑的语音消息中都使用 DATA 模式（USB-D、LSB-D）。在 **Impostazioni › Radio, keyer e audio…**（设置 › 电台、电键器和音频…）中选择它在日志中代表什么：**secondo il contest**（根据竞赛；默认）、**RTTY** 或 **SSB**。«Secondo il contest»（根据竞赛）在有话音而没有 RTTY 和数字模式的竞赛中视为 SSB，在其他竞赛中视为 RTTY。选择 SSB 时，电台仍保持在 DATA。

**CAT 已断开。** 如果电台不再响应，频率变为红色并显示«CAT perso»（CAT 已断开），日志继续使用最后读取的频率。记录第一个 QSO 时，一个窗口会询问«Su che banda era il QSO con …?»（与 … 的 QSO 在哪个波段？）：← → 更改波段，↑ ↓ 更改模式，Enter 确认，Esc 保持原样；之后在 CAT 恢复之前不再询问。这样记录的 QSO 在 Banda 列中带«⚠»，并列入待复查的 QSO（第 5 章）。CAT 恢复后，屏幕重新与电台同步。可用 **Se il CAT cade**（CAT 断开时）关闭（第 15 章）。

**IC-9700：MAIN 和 SUB。** 程序使用 MAIN，发射也从 MAIN 进行。当你在电台面板上更换波段时，以及在连接时，可能会显示 **ascolto 432,200 ?**（收听 432,200 ?）：此时还不知道是你选中了 SUB，还是 MAIN 换了波段。

- 在发射、给出号码或记录之前，**程序会自行检查**：短暂切换到 MAIN，然后返回 SUB。
- 如果 MAIN 在另一个波段，消息不会发出，QSO 也不会记录。日志、号码和旋转器切换到那个波段：请查看号码并重复操作。
- 如果电台已经在发射，或没有响应，则既不发射也不记录：松开 PTT 并重复操作。
- **单击«ascolto»**（收听）可立即确定：从那时起，MAIN 就在你所收听的频率上。

> ⚠ 注意: 手动按下 PTT 时，程序无法事先检查。在电台面板上更换波段后，请先单击 **ascolto**（收听），然后再发射：在此之前，功放和旋转器仍停留在之前的波段。

**RIT。** Ctrl+PgUp / Ctrl+PgDn：RIT ±100 Hz（最多 ±9900 Hz），显示在电台状态中。

**每种模式的专用滤波器。** 无论从程序还是从电台切换模式，YA-CONTEST 都会把该模式的滤波器宽度发送给电台：默认 CW 为 600 Hz，RTTY 为 250 Hz，SSB 为 2400 Hz。按 **Ctrl+Shift+F**（或单击底部栏中的 «Filtro … Hz»（滤波器 … Hz））可在窄和宽之间切换；如果在电台上更改了滤波器，您的选择会一直保留到下次切换模式。每部电台可用的宽度不同：如果电台选用的宽度比所要求的窄，程序会尝试下一档更宽的。发射时不会改动滤波器；AM 和 FM 保持电台自己的滤波器。只要电台支持，通过 Hamlib（线缆和网络）、rigctld 和 IP-TRX-CTRL 均可使用。

**RTTY 滤波器和音调。** 使用 FSK（电台处于 RTTY 模式）时，电台会按自己的 mark 设定滤波器中心。使用 AFSK 时，电台处于 LSB 数据模式，其滤波器中心在 1500 Hz：mark 为 2125 时，250 Hz 的滤波器会把音调切掉，因此程序会要求能容纳两个音调的宽度（1700 Hz）。要在 AFSK 中真正使用 250 Hz，请将 mark 设为 **1415**、频移设为 170：这样音调正好落在滤波器中央。

### 带 LAN 音频的网络电台

对于网络连接的 Icom 和 Kenwood，填写 IP 地址、端口（0 = 标准：Icom 50001，Kenwood 60000）以及电台的用户名和密码。开启 **Audio dalla rete**（网络音频）后，接收（CW、RTTY、瀑布图）以及 AFSK、语音消息和 TUNE 的发射都通过 LAN 传输，无需声卡。Icom：电台的音频流（端口 50003）。Kenwood：KNS VoIP（UDP 端口 60001；在电台菜单中将调制源设为 LAN）。

> ⚠ 注意: 网络音频仍在测试中：格式取自 wfview 和 open890。对于 Kenwood，如果另一个程序（ARCP-890）已连接到电台，电台会拒绝连接。

**与 IP-TRX-CTRL 相同的做法。** 直接连接网络电台时采用了 IP-TRX-CTRL（IC8TEM 编写）中的几项方案：
- Icom：请求数据流时总是带上电台的完整标识（16 字节），与 IP-TRX-CTRL 和 MSHV-IC8TEM 一样：IC-7300MK2 需要这样做；
- Icom：从不请求 24 kHz 的音频（电台接受这种组合，但之后不发送音频）：使用 16 或 48 kHz；
- Icom：**电台的频谱示波器**（CI-V 命令 27 00，IC-9700、IC-7610、IC-7760、IC-7300MK2、IC-705）经网络 CI-V 数据流到达，成为全景显示：在 **Impostazioni › Radio › Panadapter › Sorgente**（设置 › 电台 › 全景显示 › 来源）中选择«Spettro della radio»（电台频谱）。示波器数据行不会传给 Hamlib。如果电台不再发送（更改了示波器设置），程序会在 5 秒后重新开启；
- Kenwood TS-890S：发往电台的音频先做衰减（0.09，open890rc 的测量值，IP-TRX-CTRL 也采用），因为电台远在 PCM 满幅之前就达到满刻度。第一次使用时检查 ALC。

### 用 IP-TRX-CTRL 搭建远程电台站

使用 **IP-TRX-CTRL**（IC8TEM 的程序）时，电台旁边的一台电脑充当**服务器**：控制电台（Hamlib、网络 Icom 或 Kenwood、TCI）并发送电台音频。选择 **IP-TRX-CTRL (server remoto)**（远程服务器）连接后，YA-CONTEST 取代 IP-TRX-CTRL 的图形客户端：直接使用其协议，因此**不需要虚拟串口**，也不需要中间程序。日志程序在操作员的电脑上，电台在家里或俱乐部。

**传输的内容。**
- **CAT**：频率、模式、split（VFO B）。远程电台的频率就是程序的普通频率：band map、日志、集群以及发给波段解码器的 RadioInfo UDP 都跟随远程电台。
- **PTT**：来自程序（宏、语音消息、TUNE、手动 PTT）；YA-CONTEST 每 250 ms 刷新一次，服务器在 1 秒内未收到刷新时自行释放（发射中连接中断）。电脑的 PTT 方式（DTR/RTS、VOX）在这里不起作用：PTT 总是经过服务器。
- **CW**：宏和键入的文字以文本形式发送，使用 YA-CONTEST 的速度。服务器按其上选定的方式发射（通过 CAT 用电台的电键器，或在 DTR/RTS 上键控）：YA-CONTEST 无需知道。在底部状态栏（«Remoto…» 的提示）和设置中可以看到服务器的工作方式，例如«PTT CAT · CW via CAT»。
- **耳机音频**：接收音频经压缩传来（Opus，16 kbit/s，8 kHz），送往 CW 和 RTTY 解码器、瀑布图以及**连接电脑的耳机**（Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — 设置 › 电台 › IP-TRX-CTRL › 电脑耳机）。开启降噪（Ctrl+Shift+N）时，在 SSB、AM 和 FM 中经过 RNNoise。
- **话筒和消息**：在 SSB、AM 和 FM 中，PTT 期间电脑话筒的声音送往电台；语音消息（WAV）、AFSK 和 TUNE 经网络音频传送，并优先于话筒。
- **全景显示**（宽带数据流，可选）：电台的频谱，前提是服务器提供（在服务器上：Impostazioni › Panadapter）。全景显示的来源：«Spettro della radio»（电台频谱）。

> ⚠ 重要: 远程电台的音频只能从**连接电脑的**耳机或扬声器听到。电台在远处：它的耳机插孔和扬声器都在电台站。

**远程电台的控制。** 与服务器保持连接时，电台条下方的面板中有：
- **ATU**：电台的天调，接入或断开（服务器 0.6.3 或更高版本；电台未声明此功能时不可用）；
- **FIL**：电台实际的滤波器带宽；单击可更改；
- **解除驻波比锁定**：服务器因驻波比过高停止发射时出现。请先检查天线，再解除锁定。

如果天调可用，**TUNE** 按钮会启动远程电台的调谐。使用服务器 **0.6.3** 时，调谐可能使发射被锁住几分钟：请将服务器更新到 0.6.4。远程台站的旋转器见“旋转器”一节（服务器 0.6.5 或更高版本）。

**发射时不能 QSY。** 发射期间（程序的 PTT，或服务器报告电台正在发射），频率、模式和 split 不会改变：程序会给出提示。服务器也会拒绝（IP-TRX-CTRL 的«发射时不改变频率»选项）。

**准备服务器（一次）。**
1. 在电台的电脑上安装 IP-TRX-CTRL（0.3.6 或更高版本；已用 0.5.4 测试），设为带电台和音频的**服务器**。
2. 在 **Impostazioni › PORTE APERTE SUL ROUTER**（设置 › 路由器上开放的端口）中选择两个固定端口：**Controllo**（控制，TCP）和 **Audio**（音频，TCP 和 UDP），然后按 **Usa queste porte**（使用这些端口）。没有固定端口时，服务器每次启动都会选新端口，YA-CONTEST 无从得知。
3. 从外部连接：在电台站的路由器上把这两个端口转发到服务器电脑（或使用 VPN）。在局域网内无需任何设置。

**连接 YA-CONTEST。**
1. **Impostazioni › Radio, keyer e audio › Collegamento**（设置 › 电台、电键器和音频 › 连接）：«IP-TRX-CTRL (server remoto)»。
2. **IP-TRX-CTRL** 选项卡：服务器地址（IP、主机名或 VPN 地址）、控制端口和音频端口。
3. **Abbinamento**（配对），只需一次：在服务器上打开«Abbina un nuovo client»（配对新客户端），在 YA-CONTEST 中输入 **10 位数字**（10 分钟内有效），然后按 **Abbina**（配对）。也可以使用服务器的 **12 位固定代码**（如果已启用；这样配对的客户端通常以**仅收听**模式开始：需在服务器上授权）。核对显示的指纹（例如«BA7E 5C3B AB82 5F24»）与服务器上的是否一致，然后按 **OK**。
4. 选择电脑的耳机和话筒，以及 **Flusso a banda larga**（宽带数据流）。

IP-TRX-CTRL 图形客户端的 MQTT 代理自动发现服务器、端口轮换和 UPnP，在 YA-CONTEST 中都没有：地址和端口需手动填写。

**Flusso a banda larga: Automatico / Sempre / Mai.**（宽带数据流：自动 / 总是 / 从不）命令和耳机音频总是传送；全景显示（以及稍好的发往电台的音频，Opus 24 而不是 16 kbit/s）只在线路承受得住时传送。
- **Automatico**（自动，推荐）：程序每 2 秒测量一次延迟（ping）、抖动、音频丢包以及预期音频实际到达的比例。如果连续两次测量中丢包超过 3 %、抖动超过 40 ms、延迟超过 400 ms，或到达的音频少于 85 %，宽带就会**暂停**：只保留命令和耳机音频。线路良好 10 秒后恢复（丢包低于 1 %、抖动低于 20 ms、延迟低于 250 ms）；每次新的暂停都会把等待时间加倍（最长 2 分钟），以免全景显示时有时无。这些阈值与 IP-TRX-CTRL 0.6.0 相同。
- **Sempre**（总是）：线路差时全景显示也传送（可能挤占音频带宽）。
- **Mai**（从不）：只有命令和耳机音频（慢速、按流量计费的移动线路）。

**底部状态栏**显示«Remoto: banda larga»（宽带）或«Remoto: solo comandi e audio»（仅命令和音频，突出显示），测量值在提示中；全景显示中，在频谱到达之前显示原因（«banda larga sospesa, collegamento instabile»：宽带已暂停，连接不稳定）。

**其他客户端。** IP-TRX-CTRL 服务器一次只允许一名操作员发射。如果已有人在用，YA-CONTEST 会收到«server occupato»（服务器忙），并每 30 秒自动重试，或进入**仅收听**模式（音频和电台，不发射）。如果本地操作员在电台上发射，服务器会在几分钟内阻止远程发射并给出说明。

**安全。**
- 所有流量（命令、音频、频谱）都用 **AES-256-GCM** 加密；每个会话使用新密钥（用配对密钥认证的 ECDH P-256 交换：即使有人窃取密钥，也无法解密之前录下的会话）。
- **配对密钥**与电台和服务的密码一样保存在 YA-CONTEST 的设置中（impostazioni.json 及其副本 `.buona` 和 `.illeggibile`）：不要把这些文件交给别人。撤销访问：在服务器上对该客户端执行«togli l'accesso»（撤销访问），在 YA-CONTEST 中执行«Dimentica»（忘记）。
- 数字和密钥绝不会写入记录：`diagnosi/remoto.log` 中只有线路的状态和测量值。
- 服务器的**固定代码**方便，但不如临时数字安全：只给信得过的人。错误代码太多时，服务器会暂停配对。
- 服务器开放到互联网的端口只接受已配对的客户端；使用 VPN 时无需开放。
- CW 和 PTT 始终由服务器决定：最长发射时间、驻波保护（驻波高时阻止发射，在服务器上解除）、本地操作员优先。

### CW 接收中的 SDRplay 和 diversity

与 NBMODES-IC8TEM 一样，SDRplay 接收机（RSP1A、RSPdx、RSPduo…）可以在 CW 接收中配合电台使用。需要 SDRplay 的 API，从 SDRplay 网站安装：YA-CONTEST 不包含它。在 **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW**（设置 › 电台、电键器和音频… › CW 接收中的 SDRplay） 中开启，同时 CW 解码器需开启。

- SDR 自动跟随电台的频率。它的中心位于信号旁 25 kHz 处，这样中心的干扰不会盖住信号。
- **LO lock**（默认开启，与 SDRuno 的 LO LOCK 按钮相同）：SDR 的中心（LO）保持不动，只有信道移动；只有当频率离开接收带宽时才重新居中。关闭：当信号接近中心时也会重新居中。
- 从 IQ 中取出 CW 信道，滤波器宽度与电台相同，音调（pitch）也相同。
- **Diversity** 开启：电台和 SDR 一起工作。程序持续测量两者之间的延迟（声卡对 USB）并加以补偿；每 10 ms 解码器收听信号较好的接收机，当其中一个出现衰落时在不到五分之一秒内切换。CW 行中显示哪一个在接收、两者的信噪比和延迟。
- Diversity 关闭：解码器只收听 SDR。

> ℹ 提示: Diversity 使用来自声卡的电台音频。对于网络电台（LAN 音频），可以单独使用 SDR。

**TCI 和 ExtIO。** 全景显示和 skimmer 的 I/Q 信号源有四种：SDRplay、IC-7610（见下文）、TCI 和 ExtIO。在 **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q**（设置 › 电台、电键器和音频… › 全景显示 › I/Q 信号源）中选择。

- **TCI（SunSDR 及兼容设备）**：I/Q 由 ExpertSDR 经网络送来，不需要其他程序。在 ExpertSDR 中启用 TCI，检查 **Indirizzo TCI**（TCI 地址），然后选择 **TCI: ricevitore**（TCI：接收机，0 = 第一个）和 **TCI: larghezza dell'I/Q**（TCI：I/Q 带宽，48、96、192 或 384 kHz）。频谱的中心就是 ExpertSDR 的中心；只有当电台频率超出接收频段时，YA-CONTEST 才会移动它。连接中断时会自动重试。
- **ExtIO（Winrad/HDSDR 的 DLL，仅限 Windows）**：在 **ExtIO: DLL del ricevitore**（ExtIO：接收机 DLL）中填写厂家提供的 DLL 的路径，32 位或 64 位均可。YA-CONTEST 不附带该 DLL，它在单独的程序中运行：即使它卡死，日志也照常工作。**ExtIO: finestra della DLL**（ExtIO：DLL 窗口）显示它的控制界面（增益、天线、采样率）；它的设置会保存下来供下次使用。

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…**（视图 › 全景显示（SDRplay / IC-7610）…）打开一个单独的窗口（可移到另一个屏幕），显示 SDR 接收的整个频段（默认 192 kHz）的频谱（上）和瀑布图（下），在 CW 之外也可使用：如果 SDR 尚未开启，会为全景显示而开启。窗口只在您选择时才打开：如果所选的信号源不存在，就使用电台的频谱；连频谱也没有时，则使用电台的音频。

- 上方的刻度是真实频率，使用变频器（电台的或 SDR 的）时也一样；
- **橙色线**是电台的频率；鼠标下的虚线显示该点的频率；
- **单击**某个信号：电台转到该频率（使用电台的变频器时，转到正确的中频）；
- **缩放**：频谱宽度菜单（**全部**、100、50、20、10、5 或 **3 kHz**）把频谱收窄到电台频率周围；也可以用 **+ / −** 或 **Ctrl + 滚轮**。大约 30 kHz 以下，使用 SDR 或 IC-7610 的 I/Q 时，频谱会重新以更高分辨率计算，相距 50 Hz 的两个 CW 电台可以分开看到；如果接收到的是电台已经做好的频谱，则只放大图形。视图跟随电台，所选宽度保持不变；
- **滚轮**：刻度的动态范围（20 到 100 dB）；**Shift + 滚轮**：基准电平；
- **LO lock** 开启时，电台在接收频段内移动期间窗口保持不动；只有当频率超出边缘时才移动。

**从全景显示进行异频（split）。** 在频谱的某一点上**右键单击**：电台在该频率发射，接收仍保持在原处（使用 VFO B 的 split，通过 Hamlib 或 rigctld）。发射频率是**红色虚线**（下方和顶部栏中显示«TX»和频率）。关闭 split：**在红线上右键单击**或按 **Split off** 按钮。如果禁止在信标频段内发射（**Impostazioni › Radio, keyer e audio… › Transverter › Beacon**（设置 › 电台、电键器和音频… › 变频器 › 信标）），在这些频段内的 split 会被拒绝并提示；split 时信标禁发检查的是发射频率而不是接收频率。发射期间不能 split。

**频谱上的 spot。** 集群的 spot 显示在频谱上方其频率处，与 band map 中相同：呼号按状态着色（乘数、重复加删除线、新），标签分多行排列以免重叠（放不下的在频率处留一短横）。**单击呼号** = QSY、呼号填入输入栏并进入 S&P，与 band map 中相同；鼠标悬停在标签上会显示发 spot 的人和备注。栏中的 **Spot** 框可将其隐藏。

**VHF 竞赛：ON4KST 聊天和集群。** 当 **YA-CONTEST-VHF** 模块打开并连接到 ON4KST 聊天时，包含竞赛波段频率的消息（«QRV 144.300»、«cq 144,050 cw»、«144300»，以及在当前波段有效的缩写«.370»）会传到全景显示：该电台以**紫色**标签和边框显示在频谱上。在 VHF 竞赛中（50 MHz 及以上波段），右侧有一**列**显示带频率的 ON4KST 消息（标为 KST）和该波段的集群 spot，最新的在上方；单击一行 = QSY 并把呼号填入输入栏。**Elenco**（列表）框可显示或隐藏该列。如果不希望聊天文字移动电台，请在 VHF 模块的设置中关闭 **识别消息中公布的频率**。

**速度、平均和颜色。** 在全景显示的栏中，以及在 **Impostazioni › Radio, keyer e audio… › Panadapter**（设置 › 电台、电键器和音频… › 全景显示）中：

- **righe/s**（行/秒）：瀑布图速度（每秒 2 到 40 行）；
- **media**（平均）：频谱在约 N 行上取平均（1 = 不平均）：更平稳的曲线更容易看出弱信号；
- 瀑布图**colori**（颜色）：**blu notte**（夜蓝）（默认）和 **NBMODES default**，与 NBMODES-IC8TEM 相同，然后是经典、火焰、灰度、荧光、彩虹；频谱曲线与 NBMODES-IC8TEM 一样为绿色。
- **scala fissa**（固定刻度）（不会自动调整）：**基准电平**（dB）是瀑布图最暗的颜色和频谱的底部，**动态范围**（dB）从基准电平到最亮的颜色。**base − / base +**（或 **Shift + 滚轮**）移动基准电平，**滚轮**改变动态范围；**base = rumore**（基准 = 噪声）把基准电平一次性设在当前噪声略下方，之后保持固定。**Auto** 框（默认关闭）让基准电平跟随噪声。电平和动态范围会保存。

打开时瀑布图从上往下填充：在历史记录到达底部之前，下方显示调色板中最低的颜色。勾选**始终可见**后，全景显示会随程序在原位置自动重新打开，并保持在主窗口之上。**视图 › 日志在上，频谱在下**将两个窗口上下排列占满整个屏幕（需要高度至少 1000 点的屏幕）。

**CW 解码器（skimmer）。** 无论 HF 还是 VHF，在包含 CW 的竞赛中，四种 I/Q 信号源都可使用：只要 SDR 在接收（全景显示打开或从 SDR 接收 CW），YA-CONTEST 就会自动解码整个接收频段内的 CW：找出噪声之上的窄载波（最强的优先，默认最多同时 24 个），用经典解码器分别解码并从中提取呼号。**在 VHF 上，对方不必在呼叫 CQ：** 在通联过程中读到的呼号也会标出，即使天线朝向别处、你只能听到其中一方。这样你就可以转动天线，尝试与其中一方通联。在 HF 上，正在应答另一电台的呼号不会进入 band map。此选项在 **Filtri › Skimmer: anche chi è in QSO**（筛选 › Skimmer：也包括正在通联的电台）中（第 11 章）。呼叫 CQ 的电台带**实心**菱形和«CQ»字样；正在通联的电台带**空心**菱形和«in QSO»（通联中）字样（并不总能知道两者中谁在发射：«IK1ABC 599012» 是由 IK1ABC 的对方发出的）。每个呼号都会经过**验证**：如果是已知呼号（MASTER.SCP、网格坐标数据库、日志、band map、ON4KST 聊天），立即进入；如果是未知呼号，只有读到过两次或正在呼叫 CQ 时才进入，并带«?»，直到相隔一分钟以上再次听到它为止。同一频率上对已验证电台的错误抄收会被丢弃。紧接着发送的网格坐标放在旁边（SKM JN45）。skimmer 的 spot 在呼号前有一个**浅蓝色菱形**（实心或空心），右侧有«SKM»和速度；在全景显示中标签带虚线框，侧边列中标为 SKM。频率是载波的真实频率（含变频器）。以 **/B** 结尾的呼号是**信标**，信标频段（144,400–144,500、432,400–432,490、1296,800–1296,994 MHz）中的所有解码也都是：以**琥珀色**斜体显示，并带«beacon»字样；它们既不是新的也不是乘数，Ctrl+上/下会跳过它们，单击只让电台过去收听，不会把呼号填入输入栏。来自集群的信标也是如此：根据 /B、频段或评论中的«beacon»一词识别。如果它处于关闭状态，当频谱上出现 CW 信号时会**自动开启**（设置中的 **CW Skimmer 自动开启**）；若手动关闭，则直到下次启动前保持关闭。全景显示栏中的 **Skimmer CW**（CW 解码器）框用于开启或关闭（旁边显示：打开的通道数和找到的呼号数）；在 **Impostazioni › Radio, keyer e audio… › Panadapter**（设置 › 电台、电键器和音频… › 全景显示）中还有**通道**数和**最小 SNR**（默认 10 dB，在约 100 Hz 的通道内测量）。在 500 Hz 带宽内高出噪声约 6 dB 的信号可以很好地解码；更弱时，或在强 QSB 和不规则手键时，可能丢失或弄错字符：band map 中带«?»的呼号可能有误（它不在 MASTER.SCP 中，但有相似的呼号）。

**SSB 语音。** 在有 SSB 的竞赛中打开全景显示时，程序会从频谱识别出哪里有人讲话（不收听语音），并在频段图的该频率上放置 **SSB?**。如果占用宽度达到 1500 Hz，该频率即归为 SSB：标记变为 **SSB**，旁边标出宽度，并在频谱上显示占用的区段。单击（或 Ctrl+Up/Down）即可将电台调到那里，字段中不填写任何内容。标记不表明是谁。如果它距离一个以 S&P 通联过、且不到半小时前出现过的电台不超过 500 Hz，则变为灰色，显示«forse IK2ABC»（可能是 IK2ABC）：Ctrl+Up/Down 会跳过它，单击仍可前往，因为可能是另一个电台。灰色显示可在 **Filtri**（筛选）菜单中关闭。最后一次语音 20 秒后消失，有人再次讲话时重新出现。可在 **筛选 › 标记全景显示上看到的语音 (SSB?)** 中关闭；秒数在 **设置 › 网络… › 频段图** 中修改。需要信号高出噪声约 6–10 dB，且频谱宽度至少 12 kHz；频率误差约在 100–200 Hz 以内。也可从 VHF 模块的全景显示使用。

**RTTY 解码器（skimmer）。** 使用同样的四种信号源，在包含 RTTY 的竞赛中，它会找出间隔 170 Hz 的音调对，并以 45.45 Bd 同时解码最多 8 个电台。呼号按与 CW skimmer 相同的规则进入 band map，备注为«RTTY»。spot 的频率是 **mark** 的频率：无论是 FSK 还是 LSB 上的 AFSK，单击后电台都会调到正确的位置。它用 **Skimmer RTTY**（RTTY 解码器）框单独开启或关闭，该框位于全景显示栏和设置中。

**Kenwood 和 Yaesu 的电台频谱。** 来源选择«Spettro della radio»（电台频谱）时，这些机型的频谱示波器也能显示在全景显示中。CAT 照常工作。

- **Kenwood TS-890S 和 TS-990S 经网络**：只需 LAN 连接。这是最快的方式。
- **Kenwood TS-890S 和 TS-990S 经 USB**：需要共用端口（内部桥接），电台和设置中都要设为 115200 波特。TS-890S 每秒大约只送一行：用来观察波段没问题，但不适合 skimmer。电台上的频谱必须处于开启状态；在 TS-890S 上请关闭 EXPAND。
- **Yaesu FT-710**：频谱从同一根 USB 线输出，但需要 FTDI 的 **D2XX** 和 **LibFT4222** 库。请从 FTDI 网站下载（YA-CONTEST 不附带），并把所在文件夹填入 **Yaesu FT-710: librerie FTDI**（Yaesu FT-710：FTDI 库）。在电台上把 **SCU-LAN10** 设为 ON（OPERATION SETTING › GENERAL），关机再开机，然后拔下并重新插上 USB 线。每秒大约收到 11 行。
- **Yaesu FTDX10 和 FTDX101**：USB 线上不输出频谱。需要接在后面板 ACC 插座上的适配器，例如 MM5AGM 的 Yaesu_ACC_Spectrum 项目中的那种。在 **Yaesu: porta dell'adattatore**（Yaesu：适配器端口）中选择它的端口：它与 CAT 的端口不同。每秒收到 25 行；FTDX101 显示的是 Main 接收机。
- **Yaesu FTX-1 和 FT-991**、**Kenwood TS-590**：不向电脑发送频谱。不支持网络盒 SCU-LAN10。

> ⚠ 注意: 这些信号源只用模拟电台试验过，Yaesu 的还用真实电台的录制数据试验过，尚未在实际连接的电台上试验。请检查频率已知的信号是否显示在正确位置。

**利用频谱示波器的 CW 解码器（测试版）。** 适用于能显示频谱但无法让你收听该频谱的电台，例如 IC-7300。不需要 SDR，它从频谱示波器的数据行中读出 CW：经 USB 输出示波器数据的 Icom（IC-7300、IC-7300MK2、IC-705、IC-7610、IC-7760、IC-7850/7851、IC-9700、IC-905、IC-R8600）、联网的 Icom、IP-TRX-CTRL，或上面列出的 Kenwood 和 Yaesu 电台。来源选择«Spettro della radio»（电台频谱）：当频谱宽于 3 kHz 时解码器会自行开启，可用 **Skimmer CW dallo scopio (beta)**（利用频谱示波器的 CW 解码器（测试版））框将其关闭。Icom 经 USB 使用时，需要共用端口（内部桥接）、115200 波特，并在电台上把 **CI-V USB Port** 设为«Unlink from [REMOTE]»。使用 DeepCW 时，可读的最高速度约为每秒每一行对应每分钟一个词（25 行时约每分钟 25 个词）；使用经典解码器（Windows 7 上唯一可用的解码器）时约为其一半。框旁边显示每秒收到的行数和最高速度。

**SDR sulla presa IF della radio**（电台 IF 输出上的 SDR）。有些电台带有供 SDR 使用的 IF 输出：Elecraft K3 在 8215 kHz。信号源选择 SDRplay 或 ExtIO，勾选 **SDR sulla presa IF della radio**（电台 IF 输出上的 SDR），并在 **IF della radio (kHz)**（电台的 IF，kHz）中填入频率。即使你 QSY，SDR 也停在 IF 上不动：真实频率由程序计算。在频谱上单击会让电台移动正确的差值，skimmer 的 spot 带有各电台的真实发射频率。

- **Verso dello spettro sulla IF**（IF 上的频谱方向）：如果比电台频率高的电台显示在下方，请选择相反的方向；
- **Tara qui**（在此校准）：电台会随模式和滤波器把 IF 稍微移动一点。把一个强电台调准（SSB 和 RTTY 中用载波，调到零拍），然后按全景显示栏中的 **Tara qui**：程序测量差值，并为该模式保存。修正值也可以在设置中手动填写。

**Icom 的 12 kHz IF（测试版）。** IC-7300、IC-7300MK2、IC-705 和 IC-9700 可以在 USB 线上输出 12 kHz 的 IF 来代替音频。使用信号源«IF 12 kHz di una Icom sul cavo USB»（USB 线上 Icom 的 12 kHz IF）时，可以看到并解码电台周围约 10 kHz。这个输出位于滤波器之后，而 CW 下滤波器很窄：因此电台以 **AM** 接收，每次发送消息时回到 **CW**，之后再回到 AM。所以消息开始时会略有延迟。CW 从电脑的耳机收听，而不是从电台。离开 CW 或关闭全景显示后，电台恢复原状。

**IF 随模式自动开关。** 切换到 CW 时，程序先从电台读取 USB 输出是否已经是 IF，只在需要时才更改。离开 CW 时，它把输出恢复为音频（AF），并确认电台确实已执行。回到 CW 时 IF 会自动重新开启。如果程序异常关闭而电台停留在 AM，下次启动时会把它恢复到 CW 并给出提示。启用 **Icom IF 12 kHz: anche in RTTY (beta)** 后，以上各项同样适用于 RTTY。

**异频时谁在呼叫你。** 在 HF 的 RUN 状态下打开异频时，全景仪的 **Elenco** 栏显示谁在呼叫你：呼号、频率和强度。系数台和新台排在前面；已通联的以灰色排在最后。单击即可在那里收听，呼号填入输入框；发射频率不变。必须打开 skimmer。

**电台的音频。** 只显示滤波器的约 3 kHz。当其他信号源全都没有时，它是备用方式；此时由音频 skimmer 工作（第 7 章）。

**如果所选的信号源不存在或停止**，全景显示会自行切换到备用方式。当信号源恢复时，程序会发出提示并停止全景显示：方便时按栏中的 **Riapri con…**（重新打开，使用…）。

> ⚠ 注意: IF 输出和 12 kHz IF 仅用模拟的信号和电台测试过。第一次试用时，请确认一个频率已知的电台出现在正确的位置。

关闭窗口时，如果 CW 不需要，SDR 会关闭。

### IC-7610：用于全景显示和解码器的 USB 3 端口 I/Q

IC-7610 背面有一个 **USB 3** 接口，输出接收机的 I/Q：每秒 1,92 百万个采样，即电台频率两侧约 **±960 kHz**。YA-CONTEST 可以用它代替 SDRplay 作为**全景显示**以及 **CW 和 RTTY 解码器**的信号源：同样的频谱、瀑布图、spot 标签，点击 = QSY，右键 = split，缩放。在 HF 上几乎可以看到整个波段；在 VHF 上，电台工作在变频器的中频时，借助电台的变频器设置（**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**，设置 › 电台、电键器和音频… › 变频器 › 各波段设置表…），刻度显示真实频率（144 MHz，而不是 28 MHz）。使用 IC-7610 时，解码器的工作范围为电台频率两侧约 ±200 kHz（供解码器使用的 I/Q 降为 480 kS/s，以免加重电脑负担）。diversity 中的 CW 通道仍只属于 SDRplay。

**需要什么。**

- **FTDI 的 D3XX 驱动程序**（IC-7610 的 USB 3 接口是一颗 FTDI FT60x 芯片，«IC-7610 SuperSpeed-FIFO Bridge»，USB 0c26:0029）。由用户从 FTDI 网站（«D3XX drivers» 页面）自行安装：Windows 上为 FTD3XX.dll，Linux 上为 libftd3xx.so，macOS 上为 libftd3xx.dylib。**它不包含在 YA-CONTEST 中**，程序只在其存在时才加载；没有它时，IC-7610 全景显示会提示缺少，程序其余部分照常工作。Icom 也在其用于 HDSDR 的 I/Q 软件包中分发该驱动（需以已安装的版本核实）。
- 一根**好的 USB 3 线缆**，**直接**连到电脑，不经集线器。如果设备过一会儿消失，请重新插拔线缆，或关闭再打开电台。
- 电台的 CAT 照常连接（USB 2、LAN 或 COM）：频谱中心是通过 CAT 读取的频率。
- 不得有其他程序（HDSDR 或类似程序）同时占用 I/Q 端口。

**设置**（**Impostazioni › Radio, keyer e audio… › Panadapter**）：

- **Sorgente I/Q**（I/Q 信号源）：选择 **IC-7610 (USB 3 I/Q)**；
- **IC-7610: libreria D3XX**（IC-7610：D3XX 库）：留空 = 在标准路径中查找该库；否则填写文件（例如 `C:\Program Files\FTDI\FTD3XX.dll`、`/usr/local/lib/libftd3xx.so`）或包含它的文件夹。旁边会显示是否找到了该库；
- **IC-7610: spostamento del centro (Hz)**（IC-7610：中心偏移）和 **IC-7610: spettro invertito**（IC-7610：频谱反转）：见下文。

打开全景显示时，YA-CONTEST 打开 USB 3 接口，开启电台的 I/Q 输出（CI-V 命令 1A 0B 01），并在关闭时总是将其关闭（1A 0B 00），退出程序时也是如此。如果没有电台或线缆脱落，全景显示会提示并每 3 秒自动重试。电台改变频率时，频谱中心随之移动，瀑布图横向滑动而不是重新开始。

**首次接电台试用时需核实。** 有两件事在没有 IC-7610 的情况下无法测试：

1. **中心在哪里。** YA-CONTEST 把通过 CAT 读取的电台频率（VFO MAIN）当作 I/Q 的中心。调谐一个已知信号（信标、校准器载波、零差拍的 CW 电台），看电台的橙色线是否落在信号上。如果信号偏移了一个固定量，把差值填入 **spostamento del centro (Hz)**（I/Q 中心高于电台频率时为正）。还要检查 I/Q 跟随的是 MAIN 还是 SUB 接收机，以及电台显示的频率（例如在 CW 或使用 RIT 时）；如果跟随 SUB，请把工作频率放在 MAIN 上。
2. **频谱反转。** 把电台频率调高几 kHz：频谱上的信号应向左移动。或者把电台调到已知信号下方几 kHz：信号应出现在橙色线右侧。如果相反，请勾选 **spettro invertito**。

**Linux：USB 设备的权限。** 没有权限时 IC-7610 会出现但无法打开（全景显示会提示）。以管理员身份创建文件 `/etc/udev/rules.d/60-ic7610.rules`，写一行只给你的用户所在组访问权限，而不是给所有人（不要用 `0666`）：

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

然后运行 `sudo udevadm control --reload-rules && sudo udevadm trigger`，检查你是否在该组中（`groups`；如果不在：`sudo usermod -aG plugdev $USER` 并重新登录），再重新插上线缆。也可以不用 `plugdev`，而用一个只有你的用户所属的专用组。

> ℹ 提示: USB 3 接口的协议（CI-V 命令走管道 0x02，应答走 0x82，16 位 I/Q 走 0x84）来自 Christoph Berg DF7CB 的 ic7610ftdi 的文档（MIT 许可证）。在环境变量中设置 YA_FAKE_IC7610=1 时，IC-7610 全景显示使用模拟电台，以便在没有电台的情况下试用界面。

### 变频器（Transverter）

在 **Impostazioni › Radio, keyer e audio… › Transverter**（设置 › 电台、电键器和音频… › 变频器） 中：

- **Tabella per banda…**（各波段设置表…）：指定电台在哪些波段经变频器工作，以及使用哪个本振（见下文）。电台工作在中频（例如 28 MHz），变频器转换到波段（例如 116 MHz 本振得到 144 MHz）。程序显示、记录并向集群发送真实频率；当你改变频率（频段图、呼号栏、宏）时，电台收到正确的中频。
- **SDR sulla IF della radio**（电台中频上的 SDR）（默认开启）：接在电台变频器中频上的 SDR 做同样的减法，RF − 本振：144.350 MHz、本振 116 MHz 时 SDR 调到 28.350 MHz，而不是 144.350。
- **Sull'SDR**（在 SDR 上）：在自己的变频器后面接收的 SDR（优先于上面的复选框）。
- **Oscillatore sopra**（本振在上）：用于真实频率为本振减中频的变频器。在各波段设置表中对应 **sopra**（高本振）复选框。

### 各波段设置表：变频器、功放和 PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**（设置 › 电台、电键器和音频… › 变频器 › 各波段设置表…）中每个波段一行。更换波段时自动使用对应的一行。未作改动的波段照常工作：电台直接使用，功放和 PTT 时间均为常规设置。

| 列 | 作用 |
|---|---|
| Radio（电台） | 直接使用，或经变频器 |
| Oscillatore (MHz)（本振） | 该波段变频器的本振（例如从 28 MHz 到 144 MHz 为 116） |
| sopra（高本振） | 本振在上：真实频率为本振减中频 |
| ampli（功放） | 取消勾选 = 在该波段功放不工作 |
| W max（最大 W） | 电台的最大功率：当你从程序或电台面板切换到该波段时，以及在连接时给出提醒。程序不调节功率 |
| ritardo PTT (ms), coda PTT (ms)（PTT 延迟、PTT 拖尾） | 留空 = 使用常规值 |
| preampl. sul palo（桅顶前放） | 在信号发出前，PTT 至少保持按下 **Ritardo minimo col preamplificatore**（使用前置放大器时的最小延迟）所设的时间 |

**Ritardo minimo col preamplificatore**（使用前置放大器时的最小延迟）位于同一窗口的上方：默认 200 ms，范围 50 到 1000。适用于 CW、语音、RTTY 和数字模式。如果使用该本振时电台需要转到一个不可能的频率，程序会给出提示，不发射，也不作任何更改：频率、模式和呼号保持原样。对 spot、约定（sked）和«Da finire»（待完成）的 QSO 也同样适用。

**中频相同的两个波段**（例如 432 使用 404 本振，1296 使用 1268 本振，两者都从 28 MHz 变频）：从一个波段切换到另一个时，电台保持不动，但功放和 SO2R 设备跟随真实波段。如果功放需要进入 STBY，由 SO2R 设备控制的天线和变频器只在得到确认后才切换。如果没有得到确认，会显示«L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere»（功放未确认 STBY：天线和变频器 (SO2R) 仍在原波段。请勿发射）。

### 信标

在 **Impostazioni › Radio, keyer e audio…**（设置 › 电台、电键器和音频…） 中，**Beacon** 复选框（默认开启）禁止在信标频段内发射：144.400–144.500、432.400–432.490 和 1296.800–1296.994 MHz（真实频率，使用变频器时也一样）。可以去那里收听以检验频率；如果试图发射（宏、CW、语音、TUNE），会出现警告，电台不会进入发射。

### PTT 和延迟

| PTT | 方式 |
|---|---|
| cat | 向电台发送 CAT 命令 |
| dtr / rts | **Porta PTT**（PTT 端口）的线；为空时，若 CW 使用 DTR/RTS 则用 CW 的端口（例如 DTR = CW，RTS = PTT），否则用 CAT 端口 |
| vox | 程序不发送任何命令 |

| 延迟 | 默认 | 作用 |
|---|---|---|
| Ritardo PTT → CW（PTT → CW 延迟） | 50 ms | PTT 与第一个 CW 符号之间的等待（电台和功放继电器） |
| Ritardo PTT → RTTY（PTT → RTTY 延迟） | 150 ms | 第一个字符前的 mark 音调（AFSK）或 PTT 保持在 mark（FSK） |
| Ritardo PTT → voce（PTT → 语音延迟） | 100 ms | 在宏窗口中设置；只计算 PTT 尚未等待的部分 |
| Coda del PTT（PTT 拖尾） | 30 ms | 消息结束后 PTT 保持按下的时间 |

延迟和拖尾可以在 **Tabella per banda…**（各波段设置表…）中按波段更改；有桅顶前置放大器时，延迟不会低于所选的最小值。

**PTT 未释放。** USB 电缆中的射频干扰，或在发射时 CAT 中断，都可能使电台停留在发射状态。如果程序要求返回接收而没有得到确认，频率旁会以红色显示 **«PTT non rilasciato: controlla la radio»**（PTT 未释放：请检查电台），并每秒重复一次该命令，直到电台响应；**Esc** 立即重试。该提示会自动消失。如果经常发生，请在电缆上加装磁环。

**最长发射时间**（默认 120 秒，第 15 章）：如果一条消息或由程序控制的 PTT 在空中停留超过该时间，发射即停止，包括自动 CQ；停止前 10 秒会有提示。每条消息以及每个直接键入的字符都会重新开始计时。话筒和电台的电键不受影响。

**守护进程。** 随程序一起启动第二个 YA-CONTEST 进程，它没有窗口。如果程序在发射时崩溃或被强行关闭，守护进程会立即让电台回到接收；如果程序卡住，则在 5 秒后这样做。接收时它什么也不做，并随程序一起关闭。使用串口且程序完全卡死时，只有在你从任务管理器中关闭程序之后它才能起作用。使用 IP-TRX-CTRL 时由服务器负责。

> ⚠ 注意: 这些保护措施尚未用真实电台测试过，而且如果电台不再响应电脑，它们也无能为力：请把电台或功放的开关放在手边。

### TUNE

**TUNE** 按钮发射载波，持续 **TUNE (secondi)**（TUNE 秒数，默认 5，1 至 60）设定的秒数。再次按 TUNE 或按 Esc 停止。发送消息期间 TUNE 不会启动；在 TUNE 期间按下的 DTR/RTS 方式 CW 宏会在 TUNE 结束后发出。

| 模式 | 发射内容 |
|---|---|
| CW、SSB | 电台切到 CW 并按下电键；使用 audio 电键器时发送 CW 音调的连续音，电台保持 SSB |
| 只有经 CAT 的 CW | 在 RTTY 中以 mark 发固定载波，使用 PTT |
| RTTY | AFSK 时只发 mark 音调；FSK 时 PTT 按下，线保持在 mark |

调谐结束后电台恢复原来的模式。

### 功放

电台窗口的 **Amplificatore**（功放）部分：

| 型号 | 连接 |
|---|---|
| Italab (Silent Remote Control ITB) | COM，115200 |
| ACOM S 系列（500S…2020S） | COM，9600 |
| ACOM 2000A | COM，1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200，或网络 |
| Elecraft KPA500 | COM，38400 |
| Elecraft KPA1500 | COM 38400，或网络 |
| FlexRadio PowerGenius XL | 网络 |

状态显示在底部状态栏：OPER/STBY/TX、波段、功率、驻波比、温度以及可能的故障（带 ⚠，以报警色显示）。**单击**状态：OPER/STBY。**Ctrl+单击**：复位报警。开启 **Banda automatica**（自动波段）时功放跟随电台波段，发射期间不切换。使用 SPE Expert 时，**右键**打开其面板。

**Pannello SPE Expert**（SPE Expert 面板）（Impostazioni › Pannello SPE Expert…，即设置 › SPE Expert 面板…）：OPER、STBY、TUNE、天线、输入、功率 L/M/H、显示屏背光、关机，以及各项仪表：功率、天线驻波比和 ATU 前驻波比、电压、电流、温度。发射时只有 STBY 和背光有效；TUNE 仅限 STBY 时。如果功放没有显示某个按键的效果，程序会提示且不会重发：请查看显示屏。对于 Taurus 1.0K，只有 OPER/STBY、背光和仪表。可用 Amplificatore（功放）部分的 **Pannello SPE Expert**（SPE Expert 面板）将其去掉。

**Accendi…**（开机…）仅通过 USB 电缆从电脑为 Expert 开机，开机前会要求确认。不能经网络，不能用 RS-232，也不适用于 Expert 1K-FA 和 Taurus 1.0K。

> ⚠ 注意: 从电脑开机从未在真实功放上测试过。

> ⚠ 注意: 功放协议是用依据官方文档构建的模拟器测试的，没有在真实功放上测试。详情见 `docs/AMPLIFICATORI.md`、`docs/ITALAB.md`、`docs/ACOM.md`。

#### 功放的波段

功放只在**允许的**波段上工作：型号支持的波段，减去你在 **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli**（设置 › 电台、电键器和音频… › 功放 › 功放排除的波段） 中排除的波段（例如没有天线的 6 m，或你不想在那里用功放的 60 m：在 Italab 上 60 m 经过 40 m 的滤波器，由你决定）。在 **Tabella per banda…**（各波段设置表…）中未勾选 **ampli**（功放）的波段也会被排除。

| 型号 | 支持的波段 |
|---|---|
| ACOM S 系列、KPA500、KPA1500、SPE Expert、Italab | 160–6 m，含 60 m |
| ACOM 2000A | 160–10 m，不含 60 m 和 6 m |
| PowerGenius XL | 160–6 m，不含 60 m |

当电台转到不允许的波段时，按照 **Fuori dalle bande ammesse**（允许波段之外）的设置：

- **STBY automatico**（自动 STBY）（默认）：功放进入 STBY，不经功放发射；不向该波段发送任何波段命令。程序每次发射（CW、RTTY、语音、CW 键盘）之前，都会等待功放确认 STBY：如果一秒内没有确认，就不发射。在允许的波段上，程序也会等待最多一秒，让功放确认波段：如果没有确认，就将功放置于 STBY，仅用电台发射。
- **Blocca la trasmissione del programma**（禁止程序发射）：在你回到允许的波段之前没有 PTT。
- **Solo avviso**（仅警告）。

开启 **Rimetti OPER**（恢复 OPER）后，回到允许的波段时功放会自动回到 OPER，但仅限于 STBY 是由程序设置的、没有报警、且功放已确认正确波段之后。发射期间从不发送波段、STBY 或 OPER 命令。发射期间请求的换波段或 STBY，会在回到接收后立即执行。

竞赛的波段**从不阻止**功放：竞赛之外也可以为奖状通联，包括 WARC 和 60 m。开启 **Avvisa quando la banda non è del contest aperto**（波段不属于已打开的竞赛时警告）时只显示警告。

> ⚠ 注意: 程序只控制经过它的发射。脚踏开关 PTT、VOX 或接在电台上的电键，以及自行跟随电台的功放（CAT、BCD、Flex），都不在控制之内：程序只能把功放置于 STBY。更换波段后，请等到显示 STBY 再按下 PTT。要可靠地阻止需要硬件（例如 KPA500 和 KPA1500 的 INHIBIT 线）。

#### ACOM 2000A：预热、高压和«non risponde»（无响应）

开机时 2000A 的电子管要预热 **2 分半钟**（ACOM 手册第 4.1 节；如果关机后一分钟内再开机则更短）。这段时间功放保持在 STBY，只能用电台本身发射。

- 底部状态栏显示 **RISCALDAMENTO 2:13**（预热）并倒计时。倒计时从功放的«accensione eseguita»（已开机）消息开始，或从程序发出的开机脉冲开始。
- **OPER 保持锁定**，直到功放确认高压：«HV ON» 消息、切换到 OPERATE，或测得高压超过 1000 V。如果倒计时到零仍未确认，状态栏显示 **RISCALDAMENTO: attesa alta tensione**（预热：等待高压），OPER 仍锁定。单击 OPER 会显示原因。
- 如果程序连接的是已开机的 2000A，高压会在几秒内从测量值得到（默认测量值中的«pl»对）。在得到之前，状态栏显示 **HV non confermata**（高压未确认）。
- 关机后（命令或遥控器按钮），显示 **RAFFREDDAMENTO**（冷却）及已过的分钟数：风扇一直运转，直到功放自行关闭。

**Amplificatore non risponde: è acceso?**（功放无响应：是否已开机？）如果功放（ACOM S 或 2000A）5 秒内没有发送任何数据，就会出现此提示。如果程序能为它开机（DTR/RTS 线，默认两条都用），提示中有 **Accendi**（开机）按钮：在端口的 DTR/RTS 线上发送脉冲（2000A 为 3 秒，S 系列为 1 秒）。2000A 的协议没有开机命令：需要一根把 DTR/RTS 接到开机输入的电缆。功放静默期间，**单击功放状态**也会为它开机，而不是切换 OPER/STBY。用命令关机后不会出现提示，但单击开机仍然有效。

**2000A 的错误消息。** 功放以编号（Exx）和参数发送错误。协议和官方手册都没有说明每个编号对应什么文字，因此状态栏显示«Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM»（错误 Exx，参数 yy：消息在 ACOM 遥控器的显示屏上）。真正的文字在显示屏上。下表是 ACOM 2000A 手册（2020 年 7 月）表 8-1 中的消息及其译文和建议的处理方法。V1–V4 警告（撤除激励、激励过大、用户数据丢失、电池警告）已有各自的名称。

| 显示屏上的消息 | 中文 | 处理方法 |
|---|---|---|
| ADC - OVERFLOW | A/D 转换器超量程 | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | 天线控制单元故障 | 检查 INTERFACE 插座与天线单元之间的电缆 |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | 天线继电器在不应闭合（或断开）时闭合（或断开） | CTR |
| ARC FAULT | 放电（打火） | 重试；检查电缆、切换器、天线和接地（触点松动、绝缘） |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | 自动保护：已撤除激励 | 在«REMOVE AND REDUCE DRIVE POWER»之后 10 s 内未撤除激励 |
| BAND SWITCH SYSTEM MALFUNCTION | 波段开关故障 | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | 偏压故障或偏压过低 | SP5; CTR |
| CAT CONNECTION FAULT | CAT 连接故障 | 检查 CAT 电缆以及功放和电台的 CAT 设置 |
| COVER INTERLOCK OPEN | 机盖安全开关断开 | 检查机盖；SP5 |
| DETECTED RF POWER AT WRONG TIME | 在错误时刻出现射频 | 附近发射机感应的功率？CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | 激励频率超出范围 | 检查电台频率；SP5 |
| DRIVE POWER TOO HIGH | 激励过大 | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | 帘栅极 / 屏极电流过大 | RPA |
| FREQUENCY VIOLATION | 不允许的频率 | 该波段需要经销商开通（执照） |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | 前 / 后电子管排风温度过高 | 保持进风口（后部）和出风口（电子管上方）通畅；RPA |
| G1: EXCESSIVE GRID CURRENT | 控制栅极电流过大 | RPA |
| G2: CURRENT TOO HIGH | 帘栅极电流过高 | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | 帘栅极电路故障 | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | 帘栅极电压过高 / 过低 | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | 灯丝电流 / 电压超限 | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | 等待时间开始前灯丝已通电 | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | 高压过高 / 过低 | RETE |
| HV TOO LOW AT POWER ON | 开机时高压过低 | 检查变压器接线（ACOM 手册第 2.3 节）；RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | 应为零时出现帘栅极 / 控制栅极 / 屏极电流 | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | 输入继电器应断开时闭合 | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE 电容故障 | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | 存储数据丢失：检查电池 | ACOM 手册第 8.2 节 |
| LOW BATTERY DATA IS IN DANGER | 电池电量低，数据有风险 | ACOM 手册第 8.2 节 |
| LOW AIRFLOW | 风量不足 | 保持进风口通畅；RPA |
| LOW GAIN | 增益低 | RPA；检查电台输出与功放输入之间的电缆 |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | 微处理器冲突 / QSK 故障 | SP5（QSK 还需 CTR） |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | 电机电压过高 / 过低 | RETE（过低时也检查变压器） |
| REFLECTED POWER TOO HIGH | 反射功率过高 | 检查电缆、切换器、天线和接地；把天线调到驻波最小或使用天调；换一副天线试试；附近发射机感应的射频？ |
| REMOVE AND REDUCE DRIVE POWER | 撤除并减小激励 | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | 应为零时屏极 / 栅极上有射频 | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | 等待结束前帘栅电压已加上 | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | 内部电源超限 | RETE |

缩写：**SP5** = 关闭功放 5 分钟后重试；**RPA** = 减小电台激励并执行 AUTO TUNE；**RETE** = 检查市电电压，以及是否与电压选择器一致；**CTR** = 检查从电台到 KEY-IN 输入的控制电缆。


### 天线旋转器

在 **设置 › 天线旋转器…** 中可设置一到四个旋转器。旧版本中配置的旋转器会自动成为旋转器 1。没有旋转器时，主窗口保持原样。

| 类型 | 连接 |
|---|---|
| 本机上的 YA-ROT | 通过端口 12000 发送 UDP 命令，通过 12001 返回位置（YA-ROT 中必须开启 «PstRotator» 监听） |
| 网络上的 YA-ROT 服务器 | rotctld 协议：第一个旋转器用端口 4533，第二个用 4534…… |
| 远程台站 (IP-TRX-CTRL) | 服务器的旋转器 1–4，或全部同时，使用与电台相同的连接（服务器 0.6.5 或更高版本） |
| Hamlib | 旋转器的 Hamlib 型号和端口 |
| GS-232、SPID、EasyComm、Prosistel、DCU-1 | 串口 |
| PstRotator | UDP 命令（默认 127.0.0.1:12000） |
| N1MM 格式 | UDP，端口 12040 |

**每个旋转器的设置**：名称、颜色（地图上的指针和波瓣）、**适用波段**（全部不勾选 = 所有波段）、波瓣宽度、双向天线、读数校正，以及同时转动时的**偏移**（180 = 天线反向安装）、俯仰（如果旋转器支持）。**缓启缓停**让旋转器平缓启动和停止：先以 50% 速度，再到 75%，然后 100%，到位前按相反顺序减速，每一段的秒数可自行设定。适用于 Yaesu GS-232B 和 rotctld（YA-ROT server）：其他控制器没有速度命令。波瓣用于地图、«fuori dal fascio»（在波束外）提示和自动转动；50 MHz 及以上，当 VHF 模块打开时，以模块中按波段填写的宽度为准。

**面板。** 电台条下方的一行：左侧是所控制的旋转器（**全部** = 当前波段的旋转器；更换波段时恢复为“全部”，任何天线都不转动）、手动输入度数的栏（带俯仰时：`120/35`）、**±°**（两个方向 1、2、5、10 度步进：连续点击会累加）、**→ DX**、**LP**（长路径）、**⟲** 和 **⟳**（自由旋转）和 **STOP**；然后每个旋转器有一个框，显示方位盘、位置、目标，如果有多个旋转器，还有各自的 **→ DX** 和 **STOP**。如果没有旋转器适用于当前波段，面板会提示。可在**选项**选项卡中关闭。使用**自由旋转**时，天线沿该方向转动，直到按 STOP，或到达行程终点或禁区边界；需要能报告位置的旋转器。50 MHz 及以上，当输入的电台在波束外时，STOP 旁会出现提示，或显示 VHF 模块建议的方向：**转动**将天线转到那里。打开选项中的**强风**（默认关闭）后，程序每刻钟从 Open-Meteo 读取风况，超过阈值时建议将天线顺风放置；天线不会自行转动。如果因为你以其他方式转动了天线而使 VHF 模块的轮听停止，会显示**轮听已暂停**以及**继续**和**返回 …°**：天线只在单击时才转动。

| 键 | 作用 |
|---|---|
| Alt+L / Alt+Shift+L | 将本波段的旋转器转向呼号栏中的电台 / 长路径 |
| Ctrl+Shift+B | **停止所有旋转器** |

按 **STOP** 之后，程序只有在看到天线已停住时才显示«fermo»（已停止）。如果 STOP 未送达，程序会在两分钟内反复重发并提示你；如果三次 STOP 之后天线仍在转动，请切断控制器电源。EasyComm I 没有 STOP 命令。

**禁区。** 每行填写一个，以度为单位按顺时针方向书写，可以附上名称：`120-150 tetto del vicino`。同一行中的第二个区间，或名称中含有用连字符相连的两个数字（`casa 12-14`），都会被拒绝。以前的写法，即不带名称并用分号分隔（`300-20; 90-110`），仍然有效。禁区在方位盘和地图上以红色显示（可在**选项**选项卡中去掉），轮听会跳过落在禁区内的站。旋转器不会转到禁区；直接控制时，会选择不穿过禁区的路径；如果没有这样的路径，则不转动，程序会说明是哪个禁区造成的。使用 YA-ROT、PstRotator、N1MM 格式和远程服务器时只检查目标，因为路径由它们决定。

**安全。** 如果旋转器已收到命令而位置在 10 秒内没有变化，或转动超过 120 秒，程序会将其停止并提示（**旋转器卡住**和**最长转动时间**，0 = 关闭检查）。需要能报告位置的旋转器。

安全停止之后，自动转动、月球跟踪和轮听都不再转动该旋转器，直到你第一次手动转动它；按 STOP 是不够的。程序会提醒：«Rotore …: fermato per sicurezza. Prova prima a girarlo a mano»（旋转器 …：为安全起见已停止。请先尝试手动转动）。

如果旋转器根本不动，可能是命令丢失了：程序会先提示并重发两次，然后才将其停止。停止前的总时间保持不变。

> ⚠ 重要: 程序的 STOP 和检查不能代替旋转器的限位开关。

**自动转动**（**选项**选项卡）：可分别为 HF、50 和 70 MHz、144 MHz 及以上在**从不**、**仅在波束外时**和**总是**之间选择。HF 默认为**从不**，之前启用过它的用户在 50 MHz 及以上仍保持启用。当呼号栏中电台的网格坐标已知时（手动输入、来自呼号历史或 KST 聊天），停止输入 1.2 秒后旋转器会转向该电台；差值小于 3° 时不转动。在你呼叫 CQ（RUN）时，它在任何波段都从不自行转动：会显示«fuori dal fascio»（在波束外）以及**转动**（在 HF 上，只有为该波段开启了自动转动时才显示）。在你发射时，包括手动按下 PTT 时，也不会启动。在按 STOP 或发出手动命令（度数、**→ DX**、自由旋转）之后，天线不会再为该电台自行转动，即使你更正它的呼号也不会：面板显示«… è a 45°: fuori dal fascio»（… 位于 45°：在波束外）以及**转动**，自动转动从下一个电台起恢复。对从«Da finire»（待完成）的 QSO 中取回的电台也不会启动。50 MHz 及以上，没有网格坐标时方向仍为未知。在经月面反射的竞赛中，它从不自行转动：这时旋转器面板上有**月球**按钮。单击后天线在方位和俯仰（如果旋转器支持）上跟踪月球，每 2° 移动一次（步进和最小仰角在选项中设置）；月球过低时会等它升起。按 STOP 或对旋转器发出任何其他命令即停止跟踪。名称中带 EME 或 MOON 的竞赛（如 ARRL EME）会显示此按钮。

**行程和 overlap。** 行程的起点和终点默认为 0 到 360°。有些旋转器可以转过一整圈，最多到 450°（例如带 GS-232 的 Yaesu G-450/G-800/G-1000、许多 SPID）：**行程终点**超过 360 时，程序从当前位置走**最短路径**。如果天线在 400°（即 overlap 中的 40°），要求转到 30°，旋转器会转到 390°，而不是倒转 370°；从 350° 转向 10° 时经过正北，停在 370°。适用于 GS-232、SPID、EasyComm 和 Hamlib（请确认该型号接受大于 359° 的值）。**可越过正北（限位在南方）**用于可越过正北的旋转器；它们的 overlap 位于南方，填写在**南方的 overlap** 中（SPID、EasyComm 和 Hamlib；GS-232 不支持）。设置检查向导会询问每个旋转器的行程限位、overlap 和禁区，并有**测试：转动 10°**，只在单击时启动。YA-ROT、PstRotator 和远程服务器自行管理行程。

### SO2R：OTRSP 设备

YA-CONTEST 用 **OTRSP** 协议（K1XM 的 Open Two Radio Switching Protocol）控制 SO2R 切换器：YCCC SO2R Box、SO2RDuino、PIEXX SO2RXlate、SO2R MINI 等。在 **Impostazioni › Radio, keyer e audio › SO2R**（设置 › 电台、电键器和音频 › SO2R）中设置。

| 复选框 | 默认 | 作用 |
|---|---|---|
| Dispositivo（设备） | 无 | OTRSP |
| Porta COM del dispositivo（设备的 COM 端口） | | 切换器的串口（也可以是虚拟串口） |
| Velocità（速率） | 9600 | 按协议为 9600 8N1 |
| Cuffie（耳机） | 只听有焦点的电台 | 单声道（RX1/RX2）、电台 1 在左的立体声（RX1S/RX2S）、反向立体声（RX1R/RX2R） |
| Banda al dispositivo（波段发给设备） | 关 | 每次换波段时发送 BAND1 和 AUX1，带 Yaesu BCD 码（160 m = 1，80 = 2，40 = 3，30 = 4，20 = 5，17 = 6，15 = 7，12 = 8，10 = 9，6 m = 10），供用作波段解码器的辅助输出使用 |

程序做的事：

- 启动时询问名称和固件（**?NAME**、**?FW**）并显示在状态栏；有些设备不回答，命令照样发送。然后发送 **TX1** 以及为有焦点的电台选择的耳机方式。
- 程序**每次发射之前**（CW、RTTY、语音、TUNE）把发射焦点切到要发射的电台（TX1/TX2），并等待继电器 20 ms。**发射期间绝不切换**：命令会被拒绝。
- 耳机按所选方式跟随有焦点的电台。如果设备不支持立体声或反向立体声，就用它支持的方式（协议规定）。
- 如果设备要求中断发射（**$AB** 事件，例如你在 PTT 期间在其面板上换了电台），程序会中断发射。
- PTT 和 CW 可以经同一端口的 RTS（PTT）和 DTR（CW）线：在 **Trasmissione**（发射）选项卡中为 PTT（rts）和 CW（dtr）选择该端口。

**Prova manuale**（手动测试）：**Prova manuale…**（手动测试…）按钮打开一个面板，有 TX1、TX2、RX1、RX2、RX1S、RX2S、RX1R、RX2R、AUX1 输出，以及查询«?»（ping）、?NAME、?FW、?TX 和 ?RX。下方是端口收发内容的记录。它使用已开启的设备，或打开窗口中选择的端口。

> ⚠ 注意: 目前 YA-CONTEST 只控制**一部电台**：焦点总在电台 1，电台 2 只能从手动面板测试。完整的 SO2R 还缺少第二部电台（CAT）、第二个输入行、切换焦点和立体声的按键（如 DXLog 的 Ctrl+Alt）以及两部电台交替 CQ。协议是用模拟设备测试的，没有用真实的切换器测试。

## 11. 集群和报告

在 **Impostazioni › Rete…**（设置 › 网络…）的 **Cluster / RBN / skimmer**（集群 / RBN / Skimmer）部分，从列表中选择一个节点：58 个带 CW/RTTY Skimmer 的公共节点（文件 `data/clusters.csv`），依次为 RBN 服务器、意大利节点、欧洲节点和世界其他地区节点。名称旁注明 Skimmer 类型。也可以选择两个**自定义地址**（host:port）之一。开启 **Connetti all'avvio**（启动时连接）后，程序用你的呼号登录；默认关闭。如果集群 15 分钟没有发送任何内容，程序会自动重新连接，并在底部状态栏中提示。

| 活动 | 推荐节点 |
|---|---|
| CW 竞赛 | 带 CW Skimmer 的就近节点 |
| RTTY 竞赛 | `telnet.reversebeacon.net:7000`，或启用 RTTY 的集群（CC Cluster `SET/SKIMMER`，DXSpider `SET/SKIMMER CW RTTY`） |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

竞赛期间 RBN 报告每分钟达数百条：最好使用在服务器端设置了过滤的就近节点。过滤命令见 `docs/CLUSTER.md`。

### 频段图

**Bandmap e cluster**（频段图和集群）面板显示当前波段的报告，像 QARTest 一样显示在竖直标尺上各自的频率处，数量不限（一条 spot 只在到期时消失，默认为 30 分钟后）：

- **左侧标尺**标有频率；**单击标尺**：电台转到该频率（鼠标下的提示会说明去往何处）；
- **橙色线**：电台的频率；频段图跟随它；
- **«CQ»标记**，带一条虚线（仅 HF）：你刚才呼叫 CQ 的位置；单击即可返回那里并进入 RUN，与 Ctrl+Q 相同；
- **淡色标记«non chiamata»**（未呼叫）：在 S&P 中输入、但在呼叫之前就离开的电台（第 5 章）。不会发送到集群；
- **滚轮**：滚动波段；**Ctrl + 滚轮**或标题中的 **+ / −** 按钮：缩放（选择会保留）；
- 相邻的标签不会重叠：它们下移一行，并用一条短线指向真实频率；
- 在所有自动布局中，频段图都是左侧第一列；
- **Ctrl+A**：显示或隐藏频段图（在大布局中该列关闭，日志变宽）；
- 在 **Impostazioni › Rete…**（设置 › 网络…） 的 **Band map** 部分：**顺序**（从上到下频率递增或递减）和**空闲区段**：勾选后，距离任何报告至少 500 Hz（CW、RTTY、数字模式）或 3.5 kHz（SSB、AM、FM）的波段区域会以所选颜色着色（默认透明绿色，#3338B000）；这两个数值也在那里修改。它们只根据收到的报告计算：没有报告的区段在空中不一定真的空闲。在 VHF 和 UHF 上，信标频段、超出波段的部分（2 m 上为 146 MHz）以及话音模式下 CW 和 EME 的低端部分（144,150 以下）不计入。50 MHz 及以上，在话音模式下，距离取决于频谱上看到的强度：距微弱语音 3 kHz，距极强语音最多 10 kHz。如果自动 CQ 在呼叫频率附近（例如 144,300）启动，会出现警告，但 CQ 仍会发出。在同一部分中可选择 **spot 保留多长时间**，从 5 到 240 分钟：人工发送的 spot（集群和聊天）一个时长，自动 spot（RBN 和 skimmer）一个时长，默认为 30 和 30。同样的时长也适用于全景显示。如果使用 RBN 时频段图太满，请减小第二个数值；

- 颜色与 N1MM 相同：值至少两个不同乘数的为绿色，值一个乘数的为红色，新的为浅蓝色，重复的为灰色并加删除线；规则不允许你联络的电台以浅灰色显示（不加删除线）（从意大利参加 ARRL DX：所有非 W/VE 电台）。它们仍然可见，在为 CQ 寻找空闲频率时算作已占用频率，Ctrl+上/下会跳过它们；每次日志变化时按波段和模式重新计算状态；.系数电台突出显示：呼号带有实心绿色或红色底色。
- **spot 的评论有用**：程序从中读取当前竞赛所需的交换数据，并据此判断该 spot 是否为乘数。它能识别 IOTA 编号（«IOTA EU-123»、«EU123»、«EU-123 Isle of X»）、网格坐标（«JN61FW»；以 «IO91<ES>JN70» 形式出现两个网格时取第二个，即被 spot 电台的）、CQ 分区（«Z14»、«zone 14»、«CQZ 14»）和 ITU 分区（«ITU 28»），以及竞赛列表中的代码（省份、美国州、VE 省份、分部…），条件是评论中只有一个代码或带有关键词（«PROV NA»、«STATE IN»、«DOK P03»）。看起来像代码的常用词（IN、OR、ME、NA、TO…）只在关键词之后才有效。一条 spot 说过的内容会为该电台保留，即使之后来了没有评论的 spot（例如来自 RBN）；评论没有信息时，使用日志、call history、国家/地区（IOTA）和已知网格；
- 在 IOTA 竞赛中，呼号旁显示读到的编号；如果该乘数已在 spot 的模式下联络，但在同一波段的另一模式下尚缺，会显示 **→SSB**（或 **→CW**），spot 到达时底部会出现一条简短消息（«Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»）。适用于所有乘数按模式计算的竞赛；
- 竞赛以外波段的报告不接收；竞赛以外模式的报告不显示（模式取报告中声明的，否则根据频率推断）；
- **只占一个位置**：每个电台在每个波段和模式只保留最后一条 spot；如果两条 spot 相差不超过 1 kHz，以较精确的频率为准。不确定的 spot（«forse …»，即“可能是 …”）没有乘数的实心底色；
- **单击**某条 spot：QSY，呼号填入呼号栏并切换到 S&P，与 N1MM 相同。如果 spot 注明了模式、竞赛只有一种模式，或频率位于波段中模式明确的区段（20 m：14070 以下为 CW，14112 以上为 SSB；144、432 和 1296 MHz：,150 以下为 CW，其上为 SSB），电台也会切换到 **spot 的模式**，但仅限竞赛允许的模式；在不明确的区段模式不变；
- 转到某条 spot、输入频率或更换波段时，**split 和 RIT** 会关闭；转动 VFO 时则保留。如果评论说明了该电台在哪里收听（«UP 2»、«DN 1»、«QSX 14205»），spot 会显示出来，**再次单击同一条 spot 即开启该频率的 split**。不带数字的«UP»在 CW 和数字模式中为 1 kHz，在话音中为 5 kHz；
- **Ctrl+Up / Ctrl+Down**：本波段上一条或下一条报告，跳过重复、«forse …»（可能是 …）的 spot 和被筛选隐藏的报告；
- **右键单击**某条 spot：将其移除，或选择 **… è di…**（… 属于…）为该电台指定正确的国家（第 5 章）；
- **发射期间**（CW、RTTY 或语音消息、CW 键盘、PTT 按下，或电台报告处于 TX，包括使用话筒 PTT 或脚踏开关时），单击报告和标尺、Ctrl+Up/Down、单击全景显示的标签和频谱，以及 VHF 模块请求的 QSY **都不会改变电台频率**：只显示提示«In trasmissione: QSY bloccato»（发射中：QSY 已锁定）。这样，射频输出时误点一下不会改变频率（以及功放或波段解码器的波段）。轮听和自动转动也会停止。如果电台始终显示为正在发射，请关闭 **Trasmissione letta dalla radio**（从电台读取发射状态）（第 15 章）。

**筛选。** band map 标题中的 **Filtri**（筛选）按钮打开一个菜单；所选项在每次启动之间保留，也适用于全景显示的标签（以及 VHF 模块的全景显示）和 Ctrl+Up/Down：

- **在其频率上显示已通联电台**：以 S&P 通联的电台会保留在频段图上您通联它们的位置，保留时间在 **已通联电台保留时间** 中选择（默认 1 小时）。如果集群 spot 显示它们在别处，会立即移动。Run 中的 QSO 不做标记：那里的频率是您自己的；
- **标记全景显示上看到的语音 (SSB?)**：参见全景显示；
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù**（有已通联电台的语音信号：显示为灰色（“可能是…”），按 Ctrl+Up/Down 时跳过）：默认开启；
- **丢弃 FT8 和 FT4 spot**：默认开启，去除某些集群的 FT8 Skimmer 在同一频率上大量发送的 spot。按模式、注释或频率识别。如果您正在使用 FT8 或 FT4，或参加纯数字模式竞赛，则不适用；
- **Nascondi i doppi**（隐藏重复）；
- **Nascondi i già collegati (banda e modo)**（隐藏已联络的，按波段和模式）：包括规则允许再次联络的电台；
- **Solo moltiplicatori**（只显示乘数）；
- **Nascondi oltre 800 km (dai 50 MHz in su)**（隐藏超过 800 km 的电台（50 MHz 及以上））：默认关闭；公里数可在 **Impostazioni › Rete…**（设置 › 网络…）中更改。没有已知网格坐标的电台会保留，在聊天中给你写过消息或与你有约定（sked）的电台也会保留；
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»**（每个电台、波段和模式只占一个位置；跳过“可能是…”的 spot）：默认开启；
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)**（转到 spot 时将电台切换到其模式（CW、SSB、RTTY））：默认开启；
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»**（更换电台时关闭 split 和 RIT，并为“UP”的 spot 建议 split）：默认开启；
- **Skimmer: anche chi è in QSO**（Skimmer：也包括正在通联的电台）：是否也显示本机 skimmer 听到的、正在应答另一电台而没有呼叫 CQ 的电台。可分别选择 **in HF**（HF，默认关闭）和 **dai 50 MHz in su**（50 MHz 及以上，默认开启）；
- **Punti minimi**（最低分数）：只显示至少值这么多分的报告（无法联络的电台会消失）；
- **来源**：集群报告、集群的 RBN 和 skimmer、本机 skimmer、ON4KST 聊天（仅全景显示）；
- **Mostra tutto**（全部显示）取消筛选。
- **有人 spot 我时提醒**：当你在呼叫 CQ、你的呼号出现在集群上时给出提示，频率或呼号有误时尤其提醒。默认开启。如果你所在类别的规则禁止使用集群，请不要使用。

筛选开启时按钮变为粗体，并显示隐藏了多少条报告，例如«Filtri (12)»。灰色的无法联络电台会一直显示，直到被筛选去掉。隐藏的报告在 CQ 空闲频点中**仍算作**占用的频率：隐藏的重复报告不会在空中有人的地方造出空闲频点。

没有集群时，面板显示 «Cluster non collegato: Impostazioni › Rete.»（集群未连接：设置 › 网络）。

**发送 spot。** 宏 `{SPOT}`（默认为 CW F10）为呼号栏中的呼号发送 `DX frequenza nominativo`。**Alt+F3** 作用相同；呼号栏为空时，发送在这里完成的最后一个 QSO，使用**该 QSO** 的频率，前提是不到 10 分钟。**Ctrl+Alt+F3** 报告你自己：在程序知道禁止这样做的竞赛中，会先要求确认（**Manda lo stesso**（仍然发送）或 **Annulla (Esc)**（取消 (Esc)））；在其他竞赛中请自行查阅规则。

### 波段开通情况（来自 spot）

**视图 › 波段开通情况（来自 spot）…** 按本工位的每个 HF 波段和大洲显示最近 10 分钟内从你所在大洲听到多少个不同电台，以及最近 3 小时的变化。达到至少 5 个电台时该波段高亮显示：波段已开通。单击波段即可让电台切换过去。需要连接集群，最好带 RBN。

### 哪里能听到我（RBN）

**视图 › 哪里能听到我（RBN）…** 显示哪些 Skimmer 听到了你的 CQ：按本工位的每个波段和大洲列出最近 15 分钟内的数量、中位信号强度以及最近 3 小时的变化。下方是 Skimmer 列表，信号最强的在前。可用来选择波段和天线，或判断是否值得换频率。Skimmer 只能听到 CW 和 RTTY，并且需要一个发送 RBN spot 的集群节点。

## 12. 多人操作

网络上的多个 YA-CONTEST 副本共享日志，并带有发射互锁。在 **Impostazioni › Rete…**（设置 › 网络…）的 **Multi-operatore (più PC in rete)**（多人操作（网络上的多台电脑））部分设置。

1. 所有工位打开同一个竞赛。
2. 在一个工位上：开启 **Collega più postazioni**（连接多个工位），**Questa postazione**（本工位）= principale（主工位）。
3. 在其他工位上：secondaria（从工位），并填写 **Indirizzo della principale**（主工位地址，例如 192.168.1.10）。
4. 每个工位的 **Nome della postazione**（工位名称）各不相同（例如 RUN1、MULT；为空 = 电脑名）。如果两台电脑名称相同，第二台会被拒绝，并有消息要求更改名称。
5. 所有工位使用相同的 **Porta TCP**（TCP 端口，默认 12070）。**Parola segreta**（口令）由主工位自动生成：其他工位上无需填写。
6. **Trasmettitore**（发射机）：1（run）或 2（mult / TX2）。

**让电脑加入。** 从工位第一次会请求加入：两台电脑的顶部会显示同一个 6 位代码。如果一致，请在主工位上按 **Accetta**（接受）。该电脑会收到口令，并保留在 **PC di fiducia**（受信任的电脑）中（**Impostazioni › Rete…**（设置 › 网络…））：以后会自动加入。按 **Rifiuta**（拒绝）之后，那台电脑不会继续请求：按 **Chiedi di nuovo**（再次请求）可重试。

如果受信任的电脑出示不同的密钥，网络连接会停下来询问：只有在你重新安装过那台电脑，或在上面装了更旧的版本时，才按 **È lo stesso PC**（是同一台电脑）。在主工位上按 **Togli**（移除）会让一台电脑退出并更换口令；其他电脑会自动收到新口令。

版本较旧的电脑不会发出请求：请更新它，或手动把口令抄过去（在主工位上按 **Mostra**（显示）或 **Copia**（复制））。请同时更新所有电脑，绝不要在比赛进行中更新。

每个工位的 QSO 和 QTC 都会进入其他工位的日志；修改和删除也一样。已有内容的日志从第一次同步开始。连接状态显示在底部状态栏。日志旁有 `.multiop.json` 文件，记录共享状态。在使用序号的竞赛中，当你发送交换信息时（语音模式为从呼号移到交换信息时），号码会**向主工位预留**：写入日志的就是这个号码，只要网络正常，两位操作员绝不会发出相同的号码。如果 QSO 未完成，该号码会成为序列中的空号。如果主工位没有回应，会有警告说明正在使用该电脑自己的计数器。

**日志不同。** 如果某个从工位的日志使用另一个呼号（即使日志为空），或其 QSO 与网络上的 QSO 相差超过 3 小时，在你作出选择之前不会交换任何 QSO：**Log nuovo vuoto**（新建空日志；会填入网络上的 QSO，当前日志保留在存档中）、**Unisci**（合并；对所有人来说，两个日志合为一个）或 **Annulla**（取消；该工位保持断开，用顶部横条中的 **Collega**（连接）重试）。在比赛前不久创建的测试日志可能看起来相同：请自行核对。

**各电脑的时间。** 如果某个工位与主工位的时钟相差超过 2 秒，会出现警告。程序不会更改时钟：请在操作系统中同步。

**CLEARLOG 和删除。** 联网时日志只有一份。**CLEARLOG** 只能在主工位执行，它会在创建副本后清空所有工位的日志（第 16 章）。用 Del 删除的 QSO 也会从所有工位消失：如果它是另一个工位做的，询问时会说明是哪个工位。

### 联网工位和消息（Alt+J）

**Visualizza › Postazioni in rete e messaggi…**（视图 › 联网工位和消息…）（**Alt+J** 或 **Alt+I**，也用于关闭）打开一个窗口，显示每个工位在做什么：操作员、波段、频率、模式、RUN 或 S&P、已完成的 QSO、最后一个 QSO 以及它可以使用的波段（**Sue bande**（其波段）列）。你自己的一行高亮显示；黄色圆点表示正在发射的工位。如果另一个工位选择了也属于你的波段，顶部会有一条横条说明：**Va bene così**（这样就行）可将其去掉。不会阻止任何操作。

- **消息。** 在下方输入并按 **Enter**：光标回到呼号栏。**Alt+G** 直接跳到输入处。在 **A:**（发给：）中选择 **tutti**（全部）或单个工位，也可以单击该工位的那一行。星号表示只发给你一人的消息。
- **Passa nominativo**（转交呼号）把呼号栏中的呼号、频率和模式发送给所选工位。对方会看到 **Vai a …**（前往 …）按钮，其频段图上也会出现该 spot。
- 收到消息时窗口会自动出现，光标仍留在呼号栏。如果取消勾选 **Compare da sola quando arriva un messaggio**（收到消息时自动显示），窗口关闭时消息显示在底部状态栏。

消息在程序打开期间一直保留。

### 如果主工位停止工作

如果主工位有应答但不让电脑加入，横条会显示«Non collegato»（未连接）及原因：口令、时钟、名称已被使用、竞赛不同。这种情况下不会出现 **Diventa principale**（改为主工位）：否则就会有两个主工位。

5 秒没有应答后，各从工位顶部会出现横条«Rete caduta dalle …»（网络自 … 起中断）。每个人继续在自己的电脑上记录。

1. 只在**一台电脑**上按 **Diventa principale**（改为主工位）并确认：从那时起，流水号和发射许可由它给出。
2. 同一局域网中的其他工位会自动连接到它，QSO 会合并，没有重复。如果使用 VPN，或防火墙阻止了广播（UDP，端口号与 TCP 端口相同），请在 **Impostazioni › Rete…**（设置 › 网络…）中手动更改 **Indirizzo della principale**（主工位地址）。
3. 原来的主工位恢复后，会询问如何处理：**Diventa secondaria**（改为从工位）或 **Resta principale**（仍为主工位）。

网络中断期间由两个工位都发出过的流水号会被标出（**Vedi**（查看）显示列表），但绝不更改：对方抄收的就是这些号码。网络中断横条可在 **Impostazioni › Rete… › Rete caduta**（设置 › 网络… › 网络中断）中关闭。

### 发射规则

当 **Regole di trasmissione**（发射规则）设为 «Automatica (dal contest e dalla categoria)»（自动（根据竞赛和类别））时，规则来自所打开竞赛的规则和类别（第 4 章）：

| 类别 | 竞赛 | 规则 |
|---|---|---|
| single-op | 全部 | 同一时间一个信号；只有类别有限制时才限制更换波段（例如 EUHFC：每小时更换波段和模式 10 次） |
| MULTI-OP、LIMITED 或 UNLIMITED | 全部 | 每个波段一个信号 |
| MULTI-OP、TWO | CQ WW、CQ WPX、WW Digi、Russian DX、OK-OM DX | 两个信号在不同波段，每台发射机每小时最多换波段 8 次 |
| MULTI-OP、TWO | ARRL DX | 同上，每小时 6 次 |
| MULTI-OP、TWO | IARU HF | 两个信号在不同波段 |
| MULTI-OP、ONE | CQ WW CW 和 SSB、All Asian、ARI DX、Russian DX、SAC | run 加上在另一波段的 mult 工位，后者只限新乘数；每个波段 10 分钟 |
| MULTI-OP、ONE | CQ WW RTTY | run 加上在另一波段的 mult 工位，后者只限新乘数；每台发射机每小时最多换波段 8 次 |
| MULTI-OP | WAE | run 加上在其他波段的多个 mult 工位，后者只限新乘数；每个波段 10 分钟的规则只适用于 run |
| MULTI-OP、ONE | CQ WPX、ARRL DX | 同一时间一个信号，每小时最多换波段 10 次 |
| MULTI-OP、ONE | IARU HF | 同一时间一个信号，每个波段 10 分钟 |
| MULTI-OP、ONE | WW Digi | 同一时间一个信号，每小时最多换波段 8 次 |
| MULTI-OP、ONE | ARRL 10 m | 同一时间一个信号 |

其他竞赛遵循各自的定义。窗口会显示所打开竞赛适用的规则。列表中的其他选项强制使用某一规则。

每次发射之前（宏、语音、TUNE、CW 键盘），工位都会请求许可；如果规则不允许，发射不会开始，底部状态栏会说明原因。在规则要求时，mult 工位只在当前呼号为新乘数时发射。

**禁止发射。** 当规则不允许发射时，日志上方会闪烁一个红色方框，黄色文字为 **TX VIETATO**（禁止发射），并显示原因和剩余时间：«20 m libera alle 18:32 · mancano 4:10»（20 m：18:32 起可用 · 还剩 4:10）、«cambi finiti: libera alle …»（更换次数已用完，恢复可用时间 …）、«stazione mult: solo nuovi moltiplicatori»（Mult 电台：仅限新乘数）、«è la banda della run»（这是 Run 电台的波段），或正在发射的是哪个工位。CW、RTTY、数字模式、语音消息和 TUNE 都会被阻止，即使网络中断也是如此；**话筒不会**：在话音中由你自己决定。在规则禁止时进行的 QSO 保留在日志中，并列入待复查的 QSO（第 5 章）。该方框可在 **Impostazioni › Rete… › TX VIETATO**（设置 › 网络… › 禁止发射）中关闭；阻止功能仍然有效。

**一名操作员，两台电脑和两部电台。** 一部电台发送 QSO 消息时，会停止另一部电台的 CQ，包括自动 CQ；要恢复 CQ，请按 F1。如果另一部电台正在发送 QSO 消息，你的消息会等候，并在它结束后自动发出，最多等 30 秒；**Esc** 可将其取消。此时另一部电台的信号不会触发 **TX VIETATO**（禁止发射）。

**同一波段有多名操作员。** QSO 优先于 CQ。如果另一个工位正在进行 QSO，你的自动 CQ 会停止，发射信息行会说明在等谁（«CQ: aspetto, POSTO2 è in QSO con DL1ABC»，即“CQ：等待中，POSTO2 正在与 DL1ABC 通联”），之后自动恢复。另一工位只要呼号栏中有呼号，其 QSO 就视为正在进行，并在其最后一次发射后再持续 45 秒。没有自动 CQ 时手动按 F1，会立即发出。可在 **Impostazioni › Rete… › CQ automatico e QSO degli altri**（设置 › 网络… › 自动 CQ 与他人的 QSO）中关闭。

**由谁完成该 QSO。** 在呼号栏中输入 **RUN** 或 **MULT**，说明本机是发射机 1 还是 2。只有一台电脑时也可使用，对之后的 QSO 有效，前提是该类别有两个信号。该编号写入 Cabrillo 的最后一列，可在 **Modifica QSO**（修改 QSO）中更正。

> ⚠ 注意: 这些规则来自竞赛定义，而竞赛规则每年都会变化：请在比赛前核对。多人操作只做过模拟测试，没有用两台真实的联网电脑测试过：请在竞赛前先试一试。

### IAC 小组操作：多名操作员，各用自己的呼号

在 IAC 中，每个呼号只能由其持有者使用。一个小组可以用同一份日志操作，在同一台电脑上或在多台联网电脑上：每名操作员有自己的重复、自己的奖励分、自己的分数和自己的 EDI 文件。使用分部呼号（IQ）时，日志仍是单一的，操作员写在操作员一栏中。

**操作员。** 在 **Impostazioni › Operatori, ognuno col suo nominativo…**（设置 › 操作员，各用自己的呼号…）中按 **Aggiungi un operatore**（添加操作员），填写呼号、网格坐标、功率、姓名、电子邮件、PClub（ARI 分部代码，3 个字符），以及必要时的子类别。网格坐标和功率留空时，使用日志持有者的数据。顶部列有开始之前需要了解的规则。如果你更正某个呼号，包括持有者的呼号，它在已完成的 QSO 和待完成的条目中也会更改，本机和其他已连接的工位上都是如此；在那些工位上正用该呼号操作的人会改用正确的呼号。新日志由持有者开始。

**更换操作员。** 单击各栏下方 **Operatore:**（操作员：）旁的呼号，选择现在由谁操作；或输入 **OPON** 并按 Enter。从那时起，消息、QSO 和得分中的呼号、网格坐标和功率都是该操作员的。日志中的 **Operatore**（操作员）列说明每个 QSO 属于谁。重新打开日志时，从之前正在操作的人继续。

**多台联网电脑。** 每个 QSO 都归完成它的人所有。但**操作员的数据不通过网络传送**：呼号、网格坐标和其他数据必须在每台电脑上填写。只有对呼号的更正会传送，而且只传给当时已连接的电脑：对于当时未连接的电脑，请在那台电脑上也更正。如果收到某个操作员的 QSO，而本机上没有该操作员，**Operatore**（操作员）一行会显示 **⚠ NOMINATIVO: da completare**（⚠ 呼号：待补全）：单击它，核对呼号和网格坐标，然后按 **OK**。该操作员的 QSO 不计入其他人；在其网格坐标为空时，公里数按日志持有者的网格坐标计算。如果呼号处显示«?»，请填写是谁完成了这些 QSO。

**从上一份日志复制。** 它只准备一个列表，**不记录 QSO**：规则要求每名操作员真正完成自己的 QSO。

- 列表显示前一名操作员（或你选择的另一名操作员）在该波段和该场次中通联过的电台。
- 单击某个电台，或按 **Alt+D** 选择第一个，会把呼号和待确认的网格坐标填入各栏。频率不变，也不发射任何内容。
- 呼叫该电台并完成 QSO：按 Enter 写入日志，使用它自己的信号报告和时间。然后该电台从列表中消失。

**每名操作员、每个波段一个 EDI。** **File › Prepara i log EDI per l'invio…**（文件 › 准备提交的 EDI 日志…）一次写出全部文件；用 **File di:**（文件属于：）选择查看谁的检查结果。每人提交自己的文件。子类别（NEWBIE、PORTATILE）写入文件的备注。如果你导入某个操作员的 EDI、Cabrillo 或 ADIF 文件，而日志中没有该操作员，他会连同自己的 QSO 一起加入小组；导入前的汇总会说明这一点。之后请在操作员列表中核对他的数据。

**输出什么，使用哪个呼号。** 每个 QSO 只以完成它的人的呼号输出。如果某项服务只接受一个呼号，其他 QSO 不会发送，并有提示说明有多少个。

| 输出 | 发送的 QSO | 呼号 |
|---|---|---|
| LoTW，以及从发送窗口发送的 QRZ | 当前操作员的 QSO；对其他人，请更换操作员后重复 | 当前操作员，使用其 Station Location 和 QRZ 密钥 |
| QRZ，操作过程中 | 持有者的 QSO | 持有者 |
| Club Log | 仅一名操作员的 QSO | **Nominativo del log**（日志呼号）中填写的呼号；如果为空，则为持有者 |
| QLog、ADIF、CSV、QSL 标签 | 全部 | 各用自己的呼号 |
| UDP 发送通道 | 全部；如果该通道有 **nominativo di stazione**（电台呼号），则只发送该呼号的 QSO | 各用自己的呼号 |
| Cabrillo 和汇总 | 当前操作员的 QSO | 当前操作员 |
| EDI | 全部，每名操作员、每个波段一个文件 | 各用自己的呼号 |
| 在线得分 | 当前操作员的得分 | 当前操作员 |
| 复制到电台日志 | 该日志呼号的 QSO | 电台日志的呼号 |

> ℹ 提示: 如果你的呼号带有 /QRP、/P 或 /M，或小组操作时你使用 CW 或数字模式，会出现警告：规则禁止这样做，但程序不会阻止。绝不允许两名操作员同时发射。**Operatore**（操作员）一行可用 **Operatori in gruppo**（小组操作员）关闭（第 15 章）。

## 13. 网络：Club Log、QRZ、QLog、在线得分、WSJT-X

全部在 **Impostazioni › Rete…**（设置 › 网络…）中设置；按 OK 后连接重新建立。

### 其他程序（UDP）

**Messaggi UDP come N1MM**（N1MM 式 UDP 消息）（发往 127.0.0.1:12060）：RadioInfo 和报告，供 HamContestMap、旋转器、统计和**网络波段解码器**等程序使用。QSO 通过发送通道发出。多个目标用空格分隔，例如 `127.0.0.1:12060 192.168.1.255:12060`（第二个是家庭网络的广播地址）。

**RadioInfo** 在每次改变波段、模式、发射状态（TX 开始和结束）、split 或发射频率、Run/S&P 时**立即**发送，频率移动超过 **RadioInfo subito oltre (Hz)**（超过此值立即发送 RadioInfo，Hz）阈值时也立即发送（默认 1000 Hz；小的移动会累加）。频繁的变化，例如快速转动 VFO，会合并处理：每秒最多 5 个数据包，并且总是发送最后的状态。没有变化时也每 10 秒发送一次，与 N1MM 相同。数据包含有 N1MM 文档中的字段：`Freq` 和 `TXFreq` 以**十赫兹**为单位（14025.37 kHz = 1402537）、`Mode`（CW、USB、LSB、RTTY…）、`RadioNr`、`ActiveRadioNr` 和 `FocusRadioNr`（目前为 1）、`IsTransmitting`、`IsRunning`（Run = True，S&P = False）、`IsSplit`、`OpCall`（当班操作员）、`FunctionKeyCaption`（最后使用的 F 键）、`RadioName` 和 `IsConnected`（电台通过 CAT 连接）。

**网络波段解码器。** 读取 N1MM RadioInfo 的波段解码器，例如 HRS（Ham Radio Server）的 **StationLink 8** 和 **GhostBD**，根据 `Freq` 和 `RadioNr` 切换天线和滤波器：在目标中加入波段解码器的地址（或网络广播地址）及其监听端口，通常为 12060。StationLink 中的比例为«Hz per unit = 10»。立即发送时，波段解码器在换波段后马上切换，而不是最多 10 秒之后。

**Vie d'invio dei QSO**（QSO 发送通道）：每个记录的 QSO 都从所有开启的通道发出，数量不限，每个通道有自己的格式、地址和端口（多个目标用 «;» 分隔）：

| 格式 | 用于 | 说明 |
|---|---|---|
| N1MM (XML) | HamAward 的 HamConnect（127.0.0.1:12060）、N1MM 及读取它的程序 | 也发送 QSO 的修改和删除 |
| WSJT-X ADIF | 从 WSJT-X 接收 QSO 的电台日志（例如 2237 上的 Log4OM）、其他日志实例 | 与 WSJT-X 的 «Logged ADIF» 消息相同 |
| ADIF | 通过 UDP 接收 ADIF 格式 QSO 的日志 | 纯 ADIF 文本 |

通道的 **nominativo di stazione**（电台呼号）在该通道上替代你的呼号：用于 HamAward 上需要特殊电台呼号的 Award。而在 IAC 小组操作中，该通道只发送该呼号的 QSO（第 12 章）。默认有两个通道：HamConnect/N1MM 和 2237 上的电台日志（关闭）。

> ⚠ 注意: 不要把通道发往 YA-CONTEST 接收 WSJT-X 数据的同一个端口：同一台机器上的两个程序不能监听同一个端口（多播除外）。YA-CONTEST 自己发出又返回的 QSO 无论如何都会被忽略。

**WSJT-X / JTDX / MSHV / NBMODES**（默认关闭，端口 2237）：解码结果显示在接收文本中，WSJT-X 记录的 QSO 会自动进入日志（«Registrato da …»，即“由 … 记录”）；如果交换信息中没有网格坐标，则使用解码得到的网格坐标；同一 QSO 收到两次时丢弃。只有当电台处于 DATA 或没有 CAT 时，模式才跟随 WSJT-X；在 CW、SSB 和 FM 中保持电台的模式。在没有话音的竞赛中，SSB 时也跟随 WSJT-X。没有 CAT 时，波段由 WSJT-X 给出：28,074 MHz 为 10 米，或者，如果 **Tabella per banda…**（各波段设置表…）中有相应的变频器且竞赛仅限 VHF，则为 144 MHz。如果竞赛不允许该模式，QSO 不会进入日志：它保留在 WSJT-X 的日志中，并有消息说明。如果端口已被其他程序（JTAlert、GridTracker、其他日志软件）占用，请使用 **Indirizzo multicast**（组播地址）224.0.0.1，并在 WSJT-X 中设置相同地址（Settings › Reporting › UDP Server）：这样大家都能收到。只接受在本机上运行的程序；如果你的 WSJT-X 在另一台电脑上，请开启 **Da un altro PC**（来自另一台电脑）。

### 在线得分

在线得分会在竞赛进行期间把你申报的得分发布到实时排行榜上。**默认关闭**：在你开启之前，YA-CONTEST 不会发送任何内容。

**如何开启。** 两种方式任选：

- 仅针对一个竞赛：**Impostazioni › Dati e categoria di questo contest… › Invia il punteggio**（设置 › 本竞赛的数据和类别… › 发送得分），或 **Impostazioni › Rete… › Questo contest**（设置 › 网络… › 本竞赛）；
- 针对所有竞赛：**Impostazioni › Rete… › Tutti i contest**（设置 › 网络… › 所有竞赛）。

新竞赛始终以关闭状态开始，除非你选择了 **Tutti i contest**（所有竞赛）。

**发送什么、发给谁。** 每 **n 分钟**（默认 5，2 至 60）发出一条 XML 消息 `<dynamicresults>`，格式与 N1MM、Win-Test、DXLog 和 QARTest 相同。内容包括：

- 呼号、操作员（仅呼号）和俱乐部；
- 竞赛类别：操作员、辅助（ASSISTED 或 NON-ASSISTED）、波段、功率、模式、发射机、电台、时间和 overlay；
- CQ 和 ITU 分区、分会或省份、DXCC 前缀和网格坐标；
- 每个波段的 QSO、分数和乘数；然后是合计和得分。

日志不会被发送：没有通联过的呼号，没有电子邮件，没有地址。选择服务器：

| 服务器 | 发送方式 | 账户 |
|---|---|---|
| **contestonlinescore.com**（COSB） | POST 到 `https://contestonlinescore.com/post/`，UTF-8 的 XML，HTTP Basic 认证 | 在 contestonlinescore.com/profile 免费注册：**Nominativo COSB**（COSB 呼号）和 **Password COSB**（COSB 密码）。主呼号也可认证该资料中的其他呼号。 |
| **contestscope.com**（ContestScope） | 无需单独发送：ContestScope 显示已到达 COSB 的得分 | 勾选它会开启 COSB。ContestScope 账户只用于个人视图（MY RACE、Cockpit）。 |
| **contest.run**（R4WW 的 Live Score） | POST 到 `http://contest.run`，相同的 XML | 可选。没有 **utente**（用户）和 **password**（密码）时为匿名发送，比赛期间呼号部分隐藏。使用注册用户（免费，必须与竞赛中的呼号一致）时得分受到保护。文档中的地址未加密。 |
| **Altri server**（其他服务器） | 每行一个，相同的 XML（例如 `https://hamscore.com/postxml/`），使用共同的 **Utente**（用户）和 **Password**（密码） | 视服务器而定。 |

有些竞赛在不同服务器上的名称不同，YA-CONTEST 会自动转换。例如 Contest delle Sezioni ARI 会变为 ARI-SEZIONI。IARU R1 VHF 在 COSB 上变为 VHF-REG-1，在 contest.run 上根据类别的波段变为 REG1-50、REG1-145 或 REG1-432-UP。

**错误和重试。** 只有结果变化时，状态栏才显示警告。警告为意大利语：呼号或密码不被接受、竞赛已关闭或无法识别、类别被拒绝、服务器无法访问。没有网络或服务器暂时不可用时，会在 1、2、4… 分钟后重试，但绝不比所选间隔更频繁。不会自行解决的错误（如密码错误或竞赛已关闭）只在下一个间隔重试。只有最新的得分有意义：未发送的中间得分会被丢弃。**Ultimo invio**（上次发送）显示结果，**Invia ora**（立即发送）使用已保存的设置立即发送。

**何时发送。** 得分在比赛期间以及结束后 6 小时内自动发送。如果你之后重新打开日志进行更正，则不再发送任何内容；**Invia ora**（立即发送）仍会发送一次。如果程序不知道竞赛的日期，则始终发送。

> ℹ 提示: 与以前的版本相比，发送已改为 contestonlinescore.com 文档规定的格式：带呼号和密码的原始 XML。以前发送的是一个不带认证的表单字段。如果你曾开启 **Invia il punteggio**（发送得分），该选择会保留并适用于所有竞赛。首次启动时会有警告提醒你输入 COSB 呼号和密码。如果你未曾开启，则保持关闭。

> ⚠ 注意: 有些规则限制 NON-ASSISTED 电台在比赛期间可以查看的内容。例如 ContestScope 会根据申报的类别隐藏各波段的详情。请查阅竞赛规则。

### 备份

**Cartella di copia (anche cloud)**（备份文件夹（也可为云盘））：例如 OneDrive 或 Dropbox 文件夹，或 U 盘。可直接填写，或用 **Sfoglia…**（浏览…）选择。日志每 10 个 QSO 和每 10 分钟复制到一个新文件 `… .copia-data-ora.yalog`；每个日志保留最近 5 个副本。

如果没有设置该文件夹，打开新竞赛时顶部会出现黄色横条建议设置：**Scegli la cartella…**（选择文件夹…）、**Non chiedermelo più**（不再询问）或 **Chiudi**（关闭）（对应 **Senza cartella**（没有文件夹时）框）。如果复制不再成功，例如因为 U 盘被拔出，横条会一直显示原因，直到恢复为止；当前打开的日志不受影响。

### Club Log

开启 **Invia i QSO a Club Log**（将 QSO 发送到 Club Log）后，在 **DXpedition** 竞赛中每个刚记录的 QSO 会发送到 clublog.org；开启 **Anche nei contest**（竞赛中也发送）则在所有竞赛中发送。没有网络时 QSO 留在队列中，网络恢复后发出。如果 Club Log 拒绝某个 QSO，底部状态栏会说明是哪一个以及原因，其他 QSO 继续发送。需要 **E-mail**、**Password**（最好使用 Club Log 的 «Application Password»）、**Nominativo del log**（日志呼号，为空 = 所打开竞赛的呼号）和 **Chiave API**（API 密钥），后者需向 Club Log 帮助台申请。

**File › Invia tutto il log a Club Log**（文件 › 将整个日志发送到 Club Log）以一个文件发送整个日志：用于第一次上传或长时间断网之后。在 IAC 小组操作中，只发送一个呼号的 QSO（第 12 章）。

### QRZ.com

**Cerca i nominativi su QRZ**（在 QRZ 查询呼号）：输入稍作停顿后，呼号栏下方显示姓名、城市、网格坐标、QSL 管理员和 LoTW。完整数据需要 QRZ 的 XML 订阅；没有订阅只有部分数据。**Invia i QSO al logbook QRZ**（将 QSO 发送到 QRZ 日志簿，用于 DXpedition，也可用于竞赛）使用 **Chiave API del logbook**（日志簿 API 密钥），该密钥从 qrz.com 的日志簿设置中复制。在 IAC 小组操作中，只自动发送持有者的 QSO（第 12 章）。

> ℹ 提示: 在禁止使用呼号数据库的竞赛（WRTC）中，部分呼号检查只使用已通联的呼号，N+1 和 QRZ 关闭。

**竞赛结束后的 LoTW 和 QRZ。** **File › Invia i QSO a LoTW e QRZ…**（文件 › 将 QSO 发送到 LoTW 和 QRZ…）把当前日志中尚未发送的 QSO 发送到这两个平台。适用于所有竞赛和电台日志。勾选要发送到哪里，然后按 **Invia**（发送）；每一项下方会显示结果，已发送的内容会在日志中留下标记。在 IAC 小组操作中，只发送当前操作员的 QSO（第 12 章）。

- **LoTW** 通过 ARRL 的 **TQSL** 发送，你必须已安装 TQSL 和自己的证书。请选择 **Station Location**（必须属于日志中使用的呼号）。如果证书设有密码，由 TQSL 询问。
- **QRZ.com** 需要 **Chiave API del logbook**（日志簿 API 密钥），可在 qrz.com 的日志簿设置中找到。QSO 逐个发送，每秒约两个：1000 个 QSO 约需十分钟。**Ferma**（停止）可中断；下次会从上次停下的地方继续。

重复的 QSO 和标为 «Non contare»（不计入）的 QSO 不会发送。发送后修改过的 QSO 会重新列入待发送。**Invia di nuovo anche i QSO già inviati**（已发送的 QSO 也重新发送）会从头开始：QRZ 和 LoTW 能识别重复项。

### QLog

[QLog](https://github.com/foldynl/QLog) 是 OK1MLG 的电台日志簿。开启 **Invia i QSO a QLog**（将 QSO 发送到 QLog）（Impostazioni › Rete › QLog — 设置 › 网络 › QLog）后，每个记录的 QSO 也会进入 QLog 的日志，适用于所有竞赛（重复的不发送）。**File › Invia tutto il log a QLog**（文件 › 将整个日志发送到 QLog）发送整个日志，并跳过 QLog 中已有的 QSO（相同呼号、波段、模式和分钟）：可以重复执行而不会产生重复记录。有两种**方法**：

- **Database (qlog.db)**（数据库）：YA-CONTEST 直接写入 QLog 的文件。**File qlog.db**（qlog.db 文件）留空 = 默认文件：Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`，Linux `~/.local/share/hamradio/QLog/qlog.db`（Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`），macOS `~/Library/Application Support/hamradio/QLog/qlog.db`；**Sfoglia…**（浏览…）选择其他文件。写入前 YA-CONTEST 会检查日志结构的版本（已测试到 45）和所需的列：如果无法识别就不写入，并给出说明。开启 **Copia di sicurezza**（安全副本）时，每个会话第一次写入前会把 qlog.db 复制到原文件旁边（`qlog.db.yacontest-data-ora.bak`，保留最近 5 个）。**Prova**（测试）以只读方式打开文件并显示其结构。
- **UDP (WSJT-X Logged ADIF)**：YA-CONTEST 像 WSJT-X 那样把每个 QSO 发送到 **Indirizzo UDP di QLog**（QLog 的 UDP 地址）（默认 127.0.0.1:2237；在 QLog 中：设置 › WSJT-X）。QLog 打开时这是最安全的方法：QLog 用自己的电台配置自行记录 QSO。如果 YA-CONTEST 也在 2237 端口接收 WSJT-X 的数据，请更改两个端口之一。

传输的内容：呼号、日期和时间、频率、波段、模式和子模式、信号报告、发送和接收的交换信息（STX/SRX 和 STX_STRING/SRX_STRING）、网格坐标和距离（如有）、CONTEST_ID（竞赛的 Cabrillo 名称）、操作员、电台的呼号和网格坐标、DXCC 国家、大洲、CQ 和 ITU 分区（来自 cty.dat）、功率、备注。QLog 中没有对应列的 ADIF 字段（例如 YA-CONTEST 的完整交换信息）放入 QLog 的«fields»字段，并会在其 ADIF 导出中重新输出。

> ⚠ 注意: 使用 Database 方法且 QLog 已打开时，QSO 会立即写入文件，但 QLog 的日志表格不会自动刷新：QLog 在你更换筛选或搜索、在 QLog 中记录 QSO 或重新启动时才重新读取表格。YA-CONTEST 只写入新行，从不改动 QLog 的行：**在 YA-CONTEST 中所做的修改和删除不会传到 QLog**（两种方法都不会）；需要在 QLog 中再做一次。

## 14. 导出和提交日志

**File › Esporta**（文件 › 导出）菜单：

| 菜单项 | 文件 |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log`（DATA = 第一个 QSO 的日期），Cabrillo 3，含竞赛的文件头和类别、申报得分和 QTC。打开的窗口与 **Prepara il Cabrillo per l'invio**（准备提交的 Cabrillo）相同 |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | 每个波段一个文件（REG1TEST），不同波段绝不放在同一文件中：`NOMINATIVO_LOCATORE_DATA_145MHz.edi`、`…_435MHz.edi`、`…_1_3GHz.edi`…，保存在你选择的文件夹中；如果规则要求特定的文件名，则使用该文件名（Romagna：`NOMINATIVO_432F.edi`）；SSB/CW 中每个 QSO 的模式由两个报告推出（2 位 = 话音，3 位 = CW）：1 SSB，2 CW，3 发 SSB 收 CW，4 发 CW 收 SSB。混合 QSO 只需改正收到的报告。以 s、a 或 m 结尾的报告（59s、55a）保持你输入的样子，不改变模式 |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)…（QSL 标签，用于打印的 CSV） | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio…（得分汇总） | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`：按波段的 QSO、分数和乘数，重复，QTC，ODX，总分 |

Cabrillo 的特殊之处（依各竞赛规则）：

- LOCATION：美国和加拿大填州或分部，其他填 «DX»；ARI Sezioni 和 40/80 填 ASC 代码（或 NM）；
- 交换信息中的 RST 仅在竞赛有规定时出现；
- 收到的流水号为 3 位（«7» → «007»）；
- 在有 IOTA 栏的竞赛中，IOTA 编号使用带连字符的格式（EU-031）；
- WRTC、多人双机以及允许 mult 工位的多人单机有发射机列；
- CQ WW RTTY：美国和加拿大以外的电台填 «DX»；IOTA：CATEGORY-DXPEDITION。

**导入。** **File › Importa › Log Cabrillo, ADIF o EDI…**（文件 › 导入 › Cabrillo、ADIF 或 EDI 日志…）首先显示所选全部文件的汇总：呼号、日期、新的和已在日志中的 QSO，以及警告（其他竞赛、其他呼号、超出比赛时间）。按 **Importa**（导入）后，程序在原日志旁保存一份副本，然后添加 QSO，跳过已存在的（相同呼号、波段、模式和分钟；如果文件中同一分钟内有两个而日志中只有一个，则导入另一个）。在 WAE 竞赛中，还会从 Cabrillo（包括 N1MM 的 Cabrillo）导入收到和发出的 **QTC**，已有的不会重复。**File › Importa › Definizione di contest N1MM (.udc)…**（文件 › 导入 › N1MM 竞赛定义 (.udc)…）添加一个竞赛（保存在配置文件夹的 `contest` 中）：请核对分数和乘数，UDC 并不能描述全部规则。**Modifica › Annulla ultima modifica al log**（编辑 › 撤销对日志的最后修改）可将导入内容一次全部撤销，包括 QTC，其他工位上也同样撤销。

**导入 EDI 文件。** 在汇总中，如果某个 QSO 的电台和波段相同，且相差 10 分钟以内，即视为已在日志中（在按模式判断重复的竞赛中，CW 和话音算两个 QSO）。`ERROR` 行不导入。

向主办方提交日志通过其网站或电子邮件进行，使用导出的 Cabrillo（或 EDI）文件。

### 准备提交的 Cabrillo

**File › Prepara il Cabrillo per l'invio…**（文件 › 准备提交的 Cabrillo…）在一个窗口中重新检查日志并准备文件：

- 所选的**类别**和其他可能的类别，以及每个类别的 QSO、分数、乘数和得分，还有会被排除的 QSO 数量；**Passa a questa**（改用此类别）可更换类别；
- **申报得分**：你所在类别的得分，而不是整个日志的得分（例如你参加 20 m 类别，则只计 20 m）；
- **提交地址**和截止日期，截止日期根据规则计算：请在竞赛网站上核对；
- **报告**：缺少的数据（姓名、电子邮件、操作员）、不完整的交换信息、为 00 的分区、超出时间的 QSO、不允许的波段或模式，以及规则检查发现的问题。双击某行：修改该 QSO。

**Salva il Cabrillo…**（保存 Cabrillo…）写出文件；即使仍有未处理的报告也可以保存。**Ricontrolla**（重新检查）重新计算。**Log inviato**（日志已提交）在日志中标记你已提交，再按一次即取消标记；EDI 日志窗口中也有此按钮。

**File › Quale categoria?…**（文件 › 选择哪个类别？…）只显示各类别的比较，比赛期间也可使用。该检查可在那里或在 **Dati e categoria**（数据和类别）中关闭：此时申报得分为整个日志的得分。

**尚未提交的日志。** 启动时，一个窗口会提醒已结束但尚未标记为已提交的比赛日志，并显示截止日期和剩余时间（最多到截止后 7 天）：**Apri il log**（打开日志）、**Log inviato**（日志已提交）或 **Ricordamelo la prossima volta**（下次再提醒我）。可在同一窗口或 **Dati e categoria**（数据和类别）中关闭。

### 准备提交的 EDI 日志

**File › Prepara i log EDI per l'invio…**（文件 › 准备提交的 EDI 日志…）立即为每个已工作的波段在 `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` 中写入一个 EDI 文件（便携版为 `profilo/EDI`；用 **Cambia cartella…**（更改文件夹…）可选择其他文件夹），另加报告 `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`，并像日志审核机器人（IARU/ARI 机器人、VHFcc、UBN 报告）那样检查它们。上方是按波段的汇总：QSO、重复、分数、总分、ODX、组别和类别。下方是提示，按波段排列，错误在前：缺少、无效或只有 4 位的网格坐标；与数据库（呼号历史、MasterVHF、CALL3、vhf.csv：两者都会显示）中的不同，或与同一电台在另一波段给出的不同的网格坐标；与你相同的网格坐标；超出文件所属波段的频率；未标记的重复；超出日期范围或长于竞赛时长的 QSO；缺少、非数字、重复或有缺口的 RST 和序号；与 RST 不符的模式代码；无效呼号；不完整的文件头（PCall、PWWLo、PSect、PBand、RName、RHBBS 中的电子邮件、多人操作的操作员、TName）；重新计算的分数、合计和 ODX；微波波段上不寻常的距离。在欧洲，竞赛期间不更改网格坐标：用另一个网格坐标发送的 QSO，或 PWWLo 不同的不同波段文件，都是错误。单击某条提示会在日志中选中该 QSO（双击日志进行修改）；然后按 **Ricontrolla e riscrivi**（重新检查并重写）。如果尚未选择规则中的组别，窗口会提示，并可通过 **Dati e categoria…**（数据和类别…）选择。**Apri cartella**（打开文件夹）显示可上传到竞赛网站的文件。如果你手动更改过某个 EDI 文件，程序不会自行重写它，而是询问：**Tieni il mio**（保留我的）或 **Riscrivi**（重写）。保留的文件保持原样，即使你之后修改日志；**Ricontrolla e riscrivi**（重新检查并重写）会再次询问。

**提交地址。** 上方显示日志的提交地址、截止日期和规则中的注意事项，并可用 **Apri**（打开）前往网站或电子邮件。程序不会自行提交任何内容。如果各波段的截止日期不同，每个波段旁的 **Entro il**（截止日期）列会显示其日期；上方和启动时的提醒中显示最近的一个。在 IAC 小组操作中，每名操作员、每个波段各有一个文件（第 12 章）。

**组别和电台数据。** 组别在表格中按波段选择。**Stazione per banda…**（各波段电台信息…）保存每个波段的功率、天线、高度和电台，并适用于所有竞赛；留空的栏使用电台的通用数据。如果文件中填写的操作员与实际做 QSO 的人不符，会有一行提示，**Usa chi ha fatto i QSO**（使用实际做 QSO 的操作员）可将其更正；**Elenco della stazione**（电台的名单）恢复为之前的名单。按波段所作的选择只对该日志有效；如果你在 **Dati e categoria**（数据和类别）中更改组别或操作员，则所有波段都使用新的设置。

**计 0 分的 QSO。** 标为«Non contare»（不计入）的 QSO 输出为 `ERROR` 行。在比赛结束后或超出类别 6 小时限制后进行的、没有网格坐标的，或在要求 6 个字符时网格坐标只有 4 个字符的 QSO，保留在文件中但计 0 分，不计入合计。

核查还会指出：从未见过、且与来自同一网格坐标的已知呼号几乎相同的呼号；与某电台惯用网格坐标不同的网格坐标；超过 14 个字符的呼号；超过 75 个字符的行；带重音的字母；文件头中重复或顺序错误的条目。

### 日志统计和核查

**文件 › 日志统计和核查…** 生成可发布的网页：得分、按小时和按波段的 QSO、大洲、乘数、国家，以及一张可缩放的地图，含 DXCC 国家、呼号分区、方格和 IOTA 群组。在交换网格坐标的竞赛中还有距离和最远的 QSO。页面无需互联网即可打开，可原样复制到任何网络空间。

**当前打开的竞赛**：你自己日志的页面。

**日志文件夹**：多个电台的 Cabrillo、EDI 或 `.yalog` 日志，例如比赛组织者收到的日志。程序识别竞赛、重新计算得分，并在对方日志中查找每个 QSO。结果如下：

| 结果 | 含义 |
|---|---|
| 已确认 | 两份日志一致 |
| 无法核实 | 对方未提交日志：QSO 有效 |
| 呼号错误 | 该 QSO 出现在呼号几乎相同的电台日志中：作废 |
| 交换信息错误 | 记录的交换信息与实际发送的不符：作废 |
| 对方日志中没有 | 对方提交了日志，但其中没有该 QSO：作废 |
| 波段不一致 | 双方记录的波段不同：作废 |
| 时间不一致 | 双方时间相差过大：QSO 有效，但给出提示 |
| 不允许 | 超出时间、波段未包含或规则不允许：作废 |

允许的时间偏差和罚分在窗口中设置。RST 不做比对。WAE 的 QTC 行不做交叉核对。排名是程序计算的结果，不是竞赛的官方成绩。

**同一竞赛的 2–4 份日志对比**：一个页面，列出逐小时的得分和 QSO、各波段的 QSO 和乘数、休息时间以及只有一方通联到的电台。对每个电台列出其漏掉的乘数，并附通联到该乘数的电台呼号和时间。也可以用你自己不同年份的日志。页面包含所有对比日志的 QSO：须经日志作者同意才能发布。

在每个电台的地图下方，**回放竞赛** 按发生顺序显示通联；用滑块可跳到指定时间。

在 CW 竞赛中，日志核对还会列出最常抄收错误的字符，例如 5 记成 H：每个电台自己的列在单独的报告里，所有电台的汇总列在首页。

结果写入 `Documenti/YA-CONTEST/statistiche`：`sito` 文件夹用于发布；`rapporti-privati` 文件夹中每个电台有一个列出其错误的文件，**不得公开**：只把各自的文件发给本人。页面中没有姓名、电子邮件、地址或电台的精确网格坐标，只有方格 (JN70)。

如果已下载列表（**设置 › 数据库**），地图上会显示 IOTA 群组：在所选波段已通联的为实心，在其他波段通联过的仅显示轮廓。页面中只包含已通联的群组，不包含整个列表。

不打开窗口、从命令行完成同样的操作：

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

第一条命令只需要 `--statistiche`，第二条需要两份日志；其余可以省略。

## 15. 设置（逐个窗口说明）

### 本工位的波段

在每台电脑上第一次运行时自动打开，绝不在竞赛期间打开；可从 **Impostazioni › Bande di questa postazione…**（设置 › 本工位的波段…）重新打开（也可从 **Aiuto**（帮助）菜单打开）。勾选你在这里可以使用的波段：其他波段会从按钮、spot 提示和表格中消失，但不会被阻止。

- 如果电台转到未选择的波段，程序会跟随、记录，并提示一次，提供 **Aggiungila**（添加该波段）或 **Nascondi**（隐藏）。
- 已在日志中的 QSO 始终显示并计入。
- 如果你不作回答就关闭窗口，则保留所有波段。
- 要始终显示全部波段，请关闭 **Impostazioni › Nascondi le bande che questa postazione non usa**（设置 › 隐藏本工位不使用的波段）。

### 设置检查向导

在全新安装中，首次启动时自动打开；而更新的用户会看到一个只含**新选项**的简短向导，且仅显示一次。竞赛期间不会打开。随时可从 **Aiuto › Verifica guidata delle impostazioni…**（帮助 › 设置检查向导…）重新打开，简短向导则从 **Aiuto › Opzioni nuove di questa versione…**（帮助 › 此版本的新选项…）打开。只显示与你的波段和设备有关的步骤；**Mostra tutto**（全部显示）显示全部 16 步：

| 步骤 | 检查内容 |
|---|---|
| Lingua（语言） | 菜单和窗口的语言 |
| Stazione（电台信息） | 呼号和网格坐标 |
| Bande di questa postazione（本工位的波段） | 你在这台电脑上使用的波段，以及 VHF 模块是否自动打开 |
| Radio（电台） | CAT 连接，带«leggi frequenza e modo»（读取频率和模式）测试（只读取） |
| Trasmissione（发射） | PTT、CW 和 RTTY，带实际发射测试 |
| Audio（音频） | 电台的声卡，带电平测量（仅收听） |
| Messaggi F1–F6（F1–F6 消息） | 前六条消息 |
| Avvisi in gara（比赛中的提醒） | 不允许的模式或波段、比赛结束、已通联的语音信号显示为灰色 |
| Contest VHF（VHF 竞赛） | 网格坐标、未完成的 QSO、CQ 的间隔，以及 VHF 模块的设置向导 |
| Cluster e rete（集群和网络） | 集群、在线得分和其他服务 |
| Rotore e amplificatore（旋转器和功放） | 仅当你从电脑控制它们时：每个旋转器的波段、行程限位、禁区以及 10° 测试 |
| Banche dati e ora（数据库和时间） | cty.dat、MASTER.SCP 和电脑的时钟 |
| Copia di sicurezza（安全副本） | 日志副本的文件夹 |
| Aggiornamenti（更新） | 是否自动查找和安装更新 |
| Funzioni facoltative（可选功能） | 自由输入、空格跳过信号报告、最近 30 秒回放、隐藏远距离 spot：默认全部关闭 |
| Riepilogo（汇总） | 还有哪些需要检查 |

每一步旁边有 ✓（正常）、**!**（需检查）或 **–**（未使用）。**Avanti**（下一步；也可按 Enter）和 **Indietro**（上一步）用于移动；**Salta questo passo**（跳过此步）继续下一步，汇总中会提醒你；**Finisci dopo**（稍后完成；或按 Esc）关闭向导，下次启动时从该处继续；**Non mostrarla più**（不再显示）将其关闭。这些选项就是本章各窗口中的选项：向导打开的是相同的窗口。首次启动时的向导也可从 **Impostazioni › Verifica guidata al primo avvio**（设置 › 首次启动时的设置检查向导）关闭。在简短向导中，**Finisci dopo**（稍后完成）会记住所在的步骤，但不会自动重新打开：可在 **Aiuto**（帮助）中找到它。可从 **Impostazioni › Opzioni nuove dopo un aggiornamento**（设置 › 更新后的新选项）关闭。

> ⚠ 注意: 在 **Trasmissione**（发射）步骤中，TUNE 按钮会真正发射，持续所选的秒数。请先接上假负载，或将功率调到最小，并使用你天线所属波段中的空闲频率。它只在单击或按空格键时启动，按 Enter 绝不会启动；Esc 可停止。在 **Rotore e amplificatore**（旋转器和功放）步骤中，**Prova: gira di 10°**（测试：转动 10°）按钮会真正转动天线，只在单击时启动；**STOP** 可停止。

### Stazione（电台信息）

| 选项 | 作用 |
|---|---|
| Nominativo（呼号） | 你的呼号 |
| Locatore (6 caratteri)（网格坐标，6 个字符） | 用于距离、方位角和 VHF 竞赛 |
| Zona CQ, Zona ITU（CQ 分区、ITU 分区） | 每次修改时根据呼号（cty.dat）得出；只有在另一分区操作时才修改 |
| Sezione / stato (ARRL, RAC…)（分部 / 州） | 美国和加拿大填州或分部；其他一律为 «DX»，自动填写 |
| Provincia（省） | 省的缩写（例如 NA）：ARI DX、40/80、意大利竞赛 |
| Codice ASC Sezione ARI（ARI 分部 ASC 代码） | 例如 C08：用于 ARI Sezioni 和 40/80 的 LOCATION 栏；为空 = 非会员（NM） |
| Club e numero socio（俱乐部和会员号） | 用于俱乐部竞赛（例如 INORC 123、MF 456）；为空 = 流水号 |
| Riferimento IOTA（IOTA 编号） | 仅在从岛屿发射时（例如 EU-031） |
| Potenza (W)（功率） | |
| Antenna（天线） | |

按 OK 后竞赛重新打开，分数重新计算。

### Radio, keyer e audio（电台、电键器和音频）

**Radio (CAT con Hamlib)**（电台（通过 Hamlib 的 CAT））

| 选项 | 默认 | 作用 |
|---|---|---|
| Collegamento（连接） | nessuna radio（无电台） | 第 10 章 |
| Radio（电台） | | Hamlib 列表中的型号 |
| Porta COM del CAT（CAT 的 COM 端口） | | 仅用于 COM/USB 端口 |
| Indirizzo IP della radio（电台 IP 地址） | | 仅用于局域网 |
| Porta di rete（网络端口） | 0 | 0 = 标准（Icom 50001，Kenwood 60000） |
| Utente della radio（电台用户） | | Icom：电台网络菜单中的用户；Kenwood：管理员或 KNS 用户 |
| Password della radio（电台密码） | | |
| Audio dalla rete（网络音频） | 关 | 经 LAN 接收和发射音频 |
| Account Kenwood（Kenwood 账户） | 管理员 | 取消勾选 = KNS 注册用户（TS-990S 只有一个账户） |
| Velocità（速率） | 19200 | CAT 端口的波特率 |
| Porta condivisa (ponte interno)（共用端口（内部桥接）） | 开 | CAT、PTT 和键控在同一端口时必需 |
| Indirizzo rigctld（rigctld 地址） | 127.0.0.1:4532 | |
| Cartella di Hamlib（Hamlib 文件夹） | 空 | 空 = 程序文件夹和标准路径中的 libhamlib |
| DATA significa（DATA 表示） | 根据竞赛 | 电台的 DATA 模式代表什么：根据竞赛、RTTY 或 SSB（第 10 章） |
| Se il CAT cade（CAT 断开时） | 开 | 频率显示为红色，记录第一个 QSO 时确认波段，并将 QSO 标为待复查（第 10 章） |

**Tasto Invio**（Enter 键）（第 5 章）

| 选项 | 默认 | 作用 |
|---|---|---|
| Con Invio（按 Enter 时） | ESM | 与 N1MM 相同的 ESM，或 CT/QARTest 方式 |
| Scrittura libera（自由输入） | 关 | 在呼号栏中以任意顺序输入整个 QSO（第 5 章） |
| Con Spazio（按空格时） | 关 | 空格跳过已填写的信号报告（59、599）；Tab 始终经过所有栏 |
| Run/S&P automatico（自动 Run/S&P） | 开 | F1 进入 RUN，转动 VFO 离开 CQ 频率则切换到 S&P；仅限 HF |
| Cambio di stazione in S&P（S&P 中更换电台） | 开 | 转动 VFO 时，尚未呼叫的呼号会从栏中移除；仅限 HF，CW 和 RTTY 中超过 300 Hz，话音中超过 1 kHz |
| Paese sconosciuto（未知国家） | 开 | cty.dat 不认识该呼号时警告 |
| Con e senza /P（带与不带 /P） | 开 | 该电台已以带或不带 /P、/QRP、/M、/A 的形式在日志中时警告 |
| Manca un pezzo（缺少一项） | 开 | 在 RUN 中使用 ESM 时，在使用网格坐标的竞赛中，Enter 只询问所缺的那一项：LOC? 或 NR? |
| Doppi in RUN（RUN 中的重复） | 开 | 使用 ESM 时，Enter 也通联重复电台；关闭时，发送含«QSO B4»的键（默认 F7） |
| Modo o banda non ammessi（不允许的模式或波段） | 开 | 根据当前波段在各栏下方警告；QSO 仍会记录 |
| Fine della gara（比赛结束） | 开 | 最后 15 分钟倒计时；之后进行的 QSO 计 0 分 |
| QSO a metà in VHF（VHF 未完成的 QSO） | 开 | 50 MHz 及以上，Alt+A 将其放入«Da finire»（待完成）列表 |
| Operatori in gruppo（小组操作员） | 开 | 在 IAC 中，各栏下方的«Operatore»（操作员）一行以及需要重新通联的电台（第 12 章） |
| Locatore mai sentito（从未听到的网格坐标） | 开 | 标记使用建议而未确认的网格坐标的 QSO |
| Locatore e paese（网格坐标与国家） | 开 | 该网格中没有已知的该国电台时警告；经月面反射的竞赛除外 |
| Nominativi in attesa in CW（CW 中等候的呼号） | 关 | 在 RUN 中，有呼号等候时，Enter 用一条消息结束 QSO 并呼叫下一个 |
| QSO incompleto（不完整的 QSO） | 警告 QSO 无效 | 按 Ctrl+Enter 时：询问，或保存并占用号码 |

**Trasmissione**（发射）

| 选项 | 默认 | 作用 |
|---|---|---|
| PTT | cat | cat、dtr、rts、vox |
| Ritardo PTT → CW (ms)（PTT → CW 延迟） | 50 | 0–1000；可在各波段设置表中按波段更改 |
| Ritardo PTT → RTTY (ms)（PTT → RTTY 延迟） | 150 | 0–2000 |
| Coda del PTT (ms)（PTT 拖尾） | 30 | 0–2000；可在各波段设置表中按波段更改 |
| Trasmissione letta dalla radio（从电台读取发射状态） | 开 | 询问电台是否正在发射，包括使用话筒 PTT 或脚踏开关时；如果电台始终显示为正在发射，请关闭 |
| IC-9700: MAIN e SUB（IC-9700：MAIN 和 SUB） | 开 | 日志、号码和旋转器留在 MAIN（第 10 章）；关闭时，它们跟随电台上选中的接收机 |
| Tempo massimo di trasmissione (s)（最长发射时间） | 120 | 0–3600；停止滞留在空中的消息和程序的 PTT。0 = 无限制，低于 15 时按 15 计（第 10 章） |
| Porta PTT (DTR/RTS)（PTT 端口） | 空 | 第 10 章 |
| Manipolazione CW（CW 键控） | none | none、winkeyer、dtr、rts、audio、cat |
| Porta CW / Winkeyer（CW / WinKeyer 端口） | 空 | 空 = 如果 PTT 在另一端口的 DTR/RTS 上则为 PTT 端口（双线接口：DTR = CW，RTS = PTT），否则为 CAT 端口 |
| Velocità CW (WPM)（CW 速度） | 28 | 10–60；之后用 PgUp/PgDn 调整 |
| Peso del CW（CW 权重） | 50 | 25–75 |
| Audio e PTT via TCI（经 TCI 的音频和 PTT） | 关 | SunSDR / ExpertSDR：语音消息、AFSK 和 RTTY 的 TUNE 经 TCI，包括 PTT |
| Indirizzo TCI (host:porta)（TCI 地址） | 127.0.0.1:40001 | |
| TUNE (secondi)（TUNE 秒数） | 5 | 1–60 |
| Numeri tagliati in CW（CW 缩写数字） | solo 5NN | 发出的流水号使用 «solo 5NN»（仅 5NN）、«5NN, 0 → T»、«5NN, 0 → T, 9 → N»（例如 001 → TT1） |
| Trasmissione RTTY（RTTY 发射） | afsk | afsk、fsk-dtr、fsk-rts、fsk-uart |
| Porta FSK（FSK 端口） | 空 | 第 8 章 |
| Tono mark (Hz)（mark 音调） | 2125 | 300–3000 |
| Shift (Hz)（频移） | 170 | 50–1000 |

**Transverter**（变频器）：信标（默认开启）、**Tabella per banda…**（各波段设置表…）按钮（每个波段的变频器、功放、PTT 时间和前置放大器）、电台中频上的 SDR 以及 SDR 的变频器：第 10 章。

**Filtri della radio**（电台滤波器）

| 选项 | 默认 | 作用 |
|---|---|---|
| Filtro per ogni modo（每种模式的滤波器） | 开 | 每次切换模式时，电台改用该模式的滤波器 |
| CW, stretto / largo (Hz)（CW，窄 / 宽） | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz)（RTTY，窄 / 宽） | 250 / 500 | 200–3000，以音调为中心 |
| SSB, stretto / largo (Hz)（SSB，窄 / 宽） | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW**（CW 接收）

| 选项 | 默认 | 作用 |
|---|---|---|
| Decodificatore CW（CW 解码器） | 开 | 从音频输入解码 CW 文本 |
| DeepCW | 可用时开 | 缺少模型或 ONNX Runtime 时为灰色（Windows 7 安装包） |
| Numeri abbreviati（缩写数字） | 开 | 收到的流水号中 N = 9、T = 0、A = 1 |
| Filtro CW della radio (Hz)（电台 CW 滤波器） | 500 | 电台不提供滤波器宽度时使用的宽度：解码器在此范围内搜索，瀑布图显示此范围 |
| Pitch CW (Hz)（CW 音调） | 600 | 电台上设置的 CW 接收音调 |
| Nominativo dal decodificatore（来自解码器的呼号） | 开 | S&P 时识别出的呼号自动填入空的呼号栏；RUN 时仅作提示 |
| Decodifica guidata da MASTER.SCP e call history（由 MASTER.SCP 和 call history 引导的解码） | 开 | 解码器和 skimmer（CW 和 RTTY）的呼号与 MASTER.SCP、call history、日志和 band map 比较；不确定的带 «?»，收到的文本永不改写 |
| Skimmer audio (banda passante del ricevitore)（音频解码器，接收机通带） | 开 | 同时解码电台滤波器内的所有 CW，并放入 band map（SKM） |
| Canali dello skimmer audio（音频解码器通道数） | 8 | 同时解码的信号数（1–16） |
| SNR minimo dello skimmer audio (dB)（音频解码器最小 SNR） | 10 | 4–30；越低 = 弱信号越多，但错误也越多 |

**Audio**（音频）：**Ingresso (dalla radio)**（输入（来自电台））和 **Uscita (verso la radio)**（输出（送往电台）），默认为系统默认声卡。然后是 **SSB 降噪**（RNNoise，默认关闭）、**Uscita per l'ascolto**（收听输出：**电脑的**耳机或扬声器；降噪后的音频只能在那里听到，而不是从电台听到；要使用回放功能必须选定它）、**Miscela**（混合，70 %）和 **Riserva audio**（音频缓冲，30 ms）、**Riascolto degli ultimi 30 secondi**（最近 30 秒回放，默认关闭）以及 **Registratore dei QSO**（QSO 录音器）：第 9 章。

**Schermo**（屏幕）：**Disegno software**（软件绘制）用于旧显卡驱动下出现黑窗口、闪烁或卡死的情况；下次启动后生效。

**Amplificatore**（功放）：Modello（型号）、Porta COM dell'ampli（功放 COM 端口）、Velocità（速率，0 = 该型号标准值）、Indirizzo IP（IP 地址，网络功放；为空 = COM 端口）、Porta di rete（网络端口，0 = 标准）、Banda automatica（自动波段，默认开）、Pannello SPE Expert（SPE Expert 面板，默认开）。

**SO2R (dispositivo OTRSP)**（SO2R，OTRSP 设备）：Dispositivo（设备，默认无）、Porta COM del dispositivo（设备的 COM 端口）、Velocità（速率，9600）、Cuffie（耳机，默认只听有焦点的电台）、Banda al dispositivo（波段发给设备，关）以及 **Prova manuale…**（手动测试…）按钮。详见第 10 章«SO2R：OTRSP 设备»。

**天线旋转器**：独立窗口（**设置 › 天线旋转器…**），有一个“选项”选项卡（自动转动、波束外提示、以红色显示禁区）和四个“旋转器”选项卡（第 10 章）。

### Rete（网络）

| 部分 | 选项 |
|---|---|
| Cluster / RBN / skimmer（集群 / RBN / Skimmer） | Cluster（集群：列表或自定义地址）、Indirizzo tuo n. 1 e n. 2（自定义地址 1 和 2）、Connetti all'avvio（启动时连接） |
| Band map（频段图） | 顺序、空闲区段及其颜色和距离；Tieni gli spot scritti da persone（人工 spot 保留时间，30 分钟）和 Tieni gli spot automatici（自动 spot 保留时间，30 分钟），范围 5 到 240；50 MHz 及以上 CQ 的间隔：与弱语音（3000 Hz）和与极强语音（10000 Hz）；Frequenza di chiamata（呼叫频率：警告，开）；Distanza per «Nascondi oltre… km»（“隐藏超过… km”的距离，800）（第 11 章） |
| Altri programmi（其他程序） | Messaggi UDP come N1MM（与 N1MM 相同的 UDP 消息）、Destinazione（目标）和 RadioInfo subito oltre (Hz)（超过此值立即发送 RadioInfo，Hz）；WSJT-X / JTDX / MSHV / NBMODES、Da un altro PC（来自另一台电脑，关）、Porta UDP（UDP 端口）、Indirizzo multicast（组播地址） |
| Punteggio online（在线得分） | Questo contest（本竞赛）、Tutti i contest（所有竞赛）、Ogni (minuti)（间隔，分钟）、contestonlinescore.com 及 Nominativo 和 Password COSB（COSB 呼号和密码）、contestscope.com、contest.run 及 Utente 和 Password（用户和密码）、Altri server（其他服务器）及 Utente 和 Password、Ultimo invio（上次发送）和 Invia ora（立即发送） |
| Aggiornamento automatico（自动更新） | Cerca da solo le versioni nuove（自动查找新版本）；Versione nuova（新版本：下载并在关闭程序时安装）；Questa installazione（本次安装）：类型、上次检查以及可能需要手动执行的命令（第 2 章） |
| Backup（备份） | Cartella di copia（备份文件夹）；Senza cartella（没有文件夹时：打开新竞赛时建议设置）；Log di una versione più nuova（较新版本的日志：警告，开） |
| Club Log | Invia i QSO（发送 QSO）、Anche nei contest（竞赛中也发送）、E-mail、Password、Nominativo del log（日志呼号）、Chiave API（API 密钥） |
| QRZ.com | Cerca i nominativi（查询呼号）、Utente（用户）、Password、Invia i QSO al logbook（将 QSO 发送到日志簿）、Anche nei contest（竞赛中也发送）、Chiave API del logbook（日志簿 API 密钥） |
| QLog | Invia i QSO a QLog（将 QSO 发送到 QLog）、Metodo（方法：Database 或 UDP）、File qlog.db（qlog.db 文件）和 Sfoglia（浏览）、Copia di sicurezza（安全副本）、Schemi più recenti（更新的结构版本）、Indirizzo UDP di QLog（QLog 的 UDP 地址）、Prova（测试） |
| Multi-operatore（多人操作） | Collega più postazioni（连接多个工位）、Questa postazione（本工位）、Nome（名称）、Indirizzo della principale（主工位地址）、Porta TCP（TCP 端口）、Parola segreta（口令）、PC di fiducia（受信任的电脑）、Regole di trasmissione（发射规则）、Trasmettitore（发射机）；Rete caduta（网络中断：顶部横条，开）；TX VIETATO（禁止发射：日志上方的红色方框，开）；CQ automatico e QSO degli altri（自动 CQ 与他人的 QSO，开） |

含义见第 11、12 和 13 章。

### Macro e messaggi vocali（宏和语音消息）

**Macro CW**（CW 宏）和 **Macro RTTY**（RTTY 宏）部分（各 12 行；RTTY 部分还有 **A capo automatico**（自动换行））以及 **Fonia (SSB)**（话音（SSB））部分，每个部分都另有 **in S&P**（S&P 中）一组（可选：留空 = 与 RUN 相同的消息）：见第 6 和第 9 章。右键单击 F 按钮可只更改一条消息。

### 菜单一览

| 菜单 | 菜单项 |
|---|---|
| File（文件） | 新建竞赛、打开日志、电台日志、打开日志文件夹；**Esporta**（导出：Cabrillo、ADIF、EDI、CSV、QSL 标签、汇总）；**Importa**（导入：Cabrillo、ADIF 或 EDI 日志、N1MM 定义、N1MM 宏）；将 QSO 发送到 LoTW 和 QRZ；将本竞赛复制到电台日志；将整个日志发送到 Club Log；将整个日志发送到 QLog；准备提交的 EDI 日志；准备提交的 Cabrillo；选择哪个类别？；规则检查；退出（Alt+E）；日志统计和核查 |
| Modifica（编辑） | 撤销对日志的最后一次修改（Ctrl+Shift+Z）；修改所选或最后一个 QSO（Ctrl+Shift+S）；删除所选 QSO（Del）；不计入／重新计入所选 QSO（X-QSO）；删除前询问 是／否；将输入的呼号放入等候（Alt+A）；当前 QSO 的备注（Alt+N）；更改接收的信号报告（Alt+V）；更改发出的信号报告（Alt+Shift+V） |
| Visualizza（视图） | 按波段和模式的乘数（Ctrl+M）；活动时间和休息（Ctrl+O）；速率走势（Ctrl+R）；联网工位和消息（Alt+J）；给各工位写消息（Alt+G）；得分（Alt+S）；显示/隐藏 band map（Ctrl+A）；全景显示（SDRplay / IC-7610）；日志在上，频谱在下；打开 VHF 模块；SSB 降噪（Ctrl+Shift+N）；电台滤波器 窄／宽（Ctrl+Shift+F）；VHF 竞赛中的地图 是／否；日志行数（全部、最近 5、10、15、20 行）；面板布局；字体和大小；**Tema**（NBMODES 的六个主题以及 Arancione、Verde 和 Rosso）；波段开通情况（来自 spot）；哪里能听到我（RBN） |
| Impostazioni（设置） | 电台信息；本竞赛的数据和类别；操作员，各用自己的呼号；首次启动时的设置检查向导 是／否；更新后的新选项 是／否；本工位的波段；隐藏本工位不使用的波段 是／否；VHF 竞赛中自动打开 VHF 模块 是／否；电台、电键器和音频；天线旋转器；网络；宏和语音消息（带 `voce` 文件夹按钮）；**Banche dati**（数据库：下载 cty.dat 和 MASTER.SCP、打开 `dati` 文件夹、IOTA 列表：下载页面和文件夹、重新载入数据库） |
| Aiuto（帮助） | 用户手册（Shift+F1；全文搜索 Ctrl+F，下一处 F3）、PDF 手册、快捷键（Alt+H）；设置检查向导；此版本的新选项；本工位的波段；规则变更、立即检查规则；程序更新（立即检查、立即安装、恢复到上一版本、自动检查、关闭时安装、测试版）；诊断文件；关于与致谢；详细记录 |

## 16. 快捷键

| 键 | 作用 |
|---|---|
| Enter | ESM 或 CT 方式记录（第 5 章）；单击日志后回到呼号栏 |
| Ctrl+Enter | 即使某栏未通过检查也记录；交换信息不完整时会询问（第 5 章） |
| Space、Tab | 下一栏，包括信号报告栏；使用自由输入时，在呼号栏中 Space 分隔各项 |
| Shift+Tab | 上一栏 |
| Alt+V / Alt+Shift+V | 跳到收到 / 发出的信号报告，第二位数字已被选中 |
| Ins | 对方呼号 + 交换信息（话音时为 F5 + F2）；呼号栏为空时，重发最后一个 QSO 的交换信息 |
| +（包括数字小键盘） | CT 方式：F3（TU）并记录 |
| F1–F12 | CW/RTTY 宏或语音消息 |
| Esc | 停止发射（包括 TUNE 和语音消息队列），无论焦点在何处 |
| Ctrl+F1 / Ctrl+F2 | 在竞赛的模式中切换到下一个 / 上一个模式（与 QARTest 相同） |
| Alt+F1 / Alt+F2 | 在竞赛和本工位的波段中切换到下一个 / 上一个波段 |
| Alt+F9 / Alt+F10 | CW 速度 −2 / +2 WPM |
| Ctrl+T | tune（仅 CW） |
| Ctrl+Home / Ctrl+End | 日志的第一个 / 最后一个 QSO |
| Alt+E | 退出程序；比赛中、发射时或 QSO 只输入了一半时会先询问（**Chiudi**（关闭）C，**Resta**（留在程序）R） |
| Ctrl+A | 显示或隐藏频段图 / 集群 |
| Ctrl+O | 活动时间和休息（第 5 章） |
| Ctrl+B / Ctrl+Shift+B | 将本波段的旋转器转向该电台 / 停止所有旋转器 |
| Ctrl+Shift+F | 在 CW、RTTY 和 SSB 中切换电台滤波器的窄 / 宽（第 10 章） |
| Ctrl+Shift+N | 开启 / 关闭 SSB 降噪（RNNoise）；只能从连接电脑的耳机中听到（第 9 章） |
| Alt+F3 | 将呼号栏中的呼号报告到集群；呼号栏为空时，以其频率报告最后一个 QSO，前提是不到 10 分钟 |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot：在当前频率报告自己的呼号（在程序知道禁止这样做的竞赛中会要求确认；其他竞赛请自行核对） |
| Alt+T | 发送命令到集群 |
| Alt+N | 当前 QSO 的备注（保留在日志中） |
| Ctrl+Shift+S | 编辑选中的或最后一个 QSO（发送的序号） |
| Alt+R / Alt+S / Alt+Z / Alt+M | 将 Punti（得分） 面板调到前面（速率、汇总、分区、乘数） |
| Ctrl+R | «Andamento del rate»（速率走势）窗口（每小时 QSO、最佳 60/10 分钟、预测、目标） |
| Ctrl+M | 按波段和模式的乘数窗口 |
| Alt+W | 清空输入行 |
| Alt+U | RUN / S&P |
| Ctrl+Q | 返回 CQ 的频率和模式，并进入 RUN |
| Alt+A | 在 RUN 中将输入的呼号放入等候并腾空呼号栏；50 MHz 及以上，如果你已经回复过它，则放入待完成的 QSO |
| Alt+D | 在 IAC 小组操作中，打开 **Copia dal log precedente**（从上一份日志复制）时：将第一个需要重新通联的电台填入各栏（第 12 章） |
| Alt+O / Alt+P / Alt+X | 屏幕上有 VHF 模块的警告时，作用于第一行：前往、回复、改期、重试或在聊天中写消息 / 等待 5 分钟（仅约定） / 关闭 |
| Alt+Y / Alt+Shift+Y | 回放最近接收的 30 秒 / 保存为文件（第 9 章） |
| Alt+J、Alt+I | 多人操作：联网工位和消息，打开和关闭（第 12 章） |
| Alt+G | 多人操作：向所有工位或某一个工位发送消息 |
| Ctrl+Shift+Z | 撤销对日志的最后修改 |
| Ctrl+Z | QTC 会话（WAE 竞赛）：先接收，再发送，然后关闭 |
| Alt+Q | WAE 的 QTC 窗口：接收，或在欧洲以外发送一组 |
| Shift+Alt+Q | 在 CW 或 RTTY 中询问 «QTC?» |
| Ctrl+K、Alt+K | CW 中为 CW 键盘；RTTY 中为自由文本框 |
| Ctrl+Up / Ctrl+Down | 上一条 / 下一条非重复、非不确定且未被筛选隐藏的报告（切换到 S&P；发射期间无效） |
| PgUp / PgDn | CW 速度 ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | 旋转器转向对方电台 |
| Alt+Shift+L | 旋转器，长路径 |
| Del（在日志上） | 经确认后删除所选 QSO |
| Alt+H | 快捷键窗口（也可用 **Aiuto › Tasti rapidi**，即帮助 › 快捷键） |

**Comandi nel campo nominativo**（呼号栏中的命令）（与 QARTest 相同：输入后按 Enter 确认）：

| 命令 | 作用 |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | 切换模式 |
| BM | 显示或隐藏频段图（= Ctrl+A） |
| RPT / NORPT | 自动 CQ 开 / 关：RPT 开启时，在 RUN 中按 F1（或在呼号栏为空时按 Enter）开始 CQ，消息结束后停顿 3 s 自动重复；一旦输入呼号、改变频率、按 Esc、使用其他宏、切换到 S&P、消息未能发出或输入 NORPT 即停止 |
| RPTn | 与 RPT 相同，但停顿 n 秒（例如 RPT5），并作为设置保留 |
| CWABBREV 或 CWA | CW 序号中的缩写数字，每次命令进入下一步：无 → 0 = T → 0 = T 和 9 = N |
| NOCWABBREV 或 NOCWA | CW 序号使用数字（599 仍为 5NN） |
| LEADINGZERO 或 LZ / NOLEADINGZERO 或 NOLZ | CW 序号带或不带前导零（001 / 1） |
| IMPORTCAB | 导入 Cabrillo、ADIF 或 EDI 日志 |
| RUN / MULT | 本机为 RUN（TX1）或 MULT（TX2）；只有一台电脑时，对之后的 QSO 有效，前提是该类别有两个信号 |
| OPON | 更改当前操作员（写入 QSO，包括来自 WSJT-X 的 QSO）；打开另一份日志时恢复为电台的操作员。在 IAC 中选择小组中的操作员，并使用其呼号 |
| CLEARLOG | 输入 CANCELLA 确认后删除日志中的全部 QSO 和 QTC。事先在日志旁创建副本（保留最近 5 个）：如果创建副本失败，则不删除任何内容。多人操作时只能在主工位执行 |
| SAVELOGX | 将日志复制到驱动器 X 的根目录（仅 Windows），例如 SAVELOGE；失败时会提示 |
| 一个数字 | QSY：以 kHz 为单位的频率（或仅当前波段内的 kHz） |

| 鼠标 | 位置 | 作用 |
|---|---|---|
| 单击 / 右键 | 模式按钮 | 下一个模式（HF 上还包括 RTTY） / 所有模式 |
| 右键 | F 按钮 | 打开该键在当前消息组（RUN 或 S&P）中的宏 |
| 单击 | 电台条中的波段 | QSY 到该波段 |
| 单击 / Ctrl+单击 | 功放状态 | OPER/STBY / 复位报警 |
| 右键 | 功放状态（SPE Expert） | Expert 的面板 |
| 双击 | 日志行 | 修改 QSO |
| 单击 / 右键 | «Da finire»（待完成）QSO 中的电台 | 恢复频率、模式和各栏 / 转动天线或将其移除 |
| 单击 / 右键 | 底部状态栏中的«↺ 30 s» | 回放最近 30 秒 / 保存为文件 |
| 单击 | Check partial（部分呼号检查）中的呼号 | 填入呼号栏 |
| 单击 | 报告 | QSY、spot 的模式、呼号、S&P；再次单击带«UP 2»的 spot 即开启 split |
| 单击 | 频段图上的«CQ»标记 | 返回 CQ，与 Ctrl+Q 相同 |
| 单击 / Shift+单击 / 右键 | Testo ricevuto（接收文本） | 呼号 / 交换信息 / 字母 ↔ 数字 |
| Ctrl+单击 | Testo ricevuto（接收文本）中的呼号（CW 和 RTTY） | 放入等候（第 5 章） |
| 右键 | CW 中的接收文本，或 RTTY 中远离单词的位置 | 菜单“清除文本” |
| 右键 | 频段图 | 删除鼠标下的 spot、本波段的 spot 或所有 spot；«… è di…»（… 属于…） |
| 右键 | 日志行 | 修改 QSO |
| Ctrl+右键 | 日志行 | 该 QSO 的菜单：修改、不计入、删除、«… è di…»（… 属于…）、回放；以及显示的行数 |
| 右键 | 日志的空白处 | 显示的行数；针对所选 QSO：修改、不计入、删除、«… è di…»（… 属于…）、回放 |
| 单击 − 和 +，滚轮 | TUNE 旁的 CW 速度 | ±1 WPM |
| 单击、滚轮 | 瀑布图 | 第 7 和第 8 章 |

## 17. 竞赛规则：每月检查和内置竞赛

### 内置竞赛

竞赛定义为 `data/contests/` 中的 435 个 JSON 文件；包含 Cabrillo 代码、模式和规则状态的完整列表见 `docs/CONTEST.md`。每个定义都来自官方规则；标有 «da verificare»（待核实）的（约五十个）须在比赛前与规则核对。允许值列表（省、州、分部、县…）位于 `data/lists/`；可在同一文件夹中添加 N1MM 的 `.sec` 文件和 QARTest 的 `.mlt` 文件。

### 每月检查

每月一次，在启动两分钟后且不打扰操作的情况下，程序下载规则的官方页面（301 个竞赛有网址）并与上次比较。第一次检查只记录初始状态。

- **Aiuto › Controlla adesso i regolamenti**（帮助 › 立即检查规则）：立即检查（几分钟）。
- **Aiuto › Regolamenti cambiati…**（帮助 › 已变更的规则…）：上次检查的日期以及页面发生变化的竞赛；单击某行打开官方页面。请重新核对规则，必要时核对分数和乘数。

如果有规则变化，底部状态栏会显示消息。

## 18. 故障和诊断文件

### 错误

意外错误不会关闭程序：发射停止，显示 **Errore imprevisto**（意外错误）提示及其原因，程序继续运行。

错误写入配置文件夹 `diagnosi` 文件夹中的 `errori.log`（**Aiuto › Apri cartella della diagnosi**，即帮助 › 打开诊断文件夹）。超过 2 MB 时文件改名为 `errori.log.1` 并新建一个。

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…**（帮助 › 创建诊断文件（发送给开发者）…）在你选择的位置保存一个 zip，内含：

- `sistema.txt`：版本、系统、处理器、AVX2、音频、DeepRTTY、DeepCW、竞赛、QSO、数据库、电台；
- `errori.log`（及 `errori.log.1`）, `dettaglio.log`, `dettaglio-vhf.log`；
- `impostazioni-senza-password.json`：去掉密码、密钥、邮箱、用户名和地址后的设置。

不会自动发送任何内容：如有需要，由你自己发送 zip。

### 详细记录

**Aiuto › Registro dettagliato › Acceso** (帮助 › 详细记录 › 开启)会把程序所做的事连同时间与错误写入 `dettaglio.log`（`diagnosi` 文件夹）。默认关闭：请开启它、重现问题，再创建诊断文件。在同一菜单中可选择主题（电台、音频、网络、全景接收、竞赛）并删除记录。

主题 **所有 spot 和频段图** 会记录集群的每一行、被丢弃的 spot 及原因、移动的电台、SSB? 标记和单击。行数很多：不需要时请关闭。

时间为 UTC，相近的相同行只计次数。最多保留 4 个 5 MB 的文件。密码、密钥和电子邮件会移除，网格定位缩短为 6 个字符；呼号和已发送的消息会保留。

如果程序无法打开，请加上 `--verboso` 启动：仅在该次从第一刻起记录一切。VHF 模块写入 `dettaglio-vhf.log`。

### 常见问题

| 问题 | 解决办法 |
|---|---|
| «il PTT non è pronto»（PTT 未就绪） | PTT 端口不存在或电台没有响应：请检查电缆以及 Impostazioni › Radio（设置 › 电台）中的 **PTT**。发送下一条消息时程序会重试 |
| «Hamlib non trovata»（找不到 Hamlib） | Windows：Hamlib 已含在安装包中；Linux：安装 `libhamlib4`；macOS：用 Homebrew 安装 Hamlib；或填写 **Cartella di Hamlib**（Hamlib 文件夹） |
| «La porta del CAT è aperta da Hamlib»（CAT 端口已被 Hamlib 打开） | 开启 **Porta condivisa (ponte interno)**（共用端口（内部桥接））以在同一端口使用 DTR/RTS |
| «CAT perso»（CAT 已断开），频率显示为红色 | 电台没有响应：检查电缆、电源和端口。日志继续工作；记录第一个 QSO 时请确认波段（第 10 章） |
| «PTT non rilasciato: controlla la radio»（PTT 未释放：请检查电台） | 查看电台是否仍在发射，必要时将其关闭；Esc 重试。常见原因是 USB 电缆中的射频干扰（第 10 章） |
| Linux 上串口无法打开 | 将用户加入 `dialout` 组 |
| FSK 方式的 RTTY 不发射 | 检查 FSK 端口和线，或选择 AFSK |
| «WSJT-X non collegato»（WSJT-X 未连接） | 端口 2237 被其他程序占用：使用组播地址 224.0.0.1 |
| CW 解码器不可用 | 音频输入可能被占用：程序会重试 5 次；检查音频 **Ingresso**（输入） |
| 黑窗口、闪烁、卡死 | 在 Radio, keyer e audio（电台、电键器和音频）中开启 **Disegno software**（软件绘制）；或以 `--render=software` 启动（OpenGL 用 `--render=wgl`） |
| 使用解码器 C 时电脑变慢 | 在无 AVX2 且 1–2 个处理器的电脑上会自动启用轻量模式；环境变量 `YA_DEEPRTTY=low` 强制启用，`full` 取消 |
| «Nessuna banca dati»（无数据库） | 将 Master.dta、MASTER.SCP 或呼号历史复制到 `dati` 文件夹，或从菜单下载 MASTER.SCP |
| «Cluster non collegato»（集群未连接） | 选择一个节点并开启 **Connetti all'avvio**（启动时连接）；需要在 Stazione（电台信息）中填写呼号 |

### 无电台测试

环境变量 `YA_RTTY_WAV` 和 `YA_CW_WAV` 设为 WAV 文件路径时，该文件会作为电台音频实时循环播放：用于在没有电台的情况下测试 RTTY 和 CW 解码器。

## 19. 许可证和致谢

YA-CONTEST 是自由软件：GNU General Public License v3.0 或更高版本（文件 `LICENSE`）。不提供任何担保。作者：IC8TEM。

| 部分 | 致谢 |
|---|---|
| RTTY 引擎 | OK2ZAW 的 IonoTTY（GPL-3） |
| 解码器 C | e04 的 DeepRTTY，运行方式与 IonoSpotter 相同 |
| CW 解码器和瀑布图 | IZ0JNY 的 CWKey（GPL-3），与 IC8TEM 共同开发；调色板来自 IC8TEM 的 IP-TRX-CTRL |
| DeepCW | e04 的网络（deepcw-engine，MIT），由 IZ0JNY 移植到 C#，使用 ONNX Runtime（MIT，Microsoft） |
| CAT 和旋转器 | Hamlib（LGPL-2.1） |
| 旋转器和 CALL3 | 思路和驱动来自 IC8TEM 的 YA-ROT |
| Icom 网络连接 | 移植自 wfview（GPL-3），wfview 又基于 kappanhang（HA2NON、ES1AKOS、W6EL） |
| Kenwood 和 Yaesu 频谱示波器 | Kenwood 命令手册；数据格式（仅数据）取自 wfview 和 N0RC 的 n1mm-scope-bridge（GPL-3）、MM5AGM 的 Yaesu_ACC_Spectrum（GPL-3）、open890 以及 G4IVV 的 ts890-n1mm-spectrum（MIT） |
| IP-TRX-CTRL 远程电台站 | 协议、加密、配对、编解码器和 Icom 频谱示波器取自 IC8TEM 的 IP-TRX-CTRL（AGPL-3.0，作者以 GPL-3.0 在 YA-CONTEST 中重新使用） |
| Opus | Concentus（BSD-3-Clause，Logan Stromberg），源自 Xiph.Org 等的 libopus |
| Italab | 来自 IC8TEM 的 PC Controller 1K |
| 致谢 | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| 音频 | miniaudio |
| SSB 降噪 | Jean-Marc Valin、Xiph.Org 和 Mozilla 的 RNNoise 0.1.1（BSD-3-Clause，文件 `RNNOISE-BSD.txt`） |
| 国家/实体 | AD1C 的 cty.dat（country-files.com） |
| CQ 和 ITU 分区 | HB9HIL/hamradio-zones-geojson（MIT） |
| 统计地图 | 海岸线和边界 Natural Earth（公有领域）；地图样式和呼号分区来自 IC8TEM 的 YA-PROP（GPL-3），分区范围取自 Tim Makins EI8IC 的网站 |
| 发送到 QLog | 数据库和 UDP 消息格式取自 OK1MLG 的 QLog 代码（GPL-3） |
| 界面 | Avalonia（MIT）；字体 Inter 和 Roboto Mono（SIL Open Font License） |
| RTTY 思路 | MMTTY（AFC、ATC、瀑布图），G3YYD 的 2Tone（升余弦、单音静音、Repeat Match） |
| 语音消息 | 与 WavPTT 相同 |
| VHF 模块 | ON4KST 聊天和 aircraft scatter 来自 NBMODES-IC8TEM（GPL-3，IC8TEM）；ON4KST 协议格式来自 DO5AMF 的 KST4Contest（GPL-3）；AirScout 的 UDP 格式来自 DL2ALF；从聊天名称识别波段，构想和示例来自 DL2ALF 与 DL8AAU 的 wtKST（GPL-3）；地形 Copernicus DEM（DLR、Airbus、欧盟/ESA） |
| 灵感来源 | QARTest（IK3QAR）、N1MM Logger+、CT（K1EA） |
| 竞赛规则 | 来自主办方的官方规则 |

**Aiuto › Informazioni e crediti**（帮助 › 关于和致谢）在程序内显示版本和致谢。

## 20. VHF 模块：ON4KST 聊天和 aircraft scatter

VHF 模块是第二个程序 **YA-CONTEST-VHF**，用于 VHF/UHF 竞赛期间的第二块屏幕。它与 YA-CONTEST 一起安装（开始菜单中：«YA-CONTEST VHF»），但只有在 YA-CONTEST 已经运行时才会启动：否则给出警告并关闭。一次只能打开一个：再次打开时会有提示告诉你它已经打开。这样主程序保持轻巧。在使用本工位某个波段的 VHF 竞赛中，它会自动打开而不抢占键盘，并随程序一起关闭。在还包含 HF 波段的竞赛中，只有当电台转到其中某个 50 MHz 及以上的波段时才打开。如果你自己关闭了它，在更换竞赛之前不会再出现。也可从 **Visualizza › Apri il modulo VHF**（视图 › 打开 VHF 模块）打开；可在 **Impostazioni › Modulo VHF da solo nei contest VHF**（设置 › VHF 竞赛中自动打开 VHF 模块）中关闭此功能。

> ℹ 提示: 两个程序之间的连接是本地的（127.0.0.1，端口 12071）。在 **Impostazioni › Rete… › Collegamento modulo VHF**（设置 › 网络… › VHF 模块连接）中开启（默认开启）。

### 从 YA-CONTEST 获取的内容

- 你的呼号和网格坐标、竞赛及其波段；
- 日志：已经与谁通联、在哪些波段；
- 电台的波段；
- 你正在呼号栏中输入的呼号：如果它在聊天中，就成为所选电台。

在模块中可以把所选呼号发送给 YA-CONTEST（**Metti nel campo**（放入呼号栏），或双击该用户），并把旋转器转向它（**Gira il rotore**（转动旋转器））；从约定（sked）还可发送频率和模式（见下文 **Sked**）。网格坐标作为建议值填入，需要确认。如果各栏中有一个完整但尚未记录的 QSO，第一次命令只给出警告，第二次才执行；发射期间不执行该命令。

### VHF 模块的设置向导

**Impostazioni…**（设置…）旁的 **Procedura guidata**（设置向导）逐页设置模块：连接、聊天、警告、飞机、天线、轮听、地形和对流层、全景显示、可选功能。只显示与竞赛波段和已连接设备有关的页面；**Mostra tutto**（全部显示）显示所有页面。

- **Avanti**（下一步）确认并保存该页；**Salta**（跳过）保持该页原样。
- **Finisci dopo**（稍后完成；或按 Esc）退出并保留你已确认的内容；**Annulla**（取消）将一切恢复原样。
- **Prova la chat**（测试聊天）和 **Prova le fonti**（测试来源）只在单击时启动。
- 第一次运行时，顶部会有一行建议使用向导，绝不在竞赛期间出现：**Comincia**（开始）打开向导，**Togli questa riga**（移除此行）将其永久去掉。

### ON4KST 聊天

需要 on4kst.org 的账户（呼号和密码）。在 **Procedura guidata**（设置向导）或模块的 **Impostazioni…**（设置…）中填写；密码以明文传输，所以请使用仅用于聊天的密码。聊天室根据波段自动选择（50/70 MHz、144/432 MHz、微波…），也可手动选择，并始终显示在状态栏中。如果你更换波段而需要另一个聊天室，会出现 **Passa a …**（切换到 …）：只有按下它才会切换。

- 左侧是消息：发给你的为橙色，所选电台的为黄色，你自己的为灰色。
- 右侧是用户列表，含网格坐标、IARU 距离（km）、方位角、下一个 aircraft scatter 窗口（✈）和已通联的波段。在当前波段还需通联的为**绿色**，已通联的为**灰色**；不在的为斜体。**Nascondi già collegati**（隐藏已通联）把他们从列表中去掉。许多人把波段写在名称里（«Ronny 2m-9cm»、«23/13/6/3»、«SWL»）：模块会在“+”之后显示这些波段，并用**浅蓝色**标示只声明其他波段的人。在列表上方可以选择排序（呼号、方位角、距离）、最大距离（km）、**Nascondi assenti**（隐藏离开者）和 **Solo questa banda**（仅此波段）；没有声明波段的人始终保留在列表中。
- **Enter** 发送消息；开启 **Diretto a …**（直接发给 …）时，它变成只发给旁边所写电台的«/cq NOMINATIVO …»（/cq 呼号 …）。该呼号由你通过选择电台来更改；在你输入时它不会自动改变，即使你在 YA-CONTEST 的呼号栏中填入另一个呼号也不会。
- **预设消息按钮**（现在约定、我来呼叫、请等待、感谢…）把文本写入输入行：由你检查后发送。可在 **Impostazioni…**（设置…）中更改，每行一个，格式为«标签 | 文本»，最多 12 个；文本中可使用 `{CALL}`、`{FREQ}`、`{MODE}`、`{TIME}` 和 `{TIME+10}`。列表为空 = 没有按钮。
- 竞赛期间，如果消息中含有 QSO 数据（信号报告加号码或网格坐标），会有警告说明，因为许多规则禁止在聊天中传递这些数据；要发送，需要再按一次 Enter。
- 如果你正在阅读较早的消息，列表不会移动：**↓ N nuovi**（↓ N 条新消息）跳到末尾。
- 当有人给你写消息，或聊天连接中断时，YA-CONTEST 中也会出现一条黄色横条：**Rispondi**（回复）（Alt+O）准备好回复。如果输入框中已有一条给另一个电台的消息，它会保留在那里，模块会说明这一点：请发送或删除它，然后再回复。

> ⚠ 注意: 模块从不自行在聊天中发言：每条消息都由你发出。

### Sked

用户列表下方是 **Sked** 面板。模块读取你与另一电台之间的消息（私信，或带有你呼号的公开消息），识别带频率和时间的约定（sked）提议，例如 «sked 144.360 at 2130»、«QRV 432.200 in 5 min»、«pse sked 2m 144300 now»、«1296.200 20:45z»、«ok 144.370 cw 21.30»。它能理解英语、意大利语、德语（包括瑞士、奥地利和卢森堡德语）、法语（包括比利时法语）、荷兰语/佛兰芒语、丹麦语、瑞典语、挪威语、冰岛语、芬兰语、爱沙尼亚语、拉脱维亚语、立陶宛语、波兰语、捷克语、斯洛伐克语、斯洛文尼亚语、克罗地亚语、塞尔维亚语、波斯尼亚语、黑山语、马其顿语、保加利亚语、俄语、乌克兰语、白俄罗斯语、罗马尼亚语、匈牙利语、阿尔巴尼亚语、希腊语、土耳其语、西班牙语、加泰罗尼亚语、加利西亚语、巴斯克语、葡萄牙语、马耳他语、爱尔兰语、威尔士语、格鲁吉亚语和亚美尼亚语（包括用拉丁字母书写及不带重音符号的）中有关约定的词语（提议、确认、«感谢 QSO»、取消、«5 分钟后»、«现在»）。每个约定显示：UTC 时间、呼号、网格坐标（来自消息或用户列表）、频率、波段、模式和状态。

| 状态 | 何时 |
|---|---|
| proposto（已提议） | 两个电台中的一方提出了频率和时间 |
| confermato（已确认） | 收到 «ok»、«cfm»、«rr»、«va bene»…（也可在提议的同一条消息中） |
| fatto（已完成） | 与该电台在该波段的 QSO 已在 YA-CONTEST 的日志中，或聊天中收到 «tnx qso» |
| scaduto（已过期） | 约定时间过去 15 分钟仍无 QSO |
| annullato（已取消） | 两人中的一方在聊天中放弃了 |

- 提前三分钟（可在 **Impostazioni…**（设置…）中更改）以及到时，这里和 YA-CONTEST 中都会出现一条黄色横条，一直保留到你作出回应：**Vai**（前往；Alt+O）、**Aspetta**（等待）2、5（Alt+P）或 10 分钟，或 ✕（Alt+X）。约定所在的行变为**橙色**，到时变为**紫色**，持续两分钟。开启 **Suono**（声音）时还会播放系统提示音。
- 会提醒的是已确认的约定和他人的提议，而不是你发出后没有回复的邀请：后者保持黄色，并在约定时间过后 5 分钟移除。
- 如果两个约定相隔不到 5 分钟，或约定时间过后 5 分钟仍没有 QSO，也会出现警告：**Sposta …**（改期 …）和 **Riprova…**（重试…）会准备好消息，由你发送。
- **Vai**（前往；或双击该行，或按 Enter）：YA-CONTEST 切换到约定频率（真实频率：变频器由程序处理），把模式、呼号和网格坐标放入呼号栏，并在 **Gira il rotore**（转动旋转器）开启且已配置旋转器时把天线转向该电台。在 Vai 上 **Shift+单击**（或右键菜单中的对应项）则按长路径转动。发射期间 **Vai**（前往）不起作用，提醒会保留。
- **Nuovo…**（新建…）、**Modifica…**（修改…）和 **Elimina**（删除；或按 Canc 键）用于口头、电话或其他聊天中约好的约定。右键还可以更改状态。
- 约定按会话保存在配置文件夹的 `sked` 文件夹中：重新打开同一日志时列表仍在。

> ℹ 提示: 识别是谨慎的：消息中没有竞赛波段内的频率，或没有时间或约定用词（sked、QRV、pse、try、ok…），就不会创建任何约定。如果漏了某个约定，请用 **Nuovo…**（新建…）添加。

### Aircraft scatter

选定电台后，模块会寻找在接下来 15 分钟内从双方无线电视距上方、靠近路径（25 km 走廊）经过的飞机。对每架飞机显示开始时间、持续时间、航班、飞行高度层、与路径的距离，以及从你和从 DX 看去的仰角。现在打开的窗口为紫色，3 分钟内打开的为红色。**Testo AS in chat**（AS 文本到聊天）用 2 到 15 分钟内最强反射的时间准备一条消息，供你检查后发送；**Da proporre**（建议）一行说明是哪架飞机、在什么时间。

**反射提醒。** 在朝所选电台的最强反射出现前一分钟，会显示一条无声音的提醒：**Scrivi in chat…**（在聊天中写消息…）（Alt+O）准备好消息。天线和电台不会动作。可在 **Impostazioni…**（设置…）的 **Avvisi**（警告）部分中关闭。

**Zona forte** 表示飞机非常靠近两台连线的秒数，在那里反射强得多：在 650 km 路径的中点，144 MHz 为每侧约 5 km，432 MHz 为 1.7 km。**Riflessi laterali (beta)** 在设置中开启，用于山体挡住直线路径的情况：它列出偏离直线但两台都能看到的飞机。双方都必须对准飞机，而不是对方电台；单击该行会转动你的天线。由于还缺少实测数据，损耗给出乐观和谨慎两个估计值。只有使用 Copernicus 地形时才会考虑山体；AirScout 运行时不显示此列表。

**雨散射（rain scatter）和 FM。** 在微波波段，当信号被降雨反射时，SSB 的语音往往模糊不清：用 FM 通常更容易听懂。IARU 第一区的规则允许 CW、SSB 和 FM；其他竞赛只允许在某些波段使用 FM，程序只在不允许的地方发出警告（在 Contest Romagna 中，10 GHz 及以上允许）。反射信号的信号报告可以以«s»结尾，例如 59s；经极光到达时以«a»结尾。

飞机数据来源，按以下顺序尝试：

| 来源 | 需要什么 |
|---|---|
| VRS 服务器（Virtual Radar Server） | 地址、用户名和密码；**Importa il file .feed di AirScout**（导入 AirScout 的 .feed 文件）可从你已在 AirScout 中使用的文件读取 |
| airplanes.live | 一个 API 密钥（目前的套餐需付费） |
| adsb.fi | 无需：开放数据，仅限个人使用 |
| OpenSky | 你账户的 client_id 和 client_secret；请求会消耗每日额度 |

凭据保存在这台电脑上你的配置文件中的 `modulo-vhf.json` 文件里：不会进入日志或诊断文件。

### AirScout

如果你使用 DL2ALF 的 AirScout，请在 AirScout 的选项中开启其服务器（UDP，端口 9872）：模块向它请求到所选电台的路径，并显示最近的飞机及其«潜力»（100 = 现在可用，50 = 可能变得可用）。**Mostra in AirScout**（在 AirScout 中显示）在其地图上打开该路径。如果 AirScout 30 秒没有响应，模块使用内部计算。

### 地形（Copernicus）

没有 AirScout 时，模块也能用 Copernicus 数字模型（GLO-90，约 90 m；可按需使用 GLO-30）检查你和 DX 到飞机越过地形的视线。只有开启 **Scarica il terreno Copernicus**（下载 Copernicus 地形）时才会下载图块，而且只沿路径下载；它们保存在配置文件的 `dem` 文件夹中。地形在内存中最多占用 300 MB。在 **Impostazioni…**（设置…）的 **Terreno sul disco**（磁盘上的地形）一项中可看到它占用多少空间，并用 **Svuota**（清空）将其删除（第一次单击会要求确认）；需要的区域会重新下载。你的天线高度在 **Procedura guidata**（设置向导）或 **Impostazioni…**（设置…）中填写，后者还可设置 k 系数（默认 4/3）。

> ℹ 提示: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF 工具：Tropo、Nel fascio、Multibanda、MS / EME

在底部 **Aircraft scatter** 标签旁边，有五个辅助竞赛的标签。其设置位于模块 **Impostazioni…**（设置…）的末尾，«Strumenti VHF»（VHF 工具）部分。第一个 **指向**指出天线往哪里转最合适：它累加各方向仍待通联电台的公里数（ON4KST 聊天、cluster、未来 10 分钟的约定，以及权重很小的网格坐标数据库），并把最近收听过的方向排名下调。**转动**或单击方向图即可将天线转到那里。**轮听**按你填写的时间依次从一个方向转到下一个（方位角/秒数，例如 `325/60, 0/60`），也可使用**取自最佳方向**或**取自台站最密的子网格**生成的时间表：发射时或输入栏中有呼号时它会等待，若以其他方式转动天线则暂停。位于禁区内的站会被跳过。在你呼叫 CQ 时，天线不会自行转动，即使在停顿期间也不会，轮听在最后一次 CQ 一分钟后恢复。使用**呼叫 CQ 时也转动，每 N 次 CQ**（默认关闭，N = 3）时，每个方向呼叫 N 次 CQ，在最后一次之后收听完整个停顿，然后转动；自动 CQ 会等待天线到位，最多一分半钟。如果你自己按 F1，CQ 会立即发出。每一站旁边显示该方向上的城市和电台最多的 6 位子网格（例如“Roma JN61FU 23, JN61GV 23”），按 IARU robot 数据库（iaru.oevsv.at）统计，范围是距你 750 km 以内；距离可在**子网格范围 km** 中修改。**全部子网格**打开完整列表，按网格列出，涵盖所有国家：单击即可将天线转到那里。下方有 **±1、±2、±5、±10** 度步进、两个方向的**自由旋转**和 **STOP**。勾选**计入对流层预报**后，在对流层通道打开的方向，超过 200 km 的电台权重更高。适用于 144 MHz 及以上；50 和 70 MHz 需勾选相应的框；HF 上关闭。没有旋转器时，它仍可作为手动转动天线的提醒。

**Tropo**（对流层）— 未来 72 小时的对流层传播预报，使用 IC8TEM 的 **LIVETROPOVHF** 引擎计算（GPL-3.0，github.com/ic8tem/LIVETROPOVHF）：逐色读取 William Hepburn（dxinfocentre.com）和 F5LEN（tropo.f5len.org）的对流层指数地图，并沿从你的网格坐标到主要国家的大圆路径取样（I、9A、S5、OE、HA、YU、OK、OM、SP、YO、LZ、SV、HB9、F、DL、G、EA、CT、9H、北非…）。在**刷新**旁边的框中选择来源：两张地图或其中一张，或者**自有 (GFS)**，即默认来源：LIVETROPOVHF 的“自有”预报，由模块根据 GFS 模式（NOAA）廓线计算。它覆盖你所在 4 位网格周围约 1000 km，每 3 小时一个时次，共 3 天，使用同样的 0 到 10 指数，针对 144 MHz。如果已开启下载，每次新的模式运行（每天四次）下载约 1.5 MB，用时约一分半钟；如果 NOAA 无响应则改用 Open-Meteo。贴近地面的薄波导层可能被漏掉。

- 表格中每个方向（方位角和距离）一行，每 6 小时一列；数字是路径上的平均指数，使用 Hepburn 图例的颜色。«Fino a»（直到）是平均值保持在 3 及以上的距离。
- 左侧的方向玫瑰图显示在 **Ora**（时间）中所选时刻的相同方向：彩色射线延伸到波导仍然开放的地方。
- 顶部是预计最佳的开通，附有天线应转向的方位角和值得尝试的波段（指数 2–4：144；4–6：还有 432；6–8：还有 1296；8 以上：波导，还有微波），限于竞赛的波段。
- 单击某行（或射线）：显示详情，并可 **Gira il rotore**（转动旋转器）到该方向。
- 地图的下载方式与 LIVETROPOVHF 相同（相同的页面、相同的文件，每 6 小时一次），保存在配置文件的 `tropo` 文件夹中：6 小时内重新打开模块不会重新下载。如果下载中途断线，缺少的时次继续使用之前的地图，一小时后重试。如果你指定了已安装的 **LIVETROPOVHF** 的文件夹，且其中有最近的地图（`Dati` 文件夹），模块会直接使用它们而不下载；**Apri LIVETROPOVHF**（打开 LIVETROPOVHF）启动该程序，查看完整地图和实时 spot。

**Mappa tropo**（对流层地图）是模块顶部的按钮，它打开一个窗口，显示 YA-CONTEST 根据 GFS 气象模式数据计算的预报。颜色从弱到很强：用箭头查看未来 24 小时，用顶部的按钮切换波段。该窗口不会从 QSO 输入栏抢走键盘，可以放在你想要的任何位置。

窗口一打开，模块就会自动查找波导，即能把信号带到远处的空气层。通往某个国家的绿线：很可能有波导；橙线：可能有波导；紫色虚线：数据不足；灰色细线：没有波导。绿色或橙色的虚线表示波导稍后才出现，时间写在国家下方。单击某个国家，可在底部看到波导位于哪些高度之间、你的天线是否在波导内、在哪些时段（UTC）以及哪些波段上。**Gira a…**（转到…）转动天线；天线绝不会自行转动。

第一次下载数据大约需要两分钟，可以取消；之后最多每 6 小时下载一次。在 **Impostazioni…**（设置…）的«Strumenti VHF»（VHF 工具）部分，可以关闭该按钮、自动查找或下载，并填写地面高度：如果留空，则使用已下载地形的高度；如果没有已下载的地形，则使用模式的高度，而在海岸和山区附近，它可能与实际相差很大。网格单元约为 100 km：预报指出哪里值得尝试，但不保证能够通联。

> ℹ 提示: 该指数是模型预报：务必用信标和集群 spot 进行确认。

**Nel fascio**（波束内）— 此刻谁在天线波瓣内。方位角来自 YA-CONTEST 的旋转器（使用 **Segui il rotore**（跟随旋转器））；没有旋转器时手动选择。各波段的波束宽度在 **Impostazioni…**（设置…）中设置（默认 144 为 30°，432 为 20°，1296 为 12°）。只要模块处于打开状态，它也用于 YA-CONTEST 的«fuori dal fascio»（在波束外）提示。

- 来源：ON4KST 聊天的用户（粗体）、50 MHz 及以上带网格坐标的集群 spot（来自注释或数据库）、网格坐标数据库（MasterVHF.dta、CALL3.TXT、vhf.csv、EME/GHz、call history，来自与 YA-CONTEST 相同的文件夹）。
- 灰色为你已在当前波段通联过的电台，橙色加 ★ 为新方格；底部是该方向上新方格的列表。按分数（新的在前）或按距离排序。
- 单击某行会把呼号和网格坐标填入 YA-CONTEST 的输入栏。

**Multibanda**（多波段）— 每个 QSO 之后显示与该电台在竞赛中更高的波段：已完成或待完成、在哪里显示为活跃（当前 ON4KST 聊天、EME/GHz 数据库、日志文件夹中以往竞赛的日志）以及分数（km IARU）。单击某个波段可准备消息（默认 «QSY 432.200?»，可修改）。**Invia in chat e crea gli sked**（发送到聊天并创建约定）在 ON4KST 聊天中私信发送，并为每个待完成的波段在 Sked 列表中添加一项（第一项在 3 分钟后，之后每 3 分钟一项）；**Solo sked**（仅约定）不在聊天中发言。电台在聊天名称中声明的波段会标示 «dichiarata in chat»（已在聊天中声明）。

**MS / EME** — 输入对方的网格坐标（或在聊天中选择一个电台）。

- 左侧是主要流星雨的下一次极大（象限仪座、天琴座、宝瓶座 η、白昼白羊座和英仙座 ζ、南宝瓶座 δ、英仙座、天龙座、猎户座、狮子座、双子座、小熊座），日期每年根据太阳黄经计算，ZHR 取自 IMO（International Meteor Organization）的日历。单击某个流星雨即可选择。
- 中间逐小时显示从通联中点看到的辐射点位置以及效果估计（黄色为最佳时段）：辐射点必须在地平线以上，最好在中等高度并位于路径侧面。侧面说明天线应向哪一侧偏转几度。
- 右侧是月球（从你和对方看到的方位角和仰角）以及未来 48 小时的 EME 窗口，即月球在两个电台处都高于最低仰角（默认 5°）的时段。月球位置来自 LIVETROPOVHF（精度约 0,3°）。上方还有自身回波的多普勒和与对方之间的多普勒，以及**跟踪月球**，让 YA-CONTEST 的旋转器跟踪月球（第 10 章“旋转器”）。

### VHF 模块中的全景显示

**Panadapter**（全景显示）标签（在底部，**Aircraft scatter** 旁边）显示与 YA-CONTEST 相同的全景显示 — 频谱、瀑布图、缩放、固定刻度、颜色、集群标签、ON4KST 聊天（紫色）和 skimmer — 但在第二个屏幕上，与聊天放在一起。**Stacca in una finestra**（分离为窗口）将其移到单独的窗口；关闭该窗口后它会回到标签中。

- **同一时间只有一个程序使用 SDR。** **Apri il panadapter**（打开全景显示）向 YA-CONTEST 请求 SDR：那里的全景显示（以及来自 SDR 的 CW 接收）会关闭，SDR 在模块中打开。如果你在 YA-CONTEST 中重新打开全景显示，模块会关闭自己的全景显示，SDR 回到主程序；关闭模块时 SDR 被释放。要让 SDR 始终留在主程序中，请在 **Impostazioni › Radio, keyer e audio… › Panadapter**（设置 › 电台、电键器和音频… › 全景显示）中取消勾选 **Panadapter nel modulo VHF**（VHF 模块中的全景显示）：模块会收到拒绝及原因。
- **信号源和设置**（SDRplay、IC-7610、TCI 或 ExtIO、增益、变频器、电台的 IF 输出、IC-7610 的偏移和反转、skimmer 的通道和阈值）保持为 YA-CONTEST 的设置：模块在连接时接收它们。在模块中只能选择瀑布图速度、平均、颜色、刻度、spot 和 skimmer。
- **单击由 YA-CONTEST 执行**：单击 = QSY，右键 = split（在所单击的频率上 TX；在红线上右键 = 关闭 split），单击标签 = QSY 并像在 band map 中一样把呼号填入输入栏。规则与主程序相同：在信标频段内不发射，发射期间不执行任何命令。
- **CW 和 RTTY skimmer**：在模块中对模块收到的 I/Q 运行，各有一个复选框；呼号进入 YA-CONTEST 的 band map（SKM，信标为琥珀色），并作为标签回到全景显示上。

**IC-7610 在 50 MHz 以上。** IC-7610 可接收到 60 MHz（HF 和 6 m）。从 4 m 起（70、144、432 MHz…）需要使用电台的变频器（**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**（设置 › 电台、电键器和音频… › 变频器 › 各波段设置表…））：这时刻度显示真实频率（IF + 本振），单击会换算回 IF。如果没有变频器，或其本振不能把该波段带入电台的覆盖范围，刻度处会显示警告 «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …»（IC-7610 在 50 MHz 以上：该波段需要变频器…）以及按钮 **Apri le impostazioni…**（打开设置…）（在 YA-CONTEST 中打开 Transverter 标签）；在刻度为真实频率之前 skimmer 会停止。同样的规则也适用于 YA-CONTEST 的全景显示。
