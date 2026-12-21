# YA-CONTEST - 사용 설명서

## 1. YA-CONTEST란

YA-CONTEST("Yet Another CONTEST logger")는 IC8TEM이 만든 HF·VHF 아마추어 무선 콘테스트용 로거입니다. Windows(Windows 7 SP1부터 Windows 11까지), Linux, macOS에서 동작하며 C#, .NET 8, Avalonia로 작성되었습니다. 자유 소프트웨어이며 라이선스는 GNU General Public License v3.0 또는 그 이후 버전입니다.

프로그램은 **창이 하나뿐**이며 화면 크기에 맞춰 조정됩니다. 1024×768 노트북부터 1920×1080 이상의 모니터까지 지원합니다. 창 안에는 로그, 콜사인 입력란과 교환 정보, F1–F12 매크로, 파셜 체크, 점수, 클러스터, 지도, RTTY와 CW 수신 텍스트 및 워터폴, WAE의 QTC 패널이 있습니다.

주요 기능 요약:

| 항목 | 내용 |
|---|---|
| 콘테스트 | `data/contests/`에 303개의 콘테스트 정의(CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, QTC가 있는 WAE, RTTY 콘테스트, IARU 및 ARI VHF, QSO 파티…). N1MM의 UDC 정의도 가져올 수 있음 |
| 점수 | 실시간 계산: 중복, 멀티플라이어, 밴드별 콜사인 상태, 거리와 방위각, 레이트, ODX |
| 입력 | N1MM과 같은 Enter ESM 또는 CT/QARTest 방식, 파셜 체크(Master.dta, MASTER.SCP), N+1, 콜 히스토리, 로케이터, 기록 전 교환 정보 검사 |
| 무선기 | Hamlib을 통한 CAT(내부 브리지가 있는 COM/USB 포트 또는 rigctld), LAN 오디오를 지원하는 Icom 및 Kenwood TS-890/TS-990 네트워크 무선기, PTT, TUNE |
| CW | WinKeyer, DTR/RTS 라인, 오디오 톤 또는 CAT를 통한 CW. 가로 워터폴이 있는 CW 디코더와 DeepCW. CW 키보드 |
| RTTY | IonoTTY 엔진으로 수신(디코더 A, B, C = DeepRTTY), MMTTY 방식의 세로 워터폴, AFC, ATC, 한쪽 톤 뮤트, Repeat Match. AFSK 또는 FSK 송신 |
| SSB | WavPTT처럼 처리하는 WAV 음성 메시지(볼륨, 필터, 컴프레서), 한 글자씩 조합하는 음성, TCI |
| 주변 장치 | 앰프(Italab, ACOM, SPE, Elecraft, PowerGenius XL), 로테이터(Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| 네트워크 | 스키머가 있는 텔넷 클러스터, N1MM 방식 UDP, WSJT-X/JTDX/MSHV, 온라인 점수, Club Log, QRZ.com, 인터록이 있는 멀티 오퍼레이터 |
| 내보내기 | Cabrillo 3, ADIF, EDI(밴드별 파일 1개), CSV, QSL 라벨, 요약. Cabrillo와 ADIF 가져오기 |
| 로그 안전 | 모든 QSO를 즉시 디스크에 기록, 실행 취소, 폴더로 백업 |

**주요 크레딧.** RTTY 엔진: OK2ZAW의 IonoTTY(GPL-3). 디코더 C: e04의 DeepRTTY. CW 디코더: IZ0JNY의 CWKey(GPL-3), IC8TEM 공동 개발. e04의 DeepCW(MIT), ONNX Runtime 사용. CAT와 로테이터: Hamlib(LGPL). 로테이터 프로토콜과 CALL3은 IC8TEM의 YA-ROT에서 가져옴. Icom 네트워크: wfview에서 포팅. 엔티티: AD1C의 cty.dat. CQ 및 ITU 존 경계: HB9HIL(MIT). 인터페이스: Avalonia, 글꼴 Inter와 Roboto Mono. 참고한 프로그램: QARTest(IK3QAR), N1MM Logger+, CT(K1EA). 전체 목록은 19장에 있습니다.

> ⚠ 주의: 이 버전은 시험판(0.1.x)입니다. 콘테스트 목록에서 «da verificare»(확인 필요)로 표시된 콘테스트 규칙은 대회 전에 공식 규정과 대조해야 합니다.

## 2. 설치와 첫 실행

### 패키지

.NET을 설치할 필요가 없습니다. 각 패키지에 필요한 모든 것이 들어 있습니다.

| 패키지 | 운영 체제 | 비고 |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64비트 | Hamlib 포함, DeepCW 포함 |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64비트 | 같은 패키지의 설치 프로그램 |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 이상, 32비트 | .NET 6, Hamlib 포함, **DeepCW 없음** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 이상 | 같은 패키지의 설치 프로그램 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64비트 | Hamlib은 `libhamlib4` 패키지에서 |
| `YA-CONTEST-x.y.z-osx-arm64.zip` / `osx-x64.zip` | macOS Apple Silicon / Intel | Hamlib은 Homebrew에서. 앱은 서명되지 않음 |

패키지는 GitHub 프로젝트의 *Releases* 페이지에 있습니다.

**Windows.** zip의 경우: 폴더의 압축을 풀고 `YA-CONTEST.exe`를 실행합니다. 설치 프로그램의 경우: 안내 페이지를 따라 진행합니다(이탈리아어, 영어, 스페인어). 바탕 화면 아이콘을 선택할 수 있습니다. 설치 프로그램은 관리자 권한을 요청하거나, 현재 사용자에게만 설치할지 묻습니다.

**Linux.** 압축을 풀고 `./YA-CONTEST`를 실행합니다. 무선기 제어에는 `libhamlib4` 패키지가 필요합니다. 시리얼 포트를 쓰려면 사용자가 `dialout` 그룹에 속해야 합니다.

**macOS.** 압축을 풉니다. 앱이 서명되지 않았으므로 처음 열 때 시스템이 확인을 요청합니다. Hamlib은 Homebrew로 설치합니다.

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
| `log` | 로그(`.yalog`)와 그날의 디코딩 텍스트(`decodifica_AAAAMMGG.txt`) |
| `dati` | 데이터베이스: Master.dta, MASTER.SCP, 콜 히스토리, CALL3, VHF 파일 |
| `voce` | 조합 음성용으로 녹음한 문자와 숫자 |
| `WAV` | 음성 메시지 파일 |
| `contest` | 가져온 콘테스트 정의(UDC) |
| `diagnosi` | `errori.log` |
| `cty.dat` | 내려받은 cty.dat(프로그램에 포함된 것보다 우선) |
| `regolamenti.json` | 마지막 규정 검사 결과 |

**포터블 버전.** 패키지에 `portable.txt.esempio` 파일이 있습니다. 이 파일의 이름을 `portable.txt`로 바꾸면, 그때부터 설정과 로그가 프로그램 옆의 `profilo` 폴더에 저장됩니다(예: USB 메모리). 설치 프로그램은 `portable.txt`를 복사하지 않습니다.

### 첫 실행

1. 콜사인이 아직 설정되지 않았으면 **Stazione**(스테이션) 창이 자동으로 열립니다. 콜사인과 로케이터를 입력하세요(15장).
2. **File › Nuovo contest…**(파일 › 새 콘테스트…): 콘테스트를 선택합니다(4장).
3. **Impostazioni › Radio, keyer e audio…**(설정 › 무선기, 키어, 오디오…): 무선기 연결, PTT, CW, RTTY, 오디오.
4. **Impostazioni › Rete…**(설정 › 네트워크…): 클러스터, UDP, 온라인 점수.
5. **Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati**(설정 › 최신 cty.dat 및 MASTER.SCP 내려받기).
6. 음성 모드용: **Impostazioni › Macro e messaggi vocali…**(설정 › 매크로와 음성 메시지…).

### 데이터베이스 업데이트

**Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati**는 country-files.com(AD1C)에서 `cty.dat`를, supercheckpartial.com에서 `MASTER.SCP`를 내려받습니다. 파일은 프로필에 저장되고, 프로그램이 곧바로 다시 읽어 콘테스트를 다시 열기 때문에 엔티티와 점수가 재계산됩니다. 무엇이 업데이트되었는지는 아래쪽 막대의 메시지로 알려 줍니다.

**Impostazioni › Apri cartella banche dati…**(설정 › 데이터베이스 폴더 열기…)는 `dati` 폴더를 엽니다. 다음 파일을 직접 복사해 넣을 수 있습니다:

| 파일 | 용도 |
|---|---|
| `*.dta` (Master.dta) | 파셜 체크. 이름에 «VHF»가 있으면 VHF 데이터베이스로 사용 |
| `*.scp` (MASTER.SCP) | 파셜 체크와 N+1. RTTY 디코더 C가 콜사인 보정에 사용 |
| `*history*.txt` | 콜 히스토리: 콜사인의 이미 알려진 교환 정보. 이름이 콘테스트 코드로 시작하면(예: `CQWWCW_history.txt`) 그 콘테스트에만 적용 |
| `CALL3*` | 콜사인별 로케이터(VHF) |
| `*VHF*.csv` | 콜사인별 로케이터(VHF) |
| `*EME*.txt` | EME 스테이션의 로케이터 |

데이터베이스는 시작할 때 백그라운드에서 읽습니다.

## 3. 메인 창

위에서 아래로:

| 영역 | 내용 |
|---|---|
| 메뉴 막대 | File, Modifica, Impostazioni, Aiuto(파일, 편집, 설정, 도움말). 오른쪽에 콘테스트 이름, 콜사인, UTC 시계 |
| 무선기 표시줄 | 주파수, 모드 버튼, RUN/S&P, TUNE, 무선기 상태. 오른쪽에 콘테스트 밴드 |
| 패널 영역 | 로그, 수신 텍스트, QTC, 파셜 체크, 점수, 클러스터, 지도 |
| 입력 줄 | 콜사인, 교환 정보 입력란, 정보 3줄. 오른쪽에 3행 × 4열의 F1–F12 매크로 |
| 상태 표시줄 | QSO, 점수, 멀티플라이어, QTC, ODX, 레이트. 총점. 앰프. 오른쪽에 송신 텍스트와 메시지 |

### 무선기 표시줄

- **주파수**(kHz), 무선기에서 읽어 옵니다.
- **모드 버튼**. 클릭: 콘테스트 모드 중 다음 모드. 오른쪽 클릭: 모든 모드(CW, SSB, RTTY, PSK, FT8, FT4, FM). 규정에 없는 모드에는 «non previsto dal regolamento: QSO a 0 punti»(규정에 없음: QSO 0점)가 표시됩니다.
- **RUN / S&P**. 클릭: 둘 사이 전환(Alt+U도 가능). RUN에서는 버튼이 노란색입니다.
- **TUNE**: 튜닝용 캐리어(10장). 튜닝 중에는 버튼 색이 바뀌고 초를 셉니다.
- **무선기 상태**: 무선기 이름과 연결 상태, 스플릿, RIT, 키어와 CW 속도, 로테이터 방위각, RTTY 오류.
- **콘테스트 밴드**(오른쪽, 최대 10개). 사용 중인 밴드는 강조됩니다. 입력 중인 콜사인에 대해 다른 밴드가 색으로 표시됩니다: 멀티플라이어, 신규, 중복(취소선). 밴드 클릭: 현재 모드에서 그 밴드에 마지막으로 사용한 주파수로 QSY, 없으면 대표 주파수로.

### 상태 표시줄

왼쪽: `QSO`, `Punti`(점수), `Molt.`(멀티플라이어), `QTC`, `ODX`(VHF), 최근 10 QSO 기준 `Rate`(레이트). 이어서 큰 글씨의 총점과 앰프 상태. 오른쪽: 마지막 송신 텍스트(`TX: …`, 음성에서는 `▶ F1 …`)와 프로그램 메시지. 메시지는 8초 후 사라집니다.

### 자동 배치

**Impostazioni › Disposizione pannelli…**(설정 › 패널 배치…)가 «automatica»(자동, 기본값)일 때, 배치는 창 너비를 Caratteri e dimensione(글꼴과 크기)에서 고른 배율로 나눈 값에 따라 정해집니다:

| 너비 | 배치 |
|---|---|
| 1200 px 미만(컴팩트) | 왼쪽에 밴드맵. 그다음 로그, 디지털 모드에서는 그 아래에 수신 텍스트. 오른쪽에 탭: Check, QTC, Punti, Mappa(체크, QTC, 점수, 지도) |
| 1200–1700 px(중간) | 왼쪽에 밴드맵. 로그, 고정된 Check partial(파셜 체크), 탭(Mappa, QTC, Punti) |
| 1700 px 초과(와이드) | 왼쪽에 밴드맵. 가운데 로그, 그 아래 수신 텍스트와 QTC를 나란히. 오른쪽 위에 Check, 아래에 탭(지도를 쓰는 VHF 콘테스트에서는: 오른쪽 위에 큰 지도, 그 아래 탭에 Check와 Punti) |

VHF 콘테스트에서 지도는 선택 사항입니다: **Impostazioni › Mappa nei contest VHF: sì/no — cambia**(설정 › VHF 콘테스트의 지도: 예/아니요 — 변경)(기본값 예).

**Testo ricevuto**(수신 텍스트) 패널은 디지털 모드(RTTY, PSK, FT8, FT4)와 디코더를 켠 CW에서만 나타납니다. **QTC** 패널은 QTC가 있는 콘테스트(WAE)에서만 나타납니다. 로케이터를 쓰는 콘테스트에서는 지도가 로케이터 지도가 됩니다.

**로그 줄 수.** 로그의 행을 오른쪽 클릭하면 그 QSO의 편집 창이 열립니다(확인은 저장, 취소는 그대로 둠; 어느 경우든 점수는 처음부터 다시 계산됩니다). 로그의 빈 부분을 오른쪽 클릭하면 표시할 행 수(전체, 최근 5, 10, 15, 20)를 고르는 메뉴가 열립니다. **Impostazioni › Righe del log: … — cambia**(설정 › 로그 줄 수: … — 변경)는 전체, 최근 5, 10, 15, 20줄을 차례로 전환합니다. 숫자를 고르면 로그가 그 줄 수만큼의 높이가 되고, 나머지 공간은 수신 텍스트와 워터폴에 쓰입니다.

### 영역별 사용자 배치

**Impostazioni › Disposizione pannelli…**에서 **Personalizzata**(사용자 지정)를 체크하고 각 패널의 영역을 고릅니다:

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

**Impostazioni › Caratteri e dimensione…**(설정 › 글꼴과 크기…):

| 항목 | 기능 |
|---|---|
| Interfaccia(인터페이스) | 메뉴, 패널, 버튼, 창의 글꼴. 기본은 Inter(포함, 사선 0). 또는 시스템 글꼴 |
| Spaziatura fissa(고정폭) | 콜사인, 교환 정보 입력란, 로그, 수신 텍스트의 글꼴. 기본은 Roboto Mono(포함, 사선 0) |
| Dimensione(크기) | 80, 90, 100, 110, 125, 140, 160 %: 텍스트를 포함한 창 전체를 확대·축소 |
| Anteprima(미리 보기) | 고정폭 글꼴로 된 시험 줄 |

인터페이스 글꼴은 다음 실행부터 완전히 적용됩니다. 크기와 고정폭 글꼴은 즉시 적용됩니다(일부 입력란은 다음 실행부터).

**Tema chiaro / scuro**(밝은/어두운 테마, Impostazioni 메뉴)는 색을 즉시 바꿉니다. 기본은 어두운 테마입니다.

### 패널

**로그.** 열: UTC, Banda(밴드), Modo(모드), Nominativo(콜사인, 중복에는 «(dupe)»), Inviato(보낸 교환 정보), 이어서 콘테스트 라벨이 붙은 수신 항목별 열, Pt(점수), Molt.(새 멀티플라이어. QSO 하나가 여러 개를 가져오면 «×2», «×3»). 줄을 더블 클릭: QSO 편집. Del: 선택한 QSO 삭제. 로그를 클릭한 뒤에도 그냥 입력하면 됩니다: 문자, 숫자, Enter는 콜사인 입력란으로 돌아갑니다.

**파셜 체크.** 네 그룹: 입력한 문자열을 포함하는 MASTER.SCP/Master.dta 콜사인(완전히 같은 것은 색으로 표시), **N+1**(한 글자만 다른 콜사인, 모드별 전형적인 오류 순으로 정렬), **Nel log**(로그 안: 비슷한 콜사인의 최근 QSO, 현재 밴드의 것은 회색), **Call history / locatore**(콜 히스토리 / 로케이터). 콜사인 클릭: 콜사인 입력란으로 들어갑니다.

**점수.** 밴드별 표: QSO, 점수, 멀티플라이어 종류별 열. 이어서 합계, 총점, 계산식, 중복, 최근 10 및 100 QSO 기준 레이트, 경과 시간.

**밴드맵과 클러스터.** 현재 밴드의 최근 30분간 스팟을 클릭할 수 있는 주파수 눈금 위에 보여 줍니다(11장).

**지도.** 패널의 드롭다운 메뉴에서 세 가지 보기를 고릅니다: **Locatori (VHF)**(로케이터), **Zone CQ**(CQ 존), **Zone ITU**(ITU 존). 처음 보기는 콘테스트에 따라 정해집니다.

- 로케이터: 교신한 그리드는 초록색, 250, 500, 750, 1000 km 원, QSO마다 선 하나(가장 긴 ODX는 노란색), 로테이터 방향, 찾는 스테이션은 보라색 작은 사각형, 아래에 ODX 표시. Stazione(스테이션)에 자기 로케이터가 있어야 합니다.
- 존: 교신한 존은 초록색, 입력 중인 콜사인의 존은 노란색인 세계 지도. 아래에 «zone lavorate: n/40»(교신한 존, 또는 n/90).

## 4. 콘테스트 열기와 Cabrillo 헤더

### 새 콘테스트

**File › Nuovo contest…**(파일 › 새 콘테스트…)는 콘테스트 목록을 엽니다. **Cerca**(검색) 입력란에 이름이나 Cabrillo 코드의 일부를 입력합니다. 각 줄에는 이름, Cabrillo 코드, 모드, 기간, 규정 버전이 표시됩니다. **Apri**(열기) 또는 더블 클릭: 새 로그로 콘테스트가 열리며, 로그 폴더에 `CODICE_AAAAMMGG_HHMM.yalog`가 만들어집니다.

시작할 때 프로그램은 마지막 콘테스트와 마지막 로그를 다시 엽니다. 로그를 지정하지 않고 콘테스트를 열면 파일은 `CODICE_AAAA.yalog`가 됩니다.

**File › Apri log…**(파일 › 로그 열기…)는 기존 `.yalog` 로그를 엽니다. 콘테스트는 파일 이름(첫 번째 «_» 앞부분)으로 판단합니다.

콘테스트를 열면:

- 현재 모드가 콘테스트 모드에 없으면 콘테스트의 첫 번째 모드로 바뀝니다.
- 밴드가 콘테스트 밴드가 아니면 콘테스트 밴드로 이동합니다.
- 교환 정보 입력란과 로그 열은 규정을 따릅니다.
- 헤더 정보와 부문은 그 콘테스트용으로 저장한 값으로 돌아갑니다.

### 로그 파일

`.yalog` 로그는 추가 전용 텍스트 파일입니다. 입력, 편집, 삭제, QTC가 각각 한 줄씩 즉시 디스크에 기록됩니다. PC가 꺼져도 잃는 것은 최대 진행 중인 QSO 하나뿐입니다. 크래시로 반쯤 쓰인 줄은 다시 읽을 때 건너뜁니다. **Impostazioni › Apri cartella dei log**(설정 › 로그 폴더 열기)로 폴더를 엽니다.

### 이 콘테스트의 정보와 부문

**Impostazioni › Dati e categoria di questo contest…**(설정 › 이 콘테스트의 정보와 부문…)에는 Cabrillo, EDI, 온라인 점수의 헤더가 있습니다. 값은 콘테스트마다 따로 저장되며, 처음에는 현재 사용 중인 값에서 시작합니다.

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

부문은 멀티 오퍼레이터에서 송신 규칙을 고를 때도 쓰입니다(12장). IOTA에서는 이미 저장된 DXPEDITION이라는 단어가 그대로 유지됩니다.

## 5. QSO 입력

### 콜사인 입력란과 교환 정보

콜사인을 입력합니다. 모두 자동으로 대문자가 됩니다. 3글자부터 입력란 아래에 세 줄이 나타납니다:

1. 엔티티, 대륙, CQ 존, 거리(km)와 방위각.
2. **DOPPIO su questa banda**(이 밴드에서 중복, 회색), 또는 **Nuovo moltiplicatore: …**(새 멀티플라이어), 또는 **Nuovo · n punti**(신규 · n점). 콜사인은 N1MM처럼 색이 붙습니다: 서로 다른 멀티플라이어를 2개 이상 주면(예: CQ 존과 엔티티) **초록**, 1개면 **빨강**, 중복이면 취소선.
3. QRZ.com이 켜져 있으면 이름, 도시, 로케이터, QSL 매니저, LoTW(13장).

교환 정보 입력란은 콘테스트에 따라, 그리고 규정에 있으면 콜사인(예: W/VE 또는 DX)에 따라 바뀝니다. RST 입력란은 자동으로 599(음성에서는 59)가 채워집니다. CQ 존과 ITU 존 입력란은 cty.dat에서 채워지며, 존을 고치면 고친 값이 유지됩니다. 콜 히스토리는 빈 입력란을 이미 알려진 교환 정보로 채웁니다.

**입력란 이동.** Space 또는 Tab: 다음 입력란. 앞으로 갈 때는 이미 채워진 RST 입력란을 건너뜁니다. Shift+Tab: 이전 입력란.

**축약 숫자.** **Numeri abbreviati**(축약 숫자)가 켜져 있으면(기본값, 15장) 일련번호에 N = 9, T 또는 O = 0, A = 1로 입력할 수 있습니다. «1TN»은 입력하는 동안 109가 됩니다. 로그에는 숫자로 기록됩니다.

### Enter: ESM 또는 CT/QARTest 방식

메뉴 항목 **Impostazioni › Invio: … — cambia**(설정 › Enter: … — 변경)로 두 방식을 전환합니다. 기본은 ESM입니다.

**ESM(N1MM과 같음)**, RUN일 때:

| 상황 | Enter 동작 |
|---|---|
| 콜사인 입력란이 비어 있음 | F1(CQ) |
| 중복 콜사인 | F6(QSO B4) |
| 교환 정보 미완성 | F5 + F2(상대 콜사인과 교환 정보), 포커스는 다음 입력란으로 |
| 교환 정보 완성 | F3(TU) 송신 후 QSO 기록 |

S&P일 때:

| 상황 | Enter 동작 |
|---|---|
| 콜사인 입력란이 비어 있음 | 아무것도 하지 않음 |
| 교환 정보 미완성 | F4(내 콜사인), 포커스는 다음 입력란으로 |
| 교환 정보 완성 | F2(교환 정보) 송신 후 기록 |

음성에서 F5 + F2는 PTT를 누른 채로 두 음성 메시지를 연달아 보냅니다.

**CT/QARTest 방식**: 교환 정보가 완성되면 Enter로 QSO를 기록합니다. Ins = 상대 콜사인과 교환 정보, + = F3(TU) 송신 후 기록.

**Ins** 키는 ESM 방식에서도 «상대 콜사인 + 교환 정보»를 보냅니다.

### 기록 전 검사

기록하기 전에 프로그램은 입력란을 검사합니다:

| 입력란 | 검사 |
|---|---|
| 로케이터 | 6글자(또는 8글자, 규정이 허용하면 4글자), 유효할 것 |
| 4글자 그리드 | 유효할 것(예: JN61) |
| 일련번호 | 숫자만, 최대 5자리 |
| CQ 존 | 1–40 |
| ITU 존 | 1–90 |
| 목록이 있는 입력란 | 값이 허용 목록(도, 주, 섹션…)에 있을 것 |

입력란에 문제가 있으면 QSO가 기록되지 않습니다. 메시지가 문제를 알려 주고 포커스가 그 입력란으로 갑니다. **Ctrl+Enter**는 그래도 기록합니다.

그 다음에는 로그 체크에서 가장 흔한 오류에 대한 **소프트 경고**가 있습니다:

- 데이터베이스에 없는 콜사인인데 비슷한 콜사인이 있음(«forse …» = 혹시 …).
- 그 콜사인의 알려진 로케이터와 다름.
- 일련번호가 최근 2시간 동안 받은 것보다 훨씬 큼(최소 10 QSO 필요).
- VHF에서 거리가 1500 km 초과.

첫 번째 Enter에서 경고가 나타납니다(노란색, «Invio di nuovo per registrare» = 기록하려면 Enter를 다시). 두 번째 Enter에서 QSO가 기록됩니다.

### 콜사인 입력란의 명령

입력하고 Enter를 누릅니다:

| 입력 | 결과 |
|---|---|
| kHz 단위 주파수(예: `14025.3`) | 그 주파수로 QSY |
| 1000 미만 주파수(예: `025.3`) | 같은 밴드 안에서 QSY: 현재 MHz 부분 유지 |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | 모드 변경 |

### 중복, 멀티플라이어, 점수

점수는 QSO, 편집, 삭제 때마다 자동으로 재계산됩니다. 중복은 «(dupe)»를 붙여 로그에 남고 0점입니다. 보내는 일련번호는 지금까지 보낸 최대값 + 1이므로 삭제 후에도 반복되지 않습니다. 거리로 계산하는 VHF 콘테스트에서는 일련번호가 밴드별입니다.

### 로그 수정

| 작업 | 방법 |
|---|---|
| QSO 편집 | 줄을 더블 클릭, 또는 **Modifica › Modifica QSO selezionato**(편집 › 선택한 QSO 편집) |
| QSO 삭제 | 줄에서 Del, 또는 **Modifica › Cancella QSO selezionato**(편집 › 선택한 QSO 삭제) |
| 마지막 변경 취소 | **Ctrl+Shift+Z**, 또는 **Modifica › Annulla ultima modifica al log**(편집 › 로그의 마지막 변경 취소) |
| 입력 줄 지우기 | **Alt+W** |

**Modifica QSO**(QSO 편집) 창:

| 항목 | 기능 |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss)(UTC 시각) | QSO 시각 |
| Frequenza (kHz)(주파수) | 밴드는 주파수로 재계산됨 |
| Modo(모드) | QSO 모드 |
| Nominativo(콜사인) | |
| Scambio ricevuto (separato da spazi)(받은 교환 정보, 공백으로 구분) | 빈 항목은 «-»로 쓰면 뒤 항목들이 제자리에 남음 |
| Progressivo inviato(보낸 일련번호) | 번호를 바꾸고 보낸 교환 정보를 건드리지 않으면 교환 정보도 갱신됨 |
| Scambio inviato(보낸 교환 정보) | Cabrillo에 나오는 형태(예: 599 015) |

편집은 복사본에서 이루어지며, 로그의 QSO는 OK를 눌러야만 바뀝니다. 실행 취소는 로그를 연 뒤에 한 입력, 편집, 삭제에 적용됩니다.

## 6. F1–F12 매크로

F1–F12 키(또는 입력 줄 오른쪽의 버튼)는 현재 모드의 매크로를 보냅니다: CW, RTTY(PSK 등 다른 디지털 모드 포함), SSB·FM·AM에서는 음성 메시지. 버튼에는 매크로 라벨이 표시됩니다.

**버튼을 오른쪽 클릭**: **Macro e messaggi vocali**(매크로와 음성 메시지)가 그 키와 그 모드의 입력란이 열린 상태로 나타납니다.

### 기본 매크로

| 키 | CW | RTTY | SSB(라벨) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio(교환 정보) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call(내 콜) |
| F5 | `!` | `!` | Suo call(상대 콜) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### 변수

| 변수 | 바뀌는 내용 |
|---|---|
| `*` 또는 `{MYCALL}` | 내 콜사인 |
| `!` 또는 `{CALL}` | 입력란의 콜사인 |
| `#` 또는 `{NR}` | 보낼 일련번호(3자리) |
| `{EXCH}` | 콘테스트에 따른 보낼 교환 정보 |
| `{LOC}` | 내 로케이터 |
| `{WIPE}` | 송신하지 않음: 입력 줄을 지움 |
| `{SPOT}` | 송신하지 않음: 입력란의 콜사인을 현재 주파수로 클러스터에 스팟 |
| `<`와 `>`(CW만) | 그 지점부터 속도 +2 또는 −2 WPM. 메시지 끝에서 원래 속도로 돌아옴 |
| `{CR}`(RTTY만) | 그 지점에서 줄 바꿈 |

CW에서 599는 항상 5NN이 됩니다. 일련번호의 0과 9는 **Numeri tagliati in CW**(CW 컷 넘버) 설정에 따라 줄여 보냅니다(15장).

### RTTY 자동 줄 바꿈

매크로 창의 RTTY 섹션에 **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**(자동 줄 바꿈 — 각 RTTY 매크로 앞뒤에 줄 바꿈(권장))가 있으며 기본으로 켜져 있습니다. 각 매크로는 새 줄에서 시작해 줄 바꿈으로 끝납니다. MMTTY나 콘테스트 프로그램처럼 받는 쪽에서는 송신마다 따로 한 줄로 보입니다. 끄면 텍스트 뒤에 공백 하나만 붙여 보냅니다.

### N1MM 매크로 가져오기

**File › Importa macro N1MM (.mc)…**(파일 › N1MM 매크로 가져오기 (.mc)…)는 하나 이상의 `.mc` 파일을 읽습니다. 첫 번째 섹션(RUN)의 F1–F12 키를 쓰고, 그 뒤의 S&P 매크로는 읽지 않습니다. 그룹은 다음과 같이 정합니다: WAV가 있거나 이름에 «SSB»가 있는 파일 → 음성 메시지. 이름에 «Digi» 또는 «RTTY»가 있거나 본문에 `{TX}`가 있으면 → RTTY. 그 밖에는 CW. N1MM 변수는 변환되고(`{SENTRST}` → 599, `#` → `{NR}`), YA-CONTEST가 모르는 변수는 제거됩니다.

## 7. CW

### 송신

키어는 **Impostazioni › Radio, keyer e audio › Manipolazione CW**(설정 › 무선기, 키어, 오디오 › CW 키잉)에서 고릅니다:

| 선택 | 송신 방법 |
|---|---|
| none | 키어 없음 |
| winkeyer | 선택한 포트의 WinKeyer. 속도, 웨이트, PTT 타이밍은 YA-CONTEST가 설정 |
| dtr / rts | 시리얼 포트의 DTR 또는 RTS 라인(내부 브리지로 CAT와 같은 포트도 가능) |
| audio | 무선기 오디오 입력으로 CW 톤을 보냄. 무선기는 USB/AM/FM 상태 유지 |
| cat | Hamlib이 지원하면 무선기가 CAT로 CW를 생성 |

DTR/RTS에서 PTT가 키어와 같은 라인을 쓰면 별도의 PTT는 쓰지 않습니다.

**속도.** PgUp / PgDn: ±2 WPM, 키어에도 즉시 적용(10~60 WPM). 속도는 저장됩니다. 매크로 안의 `<`와 `>`로 일부 구간만 바꿀 수 있습니다.

**웨이트.** **Peso del CW**(CW 웨이트): 50 = 보통(장점 = 단점 3개), 높을수록 부호가 무거워지며 범위는 25~75. DTR/RTS, WinKeyer, audio에 적용됩니다.

**Esc**는 포커스가 어디에 있든 송신을 즉시 멈춥니다.

송신 텍스트는 **Testo ricevuto**(수신 텍스트) 패널에 빨간색으로, 새 줄에, **나가는 대로 한 글자씩** 표시됩니다(WinKeyer와 DTR/RTS 키어의 경우. CAT CW에서는 시작할 때 전체). 패널이 보일 때(디코더를 켠 CW)에 해당합니다. **Esc**로 중단하면 어디까지 나갔는지 볼 수 있습니다.

### CW 키보드(Ctrl+K 또는 Alt+K)

CW에서만. **Ctrl+K** 또는 **Alt+K**를 누르면 작은 **Tastiera CW**(CW 키보드) 창이 열립니다:

- 열리면 PTT가 켜집니다(멀티 오퍼레이터와 앰프 확인 후).
- 입력하는 글자는 곧바로 나갑니다. 지워도 이미 보낸 글자는 되돌릴 수 없습니다.
- **Enter** 또는 다시 **Ctrl+K** / **Alt+K**를 누르면 대기열의 마지막 글자를 보낸 뒤 창을 닫고 PTT를 끕니다.
- **Esc**는 송신을 즉시 멈추고 닫습니다.
- 보낸 텍스트는 나가는 대로 수신 텍스트에 빨간색으로 표시됩니다.

RTTY에서는 **Ctrl+K** / **Alt+K**가 커서를 자유 텍스트 입력란으로 옮깁니다(RTTY 장 참조).

CW 키어가 설정되어 있어야 합니다. 다른 모드에서는 «Tastiera CW: passa prima in CW»(CW 키보드: 먼저 CW로 바꾸세요)라고 표시됩니다.

### 수신: 디코더와 워터폴

**Decodificatore CW**(CW 디코더)가 켜져 있으면(기본값) CW 모드에서 **Testo ricevuto** 패널에 무선기 오디오 입력에서 디코딩한 텍스트가 나오고, 그 위에 **가로 워터폴**이 있습니다. 디코더는 IZ0JNY의 CWKey에서 왔습니다.

- 디코더는 **Filtro CW della radio**(무선기 CW 필터, 기본 500 Hz) 안에서 **Pitch CW**(CW 피치, 기본 600 Hz) 주변의 신호를 잡아 따라갑니다.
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

## 8. RTTY

### 송신

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**(설정 › 무선기, 키어, 오디오 › RTTY 송신):

| 선택 | 송신 방법 |
|---|---|
| afsk | 사운드 카드, LAN 오디오 또는 TCI에서 무선기로 오디오 톤(마크와 스페이스)을 보냄 |
| fsk-dtr | 시리얼 포트의 DTR 라인으로 FSK |
| fsk-rts | RTS 라인으로 FSK |
| fsk-uart | 시리얼 포트에서 45.45 보로 FSK |

**Tono mark**(마크 톤, 기본 2125 Hz. 오래된 무선기에서는 1275도 가능)와 **Shift**(시프트, 기본 170 Hz)는 AFSK 송신과 수신에 모두 적용됩니다.

**DTR/RTS FSK와 공유 포트.** FSK 포트는 **Porta FSK**(FSK 포트)에서 고른 포트입니다. 비어 있으면 라인 PTT의 포트, 그것도 없으면 DTR/RTS CW의 포트(예: COM2의 인터페이스), 그것도 없으면 CAT 포트를 씁니다. 이렇게 FSK, CW, PTT를 같은 포트에 둘 수 있습니다. FSK를 골랐는데 라인이나 포트를 쓸 수 없으면 프로그램은 **송신하지 않고** 그 사실을 알립니다. 무선기가 RTTY 모드이면 AFSK 오디오로는 마크만 나가기 때문입니다.

**Ritardo PTT → RTTY**(PTT → RTTY 지연, 기본 150 ms): 첫 글자 전의 대기 시간입니다. AFSK에서는 마크 톤을 보내고, FSK에서는 PTT를 켠 채 마크를 유지합니다. 받는 쪽이 동기를 잡아 첫 글자를 놓치지 않습니다.

송신 텍스트는 **Testo ricevuto**(수신 텍스트) 패널에 빨간색으로, 새 줄에, **나가는 대로** 표시됩니다. FSK에서는 키어가 보내는 대로 한 글자씩, AFSK에서는 송신 타이밍(PTT 지연, 마크 톤, 45.45 보에서 글자당 약 165 ms)에 맞춰 표시합니다. **Esc**로 멈추면 에코도 송신이 멈춘 지점에서 멈춥니다. `decodifica_AAAAMMGG.txt` 파일에는 `[TX]`로 표시됩니다.

### RTTY 자유 텍스트

수신 텍스트 아래, RTTY에서만, MMTTY의 송신 창처럼 자유 텍스트를 쓰는 2~3줄짜리 입력란이 있습니다:

| 키 | 기능 |
|---|---|
| Enter | 입력한 텍스트를 송신하고(RTTY 매크로의 자동 줄 바꿈이 켜져 있으면 앞뒤에 줄 바꿈) 입력란을 비움 |
| Shift+Enter | 송신하지 않고 입력란 안에서 줄 바꿈 |
| Esc | 입력란을 비움 |
| Ctrl+K, Alt+K | RTTY에서는 커서를 입력란으로 옮김 |

### 수신

RTTY에서 **Testo ricevuto** 패널은 OK2ZAW의 IonoTTY 엔진 텍스트를 보여 주며, 그 위에 MMTTY와 IonoTTY처럼 스펙트럼과 **세로 워터폴**이 있습니다. 패널 제목 부분:

| 컨트롤 | 기능 |
|---|---|
| 상태 줄 | 시프트, 톤 쌍의 중심(AFC 편차 포함), SNR, 동기 / 탐색 중, 반전, 제외된 톤 |
| decoder: C (DeepRTTY) / A / B | 표시할 디코더. 선택은 다음 실행에도 유지(기본 C) |
| AFC | 디코더가 톤 쌍의 중심을 ±60 Hz 안에서 따라감(끄면 ±20 Hz). 기본으로 켜짐 |
| ATC | 두 톤의 레벨을 맞춤: 선택성 페이딩(한 톤이 사라짐)에도 글자를 잃지 않음. 기본으로 켜짐 |
| { } | Repeat Match 켜기/끄기. 기본으로 켜짐 |

AFC, ATC, { }는 즉시 적용되고 저장됩니다.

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

**표시 폭.** 사운드 카드나 LAN 오디오에서는 표시 범위가 **톤 쌍을 중심으로 600 Hz**입니다(휠: 600, 500, 350 Hz). 무선기가 이미 필터링했고 RTTY 필터는 좁기 때문입니다. 0–3000 Hz 전체 대역은 SDR에서 필요하겠지만, SDR은 아직 수신 소스로 쓸 수 없습니다.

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
| Shift + 클릭 | 교환 정보 입력란으로 |
| 숫자, 6글자 로케이터, 또는 Q…P 문자만으로 된 단어 클릭 | 교환 정보 입력란으로 |
| 끌기 | 선택. 클릭하면 선택한 부분을 씀 |
| 단어를 오른쪽 클릭 | 문자 ↔ 숫자(예: «TOO» → «599», «QPQ» → «101»). 다시 누르면 받은 그대로 돌아감 |

오른쪽 클릭으로 변환한 단어는 주황색으로 표시됩니다.

**숫자 손실(FIGS 손실).** RTTY에서는 숫자가 문자로 올 수 있습니다. 키보드 윗줄의 10글자(Q W E R T Y U I O P)가 숫자 1…0입니다. 숫자 입력란(RST, 일련번호, 존…)으로 보낸 값은 자동으로 변환되지만, 그 입력란에 맞는 결과일 때만입니다(RST 5x9, CQ 존 1–40…). 문자 입력란과 콜사인에서는 아무것도 바뀌지 않습니다. 값은 RST를 건너뛰고 첫 번째 빈(또는 599/59인) 교환 정보 입력란에 들어갑니다.

### WAE RTTY의 QTC

QTC 모드가 켜져 있고(Ctrl+Z) 패널이 «Ricezione»(수신)이면, 수신 텍스트의 `hhmm NOMINATIVO numero` 줄이 자동으로 QTC 표를 채웁니다(9장).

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

**조합 음성.** 프로필의 `voce` 폴더(**Impostazioni › Apri cartella messaggi vocali…** = 설정 › 음성 메시지 폴더 열기…)에 문자와 숫자별 녹음을 넣습니다: `a.wav` … `z.wav`, `0.wav` … `9.wav`, 사선 «/»용 `stroke.wav`. «composta»로 표시한 메시지는 이 녹음으로 입력란의 콜사인을 읽습니다.

> ℹ 참고: Linux와 macOS에서는 파일 이름의 대소문자를 구분합니다. 소문자를 쓰세요(`a.wav`).

**TCI.** **Audio e PTT via TCI**(TCI를 통한 오디오와 PTT, 10장)를 쓰면 메시지가 사운드 카드 대신 TCI를 통해 SunSDR/ExpertSDR 무선기로 갑니다(PTT 포함).

송신 중에는 오른쪽 아래에 `▶ Fn etichetta`가 표시됩니다. 파일이 없으면 프로그램이 알려 줍니다.

### QTC(WAE)

WAE 콘테스트에서는 **QTC (WAE)** 패널로 QTC를 보내고 받습니다. **Ctrl+Z**로 QTC 모드를 켜고 끄며, 패널에서도 할 수 있습니다. 패널이 탭 안에 있으면 그 탭이 앞으로 나옵니다.

| 요소 | 기능 |
|---|---|
| Stazione(스테이션) | QTC를 주고받는 상대. 켤 때 입력란의 콜사인이 채워짐 |
| Serie/n(시리즈/건수) | 시리즈 번호와 줄 수(예: 12/7) |
| Invio / Ricezione(송신 / 수신) | QTC를 보내는지 받는지 |
| 정보 줄 | 그 스테이션과 주고받은 QTC 수와 남은 수(규정 최대, WAE에서는 10) |
| 10줄 | hhmm, 콜사인, 번호 |
| Prepara dal log(로그에서 준비) | 아직 QTC로 보내지 않은 QSO(상대 스테이션 자신과의 것 제외)로 남은 최대까지 줄을 채움. 시리즈를 채우고 Invio로 전환 |
| Trasmetti righe(줄 송신) | `QTC serie serie`와 각 줄을 송신 |
| Registra serie(시리즈 기록) | QTC를 기록하고 줄을 비움 |

기록 전에 다음을 검사합니다: 상대 스테이션 콜사인, 실제로 채운 줄 수와 맞는 «번호/줄 수» 시리즈, 유효한 hhmm 시각(3자리는 앞에 0을 붙여 4자리로), 번호 존재, 스테이션별 한도. QTC는 점수와 Cabrillo에 반영됩니다.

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

무선기 목록은 불러온 Hamlib 라이브러리에서 가져옵니다(안 되면 `data/hamlib_rigs.csv`에서): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache가 맨 위, 그다음 다른 제조사. 처음 몇 글자를 입력해 검색합니다. 괄호 안의 숫자는 Hamlib 모델 번호입니다.

무선기가 응답하지 않으면 프로그램이 스스로 다시 시도합니다. 읽은 주파수는 표시줄에 나옵니다. 무선기의 모드가 프로그램의 모드를 바꿉니다(FT8/FT4 전용 콘테스트이거나 WSJT-X가 켜져 있으면 DATA/USB를 FT8/FT4로 봄). 프로그램은 밴드와 모드별로 마지막 주파수를 기억합니다.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz(최대 ±9900 Hz), 무선기 상태에 표시됩니다.

### LAN 오디오가 있는 네트워크 무선기

네트워크 Icom과 Kenwood에서는 IP 주소, 포트(0 = 표준: Icom 50001, Kenwood 60000), 무선기의 사용자와 비밀번호를 입력합니다. **Audio dalla rete**(네트워크 오디오)를 켜면 수신(CW, RTTY, 워터폴)과 AFSK·음성 메시지·TUNE 송신이 LAN으로 오가며 사운드 카드가 필요 없습니다. Icom: 무선기 오디오 스트림(포트 50003). Kenwood: KNS VoIP(UDP 포트 60001. 무선기 메뉴에서 변조 소스를 LAN으로 설정).

> ⚠ 주의: 네트워크 오디오는 아직 시험 중입니다. 형식은 wfview와 open890에서 가져왔습니다. Kenwood에서는 다른 프로그램(ARCP-890)이 무선기에 연결되어 있으면 무선기가 연결을 거부합니다.

### CW 수신에서의 SDRplay와 diversity

NBMODES-IC8TEM처럼 SDRplay 수신기(RSP1A, RSPdx, RSPduo…)를 CW 수신에서 무선기와 함께 쓸 수 있습니다. SDRplay의 API가 필요하며 SDRplay 사이트에서 설치합니다. YA-CONTEST에는 포함되어 있지 않습니다. **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW**(설정 › 무선기, 키어, 오디오… › CW 수신에서의 SDRplay)에서 CW 디코더를 켠 상태로 켭니다.

- SDR은 무선기의 주파수를 스스로 따라갑니다. 중심이 신호에서 25 kHz 옆에 있어서, 중심의 잡음이 신호를 가리지 않습니다.
- **LO lock**(기본으로 켜짐, SDRuno의 LO LOCK 버튼과 같음): SDR의 중심(LO)은 고정되고 채널만 움직입니다. 주파수가 수신 대역을 벗어날 때만 중심을 다시 맞춥니다. 꺼짐: 신호가 중심에 가까워질 때도 다시 맞춥니다.
- IQ에서 CW 채널을 뽑아냅니다. 필터 폭은 무선기와 같고 같은 음높이(pitch)입니다.
- **Diversity** 켜짐: 무선기와 SDR이 함께 일합니다. 프로그램은 둘 사이의 지연(사운드 카드 대 USB)을 계속 재서 보정합니다. 10 ms마다 디코더는 신호가 더 좋은 수신기를 듣고, 둘 중 하나가 페이딩되면 5분의 1초 안에 바꿉니다. CW 줄에 어느 쪽이 수신 중인지, 둘의 S/N 비, 지연이 표시됩니다.
- Diversity 꺼짐: 디코더는 SDR만 듣습니다.

> ℹ 참고: Diversity는 사운드 카드에서 오는 무선기 오디오로 작동합니다. 네트워크 무선기(LAN 오디오)에서는 SDR만 단독으로 쓸 수 있습니다.

**Panadapter.** **Impostazioni › Panadapter SDRplay…**(설정 › SDRplay 팬어댑터…)는 별도 창(다른 화면으로 옮길 수 있음)을 열어, SDR이 수신하는 대역 전체(기본 192 kHz)의 스펙트럼(위)과 워터폴(아래)을 보여 줍니다. CW 밖에서도 쓸 수 있으며, SDR이 아직 켜져 있지 않으면 팬어댑터를 위해 켜집니다.

- 위의 눈금은 실제 주파수입니다(무선기나 SDR의 트랜스버터 사용 시에도).
- **주황색 선**은 무선기의 주파수입니다. 마우스 아래의 점선이 그 지점의 주파수를 알려 줍니다.
- 신호를 **클릭**: 무선기가 그 주파수로 이동합니다(무선기 트랜스버터가 있으면 올바른 IF로).
- **확대/축소**: 위쪽의 **+ / −** 버튼 또는 **Ctrl + 휠**, ×1(수신 대역 전체)부터 ×32까지. 확대하면 화면이 무선기의 주파수를 따라갑니다.
- **휠**: 워터폴의 대비(20~100 dB 범위).
- **LO lock**이 켜져 있으면 무선기가 수신 대역 안에서 움직이는 동안 창은 그대로 있고, 주파수가 가장자리를 벗어날 때만 이동합니다.

창을 닫으면 CW에 필요하지 않은 경우 SDR이 꺼집니다.

### 트랜스버터

**Impostazioni › Radio, keyer e audio… › Transverter**(설정 › 무선기, 키어, 오디오… › 트랜스버터):

- **Sulla radio**(무선기 쪽): 무선기는 중간 주파수(예: 28 MHz)에서 동작하고 트랜스버터가 밴드로 옮깁니다(예: 116 MHz 국부 발진기로 144 MHz). 프로그램은 실제 주파수를 표시하고 기록하며 클러스터로 보냅니다. 주파수를 바꾸면(밴드맵, 콜사인 입력란, 매크로) 무선기에는 올바른 중간 주파수가 갑니다.
- **SDR sulla IF della radio**(무선기 IF의 SDR)(기본으로 켜짐): 무선기 트랜스버터의 중간 주파수에 연결한 SDR도 같은 뺄셈, RF − 발진기를 합니다. 144.350 MHz와 발진기 116 MHz면 SDR은 144.350이 아니라 28.350 MHz로 갑니다.
- **Sull'SDR**(SDR 쪽): 자기 트랜스버터 뒤에서 수신하는 SDR(위 체크보다 우선).
- **Oscillatore sopra**(발진기가 위): 실제 주파수가 발진기 − IF인 트랜스버터용.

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

### TUNE

**TUNE** 버튼은 **TUNE (secondi)**(TUNE 초, 기본 5, 1~60)만큼 캐리어를 송신합니다. TUNE을 다시 누르거나 Esc를 누르면 멈춥니다.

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
| SPE Expert 1.3K / 1.5K / 2K-FA | COM 115200 또는 네트워크 |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 또는 네트워크 |
| FlexRadio PowerGenius XL | 네트워크 |

상태는 아래쪽 막대에 표시됩니다: OPER/STBY/TX, 밴드, 출력, SWR, 온도, 고장이 있으면 그 내용(⚠ 표시, 경고 색). 상태 **클릭**: OPER/STBY. **Ctrl+클릭**: 경보 리셋. **Banda automatica**(자동 밴드)를 켜면 앰프가 무선기의 밴드를 따라가며, 송신 중에는 바꾸지 않습니다.

> ⚠ 주의: 앰프 프로토콜은 공식 문서를 바탕으로 만든 시뮬레이터로 시험했으며 실제 앰프로는 시험하지 않았습니다. 자세한 내용은 `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`에 있습니다.

#### 앰프의 밴드

앰프는 **허용된** 밴드에서만 동작합니다: 모델이 지원하는 밴드에서 **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli**(설정 › 무선기, 키어, 오디오… › 앰프 › 앰프에서 제외할 밴드)에서 제외한 밴드를 뺀 것입니다(예: 안테나가 없는 6 m, 또는 거기서 앰프를 쓰고 싶지 않은 60 m. Italab에서는 60 m가 40 m 필터를 지나므로 판단은 사용자에게 맡깁니다).

| 모델 | 지원 밴드 |
|---|---|
| ACOM S 시리즈, KPA500, KPA1500, SPE Expert, Italab | 160–6 m(60 m 포함) |
| ACOM 2000A | 160–10 m(60 m와 6 m 제외) |
| PowerGenius XL | 160–6 m(60 m 제외) |

무선기가 허용되지 않은 밴드로 가면 **Fuori dalle bande ammesse**(허용 밴드 밖) 설정에 따릅니다:

- **STBY automatico**(자동 STBY)(기본): 앰프는 STBY가 되고 앰프 없이 송신합니다. 그 밴드로 밴드 명령을 보내지 않습니다. 프로그램의 각 송신(CW, RTTY, 음성, CW 키보드) 전에 프로그램은 앰프가 STBY를 확인할 때까지 기다립니다. 1초 안에 확인하지 않으면 송신하지 않습니다.
- **Blocca la trasmissione del programma**(프로그램 송신 차단): 허용된 밴드로 돌아갈 때까지 PTT가 없습니다.
- **Solo avviso**(경고만).

**Rimetti OPER**(OPER 복귀)를 켜면 허용된 밴드로 돌아왔을 때 앰프가 스스로 OPER로 돌아갑니다. 단, STBY를 프로그램이 넣었고, 경보가 없으며, 앰프가 올바른 밴드를 확인한 뒤일 때만입니다. 송신 중에는 밴드, STBY, OPER 명령을 절대 보내지 않습니다.

콘테스트 밴드는 앰프를 **절대 막지 않습니다**: 콘테스트 밖에서도 어워드를 위해 운용하며, WARC와 60 m도 포함됩니다. **Avvisa quando la banda non è del contest aperto**(열린 콘테스트의 밴드가 아니면 경고)를 켜면 경고만 나옵니다.

> ⚠ 주의: 프로그램은 자신을 거치는 송신만 제어합니다. 풋 스위치 PTT, VOX, 무선기에 연결된 키, 그리고 무선기를 스스로 따라가는 앰프(CAT, BCD, Flex)는 제어 밖에 있습니다: 프로그램은 앰프를 STBY로 둘 수만 있습니다. 확실히 막으려면 하드웨어가 필요합니다(예: KPA500과 KPA1500의 INHIBIT 라인).

### 로테이터

| 종류 | 연결 |
|---|---|
| hamlib | 로테이터의 Hamlib 모델, 포트 |
| gs232, spid, easycomm, prosistel, dcu1 | 시리얼 포트 |
| pstrotator | PstRotator 또는 YA-ROT로 UDP 명령(기본 127.0.0.1:12000) |
| n1mm | N1MM의 UDP 형식(포트 12040) |

**Alt+L**은 로테이터를 콜사인 입력란의 스테이션 쪽으로 돌립니다(엔티티 방위각이나 로케이터로 계산). **Alt+Shift+L**은 롱 패스. 방위각은 무선기 상태와 로케이터 지도에 표시됩니다.

## 11. 클러스터와 스팟

**Impostazioni › Rete…**(설정 › 네트워크…)의 **Cluster / RBN / skimmer**(클러스터 / RBN / 스키머) 섹션에서 목록의 노드를 고릅니다: CW/RTTY 스키머가 있는 공개 노드 58개(파일 `data/clusters.csv`). 먼저 RBN 서버, 이어서 이탈리아 노드, 유럽 노드, 그 밖의 지역 순입니다. 이름 옆에 스키머 종류가 있습니다. 또는 두 개의 **자기 주소**(host:port) 중 하나를 고릅니다. **Connetti all'avvio**(시작 시 연결)를 켜면 프로그램이 내 콜사인으로 접속합니다. 기본은 꺼짐입니다.

| 활동 | 추천 노드 |
|---|---|
| CW 콘테스트 | CW 스키머가 있는 가까운 노드 |
| RTTY 콘테스트 | `telnet.reversebeacon.net:7000`, 또는 RTTY가 켜진 클러스터(CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

콘테스트 중에는 RBN 스팟이 분당 수백 건에 이릅니다. 서버 쪽 필터를 건 가까운 노드가 좋습니다. 필터 명령은 `docs/CLUSTER.md`에 있습니다.

### 밴드맵

**Bandmap e cluster**(밴드맵과 클러스터) 패널은 현재 밴드의 최근 30분간 스팟(최대 200개)을 QARTest처럼 세로 눈금 위 각자의 주파수 위치에 보여 줍니다:

- **왼쪽 눈금**에 주파수; **눈금 클릭**: 무선기가 그 주파수로 이동(마우스 아래 도움말이 어디인지 알려 줌).
- **주황색 선**: 무선기의 주파수. 밴드맵이 이를 따라갑니다.
- **휠**: 밴드 스크롤; **Ctrl + 휠** 또는 제목의 **+ / −** 버튼: 확대/축소(선택이 유지됨).
- 가까운 라벨은 겹치지 않습니다: 한 줄 아래로 내려가며, 실제 주파수를 가리키는 짧은 선이 붙습니다.
- 모든 자동 배치에서 밴드맵은 왼쪽 첫 번째 열입니다.
- **Ctrl+A**: 밴드맵 표시/숨기기(큰 배치에서는 열이 닫히고 로그가 넓어짐).
- **Impostazioni › Rete…**(설정 › 네트워크…)의 **Band map** 섹션: **순서**(위에서 아래로 주파수 오름차순 또는 내림차순)와 **빈 구간**: 체크하면 어떤 스팟에서도 500 Hz(CW, RTTY, 디지털) 또는 3.5 kHz(SSB, AM, FM) 이상 떨어진 밴드 구간이 선택한 색으로 칠해집니다(기본은 투명한 초록, #3338B000). 두 값도 거기서 바꿉니다. 받은 스팟만으로 계산하므로, 스팟이 없는 구간이 실제 전파에서 비어 있다고는 할 수 없습니다.

- 색은 N1MM과 같음: 서로 다른 멀티플라이어를 2개 이상 주는 국은 초록, 1개 주는 국은 빨강, 신규는 하늘색, 중복은 회색 취소선. 상태는 로그가 바뀔 때마다 재계산됩니다.
- 콘테스트 밖 밴드의 스팟은 받지 않습니다. 콘테스트 밖 모드의 스팟은 표시하지 않습니다(모드는 스팟에 적힌 것, 없으면 주파수로 추정).
- 스팟 **클릭**: N1MM처럼 QSY, 콜사인을 입력란에 넣고 S&P로 전환.
- **Ctrl+Up / Ctrl+Down**: 중복을 건너뛰고 밴드의 이전 또는 다음 스팟으로.

클러스터가 없으면 패널에 «Cluster non collegato: Impostazioni › Rete.»(클러스터 연결 안 됨: 설정 › 네트워크)라고 표시됩니다.

**스팟 보내기.** 매크로 `{SPOT}`(기본은 CW F10)은 입력란의 콜사인에 대해 `DX frequenza nominativo`를 보냅니다.

## 12. 멀티 오퍼레이터

네트워크에 연결된 여러 YA-CONTEST가 송신 인터록과 함께 로그를 공유합니다. 설정은 **Impostazioni › Rete…**(설정 › 네트워크…)의 **Multi-operatore (più PC in rete)**(멀티 오퍼레이터(네트워크의 여러 PC)) 섹션에서 합니다.

1. 모든 스테이션이 같은 콘테스트를 엽니다.
2. 한 스테이션에서: **Collega più postazioni**(여러 스테이션 연결)를 켜고, **Questa postazione**(이 스테이션) = principale(주 스테이션).
3. 나머지 스테이션에서: secondaria(보조), **Indirizzo della principale**(주 스테이션 주소, 예: 192.168.1.10) 입력.
4. **Nome della postazione**(스테이션 이름)은 각각 다르게(예: RUN1, MULT. 비우면 PC 이름).
5. 모두 같은 **Porta TCP**(TCP 포트, 기본 12070)와 같은 **Parola segreta**(암호 단어).
6. **Trasmettitore**(송신기): 1(런) 또는 2(멀트 / TX2).

각 스테이션의 QSO가 다른 스테이션의 로그로 들어가며, 편집과 삭제도 마찬가지입니다. 이미 QSO가 있는 로그는 첫 동기화부터 시작합니다. 연결 상태와 받은 채팅 메시지는 아래쪽 막대에 표시됩니다. 로그 옆에 공유 상태를 담은 `.multiop.json` 파일이 있습니다.

### 송신 규칙

**Regole di trasmissione**(송신 규칙)이 «Automatica (dal contest e dalla categoria)»(자동(콘테스트와 부문에서))이면, 규칙은 열린 콘테스트의 규정과 부문(4장)에서 정해집니다:

| 부문 | 콘테스트 | 규칙 |
|---|---|---|
| single-op | 전체 | 멀티 싱글(10분): 한 번에 신호 하나 |
| MULTI-OP, LIMITED 또는 UNLIMITED | 전체 | 제한 없음(멀티 멀티): 밴드당 신호 하나 |
| MULTI-OP, TWO | CQ WW, CQ WPX | 그 콘테스트의 멀티 투: 다른 밴드에서 신호 둘, 송신기당 정시 기준 1시간에 밴드 변경 8회 |
| MULTI-OP, TWO | 기타 | 일반 멀티 투(송신기당 1시간 8회) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | 멀티 싱글. 멀트 스테이션은 새 멀티플라이어에 한해 다른 밴드에서 운용, 10분 규칙 |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | 한 번에 신호 하나, 밴드당 10분, 멀트 스테이션 없음 |
| MULTI-OP, ONE | WW Digi | 한 번에 신호 하나, 1시간에 밴드 변경 최대 8회 |
| MULTI-OP, ONE | 기타 | 멀티 싱글(10분) |

창에는 열린 콘테스트에 적용되는 규칙이 표시됩니다. 목록의 다른 항목은 특정 규칙을 강제합니다.

송신하기 전마다(매크로, 음성, TUNE, CW 키보드) 스테이션이 허가를 요청합니다. 규칙상 허용되지 않으면 송신이 시작되지 않고 아래쪽 막대에 이유가 표시됩니다. TX2 스테이션은 규칙이 요구하는 경우, 입력 중인 콜사인이 새 멀티플라이어일 때만 송신합니다.

> ⚠ 주의: ARRL DX, WAE, All Asian, WW Digi의 규칙은 코드에 현행 규정으로 확인이 필요하다고 표시되어 있습니다.

## 13. 네트워크: Club Log, QRZ, 온라인 점수, WSJT-X

모두 **Impostazioni › Rete…**(설정 › 네트워크…)에서 설정합니다. OK를 누르면 연결이 다시 시작됩니다.

### 다른 프로그램(UDP)

**Messaggi UDP come N1MM**(N1MM 방식 UDP 메시지)(127.0.0.1:12060으로): 매초 RadioInfo와 스팟. HamContestMap, 로테이터, 통계 같은 프로그램용입니다. QSO는 전송 경로로 나갑니다.

**Vie d'invio dei QSO**(QSO 전송 경로): 기록한 QSO는 켜져 있는 모든 경로로 나갑니다. 경로는 원하는 만큼 만들 수 있고, 각각 형식, 주소, 포트가 있습니다(목적지가 여럿이면 «;»로 구분):

| 형식 | 대상 | 비고 |
|---|---|---|
| N1MM (XML) | HamAward의 HamConnect(127.0.0.1:12060), N1MM 및 이를 읽는 프로그램 | QSO 수정과 삭제도 보냄 |
| WSJT-X ADIF | WSJT-X에서 QSO를 받는 국 로그(예: 2237의 Log4OM), 다른 로그 인스턴스 | WSJT-X의 «Logged ADIF» 메시지와 같음 |
| ADIF | UDP로 ADIF QSO를 받는 로그 | 순수 ADIF 텍스트 |

경로의 **nominativo di stazione**(국 콜사인)는 그 경로에서 내 콜사인 대신 쓰입니다: 특별국의 콜사인을 요구하는 HamAward의 Award용입니다. 기본으로 경로가 두 개 있습니다: HamConnect/N1MM과 2237의 국 로그(꺼짐).

> ⚠ 주의: YA-CONTEST가 WSJT-X에서 받는 것과 같은 포트로 경로를 보내지 마세요: 같은 컴퓨터의 두 프로그램은 같은 포트를 들을 수 없습니다(멀티캐스트 제외). 되돌아온 YA-CONTEST 자신의 QSO는 어쨌든 무시됩니다.

**WSJT-X / JTDX / MSHV / NBMODES**(기본 꺼짐, 포트 2237): 디코딩 결과가 수신 텍스트에 나오고, WSJT-X가 기록한 QSO가 자동으로 로그에 들어갑니다(«Registrato da …» = …가 기록). 교환 정보에 로케이터가 없으면 디코딩한 로케이터를 씁니다. 같은 QSO가 두 번 오면 버립니다. 모드는 WSJT-X를 따릅니다. 포트를 다른 프로그램(JTAlert, GridTracker, 다른 로거)이 이미 쓰고 있으면 **Indirizzo multicast**(멀티캐스트 주소) 224.0.0.1을 쓰고, WSJT-X에도 같게 설정합니다(Settings › Reporting › UDP Server). 그러면 모두 받을 수 있습니다.

### 온라인 점수

**Invia il punteggio**(점수 보내기)는 n분마다(기본 5, 2~60) 한 줄에 하나씩 적은 서버(기본 contestonlinescore.com)로 점수를 보냅니다. 콜사인과 부문이 필요합니다.

### 백업

**Cartella di copia (anche cloud)**(복사 폴더(클라우드 가능)): 예를 들어 OneDrive나 Dropbox 폴더. 로그는 10 QSO마다, 그리고 10분마다 복사됩니다.

### Club Log

**Invia i QSO a Club Log**(QSO를 Club Log로 보내기)를 켜면 **DXpedition** 콘테스트에서 기록한 QSO가 바로 clublog.org로 갑니다. **Anche nei contest**(콘테스트에서도)를 켜면 모든 콘테스트에서 보냅니다. 네트워크가 없으면 QSO가 대기열에 남았다가 복구되면 전송됩니다. 필요한 것: **E-mail**, **Password**(Club Log의 «Application Password» 권장), **Nominativo del log**(로그 콜사인, 비우면 스테이션 콜사인), 그리고 Club Log 헬프데스크에 요청하면 발급되는 **Chiave API**(API 키).

**Impostazioni › Invia tutto il log a Club Log**(설정 › 로그 전체를 Club Log로 보내기)는 로그 전체를 파일 하나로 보냅니다. 처음 보낼 때나 오랫동안 네트워크가 없었을 때 씁니다.

### QRZ.com

**Cerca i nominativi su QRZ**(QRZ에서 콜사인 검색): 입력을 잠시 멈추면 입력란 아래에 이름, 도시, 로케이터, QSL 매니저, LoTW가 나타납니다. 전체 데이터는 QRZ XML 구독이 있어야 하며, 없으면 일부만 나옵니다. **Invia i QSO al logbook QRZ**(QSO를 QRZ 로그북으로 보내기, DXpedition 또는 콘테스트에서도)에는 qrz.com의 로그북 설정에서 복사하는 **Chiave API del logbook**(로그북 API 키)를 씁니다.

> ℹ 참고: 콜사인 데이터베이스 사용을 금지하는 콘테스트(WRTC)에서는 파셜 체크가 이미 교신한 콜사인만 쓰고, N+1과 QRZ는 꺼집니다.

## 14. 내보내기와 로그 제출

**File**(파일) 메뉴:

| 항목 | 파일 |
|---|---|
| Esporta Cabrillo…(Cabrillo 내보내기) | `NOMINATIVO.log`, 콘테스트 헤더와 부문, 신고 점수, QTC를 포함한 Cabrillo 3 |
| Esporta ADIF…(ADIF 내보내기) | `NOMINATIVO_CONTEST.adi` |
| Esporta EDI (VHF)…(EDI 내보내기) | 밴드마다 `NOMINATIVO_banda.edi` 파일 하나(REG1TEST), 고른 폴더에 저장 |
| Esporta CSV (Excel)…(CSV 내보내기) | `NOMINATIVO_CONTEST.csv` |
| Etichette QSL (CSV per la stampa)…(QSL 라벨, 인쇄용 CSV) | `NOMINATIVO_CONTEST_QSL.csv` |
| Riepilogo punteggio…(점수 요약) | `NOMINATIVO_CONTEST_riepilogo.txt`: 밴드별 QSO, 점수, 멀티플라이어, 중복, QTC, ODX, 총점 |

규정에 따른 Cabrillo의 특이 사항:

- LOCATION: 미국과 캐나다는 주 또는 섹션, 그 밖은 «DX». ARI Sezioni와 40/80에서는 ASC 코드(또는 NM).
- 교환 정보의 RST는 콘테스트에 있을 때만.
- 받은 일련번호는 3자리(«7» → «007»).
- IOTA 입력란이 있는 콘테스트에서 IOTA 번호는 하이픈 형식(EU-031).
- WRTC와 멀티 투에서는 송신기 열.
- CQ WW RTTY: 미국과 캐나다 밖의 스테이션은 «DX». IOTA: CATEGORY-DXPEDITION.

**가져오기.** **File › Importa Cabrillo/ADIF…**(파일 › Cabrillo/ADIF 가져오기…)는 열린 콘테스트에 QSO를 추가하며, 이미 있는 것(같은 콜사인, 밴드, 모드, 시각)은 건너뜁니다. **File › Importa definizione N1MM (.udc)…**(파일 › N1MM 정의 가져오기 (.udc)…)는 콘테스트를 추가합니다(프로필의 `contest`에 저장). UDC가 모든 것을 기술하지는 않으므로 점수와 멀티플라이어를 확인하세요.

주최 측에 로그를 제출하는 것은 주최 측 웹사이트나 이메일로, 내보낸 Cabrillo(또는 EDI) 파일을 써서 합니다.

## 15. 설정, 창별 설명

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

**Trasmissione**(송신)

| 항목 | 기본값 | 기능 |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms)(PTT → CW 지연) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms)(PTT → RTTY 지연) | 150 | 0–2000 |
| Coda del PTT (ms)(PTT 꼬리) | 30 | 0–2000 |
| Porta PTT (DTR/RTS)(PTT 포트) | 비어 있음 | 10장 |
| Manipolazione CW(CW 키잉) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer(CW / WinKeyer 포트) | 비어 있음 | 비우면 CAT 포트 |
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

**Ricezione CW**(CW 수신)

| 항목 | 기본값 | 기능 |
|---|---|---|
| Decodificatore CW(CW 디코더) | 켜짐 | 오디오 입력에서 CW 텍스트 |
| DeepCW | 있으면 켜짐 | 모델이나 ONNX Runtime이 없으면 회색(Windows 7 패키지) |
| Numeri abbreviati(축약 숫자) | 켜짐 | 받은 일련번호에서 N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz)(무선기 CW 필터) | 500 | 무선기 필터 폭: 디코더가 그 안에서 찾고 워터폴이 그것을 보여 줌 |
| Pitch CW (Hz)(CW 피치) | 600 | 무선기에 설정한 수신 CW 톤 |

**Audio**(오디오): **Ingresso (dalla radio)**(입력(무선기에서))와 **Uscita (verso la radio)**(출력(무선기로)), 기본은 기본 사운드 장치.

**Schermo**(화면): **Disegno software**(소프트웨어 렌더링)는 오래된 그래픽 드라이버에서 검은 창, 깜박임, 멈춤이 생길 때 씁니다. 다음 실행부터 적용됩니다.

**Amplificatore**(앰프): Modello(모델), Porta COM dell'ampli(앰프 COM 포트), Velocità(속도, 0 = 모델 표준), Indirizzo IP(IP 주소, 네트워크 앰프. 비우면 COM 포트), Porta di rete(네트워크 포트, 0 = 표준), Banda automatica(자동 밴드, 기본 켜짐).

**Rotore**(로테이터): Tipo(종류), Modello Hamlib rotore(로테이터 Hamlib 모델), Porta rotore(로테이터 포트), Indirizzo UDP(UDP 주소, 기본 127.0.0.1:12000).

### Rete(네트워크)

| 섹션 | 항목 |
|---|---|
| Cluster / RBN / skimmer(클러스터 / RBN / 스키머) | Cluster(클러스터: 목록 또는 자기 주소), Indirizzo tuo n. 1 e n. 2(자기 주소 1, 2), Connetti all'avvio(시작 시 연결) |
| Altri programmi(다른 프로그램) | Messaggi UDP come N1MM(N1MM 방식 UDP 메시지)와 Destinazione(대상). WSJT-X / JTDX / MSHV / NBMODES, Porta UDP(UDP 포트), Indirizzo multicast(멀티캐스트 주소) |
| Punteggio online(온라인 점수) | Invia il punteggio(점수 보내기), Ogni (minuti)(간격, 분), Server (uno per riga)(서버, 한 줄에 하나) |
| Backup(백업) | Cartella di copia(복사 폴더) |
| Club Log | Invia i QSO(QSO 보내기), Anche nei contest(콘테스트에서도), E-mail, Password, Nominativo del log(로그 콜사인), Chiave API(API 키) |
| QRZ.com | Cerca i nominativi(콜사인 검색), Utente(사용자), Password, Invia i QSO al logbook(QSO를 로그북으로 보내기), Anche nei contest(콘테스트에서도), Chiave API del logbook(로그북 API 키) |
| Multi-operatore(멀티 오퍼레이터) | Collega più postazioni(여러 스테이션 연결), Questa postazione(이 스테이션), Nome(이름), Indirizzo della principale(주 스테이션 주소), Porta TCP(TCP 포트), Parola segreta(암호 단어), Regole di trasmissione(송신 규칙), Trasmettitore(송신기) |

각 항목의 의미는 11, 12, 13장에 있습니다.

### Macro e messaggi vocali(매크로와 음성 메시지)

**Macro CW**(CW 매크로)와 **Macro RTTY**(RTTY 매크로) 섹션(각 12줄. RTTY 섹션에는 **A capo automatico**(자동 줄 바꿈)도 있음), 그리고 **Fonia (SSB)**(음성(SSB)) 섹션: 6장과 9장. 이 창은 F 버튼을 오른쪽 클릭해도 열립니다.

### Impostazioni(설정) 메뉴의 직접 항목

| 항목 | 기능 |
|---|---|
| Invio: … — cambia(Enter: … — 변경) | ESM ↔ CT/QARTest 방식 |
| Righe del log: … — cambia(로그 줄 수: … — 변경) | 전체, 최근 5, 10, 15, 20줄 |
| Tema chiaro / scuro(밝은 / 어두운 테마) | 테마 변경 |
| Scarica cty.dat e MASTER.SCP aggiornati(최신 cty.dat 및 MASTER.SCP 내려받기) | 2장 |
| Invia tutto il log a Club Log(로그 전체를 Club Log로 보내기) | 13장 |
| Apri cartella banche dati…(데이터베이스 폴더 열기…) | `dati` 폴더 |
| Apri cartella messaggi vocali…(음성 메시지 폴더 열기…) | `voce` 폴더 |
| Apri cartella dei log(로그 폴더 열기) | `log` 폴더 |

## 16. 단축키

| 키 | 기능 |
|---|---|
| Enter | ESM 또는 CT 방식 기록(5장). 로그를 클릭한 뒤에는 콜사인 입력란으로 돌아감 |
| Ctrl+Enter | 입력란이 검사를 통과하지 못해도 기록 |
| Space, Tab | 다음 입력란(이미 채워진 RST는 건너뜀) |
| Shift+Tab | 이전 입력란 |
| Ins | 상대 콜사인 + 교환 정보(음성에서는 F5 + F2) |
| + | CT 방식: F3(TU) 송신 후 기록 |
| F1–F12 | CW/RTTY 매크로 또는 음성 메시지 |
| Esc | 포커스가 어디 있든 송신 정지(TUNE과 음성 메시지 대기열 포함) |
| Ctrl+F1 / Ctrl+F2 | 콘테스트의 모드 중 다음 / 이전 모드(QARTest와 같음) |
| Alt+F1 / Alt+F2 | 콘테스트의 밴드 중 다음 / 이전 밴드 |
| Alt+F9 / Alt+F10 | CW 속도 −2 / +2 WPM |
| Ctrl+T | tune(CW에서만) |
| Ctrl+Home / Ctrl+End | 로그의 첫 / 마지막 QSO |
| Alt+E | 프로그램 종료 |
| Ctrl+A | 밴드맵 / 클러스터 표시 또는 숨기기 |
| Ctrl+B / Ctrl+Shift+B | 로테이터를 상대국 방향으로 돌림 / 로테이터 정지 |
| Alt+F3 | 입력란의 콜사인(또는 마지막 QSO)을 클러스터에 스팟 |
| Ctrl+Alt+F3 (AltGr+F3) | 셀프 스팟: 자기 콜사인을 현재 주파수로(규정이 허용하는지 확인하세요) |
| Alt+T | 클러스터에 명령 |
| Alt+N | 진행 중인 QSO에 메모(로그에 남음) |
| Ctrl+Shift+S | 선택한 QSO 또는 마지막 QSO 편집(보낸 일련번호) |
| Alt+R / Alt+S / Alt+Z / Alt+M | Punti(점수) 패널을 앞으로 가져옴(레이트, 요약, 존, 멀티플라이어) |
| Alt+W | 입력 줄 지우기 |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | 로그의 마지막 변경 취소 |
| Ctrl+Z | QTC 모드(QTC가 있는 콘테스트에서만) |
| Ctrl+K, Alt+K | CW에서는 CW 키보드, RTTY에서는 자유 텍스트 입력란 |
| Ctrl+Up / Ctrl+Down | 중복이 아닌 이전 / 다음 스팟(S&P로 전환) |
| PgUp / PgDn | CW 속도 ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | 로테이터를 상대 스테이션 쪽으로 |
| Alt+Shift+L | 로테이터, 롱 패스 |
| Del(로그에서) | 선택한 QSO 삭제 |
| Alt+H | 단축키 창(**Aiuto › Tasti rapidi** = 도움말 › 단축키 에서도) |

**Comandi nel campo nominativo**(콜사인 입력란 명령)(QARTest와 같음: 입력하고 Enter로 확정):

| 명령 | 효과 |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | 모드 변경 |
| BM | 밴드맵 표시/숨기기(= Ctrl+A) |
| RPT / NORPT | 자동 CQ 켜기/끄기: RPT가 켜져 있으면 RUN에서 F1(또는 빈 입력란에서 Enter)이 CQ를 시작하고, 메시지가 끝난 뒤 3 s 쉬고 저절로 반복합니다. 콜사인을 입력하거나, Esc, 다른 매크로, S&P로 전환, NORPT로 멈춥니다 |
| RPTn | RPT와 같되 간격이 n초(예: RPT5)이며, 설정으로 남습니다 |
| CWABBREV 또는 CWA | CW 일련번호의 약식 숫자, 명령할 때마다 다음 단계로: 없음 → 0 = T → 0 = T와 9 = N |
| NOCWABBREV 또는 NOCWA | CW 일련번호를 숫자로(599는 5NN 그대로) |
| LEADINGZERO 또는 LZ / NOLEADINGZERO 또는 NOLZ | CW 일련번호 앞자리 0 있음/없음(001 / 1) |
| IMPORTCAB | Cabrillo 또는 ADIF 로그 가져오기 |
| RUN / MULT | 멀티 오퍼레이터: 이 PC는 RUN(TX1) 또는 MULT(TX2) |
| OPON | 현재 오퍼레이터 변경(QSO에 기록됨) |
| CLEARLOG | 확인을 위해 CANCELLA를 입력한 뒤 로그의 모든 QSO 삭제 |
| SAVELOGX | 드라이브 X의 루트에 로그 사본(Windows만), 예: SAVELOGE |
| 숫자 | QSY: kHz 단위 주파수(또는 현재 밴드 안의 kHz만) |

| 마우스 | 위치 | 기능 |
|---|---|---|
| 클릭 / 오른쪽 클릭 | 모드 버튼 | 다음 모드 / 모든 모드 |
| 오른쪽 클릭 | F 버튼 | 그 키의 매크로 열기 |
| 클릭 | 표시줄의 밴드 | 그 밴드로 QSY |
| 클릭 / Ctrl+클릭 | 앰프 상태 | OPER/STBY / 경보 리셋 |
| 더블 클릭 | 로그 줄 | QSO 편집 |
| 클릭 | Check partial(파셜 체크)의 콜사인 | 콜사인 입력란으로 |
| 클릭 | 스팟 | QSY, 콜사인, S&P |
| 클릭 / Shift+클릭 / 오른쪽 클릭 | Testo ricevuto(수신 텍스트) | 콜사인 / 교환 정보 / 문자 ↔ 숫자 |
| 클릭, 휠 | 워터폴 | 7장과 8장 |

## 17. 규정: 월간 검사와 포함된 콘테스트

### 포함된 콘테스트

정의는 `data/contests/`에 있는 JSON 파일 303개입니다. Cabrillo 코드, 모드, 규칙 상태가 포함된 전체 목록은 `docs/CONTEST.md`에 있습니다. 각 정의는 공식 규정에서 가져왔으며, «da verificare»(확인 필요)로 표시된 것(약 50개)은 대회 전에 규정과 대조해야 합니다. 허용 값 목록(도, 주, 섹션, 카운티…)은 `data/lists/`에 있으며, 같은 폴더에 N1MM의 `.sec` 파일과 QARTest의 `.mlt` 파일을 추가할 수 있습니다.

### 월간 검사

한 달에 한 번, 시작 2분 뒤 방해되지 않게, 프로그램이 규정의 공식 페이지(301개 콘테스트에 주소가 있음)를 내려받아 지난번과 비교합니다. 첫 검사는 시작 상태만 기록합니다.

- **Aiuto › Controlla adesso i regolamenti**(도움말 › 지금 규정 검사): 즉시 검사(몇 분).
- **Aiuto › Regolamenti cambiati…**(도움말 › 바뀐 규정…): 마지막 검사 날짜와 페이지가 바뀐 콘테스트. 줄을 클릭하면 공식 페이지가 열립니다. 규정을 다시 확인하고, 필요하면 점수와 멀티플라이어도 확인하세요.

바뀐 규정이 있으면 아래쪽 막대에 메시지가 표시됩니다.

## 18. 문제 해결과 진단 파일

### 오류

오류는 프로필의 `diagnosi` 폴더 안 `errori.log`에 기록됩니다(**Aiuto › Apri cartella della diagnosi** = 도움말 › 진단 폴더 열기). 2 MB를 넘으면 파일이 `errori.log.1`이 되고 새 파일이 열립니다.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…**(도움말 › 진단 파일 만들기(개발자에게 보낼 용도)…)는 고른 곳에 zip을 저장하며, 내용은 다음과 같습니다:

- `sistema.txt`: 버전, 운영 체제, 프로세서, AVX2, 오디오, DeepRTTY, DeepCW, 콘테스트, QSO, 데이터베이스, 무선기.
- `errori.log`(와 `errori.log.1`).
- `impostazioni-senza-password.json`: 비밀번호, 키, 이메일, 사용자, 주소를 뺀 설정.

자동으로 전송되는 것은 없습니다. zip은 원하면 직접 보내세요.

### 자주 생기는 문제

| 문제 | 해결 방법 |
|---|---|
| «Hamlib non trovata»(Hamlib을 찾을 수 없음) | Windows: Hamlib은 패키지에 포함. Linux: `libhamlib4` 설치. macOS: Homebrew로 Hamlib 설치. 또는 **Cartella di Hamlib**(Hamlib 폴더)를 지정 |
| «La porta del CAT è aperta da Hamlib»(CAT 포트를 Hamlib이 열고 있음) | 같은 포트에서 DTR/RTS를 쓰려면 **Porta condivisa (ponte interno)**(공유 포트(내부 브리지))를 켬 |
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
| Italab | IC8TEM의 PC Controller 1K에서 |
| 오디오 | miniaudio |
| 엔티티 | AD1C의 cty.dat(country-files.com) |
| CQ 및 ITU 존 | HB9HIL/hamradio-zones-geojson(MIT) |
| 인터페이스 | Avalonia(MIT). 글꼴 Inter와 Roboto Mono(SIL Open Font License) |
| RTTY 아이디어 | MMTTY(AFC, ATC, 워터폴), G3YYD의 2Tone(레이즈드 코사인, 한쪽 톤 뮤트, Repeat Match) |
| 음성 메시지 | WavPTT 방식 |
| VHF 모듈 | ON4KST 채팅과 aircraft scatter는 NBMODES-IC8TEM에서(GPL-3, IC8TEM); ON4KST 프로토콜 형식은 DO5AMF의 KST4Contest에서(GPL-3); AirScout의 UDP 형식은 DL2ALF; 지형 Copernicus DEM(DLR, Airbus, EU/ESA) |
| 참고한 프로그램 | QARTest(IK3QAR), N1MM Logger+, CT(K1EA) |
| 콘테스트 규칙 | 주최 측 공식 규정에서 |

**Aiuto › Informazioni e crediti**(도움말 › 정보와 크레딧)는 프로그램 안에서 버전과 크레딧을 보여 줍니다.

## 20. VHF 모듈: ON4KST 채팅과 aircraft scatter

VHF 모듈은 두 번째 프로그램 **YA-CONTEST-VHF**로, VHF/UHF 콘테스트 중 두 번째 화면에서 쓰기 위한 것입니다. YA-CONTEST와 함께 설치되지만(시작 메뉴: «YA-CONTEST VHF»), YA-CONTEST가 이미 실행 중일 때만 시작됩니다. 그렇지 않으면 경고를 내고 닫힙니다. 이렇게 해서 주 프로그램을 가볍게 유지합니다.

> ℹ 참고: 두 프로그램의 연결은 로컬입니다(127.0.0.1, 포트 12071). **Impostazioni › Rete e cluster… › Collegamento modulo VHF**(설정 › 네트워크와 클러스터… › VHF 모듈 연결)에서 켭니다(기본으로 켜짐).

### YA-CONTEST에서 가져오는 것

- 내 콜사인과 로케이터, 콘테스트와 그 밴드;
- 로그: 이미 교신한 국과 그 밴드;
- 무선기의 밴드;
- 입력란에 쓰고 있는 콜사인: 채팅에 있으면 그 국이 선택국이 됩니다.

모듈에서 선택한 콜사인을 YA-CONTEST로 보낼 수 있고(**Metti nel campo**(입력란에 넣기), 또는 사용자 더블 클릭) 로테이터를 그쪽으로 돌릴 수 있습니다(**Gira il rotore**(로테이터 돌리기)).

### ON4KST 채팅

on4kst.org 계정(콜사인과 비밀번호)이 필요합니다. 모듈의 **Impostazioni…**(설정…)에 입력하세요. 비밀번호는 암호화 없이 전송되므로 채팅 전용 비밀번호를 쓰세요. 방은 밴드에 따라 자동으로 고르거나(50/70 MHz, 144/432 MHz, 마이크로파…) 직접 고릅니다.

- 왼쪽은 메시지: 나에게 온 것은 주황, 선택국의 것은 노랑, 내 것은 회색.
- 오른쪽은 사용자 목록: 로케이터, IARU 거리(km), 방위, 다음 aircraft scatter 창(✈), 이미 교신한 밴드. 현재 밴드에서 아직 교신하지 않은 국은 **초록**, 교신한 국은 **회색**, 자리에 없는 국은 기울임꼴. **Nascondi già collegati**(교신한 국 숨기기)로 목록에서 뺍니다.
- **Enter**로 메시지를 보냅니다. **Diretto alla stazione scelta**(선택국에 직접)를 켜면 그 국에게만 가는 «/cq 콜사인 …»이 됩니다.

> ⚠ 주의: 모듈은 스스로 채팅에 쓰지 않습니다: 모든 메시지는 사용자가 보냅니다.

### Aircraft scatter

국을 선택하면 모듈은 앞으로 15분 동안 두 국의 전파 수평선 위를, 경로 가까이(폭 25 km의 회랑)로 지나갈 항공기를 찾습니다. 각 항공기마다 시작, 지속 시간, 편명, 비행 고도, 경로로부터의 거리, 나와 DX에서 본 앙각을 보여 줍니다. 지금 열려 있는 창은 보라, 3분 안에 열리는 창은 빨강입니다. **Testo AS in chat**(AS 텍스트를 채팅으로)은 다음 창을 담은 메시지를 준비합니다. 다시 읽고 보내세요.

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

AirScout가 없어도 모듈은 Copernicus 디지털 모델(GLO-90, 약 90 m; 요청 시 GLO-30)로 나와 DX에서 항공기까지 지형 너머의 가시선을 확인할 수 있습니다. 타일은 **Scarica il terreno Copernicus**(Copernicus 지형 내려받기)를 켰을 때만, 경로를 따라서만 내려받으며, 프로필의 `dem` 폴더에 남습니다. **Impostazioni…**(설정…)에서 내 안테나 높이와 k 계수(기본 4/3)도 정합니다.

> ℹ 참고: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.
