# YA-CONTEST - 取扱説明書

## 1. YA-CONTEST とは

YA-CONTEST（"Yet Another CONTEST logger"）は、IC8TEM が開発した HF・VHF アマチュア無線コンテスト用のロガーです。Windows（Windows 7 SP1 から Windows 11 まで）、Linux、macOS で動作し、C#、.NET 8、Avalonia で書かれています。フリーソフトウェアで、ライセンスは GNU General Public License v3.0 またはそれ以降です。

プログラムは**ウィンドウが 1 つだけ**で、画面サイズに合わせて変化します。1024×768 のノートパソコンから 1920×1080 以上のモニターまで対応します。ウィンドウの中には、ログ、コールサイン欄とナンバー交換欄、F1–F12 のメッセージ、パーシャルチェック、得点、クラスター、地図、RTTY と CW の受信テキストとそのウォーターフォール、WAE の QTC 欄があります。

主な機能：

| 項目 | 内容 |
|---|---|
| コンテスト | `data/contests/` に 303 のコンテスト定義（CQ WW、WPX、ARRL、IARU、ARI DX、IOTA、QTC 付き WAE、RTTY コンテスト、IARU と ARI の VHF、QSO パーティー…）。N1MM の UDC 定義もインポート可能 |
| 得点 | リアルタイム計算：デュープ、マルチ、各バンドでのコールサインの状態、距離と方位、レート、ODX |
| 入力 | N1MM と同じ Enter ESM、または CT/QARTest 方式、パーシャルチェック（Master.dta、MASTER.SCP）、N+1、コールヒストリー、ロケーター、記録前のナンバー検査 |
| リグ | Hamlib による CAT（内部ブリッジ付き COM/USB ポート、または rigctld）、LAN 音声付きの Icom および Kenwood TS-890/TS-990 のネットワーク接続、PTT、TUNE |
| CW | WinKeyer、DTR/RTS 線、オーディオトーン、CAT 経由の CW。横方向ウォーターフォール付き CW デコーダーと DeepCW。CW キーボード |
| RTTY | IonoTTY エンジンによる受信（デコーダー A、B、C = DeepRTTY）、MMTTY 風の縦方向ウォーターフォール、AFC、ATC、片トーンミュート、Repeat Match。AFSK または FSK 送信 |
| SSB | WavPTT と同様に処理する WAV 音声メッセージ（音量、フィルター、コンプレッサー）、1 文字ずつ合成する音声、TCI |
| 周辺機器 | リニアアンプ（Italab、ACOM、SPE、Elecraft、PowerGenius XL）、ローテーター（Hamlib、GS-232、SPID、EasyComm、Prosistel、DCU-1、UDP） |
| ネットワーク | スキマー付き telnet クラスター、N1MM 互換 UDP、WSJT-X/JTDX/MSHV、オンラインスコア、Club Log、QRZ.com、インターロック付きマルチオペ |
| エクスポート | Cabrillo 3、ADIF、EDI（バンドごとに 1 ファイル）、CSV、QSL ラベル、集計表。Cabrillo と ADIF のインポート |
| ログの安全性 | 各 QSO は即座にディスクへ書き込み、取り消し機能、フォルダーへのバックアップ |

**主なクレジット。** RTTY エンジン：OK2ZAW の IonoTTY（GPL-3）。デコーダー C：e04 の DeepRTTY。CW デコーダー：IZ0JNY の CWKey（GPL-3）、IC8TEM と共同開発。e04 の DeepCW（MIT）、ONNX Runtime 使用。CAT とローテーター：Hamlib（LGPL）。ローテーターのプロトコルと CALL3 は IC8TEM の YA-ROT から。Icom ネットワーク接続：wfview からの移植。エンティティ：AD1C の cty.dat。CQ ゾーンと ITU ゾーンの境界：HB9HIL（MIT）。ユーザーインターフェース：Avalonia、フォントは Inter と Roboto Mono。参考にしたソフト：QARTest（IK3QAR）、N1MM Logger+、CT（K1EA）。全リストは第 19 章にあります。

> ⚠ 注意: これは試験版（0.1.x）です。コンテスト一覧で「da verificare」（要確認）と記されたコンテストの規約は、コンテスト前に公式規約と照合してください。

## 2. インストールと初回起動

### パッケージ

.NET のインストールは不要です。各パッケージに必要なものがすべて含まれています。

| パッケージ | OS | 備考 |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 ビット | Hamlib 同梱、DeepCW あり |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 ビット | 同じパッケージのインストーラー |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 以降、32 ビット | .NET 6、Hamlib 同梱、**DeepCW なし** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 以降 | 同じパッケージのインストーラー |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 ビット | Hamlib はパッケージ `libhamlib4` から |
| `YA-CONTEST-x.y.z-osx-arm64.zip` / `osx-x64.zip` | macOS Apple Silicon / Intel | Hamlib は Homebrew から。アプリは未署名 |

パッケージは GitHub のプロジェクトの *Releases* ページにあります。

**Windows。** zip の場合：フォルダーを展開して `YA-CONTEST.exe` を起動します。インストーラーの場合：画面に従って進めます（イタリア語、英語、スペイン語）。デスクトップアイコンの作成を選べます。インストーラーは管理者権限を求めるか、自分のユーザーだけにインストールするかを尋ねます。

**Linux。** 展開して `./YA-CONTEST` を起動します。リグの制御にはパッケージ `libhamlib4` が必要です。シリアルポートを使うには、ユーザーが `dialout` グループに属している必要があります。

**macOS。** 展開します。アプリは未署名なので、初回起動時にシステムが確認を求めます。Hamlib は Homebrew でインストールします。

### データフォルダー

設定、ログ、データベースはプログラムのフォルダーではなく、プロファイルフォルダーに保存されます。

| OS | プロファイルフォルダー |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux と macOS | `~/.config/YA-CONTEST` |
| ポータブル版 | プログラムフォルダー内の `profilo` |

プロファイルフォルダーの中身：

| ファイルまたはフォルダー | 内容 |
|---|---|
| `impostazioni.json` | すべての設定 |
| `log` | ログ（`.yalog`）とその日のデコードテキスト（`decodifica_AAAAMMGG.txt`） |
| `dati` | データベース：Master.dta、MASTER.SCP、コールヒストリー、CALL3、VHF ファイル |
| `voce` | 合成音声用に録音した文字と数字 |
| `WAV` | 音声メッセージのファイル |
| `contest` | インポートしたコンテスト定義（UDC） |
| `diagnosi` | `errori.log` |
| `cty.dat` | ダウンロードした cty.dat（プログラム付属のものより優先） |
| `regolamenti.json` | 最後に行った規約チェックの結果 |

**ポータブル版。** パッケージには `portable.txt.esempio` というファイルがあります。これを `portable.txt` に名前変更すると、以後、設定とログはプログラムの隣の `profilo` フォルダーに保存されます（例：USB メモリー上）。インストーラーは `portable.txt` をコピーしません。

### 初回起動

1. コールサインが未設定の場合、**Stazione**（局）ウィンドウが自動的に開きます。コールサインとロケーターを入力してください（第 15 章）。
2. **File › Nuovo contest…**（ファイル › 新規コンテスト…）：コンテストを選びます（第 4 章）。
3. **Impostazioni › Radio, keyer e audio…**（設定 › リグ、キーヤー、オーディオ…）：リグの接続、PTT、CW、RTTY、オーディオ。
4. **Impostazioni › Rete…**（設定 › ネットワーク…）：クラスター、UDP、オンラインスコア。
5. **Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati**（設定 › 最新の cty.dat と MASTER.SCP をダウンロード）。
6. 電話モードの場合：**Impostazioni › Macro e messaggi vocali…**（設定 › メッセージと音声メッセージ…）。

### データベースの更新

**Impostazioni › Scarica cty.dat e MASTER.SCP aggiornati** は、country-files.com（AD1C）から `cty.dat` を、supercheckpartial.com から `MASTER.SCP` をダウンロードします。ファイルはプロファイルに保存され、プログラムはすぐに読み直してコンテストを開き直すので、エンティティと得点が再計算されます。何が更新されたかは下部のバーにメッセージで表示されます。

**Impostazioni › Apri cartella banche dati…**（設定 › データベースフォルダーを開く…）は `dati` フォルダーを開きます。次のファイルを手動でコピーできます：

| ファイル | 用途 |
|---|---|
| `*.dta` (Master.dta) | パーシャルチェック。名前に「VHF」を含むものは VHF データベースとして扱われます |
| `*.scp` (MASTER.SCP) | パーシャルチェックと N+1。RTTY のデコーダー C はコールサインの補正に使います |
| `*history*.txt` | コールヒストリー：コールサインの既知のナンバー。名前がコンテストコードで始まる場合（例：`CQWWCW_history.txt`）、そのコンテストのみで有効 |
| `CALL3*` | コールサインのロケーター（VHF） |
| `*VHF*.csv` | コールサインのロケーター（VHF） |
| `*EME*.txt` | EME 局のロケーター |

データベースは起動時にバックグラウンドで読み込まれます。

## 3. メインウィンドウ

上から順に：

| 領域 | 内容 |
|---|---|
| メニューバー | File、Modifica、Impostazioni、Aiuto（ファイル、編集、設定、ヘルプ）。右側にコンテスト名、コールサイン、UTC 時計 |
| リグ表示帯 | 周波数、モードボタン、RUN/S&P、TUNE、リグの状態。右側にコンテストのバンド |
| パネル領域 | ログ、受信テキスト、QTC、パーシャルチェック、得点、クラスター、地図 |
| 入力行 | コールサイン、ナンバー交換欄、3 行の情報表示。右側に 3 行 × 4 列の F1–F12 メッセージ |
| ステータスバー | QSO、得点、マルチ、QTC、ODX、レート。スコア。リニアアンプ。右側に送信テキストとメッセージ |

### リグ表示帯

- **周波数**（kHz）、リグから読み取ります。
- **モードボタン**。クリック：コンテストのモードのうち次のモードへ。右クリック：すべてのモード（CW、SSB、RTTY、PSK、FT8、FT4、FM）。規約にないモードには「non previsto dal regolamento: QSO a 0 punti」（規約外：QSO は 0 点）と表示されます。
- **RUN / S&P**。クリック：両者を切り替え（Alt+U でも可）。RUN ではボタンが黄色になります。
- **TUNE**：チューニング用のキャリア（第 10 章）。チューニング中はボタンの色が変わり、秒数をカウントします。
- **リグの状態**：リグ名と接続状態、スプリット、RIT、キーヤーと CW 速度、ローテーターの方位、RTTY のエラー。
- **コンテストのバンド**（右側、最大 10）。使用中のバンドは強調表示されます。入力中のコールサインについて、他のバンドは色分けされます：マルチ、新規、デュープ（取り消し線）。バンドをクリック：現在のモードでそのバンドで最後に使った周波数へ QSY。なければ代表的な周波数へ。

### ステータスバー

左側：`QSO`、`Punti`（得点）、`Molt.`（マルチ）、`QTC`、`ODX`（VHF）、直近 10 QSO の `Rate`（レート）。続いて大きな文字のスコアとリニアアンプの状態。右側：最後の送信テキスト（`TX: …`、電話では `▶ F1 …`）とプログラムのメッセージ。メッセージは 8 秒後に消えます。

### 自動レイアウト

**Impostazioni › Disposizione pannelli…**（設定 › パネルの配置…）が「automatica」（自動、既定値）のとき、配置はウィンドウの幅を Caratteri e dimensione（フォントとサイズ）で選んだ倍率で割った値によって決まります：

| 幅 | 配置 |
|---|---|
| 1200 px 未満（コンパクト） | 左にログ、デジタルモードではその下に受信テキスト。右にタブ：Check、QTC、Punti、Cluster、Mappa（チェック、QTC、得点、クラスター、地図） |
| 1200–1700 px（中） | ログ、固定の Check partial（パーシャルチェック）、タブ（VHF コンテストでは Mappa、QTC、Punti、Cluster） |
| 1700 px 超（ワイド） | 左に Cluster（VHF コンテストでは幅広の Mappa）。中央にログ、その下に受信テキストと QTC を横並び。右上に Check、右下にタブ |

**Testo ricevuto**（受信テキスト）欄は、デジタルモード（RTTY、PSK、FT8、FT4）と、デコーダーをオンにした CW でのみ表示されます。**QTC** 欄は QTC のあるコンテスト（WAE）でのみ表示されます。ロケーターを使うコンテストでは、地図はロケーター地図になります。

**ログの行数。** ログの行を右クリックすると、その QSO の編集ウィンドウが開きます（OK で保存、キャンセルで元のまま。どちらの場合も得点は最初から再計算されます）。ログの空白部分を右クリックすると、表示する行数（全行、直近 5、10、15、20 行）を選ぶメニューが開きます。 **Impostazioni › Righe del log: … — cambia**（設定 › ログの行数：… — 切替）は、全行、直近 5、10、15、20 行を順に切り替えます。数値を選ぶとログはその行数分の高さになり、残りの領域は受信テキストとウォーターフォールに使われます。

### ゾーン別カスタムレイアウト

**Impostazioni › Disposizione pannelli…** で **Personalizzata**（カスタム）にチェックを入れ、各パネルのゾーンを選びます：

| ゾーン | 位置 |
|---|---|
| Sinistra（左） | 左の列 |
| Centro（中央） | 中央の上部 |
| Centro in basso（中央下） | 中央の下部 |
| Destra in alto（右上） | 右の列の上 |
| Destra in basso（右下） | 右の列の下 |
| Nascosto（非表示） | パネルを表示しない |

| パネル | 既定のゾーン |
|---|---|
| Log（ログ） | Centro |
| Testo RTTY/CW（RTTY/CW テキスト） | Centro in basso |
| QTC | Centro in basso |
| Check partial（パーシャルチェック） | Destra in alto |
| Punti（得点） | Destra in basso |
| Cluster（クラスター） | Sinistra |
| Mappa（地図） | Destra in basso |

同じゾーンに置いた複数のパネルはタブになります。空のゾーンは消えます。中央がない場合は最後の列が残りの領域を使います。ゾーン間の仕切りはマウスでドラッグでき、サイズは次回起動時にも保持されます。**Ripristina le zone di serie**（既定のゾーンに戻す）で上の表の状態に戻ります。

> ℹ 注: QTC を「Nascosto」（非表示）にしていても、WAE では Ctrl+Z で既定のゾーンに戻ります。

### フォントとサイズ

**Impostazioni › Caratteri e dimensione…**（設定 › フォントとサイズ…）：

| 項目 | 機能 |
|---|---|
| Interfaccia（インターフェース） | メニュー、パネル、ボタン、ウィンドウのフォント。既定は Inter（同梱、スラッシュ付きゼロ）。システムのフォントも選択可 |
| Spaziatura fissa（等幅） | コールサイン、ナンバー交換欄、ログ、受信テキストのフォント。既定は Roboto Mono（同梱、スラッシュ付きゼロ） |
| Dimensione（サイズ） | 80、90、100、110、125、140、160 %：テキストを含むウィンドウ全体を拡大・縮小 |
| Anteprima（プレビュー） | 等幅フォントでのテスト行 |

インターフェースのフォントは次回起動時から完全に反映されます。サイズと等幅フォントはすぐに反映されます（一部の欄は次回起動時から）。

**Tema chiaro / scuro**（ライト／ダークテーマ、Impostazioni メニュー）は色をすぐに切り替えます。既定はダークテーマです。

### パネル

**ログ。** 列：UTC、Banda（バンド）、Modo（モード）、Nominativo（コールサイン、デュープには「(dupe)」）、Inviato（送信ナンバー）、続いてコンテストのラベルを付けた受信項目ごとの列、Pt（得点）、Molt.（新規マルチ。1 QSO で複数の場合は「×2」「×3」）。行をダブルクリック：QSO の編集。Del：選択した QSO を削除。ログをクリックした後でもそのまま入力すれば、英字、数字、Enter はコールサイン欄に戻ります。

**パーシャルチェック。** 4 つのグループ：入力中の文字列を含む MASTER.SCP/Master.dta のコールサイン（完全一致は色付き）、**N+1**（1 文字だけ異なるコールサイン。モードごとの典型的な誤りの順に並べる）、**Nel log**（ログ内：似たコールサインの最近の QSO。現在のバンドのものは灰色）、**Call history / locatore**（コールヒストリー／ロケーター）。コールサインをクリック：コールサイン欄に入ります。

**得点。** バンド別の表：QSO、得点、マルチの種類ごとの列。続いて合計、スコア、計算式、デュープ、直近 10 QSO と 100 QSO のレート、経過時間。

**バンドマップとクラスター。** 現在のバンドの直近 30 分間のスポットを周波数順に表示します（第 11 章）。

**地図。** パネルのドロップダウンメニューで 3 つの表示を選べます：**Locatori (VHF)**（ロケーター）、**Zone CQ**（CQ ゾーン）、**Zone ITU**（ITU ゾーン）。最初の表示はコンテストによって決まります。

- ロケーター：交信済みのグリッドは緑、250、500、750、1000 km の円、QSO ごとの線（最長の ODX は黄色）、ローテーターの方向、検索中の局は紫の小さな四角、下部に ODX を表示。Stazione（局）に自局のロケーターが必要です。
- ゾーン：交信済みゾーンを緑、入力中のコールサインのゾーンを黄色で表示した世界地図。下部に「zone lavorate: n/40」（交信済みゾーン、または n/90）。

## 4. コンテストを開く、Cabrillo のヘッダー

### 新規コンテスト

**File › Nuovo contest…**（ファイル › 新規コンテスト…）はコンテスト一覧を開きます。**Cerca**（検索）欄に名前または Cabrillo コードの一部を入力します。各行には名前、Cabrillo コード、モード、開催時期、規約のバージョンが表示されます。**Apri**（開く）またはダブルクリック：新しいログでコンテストが開き、ログフォルダーに `CODICE_AAAAMMGG_HHMM.yalog` が作られます。

起動時、プログラムは最後のコンテストと最後のログを開き直します。ログを指定せずにコンテストを開いた場合、ファイルは `CODICE_AAAA.yalog` になります。

**File › Apri log…**（ファイル › ログを開く…）は既存の `.yalog` ログを開きます。コンテストはファイル名（最初の「_」より前の部分）から判断されます。

コンテストを開くと：

- 現在のモードがコンテストのモードにない場合、コンテストの最初のモードに切り替わります。
- バンドがコンテストのバンドでない場合、コンテストのバンドに移ります。
- ナンバー交換欄とログの列は規約に従います。
- ヘッダー情報と部門は、そのコンテスト用に保存した値に戻ります。

### ログファイル

`.yalog` ログは追記専用のテキストファイルです。入力、編集、削除、QTC はそれぞれ 1 行としてすぐにディスクへ書き込まれます。PC の電源が落ちても、失われるのは最大で入力中の QSO だけです。クラッシュで途中まで書かれた行は、読み直し時にスキップされます。**Impostazioni › Apri cartella dei log**（設定 › ログフォルダーを開く）でフォルダーを開きます。

### このコンテストのデータと部門

**Impostazioni › Dati e categoria di questo contest…**（設定 › このコンテストのデータと部門…）には、Cabrillo、EDI、オンラインスコアのヘッダーがあります。値はコンテストごとに保存され、初回は現在使用中の値から始まります。

| 項目 | 機能 |
|---|---|
| Nome, Email, Club（名前、メール、クラブ） | ログのヘッダー |
| Operatori (multi-op)（オペレーター、マルチオペ） | オペレーターのコールサイン |
| Operatore（オペレーター） | SINGLE-OP、MULTI-OP、CHECKLOG |
| Assistenza（アシスト） | NON-ASSISTED、ASSISTED（クラスター、RBN、スキマーを使う場合） |
| Banda（バンド） | ALL またはシングルバンド（VHF/UHF/SHF も可、例：20M、2M、432） |
| Potenza（出力） | HIGH、LOW、QRP（上限は規約による） |
| Modo（モード） | MIXED、CW、SSB、RTTY、DIGI、FM。シングルモードのコンテストではそのモードが適用されます |
| Trasmettitori（送信機） | ONE（マルチシングル）、TWO（マルチツー）、LIMITED、UNLIMITED（マルチマルチ）、SWL |
| Stazione（局） | FIXED、PORTABLE、MOBILE、ROVER、ROVER-LIMITED、ROVER-UNLIMITED、EXPEDITION、HQ、SCHOOL、EXPLORER |
| Overlay（オーバーレイ） | —、CLASSIC、ROOKIE、YOUTH、TB-WIRES、NOVICE-TECH、OVER-50 |
| Tempo（時間） | —、6-HOURS、8-HOURS、12-HOURS、24-HOURS（規約で定められている場合のみ） |

部門はマルチオペで送信ルールを選ぶ際にも使われます（第 12 章）。IOTA では保存済みの DXPEDITION という語はそのまま残ります。

## 5. QSO の入力

### コールサイン欄とナンバー交換

コールサインを入力します。すべて自動的に大文字になります。3 文字以上になると、入力欄の下に 3 行が表示されます：

1. エンティティ、大陸、CQ ゾーン、距離（km）と方位。
2. **DOPPIO su questa banda**（このバンドでデュープ、灰色）、または **Nuovo moltiplicatore: …**（新規マルチ、黄色）、または **Nuovo · n punti**（新規 · n 点）。
3. QRZ.com が有効な場合、名前、市町村、ロケーター、QSL マネージャー、LoTW（第 13 章）。

ナンバー交換欄はコンテストによって、また規約で定められていればコールサイン（例：W/VE か DX か）によって変わります。RST 欄は自動的に 599（電話では 59）が入ります。CQ ゾーンと ITU ゾーンの欄は cty.dat から入ります。ゾーンを修正した場合は、その値が保持されます。コールヒストリーは空欄を既知のナンバーで埋めます。

**欄の移動。** Space または Tab：次の欄。前方へ移動するときは、入力済みの RST 欄を飛ばします。Shift+Tab：前の欄。

**短縮数字。** **Numeri abbreviati**（短縮数字）がオンのとき（既定、第 15 章）、シリアルナンバーに N = 9、T または O = 0、A = 1 と入力できます。「1TN」は入力中に 109 になります。ログには数字で記録されます。

### Enter：ESM または CT/QARTest 方式

メニュー項目 **Impostazioni › Invio: … — cambia**（設定 › Enter：… — 切替）で 2 つの方式を切り替えます。既定は ESM です。

**ESM（N1MM と同じ）**、RUN 時：

| 状況 | Enter の動作 |
|---|---|
| コールサイン欄が空 | F1（CQ） |
| コールサインがデュープ | F6（QSO B4） |
| ナンバー未完成 | F5 + F2（相手のコールサインとナンバー）、フォーカスは次の欄へ |
| ナンバー完成 | F3（TU）を送り QSO を記録 |

S&P 時：

| 状況 | Enter の動作 |
|---|---|
| コールサイン欄が空 | 何もしない |
| ナンバー未完成 | F4（自局コールサイン）、フォーカスは次の欄へ |
| ナンバー完成 | F2（ナンバー）を送り記録 |

電話では F5 + F2 は 2 つの音声メッセージを PTT を入れたまま続けて送出します。

**CT/QARTest 方式**：ナンバーが揃っていれば Enter で QSO を記録します。Ins = 相手のコールサインとナンバー、+ = F3（TU）を送り記録。

**Ins** キーは ESM 方式でも「相手のコールサイン + ナンバー」を送ります。

### 記録前の検査

記録する前に、プログラムは各欄を検査します：

| 欄 | 検査内容 |
|---|---|
| ロケーター | 6 文字（または 8 文字。規約で認められていれば 4 文字）、有効であること |
| 4 文字のグリッド | 有効であること（例：JN61） |
| シリアルナンバー | 数字のみ、最大 5 桁 |
| CQ ゾーン | 1–40 |
| ITU ゾーン | 1–90 |
| 一覧付きの欄 | 値が許可された一覧（県、州、セクション…）にあること |

不正な欄があると QSO は記録されません。メッセージで問題点が示され、フォーカスがその欄に移ります。**Ctrl+Enter** で強制的に記録します。

さらに、ログチェックで多い誤りに対する**ソフト警告**があります：

- コールサインがデータベースになく、似たコールサインがある（「forse …」＝もしかして…）。
- そのコールサインの既知のロケーターと異なる。
- シリアルナンバーが直近 2 時間に受信したものよりかなり大きい（10 QSO 以上が必要）。
- VHF で距離が 1500 km を超える。

1 回目の Enter で警告が表示されます（黄色で「Invio di nuovo per registrare」＝もう一度 Enter で記録）。2 回目の Enter で QSO が記録されます。

### コールサイン欄のコマンド

入力して Enter を押します：

| 入力 | 動作 |
|---|---|
| kHz 単位の周波数（例：`14025.3`） | その周波数へ QSY |
| 1000 未満の周波数（例：`025.3`） | 同じバンド内で QSY：現在の MHz 部分を保持 |
| `CW`、`SSB`、`USB`、`LSB`、`RTTY`、`FT8`、`FT4`、`PSK` | モード変更 |

### デュープ、マルチ、得点

得点は QSO、編集、削除のたびに自動で再計算されます。デュープは「(dupe)」付きでログに残り、0 点です。送信するシリアルナンバーはこれまでに送った最大値 + 1 なので、削除後も重複しません。距離計算のある VHF コンテストでは、シリアルナンバーはバンドごとです。

### ログの修正

| 操作 | 方法 |
|---|---|
| QSO の編集 | 行をダブルクリック、または **Modifica › Modifica QSO selezionato**（編集 › 選択した QSO を編集） |
| QSO の削除 | 行で Del、または **Modifica › Cancella QSO selezionato**（編集 › 選択した QSO を削除） |
| 最後の変更の取り消し | **Ctrl+Shift+Z**、または **Modifica › Annulla ultima modifica al log**（編集 › ログの最後の変更を取り消す） |
| 入力行のクリア | **Alt+W** |

**Modifica QSO**（QSO の編集）ウィンドウ：

| 項目 | 機能 |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss)（UTC 時刻） | QSO の時刻 |
| Frequenza (kHz)（周波数） | バンドは周波数から再計算されます |
| Modo（モード） | QSO のモード |
| Nominativo（コールサイン） | |
| Scambio ricevuto (separato da spazi)（受信ナンバー、スペース区切り） | 空の項目は「-」と書くと、後の項目の位置がずれません |
| Progressivo inviato（送信シリアルナンバー） | 番号を変えて送信ナンバーに触れなければ、送信ナンバーも更新されます |
| Scambio inviato（送信ナンバー） | Cabrillo に出力される形（例：599 015） |

編集はコピーに対して行われ、ログの QSO は OK を押したときだけ変更されます。取り消しは、ログを開いてから行った入力、編集、削除に有効です。

## 6. F1–F12 メッセージ

F1–F12 キー（または入力行の右のボタン）は現在のモードのメッセージを送ります：CW、RTTY（PSK など他のデジタルモードも含む）、SSB・FM・AM では音声メッセージ。ボタンにはメッセージのラベルが表示されます。

**ボタンを右クリック**：**Macro e messaggi vocali**（メッセージと音声メッセージ）が、そのキーとモードの欄を開いた状態で表示されます。

### 既定のメッセージ

| キー | CW | RTTY | SSB（ラベル） |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio（ナンバー） |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call（自局コール） |
| F5 | `!` | `!` | Suo call（相手コール） |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### 変数

| 変数 | 置き換わる内容 |
|---|---|
| `*` または `{MYCALL}` | 自局のコールサイン |
| `!` または `{CALL}` | 入力欄のコールサイン |
| `#` または `{NR}` | 送信するシリアルナンバー（3 桁） |
| `{EXCH}` | コンテストに応じた送信ナンバー |
| `{LOC}` | 自局のロケーター |
| `{WIPE}` | 送信しない：入力行をクリア |
| `{SPOT}` | 送信しない：入力欄のコールサインを現在の周波数でクラスターへスポット |
| `<` と `>`（CW のみ） | その位置から速度 +2 または −2 WPM。メッセージの終わりで元の速度に戻る |
| `{CR}`（RTTY のみ） | その位置で改行 |

CW では 599 は常に 5NN になります。シリアルナンバーの 0 と 9 は **Numeri tagliati in CW**（CW のカットナンバー）の設定に従って省略されます（第 15 章）。

### RTTY の自動改行

メッセージウィンドウの RTTY セクションに **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)**（自動改行 — 各 RTTY メッセージの前後で改行（推奨））があり、既定でオンです。各メッセージは新しい行から始まり、改行で終わります。MMTTY やコンテストソフトと同様に、受信側では送信ごとに別の行で表示されます。オフにすると、テキストの後にスペースを付けて送るだけになります。

### N1MM のメッセージのインポート

**File › Importa macro N1MM (.mc)…**（ファイル › N1MM メッセージのインポート (.mc)…）は 1 つまたは複数の `.mc` ファイルを読み込みます。最初のセクション（RUN）の F1–F12 キーを使い、その後の S&P メッセージは読み込みません。グループは次のように判定します：WAV を含むファイルや名前に「SSB」を含むファイル → 音声メッセージ。名前に「Digi」または「RTTY」を含むか、本文に `{TX}` がある → RTTY。それ以外 → CW。N1MM の変数は変換され（`{SENTRST}` → 599、`#` → `{NR}`）、YA-CONTEST が知らない変数は削除されます。

## 7. CW

### 送信

キーヤーは **Impostazioni › Radio, keyer e audio › Manipolazione CW**（設定 › リグ、キーヤー、オーディオ › CW キーイング）で選びます：

| 選択 | 送信方法 |
|---|---|
| none | キーヤーなし |
| winkeyer | 選択したポートの WinKeyer。速度、ウェイト、PTT タイミングは YA-CONTEST から設定 |
| dtr / rts | シリアルポートの DTR 線または RTS 線（内部ブリッジにより CAT と同じポートも可） |
| audio | リグのオーディオ入力へ CW トーンを送る。リグは USB/AM/FM のまま |
| cat | Hamlib が対応していれば、CW を CAT 経由でリグが生成 |

DTR/RTS で PTT がキーヤーと同じ線を使う場合、別の PTT は使いません。

**速度。** PgUp / PgDn：±2 WPM、キーヤーにも即座に反映（10〜60 WPM）。速度は保存されます。メッセージ内の `<` と `>` で一時的に変更できます。

**ウェイト。** **Peso del CW**（CW ウェイト）：50 = 標準（長点 = 短点 3 個分）、大きいほど符号が重くなります。範囲は 25〜75。DTR/RTS、WinKeyer、audio に有効です。

**Esc** はフォーカスがどこにあっても送信をすぐに止めます。

送信テキストは **Testo ricevuto**（受信テキスト）欄に赤字で、新しい行に、**送出に合わせて 1 文字ずつ**表示されます（WinKeyer と DTR/RTS キーヤーの場合。CAT 経由の CW では送信開始時に全文）。これは欄が表示されているとき（CW でデコーダーがオン）に限ります。**Esc** で中断すると、どこまで送ったかがわかります。

### CW キーボード（Ctrl+K または Alt+K）

CW 時のみ。**Ctrl+K** または **Alt+K** で小さな **Tastiera CW**（CW キーボード）ウィンドウが開きます：

- 開くと PTT が入ります（マルチオペとリニアアンプのチェックの後）。
- 入力した文字はすぐに送出されます。削除しても送信済みの文字は取り消せません。
- **Enter**、またはもう一度 **Ctrl+K** / **Alt+K** で、キューの最後の文字の後にウィンドウを閉じて PTT を切ります。
- **Esc** は送信をすぐに止めて閉じます。
- 送ったテキストは送出に合わせて受信テキストに赤字で表示されます。

RTTY では **Ctrl+K** / **Alt+K** はカーソルをフリーテキスト欄へ移します（RTTY の章を参照）。

CW キーヤーの設定が必要です。他のモードでは「Tastiera CW: passa prima in CW」（CW キーボード：先に CW に切り替えてください）と表示されます。

### 受信：デコーダーとウォーターフォール

**Decodificatore CW**（CW デコーダー）がオン（既定）の場合、CW モードでは **Testo ricevuto** 欄にリグのオーディオ入力からデコードしたテキストが表示され、その上に**横方向ウォーターフォール**が表示されます。デコーダーは IZ0JNY の CWKey に由来します。

- デコーダーは **Filtro CW della radio**（リグの CW フィルター、既定 500 Hz）の範囲内で **Pitch CW**（CW ピッチ、既定 600 Hz）付近の信号を捕捉し、追従します。
- **DeepCW**（e04 のニューラルネットワーク、IZ0JNY が移植）は、弱い信号や QSB のある信号を格段によく解読します。テキストは約 2 秒遅れます。速度と捕捉は従来のデコーダーのものを使います。Windows 7 用パッケージには含まれません。
- 欄のステータス行には、速度（捕捉するまでは「~」付き）、デコード中の周波数、ピッチ、SNR、DeepCW が有効かどうかが表示されます。

**CW ウォーターフォール。** 時間は左から右へ流れ（現在が右端）、周波数は縦方向です。デコード中の信号の帯域が強調表示され、その下にデコードした文字が符号に合わせて表示されます。

| マウス | 効果 |
|---|---|
| トレースをクリック | 無線機接続時は無線機が信号へ移動し、信号がピッチに乗る（ゼロビート）；無線機なしではデコーダーがその周波数へ移動 |
| トレースを右クリック | スプリット：送信周波数がクリックした信号へ、受信はそのまま；ピッチの線を右クリック＝スプリット解除 |
| ホイール | 表示秒数（3〜20）：秒数が少ないほど速く流れ、符号が太くなる |
| Ctrl + ホイール | 輝度 |
| Shift + ホイール | 強い信号の白：0 ではスケールが緑で止まる |

欄のタイトルにあるドロップダウンメニューで表示秒数を選べます：3、5、8、10、15、20 秒（既定 10）。選択は保存されます。

デコードしたテキストには時刻が表示されません。UTC 時刻付きのテキストは `log/decodifica_AAAAMMGG.txt` ファイルに保存されます。

## 8. RTTY

### 送信

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY**（設定 › リグ、キーヤー、オーディオ › RTTY 送信）：

| 選択 | 送信方法 |
|---|---|
| afsk | オーディオトーン（マークとスペース）をサウンドカード、LAN 音声、または TCI からリグへ送る |
| fsk-dtr | シリアルポートの DTR 線で FSK |
| fsk-rts | RTS 線で FSK |
| fsk-uart | シリアルポートから 45.45 ボーで FSK |

**Tono mark**（マーク周波数、既定 2125 Hz。古いリグでは 1275 も可）と **Shift**（シフト、既定 170 Hz）は、AFSK 送信と受信の両方に適用されます。

**DTR/RTS による FSK とポートの共用。** FSK ポートは **Porta FSK**（FSK ポート）で選んだものです。空欄の場合は線制御 PTT のポート、それもなければ DTR/RTS の CW のポート（例：COM2 のインターフェース）、それもなければ CAT のポートを使います。これで FSK、CW、PTT を同じポートにまとめられます。FSK を選んだのに線やポートが使えない場合、プログラムは**送信せず**、その旨を表示します。リグが RTTY モードのままだと、AFSK の音声ではマークしか出ないためです。

**Ritardo PTT → RTTY**（PTT → RTTY 遅延、既定 150 ms）：最初の文字の前の待ち時間です。AFSK ではマークのトーンを送り、FSK では PTT を入れてマークに保ちます。受信側が同期でき、最初の文字が欠けません。

送信テキストは **Testo ricevuto**（受信テキスト）欄に赤字で、新しい行に、**送出に合わせて**表示されます。FSK ではキーヤーが送るとおり 1 文字ずつ、AFSK では送信のタイミング（PTT 遅延、マークのトーン、45.45 ボーで 1 文字約 165 ms）に合わせて表示します。**Esc** で止めると、エコーも送信が止まった位置で止まります。`decodifica_AAAAMMGG.txt` ファイルには `[TX]` と記録されます。

### RTTY フリーテキスト

受信テキストの下に、RTTY 時のみ、MMTTY の送信ウィンドウのようなフリーテキスト入力用の 2〜3 行の欄があります：

| キー | 機能 |
|---|---|
| Enter | 入力したテキストを送信し（RTTY メッセージの自動改行がオンなら前後に改行付き）、欄を空にする |
| Shift+Enter | 送信せずに欄の中で改行 |
| Esc | 欄を空にする |
| Ctrl+K、Alt+K | RTTY ではカーソルを欄へ移す |

### 受信

RTTY では **Testo ricevuto** 欄に OK2ZAW の IonoTTY エンジンのテキストが表示され、その上に MMTTY や IonoTTY と同様のスペクトラムと**縦方向ウォーターフォール**があります。欄のタイトル部分：

| コントロール | 機能 |
|---|---|
| ステータス行 | シフト、トーン対の中心（AFC のずれ量付き）、SNR、同期中／探索中、反転、除外トーン |
| decoder: C (DeepRTTY) / A / B | 表示するデコーダー。選択は次回起動時も保持（既定 C） |
| AFC | デコーダーがトーン対の中心に ±60 Hz の範囲で追従（オフ：±20 Hz）。既定でオン |
| ATC | 2 つのトーンのレベルをそろえる：選択性フェージング（片方のトーンが消える）でも文字が欠けない。既定でオン |
| { } | Repeat Match のオン／オフ。既定でオン |

AFC、ATC、{ } はすぐに反映され、保存されます。

### 3 つのデコーダー

| デコーダー | 内容 |
|---|---|
| A | **raised cosine**（レイズドコサイン）トーンフィルター（−6 dB = ボーレート）を使う IonoTTY のデコーダー。2Tone と同様 |
| B | 移動和、ATC、ベイズ推定タイミングを使う IonoTTY のデコーダー。フラッターとフェージングに強い |
| C | **DeepRTTY**、e04 のニューラルネットワーク：45.45 Bd、170 Hz では群を抜いて最良 |

デコーダー C は 45.45 Bd、シフト 170 Hz でのみ動作します。動作しない場合（シフトが異なる）や片方のトーンを除外している場合は、C を選んでいても A を表示します。MASTER.SCP があれば、デコーダー C はコールサインの補正に使います。AVX2 のない PC で 1〜2 プロセッサーの場合、デコーダー C は軽量モードで動作します（テキストは約 4 秒遅れ）。

テストベンチでの測定（2026 年 12 月、文字誤り率）：ホワイトノイズ下で C は −6 dB まで誤りなし、−9 dB で 2 %。一方 A と B は強い信号でも 4〜14 % を取りこぼします。A が C に勝つ唯一のケースは、信号のすぐ隣に 60 Hz 離れた CW がある場合です。レイズドコサインは A の平均誤り率を 16.1 % から 15.4 % に下げますが、B では悪化するため A のみに使っています。

### RTTY ウォーターフォール

周波数は横方向です。上部がスペクトラム（1 目盛り 10 dB）、その下がウォーターフォールで、最新の行が一番上です。オレンジの線はマーク（実線）とスペース（破線）で、±0.8 ボーの帯が付きます。緑の三角は AFC が実際に信号を追っている位置を示します（同期していて SNR が 6 dB 以上のとき）。マウスの下には、クリックしたときマークとスペースが来る位置を示す 2 本の破線と、周波数（Hz）が表示されます。右下：AFC、SNR、信号が反転していれば REV、表示幅。

**表示幅。** サウンドカードまたは LAN 音声では、表示範囲は**トーン対を中心に 600 Hz** です（ホイール：600、500、350 Hz）。リグ側ですでにフィルターが掛かっており、RTTY フィルターは狭いためです。0–3000 Hz の全帯域は SDR で必要になりますが、現時点では SDR はまだ受信ソースとして使えません。

| マウス | 効果 |
|---|---|
| 2 本のトレースの中間をクリック | 同調：クリックした点を中心にマークとスペースが移動 |
| トーン（マークまたはスペース）をクリック | そのトーンを**除外**（2Tone 式ミュート）。片方のトーンに QRM があるときに有効：もう片方でデコード |
| 除外したトーン、またはトーン対の中心を再度クリック | トーンが復帰：再び両方でデコード |
| 右クリック | HAM トーン：設定のマーク周波数とシフトに戻す |
| ホイール | 表示幅（上 = 狭く） |
| Ctrl + ホイール | 輝度 |
| Shift + ホイール | コントラスト |

表示幅、輝度、コントラストは保存されます。除外したトーンは灰色で覆われ、ラベルに「✕」が付きます。ミュートはデコーダー A と B に有効です。

### Repeat Match

2Tone（G3YYD）のアイデアです。コンテストではコールサインやナンバーが繰り返されます（「IC8TEM IC8TEM」、「599 123 123」）。同じ語が再び来ると、複数のコピーを合成します：A と B では**ビット単位**（ビットの LLR）、C では**文字単位**（ネットワークの信頼度）。合成した語は、直前に受信したものと異なる場合、表示した語の末尾に水色で**{ } で囲んで**表示します。対象は 3 文字以上の語で、直近 12 語の中から探します。

### クリック可能なテキスト、数字と文字

| テキスト上のマウス | 効果 |
|---|---|
| 語をクリック | コールサイン欄へ |
| Shift + クリック | ナンバー交換欄へ |
| 数字、6 文字のロケーター、または Q…P の文字だけでできた語をクリック | ナンバー交換欄へ |
| ドラッグ | 選択。クリックすると選択範囲を使う |
| 語を右クリック | 文字 ↔ 数字（例：「TOO」→「599」、「QPQ」→「101」）。もう一度で受信時の状態に戻る |

右クリックで変換した語はオレンジで表示されます。

**数字の取りこぼし（FIGS 抜け）。** RTTY では数字が文字で届くことがあります。キーボード上段の 10 文字（Q W E R T Y U I O P）が数字の 1…0 に対応します。数値欄（RST、シリアルナンバー、ゾーン…）に送った値は自動的に変換されますが、結果がその欄として妥当な場合（RST 5x9、CQ ゾーン 1–40…）に限ります。英字の欄とコールサイン欄では何も変わりません。値は RST を飛ばして、最初の空いているナンバー交換欄（または 599/59 の欄）に入ります。

### WAE の RTTY での QTC

QTC モードが有効（Ctrl+Z）で欄が「Ricezione」（受信）のとき、受信テキストの `hhmm NOMINATIVO numero` という行が自動的に QTC 表に入ります（第 9 章）。

## 9. SSB、音声メッセージ、QTC

### WavPTT 方式の音声メッセージ

SSB、FM、AM では、F1–F12 キーがそれぞれ 1 つの WAV ファイルを PTT を入れて再生します。送信中に押したキーは**キュー**に入ります：50 ms の間を置き、PTT は入ったままです。**Esc** は中断してキューを空にします。

**Impostazioni › Macro e messaggi vocali…**（設定 › メッセージと音声メッセージ…）の Fonia（電話）セクション：

| 項目 | 機能 |
|---|---|
| Volume（音量） | 対数：0 = 無音、1 ≈ ファイルそのまま（既定）、50 ≈ ×32、100 = ×1000。最大値を超えるピークは制限されます |
| Filtro（フィルター） | なし、300–2700 Hz（既定）、500–2400 Hz、500–2100 Hz：4 次バターワース・バンドパス、コンプレッサーの後段 |
| Compressore（コンプレッサー） | Spento（オフ）、3（既定）… 13 dB：2:1。強いピークをその dB 分下げ、同じ dB 分を持ち上げる |
| Ritardo PTT → voce (ms)（PTT → 音声遅延） | PTT を入れてからメッセージ開始までの待ち時間。0–300（既定 100） |

キーごとに **SSB F1…F12** の行があります：

| 要素 | 機能 |
|---|---|
| Etichetta（ラベル） | ボタン上のテキスト |
| Testo（テキスト） | メッセージ内容のメモ |
| File WAV（WAV ファイル） | ファイル。**…** で選ぶと、プロファイルの `WAV` フォルダーにコピーされます |
| ▶ | 既定のサウンドカードで試聴。PTT なし、選択した音量、フィルター、コンプレッサーを適用 |
| ■ | 試聴を停止 |
| composta（合成） | ファイルの後に、コールサインを 1 文字ずつ読み上げる |

**合成音声。** プロファイルの `voce` フォルダー（**Impostazioni › Apri cartella messaggi vocali…**＝設定 › 音声メッセージフォルダーを開く…）に、文字と数字ごとの録音を置きます：`a.wav` … `z.wav`、`0.wav` … `9.wav`、斜線「/」用の `stroke.wav`。「composta」を付けたメッセージは、これらの録音で入力欄のコールサインを読み上げます。

> ℹ 注: Linux と macOS ではファイル名の大文字・小文字が区別されます。小文字を使ってください（`a.wav`）。

**TCI。** **Audio e PTT via TCI**（TCI 経由のオーディオと PTT、第 10 章）を使うと、メッセージはサウンドカードではなく TCI 経由で SunSDR/ExpertSDR リグに送られます（PTT を含む）。

送信中、F ボタンには右下に `▶ Fn etichetta` が表示されます。ファイルがない場合はプログラムがその旨を表示します。

### QTC（WAE）

WAE コンテストでは **QTC (WAE)** 欄で QTC を送受信します。**Ctrl+Z** で QTC モードのオン／オフを切り替えます（欄そのものからも可能）。欄がタブに入っている場合は、そのタブが前面に出ます。

| 要素 | 機能 |
|---|---|
| Stazione（局） | QTC を交換する相手。有効化時に入力欄のコールサインが入る |
| Serie/n（シリーズ/件数） | シリーズ番号と行数（例：12/7） |
| Invio / Ricezione（送信／受信） | QTC を送るか受けるか |
| 情報行 | その局と交換した QTC 数と残り数（規約の上限、WAE では 10） |
| 10 行 | hhmm、コールサイン、番号 |
| Prepara dal log（ログから準備） | まだ QTC として送っていない QSO（相手局自身とのものを除く）で、残り上限まで行を埋める。シリーズを入力し Invio に切り替える |
| Trasmetti righe（行を送信） | `QTC serie serie` と各行を送信 |
| Registra serie（シリーズを記録） | QTC を記録し、行を空にする |

記録前に次を検査します：相手局のコールサイン、実際に入力した行数と一致する「番号/行数」形式のシリーズ、有効な hhmm 時刻（3 桁は先頭に 0 を付けて 4 桁に）、番号があること、局ごとの上限。QTC は得点と Cabrillo に反映されます。

## 10. リグ、PTT、TUNE、ネットワーク接続リグ、リニアアンプ、ローテーター

すべて **Impostazioni › Radio, keyer e audio…**（設定 › リグ、キーヤー、オーディオ…）で設定します。OK を押すと接続がすぐに再開されます。各項目は第 15 章で説明しています。

### リグの接続

| 接続 | 用途 |
|---|---|
| nessuna radio（リグなし） | 周波数とモードは手動で変更 |
| porta COM / USB (Hamlib)（COM/USB ポート） | YA-CONTEST 内蔵の Hamlib。**Porta condivisa**（ポート共用）では YA-CONTEST がポートを開き、Hamlib は内部ブリッジを経由します：CAT、PTT、CW、FSK を同じポートにまとめられます（例：IC-7300） |
| Icom in rete LAN（LAN 接続の Icom） | RS-BA1 のプロトコル。wfview と同様：YA-CONTEST が UDP ログインし、Hamlib がローカルブリッジ経由で CI-V を送受信 |
| Kenwood TS-890 / TS-990 in rete LAN（LAN 接続の Kenwood） | KNS：YA-CONTEST がログインし、Hamlib がローカルブリッジ経由で CAT を送受信 |
| rigctld esterno（外部 rigctld） | Hamlib のデーモン。指定したアドレス（既定 127.0.0.1:4532） |

リグの一覧は読み込んだ Hamlib ライブラリから取得します（読めない場合は `data/hamlib_rigs.csv` から）：Icom、Kenwood、Yaesu、Elecraft、FlexRadio、Apache が先頭、続いて他のメーカー。最初の数文字を入力すると検索できます。括弧内の数字は Hamlib のモデル番号です。

リグが応答しない場合、プログラムは自動的に再試行します。読み取った周波数は表示帯に表示されます。リグのモードはプログラムのモードを変更します（FT8/FT4 のみのコンテスト、または WSJT-X が有効な場合、DATA/USB は FT8/FT4 として扱います）。プログラムはバンドとモードごとに最後の周波数を記憶します。

**RIT。** Ctrl+PgUp / Ctrl+PgDn：RIT ±100 Hz（最大 ±9900 Hz）。リグの状態に表示されます。

### LAN 音声付きネットワーク接続リグ

ネットワーク接続の Icom と Kenwood では、IP アドレス、ポート（0 = 標準：Icom 50001、Kenwood 60000）、リグのユーザー名とパスワードを入力します。**Audio dalla rete**（ネットワーク音声）を使うと、受信（CW、RTTY、ウォーターフォール）と、AFSK・音声メッセージ・TUNE の送信が LAN 経由になり、サウンドカードは不要です。Icom：リグのオーディオストリーム（ポート 50003）。Kenwood：KNS VoIP（UDP ポート 60001。リグのメニューで変調ソースを LAN にします）。

> ⚠ 注意: ネットワーク音声は検証中です。フォーマットは wfview と open890 から取っています。Kenwood では、他のプログラム（ARCP-890）がリグに接続していると、リグは接続を拒否します。

### PTT と遅延

| PTT | 方法 |
|---|---|
| cat | リグへの CAT コマンド |
| dtr / rts | **Porta PTT**（PTT ポート）の線。空欄 = CW が DTR/RTS ならその CW のポート（例：DTR = CW、RTS = PTT）、それ以外は CAT のポート |
| vox | プログラムからは何も送らない |

| 遅延 | 既定 | 機能 |
|---|---|---|
| Ritardo PTT → CW（PTT → CW 遅延） | 50 ms | PTT から最初の CW 符号までの待ち時間（リグとリニアのリレー） |
| Ritardo PTT → RTTY（PTT → RTTY 遅延） | 150 ms | 最初の文字の前にマークのトーン（AFSK）またはマークで PTT を保持（FSK） |
| Ritardo PTT → voce（PTT → 音声遅延） | 100 ms | メッセージウィンドウで設定。PTT がすでに待った分を差し引いて数える |
| Coda del PTT（PTT テール） | 30 ms | メッセージ終了後も PTT を保持する時間 |

### TUNE

**TUNE** ボタンは **TUNE (secondi)**（TUNE 秒数、既定 5、1〜60）の秒数だけキャリアを送信します。もう一度 TUNE を押すか Esc で停止します。

| モード | 送信内容 |
|---|---|
| CW、SSB | リグを CW にしてキーダウン。audio キーヤーでは CW ピッチの連続トーンを送り、リグは SSB のまま |
| CAT 経由の CW のみ | RTTY でマーク上の固定キャリア、PTT 使用 |
| RTTY | AFSK ではマークのトーンのみ。FSK では PTT を入れ、線をマークで休止 |

チューニングが終わると、リグは元のモードに戻ります。

### リニアアンプ

リグウィンドウの **Amplificatore**（リニアアンプ）セクション：

| 機種 | 接続 |
|---|---|
| Italab (Silent Remote Control ITB) | COM、115200 |
| ACOM S シリーズ（500S…2020S） | COM、9600 |
| ACOM 2000A | COM、1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA | COM 115200、またはネットワーク |
| Elecraft KPA500 | COM、38400 |
| Elecraft KPA1500 | COM 38400、またはネットワーク |
| FlexRadio PowerGenius XL | ネットワーク |

状態は下部のバーに表示されます：OPER/STBY/TX、バンド、出力、SWR、温度、故障があればその内容（⚠ 付き、警告色）。状態を**クリック**：OPER/STBY。**Ctrl+クリック**：アラームのリセット。**Banda automatica**（自動バンド切替）では、リニアはリグのバンドに追従します。送信中は切り替えません。

> ⚠ 注意: リニアアンプのプロトコルは、公式ドキュメントに基づいて作ったシミュレーターで試験したもので、実機では試験していません。詳細は `docs/AMPLIFICATORI.md`、`docs/ITALAB.md`、`docs/ACOM.md` にあります。

### ローテーター

| 種類 | 接続 |
|---|---|
| hamlib | ローテーターの Hamlib モデル、ポート |
| gs232、spid、easycomm、prosistel、dcu1 | シリアルポート |
| pstrotator | PstRotator または YA-ROT への UDP コマンド（既定 127.0.0.1:12000） |
| n1mm | N1MM の UDP 形式（ポート 12040） |

**Alt+L** はローテーターをコールサイン欄の局の方向へ回します（エンティティの方位またはロケーターから）。**Alt+Shift+L** はロングパス。方位はリグの状態とロケーター地図に表示されます。

## 11. クラスターとスポット

**Impostazioni › Rete…**（設定 › ネットワーク…）の **Cluster / RBN / skimmer**（クラスター／RBN／スキマー）セクションで、一覧からノードを選びます：CW/RTTY スキマー付きの公開ノード 58 か所（ファイル `data/clusters.csv`）。先頭が RBN サーバー、続いてイタリアのノード、ヨーロッパのノード、その他の地域。名前の横にスキマーの種類が表示されます。または 2 つの**自分のアドレス**（host:port）のいずれかを選びます。**Connetti all'avvio**（起動時に接続）をオンにすると、自局のコールサインで接続します。既定はオフです。

| 運用 | 推奨ノード |
|---|---|
| CW コンテスト | CW スキマー付きの近くのノード |
| RTTY コンテスト | `telnet.reversebeacon.net:7000`、または RTTY が有効なクラスター（CC Cluster `SET/SKIMMER`、DXSpider `SET/SKIMMER CW RTTY`） |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

コンテスト中、RBN のスポットは毎分数百件に達します。サーバー側でフィルターを掛けた近くのノードが適しています。フィルターのコマンドは `docs/CLUSTER.md` にあります。

### バンドマップ

**Bandmap e cluster**（バンドマップとクラスター）パネルは、現在のバンドの直近 30 分間のスポット（最大 120 件）を周波数順に表示します：

- マルチは黄色、新規は水色、デュープは灰色で取り消し線。状態はログが変わるたびに再計算されます。
- コンテスト外のバンドのスポットは取り込みません。コンテスト外のモードのスポットは表示しません（モードはスポットに記されたもの、なければ周波数から推定）。
- スポットを**クリック**：N1MM と同様に、QSY、コールサインを入力欄へ、S&P に切り替え。
- **Ctrl+Up / Ctrl+Down**：デュープを飛ばして、バンド上の前または次のスポットへ。

クラスターがない場合、パネルには「Cluster non collegato: Impostazioni › Rete.」（クラスター未接続：設定 › ネットワーク）と表示されます。

**スポットの送信。** メッセージ `{SPOT}`（既定は CW の F10）は、入力欄のコールサインについて `DX frequenza nominativo` を送ります。

## 12. マルチオペ

ネットワーク上の複数の YA-CONTEST が、送信インターロック付きでログを共有します。設定は **Impostazioni › Rete…**（設定 › ネットワーク…）の **Multi-operatore (più PC in rete)**（マルチオペ（ネットワーク上の複数 PC））セクションで行います。

1. すべてのステーションで同じコンテストを開きます。
2. 1 台のステーションで：**Collega più postazioni**（複数ステーションを接続）をオン、**Questa postazione**（このステーション）= principale（メイン）。
3. 他のステーションでは：secondaria（サブ）、**Indirizzo della principale**（メインのアドレス、例：192.168.1.10）を入力。
4. **Nome della postazione**（ステーション名）はそれぞれ別の名前にします（例：RUN1、MULT。空欄 = PC 名）。
5. すべてで **Porta TCP**（TCP ポート、既定 12070）と **Parola segreta**（合言葉）を同じにします。
6. **Trasmettitore**（送信機）：1（ラン）または 2（マルチ / TX2）。

各ステーションの QSO は他のステーションのログに届きます。編集と削除も同様です。すでに QSO のあるログは最初の同期から始まります。接続状態と受信したチャットメッセージは下部のバーに表示されます。ログの隣に、共有状態を記録した `.multiop.json` ファイルがあります。

### 送信ルール

**Regole di trasmissione**（送信ルール）を「Automatica (dal contest e dalla categoria)」（自動（コンテストと部門から））にすると、ルールは開いているコンテストの規約と部門（第 4 章）から決まります：

| 部門 | コンテスト | ルール |
|---|---|---|
| single-op | すべて | マルチシングル（10 分）：同時に 1 信号 |
| MULTI-OP、LIMITED または UNLIMITED | すべて | 制限なし（マルチマルチ）：バンドごとに 1 信号 |
| MULTI-OP、TWO | CQ WW、CQ WPX | そのコンテストのマルチツー：異なるバンドで 2 信号、送信機ごとに毎正時区切りの 1 時間あたりバンド変更 8 回まで |
| MULTI-OP、TWO | その他 | 一般的なマルチツー（送信機ごとに 1 時間 8 回まで） |
| MULTI-OP、ONE | CQ WW、CQ WPX、ARRL DX | マルチシングル。マルチステーションは新規マルチに限り別バンドで運用可、10 分ルール |
| MULTI-OP、ONE | IARU HF、WAE、All Asian | 同時に 1 信号、バンドごとに 10 分、マルチステーションなし |
| MULTI-OP、ONE | WW Digi | 同時に 1 信号、1 時間あたりバンド変更 8 回まで |
| MULTI-OP、ONE | その他 | マルチシングル（10 分） |

ウィンドウには開いているコンテストに適用されるルールが表示されます。一覧の他の項目を選ぶと、特定の規則を強制します。

送信の前（メッセージ、音声、TUNE、CW キーボード）には毎回、ステーションが許可を求めます。ルール上許されない場合は送信が始まらず、下部のバーに理由が表示されます。TX2 ステーションは、ルールで求められる場合、入力中のコールサインが新規マルチのときだけ送信します。

> ⚠ 注意: ARRL DX、WAE、All Asian、WW Digi のルールは、コード内で現行規約との照合が必要と記されています。

## 13. ネットワーク：Club Log、QRZ、オンラインスコア、WSJT-X

すべて **Impostazioni › Rete…**（設定 › ネットワーク…）で設定します。OK で接続が再開されます。

### 他のプログラム（UDP）

**Messaggi UDP come N1MM**（N1MM 互換 UDP メッセージ、既定でオン、宛先 127.0.0.1:12060）：QSO ごとの contactinfo、毎秒の RadioInfo、スポット。HamContestMap、ローテーター、統計ソフトなどで使います。

**WSJT-X / JTDX / MSHV / NBMODES**（既定でオフ、ポート 2237）：デコード結果が受信テキストに表示され、WSJT-X で記録した QSO が自動的にログに入ります（「Registrato da …」＝… により記録）。ナンバーにロケーターが含まれない場合は、デコードしたロケーターを使います。同じ QSO が 2 回届いた場合は破棄します。モードは WSJT-X に従います。ポートがすでに他のプログラム（JTAlert、GridTracker、他のロガー）で使われている場合は、**Indirizzo multicast**（マルチキャストアドレス）224.0.0.1 を使い、WSJT-X 側も同じにします（Settings › Reporting › UDP Server）。こうすれば全員が受信できます。

### オンラインスコア

**Invia il punteggio**（スコアを送信）は、n 分ごと（既定 5、2〜60）に、1 行に 1 つずつ書いたサーバー（既定 contestonlinescore.com）へスコアを送ります。コールサインと部門が必要です。

### バックアップ

**Cartella di copia (anche cloud)**（コピー先フォルダー（クラウド可））：例えば OneDrive や Dropbox のフォルダー。ログは 10 QSO ごと、10 分ごとにコピーされます。

### Club Log

**Invia i QSO a Club Log**（QSO を Club Log へ送信）をオンにすると、**DXpedition** コンテストで記録した各 QSO がすぐに clublog.org へ送られます。**Anche nei contest**（コンテストでも）をオンにすると、すべてのコンテストで送ります。ネットワークがないときは QSO がキューに残り、回復すると送信されます。必要なのは **E-mail**、**Password**（Club Log の「Application Password」を推奨）、**Nominativo del log**（ログのコールサイン、空欄 = 局のコールサイン）、そして Club Log のヘルプデスクに申請して発行される **Chiave API**（API キー）です。

**Impostazioni › Invia tutto il log a Club Log**（設定 › ログ全体を Club Log へ送信）は、ログ全体を 1 ファイルで送ります。初回送信時や、長時間ネットワークがなかった後に使います。

### QRZ.com

**Cerca i nominativi su QRZ**（QRZ でコールサインを検索）：入力が少し止まると、入力欄の下に名前、市町村、ロケーター、QSL マネージャー、LoTW が表示されます。完全なデータには QRZ の XML 購読が必要で、なければ一部のみです。**Invia i QSO al logbook QRZ**（QSO を QRZ ログブックへ送信、DXpedition またはコンテストでも）には、qrz.com のログブック設定からコピーする **Chiave API del logbook**（ログブックの API キー）を使います。

> ℹ 注: コールサインデータベースの使用を禁止しているコンテスト（WRTC）では、パーシャルチェックは交信済みのコールサインのみを使い、N+1 と QRZ はオフになります。

## 14. エクスポートとログの提出

**File**（ファイル）メニュー：

| 項目 | ファイル |
|---|---|
| Esporta Cabrillo…（Cabrillo をエクスポート） | `NOMINATIVO.log`。コンテストのヘッダーと部門、申告スコア、QTC を含む Cabrillo 3 |
| Esporta ADIF…（ADIF をエクスポート） | `NOMINATIVO_CONTEST.adi` |
| Esporta EDI (VHF)…（EDI をエクスポート） | バンドごとに 1 つの `NOMINATIVO_banda.edi`（REG1TEST）、選んだフォルダーに保存 |
| Esporta CSV (Excel)…（CSV をエクスポート） | `NOMINATIVO_CONTEST.csv` |
| Etichette QSL (CSV per la stampa)…（QSL ラベル、印刷用 CSV） | `NOMINATIVO_CONTEST_QSL.csv` |
| Riepilogo punteggio…（スコア集計表） | `NOMINATIVO_CONTEST_riepilogo.txt`：バンド別の QSO、得点、マルチ、デュープ、QTC、ODX、スコア |

Cabrillo の特記事項（各規約に従う）：

- LOCATION：米国とカナダは州またはセクション、その他は「DX」。ARI Sezioni と 40/80 では ASC コード（または NM）。
- ナンバーの RST はコンテストで定められている場合のみ。
- 受信シリアルナンバーは 3 桁（「7」→「007」）。
- IOTA 欄のあるコンテストでは、IOTA 番号はハイフン付きの形式（EU-031）。
- WRTC とマルチツーでは送信機の列。
- CQ WW RTTY：米国とカナダ以外の局は「DX」。IOTA：CATEGORY-DXPEDITION。

**インポート。** **File › Importa Cabrillo/ADIF…**（ファイル › Cabrillo/ADIF のインポート…）は、開いているコンテストに QSO を追加します。既存のもの（同じコールサイン、バンド、モード、時刻）は飛ばします。**File › Importa definizione N1MM (.udc)…**（ファイル › N1MM 定義のインポート (.udc)…）はコンテストを追加します（プロファイルの `contest` に保存）。UDC はすべてを記述しないので、得点とマルチを確認してください。

主催者へのログ提出は、主催者のウェブサイトまたは電子メールで、エクスポートした Cabrillo（または EDI）ファイルを使って行います。

## 15. 設定（ウィンドウごと）

### Stazione（局）

| 項目 | 機能 |
|---|---|
| Nominativo（コールサイン） | 自局のコールサイン |
| Locatore (6 caratteri)（ロケーター、6 文字） | 距離、方位、VHF コンテスト用 |
| Zona CQ, Zona ITU（CQ ゾーン、ITU ゾーン） | 変更のたびにコールサインから算出（cty.dat）。別のゾーンから運用する場合のみ変更 |
| Sezione / stato (ARRL, RAC…)（セクション／州） | 米国とカナダは州またはセクション。その他はすべて「DX」で、自動的に入ります |
| Provincia（県） | 県の略号（例：NA）：ARI DX、40/80、イタリアのコンテスト |
| Codice ASC Sezione ARI（ARI 支部 ASC コード） | 例：C08。ARI Sezioni と 40/80 の LOCATION 欄に入る。空欄 = 非会員（NM） |
| Club e numero socio（クラブと会員番号） | クラブのコンテスト用（例：INORC 123、MF 456）。空欄 = シリアルナンバー |
| Riferimento IOTA（IOTA 番号） | 島から運用する場合のみ（例：EU-031） |
| Potenza (W)（出力） | |
| Antenna（アンテナ） | |

OK でコンテストが開き直され、得点が再計算されます。

### Radio, keyer e audio（リグ、キーヤー、オーディオ）

**Radio (CAT con Hamlib)**（リグ（Hamlib による CAT））

| 項目 | 既定 | 機能 |
|---|---|---|
| Collegamento（接続） | nessuna radio（リグなし） | 第 10 章 |
| Radio（リグ） | | Hamlib の一覧から機種を選択 |
| Porta COM del CAT（CAT の COM ポート） | | COM/USB ポートの場合のみ |
| Indirizzo IP della radio（リグの IP アドレス） | | LAN 接続の場合のみ |
| Porta di rete（ネットワークポート） | 0 | 0 = 標準（Icom 50001、Kenwood 60000） |
| Utente della radio（リグのユーザー） | | Icom：リグのネットワークメニューのユーザー。Kenwood：管理者または KNS ユーザー |
| Password della radio（リグのパスワード） | | |
| Audio dalla rete（ネットワーク音声） | オフ | LAN 経由の音声受信と送信 |
| Account Kenwood（Kenwood アカウント） | 管理者 | オフ = KNS 登録ユーザー（TS-990S はアカウントが 1 つのみ） |
| Velocità（速度） | 19200 | CAT ポートのボーレート |
| Porta condivisa (ponte interno)（ポート共用（内部ブリッジ）） | オン | CAT、PTT、キーイングが同じポートにある場合に必要 |
| Indirizzo rigctld（rigctld のアドレス） | 127.0.0.1:4532 | |
| Cartella di Hamlib（Hamlib のフォルダー） | 空欄 | 空欄 = プログラムフォルダーと標準パスの libhamlib |

**Trasmissione**（送信）

| 項目 | 既定 | 機能 |
|---|---|---|
| PTT | cat | cat、dtr、rts、vox |
| Ritardo PTT → CW (ms)（PTT → CW 遅延） | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms)（PTT → RTTY 遅延） | 150 | 0–2000 |
| Coda del PTT (ms)（PTT テール） | 30 | 0–2000 |
| Porta PTT (DTR/RTS)（PTT ポート） | 空欄 | 第 10 章 |
| Manipolazione CW（CW キーイング） | none | none、winkeyer、dtr、rts、audio、cat |
| Porta CW / Winkeyer（CW / WinKeyer ポート） | 空欄 | 空欄 = CAT のポート |
| Velocità CW (WPM)（CW 速度） | 28 | 10–60。以後は PgUp/PgDn で変更 |
| Peso del CW（CW ウェイト） | 50 | 25–75 |
| Audio e PTT via TCI（TCI 経由のオーディオと PTT） | オフ | SunSDR / ExpertSDR：音声メッセージ、AFSK、RTTY の TUNE を TCI 経由で、PTT を含む |
| Indirizzo TCI (host:porta)（TCI アドレス） | 127.0.0.1:40001 | |
| TUNE (secondi)（TUNE 秒数） | 5 | 1–60 |
| Numeri tagliati in CW（CW のカットナンバー） | solo 5NN | 送信シリアルナンバーに「solo 5NN」（5NN のみ）、「5NN, 0 → T」、「5NN, 0 → T, 9 → N」（例：001 → TT1） |
| Trasmissione RTTY（RTTY 送信） | afsk | afsk、fsk-dtr、fsk-rts、fsk-uart |
| Porta FSK（FSK ポート） | 空欄 | 第 8 章 |
| Tono mark (Hz)（マーク周波数） | 2125 | 300–3000 |
| Shift (Hz)（シフト） | 170 | 50–1000 |

**Ricezione CW**（CW 受信）

| 項目 | 既定 | 機能 |
|---|---|---|
| Decodificatore CW（CW デコーダー） | オン | オーディオ入力から CW テキストを解読 |
| DeepCW | 利用可能ならオン | モデルまたは ONNX Runtime がない場合は灰色（Windows 7 パッケージ） |
| Numeri abbreviati（短縮数字） | オン | 受信シリアルナンバーで N = 9、T = 0、A = 1 |
| Filtro CW della radio (Hz)（リグの CW フィルター） | 500 | リグのフィルター幅：デコーダーはその範囲を探し、ウォーターフォールはそれを表示 |
| Pitch CW (Hz)（CW ピッチ） | 600 | リグで設定した受信 CW の音程 |

**Audio**（オーディオ）：**Ingresso (dalla radio)**（入力（リグから））と **Uscita (verso la radio)**（出力（リグへ））。既定は既定のサウンドデバイス。

**Schermo**（画面）：**Disegno software**（ソフトウェア描画）は、古いビデオドライバーで黒い画面、ちらつき、フリーズが起きる場合に使います。次回起動時から有効です。

**Amplificatore**（リニアアンプ）：Modello（機種）、Porta COM dell'ampli（リニアの COM ポート）、Velocità（速度、0 = 機種の標準）、Indirizzo IP（IP アドレス、ネットワーク接続のリニア。空欄 = COM ポート）、Porta di rete（ネットワークポート、0 = 標準）、Banda automatica（自動バンド切替、既定でオン）。

**Rotore**（ローテーター）：Tipo（種類）、Modello Hamlib rotore（ローテーターの Hamlib モデル）、Porta rotore（ローテーターのポート）、Indirizzo UDP（UDP アドレス、既定 127.0.0.1:12000）。

### Rete（ネットワーク）

| セクション | 項目 |
|---|---|
| Cluster / RBN / skimmer（クラスター／RBN／スキマー） | Cluster（クラスター：一覧または自分のアドレス）、Indirizzo tuo n. 1 e n. 2（自分のアドレス 1 と 2）、Connetti all'avvio（起動時に接続） |
| Altri programmi（他のプログラム） | Messaggi UDP come N1MM（N1MM 互換 UDP メッセージ）と Destinazione（宛先）。WSJT-X / JTDX / MSHV / NBMODES、Porta UDP（UDP ポート）、Indirizzo multicast（マルチキャストアドレス） |
| Punteggio online（オンラインスコア） | Invia il punteggio（スコアを送信）、Ogni (minuti)（間隔、分）、Server (uno per riga)（サーバー、1 行に 1 つ） |
| Backup（バックアップ） | Cartella di copia（コピー先フォルダー） |
| Club Log | Invia i QSO（QSO を送信）、Anche nei contest（コンテストでも）、E-mail、Password、Nominativo del log（ログのコールサイン）、Chiave API（API キー） |
| QRZ.com | Cerca i nominativi（コールサインを検索）、Utente（ユーザー）、Password、Invia i QSO al logbook（QSO をログブックへ送信）、Anche nei contest（コンテストでも）、Chiave API del logbook（ログブックの API キー） |
| Multi-operatore（マルチオペ） | Collega più postazioni（複数ステーションを接続）、Questa postazione（このステーション）、Nome（名前）、Indirizzo della principale（メインのアドレス）、Porta TCP（TCP ポート）、Parola segreta（合言葉）、Regole di trasmissione（送信ルール）、Trasmettitore（送信機） |

各項目の意味は第 11、12、13 章にあります。

### Macro e messaggi vocali（メッセージと音声メッセージ）

**Macro CW**（CW メッセージ）と **Macro RTTY**（RTTY メッセージ）セクション（各 12 行。RTTY セクションには **A capo automatico**（自動改行）もあり）、および **Fonia (SSB)**（電話（SSB））セクション：第 6 章と第 9 章。このウィンドウは F ボタンの右クリックでも開きます。

### Impostazioni（設定）メニューの直接項目

| 項目 | 機能 |
|---|---|
| Invio: … — cambia（Enter：… — 切替） | ESM ↔ CT/QARTest 方式 |
| Righe del log: … — cambia（ログの行数：… — 切替） | 全行、直近 5、10、15、20 行 |
| Tema chiaro / scuro（ライト／ダークテーマ） | テーマを切り替え |
| Scarica cty.dat e MASTER.SCP aggiornati（最新の cty.dat と MASTER.SCP をダウンロード） | 第 2 章 |
| Invia tutto il log a Club Log（ログ全体を Club Log へ送信） | 第 13 章 |
| Apri cartella banche dati…（データベースフォルダーを開く…） | `dati` フォルダー |
| Apri cartella messaggi vocali…（音声メッセージフォルダーを開く…） | `voce` フォルダー |
| Apri cartella dei log（ログフォルダーを開く） | `log` フォルダー |

## 16. ショートカットキー

| キー | 機能 |
|---|---|
| Enter | ESM または CT 方式の記録（第 5 章）。ログをクリックした後はコールサイン欄に戻る |
| Ctrl+Enter | 欄が検査に通らなくても記録 |
| Space、Tab | 次の欄（入力済みの RST は飛ばす） |
| Shift+Tab | 前の欄 |
| Ins | 相手のコールサイン + ナンバー（電話では F5 + F2） |
| + | CT 方式：F3（TU）を送り記録 |
| F1–F12 | CW/RTTY メッセージまたは音声メッセージ |
| Esc | フォーカスの位置にかかわらず送信を停止（TUNE と音声メッセージのキューも） |
| Alt+W | 入力行をクリア |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | ログの最後の変更を取り消す |
| Ctrl+Z | QTC モード（QTC のあるコンテストのみ） |
| Ctrl+K、Alt+K | CW では CW キーボード、RTTY ではフリーテキスト欄 |
| Ctrl+Up / Ctrl+Down | デュープでない前／次のスポット（S&P に切り替え） |
| PgUp / PgDn | CW 速度 ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | ローテーターを相手局の方向へ |
| Alt+Shift+L | ローテーター、ロングパス |
| Del（ログ上） | 選択した QSO を削除 |
| Ctrl+F1 | ショートカットキーのウィンドウ（**Aiuto › Tasti rapidi**＝ヘルプ › ショートカットキー からも） |

| マウス | 場所 | 機能 |
|---|---|---|
| クリック / 右クリック | モードボタン | 次のモード / すべてのモード |
| 右クリック | F ボタン | そのキーのメッセージを開く |
| クリック | 表示帯のバンド | そのバンドへ QSY |
| クリック / Ctrl+クリック | リニアの状態 | OPER/STBY / アラームのリセット |
| ダブルクリック | ログの行 | QSO を編集 |
| クリック | Check partial（パーシャルチェック）のコールサイン | コールサイン欄へ |
| クリック | スポット | QSY、コールサイン、S&P |
| クリック / Shift+クリック / 右クリック | Testo ricevuto（受信テキスト） | コールサイン / ナンバー / 文字 ↔ 数字 |
| クリック、ホイール | ウォーターフォール | 第 7 章と第 8 章 |

## 17. 規約：毎月のチェックと収録コンテスト

### 収録コンテスト

定義は `data/contests/` にある 303 の JSON ファイルです。Cabrillo コード、モード、ルールの状態を含む全一覧は `docs/CONTEST.md` にあります。各定義は公式規約に基づいています。「da verificare」（要確認）と記されたもの（約 50）は、コンテスト前に規約と照合してください。許可される値の一覧（県、州、セクション、郡…）は `data/lists/` にあります。同じフォルダーに N1MM の `.sec` ファイルや QARTest の `.mlt` ファイルを追加できます。

### 毎月のチェック

月に 1 回、起動の 2 分後に、作業の邪魔をせずに、プログラムは規約の公式ページ（301 のコンテストにアドレスあり）をダウンロードし、前回と比較します。初回のチェックでは開始時の状態を記録するだけです。

- **Aiuto › Controlla adesso i regolamenti**（ヘルプ › 今すぐ規約をチェック）：すぐにチェック（数分）。
- **Aiuto › Regolamenti cambiati…**（ヘルプ › 変更された規約…）：最後のチェックの日付と、ページが変わったコンテスト。行をクリックすると公式ページが開きます。規約を確認し、必要なら得点とマルチも確認してください。

変更された規約がある場合、下部のバーにメッセージが表示されます。

## 18. トラブルと診断ファイル

### エラー

エラーはプロファイルの `diagnosi` フォルダーの `errori.log` に書き込まれます（**Aiuto › Apri cartella della diagnosi**＝ヘルプ › 診断フォルダーを開く）。2 MB を超えるとファイルは `errori.log.1` になり、新しいファイルが作られます。

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…**（ヘルプ › 診断ファイルを作成（開発者に送付用）…）は、選んだ場所に zip を保存します。内容：

- `sistema.txt`：バージョン、OS、プロセッサー、AVX2、オーディオ、DeepRTTY、DeepCW、コンテスト、QSO、データベース、リグ。
- `errori.log`（と `errori.log.1`）。
- `impostazioni-senza-password.json`：パスワード、キー、メールアドレス、ユーザー名、アドレスを除いた設定。

自動的には何も送信されません。zip は必要に応じて自分で送ってください。

### よくあるトラブル

| 症状 | 対処 |
|---|---|
| 「Hamlib non trovata」（Hamlib が見つからない） | Windows：Hamlib はパッケージに含まれています。Linux：`libhamlib4` をインストール。macOS：Homebrew で Hamlib をインストール。または **Cartella di Hamlib**（Hamlib のフォルダー）を指定 |
| 「La porta del CAT è aperta da Hamlib」（CAT ポートは Hamlib が開いている） | 同じポートで DTR/RTS を使うには **Porta condivisa (ponte interno)**（ポート共用（内部ブリッジ））をオンにする |
| Linux でシリアルポートが開けない | ユーザーを `dialout` グループに追加 |
| FSK の RTTY が送信されない | FSK のポートと線を確認するか、AFSK を選ぶ |
| 「WSJT-X non collegato」（WSJT-X 未接続） | ポート 2237 が他のプログラムで使われています：マルチキャストアドレス 224.0.0.1 を使う |
| CW デコーダーが使えない | オーディオ入力が使用中の可能性：プログラムは 5 回再試行します。オーディオの **Ingresso**（入力）を確認 |
| 黒い画面、ちらつき、フリーズ | Radio, keyer e audio（リグ、キーヤー、オーディオ）で **Disegno software**（ソフトウェア描画）。または `--render=software`（OpenGL なら `--render=wgl`）で起動 |
| デコーダー C で PC が重い | AVX2 がなく 1〜2 プロセッサーの PC では軽量モードが自動で有効になります。環境変数 `YA_DEEPRTTY=low` で強制、`full` で解除 |
| 「Nessuna banca dati」（データベースなし） | Master.dta、MASTER.SCP、コールヒストリーを `dati` フォルダーにコピーするか、メニューから MASTER.SCP をダウンロード |
| 「Cluster non collegato」（クラスター未接続） | ノードを選び **Connetti all'avvio**（起動時に接続）をオン。Stazione（局）にコールサインが必要 |

### リグなしでのテスト

環境変数 `YA_RTTY_WAV` と `YA_CW_WAV` に WAV ファイルのパスを指定すると、そのファイルがリグの音声として、リアルタイムで繰り返し再生されます。リグなしで RTTY と CW のデコーダーを試すのに使います。

## 19. ライセンスとクレジット

YA-CONTEST はフリーソフトウェアです：GNU General Public License v3.0 またはそれ以降（ファイル `LICENSE`）。無保証です。作者：IC8TEM。

| 項目 | クレジット |
|---|---|
| RTTY エンジン | OK2ZAW の IonoTTY（GPL-3） |
| デコーダー C | e04 の DeepRTTY、IonoSpotter と同じ方法で実行 |
| CW デコーダーとウォーターフォール | IZ0JNY の CWKey（GPL-3）、IC8TEM と共同開発。カラーパレットは IC8TEM の IP-TRX-CTRL から |
| DeepCW | e04 のネットワーク（deepcw-engine、MIT）、IZ0JNY による C# 移植、ONNX Runtime（MIT、Microsoft）使用 |
| CAT とローテーター | Hamlib（LGPL-2.1） |
| ローテーターと CALL3 | IC8TEM の YA-ROT のアイデアとドライバー |
| Icom ネットワーク接続 | wfview（GPL-3）からの移植。wfview は kappanhang（HA2NON、ES1AKOS、W6EL）がベース |
| Italab | IC8TEM の PC Controller 1K から |
| オーディオ | miniaudio |
| エンティティ | AD1C の cty.dat（country-files.com） |
| CQ ゾーンと ITU ゾーン | HB9HIL/hamradio-zones-geojson（MIT） |
| ユーザーインターフェース | Avalonia（MIT）。フォント Inter と Roboto Mono（SIL Open Font License） |
| RTTY のアイデア | MMTTY（AFC、ATC、ウォーターフォール）、G3YYD の 2Tone（レイズドコサイン、片トーンミュート、Repeat Match） |
| 音声メッセージ | WavPTT と同様 |
| 参考にしたソフト | QARTest（IK3QAR）、N1MM Logger+、CT（K1EA） |
| コンテストのルール | 主催者の公式規約から |

**Aiuto › Informazioni e crediti**（ヘルプ › 情報とクレジット）で、プログラム内にバージョンとクレジットが表示されます。
