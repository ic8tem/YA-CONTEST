# YA-CONTEST - 사용 설명서

## 1. YA-CONTEST란

YA-CONTEST("Yet Another CONTEST logger")는 IC8TEM이 만든 HF·VHF 아마추어 무선 콘테스트용 로거입니다. Windows(Windows 7 SP1부터 Windows 11까지), Linux, macOS에서 동작하며 C#, .NET 8, Avalonia로 작성되었습니다. 자유 소프트웨어이며 라이선스는 GNU General Public License v3.0 또는 그 이후 버전입니다.

프로그램은 **창이 하나뿐**이며 화면 크기에 맞춰 조정됩니다. 1024×768 노트북부터 1920×1080 이상의 모니터까지 지원합니다. 창 안에는 로그, 콜사인 입력란과 교환 정보, F1–F12 매크로, 파셜 체크, 점수, 클러스터, 지도, RTTY와 CW 수신 텍스트 및 워터폴, WAE의 QTC 패널이 있습니다.

주요 기능 요약:

| 항목 | 내용 |
|---|---|
| 콘테스트 | `data/contests/`에 435개의 콘테스트 정의(CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, QTC가 있는 WAE, RTTY 콘테스트, IARU 및 ARI VHF, QSO 파티…). N1MM의 UDC 정의도 가져올 수 있음 |
| 점수 | 실시간 계산: 중복, 멀티플라이어, 밴드별 콜사인 상태, 거리와 방위각, 레이트, ODX |
| 입력 | N1MM과 같은 Enter ESM 또는 CT/QARTest 방식, 파셜 체크(Master.dta, MASTER.SCP), N+1, 콜 히스토리, 로케이터, 기록 전 교환 정보 검사 |
| 무선기 | Hamlib을 통한 CAT(내부 브리지가 있는 COM/USB 포트 또는 rigctld), LAN 오디오를 지원하는 Icom 및 Kenwood TS-890/TS-990 네트워크 무선기, PTT, TUNE |
| CW | WinKeyer, DTR/RTS 라인, 오디오 톤 또는 CAT를 통한 CW. 가로 워터폴이 있는 CW 디코더와 DeepCW. CW 키보드 |
| RTTY | IonoTTY 엔진으로 수신(디코더 A, B, C = DeepRTTY), MMTTY 방식의 세로 워터폴, AFC, ATC, 한쪽 톤 뮤트, Repeat Match. AFSK 또는 FSK 송신 |
| SSB | WavPTT처럼 처리하는 WAV 음성 메시지(볼륨, 필터, 컴프레서), 한 글자씩 조합하는 음성, TCI |
| 주변 장치 | 앰프(Italab, ACOM, SPE, Elecraft, PowerGenius XL), 로테이터(Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| 네트워크 | 스키머가 있는 텔넷 클러스터, N1MM 방식 UDP, WSJT-X/JTDX/MSHV, 온라인 점수, Club Log, QRZ.com, 인터록이 있는 멀티 오퍼레이터 |
| 내보내기 | Cabrillo 3, ADIF, EDI(밴드별 파일 1개), CSV, QSL 라벨, 요약. Cabrillo, ADIF, EDI 가져오기 |
| 로그 안전 | 모든 QSO를 즉시 디스크에 기록, 실행 취소, 폴더로 백업 |

**주요 크레딧.** RTTY 엔진: OK2ZAW의 IonoTTY(GPL-3). 디코더 C: e04의 DeepRTTY. CW 디코더: IZ0JNY의 CWKey(GPL-3), IC8TEM 공동 개발. e04의 DeepCW(MIT), ONNX Runtime 사용. CAT와 로테이터: Hamlib(LGPL). 로테이터 프로토콜과 CALL3은 IC8TEM의 YA-ROT에서 가져옴. Icom 네트워크: wfview에서 포팅. 엔티티: AD1C의 cty.dat. CQ 및 ITU 존 경계: HB9HIL(MIT). 인터페이스: Avalonia, 글꼴 Inter와 Roboto Mono. 참고한 프로그램: QARTest(IK3QAR), N1MM Logger+, CT(K1EA). 전체 목록은 19장에 있습니다.

> ⚠ 주의: 콘테스트 목록에서 «da verificare»(확인 필요)로 표시된 콘테스트 규칙은 대회 전에 공식 규정과 대조해야 합니다.

## 2. 설치와 첫 실행

### 패키지

.NET을 설치할 필요가 없습니다. 각 패키지에 필요한 모든 것이 들어 있습니다.

| 패키지 | 운영 체제 | 비고 |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64비트 | Hamlib 포함, DeepCW 포함 |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64비트 | 같은 패키지의 설치 프로그램 |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32비트 | Hamlib 포함, DeepCW 포함 |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib 포함, DeepCW 포함 |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 이상, 32비트 | .NET 6, Hamlib 포함, **DeepCW 없음**. 인터넷 연결은 TLS 1.2를 사용: Windows 7에서는 시험하지 않음 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 이상 | 같은 패키지의 설치 프로그램. 인터넷 연결은 TLS 1.2를 사용: Windows 7에서는 시험하지 않음 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 이상, 64비트 | .NET 6, Hamlib 포함, **DeepCW 없음**. 인터넷 연결은 TLS 1.2를 사용: Windows 7에서는 시험하지 않음 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64비트 | Hamlib은 `libhamlib4` 패키지에서 |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib은 `libhamlib4` 패키지에서 |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib은 `libhamlib4` 패키지에서, **DeepCW 없음** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **DeepCW 없음** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib은 Homebrew에서. 앱은 서명되지 않음 |

패키지는 GitHub 프로젝트의 *Releases* 페이지에 있습니다.

**Windows.** zip의 경우: 폴더의 압축을 풀고 `YA-CONTEST.exe`를 실행합니다. 설치 프로그램의 경우: 안내 페이지를 따라 진행합니다(이탈리아어, 영어, 스페인어). 바탕 화면 아이콘을 선택할 수 있습니다. 설치 프로그램은 관리자 권한을 요청하거나, 현재 사용자에게만 설치할지 묻습니다.

**처음 설치할 때의 Windows 경고.** Windows용 YA-CONTEST에는 유료 디지털 서명이 없습니다. 처음에는 Windows가 «알 수 없는 게시자»라는 문구와 함께 «Windows의 PC 보호»를 표시할 수 있습니다. 프로그램은 공식 페이지 `https://github.com/ic8tem/YA-CONTEST/releases`에서만 내려받으십시오. 그곳에서 받은 것이라면 **추가 정보**를 누르고 이어서 **실행**을 누릅니다. 게시된 파일과 같은지 확실히 하려면 파일이 있는 폴더에서 명령 프롬프트를 열고 `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`을 입력합니다: 나온 숫자가 같은 페이지의 `SHA256SUMS.txt`에서 파일 이름 옆에 있는 숫자와 같아야 합니다. 다르면 열지 말고 다시 내려받으십시오.

**Linux.** 압축을 풀고 `./YA-CONTEST`를 실행합니다. 무선기 제어에는 `libhamlib4` 패키지가 필요합니다. 시리얼 포트를 쓰려면 사용자가 `dialout` 그룹에 속해야 합니다.

**macOS.** 압축을 풉니다. 앱이 서명되지 않았으므로 처음 열 때 시스템이 확인을 요청합니다. Hamlib은 Homebrew로 설치합니다. `.dmg` → YA-CONTEST.app → `/Applications`.

### 데이터 폴더

설정, 로그, 데이터베이스는 프로그램 폴더가 아니라 프로필 폴더에 저장됩니다.

| 운영 체제 | 프로필 폴더 |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux와 macOS | `~/.config/YA-CONTEST` |
| 포터블 버전 | 프로그램 폴더 안의 `profilo` |

프로필 폴더 안의 내용:

| 파일 또는 폴더 | 내용 |
|---|---|
| `impostazioni.json` | 모든 설정 |
| `impostazioni.buona.json` | 마지막으로 정상 시작했을 때 만든 설정 사본: 설정 파일이 손상되면 자동으로 쓰임 |
| `impostazioni.illeggibile-DATA.json` | 따로 보관한 손상된 파일 |
| `edi-scritti.json` | 직접 고친 EDI 파일을 알아보는 데 쓰임 |
| `log` | 로그(`.yalog`)와 그날의 디코딩 텍스트(`decodifica_AAAAMMGG.txt`) |
| `dati` | 데이터베이스: Master.dta, MASTER.SCP, 콜 히스토리, CALL3, VHF 파일 |
| `voce` | 조합 음성용으로 녹음한 문자와 숫자 |
| `WAV` | 음성 메시지 파일 |
| `contest` | 가져온 콘테스트 정의(UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | 내려받은 cty.dat(프로그램에 포함된 것보다 우선) |
| `regolamenti.json` | 마지막 규정 검사 결과 |
| `eccezioni-nominativi.txt` | 콜사인에 직접 지정한 국가(«… è di…»(…의 국가는…), 5장) |

**포터블 버전.** 패키지에 `portable.txt.esempio` 파일이 있습니다. 이 파일의 이름을 `portable.txt`로 바꾸면, 그때부터 설정과 로그가 프로그램 옆의 `profilo` 폴더에 저장됩니다(예: USB 메모리). 설치 프로그램은 `portable.txt`를 복사하지 않습니다.

### 첫 실행

1. PC마다 처음에는 **Bande di questa postazione**(이 스테이션의 밴드)가 열립니다: 여기서 쓸 수 있는 밴드를 선택하십시오. 새로 설치한 경우에는 이어서 **Verifica guidata**(설정 점검 안내)가 열립니다: 한 번에 한 단계씩 콜사인, 무선기, 송신, 오디오와 그 밖의 것을 확인합니다(15장). 이 안내를 꺼 두었고 콜사인이 없으면 **Stazione**(국) 창이 열립니다: 콜사인과 로케이터를 입력하십시오.
2. **File › Nuovo contest…**(파일 › 새 콘테스트…): 콘테스트를 선택합니다(4장).
3. **Impostazioni › Radio, keyer e audio…**(설정 › 무선기, 키어, 오디오…): 무선기 연결, PTT, CW, RTTY, 오디오.
4. **Impostazioni › Rete…**(설정 › 네트워크…): 클러스터, UDP, 온라인 점수.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**(설정 › 데이터베이스 › 최신 cty.dat 및 MASTER.SCP 내려받기).
6. 음성 모드용: **Impostazioni › Macro e messaggi vocali…**(설정 › 매크로와 음성 메시지…).

### 데이터베이스 업데이트

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**는 country-files.com(AD1C)에서 `cty.dat`를, supercheckpartial.com에서 `MASTER.SCP`를 내려받습니다. 파일은 프로필에 저장되고, 프로그램이 콘테스트 중에도 곧바로 다시 읽습니다: 엔티티와 점수는 재계산되고, 열린 로그는 실행 취소 기록까지 그대로 남습니다. 무엇이 업데이트되었는지는 아래쪽 막대의 메시지로 알려 줍니다. 직접 고친 국가(«… è di…»(…의 국가는…))는 그대로 남습니다.

**프로그램 업데이트.** 시작할 때마다(15초 후) 그리고 그 뒤 6시간마다 YA-CONTEST는 GitHub에서 더 새로운 버전이 있는지 확인합니다. 기본적으로 모든 일을 스스로 하며 **콘테스트 중에는 절대 하지 않습니다**: 콘테스트 중에는 아무것도 찾거나 내려받지 않고 끝날 때까지 기다립니다(**Controlla adesso**(지금 확인)는 언제나 됩니다). 그다음 새 버전을 백그라운드에서 내려받고, 파일이 게시된 것과 같은지(GitHub가 공개한 SHA-256) 확인한 뒤, 아래쪽 문구로 알리고 **프로그램을 닫을 때** 설치합니다. 다음에는 이미 업데이트된 상태로 열립니다. 열려 있는 로그의 콘테스트가 진행 중이거나 마지막 QSO가 한 시간이 안 되었으면 아무것도 설치하지 않고 다음번 닫을 때까지 기다립니다. PC를 끄는 중일 때도 마찬가지입니다. 같은 폴더의 다른 YA-CONTEST나 직접 연 VHF 모듈이 열려 있으면 업데이트는 다음번 닫을 때까지 기다립니다: 이때는 프로그램보다 모듈을 먼저 닫으십시오. 프로그램이 연 모듈은 저절로 닫힙니다. 로그, 설정, 포터블 프로필은 그대로 남습니다. 같은 선택 항목이 **Impostazioni › Rete… › Aggiornamento automatico**(설정 › 네트워크… › 자동 업데이트)에도 있으며, 설치 유형과 마지막 확인 날짜가 함께 나옵니다. 업데이트 방식은 설치한 방법에 따라 다릅니다:

| 설치 | 업데이트 방식 |
|---|---|
| Windows 설치 파일 | 닫을 때 새 설치 파일이 조용히 실행됩니다(모든 사용자용으로 설치했다면 Windows가 관리자 권한을 요청합니다). |
| Linux .deb 패키지 | 시스템의 나머지와 마찬가지로 apt로: 패키지가 서명된 YA-CONTEST 저장소를 스스로 추가하므로 **소프트웨어 업데이트** 또는 `sudo apt update && sudo apt upgrade`로 받습니다. 시스템의 자동 업데이트(unattended-upgrades)는 이 패키지를 건드리지 않으므로 콘테스트 도중에 바뀌는 일이 없습니다. 그 밖에 프로그램도 직접 합니다: 새 패키지를 내려받아 닫을 때 설치하며, 비밀번호는 시스템이 묻습니다. apt가 이미 업데이트했으면 아무것도 묻지 않습니다. |
| Linux: `.rpm`, Arch, Slackware | 프로그램이 새 패키지를 내려받아 닫을 때 설치합니다. 비밀번호는 시스템이 묻습니다. |
| 포터블 폴더(Windows zip, Linux tar.gz, macOS zip), `.AppImage`, `YA-CONTEST.app` | 닫을 때 새 버전이 이전 버전을 대신합니다: 사용자 파일(프로필, portable.txt, 로그)은 건드리지 않습니다. 문제가 생기면 이전 버전으로 저절로 돌아갑니다. `.AppImage`와 `YA-CONTEST.app`에서는 새 버전이 열릴 때까지 이전 버전이 이름 끝에 `.vecchio`가 붙은 채 옆에 남습니다: 새 버전이 시작되지 않으면 새 버전을 지우고 이전 버전의 이름에서 `.vecchio`를 빼십시오. 폴더에 쓰기 권한이 있어야 하며, 없으면 릴리스 페이지가 열립니다. |

**걸리는 시간.** 파일 교체는 대개 몇 초면 끝나지만, 느리거나 바쁜 PC에서는 2분쯤 걸릴 수 있습니다. 그동안 YA-CONTEST를 더블 클릭하면 바로 열리지 않습니다: 끝날 때까지 기다렸다가 저절로 한 번만 열립니다.

**업데이트가 중단되면**(정전, 백신), 폴더 방식이든 Windows 설치 프로그램 방식이든 다음에 처음 시작할 때 YA-CONTEST가 이전 버전을 되돌려 놓고 다시 열리며 그 사실을 알려 줍니다. 그래도 열리지 않으면 프로그램 폴더에 `RIPRISTINA-YA-CONTEST.cmd`(Linux와 Mac에서는 `ripristina-ya-contest.sh`)가 있습니다: 더블 클릭하면 이전 버전으로 돌아갑니다. 이 파일은 새 버전이 제대로 열릴 때까지만 있습니다. 설치 프로그램으로 설치했다면 다음에 처음 로그인할 때 Windows가 스스로 이전 버전을 되돌려 놓기도 합니다. 모든 사용자용으로 설치했으면 관리자 권한을 요청할 수 있습니다.

> ℹ 참고: Windows 경로에 악센트 문자가 있으면(예: 사용자 «Nicolò») 0.9.9까지는 자동 업데이트가 설치되지 않았습니다: 이번 버전은 직접 내려받으십시오. 그다음 버전부터는 저절로 받습니다.

**Aiuto › Aggiornamenti del programma**(도움말 › 프로그램 업데이트)에는 다음이 있습니다: **Controlla adesso**(지금 확인); **Installa ora l'aggiornamento scaricato (e riapri)**(내려받은 업데이트를 지금 설치(하고 다시 열기)); **Torna alla versione precedente…**(이전 버전으로 돌아가기…); **Controllo automatico all'avvio e ogni 6 ore**(시작할 때와 6시간마다 자동 확인) 예/아니요; **Scarica da solo e installa alla chiusura**(스스로 내려받고 닫을 때 설치) 예/아니요(«아니요»이면 다음을 묻는 창이 열립니다: **Installa ora e riapri**(지금 설치하고 다시 열기), **Alla chiusura**(닫을 때), **Più tardi**(나중에), **Salta questa versione**(이 버전 건너뛰기)); **Anche le versioni di prova**(테스트 버전도) 예/아니요(«아니요»이면 정식 버전만 받습니다).

**이전 버전으로 돌아가기.** 새 버전이 마음에 들지 않으면 **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…**(도움말 › 프로그램 업데이트 › 이전 버전으로 돌아가기…)가 전에 쓰던 버전을 내려받아 확인하고 되돌려 놓습니다. 로그와 설정은 그대로 남습니다. 버린 버전은 더 이상 저절로 설치되지 않으며, 프로그램은 그다음 버전을 기다립니다. 인터넷이 필요하고 0.9.5보다 낮은 버전으로는 내려가지 않습니다. 새 버전으로 로그를 연 적이 있으면 먼저 사본을 만들어 두십시오. Linux 패키지에서는 프로그램이 파일을 내려받고 입력할 명령을 알려 줍니다.

**Linux 패키지.** 비밀번호는 YA-CONTEST가 아니라 시스템(polkit, 명령 `pkexec`)이 묻습니다. 취소하거나, 비밀번호가 틀리거나, 시스템이 사용 중이면 이전 버전이 그대로 남고 프로그램이 한 번 알려 줍니다. 그 버전은 저절로 다시 제안되지 않습니다. **Impostazioni › Rete… › Aggiornamento automatico**(설정 › 네트워크… › 자동 업데이트)에서 이유와 직접 입력할 명령을 볼 수 있습니다. 다시 시도하려면 **Aiuto › Aggiornamenti del programma › Controlla adesso**(도움말 › 프로그램 업데이트 › 지금 확인)를 누르십시오. `pkexec`가 없으면 패키지만 내려받고 그 명령으로 직접 설치합니다. 패키지를 이렇게 설치할 수 없는 곳(예: Fedora Silverblue)에서는 릴리스 페이지가 열립니다.

> ℹ 참고: `.rpm`, Arch, Slackware에서는 자동 업데이트가 이 기능이 들어 있는 버전부터 동작합니다: 그 버전은 직접 설치하고, 그다음부터는 저절로 받습니다. 프로그램에서 Linux 패키지를 설치하는 기능은 아직 실제 시스템에서 시험하지 않았습니다.

Linux에서 apt로 설치하려면(한 번만; 그 뒤에는 업데이트가 저절로 옵니다):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

또는 릴리스 페이지에서 `ya-contest_<versione>_amd64.deb`를 내려받아 `sudo apt install ./ya-contest_<versione>_amd64.deb`로 설치합니다: 저장소는 처음 한 번 저절로 추가되며, 나중에 지우면 다시 추가되지 않습니다. 명령은 `ya-contest`와 `ya-contest-vhf`이고, 두 항목은 애플리케이션 메뉴(아마추어 무선)에 있습니다. 모두 지우려면: `sudo apt purge ya-contest`.

**포함된 데이터베이스.** 패키지에는 이미 `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv`(VHF 로케이터), `vhfdb_eme_ghz.txt`(EME 및 GHz)가 프로그램의 `data/db` 폴더에 들어 있어 체크 파셜, N+1, 로케이터가 바로 동작합니다. `vhf.csv`와 `MasterVHF.dta`는 IARU 제1지역의 유럽 VHF 콘테스트 데이터베이스에서 가져온 것입니다. 프로필의 `dati` 폴더에 같은 이름의 파일이 있으면 포함된 파일 대신 쓰입니다. 처음 시작할 때와 그 뒤 7일마다 프로그램이 최신 `cty.dat`과 `MASTER.SCP`를 스스로 내려받습니다(조용히 받으며, 새것이 있을 때만 메시지가 나타남). IARU 로봇의 VHF 로케이터는 사이트가 프로그램의 다운로드를 허용하지 않아 자동으로 받지 않습니다. `dati` 폴더에 새 파일을 넣을 때까지 포함된 사본이 쓰입니다. 체크 파셜이 데이터베이스를 하나도 찾지 못하면 패널에 해결 방법과 함께 경고가 나타납니다.

**Impostazioni › Banche dati › Apri cartella banche dati…**(설정 › 데이터베이스 › 데이터베이스 폴더 열기…)는 `dati` 폴더를 엽니다. 다음 파일을 직접 복사해 넣을 수 있습니다:

| 파일 | 용도 |
|---|---|
| `*.dta` (Master.dta) | 파셜 체크. 이름에 «VHF»가 있으면 VHF 데이터베이스로 사용 |
| `*.scp` (MASTER.SCP) | 파셜 체크와 N+1. RTTY 디코더 C가 콜사인 보정에 사용 |
| `*history*.txt` | 콜 히스토리: 콜사인의 이미 알려진 교환 정보. 이름이 콘테스트 코드로 시작하면(예: `CQWWCW_history.txt`) 그 콘테스트에만 적용 |
| `CALL3*` | 콜사인별 로케이터(VHF) |
| `*VHF*.csv` | 콜사인별 로케이터(VHF) |
| `*EME*.txt` | EME 스테이션의 로케이터 |
| `groups.json`, `dxcc_matches_one_iota.json` | IOTA 공식 목록: 그룹 이름, 레퍼런스 확인, 레퍼런스 제안(아래 참조) |

데이터베이스는 시작할 때 백그라운드에서 읽습니다. **Impostazioni › Banche dati › Ricarica le banche dati**(설정 › 데이터베이스 › 데이터베이스 다시 읽기)로 다시 시작하지 않고 다시 읽을 수 있습니다.

**IOTA 목록.** iota-world.org의 공식 파일은 개인적·비상업적 용도로만 쓸 수 있어 패키지에 들어 있지 않으며, 프로그램이 스스로 내려받지도 않습니다. iota-world.org의 **Downloads** 페이지에서 직접 내려받으세요(**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**(설정 › 데이터베이스 › IOTA 목록: iota-world.org의 Downloads 페이지…)). 필요한 파일은 `groups.json`과 `dxcc_matches_one_iota.json`입니다. 이 파일들을 `dati` 폴더에 넣고(**Elenco IOTA: apri la cartella dove metterlo…**(IOTA 목록: 넣을 폴더 열기…)) 데이터베이스를 다시 읽으세요. 파일이 없으면 IOTA 입력란이 있는 콘테스트를 열 때 해결 방법이 담긴 경고가 한 번 나타납니다. 프로그램은 그래도 동작하지만, 그룹 이름과 레퍼런스 확인은 없습니다.

## 3. 메인 창

위에서 아래로:

| 영역 | 내용 |
|---|---|
| 메뉴 막대 | File, Modifica, Visualizza, Impostazioni, Aiuto(파일, 편집, 보기, 설정, 도움말). 오른쪽에 콘테스트 이름, 콜사인, UTC 시계. 그 옆에 필요할 때 진행 중인 휴식, 밴드 체류 시간, 콘테스트 종료 카운트다운(5장) |
| 무선기 표시줄 | 주파수, 모드 버튼, RUN/S&P, TUNE, 무선기 상태. 오른쪽에 이 스테이션의 밴드 중 콘테스트 밴드 |
| 패널 영역 | 로그, 수신 텍스트, QTC, 파셜 체크, 점수, 클러스터, 지도 |
| 입력 줄 | 콜사인, 교환 정보 입력란, 정보 3줄, 그리고 필요할 때 경고와 «Da finire»(마무리할 QSO) 목록. 오른쪽에 3행 × 4열의 F1–F12 매크로 |
| 상태 표시줄 | QSO, 점수, 멀티플라이어, QTC, ODX, 레이트. 총점. 앰프. 오른쪽에 송신 텍스트와 메시지 |

### 무선기 표시줄

- **주파수**(kHz), 무선기에서 읽어 옵니다. 무선기가 더 이상 응답하지 않으면 «CAT perso»(CAT 끊김)라는 문구와 함께 빨간색이 됩니다(10장). 옆에 빨간색으로 «PTT non rilasciato: controlla la radio»(PTT가 풀리지 않음: 무선기를 확인하세요)가 나타날 수 있습니다(10장). IC-9700에서 무선기의 SUB를 선택해 두면 아래 줄에 **ascolto 432,200 ⇄**(청취 432,200 ⇄)가 나타납니다: 로그, 번호, 로테이터는 MAIN에 남고, 클릭하면 둘이 서로 바뀝니다. 끝에 «?»가 있으면 두 수신기 중 어느 쪽이 밴드를 바꾸었는지 프로그램이 아직 모르는 것입니다(10장).
- **모드 버튼**. 클릭: 콘테스트 모드 중 다음 모드. HF에서는 콘테스트에 RTTY가 없어도 RTTY를 거쳐 갑니다(QSO가 0점이라는 알림이 나옵니다). 오른쪽 클릭: 모든 모드(CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). 규정에 없는 모드에는 «non previsto dal regolamento: QSO a 0 punti»(규정에 없음: QSO 0점)가 표시됩니다: 그 QSO는 멀티플라이어를 주지 않으며, 그 국과는 올바른 모드로 다시 교신할 수 있습니다. 사용 중인 밴드에서만 허용되지 않는 모드에는 옆에 «solo un avviso»(경고만)라고 적혀 있습니다: QSO는 그대로 기록됩니다. FM과 AM은 SSB로 셉니다.
- **RUN / S&P**. 클릭: 둘 사이 전환(Alt+U도 가능). RUN에서는 버튼이 노란색입니다. HF에서는 저절로도 바뀝니다: F1을 누르면 RUN이 되고, VFO를 돌려 CQ 주파수를 벗어나면 S&P로 넘어갑니다. **Ctrl+Q**는 CQ의 주파수와 모드로, RUN 상태로 돌아갑니다(5장).
- **TUNE**: 튜닝용 캐리어(10장). 튜닝 중에는 버튼 색이 바뀌고 초를 셉니다.
- **− 28 WPM +**(CW에서만, TUNE 옆): 마우스로 CW 속도 조절. 클릭하거나 휠을 돌릴 때마다 1 WPM, PgUp / PgDn은 2씩.
- **국 패널**(선택 사항): 표시줄 아래의 한 줄. 로테이터(10장 «로테이터»)나 IP-TRX-CTRL 원격 무선기가 있을 때만 나옵니다.
- **무선기 상태**: 무선기 이름과 연결 상태, 스플릿, RIT, 키어와 CW 속도, 로테이터 방위각, RTTY 오류.
- **콘테스트 밴드**(오른쪽, 최대 10개), 이 스테이션의 밴드 중에서(15장). 사용 중인 밴드는 강조됩니다. 입력 중인 콜사인에 대해 다른 밴드가 색으로 표시됩니다: 멀티플라이어, 신규, 중복(취소선). 밴드 클릭: 현재 모드에서 그 밴드에 마지막으로 사용한 주파수로 QSY, 없으면 대표 주파수로.

### 상태 표시줄

왼쪽: `QSO`, `Punti`(점수), `Molt.`(멀티플라이어), `QTC`, `ODX`(VHF), 최근 10 QSO 기준 `Rate`(레이트). 이어서 큰 글씨의 총점, 앰프 상태, 켜져 있으면 잡음 감소 `NR 1,2 %`(사용 중인 CPU; 클릭 = 켜기/끄기). 다시 듣기를 켜 두면 **↺ 30 s**도 있습니다(9장). 오른쪽: 마지막 송신 텍스트(`TX: …`, 음성에서는 `▶ F1 …`)와 프로그램 메시지. 메시지는 8초 후 사라집니다.

### 자동 배치

**Visualizza › Disposizione pannelli…**(보기 › 패널 배치…)가 «automatica»(자동, 기본값)일 때, 배치는 창 너비를 Caratteri e dimensione(글꼴과 크기)에서 고른 배율로 나눈 값에 따라 정해집니다:

| 너비 | 배치 |
|---|---|
| 1200 px 미만(컴팩트) | 왼쪽에 밴드맵. 그다음 로그, 디지털 모드에서는 그 아래에 수신 텍스트. 오른쪽에 탭: Check, QTC, Punti, Mappa(체크, QTC, 점수, 지도) |
| 1200–1700 px(중간) | 왼쪽에 밴드맵. 로그, 고정된 Check partial(파셜 체크), 탭(Mappa, QTC, Punti) |
| 1700 px 초과(와이드) | 왼쪽에 밴드맵. 가운데 로그, 그 아래 수신 텍스트와 QTC를 나란히. 오른쪽 위에 Check, 아래에 탭(지도를 쓰는 VHF 콘테스트에서는: 오른쪽 위에 큰 지도, 그 아래 탭에 Check와 Punti) |

VHF 콘테스트에서 지도는 선택 사항입니다: **Visualizza › Mappa nei contest VHF: sì/no — cambia**(보기 › VHF 콘테스트의 지도: 예/아니요 — 변경)(기본값 예).

열과 열 사이에는 마우스로 끌어 열(밴드맵, 로그, 체크, 점수/지도)을 넓히거나 좁히는 구분선이 있습니다. 고른 너비는 배치마다 저장됩니다.

**Testo ricevuto**(수신 텍스트) 패널은 디지털 모드(RTTY, PSK, FT8, FT4)와 디코더를 켠 CW에서만 나타납니다. **QTC** 패널은 QTC가 있는 콘테스트(WAE)에서만 나타납니다. 로케이터를 쓰는 콘테스트에서는 지도가 로케이터 지도가 됩니다. 로케이터 지도는 마우스로 끌어 옮기고, 휠로 확대/축소합니다(마우스 아래의 점은 그대로). 더블 클릭 = 다시 내 로케이터를 중심으로. 점을 클릭하면 QSO의 세부 정보가 15초 동안 표시됩니다: 콜사인, 시각, 밴드, 모드, 보낸 교환 정보와 받은 교환 정보, km, 점수, 보너스. 지도 제목에는 **Etichette**(레이블)(자리가 있을 때 그리드 이름)과 **Confini**(경계)(해안선과 국경, 존 지도에도 표시)가 있고, 선택은 저장됩니다. **Stati USA**(미국 주)를 고르면 50개 주(알래스카와 하와이는 아래 상자)가 표시되며, 교신한 주(받은 교환 정보 기준)는 초록색이고 아래에 개수가 나옵니다.

**점수 띠.** 무선기 띠 아래에 크게: QSO, 점수, 멀티플라이어(콘테스트에 있으면), QTC, 레이트. 무선기 띠의 무선기 상태 옆에는 VHF 콘테스트에서 **ODX**(콜사인과 km)가 표시되고 점수는 띠의 오른쪽에 나옵니다. HF에서는 **점수**가 표시됩니다. 로그의 마지막 열에는 새 멀티플라이어와, 보너스가 있는 콘테스트(IAC: 새 그리드)에서는 그 QSO로 얻은 보너스(예: «bonus +500 JN61»)가 표시됩니다.

**허용되지 않는 모드나 밴드.** 그 밴드에서 지금 쓰는 모드를 규정이 허용하지 않으면, 입력란 아래에 이유가 적힌 테두리 있는 줄이 나타납니다. 예: «⚠ 2 m FM: …». 경고일 뿐이며 QSO는 그대로 기록됩니다. FM이 10 GHz 이상에서 허용되는 콘테스트에서는 그 밴드에서 경고하지 않습니다. **Tasto Invio**(Enter 키)에서 끕니다(15장).

**콘테스트 종료.** 마지막 15분 동안 시계 옆에 «Fine fra 12 min»(12분 뒤 종료)이, 그다음에는 «GARA FINITA»(콘테스트 종료)가 나옵니다. 그 뒤에 한 QSO는 «(dopo la fine)»(종료 후) 표시와 함께 로그에 남고 0점입니다. 콘테스트의 날짜와 길이가 확실한 경우에만 그렇게 합니다. 시작 시각은 운용 시간 창(Ctrl+O)에서 고칩니다. **Tasto Invio**(Enter 키)에서 끕니다(15장).

**로그 줄 수.** 로그의 행을 오른쪽 클릭하면 그 QSO의 편집 창이 열립니다(확인은 저장, 취소는 그대로 둠; 어느 경우든 점수는 처음부터 다시 계산됩니다). 로그의 빈 부분을 오른쪽 클릭하면 표시할 행 수(전체, 최근 5, 10, 15, 20)를 고르는 메뉴가 열리며, 선택한 QSO에 대한 항목도 있습니다. 행에서 **Ctrl+오른쪽 클릭**하면 그 QSO에 대한 메뉴가 열립니다. **Visualizza › Righe del log: … — cambia**(보기 › 로그 줄 수: … — 변경)는 전체, 최근 5, 10, 15, 20줄을 차례로 전환합니다. 숫자를 고르면 로그가 그 줄 수만큼의 높이가 되고, 나머지 공간은 수신 텍스트와 워터폴에 쓰입니다.

### 영역별 사용자 배치

**Visualizza › Disposizione pannelli…**에서 **Personalizzata**(사용자 지정)를 체크하고 각 패널의 영역을 고릅니다:

| 영역 | 위치 |
|---|---|
| Sinistra(왼쪽) | 왼쪽 열 |
| Centro(가운데) | 가운데 위쪽 |
| Centro in basso(가운데 아래) | 가운데 아래쪽 |
| Destra in alto(오른쪽 위) | 오른쪽 열 위 |
| Destra in basso(오른쪽 아래) | 오른쪽 열 아래 |
| Nascosto(숨김) | 패널을 표시하지 않음 |

| 패널 | 기본 영역 |
|---|---|
| Log(로그) | Centro |
| Testo RTTY/CW(RTTY/CW 텍스트) | Centro in basso |
| QTC | Centro in basso |
| Check partial(파셜 체크) | Destra in alto |
| Punti(점수) | Destra in basso |
| Cluster(클러스터) | Sinistra |
| Mappa(지도) | Destra in basso |

같은 영역에 있는 여러 패널은 탭이 됩니다. 빈 영역은 사라집니다. 가운데가 없으면 마지막 열이 남은 공간을 차지합니다. 영역 사이의 구분선은 마우스로 끌 수 있으며 크기는 다음 실행에도 유지됩니다. **Ripristina le zone di serie**(기본 영역 복원)는 위 표의 상태로 되돌립니다.

> ℹ 참고: QTC를 «Nascosto»(숨김)로 해 두었어도 WAE에서 Ctrl+Z를 누르면 기본 영역으로 돌아옵니다.

### 글꼴과 크기

**Visualizza › Caratteri e dimensione…**(보기 › 글꼴과 크기…):

| 항목 | 기능 |
|---|---|
| Interfaccia(인터페이스) | 메뉴, 패널, 버튼, 창의 글꼴. 기본은 Inter(포함, 사선 0). 또는 시스템 글꼴 |
| Spaziatura fissa(고정폭) | 콜사인, 교환 정보 입력란, 로그, 수신 텍스트의 글꼴. 기본은 Roboto Mono(포함, 사선 0) |
| Dimensione(크기) | 80, 90, 100, 110, 125, 140, 160 %: 텍스트를 포함한 창 전체를 확대·축소 |
| Anteprima(미리 보기) | 고정폭 글꼴로 된 시험 줄 |

인터페이스 글꼴은 다음 실행부터 완전히 적용됩니다. 크기와 고정폭 글꼴은 즉시 적용됩니다(일부 입력란은 다음 실행부터).

**창의 부분별.** 전체 설정 아래에 창의 각 부분마다 한 줄씩 있는 표가 있습니다: 로그, Bandmap 및 cluster, Check partial, 수신 텍스트(RTTY/CW), 점수, QTC, 지도, 입력 줄(콜사인, 교환 정보 입력란과 그 아래의 정보 줄. F1–F12 키는 제외). 각각 **글꼴**(«come il resto»(나머지와 같게) = 전체 글꼴)과 그 부분의 주 텍스트(예: 체크 파셜의 콜사인이나 콜사인 입력란)에 대한 **크기**(포인트)를 고릅니다. «auto» = 기본 크기로, 괄호 안에 표시됩니다. 그 부분의 나머지(제목, 머리글, 입력란)는 비례해서 커지거나 작아지며, 밴드맵에 그려지는 콜사인과 지도의 글자도 마찬가지입니다. 미리 보기에서 선택을 확인할 수 있습니다. **Ripristina**(초기화)는 한 줄을 «come il resto / auto»로 되돌리고, **Ripristina tutte le sezioni**(모든 부분 초기화)는 모두 되돌립니다. 선택은 OK를 누르면 다시 시작하지 않고 바로 적용되며, 전체 크기(%)에 더해집니다.

**Tema**(테마)(Visualizza › Tema 메뉴(보기 › 테마))는 NBMODES-IC8TEM의 테마 6개 중 하나를 고릅니다: **Chiaro**(밝게), **Notte**(밤), **Nero**(검정), **Pastello azzurro**(파스텔 하늘색), **Malva**(연보라), **Scia meteorica**(유성 흔적)(Notte, Nero, Scia meteorica는 어두운 테마). 구분선 아래에는 YA-CONTEST 고유의 테마 3개도 있으며, 모두 어둡고 긴 운용을 위해 만들어졌습니다: **Arancione**(주황: 따뜻한 갈색 배경, 주황색 컨트롤, 황금빛 노란색 경고), **Verde**(초록: 짙은 녹색 콘솔, 두 번째 계열 멀티플라이어는 라임색), **Rosso**(빨강: 거의 검은 배경에 빨간 강조, 푸른빛이 적어 밤에 알맞음). 세 테마에서도 상태 색은 뚜렷이 구분됩니다: 새 콜사인은 하늘색(Rosso에서는 옅은 금색), 새 멀티플라이어는 빨강, 중복은 회색 취소선. 점이 사용 중인 테마를 표시합니다. 변경은 다시 시작하지 않아도 즉시 적용되며 밴드맵, 지도, 대화 상자에도 적용되고 저장됩니다. 기본 테마는 Notte입니다. 예전의 어두운 테마를 쓰던 사용자는 Notte를, 밝은 테마를 쓰던 사용자는 Chiaro를 쓰게 됩니다.

### 패널

**로그.** 열: UTC, Banda(밴드), Modo(모드), Nominativo(콜사인, 중복에는 «(dupe)»), Inviato(보낸 교환 정보), 이어서 콘테스트 라벨이 붙은 수신 항목별 열, Pt(점수), Molt.(새 멀티플라이어. QSO 하나가 여러 개를 가져오면 «×2», «×3»). Banda 열의 «⚠»는 CAT가 끊긴 채 한 QSO를, «(da completare)»(보완 필요)는 교환 정보가 완성되지 않은 채 저장한 QSO를, «(dopo la fine)»(종료 후)는 콘테스트가 끝난 뒤에 한 0점짜리 QSO를, «(loc. non confermato)»(로케이터 확인 안 됨)는 프로그램이 제안했을 뿐 들은 적이 없는 로케이터를 나타냅니다. 줄을 더블 클릭: QSO 편집. 줄을 오른쪽 클릭: 같음. Del: 물어본 뒤 선택한 QSO 삭제. 그 밖의 항목, 그중 **Locatore confermato**(로케이터 확인됨)와 **… è di…**(…의 국가는…)(올바른 국가, 5장)는 줄에서 Ctrl+오른쪽 클릭합니다. 로그를 클릭한 뒤에도 그냥 입력하면 됩니다: 문자, 숫자, Enter는 콜사인 입력란으로 돌아갑니다.

**파셜 체크.** 네 그룹: 입력한 문자열을 포함하는 MASTER.SCP/Master.dta 콜사인(완전히 같은 것은 색으로 표시), **N+1**(한 글자만 다른 콜사인, 모드별 전형적인 오류 순으로 정렬), **Nel log**(로그 안: 비슷한 콜사인의 최근 QSO, 현재 밴드의 것은 회색), **Call history / locatore**(콜 히스토리 / 로케이터). 콜사인 클릭: 콜사인 입력란으로 들어갑니다.

**밴드별·모드별 멀티플라이어**(**Visualizza › Moltiplicatori per banda e per modo…**(보기 › 밴드별·모드별 멀티플라이어…) 또는 **Ctrl+M**): 멀티플라이어 종류(국가, 존, IOTA, 도…)마다 표가 있는 창입니다. 교신한 각 값마다 이미 교신한 밴드와 모드(CW, SSB, DIG)의 열에 체크 표시가 있고, 아래에 합계가 있습니다. 멀티플라이어를 밴드별 **그리고** 모드별로 세는 콘테스트에서는 밴드 칸에 모드 글자가 있습니다: **C** = CW, **S** = SSB, **R** = RTTY(콘테스트가 디지털 모드를 둘 이상 허용하면 **D** = 디지털). 진한 글자 = 완료, 흐린 글자 = 없음. 마우스를 올리면 풀어 쓴 설명이 나옵니다. 이 글자는 ARI DX에도 있지만(C, S, R), 거기서는 멀티플라이어를 밴드마다 한 번만 셉니다. QSO마다 저절로 갱신되며, **Cerca**(검색) 입력란으로 거를 수 있습니다(예: DL, 14, EU-031). 각 표 아래에는 요약이 있습니다: 가능한 것 중 몇 개를 교신했는지, 그리고 집합이 알려져 있으면(도, 미국 주, 섹션 등 콘테스트의 목록, CQ 존 1–40과 ITU 존 1–90) 아직 없는 것의 목록입니다. IOTA에서는 공식 목록을 읽어 들였으면 대륙별(EU, AF, AS, NA, OC, SA, AN) 개수도 나옵니다. 밴드별로 세는 멀티플라이어(예: SP DX RTTY의 powiat, 약어 380개)에는 밴드별 줄도 있습니다. «20 m: lavorati 12 su 380, mancano 368»(20 m: 380개 중 12개 교신, 368개 남음): 클릭하면 그 밴드에서 아직 없는 것의 목록이 열립니다. 지도에서 **Isole IOTA**(IOTA 섬)를 고르면 목록의 모든 그룹 위에 교신한 그룹이 주황색으로 표시됩니다.

**레이트 추이**(**Visualizza › Andamento del rate…**(보기 › 레이트 추이…) 또는 **Ctrl+R**): QSO마다(그리고 30초마다, 최근 몇 분의 레이트는 새 QSO가 없어도 바뀌므로) 저절로 갱신되는 창입니다. 중복은 세지 않습니다.

- 위쪽에 QSO/시 단위의 레이트: **ultimi 10 QSO**(최근 10 QSO)와 **ultimi 100 QSO**(최근 100 QSO)(상태 표시줄과 같이, 그중 가장 오래된 QSO부터 지금까지의 시간으로 QSO 수를 나눈 값), **ultimi 60 minuti**(최근 60분), **ultimi 10 minuti**(최근 10분), 그리고 콘테스트의 **migliori 60 minuti**(최고 60분)와 **migliori 10 minuti**(최고 10분)를 끝난 시각과 함께 보여 줍니다.
- 위쪽 그래프: UTC 각 시간의 QSO를 **banda**(밴드)별, **modo**(모드)별 또는 **run / S&P**로 나눠 보여 줍니다(**Barre**(막대)에서 선택). 색은 고정이며 색을 잘 구별하지 못하는 사람도 구별할 수 있습니다. 밴드나 모드가 8개를 넘으면 나머지는 «altre»(기타)로 묶입니다. 어떤 시간 위에 마우스를 올리면 자세한 내용이 나옵니다: QSO, 점수, 새 멀티플라이어, 밴드/모드별 구분, run과 S&P, 누계, 그리고 있으면 같은 시각의 이전 로그.
- 아래쪽 그래프(같은 시간 축): **QSO**, **punti dei QSO**(QSO 점수) 또는 **punteggio**(점수)의 누계(**Cumulato**(누계)에서 선택). 점선은 최근 60분의 레이트로 콘테스트 끝까지 이어집니다.
- **Confronta con**(비교 대상): 로그 폴더에 있는 같은 콘테스트의 로그(보통 작년 것) 또는 **Altro file…**(다른 파일…). 시작부터의 시간으로 맞춘 파선으로 QSO 또는 점수 누계가 보입니다. **Togli**(빼기)로 숨깁니다.
- **Per banda**(밴드별)와 **Per modo**(모드별) 표: QSO, 점수, 새 멀티플라이어, 전체 대비 비율, 최근 1시간의 QSO.
- **Proiezione a fine contest**(콘테스트 종료 예측): 시작(첫 QSO의 정각)과 끝(정의에 규정상의 기간이 있으면 그로부터), 평균 레이트와 현재 레이트, 현재 레이트와 평균 레이트로 종료 시 몇 QSO가 될지, 그리고 지금의 멀티플라이어로 추정한 점수(실제로는 더 늘어나므로 보수적인 추정입니다).
- **Obiettivo**(목표): QSO 수나 점수를 적으면, 창이 얼마가 모자라는지와 끝까지 필요한 레이트를 현재 레이트와 비교해 알려 줍니다. 목표는 저장됩니다.

**점수.** 밴드별 표: QSO, 점수, 멀티플라이어 종류별 열. 이어서 합계, 총점, 계산식, (50 MHz 이상에서) **Media pt**(평균 점수)(QSO당 점수, 규정의 계산에 따름)와 **Media km**(평균 km)(멀티플라이어와 보너스 점수를 뺀 실제 평균 거리) 열, 중복, 최근 10 및 100 QSO 기준 레이트, 경과 시간.

**밴드맵과 클러스터.** 현재 밴드의 스팟(기본값은 최근 30분간)을 클릭할 수 있는 주파수 눈금 위에 보여 줍니다(11장).

**지도.** 패널의 드롭다운 메뉴에서 세 가지 보기를 고릅니다: **Locatori (VHF)**(로케이터), **Zone CQ**(CQ 존), **Zone ITU**(ITU 존). 처음 보기는 콘테스트에 따라 정해집니다.

- 로케이터: 교신한 그리드는 초록색, 250, 500, 750, 1000 km 원, QSO마다 선 하나(가장 긴 ODX는 노란색), 로테이터 방향, 찾는 스테이션은 보라색 작은 사각형, 아래에 ODX 표시. Stazione(스테이션)에 자기 로케이터가 있어야 합니다.
- 존: 교신한 존은 초록색, 입력 중인 콜사인의 존은 노란색인 세계 지도. 아래에 «zone lavorate: n/40»(교신한 존, 또는 n/90).

## 4. 콘테스트 열기와 Cabrillo 헤더

### 새 콘테스트

**File › Nuovo contest…**(파일 › 새 콘테스트…)는 콘테스트 목록을 엽니다. **Cerca**(검색) 입력란에 이름이나 Cabrillo 코드의 일부를 입력합니다. 목록은 콘테스트당 한 줄인 표입니다: **Data**(날짜, 다음에 열리는 날), **Contest**(콘테스트), **Cabrillo / titolo EDI**(Cabrillo / EDI 제목, 로그 파일에 쓰이는 이름), **Modi**(모드), **Bande**(밴드), **Ore**(시간). 열 제목을 클릭하면 정렬되고, 한 번 더 클릭하면 역순이 됩니다. 기본값은 오늘부터의 날짜순이며, 고른 정렬은 저장됩니다. 보통 글씨로 쓰인 날짜는 공표된 날짜입니다. **≈**는 콘테스트 규칙(예: «3월의 두 번째 온전한 주말»)으로 계산한 날짜라는 뜻으로, 확인이 필요합니다. 기울임꼴은 열리는 달만 알려진 콘테스트(«giorno da fissare»(날짜 미정))와, 맨 아래에 놓이는, 이미 지난 대회만 알려진 콘테스트입니다. 줄 위에 마우스를 멈추면 규정 본문이 나타납니다. 오른쪽에서 범위(**Tutti**(전체), **HF**, **VHF / UHF / SHF**)와 날짜(**Tutte le date**(모든 날짜), **Solo date accertate**(확정된 날짜만), **Prossimi 30 giorni**(앞으로 30일))를 고릅니다. 다른 나라 국에만 허용된 콘테스트나 내 나라에서는 점수를 얻을 수 없는 콘테스트는 **회색**으로 보이며 이름 옆에 이유가 붙습니다(예: «in classifica solo stazioni in Germania»(순위는 독일 국만), «da fuori W/VE non si fanno punti»(W/VE 밖에서는 점수 없음)). 나라는 **Stazione**(국)의 콜사인으로 정합니다. 선택은 여전히 가능합니다.

시작할 때 프로그램은 마지막 콘테스트와 마지막 로그를 다시 엽니다. 로그를 지정하지 않고 콘테스트를 열면 파일은 `CODICE_AAAA.yalog`가 됩니다. 그 로그를 찾을 수 없으면(USB 메모리, 네트워크 디스크 또는 클라우드가 아직 준비되지 않음) 멈추고 묻습니다: **Riprova**(다시 시도), **Scegli il log**(로그 선택) 또는 **Comincia un log nuovo**(새 로그 시작). 새 로그를 시작해도 이전 로그는 잊지 않습니다: 다시 나타나면 프로그램이 열겠느냐고 제안합니다.

**여러 회차나 저녁 세션으로 열리는 콘테스트.** 시작할 때 열린 로그의 회차가 끝났고 같은 콘테스트의 다른 회차가 진행 중이거나 6시간 안에 시작되면, 프로그램이 같은 정보로 새 로그를 저절로 열고 알려 줍니다. 이전 로그는 그대로 남으며 **File › Apri log…**(파일 › 로그 열기…)에서 찾을 수 있습니다. 최근 24시간 안에 직접 연 로그에는 적용되지 않습니다. 멀티 오퍼레이터이거나 날짜가 확실하지 않으면 알림만 나옵니다. **Dati e categoria**(정보와 부문)의 **Contest a tappe**(여러 회차 콘테스트) 항목에서 끕니다.

**시작하기 전의 기본 정보.** 콘테스트를 고르고 **Avanti**(다음)를 누르면(또는 더블 클릭하면) Cabrillo나 EDI에 들어갈 정보를 입력하는 창이 열립니다: 콜사인, 로케이터, 존, 출력, 안테나, 주소, 이 콘테스트의 교환 내용에 쓰이는 것(주/도, 섹션, IOTA, 회원 번호), 밴드와 모드, 이름, 이메일, 클럽, 운용자, 부문 또는 EDI 섹션. 그 콘테스트에서 지난번에 쓴 값이나, 없으면 공통 값이 이미 들어 있습니다. **Rimetti i dati di Impostazioni › Stazione**(설정 › 국의 정보로 되돌리기)를 누르면 공통 값으로 돌아갑니다. 콜사인을 바꾸면(예: EA8/IC8XYZ) 존이 다시 계산됩니다. 만들어질 파일의 이름은 로케이터 아래에 표시됩니다. **Apri il contest**(콘테스트 열기)는 로그를 만들고, **Annulla**(취소)를 누르면 이전 콘테스트가 그대로 열려 있습니다. 바로 이어서 **Controlla i messaggi**(메시지 확인)가 열립니다(6장).

**File › Apri log…**(파일 › 로그 열기…)는 기존 `.yalog` 로그를 엽니다. 콘테스트, 콜사인, 로케이터, 부문은 로그에 적혀 있으므로 그 로그를 만들 때의 값으로 돌아갑니다.

콘테스트를 열면:

- 현재 모드가 콘테스트 모드에 없으면 콘테스트의 첫 번째 모드로 바뀝니다.
- 밴드가 콘테스트 밴드가 아니면 콘테스트 밴드로 이동합니다.
- 교환 정보 입력란과 로그 열은 규정을 따릅니다.
- 헤더 정보와 부문은 그 콘테스트용으로 저장한 값으로 돌아갑니다.

### 로그 파일

`.yalog` 로그는 추가 전용 텍스트 파일입니다. 입력, 편집, 삭제, QTC가 각각 한 줄씩 즉시 디스크에 기록됩니다. 파일 이름은 `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` 형식이며, 예를 들어 `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog`입니다(«/»는 «-»로 바뀝니다). 그래서 같은 콘테스트의 두 로그, 예컨대 집에서 만든 것과 이동 운용에서 만든 것을 이름으로 구별할 수 있습니다. 로그가 열린 상태에서 콜사인이나 로케이터를 고치면 파일 이름도 바뀝니다(멀티 오퍼레이터에서는 제외). 첫 줄에는 로그의 기본 정보가 있습니다. 이전 버전으로 만든 로그는 이름을 그대로 유지하며, 처음 열 때 기본 정보가 들어갑니다. PC가 꺼져도 잃는 것은 최대 진행 중인 QSO 하나뿐입니다. 크래시로 반쯤 쓰인 줄은 다시 읽을 때 건너뜁니다. **File › Apri cartella dei log**(파일 › 로그 폴더 열기)로 폴더를 엽니다.

**같은 로그를 두 번 열었을 때.** 로그가 이 PC나 네트워크의 다른 PC에 있는 다른 YA-CONTEST에서 이미 열려 있으면, 여기서는 위쪽에 빨간 띠와 함께 **읽기 전용**으로 열립니다: 보고 내보낼 수는 있지만 기록, 편집, 삭제는 할 수 없습니다. 그래야 일련번호가 겹치지 않습니다. 여기서 쓰려면 다른 쪽을 닫고 띠에 있는 **Rileggi il log**(로그 다시 읽기)를 누르십시오. 읽기 전용으로 열린 쪽에서 바꾼 설정도 저장되지 않습니다. 두 YA-CONTEST가 서로 다른 로그를 열고 있으면 각자 그쪽에서 바꾼 설정만 저장합니다.

**더 새로운 버전으로 만든 로그.** 1.0부터는 로그마다 어느 버전의 YA-CONTEST로 만들었는지 기록됩니다. 더 새로운 버전의 로그를 열면(예: 업데이트하지 않은 두 번째 PC에서), 프로그램은 먼저 로그 옆에 사본 `…_versione-1-2-0.copia-data-ora.yalog`를 만들고, 위쪽의 노란 띠에 사본의 경로와 함께 알려 줍니다. 바로 작업할 수 있습니다: 이 버전이 모르는 데이터는 보이지 않지만, QSO나 QTC를 고쳐도 로그에 남습니다. 사본은 로그와 버전마다 하나뿐입니다. 사본을 만들지 못하면 띠에 이유가 나오고, 로그는 그대로 열립니다. 이 알림은 버전마다 나오는 것이 아니라 로그 형식이 실제로 바뀌었을 때만 나옵니다. **Impostazioni › Rete › Backup**(설정 › 네트워크 › 백업)의 **Log di una versione più nuova**(더 새로운 버전의 로그) 상자에서 없앨 수 있지만, 사본은 그래도 만듭니다.

### 이 콘테스트의 정보와 부문

**Impostazioni › Dati e categoria di questo contest…**(설정 › 이 콘테스트의 정보와 부문…)에는 Cabrillo, EDI, 온라인 점수의 헤더가 있습니다. 맨 위의 **Stazione in questo contest**(이 콘테스트의 국)는 이 콘테스트에서만 쓰는 콜사인과 로케이터입니다(기본값은 **Impostazioni › Stazione**(설정 › 국)의 공통 값. 예를 들어 특별 콜사인이나 이동 운용 로케이터). 무선기 띠에는 주파수 앞에 열려 있는 콘테스트의 콜사인과 로케이터가 표시됩니다. 새 콘테스트 전에 열리는 입력 창과 같은 정보이며, **열려 있는 로그에 속합니다**: 바꿔도 다른 로그에는 영향이 없습니다. 공통 값과 같은 항목은 **Impostazioni › Stazione**를 바꾸면 따라 바뀝니다.

와트가 고른 부문의 한도를 넘으면 창이 알려 줍니다: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.»(⚠ 1000 W는 부문 LOW의 한도(100 W)를 넘습니다: 실수라면 부문이나 와트를 고치세요.) 경고일 뿐입니다. 이미 QSO가 있을 때 출력, 존 또는 도를 바꾸면, 이전 교환 정보가 그대로인 QSO가 몇 개인지 다른 알림이 나옵니다: 로그는 저절로 바뀌지 않습니다.

| 항목 | 기능 |
|---|---|
| Nome, Email, Club(이름, 이메일, 클럽) | 로그 헤더 |
| Operatori (multi-op)(운용자, 멀티 오퍼레이터) | 운용자들의 콜사인 |
| Operatore(운용자) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza(어시스트) | NON-ASSISTED, ASSISTED(클러스터, RBN, 스키머를 쓰는 경우) |
| Banda(밴드) | ALL 또는 단일 밴드(VHF/UHF/SHF도 가능, 예: 20M, 2M, 432) |
| Potenza(출력) | HIGH, LOW, QRP(한도는 규정에 따름) |
| Modo(모드) | MIXED, CW, SSB, RTTY, DIGI, FM. 단일 모드 콘테스트에서는 그 콘테스트의 모드가 적용됨 |
| Trasmettitori(송신기) | ONE(멀티 싱글), TWO(멀티 투), LIMITED, UNLIMITED(멀티 멀티), SWL |
| Stazione(스테이션) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay(오버레이) | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo(시간) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS(규정에 있는 경우에만) |
| Progressivo(일련번호) | 읽기만 가능: 콘테스트와 부문에 따라 하나로 이어지거나 밴드마다 001부터 |
| Controllo della categoria(부문 검사) | **Prima dell'invio controlla i QSO fuori dalla categoria**(제출 전에 부문 밖의 QSO 확인): 기본으로 켜짐, 모든 콘테스트에 적용. 켜면 Cabrillo의 신고 점수는 내 부문의 점수, 끄면 로그 전체의 점수(14장) |
| Promemoria d'invio(제출 알림) | **All'avvio ricordami i log ancora da mandare**(시작할 때 아직 보내지 않은 로그 알리기): 기본으로 켜짐, 모든 콘테스트에 적용(14장) |
| Contest a tappe(여러 회차 콘테스트) | **All'avvio apri un log nuovo se ne comincia un'altra**(다른 회차가 시작되면 시작할 때 새 로그 열기): 기본으로 켜짐, 여러 회차나 저녁 세션으로 열리는 모든 콘테스트에 적용 |

부문은 멀티 오퍼레이터에서 송신 규칙을 고를 때도 쓰입니다(12장). 오버레이 **CLASSIC**(CQ WW와 CQ WPX)에서는 프로그램이 일반 점수와 함께 Classic 점수도 스스로 계산합니다(5장, *Ore di attività e pause*(운용 시간과 휴식)). 부문에 CLASSIC이라는 단어가 없으면 계산하지 않습니다. Cabrillo에는 고른 부문이 들어갑니다. IOTA에서는 이미 저장된 DXPEDITION이라는 단어가 그대로 유지됩니다.

**국 로그.** **File › Log di stazione**(파일 › 국 로그)는 콘테스트 밖에서 매일 쓰는 로그를 엽니다. 파일은 `STATION_log.yalog` 하나뿐이며 끝이 없습니다. 점수도 멀티플라이어도 중복도 없습니다. 콜사인, 리포트, 이름, QTH, 메모를 입력합니다. 입력란 아래에는 «Mai collegato»(교신한 적 없음) 또는 그 국과 몇 번, 언제 교신했는지가 표시됩니다.

**File › Copia questo contest nel log di stazione**(파일 › 이 콘테스트를 국 로그에 복사)는 열려 있는 콘테스트의 QSO를 추가하며, 이미 있는 것은 건너뜁니다.

## 5. QSO 입력

### 콜사인 입력란과 교환 정보

콜사인을 입력합니다. 모두 자동으로 대문자가 됩니다. 3글자부터 입력란 아래에 세 줄이 나타납니다:

1. 엔티티, 대륙, CQ 존, 거리(km)와 방위각.
2. **DOPPIO su questa banda**(이 밴드에서 중복, 회색), 또는 **Nuovo moltiplicatore: …**(새 멀티플라이어), 또는 **Nuovo · n punti**(신규 · n점). 콜사인은 N1MM처럼 색이 붙습니다: 서로 다른 멀티플라이어를 2개 이상 주면(예: CQ 존과 엔티티) **초록**, 1개면 **빨강**, 중복이면 취소선.
3. QRZ.com이 켜져 있으면 이름, 도시, 로케이터, QSL 매니저, LoTW(13장).

교환 정보 입력란은 콘테스트에 따라, 그리고 규정에 있으면 콜사인(예: W/VE 또는 DX)에 따라 바뀝니다. 입력 줄에서는 콜사인 다음에 먼저 보내는 내용이 옵니다: **RST tx**(바꿀 수 있음, 예를 들어 CW/SSB 혼합 QSO에서)와, 콘테스트에서 요구하면 굵은 글씨의 **번호**와 그 밖에 보내는 데이터. 그다음에 받는 내용(**RST rx**, 번호, 로케이터, 멀티플라이어)이 옵니다. RST 입력란은 자동으로 599(음성에서는 59)가 채워지고 모드 전환을 따라갑니다: CW에서 SSB로 바꾸면 599는 59가 되고 그 반대도 마찬가지입니다(직접 쓴 59/599 이외의 리포트는 그대로 남습니다). 프로그램은 이미 알려진 교환 정보를 다음 순서로 제안합니다: **이 콘테스트의 로그**(그 국과의 가장 최근 QSO), **콜 히스토리**, 그리고 CQ 존과 ITU 존은 **cty.dat**. 존을 고치면 고친 값이 유지됩니다. 이동하는 국(/M, /MM, /AM, /R)의 위치는 로그에서 다시 제안하지 않습니다. IARU HF에서는 협회 국이 약어(DARC, R1…)를 보냅니다: 입력란은 ITU 존 대신 이를 받아들이며, DA0HQ 같은 국에는 존을 제안하지 않습니다. 프로그램이 제안한 값(로그, 콜 히스토리, 존, IOTA, 로케이터)은 입력란에서 Space, Tab 또는 Enter로 확인하거나 다시 입력할 때까지 **회색 기울임꼴**로 표시됩니다. 이렇게 직접 들은 것과 프로그램이 예상한 것을 구별합니다. 로그 기록은 멈추지 않습니다. 콜사인을 바꾸면 확인하지 않은 값은 갱신되거나 지워집니다.

**입력란 이동.** Space 또는 Tab: 다음 입력란. 콜사인, RST tx, RST rx, 번호, 로케이터를 모두 거칩니다. Shift+Tab: 이전 입력란. 두 리포트에서는 둘째 자리가 이미 선택되어 있습니다: `2`를 누르면 59가 52가 됩니다. 곧바로 번호로 가고 싶으면 **Impostazioni › Radio, keyer e audio… › Tasto Invio**(설정 › 무선기, 키어, 오디오… › Enter 키)에서 **Con Spazio: Salta i rapporti già scritti**(Space 키: 이미 적힌 리포트 건너뛰기)를 켜십시오. Tab은 언제나 모든 입력란을 거칩니다.

**리포트 바꾸기.** 어느 입력란에서든 **Alt+V**는 받은 리포트로, **Alt+Shift+V**는 보낸 리포트로 가며 둘째 자리가 이미 선택되어 있습니다. Enter, Space 또는 Tab을 누르면 있던 곳으로 돌아갑니다. 리포트 끝에 **s**(scatter), **a**(aurora) 또는 **m**(multipath)을 적을 수 있습니다: `59s`.

**국 바꾸기.** 다른 국을 고르면(스팟, 수신 텍스트나 체크 파셜의 콜사인) 입력 줄이 지워지고 처음부터 다시 시작합니다. 콜사인만 고치는 중이면 이미 적은 교환 정보는 남습니다. 완성되었지만 아직 기록하지 않은 QSO는 클릭 한 번으로 잃지 않습니다: 처음에는 «⚠ QSO con … completo ma non registrato»(⚠ …와의 QSO가 완성되었지만 기록되지 않았습니다)가 나타나고, 5초 안에 같은 명령을 다시 해야만 넘어갑니다.

**축약 숫자.** **Numeri abbreviati**(축약 숫자)가 켜져 있으면(기본값, 15장) 일련번호에 N = 9, T 또는 O = 0, A = 1로 입력할 수 있습니다. «1TN»은 입력하는 동안 109가 됩니다. 로그에는 숫자로 기록됩니다.

### 자유 입력: 한 줄에 QSO 전체

TACLog처럼 모두 한 줄에 쓰고 싶으면 **Impostazioni › Radio, keyer e audio… › Tasto Invio**(설정 › 무선기, 키어, 오디오… › Enter 키)에서 **Scrittura libera**(자유 입력)를 켜십시오(기본값은 꺼짐). 콜사인 입력란에 조각들을 순서와 상관없이 공백으로 구분해 적습니다: `IK1ABC JN45OM 59R 014`. 아래에 각각이 어디로 들어가는지 나옵니다: 의심스러운 것은 주황색, 알아듣지 못한 것은 빨간색입니다.

- **Space**는 조각을 구분하고, **Tab**은 조각을 입력란에 넣고 그곳으로 이동하며, **Enter**는 조각마다 제 입력란에 넣고 QSO는 평소처럼 이어집니다.
- 알아듣지 못한 조각은 줄에 남고, Ctrl+Enter로도 QSO가 기록되지 않습니다. 고치려면 그 조각을 다시 적으십시오.
- 의심스러운 조각이 있으면 기록하려면 Enter를 한 번 더 눌러야 합니다.

| 입력 | 의미 |
|---|---|
| `59R` | 받은 리포트 59 |
| `59SR`, `59AR`, `59MR` | 받은 리포트, scatter, aurora 또는 multipath 경유 |
| `59SS`, `59AS`, `59MS` | 보낸 리포트, scatter, aurora 또는 multipath 경유 |
| `59S` | 받은 리포트, scatter 경유. 5 GHz 미만에서는 «보낸»을 뜻할 수도 있으므로 의심스러운 것으로 봄 |
| `45` | 번호. 리포트라면 `45R`로 입력 |

### Enter: ESM 또는 CT/QARTest 방식

**Impostazioni › Radio, keyer e audio… › Tasto Invio**(설정 › 무선기, 키어, 오디오… › Enter 키)에서 고릅니다. 기본은 ESM입니다.

운용 중에 켜고 끄려면 RUN 옆의 **ESM** 버튼을 씁니다: 초록 = 켜짐. ESM이 켜져 있으면 다음 Enter로 송신될 F 버튼에 테두리가 생깁니다. CW, RTTY, 음성에서 동작합니다.

**RUN에서 S&P로 자동 전환**(HF에서만. **Run/S&P automatico**(자동 Run/S&P)로 끕니다, 15장). F1은 RUN으로 바꾸고 CQ 주파수를 밴드마다 하나씩 기억합니다. VFO를 CW와 RTTY에서 300 Hz, 음성에서 1 kHz 넘게 돌리면 S&P로 넘어갑니다. 스플릿은 세지 않습니다. **Ctrl+Q**를 누르거나 밴드맵의 **CQ** 표시를 클릭하면 CQ의 주파수와 모드로, RUN 상태로 돌아갑니다. 버튼이나 Alt+U로 직접 바꾸면 F1을 다시 누를 때까지 직접 정한 상태가 유지됩니다. 주파수가 바뀌면 자동 CQ가 멈춥니다.

**ESM(N1MM과 같음)**, RUN일 때:

| 상황 | Enter 동작 |
|---|---|
| 콜사인 입력란이 비어 있음 | F1(CQ) |
| 중복 콜사인 | 다른 국과 같음: 다시 부르는 국은 내가 로그에 없는 경우가 많습니다. **Lavora i doppi in RUN**(RUN에서 중복 국과도 교신)을 끄면(15장): «QSO B4»가 있는 키(기본 F7) |
| 교환 정보 미완성 | F5 + F2(상대 콜사인과 교환 정보), 포커스는 다음 입력란으로 |
| 그 콜사인에 이미 응답했고 커서가 아직 빈 교환 정보 입력란에 있음 | F8(AGN): 다시 보내 달라고 요청 |
| 위와 같지만, 로케이터를 쓰는 콘테스트에서 로케이터만 또는 번호만 빠짐 | «LOC?», 또는 텍스트나 라벨에 «NR?»이 있는 키(기본 F9): 빠진 것만 요청 |
| 교환 정보 완성 | F3(TU) 송신 후 QSO 기록 |
| 교환 정보는 완성되었지만 응답한 뒤에 콜사인을 고침 | F5 + F3(올바른 콜사인과 TU) 송신 후 QSO 기록 |
| 이전 국 위에 다른 국을 입력함 | 새 국에 F5 + F2. 이전 국의 교환 정보는 지워짐 |

S&P일 때:

| 상황 | Enter 동작 |
|---|---|
| 콜사인 입력란이 비어 있음 | 아무것도 하지 않음 |
| 커서가 콜사인에 있음 | F4(내 콜사인), 누를 때마다. 커서는 그 자리에 남음 |
| 커서가 교환 정보에 있고 아직 미완성 | F4(내 콜사인) |
| 커서가 교환 정보에 있고 완성됨(제안된 값뿐이어도) | F2(교환 정보) 송신 후 기록 |
| 교환 정보가 완성된 상태에서 Ctrl+Enter | F2(교환 정보) 송신 후 기록, 어느 입력란에서든 |

상대 국이 응답하면 Space나 Tab으로 교환 정보로 가십시오. 따라서 응답을 받은 뒤에는 직접 정할 때만 다음으로 넘어가며, 프로그램이 제안한 교환 정보만으로는 아무것도 저절로 기록되지 않습니다.

**S&P에서 VFO를 돌렸을 때**(HF에서만). 입력했지만 아직 부르지 않은 국에서 벗어나면 콜사인이 입력란에서 지워지므로, 어떤 국을 다른 국의 주파수로 기록하는 일이 없습니다. 그 국은 밴드맵의 원래 자리에 «non chiamata»(호출 안 함)라는 흐린 표시와 함께 남습니다. 교환 정보를 이미 적었으면 아무것도 건드리지 않습니다. **Cambio di stazione in S&P**(S&P에서 국 변경)로 끕니다(15장).

**QSO가 로그에 들어가는 때.** QSO는 이를 마치는 메시지가 실제로 나갈 때 기록됩니다. 메시지가 나가지 않으면(무선기나 포트 연결 끊김, PTT가 준비되지 않음, 송신 금지, 시작 전에 Esc) 입력란은 채워진 채로 남고 «⚠ … non registrato, il messaggio non è partito»(⚠ …을(를) 기록하지 않음, 메시지가 나가지 않음)가 나옵니다: Enter를 다시 누르거나, 그래도 기록하려면 **Ctrl+Enter**를 누르십시오. 메시지가 이미 나가는 중에 Esc를 누르면 QSO는 로그에 들어가 있고 프로그램이 이를 알려 줍니다. 송신할 것이 없으면 바로 기록합니다.

음성에서 F5 + F2는 PTT를 누른 채로 두 음성 메시지를 연달아 보냅니다.

**LOC?와 NR?** 음성에서는 메시지에 WAV 파일이 없거나 «NR?»이라는 키가 없으면 아무것도 송신하지 않고, 말로 요청하라는 알림이 나옵니다: «Manca il numero: chiedilo a voce»(번호가 빠졌습니다: 말로 요청하세요). 프로그램이 요청하게 하려면 WAV 파일을 고르고 그 라벨에 `NR?`을 적으십시오. CW와 RTTY에서는 «LOC?» 메시지가 비어 있거나 «NR?»이 있는 키가 없으면 AGN이 나갑니다. 언제나 AGN을 보내려면 **Manca un pezzo**(한 조각이 빠졌을 때)를 끄십시오(15장).

**CT/QARTest 방식**: 교환 정보가 완성되면 Enter로 QSO를 기록합니다. Ins = 상대 콜사인과 교환 정보, +(숫자 키패드의 +도) = F3(TU) 송신 후 기록. 입력란이 하나라도 비어 있으면: «⚠ manca …: QSO non registrato»(⚠ … 없음: QSO를 기록하지 않았습니다).

**Ins** 키는 ESM 방식에서도 «상대 콜사인 + 교환 정보»를 보냅니다.

**기록한 뒤의 «NR?».** 콜사인 입력란이 비어 있을 때 F2, Ins와 일련번호가 든 그 밖의 메시지는 마지막으로 기록한 QSO의 교환 정보를 그 번호 그대로 다시 보냅니다(F1과 F3은 제외). 음성에서는 말로 다시 불러 줄 번호가 아래쪽 막대에 나옵니다: «Ripeto 123 a …»(…에 123 다시 보냄).

### 대기 중인 콜사인(Alt+A)

RUN 중에 두 국이 동시에 부릅니다: 첫 번째 콜사인을 입력하고 **Alt+A**(또는 **Modifica › Metti in attesa il nominativo scritto**(편집 › 입력한 콜사인을 대기에 두기))를 누르십시오. 콜사인은 «In attesa»(대기 중) 줄로 가고 입력란이 비어 다른 국과 교신할 수 있습니다. QSO를 기록하면 대기 중인 첫 콜사인이 **저절로 입력란에** 들어갑니다: 아무것도 송신하지 않으며, 응답은 직접 Enter로 합니다. CW, SSB, RTTY에서 쓸 수 있고, CW와 RTTY에서는 수신 텍스트의 콜사인을 **Ctrl + 클릭**해도 됩니다.

- 대기 중인 콜사인 **클릭**: 바로 입력란으로. **오른쪽 클릭**: 제거. 색은 밴드맵의 색과 같습니다.
- 이미 교신한 국은 알림과 함께 들어갑니다. **Lavora i doppi in RUN**(RUN에서 중복 국과도 교신)을 끄면(15장) 들어가지 않습니다.
- 그 국의 교환 정보를 이미 적었으면 콜사인은 입력란에 남습니다.
- 모드를 바꾸거나, 1 kHz 넘게 옮기거나, S&P로 넘어가면 줄이 비워집니다.

**메시지 하나로.** RTTY에서 대기 중인 국이 있으면, QSO를 마치는 Enter가 F3 대신 다음 국까지 부르는 메시지 하나를 보냅니다: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. CW에서는 **Nominativi in attesa in CW**(CW에서 대기 중인 콜사인)를 켰을 때만 그렇게 합니다(15장): `DL1ABC TU NOW OK2XYZ 5NN 124`. 음성에서는 하지 않습니다.

**VHF에서 중간에 끊긴 QSO.** 50 MHz 이상에서, 어떤 국에 이미 응답했거나 무언가를 받아 적었는데 신호가 사라지면 **Alt+A**가 그 국을 입력란 아래의 **Da finire**(마무리할 QSO) 목록에 넣습니다. S&P에서는 언제나 그곳으로 갑니다. 번호는 다시 비게 됩니다: 그 국이 다시 부르면 새 번호를 받습니다.

- 콜사인 **클릭**: 주파수, 모드와 받아 적었던 내용이 제자리로 돌아옵니다. 프로그램이 알아듣지 못한 조각도 마찬가지입니다.
- **오른쪽 클릭**: 그때의 방향으로 **Gira l'antenna a …°**(안테나를 …°로 돌리기), 또는 **Togli dall'elenco**(목록에서 제거). 안테나는 여기서 눌렀을 때만 돕니다.
- 여섯 개까지 보이고, 나머지는 **altri … ▾**(…개 더 ▾)에 있습니다.
- 목록은 프로그램을 닫아도 남습니다. 그 밴드에서 QSO를 기록하면, 콜사인을 고친 경우에도, 그 국은 목록에서 빠집니다. 그 기록을 취소하면 로그가 열려 있는 동안에는 목록으로 돌아옵니다. IAC 그룹 운용에서는 각자 자기 것만 봅니다.

### 기록 전 검사

기록하기 전에 프로그램은 입력란을 검사합니다:

| 입력란 | 검사 |
|---|---|
| 로케이터 | 6글자(또는 8글자, 규정이 허용하면 4글자), 유효할 것 |
| 4글자 그리드 | 콘테스트가 그리드를 요구하면 유효할 것(예: JN61). 6글자를 요구하면 QSO는 Ctrl+Enter로만 기록되고 완성할 때까지 0점. 50 MHz에서 제1지역 밖의 국은 4글자로 충분 |
| 일련번호 | 숫자만, 최대 5자리 |
| CQ 존 | 1–40 |
| ITU 존 | 1–90(IARU HF에서는 협회 약어도) |
| 목록이 있는 입력란 | 값이 허용 목록(도, 주, 섹션…)에 있을 것 |

UBA 콘테스트(UBA DX, PSK63, Spring, ON Contest)에서는 **목록에 없는 UBA 섹션**이 기록을 막지 않습니다: QSO는 쓴 그대로 기록되고 입력란 아래에 «⚠ sezione … non in elenco — accettata come scritta»(섹션 …이 목록에 없음 — 쓴 그대로 받아들임)가 나타납니다. 이 QSO는 다시 볼 QSO에도 들어갑니다(File › Verifica del regolamento(파일 › 규정 검사)). «XXX»(비회원)는 목록에 있으므로 경고는 없지만, UBA DX에서는 멀티플라이어가 되지 않습니다. 벨기에 특별 콜사인(OR, OS, OQ, OP0…)은 별도 프리픽스로 세며, WPX와 같은 방식으로 계산합니다(OR50UBA → OR50, OS0S → OS0).

ARRL 콘테스트(10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day와 QSO 파티의 주, 도, 섹션도 마찬가지입니다: 목록에 없는 약어는 쓴 그대로 경고와 함께 기록되지만, 고칠 때까지 **멀티플라이어를 주지 않습니다**. 같은 곳을 가리키는 약어는 하나로 셉니다: PQ와 QC, PEI와 PE, NWT와 NT, 그리고 거의 모든 곳에서 NL과 NF.

입력란에 문제가 있으면 QSO가 기록되지 않습니다. 메시지가 문제를 알려 주고 포커스가 그 입력란으로 갑니다. **Ctrl+Enter**는 그래도 기록합니다.

**교환 정보가 미완성**이면 Ctrl+Enter를 눌렀을 때 «QSO incompleto»(미완성 QSO) 창이 열립니다: 무엇이 빠졌는지, 그리고 이대로는 QSO가 0점이라는 것을 알려 줍니다. **Salvalo lo stesso (S)**(그래도 저장(S))는 «(da completare)»(보완 필요) 표시와 함께 로그에 넣고, **Non salvarlo (N)**(저장하지 않음(N))는 그만두며, Esc는 입력란으로 돌아갑니다. **Impostazioni › Radio, keyer e audio… › QSO incompleto**(설정 › 무선기, 키어, 오디오… › 미완성 QSO)에서 **Salva e consuma il numero**(저장하고 번호 사용)를 고를 수 있습니다: 묻지 않고 바로 저장합니다. 어느 경우에도 송신하지 않습니다. 보완이 필요한 QSO가 있어도 나중에 한 제대로 된 QSO는 중복이 되지 않으며, 보완하면 점수를 되찾습니다.

**의심스러운 콜사인.** 콜사인이 데이터베이스에 없고 비슷한 것이 있으면, 입력을 멈추거나 입력란에서 나가자마자 입력란 아래에 «… non è nel database; forse …»(…은(는) 데이터베이스에 없습니다. 아마 …)가 나타납니다. 경고일 뿐이며 Enter를 막지 않습니다.

**알 수 없는 국가와 이동국.** 입력란 아래에는 cty.dat가 콜사인을 알아보지 못할 때 «paese sconosciuto: controlla il nominativo»(알 수 없는 국가: 콜사인을 확인하세요)가, 그 국이 /P, /QRP, /M 또는 /A가 붙거나 붙지 않은 상태로 이미 로그에 있을 때 «già collegato come IK1ABC alle 12:34»(12:34에 이미 IK1ABC로 교신함)가 나타날 수도 있습니다. **Tasto Invio**(Enter 키)에서 끕니다(15장).

그다음에는 Enter를 한 번 더 요구하는 **소프트 경고**가 있습니다:

- 그 콜사인의 알려진 로케이터와 다름(VHF 콘테스트 밖에서; VHF는 아래 참조).
- 일련번호가 최근 2시간 동안 받은 것보다 훨씬 큼(최소 10 QSO 필요);
- 주파수가 모든 밴드 밖(«… kHz è fuori da ogni banda: nel log andrebbe nei …»(… kHz는 모든 밴드 밖입니다: 로그에는 …(으)로 들어가게 됩니다)).
- 있을 수 없는 리포트(예: 95);
- 중간까지만 입력한 콜사인(예: «IK8?»);

- IOTA: 목록에 없는 레퍼런스, 콜사인과 다른 DXCC 엔티티의 레퍼런스, 또는 그 콜사인에 대해 알려진 것(로그, 콜 히스토리, 클러스터 스폿, 엔티티에서)과 다른 레퍼런스.

첫 번째 Enter에서 경고가 나타납니다(노란색, «Invio di nuovo per registrare» = 기록하려면 Enter를 다시). 두 번째 Enter에서 QSO가 기록됩니다.

**VHF 콘테스트: 로케이터 확인.** 로케이터를 교환하는 콘테스트(50 MHz 이상)에서 받은 로케이터가 이 로그에 있는 같은 국과의 이전 QSO, 콜 히스토리, 또는 데이터베이스(MasterVHF.dta, CALL3, EME/GHz, vhf.csv)와 맞지 않으면, 기록하기 전에 짧은 질문이 나타납니다. 예: «JN61FW atteso (call history): registro JN61FX?»(JN61FW 예상(콜 히스토리): JN61FX로 기록할까요?). **Enter** = 예, 쓴 로케이터로 QSO를 기록합니다. **Esc** = 아니요, 로케이터 입력란으로 돌아가 고칩니다. 국이 여러 스퀘어에서 알려져 있고 쓴 로케이터가 그중 하나이면 묻지 않습니다. 특이한 거리는 교신 중에는 알리지 않고, 규정 검사에서만 알립니다.

**로케이터와 국가.** 그 그리드에 그 국가의 국이 알려져 있지 않으면 입력란 아래에 예를 들어 «JN41: qui non si conoscono stazioni DL»(JN41: 여기에 알려진 DL 국이 없습니다)이 나타납니다. Enter를 막지 않으며, 달 반사 콘테스트에서는 나오지 않습니다.

**한 번도 듣지 못한 로케이터.** 로케이터가 아직 회색, 즉 프로그램이 제안한 상태로 기록하면 QSO에 «(loc. non confermato)»(로케이터 확인 안 됨) 표시가 남습니다. 확인하려면 기록하기 전에 Space, Tab 또는 Enter로 그 입력란을 지나십시오. 나중에는 **Locatore confermato**(로케이터 확인됨)(QSO에서 Ctrl+오른쪽 클릭)를 쓰거나 **Modifica QSO**(QSO 편집)에서 표시를 없앱니다. 표시는 내 로그에만 남고 제출하는 파일에는 나가지 않습니다.

### IOTA: 그룹과 다른 모드의 멀티플라이어

IOTA 입력란이 있는 콘테스트(RSGB IOTA)에서:

- 입력란에 레퍼런스가 있으면 입력란 아래 첫 줄에 **레퍼런스 · 그룹 이름**이 나타납니다(예: «EU-017 · Eolie (Aeolian) Islands»). `dati` 폴더에 IOTA 목록이 있어야 합니다(2장);
- 콜사인을 입력하면 비어 있는 IOTA 입력란이 예상 레퍼런스로 저절로 채워집니다: 먼저 콘테스트 로그, 다음 콜 히스토리, 다음 코멘트에 레퍼런스가 있는 마지막 클러스터 스폿, 마지막으로 DXCC 엔티티가 IOTA 그룹 하나에만 해당하면 그것(예: G = EU-005). 직접 고치면 고친 값이 남습니다;
- 경고는 노란색: 없는 레퍼런스, 다른 DXCC 엔티티의 레퍼런스, 예상과 다른 레퍼런스;
- 같은 멀티플라이어를 밴드별 **그리고 모드별**로 세는 콘테스트(IOTA: CW와 SSB)에서는, 레퍼런스를 한 모드에서는 교신했지만 다른 모드에서는 하지 않았으면 예를 들어 «IOTA EU-005 lavorata in CW su 20 m, manca in SSB»(IOTA EU-005, 20 m CW에서 교신, SSB 없음)가 나타납니다: 음성으로 QSY를 요청하거나, 그 국이 SSB로 옮길 때 기억해 둘 때입니다.

### 콜사인 입력란의 명령

입력하고 Enter를 누릅니다:

| 입력 | 결과 |
|---|---|
| kHz 단위 주파수(예: `14025.3`) | 그 주파수로 QSY |
| 1000 미만 주파수(예: `025.3`) | 같은 밴드 안에서 QSY: 현재 MHz 부분 유지 |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | 모드 변경 |

### 중복, 멀티플라이어, 점수

점수는 QSO, 편집, 삭제 때마다 자동으로 재계산됩니다. 중복은 «(dupe)»를 붙여 로그에 남고 0점입니다.

**CQ WW의 /MM 국(CW, SSB, RTTY).** 해상 이동국에는 국가가 없습니다: 존 멀티플라이어로만 세고 국가로는 절대 세지 않으며, 경고도 없습니다. 존은 받은 것을 씁니다(본국 콜사인의 존을 제안하지 않고 cty.dat와 비교하지도 않습니다). 점수는 그 존의 대륙으로 셉니다(존 15의 I2XYZ/MM은 이탈리아 국에게 1점이며, 같은 국가처럼 0점이 아닙니다). 두 대륙에 걸친 존(20, 28, 40)과 존이 없는 /MM은 다른 대륙으로 셉니다. WPX에서 /MM은 프리픽스를 바꾸지 않습니다. 보내는 일련번호는 지금까지 보낸 최대값 + 1이므로 삭제 후에도 반복되지 않습니다. 하나로 이어지는지 밴드마다 001부터 시작하는지는 콘테스트 규정이 정합니다(IARU R1 VHF/UHF/µW와 거의 모든 km 방식 VHF 콘테스트: 밴드별; Field Day di Ferragosto: 하나로 이어짐). 일부 콘테스트에서는 **부문**에 따라 다릅니다: CQ WPX의 multi-two와 multi-multi, ARI DX와 Russian DX의 multi-multi, OK-OM DX의 multi-two, Trans-Tasman의 multi-multi에서는 밴드마다 001부터 다시 시작하고, 나머지 부문에서는 하나로 이어집니다. 설정은 **Impostazioni › Dati e categoria di questo contest**(설정 › 이 콘테스트의 정보와 부문)의 «Progressivo»(일련번호) 줄에서 볼 수 있습니다.

### 로그 수정

| 작업 | 방법 |
|---|---|
| QSO 편집 | 줄을 더블 클릭, 또는 **Modifica › Modifica QSO selezionato (o l'ultimo)**(편집 › 선택한 QSO(또는 마지막 QSO) 편집) |
| QSO 삭제 | 줄에서 Del, 또는 **Modifica › Cancella QSO selezionato**(편집 › 선택한 QSO 삭제). 프로그램이 확인을 요구함 |
| 마지막 변경 취소 | **Ctrl+Shift+Z**, 또는 **Modifica › Annulla ultima modifica al log**(편집 › 로그의 마지막 변경 취소) |
| 입력 줄 지우기 | **Alt+W** |
| 콜사인에 올바른 국가 지정 | 로그의 QSO에서 Ctrl+오른쪽 클릭, **… è di…**(…의 국가는…) |

**삭제하기 전에** 창이 어떤 QSO인지, 무엇을 잃는지(멀티플라이어와 점수) 알려 줍니다: **Cancella (C)**(삭제(C)), **Non contare, X-QSO (N)**(계산하지 않음, X-QSO(N)), **Annulla (A)**(취소(A)). Enter와 Esc는 취소입니다. 이 질문은 **Modifica › Chiedi prima di cancellare**(편집 › 삭제하기 전에 묻기)에서 끕니다.

**Modifica QSO**(QSO 편집) 창:

| 항목 | 기능 |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss)(UTC 시각) | QSO 시각 |
| Frequenza(주파수) | kHz(14025.0) 또는 MHz(14.025). 밴드는 주파수로 재계산됨 |
| Modo(모드) | QSO 모드. CW에서 SSB로 바꾸면 기본 리포트 599가 59가 되고 그 반대도 마찬가지이며, 보낸 교환 정보에서도 그렇게 됨 |
| Nominativo(콜사인) | |
| Ricevuto: RST, Ricevuto: Locatore, …(수신: RST, 수신: 로케이터, …) | 콘테스트 교환 정보의 항목마다 입력란 하나(ADIF의 개별 필드와 같음: RST_RCVD, SRX, GRIDSQUARE…). QSO에 값이 더 있으면 **Ricevuto: altro**(수신: 기타)가 나타납니다 |
| RST inviato(보낸 RST) | 바꾸고 보낸 교환 정보를 건드리지 않으면 교환 정보도 갱신됩니다(ADIF의 RST_SENT) |
| Progressivo inviato(보낸 일련번호) | 번호를 바꾸고 보낸 교환 정보를 건드리지 않으면 교환 정보도 갱신됨 |
| Scambio inviato(보낸 교환 정보) | Cabrillo에 나오는 형태(예: 599 015) |
| Trasmettitore(송신기) | 신호가 둘인 부문에서만: QSO를 한 송신기, TX1 또는 TX2(런 또는 멀트). Cabrillo의 마지막 열 |
| Registrato col CAT perso(CAT 없이 기록됨) | 그런 QSO에만 있음: 밴드와 주파수를 확인한 뒤 표시를 없애십시오 |
| Locatore non confermato(확인되지 않은 로케이터) | 그런 QSO에만 있음: 실제로 들었으면 표시를 없애십시오. 로케이터를 바꾸면 저절로 없어짐 |

편집은 복사본에서 이루어지며, 로그의 QSO는 OK를 눌러야만 바뀝니다. 시각, 주파수 또는 일련번호가 유효하지 않으면 창이 열린 채로 무엇이 잘못되었는지 알려 줍니다. 있을 수 없는 값(존 82, 존재하지 않는 도)은 **Salva lo stesso**(그래도 저장)로 그대로 둘 수 있습니다. 실행 취소는 로그를 연 뒤에 한 입력, 편집, 삭제에 적용됩니다. 함께 저장한 QTC 시리즈는 한 번에 취소되며 가져오기도 마찬가지입니다. 멀티 오퍼레이터에서는 이 PC에서 한 것만 취소하고, 그 취소는 다른 스테이션에도 전달됩니다. **Non contare (X-QSO)**(계산하지 않음): 편집 창의 확인란(행에서 오른쪽 클릭) 또는 Modifica 메뉴 항목은 QSO를 0점, 멀티플라이어 없이 로그에 남깁니다. 행에는 «(non conta)»(계산 안 함)가 표시되고 Cabrillo에는 `X-QSO:`로 나가므로 상대국이 «로그에 없음»이 되지 않습니다. 그 국과 다시 교신할 수 있습니다. 가져온 Cabrillo의 `X-QSO:` 줄도 계산하지 않습니다. EDI 파일에는 `ERROR` 줄로 나갑니다: 0점이며 시각과 보낸 번호는 남습니다.

**이 콜사인의 국가는…** cty.dat가 어떤 국에 잘못된 국가를 주면(원정대, 특별 콜사인), 스팟을 오른쪽 클릭해 **… è di…**(…의 국가는…)를 고르거나 로그의 QSO에서 Ctrl+오른쪽 클릭하십시오: 국가를 찾고, 필요하면 CQ 존과 ITU 존을 적습니다. /P, /M, /QRP가 붙어도, 모든 콘테스트에서 적용되며, 점수와 멀티플라이어는 바로 재계산됩니다. **Togli l'eccezione**(예외 제거)를 누르면 cty.dat대로 돌아갑니다.

### 운용 시간과 휴식(Ctrl+O)

많은 규정이 싱글 오퍼레이터의 운용 시간을 제한합니다: CQ WPX 48시간 중 36시간, WAE 48 중 36, ARRL 10 m 48 중 36, Sweepstakes 30 중 24(모든 국), ARRL RTTY Roundup 30 중 24에 휴식은 최대 두 번, NAQP 12 중 10, IOTA 12시간 부문에서 24 중 12, CQ WW와 WPX «Classic» 48 중 24, VHF «6시간»은 최대 두 기간. CQ WW, ARRL DX, IARU HF는 제한이 없습니다. **Visualizza › Ore di attività e pause**(보기 › 운용 시간과 휴식)(Ctrl+O)는 *Dati e categoria di questo contest*(이 콘테스트의 데이터와 부문)에서 고른 부문에 대해 다음을 보여 줍니다:

- 규칙: 최대 시간, 최소 휴식, 휴식 또는 기간의 최대 수, 멀티의 10분 규칙과 시간당 밴드 변경, 규정의 출처(아직 확인되지 않은 제한은 임시로 표시);
- 큰 글씨로 사용한 시간, 남은 시간(초록, 30분 미만은 주황, 다 쓰면 빨강), 진행 중인 휴식, 끝까지 가려면 아직 얼마나 쉬어야 하는지;
- 콘테스트 타임라인: 운용은 파랑, 유효한 휴식은 초록, 너무 짧은 공백(운용으로 계산)은 주황, 신고한 휴식은 막대 위, «지금»은 빨강;
- QSO가 없는 구간 목록과 그중 휴식으로 인정되는 것과 아닌 것;
- 조언: 쉬지 않고 운용하면 몇 시에 시간이 끝나는지, 남은 휴식 횟수, 지금까지 QSO가 가장 적었던 시간대(쉬기에 가장 좋음).

**계산 방법.** 로그 체커와 마찬가지로 QSO(WAE에서는 QTC도)가 하나라도 있는 분은 운용입니다. QSO가 없는 분이 이어져도 최소 길이에 이르러야 유효한 휴식이고, 그렇지 않으면 운용으로 셉니다. 그러므로 두 QSO 사이는 최소보다 1분 더 비우십시오: 60분 휴식이라면 12:00의 QSO 다음은 13:01 이후입니다(12:00 → 13:00이면 빈 시간은 59분뿐). 첫 QSO 전과 마지막 QSO 뒤의 시간은 휴식입니다. Stew Perry에서는 공백이 30분보다 짧으면 그 분들도 운용으로 셉니다. ARRL RTTY Roundup에서는 가장 긴 휴식 두 개만 인정됩니다. 제한을 넘으면 프로그램이 몇 시부터 몇 QSO가 인정되지 않을 수 있는지 알려 줍니다(많은 규정은 처음 시간만 셉니다). VHF 6시간 부문(아래)을 제외하면 이것은 경고일 뿐입니다: 계속 기록할 수 있고 초과한 QSO도 로그와 점수에 남습니다(Sweepstakes의 30시간 중 24시간에서도 마찬가지): 판단은 로그 체커가 합니다.

**VHF 6시간 부문**(Trofeo ARI 59와 60, Marconi 59, IARU 6H 등). 계산은 첫 QSO부터 시작하며 고를 수 없습니다: QSO와 QSO 사이로 잰 충분히 긴 첫 휴식이 인정됩니다. 여기서는 6시간이 지난 뒤의 QSO가 로그에 남지만 0점입니다. Marconi에서는 6시간이 휴식을 포함해 연속입니다. 시간을 밴드별로 세는 콘테스트(Trofeo ARI, Marconi, IARU 6H)에서는 창과 알림도 밴드마다 따로 셉니다: 창은 사용 중인 밴드나 마지막 QSO의 밴드를 보여 주고 어느 밴드인지 적습니다. 규정 검사에서는 줄 앞에 밴드가 나옵니다. 예: «2 m: …».

**Classic 점수.** 부문에 오버레이 CLASSIC이 있으면(CQ WW, CQ WPX) 점수 아래에 «Classic (prime 24 h di attività)»(Classic(처음 24시간의 운용))가 나타나며, 처음 24시간 운용만의 점수를 보여 줍니다. 위와 같이 세고 휴식은 최소 60분입니다: 규정에 따르면 로그에 그보다 많으면 처음 24시간만 셉니다. 넘었다면 이 줄이 몇 시부터의 QSO가 Classic에 들어가지 않는지 알려 줍니다. 일반 점수는 로그 전체의 점수 그대로입니다. 같은 줄이 요약과 규정 검사에도 있습니다.

**FT4 Field Day 12시간 부문.** «시간»에서 12-HOURS를 선택하면, 연속되지 않아도 점수가 가장 많은 UTC 시각 단위 12시간을 프로그램이 자동으로 계산합니다. 점수 옆에는 예를 들어 «(12/20 h)»라고 표시됩니다.

**신고한 휴식.** «Inizio pausa»(휴식 시작)와 «Fine pausa»(휴식 끝)로 지금 하고 있는 휴식을 표시합니다. «Aggiungi pausa…»(휴식 추가…)로 손으로 적을 수 있습니다(`gg/mm hh:mm - gg/mm hh:mm`, 또는 `hh:mm - hh:mm`만, 세미콜론 뒤에 메모). 프로그램은 유효한지, 너무 짧은지, 안에 QSO가 있는지 알려 줍니다. 언제나 로그에서 QSO가 없는 분이 기준입니다: 휴식 신고는 휴식을 지켜보기 위한 것입니다. 콘테스트 시작은 규정과 첫 QSO로 정합니다. «Cambia inizio…»(시작 변경…)로 직접 고를 수 있습니다. 여러 회차나 저녁 세션으로 열리는 콘테스트에서는 손으로 적은 시작 시각이 그 회차, 즉 그날 시각이 가장 가까운 회차에만 적용됩니다: 다른 밴드와 다른 저녁 세션은 제 시각을 유지합니다. **시험 QSO.** 시작 시각에 직전 세 시간 동안 한 QSO가 로그에 조금(최대 30개) 있으면, 프로그램이 이를 보관하고 001부터 다시 시작할지 묻습니다. 로그의 전체 사본은 로그 폴더의 `.prova-….yalog` 파일에 남습니다. 창이 포커스를 가져가지 않으므로 계속 입력할 수 있습니다. 규정에 시각이 없으면 «Cambia inizio…»로 시각을 고른 뒤에만 질문이 나타납니다.

**진행 중인 휴식.** 시간 제한이 있는 콘테스트에서 QSO 없이 10분이 지나면 시계 옆에 예를 들어 «Pausa 0:42, valida alle 04:01»(휴식 0:42, 04:01에 유효)이 나타나고, 유효해지면 «già valida»(이미 유효)로 바뀝니다. 유효해지기 전 마지막 20분 안에 다시 시작하려 하고 그 휴식이 필요하면, 프로그램이 경고하고 명령은 나가지 않습니다: 다시 시작하려면 명령을 한 번 더 하고, 휴식을 유지하려면 Esc를 누르십시오. 이미 부르고 있는 중이면 아무것도 묻지 않습니다.

**밴드 체류 시간.** 내 부문에 10분 규칙이나 시간당 변경 횟수 제한이 있으면 시계 옆에 «20 m: libero alle 14:13»(20 m: 14:13에 가능)과 «cambi 9/10»(변경 9/10)이 나옵니다: 싱글 오퍼레이터에게도 적용됩니다(예: 모드 변경까지 세는 EUHFC). 주황색은 한도에 이른 것, 빨간색은 지금 QSO를 하면 규칙 위반이라는 것입니다. 너무 일찍 옮기면 알림이 이유를 말해 줍니다. PC가 한 대뿐이면 송신을 막지 않습니다. 네트워크의 여러 스테이션에서는 마이크를 제외하고 막습니다(12장, **TX VIETATO**(TX 금지)).

이 두 계산과 그 알림은 운용 시간 창(Ctrl+O)에서 끕니다.

**CQ Bande Basse Italia, 160 m.** 규정상 160 m에서는 첫 QSO부터 최대 10분, 이후 10분 휴식입니다. 다른 밴드에서 QSO를 하면 세션이 종료됩니다. 시계 옆에 카운트다운(«160 m: 18:42까지» 또는 «160 m: 18:53까지 휴식»)이 표시되고, 끝나기 2분 전에 알립니다. 휴식 중의 QSO도 기록할 수 있지만 프로그램이 경고합니다. 휴식이 끝나기 전에 160 m로 옮겨도 알려 줍니다. 받은 MDXC 번호는 세 번째 입력란에 적습니다. 10점입니다(IQ와 IY는 20점).

운용 시간이 30분과 10분 남았을 때, 그리고 다 썼을 때 아래 표시줄에 알림이 나옵니다(같은 창에서 끌 수 있음).

**PC 절전 방지.** 콘테스트 중에 로그가 열려 있으면 PC는 절전 모드로 들어가지 않고 화면도 켜진 채로 있습니다. 콘테스트가 끝나거나 프로그램을 닫으면 모두 원래대로 돌아갑니다. 기본으로 켜져 있으며 이 창에서 끕니다. Linux에서는 `systemd-inhibit`, Mac에서는 `caffeinate`가 필요하며 보통 이미 들어 있습니다. Linux와 Mac에서는 아직 시험하지 않았습니다.

**시계.** 시작할 때와 그 뒤 매시간 프로그램은 NTP 서버(pool.ntp.org, 다음으로 time.google.com)에 시각을 묻고, PC 시계가 2초보다 많이 틀리면 얼마나 틀렸는지와 함께 경고합니다: QSO 시각은 PC에서 오므로 되도록 콘테스트 전에 운영 체제에서 시각을 동기화하십시오. PC 시각은 바꾸지 않습니다. 이 확인은 운용 시간 창에서 끄거나 바로 다시 할 수 있습니다. 네트워크가 없거나 UDP 포트 123이 닫혀 있으면 프로그램이 한 번 알려 줍니다: 시각을 직접 맞추어 보십시오.

### 규정 검사와 다시 볼 QSO

**File › Verifica del regolamento**(파일 › 규정 검사)는 제출 전에 로그를 검사합니다: 부문, 교환 정보로 보낸 출력이 부문의 최대를 넘는지(W/VE 밖에서의 ARRL DX: «Potenza inviata 1000 W, categoria LOW (max 100 W)»(보낸 출력 1000 W, 부문 LOW(최대 100 W))), 허용되지 않거나 세그먼트 밖의 QSO, 운용 시간과 휴식, 신고했다면 Classic 점수, 10분 규칙과 밴드 변경(송신기별로 세며, 규정이 그렇게 정한 곳에서는 모드별로도), 늘어나지 않는 일련번호, 로그를 언제 어디로 보낼지. 그 아래에 **QSO da rivedere**(다시 볼 QSO) 목록이 있으며, 한 줄에 하나씩 이유와 함께 나옵니다:

- MASTER.SCP에 없는 콜사인(/P, /MM 등은 본국 콜사인도 유효): 한 번만 교신했으면 «unico, non in MASTER.SCP»(유일, MASTER.SCP에 없음), 아니면 몇 번인지;
- MASTER.SCP를 읽어 들이지 않았으면 모든 유일 콜사인;
- 예상과 다른 CQ 또는 ITU 존: 콜 히스토리에서, 또는 존이 하나뿐인 나라에서는 cty.dat에서(미국, 캐나다, 아시아 러시아, 오스트레일리아, 브라질 등 존이 여럿인 나라는 콜 히스토리에서만). CQ WW의 /MM은 비교하지 않습니다.
- VHF 콘테스트(달 반사 콘테스트는 제외): 밴드와 모드에 비해 그럴듯한 최대를 넘는 거리, «spesso un locatore copiato male»(로케이터를 잘못 옮겨 적은 경우가 많음). 음성과 CW의 최대: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 및 9 cm 1000, 6 및 3 cm 900, 24 GHz 600, 밀리미터파 400–200. FT8/FT4와 유성 산란(MSK144, JT6M, FSK441)에서는 조금 더(2 m: 2500 및 2400 km). 6 m(Es, F2)는 검사하지 않습니다.
- ARRL 160 m: 콜사인 지역과 맞지 않는 ARRL/RAC 섹션(예: STX를 보내는 W1ABC; KH6 = PAC, KL7 = AK, KP4 = PR 또는 VI, VE3 = ONE/ONN/ONS/GH). 교신 중에도 같은 경고가 입력란 아래에 나오고(«— accettata come scritta»(쓴 그대로 받아들임)) QSO는 그대로 기록됩니다: 미국에서는 자기 지역 밖에서도 운용할 수 있고, 이동 운용 «W1ABC/5»는 5지역으로 셉니다.
- 목록 밖에서 받아들인 값(예: «sezione QQQ non in elenco»(섹션 QQQ가 목록에 없음), 또는 공식 목록에 없는 SP DX RTTY의 powiat);
- CAT가 끊긴 채 기록한 QSO: «controlla banda e frequenza»(밴드와 주파수를 확인하세요);
- 멀티 오퍼레이터에서 규칙상 송신이 금지된 동안 한 QSO: «controlla i cambi di banda»(밴드 변경을 확인하세요)(12장);
- 콘테스트에 없는 모드: 0점;
- 규정이 허용하지 않는 밴드, 또는 그 밴드에서의 모드;
- 보완이 필요한 QSO와 빠진 내용, 그리고 콘테스트가 끝난 뒤에 한 QSO;
- 확인되지 않은 로케이터, 그리고 국가와 맞지 않는 로케이터;
- 있을 수 없는 리포트와 완전하지 않은 콜사인;
- 알 수 없는 국가, 그리고 /P, /QRP, /M 또는 /A가 붙은 상태와 붙지 않은 상태로 모두 교신한 같은 국;
- 같은 국이 다른 QSO에서 보낸 것과 다른 존, 주(도), 클럽 지부, 섬 또는 로케이터: «Zona 04, 다른 QSO에서는 05»;
- 한 번만 교신했고 여러 번 교신한 콜사인과 거의 같은 콜사인: «K5ZD과(와) 비슷함, 3번 교신».

**ARRL 10 m, 섞인 교환 정보.** W/VE와 XE(KH6와 KL7도)는 주나 도를, DX는 일련번호를 보냅니다. DX가 약어를 보내거나 W/VE/XE가 숫자를 보내면 QSO는 쓴 그대로 기록되고, 입력란 아래에 기록을 막지 않는 경고(«… — accettato come scritto»(쓴 그대로 받아들임))가 나옵니다. 규정 검사가 그런 QSO가 몇 개인지 알려 줍니다. QSO의 점수는 인정되며, 주 대신 보낸 숫자는 멀티플라이어를 주지 않지만, DX의 멀티플라이어는 어차피 콜사인에서 나옵니다.

**WAE의 QTC.** 규정 검사와 Cabrillo 검사는 보낸 QTC가 지금 로그에 있는 QSO와 다른지(«mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»»(보낸 것 «0648 DL1ABC 12», 지금 로그에는 «0648 DL1ABD 12»)), 또는 그 QSO가 더 이상 없는지도 알려 줍니다. 파일에는 QTC가 실제로 보낸 그대로 남습니다.

줄을 **더블 클릭**하면 **Modifica QSO**(QSO 편집)가 열리고, OK 뒤에 목록이 갱신됩니다. 올바른 콜사인은 그대로 남습니다: 목록은 다시 확인하기 위한 것이며 아무것도 지우지 않습니다.

WAE에서는 이어서 **QTC da rivedere**(다시 볼 QTC) 목록이 시리즈마다 한 줄씩 나옵니다: 콘테스트 기간 밖의 시각; 받은 줄의 콜사인이 MASTER.SCP에 없음(읽어 들였을 때); 불완전한 시리즈(«n/m»에서 밝힌 것보다 줄이 적음) 또는 시각, 콜사인, 번호가 없는 줄; 내 시리즈 번호가 건너뛰거나 반복되거나 거꾸로 감, 같은 국의 시리즈를 두 번 받음; 같은 국과 QTC가 10개 초과; 그 국 자신에게 보고한 QSO; 허용되지 않는 방향의 QTC(EU-EU, 또는 CW/SSB에서 DX-DX).

## 6. F1–F12 매크로

F1–F12 키(또는 입력 줄 오른쪽의 버튼)는 현재 모드의 매크로를 보냅니다: CW, RTTY(PSK 등 다른 디지털 모드 포함), SSB·FM·AM에서는 음성 메시지. 버튼에는 매크로 라벨이 표시됩니다.

**버튼을 오른쪽 클릭**: 사용 중인 모드와 세트에서 그 키의 메시지가 든 작은 창이 열립니다. **Tutte le macro…**(모든 매크로…)를 누르면 전체 창이 열립니다.

**S&P용 별도 메시지.** 키마다 CW, RTTY, 음성에서 S&P용 메시지를 따로 둘 수 있습니다. 선택 사항입니다: 비어 있으면 S&P에서도 RUN의 메시지를 쓰며, 기본은 모두 비어 있습니다. 적으려면 S&P로 바꾸고 버튼을 오른쪽 클릭하십시오: **Messaggio di RUN…**(RUN 메시지…)은 RUN의 메시지를 열고, **Togli la versione S&P**(S&P 버전 제거)는 공통 메시지로 되돌립니다. S&P 메시지가 있는 버튼은 *기울임꼴*로 표시됩니다. S&P의 F1에 «CQ»가 없는 메시지(예: `QRL?`)가 있으면 RUN으로 바뀌지 않습니다. QTC 메시지는 세트가 하나뿐입니다.

### 기본 매크로

| 키 | CW | RTTY | SSB(라벨) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio(교환 정보) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call(내 콜) |
| F5 | `!` | `!` | Suo call(상대 콜) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?**는 키가 없는 메시지입니다: 로케이터만 빠졌을 때 ESM이 보냅니다. CW와 RTTY에서는 **Controlla i messaggi**(메시지 확인)(아래)나 메시지 창의 **ESM: manca il locatore**(ESM: 로케이터 없음) 줄에서 적고, 음성에서는 그곳에서 고르는 WAV 파일입니다.

### 메시지 확인

새 콘테스트를 시작할 때마다 기본 정보 다음에 **Controlla i messaggi**(메시지 확인)가 열립니다. 콘테스트의 모드마다 탭이 하나씩 있습니다: 왼쪽은 각 메시지가 적힌 그대로, 오른쪽은 예시 콜사인으로 실제로 송신될 모습입니다. 여기서는 아무것도 송신하지 않습니다.

- 문제는 ⚠로 표시됩니다: CQ가 비어 있거나 내 콜사인이 없음, 교환 정보가 비어 있거나 없음, 중괄호 안의 명령을 알아볼 수 없음, WAV 파일이 더 이상 없음.
- CW와 RTTY에서는 그 자리에서 텍스트를 고치고, 음성에서는 **▶**로 파일을 PTT 없이 들어 봅니다.
- 로케이터를 쓰는 콘테스트에서 마지막 줄 **ESM**은 «LOC?» 메시지입니다.
- **Vanno bene, comincia**(좋습니다, 시작)(Enter도 가능)는 저장하고, **Tutte le macro…**(모든 매크로…)는 전체 창을 열며, **Chiudi senza cambiare**(바꾸지 않고 닫기)는 모두 원래대로 둡니다.

### 변수

| 변수 | 바뀌는 내용 |
|---|---|
| `*` 또는 `{MYCALL}` | 내 콜사인 |
| `!` 또는 `{CALL}` | 입력란의 콜사인 |
| `#` 또는 `{NR}` | 보낼 일련번호(3자리) |
| `{EXCH}` | 콘테스트에 따른 보낼 교환 정보. 리포트는 **RST tx** 입력란의 것 |
| `{LOC}` | 내 로케이터 |
| `{WIPE}` | 송신하지 않음: 입력 줄을 지움 |
| `{SPOT}` | 송신하지 않음: 입력란의 콜사인을 현재 주파수로 클러스터에 스팟 |
| `{LOG}` | 메시지 뒤에 QSO를 기록(CW, RTTY, 음성). 교환 정보가 미완성이면 송신하지 않고 알립니다; 콜사인 입력란이 비어 있으면 메시지만 보냅니다 |
| `<`와 `>`(CW만) | 그 지점부터 속도 +2 또는 −2 WPM. 메시지 끝에서 PgUp / PgDn으로 고른 속도로 돌아옴. 그사이에 바꾸었어도 마찬가지 |
| `{CR}`(RTTY만) | 그 지점에서 줄 바꿈 |

CW에서 599는 항상 5NN이 됩니다. 일련번호의 0과 9는 **Numeri tagliati in CW**(CW 컷 넘버) 설정에 따라 줄여 보냅니다(15장). 존과 다른 입력란은 항상 숫자 그대로입니다: CQ WW에서는 QSO의 일련번호가 존과 같은 숫자일 때도 «5NN 15»를 보냅니다. W/VE 밖에서의 ARRL DX에서는 출력을 국 데이터의 *Potenza (W)*(출력(W))에 쓴 그대로 보냅니다(«5NN 100», «5NN 1000»): 자동 1K나 KW도, 컷 넘버도 없습니다. «KW»나 «1TT»를 원하면 매크로에 쓰십시오.

기본 매크로에는 `{LOG}`가 없습니다: 쓰려면 인사 메시지 끝에 적으세요. 예: F3 = `TU * {LOG}`. ESM이 켜져 있어도 QSO는 한 번만 기록됩니다.

### RTTY 자동 줄 바꿈

매크로 창의 RTTY 섹션에 **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**(자동 줄 바꿈 — 각 RTTY 매크로 앞뒤에 줄 바꿈(권장))가 있으며 기본으로 켜져 있습니다. 각 매크로는 새 줄에서 시작해 줄 바꿈으로 끝납니다. MMTTY나 콘테스트 프로그램처럼 받는 쪽에서는 송신마다 따로 한 줄로 보입니다. 끄면 텍스트 뒤에 공백 하나만 붙여 보냅니다.

### N1MM 매크로 가져오기

**File › Importa › Macro N1MM (.mc)…**(파일 › 가져오기 › N1MM 매크로 (.mc)…)는 하나 이상의 `.mc` 파일을 읽습니다. RUN과 S&P 두 섹션의 F1–F12 키를 쓰며, RUN과 같은 S&P 키는 복사하지 않습니다. 그룹은 다음과 같이 정합니다: WAV가 있거나 이름에 «SSB»가 있는 파일 → 음성 메시지. 이름에 «Digi» 또는 «RTTY»가 있거나 본문에 `{TX}`가 있으면 → RTTY. 그 밖에는 CW. N1MM 변수는 변환되고(`{SENTRST}` → 599, `#` → `{NR}`), YA-CONTEST가 모르는 변수는 제거됩니다.

## 7. CW

### 송신

키어는 **Impostazioni › Radio, keyer e audio › Manipolazione CW**(설정 › 무선기, 키어, 오디오 › CW 키잉)에서 고릅니다:

| 선택 | 송신 방법 |
|---|---|
| none | 키어 없음 |
| winkeyer | 선택한 포트의 WinKeyer. 속도, 웨이트, PTT 타이밍(사용 중인 밴드의 것)은 YA-CONTEST가 설정 |
| dtr / rts | 시리얼 포트의 DTR 또는 RTS 라인(내부 브리지로 CAT와 같은 포트도 가능) |
| audio | 무선기 오디오 입력으로 CW 톤을 보냄. 무선기는 USB/AM/FM 상태 유지. 잇달아 누른 메시지는 차례로 대기 |
| cat | Hamlib이 지원하면 무선기가 CAT로 CW를 생성 |

DTR/RTS에서 PTT가 키어와 같은 라인을 쓰면 별도의 PTT는 쓰지 않습니다.

**속도.** PgUp / PgDn: ±2 WPM, 키어에도 즉시 적용(10~60 WPM). 속도는 저장됩니다. 매크로 안의 `<`와 `>`로 일부 구간만 바꿀 수 있습니다. 그 구간에서 PgUp이나 PgDn을 누르면 그 차이는 그대로 유지됩니다.

**CAT을 통한 CW.** 무선기가 명령을 받아들이면 YA-CONTEST의 속도가 무선기 키어에도 적용됩니다. 그렇지 않으면 무선기에 설정된 속도가 유지됩니다. **Yaesu**(예: FTDX10, FT-891)는 단어 단위로만 송신합니다. CW 키보드로 입력한 내용은 스페이스를 누르거나 잠깐 멈추면 나가고, 각 단어는 앞 단어가 끝나기를 기다립니다. Icom, Kenwood, Elecraft는 한 글자씩도 받습니다. **CAT을 통한 CW 키보드**(설정 › 무선기, 키어, 오디오)에서 자동, 한 글자씩, 단어 단위 중에 고릅니다. 문제가 있으면 **상세 기록**을 켜세요. diagnosi 폴더의 `dettaglio.log` 파일에 무엇이 언제 나갔고 어떤 오류가 있었는지 기록됩니다.

**웨이트.** **Peso del CW**(CW 웨이트): 50 = 보통(장점 = 단점 3개), 높을수록 부호가 무거워지며 범위는 25~75. DTR/RTS, WinKeyer, audio에 적용됩니다.

**Esc**는 포커스가 어디에 있든 송신을 즉시 멈춥니다.

송신 텍스트는 **Testo ricevuto**(수신 텍스트) 패널에 빨간색으로, 새 줄에, **나가는 대로 한 글자씩** 표시됩니다(WinKeyer와 DTR/RTS 키어의 경우. CAT CW에서는 시작할 때 전체). 패널이 보일 때(디코더를 켠 CW)에 해당합니다. **Esc**로 중단하면 어디까지 나갔는지 볼 수 있습니다.

### CW 키보드(Ctrl+K 또는 Alt+K)

CW에서만. **Ctrl+K** 또는 **Alt+K**를 누르면 작은 **Tastiera CW**(CW 키보드) 창이 열립니다:

- 열리면 PTT가 켜집니다(멀티 오퍼레이터와 앰프 확인 후).
- 입력하는 글자는 곧바로 나갑니다(Yaesu의 CAT을 통한 CW에서는 단어마다). 지워도 이미 보낸 글자는 되돌릴 수 없습니다.
- **Enter** 또는 다시 **Ctrl+K** / **Alt+K**를 누르면 대기열의 마지막 글자를 보낸 뒤 창을 닫고 PTT를 끕니다.
- **Esc**는 마지막 단어를 기다리는 중에도 송신을 즉시 멈추고 닫습니다.
- 보낸 텍스트는 나가는 대로 수신 텍스트에 빨간색으로 표시됩니다.

RTTY에서는 **Ctrl+K** / **Alt+K**가 커서를 자유 텍스트 입력란으로 옮깁니다(RTTY 장 참조).

CW 키어가 설정되어 있어야 합니다. 다른 모드에서는 «Tastiera CW: passa prima in CW»(CW 키보드: 먼저 CW로 바꾸세요)라고 표시됩니다.

### 수신: 디코더와 워터폴

**Decodificatore CW**(CW 디코더)가 켜져 있으면(기본값) CW 모드에서 **Testo ricevuto** 패널에 무선기 오디오 입력에서 디코딩한 텍스트가 나오고, 그 위에 **가로 워터폴**이 있습니다. 디코더는 IZ0JNY의 CWKey에서 왔습니다.

- 디코더는 무선기에서 읽은 CW 필터(무선기가 알려 주지 않으면 **Filtro CW della radio**(무선기 CW 필터, 기본 500 Hz)에 적힌 값) 안에서 **Pitch CW**(CW 피치, 기본 600 Hz) 주변의 신호를 잡아 따라갑니다.
- **DeepCW**(e04의 신경망, IZ0JNY가 포팅)는 약한 신호와 QSB가 있는 신호를 훨씬 잘 받아 내며, 텍스트가 약 2초 늦습니다. 속도와 신호 잡기는 기존 디코더의 것을 씁니다. Windows 7용 패키지에는 없습니다.
- 패널의 상태 줄에는 속도(잡기 전에는 «~» 표시), 디코딩 중인 주파수, 피치, SNR, DeepCW 사용 여부가 나옵니다.

**CW 워터폴.** 시간은 왼쪽에서 오른쪽으로 흐르고(현재가 오른쪽), 주파수는 세로 방향입니다. 디코딩 중인 신호의 대역이 강조되고, 그 아래에 디코딩한 글자가 부호에 맞춰 표시됩니다.

| 마우스 | 효과 |
|---|---|
| 신호 자국 클릭 | 무전기가 연결되어 있으면 무전기가 신호로 이동해 신호가 피치에 놓임(제로 비트); 무전기 없이는 디코더가 그 주파수로 이동 |
| 신호 자국 오른쪽 클릭 | 스플릿: 송신 주파수가 클릭한 신호로 가고 수신은 그대로; 피치 선을 오른쪽 클릭 = 스플릿 해제 |
| 휠 | 보이는 초(3~20): 초가 적을수록 빨리 흐르고 부호가 넓어짐 |
| Ctrl + 휠 | 밝기 |
| Shift + 휠 | 강한 신호의 흰색: 0이면 색 범위가 초록에서 멈춤 |

패널 제목의 드롭다운 메뉴로 보이는 초를 고릅니다: 3, 5, 8, 10, 15, 20초(기본 10). 선택은 저장됩니다.

디코딩한 텍스트에는 시각이 표시되지 않습니다. UTC 시각이 붙은 텍스트는 `log/decodifica_AAAAMMGG.txt` 파일에 저장됩니다.

**디코더에서 얻은 콜사인.** 프로그램은 해독된 텍스트를 읽고, 실제 신호에서 흔히 그렇듯 «붙어서» 들어와도 콜사인을 뽑아냅니다: «CQCQW3RJ W3R J W3RJ»에서 앞에 붙은 CQ를 떼고, 끊어진 조각을 다시 잇고(«W3R J» → W3RJ), 가장 많이 반복된 형태를 택합니다. 콜사인은 두 번 들어왔거나 CQ, TEST, DE, QRZ 뒤에 들어왔을 때 유효합니다. MASTER.SCP, 콜 히스토리, 로그가 이를 뒷받침합니다(데이터베이스가 모르는 콜사인은 반복되고 CQ 뒤에도 있어야 합니다). 인식되면 수신 텍스트에서 콜사인이 **초록색**이 되고(«CQCQW3RJ»를 클릭하면 W3RJ가 입력란에 들어감), 입력란 아래와 파셜 체크 맨 위에 **«Dal decodificatore: W3RJ (CQ)»**(디코더에서)가 나타나며(클릭 = 입력란으로), 밴드맵의 그 주파수에 **SKM** 스폿이 생깁니다. **S&P**에서는 콜사인 입력란이 비어 있으면 콜사인이 저절로 들어갑니다(**Nominativo dal decodificatore**(디코더에서 얻은 콜사인) 상자, 기본값 켜짐; 중복에는 절대 넣지 않음). **RUN**에서는 입력란을 건드리지 않습니다: 클릭 한 번이면 됩니다. 150 Hz가 넘는 QSY 뒤에는 처음부터 다시 시작합니다.

**오디오 스키머(수신기 통과 대역).** 기본값으로 켜져 있는 상자를 켜 두면 무선기의 같은 오디오가 스키머에도 가서, 피치에 있는 신호만이 아니라 **필터 안의 모든 CW를 동시에** 해독합니다(톤 200–3200 Hz, 최대 8개 신호, 강한 것부터, 70 Hz만 떨어져 있어도). **CQ나 TEST**를 부르거나(예: «CQ IZ0JNY», «TEST IZ0JNY») 반복되는 콜사인은 **SKM** 스폿(하늘색 마름모, «SKM nn wpm»)으로 실제 주파수에 밴드맵에 들어갑니다: 다이얼 + (톤 − 피치), CW-R에서는 반대. HF에서는 다른 국에 응답하는 국은 들어가지 않습니다. **Filtri › Skimmer: anche chi è in QSO**(필터 › 스키머: QSO 중인 국도)에서 바꿉니다(11장). 더 많이 보려면 넓은 필터(2,4–3 kHz)가 좋습니다. CW 전용 필터는 기본 600 Hz이며, Ctrl+Shift+F나 설정에서 넓힐 수 있습니다(10장). 송신 중에는 스키머가 듣지 않고, QSY할 때마다 다시 시작합니다. 패널의 상태 줄에 열린 채널 수와 낸 스폿 수가 표시됩니다. 500 Hz에서 잡음보다 약 5 dB 위(31 Hz 채널에서 약 10 dB)의 깨끗한 신호는 38 WPM에서도 잘 처리합니다. QRM, 강한 QSB, 불규칙한 손 키잉에서는 문자를 놓치거나 잘못 읽을 수 있으므로, 반복되거나 CQ/TEST 뒤에 오는 것만 유효합니다.

**MASTER.SCP와 콜 히스토리를 이용한 유도 해독.** 기본값으로 켜져 있는 상자(Impostazioni › Radio, keyer e audio(설정 › 무선기, 키어, 오디오), CW와 RTTY에 적용)를 켜 두면 디코더와 스키머의 콜사인을 들릴 것으로 예상되는 콜사인과 비교합니다: MASTER.SCP/Master.dta, 콜 히스토리, 이미 로그에 있는 콜사인과 밴드맵에 있는 콜사인(뒤의 둘이 더 중요). 비교에서는 모드의 전형적인 오류를 고려합니다: CW에서는 뒤바뀌거나 빠지거나 더해진 단점과 장점(E↔T, S↔H, H↔5), 앞이나 뒤에 붙은 잘못된 E나 T, 쪼개진 문자 하나나 합쳐진 문자 둘(W → AT), 인식하지 못한 문자 «*»; RTTY에서는 빠진 문자/숫자 전환(DLQABC → DL1ABC)과 코드의 잘못된 비트; 둘 다에서 빠진 공백 때문에 붙은 단어(«DL1ABCTEST»). 오류가 서로 다른 같은 콜사인의 여러 사본은 합산합니다. 규칙: 이미 목록에 있는 읽은 콜사인은 훨씬 강한 근거가 없으면 **바꾸지 않습니다**. 형태는 맞지만 어느 목록에도 없는 콜사인(**새 국**)은 **«?»**를 붙여 그대로 두고, 후보가 이미 로그나 밴드맵에 있을 때만 고칩니다. 콜사인이 아닌 텍스트(«TDL1ABC», «W*WP»)는 후보가 분명히 가장 그럴듯할 때만 고칩니다. **받은 텍스트는 절대 다시 쓰지 않습니다**: 패널에는 해독한 텍스트가 그대로 남고, 제안 «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)»(디코더에서: DL1ABC(CQ · 읽음 TDL1ABC))가 읽은 텍스트를 옆에 보여 줍니다. **불확실한** 콜사인은 **«?»**를 붙여 흐리게 표시되며, S&P에서는 고침 없이 같은 것이 여러 번 왔을 때(새 국)만 저절로 입력란에 들어가고, 불확실한 고침이면 절대 들어가지 않습니다. 밴드맵에서 불확실한 SKM 스폿은 기울임꼴에 «?»와 «forse …»(아마 …, 가장 그럴듯한 다른 후보)가 붙고, 고친 스폿은 설명에 «letto …»(읽음 …)를 적습니다. RTTY에서는 CQ/TEST/DE/QRZ 뒤에 부르거나 반복된 콜사인(Repeat Match의 { } 단어 안도)을 CW처럼 강조하고 제안하지만, 입력란은 저절로 채우지 않습니다. 데이터베이스를 금지하는 콘테스트(예: WRTC)에서는 로그의 콜사인만 씁니다. 시험대 측정(`YaBench calls`, MASTER.SCP의 실제 콜사인으로 만든 합성 오디오, 다섯 중 하나는 새 국으로 목록에서 뺌): CW의 올바른 콜사인 52 %에서 55 %(밴드맵 포함 58 %), RTTY의 DeepRTTY 66 %에서 68 %(밴드맵 포함 73 %; −12 dB에서 24 %에서 34 %, 밴드맵 포함 48 %), 올바른 콜사인을 틀린 것으로 바꾼 경우도 새 국을 망친 경우도 없음; 자세한 내용은 tools/bench/README.md.

## 8. RTTY

### 송신

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**(설정 › 무선기, 키어, 오디오 › RTTY 송신):

| 선택 | 송신 방법 |
|---|---|
| afsk | 사운드 카드, LAN 오디오 또는 TCI에서 무선기로 오디오 톤(마크와 스페이스)을 보냄 |
| fsk-dtr | 시리얼 포트의 DTR 라인으로 FSK |
| fsk-rts | RTS 라인으로 FSK |
| fsk-uart | 시리얼 포트에서 45.45 보로 FSK |

**Tono mark**(마크 톤, 기본 2125 Hz. 오래된 무선기에서는 1275도 가능)와 **Shift**(시프트, 기본 170 Hz)는 AFSK 송신과 수신에 모두 적용됩니다. RTTY 열(아래 «수신» 참조)에서도 바꿀 수 있습니다. Hamlib은 무선기의 마크 톤을 알려 주지 않으므로, FSK에서는 무선기 메뉴와 같은 값을 여기에 적으십시오.

**DTR/RTS FSK와 공유 포트.** FSK 포트는 **Porta FSK**(FSK 포트)에서 고른 포트입니다. 비어 있으면 라인 PTT의 포트, 그것도 없으면 DTR/RTS CW의 포트(예: COM2의 인터페이스), 그것도 없으면 CAT 포트를 씁니다. 이렇게 FSK, CW, PTT를 같은 포트에 둘 수 있습니다. FSK를 골랐는데 라인이나 포트를 쓸 수 없으면 프로그램은 **송신하지 않고** 그 사실을 알립니다. 무선기가 RTTY 모드이면 AFSK 오디오로는 마크만 나가기 때문입니다.

**Ritardo PTT → RTTY**(PTT → RTTY 지연, 기본 150 ms): 첫 글자 전의 대기 시간입니다. AFSK에서는 마크 톤을 보내고, FSK에서는 PTT를 켠 채 마크를 유지합니다. 받는 쪽이 동기를 잡아 첫 글자를 놓치지 않습니다. 마스트 프리앰프가 있는 밴드에서는 지연이 고른 최솟값보다 짧아지지 않습니다(10장). FSK에서는 PTT가 켜지자마자 무선기가 전파를 냅니다: 그 경우에는 시퀀서가 필요합니다.

송신 텍스트는 **Testo ricevuto**(수신 텍스트) 패널에 빨간색으로, 새 줄에, **나가는 대로** 표시됩니다. FSK에서는 키어가 보내는 대로 한 글자씩, AFSK에서는 송신 타이밍(PTT 지연, 마크 톤, 45.45 보에서 글자당 약 165 ms)에 맞춰 표시합니다. 다른 메시지가 나가는 중에 누른 AFSK 메시지는 차례를 기다립니다. **Esc**를 누르면 기다리던 메시지까지 모두 멈추고, 에코도 송신이 멈춘 지점에서 멈춥니다. `decodifica_AAAAMMGG.txt` 파일에는 `[TX]`로 표시됩니다.

### RTTY 자유 텍스트

수신 텍스트 아래, RTTY에서만, MMTTY의 송신 창처럼 자유 텍스트를 쓰는 2~3줄짜리 입력란이 있습니다 (작은 화면에서는 한 줄):

| 키 | 기능 |
|---|---|
| Enter 또는 패널의 빨간 **TX** 버튼 | 입력한 텍스트를 송신하고(RTTY 매크로의 자동 줄 바꿈이 켜져 있으면 앞뒤에 줄 바꿈) 입력란을 비움 |
| Shift+Enter | 송신하지 않고 입력란 안에서 줄 바꿈 |
| Esc | 입력란을 비움 |
| Ctrl+K, Alt+K | RTTY에서는 커서를 입력란으로 옮김 |

**입력하면서 송신**(선택 사항, 매크로 창의 RTTY 섹션): 첫 글자에서 PTT가 켜지고 Enter를 기다리지 않고 글자가 곧바로 나갑니다. **Enter**(또는 **TX**)는 마지막 글자 뒤에 끝내고, **Esc**는 모두 멈춥니다. 20초 동안 입력이 없으면 송신이 저절로 끝납니다. 지워도 이미 보낸 글자는 되돌릴 수 없습니다. FSK에서는 입력하지 않는 동안 수신 측의 동기를 유지하는 휴지 문자가 나갑니다. AFSK에서는 텍스트가 묶음으로 나가고 그 사이에는 톤이 없습니다.

### 수신

RTTY에서 **Testo ricevuto**(수신 텍스트) 패널은 왼쪽에 OK2ZAW의 IonoTTY 엔진 텍스트를, 오른쪽에 **세로 열**을 보여 줍니다. 이 열에는 스펙트럼과 **세로 워터폴**, **동조 십자 표시**, RTTY 설정, **무선기 동조** 버튼(십자 표시 아래, 패널 높이가 낮으면 옆)이 있습니다. 상태 줄은 패널 제목에 있습니다.

| 컨트롤 | 기능 |
|---|---|
| 상태 줄 | 시프트, 톤 쌍의 중심(AFC 편차 포함), SNR, 동기 / 탐색 중, 반전, 제외된 톤 |
| decoder: C (DeepRTTY) / A / B | 표시할 디코더. 선택은 다음 실행에도 유지(기본 C) |
| AFC | 디코더가 톤 쌍의 중심을 ±60 Hz 안에서 따라감(끄면 ±20 Hz). 기본으로 켜짐 |
| ATC | 두 톤의 레벨을 맞춤: 선택성 페이딩(한 톤이 사라짐)에도 글자를 잃지 않음. 기본으로 켜짐 |
| { } | Repeat Match 켜기/끄기. 기본으로 켜짐 |
| mark / shift | 톤(Hz): 값을 적고 Enter로 확정하거나, 위/아래 화살표 키나 마우스 휠로 변경(±5 Hz). 디코더, 워터폴, 십자 표시, 무선기 필터가 이를 따라감 |
| 필터(예: 250 Hz) | 무선기에서 읽은 폭. 클릭 = 좁게 / 넓게 |
| Altre…(기타…) | Impostazioni › Radio, keyer e audio(설정 › 무선기, 키어, 오디오)를 엶 |

AFC, ATC, { }, mark, shift는 즉시 적용되고 저장됩니다.

**동조 십자 표시.** MMTTY의 XY scope와 같습니다. 마크는 가로 타원(M)을, 스페이스는 세로 타원(S)을 그립니다. 동조가 맞으면 두 타원이 기울지 않고 십자로 교차합니다. 타원이 기울고 짧아지면 신호의 동조가 어긋난 것이고, 하나가 사라지면 시프트가 다르거나 그 톤이 없는 것입니다. 십자 표시는 AFC가 따라가는 톤이 아니라 설정한 톤을 쓰므로, 얼마나 어긋나 있는지 알 수 있습니다.

**무선기 동조.** 무선기를 원격으로 쓰고 있어 동조 다이얼이 앞에 없는 사람을 위한 기능입니다. **−**와 **+**는 무선기 주파수를 1 kHz, 100 Hz 또는 10 Hz씩 옮기고(누르고 있으면 계속 움직임), 패널 위에서 마우스 휠을 돌리면 10 Hz씩(Shift와 함께 돌리면 100 Hz씩) 옮깁니다. RIT 줄은 수신 주파수만 10 Hz씩 옮기며, «RIT»를 클릭하면 0으로 돌아갑니다. **Centra**(가운데 맞춤)는 포착된 RTTY 신호가 설정한 톤에 놓일 때까지 무선기 주파수를 옮깁니다. 모든 모드에서 위쪽의 주파수 표시 위에서도 휠을 쓸 수 있으며, 마우스 아래에 있는 자릿수가 바뀝니다. 송신 중에는 무선기 주파수가 움직이지 않습니다. 패널이 너무 작으면 버튼이 나타나지 않고, 주파수 표시 위에서 휠을 돌리는 방법만 남습니다.

### 세 가지 디코더

| 디코더 | 설명 |
|---|---|
| A | **raised cosine**(레이즈드 코사인) 톤 필터(−6 dB = 보 레이트)를 쓰는 IonoTTY 디코더. 2Tone과 같음 |
| B | 이동 합, ATC, 베이즈 타이밍을 쓰는 IonoTTY 디코더. 플러터와 페이딩에 더 강함 |
| C | **DeepRTTY**, e04의 신경망: 45.45 Bd, 170 Hz에서 단연 최고 |

디코더 C는 45.45 Bd, 시프트 170 Hz에서만 동작합니다. 동작하지 않거나(시프트가 다름) 한 톤이 제외되어 있으면, C를 골라도 A를 표시합니다. MASTER.SCP가 있으면 디코더 C가 콜사인 보정에 씁니다. AVX2가 없고 프로세서가 1~2개인 PC에서는 디코더 C가 경량 모드로 동작합니다(텍스트가 약 4초 늦음).

시험대 측정값(2026년 12월, 문자 오류율): 백색 잡음에서 C는 −6 dB까지 오류가 없고 −9 dB에서 2 %인 반면, A와 B는 신호가 강해도 4~14 %를 놓칩니다. A가 C보다 나은 유일한 경우는 신호 바로 옆 60 Hz에 CW가 있을 때입니다. 레이즈드 코사인은 A의 평균 오류율을 16.1 %에서 15.4 %로 낮추지만 B에서는 나빠지므로 A에만 적용합니다.

### RTTY 워터폴

주파수는 가로 방향입니다. 위쪽은 스펙트럼(한 칸당 10 dB), 아래는 워터폴이며 가장 새 줄이 맨 위입니다. 주황색 선은 마크(실선)와 스페이스(점선)이며 ±0.8 보 폭의 띠가 있습니다. 초록 삼각형은 AFC가 실제로 신호를 따라가는 위치를 보여 줍니다(동기 상태이고 SNR이 6 dB 이상일 때). 마우스 아래에는 클릭했을 때 마크와 스페이스가 갈 위치를 나타내는 점선 두 개와 주파수(Hz)가 표시됩니다. 오른쪽 아래: AFC, SNR, 신호가 반전되었으면 REV, 표시 폭.

**표시 폭.** 사운드 카드나 LAN 오디오에서는 표시 범위가 **톤 쌍을 중심으로 600 Hz**입니다(휠: 600, 500, 350 Hz). 무선기가 이미 필터링했고 RTTY 필터는 좁기 때문입니다. 현재 RTTY에서 SDR은 이 워터폴이 아니라 스키머에만 쓰입니다(10장).

| 마우스 | 효과 |
|---|---|
| 두 신호 자국의 가운데 클릭 | 튜닝: 클릭한 지점을 중심으로 마크와 스페이스가 이동 |
| 톤(마크 또는 스페이스) 클릭 | 그 톤을 **제외**(2Tone 방식 뮤트). 한 톤에 QRM이 있을 때 유용: 다른 톤으로 디코딩 |
| 제외된 톤이나 톤 쌍의 중심을 다시 클릭 | 톤 복귀: 다시 두 톤으로 디코딩 |
| 오른쪽 클릭 | HAM 톤: 설정의 마크와 시프트로 돌아감 |
| 휠 | 표시 폭(위로 = 좁게) |
| Ctrl + 휠 | 밝기 |
| Shift + 휠 | 대비 |

표시 폭, 밝기, 대비는 저장됩니다. 제외된 톤은 회색으로 덮이고 라벨에 «✕»가 붙습니다. 뮤트는 디코더 A와 B에 적용됩니다.

### Repeat Match

2Tone(G3YYD)의 아이디어입니다. 콘테스트에서는 콜사인과 교환 정보가 반복됩니다(«IC8TEM IC8TEM», «599 123 123»). 같은 단어가 다시 오면 사본들을 합칩니다: A와 B는 **비트 단위**(비트 LLR), C는 **글자 단위**(신경망 신뢰도). 합친 단어는 바로 앞에 받은 것과 다르면 표시된 단어 끝에 하늘색으로 **{ } 안에** 나타납니다. 3글자 이상인 단어만 해당하며, 최근 12개 단어 중에서 찾습니다.

### 클릭할 수 있는 텍스트, 숫자와 문자

| 텍스트 위 마우스 | 효과 |
|---|---|
| 단어 클릭 | 콜사인 입력란으로 |
| 콜사인을 Ctrl + 클릭 | 대기: 진행 중인 QSO 다음에 교신(아래 참조) |
| Shift + 클릭 | 그 줄의 교환 정보 전체(아래 참조); 줄에 교환 정보가 없으면 그 단어를 교환 정보 입력란으로 |
| 숫자, 6글자 로케이터, 또는 Q…P 문자만으로 된 단어 클릭; 콜사인을 이미 썼으면 숫자 없는 약어(KR, MA)도 | 그 줄의 교환 정보 전체, Shift + 클릭과 같음 |
| 끌기 | 선택. 클릭하면 선택한 부분을 씀 |
| 단어를 오른쪽 클릭 | 문자 ↔ 숫자(예: «TOO» → «599», «QPQ» → «101»). 다시 누르면 받은 그대로 돌아감 |

오른쪽 클릭으로 변환한 단어는 주황색으로 표시됩니다.

**텍스트 지우기.** CW에서는 수신 텍스트 위에서, RTTY에서는 단어에서 떨어진 곳에서 **오른쪽 클릭**하면 **텍스트 지우기** 메뉴가 열립니다.

**대기 중인 콜사인.** 한 국과 교신하는 동안 다른 콜사인을 **Ctrl + 클릭**하면 대기에 들어갑니다. RTTY에서는 이 줄이 자유 텍스트 위에 있습니다. 동작 방식은 5장의 «대기 중인 콜사인(Alt+A)»에 있습니다.

**줄 전체의 교환 정보.** 교환 정보를 클릭하면 모든 입력란이 한 번에 채워지며, 반복된 값은 한 번만 씁니다: «599 123 123» → 599와 123; «599 KR KR» → 599와 KR; «599 05 MA 05 MA» → 599, 05, MA. 콜사인, TU, DE, BK와 다른 업무용 단어는 건너뜁니다. 반복이 일치하지 않으면(«599 123 128») 가장 그럴듯한 값(목록에 있는 값, 다음으로 가장 많이 반복된 값, 다음으로 같은 국에서 이미 받은 일련번호에 가장 가까운 값)이 입력란에 들어가고, 입력란을 바꿀 때까지 그 아래에 **«scambio incerto: Nr 123/128 — controlla»**(불확실한 교환 정보: Nr 123/128 — 확인하세요)가 나타납니다. 모든 RTTY 콘테스트와 다른 디지털 모드에 적용됩니다.

**숫자 손실(FIGS 손실).** RTTY에서는 숫자가 문자로 올 수 있습니다. 키보드 윗줄의 10글자(Q W E R T Y U I O P)가 숫자 1…0입니다. 숫자 입력란(RST, 일련번호, 존…)으로 보낸 값은 자동으로 변환되지만, 그 입력란에 맞는 결과일 때만입니다(RST 5x9, CQ 존 1–40…). 문자 입력란과 콜사인에서는 아무것도 바뀌지 않습니다. 값은 RST를 건너뛰고 첫 번째 빈(또는 599/59인) 교환 정보 입력란에 들어갑니다.

### WAE RTTY의 QTC

QTC 세션(Ctrl+Z)이 수신으로 열려 있으면 수신 텍스트의 줄이 자동으로 표를 채웁니다. 공백(`0000 IC8TEM 999`)이든 하이픈(`0000-IC8TEM-999`)이든 슬래시든 상관없습니다. 헤더 `QTC 43/8`은 시리즈를 채웁니다.

줄은 인터넷 없이 PC에서 돌아가는 작은 **신경망**이 찾습니다. 문자 하나가 깨졌거나 주위에 다른 텍스트가 있어도 시각, 콜사인, 번호를 알아봅니다. 확실한 줄은 초록색, 나머지는 **노란색**이 됩니다: 텍스트를 보고 **OK**로 확정하거나 **AGN**을 요청하십시오. 같은 줄이 두 번 서로 다르게 들어오면 두 사본이 일치할 때까지 노란색으로 남습니다.

> ⚠ 주의: 수신 오류가 많으면 초록색 줄도 틀릴 수 있습니다. 한 문자가 있을 법한 다른 문자로 바뀐 경우(DL5JS → DL6JS)는 텍스트만으로는 알 수 없습니다. 의심스러우면 AGN을 요청하십시오. 신경망은 실제 전파 녹음이 아니라 컴퓨터로 만든 RTTY 텍스트로 학습되었습니다.

## 9. SSB, 음성 메시지, QTC

### WavPTT 방식 음성 메시지

SSB, FM, AM에서 F1–F12 키는 각각 WAV 파일 하나를 PTT를 켜고 재생합니다. 송신 중에 누른 키는 **대기열**에 들어갑니다: 50 ms 쉰 뒤 이어지며 PTT는 켜진 채입니다. **Esc**는 중단하고 대기열을 비웁니다.

**Impostazioni › Macro e messaggi vocali…**(설정 › 매크로와 음성 메시지…)의 Fonia(음성) 섹션:

| 항목 | 기능 |
|---|---|
| Volume(볼륨) | 로그 눈금: 0 = 무음, 1 ≈ 파일 그대로(기본), 50 ≈ ×32, 100 = ×1000. 최대를 넘는 피크는 제한됨 |
| Filtro(필터) | 없음, 300–2700 Hz(기본), 500–2400 Hz, 500–2100 Hz: 4차 버터워스 대역 통과, 컴프레서 뒤 |
| Compressore(컴프레서) | Spento(끔), 3(기본) … 13 dB: 2:1, 강한 피크를 그만큼 dB 낮추고 같은 dB만큼 보상 |
| Ritardo PTT → voce (ms)(PTT → 음성 지연) | PTT를 켠 뒤 메시지 시작까지 대기, 0–300(기본 100) |

키마다 **SSB F1…F12** 줄이 하나씩 있습니다:

| 요소 | 기능 |
|---|---|
| Etichetta(라벨) | 버튼에 표시되는 텍스트 |
| Testo(텍스트) | 메시지 내용 메모 |
| File WAV(WAV 파일) | 파일. **…**로 고르면 프로필의 `WAV` 폴더로 복사됨 |
| ▶ | 기본 사운드 카드로 시험 재생, PTT 없이, 고른 볼륨·필터·컴프레서 적용 |
| ■ | 시험 재생 중지 |
| composta(조합) | 파일 뒤에 콜사인을 한 글자씩 읽음 |
| 기록 | `{LOG}`처럼 키가 QSO도 기록합니다; 인사를 육성으로 하는 경우처럼 WAV 파일이 없어도 됩니다 |

**조합 음성.** 프로필의 `voce` 폴더(**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** = 설정 › 매크로와 음성 메시지… › 조합 음성 › 폴더 열기)에 문자와 숫자별 녹음을 넣습니다: `a.wav` … `z.wav`, `0.wav` … `9.wav`, 사선 «/»용 `stroke.wav`. «composta»로 표시한 메시지는 이 녹음으로 입력란의 콜사인을 읽습니다.

> ℹ 참고: Linux와 macOS에서는 파일 이름의 대소문자를 구분합니다. 소문자를 쓰세요(`a.wav`).

**TCI.** **Audio e PTT via TCI**(TCI를 통한 오디오와 PTT, 10장)를 쓰면 메시지가 사운드 카드 대신 TCI를 통해 SunSDR/ExpertSDR 무선기로 갑니다(PTT 포함).

송신 중에는 오른쪽 아래에 `▶ Fn etichetta`가 표시됩니다. 파일이 없으면 프로그램이 알려 줍니다.

### QSO 녹음기

**설정 › 무선기, 키어, 오디오… › 오디오**의 **QSO 녹음기**는 QSO마다 오디오 한 토막을 저장합니다: 기본은 로그에 기록하기 10초 전부터 15초 후까지입니다. 켜기 전까지는 꺼져 있습니다. 같은 화면에서 고른 입력에서 녹음하며, 네트워크 무선기는 네트워크에서 녹음합니다.

WAV 파일은 로그 옆 폴더에 저장되며 QSO당 약 0.4 MB입니다. 최대 용량(기본은 로그당 2 GB)을 넘으면 가장 오래된 것부터 삭제합니다. 다시 들으려면 로그의 QSO에서 Ctrl+오른쪽 클릭하고 **▶ 이 QSO 다시 듣기**를 고릅니다. 다시 듣기는 PC 헤드폰으로만 나가고 무선기로는 절대 가지 않으며, 송신하면 멈춥니다. 시작되지 않으면 **Uscita per l'ascolto**(청취용 출력)를 고르십시오(아래).

### 최근 30초 다시 듣기

콜사인이나 번호를 알아듣지 못했습니까? **Impostazioni › Radio, keyer e audio… › Audio**(설정 › 무선기, 키어, 오디오… › 오디오)에서 **Riascolto degli ultimi 30 secondi**(최근 30초 다시 듣기)를 켜 두면(기본값은 꺼짐) **Alt+Y**가 방금 수신한 것을 다시 들려줍니다. 다시 누르면 멈춥니다. **Alt+Shift+Y**는 파일로 저장합니다. 아래쪽 막대의 **↺ 30 s** 표시로도 됩니다: 클릭하면 다시 듣고, 오른쪽 클릭하면 저장합니다.

- 오디오는 저장할 때까지 메모리에만 있습니다. 날짜, 시각, 콜사인, 밴드, 모드가 들어간 `ascolto_…wav` 파일은 로그 옆의 오디오 폴더에 들어가며 저절로 삭제되지 않습니다.
- 내 송신은 들어 있지 않습니다. 송신하면 다시 듣기가 멈춥니다.
- 소리는 **Uscita per l'ascolto**(청취용 출력), 즉 PC 헤드폰으로 나옵니다: 같은 **Audio**(오디오) 섹션에서 고르십시오. 이 출력과 **Uscita (verso la radio)**(출력(무선기로))가 둘 다 «predefinito»(기본값)이거나, 같은 사운드 카드이거나 이름이 같거나, 고른 사운드 카드가 더 이상 없으면 다시 듣기가 시작되지 않습니다. «Riascolto fermo: …»(다시 듣기 정지: …) 메시지가 이유를 알려 줍니다. 녹음한 QSO에도 똑같이 적용됩니다.
- 12 kHz IF를 쓰면 사운드 카드에서 다시 들을 오디오가 들어오지 않습니다.

### 수신 잡음 감소(RNNoise)

> **중요 — 무선기가 아니라 PC로 듣습니다.** 깨끗해진 오디오는 **PC에 연결된 헤드폰이나 스피커에서만** 나옵니다(**Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto**(설정 › 무선기, 키어, 오디오 › 오디오 › 청취용 출력)에서 고른 출력). **무선기의** 스피커와 헤드폰 단자는 잡음이 그대로인 원래 오디오를 계속 냅니다: 프로그램은 이를 바꿀 수 없습니다. 무선기 음량을 줄이십시오(또는 헤드폰을 PC로 옮기십시오). 그렇지 않으면 수십 밀리초 어긋난 두 오디오가 함께 들립니다. 처음 켤 때 프로그램이 알림으로 이를 상기시킵니다.

SSB, AM, FM에서 프로그램은 음성에서 잡음을 없애는 작은 신경망인 **RNNoise**(Xiph.Org, BSD 라이선스)로 수신 오디오를 깨끗하게 할 수 있습니다. 시험 기능이며 **기본값은 꺼짐**입니다.

경로: 무선기의 오디오(디코더와 같은 **Ingresso (dalla radio)**(입력(무선기에서)), 또는 **Audio dalla rete**(네트워크 오디오)로 받는 무선기의 네트워크 오디오) → 48 kHz → 10 ms 단위의 RNNoise → 원래 오디오와 혼합 → PC의 **Uscita per l'ascolto**(청취용 출력).

| 상자(Impostazioni › Radio, keyer e audio › Audio) | 기본값 | 하는 일 |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise)(SSB 잡음 감소(신경망 RNNoise)) | 꺼짐 | PC 헤드폰으로 깨끗한 청취를 켬 |
| Uscita per l'ascolto (cuffie del PC)(청취용 출력(PC 헤드폰)) | 기본 | PC의 사운드 장치나 헤드폰; 무선기에 연결된 사운드 장치는 **아님**(그것은 송신용). 다시 듣기를 쓰려면 기본값으로 두지 말고 골라야 함 |
| Miscela (% di audio ripulito)(혼합(깨끗한 오디오 %)) | 70 | 100 = 깨끗한 오디오만; 70 = 깨끗한 오디오 70 %와 원래 오디오 30 %; 0 = 원래 오디오만 |
| Riserva audio (ms)(오디오 여유(ms)) | 30 | 입력과 출력 사이의 여유: 높을수록 끊김은 줄지만 지연이 늘어남(무선기의 네트워크 오디오에서는 최소 60) |

**Ctrl+Shift+N**(또는 아래쪽 막대의 `NR` 클릭, 또는 **Visualizza › Riduzione del rumore in SSB**(보기 › SSB 잡음 감소))으로 켜고 끕니다.

**음성에서만.** CW, RTTY, 디지털 모드에서는 오디오가 **그대로** 지나갑니다: 신경망이 고정된 톤을 잡음으로 여겨 없애 버리기 때문입니다(시험에서 레벨에 따라 0에서 −50 dB, 즉 예측할 수 없음). PC 헤드폰은 어쨌든 계속 소리를 냅니다.

> ℹ 참고: 입력 장치는 CW와 RTTY 디코더에도 열린 채로 있습니다: Windows와 macOS는 항상 허용합니다. Linux에서는 PulseAudio나 PipeWire(또는 dsnoop을 쓰는 ALSA «default» 장치)가 필요하며, 그렇지 않으면 둘 중 하나가 장치를 열지 못하고 프로그램이 이를 알립니다.

**기대할 수 있는 효과**(300–2700 Hz로 거른 합성 음성과 같은 대역의 쉿 소리로 측정):

| 신호/잡음 | 혼합 70 % | 혼합 100 % |
|---|---|---|
| 20 dB | 단어 사이 쉿 소리 −9 dB, 음성 변화 없음 | 쉿 소리 −16 dB, 음성 변화 없음, 약간의 잡티 |
| 10 dB | 쉿 소리 −10 dB, 음성 −2 dB, 명료도 변화 없음 | 쉿 소리 −26 dB, 음성 −2 dB, 명료도 약간 낮아짐 |
| 5 dB | 쉿 소리 −10 dB, 음성 −4 dB | 음성 −6 dB: 단어 일부가 사라짐 |
| 0 dB | 이점 없음 | 음성까지 없앰(−14 dB) |

실제로는: **강하거나 중간인** 신호에서는 듣기가 훨씬 편해집니다(단어 사이의 쉿 소리가 사라짐). **한계에 있는** 신호에서는 혼합을 낮추거나 끄십시오. 신경망이 약한 음성까지 없앨 수 있기 때문입니다. 그래서 기본 혼합이 70 %입니다.

**지연과 CPU.** 입력에서 헤드폰까지 약 60–70 ms(사운드 장치 10 ms, 신경망 20 ms, 여유, 출력 10 ms). RNNoise는 코어 하나의 약 1–2 %(2,3 GHz Xeon에서 오디오 10 ms당 0,12 ms)와 1 MB 미만의 메모리를 씁니다. 아래쪽 막대의 `NR 1,2 %`가 사용 중인 CPU를 보여 주며, 마우스를 올리면 지연, 최고치, 음성 확률, 오디오 끊김이 보입니다(오류가 나면 진단 파일에도).

**2018년 모델을 쓰는 이유.** RNNoise의 최신 모델(2025)은 모든 SSB 필터처럼 250–300 Hz 아래 저음이 잘려 있으면 SSB 음성을 없애 버립니다(깨끗한 음성에서도 −20 dB). 2018년 모델(RNNoise 0.1.1)은 음성을 그대로 둡니다. 자세한 내용은 `native/rnnoise/README.md`.

### QTC(WAE)

WAE 콘테스트에서는 **QTC 세션**을 **Ctrl+Z**로 엽니다. 닫혀 있는 동안에는 패널이 보이지 않습니다. Ctrl+Z를 누를 때마다 다음 상태로 넘어갑니다: **수신**, **송신**, 닫힘. 규정이 허용하지 않는 방향은 건너뜁니다: CW와 SSB에서 유럽 국은 수신만, 유럽 밖의 국은 송신만 있습니다. 마우스로는 입력란 옆의 두 버튼 **Ricevi QTC**(QTC 수신)와 **Trasmetti QTC**(QTC 송신)를 쓰며, WAE 콘테스트에서만 나타납니다. 켜진 버튼은 초록색이고, 한 번 더 클릭하면 닫힙니다.

QTC를 받는 상대 또는 보내는 상대는 왼쪽 아래 **Nominativo**(콜사인) 입력란에 있는 국입니다.

**시리즈.** `QTC 43/8`은 시리즈 번호 43, QTC 8개라는 뜻입니다. 첫 숫자는 1부터 차례로 세는 시리즈 번호로, 보내는 쪽이 정합니다. QSO의 일련번호와는 아무 관계가 없습니다. 송신에서는 프로그램이 넣고, 수신에서는 직접 입력합니다(RTTY에서는 텍스트에서 읽어 옵니다).

**색.** 각 칸은 비어 있으면 빨간색, 맞지 않거나 확인이 필요하면 노란색, **데이터가 타당하면 초록색**입니다: 시각은 0000에서 2359 사이, 콜사인은 있을 법한 형태, 번호는 1–4자리. 초록색은 «가능한 형태로 쓰였다»는 뜻이지 «맞게 받아 적었다»는 뜻이 아닙니다: 5를 6으로 잘못 들어도 초록색입니다. 수신에서 MASTER.SCP에도 로그에도 없는 콜사인은 노란색으로 남습니다. 맞는 콜사인이라면 그 줄은 그대로 저장됩니다.

**수신하기**

| 버튼 | 기능 |
|---|---|
| Pronto(준비됨) | 받을 준비가 되었다고 알림(`QRV`) |
| Intest. AGN(헤더 AGN) | 헤더, 즉 시리즈 번호와 QTC 수를 다시 요청 |
| AGN 1 … AGN 10 | 그 줄을 다시 요청. 다시 들어온 줄이 이전 것을 대신함 |
| AGN mancanti(빠진 줄 AGN) | 빠졌거나 노란색인 줄을 한꺼번에 다시 요청. 왼쪽 번호로 줄을 직접 고를 수 있음 |
| Tutto AGN(전체 AGN) | 시리즈 전체를 다시 요청 |
| Roger(수신 확인) | 그 줄의 수신을 확인. CW와 SSB에서는 번호에서 Enter를 누르면 자동으로 나감 |
| OK | RTTY에서: 노란색 줄을 그대로 맞는 것으로 확정 |
| Salva(저장) | QTC를 로그에 넣고 닫음 |

**CW**와 **SSB**에서는 불러 주는 줄을 입력하고 번호에서 **Enter**를 누릅니다: 수신 확인이 나가고(CW에서는 `R`만) 커서가 다음 줄로 넘어갑니다. SSB에서는 수신 확인을 직접 말하거나, 버튼을 오른쪽 클릭해 고른 WAV 파일로 내보냅니다. **RTTY**에서는 수신 텍스트에서 줄이 자동으로 채워집니다(RTTY 장 참조).

**송신하기.** 열면 아직 넘기지 않은 가장 오래된 QSO로 줄이 이미 준비되어 있습니다: 국당 최대 10개이며, 그 국 자신의 QSO는 절대 넣지 않습니다. 이미 QTC로 보낸 QSO는 나중에 콜사인, 시각 또는 번호를 고쳐도 다시 보내지 않습니다. 오래된 버전으로 만든 로그와 가져온 로그에서는 고친 QSO가 보낼 것 사이로 돌아올 수 있습니다: 그런 로그에서는 확인하십시오.

| 버튼 | 기능 |
|---|---|
| Pronto?(준비됐습니까?) | 상대가 준비되었는지 물음(`QRV QTC?`, RTTY에서는 `R U QRV BK`) |
| Manda intest.(헤더 보내기) | 헤더를 보내거나 반복 |
| Manda 1 … Manda 10(1 … 10 보내기) | 그 줄을 보내거나 반복. ✓ = 이미 보냄 |
| Manda tutto(모두 보내기) | RTTY 전용: 헤더, 모든 줄, 확인 요청 |
| Manda scelte(고른 줄 보내기) | 왼쪽 번호로 고른 줄을 반복 |
| Prepara dal log(로그에서 준비) | 시리즈를 다시 구성 |
| Salva(저장) | QTC를 로그에 넣음 |

CW와 SSB에서는 한 줄씩 진행합니다: Enter를 누르면 줄을 보내고 다음 줄로 넘어가며, 상대의 수신 확인을 기다립니다. SSB에서는 직접 읽습니다. 문자와 숫자의 WAV 파일이 있으면 프로그램이 대신 읽어 줍니다.

RTTY에서는 QTC가 하나씩 **각자의 줄로** 나갑니다:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**받은 QTC 저장.** «Salva»(저장)를 누르거나, 패널을 닫거나, 다른 국으로 넘어가면 프로그램이 시리즈를 살펴봅니다:

- **모두 있고 읽을 수 있으면**(헤더가 밝힌 만큼 줄이 있고 노란색이 없음) 저절로 기록합니다;
- **빠진 것이 있으면** 이유와 함께 묻습니다. 예: «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?»(W1AW에서 10줄 중 5줄 받음: 저장할까요, 삭제할까요?). **Salva**(저장)는 완전한 줄을 남기고, **Cancella**(삭제)는 버리며, **Continua a copiare**(계속 받아 적기)(Enter와 Esc도 가능)는 시리즈로 돌아갑니다.

줄은 언제나 그것을 보내는 국의 것입니다: 그 국의 콜사인을 고치면 줄도 따라가고, 다른 국을 입력하면 먼저 그 줄부터 처리합니다. 시리즈가 열린 채 프로그램이 닫혀도 줄은 없어지지 않습니다: 다시 열면 «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle»(…의 QTC …줄이 아직 저장되지 않았습니다: Ctrl+Z로 이어서 하기)가 나옵니다.

QTC는 저장되었을 때만 로그에 들어가고 점수가 올라갑니다: QTC 하나에 1점, 양쪽 모두에게. 송신에서 «Salva»(저장)는 콜사인, 시리즈, 시각, 번호, 국당 10개 한도를 검사합니다. 규정이 허용하지 않는 방향은 알려 주지만 금지하지는 않습니다. Cabrillo에는 `QTC:` 줄로 나갑니다.

수신 확인, AGN, 준비, 종료 문구는 해당 버튼을 오른쪽 클릭해 바꿉니다.

**로그 속의 QTC.** QTC는 하나마다 로그에 자기 줄이 있으며, 시간순으로 다른 색으로 표시됩니다. Modo(모드) 열에는 N1MM처럼 «RQTC»(받음) 또는 «SQTC»(보냄), Nominativo(콜사인) 열에는 QTC를 주고받은 상대 스테이션, 교환 내용 열에는 시리즈, 시각, 콜사인, 번호가 나오고, 맨 끝에는 «QTC ricevuto»(받은 QTC) 또는 «QTC mandato»(보낸 QTC)가 표시됩니다. 고치려면 더블 클릭하거나 오른쪽 버튼을 누르고, 지우려면 Del을 누릅니다(확인을 요구함). Ctrl+Shift+Z는 변경을 취소하며, 함께 저장한 시리즈는 한 번에 없앱니다.

**QTC 창(Alt+Q).** 입력란의 콜사인, 비어 있으면 마지막 QSO의 국에 대해 별도 창을 엽니다. 유럽 국이면 **Ricezione**(수신)로 열립니다: 시리즈에는 이미 가능한 줄 수가 들어 있고(예: «/10», 이미 7개를 받았으면 «/3») 커서는 보내는 쪽이 정하는 시리즈 번호에 있습니다. 국당 10 QTC 한도를 넘는 줄은 꺼져 있습니다. CW와 SSB에서는 불러 주는 줄을 입력하고(번호에서 Enter = 다음 줄), RTTY에서는 받은 텍스트의 줄을 클릭하거나 «Riga»(줄) 입력란에 붙여 넣습니다. **Ctrl+Enter**로 시리즈를 기록합니다. 창을 닫을 때는 패널과 같은 규칙이 적용됩니다. 유럽 밖에서(또는 «Invio»(보내기)를 고르면) 창은 아직 넘기지 않은 QSO의 **대기열**에서 다음 시리즈를 준비합니다: 최대 10개, 그 국 자신의 QSO는 절대 넣지 않고, 그 국과 남은 QTC 범위 안에서, 마지막으로 보낸 번호 다음의 시리즈 번호로. **Trasmetti serie**(시리즈 송신)로 보내고(`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati**(넘긴 것으로 표시)로 기록하고 다음 시리즈를 준비합니다.

**알림.** 아직 QTC를 줄 수 있는 국과 QSO한 뒤 «QTC? 3 ancora possibili con W1AW»(QTC? W1AW와 아직 3개 가능)가 나타납니다. **Shift+Alt+Q**는 CW나 RTTY로 «QTC?»를 보냅니다(음성에서는 말로 묻습니다). 콜사인을 입력하면 입력란 아래 줄에 «QTC: 7 ricevuti, 3 ancora possibili»(QTC: 7개 받음, 아직 3개 가능)가 나옵니다.

**QTC의 방향.** CW와 SSB: 유럽 밖의 국에서 유럽 국으로만. RTTY: DARC 규정(§12)은 «Only QTC traffic must be performed between different continents», 즉 서로 다른 대륙의 국 사이라고 합니다. 유럽 국에게는 «유럽 밖의 세계와만»과 같습니다. 따라서 유럽 국은 RTTY에서 유럽 밖의 전 세계와 QTC를 주고받을 수 있지만, 규정은 예를 들어 일본–미국 사이도 허용합니다: 프로그램은 규정을 따릅니다.

**멀티플라이어의 가중치.** WAE에서 새 국가는 80 m에서 ×4, 40 m에서 ×3, 20, 15, 10 m에서 ×2의 가치가 있습니다: 입력란 아래 줄과 밴드맵에 표시됩니다(«+4 molt.»). 유럽 국에게 W, VE, VK, ZL, ZS, JA, BY, PY와 아시아 러시아는 콜 지역별로 셉니다: 이동 운용 K1ABC/6은 사선 뒤의 지역(W6)으로 셉니다.

## 10. 무선기, PTT, TUNE, 네트워크 무선기, 앰프, 로테이터

모두 **Impostazioni › Radio, keyer e audio…**(설정 › 무선기, 키어, 오디오…)에서 설정합니다. OK를 누르면 연결이 즉시 다시 시작됩니다. 각 항목은 15장에서 설명합니다.

### 무선기 연결

| 연결 | 용도 |
|---|---|
| nessuna radio(무선기 없음) | 주파수와 모드는 직접 바꿈 |
| porta COM / USB (Hamlib)(COM / USB 포트) | YA-CONTEST 안의 Hamlib. **Porta condivisa**(공유 포트)를 켜면 YA-CONTEST가 포트를 열고 Hamlib은 내부 브리지를 거침: CAT, PTT, CW, FSK를 같은 포트에 둘 수 있음(예: IC-7300) |
| Icom in rete LAN(LAN 연결 Icom) | RS-BA1 프로토콜, wfview와 같음: YA-CONTEST가 UDP 로그인을 하고 Hamlib은 로컬 브리지를 통해 CI-V로 통신 |
| Kenwood TS-890 / TS-990 in rete LAN(LAN 연결 Kenwood) | KNS: YA-CONTEST가 로그인하고 Hamlib은 로컬 브리지를 통해 CAT로 통신 |
| rigctld esterno(외부 rigctld) | Hamlib 데몬, 입력한 주소(기본 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto)(원격 서버) | 무선기 옆에 둔 IP-TRX-CTRL 서버를 통해 국의 무선기를 사용: CAT, PTT, CW, 오디오를 네트워크에서 암호화(«IP-TRX-CTRL 원격 국» 참고) |

무선기 목록은 불러온 Hamlib 라이브러리에서 가져옵니다(안 되면 `data/hamlib_rigs.csv`에서): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache가 맨 위, 그다음 다른 제조사. 처음 몇 글자를 입력해 검색합니다. 괄호 안의 숫자는 Hamlib 모델 번호입니다.

무선기가 응답하지 않거나 USB 케이블이 빠지면 프로그램이 스스로 다시 시도합니다: 다시 연결되면 설정을 다시 열 필요가 없습니다. 읽은 주파수는 표시줄에 나옵니다. 무선기의 모드가 프로그램의 모드를 바꿉니다(FT8/FT4 전용 콘테스트이거나 WSJT-X가 켜져 있으면 DATA/USB를 FT8/FT4로 봄). 프로그램은 밴드와 모드별로 마지막 주파수를 기억합니다. 무선기가 주파수를 거부하면(없는 밴드, 한계 초과) 화면과 로그는 실제 주파수로 돌아갑니다.

**DATA의 의미.** 많은 무선기가 DATA 모드(USB-D, LSB-D)를 RTTY에도, PC에서 보내는 음성 메시지에도 씁니다. **Impostazioni › Radio, keyer e audio…**(설정 › 무선기, 키어, 오디오…)에서 로그에 무엇으로 볼지 고르십시오: **secondo il contest**(콘테스트에 따라, 기본), **RTTY** 또는 **SSB**. «콘테스트에 따라»는 음성이 있고 RTTY와 디지털이 없는 콘테스트에서는 SSB, 나머지에서는 RTTY입니다. SSB를 골라도 무선기는 DATA에 그대로 있습니다.

**CAT 끊김.** 무선기가 더 이상 응답하지 않으면 주파수가 «CAT perso»(CAT 끊김)라는 문구와 함께 빨간색이 되고, 로그는 마지막으로 읽은 주파수로 계속합니다. 첫 QSO에서 창이 «Su che banda era il QSO con …?»(…와의 QSO는 어느 밴드였습니까?)라고 묻습니다: ← →는 밴드, ↑ ↓는 모드를 바꾸고, Enter는 확인, Esc는 그대로 둡니다. 그 뒤에는 CAT가 돌아올 때까지 다시 묻지 않습니다. 이렇게 한 QSO는 Banda(밴드) 열에 «⚠»가 붙고 다시 볼 QSO에 들어갑니다(5장). CAT가 돌아오면 화면이 다시 무선기에 맞춰집니다. **Se il CAT cade**(CAT가 끊기면)에서 끕니다(15장).

**IC-9700: MAIN과 SUB.** 프로그램은 송신이 나가는 MAIN으로 동작합니다. 무선기 패널에서 밴드를 바꾸었을 때와 연결할 때 **ascolto 432,200 ?**(청취 432,200 ?)가 나타날 수 있습니다: SUB를 고른 것인지 MAIN이 밴드를 바꾼 것인지 아직 모르는 상태입니다.

- 송신하거나, 번호를 주거나, 기록하기 전에 **프로그램이 스스로 확인합니다**: 잠깐 MAIN으로 갔다가 SUB로 돌아옵니다.
- MAIN이 다른 밴드에 있으면 메시지가 나가지 않고 QSO도 기록되지 않습니다. 로그, 번호, 로테이터가 그 밴드로 넘어갑니다: 번호를 보고 다시 하십시오.
- 무선기가 이미 송신 중이거나 응답하지 않으면 송신도 기록도 하지 않습니다: PTT를 놓고 다시 하십시오.
- **«ascolto»(청취)를 클릭하면** 바로 정해집니다: 그때부터 MAIN이 듣고 있는 주파수에 있게 됩니다.

> ⚠ 주의: PTT를 손으로 누르면 프로그램이 미리 확인할 수 없습니다. 패널에서 밴드를 바꾼 뒤에는 **ascolto**(청취)를 클릭하고 나서 송신하십시오: 그때까지 앰프와 로테이터는 이전 밴드에 머뭅니다.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz(최대 ±9900 Hz), 무선기 상태에 표시됩니다.

**모드별 전용 필터.** 프로그램이나 무선기에서 모드가 바뀌면 YA-CONTEST가 그 모드의 필터 폭을 무선기로 보냅니다. 기본값은 CW 600 Hz, RTTY 250 Hz, SSB 2400 Hz입니다. **Ctrl+Shift+F**(또는 아래쪽 막대의 «Filtro … Hz»(필터 … Hz) 클릭)로 좁은 필터와 넓은 필터를 오갑니다. 무선기에서 필터를 바꾸면 모드를 바꿀 때까지 그 선택이 유지됩니다. 무선기마다 쓸 수 있는 폭이 다릅니다. 무선기가 요청보다 좁은 폭을 고르면 프로그램이 그다음 넓은 폭을 시도합니다. 송신 중에는 필터를 건드리지 않으며, AM과 FM에서는 무선기의 필터가 그대로 유지됩니다. 무선기가 지원하면 Hamlib(케이블과 네트워크), rigctld, IP-TRX-CTRL에서 작동합니다.

**RTTY 필터와 톤.** FSK(무선기가 RTTY 모드)에서는 무선기가 자신의 마크에 맞춰 필터 중심을 잡습니다. AFSK에서는 무선기가 LSB 데이터 모드이고 필터 중심이 1500 Hz입니다. 마크가 2125이면 250 Hz 필터가 톤을 잘라 버리므로, 프로그램은 두 톤이 들어가는 폭(1700 Hz)을 요청합니다. AFSK에서 정말로 250 Hz를 쓰려면 마크 **1415**와 시프트 170을 사용하십시오. 그러면 톤이 필터 한가운데에 들어갑니다.

### LAN 오디오가 있는 네트워크 무선기

네트워크 Icom과 Kenwood에서는 IP 주소, 포트(0 = 표준: Icom 50001, Kenwood 60000), 무선기의 사용자와 비밀번호를 입력합니다. **Audio dalla rete**(네트워크 오디오)를 켜면 수신(CW, RTTY, 워터폴)과 AFSK·음성 메시지·TUNE 송신이 LAN으로 오가며 사운드 카드가 필요 없습니다. Icom: 무선기 오디오 스트림(포트 50003). Kenwood: KNS VoIP(UDP 포트 60001. 무선기 메뉴에서 변조 소스를 LAN으로 설정).

> ⚠ 주의: 네트워크 오디오는 아직 시험 중입니다. 형식은 wfview와 open890에서 가져왔습니다. Kenwood에서는 다른 프로그램(ARCP-890)이 무선기에 연결되어 있으면 무선기가 연결을 거부합니다.

**IP-TRX-CTRL과 같은 방식.** 네트워크 무선기 직접 연결에는 IP-TRX-CTRL(IC8TEM 작)의 몇 가지 방법을 씁니다:
- Icom: 스트림 요청에는 항상 무선기의 전체 식별자(16바이트)를 넣습니다. IP-TRX-CTRL, MSHV-IC8TEM과 같으며 IC-7300MK2에 필요합니다;
- Icom: 오디오는 24 kHz로 요청하지 않습니다(무선기는 그 조합을 받아들이지만 그 뒤 오디오를 보내지 않음). 16 또는 48 kHz를 씁니다;
- Icom: **무선기의 스코프**(CI-V 명령 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705)는 네트워크 CI-V 스트림으로 들어와 팬어댑터가 됩니다. **Impostazioni › Radio › Panadapter › Sorgente**(설정 › 무선기 › 팬어댑터 › 소스)에서 «Spettro della radio»(무선기 스펙트럼)를 고르세요. 스코프 데이터는 Hamlib에 전달되지 않습니다. 무선기가 보내기를 멈추면(스코프 설정 변경 등) 프로그램이 5초 뒤 다시 켭니다;
- Kenwood TS-890S: 무선기로 가는 오디오는 감쇠된 상태(0.09, open890rc의 측정값을 IP-TRX-CTRL이 채택)로 시작합니다. 무선기가 PCM 최대치보다 훨씬 먼저 풀스케일에 닿기 때문입니다. 처음에는 ALC를 확인하세요.

### IP-TRX-CTRL 원격 국

**IP-TRX-CTRL**(IC8TEM의 프로그램)에서는 무선기 옆의 PC가 **서버**가 되어 무선기를 제어하고(Hamlib, 네트워크 Icom 또는 Kenwood, TCI) 그 오디오를 보냅니다. **IP-TRX-CTRL (server remoto)**(원격 서버) 연결에서는 YA-CONTEST가 IP-TRX-CTRL의 그래픽 클라이언트를 대신하여 그 프로토콜을 직접 사용하므로 **가상 직렬 포트가 필요 없고** 중간 프로그램도 필요 없습니다. 로거는 운용자의 PC에, 무선기는 집이나 클럽에 둡니다.

**전달되는 것.**
- **CAT**: 주파수, 모드, 스플릿(VFO B). 원격 무선기의 주파수가 프로그램의 일반 주파수가 됩니다. 밴드맵, 로그, 클러스터, 밴드 디코더로 가는 RadioInfo UDP가 원격 무선기를 따릅니다.
- **PTT**: 프로그램에서(매크로, 음성 메시지, TUNE, 수동 PTT). YA-CONTEST는 250 ms마다 PTT를 갱신하고, 서버는 1초 동안 갱신이 없으면 스스로 PTT를 해제합니다(송신 중 연결 끊김). PC의 PTT 방식(DTR/RTS, VOX)은 여기서 상관없습니다. PTT는 항상 서버를 거칩니다.
- **CW**: 매크로와 입력한 텍스트는 YA-CONTEST의 속도로 텍스트로 보내집니다. 서버는 그쪽에서 고른 방식(CAT을 통한 무선기 키어 또는 DTR/RTS 키잉)으로 송신합니다. YA-CONTEST는 그것을 알 필요가 없습니다. 아래쪽 막대(«Remoto…»의 도움말)와 설정에서 서버가 어떻게 동작하는지 볼 수 있습니다. 예: «PTT CAT · CW via CAT».
- **헤드폰 오디오**: 수신음은 압축되어(Opus, 16 kbit/s, 8 kHz) 들어와 CW와 RTTY 디코더, 폭포, **PC에 연결된 헤드폰**(Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC(설정 › 무선기 › IP-TRX-CTRL › PC 헤드폰))으로 갑니다. 잡음 제거를 켜면(Ctrl+Shift+N) SSB, AM, FM에서 RNNoise를 거칩니다.
- **마이크와 메시지**: SSB, AM, FM에서 PTT 중에는 PC 마이크가 무선기로 갑니다. 음성 메시지(WAV), AFSK, TUNE은 네트워크 오디오로 가며 마이크보다 우선합니다.
- **팬어댑터**(광대역 스트림, 선택): 서버가 제공하면 무선기의 스펙트럼(서버에서: 설정 › 팬어댑터). 팬어댑터의 소스: «Spettro della radio»(무선기 스펙트럼).

> ℹ 중요: 원격 무선기의 오디오는 **PC에 연결된** 헤드폰이나 스피커로만 들립니다. 무선기는 멀리 있어서, 무선기의 헤드폰 잭과 스피커는 국에 있습니다.

**원격 무선기 조작.** 서버에 연결되어 있는 동안 무선기 표시줄 아래의 패널에 다음이 나옵니다:
- **ATU**: 무선기의 안테나 튜너 켜기 또는 끄기(서버 0.6.3 이상. 무선기가 지원을 알리지 않으면 비활성).
- **FIL**: 무선기의 실제 필터 폭. 클릭하면 변경.
- **SWR 잠금 해제**: SWR이 높아 서버가 송신을 멈췄을 때 나타납니다. 안테나를 확인한 뒤 잠금을 해제하세요.

안테나 튜너를 쓸 수 있으면 **TUNE** 버튼이 원격 무선기의 튜닝을 시작합니다. 서버 **0.6.3**에서는 튜닝 때문에 몇 분 동안 송신이 막힐 수 있으니 서버를 0.6.4로 업데이트하세요. 원격 국의 로테이터는 «로테이터» 항목에 있습니다(서버 0.6.5 이상).

**송신 중 QSY 금지.** 송신 중(프로그램의 PTT 또는 서버가 알려 준 무선기 송신 상태)에는 주파수, 모드, 스플릿이 바뀌지 않으며 프로그램이 경고로 알려 줍니다. 서버도 거부합니다(IP-TRX-CTRL의 «송신 중 주파수 변경 금지» 옵션).

**서버 준비(한 번만).**
1. 무선기 PC에 IP-TRX-CTRL(버전 0.3.6 이상, 0.5.4에서 확인)을 설치하고 무선기와 오디오를 갖춘 **서버**로 설정합니다.
2. **Impostazioni › PORTE APERTE SUL ROUTER**(설정 › 공유기에서 연 포트)에서 고정 포트 두 개, **Controllo**(제어, TCP)와 **Audio**(오디오, TCP와 UDP)를 고르고 **Usa queste porte**(이 포트 사용)를 누릅니다. 고정 포트가 없으면 서버가 시작할 때마다 새 포트를 고르므로 YA-CONTEST가 알 수 없습니다.
3. 집 밖에서: 국의 공유기에서 두 포트를 서버 PC로 포워딩합니다(또는 VPN 사용). 로컬 네트워크에서는 아무것도 필요 없습니다.

**YA-CONTEST 연결.**
1. **Impostazioni › Radio, keyer e audio › Collegamento**(설정 › 무선기, 키어, 오디오 › 연결): «IP-TRX-CTRL (server remoto)».
2. **IP-TRX-CTRL** 탭: 서버 주소(IP, 이름 또는 VPN 주소), 제어 포트, 오디오 포트.
3. **Abbinamento**(페어링), 한 번만: 서버에서 «Abbina un nuovo client»(새 클라이언트 페어링)를 열고 YA-CONTEST에 **10자리 숫자**(10분간 유효)를 입력한 뒤 **Abbina**(페어링)를 누릅니다. 또는 서버의 **12자리 고정 코드**가 켜져 있으면 그것을 씁니다(이렇게 페어링한 클라이언트는 보통 **수신 전용**으로 시작하며 서버에서 허용합니다). 표시된 지문(예: «BA7E 5C3B AB82 5F24»)을 서버의 것과 비교하고 **OK**를 누릅니다.
4. PC의 헤드폰과 마이크, 그리고 **Flusso a banda larga**(광대역 스트림)를 고릅니다.

IP-TRX-CTRL 그래픽 클라이언트의 MQTT 브로커를 통한 서버 자동 검색, 포트 순환, UPnP는 YA-CONTEST에 없습니다. 주소와 포트는 직접 입력합니다.

**광대역 스트림: Automatico / Sempre / Mai(자동 / 항상 / 사용 안 함).** 명령과 헤드폰 오디오는 항상 전달됩니다. 팬어댑터(와 무선기로 가는 조금 더 좋은 오디오, 16 kbit/s 대신 Opus 24)는 회선이 견딜 때만입니다.
- **Automatico**(자동, 권장): 2초마다 프로그램이 지연(ping), 지터, 오디오 손실, 그리고 기대한 오디오 중 실제로 도착한 비율을 잽니다. 두 번 연속으로 손실이 3 %, 지터가 40 ms, 지연이 400 ms를 넘거나 오디오가 85 % 미만으로 도착하면 광대역이 **일시 중지**되고 명령과 헤드폰 오디오만 남습니다. 좋은 회선이 10초 이어지면(손실 1 % 미만, 지터 20 ms 미만, 지연 250 ms 미만) 다시 켜집니다. 일시 중지가 반복될 때마다 대기 시간이 두 배가 되어(최대 2분) 팬어댑터가 켜졌다 꺼졌다 하지 않습니다. IP-TRX-CTRL 0.6.0과 같은 기준입니다.
- **Sempre**(항상): 회선이 나빠도 팬어댑터를 보냅니다(오디오 대역폭을 빼앗을 수 있음).
- **Mai**(사용 안 함): 명령과 헤드폰 오디오만(느린 모바일 회선, 종량제).

**아래쪽 막대**에 «Remoto: banda larga»(원격: 광대역) 또는 «Remoto: solo comandi e audio»(원격: 명령과 오디오만, 강조 표시)가 나타나고 도움말에 측정값이 표시됩니다. 팬어댑터에는 스펙트럼이 올 때까지 그 이유(«banda larga sospesa, collegamento instabile», 광대역 일시 중지, 연결 불안정)가 표시됩니다.

**다른 클라이언트.** IP-TRX-CTRL 서버는 한 번에 한 운용자만 송신하게 합니다. 이미 누가 있으면 YA-CONTEST는 «서버 사용 중»을 받고 30초마다 스스로 다시 시도하거나 **수신 전용**(오디오와 무선기, 송신 없음)으로 들어갑니다. 국에서 현지 운용자가 송신하면 서버가 원격 송신을 몇 분간 막고 그 사실을 알립니다.

**보안.**
- 모든 통신(명령, 오디오, 스펙트럼)은 **AES-256-GCM**으로 암호화됩니다. 세션마다 새 키를 씁니다(페어링 키로 인증한 ECDH P-256 교환: 키를 훔친 사람도 그 전에 녹화된 세션은 복호화할 수 없음).
- **페어링 키**는 무선기와 서비스의 비밀번호처럼 YA-CONTEST 설정(impostazioni.json과 그 사본 `.buona`, `.illeggibile`)에 저장됩니다. 이 파일들을 남에게 주지 마세요. 접근을 취소하려면 서버에서 그 클라이언트의 «접근 취소», YA-CONTEST에서 «Dimentica»(잊기)를 실행합니다.
- 숫자와 키는 기록 파일에 절대 남지 않습니다. `diagnosi/remoto.log`에는 회선의 상태와 측정값만 있습니다.
- 서버의 **고정 코드**는 편리하지만 임시 숫자보다 덜 안전합니다. 믿을 수 있는 사람에게만 알려 주세요. 틀린 코드가 너무 많으면 서버가 페어링을 중지합니다.
- 인터넷에 열린 서버 포트는 페어링된 클라이언트만 받습니다. VPN을 쓰면 열 필요가 없습니다.
- CW와 PTT는 항상 서버가 결정합니다: 최대 송신 시간, SWR 보호(SWR이 높으면 송신 차단, 해제는 서버에서), 현지 운용자 우선.

### CW 수신에서의 SDRplay와 diversity

NBMODES-IC8TEM처럼 SDRplay 수신기(RSP1A, RSPdx, RSPduo…)를 CW 수신에서 무선기와 함께 쓸 수 있습니다. SDRplay의 API가 필요하며 SDRplay 사이트에서 설치합니다. YA-CONTEST에는 포함되어 있지 않습니다. **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW**(설정 › 무선기, 키어, 오디오… › CW 수신에서의 SDRplay)에서 CW 디코더를 켠 상태로 켭니다.

- SDR은 무선기의 주파수를 스스로 따라갑니다. 중심이 신호에서 25 kHz 옆에 있어서, 중심의 잡음이 신호를 가리지 않습니다.
- **LO lock**(기본으로 켜짐, SDRuno의 LO LOCK 버튼과 같음): SDR의 중심(LO)은 고정되고 채널만 움직입니다. 주파수가 수신 대역을 벗어날 때만 중심을 다시 맞춥니다. 꺼짐: 신호가 중심에 가까워질 때도 다시 맞춥니다.
- IQ에서 CW 채널을 뽑아냅니다. 필터 폭은 무선기와 같고 같은 음높이(pitch)입니다.
- **Diversity** 켜짐: 무선기와 SDR이 함께 일합니다. 프로그램은 둘 사이의 지연(사운드 카드 대 USB)을 계속 재서 보정합니다. 10 ms마다 디코더는 신호가 더 좋은 수신기를 듣고, 둘 중 하나가 페이딩되면 5분의 1초 안에 바꿉니다. CW 줄에 어느 쪽이 수신 중인지, 둘의 S/N 비, 지연이 표시됩니다.
- Diversity 꺼짐: 디코더는 SDR만 듣습니다.

> ℹ 참고: Diversity는 사운드 카드에서 오는 무선기 오디오로 작동합니다. 네트워크 무선기(LAN 오디오)에서는 SDR만 단독으로 쓸 수 있습니다.

**TCI와 ExtIO.** 팬어댑터와 스키머의 I/Q 소스는 네 가지입니다: SDRplay, IC-7610(아래 참조), TCI, ExtIO. **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q**(설정 › 무선기, 키어, 오디오… › 팬어댑터 › I/Q 소스)에서 고릅니다.

- **TCI(SunSDR 및 호환 기종)**: I/Q가 ExpertSDR에서 네트워크로 들어오며 다른 프로그램은 필요 없습니다. ExpertSDR에서 TCI를 켜고 **Indirizzo TCI**(TCI 주소)를 확인한 다음 **TCI: ricevitore**(TCI: 수신기, 0 = 첫 번째)와 **TCI: larghezza dell'I/Q**(TCI: I/Q 대역폭, 48, 96, 192 또는 384 kHz)를 고르세요. 스펙트럼의 중심은 ExpertSDR의 중심입니다. YA-CONTEST는 무선기 주파수가 수신 대역을 벗어날 때만 중심을 옮깁니다. 연결이 끊어지면 스스로 다시 시도합니다.
- **ExtIO(Winrad/HDSDR용 DLL, Windows 전용)**: **ExtIO: DLL del ricevitore**(ExtIO: 수신기 DLL)에 제조사가 제공한 32비트 또는 64비트 DLL의 경로를 입력하세요. DLL은 YA-CONTEST에 들어 있지 않으며 별도의 프로그램에서 돕니다: DLL이 멈춰도 로그는 계속됩니다. **ExtIO: finestra della DLL**(ExtIO: DLL 창)은 DLL의 조작 화면(이득, 안테나, 샘플 레이트)을 보여 줍니다. DLL의 설정은 다음번을 위해 기억됩니다.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…**(보기 › 팬어댑터(SDRplay / IC-7610)…)는 별도 창(다른 화면으로 옮길 수 있음)을 열어, SDR이 수신하는 대역 전체(기본 192 kHz)의 스펙트럼(위)과 워터폴(아래)을 보여 줍니다. CW 밖에서도 쓸 수 있으며, SDR이 아직 켜져 있지 않으면 팬어댑터를 위해 켜집니다. 창은 직접 선택할 때만 열립니다: 선택한 소스가 없으면 무선기의 스펙트럼을 쓰고, 그것도 없으면 무선기의 오디오를 씁니다.

- 위의 눈금은 실제 주파수입니다(무선기나 SDR의 트랜스버터 사용 시에도).
- **주황색 선**은 무선기의 주파수입니다. 마우스 아래의 점선이 그 지점의 주파수를 알려 줍니다.
- 신호를 **클릭**: 무선기가 그 주파수로 이동합니다(무선기 트랜스버터가 있으면 올바른 IF로).
- **확대/축소**: 폭 메뉴(**전체**, 100, 50, 20, 10, 5 또는 **3 kHz**)로 스펙트럼을 무선기 주파수 주변으로 좁힙니다. **+ / −**나 **Ctrl + 휠**로도 됩니다. 약 30 kHz 아래에서는 SDR이나 IC-7610의 I/Q를 쓰면 스펙트럼을 더 세밀하게 다시 계산하므로 50 Hz 떨어진 CW 두 국이 따로 보입니다. 무선기가 만든 스펙트럼을 받는 경우에는 그림만 확대됩니다. 화면은 무선기를 따라가고 선택한 폭은 유지됩니다.
- **휠**: 눈금의 다이내믹 레인지(20~100 dB). **Shift + 휠**: 기준 레벨.
- **LO lock**이 켜져 있으면 무선기가 수신 대역 안에서 움직이는 동안 창은 그대로 있고, 주파수가 가장자리를 벗어날 때만 이동합니다.

**팬어댑터에서 스플릿.** 스펙트럼의 한 점을 **오른쪽 클릭**: 무선기는 그 주파수로 송신하고 수신은 지금 있는 곳에 그대로 둡니다(VFO B를 쓰는 스플릿, Hamlib 또는 rigctld 경유). 송신 주파수는 **빨간 점선**입니다(아래와 위쪽 막대에 «TX»와 주파수 표시). 스플릿을 끄려면 **빨간 선을 오른쪽 클릭**하거나 **Split off** 버튼을 누릅니다. 비컨 구간에서 송신이 막혀 있으면(**Impostazioni › Radio, keyer e audio… › Transverter › Beacon**(설정 › 무선기, 키어, 오디오… › 트랜스버터 › 비컨)) 그 구간의 스플릿은 경고와 함께 거부됩니다. 스플릿 중의 비컨 차단은 수신 주파수가 아니라 송신 주파수를 검사합니다. 송신 중에는 스플릿할 수 없습니다.

**스펙트럼 위의 스폿.** 클러스터 스폿은 밴드맵처럼 스펙트럼 위의 해당 주파수에 나타납니다: 콜사인은 상태에 따른 색(멀티플라이어, 중복은 취소선, 새것)이고, 레이블은 겹치지 않도록 여러 줄에 배치됩니다(자리가 없는 것은 주파수 위의 짧은 선으로 남습니다). **콜사인 클릭** = QSY, 콜사인을 입력란에 넣고 S&P(밴드맵과 같음). 레이블 위에 마우스를 올리면 누가 스폿했는지와 코멘트가 보입니다. 막대의 **Spot** 상자로 숨깁니다.

**VHF 콘테스트: ON4KST 채팅과 클러스터.** **YA-CONTEST-VHF** 모듈이 열려 있고 ON4KST 채팅에 연결되어 있으면, 콘테스트 밴드의 주파수가 들어 있는 메시지(«QRV 144.300», «cq 144,050 cw», «144300», 현재 밴드에서 통하는 줄임말 «.370»도)가 팬어댑터에 도착하고, 국이 **보라색** 레이블과 테두리로 스펙트럼에 나타납니다. VHF 콘테스트(50 MHz 이상 밴드)에서는 오른쪽에 주파수가 있는 ON4KST 메시지(KST 표시)와 그 밴드의 클러스터 스폿을 보여 주는 **열**이 있으며, 최신 항목이 위에 있습니다. 줄을 클릭 = QSY하고 콜사인을 입력란에 넣습니다. **Elenco**(목록) 상자로 보이거나 숨깁니다. 채팅 글이 국을 옮기지 않게 하려면 VHF 모듈 설정에서 **메시지에서 알린 주파수 인식**을 끄세요.

**속도, 평균, 색.** 팬어댑터의 막대와 **Impostazioni › Radio, keyer e audio… › Panadapter**(설정 › 무선기, 키어, 오디오… › 팬어댑터)에서:

- **righe/s**(줄/초): 워터폴 속도(초당 2~40줄).
- **media**(평균): 스펙트럼을 약 N줄에 걸쳐 평균(1 = 평균 없음). 선이 차분해지면 약한 신호가 더 잘 보입니다.
- 워터폴의 **colori**(색): **blu notte**(밤하늘 파랑)(기본값)와 **NBMODES default**(NBMODES-IC8TEM과 같음), 이어서 클래식, 불꽃, 회색, 형광체, 무지개. 스펙트럼 선은 NBMODES-IC8TEM처럼 초록색입니다.
- **scala fissa**(고정 눈금)(스스로 맞추지 않음): **기준 레벨**(dB)은 워터폴의 가장 어두운 색이자 스펙트럼의 바닥이고, **다이내믹 레인지**(dB)는 기준 레벨에서 가장 밝은 색까지입니다. **base − / base +**(또는 **Shift + 휠**)로 기준 레벨을 옮기고, **휠**로 다이내믹 레인지를 바꿉니다. **base = rumore**(기준 = 잡음)는 기준 레벨을 한 번 현재 잡음 바로 아래에 맞추고, 그다음에는 고정됩니다. **Auto** 상자(기본값 꺼짐)를 켜면 기준 레벨이 잡음을 따라갑니다. 레벨과 다이내믹 레인지는 저장됩니다.

열면 워터폴은 위에서부터 채워지며, 기록이 바닥까지 내려올 때까지 아래에는 팔레트의 가장 낮은 색이 보입니다. **항상 표시** 확인란을 선택하면 팬어댑터가 프로그램과 함께 같은 위치에 자동으로 다시 열리고 메인 창 위에 유지됩니다. **보기 › 로그는 위, 스펙트럼은 아래**는 두 창을 화면 전체에 위아래로 배치합니다(높이 1000포인트 이상의 화면 필요).

**CW 스키머.** HF와 VHF 모두, CW가 있는 콘테스트에서 네 가지 I/Q 소스 중 어느 것을 쓰든 SDR이 수신하는 동안(팬어댑터가 열려 있거나 SDR에서 CW를 수신 중) YA-CONTEST는 수신 대역 전체의 CW를 스스로 해독합니다: 잡음 위의 좁은 반송파를 찾아(강한 것부터, 기본값으로 동시에 최대 24개) 각각을 기존 디코더로 해독하고 콜사인을 뽑아냅니다. **VHF에서는 CQ를 내고 있지 않아도 됩니다:** 교신 중에 읽힌 콜사인도, 안테나가 다른 쪽을 향해 두 국 중 하나만 들리더라도 표시합니다. 그러면 안테나를 돌려 교신을 시도해 볼 수 있습니다. HF에서는 다른 국에 응답하는 국은 밴드맵에 들어가지 않습니다. **Filtri › Skimmer: anche chi è in QSO**(필터 › 스키머: QSO 중인 국도)에서 고릅니다(11장). CQ를 내는 국에는 **속이 찬** 마름모와 «CQ» 표시가, 교신 중인 국에는 **속이 빈** 마름모와 «in QSO»(교신 중) 표시가 붙습니다(둘 중 누가 송신 중인지 항상 알 수 있는 것은 아닙니다: «IK1ABC 599012»는 IK1ABC의 상대가 보내는 것입니다). 모든 콜사인은 **검증**됩니다: 알려진 콜사인(MASTER.SCP, 로케이터 데이터베이스, 로그, 밴드맵, ON4KST 채팅)은 바로 들어갑니다. 알려지지 않은 콜사인은 두 번 읽혔거나 CQ를 내는 경우에만 들어가며, 1분이 넘은 뒤에 다시 들릴 때까지 «?»가 붙습니다. 같은 주파수에서 이미 검증된 국을 잘못 읽은 사본은 버립니다. 바로 뒤에 보낸 로케이터는 옆에 붙습니다(SKM JN45). 스키머 스폿은 콜사인 앞에 **하늘색 마름모**(속이 차거나 빈 것), 오른쪽에 속도와 함께 «SKM»이 붙습니다. 팬어댑터에서는 레이블에 점선 테두리가 있고 옆 열에는 SKM 표시가 있습니다. 주파수는 반송파의 실제 주파수입니다(트랜스버터 사용 시에도). **/B**로 끝나는 콜사인은 **비컨**이며, 비컨 구간(144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz)의 해독 결과도 모두 비컨입니다: **호박색** 기울임꼴로 «beacon»이라고 표시되고, 새것도 멀티플라이어도 아니며, Ctrl+위/아래가 건너뛰고, 클릭하면 무선기가 들으러 갈 뿐 콜사인은 입력란에 들어가지 않습니다. 클러스터에서 오는 비컨도 마찬가지입니다: /B, 구간 또는 코멘트의 «beacon»이라는 단어로 알아봅니다. 꺼져 있어도 스펙트럼에 CW 신호가 보이면 **자동으로 켜집니다**(설정의 **CW 스키머 자동 켜기**). 직접 끄면 다음 실행까지 꺼진 상태로 유지됩니다. 팬어댑터 막대의 **Skimmer CW**(CW 스키머) 상자로 켜고 끕니다(옆에: 열린 채널 수와 찾은 콜사인 수). **Impostazioni › Radio, keyer e audio… › Panadapter**(설정 › 무선기, 키어, 오디오… › 팬어댑터)에는 **채널** 수와 **최소 SNR**(기본값 10 dB, 약 100 Hz 채널에서 측정)도 있습니다. 해독은 500 Hz에서 잡음보다 약 6 dB 위의 신호를 잘 처리합니다. 그보다 약하거나 QSB가 강하고 손으로 친 키잉이 불규칙하면 문자를 놓치거나 잘못 읽을 수 있습니다: 밴드맵에서 «?»가 붙은 콜사인은 틀렸을 수 있습니다(MASTER.SCP에는 없지만 비슷한 것이 있음).

**SSB 음성.** 팬어댑터가 열려 있으면, SSB가 있는 대회에서 프로그램이 음성을 듣지 않고 스펙트럼으로 누군가 말하는 곳을 알아내어 밴드맵의 그 주파수에 **SSB?**를 표시합니다. 점유 폭이 1500 Hz에 이르면 그 주파수는 SSB로 지정됩니다: 표시가 **SSB**로 바뀌고 옆에 폭이 나오며, 스펙트럼에는 점유된 구간이 표시됩니다. 클릭(또는 Ctrl+위/아래)하면 무선기가 그곳으로 이동하며, 입력란에는 아무것도 쓰지 않습니다. 이 표시는 누구인지는 알려 주지 않습니다. S&P에서 이미 교신했고 확인한 지 30분이 안 된 국에서 500 Hz 이내이면 회색 «forse IK2ABC»(아마 IK2ABC)로 바뀝니다: Ctrl+위/아래는 건너뛰지만, 다른 국일 수 있으므로 클릭하면 그래도 그곳으로 갑니다. 회색 표시는 **필터** 메뉴에서 끕니다. 마지막 음성 20초 후에 사라지고, 누군가 다시 말하면 다시 나타납니다. **필터 › 팬어댑터에서 보인 음성 표시(SSB?)**에서 끌 수 있고, 초는 **설정 › 네트워크… › Band map**에서 바꿉니다. 잡음보다 약 6–10 dB 높은 신호와 폭 12 kHz 이상의 스펙트럼이 필요합니다. 주파수는 약 100–200 Hz 이내로 정확합니다. VHF 모듈의 팬어댑터에서도 동작합니다.

**RTTY 스키머.** 같은 네 가지 소스로, RTTY가 있는 콘테스트에서 170 Hz 간격의 톤 쌍을 찾아 45.45 Bd로 최대 8개 국을 동시에 해독합니다. 콜사인은 CW 스키머와 같은 규칙으로 «RTTY» 코멘트와 함께 밴드맵에 들어갑니다. 스폿의 주파수는 **마크** 주파수입니다: 클릭하면 FSK에서도, LSB의 AFSK에서도 무선기가 정확한 자리로 갑니다. 팬어댑터 막대나 설정에 있는 **Skimmer RTTY**(RTTY 스키머) 상자로 따로 켜고 끕니다.

**Kenwood와 Yaesu의 무선기 스펙트럼.** 소스를 «Spettro della radio»(무선기 스펙트럼)로 하면 이 기종들에서도 팬어댑터에 무선기의 스코프가 표시됩니다. CAT은 전과 같이 계속 동작합니다.

- **Kenwood TS-890S와 TS-990S(네트워크)**: LAN 연결만 있으면 됩니다. 가장 빠른 방법입니다.
- **Kenwood TS-890S와 TS-990S(USB)**: 공유 포트(내부 브리지)가 필요하고, 무선기와 설정 모두 115200 보로 맞춰야 합니다. TS-890S는 초당 약 1라인을 보냅니다: 밴드를 지켜보기에는 괜찮지만 스키머에는 맞지 않습니다. 무선기에서 스펙트럼이 켜져 있어야 하며, TS-890S에서는 EXPAND를 끄세요.
- **Yaesu FT-710**: 스펙트럼은 같은 USB 케이블로 나오지만 FTDI의 **D2XX**와 **LibFT4222** 라이브러리가 필요합니다. FTDI 사이트에서 내려받아(YA-CONTEST에는 들어 있지 않습니다) 그 폴더를 **Yaesu FT-710: librerie FTDI**(Yaesu FT-710: FTDI 라이브러리)에 입력하세요. 무선기에서 **SCU-LAN10**을 ON으로 설정하고(OPERATION SETTING › GENERAL), 무선기를 껐다 다시 켠 다음 USB 케이블을 뽑았다가 다시 꽂으세요. 초당 약 11라인이 들어옵니다.
- **Yaesu FTDX10과 FTDX101**: USB 케이블로는 스펙트럼이 나오지 않습니다. MM5AGM의 Yaesu_ACC_Spectrum 프로젝트처럼 뒷면 ACC 단자에 연결하는 어댑터가 필요합니다. 그 포트를 **Yaesu: porta dell'adattatore**(Yaesu: 어댑터 포트)에서 고르세요: CAT 포트와는 다른 포트입니다. 초당 25라인이 들어오며, FTDX101은 Main 수신기가 표시됩니다.
- **Yaesu FTX-1과 FT-991**, **Kenwood TS-590**: PC로 스펙트럼을 보내지 않습니다. 네트워크 박스 SCU-LAN10은 지원하지 않습니다.

> ⚠ 주의: 이 소스들은 모의 무선기로, 그리고 Yaesu의 경우 실제 무선기에서 녹화한 데이터로 시험했을 뿐, 아직 실제로 연결한 무선기에서는 시험하지 않았습니다. 주파수를 아는 신호가 제자리에 표시되는지 확인하세요.

**스코프로 읽는 CW 스키머(베타).** IC-7300처럼 스펙트럼은 보여 주지만 그 신호를 들려주지는 않는 무선기를 위한 기능입니다. SDR 없이 스코프의 라인에서 CW를 읽습니다: USB로 스코프를 보내는 Icom(IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), 네트워크로 연결된 Icom, IP-TRX-CTRL 또는 위에 나열한 Kenwood와 Yaesu 무선기. 소스로 «Spettro della radio»(무선기 스펙트럼)를 고르세요: 스펙트럼 폭이 3 kHz보다 넓으면 스키머가 저절로 켜지며, **Skimmer CW dallo scopio (beta)**(스코프로 읽는 CW 스키머(베타)) 상자로 끕니다. Icom을 USB로 쓰려면 공유 포트(내부 브리지)와 115200 보가 필요하고, 무선기에서 **CI-V USB Port**를 «Unlink from [REMOTE]»로 두어야 합니다. DeepCW를 쓰면 읽을 수 있는 최고 속도는 초당 라인 1개마다 분당 약 1단어입니다(25라인이면 분당 약 25단어). Windows 7에서 유일하게 쓸 수 있는 기존 디코더로는 그 절반쯤입니다. 상자 옆에는 들어오는 초당 라인 수와 최고 속도가 표시됩니다.

**무선기 IF 단자에 연결한 SDR.** 일부 무선기에는 SDR용 IF 출력이 있습니다: Elecraft K3는 8215 kHz입니다. 소스로 SDRplay 또는 ExtIO를 고르고 **SDR sulla presa IF della radio**(무선기 IF 단자의 SDR)에 체크한 다음, **IF della radio (kHz)**(무선기 IF) 칸에 주파수를 입력하세요. QSY를 해도 SDR은 IF에 고정되어 있으며, 실제 주파수는 프로그램이 계산합니다. 스펙트럼을 클릭하면 무선기가 정확한 차이만큼 이동하고, 스키머 스폿에는 각 국의 실제 송신 주파수가 표시됩니다.

- **Verso dello spettro sulla IF**(IF 스펙트럼 방향): 무선기보다 높은 주파수의 국이 아래쪽에 보이면 반대 방향을 고르세요.
- **Tara qui**(여기서 보정): 무선기는 모드와 필터에 따라 IF가 조금씩 달라집니다. 강한 국(SSB와 RTTY에서는 반송파)에 제로 비트로 정확히 맞추고 팬어댑터 막대의 **Tara qui**를 누르세요: 프로그램이 차이를 측정해 해당 모드용으로 저장합니다. 보정값은 설정에서 직접 입력할 수도 있습니다.

**Icom의 12 kHz IF(베타).** IC-7300, IC-7300MK2, IC-705, IC-9700은 USB 케이블로 오디오 대신 12 kHz IF를 내보낼 수 있습니다. 소스 «IF 12 kHz di una Icom sul cavo USB»(USB 케이블의 Icom 12 kHz IF)를 쓰면 무선기 주파수 주변 약 10 kHz를 보고 해독할 수 있습니다. 이 출력은 필터 뒤에 있는데 CW에서는 필터가 좁습니다: 그래서 무선기는 **AM**으로 수신하다가 메시지를 보낼 때마다 **CW**로 돌아가고, 다시 AM이 됩니다. 따라서 메시지는 약간 늦게 시작됩니다. CW는 무선기가 아니라 PC의 헤드폰으로 듣습니다. CW 모드를 벗어나거나 팬어댑터를 닫으면 무선기는 원래대로 돌아갑니다.

**IF는 모드에 따라 켜지고 꺼집니다.** CW로 바꾸면 프로그램이 USB 출력이 이미 IF인지 무전기에서 읽고 필요할 때만 바꿉니다. CW를 벗어나면 오디오(AF)로 되돌리고 무전기가 실제로 바꾸었는지 확인합니다. CW로 돌아오면 IF가 저절로 다시 켜집니다. 프로그램이 비정상 종료되어 무전기가 AM에 남아 있으면 다음 실행 때 CW로 되돌리고 알려 줍니다. **Icom IF 12 kHz: anche in RTTY (beta)**를 켜면 이 모든 것이 RTTY에도 적용됩니다.

**스플릿에서 나를 부르는 국.** HF에서 RUN이고 스플릿이 켜져 있으면 파나댑터의 **Elenco** 열에 나를 부르는 국의 호출부호, 주파수, 세기가 표시됩니다. 멀티플라이어와 새 국이 먼저이고 이미 교신한 국은 회색으로 맨 끝에 있습니다. 클릭하면 그곳을 듣고 호출부호가 필드에 들어갑니다. 송신은 그대로입니다. 스키머가 켜져 있어야 합니다.

**무선기 오디오.** 필터의 약 3 kHz만 보여 줍니다. 다른 것이 모두 없을 때의 대체 수단이며, 이때는 오디오 스키머가 동작합니다(7장).

**선택한 소스가 없거나 멈추면** 팬어댑터는 저절로 대체 수단으로 전환합니다. 소스가 돌아오면 프로그램이 알려 주고 팬어댑터를 멈춥니다: 편할 때 막대의 **Riapri con…**(다음으로 다시 열기…)를 누르세요.

> ⚠ 주의: IF 단자와 12 kHz IF는 모의 신호와 모의 무선기로만 시험했습니다. 처음 시험할 때는 주파수를 아는 국이 제 위치에 나타나는지 확인하세요.

창을 닫으면 CW에 필요하지 않은 경우 SDR이 꺼집니다.

### IC-7610: 팬어댑터와 스키머를 위한 USB 3 포트의 I/Q

IC-7610 뒷면에는 수신기의 I/Q를 보내는 **USB 3** 단자가 있습니다: 초당 192만 샘플, 즉 무선기 주파수 주위 약 **±960 kHz**입니다. YA-CONTEST는 SDRplay 대신 이를 **팬어댑터**와 **CW 및 RTTY 스키머**의 소스로 쓸 수 있습니다: 같은 스펙트럼, 워터폴, 스폿 레이블, 클릭 = QSY, 오른쪽 버튼 = 스플릿, 확대. HF에서는 거의 한 밴드 전체가 보입니다. VHF에서 무선기를 트랜스버터의 IF에 두면, 무선기의 트랜스버터 설정(**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**(설정 › 무선기, 키어, 오디오… › 트랜스버터 › 밴드별 표…)) 덕분에 눈금에 실제 주파수(28 MHz가 아니라 144 MHz)가 표시됩니다. IC-7610의 스키머는 무선기 주파수 주위 약 ±200 kHz에서 동작합니다(스키머용 I/Q는 PC 부담을 줄이려고 480 kS/s로 줄입니다). 다이버시티 CW 채널은 계속 SDRplay 전용입니다.

**필요한 것.**

- **FTDI의 D3XX 드라이버**(IC-7610의 USB 3 단자는 FTDI FT60x 칩, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). 사용자가 FTDI 사이트(«D3XX drivers» 페이지)에서 설치합니다: Windows에서는 FTD3XX.dll, Linux에서는 libftd3xx.so, macOS에서는 libftd3xx.dylib. **YA-CONTEST에 포함되어 있지 않으며**, 프로그램은 드라이버가 있을 때만 불러옵니다. 없으면 IC-7610 팬어댑터가 드라이버가 없다고 알리고, 프로그램의 나머지는 평소처럼 동작합니다. Icom도 HDSDR용 I/Q 패키지에 드라이버를 함께 배포합니다(설치된 버전으로 확인 필요).
- 허브 없이 PC에 **직접** 연결한 **좋은 USB 3 케이블**. 잠시 뒤 장치가 사라지면 케이블을 다시 연결하거나 무선기를 껐다 켜세요.
- 평소처럼 연결한 무선기의 CAT(USB 2, LAN 또는 COM): 스펙트럼의 중심은 CAT으로 읽은 주파수입니다.
- 다른 프로그램(HDSDR 등)이 같은 때에 I/Q 포트를 열고 있으면 안 됩니다.

**설정**(**Impostazioni › Radio, keyer e audio… › Panadapter**(설정 › 무선기, 키어, 오디오… › 팬어댑터)):

- **Sorgente I/Q**(I/Q 소스): **IC-7610 (USB 3 I/Q)**를 고릅니다;
- **IC-7610: libreria D3XX**(IC-7610: D3XX 라이브러리): 비워 두면 표준 경로에서 라이브러리를 찾습니다. 아니면 파일(예: `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) 또는 그 파일이 있는 폴더. 옆에 라이브러리를 찾았는지 표시됩니다;
- **IC-7610: spostamento del centro (Hz)**(IC-7610: 중심 이동 (Hz))와 **IC-7610: spettro invertito**(IC-7610: 스펙트럼 반전): 아래 참조.

팬어댑터를 열면 YA-CONTEST는 USB 3 단자를 열고 무선기의 I/Q 출력을 켜며(CI-V 명령 1A 0B 01), 닫을 때는 항상 끕니다(1A 0B 00). 프로그램을 끝낼 때도 마찬가지입니다. 무선기가 없거나 케이블이 빠지면 팬어댑터가 그렇게 표시하고 3초마다 스스로 다시 시도합니다. 무선기가 주파수를 바꾸면 스펙트럼의 중심이 따라가고, 워터폴은 처음부터 다시 시작하지 않고 옆으로 흐릅니다.

**무선기로 처음 시험할 때 확인할 것.** IC-7610 없이는 시험하지 못한 점이 두 가지 있습니다:

1. **중심의 위치.** YA-CONTEST는 CAT으로 읽은 무선기 주파수(VFO MAIN)를 I/Q의 중심으로 봅니다. 알려진 신호(비컨, 교정기 반송파, 제로 비트의 CW 국)에 맞추고, 무선기의 주황색 선이 신호에 겹치는지 보세요. 신호가 일정한 양만큼 어긋나 보이면 그 차이를 **spostamento del centro (Hz)**(중심 이동 (Hz))에 적습니다(I/Q의 중심이 무선기 주파수보다 위면 양수). 또한 I/Q가 MAIN 수신기와 SUB 수신기 중 어느 쪽을, 그리고 무선기가 표시하는 주파수를(예: CW에서나 RIT를 쓸 때) 따라가는지도 확인하세요. SUB를 따라가면 운용 주파수를 MAIN에 두세요.
2. **스펙트럼 반전.** 무선기 주파수를 몇 kHz 올립니다: 스펙트럼의 신호는 왼쪽으로 움직여야 합니다. 또는 무선기를 알려진 신호보다 몇 kHz 아래에 둡니다: 신호가 주황색 선의 오른쪽에 나타나야 합니다. 반대라면 **spettro invertito**(스펙트럼 반전)를 체크하세요.

**Linux: USB 장치 권한.** 권한이 없으면 IC-7610이 보이기는 해도 열리지 않습니다(팬어댑터가 알려 줍니다). 관리자로 `/etc/udev/rules.d/60-ic7610.rules` 파일을 만들고, 모두가 아니라 자기 사용자의 그룹에 접근을 허용하는 줄을 넣으세요(`0666`은 쓰지 않음):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

그다음 `sudo udevadm control --reload-rules && sudo udevadm trigger`를 실행하고, 자신이 그룹에 속하는지 확인한 뒤(`groups`; 없으면 `sudo usermod -aG plugdev $USER` 후 다시 로그인) 케이블을 다시 연결하세요. `plugdev` 대신 자기 사용자만 속한 전용 그룹을 써도 됩니다.

> ℹ 참고: USB 3 단자의 프로토콜(파이프 0x02의 CI-V 명령, 0x82의 응답, 0x84의 16비트 I/Q)은 Christoph Berg DF7CB의 ic7610ftdi(MIT 라이선스)가 문서화한 것입니다. 환경 변수에 YA_FAKE_IC7610=1을 넣으면 IC-7610 팬어댑터가 가상 무선기를 써서, 무선기 없이 인터페이스를 시험할 수 있습니다.

### 트랜스버터

**Impostazioni › Radio, keyer e audio… › Transverter**(설정 › 무선기, 키어, 오디오… › 트랜스버터):

- **Tabella per banda…**(밴드별 표…): 무선기가 어느 밴드에서 트랜스버터를 쓰는지, 그 발진기가 무엇인지 정합니다(아래). 무선기는 중간 주파수(예: 28 MHz)에서 동작하고 트랜스버터가 밴드로 옮깁니다(예: 116 MHz 국부 발진기로 144 MHz). 프로그램은 실제 주파수를 표시하고 기록하며 클러스터로 보냅니다. 주파수를 바꾸면(밴드맵, 콜사인 입력란, 매크로) 무선기에는 올바른 중간 주파수가 갑니다.
- **SDR sulla IF della radio**(무선기 IF의 SDR)(기본으로 켜짐): 무선기 트랜스버터의 중간 주파수에 연결한 SDR도 같은 뺄셈, RF − 발진기를 합니다. 144.350 MHz와 발진기 116 MHz면 SDR은 144.350이 아니라 28.350 MHz로 갑니다.
- **Sull'SDR**(SDR 쪽): 자기 트랜스버터 뒤에서 수신하는 SDR(위 체크보다 우선).
- **Oscillatore sopra**(발진기가 위): 실제 주파수가 발진기 − IF인 트랜스버터용. 밴드별 표에서는 **sopra**(위쪽) 확인란입니다.

### 밴드별 표: 트랜스버터, 앰프, PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**(설정 › 무선기, 키어, 오디오… › 트랜스버터 › 밴드별 표…)에는 밴드마다 줄이 하나씩 있습니다. 밴드를 바꾸면 맞는 줄이 저절로 적용됩니다. 손대지 않은 밴드는 평소대로 동작합니다: 무선기 직접, 앰프와 PTT 타이밍은 공통 값.

| 열 | 기능 |
|---|---|
| Radio(무선기) | 직접, 또는 트랜스버터 사용 |
| Oscillatore (MHz)(발진기) | 그 밴드 트랜스버터의 발진기(예: 28 MHz에서 144 MHz로 가려면 116) |
| sopra(위쪽) | 발진기가 위: 실제 주파수는 발진기 − IF |
| ampli(앰프) | 해제 = 그 밴드에서는 앰프가 동작하지 않음 |
| W max(최대 W) | 무선기에서 낼 최대 출력: 프로그램이나 무선기 패널로 그 밴드에 왔을 때와 연결할 때 알려 줌. 프로그램이 출력을 조절하지는 않음 |
| ritardo PTT (ms), coda PTT (ms)(PTT 지연, PTT 꼬리) | 비움 = 공통 값 |
| preampl. sul palo(마스트 프리앰프) | 신호가 나가기 전에 PTT를 최소한 **Ritardo minimo col preamplificatore**(프리앰프 사용 시 최소 지연)만큼 켜 둠 |

**Ritardo minimo col preamplificatore**(프리앰프 사용 시 최소 지연)는 같은 창 위쪽에 있습니다: 기본 200 ms, 50에서 1000까지. CW, 음성, RTTY, 디지털에 적용됩니다. 그 발진기로는 무선기가 있을 수 없는 주파수로 가야 한다면, 프로그램이 이를 알리고 송신하지 않으며 아무것도 바꾸지 않습니다: 주파수, 모드, 콜사인은 이전 그대로입니다. 스팟, 스케드, «Da finire»(마무리할 QSO)에도 마찬가지입니다.

**중간 주파수가 같은 두 밴드**(예: 발진기 404의 432와 1268의 1296, 둘 다 28 MHz에서): 한쪽에서 다른 쪽으로 넘어가도 무선기는 그대로 있지만, 앰프와 SO2R 장치는 실제 밴드를 따라갑니다. 앰프가 STBY로 가야 하는 경우, SO2R 장치가 제어하는 안테나와 트랜스버터는 확인을 받은 뒤에만 바뀝니다. 확인이 오지 않으면 «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere»(앰프가 STBY를 확인하지 않습니다: 안테나와 트랜스버터(SO2R)는 이전 밴드에 그대로 있습니다. 송신하지 마세요)가 나옵니다.

### 비콘

**Impostazioni › Radio, keyer e audio…**(설정 › 무선기, 키어, 오디오…)의 **Beacon** 체크(기본으로 켜짐)는 비콘 구간에서 송신을 막습니다: 144.400–144.500, 432.400–432.490, 1296.800–1296.994 MHz(실제 주파수, 트랜스버터 사용 시에도). 주파수 확인을 위해 들으러 갈 수는 있지만, 송신하려 하면(매크로, CW, 음성, TUNE) 경고가 나오고 무선기는 송신에 들어가지 않습니다.

### PTT와 지연

| PTT | 방법 |
|---|---|
| cat | 무선기로 CAT 명령 |
| dtr / rts | **Porta PTT**(PTT 포트)의 라인. 비어 있으면 CW가 DTR/RTS일 때 그 CW 포트(예: DTR = CW, RTS = PTT), 아니면 CAT 포트 |
| vox | 프로그램은 아무 명령도 보내지 않음 |

| 지연 | 기본 | 기능 |
|---|---|---|
| Ritardo PTT → CW(PTT → CW 지연) | 50 ms | PTT와 첫 CW 부호 사이 대기(무선기와 앰프 릴레이) |
| Ritardo PTT → RTTY(PTT → RTTY 지연) | 150 ms | 첫 글자 전 마크 톤(AFSK) 또는 마크로 PTT 유지(FSK) |
| Ritardo PTT → voce(PTT → 음성 지연) | 100 ms | 매크로 창에서 설정. PTT가 이미 기다린 부분은 빼고 셈 |
| Coda del PTT(PTT 꼬리) | 30 ms | 메시지가 끝난 뒤에도 PTT를 유지하는 시간 |

지연과 꼬리는 **Tabella per banda…**(밴드별 표…)에서 밴드마다 바꿀 수 있습니다. 마스트 프리앰프가 있는 밴드에서는 지연이 고른 최솟값보다 짧아지지 않습니다.

**풀리지 않는 PTT.** USB 케이블에 들어온 고주파나 송신 중에 끊긴 CAT 때문에 무선기가 송신 상태로 남을 수 있습니다. 프로그램이 수신으로 돌아가라고 명령했는데 확인을 받지 못하면, 주파수 옆에 빨간색으로 **«PTT non rilasciato: controlla la radio»**(PTT가 풀리지 않음: 무선기를 확인하세요)가 나타나고 무선기가 응답할 때까지 명령을 1초마다 반복합니다. **Esc**를 누르면 바로 다시 시도합니다. 문구는 저절로 사라집니다. 자주 일어나면 케이블에 페라이트를 끼우십시오.

**최대 송신 시간**(기본 120초, 15장): 메시지나 프로그램이 제어하는 PTT가 이보다 오래 송신 상태로 있으면 자동 CQ까지 포함해 송신이 멈춥니다. 10초 전에 알림이 나옵니다. 시간은 메시지마다, 그리고 실시간으로 친 글자마다 처음부터 다시 셉니다. 마이크와 무선기의 키는 건드리지 않습니다.

**감시 프로세스.** 프로그램과 함께 창이 없는 두 번째 YA-CONTEST 프로세스가 시작됩니다. 송신 중에 프로그램이 비정상 종료되거나 강제로 닫히면 감시 프로세스가 무선기를 곧바로 수신으로 되돌립니다. 프로그램이 멈춘 채로 있으면 5초 뒤에 되돌립니다. 수신 중에는 아무것도 하지 않으며 프로그램과 함께 닫힙니다. 시리얼 포트를 쓰고 프로그램이 완전히 멈춘 경우에는 작업 관리자에서 프로그램을 닫은 뒤에만 동작할 수 있습니다. IP-TRX-CTRL에서는 서버가 이 일을 맡습니다.

> ⚠ 주의: 이 보호 기능은 실제 무선기로 시험하지 않았으며, 무선기가 더 이상 PC의 명령을 듣지 않으면 아무것도 할 수 없습니다: 무선기나 앰프의 전원 스위치를 손이 닿는 곳에 두십시오.

### TUNE

**TUNE** 버튼은 **TUNE (secondi)**(TUNE 초, 기본 5, 1~60)만큼 캐리어를 송신합니다. TUNE을 다시 누르거나 Esc를 누르면 멈춥니다. 메시지가 나가는 동안에는 TUNE이 시작되지 않습니다. TUNE 중에 누른 DTR/RTS CW 매크로는 TUNE이 끝나면 나갑니다.

| 모드 | 송신 내용 |
|---|---|
| CW, SSB | 무선기를 CW로 바꾸고 키 다운. audio 키어에서는 CW 피치의 연속 톤, 무선기는 SSB 유지 |
| CAT CW만 있는 경우 | RTTY에서 마크 위 고정 캐리어, PTT 사용 |
| RTTY | AFSK에서는 마크 톤만. FSK에서는 PTT를 켜고 라인을 마크로 휴지 |

튜닝이 끝나면 무선기는 원래 모드로 돌아갑니다.

### 앰프

무선기 창의 **Amplificatore**(앰프) 섹션:

| 모델 | 연결 |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S 시리즈(500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 또는 네트워크 |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 또는 네트워크 |
| FlexRadio PowerGenius XL | 네트워크 |

상태는 아래쪽 막대에 표시됩니다: OPER/STBY/TX, 밴드, 출력, SWR, 온도, 고장이 있으면 그 내용(⚠ 표시, 경고 색). 상태 **클릭**: OPER/STBY. **Ctrl+클릭**: 경보 리셋. **Banda automatica**(자동 밴드)를 켜면 앰프가 무선기의 밴드를 따라가며, 송신 중에는 바꾸지 않습니다. SPE Expert에서는 **오른쪽 클릭**하면 전용 패널이 열립니다.

**Pannello SPE Expert**(SPE Expert 패널)(Impostazioni › Pannello SPE Expert…(설정 › SPE Expert 패널…)): OPER, STBY, TUNE, 안테나, 입력, 출력 L/M/H, 디스플레이 조명, 전원 끄기, 그리고 계기: 출력, 안테나 SWR과 ATU 앞 SWR, 전압, 전류, 온도. 송신 중에는 STBY와 조명만 되고, TUNE은 STBY에서만 됩니다. 앰프에서 버튼의 효과가 보이지 않으면 프로그램이 이를 알리고 반복하지 않습니다: 디스플레이를 보십시오. Taurus 1.0K에서는 OPER/STBY, 조명, 계기만 있습니다. 앰프 섹션의 **Pannello SPE Expert**(SPE Expert 패널)에서 없앨 수 있습니다.

**Accendi…**(켜기…)는 확인을 거친 뒤 USB 케이블로만 PC에서 Expert를 켭니다. 네트워크나 RS-232로는 안 되며, Expert 1K-FA와 Taurus 1.0K에서도 안 됩니다.

> ⚠ 주의: PC에서 전원을 켜는 기능은 실제 앰프로 시험한 적이 없습니다.

> ⚠ 주의: 앰프 프로토콜은 공식 문서를 바탕으로 만든 시뮬레이터로 시험했으며 실제 앰프로는 시험하지 않았습니다. 자세한 내용은 `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`에 있습니다.

#### 앰프의 밴드

앰프는 **허용된** 밴드에서만 동작합니다: 모델이 지원하는 밴드에서 **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli**(설정 › 무선기, 키어, 오디오… › 앰프 › 앰프 제외 밴드)에서 제외한 밴드를 뺀 것입니다(예: 안테나가 없는 6 m, 또는 거기서 앰프를 쓰고 싶지 않은 60 m. Italab에서는 60 m가 40 m 필터를 지나므로 판단은 사용자에게 맡깁니다). **Tabella per banda…**(밴드별 표…)에서 **ampli**(앰프)에 체크하지 않은 밴드도 제외됩니다.

| 모델 | 지원 밴드 |
|---|---|
| ACOM S 시리즈, KPA500, KPA1500, SPE Expert, Italab | 160–6 m(60 m 포함) |
| ACOM 2000A | 160–10 m(60 m와 6 m 제외) |
| PowerGenius XL | 160–6 m(60 m 제외) |

무선기가 허용되지 않은 밴드로 가면 **Fuori dalle bande ammesse**(허용 밴드 밖) 설정에 따릅니다:

- **STBY automatico**(자동 STBY)(기본): 앰프는 STBY가 되고 앰프 없이 송신합니다. 그 밴드로 밴드 명령을 보내지 않습니다. 프로그램의 각 송신(CW, RTTY, 음성, CW 키보드) 전에 프로그램은 앰프가 STBY를 확인할 때까지 기다립니다. 1초 안에 확인하지 않으면 송신하지 않습니다. 허용된 밴드에서도 앰프가 밴드를 확인할 때까지 최대 1초를 기다립니다: 확인하지 않으면 앰프를 STBY로 두고 무선기만으로 송신합니다.
- **Blocca la trasmissione del programma**(프로그램 송신 차단): 허용된 밴드로 돌아갈 때까지 PTT가 없습니다.
- **Solo avviso**(경고만).

**Rimetti OPER**(OPER 복귀)를 켜면 허용된 밴드로 돌아왔을 때 앰프가 스스로 OPER로 돌아갑니다. 단, STBY를 프로그램이 넣었고, 경보가 없으며, 앰프가 올바른 밴드를 확인한 뒤일 때만입니다. 송신 중에는 밴드, STBY, OPER 명령을 절대 보내지 않습니다. 송신 중에 요청한 밴드 변경이나 STBY는 수신으로 돌아오는 즉시 나갑니다.

콘테스트 밴드는 앰프를 **절대 막지 않습니다**: 콘테스트 밖에서도 어워드를 위해 운용하며, WARC와 60 m도 포함됩니다. **Avvisa quando la banda non è del contest aperto**(열린 콘테스트의 밴드가 아니면 경고)를 켜면 경고만 나옵니다.

> ⚠ 주의: 프로그램은 자신을 거치는 송신만 제어합니다. 풋 스위치 PTT, VOX, 무선기에 연결된 키, 그리고 무선기를 스스로 따라가는 앰프(CAT, BCD, Flex)는 제어 밖에 있습니다: 프로그램은 앰프를 STBY로 둘 수만 있습니다. 밴드를 바꾼 뒤에는 STBY가 표시될 때까지 기다렸다가 PTT를 누르십시오. 확실히 막으려면 하드웨어가 필요합니다(예: KPA500과 KPA1500의 INHIBIT 라인).

#### ACOM 2000A: 예열, 고전압, «응답 없음»

전원을 켜면 2000A의 진공관은 **2분 30초** 동안 예열됩니다(ACOM 설명서 4.1절; 끈 뒤 1분 안에 다시 켜면 더 짧음). 이 동안 앰프는 STBY에 머물고 무선기만으로 송신합니다.

- 아래쪽 막대에 **RISCALDAMENTO 2:13**(예열)과 카운트다운이 나타납니다. 카운트다운은 앰프의 «전원 켜짐 완료» 메시지나 프로그램이 보낸 전원 켜기 펄스부터 시작합니다.
- 앰프가 고전압을 확인할 때까지 **OPER는 잠긴 상태**입니다: «HV ON» 메시지, OPERATE로 전환, 또는 1000 V를 넘는 고전압 측정값. 확인 없이 카운트다운이 0이 되면 막대에 **RISCALDAMENTO: attesa alta tensione**(예열: 고전압 대기)가 표시되고 OPER는 계속 잠겨 있습니다. OPER를 클릭하면 이유가 표시됩니다.
- 이미 켜져 있는 2000A에 연결하면 고전압은 몇 초 안에 측정값에서 얻어집니다(직렬 측정값의 «pl» 쌍). 얻기 전까지 막대에 **HV non confermata**(HV 미확인)가 표시됩니다.
- 전원을 끈 뒤(명령 또는 리모컨 버튼) **RAFFREDDAMENTO**(냉각)와 지난 시간(분)이 표시됩니다. 팬은 앰프가 스스로 꺼질 때까지 돕니다.

**Amplificatore non risponde: è acceso?**(앰프 응답 없음: 켜져 있습니까?) 앰프(ACOM S 또는 2000A)가 5초 동안 아무것도 보내지 않으면 이 경고가 나타납니다. 프로그램이 앰프를 켤 수 있으면(DTR/RTS 라인, 기본은 둘 다) 경고에 **Accendi**(켜기) 버튼이 있어 포트의 DTR/RTS 라인에 펄스를 보냅니다(2000A는 3초, S는 1초). 2000A 프로토콜에는 전원 켜기 명령이 없으므로 DTR/RTS를 전원 켜기 입력으로 연결하는 케이블이 필요합니다. 앰프가 응답하지 않는 동안에는 앰프 **상태를 클릭**해도 OPER/STBY 대신 앰프가 켜집니다. 명령으로 끈 뒤에는 경고가 나타나지 않지만 클릭으로 켜는 기능은 남아 있습니다.

**2000A 오류 메시지.** 앰프는 오류를 번호(Exx)와 매개변수로 보냅니다. 프로토콜도 공식 설명서도 각 번호가 어떤 문구인지 알려 주지 않으므로, 막대에는 «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM»(오류 Exx(매개변수 yy): 메시지는 ACOM 리모컨 화면에 있음)이 표시됩니다. 실제 문구는 화면에 있습니다. 아래는 ACOM 2000A 설명서(2020년 7월) 표 8-1의 메시지를 번역하고 권장 조치를 붙인 것입니다. 경고 V1–V4(드라이브 제거, 드라이브 과다, 사용자 데이터 손실, 배터리 경고)는 이미 고유 이름이 있습니다.

| 화면의 메시지 | 한국어 | 조치 |
|---|---|---|
| ADC - OVERFLOW | A/D 변환기 범위 초과 | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | 안테나 제어 장치 고장 | INTERFACE 단자와 안테나 장치 사이의 케이블 확인 |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | 안테나 릴레이가 닫히면(열리면) 안 될 때 닫힘(열림) | CTR |
| ARC FAULT | 방전(아크) | 다시 시도; 케이블, 전환기, 안테나, 접지 확인(접촉 불량, 절연) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | 자동 보호: 드라이브 차단 | «REMOVE AND REDUCE DRIVE POWER» 뒤 10초 안에 드라이브를 제거하지 않음 |
| BAND SWITCH SYSTEM MALFUNCTION | 밴드 전환기 고장 | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | 고장 또는 바이어스 전압이 너무 낮음 | SP5; CTR |
| CAT CONNECTION FAULT | CAT 연결 고장 | CAT 케이블과 앰프 및 무선기의 CAT 설정 확인 |
| COVER INTERLOCK OPEN | 덮개 안전 스위치 열림 | 덮개 확인; SP5 |
| DETECTED RF POWER AT WRONG TIME | 잘못된 시점에 RF 감지 | 가까운 송신기의 유도 전력? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | 드라이브 주파수 범위 밖 | 무선기 주파수 확인; SP5 |
| DRIVE POWER TOO HIGH | 드라이브 과다 | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | 스크린 그리드 / 플레이트 전류 과다 | RPA |
| FREQUENCY VIOLATION | 허용되지 않은 주파수 | 그 밴드에 대한 판매점의 활성화 필요(면허) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | 앞쪽 / 뒤쪽 진공관 배기가 너무 뜨거움 | 흡기구(뒤)와 배기구(진공관 위)를 막지 않기; RPA |
| G1: EXCESSIVE GRID CURRENT | 컨트롤 그리드 전류 과다 | RPA |
| G2: CURRENT TOO HIGH | 스크린 그리드 전류가 너무 높음 | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | 스크린 그리드 회로 고장 | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | 스크린 그리드 전압이 너무 높음 / 낮음 | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | 히터 전류 / 전압 범위 밖 | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | 대기 시간 시작 전에 히터 켜짐 | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | 고전압이 너무 높음 / 낮음 | RETE |
| HV TOO LOW AT POWER ON | 전원을 켤 때 고전압이 너무 낮음 | 변압기 연결 확인(ACOM 설명서 2.3절); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | 0이어야 할 때 스크린 그리드 / 컨트롤 그리드 / 플레이트 전류가 있음 | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | 열려 있어야 할 입력 릴레이가 닫힘 | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE 콘덴서 고장 | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | 저장 데이터 손실: 배터리 확인 | ACOM 설명서 8.2절 |
| LOW BATTERY DATA IS IN DANGER | 배터리 부족, 데이터 위험 | ACOM 설명서 8.2절 |
| LOW AIRFLOW | 공기 흐름 부족 | 흡기구를 막지 않기; RPA |
| LOW GAIN | 이득이 낮음 | RPA; 무선기 출력과 앰프 입력 사이의 케이블 확인 |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | 마이크로프로세서 충돌 / QSK 고장 | SP5(QSK는 CTR도) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | 모터 전압이 너무 높음 / 낮음 | RETE(너무 낮으면 변압기도 확인) |
| REFLECTED POWER TOO HIGH | 반사 전력이 너무 높음 | 케이블, 전환기, 안테나, 접지 확인; 안테나를 최소 SWR로 조정하거나 튜너 사용; 다른 안테나 시도; 가까운 송신기의 유도 RF? |
| REMOVE AND REDUCE DRIVE POWER | 드라이브를 제거하고 줄이기 | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | 0이어야 할 때 플레이트 / 그리드에 RF가 있음 | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | 대기 시간이 끝나기 전에 스크린 전압이 있음 | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | 내부 전원 범위 밖 | RETE |

약어: **SP5** = 앰프를 5분간 끈 뒤 다시 시도; **RPA** = 무선기의 드라이브를 줄이고 AUTO TUNE 실행; **RETE** = 전원 전압과 전압 선택기가 맞는지 확인; **CTR** = 무선기에서 KEY-IN 입력으로 가는 제어 케이블 확인.


### 로테이터

**설정 › 안테나 로테이터…**에서 로테이터를 1~4대까지 설정합니다. 이전 버전에서 설정한 로테이터는 자동으로 로테이터 1이 됩니다. 로테이터가 없으면 메인 창은 예전 그대로입니다.

| 종류 | 연결 |
|---|---|
| 이 PC의 YA-ROT | 포트 12000으로 UDP 명령, 12001로 위치 회신(YA-ROT에서 «PstRotator» 수신이 켜져 있어야 함) |
| 네트워크의 YA-ROT 서버 | rotctld 프로토콜: 첫 번째 로테이터는 포트 4533, 두 번째는 4534… |
| 원격 국(IP-TRX-CTRL) | 서버의 로테이터 1~4 또는 모두 함께, 무선기와 같은 연결 사용(서버 0.6.5 이상) |
| Hamlib | 로테이터의 Hamlib 모델과 포트 |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | 시리얼 포트 |
| PstRotator | UDP 명령(기본 127.0.0.1:12000) |
| N1MM 형식 | UDP, 포트 12040 |

**로테이터마다**: 이름, 색(지도의 바늘과 로브), **담당 밴드**(선택 없음 = 모두), 로브 폭, 양방향 안테나, 읽은 값 보정, 함께 돌릴 때의 **오프셋**(180 = 거꾸로 설치한 안테나), 고도(로테이터에 있는 경우). **속도 램프**는 로테이터를 부드럽게 출발하고 멈추게 합니다: 속도 50%, 다음 75%, 다음 100%로 올리고, 도착 전에는 반대 순서로 낮춥니다. 구간마다 초를 정할 수 있습니다. Yaesu GS-232B와 rotctld(YA-ROT server)에서 작동합니다. 다른 컨트롤러에는 속도 명령이 없습니다. 로브는 지도, «빔 밖» 알림, 자동 회전에 쓰입니다. 50 MHz 이상에서 VHF 모듈이 열려 있으면 모듈에 적은 밴드별 폭을 씁니다.

**패널.** 무선기 표시줄 아래의 한 줄입니다. 왼쪽에는 제어할 로테이터(**전체** = 사용 중인 밴드의 로테이터. 밴드를 바꾸면 전체로 돌아가며 안테나는 움직이지 않습니다), 각도 직접 입력란(고도가 있으면 `120/35`), **±°**(양방향 1, 2, 5, 10도 단계: 연달아 클릭하면 더해집니다), **→ DX**, **LP**(롱 패스), **⟲**와 **⟳**(자유 회전), **STOP**이 있고, 이어서 로테이터마다 방위판, 위치, 목표가 든 칸이 있으며 두 대 이상이면 각각의 **→ DX**와 **STOP**도 있습니다. 사용 중인 밴드를 담당하는 로테이터가 없으면 패널이 알려 줍니다. **옵션** 탭에서 끌 수 있습니다. **자유 회전**을 하면 STOP을 누르거나 회전 범위 끝 또는 금지 구간 경계에 이를 때까지 안테나가 그 방향으로 돕니다. 위치를 알려 주는 로테이터가 필요합니다. 50 MHz 이상에서는 입력한 국이 빔 밖이면 STOP 옆에 알림이, 그렇지 않으면 VHF 모듈이 추천하는 방향이 나타납니다: **회전**을 누르면 안테나가 그쪽으로 향합니다. 옵션에서 **강풍**을 켜면(기본값은 꺼짐) 프로그램이 15분마다 Open-Meteo에서 바람을 읽고, 임계값을 넘으면 안테나를 바람 방향으로 나란히 두자고 제안합니다. 저절로 돌리지는 않습니다. 안테나를 다른 방법으로 돌려서 VHF 모듈의 청취 순회가 멈추면 **Giro in pausa**(순회 일시 정지)가 **Riprendi**(계속), **Torna a …°**(…°로 돌아가기)와 함께 나타납니다: 안테나는 클릭해야만 움직입니다.

| 키 | 기능 |
|---|---|
| Alt+L / Alt+Shift+L | 해당 밴드의 로테이터를 콜사인 입력란의 국 쪽으로 돌림 / 롱 패스 |
| Ctrl+Shift+B | **모든 로테이터 정지** |

**STOP** 뒤에 프로그램은 안테나가 멈춘 것을 확인했을 때만 «fermo»(멈춤)라고 표시합니다. STOP이 전달되지 않으면 2분 동안 반복해서 보내고 이를 알려 줍니다. STOP을 세 번 보낸 뒤에도 안테나가 아직 돌고 있으면 컨트롤러의 전원을 끊으십시오. EasyComm I에는 STOP 명령이 없습니다.

**금지 구간.** 한 줄에 하나씩 도 단위로 시계 방향으로 쓰고, 원하면 이름을 붙입니다: `120-150 tetto del vicino`. 같은 줄의 두 번째 구간이나, 붙임표로 이은 두 숫자가 들어 있는 이름(`casa 12-14`)은 받아들이지 않습니다. 이름 없이 세미콜론으로 구분하던 이전 방식(`300-20; 90-110`)도 계속 쓸 수 있습니다. 방위판과 지도에 빨간색으로 표시되며(**옵션** 탭에서 없앨 수 있음), 청취 순회는 그 안에 들어가는 순회 단계를 건너뜁니다. 로테이터는 그쪽으로 가지 않으며, 직접 제어할 때는 금지 구간을 지나지 않는 경로를 고릅니다. 그런 경로가 없으면 움직이지 않고 어느 금지 구간 때문인지 프로그램이 알려 줍니다. YA-ROT, PstRotator, N1MM 형식, 원격 서버에서는 경로를 그쪽에서 정하므로 목표만 확인합니다.

**안전.** 로테이터에 지시했는데 10초 동안 위치가 바뀌지 않거나 120초 넘게 돌고 있으면 프로그램이 정지시키고 알려 줍니다(**로테이터 걸림**과 **최장 회전 시간**, 0 = 감시 꺼짐). 위치를 알려 주는 로테이터가 필요합니다.

안전 정지가 일어난 뒤에는 처음 한 번 직접 손으로 돌릴 때까지 자동 회전, 달 추적, 청취 순회가 그 로테이터를 움직이지 않습니다. STOP만으로는 부족합니다. 프로그램이 이를 상기시켜 줍니다: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano»(로테이터 …: 안전을 위해 정지했습니다. 먼저 수동으로 돌려 보세요).

로테이터가 전혀 움직이기 시작하지 않으면 명령이 유실되었을 수 있습니다. 프로그램은 정지시키기 전에 알림을 띄우고 명령을 두 번 다시 보냅니다. 정지까지의 총 시간은 그대로입니다.

> ℹ 중요: 프로그램의 STOP과 감시 기능은 로테이터의 리미트 스위치를 대신하지 않습니다.

**자동 회전**(**옵션** 탭): HF, 50 및 70 MHz, 144 MHz 이상에 대해 각각 **사용 안 함**, **빔 밖일 때만**, **항상** 중에서 선택합니다. HF의 기본값은 **사용 안 함**이며, 전에 켜 두었던 사용자는 50 MHz 이상에서 켜진 상태가 유지됩니다. 콜사인 입력란에 있는 국의 로케이터를 알면(입력했거나, 콜 히스토리나 KST 채팅에서), 1.2초 동안 입력이 없을 때 로테이터가 그쪽으로 돕니다. 3° 미만의 차이에서는 움직이지 않습니다. CQ를 내는 동안(RUN)에는 어느 밴드에서도 저절로 돌지 않습니다: «빔 밖»이 **회전**과 함께 나타납니다(HF에서는 그 밴드의 자동 회전이 켜져 있을 때만). 송신하는 동안에는, PTT를 손으로 눌렀을 때도, 시작하지 않습니다. STOP이나 수동 명령(각도, **→ DX**, 자유 회전) 뒤에는 그 국에 대해 안테나가 저절로 다시 움직이지 않으며, 그 국의 콜사인을 고쳐도 마찬가지입니다: 패널에 «… è a 45°: fuori dal fascio»(…은(는) 45°: 빔 밖)가 **회전**과 함께 나오고, 자동 회전은 다음 국부터 다시 시작합니다. «Da finire»(마무리할 QSO)에서 다시 불러온 국에도 시작하지 않습니다. 50 MHz 이상에서 로케이터가 없으면 방향은 알 수 없는 것으로 남습니다. 달 반사 콘테스트에서는 저절로 돌지 않습니다. 그때는 로테이터 패널에 **달**이 있습니다. 클릭하면 안테나가 방위각과 (로테이터에 있으면) 고도로 달을 추적하며 2°마다 움직입니다(단계와 최소 고도는 옵션에 있음). 달이 낮으면 뜰 때까지 기다립니다. STOP이나 다른 로테이터 명령을 내리면 추적이 꺼집니다. 이 버튼은 ARRL EME처럼 이름에 EME나 MOON이 있는 콘테스트에서 나타납니다.

**회전 범위와 오버랩.** 회전 범위의 시작과 끝은 기본으로 0~360°입니다. 일부 로테이터는 한 바퀴를 넘어 450°까지 돕니다(예: GS-232를 단 Yaesu G-450/G-800/G-1000, 많은 SPID). **회전 범위 끝**이 360을 넘으면 프로그램은 현재 위치에서 **가장 짧은 경로**를 택합니다. 안테나가 400°(오버랩 안의 40°)에 있고 30°를 요청하면 370° 되돌아가는 대신 390°로 갑니다. 350°에서 10°로 갈 때는 북쪽을 지나 370°에서 멈춥니다. GS-232, SPID, EasyComm, Hamlib에 적용됩니다(모델이 359°를 넘는 값을 받는지 확인). **북쪽 통과(회전 범위 끝이 남쪽)**는 북쪽을 지나가는 로테이터용입니다. 그 오버랩은 남쪽에 있으며 **남쪽 오버랩**에 적습니다(SPID, EasyComm, Hamlib. GS-232는 안 됨). 설정 점검 안내는 로테이터마다 회전 범위 끝, 오버랩, 금지 구간을 묻고, 클릭해야만 시작하는 **시험: 10° 돌리기**가 있습니다. YA-ROT, PstRotator, 원격 서버는 회전 범위를 스스로 관리합니다.

### SO2R: OTRSP 장치

YA-CONTEST는 **OTRSP**(K1XM의 Open Two Radio Switching Protocol)로 SO2R 전환기를 제어합니다: YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI 등. **Impostazioni › Radio, keyer e audio › SO2R**(설정 › 무선기, 키어, 오디오 › SO2R)에서 설정합니다.

| 항목 | 기본값 | 하는 일 |
|---|---|---|
| Dispositivo(장치) | 없음 | OTRSP |
| Porta COM del dispositivo(장치 COM 포트) | | 전환기의 직렬 포트(가상 포트도 가능) |
| Velocità(속도) | 9600 | 프로토콜에 따라 9600 8N1 |
| Cuffie(헤드폰) | 포커스 무선기만 | 모노(RX1/RX2), 무선기 1을 왼쪽에 둔 스테레오(RX1S/RX2S), 반전 스테레오(RX1R/RX2R) |
| Banda al dispositivo(장치로 밴드 전송) | 꺼짐 | 밴드를 바꿀 때마다 Yaesu BCD 코드로 BAND1과 AUX1을 보냄(160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10). 밴드 디코더로 쓰는 보조 출력용 |

프로그램이 하는 일:

- 시작할 때 이름과 펌웨어(**?NAME**, **?FW**)를 물어 막대에 표시합니다. 응답하지 않는 장치도 있지만 명령은 그대로 보냅니다. 그다음 포커스 무선기에 맞춰 **TX1**과 헤드폰 선택을 보냅니다.
- 프로그램의 **모든 송신 전에**(CW, RTTY, 음성, TUNE) 송신 포커스를 송신할 무선기(TX1/TX2)로 옮기고 릴레이를 위해 20 ms 기다립니다. **송신 중에는 절대 하지 않습니다**: 명령이 거부됩니다.
- 헤드폰은 고른 방식으로 포커스 무선기를 따릅니다. 장치가 스테레오나 반전 스테레오를 못 하면 할 수 있는 방식을 씁니다(프로토콜 규칙).
- 장치가 송신 중단을 요청하면(이벤트 **$AB**, 예를 들어 PTT 중 장치 패널에서 무선기를 바꾼 경우) 프로그램이 송신을 중단합니다.
- PTT와 CW는 같은 포트의 RTS(PTT)와 DTR(CW) 라인으로도 보낼 수 있습니다. **Trasmissione**(송신) 탭에서 그 포트를 PTT(rts)와 CW(dtr)에 고르세요.

**Prova manuale**(수동 시험): **Prova manuale…** 버튼은 TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, AUX1 출력, 질의 «?»(ping), ?NAME, ?FW, ?TX, ?RX가 있는 패널을 엽니다. 아래에는 포트를 지나는 내용의 기록이 있습니다. 이미 켜진 장치를 쓰거나, 창에서 고른 포트를 엽니다.

> ⚠ 주의: 지금 YA-CONTEST는 **무선기 한 대만** 제어합니다. 포커스는 항상 무선기 1에 있고, 무선기 2는 수동 패널에서만 시험할 수 있습니다. 완전한 SO2R에는 두 번째 무선기(CAT), 두 번째 입력 줄, 포커스와 스테레오를 바꾸는 키(DXLog의 Ctrl+Alt 같은), 두 무선기의 교대 CQ가 아직 없습니다. 프로토콜은 실제 전환기가 아닌 모의 장치로 시험했습니다.

## 11. 클러스터와 스팟

**Impostazioni › Rete…**(설정 › 네트워크…)의 **Cluster / RBN / skimmer**(클러스터 / RBN / 스키머) 섹션에서 목록의 노드를 고릅니다: CW/RTTY 스키머가 있는 공개 노드 58개(파일 `data/clusters.csv`). 먼저 RBN 서버, 이어서 이탈리아 노드, 유럽 노드, 그 밖의 지역 순입니다. 이름 옆에 스키머 종류가 있습니다. 또는 두 개의 **자기 주소**(host:port) 중 하나를 고릅니다. **Connetti all'avvio**(시작 시 연결)를 켜면 프로그램이 내 콜사인으로 접속합니다. 기본은 꺼짐입니다. 클러스터가 15분 동안 아무것도 보내지 않으면 프로그램이 스스로 다시 연결하고 아래쪽 막대에 알려 줍니다.

| 활동 | 추천 노드 |
|---|---|
| CW 콘테스트 | CW 스키머가 있는 가까운 노드 |
| RTTY 콘테스트 | `telnet.reversebeacon.net:7000`, 또는 RTTY가 켜진 클러스터(CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

콘테스트 중에는 RBN 스팟이 분당 수백 건에 이릅니다. 서버 쪽 필터를 건 가까운 노드가 좋습니다. 필터 명령은 `docs/CLUSTER.md`에 있습니다.

### 밴드맵

**Bandmap e cluster**(밴드맵과 클러스터) 패널은 현재 밴드의 스팟을 개수 제한 없이(스팟은 기한이 지나야만 사라지며 기본은 30분 후) QARTest처럼 세로 눈금 위 각자의 주파수 위치에 보여 줍니다:

- **왼쪽 눈금**에 주파수; **눈금 클릭**: 무선기가 그 주파수로 이동(마우스 아래 도움말이 어디인지 알려 줌).
- **주황색 선**: 무선기의 주파수. 밴드맵이 이를 따라갑니다.
- 점선이 있는 **«CQ» 표시**(HF에서만): CQ를 내던 자리. 클릭하면 Ctrl+Q처럼 RUN 상태로 그곳에 돌아갑니다;
- **흐린 «non chiamata»(호출 안 함) 표시**: S&P에서 입력했다가 부르기 전에 떠난 국(5장). 클러스터로는 가지 않습니다;
- **휠**: 밴드 스크롤; **Ctrl + 휠** 또는 제목의 **+ / −** 버튼: 확대/축소(선택이 유지됨).
- 가까운 라벨은 겹치지 않습니다: 한 줄 아래로 내려가며, 실제 주파수를 가리키는 짧은 선이 붙습니다.
- 모든 자동 배치에서 밴드맵은 왼쪽 첫 번째 열입니다.
- **Ctrl+A**: 밴드맵 표시/숨기기(큰 배치에서는 열이 닫히고 로그가 넓어짐).
- **Impostazioni › Rete…**(설정 › 네트워크…)의 **Band map** 섹션: **순서**(위에서 아래로 주파수 오름차순 또는 내림차순)와 **빈 구간**: 체크하면 어떤 스팟에서도 500 Hz(CW, RTTY, 디지털) 또는 3.5 kHz(SSB, AM, FM) 이상 떨어진 밴드 구간이 선택한 색으로 칠해집니다(기본은 투명한 초록, #3338B000). 두 값도 거기서 바꿉니다. 받은 스팟만으로 계산하므로, 스팟이 없는 구간이 실제 전파에서 비어 있다고는 할 수 없습니다. VHF와 UHF에서는 비컨 구간, 밴드를 벗어난 곳(2 m에서 146 MHz), 그리고 음성에서는 CW와 EME용 아래쪽 부분(144,150 미만)을 뺍니다. 50 MHz 이상의 음성에서는 거리가 스펙트럼에서 본 세기에 따라 달라집니다: 약한 음성 신호에서는 3 kHz, 아주 강한 것에서는 10 kHz까지. 자동 CQ가 호출 주파수(예: 144,300) 근처에서 시작하면 알림이 나오지만 CQ는 그대로 나갑니다. 같은 섹션에서 **스팟을 얼마나 오래 남길지**를 5분에서 240분까지 고릅니다: 사람이 올린 것(클러스터와 채팅)과 자동인 것(RBN과 스키머)에 시간이 하나씩 있으며 기본은 30과 30입니다. 같은 시간이 팬어댑터에도 적용됩니다. RBN 때문에 밴드맵이 너무 붐비면 두 번째 값을 줄이십시오;

- 색은 N1MM과 같음: 서로 다른 멀티플라이어를 2개 이상 주는 국은 초록, 1개 주는 국은 빨강, 신규는 하늘색, 중복은 회색 취소선. 규정상 교신할 수 없는 국은 흐린 회색(취소선 없음)입니다(이탈리아에서의 ARRL DX: W/VE가 아닌 국). 이 국들은 계속 보이며, CQ용 빈 자리에서는 사용 중인 주파수로 세고, Ctrl+위/아래는 이 국들을 건너뜁니다. 상태는 로그가 바뀔 때마다 밴드별·모드별로 재계산됩니다. 멀티플라이어는 눈에 띄게 표시됩니다: 초록 또는 빨강으로 채운 배경의 콜사인.
- **스폿의 코멘트도 반영됩니다**: 프로그램은 코멘트에서 열린 콘테스트에 필요한 교환 값을 읽어, 스폿이 멀티플라이어인지 판단하는 데 씁니다. IOTA 레퍼런스(«IOTA EU-123», «EU123», «EU-123 Isle of X»), 로케이터(«JN61FW»; «IO91<ES>JN70» 형태로 두 개가 있으면 스폿된 국의 것인 두 번째가 유효), CQ 존(«Z14», «zone 14», «CQZ 14»)과 ITU 존(«ITU 28»), 콘테스트 목록의 코드(도, 미국 주, VE 주, 섹션…)를 코멘트에 하나만 있거나 키워드가 있을 때(«PROV NA», «STATE IN», «DOK P03») 인식합니다. 코드처럼 보이는 흔한 단어(IN, OR, ME, NA, TO…)는 키워드 뒤에서만 유효합니다. 스폿이 알려 준 내용은 나중에 코멘트 없는 스폿(예: RBN에서)이 와도 그 국에 대해 계속 유지됩니다. 코멘트에 아무것도 없으면 로그, 콜 히스토리, 엔티티(IOTA), 알려진 로케이터가 쓰입니다;
- IOTA 콘테스트에서는 콜사인 옆에 읽은 레퍼런스가 표시됩니다. 멀티플라이어를 스폿의 모드에서는 이미 교신했지만 같은 밴드의 다른 모드에서는 하지 않았으면 **→SSB**(또는 **→CW**)가 나타나고, 스폿이 들어올 때 아래에 짧은 메시지(«Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»)가 나옵니다. 멀티플라이어를 모드별로 세는 모든 콘테스트에 적용됩니다;
- 콘테스트 밖 밴드의 스팟은 받지 않습니다. 콘테스트 밖 모드의 스팟은 표시하지 않습니다(모드는 스팟에 적힌 것, 없으면 주파수로 추정).
- **한 자리만**: 국마다 밴드와 모드별로 마지막 스팟만 남습니다. 두 스팟이 1 kHz 이내이면 더 정확한 주파수를 씁니다. 불확실한 스팟(«forse …»(아마 …))에는 멀티플라이어의 채워진 배경이 없습니다;
- 스팟 **클릭**: N1MM처럼 QSY, 콜사인을 입력란에 넣기, S&P로 전환. 무선기는 **스팟의 모드**로도 바뀝니다. 단, 스팟에 모드가 있거나, 콘테스트의 모드가 하나뿐이거나, 주파수가 밴드의 분명한 구간에 있고(20 m: 14070까지 CW, 14112부터 SSB; 144, 432, 1296 MHz: ,150 미만은 CW, 그 이상은 SSB) 콘테스트에 그 모드가 있을 때만입니다. 불분명한 구간에서는 모드가 바뀌지 않습니다;
- **스플릿과 RIT**는 스팟으로 가거나, 주파수를 입력하거나, 밴드를 바꾸면 꺼집니다. VFO를 돌릴 때는 그대로 남습니다. 그 국이 어디서 듣는지 코멘트에 있으면(«UP 2», «DN 1», «QSX 14205») 스팟에 표시되며, **같은 스팟을 한 번 더 클릭하면 그 주파수로 스플릿이 켜집니다**. 숫자가 없는 «UP»은 CW와 디지털에서 1 kHz, 음성에서 5 kHz로 봅니다;
- **Ctrl+Up / Ctrl+Down**: 중복, «forse …»(아마 …) 스팟, 필터로 숨긴 스팟을 건너뛰고 밴드의 이전 또는 다음 스팟으로;
- 스팟 **오른쪽 클릭**: 스팟을 지우거나, **… è di…**(…의 국가는…)로 그 국에 올바른 국가를 지정합니다(5장);
- **송신 중**(CW, RTTY, 음성 메시지, CW 키보드, PTT 닫힘, 또는 마이크의 PTT나 페달로 송신할 때를 포함해 무선기가 TX라고 알릴 때)에는 스팟과 눈금자 클릭, Ctrl+Up/Down, 팬어댑터의 라벨과 스펙트럼 클릭, VHF 모듈이 요청한 QSY가 **무선기를 움직이지 않습니다**. «In trasmissione: QSY bloccato»(송신 중: QSY 잠김) 경고만 나타납니다. 그래서 RF가 나가는 동안 실수로 클릭해도 주파수(와 앰프나 밴드 디코더의 밴드)가 바뀌지 않습니다. 청취 순회와 자동 회전도 멈춥니다. 무선기가 언제나 송신 중으로 나오면 **Trasmissione letta dalla radio**(무선기에서 송신 상태 읽기)를 끄십시오(15장).

**필터.** 밴드맵 제목의 **Filtri**(필터) 버튼은 메뉴를 엽니다. 선택은 실행할 때마다 유지되며, 팬어댑터(와 VHF 모듈 팬어댑터)의 라벨과 Ctrl+Up/Down에도 적용됩니다:

- **교신한 국을 해당 주파수에 표시**: S&P에서 교신한 국은 **교신한 국 유지 시간**에서 고른 시간(기본 1시간) 동안 교신한 위치 그대로 밴드맵에 남습니다. 클러스터 스폿이 다른 곳을 알리면 바로 이동합니다. Run에서 한 QSO는 표시하지 않습니다. 그곳은 내 주파수입니다;
- **팬어댑터에서 보인 음성 표시(SSB?)**: 팬어댑터 참조;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù**(교신한 국이 있는 음성 신호: 회색(«아마…»)으로 표시하고 Ctrl+↑/↓로 건너뜀): 기본으로 켜짐;
- **FT8 및 FT4 스폿 버리기**: 기본으로 켜져 있으며, 일부 클러스터의 FT8 스키머가 같은 주파수에 수십 개씩 보내는 스폿을 제거합니다. 모드, 코멘트 또는 주파수로 판별합니다. FT8이나 FT4로 운용 중이거나 디지털 전용 대회에서는 적용되지 않습니다;
- **Nascondi i doppi**(중복 숨기기);
- **Nascondi i già collegati (banda e modo)**(이미 교신한 국 숨기기(밴드와 모드)): 규정상 다시 교신할 수 있는 국도 숨깁니다;
- **Solo moltiplicatori**(멀티플라이어만);
- **Nascondi oltre 800 km (dai 50 MHz in su)**(800 km 넘으면 숨기기(50 MHz 이상)): 기본으로 꺼짐. km는 **Impostazioni › Rete…**(설정 › 네트워크…)에서 바꿉니다. 로케이터를 모르는 국은 남으며, 채팅으로 나에게 쓴 국이나 나와 스케드가 있는 국도 남습니다;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»**(국, 밴드, 모드마다 한 자리만. «아마…» 스폿은 건너뜀): 기본으로 켜짐;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)**(스폿으로 이동할 때 무선기를 그 모드로 전환(CW, SSB, RTTY)): 기본으로 켜짐;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»**(국을 바꿀 때 스플릿과 RIT를 끄고 «UP» 스폿의 스플릿을 제안): 기본으로 켜짐;
- **Skimmer: anche chi è in QSO**(스키머: QSO 중인 국도): 이 PC의 스키머가 들은, CQ를 내지 않고 다른 국에 응답하는 국도 보여 줄지 정합니다. **HF**(기본으로 꺼짐)와 **50 MHz 이상**(기본으로 켜짐)을 따로 고릅니다;
- **Punti minimi**(최소 점수): 그 점수 이상이 되는 스팟만(교신할 수 없는 국은 사라짐);
- **소스**: 클러스터 스팟, 클러스터의 RBN과 스키머, 이 PC의 스키머, ON4KST 채팅(팬어댑터만);
- **Mostra tutto**(모두 보기)는 필터를 해제합니다.
- **내가 스폿되면 알리기**: CQ를 내는 동안 내 콜사인이 클러스터에 나타나면 알리며, 특히 주파수나 콜사인이 틀렸으면 알립니다. 기본은 켜짐입니다. 참가 부문의 규정이 클러스터를 금지하면 쓰지 마세요.

필터가 켜져 있으면 버튼이 굵게 표시되고 숨긴 스팟 수를 보여 줍니다. 예: «Filtri (12)». 교신할 수 없는 회색 국은 필터가 지우기 전까지 보입니다. 숨긴 스팟도 CQ용 빈 자리 계산에서는 **사용 중인 주파수로 계산됩니다**. 숨긴 중복 때문에 실제로 누군가 있는 곳에 빈 자리가 나타나지는 않습니다.

클러스터가 없으면 패널에 «Cluster non collegato: Impostazioni › Rete.»(클러스터 연결 안 됨: 설정 › 네트워크)라고 표시됩니다.

**스팟 보내기.** 매크로 `{SPOT}`(기본은 CW F10)은 입력란의 콜사인에 대해 `DX frequenza nominativo`를 보냅니다. **Alt+F3**도 같은 일을 합니다. 입력란이 비어 있으면 여기서 한 마지막 QSO를, 10분이 안 되었을 때, **그 QSO의** 주파수로 보냅니다. **Ctrl+Alt+F3**은 자기 자신을 스팟합니다: 금지되어 있음을 프로그램이 아는 콘테스트에서는 먼저 확인을 요구합니다(**Manda lo stesso**(그래도 보내기) 또는 **Annulla (Esc)**(취소(Esc))). 나머지 콘테스트에서는 규정을 직접 확인하십시오.

### 밴드 오프닝(스폿 기준)

**보기 › 밴드 오프닝(스폿 기준)…**은 이 스테이션의 각 HF 밴드와 대륙별로, 최근 10분 동안 내 대륙에서 수신된 서로 다른 국 수와 최근 3시간의 추이를 보여 줍니다. 5국 이상이면 밴드가 강조됩니다: 열려 있는 것입니다. 밴드를 클릭하면 무선기가 그 밴드로 이동합니다. 클러스터 연결이 필요하며 RBN이 있으면 더 좋습니다.

### 내 신호가 들리는 곳(RBN)

**보기 › 내 신호가 들리는 곳(RBN)…**은 어느 스키머가 내 CQ를 수신하는지 보여 줍니다. 이 스테이션의 밴드와 대륙별로 최근 15분 동안의 수, 신호 세기 중앙값, 최근 3시간의 추이가 나옵니다. 아래에는 신호가 강한 순서의 스키머 목록이 있습니다. 밴드와 안테나를 고르거나 주파수를 바꾸는 편이 나은지 판단할 때 씁니다. 스키머는 CW와 RTTY만 수신하며, RBN 스폿을 보내는 클러스터 노드가 필요합니다.

## 12. 멀티 오퍼레이터

네트워크에 연결된 여러 YA-CONTEST가 송신 인터록과 함께 로그를 공유합니다. 설정은 **Impostazioni › Rete…**(설정 › 네트워크…)의 **Multi-operatore (più PC in rete)**(멀티 오퍼레이터(네트워크의 여러 PC)) 섹션에서 합니다.

1. 모든 스테이션이 같은 콘테스트를 엽니다.
2. 한 스테이션에서: **Collega più postazioni**(여러 스테이션 연결)를 켜고, **Questa postazione**(이 스테이션) = principale(주 스테이션).
3. 나머지 스테이션에서: secondaria(보조), **Indirizzo della principale**(주 스테이션 주소, 예: 192.168.1.10) 입력.
4. **Nome della postazione**(스테이션 이름)은 각각 다르게(예: RUN1, MULT. 비우면 PC 이름). 두 PC의 이름이 같으면 두 번째 PC는 이름을 바꾸라는 메시지와 함께 거부됩니다.
5. 모두 같은 **Porta TCP**(TCP 포트, 기본 12070). **Parola segreta**(암호 단어)는 주 스테이션이 스스로 만듭니다: 다른 스테이션에는 입력할 필요가 없습니다.
6. **Trasmettitore**(송신기): 1(런) 또는 2(멀트 / TX2).

**PC를 네트워크에 참여시키기.** 처음에는 보조 스테이션이 참여를 요청합니다: 두 PC의 위쪽에 같은 6자리 코드가 나타납니다. 코드가 일치하면 주 스테이션에서 **Accetta**(수락)를 누르십시오. 그 PC는 암호 단어를 받고 **PC di fiducia**(신뢰하는 PC)에 남습니다(**Impostazioni › Rete…**(설정 › 네트워크…)): 다음부터는 저절로 참여합니다. **Rifiuta**(거부)를 누르면 그 PC는 더 요청하지 않습니다: **Chiedi di nuovo**(다시 요청)로 다시 시도합니다.

신뢰하는 PC가 다른 키를 제시하면 네트워크가 멈추고 묻습니다: **È lo stesso PC**(같은 PC입니다)는 그 PC를 다시 설치했거나 더 오래된 버전을 설치한 경우에만 누르십시오. 주 스테이션에서 **Togli**(빼기)를 누르면 PC 하나를 내보내고 암호 단어를 바꿉니다. 나머지 PC는 새 단어를 자동으로 받습니다.

이전 버전을 쓰는 PC는 참여를 요청할 줄 모릅니다: 업데이트하거나, 암호 단어를 직접 옮겨 넣으십시오(주 스테이션의 **Mostra**(보기) 또는 **Copia**(복사)). 모든 PC를 함께 업데이트하고, 콘테스트 중에는 절대 하지 마십시오.

각 스테이션의 QSO와 QTC가 다른 스테이션의 로그로 들어가며, 편집과 삭제도 마찬가지입니다. 이미 QSO가 있는 로그는 첫 동기화부터 시작합니다. 연결 상태는 아래쪽 막대에 표시됩니다. 로그 옆에 공유 상태를 담은 `.multiop.json` 파일이 있습니다. 일련번호를 쓰는 콘테스트에서는 교환 정보를 송신할 때(음성에서는 콜사인에서 교환 정보로 넘어갈 때) 번호를 **주 스테이션에서 예약**합니다. 그 번호가 로그에 들어가며, 네트워크가 동작하는 동안에는 두 운용자가 같은 번호를 보내는 일이 없습니다. QSO가 무산되면 그 번호는 빈 번호로 남습니다. 주 스테이션이 응답하지 않으면 그 PC의 카운터를 쓴다는 경고가 나옵니다.

**다른 로그.** 보조 스테이션의 로그가 콜사인이 다르거나(비어 있어도 마찬가지) 네트워크의 QSO와 3시간 넘게 떨어진 QSO를 담고 있으면, 다음 중 하나를 고를 때까지 QSO를 주고받지 않습니다: **Log nuovo vuoto**(빈 새 로그)(네트워크의 QSO로 채워지고, 지금 로그는 보관됨), **Unisci**(합치기)(두 로그가 모두에게 하나가 됨) 또는 **Annulla**(취소)(스테이션은 연결되지 않은 채로 남음. 위쪽 띠의 **Collega**(연결)로 다시 시도). 콘테스트 직전에 만든 시험 로그는 같은 로그처럼 보일 수 있습니다: 직접 확인하십시오.

**PC들의 시각.** 어떤 스테이션의 시계와 주 스테이션의 시계가 2초보다 많이 다르면 알림이 나옵니다. 시계는 바꾸지 않습니다: 운영 체제에서 동기화하십시오.

**CLEARLOG와 삭제.** 네트워크에서는 로그가 하나뿐입니다. **CLEARLOG**는 주 스테이션에서만 쓸 수 있으며, 사본을 만든 뒤 모든 스테이션의 로그를 비웁니다(16장). Del로 지운 QSO도 모든 스테이션에서 사라집니다: 다른 스테이션이 한 QSO이면 질문에 어느 스테이션인지 나옵니다.

### 네트워크의 스테이션과 메시지(Alt+J)

**Visualizza › Postazioni in rete e messaggi…**(보기 › 네트워크의 스테이션과 메시지…)(**Alt+J** 또는 **Alt+I**, 닫을 때도 같은 키)는 각 스테이션이 무엇을 하는지 알려 주는 창을 엽니다: 운용자, 밴드, 주파수, 모드, RUN 또는 S&P, 한 QSO 수, 마지막 QSO, 그리고 쓸 수 있는 밴드(**Sue bande**(담당 밴드) 열). 내 줄은 강조되고, 노란 점은 송신 중인 스테이션입니다. 다른 스테이션이 내 밴드와 겹치는 밴드를 골랐으면 위쪽 띠가 알려 줍니다: **Va bene così**(이대로 좋음)를 누르면 없어집니다. 아무것도 막지 않습니다.

- **메시지.** 아래에 입력하고 **Enter**를 누릅니다: 커서는 콜사인으로 돌아갑니다. **Alt+G**를 누르면 바로 입력할 수 있습니다. **A:**(받는 곳:)에서 **tutti**(전체) 또는 스테이션 하나만 고르며, 그 줄을 클릭해도 됩니다. 별표는 나에게만 쓴 메시지를 나타냅니다.
- **Passa nominativo**(콜사인 넘기기)는 고른 스테이션에 입력란의 콜사인, 주파수, 모드를 보냅니다. 받는 쪽에는 **Vai a …**(…(으)로 이동) 버튼과 자기 밴드맵의 스팟이 나타납니다.
- 메시지가 오면 창이 저절로 나타나고 커서는 콜사인에 그대로 있습니다. **Compare da sola quando arriva un messaggio**(메시지가 오면 자동으로 나타남)를 해제하면, 창이 닫혀 있을 때 메시지는 아래쪽 막대에 나옵니다.

메시지는 프로그램이 열려 있는 동안 남습니다.

### 주 스테이션이 멈추면

주 스테이션이 응답하지만 PC를 참여시키지 않으면, 띠에 «Non collegato»(연결 안 됨)와 이유가 나옵니다: 암호 단어, 시계, 이미 쓰는 이름, 다른 콘테스트. 이때는 **Diventa principale**(주 스테이션으로 전환)가 나타나지 않습니다: 주 스테이션이 둘이 되기 때문입니다.

5초 동안 응답이 없으면 보조 스테이션의 위쪽에 «Rete caduta dalle …»(…부터 네트워크 끊김) 띠가 나타납니다. 각자 자기 PC에서 계속 기록합니다.

1. **PC 한 대에서만** **Diventa principale**(주 스테이션으로 전환)를 누르고 확인하십시오: 그때부터 일련번호와 송신 허가는 그 PC가 줍니다.
2. 같은 로컬 네트워크의 다른 스테이션은 저절로 그곳에 연결되고, QSO는 중복 없이 합쳐집니다. VPN을 쓰거나 방화벽이 알림(UDP, TCP 포트와 같은 번호)을 막으면 **Impostazioni › Rete…**(설정 › 네트워크…)에서 **Indirizzo della principale**(주 스테이션 주소)를 직접 바꾸십시오.
3. 이전 주 스테이션이 돌아오면 어떻게 할지 묻습니다: **Diventa secondaria**(보조로 전환) 또는 **Resta principale**(주 스테이션 유지).

네트워크가 끊긴 동안 두 스테이션이 보낸 일련번호는 알려 주기만 하고(**Vedi**(보기)가 목록을 보여 줌) 절대 바꾸지 않습니다: 상대 국이 받아 적은 것이 그 번호이기 때문입니다. 네트워크 끊김 띠는 **Impostazioni › Rete… › Rete caduta**(설정 › 네트워크… › 네트워크 끊김)에서 끕니다.

### 송신 규칙

**Regole di trasmissione**(송신 규칙)이 «Automatica (dal contest e dalla categoria)»(자동(콘테스트와 부문에서))이면, 규칙은 열린 콘테스트의 규정과 부문(4장)에서 정해집니다:

| 부문 | 콘테스트 | 규칙 |
|---|---|---|
| single-op | 전체 | 한 번에 신호 하나. 밴드 변경은 부문이 제한할 때만 제한(예: EUHFC: 1시간에 밴드와 모드 변경 10회) |
| MULTI-OP, LIMITED 또는 UNLIMITED | 전체 | 밴드당 신호 하나 |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | 다른 밴드에서 신호 둘, 송신기당 1시간에 밴드 변경 최대 8회 |
| MULTI-OP, TWO | ARRL DX | 위와 같고, 1시간에 변경 6회 |
| MULTI-OP, TWO | IARU HF | 다른 밴드에서 신호 둘 |
| MULTI-OP, ONE | CQ WW CW 및 SSB, All Asian, ARI DX, Russian DX, SAC | 런과 다른 밴드의 멀트 스테이션(새 멀티플라이어만). 밴드당 10분 |
| MULTI-OP, ONE | CQ WW RTTY | 런과 다른 밴드의 멀트 스테이션(새 멀티플라이어만). 송신기당 1시간에 밴드 변경 최대 8회 |
| MULTI-OP | WAE | 런과 다른 밴드의 여러 멀트 스테이션(새 멀티플라이어만). 밴드당 10분은 런에만 적용 |
| MULTI-OP, ONE | CQ WPX, ARRL DX | 한 번에 신호 하나, 1시간에 밴드 변경 최대 10회 |
| MULTI-OP, ONE | IARU HF | 한 번에 신호 하나, 밴드당 10분 |
| MULTI-OP, ONE | WW Digi | 한 번에 신호 하나, 1시간에 밴드 변경 최대 8회 |
| MULTI-OP, ONE | ARRL 10 m | 한 번에 신호 하나 |

나머지 콘테스트는 각자의 정의를 따릅니다. 창에는 열린 콘테스트에 적용되는 규칙이 표시됩니다. 목록의 다른 항목은 특정 규칙을 강제합니다.

송신하기 전마다(매크로, 음성, TUNE, CW 키보드) 스테이션이 허가를 요청합니다. 규칙상 허용되지 않으면 송신이 시작되지 않고 아래쪽 막대에 이유가 표시됩니다. 멀트 스테이션은 규칙이 요구하는 경우, 입력 중인 콜사인이 새 멀티플라이어일 때만 송신합니다.

**TX 금지.** 규칙상 송신할 수 없으면 로그 위에 노란 글씨의 **TX VIETATO**(TX 금지)가 든 빨간 상자가 깜박이며, 이유와 남은 시간을 보여 줍니다: «20 m libera alle 18:32 · mancano 4:10»(20 m, 18:32에 가능 · 4:10 남음), «cambi finiti: libera alle …»(변경 횟수 소진: …에 가능), «stazione mult: solo nuovi moltiplicatori»(멀티 국: 새 멀티플라이어만), «è la banda della run»(Run의 밴드입니다), 또는 어느 스테이션이 송신 중인지. CW, RTTY, 디지털, 음성 메시지, TUNE은 네트워크가 끊겨도 막힙니다. **마이크는 막지 않습니다**: 음성에서는 직접 판단하십시오. 규칙상 금지된 동안 한 QSO는 로그에 남고 다시 볼 QSO에 들어갑니다(5장). 상자는 **Impostazioni › Rete… › TX VIETATO**(설정 › 네트워크… › TX 금지)에서 끄며, 송신 차단은 그대로 남습니다.

**운용자 한 명, PC 두 대와 무선기 두 대.** QSO 메시지는 자동 CQ까지 포함해 다른 무선기의 CQ를 멈춥니다. 다시 시작하려면 F1을 누르십시오. 다른 무선기가 QSO 메시지를 보내는 중이면 내 메시지는 기다렸다가 끝나면 저절로 나가며, 최대 30초까지 기다립니다. **Esc**를 누르면 그 메시지를 없앱니다. 이 경우에는 다른 무선기의 신호 때문에 **TX VIETATO**(TX 금지)가 나타나지 않습니다.

**같은 밴드의 여러 운용자.** QSO가 CQ보다 우선합니다. 다른 스테이션이 QSO 중이면 내 자동 CQ는 멈추고, 송신 줄에 누구를 기다리는지 나오며(«CQ: aspetto, POSTO2 è in QSO con DL1ABC»(CQ: 대기 중, POSTO2이(가) DL1ABC와(과) QSO 중입니다)), 그 뒤 저절로 다시 시작합니다. 다른 스테이션의 QSO는 입력란에 콜사인이 있는 동안, 그리고 마지막 송신부터 45초 동안으로 봅니다. 자동 CQ 없이 손으로 누른 F1은 바로 나갑니다. **Impostazioni › Rete… › CQ automatico e QSO degli altri**(설정 › 네트워크… › 자동 CQ와 다른 사람의 QSO)에서 끕니다.

**누가 QSO를 했는지.** 콜사인 입력란에 **RUN** 또는 **MULT**를 입력하면 이 PC가 송신기 1인지 2인지 정해집니다. PC가 한 대뿐이어도 신호가 둘인 부문이면 그 뒤의 QSO에 적용됩니다. 이 번호는 Cabrillo의 마지막 열에 들어가며 **Modifica QSO**(QSO 편집)에서 고칩니다.

> ⚠ 주의: 규칙은 콘테스트 정의에서 오며 규정은 해마다 바뀝니다: 대회 전에 확인하십시오. 멀티 오퍼레이터는 모의 시험만 했고 네트워크에 연결한 실제 PC 두 대로는 시험하지 않았습니다: 콘테스트 전에 한번 시험해 보십시오.

### 그룹 IAC: 여러 운용자, 각자 자기 콜사인

IAC에서 콜사인은 그 소유자만 쓸 수 있습니다. 그룹은 PC 한 대 또는 네트워크의 여러 PC에서 로그 하나로 운용할 수 있습니다: 운용자마다 중복, 보너스, 점수, EDI 파일을 따로 가집니다. 지부 콜사인(IQ)을 쓰면 로그는 하나로 남고, 운용자는 운용자 입력란에 적습니다.

**운용자.** **Impostazioni › Operatori, ognuno col suo nominativo…**(설정 › 운용자, 각자 자기 콜사인…)에서 **Aggiungi un operatore**(운용자 추가)를 누르고 콜사인, 로케이터, 와트, 이름, 이메일, PClub(ARI 지부 코드, 3글자), 그리고 필요하면 하위 부문을 적습니다. 로케이터와 와트를 비워 두면 로그 소유자의 것을 씁니다. 맨 위에는 시작하기 전에 알아야 할 규칙이 있습니다. 콜사인을 고치면 로그 소유자의 콜사인이라도 이미 한 QSO와 마무리할 QSO에서, 여기와 연결된 다른 스테이션에서 모두 바뀝니다. 거기서 그 콜사인으로 운용 중인 사람은 올바른 콜사인으로 바뀝니다. 새 로그는 소유자가 시작합니다.

**운용자 바꾸기.** 입력란 아래 **Operatore:**(운용자:) 옆의 콜사인을 클릭하고 지금 운용할 사람을 고르거나, **OPON**을 입력하고 Enter를 누릅니다. 그때부터 메시지, QSO, 점수에서 콜사인, 로케이터, 출력은 그 사람의 것입니다. 로그의 **Operatore**(운용자) 열은 각 QSO가 누구의 것인지 알려 줍니다. 로그를 다시 열면 마지막으로 운용하던 사람부터 다시 시작합니다.

**네트워크의 여러 PC.** QSO는 언제나 그것을 한 사람의 것입니다. 그러나 **운용자 정보는 네트워크로 전달되지 않습니다**: 콜사인, 로케이터와 나머지는 PC마다 적어야 합니다. 콜사인 수정만 그 순간 연결되어 있는 PC에 전달됩니다: 연결이 끊겨 있던 PC에서는 거기서도 고치십시오. 그 PC에 없는 운용자의 QSO가 오면 **Operatore**(운용자) 줄에 **⚠ NOMINATIVO: da completare**(⚠ 콜사인: 보완 필요)가 나타납니다: 클릭해서 콜사인과 로케이터를 확인한 뒤 **OK**를 누르십시오. 그 사람의 QSO는 다른 사람에게 계산되지 않습니다. 로케이터가 비어 있는 동안 km는 소유자의 로케이터로 계산합니다. 콜사인 자리에 «?»가 있으면 그 QSO를 누가 했는지 적으십시오.

**이전 로그에서 복사.** 목록을 준비할 뿐 **QSO를 기록하지 않습니다**: 규정은 운용자마다 자기 QSO를 실제로 할 것을 요구합니다.

- 목록에는 이전 운용자나 직접 고른 다른 운용자가 그 밴드와 그 회차에서 교신한 국이 나옵니다.
- 국을 클릭하거나 첫 번째 국에 대해 **Alt+D**를 누르면 콜사인과 로케이터가 확인이 필요한 값으로 입력란에 들어갑니다. 주파수는 바뀌지 않고 아무것도 송신하지 않습니다.
- 그 국을 불러 QSO를 하십시오: Enter를 누르면 그 QSO의 리포트와 시각으로 로그에 들어갑니다. 그러면 그 국은 목록에서 사라집니다.

**운용자별, 밴드별 EDI 하나.** **File › Prepara i log EDI per l'invio…**(파일 › 제출용 EDI 로그 준비…)가 모두 한꺼번에 씁니다. **File di:**(파일 대상:)에서 누구의 검사 결과를 볼지 고릅니다. 각자 자기 파일을 보냅니다. 하위 부문(NEWBIE, PORTATILE)은 파일의 비고에 들어갑니다. 로그에 없는 운용자의 EDI, Cabrillo 또는 ADIF 파일을 가져오면 그 운용자가 자기 QSO와 함께 그룹에 들어갑니다. 가져오기 전의 요약이 이를 알려 줍니다. 그다음 운용자 목록에서 그 사람의 정보를 확인하십시오.

**무엇이, 어떤 콜사인으로 나가는지.** QSO는 그것을 한 사람의 콜사인으로만 나갑니다. 서비스가 콜사인을 하나만 받는 곳에서는 나머지 QSO가 빠지고 몇 개인지 알림이 나옵니다.

| 출력 | 나가는 QSO | 콜사인 |
|---|---|---|
| LoTW, 그리고 보내기 창의 QRZ | 지금 운용하는 사람의 것. 다른 사람의 것은 운용자를 바꾸고 다시 | 운용하는 사람, 자기 Station Location과 자기 QRZ 키로 |
| QRZ, 운용 중 | 소유자의 것 | 소유자 |
| Club Log | 운용자 한 명의 것 | **Nominativo del log**(로그 콜사인)에 적은 것. 비어 있으면 소유자 |
| QLog, ADIF, CSV, QSL 라벨 | 전체 | 각자 자기 것 |
| UDP 전송 경로 | 전체. 경로에 **nominativo di stazione**(국 콜사인)가 있으면 그 사람의 것만 | 각자 자기 것 |
| Cabrillo와 요약 | 지금 운용하는 사람의 것 | 운용하는 사람 |
| EDI | 전체, 운용자별·밴드별 파일 하나 | 각자 자기 것 |
| 온라인 점수 | 지금 운용하는 사람의 점수 | 운용하는 사람 |
| 국 로그에 복사 | 그 로그의 콜사인의 것 | 국 로그의 것 |

> ℹ 참고: 내 콜사인에 /QRP, /P 또는 /M이 있거나, 그룹 운용에서 CW나 디지털을 쓰면 알림이 나옵니다: 규정은 금지하지만 프로그램은 막지 않습니다. 두 운용자가 동시에 송신해서는 절대 안 됩니다. **Operatore**(운용자) 줄은 **Operatori in gruppo**(그룹의 운용자)에서 끕니다(15장).

## 13. 네트워크: Club Log, QRZ, QLog, 온라인 점수, WSJT-X

모두 **Impostazioni › Rete…**(설정 › 네트워크…)에서 설정합니다. OK를 누르면 연결이 다시 시작됩니다.

### 다른 프로그램(UDP)

**Messaggi UDP come N1MM**(N1MM 방식 UDP 메시지)(127.0.0.1:12060으로): RadioInfo와 스팟. HamContestMap, 로테이터, 통계, **네트워크 밴드 디코더** 같은 프로그램용입니다. QSO는 전송 경로로 나갑니다. 여러 대상은 공백으로 구분합니다. 예: `127.0.0.1:12060 192.168.1.255:12060`(두 번째는 집 네트워크의 브로드캐스트).

**RadioInfo**는 밴드, 모드, 송신(TX 시작과 끝), 스플릿이나 TX 주파수, Run/S&P가 바뀔 때마다, 그리고 주파수가 기준값 **RadioInfo subito oltre (Hz)**(이 값을 넘으면 즉시 RadioInfo(Hz); 기본 1000 Hz; 작은 이동은 누적)를 넘어 움직일 때 **즉시** 보냅니다. VFO를 빨리 돌릴 때처럼 잦은 변화는 모아서 최대 초당 5개 패킷으로 보내며 마지막 상태는 항상 보냅니다. 변화가 없어도 N1MM처럼 10초마다 보냅니다. 패킷에는 N1MM 문서의 필드가 들어 있습니다: `Freq`와 `TXFreq`는 **10 Hz 단위**(14025.37 kHz = 1402537), `Mode`(CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr`와 `FocusRadioNr`(지금은 1), `IsTransmitting`, `IsRunning`(Run = True, S&P = False), `IsSplit`, `OpCall`(근무 중인 운용자), `FunctionKeyCaption`(마지막으로 쓴 F 키), `RadioName`과 `IsConnected`(CAT으로 연결된 무선기).

**네트워크 밴드 디코더.** N1MM의 RadioInfo를 읽는 밴드 디코더, 예를 들어 HRS(Ham Radio Server)의 **StationLink 8**과 **GhostBD**는 `Freq`와 `RadioNr`에 따라 안테나와 필터를 전환합니다. 대상에 밴드 디코더의 주소(또는 네트워크 브로드캐스트)와 수신 포트(보통 12060)를 추가하세요. StationLink에서는 배율을 «Hz per unit = 10»으로 합니다. 즉시 전송 덕분에 밴드 디코더는 최대 10초 뒤가 아니라 밴드 변경 직후에 전환됩니다.

**Vie d'invio dei QSO**(QSO 전송 경로): 기록한 QSO는 켜져 있는 모든 경로로 나갑니다. 경로는 원하는 만큼 만들 수 있고, 각각 형식, 주소, 포트가 있습니다(목적지가 여럿이면 «;»로 구분):

| 형식 | 대상 | 비고 |
|---|---|---|
| N1MM (XML) | HamAward의 HamConnect(127.0.0.1:12060), N1MM 및 이를 읽는 프로그램 | QSO 수정과 삭제도 보냄 |
| WSJT-X ADIF | WSJT-X에서 QSO를 받는 국 로그(예: 2237의 Log4OM), 다른 로그 인스턴스 | WSJT-X의 «Logged ADIF» 메시지와 같음 |
| ADIF | UDP로 ADIF QSO를 받는 로그 | 순수 ADIF 텍스트 |

경로의 **nominativo di stazione**(국 콜사인)는 그 경로에서 내 콜사인 대신 쓰입니다: 특별국의 콜사인을 요구하는 HamAward의 Award용입니다. 반면 IAC 그룹 운용에서는 그 경로가 그 콜사인의 QSO만 보냅니다(12장). 기본으로 경로가 두 개 있습니다: HamConnect/N1MM과 2237의 국 로그(꺼짐).

> ⚠ 주의: YA-CONTEST가 WSJT-X에서 받는 것과 같은 포트로 경로를 보내지 마세요: 같은 컴퓨터의 두 프로그램은 같은 포트를 들을 수 없습니다(멀티캐스트 제외). 되돌아온 YA-CONTEST 자신의 QSO는 어쨌든 무시됩니다.

**WSJT-X / JTDX / MSHV / NBMODES**(기본 꺼짐, 포트 2237): 디코딩 결과가 수신 텍스트에 나오고, WSJT-X가 기록한 QSO가 자동으로 로그에 들어갑니다(«Registrato da …» = …가 기록). 교환 정보에 로케이터가 없으면 디코딩한 로케이터를 씁니다. 같은 QSO가 두 번 오면 버립니다. 모드는 무선기가 DATA이거나 CAT가 없을 때만 WSJT-X를 따릅니다. CW, SSB, FM에서는 무선기의 모드가 유지됩니다. 음성이 없는 콘테스트에서는 SSB일 때도 따릅니다. CAT가 없으면 밴드는 WSJT-X가 알려 줍니다: 28,074 MHz는 10 m이지만, **Tabella per banda…**(밴드별 표…)에 그 트랜스버터가 있고 VHF 전용 콘테스트이면 144 MHz입니다. 콘테스트가 그 모드를 허용하지 않으면 QSO는 로그에 들어가지 않습니다: WSJT-X의 로그에 남고 메시지가 이를 알려 줍니다. 포트를 다른 프로그램(JTAlert, GridTracker, 다른 로거)이 이미 쓰고 있으면 **Indirizzo multicast**(멀티캐스트 주소) 224.0.0.1을 쓰고, WSJT-X에도 같게 설정합니다(Settings › Reporting › UDP Server). 그러면 모두 받을 수 있습니다. 이 PC에서 실행 중인 프로그램만 인정합니다. 내 WSJT-X가 다른 컴퓨터에 있으면 **Da un altro PC**(다른 PC에서)를 켜세요.

### 온라인 점수

온라인 점수는 콘테스트가 진행되는 동안 신고 점수를 실시간 점수판에 게시합니다. **기본값은 꺼짐입니다**: 직접 켜기 전에는 YA-CONTEST가 아무것도 보내지 않습니다.

**켜는 방법.** 두 가지 중에서 고릅니다:

- 한 콘테스트만: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio**(설정 › 이 콘테스트의 데이터와 부문… › 점수 보내기), 또는 **Impostazioni › Rete… › Questo contest**(설정 › 네트워크… › 이 콘테스트);
- 모든 콘테스트: **Impostazioni › Rete… › Tutti i contest**(설정 › 네트워크… › 모든 콘테스트).

**Tutti i contest**(모든 콘테스트)를 고르지 않았다면 새 콘테스트는 항상 꺼진 상태로 시작합니다.

**무엇을 어디로 보내는가.** **n분**마다(기본 5, 2~60) XML 메시지 `<dynamicresults>`를 보냅니다. N1MM, Win-Test, DXLog, QARTest와 같은 형식입니다. 내용:

- 콜사인, 오퍼레이터(콜사인만), 클럽;
- 콘테스트 부문: 오퍼레이터, 어시스트(ASSISTED 또는 NON-ASSISTED), 밴드, 출력, 모드, 송신기, 국, 시간, 오버레이;
- CQ 존과 ITU 존, 섹션 또는 도, DXCC 프리픽스, 로케이터;
- 밴드마다 QSO, 점수, 멀티플라이어; 그다음 합계와 점수.

로그는 보내지 않습니다: 교신한 콜사인도, 이메일도, 주소도 보내지 않습니다. 서버를 고르십시오:

| 서버 | 보내는 방법 | 계정 |
|---|---|---|
| **contestonlinescore.com**(COSB) | `https://contestonlinescore.com/post/`로 POST, UTF-8 XML, HTTP Basic 인증 | contestonlinescore.com/profile의 무료 프로필: **Nominativo COSB**(COSB 콜사인)와 **Password COSB**(COSB 비밀번호). 주 콜사인이 프로필의 다른 콜사인도 인증합니다. |
| **contestscope.com**(ContestScope) | 따로 보내지 않음: ContestScope는 COSB에 도착한 점수를 보여 줍니다 | 체크하면 COSB가 켜집니다. ContestScope 계정은 개인 보기(MY RACE, Cockpit)에만 필요합니다. |
| **contest.run**(R4WW의 Live Score) | `http://contest.run`으로 POST, 같은 XML | 선택 사항. **utente**(사용자)와 **password**(비밀번호)가 없으면 익명으로 보내며, 콘테스트 중에는 콜사인이 일부 가려져 보입니다. 등록 사용자(무료, 콘테스트 콜사인과 같아야 함)라면 점수가 보호됩니다. 문서에 있는 주소는 암호화되지 않습니다. |
| **Altri server**(다른 서버) | 한 줄에 하나, 같은 XML(예: `https://hamscore.com/postxml/`), 공통 **Utente**(사용자)와 **Password**(비밀번호) | 서버에 따라 다릅니다. |

어떤 콘테스트는 서버마다 이름이 다르며, YA-CONTEST가 알아서 맞춥니다. 예를 들어 ARI 섹션 콘테스트는 ARI-SEZIONI가 됩니다. IARU R1 VHF는 부문의 밴드에 따라 COSB에서는 VHF-REG-1, contest.run에서는 REG1-50, REG1-145 또는 REG1-432-UP이 됩니다.

**오류와 재시도.** 표시줄은 결과가 바뀔 때만 알림을 보여 줍니다. 알림은 이탈리아어입니다: 콜사인 또는 비밀번호 거부, 콘테스트 종료 또는 인식 불가, 부문 거부, 서버 연결 불가. 네트워크가 없거나 서버가 잠시 멈춘 경우 1, 2, 4… 분 뒤에 다시 보내지만, 고른 간격보다 자주 보내지는 않습니다. 틀린 비밀번호나 종료된 콘테스트처럼 저절로 풀리지 않는 오류는 다음 간격에서만 다시 시도합니다. 마지막 점수만 의미가 있습니다: 보내지 못한 중간 점수는 버립니다. **Ultimo invio**(마지막 전송)에 결과가 나오고, **Invia ora**(지금 보내기)는 이미 저장된 설정으로 바로 보냅니다.

**언제 보내는지.** 점수는 콘테스트 중과 끝난 뒤 6시간까지 저절로 나갑니다. 그보다 나중에 로그를 고치려고 다시 열면 더 이상 아무것도 나가지 않습니다. **Invia ora**(지금 보내기)를 누르면 그래도 한 번 보냅니다. 프로그램이 콘테스트 날짜를 모르면 언제나 보냅니다.

> ℹ 참고: 이전 버전과 달리 전송은 contestonlinescore.com이 문서화한 형식, 즉 콜사인과 비밀번호가 있는 순수 XML로 바뀌었습니다. 예전에는 인증 없는 양식 필드를 보냈습니다. **Invia il punteggio**(점수 보내기)를 켜 두었다면 그 선택은 유지되고 모든 콘테스트에 적용됩니다. 처음 시작할 때 COSB 콜사인과 비밀번호를 입력하라는 알림이 나옵니다. 켜지 않았다면 그대로 꺼져 있습니다.

> ⚠ 주의: 일부 규정은 NON-ASSISTED 국이 콘테스트 중에 볼 수 있는 것을 제한합니다. 예를 들어 ContestScope는 신고한 부문에 따라 밴드 세부 정보를 숨깁니다. 콘테스트 규정을 확인하십시오.

### 백업

**Cartella di copia (anche cloud)**(복사 폴더(클라우드도 가능)): 예를 들어 OneDrive나 Dropbox 폴더, 또는 USB 메모리. 직접 입력하거나 **Sfoglia…**(찾아보기…)로 고르세요. 로그는 10 QSO마다, 그리고 10분마다 새 파일 `… .copia-data-ora.yalog`로 복사됩니다. 로그마다 최근 사본 5개가 남습니다.

폴더가 없으면 새 콘테스트를 열 때 위쪽의 노란 띠가 제안합니다: **Scegli la cartella…**(폴더 선택…), **Non chiedermelo più**(다시 묻지 않기) 또는 **Chiudi**(닫기)(**Senza cartella**(폴더가 없으면) 상자). USB 메모리가 빠지는 등의 이유로 복사가 더 이상 되지 않으면, 다시 될 때까지 띠가 이유와 함께 알려 줍니다. 열려 있는 로그는 건드리지 않습니다.

### Club Log

**Invia i QSO a Club Log**(QSO를 Club Log로 보내기)를 켜면 **DXpedition** 콘테스트에서 기록한 QSO가 바로 clublog.org로 갑니다. **Anche nei contest**(콘테스트에서도)를 켜면 모든 콘테스트에서 보냅니다. 네트워크가 없으면 QSO가 대기열에 남았다가 복구되면 전송됩니다. Club Log이 QSO를 거부하면 어느 QSO가 왜 거부되었는지 아래쪽 막대에 나오고, 나머지는 계속 전송됩니다. 필요한 것: **E-mail**, **Password**(Club Log의 «Application Password» 권장), **Nominativo del log**(로그 콜사인, 비우면 열린 콘테스트의 콜사인), 그리고 Club Log 헬프데스크에 요청하면 발급되는 **Chiave API**(API 키).

**File › Invia tutto il log a Club Log**(파일 › 로그 전체를 Club Log로 보내기)는 로그 전체를 파일 하나로 보냅니다. 처음 보낼 때나 오랫동안 네트워크가 없었을 때 씁니다. IAC 그룹 운용에서는 한 콜사인의 QSO만 나갑니다(12장).

### QRZ.com

**Cerca i nominativi su QRZ**(QRZ에서 콜사인 검색): 입력을 잠시 멈추면 입력란 아래에 이름, 도시, 로케이터, QSL 매니저, LoTW가 나타납니다. 전체 데이터는 QRZ XML 구독이 있어야 하며, 없으면 일부만 나옵니다. **Invia i QSO al logbook QRZ**(QSO를 QRZ 로그북으로 보내기, DXpedition 또는 콘테스트에서도)에는 qrz.com의 로그북 설정에서 복사하는 **Chiave API del logbook**(로그북 API 키)를 씁니다. IAC 그룹 운용에서는 소유자의 QSO만 저절로 나갑니다(12장).

> ℹ 참고: 콜사인 데이터베이스 사용을 금지하는 콘테스트(WRTC)에서는 파셜 체크가 이미 교신한 콜사인만 쓰고, N+1과 QRZ는 꺼집니다.

**콘테스트가 끝난 뒤의 LoTW와 QRZ.** **File › Invia i QSO a LoTW e QRZ…**(파일 › QSO를 LoTW와 QRZ로 보내기…)는 열려 있는 로그에서 아직 보내지 않은 QSO를 두 서비스로 보냅니다. 모든 콘테스트와 국 로그에서 쓸 수 있습니다. 보낼 곳에 체크하고 **Invia**(보내기)를 누릅니다. 각 항목 아래에 결과가 나타나며, 이미 보낸 것은 로그에 표시되어 남습니다. IAC 그룹 운용에서는 지금 운용하는 운용자의 QSO만 나갑니다(12장).

- **LoTW**는 ARRL의 **TQSL**을 거치며, TQSL이 본인 인증서와 함께 설치되어 있어야 합니다. **Station Location**을 고릅니다(로그에 쓴 콜사인의 것이어야 함). 인증서에 비밀번호가 있으면 TQSL이 묻습니다.
- **QRZ.com**에는 qrz.com의 로그북 설정에 있는 **Chiave API del logbook**(로그북 API 키)이 필요합니다. QSO는 하나씩, 초당 약 두 개씩 나갑니다: 1000 QSO에 10분 정도 걸립니다. **Ferma**(중지)로 중단하며, 다음번에는 멈춘 곳부터 이어집니다.

중복과 «Non contare»(계산하지 않음) QSO는 보내지 않습니다. 보낸 뒤에 고친 QSO는 다시 보낼 QSO에 들어갑니다. **Invia di nuovo anche i QSO già inviati**(이미 보낸 QSO도 다시 보내기)는 처음부터 다시 시작합니다: 중복은 QRZ와 LoTW가 알아봅니다.

### QLog

[QLog](https://github.com/foldynl/QLog)는 OK1MLG의 국 로그북입니다. **Invia i QSO a QLog**(QSO를 QLog로 보내기; Impostazioni › Rete › QLog)를 켜면 기록한 QSO가 모든 콘테스트에서 QLog의 로그에도 들어갑니다(중복 제외). **File › Invia tutto il log a QLog**(파일 › 로그 전체를 QLog로 보내기)는 로그 전체를 보내고 QLog에 이미 있는 QSO(같은 콜사인, 밴드, 모드, 분)는 건너뜁니다. 중복을 만들지 않고 반복할 수 있습니다. **Metodi**(방식)는 두 가지입니다:

- **Database (qlog.db)**(데이터베이스): YA-CONTEST가 QLog 파일에 직접 씁니다. **File qlog.db**(qlog.db 파일)가 비어 있으면 기본 파일: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db`(Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; 다른 파일은 **Sfoglia…**(찾아보기…)로 고릅니다. 쓰기 전에 YA-CONTEST는 로그의 스키마 버전(45까지 확인)과 필요한 열을 확인하며, 알아보지 못하면 쓰지 않고 알려 줍니다. **Copia di sicurezza**(백업)를 켜면 세션마다 처음 쓰기 전에 qlog.db를 원본 옆에 복사합니다(`qlog.db.yacontest-data-ora.bak`, 최근 5개 보관). **Prova**(시험)는 파일을 읽기 전용으로 열고 스키마를 보여 줍니다.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST는 각 QSO를 WSJT-X와 같은 방식으로 **Indirizzo UDP di QLog**(QLog UDP 주소; 기본 127.0.0.1:2237; QLog에서: 설정 › WSJT-X)로 보냅니다. QLog가 열려 있는 동안 가장 안전한 방식으로, QLog가 자기 국 프로필로 QSO를 직접 기록합니다. YA-CONTEST도 2237에서 WSJT-X로부터 받고 있다면 두 포트 중 하나를 바꾸세요.

전달되는 내용: 콜사인, 날짜와 시각, 주파수, 밴드, 모드와 서브모드, 리포트, 보낸 교환과 받은 교환(STX/SRX와 STX_STRING/SRX_STRING), 있으면 로케이터와 거리, CONTEST_ID(콘테스트의 Cabrillo 이름), 운용자, 국의 콜사인과 로케이터, DXCC 엔티티, 대륙, CQ와 ITU 존(cty.dat에서), 출력, 메모. QLog에 열이 없는 ADIF 필드(YA-CONTEST의 전체 교환 등)는 QLog의 «fields» 필드에 들어가 QLog의 ADIF 내보내기에서 다시 나옵니다.

> ⚠ 주의: Database 방식에서 QLog가 열려 있으면 QSO는 바로 파일에 들어가지만 QLog의 로그 표는 저절로 새로 고쳐지지 않습니다. QLog는 필터를 바꾸거나 검색할 때, QLog에서 QSO를 기록할 때, 또는 다시 시작할 때 표를 다시 읽습니다. YA-CONTEST는 새 행만 쓰고 QLog의 행은 절대 건드리지 않습니다: **YA-CONTEST에서 한 수정과 삭제는 QLog에 반영되지 않습니다**(두 방식 모두). QLog에서 다시 해야 합니다.

## 14. 내보내기와 로그 제출

**File › Esporta**(파일 › 내보내기) 메뉴:

| 항목 | 파일 |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log`(DATA = 첫 QSO의 날짜), 콘테스트 헤더와 부문, 신고 점수, QTC를 포함한 Cabrillo 3. **Prepara il Cabrillo per l'invio**(제출용 Cabrillo 준비)와 같은 창이 열림 |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | 밴드마다 파일 하나(REG1TEST), 서로 다른 밴드를 같은 파일에 넣지 않음: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, 고른 폴더에 저장. 규정이 따로 이름을 정하면 그 이름을 씀(Romagna: `NOMINATIVO_432F.edi`). SSB/CW에서 각 QSO의 모드는 두 리포트로 정해집니다(2자리 = 음성, 3자리 = CW): 1 SSB, 2 CW, 3 SSB 송신·CW 수신, 4 CW 송신·SSB 수신. 혼합 QSO는 받은 리포트만 고치면 됩니다. s, a 또는 m으로 끝나는 리포트(59s, 55a)는 적은 그대로 남고 모드를 바꾸지 않습니다 |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)…(QSL 라벨, 인쇄용 CSV) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio…(점수 요약) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: 밴드별 QSO, 점수, 멀티플라이어, 중복, QTC, ODX, 총점 |

규정에 따른 Cabrillo의 특이 사항:

- LOCATION: 미국과 캐나다는 주 또는 섹션, 그 밖은 «DX». ARI Sezioni와 40/80에서는 ASC 코드(또는 NM).
- 교환 정보의 RST는 콘테스트에 있을 때만.
- 받은 일련번호는 3자리(«7» → «007»).
- IOTA 입력란이 있는 콘테스트에서 IOTA 번호는 하이픈 형식(EU-031).
- WRTC, 멀티 투, 그리고 멀트 스테이션을 허용하는 멀티 싱글에서는 송신기 열;
- CQ WW RTTY: 미국과 캐나다 밖의 스테이션은 «DX». IOTA: CATEGORY-DXPEDITION.

**가져오기.** **File › Importa › Log Cabrillo, ADIF o EDI…**(파일 › 가져오기 › Cabrillo, ADIF 또는 EDI 로그…)는 먼저 고른 모든 파일의 요약을 보여 줍니다: 콜사인, 날짜, 새 QSO와 이미 로그에 있는 QSO, 그리고 경고(다른 콘테스트, 다른 콜사인, 시간 범위 밖). **Importa**(가져오기)를 누르면 프로그램이 원본 옆에 로그 사본을 만들고 QSO를 추가하며, 이미 있는 것(같은 콜사인, 밴드, 모드, 분)은 건너뜁니다. 파일에 같은 분의 QSO가 둘 있고 로그에는 하나뿐이면 나머지 하나가 들어갑니다. WAE 콘테스트에서는 Cabrillo(N1MM의 것도 포함)에서 받은 것과 보낸 것 모두 **QTC**도 가져오며, 이미 있는 것은 중복되지 않습니다. **File › Importa › Definizione di contest N1MM (.udc)…**(파일 › 가져오기 › N1MM 콘테스트 정의 (.udc)…)는 콘테스트를 추가합니다(프로필의 `contest`에 저장). UDC가 모든 것을 기술하지는 않으므로 점수와 멀티플라이어를 확인하세요. **Modifica › Annulla ultima modifica al log**(편집 › 로그의 마지막 변경 취소)는 QTC까지 포함해 모두 한꺼번에 없애며, 다른 스테이션에서도 없앱니다.

**EDI 파일 가져오기.** 요약에서는 같은 국과 밴드의 QSO가 10분 이내에 있으면 이미 로그에 있는 것으로 봅니다(중복을 모드별로 세는 콘테스트에서는 CW와 음성이 서로 다른 QSO). `ERROR` 줄은 빠집니다.

주최 측에 로그를 제출하는 것은 주최 측 웹사이트나 이메일로, 내보낸 Cabrillo(또는 EDI) 파일을 써서 합니다.

### 제출용 Cabrillo 준비

**File › Prepara il Cabrillo per l'invio…**(파일 › 제출용 Cabrillo 준비…)는 창 하나에서 로그를 다시 검사하고 파일을 준비합니다:

- 고른 **부문**과 가능한 다른 부문: 각각의 QSO, 점수, 멀티플라이어, 총점과 몇 QSO가 빠지게 되는지. **Passa a questa**(이 부문으로)를 누르면 바뀝니다;
- **신고 점수**: 로그 전체가 아니라 내 부문의 점수(예를 들어 20 m 부문이면 20 m만 셈);
- **보낼 곳**과 규정으로 계산한 마감: 콘테스트 사이트에서 확인하십시오;
- **지적 사항**: 빠진 정보(이름, 이메일, 운용자), 미완성 교환 정보, 00으로 된 존, 시간을 벗어난 QSO, 규정에 없는 밴드나 모드, 그리고 규정 검사에서 찾은 것. 줄을 더블 클릭하면 QSO를 고칩니다.

**Salva il Cabrillo…**(Cabrillo 저장…)는 파일을 씁니다. 지적 사항이 남아 있어도 저장할 수 있습니다. **Ricontrolla**(다시 확인)는 처음부터 다시 계산합니다. **Log inviato**(로그 보냄)는 로그에 보냈다고 표시하며, 다시 누르면 없어집니다. EDI 로그 창에도 있습니다.

**File › Quale categoria?…**(파일 › 어느 부문?…)은 부문끼리의 비교만 보여 주며 콘테스트 중에도 쓸 수 있습니다. 이 검사는 그곳이나 **Dati e categoria**(정보와 부문)에서 끕니다: 그러면 신고 점수는 로그 전체의 점수가 됩니다.

**아직 보내지 않은 로그.** 시작할 때 창이 끝났지만 아직 보냈다고 표시하지 않은 콘테스트 로그를 마감과 남은 시간(마감 7일 뒤까지)과 함께 알려 줍니다: **Apri il log**(로그 열기), **Log inviato**(로그 보냄) 또는 **Ricordamelo la prossima volta**(다음에 다시 알림). 같은 창이나 **Dati e categoria**(정보와 부문)에서 끕니다.

### 제출용 EDI 로그 준비

**File › Prepara i log EDI per l'invio…**(파일 › 제출용 EDI 로그 준비…)는 교신한 각 밴드의 EDI 파일을 곧바로 `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA`에 쓰고(포터블 버전에서는 `profilo/EDI`. **Cambia cartella…**(폴더 변경…)로 다른 폴더를 고를 수 있음), 보고서 `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`도 만들며, 로그 검사 로봇(IARU/ARI 로봇, VHFcc, UBN 보고서)처럼 검사합니다. 위에는 밴드별 요약: QSO, 중복, 점수, 총점, ODX, 섹션, 부문. 아래에는 지적 사항이 밴드별로, 오류부터 표시됩니다: 없거나, 잘못되었거나, 4자리인 로케이터. 데이터베이스(콜 히스토리, MasterVHF, CALL3, vhf.csv: 둘 다 표시)의 것이나 같은 국이 다른 밴드에서 보낸 것과 다른 로케이터. 내 로케이터와 같은 로케이터. 파일의 밴드를 벗어난 주파수. 표시되지 않은 중복. 날짜를 벗어나거나 콘테스트 시간보다 긴 QSO. 없거나, 숫자가 아니거나, 반복되거나, 빠진 번호가 있는 RST와 일련번호. RST와 맞지 않는 모드 코드. 잘못된 콜사인. 불완전한 헤더(PCall, PWWLo, PSect, PBand, RName, RHBBS의 이메일, 멀티 오퍼레이터의 운용자, TName). 다시 계산한 점수, 합계, ODX. 마이크로파에서 이례적인 거리. 유럽에서는 콘테스트 중에 로케이터를 바꾸지 않습니다: 다른 로케이터로 보낸 QSO나 PWWLo가 서로 다른 밴드별 파일은 오류입니다. 지적 사항을 클릭하면 로그에서 그 QSO가 선택됩니다(고치려면 로그를 더블 클릭). 그다음 **Ricontrolla e riscrivi**(다시 검사하고 다시 쓰기)를 누릅니다. 규정의 섹션을 고르지 않았으면 창이 알려 주고 **Dati e categoria…**(정보와 부문…)에서 고를 수 있습니다. **Apri cartella**(폴더 열기)는 콘테스트 사이트에 올릴 준비가 된 파일을 보여 줍니다. EDI 파일을 직접 고쳤으면 프로그램이 마음대로 다시 쓰지 않습니다: **Tieni il mio**(내 것 유지) 또는 **Riscrivi**(다시 쓰기)를 묻습니다. 유지한 파일은 나중에 로그를 고쳐도 그대로 남습니다. **Ricontrolla e riscrivi**(다시 검사하고 다시 쓰기)를 누르면 다시 묻습니다.

**보낼 곳.** 위쪽에는 로그를 보낼 주소, 마감, 규정의 참고 사항이 있으며 **Apri**(열기)로 사이트나 메일로 갑니다. 프로그램은 아무것도 저절로 보내지 않습니다. 밴드마다 마감일이 다르면 각 밴드 옆의 **Entro il**(마감) 열에 그 날짜가 나옵니다. 위쪽과 시작할 때의 알림에는 가장 가까운 날짜가 나옵니다. IAC 그룹 운용에서는 운용자마다, 밴드마다 파일이 하나씩 있습니다(12장).

**섹션과 국 정보.** 섹션은 표에서 밴드마다 고릅니다. **Stazione per banda…**(밴드별 국 정보…)는 밴드마다 출력, 안테나, 높이, 무선기를 보관하며 모든 콘테스트에 적용됩니다. 빈 칸에는 국의 공통 정보를 씁니다. 파일에 적힌 운용자가 QSO를 한 사람과 다르면 줄 하나가 알려 주고 **Usa chi ha fatto i QSO**(QSO를 한 사람 사용)가 바로잡습니다. **Elenco della stazione**(국의 목록)은 이전 목록으로 돌아갑니다. 밴드마다 고른 내용은 그 로그에만 적용됩니다. **Dati e categoria**(정보와 부문)에서 섹션이나 운용자를 바꾸면 새로 바꾼 것이 모든 밴드에 적용됩니다.

**0점 QSO.** «Non contare»(계산하지 않음) QSO는 `ERROR` 줄로 나갑니다. 콘테스트가 끝난 뒤나 부문의 6시간을 넘겨 한 것, 로케이터가 없는 것, 6글자가 필요한데 로케이터가 4글자인 것은 0점으로 파일에 남고 합계에서는 빠집니다.

검사는 다음도 알려 줍니다: 처음 보는 콜사인이면서 같은 로케이터의 알려진 콜사인과 거의 같은 것, 그 국의 평소 로케이터와 다른 로케이터, 14자를 넘는 콜사인, 75자를 넘는 줄, 악센트 문자, 헤더에서 중복되거나 순서가 틀린 항목.

### 로그 통계 및 검사

**파일 › 로그 통계 및 검사…**는 공개용 웹 페이지를 만듭니다: 점수, 시간별·밴드별 QSO, 대륙, 멀티플라이어, 국가, 그리고 DXCC 국가, 콜 에어리어, 그리드, IOTA 그룹이 있는 확대 가능한 지도. 로케이터를 교환하는 콘테스트에는 거리와 가장 먼 QSO도 있습니다. 페이지는 인터넷 없이도 열리며 어떤 웹 공간에든 그대로 복사하면 됩니다.

**열린 콘테스트**: 내 로그의 페이지.

**로그 폴더**: 여러 국의 Cabrillo, EDI 또는 `.yalog` 로그, 예를 들어 주최자가 접수한 로그. 프로그램이 콘테스트를 인식하고 점수를 다시 계산하며 각 QSO를 상대국 로그에서 찾습니다. 판정은 다음과 같습니다:

| 판정 | 의미 |
|---|---|
| 확인됨 | 두 로그가 일치 |
| 확인 불가 | 상대국이 로그를 내지 않음: QSO 인정 |
| 콜사인 오류 | 콜사인이 거의 같은 국의 로그에 QSO가 있음: 무효 |
| 교환 정보 오류 | 적은 교환 정보가 실제 송신한 것과 다름: 무효 |
| 상대 로그에 없음 | 상대국은 로그를 냈지만 QSO가 없음: 무효 |
| 밴드 불일치 | 두 국이 서로 다른 밴드로 기록함: 무효 |
| 시각 불일치 | 두 시각의 차이가 큼: QSO는 인정하되 경고 |
| 허용 안 됨 | 시간 밖, 없는 밴드 또는 규정상 불허: 무효 |

허용 시각 차이와 벌점은 창에서 고릅니다. RST는 비교하지 않습니다. WAE의 QTC 줄은 대조하지 않습니다. 순위는 프로그램의 계산일 뿐 콘테스트의 공식 결과가 아닙니다.

**같은 콘테스트의 로그 2–4개 비교**: 시간대별 점수와 QSO, 밴드별 QSO와 멀티플라이어, 휴식, 한 국만 교신한 국을 담은 페이지입니다. 각 국마다 놓친 멀티플라이어를 그것을 교신한 국의 콜사인, 시각과 함께 보여 줍니다. 연도가 다른 내 로그끼리도 됩니다. 페이지에는 비교한 모든 로그의 QSO가 담기므로 작성자가 동의할 때만 공개하세요.

각 국의 지도 아래에 있는 **콘테스트 다시 보기**는 교신을 이루어진 순서대로 보여 주며, 슬라이더로 원하는 시각으로 이동합니다.

CW 콘테스트에서는 로그 검증에서 가장 자주 잘못 받아 적은 문자도 보여 줍니다(예: 5를 H로 기록). 각 국의 것은 개별 보고서에, 전체 것은 첫 페이지에 실립니다.

결과는 `Documenti/YA-CONTEST/statistiche`에 저장됩니다: `sito` 폴더는 공개용이고, `rapporti-privati` 폴더에는 국마다 오류를 담은 파일이 있으며 **공개하면 안 됩니다**: 각자에게 자기 것만 보냅니다. 페이지에는 이름, 이메일, 주소, 국의 정확한 로케이터가 없고 그리드(JN70)만 있습니다.

IOTA 그룹은 목록을 내려받았으면(**설정 › 데이터베이스**) 지도에 나타납니다: 선택한 밴드에서 교신한 것은 채워지고, 다른 밴드에서 교신한 것은 윤곽선만 표시됩니다. 페이지에는 교신한 그룹만 들어가며 목록 전체는 들어가지 않습니다.

창 없이 명령줄에서 같은 작업:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

첫 번째 명령에는 `--statistiche`만 있으면 되고, 두 번째에는 로그 두 개가 필요합니다. 나머지는 생략할 수 있습니다.

## 15. 설정, 창별 설명

### 이 스테이션의 밴드

PC마다 처음에 저절로 열리며 콘테스트 중에는 절대 열리지 않습니다. **Impostazioni › Bande di questa postazione…**(설정 › 이 스테이션의 밴드…)에서 다시 열 수 있습니다(**Aiuto**(도움말) 메뉴에서도). 여기서 쓸 수 있는 밴드를 선택하십시오: 나머지는 버튼, 스팟 알림, 표에서 사라지지만 막히지는 않습니다.

- 무선기가 고르지 않은 밴드로 가면 프로그램은 따라가서 기록하고, **Aggiungila**(추가) 또는 **Nascondi**(숨기기)와 함께 한 번 알려 줍니다.
- 이미 로그에 있는 QSO는 언제나 보이고 계산됩니다.
- 답하지 않고 창을 닫으면 모든 밴드가 남습니다.
- 언제나 모두 보려면 **Impostazioni › Nascondi le bande che questa postazione non usa**(설정 › 이 스테이션이 쓰지 않는 밴드 숨기기)를 끄십시오.

### 설정 점검 안내

새로 설치하면 처음 시작할 때 저절로 열립니다. 업데이트한 경우에는 대신 **새 옵션**만 담은 짧은 안내가 한 번만 나옵니다. 콘테스트 중에는 열리지 않습니다. 언제든지 **Aiuto › Verifica guidata delle impostazioni…**(도움말 › 설정 점검 안내…)에서, 짧은 안내는 **Aiuto › Opzioni nuove di questa versione…**(도움말 › 이 버전의 새 옵션…)에서 다시 열 수 있습니다. 내 밴드와 장비에 필요한 단계만 나오며, **Mostra tutto**(모두 표시)를 누르면 16개가 모두 나옵니다:

| 단계 | 확인하는 것 |
|---|---|
| Lingua(언어) | 메뉴와 창의 언어 |
| Stazione(국) | 콜사인과 로케이터 |
| Bande di questa postazione(이 스테이션의 밴드) | 이 PC에서 쓰는 밴드, 그리고 VHF 모듈을 저절로 열지 여부 |
| Radio(무선기) | CAT 연결, «leggi frequenza e modo»(주파수와 모드 읽기) 시험 포함(읽기만 함) |
| Trasmissione(송신) | PTT, CW, RTTY, 실제 송신 시험 포함 |
| Audio(오디오) | 무선기의 사운드 카드, 레벨 측정 포함(듣기만 함) |
| Messaggi F1–F6(메시지 F1–F6) | 처음 여섯 메시지 |
| Avvisi in gara(대회 중 알림) | 허용되지 않는 모드나 밴드, 콘테스트 종료, 이미 교신한 음성 신호를 회색으로 |
| Contest VHF(VHF 콘테스트) | 로케이터, 중간에 끊긴 QSO, CQ 자리, 그리고 VHF 모듈의 설정 마법사 |
| Cluster e rete(클러스터와 네트워크) | 클러스터, 온라인 점수, 그 밖의 서비스 |
| Rotore e amplificatore(로테이터와 앰프) | PC로 제어할 때만: 로테이터별 밴드, 회전 범위 끝, 금지 구간, 10° 시험 |
| Banche dati e ora(데이터베이스와 시각) | cty.dat, MASTER.SCP, PC 시계 |
| Copia di sicurezza(백업 사본) | 로그 사본 폴더 |
| Aggiornamenti(업데이트) | 자동으로 찾아서 설치할지 여부 |
| Funzioni facoltative(선택 기능) | 자유 입력, 리포트를 건너뛰는 Space, 최근 30초 다시 듣기, 먼 스팟 숨기기: 모두 기본으로 꺼짐 |
| Riepilogo(요약) | 아직 확인할 것 |

단계마다 옆에 ✓(정상), **!**(확인 필요) 또는 **–**(사용 안 함)가 있습니다. **Avanti**(다음)(Enter도 가능)와 **Indietro**(뒤로)로 이동합니다. **Salta questo passo**(이 단계 건너뛰기)는 다음으로 넘어가고 요약에서 다시 알려 주며, **Finisci dopo**(나중에 끝내기)(또는 Esc)는 창을 닫고 다음에 시작할 때 그 자리부터 이어 가며, **Non mostrarla più**(더 이상 표시하지 않기)는 안내를 끕니다. 선택 항목은 이 장의 창에 있는 것과 같습니다: 안내가 같은 창을 엽니다. 처음 시작할 때의 안내는 **Impostazioni › Verifica guidata al primo avvio**(설정 › 첫 실행 때 설정 점검 안내)에서도 끕니다. 짧은 안내에서 **Finisci dopo**(나중에 끝내기)는 단계를 기억하지만 저절로 다시 열리지는 않습니다: **Aiuto**(도움말)에서 찾을 수 있습니다. **Impostazioni › Opzioni nuove dopo un aggiornamento**(설정 › 업데이트 뒤 새 옵션)에서 끕니다.

> ⚠ 주의: **Trasmissione**(송신) 단계의 TUNE 버튼은 고른 초 동안 실제로 송신합니다. 먼저 더미 로드를 연결하거나, 안테나의 밴드에서 비어 있는 주파수를 골라 출력을 최소로 하십시오. 클릭이나 스페이스 바로만 시작하며 Enter로는 절대 시작하지 않습니다. Esc로 멈춥니다. **Rotore e amplificatore**(로테이터와 앰프) 단계의 **Prova: gira di 10°**(시험: 10° 돌리기) 버튼은 클릭했을 때만 안테나를 실제로 움직입니다. **STOP**으로 멈춥니다.

### Stazione(스테이션)

| 항목 | 기능 |
|---|---|
| Nominativo(콜사인) | 내 콜사인 |
| Locatore (6 caratteri)(로케이터, 6글자) | 거리, 방위각, VHF 콘테스트용 |
| Zona CQ, Zona ITU(CQ 존, ITU 존) | 바꿀 때마다 콜사인(cty.dat)에서 산출. 다른 존에서 운용할 때만 변경 |
| Sezione / stato (ARRL, RAC…)(섹션 / 주) | 미국과 캐나다는 주 또는 섹션. 그 밖은 모두 «DX»이며 자동으로 채워짐 |
| Provincia(도) | 도 약어(예: NA): ARI DX, 40/80, 이탈리아 콘테스트 |
| Codice ASC Sezione ARI(ARI 지부 ASC 코드) | 예: C08. ARI Sezioni와 40/80의 LOCATION 입력란에 들어감. 비우면 비회원(NM) |
| Club e numero socio(클럽과 회원 번호) | 클럽 콘테스트용(예: INORC 123, MF 456). 비우면 일련번호 |
| Riferimento IOTA(IOTA 번호) | 섬에서 송신할 때만(예: EU-031) |
| Potenza (W)(출력) | |
| Antenna(안테나) | |

OK를 누르면 콘테스트가 다시 열리고 점수가 재계산됩니다.

### Radio, keyer e audio(무선기, 키어, 오디오)

**Radio (CAT con Hamlib)**(무선기(Hamlib을 통한 CAT))

| 항목 | 기본값 | 기능 |
|---|---|---|
| Collegamento(연결) | nessuna radio(무선기 없음) | 10장 |
| Radio(무선기) | | Hamlib 목록의 모델 |
| Porta COM del CAT(CAT COM 포트) | | COM/USB 포트일 때만 |
| Indirizzo IP della radio(무선기 IP 주소) | | LAN일 때만 |
| Porta di rete(네트워크 포트) | 0 | 0 = 표준(Icom 50001, Kenwood 60000) |
| Utente della radio(무선기 사용자) | | Icom: 무선기 네트워크 메뉴의 사용자. Kenwood: 관리자 또는 KNS 사용자 |
| Password della radio(무선기 비밀번호) | | |
| Audio dalla rete(네트워크 오디오) | 꺼짐 | LAN을 통한 오디오 수신과 송신 |
| Account Kenwood(Kenwood 계정) | 관리자 | 해제 = KNS 등록 사용자(TS-990S는 계정이 하나뿐) |
| Velocità(속도) | 19200 | CAT 포트의 보 레이트 |
| Porta condivisa (ponte interno)(공유 포트(내부 브리지)) | 켜짐 | CAT, PTT, 키잉이 같은 포트에 있을 때 필요 |
| Indirizzo rigctld(rigctld 주소) | 127.0.0.1:4532 | |
| Cartella di Hamlib(Hamlib 폴더) | 비어 있음 | 비우면 프로그램 폴더와 표준 경로의 libhamlib |
| DATA significa(DATA의 의미) | 콘테스트에 따라 | 무선기의 DATA 모드를 무엇으로 볼지: 콘테스트에 따라, RTTY 또는 SSB(10장) |
| Se il CAT cade(CAT가 끊기면) | 켜짐 | 주파수를 빨간색으로, 첫 QSO에서 밴드 확인, QSO는 다시 볼 것으로 표시(10장) |

**Tasto Invio**(Enter 키)(5장)

| 상자 | 기본값 | 기능 |
|---|---|---|
| Con Invio(Enter 동작) | ESM | N1MM 같은 ESM, 또는 CT/QARTest 방식 |
| Scrittura libera(자유 입력) | 꺼짐 | QSO 전체를 콜사인 입력란에, 순서는 상관없음(5장) |
| Con Spazio(Space 키) | 꺼짐 | Space가 이미 적힌 리포트(59, 599)를 건너뜀. Tab은 언제나 모든 입력란을 거침 |
| Run/S&P automatico(자동 Run/S&P) | 켜짐 | F1이 RUN으로 바꾸고, CQ에서 VFO를 돌려 벗어나면 S&P로 전환. HF에서만 |
| Cambio di stazione in S&P(S&P에서 국 변경) | 켜짐 | VFO를 돌리면 아직 부르지 않은 콜사인이 입력란에서 지워짐. HF에서만, CW와 RTTY는 300 Hz, 음성은 1 kHz를 넘을 때 |
| Paese sconosciuto(알 수 없는 국가) | 켜짐 | cty.dat가 콜사인을 모르면 알림 |
| Con e senza /P(/P 유무) | 켜짐 | 그 국이 /P, /QRP, /M, /A가 붙거나 붙지 않은 상태로 이미 로그에 있으면 알림 |
| Manca un pezzo(한 조각이 빠졌을 때) | 켜짐 | RUN에서 ESM을 쓸 때, 로케이터를 쓰는 콘테스트에서 Enter가 빠진 것만 요청: LOC? 또는 NR? |
| Doppi in RUN(RUN에서의 중복) | 켜짐 | ESM에서 Enter가 중복 국과도 교신함. 끄면 «QSO B4» 키(기본 F7)를 보냄 |
| Modo o banda non ammessi(허용되지 않는 모드나 밴드) | 켜짐 | 사용 중인 밴드를 보고 입력란 아래에 경고. QSO는 그대로 기록됨 |
| Fine della gara(콘테스트 종료) | 켜짐 | 마지막 15분 동안 카운트다운. 그 뒤에 한 QSO는 0점 |
| QSO a metà in VHF(VHF에서 중간에 끊긴 QSO) | 켜짐 | 50 MHz 이상에서 Alt+A가 «Da finire»(마무리할 QSO) 목록에 넣음 |
| Operatori in gruppo(그룹의 운용자) | 켜짐 | IAC에서 입력란 아래의 «Operatore»(운용자) 줄과 다시 교신할 국(12장) |
| Locatore mai sentito(한 번도 듣지 못한 로케이터) | 켜짐 | 로케이터가 제안되었을 뿐 확인되지 않은 QSO에 표시 |
| Locatore e paese(로케이터와 국가) | 켜짐 | 그 그리드에 그 국가의 국이 알려져 있지 않으면 알림. 달 반사 콘테스트에서는 아님 |
| Nominativi in attesa in CW(CW에서 대기 중인 콜사인) | 꺼짐 | RUN에서 대기 중인 콜사인이 있으면 Enter가 메시지 하나로 QSO를 마치고 다음 국을 부름 |
| QSO incompleto(미완성 QSO) | QSO가 유효하지 않다고 알림 | Ctrl+Enter를 누르면: 묻거나, 또는 저장하고 번호를 사용 |

**Trasmissione**(송신)

| 항목 | 기본값 | 기능 |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms)(PTT → CW 지연) | 50 | 0–1000. 밴드별 표에서 밴드마다 바꿀 수 있음 |
| Ritardo PTT → RTTY (ms)(PTT → RTTY 지연) | 150 | 0–2000 |
| Coda del PTT (ms)(PTT 꼬리) | 30 | 0–2000. 밴드별 표에서 밴드마다 바꿀 수 있음 |
| Trasmissione letta dalla radio(무선기에서 송신 상태 읽기) | 켜짐 | 마이크의 PTT나 페달로 송신할 때를 포함해 송신 중인지 무선기에 물음. 무선기가 언제나 송신 중으로 나오면 끄십시오 |
| IC-9700: MAIN e SUB(IC-9700: MAIN과 SUB) | 켜짐 | 로그, 번호, 로테이터가 MAIN에 남음(10장). 끄면 무선기에서 고른 수신기를 따라감 |
| Tempo massimo di trasmissione (s)(최대 송신 시간(초)) | 120 | 0–3600. 송신 상태로 남은 프로그램의 메시지와 PTT를 멈춤. 0 = 제한 없음, 15 미만은 15로 봄(10장) |
| Porta PTT (DTR/RTS)(PTT 포트) | 비어 있음 | 10장 |
| Manipolazione CW(CW 키잉) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer(CW / WinKeyer 포트) | 비어 있음 | 비우면 PTT가 다른 포트의 DTR/RTS에 있을 때 PTT 포트(2선 인터페이스: DTR = CW, RTS = PTT), 그렇지 않으면 CAT 포트 |
| Velocità CW (WPM)(CW 속도) | 28 | 10–60. 이후 PgUp/PgDn으로 변경 |
| Peso del CW(CW 웨이트) | 50 | 25–75 |
| Audio e PTT via TCI(TCI를 통한 오디오와 PTT) | 꺼짐 | SunSDR / ExpertSDR: 음성 메시지, AFSK, RTTY TUNE을 TCI로, PTT 포함 |
| Indirizzo TCI (host:porta)(TCI 주소) | 127.0.0.1:40001 | |
| TUNE (secondi)(TUNE 초) | 5 | 1–60 |
| Numeri tagliati in CW(CW 컷 넘버) | solo 5NN | 보내는 일련번호에 «solo 5NN»(5NN만), «5NN, 0 → T», «5NN, 0 → T, 9 → N»(예: 001 → TT1) |
| Trasmissione RTTY(RTTY 송신) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK(FSK 포트) | 비어 있음 | 8장 |
| Tono mark (Hz)(마크 톤) | 2125 | 300–3000 |
| Shift (Hz)(시프트) | 170 | 50–1000 |

**Transverter**(트랜스버터): Beacon(비컨, 기본으로 켜짐), **Tabella per banda…**(밴드별 표…) 버튼(밴드마다 트랜스버터, 앰프, PTT 타이밍, 프리앰프), 무선기 IF의 SDR과 SDR의 트랜스버터: 10장.

**Filtri della radio**(무선기 필터)

| 항목 | 기본값 | 기능 |
|---|---|---|
| Filtro per ogni modo(모드별 필터) | 켜짐 | 모드가 바뀔 때마다 무선기가 그 모드의 필터로 바뀜 |
| CW, stretto / largo (Hz)(CW, 좁게 / 넓게) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz)(RTTY, 좁게 / 넓게) | 250 / 500 | 200–3000, 톤을 중심으로 |
| SSB, stretto / largo (Hz)(SSB, 좁게 / 넓게) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW**(CW 수신)

| 항목 | 기본값 | 기능 |
|---|---|---|
| Decodificatore CW(CW 디코더) | 켜짐 | 오디오 입력에서 CW 텍스트 |
| DeepCW | 있으면 켜짐 | 모델이나 ONNX Runtime이 없으면 회색(Windows 7 패키지) |
| Numeri abbreviati(축약 숫자) | 켜짐 | 받은 일련번호에서 N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz)(무선기 CW 필터) | 500 | 무선기가 필터 폭을 알려 주지 않을 때 쓰는 폭: 디코더가 그 안에서 찾고 워터폴이 그것을 보여 줌 |
| Pitch CW (Hz)(CW 피치) | 600 | 무선기에 설정한 수신 CW 톤 |
| Nominativo dal decodificatore(디코더에서 얻은 콜사인) | 켜짐 | S&P에서는 인식된 콜사인이 빈 입력란에 저절로 들어가고, RUN에서는 제안만 합니다 |
| Decodifica guidata da MASTER.SCP e call history(MASTER.SCP와 콜 히스토리를 이용한 유도 해독) | 켜짐 | 디코더와 스키머(CW와 RTTY)의 콜사인을 MASTER.SCP, 콜 히스토리, 로그, 밴드맵과 비교; 불확실한 것은 «?», 받은 텍스트는 절대 다시 쓰지 않음 |
| Skimmer audio (banda passante del ricevitore)(오디오 스키머, 수신기 통과 대역) | 켜짐 | 무선기 필터 안의 모든 CW를 동시에 해독해 밴드맵에 넣습니다(SKM) |
| Canali dello skimmer audio(오디오 스키머 채널 수) | 8 | 동시에 해독하는 신호 수(1–16) |
| SNR minimo dello skimmer audio (dB)(오디오 스키머 최소 SNR, dB) | 10 | 4–30; 낮을수록 약한 신호가 늘지만 오류도 늘어남 |

**Audio**(오디오): **Ingresso (dalla radio)**(입력(무선기에서))와 **Uscita (verso la radio)**(출력(무선기로)), 기본은 기본 사운드 장치. 이어서 **riduzione del rumore in SSB**(SSB 잡음 감소; RNNoise, 기본값 꺼짐), **Uscita per l'ascolto**(청취용 출력: **PC의** 헤드폰이나 스피커; 깨끗한 오디오는 거기서만 들리고 무선기에서는 들리지 않음; 다시 듣기를 쓰려면 골라야 함), **Miscela**(혼합, 70 %)와 **Riserva audio**(오디오 여유, 30 ms), **Riascolto degli ultimi 30 secondi**(최근 30초 다시 듣기, 기본값 꺼짐)와 **Registratore dei QSO**(QSO 녹음기): 9장.

**Schermo**(화면): **Disegno software**(소프트웨어 렌더링)는 오래된 그래픽 드라이버에서 검은 창, 깜박임, 멈춤이 생길 때 씁니다. 다음 실행부터 적용됩니다.

**Amplificatore**(앰프): Modello(모델), Porta COM dell'ampli(앰프 COM 포트), Velocità(속도, 0 = 모델 표준), Indirizzo IP(IP 주소, 네트워크 앰프. 비우면 COM 포트), Porta di rete(네트워크 포트, 0 = 표준), Banda automatica(자동 밴드, 기본 켜짐), Pannello SPE Expert(SPE Expert 패널, 기본 켜짐).

**SO2R (dispositivo OTRSP)**(SO2R: OTRSP 장치): Dispositivo(장치, 기본 없음), Porta COM del dispositivo(장치 COM 포트), Velocità(속도, 9600), Cuffie(헤드폰, 기본 포커스 무선기만), Banda al dispositivo(장치로 밴드 전송, 꺼짐)와 **Prova manuale…**(수동 시험…) 버튼. 자세한 내용은 10장 «SO2R: OTRSP 장치».

**안테나 로테이터**: 별도의 창(**설정 › 안테나 로테이터…**)으로, 옵션 탭(자동 회전, 빔 밖 알림, 금지 구간을 빨간색으로)과 로테이터 탭 네 개가 있습니다(10장).

### Rete(네트워크)

| 섹션 | 항목 |
|---|---|
| Cluster / RBN / skimmer(클러스터 / RBN / 스키머) | Cluster(클러스터: 목록 또는 자기 주소), Indirizzo tuo n. 1 e n. 2(자기 주소 1, 2), Connetti all'avvio(시작 시 연결) |
| Band map(밴드맵) | 순서, 색과 거리를 정하는 빈 구간; Tieni gli spot scritti da persone(사람이 올린 스폿 유지, 30분)와 Tieni gli spot automatici(자동 스폿 유지, 30분), 5에서 240까지; 50 MHz 이상에서 CQ의 거리, 약한 음성 신호에서(3000 Hz)와 아주 강한 음성 신호에서(10000 Hz); Frequenza di chiamata(호출 주파수)(알림, 켜짐); Distanza per «Nascondi oltre… km»(«… km 넘으면 숨기기»의 거리)(800)(11장) |
| Altri programmi(다른 프로그램) | Messaggi UDP come N1MM(N1MM 방식 UDP 메시지), Destinazione(대상)와 RadioInfo subito oltre (Hz)(이 값을 넘으면 즉시 RadioInfo(Hz)). WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC(다른 PC에서, 꺼짐), Porta UDP(UDP 포트), Indirizzo multicast(멀티캐스트 주소) |
| Punteggio online(온라인 점수) | Questo contest(이 콘테스트), Tutti i contest(모든 콘테스트), Ogni (minuti)(간격, 분), contestonlinescore.com과 Nominativo e Password COSB(COSB 콜사인과 비밀번호), contestscope.com, contest.run과 Utente e Password(사용자와 비밀번호), Altri server(다른 서버)와 Utente e Password, Ultimo invio(마지막 전송)와 Invia ora(지금 보내기) |
| Aggiornamento automatico(자동 업데이트) | Cerca da solo le versioni nuove(새 버전을 자동으로 찾기); Versione nuova(새 버전)(내려받아 두었다가 프로그램을 닫을 때 설치); Questa installazione(이 설치본): 유형, 마지막 확인, 필요하면 직접 입력할 명령(2장) |
| Backup(백업) | Cartella di copia(복사 폴더); Senza cartella(폴더가 없으면)(새 콘테스트를 열 때 제안); Log di una versione più nuova(더 새로운 버전의 로그)(알림, 켜짐) |
| Club Log | Invia i QSO(QSO 보내기), Anche nei contest(콘테스트에서도), E-mail, Password, Nominativo del log(로그 콜사인), Chiave API(API 키) |
| QRZ.com | Cerca i nominativi(콜사인 검색), Utente(사용자), Password, Invia i QSO al logbook(QSO를 로그북으로 보내기), Anche nei contest(콘테스트에서도), Chiave API del logbook(로그북 API 키) |
| QLog | Invia i QSO a QLog(QSO를 QLog로 보내기), Metodo(방식: Database 또는 UDP), File qlog.db(qlog.db 파일)와 Sfoglia(찾아보기), Copia di sicurezza(백업), Schemi più recenti(더 새로운 스키마), Indirizzo UDP di QLog(QLog UDP 주소), Prova(시험) |
| Multi-operatore(멀티 오퍼레이터) | Collega più postazioni(여러 스테이션 연결), Questa postazione(이 스테이션), Nome(이름), Indirizzo della principale(주 스테이션 주소), Porta TCP(TCP 포트), Parola segreta(암호 단어), PC di fiducia(신뢰하는 PC), Regole di trasmissione(송신 규칙), Trasmettitore(송신기); Rete caduta(네트워크 끊김)(위쪽 띠, 켜짐); TX VIETATO(TX 금지)(로그 위의 빨간 상자, 켜짐); CQ automatico e QSO degli altri(자동 CQ와 다른 사람의 QSO)(켜짐) |

각 항목의 의미는 11, 12, 13장에 있습니다.

### Macro e messaggi vocali(매크로와 음성 메시지)

**Macro CW**(CW 매크로)와 **Macro RTTY**(RTTY 매크로) 섹션(각 12줄. RTTY 섹션에는 **A capo automatico**(자동 줄 바꿈)도 있음), 그리고 **Fonia (SSB)**(음성(SSB)) 섹션이 있고, 각각 **S&P용**도 있습니다(선택 사항: 비움 = RUN과 같은 메시지): 6장과 9장. F 버튼을 오른쪽 클릭하면 메시지 하나만 바꿉니다.

### 메뉴 한눈에 보기

| 메뉴 | 항목 |
|---|---|
| File(파일) | 새 콘테스트, 로그 열기, 국 로그, 로그 폴더 열기; **Esporta**(내보내기: Cabrillo, ADIF, EDI, CSV, QSL 라벨, 점수 요약); **Importa**(가져오기: Cabrillo, ADIF 또는 EDI 로그, N1MM 정의, N1MM 매크로); QSO를 LoTW와 QRZ로 보내기; 이 콘테스트를 국 로그에 복사; 로그 전체를 Club Log로 보내기; 로그 전체를 QLog로 보내기; 제출용 EDI 로그 준비; 제출용 Cabrillo 준비; 어느 부문?; 규정 검사; 끝내기(Alt+E); 로그 통계 및 검사 |
| Modifica(편집) | 로그의 마지막 변경 취소(Ctrl+Shift+Z); 선택한 QSO 또는 마지막 QSO 편집(Ctrl+Shift+S); 선택한 QSO 삭제(Del); 선택한 QSO 계산하지 않기/다시 계산하기(X-QSO); 삭제하기 전에 묻기 예/아니요; 입력한 콜사인을 대기에 두기(Alt+A); 진행 중인 QSO 메모(Alt+N); 받은 리포트 변경(Alt+V); 보낸 리포트 변경(Alt+Shift+V) |
| Visualizza(보기) | 밴드별·모드별 멀티플라이어(Ctrl+M); 운용 시간과 휴식(Ctrl+O); 레이트 추이(Ctrl+R); 네트워크의 스테이션과 메시지(Alt+J); 스테이션에 메시지 쓰기(Alt+G); 점수(Alt+S); 밴드맵 표시/숨기기(Ctrl+A); 팬어댑터(SDRplay / IC-7610); 로그는 위, 스펙트럼은 아래; VHF 모듈 열기; SSB 잡음 감소(Ctrl+Shift+N); 무선기 필터 좁게 / 넓게(Ctrl+Shift+F); VHF 콘테스트의 지도 예/아니요; 로그 줄 수(전체, 최근 5, 10, 15, 20); 패널 배치; 글꼴과 크기; **Tema**(테마: NBMODES의 테마 6개와 Arancione, Verde, Rosso); 밴드 오프닝(스폿 기준); 내 신호가 들리는 곳(RBN) |
| Impostazioni(설정) | 국; 이 콘테스트의 정보와 부문; 운용자, 각자 자기 콜사인; 첫 실행 때 설정 점검 안내 예/아니요; 업데이트 뒤 새 옵션 예/아니요; 이 스테이션의 밴드; 이 스테이션이 쓰지 않는 밴드 숨기기 예/아니요; VHF 콘테스트에서 VHF 모듈 자동 열기 예/아니요; 무선기, 키어, 오디오; 안테나 로테이터; 네트워크; 매크로와 음성 메시지(`voce` 폴더용 버튼 포함); **Banche dati**(데이터베이스: cty.dat 및 MASTER.SCP 내려받기, `dati` 폴더 열기, IOTA 목록: 내려받기 페이지와 폴더, 데이터베이스 다시 읽기) |
| Aiuto(도움말) | 사용 설명서(Shift+F1; 본문 검색 Ctrl+F, 다음 결과 F3), PDF 설명서, 단축키(Alt+H); 설정 점검 안내; 이 버전의 새 옵션; 이 스테이션의 밴드; 바뀐 규정, 지금 규정 확인; 프로그램 업데이트(지금 확인, 지금 설치, 이전 버전으로 돌아가기, 자동 확인, 닫을 때 설치, 테스트 버전); 진단 파일; 정보와 감사의 글; 상세 기록 |

## 16. 단축키

| 키 | 기능 |
|---|---|
| Enter | ESM 또는 CT 방식 기록(5장). 로그를 클릭한 뒤에는 콜사인 입력란으로 돌아감 |
| Ctrl+Enter | 입력란이 검사를 통과하지 못해도 기록. 교환 정보가 미완성이면 물음(5장) |
| Space, Tab | 다음 입력란, 리포트 포함. 자유 입력에서는 콜사인 입력란에서 Space가 조각을 구분 |
| Shift+Tab | 이전 입력란 |
| Alt+V / Alt+Shift+V | 받은 / 보낸 리포트로 이동, 둘째 자리가 이미 선택됨 |
| Ins | 상대 콜사인 + 교환 정보(음성에서는 F5 + F2). 입력란이 비어 있으면 마지막 QSO의 교환 정보를 다시 보냄 |
| +(숫자 키패드도) | CT 방식: F3(TU) 송신 후 기록 |
| F1–F12 | CW/RTTY 매크로 또는 음성 메시지 |
| Esc | 포커스가 어디 있든 송신 정지(TUNE과 음성 메시지 대기열 포함) |
| Ctrl+F1 / Ctrl+F2 | 콘테스트의 모드 중 다음 / 이전 모드(QARTest와 같음) |
| Alt+F1 / Alt+F2 | 콘테스트와 이 스테이션의 밴드 중 다음 / 이전 밴드 |
| Alt+F9 / Alt+F10 | CW 속도 −2 / +2 WPM |
| Ctrl+T | tune(CW에서만) |
| Ctrl+Home / Ctrl+End | 로그의 첫 / 마지막 QSO |
| Alt+E | 프로그램 종료. 콘테스트 중, 송신 중이거나 쓰다 만 QSO가 있으면 먼저 물음(**Chiudi**(닫기) C, **Resta**(계속 사용) R) |
| Ctrl+A | 밴드맵 / 클러스터 표시 또는 숨기기 |
| Ctrl+O | 운용 시간과 휴식(5장) |
| Ctrl+B / Ctrl+Shift+B | 해당 밴드의 로테이터를 상대국 방향으로 돌림 / 모든 로테이터 정지 |
| Ctrl+Shift+F | CW, RTTY, SSB에서 무선기 필터를 좁게 / 넓게(10장) |
| Ctrl+Shift+N | SSB 잡음 감소(RNNoise) 켜기 / 끄기; PC에 연결된 헤드폰에서만 들림(9장) |
| Alt+F3 | 입력란의 콜사인을 클러스터에 스팟. 입력란이 비어 있으면 마지막 QSO를, 10분이 안 되었을 때, 그 주파수로 |
| Ctrl+Alt+F3 (AltGr+F3) | 셀프 스팟: 자기 콜사인을 현재 주파수로(금지되어 있음을 프로그램이 아는 곳에서는 확인을 요구함. 나머지 콘테스트에서는 직접 확인하세요) |
| Alt+T | 클러스터에 명령 |
| Alt+N | 진행 중인 QSO에 메모(로그에 남음) |
| Ctrl+Shift+S | 선택한 QSO 또는 마지막 QSO 편집(보낸 일련번호) |
| Alt+R / Alt+S / Alt+Z / Alt+M | Punti(점수) 패널을 앞으로 가져옴(레이트, 요약, 존, 멀티플라이어) |
| Ctrl+R | «Andamento del rate»(레이트 추이) 창(시간당 QSO, 최고 60/10분, 예측, 목표) |
| Ctrl+M | 밴드별·모드별 멀티플라이어 창 |
| Alt+W | 입력 줄 지우기 |
| Alt+U | RUN / S&P |
| Ctrl+Q | CQ의 주파수와 모드로, RUN 상태로 돌아감 |
| Alt+A | RUN에서 입력한 콜사인을 대기에 두고 입력란을 비움. 50 MHz 이상에서 이미 응답한 국이면 마무리할 QSO에 넣음 |
| Alt+D | IAC 그룹 운용에서 **Copia dal log precedente**(이전 로그에서 복사)가 열려 있을 때: 다시 교신할 첫 번째 국이 입력란에 들어감(12장) |
| Alt+O / Alt+P / Alt+X | VHF 모듈의 알림이 화면에 있을 때, 첫 줄에 대해: 이동, 답장, 옮기기, 다시 시도 또는 채팅에 쓰기 / 5분 기다리기(스케드만) / 닫기 |
| Alt+Y / Alt+Shift+Y | 최근 30초 동안 수신한 것을 다시 듣기 / 파일로 저장(9장) |
| Alt+J, Alt+I | 멀티 오퍼레이터: 네트워크의 스테이션과 메시지, 열고 닫기(12장) |
| Alt+G | 멀티 오퍼레이터: 모든 스테이션 또는 하나에 메시지 쓰기 |
| Ctrl+Shift+Z | 로그의 마지막 변경 취소 |
| Ctrl+Z | QTC 세션(WAE 콘테스트): 수신, 다음에 송신, 다음에 닫힘 |
| Alt+Q | WAE의 QTC 창: 수신, 또는 유럽 밖에서 시리즈 보내기 |
| Shift+Alt+Q | CW나 RTTY로 «QTC?»를 요청 |
| Ctrl+K, Alt+K | CW에서는 CW 키보드, RTTY에서는 자유 텍스트 입력란 |
| Ctrl+Up / Ctrl+Down | 중복도 아니고 불확실하지도 않으며 필터로 숨겨지지도 않은 이전 / 다음 스팟(S&P로 전환; 송신 중에는 안 됨) |
| PgUp / PgDn | CW 속도 ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | 로테이터를 상대 스테이션 쪽으로 |
| Alt+Shift+L | 로테이터, 롱 패스 |
| Del(로그에서) | 확인 후 선택한 QSO 삭제 |
| Alt+H | 단축키 창(**Aiuto › Tasti rapidi** = 도움말 › 단축키 에서도) |

**Comandi nel campo nominativo**(콜사인 입력란 명령)(QARTest와 같음: 입력하고 Enter로 확정):

| 명령 | 효과 |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | 모드 변경 |
| BM | 밴드맵 표시/숨기기(= Ctrl+A) |
| RPT / NORPT | 자동 CQ 켜기/끄기: RPT가 켜져 있으면 RUN에서 F1(또는 빈 입력란에서 Enter)이 CQ를 시작하고, 메시지가 끝난 뒤 3 s 쉬고 저절로 반복합니다. 콜사인을 입력하거나, 주파수를 바꾸거나, Esc, 다른 매크로, S&P로 전환, 메시지가 나가지 않을 때, NORPT로 멈춥니다 |
| RPTn | RPT와 같되 간격이 n초(예: RPT5)이며, 설정으로 남습니다 |
| CWABBREV 또는 CWA | CW 일련번호의 약식 숫자, 명령할 때마다 다음 단계로: 없음 → 0 = T → 0 = T와 9 = N |
| NOCWABBREV 또는 NOCWA | CW 일련번호를 숫자로(599는 5NN 그대로) |
| LEADINGZERO 또는 LZ / NOLEADINGZERO 또는 NOLZ | CW 일련번호 앞자리 0 있음/없음(001 / 1) |
| IMPORTCAB | Cabrillo, ADIF 또는 EDI 로그 가져오기 |
| RUN / MULT | 이 PC는 RUN(TX1) 또는 MULT(TX2). PC가 한 대뿐이면 신호가 둘인 부문에서 그 뒤의 QSO에 적용 |
| OPON | 지금 운용자를 바꿈(QSO에 들어가며 WSJT-X의 QSO에도 들어감). 다른 로그를 열면 국의 운용자로 돌아감. IAC에서는 그룹의 운용자를 고르며, 그 사람의 콜사인이 함께 적용됨 |
| CLEARLOG | 확인을 위해 CANCELLA를 입력한 뒤 로그의 모든 QSO와 QTC 삭제. 먼저 로그 옆에 사본을 만듦(최근 5개가 남음): 사본을 만들지 못하면 아무것도 삭제하지 않음. 멀티 오퍼레이터에서는 주 스테이션에서만 |
| SAVELOGX | 드라이브 X의 루트에 로그 사본(Windows만), 예: SAVELOGE. 실패하면 알려 줌 |
| 숫자 | QSY: kHz 단위 주파수(또는 현재 밴드 안의 kHz만) |

| 마우스 | 위치 | 기능 |
|---|---|---|
| 클릭 / 오른쪽 클릭 | 모드 버튼 | 다음 모드(HF에서는 RTTY도) / 모든 모드 |
| 오른쪽 클릭 | F 버튼 | 사용 중인 세트(RUN 또는 S&P)에서 그 키의 매크로 열기 |
| 클릭 | 표시줄의 밴드 | 그 밴드로 QSY |
| 클릭 / Ctrl+클릭 | 앰프 상태 | OPER/STBY / 경보 리셋 |
| 오른쪽 클릭 | 앰프 상태(SPE Expert) | Expert의 패널 |
| 더블 클릭 | 로그 줄 | QSO 편집 |
| 클릭 / 오른쪽 클릭 | «Da finire»(마무리할 QSO)의 국 | 주파수, 모드, 입력란을 되돌림 / 안테나를 돌리거나 그 국을 제거 |
| 클릭 / 오른쪽 클릭 | 아래쪽 막대의 «↺ 30 s» | 최근 30초 다시 듣기 / 파일로 저장 |
| 클릭 | Check partial(파셜 체크)의 콜사인 | 콜사인 입력란으로 |
| 클릭 | 스팟 | QSY, 스팟의 모드, 콜사인, S&P. «UP 2» 스팟을 한 번 더 클릭하면 스플릿이 켜짐 |
| 클릭 | 밴드맵의 «CQ» 표시 | Ctrl+Q처럼 CQ로 돌아감 |
| 클릭 / Shift+클릭 / 오른쪽 클릭 | Testo ricevuto(수신 텍스트) | 콜사인 / 교환 정보 / 문자 ↔ 숫자 |
| Ctrl+클릭 | 수신 텍스트의 콜사인(CW와 RTTY) | 대기에 둠(5장) |
| 오른쪽 클릭 | CW의 수신 텍스트 또는 RTTY에서 단어에서 떨어진 곳 | «텍스트 지우기» 메뉴 |
| 오른쪽 클릭 | 밴드맵 | 마우스 아래의 스팟, 해당 밴드의 스팟 또는 모든 스팟 지우기. «… è di…»(…의 국가는…) |
| 오른쪽 클릭 | 로그의 줄 | QSO 편집 |
| Ctrl+오른쪽 클릭 | 로그의 줄 | 그 QSO의 메뉴: 편집, 계산하지 않음, 삭제, «… è di…»(…의 국가는…), 다시 듣기. 그리고 표시할 줄 수 |
| 오른쪽 클릭 | 로그의 빈 부분 | 표시할 줄 수. 선택한 QSO에 대해: 편집, 계산하지 않음, 삭제, «… è di…»(…의 국가는…), 다시 듣기 |
| −와 + 클릭, 휠 | TUNE 옆의 CW 속도 | ±1 WPM |
| 클릭, 휠 | 워터폴 | 7장과 8장 |

## 17. 규정: 월간 검사와 포함된 콘테스트

### 포함된 콘테스트

정의는 `data/contests/`에 있는 JSON 파일 435개입니다. Cabrillo 코드, 모드, 규칙 상태가 포함된 전체 목록은 `docs/CONTEST.md`에 있습니다. 각 정의는 공식 규정에서 가져왔으며, «da verificare»(확인 필요)로 표시된 것(약 50개)은 대회 전에 규정과 대조해야 합니다. 허용 값 목록(도, 주, 섹션, 카운티…)은 `data/lists/`에 있으며, 같은 폴더에 N1MM의 `.sec` 파일과 QARTest의 `.mlt` 파일을 추가할 수 있습니다.

### 월간 검사

한 달에 한 번, 시작 2분 뒤 방해되지 않게, 프로그램이 규정의 공식 페이지(301개 콘테스트에 주소가 있음)를 내려받아 지난번과 비교합니다. 첫 검사는 시작 상태만 기록합니다.

- **Aiuto › Controlla adesso i regolamenti**(도움말 › 지금 규정 검사): 즉시 검사(몇 분).
- **Aiuto › Regolamenti cambiati…**(도움말 › 바뀐 규정…): 마지막 검사 날짜와 페이지가 바뀐 콘테스트. 줄을 클릭하면 공식 페이지가 열립니다. 규정을 다시 확인하고, 필요하면 점수와 멀티플라이어도 확인하세요.

바뀐 규정이 있으면 아래쪽 막대에 메시지가 표시됩니다.

## 18. 문제 해결과 진단 파일

### 오류

예기치 않은 오류가 나도 프로그램은 닫히지 않습니다: 송신이 멈추고 이유와 함께 **Errore imprevisto**(예기치 않은 오류) 알림이 나타나며, 계속 쓸 수 있습니다.

오류는 프로필의 `diagnosi` 폴더 안 `errori.log`에 기록됩니다(**Aiuto › Apri cartella della diagnosi** = 도움말 › 진단 폴더 열기). 2 MB를 넘으면 파일이 `errori.log.1`이 되고 새 파일이 열립니다.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…**(도움말 › 진단 파일 만들기(개발자에게 보낼 용도)…)는 고른 곳에 zip을 저장하며, 내용은 다음과 같습니다:

- `sistema.txt`: 버전, 운영 체제, 프로세서, AVX2, 오디오, DeepRTTY, DeepCW, 콘테스트, QSO, 데이터베이스, 무선기.
- `errori.log`(와 `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`.
- `impostazioni-senza-password.json`: 비밀번호, 키, 이메일, 사용자, 주소를 뺀 설정.

자동으로 전송되는 것은 없습니다. zip은 원하면 직접 보내세요.

### 상세 기록

**Aiuto › Registro dettagliato › Acceso** (도움말 › 상세 기록 › 켜짐): 프로그램이 하는 일을 시각 및 오류와 함께 `dettaglio.log`(`diagnosi` 폴더)에 씁니다. 기본값은 꺼짐입니다. 켜고 문제를 다시 일으킨 다음 진단 파일을 만드세요. 같은 메뉴에서 항목(무전기, 오디오, 네트워크, 파나어댑터, 콘테스트)을 고르고 기록을 삭제합니다.

**모든 스폿과 밴드맵** 항목은 클러스터의 모든 줄, 이유와 함께 버린 스폿, 이동한 국, SSB? 표시, 클릭을 기록합니다. 줄이 많으므로 필요 없으면 끄세요.

시각은 UTC이며, 가까이 반복되는 같은 줄은 횟수만 셉니다. 5 MB 파일이 최대 4개 남습니다. 비밀번호, 키, 이메일은 지워지고 로케이터는 6자로 줄어듭니다. 호출부호와 송신한 메시지는 남습니다.

프로그램이 열리지 않으면 `--verboso`로 시작하세요. 그때 한 번만, 첫 순간부터 모든 것을 기록합니다. VHF 모듈은 `dettaglio-vhf.log`에 씁니다.

### 자주 생기는 문제

| 문제 | 해결 방법 |
|---|---|
| «il PTT non è pronto»(PTT가 준비되지 않았습니다) | PTT 포트가 없거나 무선기가 응답하지 않음: 케이블과 Impostazioni › Radio(설정 › 무선기)의 **PTT**를 확인. 다음 메시지 때 프로그램이 다시 시도함 |
| «Hamlib non trovata»(Hamlib을 찾을 수 없음) | Windows: Hamlib은 패키지에 포함. Linux: `libhamlib4` 설치. macOS: Homebrew로 Hamlib 설치. 또는 **Cartella di Hamlib**(Hamlib 폴더)를 지정 |
| «La porta del CAT è aperta da Hamlib»(CAT 포트를 Hamlib이 열고 있음) | 같은 포트에서 DTR/RTS를 쓰려면 **Porta condivisa (ponte interno)**(공유 포트(내부 브리지))를 켬 |
| «CAT perso»(CAT 끊김), 주파수가 빨간색 | 무선기가 응답하지 않음: 케이블, 전원, 포트를 확인. 로그는 계속됨. 첫 QSO에서 밴드를 확인(10장) |
| «PTT non rilasciato: controlla la radio»(PTT가 풀리지 않음: 무선기를 확인하세요) | 무선기가 아직 송신 중인지 보고, 필요하면 끄십시오. Esc로 다시 시도. USB 케이블에 들어온 고주파 때문인 경우가 많음(10장) |
| Linux에서 시리얼 포트가 열리지 않음 | 사용자를 `dialout` 그룹에 추가 |
| FSK RTTY가 송신되지 않음 | FSK 포트와 라인을 확인하거나 AFSK를 선택 |
| «WSJT-X non collegato»(WSJT-X 연결 안 됨) | 다른 프로그램이 포트 2237을 쓰고 있음: 멀티캐스트 주소 224.0.0.1 사용 |
| CW 디코더를 쓸 수 없음 | 오디오 입력이 사용 중일 수 있음: 프로그램이 5번 다시 시도함. 오디오 **Ingresso**(입력)를 확인 |
| 검은 창, 깜박임, 멈춤 | Radio, keyer e audio(무선기, 키어, 오디오)에서 **Disegno software**(소프트웨어 렌더링). 또는 `--render=software`로 실행(OpenGL은 `--render=wgl`) |
| 디코더 C로 PC가 느림 | AVX2가 없고 프로세서가 1~2개인 PC에서는 경량 모드가 자동으로 켜짐. 환경 변수 `YA_DEEPRTTY=low`로 강제, `full`로 해제 |
| «Nessuna banca dati»(데이터베이스 없음) | Master.dta, MASTER.SCP 또는 콜 히스토리를 `dati` 폴더에 복사하거나 메뉴에서 MASTER.SCP 내려받기 |
| «Cluster non collegato»(클러스터 연결 안 됨) | 노드를 고르고 **Connetti all'avvio**(시작 시 연결)를 켬. Stazione(스테이션)에 콜사인이 있어야 함 |

### 무선기 없이 시험하기

환경 변수 `YA_RTTY_WAV`와 `YA_CW_WAV`에 WAV 파일 경로를 지정하면, 그 파일이 무선기 오디오 역할을 하며 실시간으로 반복 재생됩니다. 무선기 없이 RTTY와 CW 디코더를 시험할 때 씁니다.

## 19. 라이선스와 크레딧

YA-CONTEST는 자유 소프트웨어입니다: GNU General Public License v3.0 또는 그 이후 버전(파일 `LICENSE`). 어떠한 보증도 없습니다. 저자: IC8TEM.

| 항목 | 크레딧 |
|---|---|
| RTTY 엔진 | OK2ZAW의 IonoTTY(GPL-3) |
| 디코더 C | e04의 DeepRTTY, IonoSpotter와 같은 방식으로 실행 |
| CW 디코더와 워터폴 | IZ0JNY의 CWKey(GPL-3), IC8TEM 공동 개발. 색상표는 IC8TEM의 IP-TRX-CTRL에서 |
| DeepCW | e04의 신경망(deepcw-engine, MIT), IZ0JNY의 C# 포팅, ONNX Runtime(MIT, Microsoft) 사용 |
| CAT와 로테이터 | Hamlib(LGPL-2.1) |
| 로테이터와 CALL3 | IC8TEM의 YA-ROT에서 가져온 아이디어와 드라이버 |
| Icom 네트워크 | wfview(GPL-3)에서 포팅. wfview는 kappanhang(HA2NON, ES1AKOS, W6EL) 기반 |
| Kenwood와 Yaesu 스코프 | Kenwood 명령 설명서; 형식(데이터만)은 wfview와 N0RC의 n1mm-scope-bridge(GPL-3), MM5AGM의 Yaesu_ACC_Spectrum(GPL-3), open890 및 G4IVV의 ts890-n1mm-spectrum(MIT)에서 가져옴 |
| IP-TRX-CTRL 원격 국 | 프로토콜, 암호화, 페어링, 코덱, Icom 스코프를 IC8TEM의 IP-TRX-CTRL에서 가져옴(AGPL-3.0, 저자가 YA-CONTEST에서 GPL-3.0으로 재사용) |
| Opus | Concentus(BSD-3-Clause, Logan Stromberg), Xiph.Org 등의 libopus 기반 |
| Italab | IC8TEM의 PC Controller 1K에서 |
| 감사의 말 | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| 오디오 | miniaudio |
| SSB 잡음 감소 | RNNoise 0.1.1, Jean-Marc Valin, Xiph.Org, Mozilla(BSD-3-Clause, 파일 `RNNOISE-BSD.txt`) |
| 엔티티 | AD1C의 cty.dat(country-files.com) |
| CQ 및 ITU 존 | HB9HIL/hamradio-zones-geojson(MIT) |
| 통계 지도 | 해안선과 국경은 Natural Earth(퍼블릭 도메인); 지도 스타일과 콜 에어리어는 IC8TEM의 YA-PROP(GPL-3), 지역은 Tim Makins EI8IC의 사이트에서 따옴 |
| QLog로 보내기 | 데이터베이스와 UDP 메시지 형식은 OK1MLG의 QLog 코드에서 도출(GPL-3) |
| 인터페이스 | Avalonia(MIT). 글꼴 Inter와 Roboto Mono(SIL Open Font License) |
| RTTY 아이디어 | MMTTY(AFC, ATC, 워터폴), G3YYD의 2Tone(레이즈드 코사인, 한쪽 톤 뮤트, Repeat Match) |
| 음성 메시지 | WavPTT 방식 |
| VHF 모듈 | ON4KST 채팅과 aircraft scatter는 NBMODES-IC8TEM에서(GPL-3, IC8TEM); ON4KST 프로토콜 형식은 DO5AMF의 KST4Contest에서(GPL-3); AirScout의 UDP 형식은 DL2ALF; 채팅 이름에서 밴드를 읽는 아이디어와 예시는 DL2ALF와 DL8AAU의 wtKST에서(GPL-3); 지형 Copernicus DEM(DLR, Airbus, EU/ESA) |
| 참고한 프로그램 | QARTest(IK3QAR), N1MM Logger+, CT(K1EA) |
| 콘테스트 규칙 | 주최 측 공식 규정에서 |

**Aiuto › Informazioni e crediti**(도움말 › 정보와 크레딧)는 프로그램 안에서 버전과 크레딧을 보여 줍니다.

## 20. VHF 모듈: ON4KST 채팅과 aircraft scatter

VHF 모듈은 두 번째 프로그램 **YA-CONTEST-VHF**로, VHF/UHF 콘테스트 중 두 번째 화면에서 쓰기 위한 것입니다. YA-CONTEST와 함께 설치되지만(시작 메뉴: «YA-CONTEST VHF»), YA-CONTEST가 이미 실행 중일 때만 시작됩니다. 그렇지 않으면 경고를 내고 닫힙니다. 한 번에 하나만 열립니다: 다시 열면 이미 열려 있다는 알림이 나옵니다. 이렇게 해서 주 프로그램을 가볍게 유지합니다. 이 스테이션의 밴드 중 하나를 쓰는 VHF 콘테스트에서는 키보드 포커스를 가져가지 않고 저절로 열리며, 프로그램과 함께 닫힙니다. HF 밴드도 있는 콘테스트에서는 무선기가 그중 50 MHz 이상인 밴드로 갈 때만 열립니다. 직접 닫으면 콘테스트를 바꿀 때까지 다시 나타나지 않습니다. **Visualizza › Apri il modulo VHF**(보기 › VHF 모듈 열기)에서도 열 수 있습니다. **Impostazioni › Modulo VHF da solo nei contest VHF**(설정 › VHF 콘테스트에서 VHF 모듈 자동 열기)에서 끕니다.

> ℹ 참고: 두 프로그램의 연결은 로컬입니다(127.0.0.1, 포트 12071). **Impostazioni › Rete… › Collegamento modulo VHF**(설정 › 네트워크… › VHF 모듈 연결)에서 켭니다(기본으로 켜짐).

### YA-CONTEST에서 가져오는 것

- 내 콜사인과 로케이터, 콘테스트와 그 밴드;
- 로그: 이미 교신한 국과 그 밴드;
- 무선기의 밴드;
- 입력란에 쓰고 있는 콜사인: 채팅에 있으면 그 국이 선택국이 됩니다.

모듈에서 선택한 콜사인을 YA-CONTEST로 보낼 수 있고(**Metti nel campo**(입력란에 넣기), 또는 사용자 더블 클릭) 로테이터를 그쪽으로 돌릴 수 있습니다(**Gira il rotore**(로테이터 돌리기)). 스케드에서는 주파수와 모드도 보낼 수 있습니다(아래 **Sked** 참조). 로케이터는 확인이 필요한 제안 값으로 들어갑니다. 입력란에 완성되었지만 기록하지 않은 QSO가 있으면 첫 번째 명령에서 알리고 두 번째에서 실행합니다. 송신 중에는 명령을 실행하지 않습니다.

### VHF 모듈의 설정 마법사

**Impostazioni…**(설정…) 옆의 **Procedura guidata**(설정 마법사)는 모듈을 한 페이지씩 설정합니다: 연결, 채팅, 알림, 항공기, 안테나, 청취 순회, 지형과 트로포, 팬어댑터, 선택 기능. 콘테스트의 밴드와 연결된 장비에 필요한 페이지만 나오며, **Mostra tutto**(모두 표시)를 누르면 모두 나옵니다.

- **Avanti**(다음)는 페이지를 확인하고 저장합니다. **Salta**(건너뛰기)는 원래대로 둡니다.
- **Finisci dopo**(나중에 끝내기)(또는 Esc)는 나가면서 확인한 것을 유지합니다. **Annulla**(취소)는 모두 원래대로 되돌립니다.
- **Prova la chat**(채팅 시험)과 **Prova le fonti**(출처 시험)는 클릭해야만 시작합니다.
- 처음에는 위쪽의 한 줄이 마법사를 제안하며, 콘테스트 중에는 절대 나오지 않습니다: **Comincia**(시작)는 마법사를 열고, **Togli questa riga**(이 줄 제거)는 그 줄을 영구히 없앱니다.

### ON4KST 채팅

on4kst.org 계정(콜사인과 비밀번호)이 필요합니다. 모듈의 **Procedura guidata**(설정 마법사)나 **Impostazioni…**(설정…)에 입력하세요. 비밀번호는 암호화 없이 전송되므로 채팅 전용 비밀번호를 쓰세요. 방은 밴드에 따라 자동으로 고르거나(50/70 MHz, 144/432 MHz, 마이크로파…) 직접 고르며, 상태 표시줄에 언제나 적혀 있습니다. 밴드를 바꾸어 다른 방이 필요하면 **Passa a …**(…(으)로 옮기기)가 나타납니다: 눌러야만 바뀝니다.

- 왼쪽은 메시지: 나에게 온 것은 주황, 선택국의 것은 노랑, 내 것은 회색.
- 오른쪽은 사용자 목록: 로케이터, IARU 거리(km), 방위, 다음 aircraft scatter 창(✈), 이미 교신한 밴드. 현재 밴드에서 아직 교신하지 않은 국은 **초록**, 교신한 국은 **회색**, 자리에 없는 국은 기울임꼴. **Nascondi già collegati**(교신한 국 숨기기)로 목록에서 뺍니다. 이름에 밴드를 적는 사람이 많습니다(«Ronny 2m-9cm», «23/13/6/3», «SWL»). 모듈은 이를 «+» 뒤에 보여 주고, 다른 밴드만 적은 사람은 **하늘색**으로 표시합니다. 목록 위에서 정렬 순서(콜사인, 방위각, 거리), 최대 거리(km), **Nascondi assenti**(부재자 숨기기), **Solo questa banda**(이 밴드만)를 고릅니다. 밴드를 적지 않은 사람은 항상 목록에 남습니다.
- **Enter**로 메시지를 보냅니다. **Diretto a …**(…에게 직접)를 켜면 그 옆에 적힌 국에게만 가는 «/cq NOMINATIVO …»(/cq 콜사인 …)가 됩니다. 그 콜사인은 국을 골라서 직접 바꿉니다. 쓰는 동안에는 저절로 바뀌지 않으며, YA-CONTEST의 입력란에 다른 콜사인을 넣어도 마찬가지입니다.
- **준비된 메시지 버튼**(지금 스케드, 내가 호출, 기다려 주세요, 감사합니다…)은 줄에 텍스트를 적습니다: 다시 읽고 직접 보냅니다. **Impostazioni…**(설정…)에서 한 줄에 하나씩 «scritta | testo»(이름 | 텍스트) 형식으로 바꾸며 최대 12개입니다. 텍스트에는 `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}`, `{TIME+10}`을 쓸 수 있습니다. 목록이 비어 있으면 버튼이 없습니다.
- 콘테스트 중에 메시지에 QSO 정보(번호가 있는 리포트 또는 로케이터)가 들어 있으면 알림이 나옵니다. 많은 규정이 이를 채팅으로 주고받는 것을 금지하기 때문입니다. 보내려면 Enter를 한 번 더 눌러야 합니다.
- 지난 메시지를 읽는 중이면 목록이 움직이지 않습니다: **↓ N nuovi**(↓ 새 메시지 N개)를 누르면 맨 아래로 갑니다.
- 누가 나에게 쓰거나 채팅이 끊기면 YA-CONTEST에도 노란 띠가 나타납니다: **Rispondi**(답장)(Alt+O)가 답장을 준비합니다. 입력 칸에 다른 국에 보낼 메시지가 이미 있으면 그대로 남고 모듈이 이를 알려 줍니다: 보내거나 지운 다음 답장하십시오.

> ⚠ 주의: 모듈은 스스로 채팅에 쓰지 않습니다: 모든 메시지는 사용자가 보냅니다.

### Sked

사용자 목록 아래에 **Sked** 패널이 있습니다. 모듈은 나와 다른 국 사이의 메시지(직접 메시지, 또는 내 콜사인이 들어간 공개 메시지)를 읽고, 주파수와 시각이 있는 스케드 제안을 인식합니다. 예: «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». 스케드의 말(제안, 확인, «QSO 감사», 취소, «5분 뒤», «지금»)을 영어, 이탈리아어, 독일어(스위스, 오스트리아, 룩셈부르크 것도), 프랑스어(벨기에 것도), 네덜란드어/플라망어, 덴마크어, 스웨덴어, 노르웨이어, 아이슬란드어, 핀란드어, 에스토니아어, 라트비아어, 리투아니아어, 폴란드어, 체코어, 슬로바키아어, 슬로베니아어, 크로아티아어, 세르비아어, 보스니아어, 몬테네그로어, 마케도니아어, 불가리아어, 러시아어, 우크라이나어, 벨라루스어, 루마니아어, 헝가리어, 알바니아어, 그리스어, 튀르키예어, 스페인어, 카탈루냐어, 갈리시아어, 바스크어, 포르투갈어, 몰타어, 아일랜드어, 웨일스어, 조지아어, 아르메니아어(라틴 문자로, 또 악센트 없이 쓴 것도)로 이해합니다. 각 스케드마다 UTC 시각, 콜사인, 로케이터(메시지 또는 사용자 목록에서), 주파수, 밴드, 모드, 상태가 표시됩니다.

| 상태 | 조건 |
|---|---|
| proposto(제안됨) | 두 국 중 하나가 주파수와 시각을 제안함 |
| confermato(확인됨) | «ok», «cfm», «rr», «va bene»… 등이 들어옴(제안과 같은 메시지 안에서도) |
| fatto(완료) | 그 국과 그 밴드의 QSO가 YA-CONTEST 로그에 있거나, 채팅에 «tnx qso»가 들어옴 |
| scaduto(만료) | 정한 시각부터 QSO 없이 15분이 지남 |
| annullato(취소됨) | 두 국 중 하나가 채팅에서 포기함 |

- 3분 전(**Impostazioni…**(설정…)에서 바꿈)과 정각에 노란 띠가 여기와 YA-CONTEST에 나타나 응답할 때까지 남습니다: **Vai**(이동)(Alt+O), **Aspetta**(기다리기) 2, 5(Alt+P) 또는 10분, 또는 ✕(Alt+X). 스케드 줄은 **주황색**이 되고, 시각이 되면 2분 동안 **보라색**이 됩니다. **Suono**(소리)를 켜면 시스템 경고음도 들립니다.
- 확인된 스케드와 다른 국의 제안은 알려 주지만, 응답이 없는 내 초대는 알리지 않습니다: 그런 것은 노란색으로 남고 정한 시각 5분 뒤에 없어집니다.
- 두 스케드의 간격이 5분이 안 되거나, 5분이 지나도 QSO가 없을 때도 알림이 나옵니다: **Sposta …**(… 옮기기)와 **Riprova…**(다시 시도…)가 메시지를 준비하며, 보내는 것은 직접 합니다.
- **Vai**(이동)(또는 줄을 더블 클릭, 또는 Enter): YA-CONTEST가 스케드 주파수(실제 주파수: 트랜스버터는 프로그램이 처리)로 가서 모드를 맞추고, 콜사인과 로케이터를 입력란에 넣으며, **Gira il rotore**(로테이터 돌리기)가 켜져 있고 로테이터가 설정되어 있으면 안테나를 그 국 쪽으로 돌립니다. Vai를 **Shift+클릭**하면(또는 오른쪽 버튼 메뉴 항목) 롱 패스로 돌립니다. 송신 중에는 **Vai**(이동)가 아무것도 하지 않고 알림이 남습니다.
- **Nuovo…**(새로 만들기…), **Modifica…**(편집…), **Elimina**(삭제)(또는 Del 키)는 음성, 전화, 다른 채팅으로 정한 스케드용입니다. 오른쪽 버튼으로 상태를 바꿀 수도 있습니다.
- 스케드는 세션별로 프로필의 `sked` 폴더에 저장됩니다: 같은 로그를 다시 열면 목록이 돌아옵니다.

> ℹ 참고: 인식은 신중하게 합니다: 콘테스트 밴드 안의 주파수가 없거나, 시각이나 스케드 단어(sked, QRV, pse, try, ok…)가 없는 메시지로는 아무것도 만들지 않습니다. 스케드가 빠졌으면 **Nuovo…**(새로 만들기…)로 추가하세요.

### Aircraft scatter

국을 선택하면 모듈은 앞으로 15분 동안 두 국의 전파 수평선 위를, 경로 가까이(폭 25 km의 회랑)로 지나갈 항공기를 찾습니다. 각 항공기마다 시작, 지속 시간, 편명, 비행 고도, 경로로부터의 거리, 나와 DX에서 본 앙각을 보여 줍니다. 지금 열려 있는 창은 보라, 3분 안에 열리는 창은 빨강입니다. **Testo AS in chat**(AS 텍스트를 채팅으로)은 2분에서 15분 사이에 가장 강한 반사가 일어나는 시각을 담은 메시지를 준비합니다. 다시 읽고 보내세요. **Da proporre**(제안) 줄은 어느 항공기를 몇 시에 쓸지 알려 줍니다.

**반사 알림.** 고른 국 쪽의 가장 강한 반사 1분 전에 소리 없이 알림이 나타납니다: **Scrivi in chat…**(채팅에 쓰기…)(Alt+O)가 메시지를 준비합니다. 안테나와 무선기는 움직이지 않습니다. **Impostazioni…**(설정…)의 **Avvisi**(경고) 섹션에서 끕니다.

**Zona forte**는 항공기가 두 국을 잇는 선에 아주 가까이 지나가는 시간(초)입니다. 그곳에서는 반사가 훨씬 강합니다. 650 km 경로의 중간에서 144 MHz는 한쪽 약 5 km, 432 MHz는 1.7 km입니다. 설정에서 켜는 **Riflessi laterali (beta)**는 산이 직선 경로를 막을 때 유용하며, 두 국 모두에게 보이는 선 밖의 항공기를 나열합니다. 두 사람 모두 상대국이 아니라 항공기를 향해야 하며, 행을 클릭하면 내 안테나가 돌아갑니다. 아직 측정값이 없어 손실은 낙관적인 추정과 신중한 추정 두 가지로 표시됩니다. 산은 Copernicus 지형이 있을 때만 고려됩니다. AirScout가 활성 상태이면 목록이 나타나지 않습니다.

**Rain scatter와 FM.** 마이크로파에서 신호가 비에 반사되면 SSB 음성이 뭉개져 들리는 일이 많습니다: 보통 FM이 더 알아듣기 쉽습니다. IARU 제1지역 규정은 CW, SSB, FM을 허용합니다. 다른 콘테스트는 FM을 일부 밴드로 제한하며, 프로그램은 허용되지 않는 곳에서만 경고합니다(Contest Romagna에서는 10 GHz 이상에서 허용). 반사된 신호의 리포트는 «s»로 끝낼 수 있습니다. 예: 59s. 오로라를 거쳐 오면 «a»를 씁니다.

항공기 데이터의 출처, 이 순서로 시도합니다:

| 출처 | 필요한 것 |
|---|---|
| VRS 서버(Virtual Radar Server) | 주소, 사용자, 비밀번호. **Importa il file .feed di AirScout**(AirScout .feed 파일 가져오기)로 AirScout에서 이미 쓰는 파일에서 읽어 옵니다 |
| airplanes.live | API 키(현재는 유료 요금제) |
| adsb.fi | 필요 없음: 공개 데이터, 개인 용도만 |
| OpenSky | 계정의 client_id와 client_secret. 요청은 하루 크레딧을 소모합니다 |

인증 정보는 이 컴퓨터의 프로필에 있는 파일 `modulo-vhf.json`에 남습니다: 로그나 진단 파일에는 들어가지 않습니다.

### AirScout

DL2ALF의 AirScout를 쓴다면 AirScout 옵션에서 그 서버를 켜세요(UDP, 포트 9872): 모듈은 선택국까지의 경로를 AirScout에 묻고, 가까운 항공기를 그 «잠재력»(100 = 지금 쓸 만함, 50 = 쓸 만해질 수 있음)과 함께 보여 줍니다. **Mostra in AirScout**(AirScout에서 보기)는 그 지도에 경로를 엽니다. AirScout가 30초 동안 응답하지 않으면 모듈은 내부 계산을 씁니다.

### 지형(Copernicus)

AirScout가 없어도 모듈은 Copernicus 디지털 모델(GLO-90, 약 90 m; 요청 시 GLO-30)로 나와 DX에서 항공기까지 지형 너머의 가시선을 확인할 수 있습니다. 타일은 **Scarica il terreno Copernicus**(Copernicus 지형 내려받기)를 켰을 때만, 경로를 따라서만 내려받으며, 프로필의 `dem` 폴더에 남습니다. 메모리에서 지형은 최대 300 MB를 차지합니다. **Impostazioni…**(설정…)의 **Terreno sul disco**(디스크의 지형) 항목에서 차지하는 공간을 볼 수 있고 **Svuota**(비우기)로 지웁니다(첫 클릭은 확인을 요청함). 필요한 구역은 다시 내려받습니다. 내 안테나 높이는 **Procedura guidata**(설정 마법사)나 **Impostazioni…**(설정…)에 적으며, 설정에는 k 계수(기본 4/3)도 있습니다.

> ℹ 참고: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF 도구: Tropo, 빔 안, 멀티밴드, MS / EME

아래쪽 **Aircraft scatter** 탭 옆에 콘테스트를 돕는 탭이 다섯 개 있습니다. 설정은 모듈의 **Impostazioni…**(설정…) 맨 아래 «Strumenti VHF»(VHF 도구) 부분에 있습니다. 첫 번째 **안테나 지향**은 안테나를 어디로 돌리면 좋은지 알려 줍니다: 각 방향에서 아직 교신할 국의 km를 합산하고(ON4KST 채팅, 클러스터, 앞으로 10분의 스케드, 그리고 낮은 비중으로 로케이터 데이터베이스), 최근에 들은 방향의 순위를 낮춥니다. **회전**을 누르거나 방위도를 클릭하면 안테나가 그쪽으로 향합니다. **청취 순회**는 적어 둔 시간에 따라 방향을 차례로 옮기거나(방위각/초, 예: `325/60, 0/60`), **가장 좋은 방향에서** 또는 **국이 많은 서브그리드에서**로 가져온 시간을 씁니다: 송신 중이거나 입력란에 콜사인이 있으면 기다리고, 다른 방법으로 안테나를 돌리면 일시 정지합니다. 금지 구간에 들어가는 단계는 건너뜁니다. CQ를 내는 동안에는 쉬는 사이에도 안테나가 저절로 움직이지 않으며, 순회는 마지막 CQ 1분 뒤에 다시 시작합니다. **Gira anche mentre chiamo CQ, ogni N CQ**(CQ를 내는 동안에도 돌리기, CQ N회마다)(기본으로 꺼짐, N = 3)를 켜면 방향마다 CQ를 N회 내고, 마지막 CQ 뒤의 쉬는 시간 내내 들은 다음 돌립니다. 자동 CQ는 안테나가 도착할 때까지, 최대 1분 30초 기다립니다. F1을 직접 누르면 CQ가 바로 나갑니다. 단계마다 옆에 그 방향의 도시와 국이 많은 6자 서브그리드가 표시됩니다(예: «Roma JN61FU 23, JN61GV 23»). IARU 로봇 데이터베이스(iaru.oevsv.at)에서 내 위치 750 km 이내를 센 것이며, 거리는 **서브그리드 범위(km)**에서 바꿉니다. **모든 서브그리드**를 누르면 모든 나라를 그리드별로 정리한 전체 목록이 열리고, 클릭하면 안테나가 그쪽으로 돕니다. 아래에는 **±1, ±2, ±5, ±10**도 단계, 양방향 **자유 회전**과 **STOP**이 있습니다. **트로포 예보 반영**을 켜면 트로포가 열린 방향의 200 km 넘는 국에 더 큰 비중을 둡니다. 144 MHz 이상에서 적용되고, 50 및 70 MHz는 해당 확인란을 선택해야 하며, HF에서는 꺼져 있습니다. 로테이터가 없으면 직접 돌리라는 알림으로 남습니다.

**Tropo** — 앞으로 72시간의 대류권 전파 예측으로, IC8TEM의 **LIVETROPOVHF** 엔진(GPL-3.0, github.com/ic8tem/LIVETROPOVHF)으로 계산합니다: William Hepburn(dxinfocentre.com)과 F5LEN(tropo.f5len.org)의 tropo 지수 지도를 색 단위로 읽어, 내 로케이터에서 주요 국가(I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, 북아프리카…)로 향하는 대권을 따라 표본을 뽑습니다. **새로 고침** 옆의 칸에서 소스를 고릅니다: 두 지도 모두 또는 하나, 또는 기본값인 **자체 (GFS)**: 모듈이 GFS 모델(NOAA) 프로필로 계산하는 LIVETROPOVHF의 «자체» 예보입니다. 내 4자 그리드 주변 약 1000 km를 3일 동안 3시간 간격으로, 같은 0~10 지수로, 144 MHz에 대해 계산합니다. 내려받기가 켜져 있으면 모델의 새 실행마다(하루 네 번) 약 1.5 MB를 1분 30초쯤 걸려 내려받습니다. NOAA가 응답하지 않으면 Open-Meteo를 시도합니다. 지면 가까이의 얇은 덕트는 놓칠 수 있습니다.

- 표는 방향마다 한 행(방위각과 거리), 6시간마다 한 열입니다. 숫자는 경로의 평균 지수이며 Hepburn 범례의 색으로 표시됩니다. «Fino a»(까지)는 평균이 3 이상을 유지하는 거리입니다.
- 왼쪽의 로즈는 **Ora**(시각)에서 고른 시각의 같은 방향들을 보여 줍니다: 색칠된 선은 덕트가 열려 있는 곳까지 뻗습니다.
- 위쪽에는 예상되는 최고의 오픈을, 안테나를 돌릴 방위각과 시도할 밴드(지수 2–4: 144; 4–6: 432도; 6–8: 1296도; 8 이상: 덕트, 마이크로파도)와 함께 보여 줍니다. 밴드는 콘테스트의 밴드로 한정됩니다.
- 행(또는 선)을 클릭: 자세한 내용과 그 방향으로 **Gira il rotore**(로테이터 돌리기).
- 지도는 LIVETROPOVHF와 같은 방식(같은 페이지, 같은 파일, 6시간마다)으로 내려받아 프로필의 `tropo` 폴더에 보관합니다: 6시간 안에 모듈을 다시 열면 다시 받지 않습니다. 중간에 회선이 끊기면 받지 못한 시각에는 이전 지도가 남고 한 시간 뒤에 다시 시도합니다. 설치된 **LIVETROPOVHF**의 폴더를 지정하고 거기에 최근 지도(`Dati` 폴더)가 있으면, 모듈은 아무것도 내려받지 않고 그것을 씁니다. **Apri LIVETROPOVHF**(LIVETROPOVHF 열기)는 전체 지도와 실시간 스폿을 위해 그 프로그램을 실행합니다.

모듈 위쪽의 **Mappa tropo**(트로포 지도) 버튼은 YA-CONTEST가 GFS 기상 모델의 데이터로 계산한 예보를 보여 주는 창을 엽니다. 색은 약함에서 매우 강함까지입니다: 화살표로 앞으로 24시간을 보고, 위쪽 버튼으로 밴드를 바꿉니다. 이 창은 QSO 입력란에서 키보드 포커스를 가져가지 않으며 원하는 곳에 둘 수 있습니다.

열리자마자 모듈이 스스로 덕트, 즉 신호를 멀리 나르는 공기층을 찾습니다. 어떤 나라로 향하는 초록색 선은 덕트 가능성 높음, 주황색은 가능성 있음, 보라색 점선은 데이터 부족, 가는 회색은 덕트 없음입니다. 초록색이나 주황색 점선은 덕트가 더 늦게, 나라 아래에 적힌 시각에 온다는 뜻입니다. 나라를 클릭하면 아래쪽에서 덕트가 어느 높이 사이에 있는지, 내 안테나가 그 안에 있는지, 몇 시(UTC)에 어느 밴드에서 열리는지 볼 수 있습니다. **Gira a…**(…로 회전)는 안테나를 돌립니다. 안테나가 저절로 움직이는 일은 없습니다.

처음에는 데이터를 내려받는 데 2분쯤 걸리며 취소할 수 있습니다. 그 뒤로는 최대 6시간마다 한 번입니다. **Impostazioni…**(설정…)의 «Strumenti VHF»(VHF 도구) 부분에서 버튼, 자동 찾기, 내려받기를 끄고 지면 높이를 적습니다: 비워 두면 이미 내려받은 지형의 높이를 쓰고, 그것도 없으면 모델의 높이를 쓰는데, 해안과 산 가까이에서는 실제와 크게 다를 수 있습니다. 격자 칸은 약 100 km입니다: 예보는 어디를 시도할지 알려 줄 뿐 교신을 보장하지 않습니다.

> ℹ 참고: 지수는 모델에 의한 예측입니다: 항상 비컨과 클러스터의 스폿으로 확인하십시오.

**빔 안** — 지금 안테나 로브 안에 있는 국. 방위각은 YA-CONTEST의 로테이터에서 받습니다(**Segui il rotore**(로테이터 따라가기)로). 로테이터가 없으면 손으로 고릅니다. 밴드별 빔 폭은 **Impostazioni…**(설정…)에서 정합니다(기본 144에서 30°, 432에서 20°, 1296에서 12°). 모듈이 열려 있는 동안에는 YA-CONTEST의 «빔 밖» 알림에도 이 폭을 씁니다.

- 출처: ON4KST 채팅 사용자(굵게), 로케이터가 있는 50 MHz 이상의 클러스터 스폿(코멘트 또는 데이터베이스에서), 로케이터 데이터베이스(MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, YA-CONTEST와 같은 폴더에서).
- 현재 밴드에서 이미 교신한 국은 회색, 새 그리드는 주황색에 ★; 아래에는 그 방향의 새 그리드 목록. 정렬은 점수순(새것 먼저) 또는 거리순.
- 행을 클릭하면 콜사인과 로케이터가 YA-CONTEST의 입력란에 들어갑니다.

**멀티밴드** — QSO마다 그 국과의 콘테스트 상위 밴드가 나타납니다: 이미 했는지 아직인지, 어디서 활동 중으로 나오는지(지금의 ON4KST 채팅, EME/GHz 데이터베이스, 로그 폴더의 이전 콘테스트 로그), 그리고 점수(IARU km). 밴드를 클릭하면 메시지를 준비합니다(기본 «QSY 432.200?», 수정 가능). **Invia in chat e crea gli sked**(채팅으로 보내고 스케드 만들기)는 ON4KST 채팅에서 개인 메시지로 보내고, 아직 안 한 밴드마다 Sked 목록에 항목을 하나씩 추가합니다(첫 번째는 3분 뒤, 그 뒤 3분마다). **Solo sked**(스케드만)는 채팅에 쓰지 않습니다. 그 국이 채팅 이름에 적은 밴드에는 «dichiarata in chat»(채팅에 표시됨)이라고 표시됩니다.

**MS / EME** — 상대국의 로케이터를 적습니다(또는 채팅에서 국을 고릅니다).

- 왼쪽에는 주요 유성우의 다음 극대(사분의자리, 거문고자리, 물병자리 에타, 주간 양자리와 페르세우스자리 제타, 남쪽 물병자리 델타, 페르세우스자리, 용자리, 오리온자리, 사자자리, 쌍둥이자리, 작은곰자리)가 나옵니다. 날짜는 해마다 태양 황경으로 계산하고 ZHR은 IMO(International Meteor Organization)의 달력에서 가져옵니다. 유성우를 클릭하면 선택됩니다.
- 가운데에는 시간마다 교신 경로의 중간점에서 본 복사점의 위치와 성과 추정(가장 좋은 시간은 노랑)이 나옵니다: 복사점은 지평선 위에 있어야 하며, 중간 높이에서 경로의 옆에 있을수록 좋습니다. «측면»은 안테나를 몇 도 어느 쪽으로 옮길지 알려 줍니다.
- 오른쪽에는 달(나와 상대국에서 본 방위각과 고도)과 앞으로 48시간의 EME 창, 즉 두 국 모두에서 달이 최소 고도(기본 5°)보다 위에 있는 시간이 나옵니다. 달의 위치는 LIVETROPOVHF에서 가져옵니다(정밀도 약 0.3°). 위쪽에는 내 에코의 도플러와 상대국과의 도플러, 그리고 YA-CONTEST의 로테이터가 달을 따라가게 하는 **달 추적**도 있습니다(10장 «로테이터»).

### VHF 모듈의 팬어댑터

**Panadapter** 탭(아래, **Aircraft scatter** 옆)은 YA-CONTEST와 같은 팬어댑터 — 스펙트럼, 워터폴, 확대, 고정 눈금, 색, 클러스터·ON4KST 채팅(보라)·스키머의 라벨 — 를 채팅과 함께 두 번째 화면에 보여 줍니다. **Stacca in una finestra**(창으로 분리)는 별도 창으로 옮기고, 그 창을 닫으면 탭으로 돌아옵니다.

- **SDR은 한 번에 한 프로그램만 씁니다.** **Apri il panadapter**(팬어댑터 열기)는 YA-CONTEST에 SDR을 요청합니다: 그쪽의 팬어댑터(와 SDR에서의 CW 수신)가 닫히고 SDR은 모듈에서 열립니다. YA-CONTEST에서 팬어댑터를 다시 열면 모듈은 자기 것을 닫고 SDR은 메인으로 돌아갑니다. 모듈을 닫으면 SDR이 풀립니다. SDR을 늘 메인에 두려면 **Impostazioni › Radio, keyer e audio… › Panadapter**(설정 › 무선기, 키어, 오디오… › 팬어댑터)에서 **Panadapter nel modulo VHF**(VHF 모듈의 팬어댑터) 체크를 해제하십시오: 모듈은 이유와 함께 거절을 받습니다.
- **소스와 설정**(SDRplay, IC-7610, TCI 또는 ExtIO, 이득, 트랜스버터, 무선기의 IF 단자, IC-7610의 시프트와 반전, 스키머의 채널과 임계값)은 YA-CONTEST의 것을 그대로 씁니다: 모듈은 연결할 때 이를 받습니다. 모듈에서는 워터폴 속도, 평균, 색, 눈금, 스폿, 스키머만 고릅니다.
- **클릭은 YA-CONTEST가 실행합니다**: 클릭 = QSY, 오른쪽 클릭 = 스플릿(클릭한 주파수에서 TX; 빨간 선을 오른쪽 클릭 = 스플릿 해제), 라벨 클릭 = 밴드맵처럼 QSY하고 입력란에 콜사인. 메인과 같은 규칙이 적용됩니다: 비컨 구간에서는 송신하지 않고, 송신 중에는 명령을 보내지 않습니다.
- **CW 및 RTTY 스키머**: 모듈이 받는 I/Q로 모듈 안에서 돌며, 각각 따로 상자가 있습니다. 콜사인은 YA-CONTEST의 밴드맵에 들어가고(SKM, 비컨은 호박색) 라벨로 팬어댑터에 돌아옵니다.

**50 MHz 이상의 IC-7610.** IC-7610은 60 MHz까지(HF와 6 m) 수신합니다. 4 m 이상(70, 144, 432 MHz…)에서는 무선기의 트랜스버터(**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**(설정 › 무선기, 키어, 오디오… › 트랜스버터 › 밴드별 표…))가 필요합니다: 그러면 눈금은 실제 주파수(IF + 국부 발진기)를 보여 주고 클릭은 IF로 돌려집니다. 트랜스버터가 없거나 그 국부 발진기로 밴드가 무선기의 수신 범위에 들어오지 않으면, 눈금 대신 «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …»(50 MHz 이상의 IC-7610: 이 밴드에는 트랜스버터가 필요함) 경고와 **Apri le impostazioni…**(설정 열기…) 버튼(YA-CONTEST의 Transverter 탭을 엶)이 나옵니다. 눈금이 정확해질 때까지 스키머는 멈춥니다. 같은 규칙이 YA-CONTEST의 팬어댑터에도 적용됩니다.
