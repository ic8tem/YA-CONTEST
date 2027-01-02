# YA-CONTEST - Panduan Penggunaan

## 1. Apa itu YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") adalah logger untuk kontes radio amatir HF dan VHF, ditulis oleh IC8TEM. Berjalan di Windows (dari Windows 7 SP1 sampai Windows 11), Linux, dan macOS, ditulis dalam C# dengan .NET 8 dan Avalonia. Ini perangkat lunak bebas: GNU General Public License v3.0 atau yang lebih baru.

Program ini hanya punya **satu jendela**, yang menyesuaikan diri dengan layar: dari laptop 1024×768 hingga monitor 1920×1080 dan lebih besar. Di dalam jendela ada log, kolom callsign beserta exchange, makro F1–F12, partial check, skor, cluster, peta, teks yang diterima di RTTY dan CW beserta waterfall-nya, serta panel QTC pada WAE.

Ringkasnya, yang dapat dilakukan:

| Bagian | Isi |
|---|---|
| Kontes | 435 definisi kontes di `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE dengan QTC, kontes RTTY, VHF IARU dan ARI, QSO party…); definisi UDC dari N1MM juga bisa diimpor |
| Skor | waktu nyata: dupe, multiplier, status callsign di setiap band, jarak dan azimut, rate, ODX |
| Input | Enter ESM seperti N1MM atau gaya CT/QARTest, partial check (Master.dta, MASTER.SCP), N+1, call history, lokator, pemeriksaan exchange sebelum dicatat |
| Radio | CAT dengan Hamlib (port COM/USB dengan jembatan internal, atau rigctld), radio jaringan Icom dan Kenwood TS-890/TS-990 dengan audio LAN, PTT, TUNE |
| CW | WinKeyer, jalur DTR/RTS, nada audio atau CW lewat CAT; dekoder CW dengan waterfall horizontal dan DeepCW; keyboard CW |
| RTTY | penerimaan dengan mesin IonoTTY (dekoder A, B, dan C = DeepRTTY), waterfall vertikal seperti MMTTY, AFC, ATC, mute satu nada, Repeat Match; pemancaran AFSK atau FSK |
| SSB | pesan suara WAV yang diolah seperti di WavPTT (volume, filter, kompresor), suara yang dirangkai huruf demi huruf, TCI |
| Perangkat tambahan | amplifier (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotator (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Jaringan | cluster telnet dengan skimmer, UDP seperti N1MM, WSJT-X/JTDX/MSHV, skor online, Club Log, QRZ.com, multi-operator dengan interlock |
| Ekspor | Cabrillo 3, ADIF, EDI (satu file per band), CSV, label QSL, ringkasan; impor Cabrillo, ADIF, dan EDI |
| Keamanan log | setiap QSO langsung ditulis ke disk, undo, salinan cadangan ke sebuah folder |

**Kredit utama.** Mesin RTTY: IonoTTY dari OK2ZAW (GPL-3). Dekoder C: DeepRTTY dari e04. Dekoder CW: CWKey dari IZ0JNY (GPL-3), dikembangkan bersama IC8TEM; DeepCW dari e04 (MIT) dengan ONNX Runtime. CAT dan rotator: Hamlib (LGPL). Protokol rotator dan CALL3 dari YA-ROT milik IC8TEM. Icom lewat jaringan: porting dari wfview. Negara: cty.dat dari AD1C. Batas zona CQ dan ITU: HB9HIL (MIT). Antarmuka: Avalonia; font Inter dan Roboto Mono. Inspirasi: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Daftar lengkap ada di bab 19.

> ⚠ Perhatian: Aturan kontes yang ditandai «da verificare» (perlu diverifikasi) dalam daftar kontes harus dicocokkan dengan peraturan resmi sebelum lomba.

## 2. Instalasi dan pertama kali dijalankan

### Paket

Tidak perlu memasang .NET: setiap paket sudah berisi semua yang diperlukan.

| Paket | Sistem | Catatan |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | termasuk Hamlib, dengan DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | installer untuk paket yang sama |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | termasuk Hamlib, dengan DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | termasuk Hamlib, dengan DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 dan lebih baru, 32 bit | .NET 6, termasuk Hamlib, **tanpa DeepCW**. Koneksi internet memakai TLS 1.2: belum diuji di Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 dan lebih baru | installer untuk paket yang sama. Koneksi internet memakai TLS 1.2: belum diuji di Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 dan lebih baru, 64 bit | .NET 6, termasuk Hamlib, **tanpa DeepCW**. Koneksi internet memakai TLS 1.2: belum diuji di Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib dari paket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib dari paket `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib dari paket `libhamlib4`, **tanpa DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **tanpa DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib dari Homebrew; aplikasi tidak ditandatangani |

Paket tersedia di halaman *Releases* proyek di GitHub.

**Windows.** Dengan zip: ekstrak foldernya dan jalankan `YA-CONTEST.exe`. Dengan installer: ikuti halaman-halamannya (Italia, Inggris, atau Spanyol); Anda bisa memilih ikon di desktop. Installer meminta hak administrator, atau menawarkan instalasi hanya untuk Anda.

**Peringatan Windows saat pemasangan pertama.** YA-CONTEST untuk Windows tidak memiliki tanda tangan digital berbayar. Pertama kali, Windows bisa menampilkan «Windows melindungi PC Anda» dengan «penerbit tidak dikenal». Unduh program hanya dari halaman resmi, `https://github.com/ic8tem/YA-CONTEST/releases`. Jika Anda mengambilnya dari sana, tekan **Info selengkapnya** lalu **Tetap jalankan**. Untuk memastikan bahwa file itu memang yang dipublikasikan, buka Command Prompt di folder file tersebut dan ketik `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: angkanya harus sama dengan yang tertulis di samping nama file dalam `SHA256SUMS.txt`, di halaman yang sama. Jika berbeda, jangan dibuka dan unduh lagi.

**Linux.** Ekstrak dan jalankan `./YA-CONTEST`. Untuk radio diperlukan paket `libhamlib4`; untuk port serial, pengguna Anda harus berada di grup `dialout`.

**macOS.** Ekstrak; aplikasi tidak ditandatangani, jadi sistem meminta konfirmasi saat pertama kali dibuka. Hamlib dipasang dengan Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Folder data

Pengaturan, log, dan basis data tidak disimpan di folder program, melainkan di folder profil:

| Sistem | Folder profil |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux dan macOS | `~/.config/YA-CONTEST` |
| Versi portabel | `profilo` di dalam folder program |

Isi folder profil:

| File atau folder | Isi |
|---|---|
| `impostazioni.json` | semua pengaturan |
| `impostazioni.buona.json` | salinan pengaturan yang dibuat saat terakhir kali program berhasil dimulai: dipakai sendiri jika file pengaturan rusak |
| `impostazioni.illeggibile-DATA.json` | file yang rusak, disisihkan |
| `edi-scritti.json` | dipakai untuk mengenali file EDI yang diubah secara manual |
| `log` | log (`.yalog`) dan teks hasil dekode hari itu (`decodifica_AAAAMMGG.txt`) |
| `dati` | basis data: Master.dta, MASTER.SCP, call history, CALL3, file VHF |
| `voce` | rekaman huruf dan angka untuk suara rangkaian |
| `WAV` | file pesan suara |
| `contest` | definisi kontes yang diimpor (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat yang diunduh (diutamakan daripada milik program) |
| `regolamenti.json` | hasil pemeriksaan peraturan terakhir |
| `eccezioni-nominativi.txt` | negara yang Anda tetapkan sendiri untuk callsign tertentu («… berasal dari…», bab 5) |

**Versi portabel.** Di dalam paket ada file `portable.txt.esempio`. Ganti namanya menjadi `portable.txt`: sejak saat itu pengaturan dan log disimpan di folder `profilo` di samping program, misalnya di flashdisk USB. Installer tidak menyalin `portable.txt`.

### Pertama kali dijalankan

1. Pertama kali di setiap PC terbuka **Bande di questa postazione** (Band stasiun kerja ini): tandai band yang bisa Anda pakai dari sini. Lalu, pada instalasi baru, terbuka **Verifica guidata** (Pemeriksaan terpandu): selangkah demi selangkah ia memeriksa callsign, radio, pemancaran, audio, dan lainnya (bab 15). Jika Anda sudah mematikannya dan callsign belum ada, terbuka jendela **Stazione** (Stasiun): tulis callsign dan lokator.
2. **File › Nuovo contest…** (File › Kontes baru…): pilih kontes (bab 4).
3. **Impostazioni › Radio, keyer e audio…** (Pengaturan › Radio, keyer, dan audio…): koneksi radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Pengaturan › Jaringan…): cluster, UDP, skor online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Pengaturan › Basis data › Unduh cty.dat dan MASTER.SCP terbaru).
6. Untuk phone: **Impostazioni › Macro e messaggi vocali…** (Pengaturan › Makro dan pesan suara…).

### Memperbarui basis data

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** mengunduh `cty.dat` dari country-files.com (AD1C) dan `MASTER.SCP` dari supercheckpartial.com. File disimpan di profil; program langsung membacanya lagi, juga selama kontes: negara dan poin dihitung ulang dan log yang terbuka tetap seperti semula, dan perubahannya masih bisa dibatalkan. Pesan di bilah bawah memberi tahu apa yang diperbarui. Negara yang sudah Anda koreksi sendiri («… berasal dari…») tetap ada.

**Pembaruan program.** Setiap kali mulai (setelah 15 detik) lalu setiap 6 jam, YA-CONTEST memeriksa di GitHub apakah ada versi yang lebih baru. Secara bawaan semuanya dikerjakan sendiri dan **tidak pernah selama kontes**: selama lomba program tidak mencari dan tidak mengunduh apa pun, melainkan menunggu sampai selesai (**Controlla adesso** (Periksa sekarang) selalu berfungsi). Setelah itu versi baru diunduh di latar belakang, file diperiksa apakah identik dengan yang dipublikasikan (SHA-256 yang dinyatakan oleh GitHub), pemberitahuan muncul sebagai tulisan di bawah, dan pemasangan dilakukan **saat Anda menutup program**; berikutnya program sudah terbuka dalam versi baru. Jika kontes pada log yang terbuka sedang berlangsung, atau QSO terakhir belum lewat satu jam, tidak ada yang dipasang dan program menunggu penutupan berikutnya. Begitu pula jika Anda sedang mematikan PC. Jika dari folder yang sama ada salinan YA-CONTEST lain yang terbuka, atau modul VHF yang Anda buka sendiri, pembaruan menunggu penutupan berikutnya: dalam hal itu tutup modul sebelum program. Modul yang dibuka oleh program tertutup sendiri. Log, pengaturan, dan profil portabel tetap ada. Pilihan yang sama ada di **Impostazioni › Rete… › Aggiornamento automatico** (Pengaturan › Jaringan… › Pembaruan otomatis), beserta jenis instalasi dan tanggal pemeriksaan terakhir. Cara pembaruannya tergantung cara Anda memasangnya:

| Pemasangan | Cara pembaruan |
|---|---|
| Windows dengan setup | Saat ditutup, setup baru berjalan diam-diam (jika Anda memasang untuk semua pengguna, Windows meminta izin administrator). |
| Linux dengan paket .deb | Dengan apt, seperti bagian sistem lainnya: paket menambahkan sendiri arsip YA-CONTEST yang bertanda tangan, jadi pembaruan datang lewat **Pembaruan Perangkat Lunak** atau dengan `sudo apt update && sudo apt upgrade`. Pembaruan otomatis sistem (unattended-upgrades) tidak menyentuhnya, sehingga program tidak berubah di tengah kontes. Selain itu program juga melakukannya: ia mengunduh paket baru dan memasangnya saat ditutup; sistem meminta kata sandi Anda. Jika apt sudah memperbaruinya, tidak ada yang ditanyakan. |
| Linux: `.rpm`, Arch, Slackware | Program mengunduh paket baru dan memasangnya saat ditutup; sistem meminta kata sandi Anda. |
| Folder portabel (zip Windows, tar.gz Linux, zip macOS), `.AppImage`, `YA-CONTEST.app` | Saat ditutup, versi baru menggantikan yang lama: file Anda sendiri (profil, portable.txt, log) tidak disentuh. Jika ada yang tidak beres, versi sebelumnya kembali sendiri. Dengan `.AppImage` dan `YA-CONTEST.app`, versi lama tetap ada di sampingnya, dengan nama yang berakhiran `.vecchio`, sampai versi baru berhasil terbuka: jika versi baru tidak mau berjalan, hapus versi itu dan buang `.vecchio` dari namanya. Folder harus dapat ditulisi; jika tidak, halaman rilis dibuka. |

**Berapa lama.** Pertukaran file biasanya hanya beberapa detik; di PC yang lambat atau sibuk bisa memakan waktu beberapa menit. Jika sementara itu Anda mengklik ganda YA-CONTEST, program tidak langsung terbuka: ia menunggu sampai selesai lalu terbuka sendiri, satu kali saja.

**Jika pembaruan terputus** (listrik, antivirus), baik dengan folder maupun dengan setup Windows, pada saat mulai berikutnya YA-CONTEST memasang kembali versi sebelumnya, membuka lagi, dan memberi tahu Anda. Jika program justru tidak mau terbuka, di foldernya ada `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` di Linux dan Mac): klik ganda dan versi sebelumnya kembali. File itu hanya ada selama versi baru belum berhasil terbuka dengan baik. Dengan setup, Windows juga memasang kembali versi sebelumnya dengan sendirinya, saat Anda masuk lagi untuk pertama kali; jika dulu dipasang untuk semua pengguna, Windows bisa meminta izin administrator.

> ℹ Catatan: jika jalur folder Windows mengandung huruf beraksen (misalnya pengguna «Nicolò»), sampai versi 0.9.9 pembaruan otomatis tidak terpasang: unduh versi ini secara manual, versi berikutnya datang sendiri.

**Aiuto › Aggiornamenti del programma** (Bantuan › Pembaruan program) berisi: **Controlla adesso** (Periksa sekarang); **Installa ora l'aggiornamento scaricato (e riapri)** (Pasang sekarang pembaruan yang sudah diunduh (dan buka lagi)); **Torna alla versione precedente…** (Kembali ke versi sebelumnya…); **Controllo automatico all'avvio e ogni 6 ore** (Pemeriksaan otomatis saat mulai dan setiap 6 jam) ya/tidak; **Scarica da solo e installa alla chiusura** (Unduh sendiri dan pasang saat ditutup) ya/tidak (dengan «tidak» sebuah jendela bertanya: **Installa ora e riapri** (Pasang sekarang dan buka lagi), **Alla chiusura** (Saat ditutup), **Più tardi** (Nanti), **Salta questa versione** (Lewati versi ini)); **Anche le versioni di prova** (Termasuk versi uji) ya/tidak (dengan «tidak» hanya versi resmi yang datang).

**Kembali ke versi sebelumnya.** Jika sebuah versi baru tidak cocok bagi Anda, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Bantuan › Pembaruan program › Kembali ke versi sebelumnya…) mengunduh versi yang Anda pakai sebelumnya, memeriksanya, dan memasangnya kembali; log dan pengaturan tetap ada. Versi yang Anda tolak tidak dipasang lagi secara otomatis: program menunggu versi berikutnya. Diperlukan internet, dan tidak bisa turun di bawah 0.9.5. Jika Anda sudah membuka log dengan versi baru, buat dulu salinannya. Dengan paket Linux, program mengunduh file dan memberi Anda perintah yang harus diketik.

**Paket Linux.** Yang meminta kata sandi adalah sistem (polkit, perintah `pkexec`), bukan YA-CONTEST. Jika Anda membatalkan, kata sandinya salah, atau sistem sedang sibuk, versi sebelumnya tetap dipakai dan program memberi tahu sekali; versi itu tidak ditawarkan lagi secara otomatis. Di **Impostazioni › Rete… › Aggiornamento automatico** (Pengaturan › Jaringan… › Pembaruan otomatis) ada alasannya dan perintah untuk dijalankan manual; untuk mencoba lagi: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Bantuan › Pembaruan program › Periksa sekarang). Jika `pkexec` tidak ada, paket diunduh dan Anda sendiri yang memasangnya dengan perintah itu. Bila paket tidak bisa dipasang dengan cara ini (misalnya Fedora Silverblue), halaman rilis dibuka.

> ℹ Catatan: Dengan `.rpm`, Arch, dan Slackware, pembaruan otomatis dimulai dari versi yang memuatnya: versi itu Anda pasang secara manual, versi berikutnya datang sendiri. Pemasangan paket Linux dari program belum diuji pada sistem sungguhan.

Untuk memasang di Linux dengan apt (cukup sekali; setelah itu pembaruan datang sendiri):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Atau unduh `ya-contest_<versione>_amd64.deb` dari halaman rilis dan pasang dengan `sudo apt install ./ya-contest_<versione>_amd64.deb`: arsipnya ditambahkan sendiri, pada kali pertama; jika kemudian Anda menghapusnya, arsip itu tidak kembali. Perintahnya `ya-contest` dan `ya-contest-vhf`, dan kedua entri ada di menu aplikasi (Radio Amatir). Untuk menghapus semuanya: `sudo apt purge ya-contest`.

**Basis data bawaan.** Paket sudah berisi `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (lokator VHF), dan `vhfdb_eme_ghz.txt` (EME dan GHz) di folder `data/db` program: partial check, N+1, dan lokator langsung berfungsi. `vhf.csv` dan `MasterVHF.dta` berasal dari basis data kontes VHF Eropa IARU Region 1. File dengan nama yang sama di folder `dati` profil menggantikan yang bawaan. Saat pertama kali mulai, lalu setiap 7 hari, program sendiri mengunduh `cty.dat` dan `MASTER.SCP` terbaru (diam-diam; pesan hanya muncul jika ada yang baru). Lokator VHF dari robot IARU tidak diunduh otomatis, karena situsnya tidak mengizinkan program: salinan bawaan tetap dipakai sampai Anda menaruh yang baru di folder `dati`. Jika partial check tidak menemukan basis data apa pun, di panel muncul peringatan beserta solusinya.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Pengaturan › Basis data › Buka folder basis data…) membuka folder `dati`. Anda bisa menyalin secara manual:

| File | Kegunaan |
|---|---|
| `*.dta` (Master.dta) | partial check; nama yang mengandung «VHF» dipakai sebagai basis data VHF |
| `*.scp` (MASTER.SCP) | partial check dan N+1; dekoder C RTTY memakainya untuk mengoreksi callsign |
| `*history*.txt` | call history: exchange yang sudah diketahui untuk callsign tersebut. Jika nama diawali kode kontes (mis. `CQWWCW_history.txt`), hanya berlaku untuk kontes itu |
| `CALL3*` | lokator callsign (VHF) |
| `*VHF*.csv` | lokator callsign (VHF) |
| `*EME*.txt` | lokator stasiun EME |
| `groups.json`, `dxcc_matches_one_iota.json` | daftar resmi IOTA: nama grup, pemeriksaan referensi, referensi yang diusulkan (lihat di bawah) |

Basis data dibaca saat program dimulai, di latar belakang; **Impostazioni › Banche dati › Ricarica le banche dati** (Pengaturan › Basis data › Muat ulang basis data) membacanya lagi tanpa memulai ulang.

**Daftar IOTA.** File resmi dari iota-world.org hanya untuk penggunaan pribadi non-komersial, jadi tidak disertakan dalam paket dan program tidak mengunduhnya sendiri. Unduh sendiri dari halaman **Downloads** di iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Pengaturan › Basis data › Daftar IOTA: halaman Downloads iota-world.org…)): yang diperlukan adalah `groups.json` dan `dxcc_matches_one_iota.json`. Taruh di folder `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Daftar IOTA: buka folder tempat menaruhnya…)) lalu muat ulang basis data. Jika tidak ada, saat membuka kontes dengan kolom IOTA muncul sekali peringatan beserta solusinya; program tetap berjalan, tanpa nama grup dan tanpa pemeriksaan referensi.

## 3. Jendela utama

Dari atas ke bawah:

| Area | Isinya |
|---|---|
| Bilah menu | File, Modifica, Visualizza, Impostazioni, Aiuto (File, Edit, Tampilan, Pengaturan, Bantuan); di kanan nama kontes, callsign, dan jam UTC; di sampingnya, bila perlu, jeda yang sedang berjalan, waktu di band, dan hitung mundur akhir kontes (bab 5) |
| Strip radio | frekuensi, tombol mode, RUN/S&P, TUNE, status radio; di kanan band-band kontes yang termasuk band stasiun kerja ini |
| Area panel | log, teks diterima, QTC, partial check, poin, cluster, peta |
| Baris input | callsign, kolom exchange, tiga baris informasi dan, bila perlu, peringatan serta QSO «Belum selesai»; di kanan makro F1–F12 dalam 3 baris × 4 kolom |
| Bilah status | QSO, poin, multiplier, QTC, ODX, rate; skor; amplifier; di kanan teks yang dipancarkan dan pesan |

### Strip radio

- **Frekuensi** dalam kHz, dibaca dari radio. Menjadi merah, dengan tulisan «CAT putus», bila radio tidak merespons lagi (bab 10). Di sampingnya bisa muncul tulisan merah «PTT tidak lepas: periksa radio» (bab 10). Dengan IC-9700, jika di radio yang dipilih adalah SUB, di baris bawahnya muncul **dengar 432,200 ⇄**: log, nomor, dan rotator tetap di MAIN, dan satu klik menukar keduanya. Dengan «?» di akhir, program belum tahu mana dari kedua penerima yang berganti band (bab 10).
- **Tombol mode**. Klik: mode berikutnya di antara mode kontes; di HF, RTTY juga ikut disertakan meskipun kontes tidak mengaturnya (sebuah peringatan mengingatkan bahwa QSO bernilai 0 poin). Klik kanan: semua mode (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Mode yang tidak diatur dalam peraturan ditandai «non previsto dal regolamento: QSO a 0 punti» (tidak ada di peraturan: QSO bernilai 0 poin): QSO itu tidak memberi multiplier dan stasiunnya bisa dikerjakan lagi dalam mode yang benar. Mode yang tidak diizinkan hanya di band yang sedang dipakai diberi tulisan «hanya peringatan» di sampingnya: QSO tetap dicatat. FM dan AM dianggap sama dengan SSB.
- **RUN / S&P**. Klik: berpindah di antara keduanya (juga Alt+U). Saat RUN tombol berwarna kuning. Di HF ia juga berganti sendiri: F1 mengaktifkan RUN, dan memutar VFO menjauh dari frekuensi CQ beralih ke S&P. **Ctrl+Q** kembali ke frekuensi dan mode CQ, dalam RUN (bab 5).
- **TUNE**: carrier untuk menala (bab 10). Selama tuning tombol berubah warna dan menghitung detik.
- **− 28 WPM +** (hanya di CW, di samping TUNE): kecepatan CW dengan mouse, 1 WPM per klik atau dengan roda mouse; PgUp / PgDn mengubah 2.
- **Panel stasiun** (opsional): satu baris di bawah strip, hanya jika ada rotator (bab 10, «Rotator») atau radio jarak jauh dengan IP-TRX-CTRL.
- **Status radio**: nama radio dan status koneksi, split, RIT, keyer dan kecepatan CW, azimut rotator, kesalahan RTTY bila ada.
- **Band kontes** (di kanan, paling banyak 10), yang termasuk band stasiun kerja ini (bab 15). Band yang dipakai disorot; untuk callsign yang sedang Anda ketik, band lain diberi warna: multiplier, baru, dupe (dicoret). Klik pada band: QSY ke frekuensi terakhir yang dipakai di band itu pada mode saat ini, atau ke frekuensi umum.

### Bilah status

Di kiri: `QSO`, `Punti` (poin), `Molt.` (multiplier), `QTC`, `ODX` (VHF), `Rate` dari 10 QSO terakhir; lalu skor dalam huruf besar, status amplifier dan, jika menyala, peredam derau `NR 1,2 %` (CPU yang dipakai; klik = nyalakan/matikan). Jika putar ulang menyala, ada juga **↺ 30 s** (bab 9). Di kanan: teks pemancaran terakhir (`TX: …` atau `▶ F1 …` di phone) dan pesan program, yang hilang setelah 8 detik.

### Tata letak otomatis

Bila **Visualizza › Disposizione pannelli…** (Tampilan › Tata letak panel…) diatur ke «automatica» (otomatis, bawaan), tata letak bergantung pada lebar jendela dibagi ukuran yang dipilih di Caratteri e dimensione (Font dan ukuran):

| Lebar | Tata letak |
|---|---|
| kurang dari 1200 px (ringkas) | di kiri bandmap; lalu log, di bawahnya teks diterima pada mode digital; di kanan tab: Check, QTC, Punti, Mappa (Check, QTC, Poin, Peta) |
| 1200–1700 px (sedang) | di kiri bandmap; log, Check partial (partial check) tetap, tab (Mappa, QTC, Punti) |
| lebih dari 1700 px (lebar) | di kiri bandmap; di tengah log dengan teks diterima dan QTC berdampingan di bawahnya; di kanan Check di atas dan tab di bawah (pada kontes VHF dengan peta: peta besar di kanan atas, Check dan Punti dalam tab di bawahnya) |

Pada kontes VHF peta bersifat opsional: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Tampilan › Peta pada kontes VHF: ya/tidak — ganti) (bawaan ya).

Di antara kolom ada pemisah yang dapat diseret dengan mouse untuk melebarkan atau menyempitkan kolom (band map, log, check, poin/peta); lebar yang dipilih tetap tersimpan, untuk setiap tata letak.

Panel **Testo ricevuto** (Teks diterima) hanya muncul pada mode digital (RTTY, PSK, FT8, FT4) dan pada CW dengan dekoder aktif. Panel **QTC** hanya muncul pada kontes yang memakai QTC (WAE). Pada kontes dengan lokator, peta yang dipakai adalah peta lokator. Peta lokator digeser dengan menyeretnya memakai mouse; roda mengubah zoom (titik di bawah mouse tetap diam); klik ganda = kembali berpusat pada lokator Anda. Klik pada sebuah titik menampilkan detail QSO selama 15 detik: callsign, jam, band, mode, exchange yang dikirim dan diterima, km, poin, dan bonus. Di judul peta: **Etichette** (Label) (nama kotak, jika ada tempat) dan **Confini** (Batas) (garis pantai dan batas negara, juga pada peta zona); pilihan tetap tersimpan. Pilihan **Stati USA** (Negara bagian AS) menampilkan 50 negara bagian (Alaska dan Hawaii di kotak bawah): hijau yang sudah dikerjakan (dari exchange yang diterima), dengan hitungannya di bawah.

**Pita skor.** Di bawah pita radio, dengan huruf besar: QSO, poin, multiplier (jika kontes memilikinya), QTC, dan rate. Di pita radio, di samping status radio: pada kontes VHF **ODX** (callsign dan km), dengan skor di kanan pita; di HF **skor**. Di log, kolom terakhir menampilkan multiplier baru dan, pada kontes dengan bonus (IAC: kotak baru), bonus yang didapat dengan QSO itu (mis. «bonus +500 JN61»).

**Mode atau band tidak diizinkan.** Jika peraturan tidak mengizinkan mode yang sedang Anda pakai di band itu, di bawah kolom muncul baris berbingkai dengan alasannya, misalnya «⚠ 2 m FM: …». Ini hanya peringatan: QSO tetap dicatat. Bila FM diizinkan dari 10 GHz ke atas, di band-band itu tidak ada peringatan. Dimatikan di **Tasto Invio** (Tombol Enter) (bab 15).

**Akhir kontes.** Dalam 15 menit terakhir, di samping jam terbaca «Selesai 12 mnt lagi», lalu «KONTES SELESAI». QSO yang dibuat sesudahnya tetap di log dengan «(setelah akhir kontes)» dan bernilai 0 poin. Ini hanya terjadi bila tanggal dan durasi kontes sudah pasti; waktu mulai dikoreksi di jendela jam aktivitas (Ctrl+O). Dimatikan di **Tasto Invio** (Tombol Enter) (bab 15).

**Baris log.** Klik kanan pada baris log membuka jendela edit QSO tersebut (OK menyimpan, Batal membiarkannya seperti semula; skor dihitung ulang dari awal dalam kedua kasus). Klik kanan pada bagian log yang kosong membuka menu untuk memilih berapa baris yang ditampilkan (semua, 5, 10, 15, 20 terakhir), beserta pilihan untuk QSO yang dipilih; **Ctrl+klik kanan** pada sebuah baris membukanya untuk QSO itu. **Visualizza › Righe del log: … — cambia** (Tampilan › Baris log: … — ganti) berganti secara bergiliran antara semua, 5, 10, 15, 20 terakhir. Dengan angka, tinggi log sesuai jumlah baris itu dan sisa ruang dipakai untuk teks diterima dan waterfall.

### Tata letak zona kustom

Di **Visualizza › Disposizione pannelli…** centang **Personalizzata** (Kustom) dan pilih zona untuk setiap panel:

| Zona | Posisi |
|---|---|
| Sinistra (Kiri) | kolom kiri |
| Centro (Tengah) | bagian atas tengah |
| Centro in basso (Tengah bawah) | bagian bawah tengah |
| Destra in alto (Kanan atas) | kolom kanan, atas |
| Destra in basso (Kanan bawah) | kolom kanan, bawah |
| Nascosto (Tersembunyi) | panel tidak terlihat |

| Panel | Zona bawaan |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Teks RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial (Partial check) | Destra in alto |
| Punti (Poin) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Peta) | Destra in basso |

Beberapa panel di zona yang sama menjadi tab. Zona kosong menghilang; tanpa zona tengah, kolom terakhir mengambil sisa ruang. Pembatas antarzona bisa diseret dengan mouse dan ukurannya tetap tersimpan dari satu sesi ke sesi berikutnya. **Ripristina le zone di serie** (Kembalikan zona bawaan) mengembalikan tabel di atas.

> ℹ Catatan: Jika QTC Anda atur ke «Nascosto» (Tersembunyi), Ctrl+Z pada WAE mengembalikannya ke zona bawaannya.

### Font dan ukuran

**Visualizza › Caratteri e dimensione…** (Tampilan › Font dan ukuran…):

| Kotak | Fungsi |
|---|---|
| Interfaccia (Antarmuka) | font menu, panel, tombol, dan jendela. Bawaan Inter (disertakan, nol bergaris); atau font sistem |
| Spaziatura fissa (Lebar tetap) | font callsign, kolom exchange, log, teks diterima. Bawaan Roboto Mono (disertakan, nol bergaris) |
| Dimensione (Ukuran) | 80, 90, 100, 110, 125, 140, 160 %: memperbesar atau memperkecil seluruh jendela, termasuk teks |
| Anteprima (Pratinjau) | satu baris contoh dengan font lebar tetap |

Font antarmuka berlaku sepenuhnya mulai sesi berikutnya; ukuran dan font lebar tetap langsung berlaku (beberapa kolom mulai sesi berikutnya).

**Per bagian jendela.** Di bawah kotak umum ada tabel dengan satu baris untuk setiap bagian jendela: Log, Bandmap dan cluster, Check partial, Teks diterima (RTTY/CW), Poin, QTC, Peta, dan Baris input (callsign, kolom exchange, dan baris informasi di bawahnya; tombol F1–F12 tidak). Untuk masing-masing pilih **huruf** («come il resto» (seperti yang lain) = yang umum) dan **ukuran** dalam poin, mengacu pada teks utama bagian itu (misalnya callsign partial check atau kolom callsign); «auto» = ukuran bawaan, ditulis dalam kurung. Sisa bagian (judul, header, kolom) membesar atau mengecil secara proporsional, termasuk callsign yang digambar di bandmap dan tulisan di peta. Pratinjau menampilkan pilihan; **Ripristina** (Pulihkan) mengembalikan satu baris ke «come il resto / auto», **Ripristina tutte le sezioni** (Pulihkan semua bagian) mengembalikan semuanya. Pilihan berlaku langsung setelah OK, tanpa memulai ulang, dan ditambahkan ke Ukuran umum (%).

**Tema** (menu Visualizza › Tema (Tampilan › Tema)) memilih salah satu dari enam tema NBMODES-IC8TEM: **Chiaro** (Terang), **Notte** (Malam), **Nero** (Hitam), **Pastello azzurro** (Biru pastel), **Malva** (Ungu muda) dan **Scia meteorica** (Jejak meteor) (Notte, Nero, dan Scia meteorica adalah tema gelap), atau, setelah garis pemisah, salah satu dari tiga tema milik YA-CONTEST sendiri, semuanya gelap dan dirancang untuk sesi panjang: **Arancione** (Oranye: latar cokelat hangat, kontrol berwarna oranye, peringatan kuning keemasan), **Verde** (Hijau: konsol hijau tua, multiplier seri kedua hijau limau) dan **Rosso** (Merah: latar hampir hitam dengan aksen merah, sedikit cahaya biru: cocok untuk malam hari). Pada ketiga tema ini warna status tetap mudah dibedakan: callsign baru biru muda (pada Rosso emas pucat), multiplier baru merah, duplikat abu-abu dicoret. Titik menandai tema yang dipakai; pergantian langsung berlaku, tanpa memulai ulang, juga untuk band map, peta, dan jendela dialog, dan tetap tersimpan. Tema bawaan adalah Notte; yang dulu memakai tema gelap lama mendapat Notte, yang memakai tema terang mendapat Chiaro.

### Panel-panel

**Log.** Kolom: UTC, Banda (Band), Modo (Mode), Nominativo (Callsign, dengan «(dupe)» untuk dupe), Inviato (Dikirim), lalu satu kolom per field yang diterima dengan label kontes, Pt (poin) dan Molt. (multiplier baru; «×2», «×3» jika QSO memberi lebih dari satu). Di kolom Band, «⚠» menandai QSO yang dibuat saat CAT putus; «(perlu dilengkapi)» QSO yang disimpan dengan exchange belum lengkap; «(setelah akhir kontes)» QSO yang dibuat setelah kontes selesai, bernilai 0 poin; «(lok. belum dikonfirmasi)» lokator yang diusulkan program dan tidak pernah terdengar. Klik ganda pada baris: edit QSO. Klik kanan pada baris: sama. Del: hapus QSO yang dipilih, setelah satu pertanyaan. Untuk pilihan lain, termasuk **Locatore confermato** (Lokator dikonfirmasi) dan **… è di…** (… berasal dari…; negara yang benar, bab 5), Ctrl+klik kanan pada baris. Setelah klik pada log cukup langsung mengetik: huruf, angka, dan Enter kembali ke kolom callsign.

**Partial check.** Empat kelompok: callsign dari MASTER.SCP/Master.dta yang mengandung apa yang Anda ketik (yang persis sama diberi warna), **N+1** (callsign yang berbeda satu karakter, diurutkan menurut kesalahan khas mode tersebut), **Nel log** (Di log: QSO terakhir dengan callsign serupa; yang di band saat ini berwarna abu-abu), **Call history / locatore** (Call history / lokator). Klik pada callsign: masuk ke kolom callsign.

**Multiplier per band dan per mode** (**Visualizza › Moltiplicatori per banda e per modo…** (Tampilan › Multiplier per band dan per mode…) atau **Ctrl+M**): jendela dengan satu tabel untuk setiap jenis multiplier (negara, zona, IOTA, provinsi…); untuk setiap nilai yang dikerjakan ada tanda centang di kolom band dan mode (CW, SSB, DIG) tempat Anda sudah mengerjakannya, dan total di bagian bawah. Bila multiplier berlaku per band **dan** per mode, di kotak band ada huruf-huruf mode: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digital, jika kontes mengizinkan lebih dari satu); tebal = sudah, redup = belum. Arahkan mouse untuk membaca keterangan lengkapnya. Huruf-huruf itu juga ada di ARI DX (C, S, R), meskipun di sana multiplier hanya berlaku sekali per band. Jendela ini diperbarui sendiri pada setiap QSO; kotak **Cerca** (Cari) memfilter (mis. DL, 14, EU-031). Di bawah setiap tabel ada ringkasan: berapa yang sudah dikerjakan dari berapa yang mungkin dan daftar yang belum, bila himpunannya diketahui (provinsi, negara bagian AS, seksi, dan daftar lain dari kontes; zona CQ 1–40 dan ITU 1–90); pada IOTA, bila daftar resmi sudah dimuat, jumlah per benua (EU, AF, AS, NA, OC, SA, AN). Untuk multiplier yang dihitung per band (misalnya powiat pada SP DX RTTY, 380 singkatan) ada juga satu baris per band, «20 m: lavorati 12 su 380, mancano 368» (20 m: dikerjakan 12 dari 380, kurang 368): satu klik membukanya dengan daftar yang belum ada di band itu. Di peta, pilihan **Isole IOTA** (Pulau IOTA) menampilkan grup yang sudah dikerjakan dengan warna oranye di atas semua grup dalam daftar.

**Perkembangan rate** (**Visualizza › Andamento del rate…** (Tampilan › Perkembangan rate…) atau **Ctrl+R**): jendela yang memperbarui dirinya sendiri setelah setiap QSO (dan setiap 30 detik, karena rate beberapa menit terakhir berubah walau tanpa QSO baru). Duplikat tidak dihitung.

- Di atas, rate dalam QSO/jam: **ultimi 10 QSO** (10 QSO terakhir) dan **ultimi 100 QSO** (100 QSO terakhir) (seperti di bilah status: jumlah QSO dibagi waktu dari yang tertua sampai sekarang), **ultimi 60 minuti** (60 menit terakhir), **ultimi 10 minuti** (10 menit terakhir), serta **migliori 60 minuti** (60 menit terbaik) dan **migliori 10 minuti** (10 menit terbaik) selama kontes beserta jam berakhirnya.
- Grafik atas: QSO setiap jam UTC, dibagi per **banda** (band), per **modo** (mode) atau menjadi **run / S&P** (pilihan **Barre** (Batang)). Warna tetap yang juga dapat dibedakan oleh orang yang kurang jelas melihat warna; lebih dari delapan band atau mode, yang terakhir masuk ke «altre» (lainnya). Saat mouse diarahkan ke suatu jam muncul rinciannya: QSO, poin, multiplier baru, pembagian per band/mode, run dan S&P, nilai kumulatif dan, bila ada, log sebelumnya pada jam yang sama.
- Grafik bawah, dengan sumbu waktu yang sama: **QSO**, **punti dei QSO** (poin QSO) atau **punteggio** (skor) kumulatif (pilihan **Cumulato** (Kumulatif)). Garis titik-titik berlanjut sampai akhir kontes dengan rate 60 menit terakhir.
- **Confronta con** (Bandingkan dengan): log dari kontes yang sama (biasanya tahun lalu) dari folder log, atau **Altro file…** (File lain…); tampil putus-putus, diselaraskan per jam sejak awal, dengan QSO atau poin kumulatif. **Togli** (Hapus) menyembunyikannya.
- Tabel **Per banda** (Per band) dan **Per modo** (Per mode): QSO, poin, multiplier baru, porsi dari total dan QSO jam terakhir.
- **Proiezione a fine contest** (Proyeksi akhir kontes): mulai (jam bulat QSO pertama) dan selesai (dari durasi dalam peraturan, jika definisinya menyebutkan), rate rata-rata dan saat ini, berapa QSO di akhir lomba dengan rate saat ini dan rate rata-rata, serta perkiraan skor dengan multiplier saat ini (kenyataannya masih bertambah: ini perkiraan yang hati-hati).
- **Obiettivo** (Target): tulis jumlah QSO atau poin; jendela menyebutkan berapa yang masih kurang dan rate yang diperlukan sampai akhir, dibandingkan dengan rate saat ini. Target tetap tersimpan.

**Skor.** Tabel per band dengan QSO, poin, dan satu kolom untuk tiap jenis multiplier, lalu total, skor, rumus, (dari 50 MHz ke atas) kolom **Media pt** (Rata-rata poin) (poin per QSO, dengan perhitungan peraturan) dan **Media km** (Rata-rata km) (rata-rata jarak sebenarnya, tanpa multiplier atau poin bonus), dupe, rate dari 10 dan 100 QSO terakhir, serta durasi.

**Bandmap dan cluster.** Spot band saat ini (bawaannya dari 30 menit terakhir), pada penggaris frekuensi yang dapat diklik (bab 11).

**Peta.** Tiga tampilan, dari menu tarik-turun panel: **Locatori (VHF)** (Lokator), **Zone CQ** (Zona CQ), **Zone ITU** (Zona ITU). Tampilan awal bergantung pada kontes.

- Lokator: kotak yang sudah dikerjakan berwarna hijau, lingkaran pada 250, 500, 750, dan 1000 km, satu garis untuk setiap QSO (yang terpanjang, ODX, berwarna kuning), sektor rotator, stasiun yang dicari sebagai kotak kecil ungu, ODX tertulis di bawah. Lokator Anda harus diisi di Stazione (Stasiun).
- Zona: peta dunia dengan zona yang sudah dikerjakan berwarna hijau dan zona callsign yang sedang diketik berwarna kuning; di bawah «zone lavorate: n/40» (zona yang dikerjakan, atau n/90).

## 4. Membuka kontes dan header Cabrillo

### Kontes baru

**File › Nuovo contest…** (File › Kontes baru…) membuka daftar kontes. Di kotak **Cerca** (Cari) ketik sebagian nama atau kode Cabrillo. Daftar ini berupa tabel, satu baris per kontes: **Data** (Tanggal, saat kontes berikutnya berlangsung), **Contest** (Kontes), **Cabrillo / titolo EDI** (Cabrillo / judul EDI, nama yang ditulis di file log), **Modi** (Mode), **Bande** (Band), **Ore** (Jam). Klik pada judul kolom mengurutkan, klik lagi membalik; bawaannya urut tanggal, mulai hari ini ke depan, dan pilihan Anda tetap tersimpan. Tanggal dengan huruf biasa adalah tanggal yang sudah diumumkan; **≈** berarti dihitung dari aturan kontes (mis. «akhir pekan penuh kedua bulan Maret»), masih perlu dipastikan; huruf miring untuk kontes yang baru diketahui bulannya («giorno da fissare» (hari belum ditentukan)) dan, di bagian akhir, kontes yang hanya diketahui penyelenggaraan sebelumnya. Jika mouse didiamkan di atas sebuah baris, teks peraturannya muncul. Di kanan dipilih cakupan (**Tutti** (Semua), **HF**, **VHF / UHF / SHF**) dan tanggal (**Tutte le date** (Semua tanggal), **Solo date accertate** (Hanya tanggal yang sudah pasti), **Prossimi 30 giorni** (30 hari ke depan)). Kontes yang khusus untuk stasiun dari negara lain, atau yang dari negara Anda tidak memberi poin, tampil **abu-abu** dengan alasannya di samping nama (mis. «in classifica solo stazioni in Germania» (di klasemen hanya stasiun di Jerman), «da fuori W/VE non si fanno punti» (dari luar W/VE tidak ada poin)); negara diambil dari callsign di **Stazione** (Stasiun). Kontes itu tetap bisa dipilih.

Saat dimulai, program membuka kembali kontes dan log terakhir. Jika kontes dibuka tanpa log tertentu, file-nya adalah `CODICE_AAAA.yalog`. Jika log itu tidak ditemukan (flash disk, disk jaringan, atau cloud belum siap), program berhenti dan bertanya: **Riprova** (Coba lagi), **Scegli il log** (Pilih log), atau **Comincia un log nuovo** (Mulai log baru). Jika Anda memulai log baru, log sebelumnya tidak dilupakan: saat muncul lagi, program menawarkannya kepada Anda.

**Kontes bertahap atau per malam.** Jika saat program dibuka tahap pada log yang terbuka sudah selesai dan tahap lain dari kontes yang sama sedang berlangsung, atau dimulai dalam 6 jam, program membuka sendiri log baru dengan data yang sama dan memberi tahu. Log sebelumnya tetap utuh: Anda menemukannya di **File › Apri log…** (File › Buka log…). Hal ini tidak terjadi pada log yang Anda buka sendiri dalam 24 jam terakhir; dalam multi-operator, atau jika tanggalnya tidak pasti, hanya ada pemberitahuan. Dimatikan di **Dati e categoria** (Data dan kategori), pilihan **Contest a tappe** (Kontes bertahap).

**Data dasar sebelum mulai.** Setelah kontes dipilih dengan **Avanti** (Lanjut) (atau klik ganda), terbuka formulir berisi data yang akan masuk ke Cabrillo atau EDI: callsign, lokator, zona, daya, antena, alamat, data yang dipakai kontes ini dalam exchange (provinsi, section, IOTA, nomor anggota), band dan mode, nama, email, klub, operator, kategori atau seksi EDI. Formulir sudah terisi nilai yang terakhir dipakai di kontes itu, atau nilai umum; **Rimetti i dati di Impostazioni › Stazione** (Kembalikan data dari Pengaturan › Stasiun) mengembalikan nilai umum. Jika callsign diganti (mis. EA8/IC8XYZ), zona dihitung ulang. Nama file yang akan dibuat terbaca di bawah lokator. **Apri il contest** (Buka kontes) membuat log; dengan **Annulla** (Batal) kontes sebelumnya tetap terbuka. Segera sesudahnya terbuka **Controlla i messaggi** (Periksa pesan) (bab 6).

**File › Apri log…** (File › Buka log…) membuka log `.yalog` yang sudah ada: kontes, callsign, lokator, dan kategori kembali seperti saat log itu dibuat, karena semuanya tertulis di dalam log.

Saat Anda membuka kontes:

- jika mode saat ini tidak termasuk mode kontes, program pindah ke mode pertama kontes;
- jika band tidak termasuk band kontes, program pindah ke salah satu band kontes;
- kolom exchange dan kolom log mengikuti peraturan;
- data header dan kategori kembali ke nilai yang disimpan untuk kontes tersebut.

### File log

Log `.yalog` adalah file teks yang hanya ditambah: setiap input, edit, penghapusan, dan QTC adalah satu baris yang langsung ditulis ke disk. Namanya `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, misalnya `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» menjadi «-»): dua log dari kontes yang sama, satu dari rumah dan satu portabel, bisa dibedakan dari namanya. Jika Anda memperbaiki callsign atau lokator saat log terbuka, nama file ikut berubah (tidak pada multi-operator). Baris pertama berisi data dasar log. Log yang dibuat dengan versi sebelumnya mempertahankan namanya dan mendapat data itu saat pertama kali Anda membukanya. Jika PC mati, yang hilang paling banyak hanya QSO yang sedang berlangsung; baris yang tertulis setengah setelah crash dilewati saat dibaca ulang. **File › Apri cartella dei log** (File › Buka folder log) membuka folder tersebut.

**Log yang sama dibuka dua kali.** Jika log sudah terbuka di salinan YA-CONTEST lain, di PC ini atau di PC lain dalam jaringan, di sini ia terbuka **hanya-baca**, dengan strip merah di atas: Anda bisa melihat dan mengekspornya, tetapi tidak bisa mencatat, mengoreksi, atau menghapus. Dengan begitu nomor urut tidak berulang. Untuk menulis dari sini, tutup salinan yang lain dan tekan **Rileggi il log** (Baca ulang log) di strip itu. Pengaturan yang diubah dari salinan hanya-baca juga tidak disimpan. Jika dua salinan terbuka dengan log yang berbeda, masing-masing hanya menyimpan apa yang Anda ubah di sana.

**Log yang dibuat dengan versi lebih baru.** Mulai 1.0 setiap log memuat keterangan dengan versi YA-CONTEST mana ia dibuat. Jika Anda membuka log dari versi yang lebih baru, misalnya di PC kedua yang belum diperbarui, program lebih dulu membuat salinannya di samping log, `…_versione-1-2-0.copia-data-ora.yalog`, lalu memberi tahu lewat strip kuning di atas beserta jalur salinannya. Anda bisa langsung bekerja: data yang tidak dikenal versi ini tidak terlihat, tetapi tetap ada di log ketika Anda mengoreksi QSO atau QTC. Salinannya hanya satu untuk setiap log dan versi. Jika salinan gagal dibuat, strip menyebutkan alasannya, dan log tetap terbuka. Pemberitahuan hanya muncul bila format log memang berubah, tidak pada setiap versi; dimatikan di **Impostazioni › Rete › Backup** (Pengaturan › Jaringan › Cadangan), kotak **Log di una versione più nuova** (Log dari versi yang lebih baru), tetapi salinan tetap dibuat.

### Data dan kategori kontes ini

**Impostazioni › Dati e categoria di questo contest…** (Pengaturan › Data dan kategori kontes ini…) berisi header Cabrillo, EDI, dan skor online. Di atas, **Stazione in questo contest** (Stasiun di kontes ini): callsign dan lokator yang hanya dipakai di kontes ini (bawaannya yang umum dari **Impostazioni › Stazione** (Pengaturan › Stasiun); misalnya callsign khusus atau lokator portabel). Di pita radio, sebelum frekuensi, tampil callsign dan lokator kontes yang terbuka. Ini data yang sama dengan formulir yang terbuka sebelum kontes baru, dan **menjadi milik log yang terbuka**: mengubahnya tidak menyentuh log lain. Data yang sama dengan nilai umum ikut berubah jika Anda mengubah **Impostazioni › Stazione**.

Jika watt melebihi batas kategori yang dipilih, jendela memberi tahu: «⚠ 1000 W melebihi batas kategori LOW (100 W): perbaiki kategori atau watt, jika ini kesalahan.» Ini hanya peringatan. Jika Anda mengubah daya, zona, atau provinsi saat sudah ada QSO, peringatan lain menyebutkan berapa QSO yang masih memakai exchange sebelumnya: log tidak berubah sendiri.

| Kotak | Fungsi |
|---|---|
| Nome, Email, Club (Nama, Email, Klub) | header log |
| Operatori (multi-op) (Operator, multi-op) | callsign para operator |
| Operatore (Operator) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Bantuan) | NON-ASSISTED, ASSISTED (jika memakai cluster, RBN, atau skimmer) |
| Banda (Band) | ALL atau satu band saja (juga VHF/UHF/SHF, mis. 20M, 2M, 432) |
| Potenza (Daya) | HIGH, LOW, QRP (batasnya ada di peraturan) |
| Modo (Mode) | MIXED, CW, SSB, RTTY, DIGI, FM; pada kontes satu mode, yang berlaku tetap mode kontes |
| Trasmettitori (Pemancar) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Stasiun) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Waktu) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (hanya jika diatur peraturan) |
| Progressivo (Nomor urut) | hanya untuk dibaca: tunggal, atau mulai dari 001 di setiap band, menurut kontes dan kategori |
| Controllo della categoria (Pemeriksaan kategori) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Sebelum dikirim, periksa QSO di luar kategori): bawaannya aktif, berlaku untuk semua kontes. Jika aktif, skor yang diklaim di Cabrillo adalah skor kategori Anda; jika mati, skor seluruh log (bab 14) |
| Promemoria d'invio (Pengingat pengiriman) | **All'avvio ricordami i log ancora da mandare** (Saat mulai, ingatkan log yang belum dikirim): bawaannya aktif, berlaku untuk semua kontes (bab 14) |
| Contest a tappe (Kontes bertahap) | **All'avvio apri un log nuovo se ne comincia un'altra** (Saat mulai, buka log baru jika tahap lain dimulai): bawaannya aktif, berlaku untuk semua kontes bertahap atau per malam |

Kategori juga dipakai oleh multi-operator untuk memilih aturan pemancaran (bab 12). Dengan overlay **CLASSIC** (CQ WW dan CQ WPX) program juga menghitung sendiri skor Classic, di samping skor normal (bab 5, *Ore di attività e pause* (Jam aktivitas dan jeda)); tanpa kata CLASSIC dalam kategori, skor itu tidak dihitung. Cabrillo memuat kategori yang Anda pilih. Pada IOTA, kata DXPEDITION yang sudah tersimpan tetap dipertahankan.

**Log stasiun.** **File › Log di stazione** (File › Log stasiun) membuka log sehari-hari, di luar kontes: hanya satu file, `STATION_log.yalog`, yang tidak pernah berakhir. Tidak ada skor, multiplier, maupun dupe. Yang diisi adalah callsign, laporan, nama, QTH, dan catatan; di bawah kolom terbaca «Mai collegato» (Belum pernah terhubung) atau berapa kali dan kapan Anda pernah mengerjakan stasiun itu.

**File › Copia questo contest nel log di stazione** (File › Salin kontes ini ke log stasiun) menambahkan QSO dari kontes yang terbuka, dan melewati yang sudah ada.

## 5. Memasukkan QSO

### Kolom callsign dan exchange

Ketik callsign: semuanya otomatis menjadi huruf besar. Mulai 3 karakter, tiga baris muncul di bawah kolom:

1. negara, benua, zona CQ, jarak dalam km dan azimut;
2. **DOPPIO su questa banda** (DUPE di band ini, abu-abu), atau **Nuovo moltiplicatore: …** (Multiplier baru), atau **Nuovo · n punti** (Baru · n poin). Callsign diwarnai seperti di N1MM: **hijau** jika bernilai setidaknya dua multiplier berbeda (mis. zona CQ dan negara), **merah** jika bernilai satu, dicoret jika dupe;
3. jika QRZ.com aktif, nama, kota, lokator, QSL manager, dan LoTW (bab 13).

Kolom exchange berubah menurut kontes dan, jika peraturan mengaturnya, menurut callsign (mis. W/VE atau DX). Di baris input, setelah callsign, ada lebih dulu apa yang Anda kirim: **RST tx** (bisa diubah, misalnya pada QSO campuran CW/SSB) dan dengan huruf tebal **nomor** serta data lain yang dikirim bila kontes memintanya; lalu apa yang Anda terima (**RST rx**, nomor, lokator, multiplier). Kolom RST terisi sendiri dengan 599 (59 di phone) dan mengikuti pergantian mode: dari CW ke SSB 599 menjadi 59 dan sebaliknya (laporan yang Anda tulis sendiri, selain 59/599, tetap). Program mengusulkan exchange yang sudah diketahui, dengan urutan ini: **log kontes ini** (QSO terbaru dengan stasiun itu), **call history**, dan untuk zona CQ dan ITU **cty.dat**. Jika Anda mengoreksi zona, nilai Anda yang dipakai. Untuk stasiun yang bergerak (/M, /MM, /AM, /R), posisinya tidak diusulkan lagi dari log. Pada IARU HF, stasiun asosiasi mengirim singkatannya (DARC, R1…): kolom menerimanya sebagai ganti zona ITU, dan untuk DA0HQ dan sejenisnya tidak diusulkan zona apa pun. Nilai yang diusulkan program (log, call history, zona, IOTA, lokator) tampil **abu-abu dan miring** sampai Anda mengonfirmasinya dengan Spasi, Tab atau Enter di kolomnya, atau mengetiknya ulang: dengan begitu Anda bisa membedakan yang Anda dengar dari yang diharapkan program. Pencatatan tidak terhenti; jika Anda mengubah callsign, nilai yang belum dikonfirmasi diperbarui atau dihapus.

**Berpindah antar kolom.** Spasi atau Tab: kolom berikutnya, melewati semuanya satu per satu: callsign, RST tx, RST rx, nomor, lokator. Shift+Tab: kolom sebelumnya. Di kedua laporan angka kedua sudah terpilih: dengan `2`, 59 menjadi 52. Jika Anda lebih suka langsung ke nomor, di **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Pengaturan › Radio, keyer, dan audio… › Tombol Enter) aktifkan **Con Spazio: Salta i rapporti già scritti** (Dengan Spasi: Lewati laporan yang sudah tertulis); Tab selalu singgah di semua kolom.

**Mengubah laporan.** Dari kolom mana pun **Alt+V** menuju laporan yang diterima dan **Alt+Shift+V** laporan yang dikirim, dengan angka kedua sudah terpilih; Enter, Spasi, atau Tab mengembalikan Anda ke tempat semula. Di akhir laporan Anda bisa menulis **s** (scatter), **a** (aurora), atau **m** (multipath): `59s`.

**Berganti stasiun.** Jika Anda memilih stasiun lain (sebuah spot, callsign di teks yang diterima, di check partial), baris dikosongkan dan mulai dari awal; jika Anda hanya mengoreksi callsign, exchange yang sudah ditulis tetap ada. QSO yang lengkap dan belum dicatat tidak hilang hanya karena satu klik: pertama kali muncul «⚠ QSO dengan … lengkap tetapi belum dicatat», dan Anda baru berpindah jika mengulangi perintah yang sama dalam 5 detik.

**Angka singkat.** Dengan **Numeri abbreviati** (Angka singkat) aktif (bawaan, bab 15), pada nomor urut Anda bisa mengetik N = 9, T atau O = 0, A = 1: «1TN» menjadi 109 saat diketik. Log mencatat angkanya.

### Ketik bebas: seluruh QSO dalam satu baris

Jika Anda lebih suka menulis semuanya dalam satu baris, seperti di TACLog, aktifkan **Scrittura libera** (Ketik bebas) di **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Pengaturan › Radio, keyer, dan audio… › Tombol Enter) (bawaannya mati). Di kolom callsign tulis bagian-bagiannya dalam urutan apa pun, dipisahkan satu spasi: `IK1ABC JN45OM 59R 014`. Di bawahnya terbaca ke mana masing-masing masuk: oranye untuk yang meragukan, merah untuk yang tidak dipahami.

- **Spasi** memisahkan bagian-bagian; **Tab** menaruhnya di kolom-kolom dan pindah ke sana; **Enter** menaruh setiap bagian di kolomnya dan QSO berlanjut seperti biasa.
- Bagian yang tidak dipahami tetap di baris dan QSO tidak dicatat, bahkan dengan Ctrl+Enter. Untuk memperbaikinya, tulis ulang bagian itu.
- Jika ada bagian yang meragukan, diperlukan Enter kedua untuk mencatat.

| Anda tulis | Artinya |
|---|---|
| `59R` | laporan diterima 59 |
| `59SR`, `59AR`, `59MR` | laporan diterima, lewat scatter, aurora, atau multipath |
| `59SS`, `59AS`, `59MS` | laporan dikirim, lewat scatter, aurora, atau multipath |
| `59S` | laporan diterima, lewat scatter; di bawah 5 GHz ini meragukan, karena bisa berarti «dikirim» |
| `45` | nomor; jika itu laporan, tulis `45R` |

### Enter: ESM atau gaya CT/QARTest

Dipilih di **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Pengaturan › Radio, keyer, dan audio… › Tombol Enter). Bawaannya ESM.

Untuk menyalakan dan mematikannya saat beroperasi ada tombol **ESM** di samping RUN: hijau = aktif. Dengan ESM aktif, tombol F yang akan dikirim pada Enter berikutnya diberi bingkai. Berfungsi di CW, RTTY, dan fonia.

**Dari RUN ke S&P secara otomatis** (hanya HF; dimatikan dengan **Run/S&P automatico** (Run/S&P otomatis), bab 15). F1 mengaktifkan RUN dan mengingat frekuensi CQ, satu per band. Jika Anda memutar VFO lebih dari 300 Hz di CW dan RTTY, atau 1 kHz di phone, program beralih ke S&P; split tidak dihitung. **Ctrl+Q**, atau klik pada tanda **CQ** di band map, kembali ke frekuensi dan mode CQ, dalam RUN. Jika Anda sendiri yang menggantinya, dengan tombol atau Alt+U, Anda yang menentukan sampai F1 ditekan lagi. Jika frekuensi berubah, CQ otomatis berhenti.

**ESM (seperti N1MM)**, saat RUN:

| Situasi | Enter melakukan |
|---|---|
| kolom callsign kosong | F1 (CQ) |
| callsign dupe | seperti yang lain: sering kali yang memanggil lagi tidak punya Anda di log-nya. Dengan **Lavora i doppi in RUN** (Kerjakan dupe di RUN) dimatikan (bab 15): tombol berisi «QSO B4» (bawaannya F7) |
| exchange belum lengkap | F5 + F2 (callsign dia dan exchange) dan fokus ke kolom berikutnya |
| Anda sudah menjawab callsign itu dan kursor ada di kolom exchange yang masih kosong | F8 (AGN): minta diulang |
| seperti di atas, tetapi pada kontes dengan lokator dan yang kurang hanya lokator, atau hanya nomor | «LOC?», atau tombol yang memuat «NR?» di teks atau labelnya (bawaannya F9): hanya menanyakan yang kurang |
| exchange lengkap | F3 (TU) dan mencatat QSO |
| exchange lengkap, tetapi callsign Anda koreksi setelah menjawab | F5 + F3 (callsign yang benar dan TU) dan mencatat QSO |
| Anda menulis stasiun lain di atas yang sebelumnya | F5 + F2 ke stasiun baru; exchange stasiun pertama dihapus |

Saat S&P:

| Situasi | Enter melakukan |
|---|---|
| kolom callsign kosong | tidak ada |
| kursor di callsign | F4 (callsign saya), setiap kali Anda menekannya; kursor tetap di sana |
| kursor di exchange, yang belum lengkap | F4 (callsign saya) |
| kursor di exchange, sudah lengkap (walaupun hanya usulan) | F2 (exchange) dan mencatat |
| Ctrl+Enter dengan exchange lengkap | F2 (exchange) dan mencatat, dari kolom mana pun |

Ketika stasiun itu menjawab Anda, masuklah ke exchange dengan Spasi atau Tab. Jadi setelah ada jawaban Anda hanya maju bila Anda sendiri yang memutuskan, dan exchange yang diusulkan program tidak mencatat apa pun dengan sendirinya.

**VFO diputar saat S&P** (hanya HF). Jika Anda bergeser dari stasiun yang sudah ditulis tetapi belum dipanggil, callsign dihapus dari kolom, sehingga Anda tidak mencatat satu stasiun pada frekuensi stasiun lain. Ia tetap ada di band map, di tempatnya semula, dengan tanda redup «belum dipanggil». Jika exchange sudah Anda tulis, tidak ada yang disentuh. Dimatikan dengan **Cambio di stazione in S&P** (Ganti stasiun di S&P) (bab 15).

**Kapan QSO masuk ke log.** QSO dicatat ketika pesan yang menutupnya benar-benar mulai dipancarkan. Jika pesan tidak terkirim (radio atau port tidak terhubung, PTT belum siap, pemancaran tidak diizinkan, Esc sebelum dimulai), kolom tetap terisi dan terbaca «⚠ … tidak dicatat, pesan tidak terkirim»: tekan Enter lagi, atau **Ctrl+Enter** untuk tetap mencatat. Dengan Esc saat pesan sudah di udara, QSO sudah ada di log, dan program memberi tahu. Jika tidak ada yang harus dipancarkan, QSO langsung dicatat.

Di phone, F5 + F2 adalah dua pesan suara berturut-turut, dengan PTT tetap aktif.

**LOC? dan NR?** Di phone, jika pesan tidak punya file WAV atau tidak ada tombol bernama «NR?», tidak ada yang dipancarkan dan sebuah pemberitahuan meminta Anda menanyakannya dengan suara: «Nomor kurang: tanyakan dengan suara». Agar program yang menanyakannya, pilih file WAV dan tulis `NR?` di labelnya. Di CW dan RTTY dikirim AGN jika pesan «LOC?» kosong atau tidak ada tombol yang berisi «NR?». Untuk selalu memakai AGN, matikan **Manca un pezzo** (Kurang satu bagian) (bab 15).

**Gaya CT/QARTest**: Enter mencatat QSO bila exchange lengkap; Ins = callsign dia dan exchange; + (juga yang di keypad numerik) = F3 (TU) dan mencatat. Jika ada kolom yang kosong: «⚠ … kurang: QSO tidak dicatat».

Tombol **Ins** mengirim «callsign dia + exchange» juga dalam mode ESM.

**«NR?» setelah mencatat.** Dengan kolom callsign kosong, F2, Ins, dan pesan lain yang memuat nomor urut mengulang exchange dari QSO terakhir yang Anda catat, dengan nomornya (F1 dan F3 tidak). Di phone, bilah bawah menampilkan nomor yang harus diulang dengan suara: «Mengulang 123 ke …».

### Callsign yang menunggu (Alt+A)

Anda sedang RUN dan dua stasiun memanggil: tulis callsign pertama dan tekan **Alt+A** (atau **Modifica › Metti in attesa il nominativo scritto** (Edit › Buat callsign yang tertulis menunggu)). Callsign masuk ke baris «Menunggu», kolom menjadi kosong, dan Anda mengerjakan yang satunya. Setelah QSO dicatat, yang pertama menunggu masuk **sendiri ke kolom**: tidak ada yang dipancarkan, Anda yang menjawab dengan Enter. Berlaku di CW, SSB, dan RTTY; di CW dan RTTY bisa juga dengan **Ctrl + klik** pada callsign di teks yang diterima.

- **Klik** pada callsign yang menunggu: langsung ke kolom; **klik kanan**: dihapus. Warnanya sama dengan band map.
- Stasiun yang sudah dihubungi masuk dengan peringatan; dengan **Lavora i doppi in RUN** (Kerjakan dupe di RUN) dimatikan (bab 15), mereka tidak masuk.
- Jika exchange stasiun itu sudah Anda tulis, callsign tetap di kolom.
- Baris dikosongkan jika Anda berganti mode, bergeser lebih dari 1 kHz, atau pindah ke S&P.

**Satu pesan saja.** Di RTTY, bila ada yang menunggu, Enter yang menutup QSO mengirim satu pesan tunggal sebagai ganti F3 yang sekaligus memanggil stasiun berikutnya: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Di CW ini hanya terjadi jika Anda mengaktifkan **Nominativi in attesa in CW** (Callsign yang menunggu di CW) (bab 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. Di phone tidak pernah.

**QSO setengah jalan di VHF.** Dari 50 MHz ke atas, jika Anda sudah menjawab sebuah stasiun atau menyalin sesuatu lalu sinyalnya hilang, **Alt+A** menaruhnya di antara QSO **Da finire** (Belum selesai), di bawah kolom. Di S&P ia selalu masuk ke sana. Nomornya kembali bebas: jika stasiun itu memanggil lagi, ia mendapat nomor baru.

- **Klik** pada callsign: frekuensi, mode, dan apa yang sudah Anda salin kembali ke tempatnya, termasuk bagian yang tidak dipahami program.
- **Klik kanan**: **Gira l'antenna a …°** (Putar antena ke …°), ke arah saat itu, atau **Togli dall'elenco** (Hapus dari daftar). Antena hanya berputar dari sini.
- Yang terlihat enam; sisanya ada di **altri … ▾** (… lainnya ▾).
- Daftar tetap ada walaupun Anda menutup program. Stasiun keluar dari daftar saat Anda mencatat QSO di band itu, juga dengan callsign yang sudah dikoreksi; jika Anda membatalkan pencatatan itu, ia kembali ke daftar, selama log masih terbuka. Dalam grup di IAC, setiap orang melihat miliknya sendiri.

### Pemeriksaan sebelum mencatat

Sebelum mencatat, program memeriksa kolom-kolom:

| Kolom | Pemeriksaan |
|---|---|
| Lokator | 6 karakter (atau 8; 4 bila peraturan mengizinkan), valid |
| Grid 4 karakter | jika kontes meminta grid, yang valid (mis. JN61); jika meminta 6 karakter, QSO hanya dicatat dengan Ctrl+Enter dan bernilai 0 poin sampai Anda melengkapinya. Di 50 MHz, untuk stasiun di luar Region 1, cukup 4 |
| Nomor urut | hanya angka, paling banyak 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 (pada IARU HF juga singkatan sebuah asosiasi) |
| Kolom dengan daftar | nilainya ada di daftar yang diizinkan (provinsi, negara bagian, seksi…) |

Pada kontes UBA (UBA DX, PSK63, Spring, ON Contest) **seksi UBA yang tidak ada dalam daftar** tidak memblokir: QSO dicatat sebagaimana ditulis dan di bawah kolom muncul «⚠ sezione … non in elenco — accettata come scritta» (seksi … tidak ada dalam daftar — diterima sebagaimana ditulis); QSO juga masuk ke QSO yang perlu ditinjau (File › Verifica del regolamento (File › Pemeriksaan peraturan)). «XXX» (bukan anggota) ada dalam daftar: tidak ada peringatan, tetapi pada UBA DX tidak berlaku sebagai multiplier. Callsign khusus Belgia (OR, OS, OQ, OP0…) dihitung sebagai prefiks tersendiri, dihitung seperti pada WPX (OR50UBA → OR50, OS0S → OS0).

Hal yang sama berlaku untuk negara bagian, provinsi, dan seksi pada kontes ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day, dan QSO party: singkatan di luar daftar dicatat sebagaimana tertulis, dengan peringatan, tetapi **tidak memberi multiplier** sampai Anda mengoreksinya. Singkatan yang menunjuk tempat yang sama dihitung sebagai satu: PQ dan QC, PEI dan PE, NWT dan NT, dan hampir di semua kontes NL dan NF.

Jika ada kolom yang tidak sesuai, QSO tidak dicatat: pesan menjelaskan apa yang salah dan fokus pindah ke kolom itu. **Ctrl+Enter** tetap mencatat.

Jika **exchange belum lengkap**, Ctrl+Enter membuka jendela «QSO tidak lengkap»: disebutkan apa yang kurang dan bahwa dengan begitu QSO bernilai 0 poin. **Salvalo lo stesso (S)** (Tetap simpan (S)) memasukkannya ke log dengan «(perlu dilengkapi)», **Non salvarlo (N)** (Jangan simpan (N)) membuangnya, Esc kembali ke kolom. Di **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Pengaturan › Radio, keyer, dan audio… › QSO tidak lengkap) Anda bisa memilih **Salva e consuma il numero** (Simpan dan pakai nomornya): langsung disimpan, tanpa pertanyaan. Dalam kedua kasus tidak ada yang dipancarkan. QSO yang perlu dilengkapi tidak membuat QSO bagus yang dibuat sesudahnya menjadi dupe; setelah dilengkapi, poinnya kembali.

**Callsign meragukan.** Jika callsign tidak ada di basis data dan ada yang mirip, begitu Anda berhenti mengetik (atau keluar dari kolom) di bawah kolom muncul «… tidak ada di basis data; mungkin …». Ini hanya peringatan: tidak menahan Enter.

**Negara tidak dikenal dan portabel.** Di bawah kolom bisa juga muncul «negara tidak dikenal: periksa callsign», bila cty.dat tidak mengenalinya, dan «sudah dihubungi sebagai IK1ABC pukul 12:34», bila stasiun itu sudah ada di log dengan atau tanpa /P, /QRP, /M, atau /A. Keduanya dimatikan di **Tasto Invio** (Tombol Enter) (bab 15).

Lalu ada **peringatan lunak**, yang meminta Enter kedua:

- lokator berbeda dari yang diketahui untuk callsign itu (di luar kontes VHF; untuk VHF lihat di bawah);
- nomor urut jauh lebih tinggi daripada yang diterima dalam dua jam terakhir (perlu minimal 10 QSO);
- frekuensi di luar semua band («… kHz di luar semua band: di log akan masuk ke …»).
- laporan yang mustahil (mis. 95);
- callsign yang baru setengah tertulis (mis. «IK8?»);

- IOTA: referensi yang tidak ada di daftar, milik negara DXCC yang berbeda dari callsign, atau berbeda dari yang tercatat untuk callsign tersebut (dari log, call history, spot cluster, atau negaranya).

Pada Enter pertama muncul peringatan (kuning, dengan «Invio di nuovo per registrare» = Enter sekali lagi untuk mencatat); pada Enter kedua QSO dicatat.

**Kontes VHF: lokator perlu dikonfirmasi.** Pada kontes dengan pertukaran lokator (dari 50 MHz ke atas), jika lokator yang diterima tidak cocok dengan lokator QSO sebelumnya dengan stasiun yang sama di log ini, dari call history, atau dari basis data (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), sebelum dicatat muncul pertanyaan singkat, misalnya «JN61FW atteso (call history): registro JN61FX?» (JN61FW diharapkan (call history): catat JN61FX?). **Enter** = Ya, QSO dicatat dengan lokator yang ditulis; **Esc** = Tidak, kembali ke kolom lokator untuk memperbaikinya. Jika stasiun dikenal di beberapa kotak dan lokator yang ditulis adalah salah satunya, tidak ada pertanyaan. Jarak yang tidak biasa tidak ditandai selama trafik, hanya dalam pemeriksaan peraturan.

**Lokator dan negara.** Jika di grid itu tidak dikenal stasiun dari negara tersebut, di bawah kolom muncul misalnya «JN41: di sini tidak dikenal stasiun DL». Ini tidak menahan Enter; pada kontes lewat Bulan tidak ada.

**Lokator yang belum pernah terdengar.** Jika Anda mencatat dengan lokator yang masih abu-abu, yaitu yang diusulkan program, QSO ditandai «(lok. belum dikonfirmasi)». Untuk mengonfirmasinya, lewati kolom itu dengan Spasi, Tab, atau Enter sebelum mencatat; sesudahnya, gunakan **Locatore confermato** (Lokator dikonfirmasi; Ctrl+klik kanan pada QSO) atau hilangkan tandanya di **Modifica QSO** (Edit QSO). Tanda itu tetap di log Anda: tidak keluar ke file yang dikirim.

### IOTA: grup dan multiplier di mode lain

Pada kontes dengan kolom IOTA (RSGB IOTA):

- bila kolom berisi referensi, di baris pertama di bawah kolom muncul **referensi · nama grup** (mis. «EU-017 · Eolie (Aeolian) Islands»); daftar IOTA harus ada di folder `dati` (bab 2);
- setelah callsign diketik, kolom IOTA yang kosong terisi sendiri dengan referensi yang diharapkan: pertama dari log kontes, lalu call history, lalu spot cluster terakhir yang memuat referensi di komentarnya, terakhir negara DXCC jika cocok dengan satu grup IOTA saja (mis. G = EU-005). Jika Anda mengoreksinya, isian Anda yang dipakai;
- peringatan berwarna kuning: referensi tidak ada, milik negara DXCC lain, berbeda dari yang diharapkan;
- pada kontes yang multiplier-nya dihitung per band **dan per mode** (IOTA: CW dan SSB), jika referensi sudah dikerjakan di satu mode dan belum di mode lain, muncul misalnya «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 dikerjakan di CW pada 20 m, belum di SSB): saatnya meminta QSY ke phone, atau mengingatnya saat stasiun itu pindah ke SSB.

### Perintah di kolom callsign

Ketik lalu tekan Enter:

| Ketik | Yang terjadi |
|---|---|
| frekuensi dalam kHz (mis. `14025.3`) | QSY ke frekuensi itu |
| frekuensi di bawah 1000 (mis. `025.3`) | QSY di band yang sama: MHz saat ini dipertahankan |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | ganti mode |

### Dupe, multiplier, dan skor

Skor dihitung ulang sendiri pada setiap QSO, edit, atau penghapusan. Dupe tetap di log dengan «(dupe)» dan bernilai nol.

**Stasiun /MM pada CQ WW (CW, SSB, dan RTTY).** Stasiun maritim bergerak tidak punya negara: hanya berlaku sebagai multiplier zona, tidak pernah sebagai negara, tanpa peringatan. Zonanya adalah yang Anda terima (zona dari callsign rumah tidak diusulkan dan tidak dibandingkan dengan cty.dat); poin dihitung dari benua zona tersebut (I2XYZ/MM di zona 15 bernilai 1 poin bagi orang Italia, bukan nol seperti negara yang sama). Zona yang mengangkangi dua benua (20, 28, 40) dan /MM tanpa zona dihitung sebagai benua lain. Pada WPX, /MM tidak mengubah prefiks. Nomor urut yang dikirim adalah nilai tertinggi yang sudah dikirim + 1, sehingga tidak berulang setelah penghapusan. Apakah tunggal atau mulai dari 001 di setiap band ditentukan oleh peraturan kontes (IARU R1 VHF/UHF/µW dan hampir semua kontes VHF berbasis km: per band; Field Day di Ferragosto: tunggal). Pada beberapa kontes hal itu bergantung pada **kategori**: pada CQ WPX multi-two dan multi-multi, pada ARI DX dan Russian DX multi-multi, pada OK-OM DX multi-two, dan pada Trans-Tasman multi-multi nomor mulai lagi dari 001 di setiap band, pada kategori lain nomornya tunggal. Pilihannya terbaca di **Impostazioni › Dati e categoria di questo contest** (Pengaturan › Data dan kategori kontes ini), baris «Progressivo» (Nomor urut).

### Mengoreksi log

| Tindakan | Cara |
|---|---|
| Mengedit QSO | klik ganda pada baris, atau **Modifica › Modifica QSO selezionato (o l'ultimo)** (Edit › Edit QSO terpilih (atau yang terakhir)) |
| Menghapus QSO | Del pada baris, atau **Modifica › Cancella QSO selezionato** (Edit › Hapus QSO terpilih); program meminta konfirmasi |
| Membatalkan perubahan terakhir | **Ctrl+Shift+Z**, atau **Modifica › Annulla ultima modifica al log** (Edit › Batalkan perubahan terakhir pada log) |
| Mengosongkan baris input | **Alt+W** |
| Memberi negara yang benar pada sebuah callsign | Ctrl+klik kanan pada QSO di log, **… è di…** (… berasal dari…) |

**Sebelum menghapus**, sebuah jendela menyebutkan QSO mana itu dan apa yang hilang (multiplier dan poin): **Cancella (C)** (Hapus (C)), **Non contare, X-QSO (N)** (Jangan dihitung, X-QSO (N)), **Annulla (A)** (Batal (A)). Enter dan Esc membatalkan. Pertanyaan ini dimatikan di **Modifica › Chiedi prima di cancellare** (Edit › Tanyakan dulu sebelum menghapus).

Jendela **Modifica QSO** (Edit QSO):

| Kotak | Fungsi |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Waktu UTC) | waktu QSO |
| Frequenza (Frekuensi) | dalam kHz (14025.0) atau MHz (14.025); band dihitung ulang dari frekuensi |
| Modo (Mode) | mode QSO; saat berpindah dari CW ke SSB laporan bawaan 599 menjadi 59, dan sebaliknya, juga di exchange yang dikirim |
| Nominativo (Callsign) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Diterima: RST, Diterima: Lokator, …) | satu kotak untuk setiap unsur exchange kontes (seperti kolom-kolom terpisah ADIF: RST_RCVD, SRX, GRIDSQUARE…); jika QSO punya nilai tambahan, muncul **Ricevuto: altro** (Diterima: lainnya) |
| RST inviato (RST dikirim) | jika Anda mengubahnya dan tidak menyentuh exchange yang dikirim, exchange juga diperbarui (RST_SENT di ADIF) |
| Progressivo inviato (Nomor urut dikirim) | jika Anda mengubah nomornya tanpa menyentuh exchange dikirim, exchange juga ikut diperbarui |
| Scambio inviato (Exchange dikirim) | seperti yang muncul di Cabrillo (mis. 599 015) |
| Trasmettitore (Pemancar) | hanya pada kategori dengan dua sinyal: siapa yang membuat QSO, TX1 atau TX2 (run atau mult); ini kolom terakhir Cabrillo |
| Registrato col CAT perso (Dicatat saat CAT putus) | hanya pada QSO itu: hilangkan tandanya setelah memeriksa band dan frekuensi |
| Locatore non confermato (Lokator belum dikonfirmasi) | hanya pada QSO itu: hilangkan tandanya jika Anda memang mendengarnya; jika lokator diubah, tandanya hilang sendiri |

Yang diedit adalah salinan: QSO di log baru berubah setelah OK. Jika jam, frekuensi, atau nomor urut tidak valid, jendela tetap terbuka dan menyebutkan apa yang salah; data yang mustahil (zona 82, provinsi yang tidak ada) bisa dipertahankan dengan **Salva lo stesso** (Tetap simpan). Undo berlaku untuk input, edit, dan penghapusan yang dilakukan sejak log dibuka; satu seri QTC yang disimpan bersama dihapus sekaligus, begitu pula sebuah impor. Dalam multi-operator, undo hanya membatalkan apa yang Anda lakukan di PC ini, dan sampai juga ke stasiun kerja lain. **Non contare (X-QSO)** (Jangan dihitung): kotak centang di jendela edit (klik kanan pada baris), atau pilihan di menu Modifica, menyimpan QSO di log dengan 0 poin dan tanpa multiplier; baris menampilkan «(non conta)» dan di Cabrillo ditulis sebagai `X-QSO:`, sehingga lawan bicara tidak menjadi «tidak ada di log». Stasiun itu bisa dikontak lagi. Baris `X-QSO:` dari Cabrillo yang diimpor juga tidak dihitung. Di file EDI ia keluar sebagai baris `ERROR`: 0 poin, jam dan nomor yang Anda kirim tetap ada.

**Callsign ini berasal dari…** Jika cty.dat memberi sebuah stasiun negara yang salah (ekspedisi, callsign khusus), klik kanan pada spot lalu **… è di…** (… berasal dari…), atau Ctrl+klik kanan pada QSO di log: cari negaranya dan, bila perlu, tulis zona CQ dan ITU. Berlaku juga dengan /P, /M, dan /QRP, untuk semua kontes; poin dan multiplier langsung dihitung ulang. Dengan **Togli l'eccezione** (Hapus pengecualian) semuanya kembali seperti di cty.dat.

### Jam aktivitas dan jeda (Ctrl+O)

Banyak peraturan membatasi jam aktivitas operator tunggal: CQ WPX 36 jam dari 48, WAE 36 dari 48, ARRL 10 m 36 dari 48, Sweepstakes 24 dari 30 (semua stasiun), ARRL RTTY Roundup 24 dari 30 dengan paling banyak dua jeda, NAQP 10 dari 12, IOTA 12 dari 24 pada kategori 12 jam, CQ WW dan WPX «Classic» 24 dari 48, VHF «6 jam» dalam paling banyak dua periode. CQ WW, ARRL DX, dan IARU HF tidak punya batas. **Visualizza › Ore di attività e pause** (Tampilan › Jam aktivitas dan jeda) (Ctrl+O) menampilkan, untuk kategori yang dipilih di *Dati e categoria di questo contest* (Data dan kategori kontes ini):

- aturan: jam maksimum, jeda minimum, jumlah maksimum jeda atau periode, aturan 10 menit dan pergantian band per jam pada multi, dengan sumber dari peraturan (batas yang belum dipastikan ditandai sementara);
- dalam huruf besar, jam yang terpakai, yang tersisa (hijau, oranye di bawah 30 menit, merah bila sudah habis), jeda yang sedang berjalan dan berapa jeda lagi yang harus Anda ambil untuk sampai ke akhir;
- garis waktu kontes: aktivitas biru, jeda sah hijau, celah terlalu pendek (yang dihitung sebagai aktivitas) oranye, jeda yang dinyatakan di atas bilah, «sekarang» merah;
- daftar rentang tanpa QSO, mana yang berlaku sebagai jeda dan mana yang tidak;
- saran: pukul berapa jam habis jika Anda beroperasi tanpa berhenti, berapa jeda yang tersisa, jam-jam dalam sehari dengan QSO paling sedikit sejauh ini (terbaik untuk berhenti).

**Cara menghitungnya.** Seperti yang dilakukan log checker, setiap menit dengan setidaknya satu QSO (atau satu QTC pada WAE) adalah aktivitas; rangkaian menit tanpa QSO hanya menjadi jeda sah bila mencapai durasi minimum, jika tidak dihitung sebagai aktivitas. Jadi di antara dua QSO sisakan satu menit lebih dari minimum: untuk jeda 60 menit, setelah QSO pukul 12:00 berikutnya pukul 13:01 atau sesudahnya (12:00 → 13:00 hanya menyisakan 59 menit bebas). Waktu sebelum QSO pertama dan setelah yang terakhir adalah jeda; pada Stew Perry menit-menit itu pun dihitung sebagai aktivitas jika celahnya kurang dari 30 menit. Pada ARRL RTTY Roundup hanya dua jeda terpanjang yang berlaku. Jika Anda melewati batas, program menyebutkan mulai pukul berapa dan berapa QSO yang berisiko tidak dihitung (banyak peraturan hanya menghitung jam-jam pertama). Ini hanya peringatan, kecuali pada kategori VHF 6 jam (di bawah ini): Anda bisa terus mencatat dan QSO tambahan tetap di log dan di skor (juga pada Sweepstakes, 24 jam dari 30): log checker yang memutuskan.

**Kategori VHF 6 jam** (Trofeo ARI 59 dan 60, Marconi 59, IARU 6H, dan sejenisnya). Hitungan dimulai dari QSO pertama dan tidak bisa dipilih: yang berlaku adalah jeda pertama yang cukup panjang, diukur dari satu QSO ke QSO berikutnya. Di sini QSO yang dibuat setelah 6 jam tetap di log tetapi bernilai 0 poin. Pada Marconi, 6 jam itu berturut-turut, termasuk jedanya. Bila jam dihitung per band (Trofeo ARI, Marconi, IARU 6H), jendela dan peringatan juga menghitung setiap band sendiri-sendiri: jendela menampilkan band yang dipakai, atau band QSO terakhir, dan menuliskan yang mana. Dalam pemeriksaan peraturan, band ditulis di depan baris, mis. «2 m: …».

**Skor Classic.** Jika kategori memuat overlay CLASSIC (CQ WW, CQ WPX), di bawah skor muncul «Classic (prime 24 h di attività)» (Classic (24 jam aktivitas pertama)) dengan skor dari 24 jam aktivitas pertama saja, dihitung seperti di atas dengan jeda minimal 60 menit: peraturan menyatakan bahwa jika log memiliki lebih banyak, hanya 24 jam pertama yang dihitung. Jika Anda sudah melewatinya, baris itu menyebutkan mulai pukul berapa QSO tidak dihitung untuk Classic; skor normal tetap dari seluruh log. Baris yang sama ada di ringkasan dan di pemeriksaan peraturan.

**FT4 Field Day, kategori 12 jam.** Di «Waktu» pilih 12-HOURS: program sendiri menghitung 12 jam UTC dengan poin terbanyak, meskipun tidak berurutan; di samping skor terbaca misalnya «(12/20 h)».

**Jeda yang dinyatakan.** «Inizio pausa» (Mulai jeda) dan «Fine pausa» (Selesai jeda) menandai jeda yang sedang Anda ambil; «Aggiungi pausa…» (Tambah jeda…) mencatatnya secara manual (`gg/mm hh:mm - gg/mm hh:mm`, atau hanya `hh:mm - hh:mm`, dengan catatan setelah titik koma). Program memberi tahu apakah jeda itu sah, terlalu pendek, atau ada QSO di dalamnya. Yang selalu dihitung adalah menit tanpa QSO di log: menyatakan jeda berguna untuk memantaunya. Awal kontes diambil dari peraturan dan QSO pertama; dengan «Cambia inizio…» (Ubah awal…) Anda memilihnya sendiri. Pada kontes yang terbagi dalam sesi atau malam, awal yang ditulis manual hanya berlaku untuk sesinya sendiri, yaitu sesi pada hari itu dengan jam terdekat: band lain dan malam lain tetap memakai jadwalnya. **QSO uji coba.** Pada jam mulai, jika di log ada sedikit QSO (paling banyak 30) yang dibuat dalam tiga jam sebelumnya, program bertanya apakah akan mengarsipkannya dan mulai lagi dari 001; salinan lengkap log tetap ada di folder log, dalam file `.prova-….yalog`. Jendela itu tidak mengambil fokus, jadi Anda bisa terus mengetik. Jika peraturan tidak menyebutkan jamnya, pertanyaan baru muncul setelah Anda memilihnya dengan «Cambia inizio…».

**Sedang jeda.** Pada kontes dengan batas jam, setelah 10 menit tanpa QSO, di samping jam muncul misalnya «Jeda 0:42, sah pukul 04:01»; begitu berlaku, tulisannya menjadi «sudah sah». Jika Anda mulai lagi dalam 20 menit terakhir sebelum jeda itu sah, dan Anda memerlukan jeda tersebut, program memperingatkan dan perintah tidak dijalankan: ulangi untuk mulai lagi, Esc untuk tetap jeda. Jika Anda sudah sedang memanggil, tidak ada yang ditanyakan.

**Waktu di band.** Jika kategori Anda memiliki aturan 10 menit atau batas jumlah pergantian per jam, di samping jam terbaca «20 m: bebas pukul 14:13» dan «pergantian 9/10»: berlaku juga untuk operator tunggal (misalnya pada EUHFC, di mana pergantian mode pun dihitung). Oranye berarti Anda di batasnya, merah berarti QSO sekarang melanggar aturan; jika Anda berpindah terlalu cepat, sebuah peringatan menyebutkan alasannya. Dengan satu PC saja pemancaran tidak diblokir; dengan beberapa stasiun kerja dalam jaringan diblokir, kecuali mikrofon (bab 12, **TX VIETATO** (TX DILARANG)).

Kedua hitungan dan peringatannya dimatikan di jendela jam aktivitas (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** Peraturan mengizinkan paling lama 10 menit sejak QSO pertama di 160, lalu jeda 10 menit; QSO di band lain menutup sesi. Di samping jam ada hitung mundur («160 m: sampai 18:42» atau «160 m: jeda sampai 18:53»), dengan peringatan 2 menit sebelum berakhir. QSO selama jeda bisa dicatat, tetapi program memperingatkan; program juga memberi tahu jika Anda pindah ke 160 m sebelum jeda selesai. Nomor MDXC yang diterima ditulis di kolom ketiga: nilainya 10 poin (20 untuk IQ dan IY).

Saat tersisa 30 dan 10 menit aktivitas, dan saat habis, muncul peringatan di bilah bawah (dapat dimatikan di jendela yang sama).

**PC tetap terjaga.** Selama kontes, dengan log terbuka, PC tidak masuk mode tidur dan layar tetap menyala; setelah kontes selesai, atau program ditutup, semuanya kembali seperti semula. Bawaannya aktif dan dimatikan di jendela ini. Di Linux diperlukan `systemd-inhibit`, di Mac `caffeinate`, yang biasanya sudah tersedia; di Linux dan Mac fungsi ini belum diuji.

**Jam.** Saat dimulai dan kemudian setiap jam, program menanyakan waktu ke server NTP (pool.ntp.org, lalu time.google.com) dan memperingatkan jika jam PC meleset lebih dari 2 detik, beserta selisihnya: sinkronkan waktu di sistem operasi, sebaiknya sebelum kontes, karena waktu QSO berasal dari PC. Waktu PC tidak diubah. Pemeriksaan ini dimatikan, atau diulang segera, di jendela jam aktivitas; jika tidak ada jaringan atau port UDP 123 tertutup, program memberi tahu sekali: cocokkan waktunya secara manual.

### Pemeriksaan peraturan dan QSO yang perlu ditinjau

**File › Verifica del regolamento** (File › Pemeriksaan peraturan) memeriksa log sebelum dikirim: kategori, daya yang dikirim dalam exchange melebihi batas kategori (ARRL DX dari luar W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Daya dikirim 1000 W, kategori LOW (maks 100 W))), QSO yang tidak diizinkan atau di luar segmen, jam aktivitas dan jeda, skor Classic jika dinyatakan, aturan 10 menit dan pergantian band (dihitung per pemancar, dan juga per mode bila peraturan menyebutkannya), nomor urut yang tidak naik, ke mana dan kapan log dikirim. Di bawahnya ada daftar **QSO da rivedere** (QSO yang perlu ditinjau), satu per baris dengan alasannya:

- callsign yang tidak ada di MASTER.SCP (untuk /P, /MM, dan sejenisnya callsign rumah juga berlaku): «unico, non in MASTER.SCP» (unik, tidak ada di MASTER.SCP) jika Anda hanya mengerjakannya sekali, jika tidak berapa kali;
- tanpa MASTER.SCP dimuat, semua callsign unik;
- zona CQ atau ITU berbeda dari yang diharapkan: dari call history, atau dari cty.dat untuk negara dengan satu zona saja (untuk AS, Kanada, Rusia Asia, Australia, Brasil, dan negara lain dengan beberapa zona hanya dari call history). /MM pada CQ WW tidak dibandingkan.
- kontes VHF (bukan yang lewat Bulan): jarak melebihi batas wajar untuk band dan mode, «spesso un locatore copiato male» (sering lokator salah salin). Batas di phone dan CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 dan 9 cm 1000, 6 dan 3 cm 900, 24 GHz 600, gelombang milimeter 400–200; dengan FT8/FT4 dan meteor scatter (MSK144, JT6M, FSK441) sedikit lebih (2 m: 2500 dan 2400 km). 6 m (Es, F2) tidak diperiksa.
- ARRL 160 m: seksi ARRL/RAC yang tidak cocok dengan area callsign (mis. W1ABC yang memberi STX; KH6 = PAC, KL7 = AK, KP4 = PR atau VI, VE3 = ONE/ONN/ONS/GH). Selama QSO peringatan yang sama muncul di bawah kolom («— accettata come scritta» (diterima sebagaimana ditulis)) dan QSO dicatat apa adanya: di AS orang boleh beroperasi di luar areanya sendiri, portabel «W1ABC/5» berlaku untuk area 5.
- nilai yang diterima di luar daftar (mis. «sezione QQQ non in elenco» (seksi QQQ tidak ada dalam daftar), atau powiat SP DX RTTY yang tidak ada dalam daftar resmi);
- QSO yang dicatat saat CAT putus: «periksa band dan frekuensi»;
- QSO yang dibuat dalam multi-operator saat aturan melarang memancar: «periksa pergantian band» (bab 12);
- mode yang tidak termasuk dalam kontes: 0 poin;
- band, atau mode di band itu, yang tidak diizinkan peraturan;
- QSO yang perlu dilengkapi, beserta apa yang kurang, dan QSO yang dibuat setelah kontes berakhir;
- lokator yang belum dikonfirmasi, dan lokator yang tidak cocok dengan negaranya;
- laporan yang mustahil dan callsign yang tidak lengkap;
- negara tidak dikenal, dan stasiun yang sama dihubungi dengan dan tanpa /P, /QRP, /M, atau /A;
- zona, provinsi, seksi klub, pulau, atau lokator yang berbeda dari yang dikirim stasiun yang sama di QSO lain: «Zona 04, di QSO lain 05»;
- callsign yang hanya sekali dihubungi dan hampir sama dengan callsign yang dihubungi beberapa kali: «mirip K5ZD, dihubungi 3 kali».

**ARRL 10 m, exchange campuran.** W/VE dan XE (juga KH6 dan KL7) mengirim negara bagian atau provinsi, DX mengirim nomor urut. Jika DX mengirim singkatan atau W/VE/XE mengirim angka, QSO dicatat sebagaimana ditulis, dengan peringatan di bawah kolom («… — accettato come scritto» (diterima sebagaimana ditulis)) yang tidak memblokir; pemeriksaan peraturan menyebutkan berapa jumlahnya. QSO tetap bernilai poinnya; angka sebagai pengganti negara bagian tidak memberi multiplier, sedangkan untuk DX multiplier tetap berasal dari callsign.

**QTC pada WAE.** Pemeriksaan peraturan dan pemeriksaan Cabrillo juga memberi tahu jika QTC yang Anda kirim berbeda dari QSO sebagaimana adanya di log sekarang («dikirim «0648 DL1ABC 12», di log sekarang «0648 DL1ABD 12»»), atau jika QSO itu sudah tidak ada. Di file, QTC tetap seperti yang benar-benar dikirim.

**Klik ganda** pada sebuah baris membuka **Modifica QSO** (Edit QSO); setelah OK daftar diperbarui. Callsign yang benar tetap apa adanya: daftar ini untuk memeriksa ulang, tidak menghapus apa pun.

Pada WAE berikutnya ada daftar **QTC da rivedere** (QTC yang perlu ditinjau), satu baris per seri: waktu di luar periode kontes; callsign dari baris yang diterima yang tidak ada di MASTER.SCP (jika dimuat); seri tidak lengkap (baris lebih sedikit dari yang dinyatakan dalam «n/m») atau baris tanpa waktu, callsign, atau nomor; penomoran seri sendiri yang terlewat, berulang, atau mundur, dan seri dari stasiun yang sama diterima dua kali; lebih dari 10 QTC dengan stasiun yang sama; QSO yang dilaporkan kepada stasiun itu sendiri; QTC dengan arah yang tidak diizinkan (EU-EU, atau DX-DX di CW/SSB).

## 6. Makro F1–F12

Tombol F1–F12 (atau tombol di kanan baris input) mengirim makro mode saat ini: CW, RTTY (juga PSK dan mode digital lain), atau pesan suara di SSB, FM, dan AM. Pada tombol tertera label makro.

**Klik kanan pada tombol**: membuka jendela kecil berisi pesan tombol itu, dalam mode dan seri yang sedang dipakai; **Tutte le macro…** (Semua makro…) membuka jendela lengkapnya.

**Pesan berbeda di S&P.** Setiap tombol bisa punya pesan sendiri untuk S&P, di CW, RTTY, dan phone. Ini opsional: jika kosong, di S&P berlaku pesan RUN, dan bawaannya semua kosong. Untuk menulisnya, pindah ke S&P dan klik kanan pada tombol: **Messaggio di RUN…** (Pesan RUN…) membuka pesan RUN, **Togli la versione S&P** (Hapus versi S&P) kembali ke pesan bersama. Tombol yang punya pesan S&P ditulis *miring*. Jika F1 di S&P berisi pesan tanpa «CQ» (misalnya `QRL?`), ia tidak mengaktifkan RUN. Pesan QTC hanya punya satu seri.

### Makro bawaan

| Tombol | CW | RTTY | SSB (label) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Exchange) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Call saya) |
| F5 | `!` | `!` | Suo call (Call dia) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** adalah pesan tanpa tombol: ESM mengirimnya bila yang kurang hanya lokator. Di CW dan RTTY pesan ini ditulis di **Controlla i messaggi** (Periksa pesan) (di bawah ini) atau di jendela pesan, baris **ESM: manca il locatore** (ESM: lokator kurang); di phone berupa file WAV, yang dipilih di sana.

### Periksa pesan

Setiap kali Anda memulai kontes baru, setelah data dasar, terbuka **Controlla i messaggi** (Periksa pesan). Ada satu tab untuk setiap mode kontes: di kiri bagaimana setiap pesan ditulis, di kanan bagaimana ia akan keluar di udara, dengan callsign contoh. Di sini tidak ada yang dipancarkan.

- Masalah ditandai dengan ⚠: CQ kosong atau tanpa callsign Anda, exchange kosong atau tidak ada, perintah dalam kurung kurawal yang tidak dikenal, file WAV yang sudah tidak ada.
- Di CW dan RTTY teksnya diperbaiki di situ; di phone **▶** memperdengarkan file, tanpa PTT.
- Pada kontes dengan lokator, baris terakhir, **ESM**, adalah pesan «LOC?».
- **Vanno bene, comincia** (Sudah benar, mulai; juga Enter) menyimpan; **Tutte le macro…** (Semua makro…) membuka jendela lengkapnya; **Chiudi senza cambiare** (Tutup tanpa mengubah) membiarkan semuanya seperti semula.

### Variabel

| Variabel | Menjadi |
|---|---|
| `*` atau `{MYCALL}` | callsign Anda |
| `!` atau `{CALL}` | callsign di kolom |
| `#` atau `{NR}` | nomor urut yang akan dikirim (3 digit) |
| `{EXCH}` | exchange yang akan dikirim menurut kontes; laporannya adalah yang ada di kotak **RST tx** |
| `{LOC}` | lokator Anda |
| `{WIPE}` | tidak memancar: mengosongkan baris input |
| `{SPOT}` | tidak memancar: mengirim ke cluster spot callsign di kolom pada frekuensi saat ini |
| `{LOG}` | mencatat QSO setelah pesan, di CW, RTTY, dan fonia. Bila exchange belum lengkap tidak memancar dan memberi peringatan; bila kolom callsign kosong hanya mengirim pesan |
| `<` dan `>` (hanya CW) | kecepatan +2 atau −2 WPM mulai titik itu; di akhir pesan kembali ke kecepatan yang dipilih dengan PgUp / PgDn, juga jika Anda mengubahnya sementara itu |
| `{CR}` (hanya RTTY) | baris baru di titik itu |

Di CW 599 selalu menjadi 5NN; pada nomor urut, angka nol dan sembilan disingkat sesuai **Numeri tagliati in CW** (Angka disingkat di CW) (bab 15). Zona dan kolom lain selalu tetap berupa angka: pada CQ WW dikirim «5NN 15», bahkan ketika nomor urut QSO sama dengan angka zona. Pada ARRL DX dari luar W/VE daya dikirim persis seperti yang Anda tulis di *Potenza (W)* (Daya (W)) pada data stasiun («5NN 100», «5NN 1000»): tanpa 1K atau KW otomatis dan tanpa angka disingkat; jika Anda lebih suka «KW» atau «1TT», tulis di makro.

Makro bawaan tidak memuat `{LOG}`: untuk memakainya, tulis di akhir pesan salam, misalnya F3 = `TU * {LOG}`. Dengan ESM aktif pun QSO tetap dicatat sekali saja.

### Baris baru otomatis di RTTY

Di bagian RTTY jendela makro ada **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Baris baru otomatis — Baris baru sebelum dan sesudah setiap makro RTTY (disarankan)), aktif secara bawaan. Setiap makro dimulai di baris baru dan diakhiri dengan baris baru, seperti di MMTTY dan program kontes: penerima melihat setiap kiriman di barisnya sendiri. Jika dimatikan, hanya teks yang dikirim, diikuti satu spasi.

### Mengimpor makro N1MM

**File › Importa › Macro N1MM (.mc)…** (File › Impor › Makro N1MM (.mc)…) membaca satu atau beberapa file `.mc`. Yang dipakai adalah tombol F1–F12 dari kedua bagian, RUN dan S&P; tombol S&P yang sama dengan tombol RUN tidak disalin. Kelompok ditentukan begini: file dengan WAV atau «SSB» di namanya → pesan suara; «Digi» atau «RTTY» di nama, atau `{TX}` di teks → RTTY; selain itu CW. Variabel N1MM dikonversi (`{SENTRST}` → 599, `#` → `{NR}`); yang tidak dikenal YA-CONTEST dibuang.

## 7. CW

### Pemancaran

Keyer dipilih di **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Pengaturan › Radio, keyer, dan audio › Keying CW):

| Pilihan | Cara memancar |
|---|---|
| none | tanpa keyer |
| winkeyer | WinKeyer di port yang dipilih; kecepatan, weight, dan waktu PTT (untuk band yang dipakai) berasal dari YA-CONTEST |
| dtr / rts | jalur DTR atau RTS dari port serial (bisa juga port yang sama dengan CAT, dengan jembatan internal) |
| audio | nada CW ke input audio radio, yang tetap di USB/AM/FM; pesan yang ditekan berturut-turut masuk antrean |
| cat | CW dibangkitkan oleh radio lewat CAT, jika Hamlib mendukung |

Dengan DTR/RTS, jika PTT memakai jalur yang sama dengan keyer, PTT terpisah tidak dipakai.

**Kecepatan.** PgUp / PgDn: ±2 WPM, langsung juga pada keyer (10 sampai 60 WPM). Kecepatan disimpan. Di makro, `<` dan `>` mengubahnya untuk sebagian pesan; jika Anda menekan PgUp atau PgDn selama bagian itu, selisihnya tetap berlaku.

**CW lewat CAT.** Kecepatan YA-CONTEST juga dikirim ke keyer radio, jika radio menerima perintahnya; jika tidak, tetap berlaku kecepatan yang diatur di radio. **Yaesu** (mis. FTDX10, FT-891) hanya memancarkan kata utuh: yang Anda ketik di keyboard CW dikirim saat spasi ditekan atau setelah jeda singkat, dan setiap kata menunggu kata sebelumnya selesai. Icom, Kenwood, dan Elecraft juga menerima satu huruf demi satu huruf. **Keyboard CW lewat CAT** (Pengaturan › Radio, keyer, dan audio) menentukan pilihannya: otomatis, huruf demi huruf, per kata utuh. Jika ada yang tidak beres, aktifkan **Catatan terperinci**: file `dettaglio.log` di folder diagnosi menunjukkan apa yang dikirim, kapan, dan dengan kesalahan apa.

**Weight.** **Peso del CW** (Weight CW): 50 = normal (garis = 3 titik), lebih tinggi = tanda lebih berat, dari 25 sampai 75. Berlaku untuk DTR/RTS, WinKeyer, dan audio.

**Esc** langsung menghentikan pemancaran, di mana pun fokus berada.

Teks yang dipancarkan muncul berwarna merah di panel **Testo ricevuto** (Teks diterima), di baris baru, **karakter demi karakter saat keluar** (dengan WinKeyer dan keyer DTR/RTS; dengan CW lewat CAT seluruhnya saat mulai), bila panel terlihat (CW dengan dekoder aktif). Jika Anda menghentikan dengan **Esc**, terlihat sampai mana pesan terkirim.

### Keyboard CW (Ctrl+K atau Alt+K)

Hanya di CW. **Ctrl+K** atau **Alt+K** membuka jendela kecil **Tastiera CW** (Keyboard CW):

- saat dibuka PTT aktif (setelah pemeriksaan multi-operator dan amplifier);
- setiap karakter yang Anda ketik langsung dikirim (dengan CW lewat CAT pada Yaesu, setiap kata); menghapus tidak menarik kembali yang sudah dipancarkan;
- **Enter**, atau **Ctrl+K** / **Alt+K** lagi, menutup jendela setelah karakter terakhir dalam antrean dan melepas PTT;
- **Esc** langsung menghentikan pemancaran dan menutup jendela, juga saat menunggu kata terakhir;
- teks yang dikirim muncul berwarna merah di Teks diterima, saat keluar.

Di RTTY, **Ctrl+K** / **Alt+K** justru memindahkan kursor ke kotak teks bebas (lihat bab RTTY).

Diperlukan keyer CW yang sudah dikonfigurasi; di mode lain program menampilkan «Tastiera CW: passa prima in CW» (Keyboard CW: pindah dulu ke CW).

### Penerimaan: dekoder dan waterfall

Dengan **Decodificatore CW** (Dekoder CW) aktif (bawaan), dalam mode CW panel **Testo ricevuto** menampilkan teks yang didekode dari input audio radio, dengan **waterfall horizontal** di atasnya. Dekoder berasal dari CWKey milik IZ0JNY.

- Dekoder mengunci sinyal di dalam filter CW yang dibaca dari radio (jika radio tidak melaporkannya, nilai yang ditulis di **Filtro CW della radio** (Filter CW radio), bawaan 500 Hz) di sekitar **Pitch CW** (bawaan 600 Hz) dan mengikutinya.
- **DeepCW** (jaringan saraf dari e04, porting oleh IZ0JNY) jauh lebih baik menyalin sinyal lemah dan ber-QSB, dengan teks tertunda sekitar 2 detik; kecepatan dan penguncian tetap dari dekoder klasik. Tidak tersedia di paket untuk Windows 7.
- Baris status panel menunjukkan kecepatan (dengan «~» selama belum terkunci), frekuensi yang didekode, pitch, SNR, dan apakah DeepCW aktif.

**Waterfall CW.** Waktu mengalir dari kiri ke kanan (saat ini di kanan), frekuensi vertikal. Pita sinyal yang didekode disorot dan di bawahnya muncul huruf hasil dekode, sejajar dengan tandanya.

| Mouse | Efek |
|---|---|
| klik pada jejak sinyal | dengan radio tersambung, radio pindah ke sinyal sehingga sinyal jatuh di pitch (zero beat); tanpa radio, dekoder pindah ke frekuensi itu |
| klik kanan pada jejak sinyal | split: frekuensi pancar pindah ke sinyal yang diklik, penerimaan tetap di tempatnya; klik kanan pada garis pitch = split mati |
| roda | detik yang terlihat (3 sampai 20): lebih sedikit detik = bergulir lebih cepat dan tanda lebih lebar |
| Ctrl + roda | intensitas |
| Shift + roda | putih untuk sinyal kuat: pada 0 skala berhenti di hijau |

Menu tarik-turun di judul panel memilih detik yang terlihat: 3, 5, 8, 10, 15, 20 s (bawaan 10); pilihan disimpan.

Teks hasil dekode tidak menampilkan waktu; dengan waktu UTC disimpan di file `log/decodifica_AAAAMMGG.txt`.

**Callsign dari dekoder.** Program membaca teks hasil dekode dan mengambil callsign bahkan ketika datang «menempel», seperti yang terjadi pada sinyal sungguhan: pada «CQCQW3RJ W3R J W3RJ» ia memisahkan CQ yang menempel di depan, menyambung kembali potongan yang terpecah («W3R J» → W3RJ), dan memakai bentuk yang paling sering diulang. Sebuah callsign berlaku jika datang dua kali atau setelah CQ, TEST, DE, atau QRZ; MASTER.SCP, call history, dan log mengonfirmasinya (callsign yang tidak dikenal basis data harus diulang sekaligus datang setelah CQ). Bila dikenali, callsign menjadi **hijau** di teks yang diterima (klik pada «CQCQW3RJ» menaruh W3RJ di kolom), di bawah kolom dan di atas check partial muncul **«Dal decodificatore: W3RJ (CQ)»** (Dari dekoder) (klik = ke kolom) dan di band map muncul spot **SKM** pada frekuensinya. Dalam **S&P**, jika kolom callsign kosong, callsign masuk sendiri ke sana (kotak **Nominativo dal decodificatore** (Callsign dari dekoder), bawaannya menyala; tidak pernah untuk dupe); dalam **RUN** kolom tidak disentuh: cukup satu klik. Setelah QSY lebih dari 150 Hz, proses dimulai dari awal.

**Skimmer audio (passband penerima).** Dengan kotak menyala (bawaan), audio yang sama dari radio juga dikirim ke skimmer yang mendekode **semua CW di dalam filter sekaligus** (nada 200 sampai 3200 Hz, hingga 8 sinyal, yang terkuat lebih dulu, bahkan yang hanya terpisah 70 Hz), tidak hanya yang ada di pitch. Callsign yang memanggil **CQ atau TEST** (mis. «CQ IZ0JNY», «TEST IZ0JNY») atau yang berulang masuk ke band map sebagai spot **SKM** (belah ketupat biru muda, «SKM nn wpm»), pada frekuensi sebenarnya: dial + (nada − pitch), terbalik di CW-R. Di HF, yang menjawab stasiun lain tidak masuk ke sana; ini diubah di **Filtri › Skimmer: anche chi è in QSO** (Filter › Skimmer: juga yang sedang QSO) (bab 11). Untuk melihat lebih banyak sebaiknya gunakan filter lebar (2,4–3 kHz): filter khusus CW bawaannya 600 Hz, dan bisa dilebarkan dengan Ctrl+Shift+F atau di pengaturan (bab 10); selama memancar skimmer tidak mendengarkan dan pada setiap QSY ia mulai ulang. Baris status panel menunjukkan berapa kanal yang terbuka dan berapa spot yang sudah dihasilkan. Ia menangani dengan baik sinyal bersih mulai sekitar 5 dB di atas derau dalam 500 Hz (sekitar 10 dB di kanalnya yang 31 Hz), bahkan pada 38 WPM; dengan QRM, QSB kuat, atau ketukan tangan yang tidak teratur ia bisa kehilangan atau salah membaca karakter, karena itu hanya yang berulang atau datang setelah CQ/TEST yang berlaku.

**Dekode terpandu MASTER.SCP dan call history.** Dengan kotak menyala (bawaan; Impostazioni › Radio, keyer e audio (Pengaturan › Radio, keyer, dan audio), berlaku untuk CW dan RTTY) callsign dari dekoder dan skimmer dibandingkan dengan yang diharapkan akan terdengar: MASTER.SCP/Master.dta, call history, callsign yang sudah ada di log dan yang ada di band map (dua yang terakhir lebih berbobot). Perbandingan memperhitungkan kesalahan khas mode: di CW titik dan garis yang tertukar, hilang, atau berlebih (E↔T, S↔H, H↔5), E atau T palsu di depan atau di belakang, karakter yang terpecah atau dua yang menyatu (W → AT), karakter tak dikenali «*»; di RTTY pergantian huruf/angka yang hilang (DLQABC → DL1ABC) dan bit kode yang salah; di keduanya kata yang menempel karena spasi hilang («DL1ABCTEST»). Beberapa salinan callsign yang sama dengan kesalahan berbeda dijumlahkan. Aturannya: callsign terbaca yang sudah ada dalam daftar **tidak diubah** kecuali ada bukti yang jauh lebih kuat; callsign yang bentuknya benar tetapi tidak ada di daftar mana pun (**stasiun baru**) tetap apa adanya, dengan **«?»**, dan hanya dikoreksi jika kandidatnya sudah ada di log atau band map; teks yang bukan callsign («TDL1ABC», «W*WP») hanya dikoreksi jika kandidatnya jelas yang paling mungkin. **Teks yang diterima tidak pernah ditulis ulang**: di panel tetap teks hasil dekode; usulan «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Dari dekoder: DL1ABC (CQ · terbaca TDL1ABC)) menampilkan teks terbaca di sampingnya; callsign yang **tidak pasti** muncul dengan **«?»** dan lebih pudar, dan dalam S&P hanya masuk sendiri ke kolom jika datang sama beberapa kali tanpa koreksi (stasiun baru), tidak pernah jika itu koreksi yang tidak pasti; di band map spot SKM yang tidak pasti ditampilkan miring dengan «?» dan «forse …» (mungkin …, alternatif yang paling mungkin), spot yang dikoreksi mencantumkan «letto …» (terbaca …) di komentar. Di RTTY callsign yang dipanggil setelah CQ/TEST/DE/QRZ atau berulang (juga di dalam kata { } Repeat Match) disorot dan diusulkan seperti di CW, tetapi kolom tidak terisi sendiri. Pada kontes yang melarang basis data (mis. WRTC) hanya callsign dari log yang dipakai. Pengukuran di bangku uji (`YaBench calls`, audio sintetis dengan callsign asli dari MASTER.SCP, satu dari lima dikeluarkan dari daftar sebagai stasiun baru): callsign benar di CW dari 52 menjadi 55 % (58 % dengan band map), di RTTY dengan DeepRTTY dari 66 menjadi 68 % (73 % dengan band map; pada −12 dB dari 24 menjadi 34 %, 48 % dengan band map), tidak ada callsign benar yang diubah menjadi salah dan tidak ada stasiun baru yang rusak; detail di tools/bench/README.md.

## 8. RTTY

### Pemancaran

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Pengaturan › Radio, keyer, dan audio › Pemancaran RTTY):

| Pilihan | Cara memancar |
|---|---|
| afsk | nada audio (mark dan space) ke radio, dari kartu suara, audio LAN, atau TCI |
| fsk-dtr | FSK pada jalur DTR port serial |
| fsk-rts | FSK pada jalur RTS |
| fsk-uart | FSK dari port serial pada 45,45 baud |

**Tono mark** (Nada mark, bawaan 2125 Hz; radio lama bisa memakai 1275) dan **Shift** (bawaan 170 Hz) berlaku untuk pemancaran AFSK dan untuk penerimaan. Keduanya juga bisa diubah dari kolom RTTY (di bawah, «Penerimaan»). Hamlib tidak memberikan nada mark radio: di FSK, tulis di sini nilai yang sama dengan yang ada di menu radio.

**FSK pada DTR/RTS dan port bersama.** Port FSK adalah yang dipilih di **Porta FSK** (Port FSK); jika kosong, port PTT jalur, jika tidak ada port CW pada DTR/RTS (mis. antarmuka di COM2), jika tidak ada juga port CAT. Dengan begitu FSK, CW, dan PTT bisa berada di port yang sama. Jika FSK dipilih tetapi jalur atau port tidak tersedia, program **tidak memancar** dan memberi tahu: dengan radio di RTTY, audio AFSK hanya akan menghasilkan mark.

**Ritardo PTT → RTTY** (Tunda PTT → RTTY, bawaan 150 ms): sebelum karakter pertama. Di AFSK dipancarkan nada mark, di FSK PTT tetap aktif pada mark; penerima bisa mengunci dan tidak kehilangan huruf-huruf pertama. Di band dengan preamplifier di tiang, tundanya tidak turun di bawah minimum yang dipilih (bab 10). Di FSK radio memancarkan begitu PTT aktif: di sana diperlukan sequencer.

Teks yang dipancarkan muncul berwarna merah di panel **Testo ricevuto** (Teks diterima), di baris baru, **saat keluar**: di FSK karakter demi karakter sesuai yang dikirim keyer, di AFSK mengikuti waktu pemancaran (tunda PTT, nada mark, sekitar 165 ms per karakter pada 45,45 baud). Pesan AFSK yang ditekan saat pesan lain sedang di udara menunggu gilirannya. Dengan **Esc** semuanya berhenti, termasuk pesan yang menunggu, dan gema berhenti di tempat pemancaran berhenti. Di file `decodifica_AAAAMMGG.txt` ditandai `[TX]`.

### Teks bebas RTTY

Di bawah teks diterima, hanya di RTTY, ada kotak 2–3 baris untuk menulis teks bebas, seperti jendela pemancaran MMTTY (hanya satu di layar kecil):

| Tombol | Fungsi |
|---|---|
| Enter, atau tombol merah **TX** di panel | memancarkan teks yang ditulis (dengan baris baru sebelum dan sesudah, jika kotak centang makro RTTY aktif) dan mengosongkan kotak |
| Shift+Enter | baris baru di dalam kotak, tanpa memancar |
| Esc | mengosongkan kotak |
| Ctrl+K, Alt+K | di RTTY memindahkan kursor ke kotak |

**Pancarkan sambil mengetik** (opsional, jendela makro, bagian RTTY): PTT aktif pada karakter pertama dan huruf langsung dikirim, tanpa menunggu Enter. **Enter** (atau **TX**) mengakhiri setelah huruf terakhir, **Esc** menghentikan semuanya; setelah 20 detik tanpa mengetik, pemancaran berakhir sendiri. Menghapus tidak menarik kembali yang sudah dipancarkan. Di FSK, saat Anda tidak mengetik, dikirim karakter diam yang menjaga penerima tetap terkunci; di AFSK teks dikirim per kelompok dan selama jeda tidak ada nada.

### Penerimaan

Di RTTY panel **Testo ricevuto** (Teks diterima) menampilkan di sebelah kiri teks dari mesin IonoTTY milik OK2ZAW dan di sebelah kanan sebuah **kolom** berisi spektrum dan **waterfall vertikal**, **silang penalaan**, pengaturan RTTY, serta kontrol **penalaan radio** (di bawah silang, atau di sampingnya jika panelnya pendek). Baris status ada di judul panel.

| Kontrol | Fungsi |
|---|---|
| baris status | shift, pusat pasangan nada (dengan pergeseran AFC), SNR, terkunci / mencari, terbalik, nada dikecualikan |
| decoder: C (DeepRTTY) / A / B | dekoder yang ditampilkan; pilihan tetap tersimpan dari satu sesi ke sesi berikutnya (bawaan C) |
| AFC | dekoder mengikuti pusat pasangan nada dalam ±60 Hz (mati: ±20 Hz). Bawaan aktif |
| ATC | menyamakan level kedua nada: fading selektif (satu nada hilang) tidak membuat karakter hilang. Bawaan aktif |
| { } | Repeat Match aktif atau mati. Bawaan aktif |
| mark / shift | nada dalam Hz: ketik nilainya lalu konfirmasi dengan Enter, atau gunakan panah atas/bawah dan roda mouse (±5 Hz). Dekoder, waterfall, silang penalaan, dan filter radio mengikutinya |
| filter (mis. 250 Hz) | lebar yang dibaca dari radio; klik = sempit / lebar |
| Altre… (Lainnya…) | membuka Impostazioni › Radio, keyer e audio (Pengaturan › Radio, keyer, dan audio) |

AFC, ATC, { }, mark, dan shift langsung berlaku dan tersimpan.

**Silang penalaan.** Seperti XY scope di MMTTY: mark menggambar elips horizontal (M), space menggambar elips vertikal (S). Jika penalaan tepat, kedua elips tegak lurus dan membentuk silang; jika keduanya miring dan memendek, sinyal belum tertala; jika salah satunya hilang, shift-nya berbeda atau nada itu tidak ada. Silang ini memakai nada yang disetel, bukan nada yang diikuti AFC, sehingga terlihat seberapa jauh selisihnya.

**Penalaan radio.** Untuk Anda yang memakai radio dari jarak jauh dan tidak memiliki kenop penalaan di depan Anda: **−** dan **+** menggeser radio sebesar 1 kHz, 100 Hz, atau 10 Hz (terus bergeser selama ditekan), roda mouse di atas panel menggesernya 10 Hz (dengan Shift 100 Hz); baris RIT hanya menggeser penerimaan sebesar 10 Hz dan klik pada «RIT» mengembalikannya ke nol. **Centra** (Pusatkan) menggeser radio sampai sinyal RTTY yang terkunci jatuh pada nada yang disetel. Di semua mode, roda mouse juga berfungsi di atas frekuensi di bagian atas: yang berubah adalah digit di bawah mouse. Selama memancar, radio tidak bergeser. Jika panelnya terlalu kecil, tombol-tombolnya tidak muncul dan yang tersisa hanya roda mouse di atas frekuensi.

### Tiga dekoder

| Dekoder | Apa itu |
|---|---|
| A | dekoder IonoTTY dengan filter nada **raised cosine** (−6 dB = baud), seperti 2Tone |
| B | dekoder IonoTTY dengan jumlah bergerak, ATC, dan timing Bayes; lebih tahan flutter dan fading |
| C | **DeepRTTY**, jaringan saraf dari e04: jauh yang terbaik pada 45,45 Bd dan 170 Hz |

Dekoder C hanya bekerja pada 45,45 Bd dengan shift 170 Hz. Jika tidak berjalan (shift berbeda) atau ada nada yang dikecualikan, meski C dipilih yang ditampilkan adalah A. Jika ada MASTER.SCP, dekoder C memakainya untuk mengoreksi callsign. Pada PC tanpa AVX2 dan dengan 1–2 prosesor, dekoder C bekerja dalam mode ringan (teks tertunda sekitar 4 detik).

Hasil pengukuran bangku uji (Desember 2026, kesalahan per karakter): dengan derau putih C tidak salah hingga −6 dB dan salah 2 % pada −9 dB, sedangkan A dan B kehilangan 4–14 % bahkan dengan sinyal kuat. Satu-satunya kasus A mengalahkan C adalah CW 60 Hz di samping sinyal. Raised cosine menurunkan kesalahan rata-rata A dari 16,1 menjadi 15,4 %; pada B justru memburuk, karena itu hanya dipakai pada A.

### Waterfall RTTY

Frekuensi horizontal. Di atas spektrum (10 dB per divisi), di bawahnya waterfall dengan baris terbaru di atas. Garis oranye adalah mark (garis penuh) dan space (garis putus-putus), dengan pita ±0,8 baud; segitiga hijau menunjukkan di mana AFC benar-benar mengikuti sinyal (saat terkunci dan SNR minimal 6 dB). Di bawah mouse dua garis putus-putus menunjukkan ke mana mark dan space akan pindah bila diklik, beserta frekuensinya dalam Hz. Di kanan bawah: AFC, SNR, REV bila sinyal terbalik, lebar.

**Lebar.** Dengan kartu suara atau audio LAN, jendela selebar **600 Hz di sekitar pasangan nada** (roda: 600, 500, 350 Hz): radio sudah memfilter, filter RTTY sempit. Saat ini SDR di RTTY hanya dipakai untuk skimmer (bab 10), bukan untuk waterfall ini.

| Mouse | Efek |
|---|---|
| klik di tengah antara kedua jejak | tala: mark dan space pindah mengapit titik yang diklik |
| klik pada satu nada (mark atau space) | **mengecualikan** nada itu (mute ala 2Tone), berguna bila ada QRM pada satu nada: dekode dari nada lainnya |
| klik lagi pada nada yang dikecualikan, atau di pusat pasangan | nada dipakai lagi: kembali memakai keduanya |
| klik kanan | nada HAM: kembali ke mark dan shift dari pengaturan |
| roda | lebar (ke atas = lebih sempit) |
| Ctrl + roda | kecerahan |
| Shift + roda | kontras |

Lebar, kecerahan, dan kontras tersimpan. Nada yang dikecualikan tampak dilapisi abu-abu dengan «✕» pada labelnya; mute berlaku untuk dekoder A dan B.

### Repeat Match

Ide dari 2Tone (G3YYD). Dalam kontes, callsign dan exchange diulang («IC8TEM IC8TEM», «599 123 123»). Bila sebuah kata muncul lagi, salinan-salinannya digabungkan: dengan A dan B **bit demi bit** (LLR bit), dengan C **karakter demi karakter** (tingkat keyakinan jaringan). Kata gabungan muncul **di antara { }**, berwarna biru muda, di akhir kata yang ditampilkan, jika berbeda dari yang baru saja diterima. Yang dihitung adalah kata minimal 3 karakter, dicari di antara 12 kata terakhir.

### Teks yang bisa diklik, angka dan huruf

| Mouse pada teks | Efek |
|---|---|
| klik pada kata | ke kolom callsign |
| Ctrl + klik pada tanda panggilan | antre: dikerjakan setelah QSO yang berjalan (lihat di bawah) |
| Shift + klik | seluruh exchange pada baris itu (lihat di bawah); jika di baris tidak ada exchange, kata itu ke kolom exchange |
| klik pada angka, lokator 6 karakter, atau kata yang hanya terdiri dari huruf Q…P; dengan callsign sudah ditulis, juga pada singkatan tanpa angka (KR, MA) | seluruh exchange pada baris itu, seperti Shift + klik |
| seret | memilih; klik memakai pilihan tersebut |
| klik kanan pada kata | huruf ↔ angka (mis. «TOO» → «599», «QPQ» → «101»); klik lagi, kembali seperti diterima |

Kata yang dikonversi dengan klik kanan tampil berwarna oranye.

**Menghapus teks.** Di CW, **klik kanan** pada Teks diterima, dan di RTTY klik kanan jauh dari kata-kata, membuka menu **Hapus teks**.

**Callsign yang menunggu.** Saat Anda mengerjakan satu stasiun, **Ctrl + klik** pada callsign stasiun lain membuatnya menunggu; di RTTY barisnya ada di atas teks bebas. Cara kerjanya ada di bab 5, «Callsign yang menunggu (Alt+A)».

**Exchange seluruh baris.** Satu klik pada exchange mengisi semua kolom sekaligus, mengambil nilai yang diulang hanya sekali: «599 123 123» → 599 dan 123; «599 KR KR» → 599 dan KR; «599 05 MA 05 MA» → 599, 05, dan MA. Callsign, TU, DE, BK, dan kata layanan lainnya dilewati. Jika pengulangannya tidak sama («599 123 128») yang masuk ke kolom adalah nilai yang paling mungkin (yang ada dalam daftar, lalu yang paling sering diulang, lalu yang paling dekat dengan nomor urut yang sudah diterima dari stasiun yang sama) dan di bawah kolom muncul **«scambio incerto: Nr 123/128 — controlla»** (exchange tidak pasti: Nr 123/128 — periksa), sampai Anda mengubah kolom. Berlaku di semua kontes RTTY dan mode digital lainnya.

**Angka hilang (FIGS hilang).** Di RTTY sebuah angka bisa datang sebagai huruf: sepuluh huruf baris atas (Q W E R T Y U I O P) adalah angka 1…0. Nilai yang dikirim ke kolom angka (RST, nomor urut, zona…) dikonversi sendiri, tetapi hanya jika hasilnya masuk akal untuk kolom itu (RST 5x9, zona CQ 1–40…). Di kolom huruf dan callsign tidak ada yang berubah. Nilai masuk ke kolom exchange pertama yang kosong (atau berisi 599/59), melewati RST.

### QTC pada WAE di RTTY

Dengan sesi QTC terbuka (Ctrl+Z) dalam penerimaan, baris-baris teks yang diterima otomatis mengisi tabel, baik dengan spasi (`0000 IC8TEM 999`), dengan tanda hubung (`0000-IC8TEM-999`), maupun dengan garis miring; header `QTC 43/8` mengisi seri.

Baris-baris itu dicari oleh sebuah **jaringan saraf** kecil yang berjalan di PC, tanpa Internet: ia mengenali waktu, callsign, dan nomor walaupun ada karakter yang rusak atau ada teks lain di sekitarnya. Baris yang ia yakini menjadi hijau, yang lain **kuning**: lihat teksnya, lalu konfirmasi dengan **OK** atau minta **AGN**. Jika baris yang sama datang dua kali dan berbeda, baris itu tetap kuning sampai kedua salinan cocok.

> ⚠ Perhatian: Jika banyak kesalahan penerimaan, baris hijau pun bisa salah: karakter yang berubah menjadi karakter lain yang mungkin (DL5JS → DL6JS) tidak terlihat dari teks. Jika ragu, minta AGN. Jaringan ini dilatih dengan teks RTTY buatan komputer, bukan dengan rekaman dari udara.

## 9. SSB, pesan suara, dan QTC

### Pesan suara seperti WavPTT

Di SSB, FM, dan AM, tombol F1–F12 masing-masing memutar satu file WAV, dengan PTT aktif. Tombol yang ditekan selama pemancaran masuk **antrean**: jeda 50 ms dan PTT tetap aktif. **Esc** menghentikan dan mengosongkan antrean.

Di **Impostazioni › Macro e messaggi vocali…** (Pengaturan › Makro dan pesan suara…), bagian Fonia (Phone):

| Kotak | Fungsi |
|---|---|
| Volume | logaritmik: 0 = senyap, 1 ≈ file apa adanya (bawaan), 50 ≈ ×32, 100 = ×1000; puncak yang melebihi maksimum dibatasi |
| Filtro (Filter) | tidak ada, 300–2700 Hz (bawaan), 500–2400 Hz, 500–2100 Hz: band-pass Butterworth orde 4, setelah kompresor |
| Compressore (Kompresor) | Spento (Mati), 3 (bawaan) … 13 dB: 2:1, puncak terkuat turun sebanyak dB tersebut, lalu dinaikkan kembali sebanyak dB yang sama |
| Ritardo PTT → voce (ms) (Tunda PTT → suara) | jeda antara PTT aktif dan awal pesan, 0–300 (bawaan 100) |

Untuk setiap tombol, satu baris **SSB F1…F12**:

| Elemen | Fungsi |
|---|---|
| Etichetta (Label) | teks pada tombol |
| Testo (Teks) | pengingat isi pesan |
| File WAV | file-nya; dengan **…** Anda memilihnya dan file disalin ke folder `WAV` di profil |
| ▶ | dengar uji di kartu suara bawaan, tanpa PTT, dengan volume, filter, dan kompresor yang dipilih |
| ■ | menghentikan dengar uji |
| composta (rangkaian) | setelah file, callsign diucapkan huruf demi huruf |
| catat | tombol juga mencatat QSO, seperti `{LOG}`; berlaku juga tanpa file WAV, jika salamnya Anda ucapkan sendiri |

**Suara rangkaian.** Di folder `voce` profil (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** = Pengaturan › Makro dan pesan suara… › Suara rangkaian › Buka folder) taruh satu rekaman per huruf dan angka: `a.wav` … `z.wav`, `0.wav` … `9.wav`, dan `stroke.wav` untuk garis miring «/». Pesan yang ditandai «composta» mengucapkan callsign di kolom dengan rekaman-rekaman ini.

> ℹ Catatan: Di Linux dan macOS nama file membedakan huruf besar dan kecil: gunakan huruf kecil (`a.wav`).

**TCI.** Dengan **Audio e PTT via TCI** (Audio dan PTT lewat TCI, bab 10) pesan dikirim ke radio SunSDR/ExpertSDR lewat TCI, termasuk PTT, bukan dari kartu suara.

Selama pemancaran, di kanan bawah tampil `▶ Fn etichetta`. Jika file tidak ada, program memberi tahu.

### Perekam QSO

Di **Pengaturan › Radio, keyer, dan audio… › Audio**, **Perekam QSO** menyimpan potongan audio untuk setiap QSO: bawaannya dari 10 detik sebelum hingga 15 detik setelah dicatat di log. Perekam mati sampai Anda menyalakannya. Audio diambil dari masukan yang dipilih di bagian yang sama, atau dari jaringan untuk radio jaringan.

File WAV disimpan dalam folder di samping log, sekitar 0,4 MB per QSO. Bila melebihi ruang maksimum (bawaan 2 GB per log), yang tertua dihapus. Untuk memutar ulang: Ctrl+klik kanan pada QSO di log, **▶ Putar ulang QSO ini**. Suaranya ke headphone PC, tidak pernah ke radio, dan berhenti jika Anda memancar; jika tidak mulai, pilih **Uscita per l'ascolto** (Output untuk mendengarkan) (di bawah ini).

### Putar ulang 30 detik terakhir

Callsign atau nomornya tidak tertangkap? Dengan **Riascolto degli ultimi 30 secondi** (Putar ulang 30 detik terakhir) aktif, di **Impostazioni › Radio, keyer e audio… › Audio** (Pengaturan › Radio, keyer, dan audio… › Audio) (bawaannya mati), **Alt+Y** memperdengarkan lagi apa yang baru saja Anda terima; ditekan sekali lagi, berhenti. **Alt+Shift+Y** menyimpannya ke file. Hal yang sama lewat tanda **↺ 30 s** di bilah bawah: klik untuk memutar ulang, klik kanan untuk menyimpan.

- Audio hanya ada di memori sampai Anda menyimpannya. File-filenya, `ascolto_…wav` dengan tanggal, jam, callsign, band, dan mode, masuk ke folder audio di samping log dan tidak terhapus sendiri.
- Pemancaran Anda sendiri tidak ada di dalamnya. Jika Anda memancar, putar ulang berhenti.
- Suaranya keluar dari **Uscita per l'ascolto** (Output untuk mendengarkan), yaitu headphone PC: pilih di bagian **Audio** yang sama. Putar ulang tidak mulai jika output ini dan **Uscita (verso la radio)** (Output (ke radio)) keduanya pada «bawaan», jika keduanya kartu yang sama atau bernama sama, atau jika kartu yang dipilih sudah tidak ada. Pesan «Putar ulang berhenti: …» menyebutkan alasannya. Berlaku juga untuk QSO yang direkam.
- Dengan IF 12 kHz, dari kartu suara tidak datang audio yang bisa diputar ulang.

### Peredam derau saat menerima (RNNoise)

> **PENTING — dengarkan dari PC, bukan dari radio.** Audio yang sudah dibersihkan keluar **hanya dari headphone atau speaker yang terhubung ke PC** (output yang dipilih di **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Pengaturan › Radio, keyer, dan audio › Audio › Output untuk mendengarkan)). Speaker dan colokan headphone **radio** tetap memberikan audio asli, dengan semua deraunya: program tidak bisa mengubahnya. Kecilkan volume radio (atau pindahkan headphone ke PC), jika tidak Anda akan mendengar kedua audio bersamaan, bergeser beberapa puluh milidetik. Saat pertama kali dinyalakan program mengingatkan hal ini dengan sebuah pemberitahuan.

Di SSB, AM, dan FM program dapat membersihkan audio penerimaan dengan **RNNoise**, jaringan saraf kecil untuk menghilangkan derau dari suara (Xiph.Org, lisensi BSD). Ini fitur uji coba, **mati secara bawaan**.

Jalurnya: audio dari radio (**Ingresso (dalla radio)** (Input (dari radio)) yang sama dengan dekoder, atau audio jaringan radio dengan **Audio dalla rete** (Audio dari jaringan)) → 48 kHz → RNNoise per potongan 10 ms → campuran dengan aslinya → **Uscita per l'ascolto** (Output untuk mendengarkan) di PC.

| Kotak (Impostazioni › Radio, keyer e audio › Audio) | Bawaan | Fungsinya |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Peredam derau di SSB (jaringan saraf RNNoise)) | mati | menyalakan pendengaran bersih di headphone PC |
| Uscita per l'ascolto (cuffie del PC) (Output untuk mendengarkan (headphone PC)) | default | kartu suara atau headphone PC; **bukan** kartu suara yang terhubung ke radio (yang itu untuk memancar). Untuk putar ulang, output ini harus dipilih, jangan dibiarkan default |
| Miscela (% di audio ripulito) (Campuran (% audio bersih)) | 70 | 100 = hanya audio bersih; 70 = 70 % bersih dan 30 % asli; 0 = hanya asli |
| Riserva audio (ms) (Cadangan audio (ms)) | 30 | margin antara input dan output: lebih tinggi = lebih sedikit putus tetapi lebih banyak tunda (dengan audio jaringan radio minimal 60) |

**Ctrl+Shift+N** (atau klik pada `NR` di bilah bawah, atau **Visualizza › Riduzione del rumore in SSB** (Tampilan › Peredam derau di SSB)) menyalakan dan mematikannya.

**Hanya untuk phone.** Di CW, RTTY, dan mode digital audio lewat **apa adanya**: jaringan menganggap nada tetap sebagai derau dan menghapusnya (dalam uji dari 0 sampai −50 dB tergantung level, jadi tidak dapat diduga). Headphone PC tetap berbunyi.

> ℹ Catatan: Kartu input tetap terbuka juga untuk dekoder CW dan RTTY: Windows dan macOS selalu mengizinkannya; di Linux perlu PulseAudio atau PipeWire (atau perangkat ALSA «default» dengan dsnoop), jika tidak salah satunya tidak bisa membukanya dan program memberi tahu.

**Yang bisa diharapkan** (pengukuran dengan suara sintetis yang difilter 300–2700 Hz dan desis pada pita yang sama):

| Sinyal/derau | Campuran 70 % | Campuran 100 % |
|---|---|---|
| 20 dB | desis di antara kata −9 dB, suara tidak berubah | desis −16 dB, suara tidak berubah, ada sedikit artefak |
| 10 dB | desis −10 dB, suara −2 dB, kejelasan tidak berubah | desis −26 dB, suara −2 dB, kejelasan sedikit turun |
| 5 dB | desis −10 dB, suara −4 dB | suara −6 dB: potongan kata hilang |
| 0 dB | tidak ada manfaat | ikut menghapus suara (−14 dB) |

Dalam praktik: dengan sinyal **kuat dan sedang** mendengarkan jauh lebih santai (desis di antara kata hilang); dengan sinyal **di batas** turunkan campuran atau matikan, karena jaringan bisa ikut menghapus suara yang lemah. Karena itu campuran bawaan 70 %.

**Tunda dan CPU.** Sekitar 60–70 ms dari input ke headphone (10 ms kartu suara, 20 ms jaringan, cadangan, 10 ms output). RNNoise memakai sekitar 1–2 % dari satu core (0,12 ms per 10 ms audio pada Xeon 2,3 GHz) dan kurang dari 1 MB memori. Di bilah bawah `NR 1,2 %` menunjukkan CPU yang dipakai; dengan mengarahkan mouse ke atasnya terlihat tunda, puncak, probabilitas suara, dan putusnya audio (juga di file diagnostik jika terjadi galat).

**Mengapa model 2018.** Model RNNoise terbaru (2025) menghapus suara SSB bila nada rendah di bawah 250–300 Hz terpotong, seperti yang dilakukan setiap filter SSB (−20 dB bahkan pada suara bersih); model 2018 (RNNoise 0.1.1) membiarkannya utuh. Detail di `native/rnnoise/README.md`.

### QTC (WAE)

Pada kontes WAE, **sesi QTC** dibuka dengan **Ctrl+Z**; selama tertutup, panelnya tidak terlihat. Setiap Ctrl+Z berpindah ke keadaan berikutnya: **penerimaan**, **pengiriman**, tertutup. Arah yang tidak diizinkan peraturan dilewati: di CW dan SSB stasiun Eropa hanya punya penerimaan, stasiun di luar Eropa hanya pengiriman. Dengan mouse tersedia dua tombol **Ricevi QTC** (Terima QTC) dan **Trasmetti QTC** (Kirim QTC) di samping kolom, hanya pada kontes WAE; tombol yang aktif berwarna hijau, klik sekali lagi menutup sesi.

Stasiun yang mengirim QTC kepada Anda, atau yang Anda kirimi, adalah yang ada di kolom **Nominativo** (Callsign) di kiri bawah.

**Seri.** `QTC 43/8` berarti: seri nomor 43, dengan 8 QTC. Angka pertama menghitung seri mulai dari 1 dan ditentukan oleh pengirim; tidak ada hubungannya dengan nomor urut QSO. Saat mengirim, program yang mengisinya; saat menerima, Anda yang menulisnya (atau program membacanya dari teks RTTY).

**Warna.** Setiap kotak merah jika belum terisi, kuning jika tidak cocok atau perlu diperiksa, **hijau jika datanya masuk akal**: waktu antara 0000 dan 2359, callsign yang mungkin, nomor 1 sampai 4 digit. Hijau berarti «ditulis dalam bentuk yang mungkin», bukan «disalin dengan benar»: angka 5 yang terdengar sebagai 6 tetap hijau. Saat menerima, callsign yang tidak ada di MASTER.SCP maupun di log tetap kuning; jika benar, baris itu tetap bisa disimpan.

**Menerima**

| Tombol | Fungsi |
|---|---|
| Pronto (Siap) | memberi tahu bahwa Anda siap menerima (`QRV`) |
| Intest. AGN (Header AGN) | meminta ulang header, yaitu nomor seri dan jumlah QTC |
| AGN 1 … AGN 10 | meminta ulang baris itu; saat datang lagi, baris itu menggantikan yang sebelumnya |
| AGN mancanti (AGN yang kurang) | meminta sekaligus semua baris yang kurang atau kuning; dengan nomor di kiri Anda memilih sendiri yang mana |
| Tutto AGN (Semua AGN) | meminta ulang seluruh seri |
| Roger (Diterima) | mengonfirmasi baris; di CW dan SSB terkirim otomatis dengan Enter pada nomor |
| OK | di RTTY: baris kuning sudah benar seperti itu |
| Salva (Simpan) | memasukkan QTC ke log dan menutup |

Di **CW** dan **SSB** tulis baris yang didiktekan lalu tekan **Enter** pada nomor: roger terkirim (di CW hanya `R`) dan kursor pindah ke baris berikutnya. Di SSB roger diucapkan sendiri, atau diputar dari file WAV yang dipilih dengan klik kanan pada tombol. Di **RTTY** baris terisi otomatis dari teks yang diterima (lihat bab RTTY).

**Mengirim.** Saat dibuka, baris-baris sudah siap dengan QSO terlama yang belum diteruskan: maksimal 10 per stasiun, tidak pernah QSO dengan stasiun itu sendiri. QSO yang sudah dikirim sebagai QTC tidak dikirim lagi, walaupun kemudian Anda mengoreksi callsign, jam, atau nomornya; pada log yang dibuat dengan versi lama dan yang diimpor, sebuah koreksi bisa mengembalikannya ke daftar yang harus dikirim: periksalah di sana.

| Tombol | Fungsi |
|---|---|
| Pronto? (Siap?) | menanyakan apakah lawan sudah siap (`QRV QTC?`, di RTTY `R U QRV BK`) |
| Manda intest. (Kirim header) | mengirim, atau mengulang, header |
| Manda 1 … Manda 10 (Kirim 1 … 10) | mengirim, atau mengulang, baris itu; ✓ = sudah dikirim |
| Manda tutto (Kirim semua) | hanya RTTY: header, semua baris, dan permintaan konfirmasi |
| Manda scelte (Kirim yang dipilih) | mengulang baris yang dipilih dengan nomor di kiri |
| Prepara dal log (Siapkan dari log) | menyusun ulang seri |
| Salva (Simpan) | memasukkan QTC ke log |

Di CW dan SSB dikerjakan satu baris demi satu baris: Enter mengirim baris dan pindah ke berikutnya, Anda menunggu roger. Di SSB Anda membacakannya sendiri; jika Anda punya file WAV huruf dan angka, program yang melakukannya.

Di RTTY setiap QTC keluar **di barisnya sendiri**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Menyimpan QTC yang diterima.** Saat Anda menekan «Salva» (Simpan), menutup panel, atau pindah ke stasiun lain, program memeriksa serinya:

- jika **lengkap dan terbaca** (jumlah baris sama dengan yang disebut di header, tidak ada yang kuning), seri dicatat sendiri;
- jika **ada yang kurang**, program bertanya, misalnya «5 dari 10 baris diterima dari W1AW: simpan atau hapus?», beserta alasannya: **Salva** (Simpan) mempertahankan baris yang lengkap, **Cancella** (Hapus) membuangnya, **Continua a copiare** (Lanjutkan menyalin; juga Enter dan Esc) kembali ke seri.

Baris-baris selalu milik stasiun yang mengirimkannya: jika Anda mengoreksi callsign-nya, baris ikut menyesuaikan; jika Anda menulis stasiun lain, baris-baris itu dibereskan lebih dulu. Jika program tertutup saat seri masih terbuka, baris tidak hilang: saat dibuka lagi terbaca «… baris QTC dari … belum disimpan: Ctrl+Z untuk melanjutkannya».

QTC masuk ke log, dan skor bertambah, hanya setelah disimpan: 1 poin per QTC, untuk kedua pihak. Saat mengirim, «Salva» (Simpan) memeriksa callsign, seri, waktu, nomor, dan batas 10 per stasiun. Arah yang tidak diizinkan peraturan diberi peringatan, tetapi tidak dilarang. Di Cabrillo QTC keluar sebagai baris `QTC:`.

Teks untuk roger, AGN, siap, dan penutup diubah dengan klik kanan pada tombolnya masing-masing.

**QTC di log.** Setiap QTC memiliki barisnya sendiri di log, menurut urutan waktu dan dengan warna berbeda: di kolom Modo (Mode) tertulis «RQTC» (diterima) atau «SQTC» (dikirim), seperti di N1MM, di Nominativo (Callsign) stasiun yang bertukar QTC itu dengan Anda, di kolom-kolom pertukaran seri, jam, callsign, dan nomor, dan di ujung baris «QTC ricevuto» (QTC diterima) atau «QTC mandato» (QTC dikirim). Klik ganda atau klik kanan untuk memperbaikinya, Del untuk menghapusnya (meminta konfirmasi); Ctrl+Shift+Z membatalkan perubahan, dan menghapus sekaligus satu seri yang disimpan bersama.

**Jendela QTC (Alt+Q).** Membuka jendela terpisah untuk callsign di kolom atau, jika kosong, untuk QSO terakhir. Sebagai stasiun Eropa jendela terbuka dalam **Ricezione** (Penerimaan): seri sudah berisi jumlah baris yang mungkin (mis. «/10», atau «/3» jika Anda sudah menerima 7) dan kursor di nomor seri, yang diberikan oleh pengirim; baris di atas batas 10 QTC per stasiun dimatikan. Di CW dan SSB tulis baris yang didiktekan (Enter pada nomor = baris berikutnya); di RTTY klik baris teks yang diterima atau tempelkan di kolom «Riga» (Baris). **Ctrl+Enter** mencatat seri; saat jendela ditutup berlaku aturan yang sama seperti pada panel. Dari luar Eropa (atau jika Anda memilih «Invio» (Kirim)) jendela menyiapkan seri berikutnya dari **antrean** QSO yang belum diteruskan: maksimal 10, tidak pernah QSO stasiun itu sendiri, dalam batas QTC yang tersisa dengannya, dengan nomor seri setelah yang terakhir dikirim; **Trasmetti serie** (Pancarkan seri) mengirimnya (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Tandai sudah diteruskan) mencatatnya dan menyiapkan yang berikutnya.

**Pengingat.** Setelah QSO dengan stasiun yang masih bisa memberi Anda QTC muncul «QTC? 3 ancora possibili con W1AW» (QTC? masih mungkin 3 dengan W1AW); **Shift+Alt+Q** mengirim «QTC?» di CW atau RTTY (di phone tanyakan dengan suara). Saat menulis callsign, baris di bawah kolom menyebutkan «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 diterima, masih mungkin 3).

**Arah QTC.** CW dan SSB: hanya dari non-Eropa ke Eropa. RTTY: peraturan DARC (§12) menyatakan «Only QTC traffic must be performed between different continents», yaitu antara stasiun dari benua yang berbeda; bagi orang Eropa ini sama dengan «hanya dengan seluruh dunia lainnya». Jadi di RTTY stasiun Eropa bisa bertukar QTC dengan seluruh dunia di luar Eropa, tetapi peraturan juga mengizinkan, misalnya, Jepang–Amerika Serikat: program mengikuti peraturan.

**Bobot multiplier.** Pada WAE negara baru bernilai ×4 di 80 m, ×3 di 40 m, dan ×2 di 20, 15, dan 10 m: baris di bawah kolom dan band map menampilkannya («+4 molt.»). Bagi stasiun Eropa, W, VE, VK, ZL, ZS, JA, BY, PY, dan Rusia Asia dihitung per area panggilan: portabel K1ABC/6 berlaku untuk area setelah garis miring (W6).

## 10. Radio, PTT, TUNE, radio jaringan, amplifier, rotator

Semuanya diatur di **Impostazioni › Radio, keyer e audio…** (Pengaturan › Radio, keyer, dan audio…); dengan OK koneksi langsung dimulai ulang. Setiap kotak dijelaskan di bab 15.

### Koneksi radio

| Koneksi | Kegunaan |
|---|---|
| nessuna radio (tanpa radio) | frekuensi dan mode diubah secara manual |
| porta COM / USB (Hamlib) (port COM / USB) | Hamlib di dalam YA-CONTEST. Dengan **Porta condivisa** (Port bersama) YA-CONTEST membuka port dan Hamlib lewat jembatan internal: CAT, PTT, CW, dan FSK bisa berada di port yang sama (mis. IC-7300) |
| Icom in rete LAN (Icom lewat LAN) | protokol RS-BA1, seperti wfview: YA-CONTEST melakukan login UDP dan Hamlib berbicara CI-V dari jembatan lokal |
| Kenwood TS-890 / TS-990 in rete LAN (Kenwood lewat LAN) | KNS: YA-CONTEST melakukan login dan Hamlib berbicara CAT dari jembatan lokal |
| rigctld esterno (rigctld eksternal) | daemon Hamlib, di alamat yang ditulis (bawaan 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (server jarak jauh) | radio stasiun melalui server IP-TRX-CTRL di samping radio: CAT, PTT, CW, dan audio terenkripsi lewat jaringan (lihat «Stasiun jarak jauh dengan IP-TRX-CTRL») |

Daftar radio berasal dari pustaka Hamlib yang dimuat (jika tidak, dari `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache di atas, lalu merek lain. Ketik huruf-huruf pertama untuk mencari. Angka di dalam kurung adalah model Hamlib.

Jika radio tidak merespons, atau kabel USB terlepas, program mencoba lagi sendiri: saat radio kembali, pengaturan tidak perlu dibuka lagi. Frekuensi yang terbaca masuk ke strip; mode radio mengubah mode program (pada kontes khusus FT8/FT4, atau dengan WSJT-X aktif, DATA/USB dianggap FT8/FT4). Program mengingat frekuensi terakhir di setiap band dan mode. Jika radio menolak sebuah frekuensi (band yang tidak dimilikinya, batas terlampaui), layar dan log kembali ke frekuensi yang sebenarnya.

**DATA significa** (DATA berarti). Banyak radio memakai mode DATA (USB-D, LSB-D) baik untuk RTTY maupun untuk pesan suara dari PC. Di **Impostazioni › Radio, keyer e audio…** (Pengaturan › Radio, keyer, dan audio…) pilih apa artinya bagi log: **secondo il contest** (menurut kontes; bawaan), **RTTY**, atau **SSB**. «Menurut kontes» berarti SSB pada kontes dengan phone dan tanpa RTTY maupun digital, RTTY pada yang lain. Dengan SSB radio tetap di DATA.

**CAT putus.** Jika radio tidak merespons lagi, frekuensi menjadi merah dengan tulisan «CAT putus» dan log berlanjut dengan frekuensi terakhir yang terbaca. Pada QSO pertama sebuah jendela bertanya «Di band mana QSO dengan …?»: ← → mengganti band, ↑ ↓ mode, Enter mengonfirmasi, Esc membiarkannya seperti adanya; setelah itu tidak ditanyakan lagi sampai CAT kembali. QSO yang dibuat begini diberi «⚠» di kolom Band dan masuk ke daftar yang perlu ditinjau (bab 5). Saat CAT kembali, layar menyesuaikan diri lagi dengan radio. Dimatikan dengan **Se il CAT cade** (Jika CAT putus) (bab 15).

**IC-9700: MAIN dan SUB.** Program bekerja dengan MAIN, yaitu yang dipakai untuk memancar. Saat Anda berganti band dari panel radio, dan saat tersambung, bisa muncul **dengar 432,200 ?**: belum diketahui apakah Anda memilih SUB atau MAIN yang berganti band.

- **Program memeriksanya sendiri** sebelum memancar, memberi nomor, atau mencatat: pindah sejenak ke MAIN lalu kembali ke SUB.
- Jika MAIN ada di band lain, pesan tidak terkirim dan QSO tidak dicatat. Log, nomor, dan rotator pindah ke band itu: lihat nomornya dan ulangi.
- Jika radio sudah sedang memancar, atau tidak merespons, tidak ada yang dipancarkan dan tidak ada yang dicatat: lepaskan PTT dan ulangi.
- **Satu klik pada «dengar»** langsung memutuskannya: sejak saat itu MAIN ada di frekuensi yang Anda dengarkan.

> ⚠ Perhatian: Dengan PTT manual, program tidak bisa memeriksa lebih dulu. Setelah berganti band dari panel, klik **dengar** baru kemudian memancar: sampai saat itu amplifier dan rotator tetap di band sebelumnya.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (hingga ±9900 Hz), ditampilkan di status radio.

**Filter khusus untuk setiap mode.** Saat mode berganti, dari program atau dari radio, YA-CONTEST mengirim ke radio lebar filter untuk mode itu: bawaannya 600 Hz di CW, 250 Hz di RTTY, 2400 Hz di SSB. **Ctrl+Shift+F** (atau klik pada «Filtro … Hz» (Filter … Hz) di bilah bawah) berpindah dari sempit ke lebar dan sebaliknya; jika Anda mengubah filter dari radio, pilihan Anda bertahan sampai mode berganti. Setiap radio punya pilihan lebarnya sendiri: jika radio memilih yang lebih sempit daripada yang diminta, program mencoba lebar berikutnya. Selama memancar filter tidak diubah; di AM dan FM filter radio dibiarkan apa adanya. Berfungsi dengan Hamlib (kabel dan jaringan), rigctld, dan IP-TRX-CTRL, jika radionya mendukung.

**Filter RTTY dan nada.** Di FSK (radio dalam mode RTTY), radio sendiri yang memusatkan filter pada mark-nya. Di AFSK, radio berada di LSB data dan filternya berpusat di 1500 Hz: dengan mark 2125, filter 250 Hz akan memotong nadanya, jadi program meminta lebar yang mencakup kedua nada (1700 Hz). Untuk benar-benar mendapatkan 250 Hz di AFSK, gunakan mark **1415** dengan shift 170: kedua nada jatuh di tengah filter.

### Radio jaringan dengan audio LAN

Untuk Icom dan Kenwood lewat jaringan, isi alamat IP, port (0 = standar: Icom 50001, Kenwood 60000), pengguna, dan kata sandi radio. Dengan **Audio dalla rete** (Audio dari jaringan), penerimaan (CW, RTTY, waterfall) serta pemancaran AFSK, pesan suara, dan TUNE lewat LAN, tanpa kartu suara. Icom: aliran audio radio (port 50003). Kenwood: VoIP KNS (port UDP 60001; di menu radio sumber modulasi harus diatur ke LAN).

> ⚠ Perhatian: Audio lewat jaringan masih perlu diuji: formatnya diambil dari wfview dan open890. Pada Kenwood, jika program lain (ARCP-890) terhubung ke radio, radio menolak koneksi.

**Seperti di IP-TRX-CTRL.** Koneksi langsung ke radio jaringan memakai beberapa solusi dari IP-TRX-CTRL (karya IC8TEM):
- Icom: permintaan aliran selalu menyertakan identitas lengkap radio (16 byte), seperti IP-TRX-CTRL dan MSHV-IC8TEM: diperlukan oleh IC-7300MK2;
- Icom: audio tidak pernah diminta pada 24 kHz (radio menerima kombinasi itu tetapi lalu tidak mengirim audio): dipakai 16 atau 48 kHz;
- Icom: **scope radio** (perintah CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) datang lewat aliran CI-V jaringan dan menjadi panadapter: di **Impostazioni › Radio › Panadapter › Sorgente** (Pengaturan › Radio › Panadapter › Sumber) pilih «Spettro della radio» (Spektrum radio). Baris scope tidak sampai ke Hamlib. Jika radio berhenti mengirimnya (perubahan pengaturan scope), program menyalakannya lagi setelah 5 detik;
- Kenwood TS-890S: audio ke radio dimulai dalam keadaan dilemahkan (0,09, ukuran dari open890rc yang diambil oleh IP-TRX-CTRL), karena radio mencapai skala penuh jauh sebelum PCM penuh. Periksa ALC pada kali pertama.

### Stasiun jarak jauh dengan IP-TRX-CTRL

Dengan **IP-TRX-CTRL** (program karya IC8TEM) sebuah PC di samping radio menjadi **server**: mengendalikan radio (Hamlib, Icom atau Kenwood lewat jaringan, TCI) dan mengirim audionya. Dengan koneksi **IP-TRX-CTRL (server remoto)** (server jarak jauh) YA-CONTEST menggantikan klien grafis IP-TRX-CTRL: langsung berbicara dengan protokolnya, jadi **tidak perlu port serial virtual** maupun program perantara. Logger ada di PC operator, radionya di rumah atau di klub.

**Apa yang dilewatkan.**
- **CAT**: frekuensi, mode, split (VFO B). Frekuensi radio jarak jauh adalah frekuensi biasa program: band map, log, cluster, dan RadioInfo UDP ke band decoder mengikuti radio jarak jauh.
- **PTT**: dari program (makro, pesan suara, TUNE, PTT manual); YA-CONTEST memperbaruinya setiap 250 ms dan server melepasnya sendiri setelah 1 detik tanpa pembaruan (koneksi putus saat memancar). Metode PTT PC (DTR/RTS, VOX) di sini tidak berlaku: PTT selalu lewat server.
- **CW**: makro dan teks yang diketik dikirim sebagai teks, dengan kecepatan YA-CONTEST. Server memancarkannya dengan metode yang dipilih di sana (keyer radio lewat CAT atau keying di DTR/RTS): YA-CONTEST tidak perlu tahu. Di bilah bawah (tooltip «Remoto…») dan di pengaturan terbaca cara kerja server, misalnya «PTT CAT · CW via CAT».
- **Audio di headphone**: penerimaan datang terkompresi (Opus, 16 kbit/s, 8 kHz) dan masuk ke dekoder CW dan RTTY, waterfall, dan **headphone yang tersambung ke PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Pengaturan › Radio › IP-TRX-CTRL › Headphone PC)). Dengan peredam derau aktif (Ctrl+Shift+N) audio melewati RNNoise di SSB, AM, dan FM.
- **Mikrofon dan pesan**: di SSB, AM, dan FM, selama PTT, mikrofon PC masuk ke radio; pesan suara (WAV), AFSK, dan TUNE lewat audio jaringan dan didahulukan daripada mikrofon.
- **Panadapter** (aliran pita lebar, opsional): spektrum radio, jika server menyediakannya (di server: Pengaturan › Panadapter). Sumber panadapter: «Spettro della radio» (Spektrum radio).

> ℹ Penting: Audio radio jarak jauh hanya terdengar dari headphone atau speaker **yang tersambung ke PC**. Radionya jauh: colokan headphone dan speakernya ada di stasiun.

**Kendali radio jarak jauh.** Di panel di bawah strip radio, selama server terhubung, terdapat:
- **ATU**: tuner antena radio, aktif atau dilewati (server 0.6.3 atau lebih baru; mati jika radio tidak menyatakannya);
- **FIL**: lebar filter yang sebenarnya di radio; klik untuk mengubahnya;
- **Buka kunci SWR**: muncul bila server menghentikan pemancaran karena SWR tinggi. Periksa antena, lalu buka kuncinya.

Jika tuner antena tersedia, tombol **TUNE** menjalankan penalaan tuner radio jarak jauh. Dengan server **0.6.3** penalaan bisa memblokir pemancaran selama beberapa menit: perbarui server ke 0.6.4. Rotator stasiun jarak jauh dijelaskan di bagian «Rotator» (server 0.6.5 atau lebih baru).

**Tidak ada QSY saat memancar.** Saat memancar (PTT program atau radio memancar menurut server) frekuensi, mode, dan split tidak berubah: program memberi tahu dengan peringatan. Server juga menolaknya (opsi «tanpa perubahan frekuensi saat memancar» di IP-TRX-CTRL).

**Menyiapkan server (sekali saja).**
1. Di PC radio pasang IP-TRX-CTRL (versi 0.3.6 atau lebih baru; diuji dengan 0.5.4) dan atur sebagai **server** dengan radio dan audio.
2. Di **Impostazioni › PORTE APERTE SUL ROUTER** (Pengaturan › PORT TERBUKA DI ROUTER) pilih dua port tetap, **Controllo** (Kontrol, TCP) dan **Audio** (TCP dan UDP), lalu tekan **Usa queste porte** (Gunakan port ini). Tanpa port tetap server memilih port baru setiap kali mulai dan YA-CONTEST tidak akan mengetahuinya.
3. Dari luar rumah: teruskan kedua port di router stasiun ke PC server (atau pakai VPN). Di jaringan lokal tidak perlu apa-apa.

**Menyambungkan YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Pengaturan › Radio, keyer dan audio › Koneksi): «IP-TRX-CTRL (server remoto)».
2. Tab **IP-TRX-CTRL**: alamat server (IP, nama, atau alamat VPN), port kontrol, dan port audio.
3. **Abbinamento** (Pemasangan), sekali saja: di server buka «Abbina un nuovo client» (Pasangkan klien baru) dan tulis di YA-CONTEST **angka 10 digit** (berlaku 10 menit), lalu **Abbina** (Pasangkan). Sebagai alternatif, **kode tetap 12 digit** server, jika aktif (klien yang dipasangkan dengan cara ini biasanya mulai dalam mode **hanya mendengar**: diaktifkan di server). Bandingkan sidik jari yang ditampilkan (mis. «BA7E 5C3B AB82 5F24») dengan milik server, lalu **OK**.
4. Pilih headphone dan mikrofon PC serta **Flusso a banda larga** (Aliran pita lebar).

Penemuan server otomatis lewat broker MQTT, siklus port, dan UPnP dari klien grafis IP-TRX-CTRL tidak ada di YA-CONTEST: alamat dan port ditulis manual.

**Aliran pita lebar: Automatico / Sempre / Mai (Otomatis / Selalu / Tidak pernah).** Perintah dan audio headphone selalu lewat; panadapter (dan audio ke radio yang sedikit lebih baik, Opus 24 alih-alih 16 kbit/s) hanya jika jalurnya kuat.
- **Automatico** (Otomatis, disarankan): setiap 2 detik program mengukur jeda (ping), jitter, dan kehilangan audio serta berapa bagian audio yang diharapkan benar-benar tiba. Jika dua pengukuran berturut-turut kehilangan melebihi 3 %, jitter 40 ms, jeda 400 ms, atau audio yang tiba kurang dari 85 %, pita lebar **dijeda**: hanya perintah dan audio headphone yang tersisa. Pita lebar kembali setelah 10 detik jalur bagus (kehilangan di bawah 1 %, jitter di bawah 20 ms, jeda di bawah 250 ms); setiap jeda baru menggandakan waktu tunggu (hingga 2 menit), sehingga panadapter tidak muncul-hilang. Ambangnya sama dengan IP-TRX-CTRL 0.6.0.
- **Sempre** (Selalu): panadapter tetap lewat walau jalurnya buruk (bisa mengurangi bandwidth audio).
- **Mai** (Tidak pernah): hanya perintah dan audio headphone (jaringan seluler lambat, berbayar per pemakaian).

Di **bilah bawah** muncul «Remoto: banda larga» (Jarak jauh: pita lebar) atau «Remoto: solo comandi e audio» (Jarak jauh: hanya perintah dan audio, disorot), dengan hasil ukur di tooltip; di panadapter, selama spektrum belum datang, alasannya («banda larga sospesa, collegamento instabile», pita lebar dijeda, koneksi tidak stabil).

**Klien lain.** Server IP-TRX-CTRL hanya membolehkan satu operator memancar pada satu waktu. Jika sudah ada orang lain, YA-CONTEST menerima «server sibuk» dan mencoba lagi sendiri setiap 30 detik, atau masuk mode **hanya mendengar** (audio dan radio, tanpa memancar). Jika operator lokal memancar di radio, server memblokir pancaran jarak jauh selama beberapa menit dan memberitahukannya.

**Keamanan.**
- Semua lalu lintas (perintah, audio, spektrum) dienkripsi dengan **AES-256-GCM**; setiap sesi punya kunci baru (pertukaran ECDH P-256 yang diautentikasi dengan kunci pemasangan: orang yang mencuri kunci tidak bisa mendekripsi sesi yang direkam sebelumnya).
- **Kunci pemasangan** disimpan di pengaturan YA-CONTEST (impostazioni.json dan salinannya `.buona` dan `.illeggibile`) seperti kata sandi radio dan layanan: jangan berikan berkas-berkas itu ke orang lain. Untuk mencabut akses: di server «cabut akses» klien itu, di YA-CONTEST «Dimentica» (Lupakan).
- Angka dan kunci tidak pernah masuk catatan: di `diagnosi/remoto.log` hanya ada status dan ukuran jalur.
- **Kode tetap** server praktis tetapi kurang aman dibanding angka sementara: berikan hanya kepada orang tepercaya. Server menangguhkan pemasangan setelah terlalu banyak kode salah.
- Port server yang terbuka ke internet hanya menerima klien yang sudah dipasangkan; dengan VPN port tidak perlu dibuka.
- CW dan PTT selalu diputuskan oleh server: waktu pancar maksimum, proteksi SWR (pancaran diblokir saat SWR tinggi, dibuka dari server), operator lokal didahulukan.

### SDRplay pada penerimaan CW dan diversity

Seperti di NBMODES-IC8TEM, penerima SDRplay (RSP1A, RSPdx, RSPduo…) dapat mendampingi radio dalam penerimaan CW. Diperlukan API SDRplay, yang dipasang dari situs SDRplay: tidak disertakan dalam YA-CONTEST. Diaktifkan di **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Pengaturan › Radio, keyer, dan audio… › SDRplay pada penerimaan CW), dengan dekoder CW menyala.

- SDR mengikuti frekuensi radio dengan sendirinya. Pusatnya berada 25 kHz di samping sinyal, agar gangguan di pusat tidak menutupinya.
- **LO lock** (bawaan aktif, seperti tombol LO LOCK di SDRuno): pusat (LO) SDR tetap diam dan hanya kanal yang bergeser; dipusatkan ulang hanya saat frekuensi keluar dari band yang diterima. Nonaktif: dipusatkan ulang juga saat sinyal mendekati pusat.
- Dari IQ diperoleh kanal CW, dengan filter selebar filter radio dan pada nada yang sama (pitch).
- **Diversity** aktif: radio dan SDR bekerja bersama. Program terus mengukur penundaan di antara keduanya (kartu suara versus USB) dan mengompensasinya; setiap 10 ms dekoder mendengarkan penerima dengan sinyal yang lebih baik, dan berpindah dalam kurang dari seperlima detik ketika salah satunya mengalami fading. Di baris CW terlihat siapa yang sedang menerima, rasio sinyal/derau keduanya, dan penundaannya.
- Diversity nonaktif: dekoder hanya mendengarkan SDR.

> ℹ Catatan: Diversity bekerja dengan audio radio dari kartu suara. Dengan radio jaringan (audio LAN) SDR dapat dipakai sendiri.

**TCI dan ExtIO.** Ada empat sumber I/Q untuk panadapter dan skimmer: SDRplay, IC-7610 (di bawah), TCI, dan ExtIO. Pilih di **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Pengaturan › Radio, keyer, dan audio… › Panadapter › Sumber I/Q).

- **TCI (SunSDR dan yang kompatibel)**: I/Q datang dari ExpertSDR lewat jaringan, tanpa program lain. Aktifkan TCI di ExpertSDR, periksa **Indirizzo TCI** (Alamat TCI), lalu pilih **TCI: ricevitore** (TCI: penerima; 0 = yang pertama) dan **TCI: larghezza dell'I/Q** (TCI: lebar I/Q; 48, 96, 192, atau 384 kHz). Pusat spektrum mengikuti ExpertSDR; YA-CONTEST menggesernya hanya jika frekuensi radio keluar dari band yang diterima. Jika koneksi terputus, program mencoba lagi dengan sendirinya.
- **ExtIO (DLL Winrad/HDSDR, hanya Windows)**: di **ExtIO: DLL del ricevitore** (ExtIO: DLL penerima) tulis path DLL yang disediakan pabrikan, 32 atau 64 bit. DLL itu tidak disertakan dalam YA-CONTEST dan berjalan di program terpisah: jika DLL macet, log tetap berjalan. **ExtIO: finestra della DLL** (ExtIO: jendela DLL) menampilkan kontrolnya (gain, antena, laju sampel); pengaturannya diingat untuk pemakaian berikutnya.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Tampilan › Panadapter (SDRplay / IC-7610)…) membuka jendela terpisah (dapat dipindah ke layar lain) dengan spektrum (atas) dan waterfall (bawah) dari seluruh band yang diterima SDR (bawaan 192 kHz), juga di luar CW: jika SDR belum menyala, ia dinyalakan untuk panadapter. Jendela hanya terbuka bila Anda memilihnya: jika sumber yang dipilih tidak ada, ia memakai spektrum radio atau, jika itu pun tidak ada, audio radio.

- skala di atas dalam frekuensi sebenarnya, juga dengan transverter (milik radio atau milik SDR);
- **garis oranye** adalah frekuensi radio; di bawah mouse sebuah garis putus-putus menunjukkan frekuensi titik itu;
- **klik** pada sinyal: radio pindah ke frekuensi itu (dengan transverter radio, ke IF yang benar);
- **zoom**: menu lebar (**semua**, 100, 50, 20, 10, 5 atau **3 kHz**) menyempitkan spektrum di sekitar frekuensi radio; bisa juga dengan **+ / −** atau **Ctrl + roda**. Di bawah sekitar 30 kHz, dengan SDR atau dengan I/Q IC-7610, spektrum dihitung ulang lebih halus dan dua stasiun CW berjarak 50 Hz terlihat terpisah; bila spektrum yang diterima sudah dibuat oleh radio, hanya gambarnya yang diperbesar. Tampilan mengikuti radio dan lebar yang dipilih tetap;
- **roda mouse**: dinamika skala (dari 20 sampai 100 dB); **Shift + roda mouse**: level dasar;
- dengan **LO lock** aktif jendela tetap diam selama radio bergerak di dalam band yang diterima; jendela hanya bergeser ketika frekuensi keluar dari tepinya.

**Split dari panadapter.** **Klik kanan** pada satu titik spektrum: radio memancar di frekuensi itu dan tetap menerima di tempatnya (split dengan VFO B, lewat Hamlib atau rigctld). Frekuensi pancar adalah **garis merah putus-putus** (dengan «TX» dan frekuensinya di bawah dan di bilah atas). Untuk mematikan split: **klik kanan pada garis merah** atau tombol **Split off**. Jika memancar di segmen beacon diblokir (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Pengaturan › Radio, keyer, dan audio… › Transverter › Beacon)), split di segmen itu ditolak dengan peringatan; saat split, pemblokiran beacon memeriksa frekuensi pancar, bukan frekuensi terima. Tidak ada split selama memancar.

**Spot di spektrum.** Spot cluster muncul di atas spektrum pada frekuensinya, seperti di band map: callsign berwarna menurut status (multiplier, dupe dicoret, baru), label disusun dalam beberapa baris agar tidak bertumpuk (yang tidak mendapat tempat tetap berupa tanda strip di frekuensinya). **Klik pada callsign** = QSY, callsign ke kolom dan S&P, seperti di band map; mouse di atas label menunjukkan siapa yang mengirim spot dan komentarnya. Kotak **Spot** di bilah menyembunyikannya.

**Kontes VHF: chat ON4KST dan cluster.** Dengan modul **YA-CONTEST-VHF** terbuka dan terhubung ke chat ON4KST, pesan yang berisi frekuensi di band kontes («QRV 144.300», «cq 144,050 cw», «144300», juga singkatan «.370» yang berlaku di band saat ini) sampai ke panadapter: stasiun muncul di spektrum dengan label **ungu** dan bingkai. Pada kontes VHF (band dari 50 MHz ke atas) di kanan ada **kolom** berisi pesan ON4KST yang memuat frekuensi (ditandai KST) dan spot cluster di band itu, yang terbaru di atas; klik pada satu baris = QSY dan callsign ke kolom. Kotak **Elenco** (Daftar) menampilkan atau menyembunyikannya. Jika Anda tidak ingin teks chat memindahkan stasiun, di pengaturan modul VHF matikan **Kenali frekuensi yang diumumkan dalam pesan**.

**Kecepatan, rata-rata, dan warna.** Di bilah panadapter, dan di **Impostazioni › Radio, keyer e audio… › Panadapter** (Pengaturan › Radio, keyer, dan audio… › Panadapter):

- **righe/s** (baris/s): kecepatan waterfall (dari 2 sampai 40 baris per detik);
- **media** (rata-rata): rata-rata spektrum atas sekitar N baris (1 = tidak ada): garis yang lebih tenang membuat sinyal lemah lebih terlihat;
- **colori** (warna) waterfall: **blu notte** (biru malam) (bawaan) dan **NBMODES default**, sama seperti di NBMODES-IC8TEM, lalu klasik, api, abu-abu, fosfor, pelangi; garis spektrum berwarna hijau seperti di NBMODES-IC8TEM.
- **scala fissa** (skala tetap) (tidak menyesuaikan sendiri): **level dasar** (dB) adalah warna paling gelap waterfall dan dasar spektrum, **dinamika** (dB) membentang dari level dasar sampai warna paling terang. **base − / base +** (atau **Shift + roda mouse**) menggeser level dasar, **roda mouse** mengubah dinamika; **base = rumore** (dasar = derau) sekali menempatkan level dasar sedikit di bawah derau saat ini, lalu tetap. Kotak **Auto** (bawaannya mati) membuat level dasar mengikuti derau. Level dan dinamika tetap tersimpan.

Saat dibuka, waterfall terisi dari atas: di bawahnya ada warna terendah palet sampai riwayat mencapai bagian bawah. Dengan kotak **Selalu terlihat**, panadapter terbuka lagi sendiri bersama program, di tempat yang sama, dan tetap di atas jendela utama. **Tampilan › Log di atas, spektrum di bawah** menata kedua jendela satu di atas yang lain memenuhi layar (perlu layar setinggi minimal 1000 poin).

**Skimmer CW.** Di HF maupun VHF, pada kontes yang memiliki CW dan dengan keempat sumber I/Q, selama SDR menerima (panadapter terbuka atau penerimaan CW dari SDR), YA-CONTEST sendiri mendekode CW di seluruh band yang diterima: ia menemukan carrier sempit di atas derau (yang terkuat lebih dulu, bawaannya sampai 24 sekaligus), mendekode masing-masing dengan dekoder klasik, dan mengambil callsign-nya. **Di VHF stasiun itu tidak harus memanggil CQ:** callsign yang terbaca di tengah sebuah QSO juga ditampilkan, walaupun dengan antena mengarah ke tempat lain Anda hanya mendengar salah satunya. Dengan begitu Anda bisa memutar antena dan mencoba mengerjakannya. Di HF, yang menjawab stasiun lain tidak masuk ke band map. Pilihannya ada di **Filtri › Skimmer: anche chi è in QSO** (Filter › Skimmer: juga yang sedang QSO) (bab 11). Yang memanggil CQ memiliki belah ketupat **penuh** dan tulisan «CQ»; yang sedang dalam QSO memiliki belah ketupat **kosong** dan «in QSO» (sedang QSO) (tidak selalu diketahui siapa dari keduanya yang memancar: «IK1ABC 599012» dikirim oleh lawan bicara IK1ABC). Setiap callsign **diverifikasi**: jika sudah dikenal (MASTER.SCP, basis data lokator, log, band map, chat ON4KST) ia langsung masuk; jika belum dikenal, ia masuk hanya bila terbaca dua kali atau sedang memanggil CQ, dan diberi «?» sampai terdengar lagi lebih dari satu menit kemudian. Salinan keliru dari stasiun yang sudah terverifikasi pada frekuensi yang sama dibuang. Lokator yang dikirim tepat sesudahnya ditaruh di sampingnya (SKM JN45). Spot skimmer memiliki **belah ketupat biru muda** (penuh atau kosong) di depan callsign dan «SKM» beserta kecepatannya di kanan; di panadapter labelnya berbingkai putus-putus dan di kolom samping bertanda SKM. Frekuensinya adalah frekuensi sebenarnya dari carrier (dengan transverter). Callsign yang berakhir **/B** adalah **beacon**, demikian pula semua hasil dekode di segmen beacon (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): berwarna **amber**, miring, dengan tulisan «beacon»; mereka bukan baru dan bukan multiplier, Ctrl+Atas/Bawah melewatinya, dan klik hanya membawa radio untuk mendengarkannya, tanpa callsign di kolom. Hal yang sama berlaku untuk beacon yang datang dari cluster: mereka dikenali dari /B, dari segmennya, atau dari kata «beacon» di komentar. Jika mati, ia **menyala sendiri** bila sinyal CW terlihat di spektrum (**Skimmer CW otomatis** di pengaturan); jika Anda mematikannya secara manual, ia tetap mati sampai program dijalankan lagi. Kotak **Skimmer CW** di bilah panadapter menyalakan atau mematikannya (di sampingnya: kanal yang terbuka dan callsign yang ditemukan); di **Impostazioni › Radio, keyer e audio… › Panadapter** (Pengaturan › Radio, keyer, dan audio… › Panadapter) juga ada jumlah **kanal** dan **SNR minimum** (bawaan 10 dB, diukur pada kanal sekitar 100 Hz). Dekode menangani dengan baik sinyal dari sekitar 6 dB di atas derau dalam 500 Hz; di bawah itu, atau dengan QSB kuat dan ketukan tangan yang tidak teratur, ia bisa kehilangan karakter atau salah membacanya: callsign dengan «?» di band map mungkin salah (tidak ada di MASTER.SCP tetapi yang mirip ada).

**Suara di SSB.** Dengan panadapter terbuka, pada kontes yang memiliki SSB, program mengenali dari spektrum di mana seseorang berbicara, tanpa mendengarkan suaranya, lalu menaruh **SSB?** di band map pada frekuensi itu. Jika lebar yang terpakai mencapai 1500 Hz, frekuensi itu ditetapkan sebagai SSB: tandanya menjadi **SSB**, dengan lebarnya di samping, dan di spektrum terlihat bagian yang terpakai. Satu klik (atau Ctrl+Atas/Bawah) membawa radio ke sana, tanpa menulis apa pun di kolom. Tanda itu tidak menyebut siapa. Dalam 500 Hz dari stasiun yang sudah dihubungi dalam S&P dan terlihat kurang dari setengah jam yang lalu, ia menjadi abu-abu, «mungkin IK2ABC»: Ctrl+Atas/Bawah melewatinya, satu klik tetap menuju ke sana, karena bisa jadi itu stasiun lain. Warna abu-abu dimatikan dari menu **Filtri** (Filter). Tanda memudar 20 detik setelah suara terakhir dan kembali jika ada yang berbicara lagi. Matikan dari **Filter › Tandai suara yang terlihat di panadapter (SSB?)**; jumlah detik diubah di **Pengaturan › Jaringan… › Band map**. Diperlukan sinyal sekitar 6–10 dB di atas derau dan spektrum selebar minimal 12 kHz; frekuensinya tepat dalam kisaran 100–200 Hz. Berfungsi juga dari panadapter modul VHF.

**Skimmer RTTY.** Dengan keempat sumber yang sama, pada kontes yang memiliki RTTY, ia menemukan pasangan nada berjarak 170 Hz dan mendekode sampai 8 stasiun sekaligus pada 45,45 Bd. Callsign masuk ke band map dengan aturan yang sama seperti skimmer CW dan dengan komentar «RTTY». Frekuensi spot adalah frekuensi **mark**: dengan satu klik radio langsung ke posisi yang tepat, baik di FSK maupun AFSK pada LSB. Skimmer ini dinyalakan dan dimatikan tersendiri dengan kotak **Skimmer RTTY**, di bilah panadapter atau di pengaturan.

**Spektrum radio pada Kenwood dan Yaesu.** Dengan sumber «Spettro della radio» (Spektrum radio), panadapter juga menampilkan scope radio pada model-model ini. CAT tetap berfungsi seperti sebelumnya.

- **Kenwood TS-890S dan TS-990S lewat jaringan**: cukup dengan sambungan LAN. Ini cara yang paling cepat.
- **Kenwood TS-890S dan TS-990S lewat USB**: diperlukan port bersama (jembatan internal) dan 115200 baud, di radio maupun di pengaturan. TS-890S mengirim sekitar satu baris per detik: cukup untuk memantau band, tidak untuk skimmer. Spektrum di radio harus menyala; pada TS-890S matikan EXPAND.
- **Yaesu FT-710**: spektrum keluar dari kabel USB yang sama, tetapi diperlukan pustaka **D2XX** dan **LibFT4222** dari FTDI. Unduh dari situs FTDI (tidak disertakan dalam YA-CONTEST) dan tulis foldernya di **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: pustaka FTDI). Di radio setel **SCU-LAN10** ke ON (OPERATION SETTING › GENERAL), matikan radio, nyalakan lagi, lalu cabut dan pasang kembali kabel USB. Yang masuk sekitar 11 baris per detik.
- **Yaesu FTDX10 dan FTDX101**: spektrum tidak keluar lewat kabel USB. Diperlukan adaptor pada soket ACC di belakang, seperti pada proyek Yaesu_ACC_Spectrum dari MM5AGM. Pilih port-nya di **Yaesu: porta dell'adattatore** (Yaesu: port adaptor): port ini berbeda dari port CAT. Yang masuk 25 baris per detik; pada FTDX101 yang terlihat adalah penerima Main.
- **Yaesu FTX-1 dan FT-991**, **Kenwood TS-590**: tidak mengirim spektrum ke PC. Kotak jaringan SCU-LAN10 tidak didukung.

> ⚠ Perhatian: sumber-sumber ini sudah diuji dengan radio simulasi dan, untuk Yaesu, dengan rekaman dari radio asli, tetapi belum dengan radio yang tersambung. Periksa bahwa sinyal dengan frekuensi yang diketahui muncul di posisi yang benar.

**Skimmer CW dari scope (beta).** Untuk radio yang menampilkan spektrum tetapi tidak bisa memperdengarkannya, seperti IC-7300. Tanpa SDR, ia membaca CW dari baris scope: Icom dengan scope lewat USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom lewat jaringan, IP-TRX-CTRL, atau radio Kenwood dan Yaesu yang disebutkan di atas. Pilih sumber «Spettro della radio» (Spektrum radio): skimmer menyala sendiri jika lebar spektrum lebih dari 3 kHz, dan dimatikan dengan kotak **Skimmer CW dallo scopio (beta)** (Skimmer CW dari scope (beta)). Untuk Icom lewat USB diperlukan port bersama (jembatan internal), 115200 baud, dan di radio **CI-V USB Port** disetel ke «Unlink from [REMOTE]». Dengan DeepCW kecepatan maksimum yang bisa dibaca kira-kira satu kata per menit untuk setiap baris per detik (dengan 25 baris, sekitar 25 kata per menit); dengan dekoder klasik, satu-satunya di Windows 7, kira-kira setengahnya. Di samping kotak tertera jumlah baris per detik yang masuk dan kecepatan maksimumnya.

**SDR sulla presa IF della radio** (SDR pada soket IF radio). Beberapa radio memiliki keluaran IF untuk SDR: Elecraft K3 pada 8215 kHz. Pilih SDRplay atau ExtIO sebagai sumber, centang **SDR sulla presa IF della radio**, dan tulis frekuensinya di **IF della radio (kHz)** (IF radio, kHz). SDR tetap diam di IF juga saat Anda QSY: programlah yang menghitung frekuensi sebenarnya. Satu klik pada spektrum menggeser radio sebesar selisih yang tepat, dan spot dari skimmer memuat frekuensi pancar sebenarnya dari stasiun.

- **Verso dello spettro sulla IF** (Arah spektrum pada IF): jika stasiun yang lebih tinggi daripada radio terlihat di bawah, pilih arah sebaliknya;
- **Tara qui** (Kalibrasi di sini): radio menggeser IF sedikit mengikuti mode dan filter. Tala dengan tepat sebuah stasiun yang kuat (pada SSB dan RTTY sebuah carrier, pada zero beat) lalu tekan **Tara qui** di bilah panadapter: program mengukur selisihnya dan menyimpannya untuk mode tersebut. Koreksi juga bisa ditulis manual di pengaturan.

**IF 12 kHz pada Icom (beta).** IC-7300, IC-7300MK2, IC-705, dan IC-9700 dapat mengirim IF 12 kHz lewat kabel USB sebagai ganti audio. Dengan sumber «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz dari Icom pada kabel USB), sekitar 10 kHz di sekitar frekuensi radio bisa dilihat dan didekode. Keluaran ini berada setelah filter, yang pada CW sempit: karena itu radio menerima dalam **AM** dan kembali ke **CW** pada setiap pesan, lalu ke AM lagi. Maka pesan terkirim dengan sedikit jeda. CW didengarkan dari headphone PC, bukan dari radio. Saat keluar dari CW atau menutup panadapter, radio kembali seperti semula.

**IF menyala dan mati mengikuti mode.** Saat Anda pindah ke CW, program membaca dari radio apakah keluaran USB sudah di IF dan mengubahnya hanya bila perlu. Saat Anda keluar dari CW, program mengembalikannya ke audio (AF) dan memeriksa bahwa radio sudah melakukannya. Saat kembali ke CW, IF menyala lagi sendiri. Jika program tertutup tidak normal dan radio tertinggal di AM, saat dibuka lagi program mengembalikannya ke CW dan memberi tahu. Dengan **Icom IF 12 kHz: anche in RTTY (beta)** semua ini juga berlaku untuk RTTY.

**Siapa yang memanggil Anda di split.** Di HF, saat RUN dan split menyala, kolom **Elenco** pada panadapter menunjukkan siapa yang memanggil Anda: callsign, frekuensi, dan kekuatan. Pengali dan stasiun baru di atas; yang sudah dikerjakan berwarna abu-abu di bawah. Dengan satu klik Anda mendengarkan di sana dan callsign masuk ke kolom; pancaran tetap di tempatnya. Skimmer harus menyala.

**Audio radio.** Hanya menampilkan sekitar 3 kHz dari filter. Ini cadangan bila semua yang lain tidak ada; di situ skimmer audio bekerja (bab 7).

**Jika sumber yang dipilih tidak ada atau berhenti**, panadapter beralih sendiri ke cadangan. Saat sumber kembali, program memberi tahu dan menghentikan panadapter: tekan **Riapri con…** (Buka lagi dengan…) di bilah kapan pun Anda mau.

> ⚠ Perhatian: soket IF dan IF 12 kHz baru diuji dengan sinyal dan radio simulasi. Pada percobaan pertama, pastikan stasiun dengan frekuensi yang diketahui muncul di tempat yang benar.

Saat jendela ditutup SDR dimatikan, jika tidak diperlukan untuk CW.

### IC-7610: I/Q dari port USB 3 untuk panadapter dan skimmer

IC-7610 memiliki soket **USB 3** di bagian belakang yang mengirimkan I/Q penerima: 1,92 juta sampel per detik, yaitu sekitar **±960 kHz** di sekitar frekuensi radio. YA-CONTEST dapat memakainya sebagai pengganti SDRplay untuk sumber **panadapter** serta **skimmer CW dan RTTY**: spektrum, waterfall, label spot yang sama, klik = QSY, tombol kanan = split, zoom. Di HF terlihat hampir satu band penuh; di VHF, dengan radio pada IF sebuah transverter, skala menampilkan frekuensi sebenarnya (144 MHz, bukan 28 MHz) berkat transverter radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Pengaturan › Radio, keyer, dan audio… › Transverter › Tabel per band…)). Dengan IC-7610, kedua skimmer bekerja pada sekitar ±200 kHz di sekitar frekuensi radio (I/Q untuk skimmer dikurangi menjadi 480 kS/s agar tidak membebani PC). Kanal CW diversity tetap hanya untuk SDRplay.

**Yang diperlukan.**

- **Driver D3XX dari FTDI** (soket USB 3 IC-7610 adalah chip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Pengguna memasangnya sendiri dari situs FTDI (halaman «D3XX drivers»): di Windows FTD3XX.dll, di Linux libftd3xx.so, di macOS libftd3xx.dylib. **Tidak disertakan dalam YA-CONTEST** dan program hanya memuatnya jika ada; tanpa driver, panadapter IC-7610 memberi tahu bahwa driver tidak ada dan bagian lain program berjalan seperti biasa. Icom juga menyertakan driver ini dalam paket I/Q-nya untuk HDSDR (perlu diperiksa dengan versi yang terpasang).
- **Kabel USB 3 yang bagus** yang terhubung **langsung** ke PC, tanpa hub. Jika perangkat hilang setelah beberapa saat, sambungkan ulang kabel atau matikan lalu nyalakan lagi radio.
- CAT radio terhubung seperti biasa (USB 2, LAN, atau COM): pusat spektrum adalah frekuensi yang dibaca lewat CAT.
- Tidak boleh ada program lain (HDSDR atau sejenisnya) yang membuka port I/Q pada saat yang sama.

**Pengaturan** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Pengaturan › Radio, keyer, dan audio… › Panadapter)):

- **Sorgente I/Q** (Sumber I/Q): pilih **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: pustaka D3XX): kosong = mencari pustaka di jalur standar; selain itu file-nya (mis. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) atau folder yang memuatnya. Di sampingnya tertulis apakah pustaka ditemukan;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: pergeseran pusat (Hz)) dan **IC-7610: spettro invertito** (IC-7610: spektrum terbalik): lihat di bawah.

Saat panadapter dibuka, YA-CONTEST membuka soket USB 3, menyalakan keluaran I/Q radio (perintah CI-V 1A 0B 01) dan selalu mematikannya saat ditutup (1A 0B 00), juga saat keluar dari program. Jika radio tidak ada atau kabel terlepas, panadapter menuliskannya dan mencoba lagi sendiri setiap 3 detik. Saat radio berganti frekuensi, pusat spektrum mengikutinya dan waterfall bergeser ke samping alih-alih mulai dari awal.

**Perlu diperiksa pada uji pertama dengan radio.** Dua hal belum bisa diuji tanpa IC-7610:

1. **Letak pusat.** YA-CONTEST menganggap pusat I/Q adalah frekuensi radio yang dibaca lewat CAT (VFO MAIN). Tala sebuah sinyal yang diketahui (beacon, carrier kalibrator, stasiun CW pada zero beat) dan lihat apakah garis oranye radio jatuh tepat pada sinyal. Jika sinyal tampak bergeser sejumlah tetap, tulis selisihnya di **spostamento del centro (Hz)** (pergeseran pusat (Hz)) (positif jika pusat I/Q berada di atas frekuensi radio). Periksa juga apakah I/Q mengikuti penerima MAIN atau SUB dan frekuensi yang ditampilkan radio (misalnya di CW atau dengan RIT); jika mengikuti SUB, tetapkan frekuensi kerja di MAIN.
2. **Spektrum terbalik.** Naikkan frekuensi radio beberapa kHz: sinyal di spektrum harus bergeser ke kiri. Atau setel radio beberapa kHz di bawah sinyal yang diketahui: sinyal harus muncul di kanan garis oranye. Jika kebalikannya, centang **spettro invertito** (spektrum terbalik).

**Linux: izin pada perangkat USB.** Tanpa izin, IC-7610 terlihat tetapi tidak bisa dibuka (panadapter memberitahukannya). Sebagai administrator buat file `/etc/udev/rules.d/60-ic7610.rules` dengan satu baris yang memberi akses ke grup pengguna Anda, bukan ke semua orang (jangan `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Lalu `sudo udevadm control --reload-rules && sudo udevadm trigger`, pastikan Anda termasuk dalam grup (`groups`; jika belum: `sudo usermod -aG plugdev $USER` lalu login ulang) dan sambungkan ulang kabel. Sebagai ganti `plugdev` Anda dapat memakai grup khusus yang anggotanya hanya pengguna Anda.

> ℹ Catatan: Protokol soket USB 3 (perintah CI-V pada pipe 0x02, balasan pada 0x82, I/Q 16 bit pada 0x84) adalah yang didokumentasikan oleh ic7610ftdi karya Christoph Berg DF7CB (lisensi MIT). Dengan YA_FAKE_IC7610=1 di environment, panadapter IC-7610 memakai radio simulasi, untuk mencoba antarmuka tanpa radio.

### Transverter

Di **Impostazioni › Radio, keyer e audio… › Transverter** (Pengaturan › Radio, keyer, dan audio… › Transverter):

- **Tabella per banda…** (Tabel per band…): menyatakan di band mana radio bekerja dengan transverter, dan dengan osilator yang mana (di bawah ini). Radio bekerja pada frekuensi antara (mis. 28 MHz) dan transverter membawanya ke band (mis. 144 MHz dengan osilator 116 MHz). Program menampilkan, mencatat, dan mengirim ke cluster frekuensi yang sebenarnya; saat Anda mengganti frekuensi (bandmap, kolom callsign, makro) radio menerima frekuensi antara yang benar.
- **SDR sulla IF della radio** (SDR pada IF radio) (bawaan aktif): SDR yang tersambung pada frekuensi antara transverter radio melakukan pengurangan yang sama, RF − osilator: dengan 144,350 MHz dan osilator 116 MHz SDR pergi ke 28,350 MHz, bukan ke 144,350.
- **Sull'SDR** (Di SDR): SDR yang menerima di belakang transverternya sendiri (didahulukan atas kotak di atas).
- **Oscillatore sopra** (Osilator di atas): untuk transverter yang frekuensi sebenarnya adalah osilator dikurangi IF. Di tabel per band, ini adalah kotak **sopra** (di atas).

### Tabel per band: transverter, amplifier, dan PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Pengaturan › Radio, keyer, dan audio… › Transverter › Tabel per band…) memiliki satu baris untuk setiap band. Saat band berganti, baris yang benar berlaku dengan sendirinya. Band yang tidak Anda sentuh bekerja seperti biasa: radio langsung, amplifier, dan waktu PTT umum.

| Kolom | Fungsi |
|---|---|
| Radio | langsung, atau dengan transverter |
| Oscillatore (MHz) (Osilator (MHz)) | osilator transverter band itu (mis. 116 untuk 144 MHz dari 28 MHz) |
| sopra (di atas) | osilator berada di atas: frekuensi sebenarnya adalah osilator dikurangi IF |
| ampli (amp) | tidak dicentang = di band itu amplifier tidak bekerja |
| W max (W maks) | daya maksimum dari radio: pengingat saat Anda tiba di band itu, dari program atau dari panel radio, dan saat tersambung. Program tidak mengaturnya |
| ritardo PTT (ms), coda PTT (ms) (tunda PTT, ekor PTT) | kosong = nilai umum |
| preampl. sul palo (preamp di tiang) | PTT aktif paling tidak selama **Ritardo minimo col preamplificatore** (Tunda minimum dengan preamplifier) sebelum sinyal |

**Ritardo minimo col preamplificatore** (Tunda minimum dengan preamplifier) ada di bagian atas jendela yang sama: bawaan 200 ms, dari 50 sampai 1000. Berlaku untuk CW, suara, RTTY, dan digital. Jika dengan osilator itu radio harus pergi ke frekuensi yang mustahil, program memberi tahu, tidak memancar, dan tidak mengubah apa pun: frekuensi, mode, dan callsign tetap seperti sebelumnya. Berlaku juga untuk spot, sked, dan QSO «Belum selesai».

**Dua band dengan frekuensi antara yang sama** (misalnya 432 dengan osilator 404 dan 1296 dengan 1268, keduanya dari 28 MHz): saat berpindah dari satu ke yang lain radio tetap diam, tetapi amplifier dan perangkat SO2R mengikuti band yang sebenarnya. Jika amplifier harus masuk STBY, antena dan transverter yang dikendalikan perangkat SO2R baru berganti setelah ada konfirmasi. Jika konfirmasi tidak datang, terbaca «Amplifier tidak mengonfirmasi STBY: antena dan transverter (SO2R) tetap di band sebelumnya. Jangan memancar».

### Beacon

Di **Impostazioni › Radio, keyer e audio…** (Pengaturan › Radio, keyer, dan audio…) kotak **Beacon** (bawaan aktif) memblokir pemancaran di segmen beacon: 144,400–144,500, 432,400–432,490 dan 1296,800–1296,994 MHz (frekuensi sebenarnya, juga dengan transverter). Anda boleh ke sana untuk mendengarkan guna menguji frekuensi; jika Anda mencoba memancar (makro, CW, suara, TUNE) muncul peringatan dan radio tidak masuk ke pemancaran.

### PTT dan tunda

| PTT | Cara |
|---|---|
| cat | perintah CAT ke radio |
| dtr / rts | jalur **Porta PTT** (Port PTT); kosong = port CW jika CW ada di DTR/RTS (mis. DTR = CW, RTS = PTT), jika tidak port CAT |
| vox | tidak ada perintah dari program |

| Tunda | Bawaan | Fungsi |
|---|---|---|
| Ritardo PTT → CW (Tunda PTT → CW) | 50 ms | jeda antara PTT dan tanda CW pertama (relai radio dan amplifier) |
| Ritardo PTT → RTTY (Tunda PTT → RTTY) | 150 ms | nada mark (AFSK) atau PTT aktif pada mark (FSK) sebelum karakter pertama |
| Ritardo PTT → voce (Tunda PTT → suara) | 100 ms | di jendela makro; yang dihitung adalah bagian yang belum ditunggu PTT |
| Coda del PTT (Ekor PTT) | 30 ms | PTT tetap aktif setelah pesan berakhir |

Tunda dan ekor bisa diubah per band di **Tabella per banda…** (Tabel per band…); bila ada preamplifier di tiang, tundanya tidak turun di bawah minimum yang dipilih.

**PTT tidak lepas.** Frekuensi radio yang masuk ke kabel USB, atau CAT yang putus saat Anda memancar, bisa membuat radio tetap memancar. Jika program meminta kembali ke penerimaan dan tidak mendapat konfirmasi, di samping frekuensi muncul tulisan merah **«PTT tidak lepas: periksa radio»** dan perintah diulang setiap detik sampai radio merespons; **Esc** langsung mencoba lagi. Tulisan itu hilang sendiri. Jika sering terjadi, pasang ferit pada kabel-kabelnya.

**Waktu pemancaran maksimum** (bawaan 120 detik, bab 15): jika sebuah pesan atau PTT yang dikendalikan program berada di udara lebih lama dari itu, pemancaran dihentikan, termasuk CQ otomatis; peringatan datang 10 detik sebelumnya. Hitungan dimulai lagi pada setiap pesan dan setiap karakter yang diketik langsung. Mikrofon dan key yang tersambung ke radio tidak disentuh.

**Penjaga.** Bersama program berjalan proses YA-CONTEST kedua, tanpa jendela. Jika program berhenti mendadak atau ditutup paksa saat memancar, penjaga langsung mengembalikan radio ke penerimaan; jika program macet, ia melakukannya setelah 5 detik. Saat menerima ia tidak melakukan apa-apa, dan ia tertutup bersama program. Dengan port serial dan program yang macet total, ia baru bisa bertindak setelah Anda menutup program dari Task Manager. Dengan IP-TRX-CTRL, server yang mengurusnya.

> ⚠ Perhatian: Perlindungan ini belum diuji dengan radio sungguhan, dan tidak bisa berbuat apa-apa jika radio tidak lagi menanggapi PC: pastikan sakelar radio atau amplifier selalu dalam jangkauan tangan.

### TUNE

Tombol **TUNE** memancarkan carrier selama detik di **TUNE (secondi)** (TUNE (detik), bawaan 5, dari 1 sampai 60). Tekan TUNE lagi, atau Esc, untuk berhenti. Selama sebuah pesan dipancarkan, TUNE tidak mulai; makro CW di DTR/RTS yang ditekan selama TUNE berjalan setelah TUNE selesai.

| Mode | Yang dipancarkan |
|---|---|
| CW, SSB | radio pindah ke CW dengan key ditekan; dengan keyer audio, nada kontinu pada pitch CW, radio tetap di SSB |
| hanya CW lewat CAT | carrier tetap di RTTY, pada mark, dengan PTT |
| RTTY | di AFSK hanya nada mark; di FSK PTT aktif dengan jalur diam pada mark |

Di akhir tuning radio kembali ke mode sebelumnya.

### Amplifier

Bagian **Amplificatore** (Amplifier) di jendela radio:

| Model | Koneksi |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM seri S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, atau jaringan |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, atau jaringan |
| FlexRadio PowerGenius XL | jaringan |

Status tampil di bilah bawah: OPER/STBY/TX, band, daya, SWR, suhu, dan gangguan bila ada (dengan ⚠, dalam warna peringatan). **Klik** pada status: OPER/STBY. **Ctrl+klik**: reset alarm. Dengan **Banda automatica** (Band otomatis), amplifier mengikuti band radio, tidak pernah selama pemancaran. Dengan SPE Expert, **klik kanan** membuka panelnya.

**Pannello SPE Expert** (Panel SPE Expert) (Impostazioni › Pannello SPE Expert… (Pengaturan › Panel SPE Expert…)): OPER, STBY, TUNE, antena, input, daya L/M/H, lampu layar, mematikan amplifier, dan alat ukurnya: daya, SWR antena dan SWR sebelum ATU, tegangan, arus, suhu. Saat memancar hanya STBY dan lampu layar yang berlaku; TUNE hanya di STBY. Jika amplifier tidak menunjukkan efek sebuah tombol, program memberi tahu dan tidak mengulanginya: lihat layar amplifier. Pada Taurus 1.0K hanya ada OPER/STBY, lampu layar, dan alat ukur. Panel ini dihilangkan dengan **Pannello SPE Expert** (Panel SPE Expert) di bagian Amplificatore (Amplifier).

**Accendi…** (Nyalakan…) menyalakan Expert dari PC hanya dengan kabel USB, setelah konfirmasi. Tidak lewat jaringan, tidak dengan RS-232, tidak dengan Expert 1K-FA maupun Taurus 1.0K.

> ⚠ Perhatian: Penyalaan dari PC belum pernah diuji pada amplifier sungguhan.

> ⚠ Perhatian: Protokol amplifier diuji dengan simulator yang dibuat berdasarkan dokumen resmi, bukan dengan amplifier sungguhan. Rincian ada di `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Band amplifier

Amplifier hanya bekerja pada band yang **diizinkan**: band yang dicakup model, dikurangi band yang Anda kecualikan di **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Pengaturan › Radio, keyer, dan audio… › Amplifier › Band yang dikecualikan untuk amplifier) (misalnya 6 m tanpa antena, atau 60 m jika Anda tidak ingin amplifier di sana: pada Italab 60 m lewat filter 40 m dan itu pilihan Anda). Band tanpa centang **ampli** (amp) di **Tabella per banda…** (Tabel per band…) juga dikecualikan.

| Model | Band yang dicakup |
|---|---|
| ACOM seri S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, termasuk 60 m |
| ACOM 2000A | 160–10 m, tanpa 60 dan 6 m |
| PowerGenius XL | 160–6 m, tanpa 60 m |

Ketika radio pindah ke band yang tidak diizinkan, sesuai **Fuori dalle bande ammesse** (Di luar band yang diizinkan):

- **STBY automatico** (STBY otomatis) (bawaan): amplifier masuk STBY dan pemancaran berjalan tanpanya; tidak ada perintah band ke band itu. Sebelum setiap pemancaran oleh program (CW, RTTY, suara, keyboard CW) program menunggu amplifier mengonfirmasi STBY: jika tidak dikonfirmasi dalam satu detik, program tidak memancar. Di band yang diizinkan pun program menunggu sampai satu detik agar amplifier mengonfirmasi band: jika tidak dikonfirmasi, amplifier dibuat STBY dan pemancaran dilakukan dengan radio saja.
- **Blocca la trasmissione del programma** (Blokir pemancaran program): tidak ada PTT sampai Anda kembali ke band yang diizinkan.
- **Solo avviso** (Hanya peringatan).

Dengan **Rimetti OPER** (Kembalikan OPER) amplifier kembali sendiri ke OPER saat Anda kembali ke band yang diizinkan, tetapi hanya jika STBY dipasang oleh program, tanpa alarm, dan setelah amplifier mengonfirmasi band yang benar. Tidak pernah ada perintah band, STBY, atau OPER selama memancar. Pergantian band atau STBY yang diminta saat memancar dikirim begitu kembali ke penerimaan.

Band kontes **tidak pernah memblokir** amplifier: di luar kontes Anda juga bekerja untuk diploma, termasuk WARC dan 60 m. Dengan **Avvisa quando la banda non è del contest aperto** (Peringatkan jika band bukan band kontes yang dibuka) hanya muncul peringatan.

> ⚠ Perhatian: Program hanya mengendalikan pemancaran yang melewatinya. PTT pedal, VOX atau key yang tersambung ke radio, dan amplifier yang mengikuti radio sendiri (CAT, BCD, Flex), lolos dari kendali itu: program hanya bisa memasang amplifier ke STBY. Setelah berganti band, tunggu sampai STBY terbaca sebelum menekan PTT. Untuk pemblokiran yang aman diperlukan perangkat keras (misalnya jalur INHIBIT pada KPA500 dan KPA1500).

#### ACOM 2000A: pemanasan, tegangan tinggi, dan «tidak merespons»

Saat dinyalakan, tabung 2000A memanas selama **2,5 menit** (manual ACOM, par. 4.1; lebih singkat jika dinyalakan lagi dalam satu menit setelah dimatikan). Selama itu amplifier tetap di STBY dan pemancaran hanya dengan radio.

- Di bilah bawah muncul **RISCALDAMENTO 2:13** (pemanasan) dengan hitung mundur. Hitung mundur dimulai dari pesan «penyalaan selesai» dari amplifier, atau dari pulsa penyalaan yang dikirim program.
- **OPER tetap terkunci** sampai amplifier mengonfirmasi tegangan tinggi: pesan «HV ON», beralih ke OPERATE, atau ukuran tegangan tinggi di atas 1000 V. Jika hitung mundur mencapai nol tanpa konfirmasi, bilah menampilkan **RISCALDAMENTO: attesa alta tensione** (pemanasan: menunggu tegangan tinggi) dan OPER tetap terkunci. Klik pada OPER menampilkan alasannya.
- Jika program tersambung ke 2000A yang sudah menyala, tegangan tinggi diketahui dalam beberapa detik dari pengukuran (pasangan «pl» dalam pengukuran serial). Sebelum itu, bilah menampilkan **HV non confermata** (HV belum terkonfirmasi).
- Setelah dimatikan (perintah atau tombol remote control) muncul **RAFFREDDAMENTO** (pendinginan) dengan menit yang telah berlalu: kipas berputar sampai amplifier mati sendiri.

**Amplificatore non risponde: è acceso?** (Amplifier tidak merespons: apakah menyala?) Jika amplifier (ACOM S atau 2000A) tidak mengirim apa pun selama 5 detik, peringatan ini muncul. Jika program bisa menyalakannya (jalur DTR/RTS, bawaan keduanya), peringatan punya tombol **Accendi** (Nyalakan): mengirim pulsa di jalur DTR/RTS port (3 detik untuk 2000A, 1 untuk seri S). Protokol 2000A tidak punya perintah penyalaan: perlu kabel yang membawa DTR/RTS ke masukan penyalaan. Selama amplifier diam, **klik pada status** amplifier juga menyalakannya alih-alih OPER/STBY. Setelah dimatikan lewat perintah peringatan tidak muncul, tetapi klik untuk menyalakan tetap ada.

**Pesan galat 2000A.** Amplifier mengirim galat sebagai nomor (Exx) dan parameter. Baik protokol maupun manual resmi tidak menyebutkan teks untuk setiap nomor, jadi bilah menampilkan «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Galat Exx (parameter yy): pesannya ada di layar remote control ACOM). Teks sebenarnya ada di layar. Di bawah ini pesan-pesan dari tabel 8-1 manual ACOM 2000A (Juli 2020), diterjemahkan, dengan tindakan yang disarankan. Peringatan V1–V4 (lepaskan drive, drive terlalu tinggi, data pengguna hilang, peringatan baterai) sudah punya namanya sendiri.

| Pesan di layar | Dalam bahasa Indonesia | Yang harus dilakukan |
|---|---|---|
| ADC - OVERFLOW | konverter A/D melampaui skala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | kerusakan unit kontrol antena | periksa kabel antara soket INTERFACE dan unit antena |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relai antena tertutup (atau terbuka) padahal seharusnya tidak | CTR |
| ARC FAULT | lompatan listrik (busur) | coba lagi; periksa kabel, pemilih, antena, dan ground (kontak longgar, isolasi) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | proteksi otomatis: drive dilepas | drive tidak dilepas dalam 10 s setelah «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | kerusakan sakelar band | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | kerusakan atau tegangan bias terlalu rendah | SP5; CTR |
| CAT CONNECTION FAULT | kerusakan koneksi CAT | periksa kabel CAT dan pengaturan CAT amplifier dan radio |
| COVER INTERLOCK OPEN | sakelar pengaman tutup terbuka | periksa tutupnya; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF ada pada saat yang salah | daya terinduksi dari pemancar di dekatnya? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frekuensi drive di luar rentang | periksa frekuensi radio; SP5 |
| DRIVE POWER TOO HIGH | drive terlalu tinggi | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | arus screen grid / anoda berlebihan | RPA |
| FREQUENCY VIOLATION | frekuensi tidak diizinkan | perlu pembukaan dari dealer untuk band itu (lisensi) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | udara keluar tabung depan / belakang terlalu panas | lubang udara masuk (belakang) dan keluar (di atas tabung) bebas; RPA |
| G1: EXCESSIVE GRID CURRENT | arus control grid berlebihan | RPA |
| G2: CURRENT TOO HIGH | arus screen grid terlalu tinggi | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | kerusakan rangkaian screen grid | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tegangan screen grid terlalu tinggi / rendah | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | arus / tegangan filamen di luar batas | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamen menyala sebelum waktu tunggu dimulai | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | tegangan tinggi terlalu tinggi / rendah | RETE |
| HV TOO LOW AT POWER ON | tegangan tinggi terlalu rendah saat dinyalakan | periksa sambungan trafo (manual ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | arus screen grid / control grid / anoda ada padahal seharusnya nol | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relai masukan tertutup padahal seharusnya terbuka | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | kerusakan kapasitor LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | data tersimpan hilang: periksa baterai | manual ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | baterai lemah, data terancam | manual ACOM, par. 8.2 |
| LOW AIRFLOW | aliran udara kurang | lubang udara bebas; RPA |
| LOW GAIN | penguatan rendah | RPA; periksa kabel antara keluaran radio dan masukan amplifier |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | konflik mikroprosesor / kerusakan QSK | SP5 (untuk QSK juga CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tegangan motor terlalu tinggi / rendah | RETE (terlalu rendah: periksa juga trafo) |
| REFLECTED POWER TOO HIGH | daya pantul terlalu tinggi | periksa kabel, pemilih, antena, dan ground; setel antena ke SWR minimum atau pakai tuner; coba antena lain; RF terinduksi dari pemancar di dekatnya? |
| REMOVE AND REDUCE DRIVE POWER | lepaskan dan kurangi drive | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF di anoda / di grid padahal seharusnya nol | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tegangan screen ada sebelum waktu tunggu selesai | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | catu daya internal di luar batas | RETE |

Singkatan: **SP5** = matikan amplifier selama 5 menit lalu coba lagi; **RPA** = kurangi drive radio dan lakukan AUTO TUNE; **RETE** = periksa tegangan listrik dan kesesuaiannya dengan pemilih tegangan; **CTR** = periksa kabel kendali dari radio ke masukan KEY-IN.


### Rotator

Satu sampai empat rotator, di **Pengaturan › Rotator antena…**. Rotator yang dikonfigurasi di versi sebelumnya otomatis menjadi rotator 1. Tanpa rotator, jendela utama tetap seperti semula.

| Jenis | Koneksi |
|---|---|
| YA-ROT di PC ini | perintah UDP di port 12000 dan posisi balik di 12001 (di YA-ROT, penerimaan «PstRotator» harus aktif) |
| Server YA-ROT di jaringan | protokol rotctld: port 4533 untuk rotator pertama, 4534 untuk yang kedua… |
| Stasiun jarak jauh (IP-TRX-CTRL) | rotator 1–4 milik server, atau semuanya bersamaan, lewat koneksi yang sama dengan radio (server 0.6.5 atau lebih baru) |
| Hamlib | model Hamlib rotator dan port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | port serial |
| PstRotator | perintah UDP (bawaan 127.0.0.1:12000) |
| Format N1MM | UDP, port 12040 |

**Untuk setiap rotator**: nama, warna (jarum dan lobe di peta), **band yang dilayani** (tanpa centang = semua), lebar lobe, antena dua arah, koreksi pembacaan, **offset** untuk saat diputar bersamaan (180 = antena dipasang terbalik), elevasi (jika rotator punya). **Ramp kecepatan** membuat rotator mulai dan berhenti pelan-pelan: 50% kecepatan, lalu 75%, lalu 100%, dan sebaliknya sebelum sampai, dengan detik tiap tahap yang bisa dipilih. Berfungsi dengan Yaesu GS-232B dan rotctld (YA-ROT server): pengendali lain tidak punya perintah kecepatan. Lobe dipakai untuk peta, untuk peringatan «di luar berkas», dan untuk putaran otomatis; dari 50 MHz ke atas, bila modul VHF terbuka, yang berlaku adalah lebar per band yang ditulis di modul.

**Panel.** Satu baris di bawah strip radio: di kiri rotator yang dikendalikan (**Semua** = rotator untuk band yang dipakai; saat band berganti, pilihan kembali ke Semua dan tidak ada antena yang bergerak), derajat yang diketik manual (dengan elevasi: `120/35`), **±°** (langkah 1, 2, 5 dan 10 derajat ke dua arah: klik berturut-turut dijumlahkan), **→ DX**, **LP** (long path), **⟲** dan **⟳** (putar bebas), dan **STOP**; lalu satu kotak per rotator dengan mawar kompas, posisi, tujuan dan, jika lebih dari satu, **→ DX** dan **STOP** masing-masing. Jika tidak ada rotator yang melayani band yang dipakai, panel memberi tahu. Panel dimatikan dari tab **Opsi**. Dengan **putar bebas** antena berputar ke arah itu sampai Anda menekan STOP, atau sampai mentok atau mencapai batas sektor terlarang; diperlukan rotator yang melaporkan posisinya. Dari 50 MHz ke atas, di samping STOP muncul peringatan bila stasiun yang diketik berada di luar berkas, atau arah yang disarankan modul VHF: **Putar** membawa antena ke sana. Dengan **Angin kencang** diaktifkan di opsi (bawaannya mati), program membaca angin dari Open-Meteo tiap seperempat jam dan, di atas ambang, mengusulkan menaruh antena searah angin; program tidak menggerakkannya sendiri. Jika tur dengar modul VHF berhenti karena Anda memutar antena dengan cara lain, muncul **Tur dijeda** dengan **Lanjutkan** dan **Kembali ke …°**: antena hanya bergerak dengan klik.

| Tombol | Fungsi |
|---|---|
| Alt+L / Alt+Shift+L | memutar rotator band ini ke arah stasiun di kolom callsign / long path |
| Ctrl+Shift+B | **menghentikan semua rotator** |

Setelah **STOP** program baru mengatakan «fermo» (berhenti) ketika melihat antena sudah diam. Jika STOP tidak sampai, program mengulanginya selama dua menit dan memberi tahu Anda; jika antena masih berputar setelah tiga kali STOP, putuskan listrik pengendali. EasyComm I tidak punya perintah STOP.

**Sektor terlarang.** Ditulis satu per baris, dalam derajat dan searah jarum jam, dengan nama jika Anda mau: `120-150 tetto del vicino`. Rentang kedua di baris yang sama, atau nama yang memuat dua angka yang dihubungkan tanda hubung (`casa 12-14`), ditolak. Cara lama, tanpa nama dan dengan titik koma (`300-20; 90-110`), masih diterima. Sektor terlihat merah pada mawar kompas dan peta (dihilangkan dari tab **Opsi**), dan tur dengar melewati perhentian yang jatuh di dalamnya. Rotator tidak menuju ke sana dan, jika dikendalikan langsung, memilih jalan yang tidak melintasinya; jika tidak ada, rotator tidak bergerak dan program menyebutkan sektor mana yang menghalangi. Dengan YA-ROT, PstRotator, format N1MM, dan server jarak jauh hanya tujuannya yang diperiksa, karena merekalah yang menentukan jalannya.

**Keamanan.** Jika rotator diperintah tetapi posisinya tidak berubah selama 10 detik, atau berputar lebih dari 120 detik, program menghentikannya dan memberi tahu (**Rotator macet** dan **Putaran terlama**, 0 = pemeriksaan mati). Diperlukan rotator yang melaporkan posisinya.

Setelah berhenti demi keamanan, putaran otomatis, Bulan, dan tur dengar tidak lagi menggerakkan rotator itu sampai Anda sendiri memutarnya secara manual untuk pertama kali; STOP saja tidak cukup. Program mengingatkannya: «Rotator …: dihentikan demi keamanan. Coba putar manual dulu».

Jika rotator sama sekali tidak bergerak, perintahnya mungkin hilang: program mengulanginya dua kali, dengan peringatan, sebelum menghentikannya. Total waktu sebelum berhenti tetap sama.

> ℹ Penting: STOP dan pemeriksaan program tidak menggantikan sakelar batas rotator.

**Putaran otomatis** (tab **Opsi**): dipilih terpisah untuk HF, untuk 50 dan 70 MHz, dan dari 144 MHz ke atas, antara **tidak pernah**, **hanya jika di luar berkas**, dan **selalu**. Di HF bawaannya **tidak pernah**, dan yang sebelumnya mengaktifkannya tetap mendapatkannya dari 50 MHz ke atas. Bila lokator stasiun di kolom callsign diketahui (diketik, dari call history, atau dari chat KST), setelah 1,2 detik tanpa mengetik rotator berputar ke arahnya; ia tidak bergerak untuk selisih di bawah 3°. Saat Anda memanggil CQ (RUN), rotator tidak pernah berputar sendiri, di band mana pun: muncul «di luar berkas» dengan **Putar** (di HF hanya jika untuk band itu putaran otomatis aktif). Saat Anda memancar, juga dengan PTT yang ditekan manual, putaran tidak dimulai. Setelah STOP atau perintah manual (derajat, **→ DX**, putar bebas) antena tidak bergerak lagi sendiri untuk stasiun itu, bahkan jika Anda mengoreksi callsign-nya: panel menulis «… di 45°: di luar berkas» dengan **Putar**, dan putaran otomatis berlanjut pada stasiun berikutnya. Ia juga tidak dimulai untuk stasiun yang diambil kembali dari QSO «Belum selesai». Dari 50 MHz ke atas, tanpa lokator, arahnya tetap tidak diketahui. Pada kontes lewat Bulan rotator tidak pernah berputar sendiri: di sana ada **Bulan** di panel rotator. Dengan satu klik antena mengikuti Bulan, secara azimut dan, jika rotator punya, elevasi, bergeser tiap 2° (langkah dan elevasi minimum ada di opsi); jika Bulan rendah, ia menunggu sampai naik. STOP, atau perintah lain apa pun ke rotator, mematikan pelacakan. Tombol ini muncul pada kontes yang namanya mengandung EME atau MOON, seperti ARRL EME.

**Rentang putaran dan overlap.** Awal dan akhir rentang putaran secara bawaan dari 0 sampai 360°. Beberapa rotator berputar melewati satu putaran penuh, hingga 450° (mis. Yaesu G-450/G-800/G-1000 dengan GS-232, banyak SPID): dengan **Akhir rentang putaran** di atas 360 program mengambil **jalan terpendek** dari posisi saat ini. Jika antena di 400° (yaitu 40° di overlap) dan Anda meminta 30°, rotator pergi ke 390° alih-alih kembali 370°; dari 350° ke arah 10° lewat utara dan berhenti di 370°. Berlaku untuk GS-232, SPID, EasyComm, dan Hamlib (periksa apakah modelnya menerima lebih dari 359°). **Lewat utara (batas putaran di selatan)** adalah untuk rotator yang melewati utara; overlap-nya berada di selatan dan ditulis di **Overlap di selatan** (SPID, EasyComm, dan Hamlib; GS-232 tidak). Pemeriksaan terpandu menanyakan batas putaran, overlap, dan sektor untuk setiap rotator, dan memiliki **Uji: putar 10°**, yang hanya dimulai dengan klik. YA-ROT, PstRotator, dan server jarak jauh mengatur rentangnya sendiri.

### SO2R: perangkat OTRSP

YA-CONTEST mengendalikan sakelar SO2R dengan protokol **OTRSP** (Open Two Radio Switching Protocol dari K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI, dan sejenisnya. Diatur di **Impostazioni › Radio, keyer e audio › SO2R** (Pengaturan › Radio, keyer dan audio › SO2R).

| Kolom | Bawaan | Fungsinya |
|---|---|---|
| Dispositivo (Perangkat) | tidak ada | OTRSP |
| Porta COM del dispositivo (Port COM perangkat) | | port serial (juga virtual) sakelar |
| Velocità (Kecepatan) | 9600 | 9600 8N1 sesuai protokol |
| Cuffie (Headphone) | hanya radio yang difokus | mono (RX1/RX2), stereo dengan radio 1 di kiri (RX1S/RX2S), stereo terbalik (RX1R/RX2R) |
| Banda al dispositivo (Band ke perangkat) | mati | setiap pergantian band mengirim BAND1 dan AUX1 dengan kode BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), untuk keluaran bantu yang dipakai sebagai band decoder |

Yang dilakukan program:

- Saat mulai, program menanyakan nama dan firmware (**?NAME**, **?FW**) dan menampilkannya di bilah; beberapa perangkat tidak menjawab, dan perintah tetap dikirim. Lalu mengirim **TX1** dan pilihan headphone untuk radio yang difokus.
- **Sebelum setiap pancaran** program (CW, RTTY, suara, TUNE) program memindahkan fokus pancar ke radio yang memancar (TX1/TX2) dan menunggu 20 ms untuk relai. **Tidak pernah selama memancar**: perintah ditolak.
- Headphone mengikuti radio yang difokus, dengan cara yang dipilih. Jika perangkat tidak bisa stereo, atau stereo terbalik, dipakai yang bisa dilakukannya (aturan protokol).
- Jika perangkat meminta pancaran dihentikan (peristiwa **$AB**, misalnya karena Anda mengganti radio dari panelnya selama PTT), program menghentikannya.
- PTT dan CW bisa lewat jalur RTS (PTT) dan DTR (CW) dari port yang sama: pilih port itu untuk PTT (rts) dan untuk CW (dtr) di tab **Trasmissione** (Pemancaran).

**Prova manuale** (Uji manual): tombol **Prova manuale…** membuka panel dengan TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, keluaran AUX1, dan kueri «?» (ping), ?NAME, ?FW, ?TX, dan ?RX. Di bawahnya ada catatan lalu lintas di port. Memakai perangkat yang sudah aktif, atau membuka port yang dipilih di jendela.

> ⚠ Perhatian: Saat ini YA-CONTEST hanya mengendalikan **satu radio**: fokus selalu di radio 1, dan radio 2 hanya bisa dicoba dari panel manual. Untuk SO2R lengkap masih kurang radio kedua (CAT), baris isian kedua, tombol untuk menukar fokus dan stereo (seperti Ctrl+Alt di DXLog), dan CQ bergantian di kedua radio. Protokol diuji dengan perangkat simulasi, bukan dengan sakelar sungguhan.

## 11. Cluster dan spot

Di **Impostazioni › Rete…** (Pengaturan › Jaringan…), bagian **Cluster / RBN / skimmer**, pilih sebuah node dari daftar: 58 node publik dengan skimmer CW/RTTY (file `data/clusters.csv`), mula-mula server RBN, lalu node Italia, node Eropa, dan bagian dunia lainnya. Di samping nama tertera jenis skimmer. Atau pilih salah satu dari dua **alamat Anda sendiri** (host:port). Dengan **Connetti all'avvio** (Sambungkan saat mulai) program terhubung dengan callsign Anda; bawaannya mati. Jika cluster tidak mengirim apa-apa lagi selama 15 menit, program menyambung ulang sendiri dan memberitahukannya di bilah bawah.

| Kegiatan | Node yang disarankan |
|---|---|
| Kontes CW | node terdekat dengan skimmer CW |
| Kontes RTTY | `telnet.reversebeacon.net:7000`, atau cluster dengan RTTY diaktifkan (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Selama kontes, aliran RBN mencapai ratusan spot per menit: lebih baik node terdekat dengan filter di sisi server. Perintah filter ada di `docs/CLUSTER.md`.

### Bandmap

Panel **Bandmap e cluster** (Bandmap dan cluster) menampilkan spot band saat ini pada frekuensinya, tanpa batas jumlah (sebuah spot baru hilang ketika kedaluwarsa, bawaannya setelah 30 menit), di atas penggaris vertikal seperti di QARTest:

- **penggaris di kiri** dengan frekuensi; **klik pada penggaris**: radio pindah ke frekuensi itu (tooltip di bawah mouse menunjukkan ke mana);
- **garis oranye**: frekuensi radio; bandmap mengikutinya;
- **tanda «CQ»** dengan garis putus-putus (hanya HF): tempat Anda tadi memanggil; satu klik kembali ke sana dalam RUN, seperti Ctrl+Q;
- **tanda redup «belum dipanggil»**: stasiun yang ditulis di S&P dan ditinggalkan sebelum dipanggil (bab 5). Tidak dikirim ke cluster;
- **roda mouse**: menggulir band; **Ctrl + roda** atau tombol **+ / −** di judul: zoom (pilihan disimpan);
- label yang berdekatan tidak saling menimpa: turun satu baris, dengan garis kecil yang menunjuk ke frekuensi sebenarnya;
- pada semua tata letak otomatis bandmap adalah kolom pertama di kiri;
- **Ctrl+A**: menampilkan atau menyembunyikan bandmap (pada tata letak besar kolomnya tertutup dan log melebar);
- di **Impostazioni › Rete…** (Pengaturan › Jaringan…), bagian **Band map**: **urutan** (frekuensi naik atau turun dari atas ke bawah) dan **ruang kosong**: jika kotak dicentang, bagian band yang berjarak setidaknya 500 Hz (CW, RTTY, digital) atau 3,5 kHz (SSB, AM, FM) dari setiap spot diwarnai dengan warna yang dipilih (bawaan hijau transparan, #3338B000); kedua nilai diubah di sana. Dihitung hanya dari spot yang diterima: ruang tanpa spot belum tentu kosong di udara. Di VHF dan UHF yang tidak ikut adalah segmen beacon, bagian di luar band (146 MHz di 2 m) dan, di phone, bagian bawah untuk CW dan EME (di bawah 144,150). Dari 50 MHz ke atas, di phone, jaraknya bergantung pada kekuatan yang terlihat di spektrum: 3 kHz dari suara lemah, sampai 10 kHz dari yang sangat kuat. Jika CQ otomatis dimulai dekat frekuensi panggilan (mis. 144,300) muncul peringatan, tetapi CQ tetap dipancarkan. Di bagian yang sama Anda memilih **berapa lama spot bertahan**, dari 5 sampai 240 menit: satu durasi untuk yang ditulis orang (cluster dan chat) dan satu untuk yang otomatis (RBN dan skimmer), bawaannya 30 dan 30. Durasi yang sama berlaku untuk panadapter. Jika dengan RBN band map terlalu penuh, turunkan yang kedua;

- warna seperti di N1MM: hijau untuk yang bernilai setidaknya dua multiplier berbeda, merah untuk yang bernilai satu, biru muda untuk yang baru, abu-abu dicoret untuk dupe; abu-abu pudar (tidak dicoret) untuk stasiun yang menurut peraturan tidak boleh Anda hubungi (ARRL DX dari Italia: yang bukan W/VE). Stasiun itu tetap terlihat, dihitung sebagai frekuensi terpakai pada ruang kosong untuk CQ, dan dilewati oleh Ctrl+Atas/Bawah; status dihitung ulang dari log pada setiap perubahan, per band dan per mode; Pengali ditonjolkan: tanda panggilan di atas latar hijau atau merah penuh.
- **komentar spot ikut dihitung**: program membaca di dalamnya nilai pertukaran yang diperlukan kontes yang terbuka dan memakainya untuk menentukan apakah spot itu multiplier. Ia mengenali referensi IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokator («JN61FW»; dengan dua lokator dalam bentuk «IO91<ES>JN70» yang berlaku adalah yang kedua, milik stasiun yang di-spot), zona CQ («Z14», «zone 14», «CQZ 14») dan ITU («ITU 28»), kode-kode dari daftar kontes (provinsi, negara bagian AS, provinsi VE, seksi…) bila di komentar hanya ada satu atau ada kata kuncinya («PROV NA», «STATE IN», «DOK P03»). Kata umum yang mirip kode (IN, OR, ME, NA, TO…) hanya berlaku setelah kata kunci. Apa yang dikatakan sebuah spot tetap diketahui untuk stasiun itu walaupun kemudian datang spot tanpa komentar (mis. dari RBN); jika komentar tidak menyebut apa-apa, yang berlaku adalah log, call history, negara (IOTA), dan lokator yang diketahui;
- pada kontes IOTA di samping callsign ada referensi yang terbaca; jika multiplier sudah dikerjakan di mode spot tetapi belum di mode lain pada band yang sama, muncul **→SSB** (atau **→CW**), dan saat spot datang muncul pesan singkat di bawah («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Ini berlaku untuk semua kontes yang multiplier-nya dihitung per mode;
- spot dari band di luar kontes tidak masuk; spot dari mode di luar kontes tidak ditampilkan (mode adalah yang dinyatakan spot, jika tidak ditebak dari frekuensi);
- **satu tempat saja**: dari sebuah stasiun hanya spot terakhir yang dipertahankan per band dan mode; jika dua spot berjarak dalam 1 kHz, yang berlaku adalah frekuensi yang lebih teliti. Spot yang tidak pasti («mungkin …») tidak memiliki latar penuh milik multiplier;
- **klik** pada spot: QSY, callsign di kolom, dan pindah ke S&P, seperti N1MM. Radio juga mengambil **mode spot**, jika spot menyebutkannya, jika kontes hanya punya satu mode, atau jika frekuensinya berada di bagian band yang jelas (20 m: CW sampai 14070, SSB dari 14112; 144, 432, dan 1296 MHz: CW di bawah ,150, SSB dari sana ke atas), dan hanya jika kontes mengizinkannya; di bagian yang tidak pasti mode tidak berubah;
- **split dan RIT** mati saat Anda pindah ke sebuah spot, mengetik frekuensi, atau berganti band; saat VFO diputar keduanya tetap. Jika komentar menyebutkan di mana stasiun itu mendengarkan («UP 2», «DN 1», «QSX 14205»), spot menampilkannya, dan **klik kedua pada spot yang sama mengaktifkan split** di frekuensi itu. «UP» tanpa angka berarti 1 kHz di CW dan digital, 5 kHz di phone;
- **Ctrl+Up / Ctrl+Down**: spot sebelumnya atau berikutnya di band, melewati dupe, spot «mungkin …», dan yang disembunyikan filter;
- **klik kanan** pada spot: menghapusnya, atau **… è di…** (… berasal dari…) untuk memberi stasiun itu negara yang benar (bab 5);
- **selama memancar** (pesan CW, RTTY, atau suara, papan ketik CW, PTT tertutup, atau radio yang melaporkan sedang TX, juga dengan PTT mikrofon atau pedal) klik pada spot dan penggaris, Ctrl+Up/Down, klik pada label dan spektrum panadapter, serta QSY yang diminta modul VHF **tidak menggeser radio**: hanya muncul peringatan «In trasmissione: QSY bloccato» (Sedang memancar: QSY diblokir). Dengan begitu klik tak sengaja tidak mengubah frekuensi (dan band amplifier atau band decoder) saat RF keluar. Tur dengar dan putaran otomatis juga berhenti. Jika radio selalu terbaca sedang memancar, matikan **Trasmissione letta dalla radio** (Pemancaran dibaca dari radio) (bab 15).

**Filter.** Tombol **Filtri** (Filter) di judul band map membuka menu; pilihan diingat dari satu sesi ke sesi berikutnya dan berlaku juga untuk label panadapter (dan panadapter modul VHF) serta Ctrl+Up/Down:

- **Tampilkan yang sudah dihubungi di frekuensinya**: stasiun yang dihubungi dalam S&P tetap ada di band map di tempat Anda mengerjakannya, selama waktu yang dipilih di **Simpan yang sudah dihubungi selama** (bawaan 1 jam). Jika spot cluster menempatkannya di tempat lain, mereka langsung berpindah. QSO yang dibuat dalam Run tidak ditandai: di sana frekuensinya milik Anda;
- **Tandai suara yang terlihat di panadapter (SSB?)**: lihat panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Suara di tempat stasiun yang sudah dihubungi: abu-abu («mungkin…») dan dilewati dengan Ctrl+Up/Down): bawaannya aktif;
- **Buang spot FT8 dan FT4**: bawaan menyala, menghapus spot yang dikirim puluhan kali pada frekuensi yang sama oleh skimmer FT8 di beberapa cluster. Spot itu dikenali dari mode, komentar, atau frekuensinya. Tidak berlaku jika Anda sedang bekerja di FT8 atau FT4, atau dalam kontes khusus digital;
- **Nascondi i doppi** (Sembunyikan dupe);
- **Nascondi i già collegati (banda e modo)** (Sembunyikan yang sudah dikontak (band dan mode)): juga stasiun yang boleh dikontak ulang menurut peraturan;
- **Solo moltiplicatori** (Hanya multiplier);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Sembunyikan di atas 800 km (dari 50 MHz ke atas)): bawaannya mati; jumlah km diubah di **Impostazioni › Rete…** (Pengaturan › Jaringan…). Yang lokatornya tidak diketahui tetap terlihat, begitu pula yang menulis kepada Anda di chat atau punya sked dengan Anda;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Satu tempat saja per stasiun, band, dan mode; lewati spot «mungkin…»): bawaannya aktif;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Saat pindah ke sebuah spot, setel radio ke modenya (CW, SSB, RTTY)): bawaannya aktif;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Saat ganti stasiun, matikan split dan RIT, dan usulkan split untuk spot «UP»): bawaannya aktif;
- **Skimmer: anche chi è in QSO** (Skimmer: juga yang sedang QSO): apakah menampilkan juga stasiun yang didengar skimmer PC ini sedang menjawab stasiun lain, tanpa memanggil CQ. Dipilih terpisah **di HF** (bawaannya mati) dan **dari 50 MHz ke atas** (bawaannya aktif);
- **Punti minimi** (Poin minimum): hanya spot yang bernilai setidaknya sebanyak poin itu (stasiun yang tidak bisa dikontak menghilang);
- **sumber**: spot cluster, RBN dan skimmer cluster, skimmer di PC ini, chat ON4KST (hanya panadapter);
- **Mostra tutto** (Tampilkan semua) menghapus filter.
- **Beri tahu bila saya di-spot**: peringatan bila callsign Anda muncul di cluster saat Anda memanggil CQ, khususnya jika frekuensi atau callsign-nya salah. Bawaannya aktif. Jika peraturan kategori Anda melarang cluster, jangan gunakan.

Dengan filter aktif tombolnya tebal dan menunjukkan berapa spot yang disembunyikan, mis. «Filtri (12)». Stasiun abu-abu yang tidak bisa dikontak tetap terlihat sampai ada filter yang menghapusnya. Spot tersembunyi **tetap dihitung** sebagai frekuensi terisi dalam celah kosong untuk CQ: dupe yang disembunyikan tidak memunculkan celah kosong di tempat yang sebenarnya ada orang di udara.

Tanpa cluster, panel menampilkan «Cluster non collegato: Impostazioni › Rete.» (Cluster tidak terhubung: Pengaturan › Jaringan.).

**Mengirim spot.** Makro `{SPOT}` (bawaannya CW F10) mengirim `DX frequenza nominativo` untuk callsign di kolom. **Alt+F3** melakukan hal yang sama; jika kolom kosong, ia mengirim QSO terakhir yang dibuat di sini, dengan frekuensi **QSO itu**, jika belum lewat 10 menit. **Ctrl+Alt+F3** men-spot diri Anda sendiri: pada kontes yang diketahui program melarangnya, ia meminta konfirmasi dulu (**Manda lo stesso** (Tetap kirim) atau **Annulla (Esc)** (Batal (Esc))); pada yang lain, periksa sendiri peraturannya.

### Pembukaan band (dari spot)

**Tampilan › Pembukaan band (dari spot)…** menampilkan, untuk setiap band HF stasiun kerja ini dan setiap benua, berapa stasiun berbeda yang terdengar dari benua Anda dalam 10 menit terakhir serta perkembangan 3 jam terakhir. Dengan minimal 5 stasiun band disorot: band terbuka. Satu klik pada band memindahkan radio ke sana. Cluster harus terhubung, lebih baik dengan RBN.

### Di mana saya terdengar (RBN)

**Tampilan › Di mana saya terdengar (RBN)…** menampilkan skimmer mana yang mendengar CQ Anda: untuk setiap band stasiun kerja ini dan setiap benua, berapa jumlahnya dalam 15 menit terakhir, median kekuatan sinyal, dan perkembangan 3 jam terakhir. Di bawahnya ada daftar skimmer, dari yang terkuat. Berguna untuk memilih band dan antena, atau melihat apakah perlu pindah frekuensi. Skimmer hanya mendengar CW dan RTTY, dan diperlukan node cluster yang mengirim spot RBN.

## 12. Multi-operator

Beberapa salinan YA-CONTEST dalam jaringan berbagi log, dengan interlock pemancaran. Diatur di **Impostazioni › Rete…** (Pengaturan › Jaringan…), bagian **Multi-operatore (più PC in rete)** (Multi-operator (beberapa PC dalam jaringan)).

1. Semua stasiun kerja membuka kontes yang sama.
2. Di satu stasiun kerja: **Collega più postazioni** (Hubungkan beberapa stasiun kerja) aktif, **Questa postazione** (Stasiun kerja ini) = principale (utama).
3. Di stasiun kerja lain: secondaria (sekunder), dengan **Indirizzo della principale** (Alamat stasiun utama, mis. 192.168.1.10).
4. **Nome della postazione** (Nama stasiun kerja) berbeda di masing-masing (mis. RUN1, MULT; kosong = nama PC). Jika dua PC bernama sama, yang kedua ditolak dengan pesan yang meminta untuk menggantinya.
5. **Porta TCP** (Port TCP, bawaan 12070) yang sama. **Parola segreta** (Kata rahasia) dibuat sendiri oleh stasiun utama: di stasiun lain tidak perlu ditulis.
6. **Trasmettitore** (Pemancar): 1 (run) atau 2 (mult / TX2).

**Memasukkan sebuah PC.** Pada kali pertama, stasiun sekunder meminta bergabung: di bagian atas, di kedua PC, muncul kode 6 digit yang sama. Jika cocok, di stasiun utama tekan **Accetta** (Terima). PC itu menerima kata rahasia dan tetap tercatat di antara **PC di fiducia** (PC tepercaya) (**Impostazioni › Rete…** (Pengaturan › Jaringan…)): sesudah itu ia bergabung sendiri. Setelah **Rifiuta** (Tolak) PC itu tidak mendesak: **Chiedi di nuovo** (Minta lagi) mencoba lagi.

Jika sebuah PC tepercaya datang dengan kunci yang berbeda, jaringan berhenti dan bertanya: tekan **È lo stesso PC** (Ini PC yang sama) hanya jika Anda memasangnya ulang atau memasang versi yang lebih lama di sana. **Togli** (Hapus), di stasiun utama, mengeluarkan sebuah PC dan mengganti kata rahasia; yang lain menerima yang baru dengan sendirinya.

PC dengan versi yang lebih lama tidak bisa meminta bergabung: perbarui, atau salin kata rahasia ke sana secara manual (**Mostra** (Tampilkan) atau **Copia** (Salin) di stasiun utama). Perbarui semua PC bersamaan, jangan pernah saat kontes berlangsung.

QSO dan QTC dari setiap stasiun kerja masuk ke log yang lain; begitu pula edit dan penghapusan. Log yang sudah berisi dimulai dengan sinkronisasi pertama. Status koneksi tampil di bilah bawah. Di samping log ada file `.multiop.json` berisi status berbagi. Dalam kontes dengan nomor urut, nomornya **dipesan dari stasiun utama** saat Anda mengirim exchange (di phone saat Anda pindah dari callsign ke exchange): nomor itulah yang masuk ke log dan, selama jaringan berfungsi, dua operator tidak pernah mengirim nomor yang sama. Jika QSO gagal, nomor itu menjadi celah dalam urutan. Jika stasiun utama tidak menjawab, sebuah peringatan memberi tahu bahwa penghitung PC tersebut yang dipakai.

**Log berbeda.** Jika log sebuah stasiun sekunder memakai callsign lain (walaupun log itu kosong), atau berisi QSO yang terpaut lebih dari 3 jam dari QSO jaringan, tidak ada QSO yang dipertukarkan sampai Anda memilih: **Log nuovo vuoto** (Log baru kosong; terisi dengan QSO jaringan, yang sekarang tetap di arsip), **Unisci** (Gabungkan; kedua log menjadi satu, untuk semua), atau **Annulla** (Batal; stasiun kerja tetap terputus; **Collega** (Hubungkan), di strip atas, mencoba lagi). Log uji coba yang dibuat sesaat sebelum kontes bisa tampak sama: periksa sendiri.

**Jam PC.** Jika jam sebuah stasiun kerja dan jam stasiun utama berselisih lebih dari 2 detik, muncul peringatan. Jam tidak diubah: sinkronkan di sistem operasi.

**CLEARLOG dan penghapusan.** Dalam jaringan log hanya satu. **CLEARLOG** hanya bisa diberikan dari stasiun utama dan mengosongkan log semua stasiun kerja, setelah membuat salinannya (bab 16). QSO yang dihapus dengan Del juga hilang dari semuanya: jika QSO itu dibuat stasiun kerja lain, pertanyaannya menyebutkan yang mana.

### Stasiun kerja di jaringan dan pesan (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Tampilan › Stasiun kerja di jaringan dan pesan…) (**Alt+J** atau **Alt+I**, yang juga menutupnya) membuka jendela yang memperlihatkan apa yang dikerjakan setiap stasiun kerja: operator, band, frekuensi, mode, RUN atau S&P, jumlah QSO, QSO terakhir, dan band yang bisa dipakainya (kolom **Sue bande** (Band-nya)). Baris Anda disorot; titik kuning menandai yang sedang memancar. Jika stasiun kerja lain memilih band yang juga band Anda, sebuah strip di atas memberi tahu: **Va bene così** (Biarkan saja) menghilangkannya. Tidak ada yang diblokir.

- **Pesan.** Tulis di bagian bawah dan tekan **Enter**: kursor kembali ke callsign. **Alt+G** langsung membawa Anda ke tempat menulis. Di **A:** (Ke:) pilih **tutti** (semua) atau satu stasiun kerja saja, juga dengan klik pada barisnya. Tanda bintang menandai pesan yang ditulis hanya untuk Anda.
- **Passa nominativo** (Teruskan callsign) mengirim ke stasiun kerja yang dipilih callsign di kolom, frekuensi, dan modenya. Penerimanya mendapat tombol **Vai a …** (Pergi ke …) dan spot di band map-nya.
- Saat sebuah pesan datang, jendela muncul sendiri dan kursor tetap di callsign. Jika Anda menghilangkan centang **Compare da sola quando arriva un messaggio** (Muncul sendiri saat ada pesan datang), ketika jendela tertutup pesan terbaca di bilah bawah.

Pesan tetap ada selama program terbuka.

### Jika stasiun utama berhenti

Jika stasiun utama menjawab tetapi tidak menerima PC itu, strip menampilkan «Non collegato» (Tidak terhubung) dan alasannya: kata rahasia, jam, nama sudah dipakai, kontes berbeda. Dalam hal itu **Diventa principale** (Jadi utama) tidak muncul: nanti akan ada dua.

Setelah 5 detik tanpa jawaban, di stasiun sekunder muncul strip di atas «Jaringan putus sejak …». Setiap orang terus mencatat di PC-nya sendiri.

1. Di **satu PC saja** tekan **Diventa principale** (Jadi utama) dan konfirmasi: sejak itu PC itulah yang memberi nomor urut dan izin memancar.
2. Stasiun kerja lain di jaringan lokal yang sama tersambung ke sana dengan sendirinya dan QSO digabungkan, tanpa duplikat. Dengan VPN, atau jika firewall memblokir pengumuman (UDP, nomor yang sama dengan port TCP), ubah secara manual **Indirizzo della principale** (Alamat stasiun utama) di **Impostazioni › Rete…** (Pengaturan › Jaringan…).
3. Saat stasiun utama yang lama kembali, ia bertanya apa yang harus dilakukan: **Diventa secondaria** (Jadi sekunder) atau **Resta principale** (Tetap utama).

Nomor urut yang dikirim dua stasiun kerja saat jaringan putus dilaporkan (**Vedi** (Lihat) menampilkan daftarnya), tidak pernah diubah: lawan bicara sudah menyalin nomor itu. Strip jaringan putus dimatikan di **Impostazioni › Rete… › Rete caduta** (Pengaturan › Jaringan… › Jaringan putus).

### Aturan pemancaran

Dengan **Regole di trasmissione** (Aturan pemancaran) pada «Automatica (dal contest e dalla categoria)» (Otomatis (dari kontes dan kategori)), aturan berasal dari peraturan kontes yang terbuka dan dari kategori (bab 4):

| Kategori | Kontes | Aturan |
|---|---|---|
| single-op | semua | satu sinyal pada satu waktu; pergantian band hanya jika kategori membatasinya (mis. EUHFC: 10 pergantian band dan mode per jam) |
| MULTI-OP, LIMITED atau UNLIMITED | semua | satu sinyal per band |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dua sinyal di band berbeda, paling banyak 8 pergantian band per jam per pemancar |
| MULTI-OP, TWO | ARRL DX | seperti di atas, dengan 6 pergantian per jam |
| MULTI-OP, TWO | IARU HF | dua sinyal di band berbeda |
| MULTI-OP, ONE | CQ WW CW dan SSB, All Asian, ARI DX, Russian DX, SAC | run ditambah satu stasiun mult di band lain, hanya multiplier baru; 10 menit per band |
| MULTI-OP, ONE | CQ WW RTTY | run ditambah satu stasiun mult di band lain, hanya multiplier baru; paling banyak 8 pergantian band per jam per pemancar |
| MULTI-OP | WAE | run ditambah stasiun-stasiun mult di band lain, hanya multiplier baru; 10 menit per band hanya untuk run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | satu sinyal pada satu waktu, paling banyak 10 pergantian band per jam |
| MULTI-OP, ONE | IARU HF | satu sinyal pada satu waktu, 10 menit per band |
| MULTI-OP, ONE | WW Digi | satu sinyal pada satu waktu, paling banyak 8 pergantian band per jam |
| MULTI-OP, ONE | ARRL 10 m | satu sinyal pada satu waktu |

Kontes lain mengikuti definisinya masing-masing. Jendela menunjukkan aturan mana yang berlaku untuk kontes yang terbuka. Item lain dalam daftar memaksakan suatu peraturan.

Sebelum setiap pemancaran (makro, suara, TUNE, keyboard CW), stasiun kerja meminta izin; jika aturan tidak mengizinkan, pemancaran tidak dimulai dan bilah bawah menjelaskan alasannya. Stasiun mult hanya memancar jika callsign yang sedang dikerjakan adalah multiplier baru, bila aturan memintanya.

**TX VIETATO** (TX DILARANG). Bila aturan tidak mengizinkan Anda memancar, di atas log berkedip sebuah panel merah dengan tulisan kuning **TX VIETATO** (TX DILARANG), alasannya, dan berapa lama lagi: «20 m bebas pukul 18:32 · sisa 4:10», «pergantian habis: bebas pukul …», «stasiun mult: hanya multiplier baru», «ini band stasiun run», atau stasiun kerja mana yang sedang memancar. CW, RTTY, digital, pesan suara, dan TUNE diblokir, juga jika jaringan putus; **mikrofon tidak**: di phone Anda yang memutuskan. QSO yang dibuat saat aturan melarangnya tetap di log dan masuk ke daftar yang perlu ditinjau (bab 5). Panel dimatikan di **Impostazioni › Rete… › TX VIETATO** (Pengaturan › Jaringan… › TX DILARANG); pemblokirannya tetap.

**Satu operator, dua PC, dan dua radio.** Pesan sebuah QSO menghentikan CQ radio yang lain, termasuk yang otomatis; untuk melanjutkannya tekan F1. Jika radio yang lain sedang mengirim pesan sebuah QSO, pesan Anda menunggu dan dikirim sendiri begitu selesai, paling lama 30 detik; **Esc** membuangnya. Di sini sinyal radio yang lain tidak memunculkan **TX VIETATO** (TX DILARANG).

**Beberapa operator di band yang sama.** QSO lebih diutamakan daripada CQ. Jika stasiun kerja lain sedang QSO, CQ otomatis Anda berhenti, baris pemancaran menyebutkan siapa yang ditunggu («CQ: menunggu, POSTO2 sedang QSO dengan DL1ABC»), lalu berlanjut sendiri. QSO stasiun lain itu dianggap berjalan selama ada callsign di kolomnya, dan selama 45 detik sejak pemancaran terakhirnya. F1 yang ditekan manual, tanpa CQ otomatis, langsung dikirim. Dimatikan di **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Pengaturan › Jaringan… › CQ otomatis dan QSO stasiun lain).

**Siapa yang membuat QSO.** Tulis **RUN** atau **MULT** di kolom callsign untuk menyatakan apakah PC ini pemancar 1 atau 2. Dengan satu PC saja pun keduanya berlaku untuk QSO berikutnya, jika kategorinya punya dua sinyal. Nomornya masuk ke kolom terakhir Cabrillo dan dikoreksi di **Modifica QSO** (Edit QSO).

> ⚠ Perhatian: Aturan berasal dari definisi kontes dan peraturan berubah dari tahun ke tahun: periksalah sebelum kontes. Multi-operator hanya diuji dengan simulasi, bukan dengan dua PC sungguhan dalam jaringan: lakukan uji coba sebelum kontes.

### IAC dalam grup: beberapa operator, masing-masing dengan callsign sendiri

Di IAC setiap callsign hanya dipakai oleh pemiliknya. Sebuah grup bisa beroperasi dengan satu log saja, dari PC yang sama atau dari beberapa PC dalam jaringan: setiap operator punya dupe, bonus, poin, dan file EDI sendiri. Dengan callsign seksi (IQ) log tetap satu, dengan para operator di kolom operator.

**Para operator.** Di **Impostazioni › Operatori, ognuno col suo nominativo…** (Pengaturan › Operator, masing-masing dengan callsign sendiri…) tekan **Aggiungi un operatore** (Tambah operator) dan tulis callsign, lokator, watt, nama, e-mail, PClub (kode seksi ARI, 3 karakter) dan, bila perlu, subkategori. Lokator dan watt yang kosong sama dengan milik pemilik log. Di bagian atas ada aturan yang perlu diketahui sebelum mulai. Jika Anda mengoreksi sebuah callsign, termasuk callsign pemilik log, callsign itu berubah di QSO yang sudah dibuat dan di entri yang belum selesai, di sini dan di stasiun kerja lain yang terhubung; yang sedang beroperasi di sana dengan callsign itu mendapat callsign yang benar. Log baru dimulai oleh pemiliknya.

**Berganti operator.** Klik pada callsign di samping **Operatore:** (Operator:), di bawah kolom, lalu pilih siapa yang beroperasi sekarang; atau tulis **OPON** dan Enter. Sejak itu callsign, lokator, dan daya miliknyalah yang dipakai di pesan, QSO, dan skor. Di log, kolom **Operatore** (Operator) menyebutkan milik siapa setiap QSO. Saat log dibuka lagi, program melanjutkan dengan operator yang terakhir beroperasi.

**Beberapa PC dalam jaringan.** Setiap QSO tetap milik yang membuatnya. Tetapi **data operator tidak dikirim lewat jaringan**: callsign, lokator, dan lainnya harus ditulis di setiap PC. Yang dikirim hanya koreksi sebuah callsign, ke PC yang terhubung saat itu: di PC yang sedang terputus, koreksilah juga di sana. Jika datang QSO dari operator yang tidak ada di sana, di baris **Operatore** (Operator) muncul **⚠ NOMINATIVO: da completare** (⚠ CALLSIGN: perlu dilengkapi): klik, periksa callsign dan lokator, lalu **OK**. QSO-nya tidak dihitung untuk yang lain; selama lokatornya kosong, km dihitung dari lokator pemilik log. Jika di tempat callsign ada «?», tulis siapa yang membuat QSO itu.

**Copia dal log precedente** (Salin dari log sebelumnya). Menyiapkan sebuah daftar, **tidak mencatat QSO**: peraturan menghendaki setiap operator benar-benar membuat QSO-nya sendiri.

- Daftar menampilkan stasiun yang dihubungi operator sebelumnya, atau operator lain yang Anda pilih, di band itu dan dalam sesi itu.
- Satu klik pada sebuah stasiun, atau **Alt+D** untuk yang pertama, menaruh callsign dan lokator di kolom, untuk dikonfirmasi. Frekuensi tidak berubah dan tidak ada yang dipancarkan.
- Panggil stasiun itu dan buat QSO-nya: QSO masuk ke log dengan Enter, dengan laporan dan jamnya sendiri. Lalu stasiun itu hilang dari daftar.

**Satu EDI per operator dan per band.** **File › Prepara i log EDI per l'invio…** (File › Siapkan log EDI untuk dikirim…) menulis semuanya sekaligus; dengan **File di:** (File milik:) Anda memilih pemeriksaan milik siapa yang ditampilkan. Setiap orang mengirim miliknya sendiri. Subkategori (NEWBIE, PORTATILE) masuk ke catatan file. Jika Anda mengimpor file EDI, Cabrillo, atau ADIF milik operator yang tidak ada di log, ia masuk ke grup beserta QSO-nya; ringkasan sebelum impor memberitahukannya. Lalu periksa datanya di daftar operator.

**Apa yang keluar, dan dengan callsign mana.** Sebuah QSO hanya keluar dengan callsign yang membuatnya. Bila layanannya hanya memegang satu callsign, QSO lainnya tidak ikut dan sebuah pemberitahuan menyebutkan jumlahnya.

| Keluaran | QSO yang dikirim | Callsign |
|---|---|---|
| LoTW, dan QRZ dari jendela pengiriman | milik yang sedang beroperasi; untuk yang lain, ganti operator dan ulangi | yang sedang beroperasi, dengan Station Location dan kunci QRZ-nya sendiri |
| QRZ, saat Anda beroperasi | milik pemilik log | pemilik log |
| Club Log | milik satu operator saja | yang ditulis di **Nominativo del log** (Callsign log); jika kosong, pemilik log |
| QLog, ADIF, CSV, label QSL | semua | masing-masing miliknya |
| Jalur pengiriman UDP | semua; jika jalur punya **nominativo di stazione** (callsign stasiun), hanya QSO callsign itu | masing-masing miliknya |
| Cabrillo dan ringkasan | milik yang sedang beroperasi | yang sedang beroperasi |
| EDI | semua, satu file per operator dan per band | masing-masing miliknya |
| Skor online | skor yang sedang beroperasi | yang sedang beroperasi |
| Salinan ke log stasiun | milik callsign log tersebut | callsign log stasiun |

> ℹ Catatan: Peringatan muncul jika callsign Anda memuat /QRP, /P, atau /M, atau jika dalam grup Anda memakai CW atau digital: peraturan melarangnya, program tidak memblokir. Jangan pernah dua operator memancar bersamaan. Baris **Operatore** (Operator) dimatikan dengan **Operatori in gruppo** (Operator dalam grup) (bab 15).

## 13. Jaringan: Club Log, QRZ, QLog, skor online, WSJT-X

Semuanya di **Impostazioni › Rete…** (Pengaturan › Jaringan…); dengan OK koneksi dimulai ulang.

### Program lain (UDP)

**Messaggi UDP come N1MM** (Pesan UDP seperti N1MM) (ke 127.0.0.1:12060): RadioInfo dan spot, untuk program seperti HamContestMap, rotator, statistik, dan **band decoder jaringan**. QSO dikirim melalui jalur pengiriman. Beberapa tujuan dipisahkan dengan spasi, mis. `127.0.0.1:12060 192.168.1.255:12060` (yang kedua adalah broadcast jaringan rumah).

**RadioInfo** dikirim **segera** pada setiap perubahan band, mode, pemancaran (awal dan akhir TX), split atau frekuensi TX, Run/S&P, dan saat frekuensi bergeser lebih dari ambang **RadioInfo subito oltre (Hz)** (RadioInfo segera di atas (Hz); bawaan 1000 Hz; pergeseran kecil dijumlahkan). Perubahan rapat, seperti VFO yang diputar cepat, dikumpulkan: paling banyak 5 paket per detik, dan keadaan terakhir selalu dikirim. Tanpa perubahan tetap dikirim setiap 10 detik, seperti N1MM. Paket berisi kolom dari dokumentasi N1MM: `Freq` dan `TXFreq` dalam **puluhan Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` dan `FocusRadioNr` (saat ini 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (operator yang bertugas), `FunctionKeyCaption` (tombol F terakhir yang dipakai), `RadioName`, dan `IsConnected` (radio tersambung lewat CAT).

**Band decoder jaringan.** Band decoder yang membaca RadioInfo N1MM, seperti **StationLink 8** dan **GhostBD** dari HRS (Ham Radio Server), memindahkan antena dan filter berdasarkan `Freq` dan `RadioNr`: tambahkan ke tujuan alamat band decoder (atau broadcast jaringan) dengan port yang didengarkannya, biasanya 12060. Di StationLink skalanya «Hz per unit = 10». Dengan pengiriman segera, band decoder berpindah sesaat setelah pergantian band, bukan sampai 10 detik kemudian.

**Vie d'invio dei QSO** (Jalur pengiriman QSO): setiap QSO yang dicatat dikirim lewat semua jalur yang aktif, sebanyak yang Anda mau, masing-masing dengan format, alamat, dan port sendiri (beberapa tujuan dengan «;»):

| Format | Untuk | Catatan |
|---|---|---|
| N1MM (XML) | HamConnect dari HamAward (127.0.0.1:12060), N1MM dan program yang membacanya | juga koreksi dan penghapusan QSO |
| WSJT-X ADIF | log stasiun yang menerima QSO dari WSJT-X (mis. Log4OM di 2237), instance log lainnya | seperti pesan «Logged ADIF» dari WSJT-X |
| ADIF | log yang menerima QSO dalam ADIF lewat UDP | teks ADIF murni |

**nominativo di stazione** (callsign stasiun) dari sebuah jalur menggantikan callsign Anda di jalur itu: berguna untuk Award di HamAward, yang menginginkan callsign stasiun khusus. Sebaliknya, dalam grup di IAC jalur itu hanya mengirim QSO callsign tersebut (bab 12). Bawaannya ada dua jalur: HamConnect/N1MM dan log stasiun di 2237 (nonaktif).

> ⚠ Perhatian: Jangan kirim jalur ke port yang sama tempat YA-CONTEST menerima dari WSJT-X: dua program di mesin yang sama tidak bisa mendengarkan port yang sama (kecuali dengan multicast). QSO milik YA-CONTEST sendiri yang kembali tetap diabaikan.

**WSJT-X / JTDX / MSHV / NBMODES** (bawaan mati, port 2237): hasil dekode tampil di Teks diterima, QSO yang dicatat WSJT-X masuk sendiri ke log («Registrato da …» = Dicatat oleh …), dengan lokator hasil dekode jika exchange tidak memuatnya; QSO yang sama yang datang dua kali dibuang. Mode mengikuti WSJT-X hanya jika radio di DATA atau jika tidak ada CAT; di CW, SSB, dan FM tetap memakai mode radio. Pada kontes tanpa phone, mode juga mengikuti WSJT-X di SSB. Tanpa CAT, band ditentukan WSJT-X: 28,074 MHz adalah 10 meter, atau 144 MHz jika di **Tabella per banda…** (Tabel per band…) ada transverter itu dan kontesnya hanya VHF. Jika kontes tidak mengizinkan mode itu, QSO tidak masuk ke log: ia tetap di log WSJT-X, dan sebuah pesan memberi tahu. Jika port sudah dipakai program lain (JTAlert, GridTracker, logger lain) gunakan **Indirizzo multicast** (Alamat multicast) 224.0.0.1, yang sama juga di WSJT-X (Settings › Reporting › UDP Server): dengan begitu semua bisa menerima. Hanya program yang berjalan di PC ini yang dihitung; jika WSJT-X Anda ada di komputer lain, aktifkan **Da un altro PC** (Dari PC lain).

### Skor online

Skor online menerbitkan skor yang Anda nyatakan di papan skor waktu nyata selama kontes berlangsung. **Bawaannya mati**: YA-CONTEST tidak mengirim apa pun sampai Anda menyalakannya.

**Cara menyalakan.** Dengan dua cara, sesuai pilihan:

- untuk satu kontes saja: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Pengaturan › Data dan kategori kontes ini… › Kirim skor), atau **Impostazioni › Rete… › Questo contest** (Pengaturan › Jaringan… › Kontes ini);
- untuk semua kontes: **Impostazioni › Rete… › Tutti i contest** (Pengaturan › Jaringan… › Semua kontes).

Kontes baru selalu dimulai dalam keadaan mati, kecuali Anda telah memilih **Tutti i contest** (Semua kontes).

**Apa yang dikirim dan ke mana.** Setiap **n menit** (bawaan 5, dari 2 sampai 60) dikirim pesan XML `<dynamicresults>`, format yang sama dengan N1MM, Win-Test, DXLog, dan QARTest. Isinya:

- callsign, operator (hanya callsign-nya) dan klub;
- kategori kontes: operator, bantuan (ASSISTED atau NON-ASSISTED), band, daya, mode, pemancar, stasiun, waktu dan overlay;
- zona CQ dan ITU, seksi atau provinsi, prefiks DXCC dan lokator;
- untuk setiap band QSO, poin dan multiplier; lalu total dan skor.

Log tidak dikirim: tidak ada callsign yang dihubungi, tidak ada e-mail, tidak ada alamat. Pilih servernya:

| Server | Cara pengiriman | Akun |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST ke `https://contestonlinescore.com/post/`, XML dalam UTF-8, autentikasi HTTP Basic | Profil gratis di contestonlinescore.com/profile: **Nominativo COSB** (Callsign COSB) dan **Password COSB** (Kata sandi COSB). Callsign utama juga mengautentikasi callsign lain di profil. |
| **contestscope.com** (ContestScope) | Tidak ada pengiriman terpisah: ContestScope menampilkan skor yang masuk ke COSB | Mencentangnya menyalakan COSB. Akun ContestScope hanya diperlukan untuk tampilan pribadi (MY RACE, Cockpit). |
| **contest.run** (Live Score dari R4WW) | POST ke `http://contest.run`, XML yang sama | Opsional. Tanpa **utente** (pengguna) dan **password** (kata sandi) pengiriman bersifat anonim dan selama lomba callsign tampil sebagian tersembunyi. Dengan pengguna terdaftar (gratis, harus sama dengan callsign kontes) skor terlindungi. Alamat yang didokumentasikan tidak terenkripsi. |
| **Altri server** (Server lain) | Satu per baris, XML yang sama (mis. `https://hamscore.com/postxml/`), dengan **Utente** (Pengguna) dan **Password** (Kata sandi) bersama | Tergantung servernya. |

Beberapa kontes memiliki nama berbeda dari satu server ke server lain, dan YA-CONTEST menyesuaikannya sendiri. Misalnya Kontes Seksi ARI menjadi ARI-SEZIONI. IARU R1 VHF menjadi VHF-REG-1 di COSB dan REG1-50, REG1-145, atau REG1-432-UP di contest.run, sesuai band kategorinya.

**Kesalahan dan percobaan ulang.** Bilah hanya menampilkan peringatan saat hasilnya berubah. Peringatannya dalam bahasa Italia: callsign atau kata sandi tidak diterima, kontes ditutup atau tidak dikenali, kategori ditolak, server tidak dapat dijangkau. Tanpa jaringan, atau bila server sedang tidak berfungsi, pengiriman dicoba lagi setelah 1, 2, 4… menit, tidak pernah lebih sering dari interval yang dipilih. Kesalahan yang tidak hilang sendiri, seperti kata sandi salah atau kontes yang ditutup, baru dicoba lagi pada interval berikutnya. Hanya skor terakhir yang berlaku: skor antara yang tidak terkirim dibuang. **Ultimo invio** (Pengiriman terakhir) menampilkan hasilnya dan **Invia ora** (Kirim sekarang) langsung mengirim, dengan pengaturan yang sudah disimpan.

**Kapan dikirim.** Skor dikirim sendiri selama kontes dan sampai 6 jam setelah berakhir. Jika Anda membuka log lagi lebih lama dari itu untuk mengoreksinya, tidak ada yang dikirim lagi; **Invia ora** (Kirim sekarang) tetap mengirimnya, satu kali. Jika program tidak mengetahui tanggal kontes, skor selalu dikirim.

> ℹ Catatan: Dibandingkan versi sebelumnya, pengiriman beralih ke format yang didokumentasikan contestonlinescore.com: XML mentah dengan callsign dan kata sandi. Dulu yang dikirim adalah field formulir tanpa autentikasi. Jika Anda dulu menyalakan **Invia il punteggio** (Kirim skor), pilihan itu tetap dan berlaku untuk semua kontes. Pada awal pertama sebuah peringatan mengingatkan untuk mengisi callsign dan kata sandi COSB. Jika dulu mati, tetap mati.

> ⚠ Perhatian: Beberapa peraturan membatasi apa yang boleh dilihat stasiun NON-ASSISTED selama lomba. ContestScope, misalnya, menyembunyikan rincian band sesuai kategori yang dinyatakan. Periksa peraturan kontesnya.

### Cadangan

**Cartella di copia (anche cloud)** (Folder salinan (juga cloud)): misalnya folder OneDrive atau Dropbox, atau flash disk. Tulis foldernya atau pilih dengan **Sfoglia…** (Telusuri…). Log disalin setiap 10 QSO dan setiap 10 menit ke file baru, `… .copia-data-ora.yalog`; yang disimpan 5 salinan terakhir dari setiap log.

Jika folder itu belum ada, saat Anda membuka kontes baru sebuah strip kuning di atas mengusulkannya: **Scegli la cartella…** (Pilih folder…), **Non chiedermelo più** (Jangan tanyakan lagi), atau **Chiudi** (Tutup) (kotak **Senza cartella** (Tanpa folder)). Jika penyalinan tidak lagi berhasil, misalnya karena flash disk terlepas, strip memberi tahu beserta alasannya sampai berjalan lagi; log yang terbuka tidak disentuh.

### Club Log

Dengan **Invia i QSO a Club Log** (Kirim QSO ke Club Log), setiap QSO yang baru dicatat dikirim ke clublog.org pada kontes **DXpedition**; dengan **Anche nei contest** (Juga di kontes) pada semua kontes. Tanpa jaringan, QSO tetap di antrean dan dikirim saat jaringan kembali. Jika Club Log menolak sebuah QSO, bilah bawah menyebutkan yang mana dan alasannya, dan yang lain tetap dikirim. Diperlukan **E-mail**, **Password** (sebaiknya «Application Password» Club Log), **Nominativo del log** (Callsign log; kosong = callsign kontes yang terbuka), dan **Chiave API** (Kunci API), yang diberikan Club Log atas permintaan ke helpdesk-nya.

**File › Invia tutto il log a Club Log** (File › Kirim seluruh log ke Club Log) mengirim seluruh log dalam satu file: untuk pengiriman pertama atau setelah lama tanpa jaringan. Dalam grup di IAC hanya QSO satu callsign yang dikirim (bab 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Cari callsign di QRZ): setelah jeda singkat saat mengetik, di bawah kolom muncul nama, kota, lokator, QSL manager, dan LoTW. Data lengkap dengan langganan XML QRZ; tanpanya, hanya sebagian. **Invia i QSO al logbook QRZ** (Kirim QSO ke logbook QRZ; DXpedition, atau juga di kontes) dengan **Chiave API del logbook** (Kunci API logbook), yang disalin dari pengaturan logbook di qrz.com. Dalam grup di IAC hanya QSO pemilik log yang terkirim sendiri (bab 12).

> ℹ Catatan: Pada kontes yang melarang basis data callsign (WRTC), partial check hanya memakai callsign yang sudah dikerjakan, sedangkan N+1 dan QRZ dimatikan.

**LoTW dan QRZ setelah kontes selesai.** **File › Invia i QSO a LoTW e QRZ…** (File › Kirim QSO ke LoTW dan QRZ…) mengirim ke kedua platform QSO dari log yang terbuka yang belum Anda kirim. Berlaku untuk setiap kontes dan untuk log stasiun. Centang tujuan pengiriman lalu tekan **Invia** (Kirim); di bawah setiap pilihan muncul hasilnya, dan di log tercatat apa yang sudah terkirim. Dalam grup di IAC hanya QSO operator yang sedang bertugas yang dikirim (bab 12).

- **LoTW** dikirim lewat **TQSL** dari ARRL, yang harus sudah terpasang dengan sertifikat Anda. Pilih **Station Location** (harus milik callsign yang dipakai di log). Kata sandi sertifikat, jika ada, diminta oleh TQSL.
- **QRZ.com** memerlukan **Chiave API del logbook** (Kunci API logbook), yang ada di pengaturan logbook di qrz.com. QSO dikirim satu per satu, sekitar dua per detik: 1000 QSO butuh sekitar sepuluh menit. **Ferma** (Hentikan) menghentikannya; lain kali dilanjutkan dari tempat terakhir.

Dupe dan QSO «Non contare» (Jangan dihitung) tidak dikirim. QSO yang diperbaiki setelah dikirim kembali menjadi QSO yang harus dikirim. **Invia di nuovo anche i QSO già inviati** (Kirim lagi juga QSO yang sudah dikirim) memulai lagi dari awal: QRZ dan LoTW mengenali duplikat.

### QLog

[QLog](https://github.com/foldynl/QLog) adalah logbook stasiun karya OK1MLG. Dengan **Invia i QSO a QLog** (Kirim QSO ke QLog; Impostazioni › Rete › QLog) setiap QSO yang dicatat juga masuk ke log QLog, di semua kontes (dupe tidak). **File › Invia tutto il log a QLog** (File › Kirim seluruh log ke QLog) mengirim seluruh log dan melewati QSO yang sudah ada di QLog (callsign, band, mode, dan menit yang sama): bisa diulang tanpa membuat duplikat. Ada dua **Metodi** (Metode):

- **Database (qlog.db)** (Basis data): YA-CONTEST menulis langsung ke berkas QLog. **File qlog.db** (Berkas qlog.db) kosong = berkas bawaan: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Telusuri…) untuk berkas lain. Sebelum menulis, YA-CONTEST memeriksa versi skema log (diuji sampai 45) dan kolom yang diperlukan: jika tidak dikenali, tidak menulis dan memberi tahu. Dengan **Copia di sicurezza** (Salinan cadangan) aktif, sebelum penulisan pertama di setiap sesi qlog.db disalin di samping aslinya (`qlog.db.yacontest-data-ora.bak`, disimpan 5 terakhir). **Prova** (Uji) membuka berkas hanya-baca dan menampilkan skemanya.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST mengirim setiap QSO seperti WSJT-X ke **Indirizzo UDP di QLog** (Alamat UDP QLog; bawaan 127.0.0.1:2237; di QLog: Pengaturan › WSJT-X). Ini metode paling aman saat QLog terbuka: QLog mencatat QSO sendiri, dengan profil stasiunnya. Jika YA-CONTEST juga menerima dari WSJT-X di 2237, ubah salah satu dari kedua port.

Yang dikirim: callsign, tanggal dan jam, frekuensi, band, mode dan submode, laporan, pertukaran yang dikirim dan diterima (STX/SRX dan STX_STRING/SRX_STRING), lokator dan jarak jika ada, CONTEST_ID (nama Cabrillo kontes), operator, callsign dan lokator stasiun, negara DXCC, benua, zona CQ dan ITU (dari cty.dat), daya, komentar. Kolom ADIF yang tidak punya kolom di QLog (seperti pertukaran lengkap YA-CONTEST) masuk ke kolom «fields» QLog dan muncul lagi di ekspor ADIF-nya.

> ⚠ Perhatian: Dengan metode Database dan QLog terbuka, QSO langsung ada di berkas, tetapi tabel log QLog tidak diperbarui sendiri: QLog membaca ulang tabel saat Anda mengganti filter atau mencari, saat mencatat QSO di QLog, atau saat dimulai ulang. YA-CONTEST hanya menulis baris baru dan tidak pernah menyentuh baris QLog: **koreksi dan penghapusan di YA-CONTEST tidak sampai ke QLog** (dengan metode mana pun); harus diulang di QLog.

## 14. Ekspor dan pengiriman log

Menu **File › Esporta** (File › Ekspor):

| Item | File |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = tanggal QSO pertama), Cabrillo 3 dengan header dan kategori kontes, skor yang diklaim, dan QTC. Yang terbuka adalah jendela **Prepara il Cabrillo per l'invio** (Siapkan Cabrillo untuk dikirim) yang sama |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | satu file per band (REG1TEST), tidak pernah band berbeda dalam file yang sama: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, di folder yang Anda pilih; jika peraturan meminta nama tersendiri, nama itulah yang dipakai (Romagna: `NOMINATIVO_432F.edi`); mode setiap QSO dalam SSB/CW diturunkan dari kedua laporan (2 digit = phone, 3 digit = CW): 1 SSB, 2 CW, 3 dikirim SSB dan diterima CW, 4 dikirim CW dan diterima SSB. Untuk QSO campuran cukup perbaiki laporan yang diterima. Laporan yang berakhiran s, a, atau m (59s, 55a) tetap seperti yang Anda tulis dan tidak mengubah mode |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Label QSL, CSV untuk dicetak) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Ringkasan skor) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, poin, dan multiplier per band, dupe, QTC, ODX, skor |

Kekhususan Cabrillo, sesuai peraturan:

- LOCATION: negara bagian atau seksi untuk AS dan Kanada, «DX» untuk lainnya; untuk ARI Sezioni dan 40/80 kode ASC (atau NM);
- RST dalam exchange hanya jika kontes mengaturnya;
- nomor urut diterima 3 digit («7» → «007»);
- referensi IOTA dalam bentuk dengan tanda hubung (EU-031) pada kontes dengan kolom IOTA;
- kolom pemancar untuk WRTC, untuk multi-two, dan untuk multi-single yang mengizinkan stasiun mult;
- CQ WW RTTY: «DX» untuk stasiun di luar AS dan Kanada; IOTA: CATEGORY-DXPEDITION.

**Impor.** **File › Importa › Log Cabrillo, ADIF o EDI…** (File › Impor › Log Cabrillo, ADIF, atau EDI…) lebih dulu menampilkan ringkasan semua file yang dipilih: callsign, tanggal, QSO baru dan yang sudah ada di log, serta peringatan (kontes lain, callsign lain, di luar jam kontes). Dengan **Importa** (Impor) program membuat salinan log di samping aslinya lalu menambahkan QSO, melewati yang sudah ada (callsign, band, mode, dan menit yang sama; jika di file ada dua pada menit yang sama dan di log hanya satu, yang satunya tetap masuk). Dalam kontes WAE, dari Cabrillo (termasuk yang dari N1MM) ikut masuk juga **QTC**, baik yang diterima maupun yang dikirim, tanpa menggandakan yang sudah ada. **File › Importa › Definizione di contest N1MM (.udc)…** (File › Impor › Definisi kontes N1MM (.udc)…) menambahkan sebuah kontes (disimpan di `contest` di profil): periksa poin dan multiplier, karena UDC tidak menjelaskan semuanya. **Modifica › Annulla ultima modifica al log** (Edit › Batalkan perubahan terakhir pada log) menghapus semuanya sekaligus, termasuk QTC, juga di stasiun kerja lain.

**Mengimpor file EDI.** Dalam ringkasan, sebuah QSO dianggap sudah ada di log jika stasiun dan band-nya sama dalam 10 menit (bila mode diperhitungkan untuk dupe, CW dan phone adalah dua QSO). Baris `ERROR` tidak ikut.

Pengiriman log ke penyelenggara dilakukan lewat situsnya atau lewat e-mail, dengan file Cabrillo (atau EDI) yang diekspor.

### Menyiapkan Cabrillo untuk dikirim

**File › Prepara il Cabrillo per l'invio…** (File › Siapkan Cabrillo untuk dikirim…) memeriksa ulang log dan menyiapkan file, dalam satu jendela saja:

- **kategori** yang dipilih dan kategori lain yang mungkin, dengan QSO, poin, multiplier, dan skor masing-masing serta berapa QSO yang tidak akan ikut; **Passa a questa** (Pindah ke sini) menggantinya;
- **skor yang diklaim**: skor kategori Anda, bukan seluruh log (jika misalnya Anda di 20 m, yang dihitung hanya 20 m);
- **ke mana log dikirim** dan tenggatnya, dihitung dari peraturan: periksalah di situs kontes;
- **temuan**: data yang kurang (nama, e-mail, operator), exchange yang tidak lengkap, zona 00, QSO di luar waktu, band atau mode yang tidak termasuk dalam kontes, dan apa yang ditemukan pemeriksaan peraturan. Klik ganda pada baris: perbaiki QSO.

**Salva il Cabrillo…** (Simpan Cabrillo…) menulis file; file tetap bisa disimpan walaupun masih ada temuan. **Ricontrolla** (Periksa lagi) mengulang penghitungan. **Log inviato** (Log dikirim) menandai di log bahwa Anda sudah mengirimnya, dan dihilangkan dengan menekannya lagi; tombol ini juga ada di jendela log EDI.

**File › Quale categoria?…** (File › Kategori yang mana?…) hanya menampilkan perbandingan antar kategori, juga selama kontes. Pemeriksaan dimatikan di sana atau di **Dati e categoria** (Data dan kategori): dalam hal itu skor yang diklaim adalah skor seluruh log.

**Log yang belum dikirim.** Saat mulai, sebuah jendela mengingatkan log kontes yang sudah selesai dan belum ditandai terkirim, beserta tenggat dan waktu yang tersisa (sampai 7 hari sesudahnya): **Apri il log** (Buka log), **Log inviato** (Log dikirim), atau **Ricordamelo la prossima volta** (Ingatkan saya lain kali). Dimatikan di jendela yang sama atau di **Dati e categoria** (Data dan kategori).

### Menyiapkan log EDI untuk dikirim

**File › Prepara i log EDI per l'invio…** (File › Siapkan log EDI untuk dikirim…) langsung menulis satu file EDI untuk setiap band yang dikerjakan di `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (pada versi portabel di `profilo/EDI`; dengan **Cambia cartella…** (Ganti folder…) Anda memilih folder lain), ditambah laporan `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, dan memeriksanya seperti yang dilakukan robot pemeriksa (robot IARU/ARI, VHFcc, laporan UBN). Di atas ringkasan per band: QSO, dupe, poin, skor, ODX, seksi, dan kategori. Di bawahnya temuan, band demi band dan kesalahan lebih dulu: lokator yang hilang, tidak valid, atau 4 karakter; lokator yang berbeda dari yang ada di basis data (call history, MasterVHF, CALL3, vhf.csv: keduanya ditampilkan) atau dari yang diberikan stasiun yang sama di band lain; lokator sama dengan milik Anda; frekuensi di luar band file; dupe yang tidak ditandai; QSO di luar tanggal atau lebih lama dari durasi kontes; RST dan nomor urut yang hilang, bukan angka, berulang, atau berlubang; kode mode yang tidak cocok dengan RST; callsign tidak valid; header tidak lengkap (PCall, PWWLo, PSect, PBand, RName, e-mail di RHBBS, operator untuk multi-operator, TName); poin, total, dan ODX dihitung ulang; jarak yang tidak biasa di gelombang mikro. Di Eropa lokator tidak diubah selama kontes: QSO yang dikirim dengan lokator lain, atau file band berbeda dengan PWWLo berbeda, adalah kesalahan. Klik pada temuan memilih QSO di log (klik ganda di log untuk memperbaikinya); lalu **Ricontrolla e riscrivi** (Periksa ulang dan tulis ulang). Jika seksi peraturan belum dipilih, jendela memberitahukannya dan **Dati e categoria…** (Data dan kategori…) memungkinkan Anda memilihnya. **Apri cartella** (Buka folder) menampilkan file yang siap diunggah ke situs kontes. Jika Anda mengubah sebuah file EDI secara manual, program tidak menulisnya ulang sendiri: ia menanyakan **Tieni il mio** (Pertahankan milik saya) atau **Riscrivi** (Tulis ulang). File yang dipertahankan dibiarkan apa adanya walaupun nanti Anda mengoreksi log; **Ricontrolla e riscrivi** (Periksa ulang dan tulis ulang) bertanya lagi.

**Ke mana dikirim.** Di bagian atas ada alamat tujuan pengiriman log, tenggat, dan catatan dari peraturan, dengan **Apri** (Buka) untuk menuju situs atau program e-mail. Program tidak mengirim apa pun sendiri. Jika band-band punya tenggat pada hari yang berbeda, kolom **Entro il** (Paling lambat), di samping setiap band, menyebutkan tanggalnya; di bagian atas dan di pengingat saat mulai tercantum yang paling dekat. Dalam grup di IAC ada satu file untuk setiap operator dan setiap band (bab 12).

**Seksi dan data stasiun.** Seksi dipilih per band di tabel. **Stazione per banda…** (Stasiun per band…) menyimpan daya, antena, tinggi, dan radio setiap band, dan berlaku untuk semua kontes; kotak yang kosong memakai data tunggal stasiun. Jika operator yang tertulis di file bukan yang membuat QSO, sebuah baris memberi tahu dan **Usa chi ha fatto i QSO** (Pakai yang membuat QSO) membereskannya; **Elenco della stazione** (Daftar stasiun) kembali ke daftar sebelumnya. Pilihan yang dibuat per band hanya berlaku untuk log itu; jika Anda mengubah seksi atau operator di **Dati e categoria** (Data dan kategori), yang baru berlaku di semua band.

**QSO bernilai 0 poin.** QSO «Jangan dihitung» keluar sebagai baris `ERROR`. Yang dibuat setelah kontes berakhir, melewati 6 jam kategori, tanpa lokator, atau dengan lokator 4 karakter padahal diperlukan 6, tetap di file dengan 0 poin, di luar total.

Pemeriksaan juga menandai: callsign yang belum pernah terlihat dan hampir sama dengan callsign yang dikenal dari lokator yang sama, lokator yang berbeda dari lokator biasa suatu stasiun, callsign lebih dari 14 karakter, baris lebih dari 75 karakter, huruf beraksen, dan entri header yang berulang atau tidak berurutan.

### Statistik dan verifikasi log

**File › Statistik dan verifikasi log…** membuat halaman web untuk dipublikasikan: skor, QSO per jam dan per band, benua, multiplier, negara, dan peta yang bisa diperbesar dengan negara DXCC, call area, kotak grid, dan grup IOTA. Pada kontes dengan lokator ada juga jarak dan QSO terjauh. Halaman bisa dibuka tanpa Internet dan dapat disalin apa adanya ke ruang web mana pun.

**Kontes yang sedang dibuka**: halaman log Anda.

**Folder berisi log**: log Cabrillo, EDI, atau `.yalog` dari beberapa stasiun, misalnya yang diterima penyelenggara lomba. Program mengenali kontes, menghitung ulang skor, dan mencari setiap QSO di log lawan bicara. Hasilnya:

| Hasil | Arti |
|---|---|
| dikonfirmasi | kedua log cocok |
| tidak dapat diverifikasi | stasiun lawan tidak mengirim log: QSO sah |
| callsign salah | QSO ada di log stasiun dengan callsign yang hampir sama: dibatalkan |
| exchange salah | exchange yang ditulis bukan yang dikirim: dibatalkan |
| tidak ada di log lawan | stasiun lawan mengirim log, tetapi QSO tidak ada: dibatalkan |
| band berbeda | kedua stasiun menuliskannya di band berbeda: dibatalkan |
| waktu berbeda | kedua waktu terlalu jauh: QSO sah, dengan peringatan |
| tidak diizinkan | di luar waktu, band tidak termasuk, atau tidak diizinkan peraturan: dibatalkan |

Selisih waktu yang diizinkan dan penalti dipilih di jendela. RST tidak dibandingkan. Baris QTC WAE tidak dicocokkan. Peringkat adalah perhitungan program, bukan hasil resmi kontes.

**Perbandingan 2–4 log dari kontes yang sama**: sebuah halaman berisi skor dan QSO jam demi jam, QSO dan multiplier per band, jeda, serta stasiun yang hanya dikerjakan satu pihak. Untuk setiap stasiun didaftar multiplier yang terlewat, dengan waktu dan callsign yang mengerjakannya. Bisa juga dengan log Anda sendiri dari tahun yang berbeda. Halaman memuat QSO dari semua log yang dibandingkan: publikasikan hanya bila pembuatnya setuju.

Di bawah peta setiap stasiun, **Putar ulang kontes** menampilkan kontak sesuai urutan terjadinya; dengan penggeser Anda bisa menuju jam tertentu.

Pada kontes CW, pemeriksaan log juga mendaftar karakter yang paling sering salah disalin, misalnya 5 ditulis H: milik masing-masing ada di laporan pribadinya, milik semua ada di halaman awal.

Hasilnya disimpan di `Documenti/YA-CONTEST/statistiche`: folder `sito` untuk dipublikasikan; folder `rapporti-privati` berisi satu file per stasiun dengan kesalahannya dan **tidak boleh dipublikasikan**: kirim kepada masing-masing miliknya sendiri. Di halaman tidak ada nama, e-mail, alamat, atau lokator tepat stasiun, hanya kotak grid (JN70).

Grup IOTA muncul di peta jika Anda sudah mengunduh daftarnya (**Pengaturan › Basis data**): yang dihubungi di band terpilih berwarna penuh, yang dihubungi di band lain hanya garis tepi. Halaman hanya memuat grup yang dihubungi, bukan seluruh daftar.

Hal yang sama tanpa jendela, dari baris perintah:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

Perintah pertama hanya memerlukan `--statistiche`, yang kedua memerlukan dua log; sisanya boleh dihilangkan.

## 15. Pengaturan, satu jendela demi satu

### Band stasiun kerja ini

Jendela ini terbuka sendiri pertama kali di setiap PC, tidak pernah selama kontes, dan dibuka lagi dari **Impostazioni › Bande di questa postazione…** (Pengaturan › Band stasiun kerja ini…) (juga dari menu **Aiuto** (Bantuan)). Tandai band yang bisa Anda pakai dari sini: yang lain hilang dari tombol, peringatan spot, dan tabel, tetapi tidak diblokir.

- Jika radio pindah ke band yang tidak dipilih, program mengikutinya, mencatat, dan memberi tahu sekali, dengan **Aggiungila** (Tambahkan) atau **Nascondi** (Sembunyikan).
- QSO yang sudah ada di log selalu terlihat dan selalu dihitung.
- Jika Anda menutup jendela tanpa menjawab, semua band tetap ada.
- Untuk selalu melihat semuanya, matikan **Impostazioni › Nascondi le bande che questa postazione non usa** (Pengaturan › Sembunyikan band yang tidak dipakai stasiun kerja ini).

### Pemeriksaan terpandu

Pada instalasi baru ia terbuka sendiri saat pertama kali mulai; yang memperbarui justru melihat, sekali saja, panduan singkat yang hanya berisi **opsi baru**. Tidak terbuka selama kontes. Anda bisa membukanya lagi kapan saja dari **Aiuto › Verifica guidata delle impostazioni…** (Bantuan › Pemeriksaan pengaturan terpandu…), dan yang singkat dari **Aiuto › Opzioni nuove di questa versione…** (Bantuan › Opsi baru versi ini…). Yang terlihat hanya langkah yang diperlukan untuk band dan perangkat Anda; **Mostra tutto** (Tampilkan semua) menampilkan ke-16 langkahnya:

| Langkah | Yang diperiksa |
|---|---|
| Lingua (Bahasa) | bahasa menu dan jendela |
| Stazione (Stasiun) | callsign dan lokator |
| Bande di questa postazione (Band stasiun kerja ini) | band yang Anda pakai dari PC ini, dan apakah modul VHF terbuka sendiri |
| Radio | koneksi CAT, dengan uji «baca frekuensi dan mode» (hanya membaca) |
| Trasmissione (Pemancaran) | PTT, CW, dan RTTY, dengan uji di udara |
| Audio | kartu suara radio, dengan pengukuran level (hanya mendengarkan) |
| Messaggi F1–F6 (Pesan F1–F6) | enam pesan pertama |
| Avvisi in gara (Peringatan saat kontes) | mode atau band yang tidak diizinkan, akhir kontes, suara yang sudah dihubungi berwarna abu-abu |
| Contest VHF (Kontes VHF) | lokator, QSO setengah jalan, ruang untuk CQ, dan penyiapan terpandu modul VHF |
| Cluster e rete (Cluster dan jaringan) | cluster, skor online, dan layanan lainnya |
| Rotore e amplificatore (Rotator dan amplifier) | hanya jika Anda mengendalikannya dari PC: band setiap rotator, batas putaran, sektor terlarang, dan uji 10° |
| Banche dati e ora (Basis data dan jam) | cty.dat, MASTER.SCP, dan jam PC |
| Copia di sicurezza (Salinan cadangan) | folder salinan log |
| Aggiornamenti (Pembaruan) | apakah mencari dan memasangnya sendiri |
| Funzioni facoltative (Fungsi opsional) | ketik bebas, Spasi yang melewati laporan, putar ulang 30 detik terakhir, spot jauh disembunyikan: semuanya mati secara bawaan |
| Riepilogo (Ringkasan) | apa yang masih perlu diperiksa |

Di samping setiap langkah ada ✓ (beres), **!** (perlu diperiksa), atau **–** (tidak dipakai). **Avanti** (Lanjut; juga Enter) dan **Indietro** (Kembali) untuk berpindah; **Salta questo passo** (Lewati langkah ini) meneruskan dan ringkasan mengingatkan Anda; **Finisci dopo** (Selesaikan nanti; atau Esc) menutup, dan saat mulai berikutnya dilanjutkan dari sana; **Non mostrarla più** (Jangan tampilkan lagi) mematikannya. Pilihan-pilihannya sama dengan yang ada di jendela-jendela bab ini: panduan membuka jendela yang sama. Saat pertama kali mulai, ia juga dimatikan dari **Impostazioni › Verifica guidata al primo avvio** (Pengaturan › Pemeriksaan terpandu saat pertama kali mulai). Di panduan singkat, **Finisci dopo** (Selesaikan nanti) mengingat langkahnya, tetapi tidak terbuka lagi sendiri: Anda menemukannya di **Aiuto** (Bantuan). Dimatikan dari **Impostazioni › Opzioni nuove dopo un aggiornamento** (Pengaturan › Opsi baru setelah pembaruan).

> ⚠ Perhatian: Di langkah **Trasmissione** (Pemancaran), tombol TUNE benar-benar memancar, selama jumlah detik yang dipilih. Sambungkan dulu beban tiruan (dummy load), atau setel daya ke minimum di frekuensi kosong pada band antena Anda. Hanya dimulai dengan klik atau bilah spasi, tidak pernah dengan Enter; Esc menghentikannya. Di langkah **Rotore e amplificatore** (Rotator dan amplifier), tombol **Prova: gira di 10°** (Uji: putar 10°) benar-benar menggerakkan antena, hanya dengan klik; **STOP** menghentikannya.

### Stazione (Stasiun)

| Kotak | Fungsi |
|---|---|
| Nominativo (Callsign) | callsign Anda |
| Locatore (6 caratteri) (Lokator, 6 karakter) | untuk jarak, azimut, dan kontes VHF |
| Zona CQ, Zona ITU | diturunkan dari callsign (cty.dat) setiap kali berubah; ubah hanya jika Anda beroperasi dari zona lain |
| Sezione / stato (ARRL, RAC…) (Seksi / negara bagian) | negara bagian atau seksi untuk AS dan Kanada; semua lainnya «DX», yang terisi sendiri |
| Provincia (Provinsi) | singkatan provinsi Italia (mis. NA): ARI DX, 40/80, kontes Italia |
| Codice ASC Sezione ARI (Kode ASC Seksi ARI) | mis. C08: masuk ke kolom LOCATION untuk ARI Sezioni dan 40/80; kosong = bukan anggota (NM) |
| Club e numero socio (Klub dan nomor anggota) | untuk kontes klub (mis. INORC 123, MF 456); kosong = nomor urut |
| Riferimento IOTA (Referensi IOTA) | hanya jika memancar dari pulau (mis. EU-031) |
| Potenza (W) (Daya) | |
| Antenna (Antena) | |

Dengan OK kontes dibuka ulang dan poin dihitung ulang.

### Radio, keyer e audio (Radio, keyer, dan audio)

**Radio (CAT con Hamlib)** (Radio (CAT dengan Hamlib))

| Kotak | Bawaan | Fungsi |
|---|---|---|
| Collegamento (Koneksi) | nessuna radio (tanpa radio) | bab 10 |
| Radio | | model dari daftar Hamlib |
| Porta COM del CAT (Port COM CAT) | | hanya untuk port COM/USB |
| Indirizzo IP della radio (Alamat IP radio) | | hanya untuk jaringan LAN |
| Porta di rete (Port jaringan) | 0 | 0 = standar (Icom 50001, Kenwood 60000) |
| Utente della radio (Pengguna radio) | | Icom: pengguna di menu Jaringan radio; Kenwood: administrator atau pengguna KNS |
| Password della radio (Kata sandi radio) | | |
| Audio dalla rete (Audio dari jaringan) | mati | penerimaan dan pemancaran audio lewat LAN |
| Account Kenwood (Akun Kenwood) | administrator | tidak dicentang = pengguna terdaftar KNS (TS-990S hanya punya satu akun) |
| Velocità (Kecepatan) | 19200 | baud port CAT |
| Porta condivisa (ponte interno) (Port bersama (jembatan internal)) | aktif | diperlukan bila CAT, PTT, dan keying ada di port yang sama |
| Indirizzo rigctld (Alamat rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Folder Hamlib) | kosong | kosong = libhamlib di folder program dan di jalur standar |
| DATA significa (DATA berarti) | menurut kontes | apa arti mode DATA radio: menurut kontes, RTTY, atau SSB (bab 10) |
| Se il CAT cade (Jika CAT putus) | aktif | frekuensi berwarna merah, konfirmasi band pada QSO pertama, dan QSO ditandai perlu ditinjau (bab 10) |

**Tasto Invio** (Tombol Enter) (bab 5)

| Kotak | Bawaan | Fungsi |
|---|---|---|
| Con Invio (Dengan Enter) | ESM | ESM seperti N1MM, atau gaya CT/QARTest |
| Scrittura libera (Ketik bebas) | mati | seluruh QSO di kolom callsign, dalam urutan apa pun (bab 5) |
| Con Spazio (Dengan Spasi) | mati | Spasi melewati laporan yang sudah tertulis (59, 599); Tab selalu singgah di semua kolom |
| Run/S&P automatico (Run/S&P otomatis) | aktif | F1 mengaktifkan RUN, memutar VFO menjauh dari CQ beralih ke S&P; hanya di HF |
| Cambio di stazione in S&P (Ganti stasiun di S&P) | aktif | saat VFO diputar, callsign yang belum dipanggil dihapus dari kolom; hanya di HF, lebih dari 300 Hz di CW dan RTTY dan 1 kHz di phone |
| Paese sconosciuto (Negara tidak dikenal) | aktif | memberi peringatan jika cty.dat tidak mengenal callsign |
| Con e senza /P (Dengan dan tanpa /P) | aktif | memberi peringatan jika stasiun sudah ada di log dengan atau tanpa /P, /QRP, /M, /A |
| Manca un pezzo (Kurang satu bagian) | aktif | dengan ESM di RUN, pada kontes dengan lokator, Enter hanya menanyakan yang kurang: LOC? atau NR? |
| Doppi in RUN (Dupe di RUN) | aktif | dengan ESM, Enter juga mengerjakan dupe; jika mati, ia mengirim tombol berisi «QSO B4» (bawaannya F7) |
| Modo o banda non ammessi (Mode atau band tidak diizinkan) | aktif | peringatan di bawah kolom, dengan melihat band yang dipakai; QSO tetap dicatat |
| Fine della gara (Akhir kontes) | aktif | hitung mundur dalam 15 menit terakhir; QSO yang dibuat sesudahnya bernilai 0 |
| QSO a metà in VHF (QSO setengah jalan di VHF) | aktif | dari 50 MHz ke atas Alt+A menaruhnya di daftar «Belum selesai» |
| Operatori in gruppo (Operator dalam grup) | aktif | di IAC, baris «Operator» di bawah kolom dan stasiun yang perlu dihubungi lagi (bab 12) |
| Locatore mai sentito (Lokator belum pernah terdengar) | aktif | menandai QSO dengan lokator usulan yang belum dikonfirmasi |
| Locatore e paese (Lokator dan negara) | aktif | memberi peringatan jika di grid itu tidak dikenal stasiun dari negara tersebut; tidak pada kontes lewat Bulan |
| Nominativi in attesa in CW (Callsign yang menunggu di CW) | mati | di RUN, bila ada callsign yang menunggu, Enter menutup QSO dan memanggil yang berikutnya dalam satu pesan |
| QSO incompleto (QSO tidak lengkap) | memberi tahu bahwa QSO tidak sah | dengan Ctrl+Enter: bertanya, atau menyimpan dan memakai nomornya |

**Trasmissione** (Pemancaran)

| Kotak | Bawaan | Fungsi |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Tunda PTT → CW) | 50 | 0–1000; diubah per band di Tabel per band |
| Ritardo PTT → RTTY (ms) (Tunda PTT → RTTY) | 150 | 0–2000 |
| Coda del PTT (ms) (Ekor PTT) | 30 | 0–2000; diubah per band di Tabel per band |
| Trasmissione letta dalla radio (Pemancaran dibaca dari radio) | aktif | menanyakan ke radio apakah ia sedang memancar, juga dengan PTT mikrofon atau pedal; matikan jika radio selalu terbaca sedang memancar |
| IC-9700: MAIN e SUB (IC-9700: MAIN dan SUB) | aktif | log, nomor, dan rotator tetap di MAIN (bab 10); jika mati, mengikuti penerima yang dipilih di radio |
| Tempo massimo di trasmissione (s) (Waktu pemancaran maksimum (s)) | 120 | 0–3600; menghentikan pesan dan PTT program yang tertahan di udara. 0 = tanpa batas, di bawah 15 dianggap 15 (bab 10) |
| Porta PTT (DTR/RTS) (Port PTT) | kosong | bab 10 |
| Manipolazione CW (Keying CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (Port CW / WinKeyer) | kosong | kosong = port PTT jika PTT ada di DTR/RTS port lain (antarmuka dua jalur: DTR = CW, RTS = PTT), jika tidak port CAT |
| Velocità CW (WPM) (Kecepatan CW) | 28 | 10–60; selanjutnya diubah dengan PgUp/PgDn |
| Peso del CW (Weight CW) | 50 | 25–75 |
| Audio e PTT via TCI (Audio dan PTT lewat TCI) | mati | SunSDR / ExpertSDR: pesan suara, AFSK, dan TUNE di RTTY lewat TCI, termasuk PTT |
| Indirizzo TCI (host:porta) (Alamat TCI) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (detik)) | 5 | 1–60 |
| Numeri tagliati in CW (Angka disingkat di CW) | solo 5NN | «solo 5NN» (hanya 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» pada nomor urut yang dikirim (mis. 001 → TT1) |
| Trasmissione RTTY (Pemancaran RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (Port FSK) | kosong | bab 8 |
| Tono mark (Hz) (Nada mark) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (bawaannya aktif), tombol **Tabella per banda…** (Tabel per band…) (transverter, amplifier, waktu PTT, dan preamplifier setiap band), SDR sulla IF della radio (SDR pada IF radio), dan transverter SDR: bab 10.

**Filtri della radio** (Filter radio)

| Kotak | Bawaan | Fungsi |
|---|---|---|
| Filtro per ogni modo (Filter untuk setiap mode) | aktif | setiap kali mode berganti, radio memakai filter untuk mode itu |
| CW, stretto / largo (Hz) (CW, sempit / lebar) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, sempit / lebar) | 250 / 500 | 200–3000, di sekitar nada |
| SSB, stretto / largo (Hz) (SSB, sempit / lebar) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Penerimaan CW)

| Kotak | Bawaan | Fungsi |
|---|---|---|
| Decodificatore CW (Dekoder CW) | aktif | teks CW dari input audio |
| DeepCW | aktif bila tersedia | abu-abu jika model atau ONNX Runtime tidak ada (paket Windows 7) |
| Numeri abbreviati (Angka singkat) | aktif | pada nomor urut yang diterima N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filter CW radio) | 500 | lebar yang dipakai jika radio tidak melaporkan lebar filternya: dekoder mencari di situ dan waterfall menampilkannya |
| Pitch CW (Hz) | 600 | nada CW saat menerima yang diatur di radio |
| Nominativo dal decodificatore (Callsign dari dekoder) | menyala | dalam S&P callsign yang dikenali masuk sendiri ke kolom yang kosong; dalam RUN hanya diusulkan |
| Decodifica guidata da MASTER.SCP e call history (Dekode terpandu MASTER.SCP dan call history) | menyala | callsign dari dekoder dan skimmer (CW dan RTTY) dibandingkan dengan MASTER.SCP, call history, log, dan band map; yang tidak pasti dengan «?», teks yang diterima tidak pernah ditulis ulang |
| Skimmer audio (banda passante del ricevitore) (Skimmer audio, passband penerima) | menyala | mendekode sekaligus semua CW di dalam filter radio dan menaruhnya di band map (SKM) |
| Canali dello skimmer audio (Kanal skimmer audio) | 8 | sinyal yang didekode sekaligus (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR minimum skimmer audio, dB) | 10 | 4–30; lebih rendah = lebih banyak sinyal lemah tetapi lebih banyak kesalahan |

**Audio**: **Ingresso (dalla radio)** (Input (dari radio)) dan **Uscita (verso la radio)** (Output (ke radio)), bawaannya kartu suara default. Lalu **riduzione del rumore in SSB** (peredam derau di SSB; RNNoise, mati secara bawaan), **Uscita per l'ascolto** (Output untuk mendengarkan: headphone atau speaker **PC**; audio bersih hanya terdengar di sana, bukan dari radio; untuk putar ulang output ini harus dipilih), **Miscela** (Campuran, 70 %) dan **Riserva audio** (Cadangan audio, 30 ms), **Riascolto degli ultimi 30 secondi** (Putar ulang 30 detik terakhir; mati secara bawaan), dan **Registratore dei QSO** (Perekam QSO): bab 9.

**Schermo** (Layar): **Disegno software** (Gambar perangkat lunak) untuk jendela hitam, berkedip, atau macet dengan driver video lama; berlaku mulai sesi berikutnya.

**Amplificatore** (Amplifier): Modello (Model), Porta COM dell'ampli (Port COM amplifier), Velocità (Kecepatan; 0 = standar model), Indirizzo IP (Alamat IP; amplifier jaringan; kosong = port COM), Porta di rete (Port jaringan; 0 = standar), Banda automatica (Band otomatis; bawaan aktif), Pannello SPE Expert (Panel SPE Expert; bawaan aktif).

**SO2R (dispositivo OTRSP)** (SO2R, perangkat OTRSP): Dispositivo (Perangkat; bawaan tidak ada), Porta COM del dispositivo (Port COM perangkat), Velocità (Kecepatan; 9600), Cuffie (Headphone; bawaan hanya radio yang difokus), Banda al dispositivo (Band ke perangkat; mati) dan tombol **Prova manuale…** (Uji manual…). Rincian di bab 10, «SO2R: perangkat OTRSP».

**Rotator antena**: jendela terpisah (**Pengaturan › Rotator antena…**), dengan tab Opsi (putaran otomatis, peringatan di luar berkas, sektor terlarang berwarna merah) dan empat tab Rotator (bab 10).

### Rete (Jaringan)

| Bagian | Kotak |
|---|---|
| Cluster / RBN / skimmer | Cluster (daftar atau alamat Anda), Indirizzo tuo n. 1 e n. 2 (Alamat Anda no. 1 dan no. 2), Connetti all'avvio (Sambungkan saat mulai) |
| Band map | urutan, ruang kosong dengan warna dan jaraknya; Tieni gli spot scritti da persone (Simpan spot yang ditulis orang; 30 menit) dan Tieni gli spot automatici (Simpan spot otomatis; 30 menit), dari 5 sampai 240; jarak CQ dari 50 MHz ke atas, dari suara lemah (3000 Hz) dan dari suara sangat kuat (10000 Hz); Frequenza di chiamata (Frekuensi panggilan; peringatan, aktif); Distanza per «Nascondi oltre… km» (Jarak untuk «Sembunyikan di atas… km»; 800) (bab 11) |
| Altri programmi (Program lain) | Messaggi UDP come N1MM (Pesan UDP seperti N1MM), Destinazione (Tujuan) dan RadioInfo subito oltre (Hz) (RadioInfo segera di atas (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Dari PC lain; mati), Porta UDP (Port UDP), Indirizzo multicast (Alamat multicast) |
| Punteggio online (Skor online) | Questo contest (Kontes ini), Tutti i contest (Semua kontes), Ogni (minuti) (Setiap (menit)), contestonlinescore.com dengan Nominativo e Password COSB (Callsign dan Kata sandi COSB), contestscope.com, contest.run dengan Utente e Password (Pengguna dan Kata sandi), Altri server (Server lain) dengan Utente e Password, Ultimo invio (Pengiriman terakhir) dan Invia ora (Kirim sekarang) |
| Aggiornamento automatico (Pembaruan otomatis) | Cerca da solo le versioni nuove (Cari versi baru secara otomatis); Versione nuova (Versi baru: unduh dan pasang saat saya menutup program); Questa installazione (Instalasi ini): jenis, pemeriksaan terakhir, dan bila ada, perintah untuk dijalankan manual (bab 2) |
| Backup (Cadangan) | Cartella di copia (Folder salinan); Senza cartella (Tanpa folder: usulkan saat saya membuka kontes baru); Log di una versione più nuova (Log dari versi yang lebih baru; pemberitahuan, aktif) |
| Club Log | Invia i QSO (Kirim QSO), Anche nei contest (Juga di kontes), E-mail, Password, Nominativo del log (Callsign log), Chiave API (Kunci API) |
| QRZ.com | Cerca i nominativi (Cari callsign), Utente (Pengguna), Password, Invia i QSO al logbook (Kirim QSO ke logbook), Anche nei contest (Juga di kontes), Chiave API del logbook (Kunci API logbook) |
| QLog | Invia i QSO a QLog (Kirim QSO ke QLog), Metodo (Metode: Database atau UDP), File qlog.db (Berkas qlog.db) dan Sfoglia (Telusuri), Copia di sicurezza (Salinan cadangan), Schemi più recenti (Skema yang lebih baru), Indirizzo UDP di QLog (Alamat UDP QLog), Prova (Uji) |
| Multi-operatore (Multi-operator) | Collega più postazioni (Hubungkan beberapa stasiun kerja), Questa postazione (Stasiun kerja ini), Nome (Nama), Indirizzo della principale (Alamat stasiun utama), Porta TCP (Port TCP), Parola segreta (Kata rahasia), PC di fiducia (PC tepercaya), Regole di trasmissione (Aturan pemancaran), Trasmettitore (Pemancar); Rete caduta (Jaringan putus: strip di atas, aktif); TX VIETATO (TX DILARANG: panel merah di atas log, aktif); CQ automatico e QSO degli altri (CQ otomatis dan QSO stasiun lain; aktif) |

Maknanya ada di bab 11, 12, dan 13.

### Macro e messaggi vocali (Makro dan pesan suara)

Bagian **Macro CW** (Makro CW) dan **Macro RTTY** (Makro RTTY) (masing-masing 12 baris; di bagian RTTY juga ada **A capo automatico** (Baris baru otomatis)) dan **Fonia (SSB)** (Phone (SSB)), masing-masing juga **di S&P** (opsional: kosong = pesan yang sama dengan RUN): bab 6 dan 9. Dengan klik kanan pada tombol F Anda mengubah satu pesan saja.

### Ringkasan menu

| Menu | Item |
|---|---|
| File | Kontes baru, Buka log, Log stasiun, Buka folder log; **Esporta** (Ekspor: Cabrillo, ADIF, EDI, CSV, label QSL, ringkasan skor); **Importa** (Impor: log Cabrillo, ADIF, atau EDI, definisi N1MM, makro N1MM); Kirim QSO ke LoTW dan QRZ; Salin kontes ini ke log stasiun; Kirim seluruh log ke Club Log; Kirim seluruh log ke QLog; Siapkan log EDI untuk dikirim; Siapkan Cabrillo untuk dikirim; Kategori yang mana?; Pemeriksaan peraturan; Keluar (Alt+E); Statistik dan verifikasi log |
| Modifica (Edit) | Batalkan perubahan terakhir pada log (Ctrl+Shift+Z); Edit QSO terpilih atau yang terakhir (Ctrl+Shift+S); Hapus QSO terpilih (Del); Jangan hitung / hitung lagi QSO terpilih (X-QSO); Tanyakan dulu sebelum menghapus ya/tidak; Buat callsign yang tertulis menunggu (Alt+A); Catatan untuk QSO yang sedang berlangsung (Alt+N); Ubah laporan diterima (Alt+V); Ubah laporan dikirim (Alt+Shift+V) |
| Visualizza (Tampilan) | Multiplier per band dan per mode (Ctrl+M); Jam aktivitas dan jeda (Ctrl+O); Perkembangan rate (Ctrl+R); Stasiun kerja di jaringan dan pesan (Alt+J); Tulis pesan ke stasiun kerja (Alt+G); Skor (Alt+S); Tampilkan/sembunyikan band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Log di atas, spektrum di bawah; Buka modul VHF; Peredam derau di SSB (Ctrl+Shift+N); Filter radio sempit / lebar (Ctrl+Shift+F); Peta pada kontes VHF ya/tidak; Baris log (semua, 5, 10, 15, 20 terakhir); Tata letak panel; Font dan ukuran; **Tema** (enam tema NBMODES ditambah Arancione, Verde, dan Rosso); Pembukaan band (dari spot); Di mana saya terdengar (RBN) |
| Impostazioni (Pengaturan) | Stasiun; Data dan kategori kontes ini; Operator, masing-masing dengan callsign sendiri; Pemeriksaan terpandu saat pertama kali mulai ya/tidak; Opsi baru setelah pembaruan ya/tidak; Band stasiun kerja ini; Sembunyikan band yang tidak dipakai stasiun kerja ini ya/tidak; Modul VHF otomatis di kontes VHF ya/tidak; Radio, keyer, dan audio; Rotator antena; Jaringan; Makro dan pesan suara (dengan tombol untuk folder `voce`); **Banche dati** (Basis data: unduh cty.dat dan MASTER.SCP, buka folder `dati`, daftar IOTA: halaman unduhan dan folder, muat ulang basis data) |
| Aiuto (Bantuan) | Panduan penggunaan (Shift+F1; pencarian teks Ctrl+F, hasil berikutnya F3), Panduan PDF, Tombol pintas (Alt+H); Pemeriksaan pengaturan terpandu; Opsi baru versi ini; Band stasiun kerja ini; Peraturan yang berubah, Periksa peraturan sekarang; Pembaruan program (Periksa sekarang, Pasang sekarang, Kembali ke versi sebelumnya, pemeriksaan otomatis, pemasangan saat ditutup, versi uji); file diagnostik; Tentang dan kredit; Catatan terperinci |

## 16. Tombol pintas

| Tombol | Fungsi |
|---|---|
| Enter | ESM atau pencatatan gaya CT (bab 5); setelah klik pada log kembali ke kolom callsign |
| Ctrl+Enter | mencatat meskipun ada kolom yang tidak lolos pemeriksaan; dengan exchange belum lengkap, bertanya dulu (bab 5) |
| Space, Tab | kolom berikutnya, termasuk laporan; dengan ketik bebas, di kolom callsign Spasi memisahkan bagian-bagian |
| Shift+Tab | kolom sebelumnya |
| Alt+V / Alt+Shift+V | menuju laporan yang diterima / dikirim, dengan angka kedua sudah terpilih |
| Ins | callsign dia + exchange (di phone F5 + F2); jika kolom kosong, mengulang exchange QSO terakhir |
| + (juga di keypad numerik) | gaya CT: F3 (TU) dan mencatat |
| F1–F12 | makro CW/RTTY atau pesan suara |
| Esc | menghentikan pemancaran (juga TUNE dan antrean pesan suara), di mana pun fokus berada |
| Ctrl+F1 / Ctrl+F2 | mode berikutnya / sebelumnya di antara mode kontes (seperti QARTest) |
| Alt+F1 / Alt+F2 | band berikutnya / sebelumnya di antara band kontes dan band stasiun kerja ini |
| Alt+F9 / Alt+F10 | kecepatan CW −2 / +2 WPM |
| Ctrl+T | tune (hanya di CW) |
| Ctrl+Home / Ctrl+End | QSO pertama / terakhir di log |
| Alt+E | keluar dari program; saat kontes, saat memancar, atau dengan QSO yang baru setengah ditulis, program bertanya dulu (**Chiudi** (Tutup) C, **Resta** (Tetap di sini) R) |
| Ctrl+A | menampilkan atau menyembunyikan bandmap / cluster |
| Ctrl+O | jam aktivitas dan jeda (bab 5) |
| Ctrl+B / Ctrl+Shift+B | memutar rotator band ini ke arah stasiun / menghentikan semua rotator |
| Ctrl+Shift+F | filter radio sempit / lebar di CW, RTTY, dan SSB (bab 10) |
| Ctrl+Shift+N | peredam derau di SSB (RNNoise) nyala / mati; hanya terdengar dari headphone yang terhubung ke PC (bab 9) |
| Alt+F3 | spot ke cluster untuk callsign di kolom; jika kolom kosong, untuk QSO terakhir dengan frekuensinya, jika belum lewat 10 menit |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: callsign sendiri di frekuensi saat ini (meminta konfirmasi bila program tahu hal itu dilarang; pada kontes lain periksa sendiri) |
| Alt+T | perintah ke cluster |
| Alt+N | catatan untuk QSO yang sedang berlangsung (tetap di log) |
| Ctrl+Shift+S | mengedit QSO yang dipilih atau yang terakhir (nomor urut terkirim) |
| Alt+R / Alt+S / Alt+Z / Alt+M | menampilkan panel Punti (Poin) (rate, ringkasan, zona, multiplier) |
| Ctrl+R | jendela «Andamento del rate» (Perkembangan rate: QSO per jam, 60/10 menit terbaik, proyeksi, target) |
| Ctrl+M | jendela multiplier per band dan per mode |
| Alt+W | mengosongkan baris input |
| Alt+U | RUN / S&P |
| Ctrl+Q | kembali ke frekuensi dan mode CQ, dalam RUN |
| Alt+A | di RUN membuat callsign yang tertulis menunggu dan mengosongkan kolom; dari 50 MHz ke atas, jika Anda sudah menjawabnya, menaruhnya di antara QSO yang belum selesai |
| Alt+D | dalam grup di IAC, dengan **Copia dal log precedente** (Salin dari log sebelumnya) terbuka: stasiun pertama yang perlu dihubungi lagi masuk ke kolom (bab 12) |
| Alt+O / Alt+P / Alt+X | bila ada pemberitahuan modul VHF di layar, pada baris pertama: Pergi, Jawab, Geser, Coba lagi, atau Tulis di chat / tunggu 5 menit (hanya sked) / tutup |
| Alt+Y / Alt+Shift+Y | memutar ulang 30 detik terakhir yang diterima / menyimpannya ke file (bab 9) |
| Alt+J, Alt+I | multi-operator: stasiun kerja di jaringan dan pesan, membuka dan menutup (bab 12) |
| Alt+G | multi-operator: menulis pesan ke semua stasiun kerja atau ke satu saja |
| Ctrl+Shift+Z | membatalkan perubahan terakhir pada log |
| Ctrl+Z | sesi QTC (kontes WAE): penerimaan, lalu pengiriman, lalu tertutup |
| Alt+Q | jendela QTC WAE: penerimaan, atau pengiriman seri dari luar Eropa |
| Shift+Alt+Q | meminta «QTC?» di CW atau RTTY |
| Ctrl+K, Alt+K | di CW keyboard CW; di RTTY kotak teks bebas |
| Ctrl+Up / Ctrl+Down | spot sebelumnya / berikutnya yang bukan dupe, tidak meragukan, dan tidak disembunyikan filter (pindah ke S&P; tidak saat memancar) |
| PgUp / PgDn | kecepatan CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotator ke arah stasiun |
| Alt+Shift+L | rotator, long path |
| Del (pada log) | menghapus QSO yang dipilih, setelah konfirmasi |
| Alt+H | jendela tombol pintas (juga **Aiuto › Tasti rapidi** = Bantuan › Tombol pintas) |

**Comandi nel campo nominativo** (Perintah di kolom callsign) (seperti di QARTest: diketik lalu dikonfirmasi dengan Enter):

| Perintah | Efek |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | mengganti mode |
| BM | menampilkan atau menyembunyikan bandmap (= Ctrl+A) |
| RPT / NORPT | CQ otomatis aktif / nonaktif: dengan RPT aktif, dalam RUN, F1 (atau Enter dengan kolom kosong) memulai CQ, yang berulang sendiri setelah jeda 3 s dari akhir pesan; berhenti begitu Anda mengetik callsign, jika Anda mengganti frekuensi, dengan Esc, dengan makro lain, saat pindah ke S&P, jika pesan tidak terkirim, atau dengan NORPT |
| RPTn | seperti RPT dengan jeda n detik (mis. RPT5), yang tetap tersimpan sebagai pengaturan |
| CWABBREV atau CWA | angka singkatan dalam nomor urut CW, setiap perintah maju ke langkah berikutnya: tidak ada → 0 = T → 0 = T dan 9 = N |
| NOCWABBREV atau NOCWA | nomor urut CW dengan angka (599 tetap 5NN) |
| LEADINGZERO atau LZ / NOLEADINGZERO atau NOLZ | nomor urut CW dengan atau tanpa nol di depan (001 / 1) |
| IMPORTCAB | mengimpor log Cabrillo, ADIF, atau EDI |
| RUN / MULT | PC ini RUN (TX1) atau MULT (TX2); dengan satu PC saja berlaku untuk QSO berikutnya, jika kategorinya punya dua sinyal |
| OPON | mengganti operator saat ini (masuk ke QSO, juga yang dari WSJT-X); saat log lain dibuka, kembali ke operator stasiun. Di IAC memilih operator grup, yang membawa callsign-nya sendiri |
| CLEARLOG | menghapus semua QSO dan QTC di log, setelah Anda mengetik CANCELLA sebagai konfirmasi. Sebelumnya dibuat salinan di samping log (yang disimpan 5 terakhir): jika salinan gagal, tidak ada yang dihapus. Dalam multi-operator hanya dari stasiun utama |
| SAVELOGX | salinan log di root drive X (hanya Windows), mis. SAVELOGE; jika gagal, program memberi tahu |
| sebuah angka | QSY: frekuensi dalam kHz (atau hanya kHz di dalam band saat ini) |

| Mouse | Di mana | Fungsi |
|---|---|---|
| klik / klik kanan | tombol mode | mode berikutnya (di HF juga RTTY) / semua mode |
| klik kanan | tombol F | membuka makro tombol itu, dalam seri yang sedang dipakai (RUN atau S&P) |
| klik | band di strip | QSY ke band itu |
| klik / Ctrl+klik | status amplifier | OPER/STBY / reset alarm |
| klik kanan | status amplifier (SPE Expert) | panel Expert |
| klik ganda | baris log | mengedit QSO |
| klik / klik kanan | stasiun di antara QSO «Belum selesai» | mengembalikan frekuensi, mode, dan kolom-kolom / memutar antena atau menghapusnya |
| klik / klik kanan | «↺ 30 s» di bilah bawah | memutar ulang 30 detik terakhir / menyimpannya ke file |
| klik | callsign di Check partial (Partial check) | ke kolom callsign |
| klik | spot | QSY, mode spot, callsign, S&P; klik kedua pada spot «UP 2» mengaktifkan split |
| klik | tanda «CQ» di band map | kembali ke CQ, seperti Ctrl+Q |
| klik / Shift+klik / klik kanan | Testo ricevuto (Teks diterima) | callsign / exchange / huruf ↔ angka |
| Ctrl+klik | callsign di Teks diterima (CW dan RTTY) | menunggu (bab 5) |
| klik kanan | Teks diterima di CW, atau jauh dari kata-kata di RTTY | menu «Hapus teks» |
| klik kanan | bandmap | menghapus spot di bawah mouse, spot band itu, atau semuanya; «… berasal dari…» |
| klik kanan | baris log | mengedit QSO |
| Ctrl+klik kanan | baris log | menu QSO itu: edit, jangan dihitung, hapus, «… berasal dari…», putar ulang; dan jumlah baris yang terlihat |
| klik kanan | bagian log yang kosong | jumlah baris yang terlihat; untuk QSO yang dipilih: edit, jangan dihitung, hapus, «… berasal dari…», putar ulang |
| klik − dan +, roda mouse | kecepatan CW di samping TUNE | ±1 WPM |
| klik, roda | waterfall | bab 7 dan 8 |

## 17. Peraturan: pemeriksaan bulanan dan kontes yang disertakan

### Kontes yang disertakan

Definisinya adalah 435 file JSON di `data/contests/`; daftar lengkap, dengan kode Cabrillo, mode, dan status aturan, ada di `docs/CONTEST.md`. Setiap definisi berasal dari peraturan resmi; yang ditandai «da verificare» (perlu diverifikasi) (sekitar lima puluh) harus dicocokkan dengan peraturan sebelum lomba. Daftar nilai yang diizinkan (provinsi, negara bagian, seksi, county…) ada di `data/lists/`; di folder yang sama bisa ditambahkan file `.sec` dari N1MM dan `.mlt` dari QARTest.

### Pemeriksaan bulanan

Sebulan sekali, dua menit setelah program dimulai dan tanpa mengganggu, program mengunduh halaman resmi peraturan (301 kontes memiliki alamatnya) dan membandingkannya dengan pemeriksaan sebelumnya. Pemeriksaan pertama hanya mencatat keadaan awal.

- **Aiuto › Controlla adesso i regolamenti** (Bantuan › Periksa peraturan sekarang): periksa saat ini juga (beberapa menit).
- **Aiuto › Regolamenti cambiati…** (Bantuan › Peraturan yang berubah…): tanggal pemeriksaan terakhir dan kontes yang halamannya berubah; klik pada baris membuka halaman resmi. Periksa ulang peraturannya dan, bila perlu, poin dan multiplier.

Jika ada peraturan yang berubah, pesan di bilah bawah memberitahukannya.

## 18. Masalah dan file diagnosis

### Kesalahan

Kesalahan tak terduga tidak menutup program: pemancaran berhenti, muncul pemberitahuan **Errore imprevisto** (Kesalahan tak terduga) beserta alasannya, dan Anda bisa melanjutkan.

Kesalahan ditulis ke `errori.log` di folder `diagnosi` profil (**Aiuto › Apri cartella della diagnosi** = Bantuan › Buka folder diagnosis). Lebih dari 2 MB, file menjadi `errori.log.1` dan dibuat file baru.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Bantuan › Buat file diagnosis (untuk dikirim ke pengembang)…) menyimpan sebuah zip di tempat yang Anda pilih, berisi:

- `sistema.txt`: versi, sistem, prosesor, AVX2, audio, DeepRTTY, DeepCW, kontes, QSO, basis data, radio;
- `errori.log` (dan `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: pengaturan tanpa kata sandi, kunci, e-mail, pengguna, dan alamat.

Tidak ada yang terkirim sendiri: zip itu Anda kirim sendiri jika mau.

### Catatan terperinci

**Aiuto › Registro dettagliato › Acceso** (Bantuan › Catatan terperinci › Aktif) menulis ke `dettaglio.log` (folder `diagnosi`) apa yang dilakukan program, dengan waktu dan kesalahan. Awalnya nonaktif: aktifkan, ulangi masalahnya, lalu buat berkas diagnostik. Di menu yang sama Anda memilih topik (radio, audio, jaringan, panadapter, kontes) dan menghapus catatan.

Topik **Semua spot dan band map** mencatat setiap baris cluster, spot yang dibuang beserta alasannya, stasiun yang dipindahkan, tanda SSB?, dan klik. Barisnya banyak: jika tidak diperlukan, matikan.

Waktu dalam UTC, dan baris sama yang berdekatan dihitung. Paling banyak tersimpan 4 berkas 5 MB. Kata sandi, kunci, dan e-mail dihapus, dan locator dipendekkan menjadi 6 karakter; callsign dan pesan yang dikirim tetap ada.

Jika program tidak terbuka, jalankan dengan `--verboso`: semuanya dicatat sejak saat pertama, hanya untuk kali itu. Modul VHF menulis ke `dettaglio-vhf.log`.

### Masalah umum

| Masalah | Yang harus dilakukan |
|---|---|
| «il PTT non è pronto» (PTT belum siap) | port PTT tidak ada atau radio tidak merespons: periksa kabel dan **PTT** di Impostazioni › Radio (Pengaturan › Radio). Pada pesan berikutnya program mencoba lagi |
| «Hamlib non trovata» (Hamlib tidak ditemukan) | Windows: Hamlib ada di dalam paket; Linux: pasang `libhamlib4`; macOS: Hamlib dari Homebrew; atau isi **Cartella di Hamlib** (Folder Hamlib) |
| «La porta del CAT è aperta da Hamlib» (Port CAT dibuka oleh Hamlib) | aktifkan **Porta condivisa (ponte interno)** (Port bersama (jembatan internal)) untuk memakai DTR/RTS di port yang sama |
| «CAT putus», frekuensi berwarna merah | radio tidak merespons: periksa kabel, catu daya, dan port. Log berlanjut; konfirmasikan band pada QSO pertama (bab 10) |
| «PTT tidak lepas: periksa radio» | lihat apakah radio masih memancar dan, bila perlu, matikan; Esc mencoba lagi. Sering kali penyebabnya frekuensi radio di kabel USB (bab 10) |
| port serial tidak bisa dibuka di Linux | tambahkan pengguna ke grup `dialout` |
| RTTY dengan FSK tidak memancar | periksa port dan jalur FSK, atau pilih AFSK |
| «WSJT-X non collegato» (WSJT-X tidak terhubung) | port 2237 dipakai program lain: gunakan alamat multicast 224.0.0.1 |
| dekoder CW tidak tersedia | input audio mungkin sedang dipakai: program mencoba 5 kali; periksa **Ingresso** (Input) audio |
| jendela hitam, berkedip, macet | **Disegno software** (Gambar perangkat lunak) di Radio, keyer e audio (Radio, keyer, dan audio); atau jalankan dengan `--render=software` (atau `--render=wgl` untuk OpenGL) |
| PC lambat dengan dekoder C | mode ringan aktif sendiri pada PC tanpa AVX2 dengan 1–2 prosesor; variabel `YA_DEEPRTTY=low` memaksanya, `full` mematikannya |
| «Nessuna banca dati» (Tidak ada basis data) | salin Master.dta, MASTER.SCP, atau call history ke folder `dati`, atau unduh MASTER.SCP dari menu |
| «Cluster non collegato» (Cluster tidak terhubung) | pilih node dan aktifkan **Connetti all'avvio** (Sambungkan saat mulai); callsign harus diisi di Stazione (Stasiun) |

### Uji tanpa radio

Variabel lingkungan `YA_RTTY_WAV` dan `YA_CW_WAV`, berisi jalur sebuah file WAV, bertindak sebagai audio radio, secara waktu nyata dan berulang: berguna untuk menguji dekoder RTTY dan CW tanpa radio.

## 19. Lisensi dan kredit

YA-CONTEST adalah perangkat lunak bebas: GNU General Public License v3.0 atau yang lebih baru (file `LICENSE`). Tanpa jaminan apa pun. Penulis: IC8TEM.

| Bagian | Kredit |
|---|---|
| Mesin RTTY | IonoTTY dari OK2ZAW (GPL-3) |
| Dekoder C | DeepRTTY dari e04, dijalankan seperti di IonoSpotter |
| Dekoder dan waterfall CW | CWKey dari IZ0JNY (GPL-3), dikembangkan bersama IC8TEM; palet warna dari IP-TRX-CTRL milik IC8TEM |
| DeepCW | jaringan dari e04 (deepcw-engine, MIT), porting ke C# oleh IZ0JNY, dengan ONNX Runtime (MIT, Microsoft) |
| CAT dan rotator | Hamlib (LGPL-2.1) |
| Rotator dan CALL3 | ide dan driver dari YA-ROT milik IC8TEM |
| Icom lewat jaringan | porting dari wfview (GPL-3), yang berbasis kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope Kenwood dan Yaesu | manual perintah Kenwood; format (hanya data) dari wfview dan n1mm-scope-bridge karya N0RC (GPL-3), Yaesu_ACC_Spectrum karya MM5AGM (GPL-3), open890 dan ts890-n1mm-spectrum karya G4IVV (MIT) |
| Stasiun jarak jauh IP-TRX-CTRL | protokol, enkripsi, pemasangan, codec, dan scope Icom diambil dari IP-TRX-CTRL karya IC8TEM (AGPL-3.0, dipakai ulang oleh penulisnya di YA-CONTEST di bawah GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), dari libopus karya Xiph.Org dan lainnya |
| Italab | dari PC Controller 1K milik IC8TEM |
| Terima kasih kepada | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Peredam derau di SSB | RNNoise 0.1.1 oleh Jean-Marc Valin, Xiph.Org, dan Mozilla (BSD-3-Clause, file `RNNOISE-BSD.txt`) |
| Negara | cty.dat dari AD1C (country-files.com) |
| Zona CQ dan ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Peta statistik | garis pantai dan batas Natural Earth (domain publik); gaya peta dan call area dari YA-PROP milik IC8TEM (GPL-3), area diambil dari situs Tim Makins EI8IC |
| Pengiriman ke QLog | format basis data dan pesan UDP diturunkan dari kode QLog karya OK1MLG (GPL-3) |
| Antarmuka | Avalonia (MIT); font Inter dan Roboto Mono (SIL Open Font License) |
| Ide untuk RTTY | MMTTY (AFC, ATC, waterfall), 2Tone dari G3YYD (raised cosine, mute satu nada, Repeat Match) |
| Pesan suara | seperti WavPTT |
| Modul VHF | chat ON4KST dan aircraft scatter dari NBMODES-IC8TEM (GPL-3, IC8TEM); format protokol ON4KST dari KST4Contest karya DO5AMF (GPL-3); format UDP AirScout karya DL2ALF; band dari nama di chat, ide dan contoh dari wtKST karya DL2ALF dan DL8AAU (GPL-3); medan Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspirasi | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Aturan kontes | dari peraturan resmi penyelenggara |

**Aiuto › Informazioni e crediti** (Bantuan › Informasi dan kredit) menampilkan versi dan kredit di dalam program.

## 20. Modul VHF: chat ON4KST dan aircraft scatter

Modul VHF adalah program kedua, **YA-CONTEST-VHF**, untuk layar kedua selama kontes VHF/UHF. Modul ini dipasang bersama YA-CONTEST (di menu Start: «YA-CONTEST VHF») tetapi hanya berjalan jika YA-CONTEST sudah berjalan: jika tidak, muncul peringatan lalu tertutup. Hanya satu yang bisa terbuka pada satu waktu: jika dibuka lagi, sebuah pemberitahuan mengatakan bahwa modul sudah ada. Dengan begitu program utama tetap ringan. Pada kontes VHF yang memakai salah satu band stasiun kerja ini, modul terbuka sendiri, tanpa mengambil alih keyboard, dan tertutup bersama program. Pada kontes yang juga memiliki band HF, modul baru terbuka saat radio pindah ke salah satu band itu dari 50 MHz ke atas. Jika Anda sendiri yang menutupnya, ia tidak kembali sampai Anda berganti kontes. Modul juga dibuka dari **Visualizza › Apri il modulo VHF** (Tampilan › Buka modul VHF); dimatikan dari **Impostazioni › Modulo VHF da solo nei contest VHF** (Pengaturan › Modul VHF otomatis di kontes VHF).

> ℹ Catatan: Koneksi antara kedua program bersifat lokal (127.0.0.1, port 12071). Diaktifkan di **Impostazioni › Rete… › Collegamento modulo VHF** (Pengaturan › Jaringan… › Koneksi modul VHF) (bawaan aktif).

### Yang diambil dari YA-CONTEST

- callsign dan locator Anda, kontes dan band-bandnya;
- log: siapa saja yang sudah Anda hubungi dan di band mana;
- band radio;
- callsign yang sedang Anda ketik di kolom: jika ada di chat, ia menjadi stasiun pilihan.

Dari modul Anda dapat mengirim callsign pilihan ke YA-CONTEST (**Metti nel campo** (Taruh di kolom), atau klik ganda pada pengguna) dan memutar rotator ke arahnya (**Gira il rotore** (Putar rotator)); dari sked juga frekuensi dan mode-nya (lihat **Sked** di bawah). Lokator masuk sebagai usulan, untuk dikonfirmasi. Jika di kolom ada QSO lengkap yang belum dicatat, perintah pertama memperingatkan dan yang kedua dijalankan; saat memancar perintah tidak dijalankan.

### Penyiapan terpandu modul VHF

**Procedura guidata** (Penyiapan terpandu), di samping **Impostazioni…** (Pengaturan…), menyiapkan modul halaman demi halaman: koneksi, chat, peringatan, pesawat, antena, tur dengar, medan dan tropo, panadapter, fungsi opsional. Yang ditampilkan hanya halaman yang berguna untuk band kontes dan perangkat yang terhubung; **Mostra tutto** (Tampilkan semua) menampilkan semuanya.

- **Avanti** (Lanjut) mengonfirmasi dan menyimpan halaman; **Salta** (Lewati) membiarkannya seperti semula.
- **Finisci dopo** (Selesaikan nanti; atau Esc) keluar dan mempertahankan yang sudah Anda konfirmasi; **Annulla** (Batal) mengembalikan semuanya seperti semula.
- **Prova la chat** (Uji chat) dan **Prova le fonti** (Uji sumber) hanya dimulai dengan klik.
- Pertama kali, sebuah baris di atas mengusulkannya, tidak pernah selama kontes: **Comincia** (Mulai) membukanya, **Togli questa riga** (Hilangkan baris ini) menghilangkannya untuk seterusnya.

### Chat ON4KST

Diperlukan akun di on4kst.org (callsign dan kata sandi). Tuliskan di **Procedura guidata** (Penyiapan terpandu) atau di **Impostazioni…** (Pengaturan…) modul; kata sandi dikirim tanpa enkripsi, jadi gunakan satu yang khusus untuk chat. Ruang dipilih otomatis berdasarkan band (50/70 MHz, 144/432 MHz, gelombang mikro…) atau secara manual, dan selalu tertulis di bilah status. Jika Anda berganti band dan diperlukan ruang lain, muncul **Passa a …** (Pindah ke …): ruang hanya berganti jika Anda menekannya.

- Di kiri pesan-pesan: oranye untuk Anda, kuning dari stasiun pilihan, abu-abu milik Anda.
- Di kanan para pengguna dengan locator, jarak IARU dalam km, azimut, jendela aircraft scatter berikutnya (✈) dan band yang sudah dihubungi. **Hijau** untuk yang masih perlu dihubungi di band saat ini, **abu-abu** untuk yang sudah; miring untuk yang sedang tidak ada. **Nascondi già collegati** (Sembunyikan yang sudah dihubungi) menghapus mereka dari daftar. Banyak orang menulis band di namanya («Ronny 2m-9cm», «23/13/6/3», «SWL»): modul menampilkannya setelah «+», dan menampilkan dengan **biru muda** mereka yang hanya menyatakan band lain. Di atas daftar Anda memilih urutan (callsign, azimut, jarak), jarak maksimum dalam km, **Nascondi assenti** (Sembunyikan yang tidak hadir) dan **Solo questa banda** (Hanya band ini); yang tidak menyatakan band selalu tetap di daftar.
- **Enter** mengirim pesan; dengan **Diretto a …** (Langsung ke …) aktif, pesan menjadi «/cq NOMINATIVO …» hanya untuk stasiun yang tertulis di sebelahnya. Callsign itu Anda sendiri yang mengubahnya dengan memilih stasiun; selama Anda mengetik ia tidak berubah sendiri, bahkan jika di YA-CONTEST Anda menaruh callsign lain di kolom.
- **Tombol pesan siap pakai** (Sked sekarang, Saya panggil, Tunggu, Terima kasih…) menulis teksnya di baris: Anda yang membaca ulang dan mengirimnya. Tombol-tombol ini diubah di **Impostazioni…** (Pengaturan…), satu per baris, «label | teks», paling banyak 12; di teks berlaku `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}`, dan `{TIME+10}`. Daftar kosong = tanpa tombol.
- Saat kontes, jika pesan memuat data QSO (laporan dengan nomor atau lokator), sebuah peringatan memberi tahu, karena banyak peraturan melarang menyampaikannya lewat chat; untuk mengirimnya diperlukan Enter kedua.
- Jika Anda sedang membaca pesan lama, daftar tidak bergeser: **↓ N nuovi** (↓ N baru) membawa ke paling bawah.
- Saat seseorang menulis kepada Anda, atau chat terputus, muncul strip kuning juga di YA-CONTEST: **Rispondi** (Jawab; Alt+O) menyiapkan jawaban. Jika di kotak sudah ada pesan untuk stasiun lain, pesan itu tetap di sana, dan modul memberi tahu: kirim atau hapus dulu, lalu jawab.

> ⚠ Perhatian: Modul tidak pernah menulis di chat dengan sendirinya: setiap pesan berasal dari Anda.

### Sked

Di bawah daftar pengguna ada panel **Sked**. Modul membaca pesan antara Anda dan stasiun lain (langsung, atau publik yang memuat callsign Anda) dan mengenali usulan sked dengan frekuensi dan waktu, misalnya «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Ia memahami kata-kata sked (usulan, konfirmasi, «terima kasih atas QSO-nya», pembatalan, «5 menit lagi», «sekarang») dalam bahasa Inggris, Italia, Jerman (juga Swiss, Austria, dan Luksemburg), Prancis (juga Belgia), Belanda/Flam, Denmark, Swedia, Norwegia, Islandia, Finlandia, Estonia, Latvia, Lituania, Polandia, Ceko, Slowakia, Slovenia, Kroasia, Serbia, Bosnia, Montenegro, Makedonia, Bulgaria, Rusia, Ukraina, Belarus, Rumania, Hongaria, Albania, Yunani, Turki, Spanyol, Katalan, Galisia, Basque, Portugis, Malta, Irlandia, Wales, Georgia, dan Armenia (juga yang ditulis dengan huruf Latin dan tanpa aksen). Untuk setiap sked: waktu UTC, callsign, lokator (dari pesan atau dari daftar pengguna), frekuensi, band, mode, dan status.

| Status | Kapan |
|---|---|
| proposto (diusulkan) | salah satu dari dua stasiun mengusulkan frekuensi dan waktu |
| confermato (dikonfirmasi) | sudah datang «ok», «cfm», «rr», «va bene»… (juga dalam pesan yang sama dengan usulannya) |
| fatto (selesai) | QSO dengan stasiun itu di band itu ada di log YA-CONTEST, atau di chat sudah datang «tnx qso» |
| scaduto (kedaluwarsa) | sudah lewat 15 menit dari waktu yang disepakati tanpa QSO |
| dibatalkan | salah satu dari keduanya membatalkan lewat chat |

- Tiga menit sebelumnya (diubah di **Impostazioni…** (Pengaturan…)) dan pada waktunya muncul strip kuning, di sini dan di YA-CONTEST, yang tetap ada sampai Anda menjawab: **Vai** (Pergi; Alt+O), **Aspetta** (Tunggu) 2, 5 (Alt+P), atau 10 menit, atau ✕ (Alt+X). Baris sked menjadi **oranye**, dan pada waktunya **ungu** selama dua menit. Dengan **Suono** (Suara) terdengar juga bunyi peringatan sistem.
- Yang memberi peringatan adalah sked yang sudah dikonfirmasi dan usulan dari orang lain, bukan ajakan Anda yang belum dijawab: itu tetap kuning dan hilang 5 menit setelah waktunya.
- Peringatan juga muncul jika dua sked berjarak kurang dari 5 menit, atau jika setelah 5 menit QSO belum ada: **Sposta …** (Geser …) dan **Riprova…** (Coba lagi…) menyiapkan pesannya, Anda yang mengirim.
- **Vai** (Pergi) (atau klik ganda pada baris, atau Enter): YA-CONTEST pindah ke frekuensi sked (yang sebenarnya: transverter diurus oleh program), menyetel mode, menaruh callsign dan lokator di kolom dan, bila **Gira il rotore** (Putar rotator) aktif dan rotator sudah dikonfigurasi, memutar antena ke arah stasiun. **Shift+klik** pada Vai (atau item menu klik kanan) memutar lewat jalur panjang. Saat memancar, **Vai** (Pergi) tidak melakukan apa-apa dan peringatannya tetap ada.
- **Nuovo…** (Baru…), **Modifica…** (Edit…) dan **Elimina** (Hapus) (atau tombol Del) dipakai untuk sked yang disepakati lewat suara, telepon, atau chat lain. Dengan klik kanan Anda juga dapat mengubah statusnya.
- Sked disimpan per sesi, di folder `sked` di profil: saat membuka kembali log yang sama, daftarnya muncul lagi.

> ℹ Catatan: Pengenalan dilakukan dengan hati-hati: pesan tanpa frekuensi di dalam band kontes, atau tanpa waktu atau kata sked (sked, QRV, pse, try, ok…), tidak menghasilkan apa-apa. Jika ada sked yang terlewat, tambahkan dengan **Nuovo…** (Baru…).

### Aircraft scatter

Setelah stasiun dipilih, modul mencari pesawat yang dalam 15 menit ke depan melintas di atas cakrawala radio kedua stasiun, dekat jalurnya (koridor 25 km). Untuk masing-masing ditampilkan awal, durasi, penerbangan, flight level, jarak dari jalur, dan elevasi yang terlihat dari Anda dan dari DX. Ungu untuk jendela yang terbuka sekarang, merah untuk yang terbuka dalam 3 menit. **Testo AS in chat** (Teks AS ke chat) menyiapkan pesan dengan jam pantulan terkuat antara 2 dan 15 menit lagi, untuk dibaca ulang lalu dikirim; baris **Da proporre** (Untuk diusulkan) menyebutkan pesawat mana dan pukul berapa.

**Pemberitahuan pantulan.** Satu menit sebelum pantulan terkuat ke arah stasiun yang dipilih, muncul pemberitahuan tanpa suara: **Scrivi in chat…** (Tulis di chat…; Alt+O) menyiapkan pesannya. Antena dan radio tidak bergerak. Dimatikan di **Impostazioni…** (Pengaturan…), bagian **Avvisi** (Peringatan).

**Zona forte** menyatakan berapa detik pesawat lewat sangat dekat dengan garis antara kedua stasiun, tempat pantulan jauh lebih kuat: di tengah lintasan 650 km sekitar 5 km di tiap sisi pada 144 MHz dan 1,7 km pada 432 MHz. **Riflessi laterali (beta)**, dinyalakan di pengaturan, berguna saat gunung menutup garis langsung: menampilkan pesawat di luar garis yang terlihat oleh kedua stasiun. Keduanya harus mengarah ke pesawat, bukan ke stasiun lawan; klik pada baris memutar antena Anda. Rugi punya dua perkiraan, optimistis dan hati-hati, karena pengukuran masih kurang. Gunung hanya diperhitungkan dengan medan Copernicus; saat AirScout aktif daftar ini tidak muncul.

**Rain scatter dan FM.** Di gelombang mikro, ketika sinyal memantul pada hujan, suara di SSB sering terdengar tidak jelas: di FM biasanya lebih mudah dipahami. Peraturan IARU Region 1 mengizinkan CW, SSB, dan FM; kontes lain membatasi FM pada band tertentu, dan program hanya memperingatkan di tempat yang tidak diizinkan (pada Contest Romagna FM berlaku dari 10 GHz ke atas). Laporan untuk sinyal pantulan bisa diakhiri dengan «s», misalnya 59s; dengan «a» jika datang lewat aurora.

Sumber data pesawat, dicoba dengan urutan ini:

| Sumber | Yang diperlukan |
|---|---|
| server VRS (Virtual Radar Server) | alamat, pengguna, dan kata sandi; **Importa il file .feed di AirScout** (Impor berkas .feed AirScout) membacanya dari berkas yang sudah Anda pakai dengan AirScout |
| airplanes.live | sebuah kunci API (paketnya kini berbayar) |
| adsb.fi | tidak ada: data terbuka, hanya untuk penggunaan pribadi |
| OpenSky | client_id dan client_secret akun Anda; permintaan memakai kredit harian |

Kredensial tetap berada di berkas `modulo-vhf.json` profil Anda, di komputer ini: tidak masuk ke log maupun berkas diagnostik.

### AirScout

Jika Anda memakai AirScout karya DL2ALF, aktifkan servernya di opsi AirScout (UDP, port 9872): modul meminta jalur ke stasiun pilihan dan menampilkan pesawat terdekat dengan «potensi»-nya (100 = berguna sekarang, 50 = bisa menjadi berguna). **Mostra in AirScout** (Tampilkan di AirScout) membuka jalur di petanya. Jika AirScout tidak menjawab selama 30 detik, modul memakai perhitungan internal.

### Medan (Copernicus)

Tanpa AirScout modul juga dapat memeriksa garis pandang di atas medan, milik Anda dan milik DX ke pesawat, dengan model digital Copernicus (GLO-90, sekitar 90 m; GLO-30 atas permintaan). Petak hanya diunduh jika Anda mengaktifkan **Scarica il terreno Copernicus** (Unduh medan Copernicus) dan hanya di sepanjang jalur; petak disimpan di folder `dem` profil. Di memori, medan memakai paling banyak 300 MB. Di **Impostazioni…** (Pengaturan…), pada **Terreno sul disco** (Medan di disk), terbaca berapa ruang yang dipakai, dan dengan **Svuota** (Kosongkan) Anda menghapusnya (klik pertama meminta konfirmasi); area yang diperlukan diunduh lagi. Tinggi antena Anda ditulis di **Procedura guidata** (Penyiapan terpandu) atau di **Impostazioni…** (Pengaturan…), tempat faktor k (bawaan 4/3) juga berada.

> ℹ Catatan: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Alat VHF: Tropo, Dalam berkas, Multiband, MS / EME

Di bawah, di samping tab **Aircraft scatter**, ada lima tab bantuan untuk kontes. Pengaturannya ada di bagian bawah **Impostazioni…** (Pengaturan…) modul, pada bagian «Strumenti VHF» (Alat VHF). Yang pertama, **Pengarahan antena**, menunjukkan ke mana sebaiknya antena diputar: ia menjumlahkan km stasiun yang belum dihubungi di tiap arah (chat ON4KST, cluster, sked 10 menit ke depan, dan, dengan bobot kecil, basis data lokator) serta menurunkan peringkat arah yang baru saja didengarkan. **Putar**, atau klik pada mawar kompas, membawa antena ke sana. **Tur dengar** berpindah dari satu arah ke arah lain dengan waktu yang Anda tulis (azimut/detik, mis. `325/60, 0/60`), atau dengan yang diambil **Dari arah terbaik** atau **Dari subgrid terpadat**: ia menunggu saat Anda memancar atau ada callsign di kolom, dan dijeda jika antena diputar dengan cara lain. Perhentian di dalam sektor terlarang dilewati. Saat Anda memanggil CQ antena tidak bergerak sendiri, bahkan dalam jeda, dan tur berlanjut satu menit setelah CQ terakhir. Dengan **Putar juga saat saya memanggil CQ, setiap N CQ** (bawaannya mati, N = 3) tur melakukan N CQ per arah, mendengarkan selama seluruh jeda setelah yang terakhir, lalu berputar; CQ otomatis menunggu sampai antena tiba, paling lama satu setengah menit. Jika Anda sendiri menekan F1, CQ langsung dikirim. Di samping tiap perhentian ada kota dan subgrid 6 karakter dengan stasiun terbanyak di arah itu (mis. «Roma JN61FU 23, JN61GV 23»), dihitung dari basis data robot IARU (iaru.oevsv.at) dalam 750 km dari Anda; jaraknya diubah di **Subgrid dalam radius km**. **Semua subgrid** membuka daftar lengkap, per grid dan untuk semua negara: satu klik memutar antena ke sana. Di bawahnya ada langkah **±1, ±2, ±5 dan ±10** derajat, **putar bebas** ke dua arah, dan **STOP**. Dengan **Perhitungkan prakiraan tropo**, stasiun lebih dari 200 km diberi bobot lebih di arah yang tropo-nya terbuka. Berlaku dari 144 MHz ke atas; di 50 dan 70 MHz dengan kotaknya sendiri; di HF mati. Tanpa rotator, ia tetap menjadi pengingat untuk memutar manual.

**Tropo** — prakiraan propagasi troposfer untuk 72 jam ke depan, dihitung dengan mesin **LIVETROPOVHF** karya IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): peta indeks tropo dari William Hepburn (dxinfocentre.com) dan F5LEN (tropo.f5len.org) dibaca warna demi warna dan disampel sepanjang lingkaran besar dari lokator Anda ke negara-negara utama (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Afrika Utara…). Di kotak di samping **Segarkan** dipilih sumbernya: kedua peta atau salah satu saja, atau **mandiri (GFS)**, yang menjadi bawaan: prakiraan «mandiri» milik LIVETROPOVHF yang dihitung modul dari profil model GFS (NOAA). Cakupannya sekitar 1000 km di sekeliling grid 4 karakter Anda, tiap 3 jam selama 3 hari, dengan indeks 0 sampai 10 yang sama, untuk 144 MHz. Sekitar 1,5 MB diunduh dalam satu setengah menit, jika pengunduhan aktif, pada setiap run baru model (empat kali sehari); jika NOAA tidak merespons, dicoba Open-Meteo. Duct tipis dekat permukaan tanah bisa terlewat.

- Tabel memiliki satu baris per arah (azimut dan jarak) dan satu kolom setiap 6 jam; angkanya adalah indeks rata-rata di sepanjang lintasan, dengan warna legenda Hepburn. «Fino a» (Sampai) adalah jarak sejauh rata-ratanya tetap 3 atau lebih.
- Mawar di kiri menampilkan arah yang sama pada jam yang dipilih di **Ora** (Jam): jari-jari berwarna mencapai sejauh saluran tetap terbuka.
- Di atas, pembukaan terbaik yang diperkirakan, dengan azimut tujuan antena dan band yang patut dicoba (indeks 2–4: 144; 4–6: juga 432; 6–8: juga 1296; mulai 8: duct, juga gelombang mikro), dibatasi pada band kontes.
- Klik pada sebuah baris (atau jari-jari): rincian dan **Gira il rotore** (Putar rotor) ke arah itu.
- Peta diunduh seperti yang dilakukan LIVETROPOVHF (halaman yang sama, file yang sama, setiap 6 jam) dan disimpan di folder `tropo` profil: jika modul dibuka lagi dalam 6 jam, peta tidak diunduh ulang. Jika koneksi putus di tengah jalan, untuk jam yang kurang tetap dipakai peta sebelumnya dan dicoba lagi setelah satu jam. Jika Anda menunjuk folder **LIVETROPOVHF** yang terpasang dan di sana ada peta terbaru (folder `Dati`), modul memakainya tanpa mengunduh apa pun; **Apri LIVETROPOVHF** (Buka LIVETROPOVHF) menjalankan program untuk peta lengkap dan spot waktu nyata.

**Mappa tropo** (Peta tropo), tombol di bagian atas modul, membuka jendela berisi prakiraan yang dihitung YA-CONTEST dari data model cuaca GFS. Warnanya dari lemah sampai sangat kuat: dengan tanda panah Anda melihat 24 jam ke depan, dengan tombol di atas Anda mengganti band. Jendela ini tidak mengambil keyboard dari kolom QSO dan bisa Anda taruh di mana saja.

Begitu terbuka, modul sendiri mencari duct, yaitu lapisan udara yang membawa sinyal jauh. Garis hijau ke arah sebuah negara: kemungkinan besar ada duct; oranye: mungkin ada; ungu putus-putus: data tidak cukup; abu-abu tipis: tidak ada duct. Garis hijau atau oranye yang putus-putus berarti duct datang kemudian, pada jam yang tertulis di bawah negara itu. Dengan klik pada sebuah negara, di bawah terbaca di antara ketinggian berapa duct berada, apakah antena Anda ada di dalamnya, pada jam berapa (UTC), dan di band mana. **Gira a…** (Putar ke…) memutar antena; antena tidak pernah bergerak sendiri.

Pada kali pertama diperlukan sekitar dua menit untuk mengunduh data, dan Anda bisa membatalkannya; sesudah itu paling banyak sekali setiap 6 jam. Di **Impostazioni…** (Pengaturan…), pada bagian «Strumenti VHF» (Alat VHF), Anda mematikan tombolnya, pencarian otomatis, atau pengunduhan, dan menulis ketinggian tanah: jika kosong, yang dipakai adalah ketinggian medan yang sudah diunduh atau, jika tidak ada, ketinggian dari model, yang di dekat pantai dan pegunungan bisa jauh dari kenyataan. Sel grid berukuran sekitar 100 km: prakiraan menunjukkan di mana sebaiknya mencoba, tidak menjamin kontak.

> ℹ Catatan: Indeks ini adalah prakiraan model: selalu pastikan dengan beacon dan spot dari cluster.

**Dalam berkas** — siapa yang saat ini berada di dalam lobus antena. Azimut berasal dari rotator YA-CONTEST (dengan **Segui il rotore** (Ikuti rotator)); tanpa rotator Anda memilihnya secara manual. Lebar berkas per band diatur di **Impostazioni…** (Pengaturan…) (bawaan 30° di 144, 20° di 432, 12° di 1296). Selama modul terbuka, nilai ini juga berlaku untuk peringatan «di luar berkas» di YA-CONTEST.

- Sumber: pengguna chat ON4KST (tebal), spot cluster mulai 50 MHz ke atas dengan lokator (dari komentar atau dari basis data), basis data lokator (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, dari folder yang sama dengan YA-CONTEST).
- Abu-abu untuk yang sudah Anda hubungi di band saat ini, oranye dengan ★ untuk kotak baru; di bawah daftar kotak baru di arah itu. Urutan menurut poin (yang baru dulu) atau menurut jarak.
- Klik pada sebuah baris memasukkan callsign dan lokator ke kolom YA-CONTEST.

**Multiband** — setelah setiap QSO muncul band-band kontes yang lebih tinggi dengan stasiun itu: sudah dikerjakan atau belum, di mana stasiun itu tercatat aktif (chat ON4KST sekarang, basis data EME/GHz, log kontes sebelumnya di folder log) dan poinnya (km IARU). Klik sebuah band untuk menyiapkan pesan (bawaan «QSY 432.200?», dapat diubah). **Invia in chat e crea gli sked** (Kirim di chat dan buat sked) mengirimkannya secara pribadi di chat ON4KST dan menambahkan ke daftar Sked satu entri untuk setiap band yang belum (yang pertama 3 menit lagi, lalu setiap 3 menit); **Solo sked** (Hanya sked) tidak menulis di chat. Band yang dinyatakan stasiun dalam namanya di chat ditandai «dichiarata in chat» (dinyatakan di chat).

**MS / EME** — tulis lokator stasiun lawan (atau pilih stasiun di chat).

- Di kiri, puncak berikutnya dari hujan meteor utama (Quadrantid, Lyrid, Eta Aquarid, Arietid dan Zeta Perseid siang hari, Delta Aquarid Selatan, Perseid, Draconid, Orionid, Leonid, Geminid, Ursid), dengan tanggal dihitung setiap tahun dari bujur matahari dan ZHR dari kalender IMO (International Meteor Organization). Klik sebuah hujan meteor untuk memilihnya.
- Di tengah, jam demi jam, posisi radian dilihat dari titik tengah lintasan dan perkiraan hasilnya (kuning untuk jam terbaik): radian harus di atas cakrawala, sebaiknya pada ketinggian sedang dan di samping lintasan. Sisi menunjukkan ke arah mana antena digeser beberapa derajat.
- Di kanan Bulan (azimut dan elevasi dari Anda dan dari stasiun lawan) dan jendela EME 48 jam ke depan, yaitu saat Bulan berada di atas elevasi minimum (bawaan 5°) dari kedua stasiun. Posisi Bulan berasal dari LIVETROPOVHF (ketelitian sekitar 0,3°). Di bagian atas ada juga Doppler gema Anda sendiri dan Doppler dengan stasiun lawan, serta **Ikuti Bulan**, yang membuat rotator YA-CONTEST mengikutinya (bab 10, «Rotator»).

### Panadapter di modul VHF

Tab **Panadapter** (di bawah, di samping **Aircraft scatter**) menampilkan panadapter yang sama dengan YA-CONTEST — spektrum, waterfall, zoom, skala tetap, warna, label dari cluster, chat ON4KST (ungu) dan skimmer — tetapi di layar kedua, bersama chat. **Stacca in una finestra** (Lepaskan ke jendela) memindahkannya ke jendela terpisah; saat jendela itu ditutup, panadapter kembali ke tab.

- **Hanya satu program pada satu waktu yang memakai SDR.** **Apri il panadapter** (Buka panadapter) meminta SDR dari YA-CONTEST: di sana panadapter (dan penerimaan CW dari SDR) ditutup dan SDR dibuka di modul. Jika Anda membuka lagi panadapter di YA-CONTEST, modul menutup miliknya dan SDR kembali ke program utama; saat modul ditutup SDR menjadi bebas. Agar SDR selalu tetap di program utama, hapus centang **Panadapter nel modulo VHF** (Panadapter di modul VHF) di **Impostazioni › Radio, keyer e audio… › Panadapter** (Pengaturan › Radio, keyer, dan audio… › Panadapter): modul menerima penolakan beserta alasannya.
- **Sumber dan pengaturan** (SDRplay, IC-7610, TCI, atau ExtIO, gain, transverter, soket IF radio, pergeseran dan inversi IC-7610, kanal dan ambang skimmer) tetap milik YA-CONTEST: modul menerimanya melalui koneksi. Dari modul hanya dapat dipilih kecepatan waterfall, perataan, warna, skala, spot, dan skimmer.
- **Klik dijalankan oleh YA-CONTEST**: klik = QSY, klik kanan = split (TX pada frekuensi yang diklik; klik kanan pada garis merah = split mati), klik pada label = QSY dan callsign di kolom seperti di band map. Berlaku aturan yang sama dengan program utama: tidak ada pemancaran di segmen beacon, tidak ada perintah selama memancar.
- **Skimmer CW dan RTTY**: berjalan di modul pada I/Q yang diterima modul, masing-masing dengan kotaknya sendiri; callsign masuk ke band map YA-CONTEST (SKM, beacon berwarna amber) dan kembali ke panadapter sebagai label.

**IC-7610 di atas 50 MHz.** IC-7610 menerima sampai 60 MHz (HF dan 6 m). Mulai 4 m ke atas (70, 144, 432 MHz…) diperlukan transverter radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Pengaturan › Radio, keyer, dan audio… › Transverter › Tabel per band…)): skala lalu menampilkan frekuensi sebenarnya (IF + osilator) dan klik dikembalikan ke IF. Jika transverter tidak ada, atau osilatornya tidak membawa band ke dalam cakupan radio, di tempat skala muncul peringatan «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 di atas 50 MHz: perlu transverter untuk band …) dengan tombol **Apri le impostazioni…** (Buka pengaturan…) (membuka tab Transverter di YA-CONTEST); skimmer berhenti selama skala belum benar. Aturan yang sama berlaku di panadapter YA-CONTEST.
