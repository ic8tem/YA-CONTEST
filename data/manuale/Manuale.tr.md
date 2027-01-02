# YA-CONTEST - Kullanım kılavuzu

## 1. YA-CONTEST nedir

YA-CONTEST ("Yet Another CONTEST logger"), IC8TEM tarafından yazılmış, HF ve VHF amatör telsiz yarışmaları için bir logger'dır. Windows (Windows 7 SP1'den Windows 11'e), Linux ve macOS üzerinde çalışır; C# ile .NET 8 ve Avalonia kullanılarak yazılmıştır. Özgür yazılımdır: GNU General Public License v3.0 veya sonrası.

Programın **tek bir penceresi** vardır ve ekrana uyum sağlar: 1024×768 dizüstü bilgisayardan 1920×1080 ve üzeri monitöre kadar. Pencerenin içinde log, değişimle birlikte çağrı işareti alanı, F1–F12 makroları, check partial, skor, cluster, harita, RTTY ve CW'de alınan metin ve şelalesi (waterfall) ile WAE'deki QTC paneli bulunur.

Kısaca ne yapar:

| Bölüm | İçerik |
|---|---|
| Yarışmalar | `data/contests/` içinde 435 yarışma tanımı (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, QTC'li WAE, RTTY yarışmaları, VHF IARU ve ARI, QSO party…); N1MM'nin UDC tanımları da içe aktarılabilir |
| Skor | gerçek zamanlı: tekrarlar, çarpanlar, çağrı işaretinin her banttaki durumu, mesafe ve azimut, rate, ODX |
| Giriş | N1MM gibi ESM Enter veya CT/QARTest tarzı, check partial (Master.dta, MASTER.SCP), N+1, call history, lokatörler, kaydetmeden önce değişim kontrolü |
| Telsiz | Hamlib ile CAT (dahili köprülü COM/USB portu veya rigctld), LAN sesli ağ telsizleri Icom ve Kenwood TS-890/TS-990, PTT, TUNE |
| CW | WinKeyer, DTR/RTS hatları, ses tonu veya CAT üzerinden CW; yatay şelaleli CW çözücü ve DeepCW; CW klavyesi |
| RTTY | IonoTTY motoruyla alım (A, B ve C = DeepRTTY çözücüleri), MMTTY gibi dikey şelale, AFC, ATC, tek ton mute, Repeat Match; AFSK veya FSK gönderim |
| SSB | WavPTT'deki gibi işlenen WAV sesli mesajlar (ses düzeyi, filtre, kompresör), harf harf oluşturulan ses, TCI |
| Çevre birimleri | amplifikatörler (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotorlar (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Ağ | skimmer'lı telnet cluster, N1MM gibi UDP, WSJT-X/JTDX/MSHV, çevrimiçi skor, Club Log, QRZ.com, interlock'lu çoklu operatör |
| Dışa aktarma | Cabrillo 3, ADIF, EDI (bant başına bir dosya), CSV, QSL etiketleri, özet; Cabrillo, ADIF ve EDI içe aktarma |
| Log güvenliği | her QSO anında diske yazılır, geri alma, bir klasöre yedek kopya |

**Başlıca katkılar.** RTTY motoru: OK2ZAW'ın IonoTTY'si (GPL-3). C çözücüsü: e04'ün DeepRTTY'si. CW çözücü: IZ0JNY'nin CWKey'i (GPL-3), IC8TEM ile ortak geliştirme; e04'ün DeepCW'si (MIT), ONNX Runtime ile. CAT ve rotorlar: Hamlib (LGPL). Rotor protokolleri ve CALL3, IC8TEM'in YA-ROT'undan. Ağ üzerinden Icom: wfview'den aktarım. Ülkeler: AD1C'nin cty.dat'ı. CQ ve ITU zon sınırları: HB9HIL (MIT). Arayüz: Avalonia; Inter ve Roboto Mono yazı tipleri. İlham: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). Tam liste 19. bölümdedir.

> ⚠ Dikkat: Yarışma listesinde «da verificare» (doğrulanacak) olarak işaretlenen yarışma kuralları, yarışmadan önce resmi kurallarla karşılaştırılmalıdır.

## 2. Kurulum ve ilk çalıştırma

### Paketler

.NET kurmaya gerek yoktur: her paket zaten her şeyi içerir.

| Paket | Sistem | Notlar |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bit | Hamlib dahil, DeepCW ile |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bit | aynı paketin kurulum programı |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bit | Hamlib dahil, DeepCW ile |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib dahil, DeepCW ile |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 ve sonrası, 32 bit | .NET 6, Hamlib dahil, **DeepCW olmadan**. İnternet bağlantıları TLS 1.2 kullanır: Windows 7'de denenmedi |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 ve sonrası | aynı paketin kurulum programı. İnternet bağlantıları TLS 1.2 kullanır: Windows 7'de denenmedi |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 ve sonrası, 64 bit | .NET 6, Hamlib dahil, **DeepCW olmadan**. İnternet bağlantıları TLS 1.2 kullanır: Windows 7'de denenmedi |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bit | Hamlib `libhamlib4` paketinden |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib `libhamlib4` paketinden |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib `libhamlib4` paketinden, **DeepCW olmadan** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **DeepCW olmadan** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib Homebrew'dan; imzasız uygulama |

Paketler, projenin GitHub'daki *Releases* sayfasındadır.

**Windows.** Zip ile: klasörü açın ve `YA-CONTEST.exe` dosyasını çalıştırın. Kurulum programı ile: sayfaları izleyin (İtalyanca, İngilizce veya İspanyolca); masaüstü simgesini seçebilirsiniz. Kurulum programı yönetici izni ister ya da yalnızca sizin için kurulum yapar.

**İlk kurulumda Windows uyarısı.** Windows için YA-CONTEST'in ücretli dijital imzası yoktur. Windows ilk seferinde «bilinmeyen yayımcı» ibaresiyle «Windows kişisel bilgisayarınızı korudu» uyarısını gösterebilir. Programı yalnızca resmî sayfadan indirin: `https://github.com/ic8tem/YA-CONTEST/releases`. Oradan aldıysanız **Ek bilgi**'ye ve ardından **Yine de çalıştır**'a basın. Dosyanın yayımlanan dosya olduğundan emin olmak için dosyanın klasöründe Komut İstemi'ni açıp `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256` yazın: çıkan sayı, aynı sayfadaki `SHA256SUMS.txt` içinde dosya adının yanında yazan sayıyla aynı olmalıdır. Farklıysa dosyayı açmayın ve yeniden indirin.

**Linux.** Açın ve `./YA-CONTEST` dosyasını çalıştırın. Telsiz için `libhamlib4` paketi gerekir; seri portlar için kullanıcınızın `dialout` grubunda olması gerekir.

**macOS.** Açın; uygulama imzasız olduğundan sistem ilk açılışta onay ister. Hamlib, Homebrew ile kurulur. `.dmg` → YA-CONTEST.app → `/Applications`.

### Veri klasörleri

Ayarlar, loglar ve veritabanları program klasöründe değil, profil klasöründe bulunur:

| Sistem | Profil klasörü |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux ve macOS | `~/.config/YA-CONTEST` |
| Taşınabilir sürüm | program klasörü içinde `profilo` |

Profil klasörünün içinde:

| Dosya veya klasör | İçerik |
|---|---|
| `impostazioni.json` | tüm ayarlar |
| `impostazioni.buona.json` | ayarların son başarılı açılışta alınan kopyası: dosya bozulursa kendiliğinden kullanılır |
| `impostazioni.illeggibile-DATA.json` | bir kenara konmuş bozuk dosya |
| `edi-scritti.json` | elle değiştirilmiş EDI dosyalarını tanımaya yarar |
| `log` | loglar (`.yalog`) ve günün çözülmüş metni (`decodifica_AAAAMMGG.txt`) |
| `dati` | veritabanları: Master.dta, MASTER.SCP, call history, CALL3, VHF dosyaları |
| `voce` | oluşturulan ses için kaydedilmiş harfler ve rakamlar |
| `WAV` | sesli mesaj dosyaları |
| `contest` | içe aktarılmış yarışma tanımları (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | indirilen cty.dat (programınkinden önceliklidir) |
| `regolamenti.json` | kuralların son kontrolünün sonucu |
| `eccezioni-nominativi.txt` | çağrı işaretlerine sizin verdiğiniz ülkeler («… è di…», … hangi ülkeden…, bölüm 5) |

**Taşınabilir sürüm.** Pakette `portable.txt.esempio` dosyası vardır. Adını `portable.txt` olarak değiştirin: o andan itibaren ayarlar ve loglar programın yanındaki `profilo` klasöründe durur, örneğin bir USB bellekte. Kurulum programı `portable.txt` dosyasını kopyalamaz.

### İlk çalıştırma

1. Her PC'de ilk seferinde **Bande di questa postazione** (Bu istasyonun bantları) açılır: buradan kullanabileceğiniz bantları işaretleyin. Ardından yeni bir kurulumda **Verifica guidata** (Adım adım ayar denetimi) açılır: her seferinde bir adımla çağrı işaretini, telsizi, gönderimi, sesi ve geri kalanı denetler (bölüm 15). Bunu kapattıysanız ve çağrı işareti eksikse **Stazione** (İstasyon) penceresi açılır: çağrı işaretini ve lokatörü yazın.
2. **File › Nuovo contest…** (Dosya › Yeni yarışma…): yarışmayı seçin (bölüm 4).
3. **Impostazioni › Radio, keyer e audio…** (Ayarlar › Telsiz, keyer ve ses…): telsiz bağlantısı, PTT, CW, RTTY, ses.
4. **Impostazioni › Rete…** (Ayarlar › Ağ…): cluster, UDP, çevrimiçi skor.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Ayarlar › Veritabanları › Güncel cty.dat ve MASTER.SCP indir).
6. Ses (fonik) için: **Impostazioni › Macro e messaggi vocali…** (Ayarlar › Makrolar ve sesli mesajlar…).

### Veritabanlarını güncelleme

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati**, `cty.dat` dosyasını country-files.com'dan (AD1C) ve `MASTER.SCP` dosyasını supercheckpartial.com'dan indirir. Dosyalar profile gider; program bunları yarışma sırasında da hemen yeniden okur: ülkeler ve puanlar yeniden hesaplanır, açık log ise geri alma geçmişiyle birlikte olduğu gibi kalır. Alt çubuktaki bir mesaj neyin güncellendiğini söyler. Sizin düzelttiğiniz ülkeler («… è di…», … hangi ülkeden…) korunur.

**Program güncellemeleri.** Her açılışta (15 saniye sonra) ve ardından her 6 saatte bir YA-CONTEST, GitHub'da daha yeni bir sürüm olup olmadığına bakar. Varsayılan olarak her şeyi kendisi yapar ve **yarışma sırasında asla**: yarışmada hiçbir şey aramaz ve indirmez, bitmesini bekler (**Controlla adesso** (Şimdi denetle) her zaman çalışır). Sonra yeni sürümü arka planda indirir, dosyanın yayımlananla aynı olduğunu denetler (GitHub'ın bildirdiği SHA-256), altta bir yazıyla haber verir ve **programı kapattığınızda** kurar; bir sonraki açılışta program zaten güncel olarak açılır. Açık logun yarışması sürüyorsa veya son QSO bir saatten kısa süre önce yapıldıysa hiçbir şey kurmaz ve bir sonraki kapanışı bekler. PC'yi kapatıyorsanız da aynısı geçerlidir. Aynı klasörden YA-CONTEST'in başka bir kopyası veya sizin açtığınız VHF modülü açıksa güncelleme bir sonraki kapanışı bekler: bu durumda modülü programdan önce kapatın. Programın açtığı modül kendiliğinden kapanır. Log, ayarlar ve taşınabilir profil korunur. Aynı seçenekler, kurulum türü ve son denetimin tarihiyle birlikte **Impostazioni › Rete… › Aggiornamento automatico** (Ayarlar › Ağ… › Otomatik güncelleme) içindedir. Güncellemenin nasıl yapılacağı, programı nasıl kurduğunuza bağlıdır:

| Kurulum | Nasıl güncellenir |
|---|---|
| Kurulum programıyla Windows | Kapanışta yeni kurulum programı sessizce başlar (tüm kullanıcılar için kurduysanız Windows yönetici izni ister). |
| .deb paketiyle Linux | Sistemin geri kalanı gibi apt ile: paket YA-CONTEST'in imzalı arşivini kendisi ekler, bu yüzden güncelleme **Yazılım Güncelleyici** ile veya `sudo apt update && sudo apt upgrade` ile gelir. Sistemin otomatik güncellemeleri (unattended-upgrades) ona dokunmaz, böylece yarışmanın ortasında değişmez. Bunun yanında program da yapar: yeni paketi indirir ve kapanışta kurar; sistem sizden parolayı ister. apt zaten güncellediyse hiçbir şey sormaz. |
| Linux: `.rpm`, Arch, Slackware | Program yeni paketi indirir ve kapanışta kurar; sistem sizden parolayı ister. |
| Taşınabilir klasör (Windows zip'i, Linux tar.gz'si, macOS zip'i), `.AppImage`, `YA-CONTEST.app` | Kapanışta yeni sürüm eskisinin yerini alır: sizin dosyalarınıza (profil, portable.txt, log) dokunulmaz. Bir şey ters giderse önceki sürüm kendiliğinden geri gelir. `.AppImage` ve `YA-CONTEST.app` ile eskisi, yenisi açılana kadar, adı `.vecchio` ile biter halde yanında kalır: yenisi başlamazsa onu silin ve addan `.vecchio` ekini kaldırın. Klasörün yazılabilir olması gerekir; değilse sürüm sayfası açılır. |

**Ne kadar sürer.** Dosyaların değiştirilmesi genellikle birkaç saniyelik iştir; yavaş veya yüklü bir PC'de birkaç dakika sürebilir. Bu sırada YA-CONTEST'e çift tıklarsanız hemen açılmaz: işin bitmesini bekler ve kendiliğinden, yalnızca bir kez açılır.

**Güncelleme yarıda kesilirse** (elektrik, antivirüs), ister klasörle ister Windows kurulum programıyla olsun, YA-CONTEST ilk açılışta önceki sürümü geri koyar, yeniden açılır ve size bunu söyler. Hiç açılmıyorsa klasöründe `RIPRISTINA-YA-CONTEST.cmd` dosyasını bulursunuz (Linux ve Mac'te `ripristina-ya-contest.sh`): çift tıklayın, önceki sürüm geri gelir. Bu dosya yalnızca yeni sürüm düzgün açılana kadar vardır. Kurulum programıyla kurulduysa Windows da yeniden oturum açtığınız ilk seferde önceki sürümü kendiliğinden geri koyar; tüm kullanıcılar için kurduysanız yönetici izni isteyebilir.

> ℹ Not: Windows yolunda aksanlı bir harf varsa (örneğin kullanıcı «Nicolò»), 0.9.9'a kadar otomatik güncelleme kurulmuyordu: bu sürümü elle indirin, sonrakiler kendiliğinden gelir.

**Aiuto › Aggiornamenti del programma** (Yardım › Program güncellemeleri) şunları içerir: **Controlla adesso** (Şimdi denetle); **Installa ora l'aggiornamento scaricato (e riapri)** (İndirilen güncellemeyi şimdi kur ve yeniden aç); **Torna alla versione precedente…** (Önceki sürüme dön…); **Controllo automatico all'avvio e ogni 6 ore** (Açılışta ve her 6 saatte otomatik denetim) evet/hayır; **Scarica da solo e installa alla chiusura** (Kendiliğinden indir ve kapanışta kur) evet/hayır («hayır» ile şunu soran bir pencere açılır: **Installa ora e riapri** (Şimdi kur ve yeniden aç), **Alla chiusura** (Kapanışta), **Più tardi** (Daha sonra), **Salta questa versione** (Bu sürümü atla)); **Anche le versioni di prova** (Deneme sürümleri de) evet/hayır («hayır» ile yalnızca resmî sürümler gelir).

**Önceki sürüme dönmek.** Yeni bir sürüm size uymuyorsa **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Yardım › Program güncellemeleri › Önceki sürüme dön…) daha önce kullandığınız sürümü indirir, denetler ve geri koyar; log ve ayarlar korunur. Vazgeçilen sürüm artık kendiliğinden kurulmaz: program bir sonrakini bekler. İnternet gerekir ve 0.9.5'in altına inilmez. Yeni sürümle log açtıysanız önce kopyalarını alın. Linux paketlerinde program dosyayı indirir ve yazmanız gereken komutu verir.

**Linux paketleri.** Parolayı YA-CONTEST değil sistem ister (polkit, `pkexec` komutu). İptal ederseniz, parola yanlışsa veya sistem meşgulse önceki sürüm kalır ve program bunu bir kez söyler; o sürüm kendiliğinden yeniden önerilmez. **Impostazioni › Rete… › Aggiornamento automatico** (Ayarlar › Ağ… › Otomatik güncelleme) içinde nedeni ve elle verilecek komutu bulursunuz; yeniden denemek için: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Yardım › Program güncellemeleri › Şimdi denetle). `pkexec` yoksa paket indirilir ve o komutla siz kurarsınız. Paketlerin bu şekilde kurulamadığı yerlerde (örneğin Fedora Silverblue) sürüm sayfası açılır.

> ℹ Not: `.rpm`, Arch ve Slackware ile otomatik güncelleme, bu özelliği içeren sürümden itibaren başlar: onu elle kurarsınız, sonrakiler kendiliğinden gelir. Linux paketlerinin programdan kurulumu henüz gerçek sistemlerde denenmemiştir.

Linux'ta apt ile kurmak için (yalnızca bir kez; sonra güncellemeler kendiliğinden gelir):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Ya da `ya-contest_<versione>_amd64.deb` dosyasını sürüm sayfasından indirip `sudo apt install ./ya-contest_<versione>_amd64.deb` ile kurun: arşiv ilk seferde kendiliğinden eklenir; sonradan kaldırırsanız geri gelmez. Komutlar `ya-contest` ve `ya-contest-vhf`'dir; iki öğe de uygulama menüsündedir (Amatör Telsiz). Her şeyi kaldırmak için: `sudo apt purge ya-contest`.

**Dahili veritabanları.** Paket zaten `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (VHF lokatörleri) ve `vhfdb_eme_ghz.txt` (EME ve GHz) dosyalarını programın `data/db` klasöründe içerir: check partial, N+1 ve lokatörler hemen çalışır. `vhf.csv` ve `MasterVHF.dta`, IARU 1. Bölge'nin Avrupa VHF yarışmaları veritabanından gelir. Profilin `dati` klasöründe aynı adlı bir dosya, dahili olanın yerini alır. İlk açılışta ve sonra her 7 günde bir program güncel `cty.dat` ve `MASTER.SCP` dosyalarını kendisi indirir (sessizce; yalnızca yeni bir şey varsa bir mesaj görünür). IARU robotunun VHF lokatörleri kendiliğinden indirilmez, çünkü site buna programlar için izin vermez: `dati` klasörüne yenisini koyana kadar dahili kopya kalır. Check partial hiçbir veritabanı bulamazsa panelde çözümüyle birlikte bir uyarı görünür.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Ayarlar › Veritabanları › Veritabanı klasörünü aç…) `dati` klasörünü açar. Buraya elle kopyalayabilirsiniz:

| Dosya | Kullanım |
|---|---|
| `*.dta` (Master.dta) | check partial; adında «VHF» geçen dosya VHF veritabanı sayılır |
| `*.scp` (MASTER.SCP) | check partial ve N+1; RTTY'nin C çözücüsü bunu çağrı işaretlerini düzeltmek için kullanır |
| `*history*.txt` | call history: çağrı işaretinin önceden bilinen değişimi. Adı yarışma koduyla başlıyorsa (örn. `CQWWCW_history.txt`) yalnızca o yarışma için geçerlidir |
| `CALL3*` | çağrı işaretlerinin lokatörleri (VHF) |
| `*VHF*.csv` | çağrı işaretlerinin lokatörleri (VHF) |
| `*EME*.txt` | EME istasyonlarının lokatörleri |
| `groups.json`, `dxcc_matches_one_iota.json` | resmî IOTA listesi: grup adı, referans denetimi, önerilen referans (aşağıya bakın) |

Veritabanları açılışta, arka planda okunur; **Impostazioni › Banche dati › Ricarica le banche dati** (Ayarlar › Veritabanları › Veritabanlarını yeniden yükle) onları yeniden başlatmadan tekrar okur.

**IOTA listesi.** iota-world.org'un resmî dosyaları kişisel ve ticari olmayan kullanım içindir; bu yüzden pakette yoktur ve program onları kendiliğinden indirmez. Onları iota-world.org'un **Downloads** sayfasından kendiniz indirin (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): `groups.json` ve `dxcc_matches_one_iota.json` gerekir. Onları `dati` klasörüne koyun (**Elenco IOTA: apri la cartella dove metterlo…**, IOTA listesi: konacağı klasörü aç) ve veritabanlarını yeniden yükleyin. Eksiklerse, IOTA alanı olan bir yarışma açıldığında çözümüyle birlikte bir kez uyarı çıkar; program yine de çalışır, ancak grup adları ve referans denetimi olmadan.

## 3. Ana pencere

Yukarıdan aşağıya:

| Bölge | İçerik |
|---|---|
| Menü çubuğu | File, Modifica, Visualizza, Impostazioni, Aiuto (Dosya, Düzen, Görünüm, Ayarlar, Yardım); sağda yarışma adı, çağrı işareti ve UTC saati; yanında, gerektiğinde, süren mola, banttaki süreler ve yarışma sonuna geri sayım (bölüm 5) |
| Telsiz şeridi | frekans, mod düğmesi, RUN/S&P, TUNE, telsiz durumu; sağda yarışmanın bantlarından bu istasyonun kullandıkları |
| Panel alanı | log, alınan metin, QTC, check partial, puanlar, cluster, harita |
| Giriş satırı | çağrı işareti, değişim alanları, üç bilgi satırı ve gerektiğinde uyarılar ile «Da finire» (Tamamlanacak) QSO'lar; sağda 3 satır × 4 sütun halinde F1–F12 makroları |
| Durum çubuğu | QSO, puanlar, çarpanlar, QTC, ODX, rate; skor; amplifikatör; sağda gönderilen metin ve mesajlar |

### Telsiz şeridi

- kHz cinsinden **frekans**, telsizden okunur. Telsiz artık yanıt vermediğinde «CAT kesildi» yazısıyla kırmızı olur (bölüm 10). Yanında kırmızı olarak «PTT bırakılmadı: telsizi denetleyin» görünebilir (bölüm 10). IC-9700 ile, telsizde SUB seçiliyse alttaki satırda **dinleme 432,200 ⇄** görünür: log, numaralar ve rotor MAIN'de kalır, bir tıklama ikisini değiş tokuş eder. Sonda «?» varsa program iki alıcıdan hangisinin bant değiştirdiğini henüz bilmiyordur (bölüm 10).
- **Mod düğmesi**. Tıklama: yarışmanın modları arasından bir sonraki mod; HF'de, yarışma öngörmese bile RTTY'den de geçilir (bir uyarı QSO'ların 0 puan olduğunu hatırlatır). Sağ tıklama: tüm modlar (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Kuralların öngörmediği bir mod «non previsto dal regolamento: QSO a 0 punti» (kurallarda öngörülmemiş: QSO 0 puan) olarak işaretlenir: bu QSO'lar çarpan vermez ve istasyon doğru modda yeniden çalışılabilir. Yalnızca kullanılan bantta izin verilmeyen bir modun yanında «solo un avviso» (yalnızca uyarı) yazar: QSO yine de kaydedilir. FM ve AM, SSB sayılır.
- **RUN / S&P**. Tıklama: biri ile diğeri arasında geçiş (Alt+U ile de). RUN'da düğme sarıdır. HF'de kendiliğinden de değişir: F1 RUN'a alır, VFO'yu CQ frekansından uzağa çevirince S&P'ye geçilir. **Ctrl+Q** CQ'nun frekansına ve moduna, RUN'a döner (bölüm 5).
- **TUNE**: akort için taşıyıcı (bölüm 10). Akort sırasında düğmenin rengi değişir ve saniyeleri sayar.
- **− 28 WPM +** (yalnızca CW'de, TUNE yanında): fareyle CW hızı, tıklama başına veya tekerlekle 1 WPM; PgUp / PgDn 2 WPM.
- **İstasyon paneli** (isteğe bağlı): şeridin altında bir satır, yalnızca bir rotor (bölüm 10, «Rotorlar») veya IP-TRX-CTRL ile uzak telsiz varsa.
- **Telsiz durumu**: telsiz adı ve bağlantı durumu, split, RIT, keyer ve CW hızı, rotorun azimutu, olası RTTY hataları.
- **Yarışmanın bantları** (sağda, en fazla 10), bu istasyonun kullandıkları arasından (bölüm 15). Kullanılan bant vurgulanır; yazmakta olduğunuz çağrı işareti için diğer bantlar renklendirilir: çarpan, yeni, tekrar (üstü çizili). Bir banda tıklama: o bantta mevcut modda en son kullanılan frekansa, yoksa tipik bir frekansa QSY.

### Durum çubuğu

Solda: `QSO`, `Punti` (puanlar), `Molt.` (çarpanlar), `QTC`, `ODX` (VHF), son 10 QSO üzerinden `Rate`; ardından büyük yazıyla skor, amplifikatörün durumu ve açıksa gürültü azaltma `NR 1,2 %` (kullanılan CPU; tıklama = açar/kapatır). Yeniden dinleme açıkken **↺ 30 s** de vardır (bölüm 9). Sağda: son gönderimin metni (`TX: …` veya fonide `▶ F1 …`) ve 8 saniye sonra kaybolan program mesajları.

### Otomatik yerleşim

**Visualizza › Disposizione pannelli…** (Görünüm › Panel yerleşimi…) «automatica» (otomatik, varsayılan) konumundayken yerleşim, pencere genişliğinin Caratteri e dimensione (Yazı tipleri ve boyut) içinde seçilen boyuta bölünmesine bağlıdır:

| Genişlik | Yerleşim |
|---|---|
| 1200 px'ten az (kompakt) | solda bandmap; sonra log, dijital modlarda altında alınan metin; sağda sekmeler: Check, QTC, Punti, Mappa (Check, QTC, Puanlar, Harita) |
| 1200–1700 px (orta) | solda bandmap; log, sabit Check partial, sekmeler (Mappa, QTC, Punti) |
| 1700 px'ten fazla (geniş) | solda bandmap; ortada log, altında yan yana alınan metin ve QTC; sağda üstte Check, altta sekmeler (haritalı VHF yarışmalarında: sağ üstte büyük harita, altında sekmelerde Check ve Punti) |

VHF yarışmalarında harita isteğe bağlıdır: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Görünüm › VHF yarışmalarında harita: evet/hayır — değiştir) (varsayılan evet).

Sütunlar arasında, sütunları (band map, log, check, puanlar/harita) genişletmek veya daraltmak için fareyle sürüklenen bir ayırıcı vardır; seçilen genişlikler her yerleşim için korunur.

**Testo ricevuto** (Alınan metin) paneli yalnızca dijital modlarda (RTTY, PSK, FT8, FT4) ve çözücü açıkken CW'de görünür. **QTC** paneli yalnızca QTC'li yarışmalarda (WAE) görünür. Lokatörlü yarışmalarda harita, lokatör haritasıdır. Lokatör haritası fareyle sürüklenerek kaydırılır; tekerlek yakınlaştırmayı değiştirir (farenin altındaki nokta sabit kalır); çift tıklama = yeniden kendi lokatörünüze ortalanır. Bir noktaya tıklamak QSO ayrıntılarını 15 saniye gösterir: çağrı işareti, saat, bant, mod, gönderilen ve alınan değişim, km, puan ve bonus. Harita başlığında: **Etichette** (Etiketler) (yer olduğunda karelerin adları) ve **Confini** (Sınırlar) (kıyılar ve devlet sınırları, zon haritalarında da); seçimler korunur. **Stati USA** (ABD eyaletleri) seçimi 50 eyaleti gösterir (Alaska ve Hawaii alttaki kutuda): çalışılanlar yeşil (alınan değişime göre), sayı altta.

**Skor şeridi.** Telsiz şeridinin altında, büyük yazıyla: QSO, puan, çarpanlar (yarışmada varsa), QTC ve rate. Telsiz şeridinde, telsizin durumunun yanında: VHF yarışmalarında **ODX** (çağrı işareti ve km), skor şeridin sağında; HF'de **skor**. Log'da son sütun yeni çarpanları ve bonuslu yarışmalarda (IAC: yeni kare) o QSO ile alınan bonusu gösterir (örn. «bonus +500 JN61»).

**İzin verilmeyen mod veya bant.** Kurallar bulunduğunuz modu o bantta istemiyorsa, alanların altında nedeniyle birlikte çerçeveli bir satır görünür, örneğin «⚠ 2 m FM: …». Bu yalnızca bir uyarıdır: QSO yine de kaydedilir. FM'e 10 GHz ve üstünde izin verilen yarışmalarda o bantlarda uyarmaz. **Tasto Invio** (Enter tuşu) içinde kapatılır (bölüm 15).

**Yarışma sonu.** Son 15 dakikada saatin yanında «Bitime 12 dk», ardından «YARIŞMA BİTTİ» yazar. Sonrasında yapılan QSO'lar logda «(bitişten sonra)» ile kalır ve 0 puandır. Bu yalnızca yarışmanın tarihleri ve süresi kesin olduğunda olur; başlangıç, etkinlik saatlerinde (Ctrl+O) düzeltilir. **Tasto Invio** (Enter tuşu) içinde kapatılır (bölüm 15).

**Log satırları.** Log satırına sağ tıklama o QSO'nun düzenleme penceresini açar (Tamam kaydeder, İptal olduğu gibi bırakır; puan her durumda baştan yeniden hesaplanır). Logun boş kısmına sağ tıklama, kaç satırın görüneceğini seçmek için (tümü, son 5, 10, 15, 20) seçili QSO'ya ait seçenekleri de içeren menüyü açar; bir satırda **Ctrl+sağ tıklama** bu menüyü o QSO için açar. **Visualizza › Righe del log: … — cambia** (Görünüm › Log satırları: … — değiştir) sırayla tümü, son 5, 10, 15, 20 arasında geçiş yapar. Bir sayı seçildiğinde log o satırların yüksekliğini alır, kalan alan alınan metne ve şelaleye gider.

### Özel bölge yerleşimi

**Visualizza › Disposizione pannelli…** içinde **Personalizzata** (Özel) kutusunu işaretleyin ve her panel için bir bölge seçin:

| Bölge | Konum |
|---|---|
| Sinistra (Sol) | soldaki sütun |
| Centro (Orta) | ortanın üst kısmı |
| Centro in basso (Orta alt) | ortanın alt kısmı |
| Destra in alto (Sağ üst) | sağdaki sütun, üstte |
| Destra in basso (Sağ alt) | sağdaki sütun, altta |
| Nascosto (Gizli) | panel görünmez |

| Panel | Varsayılan bölge |
|---|---|
| Log | Centro |
| Testo RTTY/CW (RTTY/CW metni) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Puanlar) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Harita) | Destra in basso |

Aynı bölgedeki birden fazla panel sekmeye dönüşür. Boş bir bölge kaybolur; orta yoksa son sütun kalan alanı alır. Bölgeler arasındaki ayırıcılar fareyle sürüklenir ve ölçüler bir açılıştan diğerine korunur. **Ripristina le zone di serie** (Varsayılan bölgeleri geri yükle) yukarıdaki tabloyu geri getirir.

> ℹ Not: QTC'yi «Nascosto» konumuna koyduysanız, WAE'de Ctrl+Z onu varsayılan bölgesine geri getirir.

### Yazı tipleri ve boyut

**Visualizza › Caratteri e dimensione…** (Görünüm › Yazı tipleri ve boyut…):

| Kutu | Ne yapar |
|---|---|
| Interfaccia (Arayüz) | menüler, paneller, düğmeler ve pencereler için yazı tipi. Varsayılan Inter (dahil, sıfırı çizgili); veya bir sistem yazı tipi |
| Spaziatura fissa (Sabit aralıklı) | çağrı işaretleri, değişim alanları, log, alınan metin için yazı tipi. Varsayılan Roboto Mono (dahil, sıfırı çizgili) |
| Dimensione (Boyut) | 80, 90, 100, 110, 125, 140, 160 %: metin dahil tüm pencereyi büyütür veya küçültür |
| Anteprima (Önizleme) | sabit aralıklı yazı tipiyle bir deneme satırı |

Arayüz yazı tipi tam olarak bir sonraki açılıştan itibaren geçerli olur; boyut ve sabit aralıklı yazı tipi hemen (bazı alanlar bir sonraki açılıştan itibaren).

**Pencere bölümüne göre.** Genel kutuların altında pencerenin her bölümü için bir satırı olan bir tablo vardır: Log, Bandmap ve cluster, Check partial, Alınan metin (RTTY/CW), Puanlar, QTC, Harita ve Giriş satırı (çağrı işareti, değişim alanları ve altındaki bilgi satırları; F1–F12 tuşları hariç). Her biri için **yazı tipini** («come il resto» (geri kalanı gibi) = genel olan) ve bölümün ana metnine göre punto cinsinden **boyutu** seçin (örneğin check partial'daki çağrı işaretleri veya çağrı işareti alanı); «auto» = varsayılan boyut, parantez içinde yazılı. Bölümün geri kalanı (başlıklar, üst bilgiler, alanlar) orantılı olarak büyür veya küçülür; bandmap'te çizilen çağrı işaretleri ve haritanın yazıları da buna dahildir. Önizleme seçimi gösterir; **Ripristina** (Sıfırla) bir satırı «come il resto / auto» değerine döndürür, **Ripristina tutte le sezioni** (Tüm bölümleri sıfırla) hepsini döndürür. Seçimler OK'den hemen sonra, yeniden başlatmadan geçerli olur ve genel Boyut'a (%) eklenir.

**Tema** (Visualizza › Tema menüsü, Görünüm › Tema) NBMODES-IC8TEM'in altı temasından birini seçer: **Chiaro** (Açık), **Notte** (Gece), **Nero** (Siyah), **Pastello azzurro** (Pastel mavi), **Malva** (Ebegümeci) ve **Scia meteorica** (Meteor izi) (Notte, Nero ve Scia meteorica koyudur) ya da ayırma çizgisinden sonra YA-CONTEST'in kendi üç temasından birini; hepsi koyudur ve uzun oturumlar için tasarlanmıştır: **Arancione** (Turuncu: sıcak kahverengi zemin, turuncu kumandalar, altın sarısı uyarılar), **Verde** (Yeşil: koyu yeşil konsol, ikinci seri çarpanlar limon yeşili) ve **Rosso** (Kırmızı: kırmızı vurgulu neredeyse siyah zemin, az mavi ışık: gece için uygun). Üç temada durum renkleri ayırt edilebilir kalır: yeni çağrı işareti açık mavi (Rosso'da soluk altın), yeni çarpan kırmızı, mükerrer gri ve üstü çizili. Nokta kullanılan temayı işaretler; değişiklik yeniden başlatmadan hemen geçerli olur, band map, haritalar ve iletişim pencereleri için de, ve kaydedilir. Varsayılan tema Notte'dir; eski koyu temayı kullananlar Notte'yi, açık temayı kullananlar Chiaro'yu bulur.

### Paneller

**Log.** Sütunlar: UTC, Banda, Modo, Nominativo (Bant, Mod, Çağrı işareti; tekrarlar için «(dupe)» ile), Inviato (Gönderilen), ardından yarışmanın etiketleriyle sütun başına bir alınan alan, Pt (puan) ve Molt. (yeni çarpanlar; QSO birden fazla getiriyorsa «×2», «×3»). Bant sütununda «⚠», CAT kesikken yapılan bir QSO'yu işaretler; «(tamamlanacak)» eksik değişimle kaydedilen bir QSO'yu; «(bitişten sonra)» yarışma bittikten sonra yapılan ve 0 puan değerindeki bir QSO'yu; «(lok. onaylanmadı)» programın önerdiği ve hiç duyulmamış bir lokatörü belirtir. Bir satıra çift tıklama: QSO'yu düzenleme. Bir satıra sağ tıklama: aynısı. Del: bir sorudan sonra seçili QSO'yu siler. **Locatore confermato** (Lokatör onaylandı) ve **… è di…** (… hangi ülkeden…; doğru ülke, bölüm 5) dahil diğer seçenekler için satıra Ctrl+sağ tıklama. Loga tıkladıktan sonra yazmanız yeterlidir: harfler, rakamlar ve Enter çağrı işareti alanına döner.

**Check partial.** Dört grup: MASTER.SCP/Master.dta'dan yazdığınızı içeren çağrı işaretleri (tam eşleşen renkli), **N+1** (bir işaret farklı olan çağrı işaretleri, modun tipik hatasına göre sıralı), **Nel log** (Logda; benzer çağrı işaretli son QSO'lar; mevcut banttakiler gri), **Call history / locatore** (Call history / lokatör). Bir çağrı işaretine tıklama: çağrı işareti alanına gider.

**Banda ve moda göre çarpanlar** (**Visualizza › Moltiplicatori per banda e per modo…** (Görünüm › Banda ve moda göre çarpanlar…) veya **Ctrl+M**): her çarpan türü (ülke, zon, IOTA, il…) için bir tablo içeren bir pencere; çalışılan her değer için, onu zaten çalıştığınız bant ve mod (CW, SSB, DIG) sütunlarında bir onay işareti, altta da toplamlar. Çarpanın bant **ve** mod başına sayıldığı yerlerde, bandın hücresinde modların harfleri vardır: **C** = CW, **S** = SSB, **R** = RTTY (**D** = dijital, yarışma birden fazlasına izin veriyorsa); dolu = yapıldı, soluk = eksik. Fareyle üzerine gelince açık hali okunur. Harfler ARI DX'te de vardır (C, S, R), ancak orada çarpan bant başına yalnızca bir kez sayılır. Her QSO'da kendiliğinden güncellenir; **Cerca** (Ara) kutusu süzer (örn. DL, 14, EU-031). Her tablonun altında özet vardır: olası olanların kaçının çalışıldığı ve küme bilindiğinde eksik olanların listesi (iller, ABD eyaletleri, bölümler ve yarışmanın diğer listeleri; CQ zonları 1–40 ve ITU zonları 1–90); IOTA'da, resmî liste yüklüyse, kıtaya göre sayım (EU, AF, AS, NA, OC, SA, AN). Bant başına sayılan çarpanlar için (örneğin SP DX RTTY'nin powiat'ları, 380 kısaltma) her bant için bir satır da vardır, «20 m: lavorati 12 su 380, mancano 368» (380'den 12'si çalışıldı, 368 eksik): tıklayınca o banttaki eksiklerin listesiyle açılır. Haritada **Isole IOTA** (IOTA adaları) seçeneği çalışılan grupları listedeki tüm grupların üzerinde turuncu gösterir.

**Andamento del rate** (Rate gidişatı) (**Visualizza › Andamento del rate…** (Görünüm › Rate gidişatı…) veya **Ctrl+R**): her QSO'dan sonra (ve her 30 saniyede bir, çünkü son dakikaların rate'i yeni QSO olmadan da değişir) kendiliğinden güncellenen bir pencere. Mükerrerler sayılmaz.

- Üstte QSO/saat cinsinden rate'ler: **ultimi 10 QSO** (son 10 QSO) ve **ultimi 100 QSO** (son 100 QSO) (durum çubuğundaki gibi: QSO'ların sayısı, en eskisinden şu ana kadar geçen süreye bölünür), **ultimi 60 minuti** (son 60 dakika), **ultimi 10 minuti** (son 10 dakika) ve yarışmanın **migliori 60 minuti** (en iyi 60 dakika) ve **migliori 10 minuti** (en iyi 10 dakika) değerleri, bittikleri saatle birlikte.
- Üstteki grafik: her UTC saatinin QSO'ları, **banda**, **moda** göre ya da **run / S&P** olarak ayrılmış (**Barre** (Çubuklar) seçimi). Renkler sabittir ve renkleri iyi göremeyenler için de ayırt edilebilir; sekizden fazla bant veya modda sonuncular «diğerleri»ne girer. Fareyle bir saatin üzerine gelince ayrıntı görünür: QSO, puanlar, yeni çarpanlar, bant/mod dağılımı, run ve S&P, kümülatifler ve varsa aynı saatteki önceki log.
- Alttaki grafik, aynı zaman ekseniyle: kümülatif **QSO**, **QSO puanları** veya **skor** (**Cumulato** (Kümülatif) seçimi). Noktalı çizgi son 60 dakikanın rate'iyle yarışmanın sonuna kadar uzanır.
- **Confronta con** (Şununla karşılaştır): log klasöründen aynı yarışmanın bir logu (genellikle bir önceki yılınki) ya da **Altro file…** (Başka dosya…); kesikli çizgiyle, başlangıçtan itibaren saatlere göre hizalanmış olarak, kümülatif QSO'lar veya puanlarla görünür. **Togli** (Kaldır) onu gizler.
- **Per banda** (Banda göre) ve **Per modo** (Moda göre) tabloları: QSO, puanlar, yeni çarpanlar, toplamdaki pay ve son saatin QSO'ları.
- **Proiezione a fine contest** (Yarışma sonu tahmini): başlangıç (ilk QSO'nun tam saati) ve bitiş (tanım belirtiyorsa yönetmelikteki süreden), ortalama ve güncel rate, güncel rate'le ve ortalama rate'le yarışma sonunda kaç QSO olacağı ve şimdiki çarpanlarla tahmini bir skor (gerçekte çarpanlar hâlâ artar: bu temkinli bir tahmindir).
- **Obiettivo** (Hedef): bir QSO veya puan sayısı yazın; pencere kaç tane eksik olduğunu ve sona kadar hangi rate gerektiğini, güncel rate'le karşılaştırarak söyler. Hedef kaydedilir.

**Punteggio** (Skor). Bant başına QSO, puanlar ve her çarpan türü için bir sütun içeren tablo, ardından toplamlar, skor, formül, (50 MHz ve üstünde) **Media pt** (Ort. puan) (QSO başına puan, kurallardaki hesapla) ve **Media km** (Ort. km) (çarpan ve bonus puanı olmadan gerçek ortalama mesafe) sütunları, tekrarlar, son 10 ve 100 QSO üzerinden rate ve süre.

**Bandmap e cluster** (Bandmap ve cluster). Mevcut bandın spotları (varsayılan olarak son 30 dakikadakiler), tıklanabilir bir frekans cetveli üzerinde (bölüm 11).

**Mappa** (Harita). Panelin açılır menüsünden üç görünüm: **Locatori (VHF)** (Lokatörler), **Zone CQ** (CQ zonları), **Zone ITU** (ITU zonları). Başlangıç görünümü yarışmaya bağlıdır.

- Lokatörler: çalışılmış kareler yeşil, 250, 500, 750 ve 1000 km'de daireler, her QSO için bir çizgi (en uzunu, ODX, sarı), rotor sektörü, aranan istasyon mor küçük kare olarak, altta yazılı ODX. Stazione (İstasyon) içinde kendi lokatörünüz gerekir.
- Zonlar: çalışılmış zonların yeşil, mevcut çağrı işaretinin zonunun sarı gösterildiği dünya haritası; altta «zone lavorate: n/40» (çalışılmış zonlar; veya n/90).

## 4. Yarışma açma ve Cabrillo başlığı

### Yeni yarışma

**File › Nuovo contest…** (Dosya › Yeni yarışma…) yarışma listesini açar. **Cerca** (Ara) kutusuna adın veya Cabrillo kodunun bir kısmını yazın. Bu, yarışma başına bir satırlık bir tablodur: **Data** (Tarih: bir sonraki yapılışı), **Contest** (Yarışma), **Cabrillo / titolo EDI** (Cabrillo / EDI başlığı: log dosyasına yazılan ad), **Modi** (Modlar), **Bande** (Bantlar), **Ore** (Saat). Bir sütun başlığına tıklamak sıralar, bir tıklama daha ters çevirir; varsayılan sıralama tarihe göredir, bugünden ileriye doğru, ve seçim korunur. Normal yazılmış tarih, yayımlanmış tarihtir; **≈** yarışmanın kuralından hesaplandığını (örn. «Mart ayının ikinci tam hafta sonu») ve doğrulanması gerektiğini belirtir; yalnızca ayı bilinen yarışmalar («giorno da fissare» (günü belirlenecek)) ve en altta yalnızca geçmiş bir yapılışı bilinenler italik yazılır. Fareyi bir satırın üzerinde durdurunca kuralların metni görünür. Sağda kapsam (**Tutti** (Tümü), **HF**, **VHF / UHF / SHF**) ve tarihler (**Tutte le date** (Tüm tarihler), **Solo date accertate** (Yalnızca kesinleşmiş tarihler), **Prossimi 30 giorni** (Önümüzdeki 30 gün)) seçilir. Başka bir ülkenin istasyonlarına ayrılmış ya da sizin ülkenizden puan alınamayan yarışmalar, adlarının yanında nedeniyle birlikte **gri** görünür (örn. «in classifica solo stazioni in Germania» – sıralamada yalnızca Almanya'daki istasyonlar, «da fuori W/VE non si fanno punti» – W/VE dışından puan alınmaz); ülke, **Stazione** (İstasyon) içindeki çağrı işaretinden belirlenir. Yine de seçilebilirler.

Açılışta program son yarışmayı ve son logu yeniden açar. Belirtilmiş bir log olmadan bir yarışma açılırsa dosya `CODICE_AAAA.yalog` olur. O log bulunamazsa (USB bellek, ağ sürücüsü veya bulut henüz hazır değilse) program durur ve sorar: **Riprova** (Yeniden dene), **Scegli il log** (Logu seç) veya **Comincia un log nuovo** (Yeni bir log başlat). Yeni bir log başlatırsanız önceki unutulmaz: yeniden ortaya çıkınca program size onu önerir.

**Etaplı veya akşamlara bölünmüş yarışmalar.** Açılışta, açık logun etabı bitmişse ve aynı yarışmanın bir başka etabı sürüyorsa ya da 6 saat içinde başlıyorsa, program aynı bilgilerle kendiliğinden yeni bir log açar ve bunu söyler. Önceki log olduğu gibi kalır: onu **File › Apri log…** (Dosya › Log aç…) içinde bulursunuz. Son 24 saatte sizin açtığınız bir logda bu olmaz; çoklu operatörde veya tarihler kesin değilse yalnızca bir uyarı çıkar. **Dati e categoria** (Bilgiler ve kategori) içinde, **Contest a tappe** (Etaplı yarışmalar) satırından kapatılır.

**Başlamadan önce temel bilgiler.** Yarışma **Avanti** (İleri) ile veya çift tıklamayla seçilince Cabrillo'ya ya da EDI'ye girecek bilgilerin formu açılır: çağrı işareti, lokatör, bölgeler (zone), güç, anten, adres, bu yarışmanın değişimde kullandığı bilgiler (il, bölüm, IOTA, üye numarası), bantlar ve modlar, ad, e-posta, kulüp, operatörler, kategori veya EDI bölümü. O yarışmada en son kullanılan değerler, yoksa genel değerler hazır gelir; **Rimetti i dati di Impostazioni › Stazione** (Ayarlar › İstasyon bilgilerini geri getir) genel değerlere döner. Çağrı işareti değiştirilince (örn. EA8/IC8XYZ) bölgeler yeniden hesaplanır. Oluşturulacak dosyanın adı lokatörün altında yazar. **Apri il contest** (Yarışmayı aç) logu oluşturur; **Annulla** (İptal) ile önceki log açık kalır. Hemen ardından **Controlla i messaggi** (Mesajları denetleyin) açılır (bölüm 6).

**File › Apri log…** (Dosya › Log aç…) var olan bir `.yalog` logunu açar: yarışma, çağrı işareti, lokatör ve kategori, logun yapıldığı zamanki değerlerine döner, çünkü bunlar logun içinde yazılıdır.

Bir yarışma açtığınızda:

- mevcut mod yarışmanın modları arasında değilse yarışmanın ilk moduna geçilir;
- bant yarışmaya ait değilse yarışmanın bir bandına geçilir;
- değişim alanları ve log sütunları kurallara uyar;
- başlık bilgileri ve kategori o yarışma için kaydedilmiş olanlara döner.

### Log dosyası

`.yalog` logu yalnızca ekleme yapılan bir metin dosyasıdır: her giriş, değişiklik, silme ve QTC anında diske yazılan bir satırdır. Adı `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog` biçimindedir, örneğin `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` («/» yerine «-» konur): aynı yarışmanın biri evden, diğeri portatif yapılmış iki logu adlarından ayırt edilir. Log açıkken çağrı işaretini veya lokatörü düzeltirseniz dosyanın adı da değişir (çoklu operatörde değişmez). İlk satırda logun temel bilgileri bulunur. Önceki sürümlerle yapılmış loglar adlarını korur ve bilgileri ilk açtığınızda alır. PC kapanırsa en fazla devam eden QSO kaybolur; çökme sonrası yarım kalan bir satır yeniden okunurken atlanır. **File › Apri cartella dei log** (Dosya › Log klasörünü aç) klasörü açar.

**Aynı logun iki kez açılması.** Log, bu PC'de veya ağdaki başka bir PC'de, YA-CONTEST'in başka bir kopyasında zaten açıksa burada üstte kırmızı bir şeritle **salt okunur** açılır: ona bakabilir ve dışa aktarabilirsiniz, ama kaydedemez, düzeltemez veya silemezsiniz. Böylece seri numaraları tekrarlanmaz. Buradan yazmak için diğer kopyayı kapatın ve şeritteki **Rileggi il log** (Logu yeniden oku) düğmesine basın. Salt okunur bir kopyadan değiştirilen ayarlar da kaydedilmez. Farklı loglarda iki kopya açıksa her biri yalnızca orada değiştirdiklerinizi kaydeder.

**Daha yeni bir sürümle yapılmış log.** 1.0'dan itibaren her logda YA-CONTEST'in hangi sürümüyle yapıldığı yazar. Daha yeni bir sürümün logunu açarsanız, örneğin güncellenmemiş ikinci bir PC'de, program önce logun yanına bir kopyasını koyar, `…_versione-1-2-0.copia-data-ora.yalog`, sonra bunu üstte sarı bir şeritte kopyanın yoluyla birlikte bildirir. Hemen çalışmaya başlayabilirsiniz: bu sürümün tanımadığı bilgiler görünmez, ama bir QSO'yu veya QTC'yi düzeltseniz de logda kalır. Her log ve sürüm için tek bir kopya yapılır. Kopya yapılamazsa şerit nedenini söyler ve log yine de açılır. Uyarı her sürümde değil, yalnızca logun biçimi gerçekten değiştiğinde görünür; **Impostazioni › Rete › Backup** (Ayarlar › Ağ › Yedekleme) içindeki **Log di una versione più nuova** (Daha yeni sürümün logu) kutusundan kaldırılır, ama kopya yine de yapılır.

### Bu yarışmanın bilgileri ve kategorisi

**Impostazioni › Dati e categoria di questo contest…** (Ayarlar › Bu yarışmanın bilgileri ve kategorisi…) Cabrillo, EDI ve çevrimiçi skor başlığını içerir. En üstte **Stazione in questo contest** (Bu yarışmadaki istasyon): yalnızca bu yarışmada kullanılan çağrı işareti ve lokatör (varsayılan olarak **Impostazioni › Stazione** (Ayarlar › İstasyon) içindeki genel olanlar; örneğin özel bir çağrı işareti veya portatif bir lokatör). Telsiz şeridinde, frekanstan önce açık yarışmanın çağrı işareti ve lokatörü görünür. Bunlar yeni bir yarışmadan önce açılan formdaki bilgilerin aynısıdır ve **açık loga aittir**: değiştirmek diğer logları etkilemez. Genel değerlerle aynı olanlar, **Impostazioni › Stazione** değiştirilirse ona uyar.

Watt değeri seçilen kategorinin sınırını aşıyorsa pencere bunu söyler: «⚠ 1000 W, LOW kategorisinin sınırını (100 W) aşıyor: hataysa kategoriyi veya watt değerini düzeltin.» Bu yalnızca bir uyarıdır. Logda QSO varken gücü, zonu veya ili değiştirirseniz başka bir uyarı kaç QSO'da hâlâ önceki değişimin bulunduğunu söyler: log kendiliğinden değişmez.

| Kutu | Ne yapar |
|---|---|
| Nome, Email, Club (Ad, E-posta, Kulüp) | log başlığı |
| Operatori (multi-op) (Operatörler) | operatörlerin çağrı işaretleri |
| Operatore (Operatör) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Yardım) | NON-ASSISTED, ASSISTED (cluster, RBN veya skimmer kullanıyorsanız) |
| Banda (Bant) | ALL veya tek bir bant (VHF/UHF/SHF de, örn. 20M, 2M, 432) |
| Potenza (Güç) | HIGH, LOW, QRP (sınırlar kurallardadır) |
| Modo (Mod) | MIXED, CW, SSB, RTTY, DIGI, FM; tek modlu yarışmalarda her durumda yarışmanın modu geçerlidir |
| Trasmettitori (Vericiler) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (İstasyon) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Süre) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (yalnızca kurallar öngörüyorsa) |
| Progressivo (Seri numarası) | yalnızca okunur: yarışmaya ve kategoriye göre tek sıra veya her bantta 001'den |
| Controllo della categoria (Kategori denetimi) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Göndermeden önce kategori dışı QSO'ları denetle): varsayılan olarak açık, tüm yarışmalar için geçerli. Açıkken Cabrillo'da beyan edilen skor sizin kategorinizinkidir; kapalıyken tüm logunkidir (bölüm 14) |
| Promemoria d'invio (Gönderme hatırlatması) | **All'avvio ricordami i log ancora da mandare** (Açılışta henüz gönderilmemiş logları hatırlat): varsayılan olarak açık, tüm yarışmalar için geçerli (bölüm 14) |
| Contest a tappe (Etaplı yarışmalar) | **All'avvio apri un log nuovo se ne comincia un'altra** (Açılışta yeni etap başlıyorsa yeni log aç): varsayılan olarak açık, etaplı veya akşamlara bölünmüş tüm yarışmalar için geçerli |

Kategori, çoklu operatörde gönderim kurallarını seçmek için de kullanılır (bölüm 12). **CLASSIC** overlay'i ile (CQ WW ve CQ WPX) program Classic skorunu da normal skorun yanında kendisi hesaplar (bölüm 5, *Etkinlik saatleri ve molalar*); kategoride CLASSIC sözcüğü yoksa hesaplamaz. Cabrillo seçtiğiniz kategoriyi içerir. IOTA'da önceden kaydedilmiş DXPEDITION sözcüğü korunur.

**İstasyon logu.** **File › Log di stazione** (Dosya › İstasyon logu) yarışmalar dışındaki günlük logu açar: hiç bitmeyen tek bir dosya, `STATION_log.yalog`. Skoru, çarpanları ve tekrarları yoktur. Çağrı işareti, raporlar, ad, QTH ve notlar girilir; alanların altında «Mai collegato» (Hiç çalışılmadı) ya da o istasyonla kaç kez ve ne zaman çalıştığınız yazar.

**File › Copia questo contest nel log di stazione** (Dosya › Bu yarışmayı istasyon loguna kopyala) açık yarışmanın QSO'larını ekler, zaten orada olanları atlar.

## 5. QSO girme

### Çağrı işareti alanı ve değişim

Çağrı işaretini yazın: her şey kendiliğinden büyük harfe dönüşür. 3 karakterden itibaren alanların altında üç satır belirir:

1. ülke, kıta, CQ zonu, km cinsinden mesafe ve azimut;
2. **DOPPIO su questa banda** (BU BANTTA TEKRAR; gri), veya **Nuovo moltiplicatore: …** (Yeni çarpan), veya **Nuovo · n punti** (Yeni · n puan). Çağrı işareti N1MM'deki gibi renklenir: en az iki farklı çarpan değerindeyse (ör. CQ bölgesi ve ülke) **yeşil**, bir çarpan değerindeyse **kırmızı**, tekrar ise üstü çizili;
3. QRZ.com etkinse ad, şehir, lokatör, QSL manager ve LoTW (bölüm 13).

Değişim alanları yarışmaya göre ve, kurallar öngörüyorsa, çağrı işaretine göre (örn. W/VE veya DX) değişir. Giriş satırında çağrı işaretinden sonra önce gönderdikleriniz gelir: **RST tx** (değiştirilebilir, örneğin karışık bir CW/SSB QSO'sunda) ve yarışma gerektiriyorsa kalın yazıyla **numara** ve gönderilen diğer bilgiler; sonra aldıklarınız (**RST rx**, numara, lokatör, çarpan). RST alanı kendiliğinden 599 (fonide 59) ile doldurulur ve mod değişikliğini izler: CW'den SSB'ye geçerken 599, 59 olur ve tersi (sizin yazdığınız, 59/599'dan farklı bir rapor kalır). Program önceden bilinen değişimi şu sırayla önerir: **bu yarışmanın logu** (istasyonla yapılan en son QSO), **call history** ve CQ ile ITU zonları için **cty.dat**. Zonu düzeltirseniz sizinki kalır. Hareketli olanların (/M, /MM, /AM, /R) konumu logdan yeniden önerilmez. IARU HF'de derneklerin istasyonları kısaltma gönderir (DARC, R1…): alan bunu ITU zonu yerine kabul eder; DA0HQ ve benzerlerine hiçbir zon önerilmez. Programın önerdiği bir değer (log, call history, zon, IOTA, lokatör), alanda Boşluk, Tab veya Enter ile onaylayana ya da yeniden yazana kadar **gri ve italiktir**: böylece duyduğunuzu programın beklediğinden ayırt edersiniz. Kayıt durmaz; çağrı işaretini değiştirirseniz onaylanmamış değer güncellenir veya silinir.

**Alanlar arasında gezinmek.** Boşluk veya Tab: sonraki alan; hepsinden geçilir: çağrı işareti, RST tx, RST rx, numara, lokatör. Shift+Tab: önceki alan. İki raporda ikinci rakam zaten seçilidir: `2` ile 59, 52 olur. Doğrudan numaraya gitmeyi yeğliyorsanız **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ayarlar › Telsiz, keyer ve ses… › Enter tuşu) içinde **Con Spazio: Salta i rapporti già scritti** (Boşluk ile: Zaten yazılı raporları atla) seçeneğini açın; Tab her zaman tüm alanlardan geçer.

**Raporu değiştirmek.** Herhangi bir alandan **Alt+V** alınan rapora, **Alt+Shift+V** gönderilen rapora, ikinci rakam zaten seçili olarak gider; Enter, Boşluk veya Tab sizi bulunduğunuz yere geri götürür. Raporun sonuna **s** (scatter), **a** (aurora) veya **m** (multipath) yazabilirsiniz: `59s`.

**İstasyon değiştirmek.** Başka bir istasyon seçerseniz (bir spot, alınan metinde veya check partial'da bir çağrı işareti) satır temizlenir ve baştan başlar; yalnızca çağrı işaretini düzeltiyorsanız zaten yazılmış değişim kalır. Tamamlanmış ama henüz kaydedilmemiş bir QSO tek tıklamayla kaybolmaz: ilk seferinde «⚠ … ile QSO tamam ama kaydedilmedi» görünür; ancak aynı komutu 5 saniye içinde yinelerseniz oradan ayrılırsınız.

**Kısaltılmış sayılar.** **Numeri abbreviati** (Kısaltılmış sayılar) açıkken (varsayılan, bölüm 15) seri numarasına N = 9, T veya O = 0, A = 1 yazabilirsiniz: «1TN» siz yazarken 109 olur. Log rakamları kaydeder.

### Serbest yazım: tüm QSO tek satırda

TACLog'daki gibi her şeyi tek satıra yazmayı yeğliyorsanız **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ayarlar › Telsiz, keyer ve ses… › Enter tuşu) içinde **Scrittura libera** (Serbest yazım) seçeneğini açın (varsayılan olarak kapalıdır). Çağrı işareti alanına parçaları herhangi bir sırada, aralarında bir boşlukla yazın: `IK1ABC JN45OM 59R 014`. Altında her birinin nereye gideceği yazar: şüpheli olanlar turuncu, anlaşılmayanlar kırmızıdır.

- **Boşluk** parçaları ayırır; **Tab** onları alanlara koyar ve oraya geçer; **Enter** her parçayı kendi alanına koyar ve QSO her zamanki gibi sürer.
- Anlaşılmayan bir parça satırda kalır ve QSO, Ctrl+Enter ile bile kaydedilmez. Düzeltmek için parçayı yeniden yazın.
- Bir parça şüpheliyse kaydetmek için ikinci bir Enter gerekir.

| Yazdığınız | Anlamı |
|---|---|
| `59R` | alınan rapor 59 |
| `59SR`, `59AR`, `59MR` | alınan rapor, scatter, aurora veya multipath yoluyla |
| `59SS`, `59AS`, `59MS` | gönderilen rapor, scatter, aurora veya multipath yoluyla |
| `59S` | alınan rapor, scatter yoluyla; 5 GHz'in altında şüphelidir, çünkü «gönderilen» anlamına da gelebilir |
| `45` | numara; rapor ise `45R` yazın |

### Enter: ESM veya CT/QARTest tarzı

**Impostazioni › Radio, keyer e audio… › Tasto Invio** (Ayarlar › Telsiz, keyer ve ses… › Enter tuşu) içinde seçilir. Varsayılan ESM'dir.

Çalışırken açıp kapatmak için RUN'ın yanında **ESM** düğmesi vardır: yeşil = açık. ESM açıkken, bir sonraki Enter ile gönderilecek F düğmeleri çerçevelidir. CW, RTTY ve fonide çalışır.

**RUN'dan S&P'ye kendiliğinden** (yalnızca HF; **Run/S&P automatico** (Otomatik Run/S&P) ile kapatılır, bölüm 15). F1 RUN'a alır ve her bant için bir tane olmak üzere CQ frekansını hatırlar. VFO'yu CW ve RTTY'de 300 Hz'den, fonide 1 kHz'den fazla çevirirseniz S&P'ye geçilir; split sayılmaz. **Ctrl+Q** veya band map'teki **CQ** işaretine tıklama CQ'nun frekansına ve moduna, RUN'a döner. Düğmeyle veya Alt+U ile siz değiştirirseniz, yeniden F1'e basana kadar karar sizindir. Frekans değişirse otomatik CQ durur.

**ESM (N1MM gibi)**, RUN'da:

| Durum | Enter ne yapar |
|---|---|
| çağrı işareti alanı boş | F1 (CQ) |
| tekrar çağrı işareti | diğerleri gibi: yeniden çağıran çoğu zaman sizi logunda bulamıyordur. **Lavora i doppi in RUN** (RUN'da tekrarları çalış) kapalıyken (bölüm 15): «QSO B4» içeren tuş (varsayılan F7) |
| değişim eksik | F5 + F2 (onun çağrı işareti ve değişim) ve odak sonraki alana |
| o çağrı işaretine zaten yanıt verdiniz ve imleç henüz boş olan değişimde | F8 (AGN): tekrar etmesini ister |
| yukarıdaki gibi, ama lokatörlü bir yarışmada yalnızca lokatör veya yalnızca numara eksik | «LOC?» ya da metninde veya etiketinde «NR?» bulunan tuş (varsayılan F9): yalnızca eksik olanı sorar |
| değişim tam | F3 (TU) ve QSO'yu kaydeder |
| değişim tam, ama yanıttan sonra çağrı işaretini düzelttiniz | F5 + F3 (doğru çağrı işareti ve TU) ve QSO'yu kaydeder |
| öncekinin üzerine başka bir istasyon yazdınız | yeni istasyona F5 + F2; ilkinin değişimi silinir |

S&P'de:

| Durum | Enter ne yapar |
|---|---|
| çağrı işareti alanı boş | hiçbir şey |
| imleç çağrı işaretinde | F4 (benim çağrı işaretim), her basışınızda; imleç orada kalır |
| imleç değişimde, değişim henüz eksik | F4 (benim çağrı işaretim) |
| imleç değişimde, değişim tam (yalnızca önerilmiş olsa da) | F2 (değişim) ve kaydeder |
| değişim tamken Ctrl+Enter | F2 (değişim) ve kaydeder, herhangi bir alandan |

İstasyon size yanıt verince Boşluk veya Tab ile değişime geçin. Yani bir yanıttan sonra yalnızca siz karar verirseniz ilerlenir ve programın önerdiği bir değişim kendi başına hiçbir şey kaydetmez.

**S&P'de VFO'nun çevrilmesi** (yalnızca HF). Yazılmış ama henüz çağrılmamış bir istasyondan uzaklaşırsanız çağrı işareti alandan kaldırılır; böylece bir istasyonu başkasının frekansında kaydetmezsiniz. Band map'te, bulunduğu yerde, soluk bir «çağrılmadı» işaretiyle kalır. Değişimi zaten yazdıysanız hiçbir şeye dokunulmaz. **Cambio di stazione in S&P** (S&P'de istasyon değiştirme) ile kapatılır (bölüm 15).

**QSO loga ne zaman girer.** QSO, onu kapatan mesaj gerçekten başlayınca kaydedilir. Başlamazsa (telsiz veya port bağlı değil, PTT hazır değil, gönderime izin yok, başlamadan önce Esc) alanlar dolu kalır ve «⚠ … kaydedilmedi, mesaj gitmedi» yazar: yeniden Enter'a basın veya yine de kaydetmek için **Ctrl+Enter** kullanın. Mesaj zaten havadayken Esc'ye basarsanız QSO logdadır ve program bunu söyler. Gönderilecek bir şey yoksa hemen kaydedilir.

Fonide F5 + F2, PTT kapalıyken art arda iki sesli mesajdır.

**LOC? ve NR?** Fonide, mesajın WAV dosyası yoksa veya hiçbir tuşun adı «NR?» değilse hiçbir şey gönderilmez ve bir uyarı bunu sesle sormanızı söyler: «Numara eksik: sesle sorun». Programın sorması için bir WAV dosyası seçin ve etiketine `NR?` yazın. CW ve RTTY'de «LOC?» mesajı boşsa veya hiçbir tuşta «NR?» yoksa AGN gider. Her zaman AGN gitmesi için **Manca un pezzo** (Eksik parça) seçeneğini kapatın (bölüm 15).

**CT/QARTest tarzı**: değişim tamamlandığında Enter QSO'yu kaydeder; Ins = onun çağrı işareti ve değişim; + (sayısal tuş takımındaki de) = F3 (TU) ve kaydet. Bir alan eksikse: «⚠ eksik …: QSO kaydedilmedi».

**Ins** tuşu ESM modunda da «onun çağrı işareti + değişim» gönderir.

**Kayıttan sonra «NR?».** Çağrı işareti alanı boşken F2, Ins ve seri numarası içeren diğer mesajlar, kaydettiğiniz son QSO'nun değişimini kendi numarasıyla yineler (F1 ve F3 hariç). Fonide alt çubuk, sesle yinelenecek numarayı gösterir: «… için yineleniyor: 123».

### Bekleyen çağrı işaretleri (Alt+A)

RUN'dasınız ve sizi iki kişi birden çağırıyor: ilk çağrı işaretini yazın ve **Alt+A**'ya (veya **Modifica › Metti in attesa il nominativo scritto** (Düzen › Yazılı çağrı işaretini beklemeye al)) basın. Çağrı işareti «Beklemede» satırına gider, alan boşalır ve diğeriyle çalışırsınız. QSO kaydedilince bekleyenlerin ilki **kendiliğinden alana** gider: hiçbir şey gönderilmez, Enter ile siz yanıt verirsiniz. CW, SSB ve RTTY'de geçerlidir; CW ve RTTY'de alınan metindeki çağrı işaretine **Ctrl + tıklama** da yapılabilir.

- Bekleyen bir çağrı işaretine **tıklama**: hemen alana; **sağ tıklama**: kaldırılır. Renkler band map'tekilerle aynıdır.
- Zaten çalışılmış istasyonlar bir uyarıyla eklenir; **Lavora i doppi in RUN** (RUN'da tekrarları çalış) kapalıyken (bölüm 15) eklenmez.
- O istasyonun değişimini zaten yazdıysanız çağrı işareti alanda kalır.
- Mod değiştirirseniz, 1 kHz'den fazla uzaklaşırsanız veya S&P'ye geçerseniz satır boşalır.

**Tek bir mesaj.** RTTY'de, bekleyen biri varken QSO'yu kapatan Enter, F3 yerine bir sonrakini de çağıran tek bir mesaj gönderir: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. CW'de bu yalnızca **Nominativi in attesa in CW** (CW'de bekleyen çağrı işaretleri) açıksa olur (bölüm 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. Fonide asla.

**VHF'de yarım QSO.** 50 MHz ve üstünde, bir istasyona zaten yanıt verdiyseniz veya bir şey aldıysanız ve sinyal kaybolursa, **Alt+A** onu alanların altındaki **Da finire** (Tamamlanacak) QSO'ların arasına koyar. S&P'de her zaman oraya gider. Numara yeniden boşa çıkar: istasyon tekrar çağırırsa yeni bir numara alır.

- Bir çağrı işaretine **tıklama**: frekans, mod ve aldıklarınız, programın anlamadığı parçalar da dahil, yerlerine döner.
- **Sağ tıklama**: o zamanki yöne **Gira l'antenna a …°** (Anteni …° yönüne döndür) veya **Togli dall'elenco** (Listeden kaldır). Anten yalnızca buradan döner.
- Altısı görünür; diğerleri **altri … ▾** (diğer … ▾) içindedir.
- Liste, programı kapatsanız da kalır. İstasyon, o bantta QSO'yu kaydettiğinizde, çağrı işareti düzeltilmiş olsa bile listeden çıkar; o kaydı geri alırsanız, log açık kaldığı sürece listeye döner. IAC'de grup hâlinde herkes kendininkileri görür.

### Kaydetmeden önceki kontroller

Kaydetmeden önce program alanları kontrol eder:

| Alan | Kontrol |
|---|---|
| Lokatör | 6 karakter (veya 8; kuralların izin verdiği yerde 4), geçerli |
| 4 karakterlik kare | yarışma kareyi istiyorsa geçerli (örn. JN61); 6 karakter istiyorsa QSO yalnızca Ctrl+Enter ile kaydedilir ve siz tamamlayana kadar 0 puandır. 50 MHz'de, 1. Bölge dışındakiler için 4 karakter yeterlidir |
| Seri numarası | yalnızca rakam, en fazla 5 |
| CQ zonu | 1–40 |
| ITU zonu | 1–90 (IARU HF'de bir derneğin kısaltması da olur) |
| Listeli alan | değer izin verilen listede (iller, eyaletler, bölümler…) |

UBA yarışmalarında (UBA DX, PSK63, Spring, ON Contest) **listede olmayan bir UBA bölümü** engellemez: QSO yazıldığı gibi kaydedilir ve alanların altında «⚠ sezione … non in elenco — accettata come scritta» (bölüm … listede yok – yazıldığı gibi kabul edildi) görünür; QSO ayrıca gözden geçirilecek QSO'lar arasına girer (File › Verifica del regolamento). «XXX» (üye olmayanlar) listededir: uyarı yoktur, ama UBA DX'te çarpan sayılmaz. Belçika'nın özel çağrı işaretleri (OR, OS, OQ, OP0…) ayrı bir prefiks sayılır ve WPX'teki gibi hesaplanır (OR50UBA → OR50, OS0S → OS0).

Aynısı ARRL yarışmalarındaki (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day ve QSO party'lerdeki eyaletler, iller ve bölümler için de geçerlidir: liste dışı bir kısaltma yazıldığı gibi, uyarıyla kaydedilir, ama siz düzeltene kadar **çarpan vermez**. Aynı yeri gösteren kısaltmalar tek sayılır: PQ ve QC, PEI ve PE, NWT ve NT, neredeyse her yerde NL ve NF.

Bir alan uygun değilse QSO kaydedilmez: mesaj neyin yanlış olduğunu söyler ve odak alana gider. **Ctrl+Enter** yine de kaydeder.

**Değişim eksikse**, Ctrl+Enter ile «Eksik QSO» penceresi açılır: neyin eksik olduğunu ve QSO'nun bu hâliyle 0 puan olduğunu söyler. **Salvalo lo stesso (S)** (Yine de kaydet) onu «(tamamlanacak)» ile loga koyar, **Non salvarlo (N)** (Kaydetme) vazgeçer, Esc alanlara döner. **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Ayarlar › Telsiz, keyer ve ses… › Eksik QSO) içinde **Salva e consuma il numero** (Kaydet ve numarayı kullan) seçebilirsiniz: soru sormadan hemen kaydedilir. İki durumda da gönderim yapılmaz. Tamamlanacak bir QSO, sonradan yapılan doğru QSO'yu tekrar saydırmaz; tamamlayınca puanlarını geri alır.

**Şüpheli çağrı işareti.** Çağrı işareti veritabanlarında yoksa ve benzeri varsa, yazmayı bırakır bırakmaz (veya alandan çıkınca) alanların altında «… veritabanında yok; belki …» görünür. Bu yalnızca bir uyarıdır: Enter'ı durdurmaz.

**Bilinmeyen ülke ve portatifler.** Alanların altında, cty.dat onu tanımadığında «bilinmeyen ülke: çağrı işaretini denetleyin», istasyon /P, /QRP, /M veya /A ile ya da bunlar olmadan zaten logdaysa «12:34'te IK1ABC olarak zaten çalışıldı» da görünebilir. **Tasto Invio** (Enter tuşu) içinde kapatılırlar (bölüm 15).

Ardından ikinci bir Enter isteyen **yumuşak uyarılar** gelir:

- o çağrı işareti için bilinenden farklı lokatör (VHF yarışmaları dışında; VHF için aşağıya bakın);
- son iki saatte alınanlardan çok daha yüksek seri numarası (en az 10 QSO gerekir);
- tüm bantların dışında frekans («… kHz tüm bantların dışında: logda … bandına yazılırdı»).
- imkânsız rapor (örn. 95);
- yarım kalmış çağrı işareti (örn. «IK8?»);

- IOTA: listede olmayan, çağrı işaretinden farklı bir DXCC ülkesine ait ya da o çağrı işareti için bilinenden (logdan, call history'den, bir cluster spotundan veya ülkeden) farklı referans.

İlk Enter'da uyarı belirir (sarı, «Invio di nuovo per registrare», kaydetmek için tekrar Enter ile); ikinci Enter'da QSO kaydedilir.

**VHF yarışmaları: onaylanacak lokatör.** Lokatör değişimli yarışmalarda (50 MHz ve üstü), alınan lokatör bu logdaki aynı istasyonla yapılan önceki QSO'dakiyle, call history'dekiyle veya veritabanlarındakiyle (MasterVHF.dta, CALL3, EME/GHz, vhf.csv) uyuşmazsa, kaydetmeden önce küçük bir soru çıkar, örneğin «JN61FW atteso (call history): registro JN61FX?» (JN61FW bekleniyordu (call history): JN61FX kaydedilsin mi?). **Enter** = Evet, QSO yazılan lokatörle kaydedilir; **Esc** = Hayır, düzeltmek için lokatör alanına dönülür. İstasyon birden çok karede biliniyorsa ve yazılan lokatör bunlardan biriyse hiçbir şey sormaz. Olağandışı mesafeler trafik sırasında bildirilmez, yalnızca kural denetiminde.

**Lokatör ve ülke.** O karede o ülkeden bilinen istasyon yoksa alanların altında örneğin «JN41: burada bilinen DL istasyonu yok» görünür. Enter'ı durdurmaz; Ay üzerinden yapılan yarışmalarda yoktur.

**Hiç duyulmamış lokatör.** Lokatör hâlâ griyken, yani programın önerisiyken kaydederseniz QSO «(lok. onaylanmadı)» olarak işaretli kalır. Onaylamak için kaydetmeden önce alandan Boşluk, Tab veya Enter ile geçin; sonradan **Locatore confermato** (Lokatör onaylandı; QSO'ya Ctrl+sağ tıklama) kullanın veya işareti **Modifica QSO** (QSO'yu değiştir) içinde kaldırın. İşaret sizin logunuzda kalır: gönderilecek dosyalara yazılmaz.

### IOTA: grup ve diğer moddaki çarpan

IOTA alanı olan yarışmalarda (RSGB IOTA):

- alanda bir referans varsa, alanların altındaki ilk satırda **riferimento · nome del gruppo** (referans · grup adı) görünür (örn. «EU-017 · Eolie (Aeolian) Islands»); `dati` klasöründe IOTA listesi gerekir (bölüm 2);
- çağrı işareti yazılınca boş IOTA alanı beklenen referansla kendiliğinden dolar: önce yarışma logundaki, sonra call history, sonra yorumunda referans olan son cluster spotu, en sonda da tek bir IOTA grubuna denk geliyorsa DXCC ülkesi (örn. G = EU-005). Düzeltirseniz sizinki kalır;
- sarı renkte uyarılar: var olmayan referans, başka bir DXCC ülkesine ait, beklenenden farklı;
- aynı çarpanın bant **ve mod** bazında sayıldığı yarışmalarda (IOTA: CW ve SSB), referans bir modda çalışılıp diğerinde çalışılmadıysa örneğin «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 20 m'de CW'de çalışıldı, SSB'de eksik) görünür: fonide QSY istemenin ya da istasyon SSB'ye geçtiğinde bunu hatırlamanın zamanıdır.

### Çağrı işareti alanındaki komutlar

Yazın ve Enter'a basın:

| Yazdığınız | Olan |
|---|---|
| kHz cinsinden bir frekans (örn. `14025.3`) | o frekansa QSY |
| 1000'in altında bir frekans (örn. `025.3`) | aynı bantta QSY: mevcut MHz korunur |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | mod değişikliği |

### Tekrarlar, çarpanlar ve skor

Skor her QSO, değişiklik veya silmede kendiliğinden yeniden hesaplanır. Tekrarlar logda «(dupe)» ile kalır ve sıfır değerindedir.

**CQ WW'de /MM istasyonları (CW, SSB ve RTTY).** Denizde mobil istasyonların ülkesi yoktur: yalnızca bölge çarpanı sayılırlar, asla ülke sayılmazlar, uyarı da yoktur. Bölge, aldığınız bölgedir (ev çağrı işaretinin bölgesi önerilmez ve cty.dat ile karşılaştırılmaz); puanlar o bölgenin kıtasına göre hesaplanır (15. bölgedeki I2XYZ/MM bir İtalyan için 1 puandır, aynı ülke gibi sıfır değil). İki kıtaya yayılan bölgeler (20, 28, 40) ve bölgesiz bir /MM başka kıta sayılır. WPX'te /MM prefiksi değiştirmez. Gönderilen seri numarası, gönderilmiş en yüksek numara + 1'dir; bu yüzden bir silmeden sonra tekrarlanmaz. Tek bir sıra mı yoksa her bantta 001'den mi başlayacağına yarışmanın kuralları karar verir (IARU R1 VHF/UHF/µW ve km'li VHF yarışmalarının neredeyse tamamı: bant başına; Field Day di Ferragosto: tek sıra). Bazı yarışmalarda bu **kategoriye** bağlıdır: CQ WPX multi-two ve multi-multi, ARI DX ve Russian DX multi-multi, OK-OM DX multi-two ve Trans-Tasman multi-multi'de her bantta 001'den yeniden başlar, diğer kategorilerde tek sıradır. Seçim **Impostazioni › Dati e categoria di questo contest** (Ayarlar › Bu yarışmanın bilgileri ve kategorisi) içinde, «Progressivo» (seri numarası) satırında görülür.

### Logu düzeltme

| İşlem | Nasıl |
|---|---|
| Bir QSO'yu değiştirme | satıra çift tıklama veya **Modifica › Modifica QSO selezionato (o l'ultimo)** (Düzen › Seçili QSO'yu (veya sonuncuyu) değiştir) |
| Bir QSO'yu silme | satırda Del veya **Modifica › Cancella QSO selezionato** (Düzen › Seçili QSO'yu sil); program onay ister |
| Son değişikliği geri alma | **Ctrl+Shift+Z** veya **Modifica › Annulla ultima modifica al log** (Düzen › Logdaki son değişikliği geri al) |
| Giriş satırını temizleme | **Alt+W** |
| Bir çağrı işaretine doğru ülkeyi verme | logdaki QSO'ya Ctrl+sağ tıklama, **… è di…** (… hangi ülkeden…) |

**Silmeden önce** bir pencere hangi QSO olduğunu ve ne kaybedeceğinizi (çarpanlar ve puanlar) söyler: **Cancella (C)** (Sil), **Non contare, X-QSO (N)** (Sayma, X-QSO), **Annulla (A)** (İptal). Enter ve Esc iptal eder. Soru **Modifica › Chiedi prima di cancellare** (Düzen › Silmeden önce sor) içinden kapatılır.

**Modifica QSO** (QSO'yu değiştir) penceresi:

| Kutu | Ne yapar |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (UTC saati) | QSO'nun saati |
| Frequenza (Frekans) | kHz (14025.0) veya MHz (14.025) cinsinden; bant frekanstan yeniden hesaplanır |
| Modo (Mod) | QSO'nun modu; CW'den SSB'ye geçince varsayılan 599 raporları 59 olur ve tersi, gönderilen değişimde de |
| Nominativo (Çağrı işareti) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Alınan: RST, Alınan: Lokatör, …) | yarışma değişiminin her öğesi için bir kutu (ADIF'in ayrı alanları gibi: RST_RCVD, SRX, GRIDSQUARE…); QSO'nun fazladan değerleri varsa **Ricevuto: altro** (Alınan: diğer) görünür |
| RST inviato (Gönderilen RST) | değiştirir ve gönderilen değişime dokunmazsanız değişim de güncellenir (ADIF'te RST_SENT) |
| Progressivo inviato (Gönderilen seri numarası) | numarayı değiştirir ve gönderilen değişime dokunmazsanız değişim de güncellenir |
| Scambio inviato (Gönderilen değişim) | Cabrillo'da göründüğü gibi (örn. 599 015) |
| Trasmettitore (Verici) | yalnızca iki sinyalli kategorilerde: QSO'yu kimin yaptığı, TX1 veya TX2 (run veya mult); Cabrillo'nun son sütunudur |
| Registrato col CAT perso (CAT kesikken kaydedildi) | yalnızca bu QSO'larda: bandı ve frekansı denetledikten sonra işareti kaldırın |
| Locatore non confermato (Onaylanmamış lokatör) | yalnızca bu QSO'larda: gerçekten duyduysanız işareti kaldırın; lokatörü değiştirince kendiliğinden kalkar |

Bir kopya üzerinde değişiklik yapılır: logdaki QSO yalnızca OK ile değişir. Saat, frekans veya seri numarası geçerli değilse pencere açık kalır ve neyin yanlış olduğunu söyler; imkânsız bir bilgi (82. zon, var olmayan il) **Salva lo stesso** (Yine de kaydet) ile tutulabilir. Geri alma, log açıldığından beri yapılan girişler, değişiklikler ve silmeler için geçerlidir; birlikte kaydedilen bir QTC serisi tek seferde kaldırılır, bir içe aktarma da öyle. Çoklu operatörde yalnızca bu PC'de yaptıklarınızı geri alır ve bu diğer istasyonlara da ulaşır. **Non contare (X-QSO)** (Sayma): düzenleme penceresindeki onay kutusu (satırda sağ tık) veya Modifica menüsündeki komut, QSO'yu 0 puanla ve çarpansız olarak logda tutar; satırda «(non conta)» görünür ve Cabrillo'da `X-QSO:` olarak yazılır, böylece karşı istasyon «logda yok» sayılmaz. İstasyonla yeniden çalışılabilir. İçe aktarılan bir Cabrillo'nun `X-QSO:` satırları da sayılmaz. EDI dosyalarında `ERROR` satırı olarak yazılır: 0 puan, saat ve gönderdiğiniz numara kalır.

**Bu çağrı işareti hangi ülkeden…** cty.dat bir istasyona yanlış ülke veriyorsa (bir DX seferi, özel bir çağrı işareti), spota sağ tıklayıp **… è di…** (… hangi ülkeden…) seçin ya da logdaki QSO'ya Ctrl+sağ tıklayın: ülkeyi arayın ve gerekirse CQ ve ITU zonunu yazın. /P, /M ve /QRP ile de, tüm yarışmalar için geçerlidir; puanlar ve çarpanlar hemen yeniden hesaplanır. **Togli l'eccezione** (İstisnayı kaldır) ile yeniden cty.dat'taki gibi olur.

### Etkinlik saatleri ve molalar (Ctrl+O)

Birçok yönetmelik tek operatörün etkinlik saatlerini sınırlar: CQ WPX 48 saatte 36, WAE 48'de 36, ARRL 10 m 48'de 36, Sweepstakes 30'da 24 (tüm istasyonlar), ARRL RTTY Roundup en fazla iki molayla 30'da 24, NAQP 12'de 10, IOTA 12 saat kategorisinde 24'te 12, CQ WW ve WPX «Classic» 48'de 24, VHF «6 saat» en fazla iki dönemde. CQ WW, ARRL DX ve IARU HF'de sınır yoktur. **Visualizza › Ore di attività e pause** (Görünüm › Etkinlik saatleri ve molalar) (Ctrl+O), *Dati e categoria di questo contest* (Bu yarışmanın verileri ve kategorisi) içinde seçilen kategori için şunları gösterir:

- kurallar: en fazla saat, en kısa mola, en fazla mola veya dönem sayısı, 10 dakika kuralı ve multi'lerde saat başına bant değişiklikleri, yönetmelikteki kaynağıyla (henüz doğrulanmamış sınırlar geçici olarak işaretlenir);
- büyük harflerle kullanılan saatler, kalanlar (yeşil, 30 dakikanın altında turuncu, bittiğinde kırmızı), süren mola ve sona varmak için daha ne kadar mola vermeniz gerektiği;
- yarışmanın zaman çizelgesi: etkinlik mavi, geçerli molalar yeşil, çok kısa boşluklar (etkinlik sayılır) turuncu, bildirilen molalar çubuğun üstünde, «şimdi» kırmızı;
- QSO'suz aralıkların listesi, mola sayılanlar ve sayılmayanlarla;
- öneriler: hiç durmadan çalışırsanız saatlerin ne zaman biteceği, kaç mola kaldığı, şimdiye kadar en az QSO yapılan günün saatleri (durmak için en iyileri).

**Nasıl sayılır.** Log denetleyicilerinin yaptığı gibi, en az bir QSO (ya da WAE'de bir QTC) içeren her dakika etkinliktir; QSO'suz bir dakika dizisi ancak en kısa süreye ulaşırsa geçerli moladır, yoksa etkinlik sayılır. Bu yüzden iki QSO arasında en kısa süreden bir dakika fazla bırakın: 60 dakikalık bir mola için, 12:00'deki bir QSO'dan sonra bir sonraki 13:01'de veya daha sonra (12:00 → 13:00 yalnızca 59 boş dakika bırakır). İlk QSO'dan önceki ve sonuncudan sonraki süre moladır; Stew Perry'de boşluk 30 dakikadan kısaysa bu dakikalar da etkinlik sayılır. ARRL RTTY Roundup'ta yalnızca en uzun iki mola geçerlidir. Sınırı aşarsanız program hangi saatten itibaren ve kaç QSO'nun sayılmama riski taşıdığını söyler (birçok yönetmelik yalnızca ilk saatleri sayar). 6 saatlik VHF kategorileri dışında (hemen aşağıda) bu yalnızca bir uyarıdır: kaydetmeye devam edebilirsiniz, fazla QSO'lar logda ve skorda kalır (Sweepstakes'te de, 30 saatte 24 saat): kararı log checker verir.

**6 saatlik VHF kategorileri** (Trofeo ARI 59 ve 60, Marconi 59, IARU 6H ve benzerleri). Sayım ilk QSO'dan başlar ve seçilmez: bir QSO'dan diğerine ölçülen, yeterince uzun ilk mola geçerlidir. Burada 6 saatten sonra yapılan QSO'lar logda kalır ama 0 puandır. Marconi'de 6 saat, molalar dahil, kesintisizdir. Saatlerin bant bant sayıldığı yerlerde (Trofeo ARI, Marconi, IARU 6H) pencere ve uyarılar da her bandı ayrı sayar: pencere kullanılan bandı veya son QSO'nun bandını gösterir ve hangisi olduğunu yazar. Kural denetiminde bant satırın başındadır, örn. «2 m: …».

**Classic skoru.** Kategoride CLASSIC overlay'i varsa (CQ WW, CQ WPX), skorun altında «Classic (prime 24 h di attività)» (Classic, ilk 24 saat etkinlik) yazısı, yalnızca ilk 24 saatlik etkinliğin skoruyla birlikte görünür; saatler yukarıdaki gibi en az 60 dakikalık molalarla sayılır: kurallar, logda daha fazlası varsa yalnızca ilk 24 saatin sayıldığını söyler. Bunu aştıysanız satır, QSO'ların hangi saatten itibaren Classic'e sayılmadığını gösterir; normal skor tüm logun skoru olarak kalır. Aynı satır özette ve kural denetiminde de bulunur.

**FT4 Field Day, 12 saatlik kategoriler.** «Süre» alanında 12-HOURS seçin: program, art arda olmasa bile en çok puan getiren 12 UTC saatini kendisi sayar; puanın yanında örneğin «(12/20 h)» yazar.

**Bildirilen molalar.** «Inizio pausa» (Mola başlangıcı) ve «Fine pausa» (Mola sonu) verdiğiniz molayı işaretler; «Aggiungi pausa…» (Mola ekle…) elle bir mola yazar (`gg/mm hh:mm - gg/mm hh:mm`, ya da yalnızca `hh:mm - hh:mm`, noktalı virgülden sonra bir notla). Program geçerli olup olmadığını, çok kısa olup olmadığını veya içinde bir QSO olup olmadığını söyler. Her zaman logdaki QSO'suz dakikalar sayılır: molayı bildirmek onu takip etmeye yarar. Yarışmanın başlangıcı yönetmelikten ve ilk QSO'dan çıkarılır; «Cambia inizio…» (Başlangıcı değiştir…) ile kendiniz seçersiniz. Turlu veya akşamlara bölünmüş yarışmalarda elle yazılan başlangıç yalnızca kendi turu, yani o günün saati en yakın olan turu için geçerlidir: diğer bantlar ve diğer akşamlar kendi saatlerini korur. **Deneme QSO'ları.** Başlangıç saatinde logda önceki üç saatte yapılmış az sayıda QSO (en çok 30) varsa program bunları arşivleyip 001'den yeniden başlamayı sorar; logun tam bir kopyası log klasöründe `.prova-….yalog` dosyasında kalır. Pencere odağı almaz, yazmaya devam edebilirsiniz. Kurallar saati belirtmiyorsa soru ancak saati «Cambia inizio…» ile seçtikten sonra görünür.

**Süren mola.** Saat sınırı olan yarışmalarda, QSO'suz 10 dakikadan sonra saatin yanında örneğin «Mola 0:42, 04:01 itibarıyla geçerli» görünür; geçerli olunca «şimdiden geçerli» olur. Geçerli olmasına 20 dakikadan az kala yeniden başlarsanız ve o mola size gerekliyse program uyarır ve komut gitmez: yeniden başlamak için komutu yineleyin, molada kalmak için Esc. Zaten çağrı yapıyorsanız hiçbir şey sormaz.

**Banttaki süreler.** Kategorinizde 10 dakika kuralı veya saatte en fazla değişim sayısı varsa saatin yanında «20 m: 14:13 itibarıyla serbest» ve «değişim 9/10» yazar: tek operatörler için de geçerlidir (örneğin mod değişiminin de sayıldığı EUHFC'de). Turuncuysa sınırdasınız, kırmızıysa şimdi yapılan bir QSO kurallara aykırıdır; çok erken geçerseniz bir uyarı nedenini söyler. Tek PC ile gönderim engellenmez; ağda birden fazla istasyon varken, mikrofon dışında, engellenir (bölüm 12, **TX VIETATO** (TX YASAK)).

İki sayım ve uyarıları etkinlik saatleri penceresinde (Ctrl+O) kapatılır.

**CQ Bande Basse Italia, 160 m.** Kurallar 160'ta ilk QSO'dan itibaren en fazla 10 dakikaya, ardından 10 dakika molaya izin verir; başka bantta yapılan bir QSO oturumu kapatır. Saatin yanında geri sayım vardır («160 m: 18:42 saatine kadar» veya «160 m: 18:53 saatine kadar mola»), bitişten 2 dakika önce bir uyarıyla. Mola sırasında yapılan QSO kaydedilebilir, ancak program uyarır; mola bitmeden 160 m'ye geçerseniz de bunu söyler. Alınan MDXC numarası üçüncü alana yazılır: 10 puan değerindedir (IQ ve IY için 20).

30 ve 10 dakikalık etkinlik kaldığında ve bittiğinde alttaki çubukta bir uyarı görünür (aynı pencerede kapatılır).

**PC uyanık kalır.** Yarışma sırasında, log açıkken, PC uyku moduna geçmez ve ekran açık kalır; yarışma bitince veya program kapanınca her şey eski hâline döner. Varsayılan olarak açıktır ve bu pencerede kapatılır. Linux'ta `systemd-inhibit`, Mac'te `caffeinate` gerekir; genellikle zaten bulunurlar; Linux ve Mac'te henüz denenmemiştir.

**Saat.** Program açılışta ve ardından saatte bir, saati bir NTP sunucusuna sorar (pool.ntp.org, sonra time.google.com) ve PC'nin saati 2 saniyeden fazla yanlışsa ne kadar yanlış olduğunu söyleyerek uyarır: saati işletim sisteminde, tercihen yarışmadan önce eşitleyin, çünkü QSO saatleri PC'den gelir. PC'nin saati değiştirilmez. Denetim, etkinlik saatleri penceresinde kapatılır veya hemen yeniden yapılır; ağ yoksa veya UDP 123 portu kapalıysa program bunu bir kez söyler: saati elle karşılaştırın.

### Kural denetimi ve gözden geçirilecek QSO'lar

**File › Verifica del regolamento** (Dosya › Kural denetimi) logu göndermeden önce denetler: kategori, değişimde gönderilen ve kategorinin üst sınırını aşan güç (W/VE dışından ARRL DX: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), izin verilmeyen veya segment dışı QSO'lar, etkinlik saatleri ve molalar, beyan edildiyse Classic skoru, 10 dakika kuralı ve bant değişiklikleri (verici başına, kuralların belirttiği yerde mod başına da sayılır), artmayan seri numaraları, logun nereye ve ne zaman gönderileceği. Altında **QSO da rivedere** (gözden geçirilecek QSO'lar) listesi vardır, her satırda bir QSO ve nedeni:

- MASTER.SCP'de olmayan çağrı işareti (/P, /MM ve benzerleri için ev çağrı işareti de geçerlidir): yalnızca bir kez çalıştıysanız «unico, non in MASTER.SCP» (tek, MASTER.SCP'de yok), aksi hâlde kaç kez;
- MASTER.SCP yüklü değilse, tüm tekil çağrı işaretleri;
- beklenenden farklı CQ veya ITU bölgesi: call history'den ya da tek bölgeli ülkelerde cty.dat'tan (ABD, Kanada, Asya Rusyası, Avustralya, Brezilya ve birden çok bölgesi olan diğer ülkeler için yalnızca call history'den). CQ WW'deki /MM'ler karşılaştırılmaz.
- VHF yarışmaları (Ay üzerinden olanlar hariç): bant ve mod için makul üst sınırın üzerindeki mesafe, «spesso un locatore copiato male» (çoğu zaman yanlış alınmış bir lokatör). Fonide ve CW'de üst sınırlar: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 ve 9 cm 1000, 6 ve 3 cm 900, 24 GHz 600, milimetre dalgalar 400–200; FT8/FT4 ve meteor scatter ile (MSK144, JT6M, FSK441) biraz daha fazla (2 m: 2500 ve 2400 km). 6 m (Es, F2) denetlenmez.
- ARRL 160 m: çağrı işaretinin bölgesiyle uyuşmayan ARRL/RAC bölümü (örn. STX gönderen W1ABC; KH6 = PAC, KL7 = AK, KP4 = PR veya VI, VE3 = ONE/ONN/ONS/GH). QSO sırasında aynı uyarı alanların altında görünür («— accettata come scritta», yazıldığı gibi kabul edildi) ve QSO olduğu gibi kaydedilir: ABD'de kendi bölgesi dışında çalışılabilir, taşınabilir «W1ABC/5» 5. bölge sayılır.
- liste dışında kabul edilen değer (örn. «sezione QQQ non in elenco» (bölüm QQQ listede yok) ya da SP DX RTTY'de resmî listede olmayan bir powiat);
- CAT kesikken kaydedilen QSO: «bandı ve frekansı denetleyin»;
- çoklu operatörde, kural gönderimi yasaklarken yapılan QSO: «bant değişimlerini denetleyin» (bölüm 12);
- yarışmanın öngörmediği mod: 0 puan;
- kuralların izin vermediği bant veya o bantta izin vermediği mod;
- eksikleriyle birlikte tamamlanacak QSO'lar ve yarışma bittikten sonra yapılan QSO'lar;
- onaylanmamış lokatör ve ülkeyle uyuşmayan lokatör;
- imkânsız rapor ve eksik çağrı işareti;
- bilinmeyen ülke ve /P, /QRP, /M veya /A ile ve bunlar olmadan çalışılan aynı istasyon;
- aynı istasyonun diğer QSO'larda gönderdiğinden farklı zon, il, bölüm, ada veya lokatör: «Zona 04, negli altri QSO 05» (zon 04, diğer QSO'larda 05);
- yalnızca bir kez çalışılmış ve birkaç kez bağlantı kurulan bir çağrı işaretiyle neredeyse aynı olan çağrı işareti: «simile a K5ZD, collegato 3 volte» (K5ZD ile benzer, 3 kez bağlantı kuruldu).

**ARRL 10 m, karma değişim.** W/VE ve XE (KH6 ve KL7 de) eyalet veya il, DX'ler seri numarası gönderir. Bir DX kısaltma ya da bir W/VE/XE sayı gönderirse QSO yazıldığı gibi kaydedilir ve alanların altında engellemeyen bir uyarı çıkar («… — accettato come scritto», yazıldığı gibi kabul edildi); kural denetimi bunların kaç tane olduğunu söyler. QSO puanlarını alır; eyalet yerine sayı çarpan vermez, bir DX için ise çarpan her durumda çağrı işaretinden gelir.

**WAE QTC'leri.** Kural denetimi ve Cabrillo denetimleri, gönderdiğiniz bir QTC'nin QSO'nun logdaki şimdiki hâlinden farklı olup olmadığını («gönderilen «0648 DL1ABC 12», logda şimdi «0648 DL1ABD 12»») veya o QSO'nun artık bulunup bulunmadığını da söyler. Dosyada QTC gerçekten gönderildiği gibi kalır.

Bir satıra **çift tıklama** **Modifica QSO** (QSO'yu değiştir) penceresini açar; OK'den sonra liste güncellenir. Doğru çağrı işaretleri olduğu gibi kalır: liste onları yeniden denetlemeye yarar, hiçbir şey silmez.

WAE'de ardından **QTC da rivedere** (gözden geçirilecek QTC'ler) listesi gelir, seri başına bir satır: yarışma süresi dışındaki saat; alınan bir satırdaki, MASTER.SCP'de olmayan çağrı işareti (yüklüyse); eksik seri («n/m» içinde bildirilenden az satır) ya da saati, çağrı işareti veya numarası olmayan satır; kendi serilerinizin numaralandırmasında atlama, tekrar veya geriye gitme, aynı istasyondan iki kez alınmış seri; aynı istasyonla 10'dan fazla QTC; istasyonun kendisine bildirilen QSO; izin verilmeyen yöndeki QTC (EU-EU ya da CW/SSB'de DX-DX).

## 6. F1–F12 makroları

F1–F12 tuşları (veya giriş satırının sağındaki düğmeler) mevcut modun makrosunu gönderir: CW, RTTY (PSK ve diğer dijital modlar da) veya SSB, FM ve AM'de sesli mesaj. Düğmede makronun etiketi görünür.

**Bir düğmeye sağ tıklama**: kullanılan mod ve seride o tuşun mesajını içeren küçük bir pencere açılır; **Tutte le macro…** (Tüm makrolar…) tam pencereyi açar.

**S&P'de farklı mesajlar.** Her tuşun CW, RTTY ve fonide S&P için kendi mesajı olabilir. İsteğe bağlıdır: boşsa S&P'de RUN mesajı geçerlidir ve varsayılan olarak hepsi boştur. Yazmak için S&P'ye geçip düğmeye sağ tıklayın: **Messaggio di RUN…** (RUN mesajı…) RUN'ınkini açar, **Togli la versione S&P** (S&P sürümünü kaldır) ortak mesaja döner. S&P mesajı olan düğmeler *italiktir*. F1'in S&P mesajında «CQ» yoksa (örneğin `QRL?`) RUN'a almaz. QTC mesajları tek bir seridir.

### Varsayılan makrolar

| Tuş | CW | RTTY | SSB (etiket) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Değişim) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Benim çağrı işaretim) |
| F5 | `!` | `!` | Suo call (Onun çağrı işareti) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** tuşu olmayan bir mesajdır: yalnızca lokatör eksik olduğunda ESM gönderir. CW ve RTTY'de **Controlla i messaggi** (Mesajları denetleyin; hemen aşağıda) içinde veya mesajlar penceresinde, **ESM: manca il locatore** (ESM: lokatör eksik) satırına yazılır; fonide orada seçilen bir WAV dosyasıdır.

### Mesajları denetleyin

Yeni bir yarışmaya her başladığınızda, temel bilgilerden sonra **Controlla i messaggi** (Mesajları denetleyin) açılır. Yarışmanın her modu için bir sekme vardır: solda her mesajın nasıl yazıldığı, sağda örnek bir çağrı işaretiyle nasıl yayımlanacağı görünür. Burada hiçbir şey gönderilmez.

- Sorunlar ⚠ ile işaretlidir: boş veya çağrı işaretinizi içermeyen CQ, boş veya eksik değişim, tanınmayan süslü parantezli komut, artık bulunmayan WAV dosyası.
- CW ve RTTY'de metni orada düzeltirsiniz; fonide **▶** dosyayı PTT olmadan dinletir.
- Lokatörlü yarışmalarda son satır olan **ESM**, «LOC?» mesajıdır.
- **Vanno bene, comincia** (Uygun, başla; Enter de olur) kaydeder; **Tutte le macro…** (Tüm makrolar…) tam pencereyi açar; **Chiudi senza cambiare** (Değiştirmeden kapat) her şeyi olduğu gibi bırakır.

### Değişkenler

| Değişken | Neye dönüşür |
|---|---|
| `*` veya `{MYCALL}` | sizin çağrı işaretiniz |
| `!` veya `{CALL}` | alandaki çağrı işareti |
| `#` veya `{NR}` | gönderilecek seri numarası (3 rakam) |
| `{EXCH}` | yarışmaya göre gönderilecek değişim; rapor **RST tx** kutusundakidir |
| `{LOC}` | sizin lokatörünüz |
| `{WIPE}` | yayın yapmaz: giriş satırını temizler |
| `{SPOT}` | yayın yapmaz: alandaki çağrı işaretinin spotunu mevcut frekansta cluster'a gönderir |
| `{LOG}` | mesajdan sonra QSO'yu kaydeder; CW, RTTY ve fonide. Değişim eksikse yayın yapmaz ve uyarır; çağrı işareti alanı boşsa yalnızca mesajı gönderir |
| `<` ve `>` (yalnızca CW) | o noktadan itibaren hız +2 veya −2 WPM; mesaj sonunda, bu arada değiştirmiş olsanız bile PgUp / PgDn ile seçilen hıza döner |
| `{CR}` (yalnızca RTTY) | o noktada satır başı |

CW'de 599 her zaman 5NN olur; seri numarasında sıfırlar ve dokuzlar **Numeri tagliati in CW** (CW'de kısaltılmış sayılar; bölüm 15) ayarına göre kısaltılır. Bölgeler ve diğer alanlar her zaman rakamla kalır: CQ WW'de, QSO'nun seri numarası bölge numarasıyla aynı olsa bile «5NN 15» gönderilir. W/VE dışından ARRL DX'te güç, istasyon bilgilerindeki *Potenza (W)* (Güç (W)) alanına yazdığınız gibi gönderilir («5NN 100», «5NN 1000»): otomatik 1K veya KW yok, kısaltılmış rakam da yok; «KW» veya «1TT» tercih ederseniz bunları makrolara yazın.

Hazır makrolarda `{LOG}` yoktur: kullanmak için veda mesajının sonuna yazın, örneğin F3 = `TU * {LOG}`. ESM açıkken QSO yine de yalnızca bir kez kaydedilir.

### RTTY'de otomatik satır başı

Makro penceresinin RTTY bölümünde varsayılan olarak açık olan **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Otomatik satır başı — her RTTY makrosundan önce ve sonra satır başı, önerilir) vardır. Her makro yeni bir satırda başlar ve bir satır başıyla biter, MMTTY'de ve yarışma programlarında olduğu gibi: alan taraf her gönderimi kendi satırında görür. Kapalıyken yalnızca metin ve ardından bir boşluk gönderilir.

### N1MM makrolarını içe aktarma

**File › Importa › Macro N1MM (.mc)…** (Dosya › İçe aktar › N1MM makroları) bir veya daha fazla `.mc` dosyasını okur. RUN ve S&P olmak üzere iki bölümün F1–F12 tuşları kullanılır; RUN'dakilerle aynı olan S&P tuşları kopyalanmaz. Grup şöyle belirlenir: adında WAV veya «SSB» geçen dosya → sesli mesajlar; adında «Digi» veya «RTTY» ya da metinde `{TX}` → RTTY; aksi halde CW. N1MM değişkenleri dönüştürülür (`{SENTRST}` → 599, `#` → `{NR}`); YA-CONTEST'in tanımadıkları kaldırılır.

## 7. CW

### Gönderim

Keyer, **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Ayarlar › Telsiz, keyer ve ses › CW manipülasyonu) içinde seçilir:

| Seçenek | Nasıl gönderir |
|---|---|
| none | keyer yok |
| winkeyer | seçilen porttaki WinKeyer; hız, ağırlık ve (kullanılan bandın) PTT zamanlamaları YA-CONTEST'ten gelir |
| dtr / rts | bir seri portun DTR veya RTS hattı (dahili köprüyle CAT ile aynı port da olabilir) |
| audio | telsizin ses girişine CW tonu; telsiz USB/AM/FM'de kalır; art arda basılan mesajlar sıraya girer |
| cat | Hamlib izin veriyorsa CW'yi telsiz CAT üzerinden üretir |

DTR/RTS ile, PTT keyer ile aynı hattı kullanıyorsa ayrı bir PTT kullanılmaz.

**Hız.** PgUp / PgDn: ±2 WPM, keyer'da da hemen (10'dan 60 WPM'ye). Hız kaydedilir. Makrolarda `<` ve `>` hızı bir bölüm için değiştirir; o bölüm sırasında PgUp veya PgDn'ye basarsanız fark kalır.

**CAT üzerinden CW.** YA-CONTEST'in hızı, komutu kabul ediyorsa telsizin keyer'ına da gider; etmiyorsa telsizde ayarlı hız kalır. **Yaesu** telsizler (örn. FTDX10, FT-891) yalnızca tam sözcük gönderir: CW klavyesinde yazdığınız, boşlukta veya kısa bir duraklamadan sonra gider ve her sözcük bir öncekinin bitmesini bekler. Icom, Kenwood ve Elecraft tek tek harf de kabul eder. **CAT üzerinden CW klavyesi** (Ayarlar › Telsiz, keyer ve ses) şunu seçer: otomatik, harf harf, tam sözcüklerle. Bir şey çalışmıyorsa **Ayrıntılı kayıt** seçeneğini açın: tanılama klasöründeki `dettaglio.log` dosyası neyin, ne zaman ve hangi hatayla gittiğini söyler.

**Ağırlık.** **Peso del CW** (CW ağırlığı): 50 = normal (çizgi = 3 nokta), daha yüksek = daha ağır işaretler, 25'ten 75'e. DTR/RTS, WinKeyer ve audio için geçerlidir.

**Esc**, odak nerede olursa olsun gönderimi hemen durdurur.

Gönderilen metin **Testo ricevuto** (Alınan metin) panelinde, yeni bir satırda, kırmızı olarak, **çıktıkça karakter karakter** görünür (WinKeyer ve DTR/RTS üzerindeki keyer ile; CAT üzerinden CW'de hepsi başlangıçta), panel görünür olduğunda (çözücü açıkken CW). **Esc** ile keserseniz nereye kadar gittiğini görürsünüz.

### CW klavyesi (Ctrl+K veya Alt+K)

Yalnızca CW'de. **Ctrl+K** veya **Alt+K**, **Tastiera CW** (CW klavyesi) küçük penceresini açar:

- açılışta PTT kapanır (çoklu operatör ve amplifikatör kontrolünden sonra);
- yazdığınız her karakter hemen gider (Yaesu'larda CAT üzerinden CW ile her sözcük); silmek, önceden gönderileni geri almaz;
- **Enter** veya yeniden **Ctrl+K** / **Alt+K**, kuyruktaki son karakterden sonra pencereyi kapatır ve PTT'yi açar;
- **Esc**, son sözcük beklenirken bile gönderimi hemen durdurur ve kapatır;
- gönderilen metin çıktıkça Testo ricevuto içinde kırmızı olarak görünür.

RTTY'de ise **Ctrl+K** / **Alt+K** imleci serbest metin paneline götürür (RTTY bölümüne bakın).

Yapılandırılmış bir CW keyer gerekir; başka bir modda program «Tastiera CW: passa prima in CW» (CW klavyesi: önce CW'ye geçin) der.

### Alım: çözücü ve şelale

**Decodificatore CW** (CW çözücü) açıkken (varsayılan) CW modunda **Testo ricevuto** (Alınan metin) paneli, telsizin ses girişinden çözülen metni, üstünde **yatay şelale** ile gösterir. Çözücü, IZ0JNY'nin CWKey'inden gelir.

- Çözücü, **Pitch CW** (varsayılan 600 Hz) etrafında, telsizden okunan CW filtresinin içinde (telsiz bunu bildirmiyorsa **Filtro CW della radio** (Telsizin CW filtresi) alanına yazılan, varsayılan 500 Hz) sinyale kilitlenir ve onu izler.
- **DeepCW** (e04'ün sinir ağı, IZ0JNY'nin aktarımı) zayıf ve QSB'li sinyalleri çok daha iyi kopyalar, metinde yaklaşık 2 saniye gecikmeyle; hız ve kilitlenme klasik çözücüde kalır. Windows 7 paketinde yoktur.
- Panelin durum satırı hızı (kilitlenene kadar «~» ile), çözülen frekansı, pitch'i, SNR'yi ve DeepCW'nin etkin olup olmadığını gösterir.

**CW şelalesi.** Zaman soldan sağa akar (şimdiki an sağda), frekans dikeydir. Çözülen sinyalin bandı vurgulanır ve altında işaretlerle hizalı çözülmüş harfler görünür.

| Fare | Etki |
|---|---|
| bir ize tıklama | telsiz bağlıyken telsiz sinyale kayar ve sinyal pitch'e oturur (sıfır vuru); telsiz yoksa çözücü o frekansa geçer |
| bir ize sağ tıklama | split: gönderme frekansı tıklanan sinyale gider, alış olduğu yerde kalır; pitch çizgisine sağ tıklama = split kapalı |
| tekerlek | görünen saniyeler (3'ten 20'ye): daha az saniye = daha hızlı kayar ve işaretler daha geniştir |
| Ctrl + tekerlek | yoğunluk |
| Shift + tekerlek | güçlü sinyallerin beyazı: 0'da ölçek yeşilde durur |

Panel başlığındaki açılır menü görünen saniyeleri seçer: 3, 5, 8, 10, 15, 20 s (varsayılan 10); seçim korunur.

Çözülen metin saatleri göstermez; UTC saatleriyle birlikte `log/decodifica_AAAAMMGG.txt` dosyasına yazılır.

**Çözücüden çağrı işaretleri.** Program çözülen metni okur ve çağrı işaretini gerçek sinyallerde olduğu gibi «yapışık» geldiğinde bile çıkarır: «CQCQW3RJ W3R J W3RJ» içinde öne yapışmış CQ'yu ayırır, bölünmüş parçaları birleştirir («W3R J» → W3RJ) ve en çok tekrarlanan biçimi tutar. Bir çağrı işareti iki kez geldiyse veya CQ, TEST, DE ya da QRZ'den sonra geldiyse geçerlidir; MASTER.SCP, call history ve log onu doğrular (veritabanlarının tanımadığı bir işaret hem tekrarlanmış hem de CQ'dan sonra gelmiş olmalıdır). Tanıdığında çağrı işareti alınan metinde **yeşil** olur («CQCQW3RJ» üzerine tıklama W3RJ'yi alana koyar), alanın altında ve check partial'ın en üstünde **«Dal decodificatore: W3RJ (CQ)»** (Çözücüden; tıklama = alana) görünür ve band map'te frekansında bir **SKM** spotu oluşur. **S&P**'de çağrı işareti alanı boşsa işaret oraya kendiliğinden gider (**Nominativo dal decodificatore** (Çözücüden çağrı işareti) kutusu, varsayılan açık; tekrar için asla); **RUN**'da alana dokunulmaz: bir tıklama yeterlidir. 150 Hz'den fazla bir QSY'den sonra her şey baştan başlar.

**Ses skimmer'ı (alıcının geçiş bandı).** Kutu açıkken (varsayılan), telsizin aynı sesi bir skimmer'a da gider; bu skimmer yalnızca pitch'teki sinyali değil, **filtre içindeki tüm CW'leri birlikte** çözer (200 ile 3200 Hz arası ton, en fazla 8 sinyal, önce en güçlüler, aralarında yalnızca 70 Hz olsa bile). **CQ veya TEST** çağıran (örn. «CQ IZ0JNY», «TEST IZ0JNY») ya da tekrarlanan çağrı işaretleri band map'e **SKM** spotu olarak (açık mavi eşkenar dörtgen, «SKM nn wpm») gerçek frekansta girer: dial + (ton − pitch), CW-R'de ters. HF'de başka bir istasyona yanıt verenler girmez; bu **Filtri › Skimmer: anche chi è in QSO** (Filtreler › Skimmer: QSO'da olanlar da) içinde değiştirilir (bölüm 11). Daha fazlasını görmek için geniş filtre (2,4–3 kHz) iyidir: CW'de varsayılan filtre 600 Hz'dir, Ctrl+Shift+F ile veya ayarlardan (bölüm 10) genişletilir; gönderme sırasında skimmer dinlemez ve her QSY'de yeniden başlar. Panelin durum satırı kaç kanalın açık olduğunu ve kaç spot verdiğini söyler. 500 Hz'de gürültünün yaklaşık 5 dB üstündeki temiz sinyalleri (31 Hz'lik kendi kanalında yaklaşık 10 dB) 38 WPM'de bile iyi kaldırır; QRM, güçlü QSB veya düzensiz el manipülasyonunda karakterleri kaybedebilir veya yanlış okuyabilir, bu yüzden yalnızca tekrarlanan veya CQ/TEST'ten sonra gelen geçerlidir.

**MASTER.SCP ve call history ile yönlendirilen çözme.** Varsayılan olarak açık olan kutuyla (Impostazioni › Radio, keyer e audio, CW ve RTTY için geçerli) çözücünün ve skimmer'ların çağrı işaretleri, duyulması beklenenlerle karşılaştırılır: MASTER.SCP/Master.dta, call history, logda zaten bulunan çağrı işaretleri ve band map'tekiler (son ikisi daha ağır basar). Karşılaştırma modun tipik hatalarını hesaba katar: CW'de karıştırılmış, kaybolmuş veya fazladan nokta ve çizgiler (E↔T, S↔H, H↔5), önde veya arkada fazladan bir E veya T, bölünmüş bir karakter ya da birleşmiş iki karakter (W → AT), tanınmayan bir karakter «*»; RTTY'de kaybolan harf/rakam geçişi (DLQABC → DL1ABC) ve kodun yanlış bitleri; ikisinde de kaybolan boşluk yüzünden yapışmış sözcükler («DL1ABCTEST»). Aynı çağrı işaretinin farklı hatalı birkaç kopyası toplanır. Kurallar: zaten bir listede bulunan okunmuş bir çağrı işareti, çok daha güçlü kanıtlar olmadıkça **değiştirilmez**; biçimi doğru olup hiçbir listede olmayan bir çağrı işareti (**yeni istasyon**) olduğu gibi, **«?»** ile kalır ve yalnızca aday zaten logda veya band map'te ise düzeltilir; çağrı işareti olmayan bir metin («TDL1ABC», «W*WP») yalnızca aday açıkça en olası olandıysa düzeltilir. **Alınan metin asla yeniden yazılmaz**: panelde çözülmüş metin kalır; «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» önerisi okunan metni yanında gösterir; **belirsiz** bir çağrı işareti **«?»** ile ve daha soluk görünür, S&P'de yalnızca düzeltme olmadan birkaç kez aynı gelmişse (yeni istasyon) alana kendiliğinden gider, belirsiz bir düzeltmeyse asla; band map'te belirsiz bir SKM spotu «?» ve «forse …» (belki …, en olası alternatif) ile italik görünür, düzeltilmiş olanın yorumunda «letto …» (okunan …) bulunur. RTTY'de CQ/TEST/DE/QRZ'den sonra çağrılan ya da tekrarlanan çağrı işaretleri (Repeat Match'in { } sözcükleri içinde de) vurgulanır ve CW'deki gibi önerilir, ama alan kendiliğinden dolmaz. Veritabanlarını yasaklayan yarışmalarda (örn. WRTC) yalnızca logdaki çağrı işaretleri kullanılır. Test tezgâhında ölçümler (`YaBench calls`, MASTER.SCP'den gerçek çağrı işaretleriyle sentetik ses, beşte biri yeni istasyon olarak listeden çıkarılmış): CW'de doğru çağrı işaretleri %52'den %55'e (band map ile %58), RTTY'de DeepRTTY ile %66'dan %68'e (band map ile %73; −12 dB'de %24'ten %34'e, band map ile %48), hiçbir doğru çağrı işareti yanlışa çevrilmedi ve hiçbir yeni istasyon bozulmadı; ayrıntılar tools/bench/README.md içinde.

## 8. RTTY

### Gönderim

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Ayarlar › Telsiz, keyer ve ses › RTTY gönderimi):

| Seçenek | Nasıl gönderir |
|---|---|
| afsk | telsize ses tonları (mark ve space), ses kartından, LAN sesinden veya TCI'dan |
| fsk-dtr | bir seri portun DTR hattında FSK |
| fsk-rts | RTS hattında FSK |
| fsk-uart | 45,45 baud'da bir seri porttan FSK |

**Tono mark** (Mark tonu; varsayılan 2125 Hz; eski telsizler için 1275 kullanılabilir) ve **Shift** (varsayılan 170 Hz), AFSK gönderimi ve alım için geçerlidir. RTTY sütunundan da değiştirilir (aşağıda, «Alım»). Hamlib telsizin mark tonunu vermez: FSK'da buraya telsizin menüsündeki değerin aynısını yazın.

**DTR/RTS üzerinde FSK ve paylaşılan port.** FSK portu, **Porta FSK** (FSK portu) içinde seçilendir; boşsa hat üzerindeki PTT'nin portu, değilse DTR/RTS üzerindeki CW'nin portu (örn. COM2'deki bir arayüz), değilse CAT portu. Böylece FSK, CW ve PTT aynı portta olabilir. FSK seçilmiş ama hat veya port kullanılamıyorsa program **gönderim yapmaz** ve bunu söyler: telsiz RTTY'deyken AFSK sesi yalnızca mark verirdi.

**Ritardo PTT → RTTY** (PTT → RTTY gecikmesi; varsayılan 150 ms): ilk karakterden önce. AFSK'de mark tonu gönderilir, FSK'de PTT mark üzerinde kapalı kalır; alan taraf kilitlenir ve ilk harfleri kaçırmaz. Direkte ön yükselteç bulunan bir bantta gecikme, seçilen en az değerin altına inmez (bölüm 10). FSK'de telsiz PTT kapanır kapanmaz yayına başlar: orada bir sequencer gerekir.

Gönderilen metin **Testo ricevuto** (Alınan metin) panelinde, yeni bir satırda, kırmızı olarak, **çıktıkça** görünür: FSK'de keyer'ın gönderdiği gibi karakter karakter, AFSK'de gönderimin zamanlamasını izleyerek (PTT gecikmeleri, mark tonu, 45,45 baud'da karakter başına yaklaşık 165 ms). Başka bir mesaj havadayken basılan bir AFSK mesajı sırasını bekler. **Esc** ile, bekleyen mesajlar dahil her şey durur ve yankı, gönderimin durduğu yerde durur. `decodifica_AAAAMMGG.txt` dosyasında `[TX]` olarak işaretlenir.

### RTTY serbest metin

Alınan metnin altında, yalnızca RTTY'de, MMTTY'nin gönderim penceresi gibi serbest metin yazmak için 2–3 satırlık bir panel vardır (küçük ekranlarda yalnızca bir):

| Tuş | Ne yapar |
|---|---|
| Enter veya paneldeki kırmızı **TX** düğmesi | yazılan metni gönderir (RTTY makrolarındaki kutu açıksa önce ve sonra satır başıyla) ve paneli boşaltır |
| Shift+Enter | gönderim yapmadan panel içinde satır başı yapar |
| Esc | paneli boşaltır |
| Ctrl+K, Alt+K | RTTY'de imleci panele götürür |

**Yazarken gönder** (isteğe bağlı, makro penceresi, RTTY bölümü): PTT ilk karakterde kapanır ve harfler Enter beklemeden hemen gider. **Enter** (veya **TX**) son harften sonra bitirir, **Esc** her şeyi durdurur; 20 saniye yazılmazsa gönderim kendiliğinden biter. Silmek, önceden gönderileni geri almaz. FSK'de yazmadığınız zaman, alan tarafı kilitli tutan boşta karakterleri gider; AFSK'de metin gruplar halinde gider ve duraklamalarda ton yoktur.

### Alım

RTTY'de **Testo ricevuto** (Alınan metin) paneli solda OK2ZAW'ın IonoTTY motorunun metnini, sağda ise spektrum ve **dikey şelale**, **ayar haçı**, RTTY ayarları ve **telsizin frekans ayarı** düğmelerini içeren bir **sütun** gösterir (ayarlar ve düğmeler haçın altında, panel alçaksa yanındadır). Durum satırı başlıktadır.

| Komut | Ne yapar |
|---|---|
| durum satırı | shift, çiftin merkezi (AFC sapmasıyla), SNR, kilitli / aranıyor, ters, dışlanmış ton |
| decoder: C (DeepRTTY) / A / B | hangi çözücünün gösterileceği; seçim bir açılıştan diğerine korunur (varsayılan C) |
| AFC | çözücü çiftin merkezini ±60 Hz içinde izler (kapalı: ±20 Hz). Varsayılan açık |
| ATC | iki tonu dengeler: seçici fading (kaybolan bir ton) karakter kaybına yol açmaz. Varsayılan açık |
| { } | Repeat Match açık veya kapalı. Varsayılan açık |
| mark / shift | Hz cinsinden tonlar: yazılıp Enter ile onaylanır ya da yukarı/aşağı oklar ve tekerlekle değiştirilir (±5 Hz). Çözücü, şelale, haç ve telsizin filtresi onları izler |
| filtre (örn. 250 Hz) | telsizden okunan genişlik; tıklama = dar / geniş |
| Altre… (Diğer…) | Impostazioni › Radio, keyer e audio (Ayarlar › Telsiz, keyer ve ses) penceresini açar |

AFC, ATC, { }, mark ve shift hemen geçerli olur ve kaydedilir.

**Ayar haçı.** MMTTY'nin XY scope'u gibi: mark yatay bir elips (M), space dikey bir elips (S) çizer. Ayar doğruyken iki elips düzgündür ve haç oluşturur; eğilip kısalıyorlarsa sinyal ayarda değildir; biri kaybolursa shift farklıdır veya o ton yoktur. Haç, AFC'nin izlediği tonları değil ayarlanmış tonları kullanır; böylece ne kadar kaldığı görülür.

**Telsizin frekans ayarı.** Telsizi uzaktan kullanan ve ayar düğmesi elinin altında olmayanlar için: **−** ve **+** telsizi 1 kHz, 100 Hz veya 10 Hz kaydırır (basılı tutulursa devam eder), panelin üzerinde fare tekerleği 10 Hz kaydırır (Shift ile 100 Hz); RIT satırı yalnızca alımı 10 Hz kaydırır, «RIT» üzerine tıklamak onu sıfırlar. **Centra** (Ortala), kilitlenilen RTTY sinyali ayarlanmış tonlara oturana kadar telsizi kaydırır. Tekerlek tüm modlarda üstteki frekansın üzerinde de çalışır: farenin altındaki basamak değişir. Gönderme sırasında telsizin frekansı değişmez. Panel çok küçükse düğmeler görünmez, geriye frekans üzerindeki tekerlek kalır.

### Üç çözücü

| Çözücü | Nedir |
|---|---|
| A | 2Tone'daki gibi **raised cosine** ton filtreli (−6 dB = baud) IonoTTY çözücüsü |
| B | kayan toplam, ATC ve Bayes zamanlamalı IonoTTY çözücüsü; flutter ve fading'e daha dayanıklı |
| C | **DeepRTTY**, e04'ün sinir ağı: 45,45 Bd ve 170 Hz'de açık ara en iyisi |

C çözücüsü yalnızca 45,45 Bd ve 170 Hz shift ile çalışır. Çalışmıyorsa (farklı shift) veya bir ton dışlanmışsa, C seçiliyken A gösterilir. MASTER.SCP varsa C çözücüsü çağrı işaretlerini düzeltmek için onu kullanır. AVX2 olmayan ve 1–2 işlemcili PC'lerde C çözücüsü hafif modda çalışır (metin yaklaşık 4 s gecikmeli).

Test düzeneği ölçümleri (Aralık 2026, karakter hataları): beyaz gürültüyle C −6 dB'e kadar hata yapmaz ve −9 dB'de %2 hata yapar; A ve B ise güçlü sinyalde bile %4–14 kaybeder. A'nın C'yi geçtiği tek durum, sinyalin yanında 60 Hz'lik bir CW'dir. Raised cosine, A'nın ortalama hatasını %16,1'den %15,4'e düşürür; B'de kötüleştirir, bu yüzden yalnızca A'dadır.

### RTTY şelalesi

Frekans yatay eksende. Üstte spektrum (bölme başına 10 dB), altında en yeni satır üstte olacak şekilde şelale. Turuncu çizgiler mark (düz) ve space (kesikli), ±0,8 baud'luk bir bantla; yeşil üçgenler AFC'nin sinyali gerçekten nerede izlediğini gösterir (kilitliyken ve SNR en az 6 dB iken). Farenin altında iki kesikli çizgi, tıklamayla mark ve space'in nereye gideceğini ve Hz cinsinden frekansı gösterir. Sağ altta: AFC, SNR, sinyal ters ise REV, genişlik.

**Genişlik.** Ses kartı veya LAN sesiyle pencere **çiftin etrafında 600 Hz**'dir (tekerlek: 600, 500, 350 Hz): telsiz zaten filtrelemiştir, RTTY filtreleri dardır. SDR bugün RTTY'de bu şelaleye değil, yalnızca skimmer'a hizmet eder (bölüm 10).

| Fare | Etki |
|---|---|
| iki izin ortasına tıklama | ayar: mark ve space tıklanan noktanın etrafına kayar |
| bir tona tıklama (mark veya space) | onu **dışlar** (2Tone tarzı mute), bir tonda QRM varken yararlı: diğerinden çözülür |
| dışlanmış tona veya çiftin merkezine yeniden tıklama | ton geri alınır: yine ikisinden de |
| sağ tıklama | HAM tonları: ayarlardaki mark ve shift'e döner |
| tekerlek | genişlik (yukarı = daha dar) |
| Ctrl + tekerlek | parlaklık |
| Shift + tekerlek | kontrast |

Genişlik, parlaklık ve kontrast kaydedilir. Dışlanmış ton, etiketinde «✕» ile gri örtülü görünür; mute A ve B çözücüleri için geçerlidir.

### Repeat Match

2Tone'un (G3YYD) fikri. Bir yarışmada çağrı işaretleri ve değişimler tekrarlanır («IC8TEM IC8TEM», «599 123 123»). Bir sözcük tekrar geldiğinde kopyalar birleştirilir: A ve B ile **bit bit** (bitlerin LLR'si), C ile **karakter karakter** (ağın güveni). Birleştirilmiş sözcük, hemen önce alınanlardan farklıysa, gösterilen sözcüğün sonunda açık mavi renkte **{ } arasında** görünür. Son 12 sözcük arasında aranan, en az 3 karakterli sözcükler geçerlidir.

### Tıklanabilir metin, rakamlar ve harfler

| Metin üzerinde fare | Etki |
|---|---|
| bir sözcüğe tıklama | çağrı işareti alanına |
| Bir çağrı işaretine Ctrl + tıklama | beklemede: süren QSO'dan sonra (aşağıya bakın) |
| Shift + tıklama | satırın tüm değişimi (aşağıya bakın); satırda değişim yoksa sözcük bir değişim alanına |
| bir sayıya, 6 karakterlik bir lokatöre veya yalnızca Q…P harflerinden oluşan bir sözcüğe tıklama; çağrı işareti zaten yazılmışsa rakamsız bir kısaltmaya da (KR, MA) | satırın tüm değişimi, Shift + tıklama gibi |
| sürükleme | seçer; tıklama seçimi kullanır |
| bir sözcüğe sağ tıklama | harfler ↔ rakamlar (örn. «TOO» → «599», «QPQ» → «101»); yeniden yapılırsa alındığı haline döner |

Sağ tıklamayla dönüştürülen sözcükler turuncu görünür.

**Metni silme.** CW'de alınan metne **sağ tıklama**, RTTY'de ise sözcüklerden uzağa sağ tıklama **Metni sil** menüsünü açar.

**Bekleyen çağrı işaretleri.** Bir istasyonla çalışırken başka bir çağrı işaretine **Ctrl + tıklama** onu beklemeye alır; RTTY'de satır serbest metnin üstündedir. Nasıl çalıştığı bölüm 5'te, «Bekleyen çağrı işaretleri (Alt+A)» başlığındadır.

**Tüm satırın değişimi.** Değişime tıklamak tüm alanları bir kerede doldurur, tekrarlanan değerleri yalnızca bir kez alır: «599 123 123» → 599 ve 123; «599 KR KR» → 599 ve KR; «599 05 MA 05 MA» → 599, 05 ve MA. Çağrı işaretleri, TU, DE, BK ve diğer hizmet sözcükleri atlanır. Tekrarlar uyuşmazsa («599 123 128») alana en olası değer gider (listede olan, sonra en çok tekrarlanan, sonra aynı istasyondan zaten alınmış seri numarasına en yakın olan) ve siz alanları değiştirene kadar alanların altında **«scambio incerto: Nr 123/128 — controlla»** (belirsiz değişim – denetleyin) görünür. Tüm RTTY yarışmalarında ve diğer dijital modlarda geçerlidir.

**Kayıp rakamlar (kayıp FIGS).** RTTY'de bir sayı harf olarak gelebilir: üst sıradaki on harf (Q W E R T Y U I O P) 1…0 rakamlarıdır. Sayısal bir alana (RST, seri numarası, zon…) gönderilen bir değer kendiliğinden dönüştürülür, ama yalnızca sonuç o alan için makulse (RST 5x9, CQ zonu 1–40…). Alfabetik alanlarda ve çağrı işaretinde hiçbir şey değişmez. Değer, RST atlanarak değişimin ilk boş alanına (veya 599/59 içerene) gider.

### RTTY'de WAE QTC'leri

QTC oturumu alım konumunda açıkken (Ctrl+Z), alınan metnin satırları tabloyu kendiliğinden doldurur; boşluklu (`0000 IC8TEM 999`), tireli (`0000-IC8TEM-999`) veya eğik çizgili olabilirler; `QTC 43/8` başlığı seriyi doldurur.

Satırları, PC'de internetsiz çalışan küçük bir **sinir ağı** arar: bir karakter bozulmuş ya da çevrede başka metin olsa bile saati, çağrı işaretini ve numarayı tanır. Emin olduğu satırlar yeşil, diğerleri **sarı** olur: metne bakın, sonra **OK** ile onaylayın veya **AGN** isteyin. Aynı satır iki kez farklı gelirse, iki kopya uyuşana kadar sarı kalır.

> ⚠ Dikkat: Çok sayıda alım hatası varsa yeşil bir satır bile yanlış olabilir: bir karakterin olası başka bir karaktere dönüşmesi (DL5JS → DL6JS) metinden anlaşılmaz. Şüphedeyseniz AGN isteyin. Ağ, havadan alınan kayıtlarla değil, bilgisayarda oluşturulmuş RTTY metniyle eğitilmiştir.

## 9. SSB, sesli mesajlar ve QTC

### WavPTT gibi sesli mesajlar

SSB, FM ve AM'de F1–F12 tuşlarının her biri, PTT kapalıyken bir WAV dosyası çalar. Gönderim sırasında basılan bir tuş **kuyruğa** girer: 50 ms duraklama ve PTT kapalı kalır. **Esc** keser ve kuyruğu boşaltır.

**Impostazioni › Macro e messaggi vocali…** (Ayarlar › Makrolar ve sesli mesajlar…) içinde, Fonia (Fonik) bölümü:

| Kutu | Ne yapar |
|---|---|
| Volume (Ses düzeyi) | logaritmik: 0 = sessiz, 1 ≈ dosyanın olduğu gibi hali (varsayılan), 50 ≈ ×32, 100 = ×1000; maksimumu aşan tepeler sınırlanır |
| Filtro (Filtre) | yok, 300–2700 Hz (varsayılan), 500–2400 Hz, 500–2100 Hz: kompresörden sonra 4. dereceden Butterworth bant geçiren |
| Compressore (Kompresör) | Spento (Kapalı), 3 (varsayılan) … 13 dB: 2:1, en güçlü tepeler o kadar dB düşer, ardından aynı miktarda dB geri kazanım |
| Ritardo PTT → voce (ms) (PTT → ses gecikmesi) | PTT'nin kapanması ile mesajın başlangıcı arasındaki bekleme, 0–300 (varsayılan 100) |

Her tuş için bir **SSB F1…F12** satırı:

| Öğe | Ne yapar |
|---|---|
| Etichetta (Etiket) | düğme üzerindeki metin |
| Testo (Metin) | mesajın ne söylediğine dair not |
| File WAV (WAV dosyası) | dosya; **…** ile seçilir ve profilin `WAV` klasörüne kopyalanır |
| ▶ | varsayılan ses kartında, PTT olmadan, seçilen ses düzeyi, filtre ve kompresörle deneme dinlemesi |
| ■ | dinlemeyi durdurur |
| composta (oluşturulan) | dosyadan sonra çağrı işareti harf harf söylenir |
| kaydeder | tuş, `{LOG}` gibi QSO'yu da kaydeder; vedayı sesle söylüyorsanız WAV dosyası olmadan da geçerlidir |

**Oluşturulan ses.** Profilin `voce` klasörüne (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella**, Ayarlar › Makrolar ve sesli mesajlar… › Oluşturulan ses › Klasörü aç) her harf ve rakam için bir kayıt koyun: `a.wav` … `z.wav`, `0.wav` … `9.wav` ve «/» eğik çizgisi için `stroke.wav`. «composta» olarak işaretlenmiş bir mesaj, alandaki çağrı işaretini bu kayıtlarla söyler.

> ℹ Not: Linux ve macOS'ta dosya adları büyük-küçük harf duyarlıdır: küçük harf kullanın (`a.wav`).

**TCI.** **Audio e PTT via TCI** (TCI üzerinden ses ve PTT; bölüm 10) ile mesajlar ses kartı yerine TCI üzerinden, PTT dahil, SunSDR/ExpertSDR telsizine gider.

F düğmesi gönderim sırasında sağ altta `▶ Fn etichetta` (etiket) gösterir. Dosya yoksa program bunu söyler.

### QSO kaydedici

**Ayarlar › Telsiz, keyer ve ses… › Ses** bölümünde **QSO kaydedici** her QSO için bir ses parçası kaydeder: varsayılan olarak log'a kayıttan 10 saniye öncesinden 15 saniye sonrasına kadar. Siz açana kadar kapalıdır. Sesi aynı bölümde seçilen girişten, ağ telsizlerinde ise ağdan alır.

WAV dosyaları log'un yanındaki bir klasördedir, QSO başına yaklaşık 0,4 MB. En fazla alan aşılınca (varsayılan log başına 2 GB) en eskileri silinir. Yeniden dinlemek için: log'da QSO'ya Ctrl+sağ tıklayın, **▶ Bu QSO'yu yeniden dinle**. Ses PC kulaklığına gider, asla telsize gitmez ve gönderim yaparsanız durur; başlamazsa **Uscita per l'ascolto** (Dinleme çıkışı) seçin (hemen aşağıda).

### Son 30 saniyeyi yeniden dinleme

Çağrı işaretini veya numarayı anlamadınız mı? **Impostazioni › Radio, keyer e audio… › Audio** (Ayarlar › Telsiz, keyer ve ses… › Ses) içinde **Riascolto degli ultimi 30 secondi** (Son 30 saniyeyi yeniden dinleme) açıkken (varsayılan olarak kapalıdır) **Alt+Y** az önce aldığınızı yeniden dinletir; tekrar basınca durur. **Alt+Shift+Y** onu bir dosyaya kaydeder. Aynısı alt çubuktaki **↺ 30 s** işaretinden de yapılır: yeniden dinlemek için tıklama, kaydetmek için sağ tıklama.

- Ses, siz kaydedene kadar yalnızca bellekte kalır. Tarih, saat, çağrı işareti, bant ve mod içeren `ascolto_…wav` dosyaları logun yanındaki ses klasörüne gider ve kendiliğinden silinmez.
- Kendi gönderimleriniz yoktur. Gönderim yaparsanız yeniden dinleme durur.
- **Uscita per l'ascolto** (Dinleme çıkışı), yani PC kulaklığından duyulur: onu aynı **Audio** (Ses) bölümünde seçin. Bu çıkış ile **Uscita (verso la radio)** (Çıkış, telsize) ikisi de «varsayılan» ise, aynı kartsa veya aynı adı taşıyorsa ya da seçilen kart artık yoksa yeniden dinleme başlamaz. «Yeniden dinleme durdu: …» mesajı nedenini söyler. Kaydedilmiş QSO'lar için de geçerlidir.
- 12 kHz'lik IF ile karttan yeniden dinlenecek ses gelmez.

### Alımda gürültü azaltma (RNNoise)

> **ÖNEMLİ — telsizden değil, bilgisayardan dinlenir.** Temizlenmiş ses **yalnızca bilgisayara bağlı kulaklıktan veya hoparlörlerden** çıkar (**Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Ayarlar › Telsiz, keyer ve ses › Ses › Dinleme çıkışı) içinde seçilen çıkış). **Telsizin** hoparlörü ve kulaklık girişi, tüm gürültüsüyle özgün sesi vermeye devam eder: program bunu değiştiremez. Telsizin sesini kısın (ya da kulaklığı bilgisayara takın), yoksa iki sesi birlikte, birkaç on milisaniye kaymış olarak duyarsınız. İlk açılışta program bunu bir uyarıyla hatırlatır.

SSB, AM ve FM'de program alım sesini **RNNoise** ile temizleyebilir; bu, sesten gürültüyü kaldırmak için küçük bir sinir ağıdır (Xiph.Org, BSD lisansı). Deneme aşamasında bir işlevdir, **varsayılan olarak kapalıdır**.

Yol şöyledir: telsizin sesi (çözücülerle aynı **Ingresso (dalla radio)** (Giriş, telsizden) ya da **Audio dalla rete** (Ağdan ses) ile telsizin ağ sesi) → 48 kHz → 10 ms'lik parçalarla RNNoise → özgün sesle karıştırma → bilgisayarın **Uscita per l'ascolto** (Dinleme çıkışı).

| Kutu (Impostazioni › Radio, keyer e audio › Audio) | Varsayılan | Ne yapar |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (SSB'de gürültü azaltma, RNNoise sinir ağı) | kapalı | bilgisayarın kulaklığında temizlenmiş dinlemeyi açar |
| Uscita per l'ascolto (cuffie del PC) (Dinleme çıkışı, bilgisayarın kulaklığı) | varsayılan | bilgisayarın ses kartı veya kulaklığı; telsize bağlı ses kartı **değil** (o, gönderim içindir). Yeniden dinleme için seçilmesi gerekir, varsayılanda bırakılmaz |
| Miscela (% di audio ripulito) (Karışım, temizlenmiş ses %) | 70 | 100 = yalnızca temizlenmiş ses; 70 = %70 temizlenmiş ve %30 özgün; 0 = yalnızca özgün |
| Riserva audio (ms) (Ses tamponu (ms)) | 30 | giriş ile çıkış arasındaki pay: daha yüksek = daha az kesinti ama daha çok gecikme (telsizin ağ sesiyle en az 60) |

**Ctrl+Shift+N** (ya da alttaki çubukta `NR` üzerine tıklama veya **Visualizza › Riduzione del rumore in SSB** (Görünüm › SSB'de gürültü azaltma)) onu açar ve kapatır.

**Yalnızca fonide.** CW, RTTY ve dijital modlarda ses **olduğu gibi** geçer: ağ sabit tonları gürültü sanıp kaldırır (denemelerde seviyeye göre 0 ile −50 dB arasında, yani öngörülemez biçimde). Bilgisayarın kulaklığı yine de çalmaya devam eder.

> ℹ Not: Giriş kartı CW ve RTTY çözücüleri tarafından da açık tutulur: Windows ve macOS buna her zaman izin verir; Linux'ta PulseAudio veya PipeWire (ya da dsnoop ile ALSA «default» aygıtı) gerekir, yoksa ikisinden biri kartı açamaz ve program bunu bildirir.

**Ne beklenmeli** (300–2700 Hz süzülmüş sentetik ses ve aynı banttaki hışırtıyla ölçümler):

| Sinyal/gürültü | Karışım %70 | Karışım %100 |
|---|---|---|
| 20 dB | sözcükler arası hışırtı −9 dB, ses değişmez | hışırtı −16 dB, ses değişmez, bazı bozulmalar |
| 10 dB | hışırtı −10 dB, ses −2 dB, anlaşılırlık değişmez | hışırtı −26 dB, ses −2 dB, anlaşılırlık biraz düşer |
| 5 dB | hışırtı −10 dB, ses −4 dB | ses −6 dB: sözcük parçaları kaybolur |
| 0 dB | yarar yok | sesi de kaldırır (−14 dB) |

Uygulamada: **güçlü ve orta** sinyallerle dinlemek çok daha dinlendiricidir (sözcükler arasındaki hışırtı kaybolur); **sınırdaki** sinyallerde karışımı düşürün ya da kapatın, çünkü ağ zayıf sesi de kaldırabilir. Bu yüzden varsayılan karışım %70'tir.

**Gecikme ve CPU.** Girişten kulaklığa yaklaşık 60–70 ms (10 ms kart, 20 ms ağ, tampon, 10 ms çıkış). RNNoise bir çekirdeğin yaklaşık %1–2'sini (2,3 GHz'lik bir Xeon'da her 10 ms ses için 0,12 ms) ve 1 MB'tan az bellek kullanır. Alttaki çubukta `NR 1,2 %` kullanılan CPU'yu gösterir; fareyle üzerine gelince gecikme, tepe, ses olasılığı ve ses kesintileri görünür (hata durumunda tanılama dosyasında da).

**Neden 2018 modeli.** RNNoise'un en yeni modeli (2025), her SSB süzgecinin yaptığı gibi 250–300 Hz altındaki baslar kesildiğinde SSB sesini kaldırır (temiz seste bile −20 dB); 2018 modeli (RNNoise 0.1.1) sesi olduğu gibi bırakır. Ayrıntılar `native/rnnoise/README.md` içinde.

### QTC (WAE)

WAE yarışmalarında **QTC oturumu** **Ctrl+Z** ile açılır; kapalıyken paneli görünmez. Her Ctrl+Z bir sonraki duruma geçer: **alım**, **gönderim**, kapalı. Kuralların izin vermediği yönler atlanır: CW ve SSB'de bir Avrupalının yalnızca alımı, Avrupa dışındakinin yalnızca gönderimi vardır. Fareyle, yalnızca WAE yarışmalarında, alanların yanındaki iki düğme kullanılır: **Ricevi QTC** (QTC al) ve **Trasmetti QTC** (QTC gönder); açık olan yeşildir, bir tıklama daha oturumu kapatır.

QTC aldığınız ya da gönderdiğiniz istasyon, sol alttaki **Nominativo** (Çağrı işareti) alanında yazan istasyondur.

**Seri.** `QTC 43/8` şu demektir: 43 numaralı seri, içinde 8 QTC var. İlk sayı serileri 1'den başlayarak sayar ve onu gönderen verir; QSO'ların sıra numaralarıyla hiçbir ilgisi yoktur. Gönderimde onu program koyar, alımda siz yazarsınız (ya da program RTTY metninden okur).

**Renkler.** Her kutu, veri eksikse kırmızı, uyuşmuyorsa veya kontrol edilmesi gerekiyorsa sarı, **veri tutarlıysa yeşildir**: 0000 ile 2359 arasında saat, makul bir çağrı işareti, 1 ile 4 haneli numara. Yeşil «olası bir biçimde yazılmış» demektir, «doğru alınmış» demek değildir: 6 olarak duyulan bir 5 yeşil kalır. Alımda ne MASTER.SCP'de ne de logda bulunan bir çağrı işareti sarı kalır; doğruysa satır yine de kaydedilir.

**Alım**

| Düğme | Ne yapar |
|---|---|
| Pronto (Hazır) | alıma hazır olduğunuzu bildirir (`QRV`) |
| Intest. AGN (Başlık AGN) | başlığı, yani seri numarasını ve QTC sayısını yeniden ister |
| AGN 1 … AGN 10 | o satırı yeniden ister; yeniden gelince öncekinin yerini alır |
| AGN mancanti (Eksikler AGN) | eksik veya sarı satırların hepsini birlikte ister; soldaki numaralarla hangileri olacağını siz seçersiniz |
| Tutto AGN (Tümü AGN) | bütün seriyi yeniden ister |
| Roger | satırın alındığını onaylar; CW ve SSB'de numarada Enter'a basınca kendiliğinden gider |
| OK | RTTY'de: sarı satır bu hâliyle doğrudur |
| Salva (Kaydet) | QTC'leri loga koyar ve kapatır |

**CW** ve **SSB**'de dikte edilen satırı yazın ve numarada **Enter**'a basın: roger gider (CW'de yalnızca `R`) ve imleç sonraki satıra geçer. SSB'de roger sesle söylenir ya da düğmeye sağ tıklayarak seçilen bir WAV dosyası söyler. **RTTY**'de satırlar alınan metinden kendiliğinden dolar (RTTY bölümüne bakın).

**Gönderim.** Açılışta satırlar, henüz aktarılmamış en eski QSO'larla hazırdır: istasyon başına en çok 10, asla o istasyonun kendi QSO'ları değil. QTC olarak gönderilmiş bir QSO, sonradan çağrı işaretini, saatini veya numarasını düzeltseniz bile yeniden gönderilmez; eski sürümlerle yapılmış ve içe aktarılmış loglarda bir düzeltme onu yeniden gönderilecekler arasına sokabilir: orada kontrol edin.

| Düğme | Ne yapar |
|---|---|
| Pronto? (Hazır mı?) | karşı tarafın hazır olup olmadığını sorar (`QRV QTC?`, RTTY'de `R U QRV BK`) |
| Manda intest. (Başlığı gönder) | başlığı gönderir veya tekrarlar |
| Manda 1 … Manda 10 (Gönder 1 … Gönder 10) | o satırı gönderir veya tekrarlar; ✓ = zaten gönderildi |
| Manda tutto (Tümünü gönder) | yalnızca RTTY: başlık, tüm satırlar ve onay isteği |
| Manda scelte (Seçilenleri gönder) | soldaki numaralarla seçilen satırları tekrarlar |
| Prepara dal log (Logdan hazırla) | seriyi yeniden oluşturur |
| Salva (Kaydet) | QTC'leri loga koyar |

CW ve SSB'de satır satır ilerlenir: Enter satırı gönderir ve sonrakine geçer, siz roger'ı beklersiniz. SSB'de sesle okursunuz; harflerin ve rakamların WAV dosyaları varsa bunu program yapar.

RTTY'de her QTC **kendi satırında** gönderilir:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Alınan QTC'leri kaydetmek.** «Salva» (Kaydet) düğmesine bastığınızda, paneli kapattığınızda veya başka bir istasyona geçtiğinizde program seriye bakar:

- **tam ve okunaklıysa** (başlıkta belirtilen kadar satır, sarı hiçbir şey yok) kendiliğinden kaydedilir;
- **bir şey eksikse** nedenleriyle birlikte sorar, örneğin «W1AW: 10 satırdan 5'i alındı: kaydedilsin mi, silinsin mi?»: **Salva** (Kaydet) tam satırları tutar, **Cancella** (Sil) onları atar, **Continua a copiare** (Almaya devam et; Enter ve Esc de olur) seriye döner.

Satırlar her zaman onları gönderen istasyona aittir: çağrı işaretini düzeltirseniz onu izlerler, başka bir istasyon yazarsanız önce onlar sonuçlandırılır. Program seri açıkken kapanırsa satırlar kaybolmaz: yeniden açılınca «… QTC'lerinin … satırı henüz kaydedilmedi: geri almak için Ctrl+Z» yazar.

QTC'ler ancak kaydedildiklerinde loga girer ve skor artar: her QTC için iki tarafa da 1 puan. Gönderimde «Salva» (Kaydet) çağrı işaretini, seriyi, saatleri, numaraları ve istasyon başına 10 sınırını kontrol eder. Kuralların izin vermediği bir yön bildirilir, ama yasaklanmaz. Cabrillo'da `QTC:` satırları olarak yer alırlar.

Roger, AGN, hazır ve kapanış metinleri ilgili düğmeye sağ tıklanarak değiştirilir.

**Logda QTC'ler.** Her QTC'nin logda zaman sırasına göre ve farklı renkte kendi satırı vardır: Modo (Mod) sütununda, N1MM'deki gibi «RQTC» (alındı) veya «SQTC» (gönderildi), Nominativo (Çağrı işareti) sütununda QTC alışverişini yaptığınız istasyon, değişim sütunlarında seri, saat, çağrı işareti ve numara, en sonda «QTC ricevuto» (QTC alındı) veya «QTC mandato» (QTC gönderildi) yer alır. Düzeltmek için çift tıklama veya sağ tıklama, silmek için Del (onay ister); Ctrl+Shift+Z geri alır ve birlikte kaydedilen bir seriyi tek seferde kaldırır.

**QTC penceresi (Alt+Q).** Alandaki çağrı işareti için ya da alan boşsa son QSO için ayrı bir pencere açar. Avrupalıysanız **Ricezione** (Alım) konumunda açılır: seride olası satır sayısı zaten vardır (örn. «/10», ya da zaten 7 aldıysanız «/3») ve imleç, gönderenin bildirdiği seri numarasındadır; istasyon başına 10 QTC sınırını aşan satırlar kapalıdır. CW ve SSB'de dikte edilen satırları yazın (numarada Enter = sonraki satır); RTTY'de alınan metnin satırlarına tıklayın ya da onları «Riga» (Satır) alanına yapıştırın. **Ctrl+Enter** seriyi kaydeder; pencereyi kapatırken paneldeki kuralların aynısı geçerlidir. Avrupa dışından (ya da «Invio» (Gönderim) seçildiğinde) pencere bir sonraki seriyi henüz aktarılmamış QSO'ların **kuyruğundan** hazırlar: en çok 10, asla istasyonun kendisiyle yapılan QSO'lar değil, onunla kalan QTC'ler içinde, seri numarası en son gönderileni izler; **Trasmetti serie** (Seriyi gönder) onu gönderir (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Aktarıldı olarak işaretle) kaydeder ve bir sonrakini hazırlar.

**Hatırlatma.** Size hâlâ QTC verebilecek bir istasyonla QSO'dan sonra «QTC? 3 ancora possibili con W1AW» (W1AW ile 3 tane daha mümkün) görünür; **Shift+Alt+Q** CW veya RTTY'de «QTC?» gönderir (fonide sesle sorulur). Bir çağrı işareti yazarken alanların altındaki satır «QTC: 7 ricevuti, 3 ancora possibili» (7 alındı, 3 tane daha mümkün) der.

**QTC'lerin yönü.** CW ve SSB: yalnızca Avrupa dışındakilerden Avrupalılara. RTTY: DARC kuralları (§12) «Only QTC traffic must be performed between different continents» der, yani farklı kıtalardaki istasyonlar arasında; bir Avrupalı için bu «yalnızca dünyanın geri kalanıyla» ile aynıdır. Dolayısıyla bir Avrupalı RTTY'de Avrupa dışındaki tüm dünyayla QTC alışverişi yapabilir, ama kurallar örneğin Japonya–Amerika Birleşik Devletleri arasında da buna izin verir: program kurallara uyar.

**Çarpanların ağırlığı.** WAE'de yeni bir ülke 80 m'de ×4, 40 m'de ×3, 20, 15 ve 10 m'de ×2 değerindedir: alanların altındaki satır ve band map bunu gösterir («+4 molt.»). Avrupalılar için W, VE, VK, ZL, ZS, JA, BY, PY ve Asya Rusyası çağrı bölgesine göre sayılır: taşınabilir K1ABC/6, eğik çizgiden sonraki bölge (W6) sayılır.

## 10. Telsiz, PTT, TUNE, ağ telsizleri, amplifikatörler, rotorlar

Her şey **Impostazioni › Radio, keyer e audio…** (Ayarlar › Telsiz, keyer ve ses…) içinde ayarlanır; OK ile bağlantı hemen yeniden başlar. Her kutu 15. bölümde açıklanmıştır.

### Telsiz bağlantısı

| Bağlantı | Kullanım |
|---|---|
| nessuna radio (telsiz yok) | frekans ve mod elle değiştirilir |
| porta COM / USB (Hamlib) (COM / USB portu) | YA-CONTEST içinde Hamlib. **Porta condivisa** (Paylaşılan port) ile YA-CONTEST portu açar ve Hamlib dahili bir köprüden geçer: CAT, PTT, CW ve FSK aynı portta olabilir (örn. IC-7300) |
| Icom in rete LAN (LAN ağında Icom) | RS-BA1 protokolü, wfview gibi: YA-CONTEST UDP oturumu açar ve Hamlib yerel köprüden CI-V konuşur |
| Kenwood TS-890 / TS-990 in rete LAN (LAN ağında) | KNS: YA-CONTEST oturum açar ve Hamlib yerel köprüden CAT konuşur |
| rigctld esterno (harici rigctld) | yazılan adresteki Hamlib arka plan programı (varsayılan 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (uzak sunucu) | istasyonun telsizi, telsizin yanındaki bir IP-TRX-CTRL sunucusu üzerinden: ağda şifrelenmiş CAT, PTT, CW ve ses (bkz. «IP-TRX-CTRL ile uzak istasyon») |

Telsiz listesi yüklü Hamlib kütüphanesinden gelir (yoksa `data/hamlib_rigs.csv` dosyasından): başta Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache, ardından diğer markalar. Aramak için ilk harfleri yazın. Parantez içindeki sayı Hamlib modelidir.

Telsiz yanıt vermezse veya USB kablosu çıkarsa program kendiliğinden yeniden dener: telsiz geri gelince ayarları yeniden açmak gerekmez. Okunan frekans şeride gider; telsizin modu programın modunu değiştirir (yalnızca FT8/FT4 olan bir yarışmada veya WSJT-X etkinken DATA/USB, FT8/FT4 sayılır). Program her bant ve mod için son frekansı hatırlar. Telsiz bir frekansı reddederse (sahip olmadığı bant, aşılan sınır) ekran ve log gerçek frekansa döner.

**DATA'nın anlamı.** Birçok telsiz DATA modunu (USB-D, LSB-D) hem RTTY hem de PC'den sesli mesajlar için kullanır. **Impostazioni › Radio, keyer e audio…** (Ayarlar › Telsiz, keyer ve ses…) içinde bunun log için ne anlama geldiğini seçersiniz: **secondo il contest** (yarışmaya göre; varsayılan), **RTTY** veya **SSB**. «Yarışmaya göre», fonisi olan, RTTY'si ve dijitali olmayan yarışmalarda SSB, diğerlerinde RTTY demektir. SSB ile telsiz DATA'da kalır.

**CAT kesildi.** Telsiz artık yanıt vermezse frekans «CAT kesildi» yazısıyla kırmızı olur ve log son okunan frekansla sürer. İlk QSO'da bir pencere «… ile QSO hangi banttaydı?» diye sorar: ← → bandı, ↑ ↓ modu değiştirir, Enter onaylar, Esc olduğu gibi bırakır; sonra CAT geri gelene kadar bir daha sormaz. Böyle yapılan QSO'ların Bant sütununda «⚠» vardır ve gözden geçirilecekler arasına girer (bölüm 5). CAT geri gelince ekran yeniden telsizle eşleşir. **Se il CAT cade** (CAT kesilirse) ile kapatılır (bölüm 15).

**IC-9700: MAIN ve SUB.** Program, gönderimin yapıldığı MAIN ile çalışır. Telsizin panelinden bant değiştirdiğinizde ve bağlantı kurulurken **dinleme 432,200 ?** görünebilir: SUB'ı mı seçtiğiniz, yoksa MAIN'in mi bant değiştirdiği henüz bilinmiyordur.

- Göndermeden, numara vermeden veya kaydetmeden önce **bunu kendisi denetler**: bir an MAIN'e geçer ve SUB'a döner.
- MAIN başka bir banttaysa mesaj gitmez ve QSO kaydedilmez. Log, numara ve rotor o banda geçer: numaraya bakın ve yineleyin.
- Telsiz zaten gönderimdeyse veya yanıt vermiyorsa gönderim ve kayıt yapılmaz: PTT'yi bırakın ve yineleyin.
- **«dinleme» üzerine bir tıklama** bunu hemen belirler: o andan itibaren MAIN, dinlediğiniz frekanstadır.

> ⚠ Dikkat: PTT'ye elle basıldığında program önceden denetleyemez. Panelden bant değiştirdikten sonra **dinleme** üzerine tıklayın, sonra gönderin: o ana kadar amplifikatör ve rotor önceki bantta kalır.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (±9900 Hz'e kadar), telsiz durumunda gösterilir.

**Her mod için ayrı filtre.** Mod programdan veya telsizden değiştiğinde YA-CONTEST telsize o modun filtre genişliğini gönderir: varsayılan olarak CW'de 600 Hz, RTTY'de 250 Hz, SSB'de 2400 Hz. **Ctrl+Shift+F** (veya alttaki çubukta «Filtro … Hz» üzerine tıklama) dardan genişe ve genişten dara geçirir; filtreyi telsizden değiştirirseniz seçiminiz mod değişene kadar korunur. Her telsizin kendi genişlikleri vardır: istenenden daha dar birini seçerse program bir sonrakini dener. Gönderme sırasında filtreye dokunulmaz; AM ve FM'de telsizinki kalır. Telsiz izin veriyorsa Hamlib (kablo ve ağ), rigctld ve IP-TRX-CTRL ile çalışır.

**RTTY filtresi ve tonlar.** FSK'da (telsiz RTTY modunda) filtreyi telsiz kendi mark'ına göre ortalar. AFSK'da telsiz LSB veri modundadır ve filtresinin merkezi 1500 Hz'dir: mark 2125 iken 250 Hz'lik bir filtre tonları keserdi, bu yüzden program onları içine alan genişliği (1700 Hz) ister. AFSK'da gerçekten 250 Hz kullanmak için mark **1415** ve shift 170 kullanın: tonlar filtrenin ortasına düşer.

### LAN sesli ağ telsizleri

Ağdaki Icom ve Kenwood için telsizin IP adresini, portunu (0 = standart: Icom 50001, Kenwood 60000), kullanıcı adını ve parolasını yazın. **Audio dalla rete** (Ağdan ses) ile alım (CW, RTTY, şelale) ile AFSK, sesli mesaj ve TUNE gönderimi ses kartı olmadan LAN üzerinden geçer. Icom: telsizin ses akışı (port 50003). Kenwood: KNS VoIP (UDP portu 60001; telsizin menüsünde modülasyon kaynağı LAN olarak ayarlanmalıdır).

> ⚠ Dikkat: Ağ üzerinden ses henüz denenmelidir: biçimler wfview ve open890'dan alınmıştır. Kenwood ile, başka bir program (ARCP-890) telsize bağlıysa telsiz bağlantıyı reddeder.

**IP-TRX-CTRL'deki gibi.** Ağ telsizlerine doğrudan bağlantı, IP-TRX-CTRL'den (IC8TEM'in) birkaç çözüm kullanır:
- Icom: akış isteğinde her zaman telsizin tam kimliği (16 bayt) gider, IP-TRX-CTRL ve MSHV-IC8TEM'deki gibi: IC-7300MK2 için gereklidir;
- Icom: ses hiçbir zaman 24 kHz'de istenmez (telsizler bu birleşimi kabul eder ama sonra ses göndermez): 16 veya 48 kHz kullanılır;
- Icom: **telsizin spektrum skopu** (CI-V komutu 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) ağ CI-V akışıyla gelir ve panadapter olur: **Impostazioni › Radio › Panadapter › Sorgente** (Ayarlar › Telsiz › Panadapter › Kaynak) içinde «Spettro della radio» (Telsizin spektrumu) seçin. Skop satırları Hamlib'e ulaşmaz. Telsiz bunları göndermeyi bırakırsa (skop ayarlarında değişiklik) program 5 saniye sonra yeniden açar;
- Kenwood TS-890S: telsize giden ses zayıflatılmış başlar (0,09, IP-TRX-CTRL'nin open890rc'den aldığı ölçüm), çünkü telsiz tam PCM'den çok önce tam skalaya ulaşır. İlk seferde ALC'yi kontrol edin.

### IP-TRX-CTRL ile uzak istasyon

**IP-TRX-CTRL** (IC8TEM'in programı) ile telsizin yanındaki bir PC **sunucu** görevi görür: telsizi yönetir (Hamlib, ağ üzerinden Icom veya Kenwood, TCI) ve sesini gönderir. **IP-TRX-CTRL (server remoto)** (uzak sunucu) bağlantısıyla YA-CONTEST, IP-TRX-CTRL'nin grafik istemcisinin yerini alır: onun protokolünü doğrudan konuşur, bu yüzden **sanal seri portlar gerekmez**, aradaki programlar da. Logger operatörün PC'sinde, telsiz evde veya kulüpte.

**Neler geçer.**
- **CAT**: frekans, mod, split (VFO B). Uzak telsizin frekansı programın normal frekansıdır: band map, log, cluster, band decoder'lara giden RadioInfo UDP uzak telsizi izler.
- **PTT**: programdan (makrolar, sesli mesajlar, TUNE, elle PTT); YA-CONTEST onu her 250 ms'de yeniler, sunucu ise yenilenmeden geçen 1 saniye sonra kendiliğinden bırakır (yayın sırasında bağlantı koptu). PC'nin PTT yöntemi (DTR/RTS, VOX) burada önemli değildir: PTT her zaman sunucudan geçer.
- **CW**: makrolar ve yazılan metin, YA-CONTEST'in hızıyla metin olarak gider. Sunucu onu orada seçilen yöntemle yayınlar (CAT üzerinden telsizin keyer'ı veya DTR/RTS ile anahtarlama): YA-CONTEST'in bunu bilmesi gerekmez. Alt çubukta («Remoto…» ipucu) ve ayarlarda sunucunun nasıl çalıştığı okunur, örneğin «PTT CAT · CW via CAT».
- **Kulaklıkta ses**: alış sıkıştırılmış gelir (Opus, 16 kbit/s, 8 kHz) ve CW ve RTTY çözücülerine, şelaleye ve **PC'ye bağlı kulaklığa** gider (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Ayarlar › Telsiz › IP-TRX-CTRL › PC kulaklığı). Gürültü azaltma açıkken (Ctrl+Shift+N) SSB, AM ve FM'de RNNoise'dan geçer.
- **Mikrofon ve mesajlar**: SSB, AM ve FM'de, PTT sırasında PC'nin mikrofonu telsize gider; sesli mesajlar (WAV), AFSK ve TUNE ağ sesinden geçer ve mikrofona göre önceliklidir.
- **Panadapter** (geniş bant akışı, isteğe bağlı): sunucu sağlıyorsa telsizin spektrumu (sunucuda: Impostazioni › Panadapter). Panadapter kaynağı: «Spettro della radio» (Telsizin spektrumu).

> ⚠ Önemli: Uzak telsizin sesi yalnızca **PC'ye bağlı** kulaklık veya hoparlörlerden duyulur. Telsiz uzaktadır: kulaklık girişi ve hoparlörü istasyondadır.

**Uzak telsizin kumandaları.** Telsiz şeridinin altındaki panelde, sunucu bağlı olduğu sürece şunlar vardır:
- **ATU**: telsizin anten tuner'ı, devrede veya devre dışı (sunucu 0.6.3 veya sonrası; telsiz bildirmiyorsa kapalı);
- **FIL**: telsizde gerçekten ayarlı olan filtre genişliği; değiştirmek için tıklayın;
- **SWR kilidini aç**: sunucu yüksek SWR nedeniyle gönderimi durdurduğunda görünür. Anteni kontrol edin, sonra kilidi açın.

Tuner kullanılabiliyorsa **TUNE** düğmesi uzak telsizin akort işlemini başlatır. **0.6.3** sunucusunda bu işlem gönderimi birkaç dakika engelleyebilir: sunucuyu 0.6.4'e güncelleyin. Uzak istasyonun rotorları «Rotorlar» kısmındadır (sunucu 0.6.5 veya sonrası).

**Yayın sırasında QSY yok.** Yayın yapılırken (programın PTT'si veya sunucuya göre yayında olan telsiz) frekans, mod ve split değişmez: program bunu bir uyarıyla söyler. Sunucu da reddeder (IP-TRX-CTRL'nin «yayın sırasında frekans değişikliği yok» seçeneği).

**Sunucuyu hazırlama (bir kez).**
1. Telsizin PC'sine IP-TRX-CTRL'yi kurun (sürüm 0.3.6 veya sonrası; 0.5.4 denendi) ve telsiz ve sesle **sunucu** olarak ayarlayın.
2. **Impostazioni › PORTE APERTE SUL ROUTER** (Ayarlar › Router'da açık portlar) içinde iki sabit port seçin, **Controllo** (Kontrol, TCP) ve **Audio** (Ses, TCP ve UDP), ve **Usa queste porte** (Bu portları kullan) düğmesine basın. Sabit portlar olmadan sunucu her açılışta yenilerini seçer ve YA-CONTEST bunları bilemez.
3. Ev dışından: istasyonun router'ında iki portu sunucu PC'sine yönlendirin (veya bir VPN kullanın). Yerel ağda hiçbir şey gerekmez.

**YA-CONTEST'i bağlama.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Ayarlar › Telsiz, keyer ve ses › Bağlantı): «IP-TRX-CTRL (server remoto)».
2. **IP-TRX-CTRL** sekmesi: sunucunun adresi (IP, ad veya VPN adresi), kontrol portu ve ses portu.
3. **Abbinamento** (Eşleştirme), yalnızca bir kez: sunucuda «Abbina un nuovo client» (Yeni istemci eşleştir) penceresini açın ve YA-CONTEST'e **10 haneli numarayı** yazın (10 dakika geçerli), sonra **Abbina** (Eşleştir). Alternatif olarak, etkinse sunucunun **12 haneli sabit kodu** (bu şekilde eşleşen istemciler genellikle **yalnızca dinleme** ile başlar: sunucuda yetkilendirilir). Gösterilen parmak izini (örn. «BA7E 5C3B AB82 5F24») sunucununkiyle karşılaştırın, sonra **OK**.
4. PC'nin kulaklığını ve mikrofonunu ve **Flusso a banda larga** (Geniş bant akışı) seçeneğini seçin.

IP-TRX-CTRL grafik istemcisinin MQTT broker'ları üzerinden otomatik sunucu bulma, port döngüsü ve UPnP özellikleri YA-CONTEST'te yoktur: adres ve portlar elle yazılır.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Geniş bant akışı: Otomatik / Her zaman / Asla) Komutlar ve kulaklıktaki ses her zaman geçer; panadapter (ve telsize giden biraz daha iyi ses, 16 yerine Opus 24 kbit/s) yalnızca hat kaldırırsa.
- **Automatico** (Otomatik, önerilir): program her 2 saniyede gecikmeyi (ping), jitter'ı ve ses kaybını ve beklenen sesin ne kadarının geldiğini ölçer. Art arda iki ölçümde kayıp %3'ü, jitter 40 ms'yi, gecikme 400 ms'yi aşarsa veya sesin %85'inden azı gelirse geniş bant **askıya alınır**: yalnızca komutlar ve kulaklıktaki ses kalır. 10 saniyelik iyi hattan sonra geri gelir (kayıp %1'in, jitter 20 ms'nin, gecikme 250 ms'nin altında); her yeni askıya alma beklemeyi iki katına çıkarır (2 dakikaya kadar), böylece panadapter gidip gelmez. Bunlar IP-TRX-CTRL 0.6.0'daki eşiklerin aynısıdır.
- **Sempre** (Her zaman): panadapter kötü hatta da geçer (sesten bant alabilir).
- **Mai** (Asla): yalnızca komutlar ve kulaklıktaki ses (yavaş, kullanım başına ücretli mobil hatlar).

**Alt çubukta** «Remoto: banda larga» (geniş bant) veya «Remoto: solo comandi e audio» (yalnızca komutlar ve ses, vurgulu) görünür, ölçümler ipucundadır; panadapterde, spektrum gelene kadar nedeni («banda larga sospesa, collegamento instabile»: geniş bant askıda, bağlantı kararsız).

**Diğer istemciler.** Bir IP-TRX-CTRL sunucusu aynı anda tek bir operatörün yayın yapmasına izin verir. Zaten biri varsa YA-CONTEST «server occupato» (sunucu meşgul) alır ve her 30 saniyede kendiliğinden yeniden dener ya da **yalnızca dinleme** moduna girer (ses ve telsiz, yayın yok). Telsizde yerel operatör yayın yaparsa sunucu uzaktan yayını birkaç dakika engeller ve bunu söyler.

**Güvenlik.**
- Tüm trafik (komutlar, ses, spektrum) **AES-256-GCM** ile şifrelenir; her oturumun yeni anahtarları vardır (eşleştirme anahtarıyla doğrulanan ECDH P-256 değişimi: anahtarı çalan, daha önce kaydedilmiş oturumları çözemez).
- **Eşleştirme anahtarı**, telsizlerin ve hizmetlerin parolaları gibi YA-CONTEST ayarlarında (impostazioni.json ve kopyaları `.buona` ile `.illeggibile`) durur: bu dosyaları başkalarına vermeyin. Erişimi kaldırmak için: sunucuda o istemci için «togli l'accesso» (erişimi kaldır), YA-CONTEST'te «Dimentica» (Unut).
- Numaralar ve anahtarlar asla kayıtlara girmez: `diagnosi/remoto.log` içinde yalnızca durumlar ve hat ölçümleri vardır.
- Sunucunun **sabit kodu** kullanışlıdır ama geçici numaradan daha az güvenlidir: yalnızca güvendiğiniz kişilere verin. Sunucu çok fazla hatalı koddan sonra eşleştirmeleri askıya alır.
- Sunucunun internete açık portları yalnızca eşleşmiş istemcileri kabul eder; VPN ile açmaya gerek yoktur.
- CW ve PTT'ye her zaman sunucu karar verir: azami yayın süresi, SWR koruması (yüksek SWR'de yayın engellenir, kilit sunucudan açılır), yerel operatörün önceliği.

### CW alımında SDRplay ve diversity

NBMODES-IC8TEM'de olduğu gibi, bir SDRplay alıcısı (RSP1A, RSPdx, RSPduo…) CW alımında telsize eşlik edebilir. SDRplay'in sitesinden kurulan SDRplay API'si gerekir: YA-CONTEST'e dahil değildir. **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Ayarlar › Telsiz, keyer ve ses… › CW alımında SDRplay) içinden, CW kod çözücü açıkken açılır.

- SDR telsizin frekansını kendiliğinden izler. Merkezi sinyalin 25 kHz yanında durur, böylece merkezdeki parazit onu örtmez.
- **LO lock** (varsayılan olarak açık, SDRuno'daki LO LOCK düğmesi gibi): SDR'nin merkezi (LO) sabit kalır ve yalnızca kanal kayar; yalnızca frekans alınan bandın dışına çıktığında yeniden ortalanır. Kapalı: sinyal merkeze yaklaştığında da yeniden ortalanır.
- IQ'dan CW kanalı elde edilir; filtre telsizinki kadar geniş ve aynı notadadır (pitch).
- **Diversity** açık: telsiz ve SDR birlikte çalışır. Program ikisi arasındaki gecikmeyi (ses kartına karşı USB) sürekli ölçer ve telafi eder; her 10 ms'de kod çözücü sinyali daha iyi olan alıcıyı dinler ve ikisinden biri sönümlendiğinde (fading) saniyenin beşte birinden kısa sürede geçiş yapar. CW satırında hangisinin aldığı, ikisinin sinyal/gürültü oranı ve gecikme görünür.
- Diversity kapalı: kod çözücü yalnızca SDR'yi dinler.

> ℹ Not: Diversity, telsizin ses kartından gelen sesiyle çalışır. Ağ üzerindeki telsizlerle (LAN ses) SDR tek başına kullanılabilir.

**TCI ve ExtIO.** Panadapter ve skimmer'lar için dört I/Q kaynağı vardır: SDRplay, IC-7610 (aşağıda), TCI ve ExtIO. Kaynak şuradan seçilir: **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Ayarlar › Telsiz, keyer ve ses… › Panadapter › I/Q kaynağı).

- **TCI (SunSDR ve uyumlular)**: I/Q, başka program gerekmeden ağ üzerinden ExpertSDR'den gelir. ExpertSDR'de TCI'yi etkinleştirin, **Indirizzo TCI** (TCI adresi) alanını kontrol edin, sonra **TCI: ricevitore** (TCI: alıcı; 0 = birincisi) ve **TCI: larghezza dell'I/Q** (TCI: I/Q genişliği; 48, 96, 192 veya 384 kHz) seçin. Spektrumun merkezi ExpertSDR'ninkidir; YA-CONTEST onu yalnızca telsizin frekansı alınan bandın dışına çıkarsa kaydırır. Bağlantı koparsa program kendiliğinden yeniden dener.
- **ExtIO (Winrad/HDSDR DLL'i, yalnızca Windows)**: **ExtIO: DLL del ricevitore** (ExtIO: alıcının DLL'i) alanına üreticinin verdiği 32 veya 64 bit DLL'in yolunu yazın. DLL, YA-CONTEST'e dahil değildir ve ayrı bir programda çalışır: takılırsa log çalışmaya devam eder. **ExtIO: finestra della DLL** (ExtIO: DLL penceresi) DLL'in kendi denetimlerini gösterir (kazanç, anten, örnekleme hızı); ayarları bir sonraki sefer için hatırlanır.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Görünüm › Panadapter (SDRplay / IC-7610)…) ayrı bir pencere açar (başka bir ekrana taşınabilir); içinde SDR'nin aldığı tüm bandın (varsayılan 192 kHz) spektrumu (üstte) ve şelalesi (altta) vardır, CW dışında da: SDR zaten açık değilse panadapter için açılır. Pencere yalnızca siz seçtiğinizde açılır: seçilen kaynak yoksa telsizin spektrumunu, o da yoksa sesini kullanır.

- üstteki ölçek gerçek frekanstadır, transverterlerle de (telsizin veya SDR'nin);
- **turuncu çizgi** telsizin frekansıdır; farenin altında kesikli bir çizgi o noktanın frekansını gösterir;
- bir sinyale **tıklama**: telsiz o frekansa gider (telsizin transverteriyle doğru ara frekansa);
- **yakınlaştırma**: genişlik menüsü (**tümü**, 100, 50, 20, 10, 5 veya **3 kHz**) spektrumu telsizin frekansı çevresinde daraltır; **+ / −** veya **Ctrl + tekerlek** ile de olur. Yaklaşık 30 kHz'in altında, bir SDR ile veya IC-7610'un I/Q'su ile, spektrum daha ince olarak yeniden hesaplanır ve 50 Hz aralıklı iki CW istasyonu ayrı görünür; telsizden hazır gelen spektrumda yalnızca çizim büyütülür. Görünüm telsizi izler ve seçilen genişlik korunur;
- **fare tekerleği**: ölçeğin dinamiği (20 ile 100 dB arası); **Shift + fare tekerleği**: taban seviyesi;
- **LO lock** açıkken telsiz alınan bandın içinde hareket ederken pencere sabit kalır; yalnızca frekans kenarlardan çıktığında kayar.

**Panadapter'den split.** Spektrumun bir noktasına **sağ tıklama**: telsiz o frekansta gönderir ve olduğu yerde almaya devam eder (VFO B ile split, Hamlib veya rigctld üzerinden). Gönderme frekansı **kırmızı kesikli çizgidir** (altta ve üst çubukta «TX» ve frekansla). Split'i kapatmak için: **kırmızı çizgiye sağ tıklama** veya **Split off** düğmesi. Beacon segmentlerinde gönderme engelliyse (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Ayarlar › Telsiz, keyer ve ses… › Transverter › Beacon'lar)), o segmentlerde split bir uyarıyla reddedilir; split'te beacon engeli alma frekansını değil, gönderme frekansını denetler. Gönderme sırasında split olmaz.

**Spektrum üzerinde spotlar.** Cluster spotları, band map'teki gibi, kendi frekanslarında spektrumun üstünde görünür: duruma göre renkli çağrı işareti (çarpan, tekrar üstü çizili, yeni), üst üste binmemeleri için birkaç satıra dağıtılmış etiketler (yer bulamayanlar frekansta bir çizgi olarak kalır). **Çağrı işaretine tıklama** = QSY, çağrı işareti alana ve S&P, band map'teki gibi; fare etiketin üzerindeyken spotu kimin verdiğini ve yorumu gösterir. Çubuktaki **Spot** kutusu onları gizler.

**VHF yarışmaları: ON4KST sohbeti ve cluster.** **YA-CONTEST-VHF** modülü açık ve ON4KST sohbetine bağlıyken, yarışma bandında bir frekans içeren mesajlar («QRV 144.300», «cq 144,050 cw», «144300», geçerli bantta geçerli olan «.370» kısaltması da) panadapter'e ulaşır: istasyon spektrumda **mor** bir etiket ve bir çerçeveyle görünür. VHF yarışmalarında (50 MHz ve üstü bantlar) sağda, frekans içeren ON4KST mesajlarını (KST işaretli) ve bandın cluster spotlarını gösteren bir **sütun** vardır, en yeniler üstte; bir satıra tıklama = QSY ve çağrı işareti alana. **Elenco** (Liste) kutusu onu gösterir veya gizler. Sohbet metninin istasyonları taşımasını istemiyorsanız, VHF modülünün ayarlarında **Mesajlarda duyurulan frekansları tanı** seçeneğini kapatın.

**Hız, ortalama ve renkler.** Panadapter çubuğunda ve **Impostazioni › Radio, keyer e audio… › Panadapter** (Ayarlar › Telsiz, keyer ve ses… › Panadapter) içinde:

- **righe/s** (satır/s): şelalenin hızı (saniyede 2 ile 40 satır arası);
- **media** (ortalama): spektrumun yaklaşık N satır üzerinden ortalaması (1 = yok): daha sakin bir çizgi zayıf sinyalleri daha iyi gösterir;
- şelalenin **colori** (renkleri): **blu notte** (gece mavisi) (varsayılan) ve **NBMODES default**, NBMODES-IC8TEM'dekilerle aynı, sonra klasik, ateş, griler, fosfor, gökkuşağı; spektrum çizgisi NBMODES-IC8TEM'deki gibi yeşildir.
- **scala fissa** (sabit ölçek) (kendiliğinden uyum sağlamaz): **taban seviyesi** (dB) şelalenin en koyu rengi ve spektrumun dibidir, **dinamik** (dB) taban seviyesinden en açık renge kadar uzanır. **base − / base +** (veya **Shift + fare tekerleği**) taban seviyesini kaydırır, **fare tekerleği** dinamiği değiştirir; **base = rumore** (taban = gürültü) taban seviyesini bir kez şimdiki gürültünün hemen altına koyar, sonra sabit kalır. **Auto** kutusu (varsayılan kapalı) taban seviyesinin gürültüyü izlemesini sağlar. Seviye ve dinamik kaydedilir.

Açılışta şelale yukarıdan dolar: geçmiş aşağıya ulaşana kadar altta paletin en düşük rengi bulunur. **Her zaman görünür** kutusuyla panadapter programla birlikte aynı yerde kendiliğinden yeniden açılır ve ana pencerenin üstünde kalır. **Görünüm › Üstte log, altta spektrum** iki pencereyi tüm ekrana alt alta yerleştirir (en az 1000 nokta yüksekliğinde bir ekran gerekir).

**CW skimmer.** HF'de ve VHF'de, CW bulunan yarışmalarda ve dört I/Q kaynağının hepsiyle, SDR aldığı sürece (panadapter açık veya SDR'den CW alımı), YA-CONTEST alınan bandın tamamındaki CW'yi kendisi çözer: gürültünün üstündeki dar taşıyıcıları bulur (önce en güçlüler, varsayılan olarak aynı anda en fazla 24), her birini klasik çözücüyle çözer ve çağrı işaretlerini çıkarır. **VHF'de CQ çağırması gerekmez:** anten başka yöne dönük olduğu için iki istasyondan yalnızca birini duysanız bile, bir görüşmenin içinde okunan çağrı işaretleri de gösterilir. Böylece anteni çevirip birini çalışmayı deneyebilirsiniz. HF'de başka bir istasyona yanıt verenler band map'e girmez. Seçim **Filtri › Skimmer: anche chi è in QSO** (Filtreler › Skimmer: QSO'da olanlar da) içindedir (bölüm 11). Çağrı yapanın **dolu** eşkenar dörtgeni ve «CQ» yazısı, görüşmede olanın **boş** eşkenar dörtgeni ve «in QSO» (QSO'da) yazısı vardır (ikisinden hangisinin gönderdiği her zaman bilinmez: «IK1ABC 599012» ifadesini IK1ABC'nin karşısındaki istasyon söyler). Her çağrı işareti **doğrulanır**: biliniyorsa (MASTER.SCP, lokatör veritabanları, log, band map, ON4KST sohbeti) hemen girer; bilinmiyorsa yalnızca iki kez okunmuşsa veya CQ çağırıyorsa girer ve bir dakikadan uzun bir süre sonra yeniden duyulana kadar «?» taşır. Aynı frekansta zaten doğrulanmış bir istasyonun hatalı kopyaları atılır. Hemen ardından gönderilen lokatör yanına konur (SKM JN45). Skimmer spotlarında çağrı işaretinin önünde **açık mavi bir eşkenar dörtgen** (dolu veya boş) ve sağda hızla birlikte «SKM» vardır; panadapter'de etiketin kesikli bir çerçevesi, yan sütunda da SKM kısaltması bulunur. Frekans, taşıyıcının gerçek frekansıdır (transverter'larla birlikte). **/B** ile biten çağrı işaretleri **beacon'dır**, beacon segmentlerindeki (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz) tüm çözümler de öyledir: **kehribar** renginde, italik, «beacon» yazısıyla; ne yeni ne çarpandırlar, Ctrl+Yukarı/Aşağı onları atlar ve tıklama yalnızca telsizi onları dinlemeye götürür, alana çağrı işareti koymadan. Aynısı cluster'dan gelen beacon'lar için de geçerlidir: /B'den, segmentten veya yorumdaki «beacon» sözcüğünden tanınırlar. Kapalıysa, spektrumda CW sinyalleri görülünce **kendiliğinden açılır** (ayarlarda **Otomatik CW skimmer**); elle kapatırsanız bir sonraki açılışa kadar kapalı kalır. Panadapter çubuğundaki **Skimmer CW** kutusu onu açar veya kapatır (yanında: açık kanallar ve bulunan çağrı işaretleri); **Impostazioni › Radio, keyer e audio… › Panadapter** (Ayarlar › Telsiz, keyer ve ses… › Panadapter) içinde ayrıca **kanal** sayısı ve **en düşük SNR** vardır (varsayılan 10 dB, yaklaşık 100 Hz'lik kanalda ölçülür). Çözme, 500 Hz'de gürültünün yaklaşık 6 dB üstündeki sinyallerde iyi çalışır; bunun altında ya da güçlü QSB ve düzensiz elle manipülasyonda karakterleri kaybedebilir veya yanlış okuyabilir: band map'te «?» olan bir çağrı işareti belki yanlıştır (MASTER.SCP'de yok ama benzeri var).

**SSB'de sesler.** Panadapter açıkken, SSB içeren yarışmalarda program sesi dinlemeden spektrumdan birinin nerede konuştuğunu anlar ve band map'te o frekansa **SSB?** koyar. İşgal edilen genişlik 1500 Hz'e ulaşırsa frekans SSB'ye atanır: işaret, yanında genişlikle **SSB** olur ve spektrumda dolu kısım görünür. Bir tıklama (veya Ctrl+↑/↓) telsizi oraya götürür, alana hiçbir şey yazmaz. İşaret kim olduğunu söylemez. S&P'de çalışılmış ve yarım saatten kısa süre önce görülmüş bir istasyona 500 Hz'den yakınsa gri olur, «belki IK2ABC»: Ctrl+↑/↓ onu atlar, tıklama yine de oraya götürür, çünkü başka biri olabilir. Gri, **Filtri** (Filtreler) menüsünden kapatılır. Son sesten 20 saniye sonra kaybolur ve biri yeniden konuşursa geri gelir. **Filtreler › Panadapter'de görülen sesleri işaretle (SSB?)** ile kapatılır; saniyeler **Ayarlar › Ağ… › Band map** içinde değiştirilir. Gürültünün yaklaşık 6–10 dB üstünde sinyaller ve en az 12 kHz genişliğinde bir spektrum gerekir; frekans yaklaşık 100–200 Hz içinde doğrudur. VHF modülünün panadapter'inden de çalışır.

**RTTY skimmer.** Aynı dört kaynakla, RTTY bulunan yarışmalarda, 170 Hz aralıklı ton çiftlerini bulur ve 45,45 Bd hızında aynı anda en fazla 8 istasyonu çözer. Çağrı işaretleri, CW skimmer ile aynı kurallara göre ve «RTTY» açıklamasıyla band map'e gider. Spotun frekansı **mark** tonunun frekansıdır: tek tıklamayla telsiz hem FSK'de hem de LSB üzerinden AFSK'de doğru yere gider. Panadapter çubuğundaki veya ayarlardaki **Skimmer RTTY** kutusuyla ayrıca açılıp kapatılır.

**Kenwood ve Yaesu ile telsizin spektrumu.** «Spettro della radio» (Telsizin spektrumu) kaynağıyla panadapter, bu modellerde de telsizin skopunu gösterir. CAT eskisi gibi çalışmaya devam eder.

- **Ağdaki Kenwood TS-890S ve TS-990S**: LAN bağlantısı yeterlidir. En hızlı yol budur.
- **USB ile Kenwood TS-890S ve TS-990S**: telsizde ve ayarlarda paylaşılan port (dahili köprü) ve 115200 baud gerekir. TS-890S saniyede yaklaşık bir satır gönderir: bandı izlemek için yeterlidir, skimmer için değil. Telsizde spektrum açık olmalıdır; TS-890S'te EXPAND'i kapatın.
- **Yaesu FT-710**: spektrum aynı USB kablosundan çıkar, ancak FTDI'nin **D2XX** ve **LibFT4222** kütüphaneleri gerekir. Bunları FTDI sitesinden indirirsiniz (YA-CONTEST'e dahil değildir) ve klasörü **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: FTDI kütüphaneleri) alanına yazarsınız. Telsizde **SCU-LAN10** ayarını ON yapın (OPERATION SETTING › GENERAL), telsizi kapatıp yeniden açın, ardından USB kablosunu çıkarıp tekrar takın. Saniyede yaklaşık 11 satır gelir.
- **Yaesu FTDX10 ve FTDX101**: spektrum USB kablosundan çıkmaz. MM5AGM'nin Yaesu_ACC_Spectrum projesindeki gibi, arkadaki ACC soketine takılan bir adaptör gerekir. Adaptörün portunu **Yaesu: porta dell'adattatore** (Yaesu: adaptörün portu) alanında seçin: CAT portundan farklıdır. Saniyede 25 satır gelir; FTDX101'de Main alıcısı görülür.
- **Yaesu FTX-1 ve FT-991**, **Kenwood TS-590**: spektrumu PC'ye göndermez. SCU-LAN10 ağ kutusu desteklenmez.

> ⚠ Dikkat: bu kaynaklar benzetilmiş telsizlerle ve Yaesu için gerçek telsizlerden alınan kayıtlarla denendi, henüz bağlı bir telsizle denenmedi. Frekansı bilinen bir sinyalin doğru yere düştüğünü kontrol edin.

**Skoptan CW skimmer (beta).** IC-7300 gibi spektrumu gösteren ama onu dinletmeyen telsizler içindir. SDR olmadan CW'yi skop satırlarından okur: skopu USB üzerinden gelen Icom'lar (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), ağdaki Icom'lar, IP-TRX-CTRL veya yukarıda sayılan Kenwood ve Yaesu telsizler. «Spettro della radio» (Telsizin spektrumu) kaynağını seçin: spektrum 3 kHz'den geniş olduğunda skimmer kendiliğinden açılır, **Skimmer CW dallo scopio (beta)** (Skoptan CW skimmer (beta)) kutusuyla da kapatılır. USB ile bağlı Icom'larda paylaşılan port (dahili köprü), 115200 baud ve telsizde **CI-V USB Port** ayarının «Unlink from [REMOTE]» olması gerekir. DeepCW ile okunabilen en yüksek hız, saniyedeki her satır için yaklaşık dakikada bir kelimedir (25 satırla dakikada yaklaşık 25 kelime); Windows 7'deki tek seçenek olan klasik çözücüyle ise bunun yaklaşık yarısıdır. Kutunun yanında saniyede gelen satır sayısı ve en yüksek hız yazar.

**SDR sulla presa IF della radio** (Telsizin IF çıkışında SDR). Bazı telsizlerde SDR için bir IF çıkışı vardır: Elecraft K3'te 8215 kHz. Kaynak olarak SDRplay veya ExtIO seçin, **SDR sulla presa IF della radio** (Telsizin IF çıkışında SDR) kutusunu işaretleyin ve frekansı **IF della radio (kHz)** (Telsizin IF'si, kHz) alanına yazın. Siz QSY yapsanız da SDR IF üzerinde sabit kalır: gerçek frekansları program hesaplar. Spektrumda bir tıklama telsizi doğru fark kadar kaydırır ve skimmer spotlarında istasyonların gerçek gönderme frekansı bulunur.

- **Verso dello spettro sulla IF** (IF üzerindeki spektrumun yönü): telsizden daha yukarıdaki bir istasyon aşağıda görünüyorsa ters yönü seçin;
- **Tara qui** (Burada kalibre et): telsiz IF'yi moda ve filtreye göre biraz kaydırır. Güçlü bir istasyonu iyice ayarlayın (SSB ve RTTY'de bir taşıyıcıyı, zero beat ile) ve panadapter çubuğunda **Tara qui** düğmesine basın: program farkı ölçer ve o mod için kaydeder. Düzeltmeler ayarlarda elle de yazılabilir.

**Icom'ların 12 kHz IF'si (beta).** IC-7300, IC-7300MK2, IC-705 ve IC-9700, USB kablosundan ses yerine 12 kHz'lik bir IF gönderebilir. «IF 12 kHz di una Icom sul cavo USB» (USB kablosunda bir Icom'un 12 kHz IF'si) kaynağıyla telsizin çevresinde yaklaşık 10 kHz görülür ve çözülür. Bu çıkış, CW'de dar olan filtreden sonra gelir: bu yüzden telsiz **AM** modunda alır, her mesajda **CW**'ye döner, sonra yeniden AM'e geçer. Dolayısıyla mesaj küçük bir gecikmeyle başlar. CW telsizden değil, bilgisayarın kulaklığından dinlenir. CW'den çıkınca veya panadapter kapatılınca telsiz eski haline döner.

**IF moda göre açılır ve kapanır.** CW'ye geçtiğinizde program USB çıkışının zaten IF'te olup olmadığını telsizden okur ve yalnızca gerekirse değiştirir. CW'den çıktığınızda onu sese (AF) geri alır ve telsizin bunu yaptığını kontrol eder. CW'ye dönünce IF kendiliğinden yeniden açılır. Program kötü kapandıysa ve telsiz AM'de kaldıysa, sonraki açılışta onu CW'ye geri alır ve bildirir. **Icom IF 12 kHz: anche in RTTY (beta)** ile bunların hepsi RTTY için de geçerlidir.

**Split'te sizi kim çağırıyor.** HF'de, RUN'da ve split açıkken panadapterin **Elenco** sütunu sizi çağıranları gösterir: çağrı işareti, frekans ve güç. Önce çarpanlar ve yeniler gelir; daha önce çalışılanlar gri olarak sondadır. Bir tıklamayla orayı dinlersiniz ve çağrı işareti alana girer; gönderme yerinde kalır. Skimmer açık olmalıdır.

**Telsizin sesi.** Yalnızca filtrenin yaklaşık 3 kHz'ini gösterir. Diğer her şey yoksa kullanılan yedek yöntemdir; burada ses skimmer'ı çalışır (bölüm 7).

**Seçilen kaynak yoksa veya durursa** panadapter kendiliğinden yedeğe geçer. Kaynak geri geldiğinde program uyarır ve panadapter'i durdurur: size uygun olduğunda çubuktaki **Riapri con…** (Şununla yeniden aç…) düğmesine basın.

> ⚠ Dikkat: IF çıkışı ve 12 kHz IF yalnızca simüle edilmiş sinyaller ve telsizlerle denendi. İlk denemede, frekansı bilinen bir istasyonun doğru yere düştüğünü kontrol edin.

Pencere kapatılınca SDR, CW için gerekmiyorsa kapanır.

### IC-7610: panadapter ve skimmer için USB 3 portundan I/Q

IC-7610'un arkasında alıcının I/Q'sunu gönderen bir **USB 3** soketi vardır: saniyede 1,92 milyon örnek, yani telsiz frekansının çevresinde yaklaşık **±960 kHz**. YA-CONTEST bunu bir SDRplay yerine **panadapter** ile **CW ve RTTY skimmer'ların** kaynağı olarak kullanabilir: aynı spektrum, şelale, spot etiketleri, tıklama = QSY, sağ tuş = split, yakınlaştırma. HF'de neredeyse bütün bir bant görünür; VHF'de, telsiz bir transverterin ara frekansındayken, ölçek telsizin transverteri sayesinde gerçek frekansları (28 MHz değil 144 MHz) gösterir (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Ayarlar › Telsiz, keyer ve ses… › Transverter › Bant tablosu…). IC-7610 ile skimmer'lar telsiz frekansının çevresinde yaklaşık ±200 kHz içinde çalışır (I/Q'ları, PC'yi yormamak için 480 kS/s'ye düşürülür). Diversity'deki CW kanalı yalnızca SDRplay'e aittir.

**Gerekenler.**

- **FTDI'nin D3XX sürücüsü** (IC-7610'un USB 3 soketi bir FTDI FT60x yongasıdır, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Kullanıcı onu FTDI sitesinden kurar («D3XX drivers» sayfası): Windows'ta FTD3XX.dll, Linux'ta libftd3xx.so, macOS'ta libftd3xx.dylib. **YA-CONTEST'e dahil değildir** ve program onu yalnızca varsa yükler; o olmadan IC-7610 panadapter'ı eksik olduğunu söyler ve programın geri kalanı her zamanki gibi çalışır. Icom sürücüyü HDSDR için I/Q paketinde de dağıtır (kurulu sürümle doğrulanmalı).
- PC'ye hub olmadan **doğrudan** bağlı **iyi bir USB 3 kablosu**. Aygıt bir süre sonra kaybolursa kabloyu yeniden takın veya telsizi kapatıp açın.
- Telsizin CAT'i her zamanki gibi bağlı (USB 2, LAN veya COM): spektrumun merkezi CAT ile okunan frekanstır.
- Başka hiçbir program (HDSDR veya benzerleri) aynı anda I/Q portunu açık tutmamalıdır.

**Ayarlar** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (I/Q kaynağı): **IC-7610 (USB 3 I/Q)** seçin;
- **IC-7610: libreria D3XX** (IC-7610: D3XX kütüphanesi): boş = kütüphaneyi standart yollarda arar; değilse dosya (örn. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) veya onu içeren klasör. Yanında kütüphanenin bulunup bulunmadığı yazar;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: merkez kayması) ve **IC-7610: spettro invertito** (IC-7610: ters spektrum): aşağıya bakın.

Panadapter açılırken YA-CONTEST USB 3 soketini açar, telsizin I/Q çıkışını açar (CI-V komutu 1A 0B 01) ve kapanışta, programdan çıkılırken de, onu her zaman kapatır (1A 0B 00). Telsiz yoksa veya kablo çıkarsa panadapter bunu yazar ve her 3 saniyede bir kendiliğinden yeniden dener. Telsiz frekans değiştirdiğinde spektrumun merkezi onu izler ve şelale baştan başlamak yerine yana kayar.

**Telsizle ilk denemede doğrulanacaklar.** İki şey bir IC-7610 olmadan denenemedi:

1. **Merkez nerede.** YA-CONTEST, I/Q'nun merkezi olarak CAT ile okunan telsiz frekansını (VFO MAIN) kabul eder. Bilinen bir sinyali ayarlayın (bir beacon, bir kalibratör taşıyıcısı, sıfır vuruşta bir CW istasyonu) ve telsizin turuncu çizgisinin sinyalin üzerine düşüp düşmediğine bakın. Sinyal sabit bir miktar kaymış görünüyorsa farkı **spostamento del centro (Hz)** alanına yazın (I/Q merkezi telsiz frekansının üstündeyse pozitif). Ayrıca I/Q'nun MAIN alıcısını mı SUB'ı mı ve telsizin gösterdiği frekansı mı izlediğini kontrol edin (örneğin CW'de veya RIT ile); SUB'ı izliyorsa çalışma frekansını MAIN'de tutun.
2. **Ters spektrum.** Telsiz frekansını birkaç kHz artırın: spektrumdaki sinyaller sola kaymalıdır. Ya da telsizi bilinen bir sinyalin birkaç kHz altına koyun: sinyal turuncu çizginin sağında görünmelidir. Tersiyse **spettro invertito** kutusunu işaretleyin.

**Linux: USB aygıtı üzerinde izinler.** İzinler olmadan IC-7610 görünür ama açılmaz (panadapter bunu söyler). Yönetici olarak, herkese değil kullanıcınızın grubuna erişim veren bir satırla `/etc/udev/rules.d/60-ic7610.rules` dosyasını oluşturun (`0666` olmasın):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Sonra `sudo udevadm control --reload-rules && sudo udevadm trigger` çalıştırın, grupta olduğunuzu kontrol edin (`groups`; yoksa: `sudo usermod -aG plugdev $USER` ve yeniden oturum açma) ve kabloyu yeniden takın. `plugdev` yerine yalnızca kullanıcınızın üye olduğu özel bir grup kullanabilirsiniz.

> ℹ Not: USB 3 soketinin protokolü (0x02 borusunda CI-V komutları, 0x82'de yanıtlar, 0x84'te 16 bit I/Q), Christoph Berg DF7CB'nin ic7610ftdi projesinde belgelenen protokoldür (MIT lisansı). Ortamda YA_FAKE_IC7610=1 ile IC-7610 panadapter'ı, arayüzü telsiz olmadan denemek için benzetilmiş bir telsiz kullanır.

### Transverter

**Impostazioni › Radio, keyer e audio… › Transverter** (Ayarlar › Telsiz, keyer ve ses… › Transverter) içinde:

- **Tabella per banda…** (Bant tablosu…): telsizin hangi bantlarda transverter ile ve hangi osilatörle çalıştığını belirtir (hemen aşağıda). Telsiz ara frekansta çalışır (ör. 28 MHz) ve transverter banda taşır (ör. 116 MHz osilatörle 144 MHz). Program gerçek frekansı gösterir, loglar ve cluster'a gönderir; frekansı değiştirdiğinizde (bandmap, çağrı işareti alanı, makrolar) telsize doğru ara frekans gider.
- **SDR sulla IF della radio** (Telsizin ara frekansındaki SDR) (varsayılan olarak açık): telsizin transverterinin ara frekansına bağlı SDR aynı çıkarmayı yapar, RF − osilatör: 144,350 MHz ve 116 MHz osilatörle SDR 144,350'ye değil, 28,350 MHz'e gider.
- **Sull'SDR** (SDR'de): kendi transverterinin arkasında alan bir SDR (yukarıdaki kutuya göre önceliklidir).
- **Oscillatore sopra** (Osilatör üstte): gerçek frekansın osilatör eksi ara frekans olduğu transverterler için. Bant tablosunda bu, **sopra** (üstte) kutusudur.

### Bant tablosu: transverter, amplifikatör ve PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Ayarlar › Telsiz, keyer ve ses… › Transverter › Bant tablosu…) her bant için bir satır içerir. Bant değişince doğru satır kendiliğinden geçerli olur. Dokunmadığınız bir bant her zamanki gibi çalışır: doğrudan telsiz, amplifikatör ve genel PTT süreleri.

| Sütun | Ne yapar |
|---|---|
| Radio (Telsiz) | doğrudan veya transverter ile |
| Oscillatore (MHz) (Osilatör) | o bandın transverterinin osilatörü (ör. 28 MHz'den 144 MHz için 116) |
| sopra (üstte) | osilatör üsttedir: gerçek frekans osilatör eksi ara frekanstır |
| ampli | işaretsiz = o bantta amplifikatör çalışmaz |
| W max (W maks.) | telsizden en yüksek güç: banda programdan veya telsizin panelinden geldiğinizde ve bağlantı kurulurken bir hatırlatma. Program gücü ayarlamaz |
| ritardo PTT (ms), coda PTT (ms) (PTT gecikmesi, PTT kuyruğu) | boş = genel değerler |
| preampl. sul palo (direkte ön yük.) | PTT, sinyalden önce en az **Ritardo minimo col preamplificatore** (Ön yükselteçle en az gecikme) kadar kapalı kalır |

**Ritardo minimo col preamplificatore** (Ön yükselteçle en az gecikme) aynı pencerenin üst kısmındadır: varsayılan 200 ms, 50 ile 1000 arası. CW, ses, RTTY ve dijital için geçerlidir. O osilatörle telsizin imkânsız bir frekansa gitmesi gerekiyorsa program bunu söyler, gönderim yapmaz ve hiçbir şeyi değiştirmez: frekans, mod ve çağrı işareti öncekiler olarak kalır. Spotlar, sked'ler ve «Da finire» (Tamamlanacak) QSO'lar için de geçerlidir.

**Aynı ara frekansa sahip iki bant** (örneğin 404 osilatörle 432 ve 1268 ile 1296, ikisi de 28 MHz'den): birinden diğerine geçerken telsiz yerinde kalır, ama amplifikatör ve SO2R cihazı gerçek bandı izler. Amplifikatörün STBY'ye geçmesi gerekiyorsa, SO2R cihazının kumanda ettiği antenler ve transverterler ancak onaydan sonra değişir. Onay gelmezse «Amplifikatör STBY'ı doğrulamıyor: antenler ve transverter (SO2R) önceki bantta kalıyor. Gönderim yapmayın» yazar.

### Beaconlar

**Impostazioni › Radio, keyer e audio…** (Ayarlar › Telsiz, keyer ve ses…) içindeki **Beacon** kutusu (varsayılan olarak açık) beacon bölümlerinde yayını engeller: 144,400–144,500, 432,400–432,490 ve 1296,800–1296,994 MHz (gerçek frekans, transverterle de). Frekansı denetlemek için oraya gidip dinleyebilirsiniz; yayın yapmaya çalışırsanız (makrolar, CW, ses, TUNE) bir uyarı çıkar ve telsiz yayına geçmez.

### PTT ve gecikmeler

| PTT | Nasıl |
|---|---|
| cat | telsize CAT komutu |
| dtr / rts | **Porta PTT** (PTT portu) hattı; boş = CW DTR/RTS üzerindeyse CW'nin portu (örn. DTR = CW, RTS = PTT), değilse CAT portu |
| vox | programdan komut yok |

| Gecikme | Varsayılan | Ne yapar |
|---|---|---|
| Ritardo PTT → CW (PTT → CW gecikmesi) | 50 ms | PTT ile ilk CW işareti arasındaki bekleme (telsiz ve amplifikatör rölesi) |
| Ritardo PTT → RTTY (PTT → RTTY gecikmesi) | 150 ms | ilk karakterden önce mark tonu (AFSK) veya mark üzerinde kapalı PTT (FSK) |
| Ritardo PTT → voce (PTT → ses gecikmesi) | 100 ms | makro penceresinde; PTT'nin henüz beklemediği kısım sayılır |
| Coda del PTT (PTT kuyruğu) | 30 ms | mesaj bittikten sonra PTT kapalı kalır |

Gecikme ve kuyruk **Tabella per banda…** (Bant tablosu…) içinde bant bant değiştirilebilir; direkte ön yükselteç bulunan yerde gecikme, seçilen en az değerin altına inmez.

**PTT'nin bırakılmaması.** USB kablosundaki radyo frekansı veya siz gönderirken kesilen CAT, telsizi gönderimde bırakabilir. Program alıma dönülmesini ister ve onay alamazsa, frekansın yanında kırmızı olarak **«PTT bırakılmadı: telsizi denetleyin»** görünür ve komut, telsiz yanıt verene kadar her saniye yinelenir; **Esc** hemen yeniden dener. Yazı kendiliğinden kaybolur. Sık oluyorsa kablolara ferrit takın.

**En uzun gönderim süresi** (varsayılan 120 saniye, bölüm 15): bir mesaj veya programın kumanda ettiği PTT bundan uzun süre havada kalırsa, otomatik CQ dahil gönderim durur; 10 saniye önce bir uyarı gelir. Sayım her mesajda ve canlı yazılan her karakterde yeniden başlar. Mikrofona ve telsizin anahtarına dokunulmaz.

**Koruyucu.** Programla birlikte penceresi olmayan ikinci bir YA-CONTEST işlemi başlar. Program gönderimdeyken çökerse veya zorla kapatılırsa koruyucu telsizi hemen alıma döndürür; program donup kalırsa bunu 5 saniye sonra yapar. Alımda hiçbir şey yapmaz ve programla birlikte kapanır. Seri port kullanılıyorsa ve program tamamen donmuşsa ancak siz onu Görev Yöneticisi'nden kapattıktan sonra müdahale edebilir. IP-TRX-CTRL ile bu işi sunucu üstlenir.

> ⚠ Dikkat: Bu korumalar gerçek telsizlerle denenmemiştir ve telsiz artık PC'yi dinlemiyorsa hiçbir şey yapamazlar: telsizin veya amplifikatörün anahtarını elinizin altında bulundurun.

### TUNE

**TUNE** düğmesi, **TUNE (secondi)** (TUNE, saniye; varsayılan 5, 1'den 60'a) süresince bir taşıyıcı gönderir. Durdurmak için TUNE'a yeniden basın veya Esc'ye basın. Bir mesaj sırasında TUNE başlamaz; TUNE sırasında basılan DTR/RTS üzerindeki bir CW makrosu sonunda başlar.

| Mod | Ne gönderir |
|---|---|
| CW, SSB | telsiz anahtar basılı halde CW'ye geçer; audio keyer ile CW pitch'inde sürekli bir ton, telsiz SSB'de kalır |
| yalnızca CAT üzerinden CW | RTTY'de, mark üzerinde, PTT ile sabit taşıyıcı |
| RTTY | AFSK'de yalnızca mark tonu; FSK'de hat mark'ta dururken kapalı PTT |

Akort bitince telsiz önceki moda döner.

### Amplifikatörler

Telsiz penceresinin **Amplificatore** (Amplifikatör) bölümü:

| Model | Bağlantı |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM S serisi (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200 veya ağ |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400 veya ağ |
| FlexRadio PowerGenius XL | ağ |

Durum alt çubukta görünür: OPER/STBY/TX, bant, güç, SWR, sıcaklık ve olası bir arıza (⚠ ile, alarm renginde). Duruma **tıklama**: OPER/STBY. **Ctrl+tıklama**: alarmları sıfırlama. **Banda automatica** (Otomatik bant) ile amplifikatör telsizin bandını izler, gönderim sırasında asla. Bir SPE Expert'te **sağ tıklama** onun panelini açar.

**Pannello SPE Expert** (SPE Expert paneli; Impostazioni › Pannello SPE Expert…, Ayarlar › SPE Expert paneli…): OPER, STBY, TUNE, anten, giriş, L/M/H gücü, ekran ışığı, kapatma ve göstergeler: güç, anten SWR'si ve ATU öncesi SWR, gerilim, akım, sıcaklıklar. Gönderimde yalnızca STBY ve ışık geçerlidir; TUNE yalnızca STBY'de. Amplifikatör bir tuşun etkisini göstermezse program bunu söyler ve tuşu yinelemez: ekrana bakın. Taurus 1.0K'da yalnızca OPER/STBY, ışık ve göstergeler vardır. Amplificatore (Amplifikatör) bölümündeki **Pannello SPE Expert** (SPE Expert paneli) ile kaldırılır.

**Accendi…** (Aç…) Expert'i, bir onaydan sonra, yalnızca USB kablosuyla PC'den açar. Ağ üzerinden, RS-232 ile, Expert 1K-FA ile veya Taurus 1.0K ile olmaz.

> DİKKAT: PC'den açma gerçek bir amplifikatörde hiç denenmedi.

> ⚠ Dikkat: Amplifikatör protokolleri gerçek bir amplifikatörde değil, resmi belgelere dayanarak oluşturulmuş simülatörlerle denenmiştir. Ayrıntılar `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md` içinde.

#### Amplifikatörün bantları

Amplifikatör yalnızca **izin verilen** bantlarda çalışır: modelin kapsadığı bantlar, **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Ayarlar › Telsiz, keyer ve ses… › Amplifikatör › Amplifikatör için hariç tutulan bantlar) içinde hariç tuttuklarınız çıkarılarak (örneğin antensiz 6 m, ya da orada amplifikatör istemiyorsanız 60 m: Italab'da 60 m, 40 m filtresinden geçer ve bu sizin seçiminizdir). **Tabella per banda…** (Bant tablosu…) içinde **ampli** işareti olmayan bir bant da hariç tutulur.

| Model | Kapsanan bantlar |
|---|---|
| ACOM S serisi, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m dahil |
| ACOM 2000A | 160–10 m, 60 ve 6 m hariç |
| PowerGenius XL | 160–6 m, 60 m hariç |

Telsiz izin verilmeyen bir banda geçtiğinde, **Fuori dalle bande ammesse** (İzin verilen bantların dışında) ayarına göre:

- **STBY automatico** (Otomatik STBY) (varsayılan): amplifikatör STBY'ye geçer ve onsuz yayın yapılır; o banda hiçbir bant komutu gönderilmez. Programın her yayınından önce (CW, RTTY, ses, CW klavyesi) program amplifikatörün STBY'yi onaylamasını bekler: bir saniye içinde onaylamazsa yayın yapmaz. İzin verilen bir bantta da amplifikatörün bandı onaylamasını en çok bir saniye bekler: onaylamazsa onu STBY'ye alır ve yalnızca telsizle yayın yapar.
- **Blocca la trasmissione del programma** (Programın yayınını engelle): izin verilen bir banda dönene kadar PTT yok.
- **Solo avviso** (Yalnızca uyarı).

**Rimetti OPER** (OPER'e geri al) ile amplifikatör izin verilen bir banda dönüldüğünde kendiliğinden OPER'e döner, ama yalnızca STBY'yi program koymuşsa, alarm yoksa ve amplifikatör doğru bandı onayladıktan sonra. Yayın sırasında asla bant, STBY veya OPER komutu gönderilmez. Yayın sırasında istenen bir bant değişimi veya STBY, alıma dönülür dönülmez uygulanır.

Yarışmanın bantları amplifikatörü **asla engellemez**: yarışma dışında diplomalar için de çalışılır, WARC ve 60 m dahil. **Avvisa quando la banda non è del contest aperto** (Bant açık yarışmanın bandı değilse uyar) ile yalnızca bir uyarı çıkar.

> ⚠ Dikkat: Program yalnızca kendisinden geçen yayınları denetler. Ayak pedallı PTT, VOX veya telsize bağlı bir anahtar ve telsizi kendiliğinden izleyen amplifikatörler (CAT, BCD, Flex) bu denetimin dışında kalır: program amplifikatörü yalnızca STBY'ye alabilir. Bant değiştirdikten sonra PTT'ye basmadan önce STBY yazısını görmeyi bekleyin. Güvenli bir engelleme için donanım gerekir (örneğin KPA500 ve KPA1500'ün INHIBIT hattı).

#### ACOM 2000A: ısınma, yüksek gerilim ve «non risponde» (yanıt vermiyor)

Açılışta 2000A'nın tüpleri **2,5 dakika** ısınır (ACOM kılavuzu, bölüm 4.1; kapattıktan sonra bir dakika içinde yeniden açarsanız daha az). Bu sürede amplifikatör STBY'de kalır ve yalnızca telsizle yayın yapılır.

- Alt çubukta geri sayımla **RISCALDAMENTO 2:13** (ısınma) görünür. Geri sayım amplifikatörün «accensione eseguita» (açılış yapıldı) mesajıyla ya da programın gönderdiği açma darbesiyle başlar.
- Amplifikatör yüksek gerilimi doğrulayana kadar **OPER kilitli kalır**: «HV ON» mesajı, OPERATE'e geçiş veya 1000 V üzerinde yüksek gerilim ölçümü. Geri sayım doğrulama olmadan sıfıra ulaşırsa çubuk **RISCALDAMENTO: attesa alta tensione** (ısınma: yüksek gerilim bekleniyor) gösterir ve OPER kilitli kalır. OPER'e tıklamak nedeni gösterir.
- Program zaten açık bir 2000A'ya bağlanırsa yüksek gerilim birkaç saniyede ölçümlerden gelir (varsayılan ölçümlerdeki «pl» çifti). Gelene kadar çubuk **HV non confermata** (HV doğrulanmadı) gösterir.
- Kapatmadan sonra (komutla veya uzaktan kumanda düğmesiyle) geçen dakikalarla **RAFFREDDAMENTO** (soğuma) görünür: fanlar amplifikatör kendiliğinden kapanana kadar döner.

**Amplificatore non risponde: è acceso?** (Amplifikatör yanıt vermiyor: açık mı?) Amplifikatör (ACOM S veya 2000A) 5 saniye boyunca hiçbir şey göndermezse bu uyarı görünür. Program onu açabiliyorsa (DTR/RTS hatları, varsayılan olarak ikisi de) uyarıda **Accendi** (Aç) düğmesi bulunur: portun DTR/RTS hatlarına darbe gönderir (2000A için 3 saniye, S serisi için 1). 2000A protokolünün açma komutu yoktur: DTR/RTS'yi açma girişine götüren kablo gerekir. Amplifikatör sessiz kaldıkça amplifikatör **durumuna tıklamak** da OPER/STBY yerine onu açar. Komutla kapatmadan sonra uyarı görünmez, ama açmak için tıklama kalır.

**2000A hata mesajları.** Amplifikatör hataları numara (Exx) ve parametre olarak gönderir. Ne protokol ne de resmi kılavuz her numaranın hangi metne karşılık geldiğini söyler, bu yüzden çubuk «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Hata Exx, parametre yy: mesaj ACOM uzaktan kumandasının ekranında) gösterir. Gerçek metin ekrandadır. Aşağıda ACOM 2000A kılavuzunun (Temmuz 2020) tablo 8-1'indeki mesajlar, önerilen çözümle birlikte çevrilmiş olarak. V1–V4 uyarılarının (sürmeyi kaldırın, sürme çok yüksek, kullanıcı verileri kayboldu, pil uyarısı) zaten kendi adları vardır.

| Ekrandaki mesaj | Türkçe | Ne yapmalı |
|---|---|---|
| ADC - OVERFLOW | A/D dönüştürücü skala dışında | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | anten kontrol ünitesi arızası | INTERFACE soketi ile anten ünitesi arasındaki kabloyu kontrol edin |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | anten rölesi olmaması gerekirken kapalı (veya açık) | CTR |
| ARC FAULT | deşarj (ark) | yeniden deneyin; kabloyu, anahtarı, anteni ve topraklamayı kontrol edin (gevşek kontaklar, yalıtım) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | otomatik koruma: sürme kaldırıldı | sürme «REMOVE AND REDUCE DRIVE POWER» sonrasında 10 s içinde kaldırılmadı |
| BAND SWITCH SYSTEM MALFUNCTION | bant anahtarı arızası | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | arıza veya çok düşük öngerilim | SP5; CTR |
| CAT CONNECTION FAULT | CAT bağlantısı arızası | CAT kablosunu ve amplifikatör ile telsizin CAT ayarlarını kontrol edin |
| COVER INTERLOCK OPEN | kapak güvenlik anahtarı açık | kapağı kontrol edin; SP5 |
| DETECTED RF POWER AT WRONG TIME | yanlış anda RF var | yakındaki bir vericiden endüklenen güç mü? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | sürme frekansı aralık dışında | telsizin frekansını kontrol edin; SP5 |
| DRIVE POWER TOO HIGH | sürme çok yüksek | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | aşırı ekran ızgarası / anot akımı | RPA |
| FREQUENCY VIOLATION | izin verilmeyen frekans | o bant için bayinin etkinleştirmesi gerekir (lisans) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | ön / arka tüpün çıkış havası çok sıcak | hava girişleri (arkada) ve çıkış (tüplerin üstünde) açık olmalı; RPA |
| G1: EXCESSIVE GRID CURRENT | aşırı kontrol ızgarası akımı | RPA |
| G2: CURRENT TOO HIGH | ekran ızgarası akımı çok yüksek | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | ekran ızgarası devresi arızası | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | ekran ızgarası gerilimi çok yüksek / düşük | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | flaman akımı / gerilimi sınır dışında | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | bekleme süresi başlamadan flamanlar açık | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | yüksek gerilim çok yüksek / düşük | RETE |
| HV TOO LOW AT POWER ON | açılışta yüksek gerilim çok düşük | transformatör bağlantısını kontrol edin (ACOM kılavuzu, bölüm 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | sıfır olması gerekirken ekran / kontrol ızgarası / anot akımı var | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | giriş rölesi açık olması gerekirken kapalı | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | LOAD / TUNE kondansatörü arızası | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | kayıtlı veriler kayboldu: pili kontrol edin | ACOM kılavuzu, bölüm 8.2 |
| LOW BATTERY DATA IS IN DANGER | pil zayıf, veriler tehlikede | ACOM kılavuzu, bölüm 8.2 |
| LOW AIRFLOW | yetersiz hava akışı | hava girişleri açık olmalı; RPA |
| LOW GAIN | düşük kazanç | RPA; telsizin çıkışı ile amplifikatörün girişi arasındaki kabloyu kontrol edin |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | mikroişlemci çakışması / QSK arızası | SP5 (QSK için ayrıca CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | motor gerilimi çok yüksek / düşük | RETE (çok düşükse transformatörü de kontrol edin) |
| REFLECTED POWER TOO HIGH | yansıyan güç çok yüksek | kabloyu, anahtarı, anteni ve topraklamayı kontrol edin; anteni en düşük SWR için ayarlayın veya bir tuner kullanın; başka bir anten deneyin; yakındaki bir vericiden endüklenen RF mi? |
| REMOVE AND REDUCE DRIVE POWER | sürmeyi kaldırın ve azaltın | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | sıfır olması gerekirken anotta / ızgarada RF | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | bekleme bitmeden ekran gerilimi var | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | iç besleme sınır dışında | RETE |

Kısaltmalar: **SP5** = amplifikatörü 5 dakika kapatın ve yeniden deneyin; **RPA** = telsizin sürmesini azaltın ve AUTO TUNE yapın; **RETE** = şebeke gerilimini ve gerilim seçiciye uyduğunu kontrol edin; **CTR** = telsizden KEY-IN girişine giden kontrol kablosunu kontrol edin.


### Rotorlar

**Ayarlar › Anten rotorları…** içinde bir ila dört rotor. Önceki sürümlerde yapılandırılan rotor kendiliğinden rotor 1 olur. Rotor yoksa ana pencere eskisi gibi kalır.

| Tür | Bağlantı |
|---|---|
| Bu PC'de YA-ROT | 12000 portunda UDP komutları ve 12001'de geri bildirilen konum (YA-ROT'ta «PstRotator» dinlemesi açık olmalı) |
| Ağdaki YA-ROT sunucusu | rotctld protokolü: ilk rotor için port 4533, ikincisi için 4534… |
| Uzak istasyon (IP-TRX-CTRL) | sunucunun 1–4 numaralı rotoru veya hepsi birlikte, telsizle aynı bağlantı üzerinden (sunucu 0.6.5 veya sonrası) |
| Hamlib | rotorun Hamlib modeli ve port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | seri port |
| PstRotator | UDP komutları (varsayılan 127.0.0.1:12000) |
| N1MM biçimi | UDP, port 12040 |

**Her rotor için**: ad, renk (haritadaki ibre ve lob), **hizmet verdiği bantlar** (hiçbiri işaretli değil = hepsi), lob genişliği, çift yönlü anten, okuma düzeltmesi, birlikte döndürüldüklerinde kullanılan **kaydırma** (180 = ters monte edilmiş anten), elevasyon (rotorda varsa). **Hız rampası** rotorun yumuşak kalkıp durmasını sağlar: hızın %50'si, sonra %75'i, sonra %100'ü ve varmadan önce tersi; her aşamanın saniyesi seçilebilir. Yaesu GS-232B ve rotctld (YA-ROT server) ile çalışır: diğer kontrolcülerde hız komutu yoktur. Lob; harita, «huzme dışında» uyarısı ve otomatik döndürme için kullanılır; 50 MHz ve üstünde, VHF modülü açıkken, modülde bant için yazılan genişlik geçerlidir.

**Panel.** Telsiz şeridinin altında bir satır: solda kumanda edilen rotor (**Tümü** = kullanılan bandın rotorları; bant değişince Tümü'ne dönülür ve hiçbir anten hareket etmez), elle yazılacak derece (elevasyonla: `120/35`), **±°** (iki yönde 1, 2, 5 ve 10 derecelik adımlar: art arda tıklamalar toplanır), **→ DX**, **LP** (uzun yol), **⟲** ve **⟳** (serbest dönüş) ve **STOP**; ardından her rotor için pusula gülü, konum, hedef ve birden fazlaysa kendi **→ DX** ve **STOP** düğmelerini içeren bir kutu. Kullanılan banda hizmet veren rotor yoksa panel bunu söyler. **Seçenekler** sekmesinden kapatılır. **Serbest dönüşte** anten STOP'a basana kadar, ya da sınıra veya yasak bir sektörün kenarına kadar o yönde döner; konumunu bildiren bir rotor gerekir. 50 MHz ve üstünde, yazılan istasyon huzme dışındaysa STOP'un yanında uyarı veya VHF modülünün önerdiği yön görünür: **Döndür** anteni oraya götürür. Seçeneklerde **Kuvvetli rüzgâr** açıksa (varsayılan olarak kapalıdır) program rüzgârı Open-Meteo'dan on beş dakikada bir okur ve eşik aşılınca anteni rüzgâr doğrultusuna almayı önerir; kendiliğinden hareket ettirmez. Anteni başka yolla döndürdüğünüz için VHF modülünün dinleme turu durursa, **Sürdür** ve **…° yönüne dön** düğmeleriyle **Tur duraklatıldı** görünür: anten yalnızca tıklamayla hareket eder.

| Tuş | Ne yapar |
|---|---|
| Alt+L / Alt+Shift+L | bandın rotorlarını çağrı işareti alanındaki istasyona çevirir / uzun yol |
| Ctrl+Shift+B | **tüm rotorları durdurur** |

Bir **STOP**'tan sonra program ancak antenin durduğunu görünce «durdu» der. STOP ulaşmazsa onu iki dakika boyunca yineler ve size söyler; anten üç STOP'tan sonra hâlâ dönüyorsa denetleyicinin elektriğini kesin. EasyComm I'de STOP komutu yoktur.

**Yasak sektörler.** Her satıra bir tane, derece olarak ve saat yönünde, isterseniz bir adla yazılır: `120-150 tetto del vicino` (komşunun çatısı). Aynı satırdaki ikinci bir aralık veya içinde tireyle birleştirilmiş iki sayı bulunan bir ad (`casa 12-14`) reddedilir. Adsız ve noktalı virgüllü eski biçim (`300-20; 90-110`) hâlâ geçerlidir. Pusula güllerinde ve haritada kırmızı görünürler (**Seçenekler** sekmesinden kaldırılır) ve dinleme turu içlerine düşen durakları atlar. Rotor oraya gitmez ve doğrudan kumanda ediliyorsa içlerinden geçmeyen bir yol seçer; böyle bir yol yoksa hareket etmez ve program hangi sektörün engellediğini söyler. YA-ROT, PstRotator, N1MM biçimi ve uzak sunucuda yalnızca hedef denetlenir, çünkü yolu onlar belirler.

**Güvenlik.** Rotora komut verilmiş ama konum 10 saniye değişmiyorsa veya rotor 120 saniyeden uzun süredir dönüyorsa program onu durdurur ve uyarır (**Rotor sıkıştı** ve **En uzun dönüş**, 0 = denetim kapalı). Konumunu bildiren bir rotor gerekir.

Bir güvenlik durdurmasından sonra otomatik döndürme, Ay ve dinleme turu, siz ilk kez elle döndürene kadar o rotoru artık hareket ettirmez; STOP yetmez. Program bunu hatırlatır: «Rotor …: güvenlik için durduruldu. Önce elle döndürmeyi deneyin».

Rotor hiç hareket etmiyorsa komut kaybolmuş olabilir: program rotoru durdurmadan önce komutu bir uyarıyla iki kez yineler. Durdurmadan önceki toplam süre aynı kalır.

> ⚠ Önemli: STOP ve programın denetimleri rotorun sınır anahtarlarının yerini tutmaz.

**Otomatik döndürme** (**Seçenekler** sekmesi): HF için, 50 ve 70 MHz için ve 144 MHz ve üstü için ayrı ayrı **asla**, **yalnızca huzme dışındaysa** ve **her zaman** arasından seçilir. HF'de varsayılan **asla**'dır; daha önce açmış olan 50 MHz ve üstünde açık bulur. Çağrı işareti alanındaki istasyonun lokatörü biliniyorsa (yazılmış, call history'den veya KST sohbetinden), 1,2 saniye yazılmadığında rotor ona döner; 3°'nin altındaki farklarda hareket etmez. CQ çağırırken (RUN) hiçbir bantta asla kendiliğinden dönmez: **Döndür** ile birlikte «huzme dışında» görünür (HF'de yalnızca o bant için otomatik döndürme açıksa). Siz gönderirken, PTT'ye elle basılmış olsa da, başlamaz. Bir STOP'tan veya elle verilen bir komuttan (derece, **→ DX**, serbest dönüş) sonra anten, çağrı işaretini düzeltseniz bile o istasyon için kendiliğinden yeniden hareket etmez: panel **Döndür** ile birlikte «… 45° yönünde: huzme dışında» yazar ve otomatik döndürme bir sonraki istasyonla sürer. «Da finire» (Tamamlanacak) QSO'lardan geri alınan bir istasyon için de başlamaz. 50 MHz ve üstünde lokatör yoksa yön bilinmez kalır. Ay üzerinden yapılan yarışmalarda rotor asla kendiliğinden dönmez: orada rotor panelinde **Ay** vardır. Bir tıklamayla anten Ay'ı azimutta ve rotorda varsa elevasyonda izler, her 2°'de bir yer değiştirir (adım ve en düşük elevasyon seçeneklerdedir); Ay alçaktaysa yükselmesini bekler. STOP veya rotora verilen başka herhangi bir komut izlemeyi kapatır. Düğme, adında EME veya MOON geçen yarışmalarda görünür (ARRL EME gibi).

**Dönüş aralığı ve overlap.** Dönüş başlangıcı ve sonu varsayılan olarak 0 ile 360°'dir. Bazı rotorlar tam turun ötesine, 450°'ye kadar döner (örn. GS-232 ile Yaesu G-450/G-800/G-1000, birçok SPID): **Dönüş sonu** 360'ın üstündeyse program mevcut konumdan **en kısa yolu** seçer. Anten 400°'deyse (yani overlap'te 40°) ve 30° isterseniz, rotor 370° geri dönmek yerine 390°'ye gider; 350°'den 10°'ye kuzeyden geçer ve 370°'de durur. GS-232, SPID, EasyComm ve Hamlib için geçerlidir (modelin 359°'den fazlasını kabul ettiğini kontrol edin). **Kuzeyden geçen (mekanik durak Güneyde)**, kuzeyden geçen rotorlar içindir; bunların overlap'i Güneydedir ve **Güneyde overlap** alanına yazılır (SPID, EasyComm ve Hamlib; GS-232 hariç). Adım adım ayar denetimi her rotor için dönüş sonunu, overlap'i ve sektörleri sorar; ayrıca yalnızca tıklamayla başlayan **Deneme: 10° döndür** düğmesi vardır. YA-ROT, PstRotator ve uzak sunucu dönüşü kendileri yönetir.

### SO2R: OTRSP cihazı

YA-CONTEST, SO2R anahtarlarını **OTRSP** protokolüyle (K1XM'in Open Two Radio Switching Protocol'ü) yönetir: YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI ve benzerleri. **Impostazioni › Radio, keyer e audio › SO2R** (Ayarlar › Telsiz, keyer ve ses › SO2R) içinde ayarlanır.

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| Dispositivo (Cihaz) | yok | OTRSP |
| Porta COM del dispositivo (Cihazın COM portu) | | anahtarın seri portu (sanal da olabilir) |
| Velocità (Hız) | 9600 | protokole göre 9600 8N1 |
| Cuffie (Kulaklık) | yalnızca odaktaki telsiz | mono (RX1/RX2), telsiz 1 solda stereo (RX1S/RX2S), ters stereo (RX1R/RX2R) |
| Banda al dispositivo (Cihaza bant) | kapalı | her bant değişiminde Yaesu BCD koduyla BAND1 ve AUX1 gönderir (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10); bant çözücü olarak kullanılan yardımcı çıkışlar için |

Programın yaptıkları:

- Açılışta ad ve yazılım sürümünü (**?NAME**, **?FW**) sorar ve çubukta gösterir; bazı cihazlar yanıt vermez, komutlar yine de gider. Sonra **TX1** ve odaktaki telsiz için kulaklık seçimini gönderir.
- Programın **her yayından önce** (CW, RTTY, ses, TUNE) yayın odağını yayın yapan telsize (TX1/TX2) taşır ve röleler için 20 ms bekler. **Yayın sırasında asla**: komut reddedilir.
- Kulaklık seçilen biçimde odaktaki telsizi izler. Cihaz stereo veya ters stereo yapamıyorsa yapabildiğini kullanır (protokol kuralı).
- Cihaz yayının kesilmesini isterse (**$AB** olayı, örneğin PTT sırasında onun panelinden telsiz değiştirdiğiniz için) program yayını keser.
- PTT ve CW aynı portun RTS (PTT) ve DTR (CW) hatlarından geçebilir: **Trasmissione** (Yayın) sekmesinde PTT (rts) ve CW (dtr) için o portu seçin.

**Prova manuale** (Elle deneme): **Prova manuale…** (Elle deneme…) düğmesi TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, AUX1 çıkışı ve «?» (ping), ?NAME, ?FW, ?TX ve ?RX sorgularını içeren bir panel açar. Altında porttan geçenlerin kaydı vardır. Zaten açık olan cihazı kullanır ya da pencerede seçilen portu açar.

> ⚠ Dikkat: Bugün YA-CONTEST **tek bir telsizi** yönetir: odak her zaman telsiz 1'dedir ve telsiz 2 yalnızca elle panelden denenir. Tam SO2R için ikinci telsiz (CAT), ikinci giriş satırı, odağı ve stereoyu değiştiren tuşlar (DXLog'un Ctrl+Alt'ı gibi) ve iki telsiz arasında dönüşümlü CQ eksiktir. Protokol gerçek bir anahtarla değil, simüle edilmiş bir cihazla denenmiştir.

## 11. Cluster ve spotlar

**Impostazioni › Rete…** (Ayarlar › Ağ…) içindeki **Cluster / RBN / skimmer** bölümünde listeden bir düğüm seçin: CW/RTTY skimmer'lı 58 genel düğüm (`data/clusters.csv` dosyası), önce RBN sunucuları, ardından İtalyan düğümler, Avrupa düğümleri ve dünyanın geri kalanı. Adın yanında skimmer türü yazar. Ya da iki **indirizzi tuoi** (kendi adresleriniz; host:port) arasından birini seçin. **Connetti all'avvio** (Açılışta bağlan) ile program sizin çağrı işaretinizle bağlanır; varsayılan olarak kapalıdır. Cluster 15 dakika boyunca hiçbir şey göndermezse program kendiliğinden yeniden bağlanır ve bunu alt çubukta söyler.

| Etkinlik | Önerilen düğüm |
|---|---|
| CW yarışması | CW skimmer'lı yakın bir düğüm |
| RTTY yarışması | `telnet.reversebeacon.net:7000` veya RTTY'si etkin bir cluster (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Yarışmada RBN akışı dakikada yüzlerce spottur: sunucu tarafında filtreleri olan yakın bir düğüm daha iyidir. Filtre komutları `docs/CLUSTER.md` içindedir.

### Bandmap

**Bandmap e cluster** (Bandmap ve cluster) paneli, mevcut bandın spotlarını sayı sınırı olmadan (bir spot yalnızca süresi dolunca, varsayılan olarak 30 dakika sonra kaybolur) kendi frekanslarında, QARTest'teki gibi dikey bir cetvel üzerinde gösterir:

- **solda cetvel**, frekanslarla; **cetvele tıklama**: telsiz o frekansa gider (farenin altındaki ipucu nereye gideceğini söyler);
- **turuncu çizgi**: telsizin frekansı; bandmap onu izler;
- kesikli çizgili **«CQ» işareti** (yalnızca HF): çağrı yaptığınız yer; bir tıklama, Ctrl+Q gibi, RUN'da oraya döndürür;
- **soluk «çağrılmadı» işareti**: S&P'de yazılmış ve çağrılmadan bırakılmış bir istasyon (bölüm 5). Cluster'a gitmez;
- **fare tekerleği**: bandı kaydırır; **Ctrl + tekerlek** veya başlıktaki **+ / −** düğmeleri: yakınlaştırma (seçim korunur);
- yakın etiketler üst üste binmez: gerçek frekansı gösteren bir çizgiyle bir satır aşağı inerler;
- tüm otomatik yerleşimlerde bandmap soldaki ilk sütundur;
- **Ctrl+A**: bandmap'i gösterir veya gizler (büyük yerleşimde sütun kapanır ve log genişler);
- **Impostazioni › Rete…** (Ayarlar › Ağ…) içinde, **Band map** bölümü: **sıra** (yukarıdan aşağıya artan veya azalan frekanslar) ve **boş alanlar**: kutu işaretliyse, bandın her spottan en az 500 Hz (CW, RTTY, dijital) veya 3,5 kHz (SSB, AM, FM) uzaktaki bölgeleri seçilen renkle boyanır (varsayılan saydam yeşil, #3338B000); iki değer de orada değiştirilir. Yalnızca alınan spotlardan hesaplanırlar: spotsuz bir alan havada mutlaka boş değildir. VHF ve UHF'de beacon segmentleri, bandın ötesindeki kısım (2 m'de 146 MHz) ve fonide bandın CW ve EME'ye ait alt kısmı (144,150'nin altı) dışarıda kalır. 50 MHz ve üstünde, fonide mesafe spektrumda görülen güce bağlıdır: zayıf seslerden 3 kHz, çok güçlülerden 10 kHz'e kadar. Otomatik CQ çağrı frekansının (örn. 144,300) yakınında başlarsa bir uyarı görünür, ama CQ yine de gider. Aynı bölümde **spotların ne kadar kalacağını** 5 ile 240 dakika arasında seçersiniz: kişilerin yazdıkları (cluster ve sohbet) için bir süre ve otomatik olanlar (RBN ve skimmer'lar) için bir süre, varsayılan 30 ve 30. Aynı süre panadapter için de geçerlidir. RBN ile band map fazla doluysa ikincisini düşürün;

- renkler N1MM'deki gibi: en az iki farklı çarpan değerinde olanlar yeşil, bir çarpan değerinde olanlar kırmızı, yeniler açık mavi, tekrarlar gri ve üstü çizili; kurallara göre çalışmanıza izin verilmeyen istasyonlar soluk gri (üstü çizili değil) (İtalya'dan ARRL DX: W/VE olmayanlar). Görünür kalırlar, CQ için boş aralıklarda dolu frekans sayılırlar ve Ctrl+Yukarı/Aşağı onları atlar; durum her değişiklikte loga göre, bant ve mod bazında yeniden hesaplanır; Çarpanlar öne çıkar: çağrı işareti dolu yeşil ya da kırmızı zeminde.
- **spotun yorumu önemlidir**: program yorumda açık yarışmanın gerektirdiği değişim değerlerini okur ve spotun çarpan olup olmadığını söylemek için kullanır. IOTA referanslarını («IOTA EU-123», «EU123», «EU-123 Isle of X»), lokatörleri («JN61FW»; «IO91<ES>JN70» biçiminde iki lokatörle ikincisi, yani spotlanan istasyonunki geçerlidir), CQ zonlarını («Z14», «zone 14», «CQZ 14») ve ITU zonlarını («ITU 28»), yarışma listelerinin kodlarını (iller, ABD eyaletleri, VE eyaletleri, bölümler…) yorumda yalnızca bir tane olduğunda veya anahtar kelime bulunduğunda («PROV NA», «STATE IN», «DOK P03») tanır. Kodlara benzeyen yaygın kelimeler (IN, OR, ME, NA, TO…) yalnızca anahtar kelimeden sonra geçerlidir. Bir spotun söylediği, sonradan yorumsuz bir spot geldiğinde de (örn. RBN'den) istasyon için bilinir kalır; yorum bir şey söylemiyorsa log, call history, ülke (IOTA) ve bilinen lokatörler geçerlidir;
- IOTA yarışmalarında çağrı işaretinin yanında okunan referans vardır; çarpan spotun modunda zaten çalışılmış ama aynı bantta diğer modda eksikse **→SSB** (veya **→CW**) görünür ve spot geldiğinde altta kısa bir mesaj çıkar («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Çarpanları mod bazında sayılan tüm yarışmalar için geçerlidir;
- yarışma dışındaki bantların spotları girmez; yarışma dışındaki modların spotları gösterilmez (mod, spotun bildirdiği moddur, yoksa frekanstan çıkarılır);
- **tek yer**: bir istasyonun bant ve mod başına yalnızca son spotu kalır; iki spot birbirine 1 kHz'ten yakınsa daha hassas olan frekans geçerlidir. Belirsiz spotlarda («belki …») çarpanların dolu zemini yoktur;
- bir spota **tıklama**: N1MM gibi QSY, çağrı işareti alana ve S&P'ye geçiş. Spot belirtiyorsa, yarışmanın tek modu varsa veya frekans bandın belirgin bir kısmındaysa (20 m: 14070'e kadar CW, 14112'den itibaren SSB; 144, 432 ve 1296 MHz: ,150'nin altında CW, oradan yukarısı SSB) telsiz **spotun modunu** da alır, o da yalnızca yarışma bunu öngörüyorsa; belirsiz kısımlarda mod değişmez;
- **split ve RIT**, bir spota gidince, bir frekans yazınca veya bant değiştirince kapanır; VFO çevrilince kalır. Yorum istasyonun nerede dinlediğini söylüyorsa («UP 2», «DN 1», «QSX 14205») spot bunu gösterir ve **aynı spota ikinci bir tıklama o frekansta split'i açar**. Sayısız «UP», CW ve dijitalde 1 kHz, fonide 5 kHz sayılır;
- **Ctrl+↑ / Ctrl+↓**: tekrarları, «belki …» spotlarını ve filtrelerin gizlediklerini atlayarak banttaki önceki veya sonraki spot;
- bir spota **sağ tıklama**: onu kaldırmak veya istasyona doğru ülkeyi vermek için **… è di…** (… hangi ülkeden…; bölüm 5);
- **yayın sırasında** (CW, RTTY veya sesli mesaj, CW klavyesi, kapalı PTT ya da mikrofonun PTT'si veya pedalla da olsa TX'te olduğunu söyleyen telsiz) spotlara ve cetvele tıklama, Ctrl+↑/↓, panadapter etiketlerine ve spektrumuna tıklama ve VHF modülünün istediği QSY'ler **telsizi kaydırmaz**: yalnızca «In trasmissione: QSY bloccato» (Gönderimde: QSY engellendi) uyarısı görünür. Böylece dalgın bir tıklama RF çıkarken frekansı (ve amplifikatörün veya band decoder'ın bandını) değiştirmez. Dinleme turu ve otomatik döndürme de durur. Telsiz sürekli gönderimde görünüyorsa **Trasmissione letta dalla radio** (Gönderimin telsizden okunması) seçeneğini kapatın (bölüm 15).

**Filtreler.** Band map başlığındaki **Filtri** (Filtreler) düğmesi bir menü açar; seçimler bir açılıştan diğerine korunur ve panadapter etiketleri (ve VHF modülünün panadapteri) ile Ctrl+↑/↓ için de geçerlidir:

- **Çalışılan istasyonları kendi frekanslarında göster**: S&P'de çalışılan istasyonlar, **Çalışılanları tutma süresi** içinde seçilen süre boyunca (varsayılan 1 saat) band map'te onları çalıştığınız yerde kalır. Bir cluster spotu onları başka yerde gösterirse hemen taşınır. Run'da yapılan QSO'lar işaretlenmez: orada frekans sizindir;
- **Panadapter'de görülen sesleri işaretle (SSB?)**: panadapter'e bakın;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Çalışılmış istasyonun bulunduğu sesler: gri («belki…») ve Ctrl+Yukarı/Aşağı ile atlanır): varsayılan olarak açık;
- **FT8 ve FT4 spotlarını at**: varsayılan olarak açıktır; bazı cluster'ların FT8 skimmer'larının aynı frekansta onlarca gönderdiği spotları kaldırır. Moddan, yorumdan veya frekanstan tanınırlar. FT8 veya FT4'te ya da yalnızca dijital bir yarışmada çalışıyorsanız geçerli değildir;
- **Nascondi i doppi** (Tekrarları gizle);
- **Nascondi i già collegati (banda e modo)** (Zaten çalışılanları gizle, bant ve mod): kuralların yeniden çalışmaya izin vereceği istasyonlar da;
- **Solo moltiplicatori** (Yalnızca çarpanlar);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (800 km'den uzaktakileri gizle, 50 MHz ve üstü): varsayılan olarak kapalı; km değeri **Impostazioni › Rete…** (Ayarlar › Ağ…) içinde değiştirilir. Lokatörü bilinmeyenler kalır, size sohbette yazanlar veya sizinle sked'i olanlar da;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (İstasyon, bant ve mod başına tek yer; «belki…» spotlarını atlar): varsayılan olarak açık;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Bir spota gidince telsizi onun moduna al): varsayılan olarak açık;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (İstasyon değiştirince split ve RIT'i kapat, «UP» spotlarında split öner): varsayılan olarak açık;
- **Skimmer: anche chi è in QSO** (Skimmer: QSO'da olanlar da): bu PC'nin skimmer'ının, CQ çağırmadan başka birine yanıt verdiğini duyduğu istasyonların da gösterilip gösterilmeyeceği. **HF'de** (varsayılan kapalı) ve **50 MHz ve üstünde** (varsayılan açık) ayrı ayrı seçilir;
- **Punti minimi** (En az puan): yalnızca en az o kadar puan değerindeki spotlar (çalışılamayan istasyonlar kaybolur);
- **kaynaklar**: cluster spotları, cluster'ın RBN ve skimmer'ı, bu PC'nin skimmer'ı, ON4KST sohbeti (yalnızca panadapter);
- **Mostra tutto** (Tümünü göster) filtreleri kaldırır.
- **Spotlandığımda uyar**: siz CQ çağırırken çağrı işaretiniz cluster'da göründüğünde, özellikle frekans veya çağrı işareti yanlışsa bir uyarı. Varsayılan olarak açıktır. Kategorinizin kuralları cluster'ı yasaklıyorsa kullanmayın.

Bir filtre açıkken düğme kalın yazılır ve kaç spotu gizlediğini söyler, örn. «Filtri (12)». Çalışılamayan gri istasyonlar bir filtre onları kaldırana kadar görünür kalır. Gizli spotlar CQ için boş yerlerde **yine de dolu frekans sayılır**: gizli bir tekrar, havada birinin olduğu yerde boş yer çıkarmaz.

Cluster yoksa panel «Cluster non collegato: Impostazioni › Rete.» (Cluster bağlı değil: Ayarlar › Ağ.) der.

**Spot göndermek.** `{SPOT}` makrosu (varsayılan CW F10) alandaki çağrı işareti için `DX frequenza nominativo` gönderir. **Alt+F3** aynısını yapar; alan boşken, 10 dakikadan yeniyse burada yapılan son QSO'yu **kendi** frekansıyla gönderir. **Ctrl+Alt+F3** kendinizi spotlar: programın yasak olduğunu bildiği yarışmalarda önce onay ister (**Manda lo stesso** (Yine de gönder) veya **Annulla (Esc)** (İptal)); diğerlerinde kuralları siz kontrol edin.

### Bant açılımları (spotlardan)

**Görünüm › Bant açılımları (spotlardan)…**, bu istasyonun her HF bandı ve kıta için son 10 dakikada kıtanızdan kaç farklı istasyonun duyulduğunu ve son 3 saatin gidişatını gösterir. En az 5 istasyonda bant vurgulanır: açıktır. Banda tıklamak telsizi oraya götürür. Cluster'ın bağlı olması gerekir, tercihen RBN ile.

### Nerede duyuluyorum (RBN)

**Görünüm › Nerede duyuluyorum (RBN)…** hangi skimmer'ların CQ'nuzu duyduğunu gösterir: bu istasyonun her bandı ve kıta için son 15 dakikada kaç tane olduğunu, ortanca sinyal gücünü ve son 3 saatin gidişatını. Altında en güçlüden başlayan skimmer listesi vardır. Bant ve anten seçmeye veya frekans değiştirmeye değip değmeyeceğini görmeye yarar. Skimmer'lar yalnızca CW ve RTTY duyar; RBN spotlarını gönderen bir cluster düğümü gerekir.

## 12. Çoklu operatör

Ağdaki birden fazla YA-CONTEST kopyası, gönderim interlock'u ile logu paylaşır. **Impostazioni › Rete…** (Ayarlar › Ağ…) içindeki **Multi-operatore (più PC in rete)** (Çoklu operatör, ağda birden fazla PC) bölümünde ayarlanır.

1. Tüm istasyonlar aynı yarışmayı açar.
2. Bir istasyonda: **Collega più postazioni** (Birden fazla istasyonu bağla) açık, **Questa postazione** (Bu istasyon) = principale (ana).
3. Diğerlerinde: secondaria (ikincil), **Indirizzo della principale** (Ana istasyonun adresi; örn. 192.168.1.10) ile.
4. Her birinde farklı **Nome della postazione** (İstasyon adı) (örn. RUN1, MULT; boş = PC'nin adı). İki PC'nin adı aynıysa ikincisi, adın değiştirilmesini söyleyen bir mesajla reddedilir.
5. Hepsinde aynı **Porta TCP** (TCP portu; varsayılan 12070). **Parola segreta**'yı (Gizli sözcük) ana istasyon kendiliğinden oluşturur: diğerlerine yazılması gerekmez.
6. **Trasmettitore** (Verici): 1 (run) veya 2 (mult / TX2).

**Bir PC'yi ağa almak.** İkincil bir istasyon ilk seferinde katılmak ister: iki PC'de de üstte aynı 6 rakamlı kod görünür. Kodlar aynıysa ana istasyonda **Accetta** (Kabul et) düğmesine basın. PC sözcüğü alır ve **PC di fiducia** (Güvenilen PC'ler; **Impostazioni › Rete…**, Ayarlar › Ağ…) arasında kalır: sonraki seferlerde kendiliğinden girer. Bir **Rifiuta**'dan (Reddet) sonra o PC ısrar etmez: **Chiedi di nuovo** (Yeniden iste) yeniden dener.

Güvenilen bir PC farklı bir anahtarla gelirse ağ durur ve sorar: **È lo stesso PC** (Aynı PC) düğmesine yalnızca onu yeniden kurduysanız veya daha eski bir sürüm yüklediyseniz basın. Ana istasyondaki **Togli** (Kaldır) bir PC'yi çıkarır ve sözcüğü değiştirir; diğerleri yenisini kendiliğinden alır.

Daha eski sürümü olan bir PC katılma isteyemez: onu güncelleyin veya sözcüğü elle kopyalayın (ana istasyonda **Mostra** (Göster) veya **Copia** (Kopyala)). Tüm PC'leri birlikte güncelleyin, yarışma sürerken asla.

Her istasyonun QSO'ları ve QTC'leri diğerlerinin loguna ulaşır; değişiklikler ve silmeler de. Zaten dolu bir log ilk eşitlemeyle başlar. Bağlantı durumu alt çubukta görünür. Logun yanında, paylaşımın durumunu içeren `.multiop.json` dosyası bulunur. Sıra numaralı yarışmalarda numara, değişimi gönderdiğinizde (fonide çağrı işaretinden değişime geçtiğinizde) **ana istasyondan ayrılır**: loga giren numara budur ve ağ çalıştığı sürece iki operatör asla aynı numarayı göndermez. QSO tamamlanmazsa numara dizide boşluk olarak kalır. Ana istasyon yanıt vermezse bir uyarı, o bilgisayarın sayacının kullanıldığını bildirir.

**Farklı log.** İkincil bir istasyonun logunda (boş olsa bile) başka bir çağrı işareti veya ağdakilerden 3 saatten fazla uzak QSO'lar varsa, siz seçene kadar hiçbir QSO alışverişi yapılmaz: **Log nuovo vuoto** (Yeni boş log; ağın QSO'larıyla dolar, şimdiki arşivde kalır), **Unisci** (Birleştir; iki log herkes için tek log olur) veya **Annulla** (İptal; istasyon bağlantısız kalır, üstteki şeritte **Collega** (Bağlan) yeniden dener). Yarışmadan az önce yapılmış bir deneme logu aynı gibi görünebilir: siz kontrol edin.

**PC'lerin saati.** Bir istasyonun saati ile ana istasyonunki arasında 2 saniyeden fazla fark varsa bir uyarı görünür. Saatler değiştirilmez: onları işletim sisteminde eşitleyin.

**CLEARLOG ve silmeler.** Ağda log tektir. **CLEARLOG** yalnızca ana istasyondan verilebilir ve bir kopyasını aldıktan sonra herkesin logunu boşaltır (bölüm 16). Del ile silinen bir QSO da hepsinden kaybolur: onu başka bir istasyon yaptıysa soru hangisi olduğunu söyler.

### Ağdaki istasyonlar ve mesajlar (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Görünüm › Ağdaki istasyonlar ve mesajlar…; kapatmaya da yarayan **Alt+J** veya **Alt+I**) her istasyonun ne yaptığını söyleyen bir pencere açar: operatör, bant, frekans, mod, RUN veya S&P, yapılan QSO'lar, son QSO ve kullanabileceği bantlar (**Sue bande** (Bantları) sütunu). Sizin satırınız vurgulanır; sarı nokta gönderim yapanındır. Başka bir istasyon sizin de olan bantları seçmişse üstteki bir şerit bunu söyler: **Va bene così** (Böyle iyi) onu kaldırır. Hiçbir şeyi engellemez.

- **Mesajlar.** Alta yazın ve **Enter**'a basın: imleç çağrı işaretine döner. **Alt+G** doğrudan yazmaya götürür. **A:** (Kime:) alanında **tutti** (Tümü) veya tek bir istasyon seçersiniz; satırına tıklayarak da olur. Yıldız, yalnızca size yazılmış mesajları işaretler.
- **Passa nominativo** (Çağrı işaretini aktar) alandaki çağrı işaretini, frekansı ve modu seçilen istasyona gönderir. Alan kişi **Vai a …** (Git: …) düğmesini ve band map'inde spotu bulur.
- Bir mesaj gelince pencere kendiliğinden görünür ve imleç çağrı işaretinde kalır. **Compare da sola quando arriva un messaggio** (Mesaj gelince kendiliğinden görünür) işaretini kaldırırsanız, pencere kapalıyken mesaj alt çubukta okunur.

Mesajlar program açık olduğu sürece kalır.

### Ana istasyon durursa

Ana istasyon yanıt veriyor ama PC'yi ağa almıyorsa şeritte «Non collegato» (Bağlı değil) ve nedeni yazar: gizli sözcük, saat, zaten kullanılan ad, farklı yarışma. Bu durumda **Diventa principale** (Ana istasyon ol) görünmez: yoksa iki ana istasyon olurdu.

Yanıtsız 5 saniyeden sonra ikincil istasyonlarda üstte «Ağ … itibarıyla kesildi» şeridi görünür. Herkes kendi PC'sinde kaydetmeye devam eder.

1. **Yalnızca tek bir PC'de** **Diventa principale** (Ana istasyon ol) düğmesine basın ve onaylayın: o andan itibaren seri numaralarını ve gönderim izinlerini o verir.
2. Aynı yerel ağdaki diğer istasyonlar kendiliğinden oraya bağlanır ve QSO'lar çift kayıt olmadan birleşir. VPN ile veya güvenlik duvarı duyuruları (UDP, TCP portuyla aynı numara) engelliyorsa, **Impostazioni › Rete…** (Ayarlar › Ağ…) içinde **Indirizzo della principale** (Ana istasyonun adresi) değerini elle değiştirin.
3. Eski ana istasyon geri gelince ne yapılacağını sorar: **Diventa secondaria** (İkincil istasyon ol) veya **Resta principale** (Ana istasyon kal).

Ağ kesikken iki istasyonun gönderdiği aynı seri numaraları bildirilir (**Vedi** (Göster) listeyi açar), asla değiştirilmez: karşı istasyonlar onları almıştır. Ağ kesildi şeridi **Impostazioni › Rete… › Rete caduta** (Ayarlar › Ağ… › Ağ kesildi) içinden kapatılır.

### Gönderim kuralları

**Regole di trasmissione** (Gönderim kuralları) «Automatica (dal contest e dalla categoria)» (Otomatik, yarışmadan ve kategoriden) konumundayken kurallar açık yarışmanın kurallarından ve kategoriden gelir (bölüm 4):

| Kategori | Yarışma | Kurallar |
|---|---|---|
| single-op | tümü | aynı anda tek sinyal; bant değişiklikleri yalnızca kategori sınırlıyorsa sayılır (örn. EUHFC: saatte 10 bant ve mod değişikliği) |
| MULTI-OP, LIMITED veya UNLIMITED | tümü | bant başına tek sinyal |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | farklı bantlarda iki sinyal, verici başına saatte en fazla 8 bant değişikliği |
| MULTI-OP, TWO | ARRL DX | yukarıdaki gibi, saatte 6 değişiklikle |
| MULTI-OP, TWO | IARU HF | farklı bantlarda iki sinyal |
| MULTI-OP, ONE | CQ WW CW ve SSB, All Asian, ARI DX, Russian DX, SAC | run ve başka bantta mult istasyonu, yalnızca yeni çarpanlar; bant başına 10 dakika |
| MULTI-OP, ONE | CQ WW RTTY | run ve başka bantta mult istasyonu, yalnızca yeni çarpanlar; verici başına saatte en fazla 8 bant değişikliği |
| MULTI-OP | WAE | run ve başka bantlarda mult istasyonları, yalnızca yeni çarpanlar; yalnızca run için bant başına 10 dakika |
| MULTI-OP, ONE | CQ WPX, ARRL DX | aynı anda tek sinyal, saatte en fazla 10 bant değişikliği |
| MULTI-OP, ONE | IARU HF | aynı anda tek sinyal, bant başına 10 dakika |
| MULTI-OP, ONE | WW Digi | aynı anda tek sinyal, saatte en fazla 8 bant değişikliği |
| MULTI-OP, ONE | ARRL 10 m | aynı anda tek sinyal |

Diğer yarışmalar kendi tanımlarını izler. Pencere, açık yarışma için hangi kuralın geçerli olduğunu söyler. Listedeki diğer seçenekler belirli bir kuralı zorlar.

Her gönderimden önce (makro, ses, TUNE, CW klavyesi) istasyon izin ister; kurallar izin vermiyorsa gönderim başlamaz ve alt çubuk nedenini söyler. Mult istasyonu, kuralın gerektirdiği yerde, yalnızca mevcut çağrı işareti yeni bir çarpansa gönderim yapar.

**TX YASAK.** Kural gönderime izin vermediğinde logun üstünde, sarı **TX VIETATO** (TX YASAK) yazılı kırmızı bir kutu yanıp söner; nedeni ve kalan süreyi gösterir: «20 m 18:32 itibarıyla serbest · kalan 4:10», «değişim hakkı bitti: … itibarıyla serbest», «mult istasyonu: yalnızca yeni çarpanlar», «run istasyonunun bandı» veya hangi istasyonun gönderim yaptığı. CW, RTTY, dijital, sesli mesajlar ve TUNE, ağ kesilse bile engellidir; **mikrofon değil**: fonide karar sizindir. Kural yasaklarken yapılan bir QSO logda kalır ve gözden geçirilecekler arasına girer (bölüm 5). Kutu **Impostazioni › Rete… › TX VIETATO** (Ayarlar › Ağ… › TX YASAK) içinden kapatılır; engelleme kalır.

**Bir operatör, iki PC ve iki telsiz.** Bir QSO'nun mesajı, otomatik olsa da diğer telsizin CQ'sunu durdurur; sürdürmek için F1'e basın. Diğeri bir QSO'nun mesajını gönderiyorsa sizinki bekler ve o bitince kendiliğinden gider, en çok 30 saniye bekler; **Esc** onu kaldırır. Burada diğer telsizin sinyali **TX VIETATO** (TX YASAK) kutusunu çıkarmaz.

**Aynı bantta birden fazla operatör.** QSO, CQ'dan önce gelir. Başka bir istasyon QSO'daysa otomatik CQ'nuz durur, gönderim satırı kimin beklendiğini söyler («CQ: bekleniyor, POSTO2 şu istasyonla QSO'da: DL1ABC») ve sonra kendiliğinden sürer. Diğerinin QSO'su, çağrı işareti alanda olduğu sürece ve son gönderiminden sonra 45 saniye boyunca geçerlidir. Otomatik CQ olmadan elle basılan F1 hemen gider. **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Ayarlar › Ağ… › Otomatik CQ ve başkalarının QSO'su) içinden kapatılır.

**QSO'yu kimin yaptığı.** Bu PC'nin verici 1 mi 2 mi olduğunu belirtmek için çağrı işareti alanına **RUN** veya **MULT** yazın. Kategoride iki sinyal varsa tek PC ile de, sonraki QSO'lar için geçerlidir. Numara Cabrillo'nun son sütununa gider ve **Modifica QSO** (QSO'yu değiştir) içinde düzeltilir.

> ⚠ Dikkat: Kurallar yarışma tanımlarından gelir ve yönetmelikler yıldan yıla değişir: yarışmadan önce onları kontrol edin. Çoklu operatör yalnızca simülasyonlarla denenmiştir, ağdaki iki gerçek PC ile değil: yarışmadan önce bir deneme yapın.

### Grup hâlinde IAC: birden fazla operatör, her biri kendi çağrı işaretiyle

IAC'de her çağrı işaretini yalnızca sahibi kullanır. Bir grup, aynı PC'den veya ağdaki birden fazla PC'den, tek bir logla çalışabilir: her operatörün kendi tekrarları, kendi bonusları, kendi puanları ve kendi EDI dosyaları vardır. Bir şube çağrı işaretiyle (IQ) log tek kalır, operatörler operatörler alanına yazılır.

**Operatörler.** **Impostazioni › Operatori, ognuno col suo nominativo…** (Ayarlar › Operatörler, her biri kendi çağrı işaretiyle…) içinde **Aggiungi un operatore** (Operatör ekle) düğmesine basın ve çağrı işaretini, lokatörü, watt değerini, adı, e-postayı, PClub'ı (ARI şubesinin kodu, 3 karakter) ve gerekirse alt kategoriyi yazın. Boş lokatör ve watt, log sahibininkilerdir. En üstte başlamadan önce bilinmesi gereken kurallar vardır. Bir çağrı işaretini, log sahibininki de olsa, düzeltirseniz, burada ve bağlı diğer istasyonlarda zaten yapılmış QSO'larda ve tamamlanacak kayıtlarda da değişir; orada o çağrı işaretiyle çalışan kişi doğrusunu alır. Yeni bir loga log sahibi başlar.

**Operatör değiştirmek.** Alanların altındaki **Operatore:** (Operatör:) yanındaki çağrı işaretine tıklayın ve şimdi kimin çalıştığını seçin; ya da **OPON** yazıp Enter'a basın. O andan itibaren mesajlarda, QSO'larda ve skorda çağrı işareti, lokatör ve güç onunkilerdir. Logda **Operatore** (Operatör) sütunu her QSO'nun kime ait olduğunu söyler. Log yeniden açılınca en son çalışan operatörle sürer.

**Ağda birden fazla PC.** Her QSO onu yapanın kalır. Ama **operatörlerin bilgileri ağdan geçmez**: çağrı işareti, lokatör ve geri kalanı her PC'ye yazılmalıdır. Yalnızca bir çağrı işaretinin düzeltilmesi, o anda bağlı olan PC'lere geçer: bağlı olmayan bir PC'de onu orada da düzeltin. Orada bulunmayan bir operatörün QSO'su gelirse **Operatore** (Operatör) satırında **⚠ NOMINATIVO: da completare** (⚠ ÇAĞRI İŞARETİ: tamamlanacak) görünür: tıklayın, çağrı işaretini ve lokatörü kontrol edin, sonra **OK**. Onun QSO'ları diğerleri için sayılmaz; lokatör boş olduğu sürece km'ler log sahibinin lokatöründen hesaplanır. Çağrı işareti yerine «?» varsa o QSO'ları kimin yaptığını yazın.

**Önceki logdan kopyala.** Bir liste hazırlar, **QSO kaydetmez**: kurallar her operatörün kendi QSO'sunu gerçekten yapmasını ister.

- Liste, önceki operatörün veya seçtiğiniz bir başkasının o bantta ve o turda çalıştığı istasyonları gösterir.
- Bir istasyona tıklama veya ilki için **Alt+D**, çağrı işaretini ve onaylanacak lokatörü alanlara koyar. Frekans değişmez ve hiçbir şey gönderilmez.
- İstasyonu çağırın ve QSO'yu yapın: Enter ile, kendi raporu ve kendi saatiyle loga girer. Ardından istasyon listeden kaybolur.

**Her operatör ve her bant için bir EDI.** **File › Prepara i log EDI per l'invio…** (Dosya › EDI loglarını göndermeye hazırla…) hepsini birlikte yazar; **File di:** (Dosya sahibi:) ile kimin denetimine bakılacağını seçersiniz. Herkes kendininkileri gönderir. Alt kategori (NEWBIE, PORTATILE) dosyanın notlarına yazılır. Logda bulunmayan bir operatörün EDI, Cabrillo veya ADIF dosyasını içe aktarırsanız, operatör QSO'larıyla birlikte gruba girer; içe aktarmadan önceki özet bunu söyler. Sonra operatörler arasında onun bilgilerini kontrol edin.

**Ne çıkar ve hangi çağrı işaretiyle.** Bir QSO yalnızca onu yapanın çağrı işaretiyle çıkar. Hizmet tek bir çağrı işareti tutuyorsa diğer QSO'lar dışarıda kalır ve bir uyarı kaç tane olduğunu söyler.

| Çıkış | Giden QSO'lar | Çağrı işareti |
|---|---|---|
| LoTW ve gönderim penceresinden QRZ | şimdi çalışanınkiler; diğerleri için operatörü değiştirip yineleyin | kendi Station Location'ı ve kendi QRZ anahtarıyla, çalışan operatör |
| Siz çalışırken QRZ | log sahibininkiler | log sahibi |
| Club Log | tek bir operatörünkiler | **Nominativo del log** (Logun çağrı işareti) içinde yazılan; boşsa log sahibi |
| QLog, ADIF, CSV, QSL etiketleri | tümü | herkes kendininki |
| UDP gönderim yolları | tümü; yolun bir **nominativo di stazione** (istasyon çağrı işareti) değeri varsa yalnızca onunkiler | herkes kendininki |
| Cabrillo ve özet | şimdi çalışanınkiler | çalışan operatör |
| EDI | tümü, her operatör ve her bant için bir dosya | herkes kendininki |
| Çevrimiçi skor | şimdi çalışanın skoru | çalışan operatör |
| İstasyon loguna kopya | o logun çağrı işaretine ait olanlar | istasyon logununki |

> ℹ Not: Çağrı işaretinizde /QRP, /P veya /M varsa ya da grup hâlinde CW veya dijitaldeyseniz bir uyarı görünür: kurallar bunları yasaklar, program engellemez. Asla iki operatör aynı anda gönderim yapmaz. **Operatore** (Operatör) satırı **Operatori in gruppo** (Grup operatörleri) ile kapatılır (bölüm 15).

## 13. Ağ: Club Log, QRZ, QLog, çevrimiçi skor, WSJT-X

Hepsi **Impostazioni › Rete…** (Ayarlar › Ağ…) içinde; OK ile bağlantılar yeniden başlar.

### Diğer programlar (UDP)

**Messaggi UDP come N1MM** (N1MM gibi UDP mesajları) (127.0.0.1:12060 adresine): RadioInfo ve spotlar; HamContestMap, rotorlar, istatistik ve **ağ band decoder'ları** gibi programlar için. QSO'lar gönderim yollarından çıkar. Birden çok hedef boşlukla ayrılır, örn. `127.0.0.1:12060 192.168.1.255:12060` (ikincisi ev ağının broadcast adresidir).

**RadioInfo**, bant, mod, yayın (TX başı ve sonu), split veya TX frekansı, Run/S&P her değiştiğinde ve frekans **RadioInfo subito oltre (Hz)** (Şu değerin üstünde hemen RadioInfo, Hz) eşiğinden fazla kaydığında **hemen** gönderilir (varsayılan 1000 Hz; küçük kaymalar toplanır). Hızla çevrilen VFO gibi sık değişiklikler toplanır: saniyede en çok 5 paket ve her zaman son durum gider. Değişiklik yoksa da N1MM'deki gibi her 10 saniyede gönderilir. Pakette N1MM belgelerindeki alanlar vardır: **onlarca Hz** cinsinden `Freq` ve `TXFreq` (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` ve `FocusRadioNr` (bugün 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (görevdeki operatör), `FunctionKeyCaption` (son kullanılan F tuşu), `RadioName` ve `IsConnected` (CAT ile bağlı telsiz).

**Ağ band decoder'ları.** N1MM'in RadioInfo'sunu okuyan band decoder'lar, örneğin HRS'nin (Ham Radio Server) **StationLink 8** ve **GhostBD**'si, antenleri ve filtreleri `Freq` ve `RadioNr`'ye göre anahtarlar: hedefe band decoder'ın adresini (veya ağın broadcast adresini) dinlediği portla, genellikle 12060, ekleyin. StationLink'te ölçek «Hz per unit = 10» olur. Hemen gönderimle band decoder bant değişiminden hemen sonra anahtarlar, 10 saniyeye kadar sonra değil.

**Vie d'invio dei QSO** (QSO gönderim yolları): kaydedilen her QSO açık olan tüm yollardan çıkar; istediğiniz kadar yol olabilir, her biri kendi biçimi, adresi ve portuyla («;» ile birden fazla hedef):

| Biçim | Kimin için | Notlar |
|---|---|---|
| N1MM (XML) | HamAward'ın HamConnect'i (127.0.0.1:12060), N1MM ve onu okuyan programlar | QSO düzeltmeleri ve silmeleri de |
| WSJT-X ADIF | QSO'ları WSJT-X'ten alan istasyon logları (ör. 2237'de Log4OM), diğer log kopyaları | WSJT-X'in «Logged ADIF» mesajı gibi |
| ADIF | UDP üzerinden ADIF biçiminde QSO kabul eden loglar | saf ADIF metni |

Bir yolun **nominativo di stazione** (istasyon çağrı işareti) alanı o yolda sizinkinin yerine geçer: HamAward'da özel istasyonun çağrı işaretini isteyen bir Award için kullanılır. Grup hâlinde IAC'de ise yol yalnızca o çağrı işaretinin QSO'larını gönderir (bölüm 12). Varsayılan olarak iki yol vardır: HamConnect/N1MM ve 2237'deki istasyon logu (kapalı).

> ⚠ Dikkat: Bir yolu, YA-CONTEST'in WSJT-X'ten veri aldığı porta göndermeyin: aynı makinedeki iki program aynı portu dinleyemez (multicast hariç). YA-CONTEST'in geri dönen kendi QSO'ları zaten yok sayılır.

**WSJT-X / JTDX / MSHV / NBMODES** (varsayılan kapalı, port 2237): çözümlemeler Testo ricevuto (Alınan metin) içinde görünür, WSJT-X'in kaydettiği QSO'lar loga kendiliğinden girer («Registrato da …», … tarafından kaydedildi), değişim içermiyorsa çözülen lokatörle; iki kez gelen aynı QSO atılır. Mod WSJT-X'i yalnızca telsiz DATA'daysa veya CAT yoksa izler; CW, SSB ve FM'de telsizinki kalır. Fonisiz yarışmalarda SSB'de de izler. CAT yoksa bandı WSJT-X söyler: 28,074 MHz 10 metredir, ya da **Tabella per banda…** (Bant tablosu…) içinde o transverter varsa ve yarışma yalnızca VHF ise 144 MHz'dir. Yarışma o moda izin vermiyorsa QSO loga girmez: WSJT-X'inkinde kalır ve bir mesaj bunu söyler. Port başka bir program (JTAlert, GridTracker, başka bir logger) tarafından zaten kullanılıyorsa **Indirizzo multicast** (Multicast adresi) 224.0.0.1'i kullanın, WSJT-X'te de aynısını (Settings › Reporting › UDP Server): böylece hepsi alır. Yalnızca bu PC'de çalışan programlar geçerlidir; WSJT-X'iniz başka bir bilgisayardaysa **Da un altro PC** (Başka bir PC'den) seçeneğini açın.

### Çevrimiçi skor

Çevrimiçi skor, yarışma sürerken bildirdiğiniz skoru gerçek zamanlı skor tablolarında yayımlar. **Varsayılan olarak kapalıdır**: siz açmadıkça YA-CONTEST hiçbir şey göndermez.

**Nasıl açılır.** İki yoldan biriyle:

- yalnızca bir yarışma için: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Ayarlar › Bu yarışmanın verileri ve kategorisi… › Skoru gönder) ya da **Impostazioni › Rete… › Questo contest** (Ayarlar › Ağ… › Bu yarışma);
- tüm yarışmalar için: **Impostazioni › Rete… › Tutti i contest** (Ayarlar › Ağ… › Tüm yarışmalar).

**Tutti i contest** (Tüm yarışmalar) seçmediyseniz yeni yarışmalar her zaman kapalı başlar.

**Ne gönderilir ve kime.** Her **n dakikada** (varsayılan 5, 2'den 60'a) bir XML `<dynamicresults>` mesajı gider; N1MM, Win-Test, DXLog ve QARTest ile aynı biçimdir. İçeriği:

- çağrı işareti, operatörler (yalnızca çağrı işaretleri) ve kulüp;
- yarışma kategorisi: operatör, yardım (ASSISTED veya NON-ASSISTED), bantlar, güç, mod, vericiler, istasyon, süre ve overlay;
- CQ ve ITU bölgesi, şube veya il, DXCC öneki ve lokatör;
- her bant için QSO, puanlar ve çarpanlar; ardından toplamlar ve skor.

Log gönderilmez: bağlantı kurulan çağrı işaretleri yok, e-posta yok, adres yok. Sunucuları seçin:

| Sunucu | Nasıl gönderilir | Hesap |
|---|---|---|
| **contestonlinescore.com** (COSB) | `https://contestonlinescore.com/post/` adresine POST, UTF-8 XML, HTTP Basic kimlik doğrulaması | contestonlinescore.com/profile adresinde ücretsiz profil: **Nominativo COSB** (COSB çağrı işareti) ve **Password COSB** (COSB parolası). Ana çağrı işareti profildeki diğer çağrı işaretlerinin kimliğini de doğrular. |
| **contestscope.com** (ContestScope) | Ayrı bir gönderim yok: ContestScope COSB'ye ulaşan skorları gösterir | İşaretlemek COSB'yi açar. ContestScope hesabı yalnızca kişisel görünümler (MY RACE, Cockpit) için gerekir. |
| **contest.run** (R4WW'nin Live Score'u) | `http://contest.run` adresine POST, aynı XML | İsteğe bağlı. **utente** (kullanıcı) ve **password** (parola) olmadan gönderim anonimdir ve yarışma sırasında çağrı işareti kısmen gizli görünür. Kayıtlı bir kullanıcıyla (ücretsiz, yarışmadaki çağrı işaretiyle aynı olmalı) skor korunur. Belgelenen adres şifreli değildir. |
| **Altri server** (Diğer sunucular) | Satır başına bir tane, aynı XML (örn. `https://hamscore.com/postxml/`), ortak **Utente** (Kullanıcı) ve **Password** (Parola) ile | Sunucuya göre. |

Bazı yarışmaların adı sunucudan sunucuya değişir ve YA-CONTEST bunları kendiliğinden uyarlar. Örneğin Contest delle Sezioni ARI, ARI-SEZIONI olur. IARU R1 VHF, kategorinin bandına göre COSB'de VHF-REG-1, contest.run'da REG1-50, REG1-145 veya REG1-432-UP olur.

**Hatalar ve yeniden denemeler.** Çubuk yalnızca sonuç değiştiğinde bir uyarı gösterir. Uyarılar İtalyancadır: çağrı işareti veya parola kabul edilmedi, yarışma kapalı veya tanınmadı, kategori reddedildi, sunucuya ulaşılamıyor. Ağ yoksa veya sunucu geçici olarak çalışmıyorsa gönderim 1, 2, 4… dakika sonra yeniden denenir, hiçbir zaman seçilen aralıktan daha sık değil. Kendiliğinden çözülmeyen hatalar, örneğin yanlış parola veya kapalı yarışma, yalnızca bir sonraki aralıkta yeniden denenir. Yalnızca son skor önemlidir: gönderilmemiş ara skorlar atılır. **Ultimo invio** (Son gönderim) sonucu gösterir, **Invia ora** (Şimdi gönder) ise kaydedilmiş ayarlarla hemen gönderir.

**Ne zaman gider.** Skor, yarışma sırasında ve bitişten sonraki 6 saate kadar kendiliğinden gider. Logu düzeltmek için daha sonra yeniden açarsanız artık hiçbir şey gitmez; **Invia ora** (Şimdi gönder) onu yine de bir kez gönderir. Program yarışmanın tarihlerini bilmiyorsa her zaman gider.

> ℹ Not: Önceki sürümlere göre gönderim, contestonlinescore.com'un belgelediği biçime geçti: çağrı işareti ve parolalı ham XML. Önceden kimlik doğrulamasız bir form alanı gönderiliyordu. **Invia il punteggio** (Skoru gönder) açıksa seçim korunur ve tüm yarışmalar için geçerli olur. İlk açılışta bir uyarı COSB çağrı işaretini ve parolasını girmenizi hatırlatır. Açık değilse kapalı kalır.

> ⚠ Dikkat: Bazı yönetmelikler NON-ASSISTED bir istasyonun yarışma sırasında neye bakabileceğini sınırlar. Örneğin ContestScope bant ayrıntılarını bildirilen kategoriye göre gizler. Yarışmanın yönetmeliğini kontrol edin.

### Yedekleme

**Cartella di copia (anche cloud)** (Kopya klasörü, bulut da olabilir): örneğin OneDrive veya Dropbox klasörü ya da bir USB bellek. Yazın veya **Sfoglia…** (Gözat…) ile seçin. Log her 10 QSO'da ve her 10 dakikada yeni bir dosyaya kopyalanır, `… .copia-data-ora.yalog`; her logun son 5 kopyası kalır.

Klasör yoksa, yeni bir yarışma açtığınızda üstteki sarı bir şerit bunu önerir: **Scegli la cartella…** (Klasörü seç…), **Non chiedermelo più** (Bir daha sorma) veya **Chiudi** (Kapat) (**Senza cartella** (Klasör yoksa) kutusu). Kopyalama artık yapılamazsa, örneğin USB bellek çıktığı için, şerit yeniden başlayana kadar bunu nedeniyle söyler; açık loga dokunulmaz.

### Club Log

**Invia i QSO a Club Log** (QSO'ları Club Log'a gönder) ile yeni kaydedilen her QSO **DXpedition** yarışmasında clublog.org'a gider; **Anche nei contest** (Yarışmalarda da) ile tüm yarışmalarda. Ağ yoksa QSO'lar kuyrukta kalır ve ağ geri gelince gider. Club Log bir QSO'yu reddederse alt çubuk hangisini ve nedenini söyler, diğerleri gönderilmeye devam eder. **E-mail**, **Password** (Parola; tercihen Club Log'un «Application Password»'ü), **Nominativo del log** (Logun çağrı işareti; boş = açık yarışmanınki) ve Club Log'un yardım masasına talep üzerine verdiği **Chiave API** (API anahtarı) gerekir.

**File › Invia tutto il log a Club Log** (Dosya › Tüm logu Club Log'a gönder) tüm logu tek bir dosyada gönderir: ilk gönderim için veya uzun süre ağ yokluğundan sonra. Grup hâlinde IAC'de yalnızca tek bir çağrı işaretinin QSO'ları gider (bölüm 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Çağrı işaretlerini QRZ'de ara): yazmaya kısa bir ara verildikten sonra alanın altında ad, şehir, lokatör, QSL manager ve LoTW görünür. QRZ XML aboneliğiyle tam veriler; abonelik olmadan yalnızca bir kısmı. **Invia i QSO al logbook QRZ** (QSO'ları QRZ logbook'una gönder; DXpedition veya yarışmalarda da), qrz.com'daki logbook ayarlarından kopyalanan **Chiave API del logbook** (Logbook API anahtarı) ile. Grup hâlinde IAC'de kendiliğinden yalnızca log sahibinin QSO'ları gider (bölüm 12).

> ℹ Not: Çağrı işareti veritabanlarını yasaklayan yarışmalarda (WRTC) check partial yalnızca önceden çalışılmış çağrı işaretlerini kullanır, N+1 ve QRZ kapalıdır.

**Yarışma bitince LoTW ve QRZ.** **File › Invia i QSO a LoTW e QRZ…** (Dosya › QSO'ları LoTW ve QRZ'ye gönder…) açık logun henüz göndermediğiniz QSO'larını iki platforma gönderir. Her yarışma ve istasyon logu için geçerlidir. Nereye gönderileceğini işaretleyin ve **Invia** (Gönder) düğmesine basın; her maddenin altında sonuç görünür ve nelerin gönderildiği logda işaretli kalır. Grup hâlinde IAC'de yalnızca o sırada çalışan operatörün QSO'ları gider (bölüm 12).

- **LoTW**, ARRL'nin **TQSL** programı üzerinden çalışır; bu programın sertifikanızla birlikte kurulu olması gerekir. **Station Location** seçin (logda kullanılan çağrı işaretine ait olmalıdır). Sertifikanın parolası varsa onu TQSL sorar.
- **QRZ.com**, qrz.com'daki logbook ayarlarında bulunan **Chiave API del logbook** (Logbook API anahtarı) değerini ister. QSO'lar birer birer, saniyede yaklaşık iki tane gönderilir: 1000 QSO yaklaşık on dakika sürer. **Ferma** (Durdur) gönderimi keser; bir sonraki sefer kaldığınız yerden devam edilir.

Tekrarlar ve «Non contare» (Sayma) işaretli QSO'lar gönderilmez. Gönderildikten sonra düzeltilen bir QSO yeniden gönderilecekler arasına girer. **Invia di nuovo anche i QSO già inviati** (Zaten gönderilmiş QSO'ları da yeniden gönder) baştan başlar: QRZ ve LoTW yinelenenleri tanır.

### QLog

[QLog](https://github.com/foldynl/QLog), OK1MLG'nin istasyon logbook'udur. **Invia i QSO a QLog** (QSO'ları QLog'a gönder) (Impostazioni › Rete › QLog — Ayarlar › Ağ › QLog) ile kaydedilen her QSO, tüm yarışmalarda QLog'un loguna da gider (tekrarlar hariç). **File › Invia tutto il log a QLog** (Dosya › Tüm logu QLog'a gönder) tüm logu gönderir ve QLog'da zaten olan QSO'ları atlar (aynı çağrı işareti, bant, mod ve dakika): tekrar oluşturmadan yinelenebilir. İki **yöntem** vardır:

- **Database (qlog.db)** (Veritabanı): YA-CONTEST doğrudan QLog'un dosyasına yazar. Boş **File qlog.db** (qlog.db dosyası) = varsayılan dosya: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; başka bir dosya için **Sfoglia…** (Gözat…). Yazmadan önce YA-CONTEST log şemasının sürümünü (45'e kadar denendi) ve gereken sütunları kontrol eder: tanımazsa yazmaz ve bunu söyler. **Copia di sicurezza** (Yedek kopya) açıkken, her oturumun ilk yazımından önce qlog.db'yi asıl dosyanın yanına kopyalar (`qlog.db.yacontest-data-ora.bak`, son 5 tanesi saklanır). **Prova** (Dene) dosyayı salt okunur açar ve şemasını gösterir.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST her QSO'yu WSJT-X'in gönderdiği gibi **Indirizzo UDP di QLog** (QLog UDP adresi) adresine gönderir (varsayılan 127.0.0.1:2237; QLog'da: Ayarlar › WSJT-X). QLog açıkken en güvenli yöntem budur: QLog QSO'yu kendi istasyon profiliyle kendisi kaydeder. YA-CONTEST de 2237'de WSJT-X'ten alıyorsa iki porttan birini değiştirin.

Neler geçer: çağrı işareti, tarih ve saat, frekans, bant, mod ve alt mod, raporlar, gönderilen ve alınan değişim (STX/SRX ve STX_STRING/SRX_STRING), varsa lokatör ve mesafe, CONTEST_ID (yarışmanın Cabrillo adı), operatör, istasyonun çağrı işareti ve lokatörü, DXCC ülkesi, kıta, CQ ve ITU zonları (cty.dat'tan), güç, yorum. QLog'da sütunu olmayan ADIF alanları (YA-CONTEST'in tam değişimi gibi) QLog'un «fields» alanına gider ve onun ADIF dışa aktarımlarında yeniden çıkar.

> ⚠ Dikkat: Database yöntemi ve açık QLog ile QSO'lar hemen dosyadadır, ama QLog'un log tablosu kendiliğinden güncellenmez: QLog tabloyu filtre değiştirdiğinizde veya arama yaptığınızda, QLog'da bir QSO kaydettiğinizde veya yeniden başlatmada yeniden okur. YA-CONTEST yalnızca yeni satırlar yazar ve QLog'un satırlarına asla dokunmaz: **YA-CONTEST'te yapılan düzeltmeler ve silmeler QLog'a ulaşmaz** (iki yöntemde de); QLog'da yinelenmeleri gerekir.

## 14. Dışa aktarma ve logun gönderilmesi

**File › Esporta** (Dosya › Dışa aktar) menüsü:

| Seçenek | Dosya |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = ilk QSO'nun günü), yarışmanın başlığı ve kategorisi, beyan edilen skor ve QTC'lerle Cabrillo 3. **Prepara il Cabrillo per l'invio** (Cabrillo'yu göndermeye hazırla) ile aynı pencere açılır |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | seçtiğiniz klasörde bant başına bir dosya (REG1TEST), farklı bantlar asla aynı dosyada olmaz: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…; kurallar kendine özgü bir ad istiyorsa o kullanılır (Romagna: `NOMINATIVO_432F.edi`); SSB/CW'deki her QSO'nun modu iki rapordan çıkarılır (2 hane = foni, 3 hane = CW): 1 SSB, 2 CW, 3 gönderilen SSB ve alınan CW, 4 gönderilen CW ve alınan SSB. Karışık bir QSO için alınan raporu düzeltmek yeterlidir. s, a veya m ile biten raporlar (59s, 55a) yazdığınız gibi kalır ve modu değiştirmez |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (QSL etiketleri, yazdırma için CSV) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Skor özeti…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: bant başına QSO, puan ve çarpanlar, tekrarlar, QTC, ODX, skor |

Kurallara göre Cabrillo'nun özellikleri:

- LOCATION: ABD ve Kanada için eyalet veya bölüm, diğerleri için «DX»; ARI Sezioni ve 40/80 için ASC kodu (veya NM);
- değişimde RST yalnızca yarışma öngörüyorsa;
- alınan seri numarası 3 rakamlı («7» → «007»);
- IOTA alanlı yarışmalarda IOTA referansları tireli biçimde (EU-031);
- WRTC, multi-two ve mult istasyonuna izin veren multi-single için verici sütunu;
- CQ WW RTTY: ABD ve Kanada dışındaki istasyonlar için «DX»; IOTA: CATEGORY-DXPEDITION.

**İçe aktarma.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Dosya › İçe aktar › Cabrillo, ADIF veya EDI logu…) önce seçilen tüm dosyaların bir özetini gösterir: çağrı işareti, tarihler, yeni ve zaten logda olan QSO'lar ve uyarılar (başka yarışma, başka çağrı işareti, yarışma saatleri dışında). **Importa** (İçe aktar) ile program aslının yanına logun bir kopyasını alır ve QSO'ları ekler, zaten mevcut olanları (aynı çağrı işareti, bant, mod ve dakika; dosyada aynı dakikada iki tane, logda yalnızca bir tane varsa diğeri girer) atlar. WAE yarışmalarında Cabrillo'dan (N1MM'inki dahil) alınan ve gönderilen **QTC'ler** de, zaten mevcut olanlar tekrarlanmadan eklenir. **File › Importa › Definizione di contest N1MM (.udc)…** (Dosya › İçe aktar › N1MM yarışma tanımı) bir yarışma ekler (profilde `contest` içine kaydedilir): puanları ve çarpanları kontrol edin, UDC hepsini tanımlamaz. **Modifica › Annulla ultima modifica al log** (Düzen › Logdaki son değişikliği geri al), QTC'ler dahil hepsini birlikte kaldırır, diğer istasyonlardan da.

**Bir EDI dosyasını içe aktarmak.** Özette bir QSO, aynı istasyon ve banda sahipse ve 10 dakika içindeyse zaten logda sayılır (modun tekrarlar için sayıldığı yerde CW ve foni iki ayrı QSO'dur). `ERROR` satırları dışarıda kalır.

Logun organizatöre gönderilmesi, dışa aktarılan Cabrillo (veya EDI) dosyasıyla organizatörün sitesinden veya e-postayla yapılır.

### Cabrillo'yu göndermeye hazırlama

**File › Prepara il Cabrillo per l'invio…** (Dosya › Cabrillo'yu göndermeye hazırla…) tek bir pencerede logu yeniden denetler ve dosyayı hazırlar:

- seçilen **kategori** ve olası diğerleri, her birinin QSO'ları, puanları, çarpanları ve skoru ile kaç QSO'nun dışarıda kalacağı; **Passa a questa** (Buna geç) onu değiştirir;
- **beyan edilen skor**: tüm logunki değil, sizin kategorinizinki (örneğin 20 m'deyseniz 20 m sayılır);
- **nereye gönderileceği** ve kurallardan hesaplanan son tarih: yarışmanın sitesinde kontrol edin;
- **bildirimler**: eksik bilgiler (ad, e-posta, operatörler), eksik değişimler, 00 olan zonlar, saat dışı QSO'lar, öngörülmemiş bantlar veya modlar ve kural denetiminin bulduğu şeyler. Bir satıra çift tıklama: QSO'yu düzeltin.

**Salva il Cabrillo…** (Cabrillo'yu kaydet…) dosyayı yazar; bildirimler kalsa da kaydedilebilir. **Ricontrolla** (Yeniden denetle) hesabı yeniden yapar. **Log inviato** (Log gönderildi) logda onu gönderdiğinizi işaretler ve yeniden basınca kaldırılır; EDI loglarının penceresinde de vardır.

**File › Quale categoria?…** (Dosya › Hangi kategori?…) yarışma sırasında da yalnızca kategoriler arasındaki karşılaştırmayı gösterir. Denetim orada veya **Dati e categoria** (Bilgiler ve kategori) içinde kapatılır: o zaman beyan edilen skor tüm logunkidir.

**Henüz gönderilmemiş loglar.** Açılışta bir pencere, bitmiş ve henüz gönderildi olarak işaretlenmemiş yarışma loglarını son tarihleri ve kalan süreyle hatırlatır (7 gün sonrasına kadar): **Apri il log** (Logu aç), **Log inviato** (Log gönderildi) veya **Ricordamelo la prossima volta** (Bir dahaki sefere hatırlat). Aynı pencerede veya **Dati e categoria** (Bilgiler ve kategori) içinde kapatılır.

### EDI loglarını göndermeye hazırlama

**File › Prepara i log EDI per l'invio…** (Dosya › EDI loglarını göndermeye hazırla…) çalışılan her bant için hemen bir EDI dosyasını `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` içine yazar (taşınabilir sürümde `profilo/EDI` içine; **Cambia cartella…** (Klasörü değiştir…) ile başka bir klasör seçersiniz), ayrıca `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt` raporunu yazar ve bunları değerlendirme robotlarının yaptığı gibi denetler (IARU/ARI robotu, VHFcc, UBN raporları). Üstte bant başına özet: QSO, tekrarlar, puanlar, skor, ODX, bölüm ve kategori. Altında uyarılar, bant bant ve önce hatalar: eksik, geçersiz veya 4 karakterli lokatörler; veritabanlarındakinden (call history, MasterVHF, CALL3, vhf.csv: ikisi de görünür) veya aynı istasyonun başka bir bantta verdiğinden farklı lokatör; sizinkiyle aynı lokatör; dosyanın bandı dışında frekans; işaretlenmemiş tekrarlar; tarihlerin dışında veya yarışma süresinden uzun QSO'lar; eksik, sayısal olmayan, tekrarlanan veya boşluklu RST ve sıra numaraları; RST'lerle uyuşmayan mod kodu; geçersiz çağrı işaretleri; eksik başlık (PCall, PWWLo, PSect, PBand, RName, RHBBS'de e-posta, çok operatörlü için operatörler, TName); yeniden hesaplanan puanlar, toplamlar ve ODX; mikrodalgalarda alışılmadık mesafeler. Avrupa'da lokatör yarışma sırasında değiştirilmez: başka bir lokatörle gönderilen bir QSO veya farklı PWWLo'ya sahip farklı bantların dosyaları hatadır. Bir uyarıya tıklamak QSO'yu log'da seçer (düzeltmek için log'da çift tıklayın); sonra **Ricontrolla e riscrivi** (Yeniden denetle ve yeniden yaz). Kuralların bölümü seçilmemişse pencere bunu söyler ve **Dati e categoria…** (Bilgiler ve kategori…) onu seçtirir. **Apri cartella** (Klasörü aç) yarışma sitesine yüklenmeye hazır dosyaları gösterir. Bir EDI dosyasını elle değiştirdiyseniz program onu kendiliğinden yeniden yazmaz: **Tieni il mio** (Benimkini koru) veya **Riscrivi** (Yeniden yaz) diye sorar. Korunan bir dosya, sonradan logu düzeltseniz bile olduğu gibi kalır; **Ricontrolla e riscrivi** (Yeniden denetle ve yeniden yaz) yeniden sorar.

**Nereye gönderilir.** Üstte logların gönderileceği adres, son tarih ve kuralların notları vardır; **Apri** (Aç) siteye veya e-postaya götürür. Program kendiliğinden hiçbir şey göndermez. Bantların son tarihleri farklı günlerdeyse her bandın yanındaki **Entro il** (Son tarih) sütunu kendi tarihini söyler; üstte ve açılıştaki hatırlatmada en yakını yazar. Grup hâlinde IAC'de her operatör ve her bant için bir dosya vardır (bölüm 12).

**Bölüm ve istasyon bilgileri.** Bölüm, tabloda bant bant seçilir. **Stazione per banda…** (Bantlara göre istasyon…) her bandın gücünü, antenini, yüksekliğini ve telsizini tutar ve tüm yarışmalar için geçerlidir; boş bir kutu istasyonun genel bilgisini alır. Dosyada yazılı operatörler QSO'ları yapanlar değilse bir satır bunu söyler ve **Usa chi ha fatto i QSO** (QSO'ları yapanları kullan) onları düzeltir; **Elenco della stazione** (İstasyon listesi) önceki listeye döner. Bant bant yapılan seçimler yalnızca o log için geçerlidir; **Dati e categoria** (Bilgiler ve kategori) içinde bölümü veya operatörleri değiştirirseniz tüm bantlarda yenileri geçerli olur.

**0 puanlık QSO'lar.** «Non contare» (Sayma) QSO'ları `ERROR` satırı olarak çıkar. Bitişten sonra, kategorinin 6 saatini aşarak, lokatörsüz veya 6 karakter gereken yerde 4 karakterli lokatörle yapılanlar dosyada 0 puanla, toplamların dışında kalır.

Denetim ayrıca şunları bildirir: hiç görülmemiş ve aynı lokatörden bilinen biriyle neredeyse aynı olan çağrı işareti, bir istasyonun her zamankinden farklı lokatörü, 14 karakterden uzun çağrı işaretleri, 75 karakteri aşan satırlar, aksanlı harfler, başlıkta yinelenen veya sırası bozuk girdiler.

### İstatistikler ve log doğrulama

**Dosya › İstatistikler ve log doğrulama…** yayımlanacak web sayfaları oluşturur: skor, saate ve banda göre QSO, kıtalar, çarpanlar, ülkeler ve DXCC ülkeleri, call area, kareler ve IOTA gruplarıyla yakınlaştırılabilen bir harita. Lokatörlü yarışmalarda mesafeler ve en uzak QSO'lar da vardır. Sayfalar İnternet olmadan da açılır ve olduğu gibi herhangi bir web alanına kopyalanır.

**Açık olan yarışma**: kendi log'unuzun sayfası.

**Bir log klasörü**: birkaç istasyonun Cabrillo, EDI veya `.yalog` logları, örneğin bir yarışma düzenleyicisinin aldıkları. Program yarışmayı tanır, skorları yeniden hesaplar ve her QSO'yu karşı istasyonun log'unda arar. Sonuçlar şunlardır:

| Sonuç | Anlamı |
|---|---|
| onaylandı | iki log uyuşuyor |
| doğrulanamaz | diğer istasyon log göndermedi: QSO geçerli |
| hatalı çağrı işareti | QSO, neredeyse aynı çağrı işaretli bir istasyonun log'unda: iptal |
| hatalı değişim | yazılan değişim gönderilen değil: iptal |
| diğer log'da yok | diğer istasyon log gönderdi, ama QSO yok: iptal |
| farklı bant | iki istasyon onu farklı bantlara yazmış: iptal |
| farklı saat | iki saat birbirinden çok uzak: QSO geçerli, bir uyarıyla |
| izin verilmiyor | saat dışında, öngörülmeyen bant veya kuralların izin vermediği: iptal |

İzin verilen saat farkı ve ceza pencerede seçilir. RST karşılaştırılmaz. WAE'nin QTC satırları çapraz denetlenmez. Sıralama programın bir hesabıdır, yarışmanın resmî sonucu değildir.

**Aynı yarışmanın 2–4 log'unun karşılaştırması**: saat saat skor ve QSO, banda göre QSO ve çarpanlar, molalar ve yalnızca birinin çalıştığı istasyonları içeren bir sayfa. Her istasyon için kaçırılan çarpanları, onları çalışanın saati ve çağrı işaretiyle listeler. Kendi farklı yıllara ait loglarınız da olur. Sayfada karşılaştırılan tüm logların QSO'ları bulunur: yalnızca sahipleri kabul ederse yayımlayın.

Her istasyonun haritasının altında **Yarışmayı yeniden oynat**, bağlantıları yapıldıkları sırayla gösterir; kaydırıcıyla belirli bir saate gidilir.

CW yarışmalarında denetim, en sık yanlış alınan karakterleri de listeler, örneğin H yazılan 5: herkesinki kendi özel dosyasında, tümününki açılış sayfasında.

Sonuç `Documenti/YA-CONTEST/statistiche` içine gider: `sito` klasörü yayımlanır; `rapporti-privati` klasöründe her istasyon için hatalarını içeren bir dosya vardır ve **yayımlanmamalıdır**: herkese kendi dosyası gönderilir. Sayfalarda ad, e-posta, adres veya istasyonun tam lokatörü yoktur, yalnızca kare (JN70).

Listeyi indirdiyseniz (**Ayarlar › Veritabanları**) IOTA grupları haritada görünür: seçilen bantta bağlantı kurulanlar dolu, başka bantlarda kurulanlar yalnızca çerçeveli. Sayfalara liste değil, yalnızca bağlantı kurulan gruplar girer.

Aynı işlem pencere olmadan, komut satırından:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

İlk komut için yalnızca `--statistiche`, ikincisi için iki log gerekir; gerisi atlanabilir.

## 15. Ayarlar, her seferinde bir pencere

### Bu istasyonun bantları

Her PC'de ilk seferinde kendiliğinden açılır, yarışma sırasında asla; **Impostazioni › Bande di questa postazione…** (Ayarlar › Bu istasyonun bantları…) içinden (**Aiuto** (Yardım) menüsünden de) yeniden açılır. Buradan kullanabileceğiniz bantları işaretleyin: diğerleri düğmelerden, spot uyarılarından ve tablolardan kaybolur, ama engellenmez.

- Telsiz seçilmemiş bir banda giderse program onu izler, kaydeder ve bunu **Aggiungila** (Ekle) veya **Nascondi** (Gizle) ile bir kez söyler.
- Zaten logda olan QSO'lar her zaman görünür ve sayılır.
- Pencereyi yanıt vermeden kapatırsanız tüm bantlar kalır.
- Her zaman her şeyi görmek için **Impostazioni › Nascondi le bande che questa postazione non usa** (Ayarlar › Bu istasyonun kullanmadığı bantları gizle) seçeneğini kapatın.

### Adım adım ayar denetimi

Yeni bir kurulumda ilk açılışta kendiliğinden açılır; güncelleyenler ise yalnızca bir kez, sadece **yeni seçenekleri** içeren kısa bir kılavuz görür. Yarışma sırasında açılmaz. İstediğiniz zaman **Aiuto › Verifica guidata delle impostazioni…** (Yardım › Adım adım ayar denetimi…) ile, kısası da **Aiuto › Opzioni nuove di questa versione…** (Yardım › Bu sürümün yeni seçenekleri…) ile yeniden açılır. Yalnızca bantlarınıza ve cihazlarınıza gereken adımlar görünür; **Mostra tutto** (Tümünü göster) 16 adımın hepsini gösterir:

| Adım | Neyi denetler |
|---|---|
| Lingua (Dil) | menülerin ve pencerelerin dili |
| Stazione (İstasyon) | çağrı işareti ve lokatör |
| Bande di questa postazione (Bu istasyonun bantları) | bu PC'den kullandığınız bantlar ve VHF modülünün kendiliğinden açılıp açılmayacağı |
| Radio (Telsiz) | CAT bağlantısı, «leggi frequenza e modo» (frekansı ve modu oku) denemesiyle (yalnızca okur) |
| Trasmissione (Gönderim) | PTT, CW ve RTTY, havada bir denemeyle |
| Audio (Ses) | telsizin ses kartı, seviye ölçümüyle (yalnızca dinleme) |
| Messaggi F1–F6 (F1–F6 mesajları) | ilk altı mesaj |
| Avvisi in gara (Yarışma uyarıları) | izin verilmeyen mod veya bant, yarışma sonu, zaten çalışılmış seslerin gri görünmesi |
| Contest VHF (VHF yarışmaları) | lokatörler, yarım QSO'lar, CQ için boş alan ve VHF modülünün sihirbazı |
| Cluster e rete (Cluster ve ağ) | cluster, çevrimiçi skor ve diğer hizmetler |
| Rotore e amplificatore (Rotor ve amplifikatör) | yalnızca PC'den kumanda ediyorsanız: her rotorun bantları, dönüş sonu, yasak sektörler ve 10° denemesi |
| Banche dati e ora (Veritabanları ve saat) | cty.dat, MASTER.SCP ve PC'nin saati |
| Copia di sicurezza (Yedek kopya) | log kopyalarının klasörü |
| Aggiornamenti (Güncellemeler) | aranıp kendiliğinden kurulup kurulmayacakları |
| Funzioni facoltative (İsteğe bağlı işlevler) | serbest yazım, raporları atlayan Boşluk, son 30 saniyeyi yeniden dinleme, uzak spotların gizlenmesi: hepsi varsayılan olarak kapalı |
| Riepilogo (Özet) | denetlenecek ne kaldığı |

Her adımın yanında ✓ (tamam), **!** (denetlenecek) veya **–** (kullanılmıyor) vardır. **Avanti** (İleri; Enter de olur) ve **Indietro** (Geri) adımlar arasında geçer; **Salta questo passo** (Bu adımı atla) ileri gider ve özet size bunu hatırlatır; **Finisci dopo** (Sonra bitir; veya Esc) kapatır ve bir sonraki açılışta oradan sürer; **Non mostrarla più** (Bir daha gösterme) onu kapatır. Seçenekler bu bölümdeki pencerelerin seçenekleridir: kılavuz aynı pencereleri açar. İlk açılışta gösterilmesi **Impostazioni › Verifica guidata al primo avvio** (Ayarlar › İlk açılışta adım adım ayar denetimi) içinden de kapatılır. Kısa kılavuzda **Finisci dopo** (Sonra bitir) adımı hatırlar, ama kılavuz kendiliğinden yeniden açılmaz: onu **Aiuto** (Yardım) içinde bulursunuz. **Impostazioni › Opzioni nuove dopo un aggiornamento** (Ayarlar › Güncellemeden sonra yeni seçenekler) içinden kapatılır.

> ⚠ Dikkat: **Trasmissione** (Gönderim) adımında TUNE düğmesi, seçilen saniyeler boyunca gerçekten gönderim yapar. Önce bir yapay yük bağlayın veya anteninizin bandında boş bir frekansta gücü en aza indirin. Yalnızca tıklamayla veya boşluk çubuğuyla başlar, asla Enter ile değil; Esc onu durdurur. **Rotore e amplificatore** (Rotor ve amplifikatör) adımında **Prova: gira di 10°** (Deneme: 10° döndür) düğmesi anteni gerçekten hareket ettirir, yalnızca tıklamayla; **STOP** onu durdurur.

### Stazione (İstasyon)

| Kutu | Ne yapar |
|---|---|
| Nominativo (Çağrı işareti) | sizin çağrı işaretiniz |
| Locatore (6 caratteri) (Lokatör, 6 karakter) | mesafeler, azimut ve VHF yarışmaları için |
| Zona CQ, Zona ITU (CQ zonu, ITU zonu) | her değişiklikte çağrı işaretinden (cty.dat) çıkarılır; yalnızca başka bir zondan çalışıyorsanız değiştirin |
| Sezione / stato (ARRL, RAC…) (Bölüm / eyalet) | ABD ve Kanada için eyalet veya bölüm; diğer herkes için kendiliğinden doldurulan «DX» |
| Provincia (İl) | İtalyan ilinin kısaltması (örn. NA): ARI DX, 40/80, İtalyan yarışmaları |
| Codice ASC Sezione ARI (ARI bölümünün ASC kodu) | örn. C08: ARI Sezioni ve 40/80 için LOCATION alanına girer; boş = üye değil (NM) |
| Club e numero socio (Kulüp ve üye numarası) | kulüp yarışmaları için (örn. INORC 123, MF 456); boş = seri numarası |
| Riferimento IOTA (IOTA referansı) | yalnızca bir adadan yayın yapıyorsanız (örn. EU-031) |
| Potenza (W) (Güç) | |
| Antenna (Anten) | |

OK ile yarışma yeniden açılır ve puanlar yeniden hesaplanır.

### Radio, keyer e audio (Telsiz, keyer ve ses)

**Radio (CAT con Hamlib)** (Telsiz, Hamlib ile CAT)

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| Collegamento (Bağlantı) | nessuna radio (telsiz yok) | bölüm 10 |
| Radio (Telsiz) | | Hamlib listesinden model |
| Porta COM del CAT (CAT COM portu) | | yalnızca COM/USB portu için |
| Indirizzo IP della radio (Telsizin IP adresi) | | yalnızca LAN ağı için |
| Porta di rete (Ağ portu) | 0 | 0 = standart (Icom 50001, Kenwood 60000) |
| Utente della radio (Telsiz kullanıcısı) | | Icom: telsizin Ağ menüsündeki kullanıcı; Kenwood: yönetici veya KNS kullanıcısı |
| Password della radio (Telsiz parolası) | | |
| Audio dalla rete (Ağdan ses) | kapalı | LAN üzerinden ses alımı ve gönderimi |
| Account Kenwood (Kenwood hesabı) | yönetici | işaretsiz = kayıtlı KNS kullanıcısı (TS-990S'in tek hesabı vardır) |
| Velocità (Hız) | 19200 | CAT portunun baud hızı |
| Porta condivisa (ponte interno) (Paylaşılan port, dahili köprü) | açık | CAT, PTT ve manipülasyon aynı porttayken gerekli |
| Indirizzo rigctld (rigctld adresi) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Hamlib klasörü) | boş | boş = program klasöründe ve standart yollarda libhamlib |
| DATA significa (DATA'nın anlamı) | yarışmaya göre | telsizin DATA modunun ne anlama geldiği: yarışmaya göre, RTTY veya SSB (bölüm 10) |
| Se il CAT cade (CAT kesilirse) | açık | frekans kırmızı, ilk QSO'da bandın onayı ve gözden geçirilecek olarak işaretlenen QSO'lar (bölüm 10) |

**Tasto Invio** (Enter tuşu) (bölüm 5)

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| Con Invio (Enter ile) | ESM | N1MM gibi ESM veya CT/QARTest tarzı |
| Scrittura libera (Serbest yazım) | kapalı | tüm QSO çağrı işareti alanında, herhangi bir sırada (bölüm 5) |
| Con Spazio (Boşluk ile) | kapalı | Boşluk zaten yazılı raporları (59, 599) atlar; Tab her zaman tüm alanlardan geçer |
| Run/S&P automatico (Otomatik Run/S&P) | açık | F1 RUN'a alır, VFO'yu CQ'dan uzağa çevirince S&P'ye geçilir; yalnızca HF'de |
| Cambio di stazione in S&P (S&P'de istasyon değiştirme) | açık | VFO çevrilince henüz çağrılmamış çağrı işareti alandan kaldırılır; yalnızca HF'de, CW ve RTTY'de 300 Hz, fonide 1 kHz'in ötesinde |
| Paese sconosciuto (Bilinmeyen ülke) | açık | cty.dat çağrı işaretini tanımıyorsa uyarır |
| Con e senza /P (/P'li ve /P'siz) | açık | istasyon /P, /QRP, /M, /A ile veya bunlar olmadan zaten logdaysa uyarır |
| Manca un pezzo (Eksik parça) | açık | RUN'da ESM ile, lokatörlü yarışmalarda Enter yalnızca eksik olanı sorar: LOC? veya NR? |
| Doppi in RUN (RUN'da tekrarlar) | açık | ESM ile Enter tekrarları da çalışır; kapalıyken «QSO B4» içeren tuşu gönderir (varsayılan F7) |
| Modo o banda non ammessi (İzin verilmeyen mod veya bant) | açık | kullanılan banda bakarak alanların altında uyarı; QSO yine de kaydedilir |
| Fine della gara (Yarışma sonu) | açık | son 15 dakikada geri sayım; sonrasında yapılan QSO'lar 0 puandır |
| QSO a metà in VHF (VHF'de yarım QSO) | açık | 50 MHz ve üstünde Alt+A onları «Da finire» (Tamamlanacak) listesine koyar |
| Operatori in gruppo (Grup operatörleri) | açık | IAC'de, alanların altındaki «Operatore» (Operatör) satırı ve yeniden çalışılacak istasyonlar (bölüm 12) |
| Locatore mai sentito (Hiç duyulmamış lokatör) | açık | önerilmiş ve onaylanmamış lokatörlü QSO'ları işaretler |
| Locatore e paese (Lokatör ve ülke) | açık | o karede o ülkeden bilinen istasyon yoksa uyarır; Ay üzerinden yapılan yarışmalarda uyarmaz |
| Nominativi in attesa in CW (CW'de bekleyen çağrı işaretleri) | kapalı | RUN'da, bekleyen bir çağrı işareti varken Enter QSO'yu kapatır ve sıradakini tek mesajda çağırır |
| QSO incompleto (Eksik QSO) | QSO'nun geçersiz olduğunu bildirir | Ctrl+Enter ile: sorar ya da kaydedip numarayı kullanır |

**Trasmissione** (Gönderim)

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (PTT → CW gecikmesi) | 50 | 0–1000; bant başına Bant tablosunda değiştirilir |
| Ritardo PTT → RTTY (ms) (PTT → RTTY gecikmesi) | 150 | 0–2000 |
| Coda del PTT (ms) (PTT kuyruğu) | 30 | 0–2000; bant başına Bant tablosunda değiştirilir |
| Trasmissione letta dalla radio (Gönderimin telsizden okunması) | açık | telsize, mikrofonun PTT'si veya pedalla da olsa gönderimde olup olmadığını sorar; telsiz sürekli gönderimde görünüyorsa kapatın |
| IC-9700: MAIN e SUB (IC-9700: MAIN ve SUB) | açık | log, numaralar ve rotor MAIN'de kalır (bölüm 10); kapalıyken telsizde seçilen alıcıyı izlerler |
| Tempo massimo di trasmissione (s) (En uzun gönderim süresi) | 120 | 0–3600; programın havada kalan mesajlarını ve PTT'sini durdurur. 0 = sınır yok, 15'in altı 15 sayılır (bölüm 10) |
| Porta PTT (DTR/RTS) (PTT portu) | boş | bölüm 10 |
| Manipolazione CW (CW manipülasyonu) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (CW / Winkeyer portu) | boş | boş = PTT başka bir portun DTR/RTS'sindeyse PTT portu (iki hatlı arayüz: DTR = CW, RTS = PTT), değilse CAT portu |
| Velocità CW (WPM) (CW hızı) | 28 | 10–60; sonra PgUp/PgDn ile değiştirilir |
| Peso del CW (CW ağırlığı) | 50 | 25–75 |
| Audio e PTT via TCI (TCI üzerinden ses ve PTT) | kapalı | SunSDR / ExpertSDR: sesli mesajlar, AFSK ve RTTY'de TUNE, TCI üzerinden, PTT dahil |
| Indirizzo TCI (host:porta) (TCI adresi, host:port) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE, saniye) | 5 | 1–60 |
| Numeri tagliati in CW (CW'de kısaltılmış sayılar) | solo 5NN | gönderilen seri numarasında «solo 5NN» (yalnızca 5NN), «5NN, 0 → T», «5NN, 0 → T, 9 → N» (örn. 001 → TT1) |
| Trasmissione RTTY (RTTY gönderimi) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (FSK portu) | boş | bölüm 8 |
| Tono mark (Hz) (Mark tonu) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Beacon'lar; varsayılan olarak açık), **Tabella per banda…** (Bant tablosu…; her bandın transverteri, amplifikatörü, PTT süreleri ve ön yükselteci) düğmesi, telsizin ara frekansında SDR ve SDR'nin transverteri: bölüm 10.

**Filtri della radio** (Telsizin filtreleri)

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| Filtro per ogni modo (Her mod için filtre) | açık | her mod değişiminde telsiz o modun filtresini alır |
| CW, stretto / largo (Hz) (CW, dar / geniş) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, dar / geniş) | 250 / 500 | 200–3000, tonların etrafında |
| SSB, stretto / largo (Hz) (SSB, dar / geniş) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (CW alımı)

| Kutu | Varsayılan | Ne yapar |
|---|---|---|
| Decodificatore CW (CW çözücü) | açık | ses girişinden CW metni |
| DeepCW | bulunduğu yerde açık | model veya ONNX Runtime yoksa gri (Windows 7 paketi) |
| Numeri abbreviati (Kısaltılmış sayılar) | açık | alınan seri numarasında N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Telsizin CW filtresi) | 500 | telsiz kendi genişliğini bildirmediğinde kullanılan genişlik: çözücü orada arar ve şelale onu gösterir |
| Pitch CW (Hz) | 600 | telsizde ayarlı alım CW tonu |
| Nominativo dal decodificatore (Çözücüden çağrı işareti) | açık | S&P'de tanınan çağrı işareti boş alana kendiliğinden gider; RUN'da yalnızca önerilir |
| Decodifica guidata da MASTER.SCP e call history (MASTER.SCP ve call history ile yönlendirilen çözme) | açık | çözücünün ve skimmer'ların (CW ve RTTY) çağrı işaretleri MASTER.SCP, call history, log ve band map ile karşılaştırılır; belirsizler «?» ile, alınan metin asla yeniden yazılmaz |
| Skimmer audio (banda passante del ricevitore) (Ses skimmer'ı, alıcının geçiş bandı) | açık | telsiz filtresi içindeki tüm CW'leri birlikte çözer ve band map'e koyar (SKM) |
| Canali dello skimmer audio (Ses skimmer'ı kanalları) | 8 | birlikte çözülen sinyaller (1–16) |
| SNR minimo dello skimmer audio (dB) (Ses skimmer'ı en düşük SNR) | 10 | 4–30; daha düşük = daha çok zayıf sinyal ama daha çok hata |

**Audio** (Ses): **Ingresso (dalla radio)** (Giriş, telsizden) ve **Uscita (verso la radio)** (Çıkış, telsize), varsayılan olarak varsayılan ses kartları. Ardından **SSB'de gürültü azaltma** (RNNoise, varsayılan olarak kapalı), **Uscita per l'ascolto** (Dinleme çıkışı: **bilgisayarın** kulaklığı veya hoparlörleri; temizlenmiş ses yalnızca orada duyulur, telsizden değil; yeniden dinleme için seçilmesi gerekir), **Miscela** (Karışım, %70) ve **Riserva audio** (Ses tamponu, 30 ms), **Riascolto degli ultimi 30 secondi** (Son 30 saniyeyi yeniden dinleme, varsayılan olarak kapalı) ve **Registratore dei QSO** (QSO kaydedici): bölüm 9.

**Schermo** (Ekran): eski ekran sürücüleriyle siyah pencere, titreme veya donmalar için **Disegno software** (Yazılımla çizim); bir sonraki açılıştan itibaren geçerlidir.

**Amplificatore** (Amplifikatör): Modello (Model), Porta COM dell'ampli (Amplifikatör COM portu), Velocità (Hız; 0 = modelin standardı), Indirizzo IP (IP adresi; ağdaki amplifikatör; boş = COM portu), Porta di rete (Ağ portu; 0 = standart), Banda automatica (Otomatik bant; varsayılan açık), Pannello SPE Expert (SPE Expert paneli; varsayılan açık).

**SO2R (dispositivo OTRSP)** (SO2R, OTRSP cihazı): Dispositivo (Cihaz; varsayılan yok), Porta COM del dispositivo (Cihazın COM portu), Velocità (Hız; 9600), Cuffie (Kulaklık; varsayılan yalnızca odaktaki telsiz), Banda al dispositivo (Cihaza bant; kapalı) ve **Prova manuale…** (Elle deneme…) düğmesi. Ayrıntılar bölüm 10'da, «SO2R: OTRSP cihazı».

**Anten rotorları**: Seçenekler sekmesi (otomatik döndürme, huzme dışında uyarısı, kırmızı yasak sektörler) ve dört Rotor sekmesi olan ayrı pencere (**Ayarlar › Anten rotorları…**) (bölüm 10).

### Rete (Ağ)

| Bölüm | Kutular |
|---|---|
| Cluster / RBN / skimmer | Cluster (liste veya kendi adresiniz), Indirizzo tuo n. 1 e n. 2 (Kendi adresiniz no. 1 ve no. 2), Connetti all'avvio (Açılışta bağlan) |
| Band map | sıra, renk ve mesafeleriyle boş alanlar; Tieni gli spot scritti da persone (Kişilerin yazdığı spotları tut; 30 dakika) ve Tieni gli spot automatici (Otomatik spotları tut; 30 dakika), 5 ile 240 arası; 50 MHz ve üstünde CQ'nun zayıf bir sesten (3000 Hz) ve çok güçlü bir sesten (10000 Hz) mesafesi; Frequenza di chiamata (Çağrı frekansı; uyarı, açık); Distanza per «Nascondi oltre… km» («Uzaktakileri gizle… km» mesafesi; 800) (bölüm 11) |
| Altri programmi (Diğer programlar) | Messaggi UDP come N1MM, Destinazione e RadioInfo subito oltre (Hz) (N1MM gibi UDP mesajları, Hedef ve şu değerin üstünde hemen RadioInfo, Hz); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Başka bir PC'den; kapalı), Porta UDP (UDP portu), Indirizzo multicast (Multicast adresi) |
| Punteggio online (Çevrimiçi skor) | Questo contest (Bu yarışma), Tutti i contest (Tüm yarışmalar), Ogni (minuti) (Her, dakika), Nominativo ve Password COSB (COSB çağrı işareti ve parolası) ile contestonlinescore.com, contestscope.com, Utente ve Password (Kullanıcı ve Parola) ile contest.run, Utente ve Password ile Altri server (Diğer sunucular), Ultimo invio (Son gönderim) ve Invia ora (Şimdi gönder) |
| Aggiornamento automatico (Otomatik güncelleme) | Cerca da solo le versioni nuove (Yeni sürümleri kendiliğinden ara); Versione nuova (Yeni sürüm; indir ve programı kapattığımda kur); Questa installazione (Bu kurulum): tür, son denetim ve varsa elle verilecek komut (bölüm 2) |
| Backup (Yedekleme) | Cartella di copia (Kopya klasörü); Senza cartella (Klasör yoksa; yeni yarışma açtığımda öner); Log di una versione più nuova (Daha yeni sürümün logu; uyarı, açık) |
| Club Log | Invia i QSO (QSO'ları gönder), Anche nei contest (Yarışmalarda da), E-mail, Password (Parola), Nominativo del log (Logun çağrı işareti), Chiave API (API anahtarı) |
| QRZ.com | Cerca i nominativi (Çağrı işaretlerini ara), Utente (Kullanıcı), Password (Parola), Invia i QSO al logbook (QSO'ları logbook'a gönder), Anche nei contest (Yarışmalarda da), Chiave API del logbook (Logbook API anahtarı) |
| QLog | Invia i QSO a QLog (QSO'ları QLog'a gönder), Metodo (Yöntem: Database veya UDP), File qlog.db (qlog.db dosyası) ve Sfoglia (Gözat), Copia di sicurezza (Yedek kopya), Schemi più recenti (Daha yeni şemalar), Indirizzo UDP di QLog (QLog UDP adresi), Prova (Dene) |
| Multi-operatore (Çoklu operatör) | Collega più postazioni (Birden fazla istasyonu bağla), Questa postazione (Bu istasyon), Nome (Ad), Indirizzo della principale (Ana istasyonun adresi), Porta TCP (TCP portu), Parola segreta (Gizli sözcük), PC di fiducia (Güvenilen PC'ler), Regole di trasmissione (Gönderim kuralları), Trasmettitore (Verici); Rete caduta (Ağ kesildi; üstteki şerit, açık); TX VIETATO (TX YASAK; logun üstündeki kırmızı kutu, açık); CQ automatico e QSO degli altri (Otomatik CQ ve başkalarının QSO'su; açık) |

Anlamları 11, 12 ve 13. bölümlerdedir.

### Macro e messaggi vocali (Makrolar ve sesli mesajlar)

**Macro CW** (CW makroları) ve **Macro RTTY** (RTTY makroları; her biri 12 satır; RTTY bölümünde ayrıca **A capo automatico**, Otomatik satır başı) ve **Fonia (SSB)** (Fonik) bölümleri, her biri **S&P'de** de (isteğe bağlı: boş = RUN ile aynı mesaj): 6. ve 9. bölümler. Bir F düğmesine sağ tıklayınca yalnızca tek bir mesaj değiştirilir.

### Kısaca menüler

| Menü | Seçenekler |
|---|---|
| File (Dosya) | Yeni yarışma, Log aç, İstasyon logu, Log klasörünü aç; **Esporta** (Dışa aktar: Cabrillo, ADIF, EDI, CSV, QSL etiketleri, özet); **Importa** (İçe aktar: Cabrillo, ADIF veya EDI logu, N1MM tanımı, N1MM makroları); QSO'ları LoTW ve QRZ'ye gönder; Bu yarışmayı istasyon loguna kopyala; Tüm logu Club Log'a gönder; Tüm logu QLog'a gönder; EDI loglarını göndermeye hazırla; Cabrillo'yu göndermeye hazırla; Hangi kategori?; Kural denetimi; Çıkış (Alt+E); İstatistikler ve log doğrulama |
| Modifica (Düzen) | Loga yapılan son değişikliği geri al (Ctrl+Shift+Z); Seçili veya son QSO'yu değiştir (Ctrl+Shift+S); Seçili QSO'yu sil (Del); Seçili QSO'yu sayma / yeniden say (X-QSO); Silmeden önce sor evet/hayır; Yazılı çağrı işaretini beklemeye al (Alt+A); Devam eden QSO için not (Alt+N); Alınan raporu değiştir (Alt+V); Gönderilen raporu değiştir (Alt+Shift+V) |
| Visualizza (Görünüm) | Banda ve moda göre çarpanlar (Ctrl+M); Etkinlik saatleri ve molalar (Ctrl+O); Rate gidişatı (Ctrl+R); Ağdaki istasyonlar ve mesajlar (Alt+J); İstasyonlara mesaj yaz (Alt+G); Skor (Alt+S); Band map göster/gizle (Ctrl+A); Panadapter (SDRplay / IC-7610); Üstte log, altta spektrum; VHF modülünü aç; SSB'de gürültü azaltma (Ctrl+Shift+N); Telsiz filtresi dar / geniş (Ctrl+Shift+F); VHF yarışmalarında harita evet/hayır; Log satırları (tümü, son 5, 10, 15, 20); Panel yerleşimi; Yazı tipleri ve boyut; **Tema** (NBMODES'in altı teması ile Arancione, Verde ve Rosso); Bant açılımları (spotlardan); Nerede duyuluyorum (RBN) |
| Impostazioni (Ayarlar) | İstasyon; Bu yarışmanın verileri ve kategorisi; Operatörler, her biri kendi çağrı işaretiyle; İlk açılışta adım adım ayar denetimi evet/hayır; Güncellemeden sonra yeni seçenekler evet/hayır; Bu istasyonun bantları; Bu istasyonun kullanmadığı bantları gizle evet/hayır; VHF yarışmalarında VHF modülü kendiliğinden evet/hayır; Telsiz, keyer ve ses; Anten rotorları; Ağ; Makrolar ve sesli mesajlar (`voce` klasörü düğmesiyle); **Banche dati** (Veritabanları: cty.dat ve MASTER.SCP indir, `dati` klasörünü aç, IOTA listesi: indirme sayfası ve klasör, veritabanlarını yeniden yükle) |
| Aiuto (Yardım) | Kullanım kılavuzu (Maiusc+F1; metinde arama Ctrl+F, sonraki sonuç F3), PDF kılavuz, Kısayol tuşları (Alt+H); Adım adım ayar denetimi; Bu sürümün yeni seçenekleri; Bu istasyonun bantları; Değişen kurallar, Kuralları şimdi denetle; Program güncellemeleri (Şimdi denetle, Şimdi kur, Önceki sürüme dön, otomatik denetim, kapanışta kurulum, deneme sürümleri); tanılama dosyası; Bilgi ve teşekkürler; Ayrıntılı kayıt |

## 16. Kısayol tuşları

| Tuş | Ne yapar |
|---|---|
| Enter | ESM veya CT tarzı kayıt (bölüm 5); loga tıkladıktan sonra çağrı işareti alanına döner |
| Ctrl+Enter | bir alan kontrolden geçmese bile kaydeder; değişim eksikse sorar (bölüm 5) |
| Boşluk, Tab | raporlar dahil sonraki alan; serbest yazımda, çağrı işareti alanında Boşluk parçaları ayırır |
| Shift+Tab | önceki alan |
| Alt+V / Alt+Shift+V | ikinci rakam zaten seçili olarak alınan / gönderilen rapora gider |
| Ins | onun çağrı işareti + değişim (fonide F5 + F2); alan boşken son QSO'nun değişimini yineler |
| + (sayısal tuş takımındaki de) | CT tarzı: F3 (TU) ve kaydet |
| F1–F12 | CW/RTTY makroları veya sesli mesajlar |
| Esc | odak nerede olursa olsun gönderimi durdurur (TUNE ve sesli mesaj kuyruğu da) |
| Ctrl+F1 / Ctrl+F2 | yarışmanın modları arasında sonraki / önceki mod (QARTest gibi) |
| Alt+F1 / Alt+F2 | yarışmanın ve bu istasyonun bantları arasında sonraki / önceki bant |
| Alt+F9 / Alt+F10 | CW hızı −2 / +2 WPM |
| Ctrl+T | tune (yalnızca CW'de) |
| Ctrl+Home / Ctrl+End | logun ilk / son QSO'su |
| Alt+E | programdan çıkar; yarışma sırasında, gönderimde veya yarım yazılmış bir QSO varken önce sorar (**Chiudi** (Kapat) C, **Resta** (Kal) R) |
| Ctrl+A | bandmap / cluster'ı gösterir veya gizler |
| Ctrl+O | etkinlik saatleri ve molalar (bölüm 5) |
| Ctrl+B / Ctrl+Shift+B | bandın rotorlarını istasyona çevirir / tüm rotorları durdurur |
| Ctrl+Shift+F | CW, RTTY ve SSB'de telsiz filtresi dar / geniş (bölüm 10) |
| Ctrl+Shift+N | SSB'de gürültü azaltma (RNNoise) açık / kapalı; yalnızca bilgisayara bağlı kulaklıktan duyulur (bölüm 9) |
| Alt+F3 | alandaki çağrı işareti için cluster'a spot; alan boşken, 10 dakikadan yeniyse son QSO için kendi frekansıyla |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: kendi çağrı işaretiniz mevcut frekansta (programın yasak olduğunu bildiği yerde onay ister; diğer yarışmalarda siz kontrol edin) |
| Alt+T | cluster'a komut |
| Alt+N | devam eden QSO için not (logda kalır) |
| Ctrl+Shift+S | seçili QSO'yu veya sonuncuyu düzenler (gönderilen sıra numarası) |
| Alt+R / Alt+S / Alt+Z / Alt+M | Punti (Puanlar) panelini öne getirir (rate, özet, bölgeler, çarpanlar) |
| Ctrl+R | «Andamento del rate» (Rate gidişatı) penceresi (saat başına QSO, en iyi 60/10 dakika, tahmin, hedef) |
| Ctrl+M | banda ve moda göre çarpanlar penceresi |
| Alt+W | giriş satırını temizler |
| Alt+U | RUN / S&P |
| Ctrl+Q | CQ'nun frekansına ve moduna, RUN'a döner |
| Alt+A | RUN'da yazılı çağrı işaretini beklemeye alır ve alanı boşaltır; 50 MHz ve üstünde, ona zaten yanıt verdiyseniz tamamlanacak QSO'ların arasına koyar |
| Alt+D | grup hâlinde IAC'de, **Copia dal log precedente** (Önceki logdan kopyala) açıkken: yeniden çalışılacak ilk istasyon alanlara gider (bölüm 12) |
| Alt+O / Alt+P / Alt+X | ekranda VHF modülünün bir uyarısı varken, ilk satırda: Git, Yanıtla, Saati değiştir, Yeniden dene veya Sohbete yaz / 5 dakika bekle (yalnızca sked) / kapat |
| Alt+Y / Alt+Shift+Y | alınan son 30 saniyeyi yeniden dinletir / bir dosyaya kaydeder (bölüm 9) |
| Alt+J, Alt+I | çoklu operatör: ağdaki istasyonlar ve mesajlar, açar ve kapatır (bölüm 12) |
| Alt+G | çoklu operatör: tüm istasyonlara veya yalnızca birine mesaj yazar |
| Ctrl+Shift+Z | logdaki son değişikliği geri alır |
| Ctrl+Z | QTC oturumu (WAE yarışmaları): alım, sonra gönderim, sonra kapalı |
| Alt+Q | WAE'nin QTC penceresi: alım ya da Avrupa dışından seri gönderimi |
| Shift+Alt+Q | CW veya RTTY'de «QTC?» sorar |
| Ctrl+K, Alt+K | CW'de CW klavyesi; RTTY'de serbest metin paneli |
| Ctrl+↑ / Ctrl+↓ | tekrar olmayan, belirsiz olmayan ve filtrelerce gizlenmeyen önceki / sonraki spot (S&P'ye geçer; yayın sırasında değil) |
| PgUp / PgDn | CW hızı ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor istasyona doğru |
| Alt+Shift+L | rotor, uzun yol |
| Del (logda) | onaydan sonra seçili QSO'yu siler |
| Alt+H | kısayol tuşları penceresi (ayrıca **Aiuto › Tasti rapidi**, Yardım › Kısayol tuşları) |

**Comandi nel campo nominativo** (Çağrı işareti alanındaki komutlar) (QARTest'teki gibi: yazılır ve Enter ile onaylanır):

| Komut | Etki |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | modu değiştirir |
| BM | bandmap'i gösterir veya gizler (= Ctrl+A) |
| RPT / NORPT | otomatik CQ açık / kapalı: RPT açıkken, RUN'da F1 (veya alan boşken Enter) CQ'yu başlatır; CQ mesajın bitiminden 3 s duraklamadan sonra kendiliğinden tekrarlanır; bir çağrı işareti yazılınca, frekansı değiştirirseniz, Esc ile, başka bir makroyla, S&P'ye geçince, mesaj başlamazsa veya NORPT ile durur |
| RPTn | RPT gibi, n saniyelik duraklamayla (ör. RPT5); bu değer ayar olarak kalır |
| CWABBREV veya CWA | CW sıra numarasında kısaltılmış rakamlar, her komut bir sonraki adıma geçer: hiçbiri → 0 = T → 0 = T ve 9 = N |
| NOCWABBREV veya NOCWA | rakamlarla CW sıra numarası (599, 5NN olarak kalır) |
| LEADINGZERO veya LZ / NOLEADINGZERO veya NOLZ | başında sıfırlı veya sıfırsız CW sıra numarası (001 / 1) |
| IMPORTCAB | bir Cabrillo, ADIF veya EDI logu içe aktarır |
| RUN / MULT | bu PC RUN (TX1) veya MULT (TX2); tek PC ile, kategoride iki sinyal varsa sonraki QSO'lar için geçerlidir |
| OPON | geçerli operatörü değiştirir (WSJT-X'inkiler dahil QSO'lara yazılır); başka bir log açılınca istasyonunkine dönülür. IAC'de, kendi çağrı işaretini getiren grup operatörünü seçer |
| CLEARLOG | onay için CANCELLA yazdıktan sonra logdaki tüm QSO'ları ve QTC'leri siler. Önce logun yanına bir kopyasını alır (son 5'i kalır): kopya yapılamazsa hiçbir şey silmez. Çoklu operatörde yalnızca ana istasyondan |
| SAVELOGX | logun X sürücüsünün köküne kopyası (yalnızca Windows), ör. SAVELOGE; yapılamazsa bunu söyler |
| bir sayı | QSY: kHz cinsinden frekans (veya yalnızca mevcut bant içindeki kHz) |

| Fare | Nerede | Ne yapar |
|---|---|---|
| tıklama / sağ tıklama | mod düğmesi | sonraki mod (HF'de RTTY de) / tüm modlar |
| sağ tıklama | F düğmesi | kullanılan seride (RUN veya S&P) o tuşun makrosunu açar |
| tıklama | şeritteki bant | o banda QSY |
| tıklama / Ctrl+tıklama | amplifikatör durumu | OPER/STBY / alarmları sıfırlama |
| sağ tıklama | amplifikatör durumu (SPE Expert) | Expert'in paneli |
| çift tıklama | log satırı | QSO'yu değiştirir |
| tıklama / sağ tıklama | «Da finire» (Tamamlanacak) QSO'lar arasındaki istasyon | frekansı, modu ve alanları geri getirir / anteni döndürür veya onu kaldırır |
| tıklama / sağ tıklama | alt çubuktaki «↺ 30 s» | son 30 saniyeyi yeniden dinletir / bir dosyaya kaydeder |
| tıklama | Check partial içindeki çağrı işareti | çağrı işareti alanına |
| tıklama | spot | QSY, spotun modu, çağrı işareti, S&P; bir «UP 2» spotuna ikinci tıklama split'i açar |
| tıklama | band map'teki «CQ» işareti | Ctrl+Q gibi CQ'ya döner |
| tıklama / Shift+tıklama / sağ tıklama | Testo ricevuto (Alınan metin) | çağrı işareti / değişim / harfler ↔ rakamlar |
| Ctrl+tıklama | Testo ricevuto (Alınan metin) içindeki çağrı işareti (CW ve RTTY) | beklemeye (bölüm 5) |
| sağ tıklama | CW'de alınan metin veya RTTY'de sözcüklerden uzak bir yer | «Metni sil» menüsü |
| sağ tıklama | band map | fare altındaki spotu, bandın spotlarını veya hepsini kaldırır; «… è di…» (… hangi ülkeden…) |
| sağ tıklama | log satırı | QSO'yu düzenler |
| Ctrl+sağ tıklama | log satırı | o QSO'nun menüsü: düzenleme, sayma, silme, «… è di…» (… hangi ülkeden…), yeniden dinleme; ve görünen satırlar |
| sağ tıklama | logun boş kısmı | görünen satırlar; seçili QSO için: düzenleme, sayma, silme, «… è di…» (… hangi ülkeden…), yeniden dinleme |
| − ve + üzerine tıklama, tekerlek | TUNE yanındaki CW hızı | ±1 WPM |
| tıklama, tekerlek | şelaleler | 7. ve 8. bölümler |

## 17. Kurallar: aylık kontrol ve dahil yarışmalar

### Dahil yarışmalar

Tanımlar `data/contests/` içinde 435 JSON dosyasıdır; Cabrillo kodu, modlar ve kuralların durumuyla birlikte tam liste `docs/CONTEST.md` içindedir. Her tanım resmi kurallardan gelir; «da verificare» (doğrulanacak; elli kadar) olarak işaretlenenler yarışmadan önce kurallarla karşılaştırılmalıdır. İzin verilen değer listeleri (iller, eyaletler, bölümler, kontluklar…) `data/lists/` içindedir; aynı klasöre N1MM'nin `.sec` ve QARTest'in `.mlt` dosyaları eklenebilir.

### Aylık kontrol

Ayda bir, açılıştan iki dakika sonra ve rahatsız etmeden, program kuralların resmi sayfalarını indirir (301 yarışmanın adresi vardır) ve önceki seferle karşılaştırır. İlk kontrol yalnızca başlangıç durumunu kaydeder.

- **Aiuto › Controlla adesso i regolamenti** (Yardım › Kuralları şimdi kontrol et): hemen kontrol (birkaç dakika).
- **Aiuto › Regolamenti cambiati…** (Yardım › Değişen kurallar…): son kontrolün tarihi ve sayfası değişen yarışmalar; bir satıra tıklama resmi sayfayı açar. Kuralları yeniden kontrol edin ve gerekirse puanları ve çarpanları da.

Değişen kurallar varsa alt çubuktaki bir mesaj bunu söyler.

## 18. Sorunlar ve tanılama dosyaları

### Hatalar

Beklenmeyen bir hata programı kapatmaz: gönderim durur, nedeniyle birlikte **Errore imprevisto** (Beklenmeyen hata) uyarısı görünür ve çalışmaya devam edilir.

Hatalar profilin `diagnosi` klasöründeki `errori.log` dosyasına yazılır (**Aiuto › Apri cartella della diagnosi**, Yardım › Tanılama klasörünü aç). 2 MB'ı aşınca dosya `errori.log.1` olur ve yenisi açılır.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Yardım › Tanılama dosyası oluştur, geliştiriciye gönderilmek üzere…) seçtiğiniz yere şunları içeren bir zip kaydeder:

- `sistema.txt`: sürüm, sistem, işlemciler, AVX2, ses, DeepRTTY, DeepCW, yarışma, QSO'lar, veritabanları, telsiz;
- `errori.log` (ve `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: parolalar, anahtarlar, e-postalar, kullanıcılar ve adresler olmadan ayarlar.

Hiçbir şey kendiliğinden gönderilmez: zip'i isterseniz siz gönderirsiniz.

### Ayrıntılı kayıt

**Aiuto › Registro dettagliato › Acceso** (Yardım › Ayrıntılı kayıt › Açık), programın ne yaptığını zamanlar ve hatalarla `dettaglio.log` dosyasına (`diagnosi` klasörü) yazar. Başlangıçta kapalıdır: açın, sorunu tekrarlayın ve tanılama dosyasını oluşturun. Aynı menüde konuları (telsiz, ses, ağ, panadaptör, yarışma) seçer ve kaydı silersiniz.

**Tüm spotlar ve band map** konusu cluster'ın her satırını, atılan spotları nedeniyle, taşınan istasyonları, SSB? işaretlerini ve tıklamaları yazar. Çok satır oluşur: gerekmiyorsa kapatın.

Saatler UTC'dir; birbirine yakın aynı satırlar sayılır. En çok 5 MB'lık 4 dosya kalır. Parolalar, anahtarlar ve e-postalar çıkarılır, lokatör 6 karaktere kısaltılır; çağrı işaretleri ve gönderilen mesajlar kalır.

Program açılmıyorsa `--verboso` ile başlatın: yalnızca o seferlik, ilk andan itibaren her şeyi kaydeder. VHF modülü `dettaglio-vhf.log` dosyasına yazar.

### Sık karşılaşılan sorunlar

| Sorun | Ne yapılmalı |
|---|---|
| «il PTT non è pronto» (PTT hazır değil) | PTT portu yok veya telsiz yanıt vermiyor: kabloyu ve Impostazioni › Radio (Ayarlar › Telsiz) içindeki **PTT** ayarını denetleyin. Program bir sonraki mesajda yeniden dener |
| «Hamlib non trovata» (Hamlib bulunamadı) | Windows: Hamlib pakettedir; Linux: `libhamlib4` kurun; macOS: Homebrew'dan Hamlib; ya da **Cartella di Hamlib** (Hamlib klasörü) yazın |
| «La porta del CAT è aperta da Hamlib» (CAT portu Hamlib tarafından açık) | aynı portta DTR/RTS kullanmak için **Porta condivisa (ponte interno)** (Paylaşılan port, dahili köprü) seçeneğini açın |
| «CAT perso» (CAT kesildi), frekans kırmızı | telsiz yanıt vermiyor: kabloyu, beslemeyi ve portu denetleyin. Log sürer; ilk QSO'da bandı onaylayın (bölüm 10) |
| «PTT non rilasciato: controlla la radio» (PTT bırakılmadı: telsizi denetleyin) | telsizin hâlâ gönderimde olup olmadığına bakın ve gerekirse kapatın; Esc yeniden dener. Çoğu zaman USB kablosundaki radyo frekansıdır (bölüm 10) |
| Linux'ta seri port açılmıyor | kullanıcıyı `dialout` grubuna ekleyin |
| FSK'de RTTY gönderim yapmıyor | FSK portunu ve hattını kontrol edin veya AFSK seçin |
| «WSJT-X non collegato» (WSJT-X bağlı değil) | 2237 portu başka bir program tarafından kullanılıyor: 224.0.0.1 multicast adresini kullanın |
| CW çözücü kullanılamıyor | ses girişi meşgul olabilir: program 5 kez yeniden dener; ses **Ingresso** (Giriş) ayarını kontrol edin |
| siyah pencere, titreme, donmalar | Radio, keyer e audio içinde **Disegno software** (Yazılımla çizim); veya `--render=software` ile başlatın (OpenGL için `--render=wgl`) |
| C çözücüsüyle PC yavaş | hafif mod, AVX2 olmayan 1–2 işlemcili PC'lerde kendiliğinden başlar; `YA_DEEPRTTY=low` değişkeni onu zorlar, `full` kaldırır |
| «Nessuna banca dati» (Veritabanı yok) | Master.dta, MASTER.SCP veya call history dosyasını `dati` klasörüne kopyalayın ya da MASTER.SCP'yi menüden indirin |
| «Cluster non collegato» (Cluster bağlı değil) | bir düğüm seçin ve **Connetti all'avvio** (Açılışta bağlan) seçeneğini açın; Stazione içinde çağrı işareti gerekir |

### Telsiz olmadan denemeler

Bir WAV dosyasının yolunu içeren `YA_RTTY_WAV` ve `YA_CW_WAV` ortam değişkenleri, gerçek zamanlı ve tekrarlı olarak telsizin sesi yerine geçer: RTTY ve CW çözücülerini telsiz olmadan denemeye yarar.

## 19. Lisans ve katkılar

YA-CONTEST özgür yazılımdır: GNU General Public License v3.0 veya sonrası (`LICENSE` dosyası). Hiçbir garanti yoktur. Yazar: IC8TEM.

| Bölüm | Katkılar |
|---|---|
| RTTY motoru | OK2ZAW'ın IonoTTY'si (GPL-3) |
| C çözücüsü | e04'ün DeepRTTY'si, IonoSpotter'daki gibi çalıştırılır |
| CW çözücü ve şelale | IZ0JNY'nin CWKey'i (GPL-3), IC8TEM ile ortak geliştirme; renk paleti IC8TEM'in IP-TRX-CTRL'sinden |
| DeepCW | e04'ün ağı (deepcw-engine, MIT), IZ0JNY'nin C# aktarımı, ONNX Runtime ile (MIT, Microsoft) |
| CAT ve rotorlar | Hamlib (LGPL-2.1) |
| Rotorlar ve CALL3 | IC8TEM'in YA-ROT'undan fikirler ve sürücüler |
| Ağ üzerinden Icom | wfview'den aktarım (GPL-3), o da kappanhang'a dayanır (HA2NON, ES1AKOS, W6EL) |
| Kenwood ve Yaesu skopu | Kenwood komut kılavuzları; biçimler (yalnızca veriler) wfview ile N0RC'nin n1mm-scope-bridge'inden (GPL-3), MM5AGM'nin Yaesu_ACC_Spectrum'undan (GPL-3), G4IVV'nin open890 ve ts890-n1mm-spectrum'undan (MIT) |
| IP-TRX-CTRL uzak istasyon | protokol, şifreleme, eşleştirme, codec ve Icom skopu IC8TEM'in IP-TRX-CTRL'sinden alındı (AGPL-3.0, yazarı tarafından YA-CONTEST'te GPL-3.0 altında yeniden kullanıldı) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), Xiph.Org ve diğerlerinin libopus'undan |
| Italab | IC8TEM'in PC Controller 1K'sinden |
| Teşekkürler | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Ses | miniaudio |
| SSB'de gürültü azaltma | Jean-Marc Valin, Xiph.Org ve Mozilla'nın RNNoise 0.1.1'i (BSD-3-Clause, `RNNOISE-BSD.txt` dosyası) |
| Ülkeler | AD1C'nin cty.dat'ı (country-files.com) |
| CQ ve ITU zonları | HB9HIL/hamradio-zones-geojson (MIT) |
| İstatistik haritası | Natural Earth kıyıları ve sınırları (kamu malı); harita stili ve call area IC8TEM'in YA-PROP'undan (GPL-3), alanlar Tim Makins EI8IC'nin sitesinden çıkarılmıştır |
| QLog'a gönderim | veritabanı ve UDP mesaj biçimi OK1MLG'nin QLog kodundan çıkarıldı (GPL-3) |
| Arayüz | Avalonia (MIT); Inter ve Roboto Mono yazı tipleri (SIL Open Font License) |
| RTTY fikirleri | MMTTY (AFC, ATC, şelale), G3YYD'nin 2Tone'u (raised cosine, tek ton mute, Repeat Match) |
| Sesli mesajlar | WavPTT gibi |
| VHF modülü | NBMODES-IC8TEM'den ON4KST sohbeti ve aircraft scatter (GPL-3, IC8TEM); DO5AMF'nin KST4Contest'inden ON4KST protokol biçimi (GPL-3); DL2ALF'nin AirScout UDP biçimi; sohbetteki addan bantlar, fikir ve örnekler DL2ALF ve DL8AAU'nun wtKST'sinden (GPL-3); Copernicus DEM arazi verisi (DLR, Airbus, AB/ESA) |
| İlham | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Yarışma kuralları | organizatörlerin resmi kurallarından |

**Aiuto › Informazioni e crediti** (Yardım › Bilgi ve katkılar) program içinde sürümü ve katkıları gösterir.

## 20. VHF modülü: ON4KST sohbeti ve aircraft scatter

VHF modülü ikinci bir programdır, **YA-CONTEST-VHF**; VHF/UHF yarışmalarında ikinci bir ekran için tasarlanmıştır. YA-CONTEST ile birlikte kurulur (Başlat menüsünde: «YA-CONTEST VHF») ama yalnızca YA-CONTEST zaten çalışıyorsa açılır: aksi halde bir uyarı verip kapanır. Aynı anda yalnızca bir tane açılır: yeniden açmak isterseniz bir uyarı zaten açık olduğunu söyler. Böylece ana program hafif kalır. Bu istasyonun bantlarından birini kullanan VHF yarışmalarında klavyeyi almadan kendiliğinden açılır ve programla birlikte kapanır. HF bantları da olan yarışmalarda yalnızca telsiz 50 MHz ve üstündeki o bantlardan birine geçince açılır. Siz kapatırsanız yarışmayı değiştirene kadar geri gelmez. **Visualizza › Apri il modulo VHF** (Görünüm › VHF modülünü aç) ile de açılır; **Impostazioni › Modulo VHF da solo nei contest VHF** (Ayarlar › VHF yarışmalarında VHF modülü kendiliğinden) ile kapatılır.

> ℹ Not: İki program arasındaki bağlantı yereldir (127.0.0.1, port 12071). **Impostazioni › Rete… › Collegamento modulo VHF** (Ayarlar › Ağ… › VHF modülü bağlantısı) içinden açılır (varsayılan olarak açık).

### YA-CONTEST'ten neleri alır

- çağrı işaretinizi ve lokatörünüzü, yarışmayı ve bantlarını;
- logu: kiminle ve hangi bantlarda zaten görüştüğünüzü;
- telsizin bandını;
- alana yazmakta olduğunuz çağrı işaretini: sohbette varsa seçili istasyon olur.

Modülden seçili çağrı işaretini YA-CONTEST'e gönderebilir (**Metti nel campo** (Alana koy) veya kullanıcıya çift tıklama) ve rotoru ona çevirebilirsiniz (**Gira il rotore** (Rotoru çevir)); skedlerden ayrıca frekansı ve modu (aşağıda **Sked** bölümüne bakın). Lokatör önerilmiş olarak, onaylanmak üzere girer. Alanlarda tamamlanmış ama kaydedilmemiş bir QSO varsa ilk komut uyarır, ikincisi gider; gönderim sırasında komut yerine getirilmez.

### VHF modülünün sihirbazı

**Impostazioni…** (Ayarlar…) yanındaki **Procedura guidata** (Sihirbaz) modülü her seferinde bir sayfayla ayarlar: bağlantı, sohbet, uyarılar, uçaklar, anten, dinleme turu, arazi ve tropo, panadapter, isteğe bağlı işlevler. Yalnızca yarışmanın bantlarına ve bağlı cihazlara yarayan sayfaları gösterir; **Mostra tutto** (Tümünü göster) hepsini gösterir.

- **Avanti** (İleri) sayfayı onaylar ve kaydeder; **Salta** (Atla) olduğu gibi bırakır.
- **Finisci dopo** (Sonra bitir; veya Esc) çıkar ve onayladıklarınızı tutar; **Annulla** (İptal) her şeyi eski hâline getirir.
- **Prova la chat** (Sohbeti dene) ve **Prova le fonti** (Kaynakları dene) yalnızca tıklamayla başlar.
- İlk seferde üstteki bir satır onu önerir, yarışma sırasında asla: **Comincia** (Başla) onu açar, **Togli questa riga** (Bu satırı kaldır) satırı kalıcı olarak kaldırır.

### ON4KST sohbeti

on4kst.org üzerinde bir hesap gerekir (çağrı işareti ve parola). Bunları **Procedura guidata** (Sihirbaz) içine veya modülün **Impostazioni…** (Ayarlar…) bölümüne yazın; parola şifrelenmeden gider, bu yüzden yalnızca sohbet için bir parola kullanın. Oda banda göre kendiliğinden seçilir (50/70 MHz, 144/432 MHz, mikrodalga…) ya da elle; durum çubuğunda her zaman yazılıdır. Bant değiştirirseniz ve başka bir oda gerekirse **Passa a …** (Geç: …) görünür: yalnızca ona basarsanız değişir.

- Solda mesajlar: turuncu olanlar size, sarı olanlar seçili istasyona ait, gri olanlar sizin.
- Sağda kullanıcılar; lokatör, km cinsinden IARU mesafesi, azimut, bir sonraki aircraft scatter penceresi (✈) ve zaten çalışılmış bantlarla. Mevcut bantta henüz çalışılacak olanlar **yeşil**, zaten çalışılmış olanlar **gri**; uzakta olanlar italik. **Nascondi già collegati** (Çalışılmışları gizle) onları listeden çıkarır. Birçok kişi bantları adına yazar («Ronny 2m-9cm», «23/13/6/3», «SWL»): modül bunları bir «+» işaretinden sonra gösterir, yalnızca başka bantlar bildirenleri de **açık mavi** gösterir. Listenin üstünde sıralamayı (çağrı işareti, azimut, mesafe), km olarak en büyük mesafeyi, **Nascondi assenti** (Uzakta olanları gizle) ve **Solo questa banda** (Yalnızca bu bant) seçeneklerini belirlersiniz; bant bildirmeyenler her zaman listede kalır.
- **Enter** mesajı gönderir; **Diretto a …** (Doğrudan: …) açıkken, yalnızca yanında yazılı istasyona giden bir «/cq NOMINATIVO …» olur. O çağrı işaretini bir istasyon seçerek siz değiştirirsiniz; siz yazarken, YA-CONTEST'te alana başka bir çağrı işareti koysanız bile kendiliğinden değişmez.
- **Hazır mesaj düğmeleri** (Şimdi sked, Çağırıyorum, Bekle, Teşekkürler…) metni satıra yazar: siz okuyup gönderirsiniz. **Impostazioni…** (Ayarlar…) içinde, her satıra bir tane, «etiket | metin» biçiminde, en fazla 12 olarak değiştirilirler; metinde `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` ve `{TIME+10}` geçerlidir. Boş liste = düğme yok.
- Yarışmada, mesajda QSO'nun bilgileri varsa (numara veya lokatörle birlikte rapor) bir uyarı bunu söyler, çünkü birçok yönetmelik bunların sohbette verilmesini yasaklar; göndermek için ikinci bir Enter gerekir.
- Eski mesajları okuyorsanız liste kaymaz: **↓ N nuovi** (↓ N yeni) en sona götürür.
- Biri size yazınca veya sohbet bağlantısı kopunca YA-CONTEST'te de sarı bir şerit görünür: **Rispondi** (Yanıtla; Alt+O) yanıtı hazırlar. Kutuda zaten başka bir istasyon için bir mesaj varsa orada kalır ve modül bunu söyler: onu gönderin veya silin, sonra yanıtlayın.

> ⚠ Dikkat: Modül sohbete asla kendiliğinden yazmaz: her mesaj sizden çıkar.

### Sked

Kullanıcıların altında **Sked** paneli vardır. Modül sizinle başka bir istasyon arasındaki mesajları (doğrudan ya da çağrı işaretinizi içeren genel mesajlar) okur ve frekans ve saat içeren sked önerilerini tanır, örneğin «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Sked kelimelerini (öneriler, onaylar, «QSO için teşekkürler», vazgeçmeler, «5 dakika sonra», «şimdi») İngilizce, İtalyanca, Almanca (İsviçre, Avusturya ve Lüksemburg Almancası da), Fransızca (Belçika Fransızcası da), Felemenkçe/Flamanca, Danca, İsveççe, Norveççe, İzlandaca, Fince, Estonca, Letonca, Litvanca, Lehçe, Çekçe, Slovakça, Slovence, Hırvatça, Sırpça, Boşnakça, Karadağca, Makedonca, Bulgarca, Rusça, Ukraynaca, Belarusça, Romence, Macarca, Arnavutça, Yunanca, Türkçe, İspanyolca, Katalanca, Galiçyaca, Baskça, Portekizce, Maltaca, İrlandaca, Galce, Gürcüce ve Ermenice (Latin harfleriyle ve aksansız yazılmış olanlar da) anlar. Her sked için: UTC saati, çağrı işareti, lokatör (mesajdan veya kullanıcı listesinden), frekans, bant, mod ve durum.

| Durum | Ne zaman |
|---|---|
| proposto (önerildi) | iki istasyondan biri frekans ve saat önerdi |
| confermato (onaylandı) | bir «ok», «cfm», «rr», «va bene»… geldi (önerinin aynı mesajında da) |
| fatto (yapıldı) | o istasyonla o bantta QSO YA-CONTEST'in logunda, ya da sohbette «tnx qso» geldi |
| scaduto (süresi doldu) | belirlenen saatten bu yana QSO olmadan 15 dakika geçti |
| iptal edildi | ikisinden biri sohbette vazgeçti |

- Üç dakika önce (**Impostazioni…** (Ayarlar…) içinde değiştirilir) ve tam saatinde, burada ve YA-CONTEST'te, siz yanıt verene kadar kalan sarı bir şerit görünür: **Vai** (Git; Alt+O), 2, 5 (Alt+P) veya 10 dakika **Aspetta** (Bekle) ya da ✕ (Alt+X). Sked satırı **turuncu**, saatinde iki dakika boyunca **mor** olur. **Suono** (Ses) ile sistemin uyarı sesi de duyulur.
- Onaylanmış sked'ler ve başkalarının önerileri uyarı verir, yanıtsız davetleriniz vermez: onlar sarı kalır ve saatinden 5 dakika sonra kaldırılır.
- İki sked arasında 5 dakikadan az varsa veya 5 dakika sonra QSO yoksa da bir uyarı görünür: **Sposta …** (Saati değiştir: …) ve **Riprova…** (Yeniden dene…) mesajı hazırlar, siz gönderirsiniz.
- **Vai** (Git; ya da satıra çift tıklama veya Enter): YA-CONTEST skedin frekansına gider (gerçek frekans: transverteri program halleder), modu, çağrı işaretini ve lokatörü alana koyar ve **Gira il rotore** (Rotoru çevir) etkin ve bir rotor yapılandırılmışsa anteni istasyona çevirir. Vai üzerinde **Maiusc+tıklama** (veya sağ tuş menüsündeki seçenek) uzun yoldan çevirir. Gönderim sırasında **Vai** (Git) hiçbir şey yapmaz ve uyarı kalır.
- **Nuovo…** (Yeni…), **Modifica…** (Değiştir…) ve **Elimina** (Sil; veya Canc tuşu), sözlü, telefonla ya da başka bir sohbette ayarlanan skedler içindir. Sağ tuşla durumu da değiştirebilirsiniz.
- Skedler oturum başına, profilin `sked` klasörüne kaydedilir: aynı logu yeniden açınca listeyi bulursunuz.

> ℹ Not: Tanıma temkinlidir: yarışma bantları içinde frekans içermeyen ya da bir saat veya sked kelimesi (sked, QRV, pse, try, ok…) içermeyen bir mesaj hiçbir şey oluşturmaz. Bir sked eksikse **Nuovo…** (Yeni…) ile ekleyin.

### Aircraft scatter

Bir istasyon seçildiğinde modül, önümüzdeki 15 dakika içinde her ikinizin de radyo ufkunun üzerinden, yolun yakınından (25 km koridor) geçecek uçakları arar. Her biri için başlangıcı, süreyi, uçuşu, uçuş seviyesini, yola olan mesafeyi ve sizden ve DX'ten görülen yükselme açısını gösterir. Şu an açık pencereler mor, 3 dakika içinde açılacaklar kırmızı. **Testo AS in chat** (Sohbete AS metni) 2 ile 15 dakika arasındaki en güçlü yansımanın saatiyle bir mesaj hazırlar; okuyup gönderirsiniz; **Da proporre** (Önerilecek) satırı hangi uçak olduğunu ve saatini söyler.

**Yansıma uyarısı.** Seçilen istasyona doğru en güçlü yansımadan bir dakika önce sessiz bir uyarı görünür: **Scrivi in chat…** (Sohbete yaz…; Alt+O) mesajı hazırlar. Anten ve telsiz hareket etmez. **Impostazioni…** (Ayarlar…) içinde, **Avvisi** (Uyarılar) bölümünden kapatılır.

**Zona forte**, uçağın iki istasyon arasındaki hatta kaç saniye çok yakın geçtiğini söyler; orada yansıma çok daha güçlüdür: 650 km'lik bir yolun ortasında 144 MHz'te her yanda yaklaşık 5 km, 432 MHz'te 1,7 km. Ayarlardan açılan **Riflessi laterali (beta)**, bir dağ doğrudan hattı kapattığında işe yarar: hattın dışında, iki istasyonun da gördüğü uçakları listeler. İkiniz de uçağa yönelmelisiniz, diğer istasyona değil; satıra tıklamak anteninizi çevirir. Kaybın biri iyimser biri temkinli iki tahmini vardır, çünkü ölçümler hâlâ eksiktir. Dağlar yalnızca Copernicus arazisiyle hesaba katılır; AirScout etkinken liste görünmez.

**Rain scatter ve FM.** Mikrodalgada sinyal yağmurdan sektiğinde SSB'deki ses çoğu zaman bulanık gelir: FM'de genellikle daha iyi anlaşılır. IARU 1. Bölge kuralları CW, SSB ve FM'e izin verir; başka yarışmalar FM'i bazı bantlarla sınırlar ve program yalnızca izin verilmediği yerde uyarır (Contest Romagna'da 10 GHz ve üstünde geçerlidir). Yansıyan bir sinyalin raporu «s» ile bitirilebilir, örneğin 59s; aurora üzerinden geliyorsa «a» ile.

Uçak kaynakları, bu sırayla denenir:

| Kaynak | Ne gerekir |
|---|---|
| VRS sunucusu (Virtual Radar Server) | adres, kullanıcı ve parola; **Importa il file .feed di AirScout** (AirScout .feed dosyasını içe aktar) bunları AirScout ile zaten kullandığınız dosyadan okur |
| airplanes.live | bir API anahtarı (planlar bugün ücretli) |
| adsb.fi | hiçbir şey: açık veri, yalnızca kişisel kullanım için |
| OpenSky | hesabınızın client_id ve client_secret bilgileri; istekler günlük kredi tüketir |

Kimlik bilgileri profilinizdeki `modulo-vhf.json` dosyasında, bu bilgisayarda kalır: ne loglara ne de tanı dosyalarına girer.

### AirScout

DL2ALF'nin AirScout'unu kullanıyorsanız, AirScout seçeneklerinde sunucusunu açın (UDP, port 9872): modül ondan seçili istasyona giden yolu ister ve en yakın uçakları «potansiyelleriyle» gösterir (100 = şimdi kullanışlı, 50 = olabilir). **Mostra in AirScout** (AirScout'ta göster) yolu onun haritasında açar. AirScout 30 saniye yanıt vermezse modül dahili hesaplamayı kullanır.

### Arazi (Copernicus)

AirScout olmadan modül, sizin ve DX'in uçağa olan, arazi üzerindeki optik görüşünü de Copernicus dijital modeliyle (GLO-90, yaklaşık 90 m; istek üzerine GLO-30) denetleyebilir. Karolar yalnızca **Scarica il terreno Copernicus** (Copernicus arazisini indir) açıksa ve yalnızca yol boyunca indirilir; profilin `dem` klasöründe kalır. Arazi bellekte en çok 300 MB yer kaplar. **Impostazioni…** (Ayarlar…) içindeki **Terreno sul disco** (Diskteki arazi) satırında ne kadar yer kapladığını okur ve **Svuota** (Boşalt) ile silersiniz (ilk tıklama onay ister); gereken bölgeler yeniden indirilir. Anteninizin yüksekliği **Procedura guidata** (Sihirbaz) içine veya k katsayısının da (varsayılan 4/3) bulunduğu **Impostazioni…** (Ayarlar…) bölümüne yazılır.

> ℹ Not: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### VHF araçları: Tropo, Nel fascio, Multibanda, MS / EME

Altta, **Aircraft scatter** sekmesinin yanında yarışma için beş yardım sekmesi vardır. Ayarları modülün **Impostazioni…** (Ayarlar…) bölümünün sonunda, «Strumenti VHF» (VHF araçları) kısmındadır. İlki, **Yönlendirme**, anteni nereye döndürmenin uygun olduğunu söyler: her yönde henüz çalışılmamış istasyonların kilometrelerini toplar (ON4KST sohbeti, cluster, sonraki 10 dakikanın sked'leri ve küçük bir ağırlıkla lokatör veritabanları) ve yakın zamanda dinlenen yönleri sıralamada düşürür. **Döndür** veya pusula gülüne tıklama anteni oraya götürür. **Dinleme turu** yazdığınız sürelerle (azimut/saniye, örn. `325/60, 0/60`) ya da **En iyi yönlerden** veya **En kalabalık alt karelerden** alınan sürelerle bir yönden diğerine geçer: yayın yaparken veya alanda çağrı işareti varken bekler, anteni başka yolla döndürürseniz duraklar. Yasak sektörlerdeki duraklar atlanır. CQ çağırırken anten, aralarda bile kendiliğinden hareket etmez ve tur son CQ'dan bir dakika sonra yeniden başlar. **CQ çağırırken de dön, her N CQ** (varsayılan olarak kapalı, N = 3) ile her yönde N CQ yapar, sonuncudan sonraki aranın tamamını dinler, sonra döner; otomatik CQ antenin yerine gelmesini en fazla bir buçuk dakika bekler. F1'e siz basarsanız CQ hemen gider. Her durağın yanında şehir ve o yönde en çok istasyon bulunan 6 karakterli alt kareler yazar (örn. «Roma JN61FU 23, JN61GV 23»); bunlar IARU robotunun veritabanında (iaru.oevsv.at) sizden 750 km içinde sayılır; mesafe **Şu km içindeki alt kareler** alanında değiştirilir. **Tüm alt kareler** tam listeyi kare kare ve tüm ülkeler için açar: bir tıklama anteni oraya döndürür. Altta **±1, ±2, ±5 ve ±10** derecelik adımlar, iki yönde **Serbest dönüş** ve **STOP** bulunur. **Tropo tahminini hesaba kat** açıkken 200 km'den uzaktaki istasyonlar tropo'nun açık olduğu yönde daha ağır basar. 144 MHz ve üstünde geçerlidir; 50 ve 70 MHz'de kendi kutusuyla; HF'de kapalıdır. Rotor yoksa elle döndürmek için bir hatırlatıcı olarak kalır.

**Tropo** — önümüzdeki 72 saat için troposferik yayılım tahmini, IC8TEM'in **LIVETROPOVHF** motoruyla hesaplanır (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): William Hepburn'ün (dxinfocentre.com) ve F5LEN'in (tropo.f5len.org) tropo indeksi haritaları renk renk okunur ve lokatörünüzden başlıca ülkelere doğru büyük daire boyunca örneklenir (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Kuzey Afrika…). **Yenile** yanındaki kutudan kaynak seçilir: iki harita veya yalnızca biri, ya da varsayılan olan **kendi (GFS)**: modülün GFS modeli (NOAA) profillerinden hesapladığı, LIVETROPOVHF'in «kendi» tahmini. Dört karakterli karenizin çevresinde yaklaşık 1000 km'yi, 3 gün boyunca 3 saatte bir, aynı 0–10 indeksiyle, 144 MHz için kapsar. İndirme açıksa, modelin her yeni çalıştırmasında (günde dört kez) bir buçuk dakikada yaklaşık 1,5 MB indirir; NOAA yanıt vermezse Open-Meteo'yu dener. Yere yakın ince kanalları (duct) kaçırabilir.

- Tabloda her yön (azimut ve mesafe) için bir satır ve her 6 saat için bir sütun vardır; sayı, yol üzerindeki ortalama indekstir ve Hepburn'ün lejant renkleriyle gösterilir. «Fino a» (Şuraya kadar), ortalamanın 3 ve üzerinde kaldığı mesafedir.
- Soldaki gül aynı yönleri **Ora** (Saat) içinde seçilen saatte gösterir: renkli ışın, kanalın açık kaldığı yere kadar uzanır.
- Üstte öngörülen en iyi açılım, antenin döndürüleceği azimut ve denenecek bantlarla (indeks 2–4: 144; 4–6: 432 de; 6–8: 1296 da; 8'den itibaren: kanal, mikrodalgalar da), yarışmanın bantlarıyla sınırlı.
- Bir satıra (veya ışına) tıklama: ayrıntılar ve o yöne **Gira il rotore** (Rotoru çevir).
- Haritalar LIVETROPOVHF'nin yaptığı gibi indirilir (aynı sayfalar, aynı dosyalar, her 6 saatte bir) ve profilin `tropo` klasöründe saklanır: modülü 6 saat içinde yeniden açarsanız yeniden indirilmez. Hat yarıda kesilirse eksik saatler için önceki haritalar kalır ve bir saat sonra yeniden denenir. Kurulu bir **LIVETROPOVHF**'nin klasörünü belirtirseniz ve orada yeni haritalar varsa (`Dati` klasörü), modül hiçbir şey indirmeden onları kullanır; **Apri LIVETROPOVHF** (LIVETROPOVHF'yi aç) tam harita ve gerçek zamanlı spotlar için programı başlatır.

Modülün üstündeki **Mappa tropo** (Tropo haritası) düğmesi, YA-CONTEST'in GFS hava modelinin verilerinden hesapladığı tahmini içeren bir pencere açar. Renkler zayıftan çok güçlüye gider: oklarla önümüzdeki 24 saate bakar, üstteki düğmelerle bandı değiştirirsiniz. Pencere klavyeyi QSO alanından almaz ve onu istediğiniz yere koyarsınız.

Pencere açılır açılmaz modül kanalları (duct), yani sinyali uzağa taşıyan hava katmanlarını kendiliğinden arar. Bir ülkeye doğru yeşil çizgi: kanal muhtemel; turuncu: mümkün; kesikli mor: veri yetersiz; ince gri: kanal yok. Kesikli yeşil veya turuncu çizgi, kanalın daha sonra, ülkenin altında yazan saatlerde geleceği anlamına gelir. Bir ülkeye tıklayınca altta kanalın hangi yükseklikler arasında olduğunu, anteninizin içinde olup olmadığını, hangi saatlerde (UTC) ve hangi bantlarda geçerli olduğunu okursunuz. **Gira a…** (… yönüne döndür) anteni döndürür; anten kendiliğinden asla hareket etmez.

İlk seferinde verileri indirmek yaklaşık iki dakika sürer, bunu iptal edebilirsiniz; sonra en çok 6 saatte bir indirilir. **Impostazioni…** (Ayarlar…) içinde, «Strumenti VHF» (VHF araçları) kısmında düğmeyi, otomatik aramayı veya indirmeyi kapatır ve arazi yüksekliğini yazarsınız: boşsa zaten indirilmiş arazininki, o da yoksa modelinki geçerlidir; bu değer kıyıların ve dağların yakınında gerçekten uzak olabilir. Izgara hücreleri yaklaşık 100 km'dir: tahmin nerede deneneceğini söyler, bağlantıyı garanti etmez.

> ℹ Not: İndeks bir model tahminidir: her zaman beaconlar ve cluster spotlarıyla doğrulayın.

**Nel fascio** (Huzmede) — şu anda anten lobunun içinde kim var. Azimut YA-CONTEST'in rotorundan gelir (**Segui il rotore** (Rotoru izle) ile); rotor yoksa elle seçersiniz. Bant başına huzme genişliği **Impostazioni…** (Ayarlar…) içinde ayarlanır (varsayılan 144'te 30°, 432'de 20°, 1296'da 12°). Modül açık olduğu sürece YA-CONTEST'in «huzme dışında» uyarısı için de geçerlidir.

- Kaynaklar: ON4KST sohbetinin kullanıcıları (kalın), 50 MHz ve üzerindeki lokatörlü cluster spotları (yorumdan veya veritabanlarından), lokatör veritabanları (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, YA-CONTEST ile aynı klasörlerden).
- Gri renkte geçerli bantta zaten bağlantı kurduklarınız, turuncu ve ★ ile yeni kareler; altta o yöndeki yeni karelerin listesi. Puana (önce yeniler) veya mesafeye göre sıralama.
- Bir satıra tıklamak çağrı işaretini ve lokatörü YA-CONTEST'in alanına koyar.

**Multibanda** (Çok bantlı) — her QSO'dan sonra o istasyonla yarışmanın daha yüksek bantları görünür: zaten yapılmış veya yapılacak, nerede aktif göründüğü (şu anda ON4KST sohbeti, EME/GHz veritabanı, log klasöründeki önceki yarışmaların logları) ve puanlar (km IARU). Mesajı hazırlamak için bir banda tıklayın (varsayılan «QSY 432.200?», değiştirilebilir). **Invia in chat e crea gli sked** (Sohbete gönder ve sked oluştur) mesajı ON4KST sohbetinde özel olarak gönderir ve Sked listesine yapılacak her bant için bir kayıt ekler (ilki 3 dakika sonra, sonra her 3 dakikada bir); **Solo sked** (Yalnızca sked) sohbete yazmaz. İstasyonun sohbetteki adında bildirdiği bantlar «dichiarata in chat» (sohbette bildirilmiş) olarak işaretlenir.

**MS / EME** — karşı istasyonun lokatörünü yazın (veya sohbette bir istasyon seçin).

- Solda başlıca meteor yağmurlarının yaklaşan tepe noktaları (Quadrantidler, Liridler, Eta Akuaridler, gündüz Arietidleri ve Zeta Perseidleri, Güney Delta Akuaridler, Perseidler, Drakonidler, Orionidler, Leonidler, Geminidler, Ursidler), her yıl güneş boylamından hesaplanan tarih ve IMO (International Meteor Organization) takviminden ZHR ile. Seçmek için bir yağmura tıklayın.
- Ortada, saat saat, bağlantının orta noktasından görülen radyant konumu ve verim tahmini (en iyi saatler sarı): radyant ufkun üstünde olmalı, tercihen orta yükseklikte ve yola göre yanda. Yan, antenin birkaç derece hangi yöne kaydırılacağını söyler.
- Sağda Ay (sizden ve karşı istasyondan azimut ve elevasyon) ve önümüzdeki 48 saatin EME pencereleri, yani Ay'ın her iki istasyondan da en düşük elevasyonun (varsayılan 5°) üzerinde olduğu zamanlar. Üstte kendi yankınızın Doppler'i ve karşı istasyonla olan Doppler de vardır; ayrıca YA-CONTEST'in rotorunun Ay'ı izlemesini sağlayan **Ay'ı izle** bulunur (bölüm 10, «Rotorlar»).

### VHF modülünde panadapter

**Panadapter** sekmesi (altta, **Aircraft scatter**'ın yanında) YA-CONTEST'teki panadapter'in aynısını gösterir — spektrum, şelale, yakınlaştırma, sabit ölçek, renkler, cluster etiketleri, ON4KST sohbeti (mor) ve skimmer — ama ikinci ekranda, sohbetle birlikte. **Stacca in una finestra** (Pencereye ayır) onu ayrı bir pencereye taşır; pencere kapatılınca sekmeye geri döner.

- **SDR'yi aynı anda yalnızca bir program kullanır.** **Apri il panadapter** (Panadapter'i aç) SDR'yi YA-CONTEST'ten ister: orada panadapter (ve SDR'den CW alımı) kapanır ve SDR modülde açılır. Panadapter'i YA-CONTEST'te yeniden açarsanız modül kendisininkini kapatır ve SDR ana programa döner; modül kapatılınca SDR serbest kalır. SDR'yi her zaman ana programda tutmak için **Impostazioni › Radio, keyer e audio… › Panadapter** (Ayarlar › Telsiz, manipülatör ve ses… › Panadapter) içinde **Panadapter nel modulo VHF** (VHF modülünde panadapter) işaretini kaldırın: modül gerekçesiyle birlikte bir ret alır.
- **Kaynak ve ayarlar** (SDRplay, IC-7610, TCI veya ExtIO, kazançlar, transverter, telsizin IF çıkışı, IC-7610'un kaydırması ve ters çevirmesi, skimmer kanalları ve eşiği) YA-CONTEST'inkiler olarak kalır: modül bunları bağlantıyla alır. Modülden yalnızca şelale hızı, ortalama, renkler, ölçek, spotlar ve skimmer seçilir.
- **Tıklamaları YA-CONTEST yürütür**: tıklama = QSY, sağ tuş = split (tıklanan frekansta TX; kırmızı çizgide sağ tuş = split kapalı), bir etikete tıklama = band map'teki gibi QSY ve alanda çağrı işareti. Ana programdaki kurallar geçerlidir: beacon bölümlerinde yayın yok, yayın sırasında komut yok.
- **CW ve RTTY skimmer**: her birinin kendi kutusu vardır ve modülde, modülün aldığı I/Q üzerinde çalışırlar; çağrı işaretleri YA-CONTEST'in band map'ine gider (SKM, beaconlar kehribar renginde) ve panadapter'e etiket olarak geri döner.

**50 MHz üzerinde IC-7610.** IC-7610 60 MHz'e kadar alır (HF ve 6 m). 4 m ve üzerinde (70, 144, 432 MHz…) telsizin transverter'i gerekir (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Ayarlar › Telsiz, keyer ve ses… › Transverter › Bant tablosu…)): ölçek o zaman gerçek frekansı (IF + osilatör) gösterir ve tıklamalar IF'ye geri döner. Transverter yoksa veya osilatörü bandı telsizin kapsama alanına getirmiyorsa, ölçeğin yerine «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (50 MHz üzerinde IC-7610: … bandı için transverter gerekir) uyarısı, **Apri le impostazioni…** (Ayarları aç…) düğmesiyle birlikte görünür (YA-CONTEST'te Transverter sekmesini açar); skimmer ölçek gerçek olana kadar durur. Aynı kural YA-CONTEST'in panadapter'inde de geçerlidir.
