# YA-CONTEST - Manual de usuario

## 1. Qué es YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") es un programa de log para concursos (contests) de radioaficionados en HF y VHF, escrito por IC8TEM. Funciona en Windows (de Windows 7 SP1 a Windows 11), Linux y macOS, en C# con .NET 8 y Avalonia. Es software libre: GNU General Public License v3.0 o posterior.

El programa tiene **una sola ventana**, que se adapta a la pantalla: desde un portátil de 1024×768 hasta un monitor de 1920×1080 y más. Dentro de la ventana están el log, el campo del indicativo con el intercambio, las macros F1–F12, el check partial, la puntuación, el cluster, el mapa, el texto recibido en RTTY y CW con su cascada, y el panel de los QTC en el WAE.

Qué hace, en resumen:

| Parte | Qué contiene |
|---|---|
| Concursos | 435 definiciones de concursos en `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE con QTC, concursos RTTY, VHF IARU y ARI, QSO party…); también se importan las definiciones UDC de N1MM |
| Puntuación | en tiempo real: duplicados, multiplicadores, estado del indicativo en cada banda, distancias y acimutes, ritmo (rate), ODX |
| Introducción de datos | Intro ESM como en N1MM o estilo CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, localizadores, control del intercambio antes de registrar |
| Radio | CAT con Hamlib (puerto COM/USB con puente interno, o rigctld), radios en red Icom y Kenwood TS-890/TS-990 con audio LAN, PTT, TUNE |
| CW | WinKeyer, líneas DTR/RTS, tono de audio o CW vía CAT; decodificador CW con cascada horizontal y DeepCW; teclado CW |
| RTTY | recepción con el motor IonoTTY (decodificadores A, B y C = DeepRTTY), cascada vertical como en MMTTY, AFC, ATC, silenciamiento de un tono, Repeat Match; transmisión AFSK o FSK |
| SSB | mensajes de voz WAV procesados como en WavPTT (volumen, filtro, compresor), voz compuesta letra por letra, TCI |
| Periféricos | amplificadores (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotores (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Red | cluster telnet con skimmer, UDP como N1MM, WSJT-X/JTDX/MSHV, puntuación en línea, Club Log, QRZ.com, multioperador con interlock |
| Exportaciones | Cabrillo 3, ADIF, EDI (un archivo por banda), CSV, etiquetas QSL, resumen; importación de Cabrillo, ADIF y EDI |
| Seguridad del log | cada QSO se escribe de inmediato en disco, deshacer, copia de seguridad en una carpeta |

**Créditos principales.** Motor RTTY: IonoTTY de OK2ZAW (GPL-3). Decodificador C: DeepRTTY de e04. Decodificador CW: CWKey de IZ0JNY (GPL-3), codesarrollo IC8TEM; DeepCW de e04 (MIT) con ONNX Runtime. CAT y rotores: Hamlib (LGPL). Protocolos de los rotores y CALL3 de YA-ROT de IC8TEM. Icom en red: adaptación de wfview. Países: cty.dat de AD1C. Límites de las zonas CQ e ITU: HB9HIL (MIT). Interfaz: Avalonia; fuentes Inter y Roboto Mono. Inspiración: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). La lista completa está en el capítulo 19.

> ⚠ Atención: Las reglas de los concursos marcadas «da verificare» (por verificar) en la lista de concursos deben compararse con el reglamento oficial antes del concurso.

## 2. Instalación y primer arranque

### Paquetes

No hace falta instalar .NET: cada paquete ya lo contiene todo.

| Paquete | Sistema | Notas |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bits | Hamlib incluido, con DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bits | instalador del mismo paquete |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bits | Hamlib incluido, con DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib incluido, con DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 y posteriores, 32 bits | .NET 6, Hamlib incluido, **sin DeepCW**. Las conexiones a internet usan TLS 1.2: no probado en Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 y posteriores | instalador del mismo paquete. Las conexiones a internet usan TLS 1.2: no probado en Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 y posteriores, 64 bits | .NET 6, Hamlib incluido, **sin DeepCW**. Las conexiones a internet usan TLS 1.2: no probado en Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bits | Hamlib del paquete `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib del paquete `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib del paquete `libhamlib4`, **sin DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **sin DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib de Homebrew; aplicación no firmada |

Los paquetes están en la página *Releases* del proyecto en GitHub.

**Windows.** Con el zip: descomprime la carpeta y ejecuta `YA-CONTEST.exe`. Con el instalador: sigue las páginas (italiano, inglés o español); puedes elegir el icono en el escritorio. El instalador pide permisos de administrador, o bien instalar solo para ti.

**Aviso de Windows en la primera instalación.** YA-CONTEST para Windows no tiene la firma digital de pago. La primera vez Windows puede mostrar «Windows protegió su PC» con «editor desconocido». Descarga el programa solo de la página oficial, `https://github.com/ic8tem/YA-CONTEST/releases`. Si lo has descargado de ahí, pulsa **Más información** y luego **Ejecutar de todas formas**. Para estar seguro de que el archivo es el publicado, abre el Símbolo del sistema en la carpeta del archivo y escribe `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: el número debe ser igual al que aparece junto al nombre del archivo en `SHA256SUMS.txt`, en la misma página. Si es distinto, no lo abras y vuelve a descargarlo.

**Linux.** Descomprime y ejecuta `./YA-CONTEST`. Para la radio hace falta el paquete `libhamlib4`; para los puertos serie tu usuario debe estar en el grupo `dialout`.

**macOS.** Descomprime; la aplicación no está firmada, por lo que el sistema pide confirmación la primera vez que se abre. Hamlib se instala con Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Carpetas de datos

Configuración, logs y bases de datos no están en la carpeta del programa, sino en la carpeta del perfil:

| Sistema | Carpeta del perfil |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux y macOS | `~/.config/YA-CONTEST` |
| Versión portátil | `profilo` dentro de la carpeta del programa |

Dentro de la carpeta del perfil:

| Archivo o carpeta | Contenido |
|---|---|
| `impostazioni.json` | toda la configuración |
| `impostazioni.buona.json` | copia de la configuración hecha en el último arranque correcto: se usa sola si el archivo se daña |
| `impostazioni.illeggibile-DATA.json` | el archivo dañado, apartado |
| `edi-scritti.json` | sirve para reconocer los archivos EDI cambiados a mano |
| `log` | los logs (`.yalog`) y el texto decodificado del día (`decodifica_AAAAMMGG.txt`) |
| `dati` | bases de datos: Master.dta, MASTER.SCP, call history, CALL3, archivos VHF |
| `voce` | letras y cifras grabadas para la voz compuesta |
| `WAV` | los archivos de los mensajes de voz |
| `contest` | definiciones de concursos importadas (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat descargado (tiene prioridad sobre el del programa) |
| `regolamenti.json` | resultado de la última comprobación de los reglamentos |
| `eccezioni-nominativi.txt` | los países que has asignado tú a los indicativos («… è di…» (… es de…), capítulo 5) |

**Versión portátil.** En el paquete está el archivo `portable.txt.esempio`. Cámbiale el nombre a `portable.txt`: a partir de ese momento la configuración y los logs se guardan en la carpeta `profilo` junto al programa, por ejemplo en una memoria USB. El instalador no copia `portable.txt`.

### Primer arranque

1. La primera vez en cada PC se abre **Bande di questa postazione** (Bandas de este puesto): marca las que puedes usar desde aquí. Después, en una instalación nueva, se abre la **Verifica guidata** (Verificación guiada): paso a paso comprueba indicativo, radio, transmisión, audio y lo demás (capítulo 15). Si la has desactivado y falta el indicativo, se abre la ventana **Stazione** (Estación): escribe indicativo y localizador.
2. **File › Nuovo contest…** (Archivo › Nuevo concurso…): elige el concurso (capítulo 4).
3. **Impostazioni › Radio, keyer e audio…** (Configuración › Radio, manipulador y audio…): conexión de la radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Configuración › Red…): cluster, UDP, puntuación en línea.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Configuración › Bases de datos › Descargar cty.dat y MASTER.SCP actualizados).
6. Para fonía: **Impostazioni › Macro e messaggi vocali…** (Configuración › Macros y mensajes de voz…).

### Actualizar las bases de datos

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** descarga `cty.dat` de country-files.com (AD1C) y `MASTER.SCP` de supercheckpartial.com. Los archivos van al perfil; el programa los vuelve a leer en seguida, también durante el concurso: países y puntos se recalculan y el log abierto se queda como está, con su función de deshacer. Un mensaje en la barra inferior indica qué se ha actualizado. Los países que has corregido tú («… è di…» (… es de…)) se conservan.

**Actualizaciones del programa.** En cada arranque (tras 15 segundos) y luego cada 6 horas, YA-CONTEST comprueba en GitHub si hay una versión más nueva. Por defecto lo hace todo solo y **nunca durante el concurso**: durante el concurso no busca ni descarga nada, espera al final (**Controlla adesso** (Comprobar ahora) funciona siempre). Después descarga la versión nueva en segundo plano, comprueba que el archivo sea idéntico al publicado (SHA-256 declarado por GitHub), avisa con un texto abajo y la instala **cuando cierras el programa**; la vez siguiente se abre ya actualizado. Si el concurso del log abierto está en curso, o el último QSO es de hace menos de una hora, no instala nada y espera al cierre siguiente. Lo mismo si estás apagando el PC. Si desde la misma carpeta está abierta otra copia de YA-CONTEST, o el módulo VHF abierto por ti, la actualización espera al cierre siguiente: en ese caso cierra el módulo antes que el programa. El que abre el programa se cierra solo. El log, la configuración y el perfil portátil se mantienen. Las mismas opciones están en **Impostazioni › Rete… › Aggiornamento automatico** (Configuración › Red… › Actualización automática), con el tipo de instalación y la fecha de la última comprobación. Cómo se actualiza depende de cómo lo instalaste:

| Instalación | Cómo se actualiza |
|---|---|
| Windows con el setup | Al cerrar se ejecuta el setup nuevo en silencio (si habías instalado para todos los usuarios, Windows pide permiso de administrador). |
| Linux con el paquete .deb | Con apt, como el resto del sistema: el paquete añade solo el repositorio firmado de YA-CONTEST, así que llega con **Aggiornamenti software** (Actualizaciones de software) o con `sudo apt update && sudo apt upgrade`. Las actualizaciones automáticas del sistema (unattended-upgrades) no lo tocan, así no cambia en pleno concurso. Además lo hace el programa: descarga el paquete nuevo y al cerrar lo instala; el sistema te pide la contraseña. Si apt ya lo ha actualizado, no pide nada. |
| Linux: `.rpm`, Arch, Slackware | El programa descarga el paquete nuevo y al cerrar lo instala; el sistema te pide la contraseña. |
| Carpeta portátil (zip de Windows, tar.gz de Linux, zip de macOS), `.AppImage`, `YA-CONTEST.app` | Al cerrar, la versión nueva ocupa el lugar de la vieja: tus archivos (perfil, portable.txt, log) no se tocan. Si algo sale mal, vuelve sola la versión anterior. Con `.AppImage` y `YA-CONTEST.app` la vieja se queda al lado, con el nombre terminado en `.vecchio`, hasta que la nueva se haya abierto: si la nueva no arranca, bórrala y quita `.vecchio` del nombre. La carpeta debe ser escribible; si no lo es, se abre la página de la release. |

**Cuánto dura.** El cambio de los archivos suele ser cuestión de segundos; en un PC lento o cargado puede durar un par de minutos. Si mientras tanto haces doble clic en YA-CONTEST, no se abre enseguida: espera a que termine y se abre solo, una sola vez.

**Si la actualización se interrumpe** (corte de luz, antivirus), con la carpeta o con el setup de Windows, en el primer arranque YA-CONTEST restablece la versión anterior, se vuelve a abrir y te lo dice. Si en cambio no se abre, en su carpeta encuentras `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` en Linux y Mac): haz doble clic y vuelve la versión anterior. El archivo está solo hasta que la versión nueva se ha abierto bien. Con el setup, Windows restablece la versión anterior también por sí solo, la primera vez que vuelves a iniciar sesión; si lo habías instalado para todos los usuarios, puede pedirte el permiso de administrador.

> ℹ Nota: si la ruta de Windows tiene un acento (por ejemplo el usuario «Nicolò»), hasta la 0.9.9 la actualización automática no se instalaba: esta versión descárgala a mano, las siguientes llegan solas.

**Aiuto › Aggiornamenti del programma** (Ayuda › Actualizaciones del programa) tiene: **Controlla adesso** (Comprobar ahora); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalar ahora la actualización descargada (y reabrir)); **Torna alla versione precedente…** (Volver a la versión anterior…); **Controllo automatico all'avvio e ogni 6 ore** (Comprobación automática al arrancar y cada 6 horas) sí/no; **Scarica da solo e installa alla chiusura** (Descargar solo e instalar al cerrar) sí/no (con «no» se abre una ventana que pregunta: **Installa ora e riapri** (Instalar ahora y reabrir), **Alla chiusura** (Al cerrar), **Più tardi** (Más tarde), **Salta questa versione** (Omitir esta versión)); **Anche le versioni di prova** (También las versiones de prueba) sí/no (con «no» llegan solo las versiones oficiales).

**Volver a la versión anterior.** Si una versión nueva no te va bien, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Ayuda › Actualizaciones del programa › Volver a la versión anterior…) descarga la que tenías antes, la comprueba y la restablece; el log y la configuración se conservan. La versión descartada ya no se instala sola: el programa espera a la siguiente. Hace falta internet y no se baja de la 0.9.5. Si con la versión nueva has abierto logs, haz antes una copia de ellos. Con los paquetes de Linux el programa descarga el archivo y te da la orden que tienes que escribir.

**Paquetes de Linux.** La contraseña la pide el sistema (polkit, orden `pkexec`), no YA-CONTEST. Si cancelas, si la contraseña es incorrecta o si el sistema está ocupado, se queda la versión anterior y el programa lo dice una vez; esa versión no se vuelve a proponer sola. En **Impostazioni › Rete… › Aggiornamento automatico** (Configuración › Red… › Actualización automática) encuentras el motivo y la orden que hay que dar a mano; para volver a intentarlo: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Ayuda › Actualizaciones del programa › Comprobar ahora). Si falta `pkexec`, el paquete se descarga y lo instalas tú con esa orden. Donde los paquetes no se pueden instalar así (por ejemplo Fedora Silverblue) se abre la página de la release.

> ℹ Nota: Con `.rpm`, Arch y Slackware la actualización automática empieza a partir de la versión que la contiene: esa la instalas a mano, las siguientes llegan solas. La instalación de los paquetes de Linux desde el programa todavía no se ha probado en sistemas reales.

Para instalar en Linux con apt (una sola vez; luego las actualizaciones llegan solas):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

O descarga `ya-contest_<versione>_amd64.deb` de la página de la release e instálalo con `sudo apt install ./ya-contest_<versione>_amd64.deb`: el repositorio se añade solo, la primera vez; si después lo quitas, no vuelve. Los comandos son `ya-contest` y `ya-contest-vhf`, y las dos entradas están en el menú de aplicaciones (Radioaficionados). Para quitarlo todo: `sudo apt purge ya-contest`.

**Bases de datos incluidas.** El paquete ya contiene `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locators VHF) y `vhfdb_eme_ghz.txt` (EME y GHz), en la carpeta `data/db` del programa: el check partial, el N+1 y los locators funcionan enseguida. `vhf.csv` y `MasterVHF.dta` proceden de la base de datos de los concursos europeos VHF de la IARU Región 1. Un archivo con el mismo nombre en la carpeta `dati` del perfil sustituye al incluido. En el primer arranque, y luego cada 7 días, el programa descarga por sí solo `cty.dat` y `MASTER.SCP` actualizados (en silencio; solo si hay algo nuevo aparece un mensaje). Los locators VHF del robot IARU no se descargan solos, porque el sitio no lo permite a los programas: queda la copia incluida hasta que pongas una nueva en la carpeta `dati`. Si el check partial no encuentra ninguna base de datos, en el panel aparece un aviso con la solución.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Configuración › Bases de datos › Abrir carpeta de bases de datos…) abre la carpeta `dati`. Puedes copiar en ella a mano:

| Archivo | Uso |
|---|---|
| `*.dta` (Master.dta) | check partial; un nombre con «VHF» cuenta como base de datos VHF |
| `*.scp` (MASTER.SCP) | check partial y N+1; el decodificador C de RTTY lo usa para corregir los indicativos |
| `*history*.txt` | call history: intercambio ya conocido del indicativo. Si el nombre empieza por el código del concurso (p. ej. `CQWWCW_history.txt`) vale solo para ese concurso |
| `CALL3*` | localizadores de los indicativos (VHF) |
| `*VHF*.csv` | localizadores de los indicativos (VHF) |
| `*EME*.txt` | localizadores de las estaciones EME |
| `groups.json`, `dxcc_matches_one_iota.json` | lista oficial IOTA: nombre del grupo, control de la referencia, referencia propuesta (ver abajo) |

Las bases de datos se leen al arrancar, en segundo plano; **Impostazioni › Banche dati › Ricarica le banche dati** (Configuración › Bases de datos › Recargar las bases de datos) las vuelve a leer sin reiniciar.

**Lista IOTA.** Los archivos oficiales de iota-world.org son para uso personal no comercial, así que no están en el paquete y el programa no los descarga solo. Descárgalos tú desde la página **Downloads** de iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Configuración › Bases de datos › Lista IOTA: página Downloads de iota-world.org…)): hacen falta `groups.json` y `dxcc_matches_one_iota.json`. Ponlos en la carpeta `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Lista IOTA: abrir la carpeta donde ponerlo…)) y recarga las bases de datos. Si faltan, al abrir un concurso con el campo IOTA aparece una vez el aviso con el remedio; el programa funciona igual, sin nombres de los grupos y sin el control de las referencias.

## 3. La ventana principal

De arriba abajo:

| Zona | Qué contiene |
|---|---|
| Barra de menús | File (Archivo), Modifica (Editar), Visualizza (Ver), Impostazioni (Configuración), Aiuto (Ayuda); a la derecha nombre del concurso, indicativo y reloj UTC; al lado, cuando hacen falta, la pausa en curso, los tiempos en la banda y la cuenta atrás del fin del concurso (capítulo 5) |
| Franja de la radio | frecuencia, botón del modo, RUN/S&P, TUNE, estado de la radio; a la derecha las bandas del concurso, entre las de este puesto |
| Área de paneles | log, texto recibido, QTC, check partial, puntos, cluster, mapa |
| Línea de entrada | indicativo, campos del intercambio, tres líneas de información y, cuando hacen falta, los avisos y los QSO «Da finire» (Por terminar); a la derecha las macros F1–F12 en 3 filas × 4 columnas |
| Barra de estado | QSO, puntos, multiplicadores, QTC, ODX, ritmo; puntuación; amplificador; a la derecha el texto transmitido y los mensajes |

### Franja de la radio

- **Frecuencia** en kHz, leída de la radio. Se vuelve roja, con el texto «CAT perso» (CAT perdido), cuando la radio ya no responde (capítulo 10). Al lado puede aparecer en rojo «PTT non rilasciato: controlla la radio» (PTT no liberado: comprueba la radio) (capítulo 10). Con el IC-9700, si en la radio está elegido el SUB, en la línea de abajo aparece **ascolto 432,200 ⇄** (escucha 432,200 ⇄): log, números y rotor siguen en el MAIN, y un clic los intercambia. Con el «?» al final, el programa todavía no sabe cuál de los dos receptores ha cambiado de banda (capítulo 10).
- **Botón del modo**. Clic: modo siguiente entre los del concurso; en HF se pasa también por RTTY cuando el concurso no lo contempla (un aviso recuerda que los QSO valen 0 puntos). Botón derecho: todos los modos (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Un modo que el reglamento no contempla se marca «non previsto dal regolamento: QSO a 0 punti» (no previsto por el reglamento: QSO de 0 puntos): esos QSO no dan multiplicadores y la estación se puede volver a trabajar en el modo correcto. Un modo no admitido solo en la banda en uso lleva escrito al lado «solo un avviso» (solo un aviso): el QSO se registra igualmente. FM y AM cuentan como SSB.
- **RUN / S&P**. Clic: pasa de uno a otro (también Alt+U). En RUN el botón es amarillo. En HF cambia también solo: F1 pasa a RUN, y al girar el VFO fuera de la frecuencia del CQ se pasa a S&P. **Ctrl+Q** vuelve a la frecuencia y al modo del CQ, en RUN (capítulo 5).
- **TUNE**: portadora para sintonizar el acoplador (capítulo 10). Durante la sintonía el botón cambia de color y cuenta los segundos.
- **− 28 WPM +** (solo en CW, junto a TUNE): la velocidad del CW con el ratón, 1 WPM por clic o con la rueda; RePág / AvPág en 2.
- **Panel de la estación** (opcional): una fila bajo la franja, solo si hay un rotor (capítulo 10, «Rotores») o una radio remota con IP-TRX-CTRL.
- **Estado de la radio**: nombre de la radio y estado de la conexión, split, RIT, manipulador y velocidad CW, acimut del rotor, posibles errores de RTTY.
- **Bandas del concurso** (a la derecha, como máximo 10), entre las de este puesto (capítulo 15). La banda en uso está resaltada; para el indicativo que estás escribiendo las otras bandas se colorean: multiplicador, nuevo, duplicado (tachado). Clic en una banda: QSY a la última frecuencia usada en esa banda en el modo actual, o si no a una frecuencia típica.

### Barra de estado

A la izquierda: `QSO`, `Punti` (Puntos), `Molt.` (Mult.), `QTC`, `ODX` (VHF), `Rate` sobre los últimos 10 QSO; después la puntuación en grande y el estado del amplificador. Si está activada, ahí aparece también la reducción de ruido `NR 1,2 %` (CPU usada; clic = activa/desactiva). Con la reproducción de los últimos 30 segundos activada está también **↺ 30 s** (capítulo 9). A la derecha: el texto de la última transmisión (`TX: …` o `▶ F1 …` en fonía) y los mensajes del programa, que desaparecen tras 8 segundos.

### Disposición automática

Con **Visualizza › Disposizione pannelli…** (Ver › Disposición de paneles…) en «automatica» (automática) (por defecto) la disposición depende del ancho de la ventana, dividido por el tamaño elegido en Caratteri e dimensione (Fuentes y tamaño):

| Ancho | Disposición |
|---|---|
| menos de 1200 px (compacta) | a la izquierda el bandmap; luego el log, debajo el texto recibido en los modos digitales; a la derecha pestañas: Check, QTC, Punti (Puntos), Mappa (Mapa) |
| 1200–1700 px (media) | a la izquierda el bandmap; log, Check partial fijo, pestañas (Mappa, QTC, Punti) |
| más de 1700 px (ancha) | a la izquierda el bandmap; en el centro el log con el texto recibido y los QTC debajo, uno al lado del otro; a la derecha Check arriba y pestañas abajo (en los concursos VHF con el mapa: mapa grande arriba a la derecha, Check y Punti en pestañas debajo) |

En los concursos VHF el mapa es opcional: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Ver › Mapa en los concursos VHF: sí/no — cambiar) (por defecto sí).

Entre una columna y otra hay un divisor que se arrastra con el ratón para ensanchar o estrechar las columnas (band map, log, check, puntos/mapa); los anchos elegidos se mantienen, para cada disposición.

El panel **Testo ricevuto** (Texto recibido) aparece solo en los modos digitales (RTTY, PSK, FT8, FT4) y en CW con el decodificador activado. El panel **QTC** aparece solo en los concursos que tienen QTC (WAE). En los concursos con localizadores el mapa es el de los localizadores. El mapa de locators se desplaza arrastrándolo con el ratón; la rueda cambia el zoom (queda fijo el punto bajo el ratón); doble clic = de nuevo centrado en tu locator. Un clic en un punto muestra durante 15 segundos los detalles del QSO: indicativo, hora, banda, modo, intercambio enviado y recibido, km, puntos y bonus. En el título del mapa: **Etichette** (Etiquetas) (nombres de los cuadrados, cuando hay sitio) y **Confini** (Fronteras) (costas y fronteras de los Estados, también en los mapas de zonas); las opciones se mantienen. La opción **Stati USA** (Estados de EE. UU.) muestra los 50 estados (Alaska y Hawái en el recuadro de abajo): en verde los trabajados (según el intercambio recibido), con el recuento abajo.

**Franja de la puntuación.** Bajo la franja de la radio, en grande: QSO, puntos, multiplicadores (si el concurso los tiene), QTC y ritmo. En la franja de la radio, junto al estado de la radio: en los concursos VHF el **ODX** (indicativo y km), con la puntuación a la derecha en la franja; en HF la **puntuación**. En el log la última columna muestra los multiplicadores nuevos y, en los concursos con bonus (IAC: cuadrado nuevo), el bonus obtenido con ese QSO (p. ej. «bonus +500 JN61»).

**Modo o banda no admitidos.** Si el reglamento no admite el modo en el que estás en esa banda, bajo los campos aparece una línea con borde y el motivo, por ejemplo «⚠ 2 m FM: …». Es solo un aviso: el QSO se registra igualmente. Donde la FM se admite de 10 GHz en adelante, en esas bandas no avisa. Se desactiva en **Tasto Invio** (Tecla Intro) (capítulo 15).

**Fin del concurso.** En los últimos 15 minutos, junto al reloj lees «Fine fra 12 min» (Fin en 12 min) y luego «GARA FINITA» (CONCURSO TERMINADO). Los QSO hechos después quedan en el log con «(dopo la fine)» (después del final) y valen 0 puntos. Ocurre solo donde las fechas y la duración del concurso son seguras; el inicio se corrige en las horas de actividad (Ctrl+O). Se desactiva en **Tasto Invio** (Tecla Intro) (capítulo 15).

**Filas del log.** El clic derecho sobre una fila del log abre la ventana de edición de ese QSO (Aceptar guarda, Cancelar lo deja como estaba; la puntuación se recalcula desde cero en cualquier caso). El clic derecho sobre la parte vacía del log abre el menú para elegir cuántas filas ver (todas, últimas 5, 10, 15, 20), con las opciones para el QSO seleccionado; **Ctrl+botón derecho** sobre una fila lo abre para ese QSO. **Visualizza › Righe del log: … — cambia** (Ver › Filas del log: … — cambiar) alterna entre todas, últimas 5, 10, 15, 20. Con un número el log toma la altura de esas filas y el resto del espacio va al texto recibido y a la cascada.

### Disposición por zonas personalizada

En **Visualizza › Disposizione pannelli…** marca **Personalizzata** (Personalizada) y elige una zona para cada panel:

| Zona | Posición |
|---|---|
| Sinistra (Izquierda) | columna izquierda |
| Centro | parte superior del centro |
| Centro in basso (Centro abajo) | parte inferior del centro |
| Destra in alto (Derecha arriba) | columna derecha, arriba |
| Destra in basso (Derecha abajo) | columna derecha, abajo |
| Nascosto (Oculto) | el panel no se ve |

| Panel | Zona por defecto |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Texto RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Puntos) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Mapa) | Destra in basso |

Varios paneles en la misma zona se convierten en pestañas. Una zona vacía desaparece; sin centro, la última columna ocupa el resto del espacio. Los divisores entre zonas se arrastran con el ratón y las medidas se conservan de un arranque a otro. **Ripristina le zone di serie** (Restablecer las zonas por defecto) vuelve a la tabla anterior.

> ℹ Nota: Si has puesto el QTC en «Nascosto», Ctrl+Z en el WAE lo devuelve a su zona por defecto.

### Fuentes y tamaño

**Visualizza › Caratteri e dimensione…** (Ver › Fuentes y tamaño…):

| Casilla | Qué hace |
|---|---|
| Interfaccia (Interfaz) | fuente de menús, paneles, botones y ventanas. Por defecto Inter (incluida, cero tachado); o una fuente del sistema |
| Spaziatura fissa (Monoespaciada) | fuente de indicativos, campos del intercambio, log, texto recibido. Por defecto Roboto Mono (incluida, cero tachado) |
| Dimensione (Tamaño) | 80, 90, 100, 110, 125, 140, 160 %: amplía o reduce toda la ventana, texto incluido |
| Anteprima (Vista previa) | una línea de prueba con la fuente monoespaciada |

La fuente de la interfaz se aplica por completo a partir del siguiente arranque; el tamaño y la fuente monoespaciada en seguida (algunos campos a partir del siguiente arranque).

**Por sección de la ventana.** Bajo las casillas generales hay una tabla con una fila por cada parte de la ventana: Log, Bandmap y cluster, Check partial, Texto recibido (RTTY/CW), Puntos, QTC, Mapa y Línea de entrada (indicativo, campos del intercambio y las líneas de información de debajo; las teclas F1–F12 no). Para cada una elige la **fuente** («come il resto» (como el resto) = la general) y el **tamaño** en puntos, referido al texto principal de la sección (por ejemplo los indicativos del check partial o el campo del indicativo); «auto» = tamaño por defecto, escrito entre paréntesis. El resto de la sección (títulos, encabezados, campos) crece o disminuye en proporción, incluidos los indicativos dibujados en la bandmap y los textos del mapa. La vista previa muestra la elección; **Ripristina** (Restablecer) devuelve una fila a «come il resto / auto», **Ripristina tutte le sezioni** (Restablecer todas las secciones) las devuelve todas. Las elecciones valen enseguida tras OK, sin reiniciar, y se suman al Tamaño general (%).

**Tema** (Tema) (menú Visualizza › Tema (Ver › Tema)) elige uno de los seis temas de NBMODES-IC8TEM: **Chiaro** (Claro), **Notte** (Noche), **Nero** (Negro), **Pastello azzurro** (Pastel azul), **Malva** (Malva) y **Scia meteorica** (Estela meteórica) (Notte, Nero y Scia meteorica son oscuros), o bien, tras la línea de separación, uno de los tres temas propios de YA-CONTEST, todos oscuros y pensados para las sesiones largas: **Arancione** (Naranja: fondo marrón cálido, controles en naranja, avisos en amarillo oro), **Verde** (Verde: consola verde oscuro, multiplicadores de la segunda serie en verde lima) y **Rosso** (Rojo: fondo casi negro con acentos rojos, poca luz azul: adecuado para la noche). En los tres temas los colores de estado siguen siendo distintos: indicativo nuevo en celeste (en Rosso en oro pálido), multiplicador nuevo en rojo, duplicado en gris tachado. El punto marca el tema en uso; el cambio vale enseguida, sin reiniciar, también para el bandmap, los mapas y las ventanas de diálogo, y queda guardado. De serie el tema es Notte; quien usaba el antiguo tema oscuro encuentra Notte, quien usaba el claro encuentra Chiaro.

### Los paneles

**Log.** Columnas: UTC, Banda, Modo, Nominativo (Indicativo) (con «(dupe)» para los duplicados), Inviato (Enviado), después un campo recibido por columna con las etiquetas del concurso, Pt (puntos) y Molt. (multiplicadores nuevos; «×2», «×3» si el QSO aporta más de uno). En la columna Banda «⚠» marca un QSO hecho con el CAT perdido; «(da completare)» (por completar) un QSO guardado con el intercambio incompleto; «(dopo la fine)» (después del final) un QSO hecho con el concurso terminado, que vale 0 puntos; «(loc. non confermato)» (loc. no confirmado) un localizador propuesto por el programa y nunca oído. Doble clic en una fila: edición del QSO. Botón derecho en una fila: lo mismo. Supr: borra el QSO seleccionado, después de una pregunta. Para las demás opciones, entre ellas **Locatore confermato** (Localizador confirmado) y **… è di…** (… es de…) (el país correcto, capítulo 5), Ctrl+botón derecho en la fila. Tras un clic en el log basta con escribir: letras, cifras e Intro vuelven al campo del indicativo.

**Check partial.** Cuatro grupos: indicativos de MASTER.SCP/Master.dta que contienen lo que escribes (el idéntico en color), **N+1** (indicativos que difieren en un signo, ordenados por el error típico del modo), **Nel log** (En el log) (últimos QSO con indicativos parecidos; en gris los de la banda actual), **Call history / locatore** (Call history / localizador). Clic en un indicativo: va al campo del indicativo.

**Multiplicadores por banda y por modo** (**Visualizza › Moltiplicatori per banda e per modo…** (Ver › Multiplicadores por banda y por modo…) o **Ctrl+M**): una ventana con una tabla por cada tipo de multiplicador (país, zona, IOTA, provincia…); para cada valor trabajado una marca en las columnas de las bandas y de los modos (CW, SSB, DIG) donde ya lo has trabajado, y abajo los totales. Donde el multiplicador vale por banda **y** por modo, en la casilla de la banda están las letras de los modos: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitales, si el concurso admite más de uno); intensa = hecho, tenue = falta. Al pasar el ratón se lee completo. Las letras están también en el ARI DX (C, S, R), donde sin embargo el multiplicador vale una sola vez por banda. Se actualiza sola en cada QSO; la casilla **Cerca** (Buscar) filtra (p. ej. DL, 14, EU-031). Debajo de cada tabla hay un resumen: cuántos has trabajado de cuántos posibles y la lista de los que faltan, cuando el conjunto es conocido (provincias, estados de EE. UU., secciones y las demás listas del concurso; zonas CQ 1–40 e ITU 1–90); en el IOTA, con la lista oficial cargada, el recuento por continente (EU, AF, AS, NA, OC, SA, AN). Para los multiplicadores que cuentan por banda (por ejemplo los powiat del SP DX RTTY, 380 siglas) hay también una fila por banda, «20 m: lavorati 12 su 380, mancano 368» (20 m: trabajados 12 de 380, faltan 368): un clic la abre con la lista de los que faltan en esa banda. En el mapa, la opción **Isole IOTA** (Islas IOTA) muestra los grupos trabajados en naranja sobre todos los grupos de la lista.

**Evolución del rate** (**Visualizza › Andamento del rate…** (Ver › Evolución del rate…) o **Ctrl+R**): una ventana que se actualiza sola después de cada QSO (y cada 30 segundos, porque el rate de los últimos minutos cambia aunque no haya QSO nuevos). Los duplicados no cuentan.

- Arriba los rates en QSO/hora: **últimos 10 QSO** y **últimos 100 QSO** (como en la barra de estado: los QSO divididos por el tiempo desde el más antiguo de ellos hasta ahora), **últimos 60 minutos**, **últimos 10 minutos**, y los **mejores 60 minutos** y **mejores 10 minutos** del concurso con la hora en que terminaron.
- El gráfico de arriba: los QSO de cada hora UTC, divididos por **banda**, por **modo** o en **run / S&P** (opción **Barre** (Barras)). Colores fijos y distinguibles también para quien no ve bien los colores; más allá de ocho bandas o modos los últimos van a «altre» (otros). Al pasar el ratón sobre una hora aparece el detalle: QSO, puntos, multiplicadores nuevos, la división por banda/modo, run y S&P, los acumulados y, si lo hay, el log anterior a la misma hora.
- El gráfico de abajo, con el mismo eje de tiempo: los **QSO**, los **puntos de los QSO** o la **puntuación** acumulados (opción **Cumulato** (Acumulado)). La línea de puntos continúa hasta el final del concurso al rate de los últimos 60 minutos.
- **Confronta con** (Comparar con): un log del mismo concurso (normalmente el del año anterior) de la carpeta de los logs, o **Altro file…** (Otro archivo…); se ve discontinuo, alineado por horas desde el inicio, con los QSO o los puntos acumulados. **Togli** (Quitar) lo oculta.
- Las tablas **Per banda** (Por banda) y **Per modo** (Por modo): QSO, puntos, multiplicadores nuevos, parte del total y QSO de la última hora.
- **Proiezione a fine contest** (Proyección al final del concurso): inicio (la hora en punto del primer QSO) y final (según la duración del reglamento, si la definición la indica), rate medio y actual, cuántos QSO al final del concurso al rate actual y al rate medio, y una puntuación estimada con los multiplicadores de ahora (en realidad todavía crecen: es una estimación prudente).
- **Obiettivo** (Objetivo): escribe un número de QSO o de puntos; la ventana dice cuántos faltan y qué rate hace falta hasta el final, comparándolo con el actual. El objetivo queda guardado.

**Punteggio (Puntuación).** Tabla por banda con QSO, puntos y una columna para cada tipo de multiplicador, después los totales, la puntuación, la fórmula, (de 50 MHz en adelante) las columnas **Media pt** (Media pts) (puntos por QSO, con el cálculo del reglamento) y **Media km** (media real de la distancia, sin multiplicadores ni puntos de bonus), los duplicados, el ritmo sobre los últimos 10 y 100 QSO y la duración.

**Bandmap e cluster (Bandmap y cluster).** Los spots de la banda actual (por defecto de los últimos 30 minutos), sobre una regla de frecuencias en la que se puede hacer clic (capítulo 11).

**Mappa (Mapa).** Tres vistas, desde el menú desplegable del panel: **Locatori (VHF)** (Localizadores (VHF)), **Zone CQ** (Zonas CQ), **Zone ITU** (Zonas ITU). La vista inicial depende del concurso.

- Localizadores: cuadrículas trabajadas en verde, círculos a 250, 500, 750 y 1000 km, una línea por cada QSO (la más larga, el ODX, en amarillo), el sector del rotor, la estación buscada como un cuadradito violeta, el ODX escrito abajo. Hace falta tu localizador en Stazione.
- Zonas: planisferio con las zonas trabajadas en verde y la zona del indicativo en curso en amarillo; abajo «zone lavorate: n/40» (zonas trabajadas: n/40) (o n/90).

## 4. Abrir un concurso y encabezado Cabrillo

### Nuevo concurso

**File › Nuovo contest…** (Archivo › Nuevo concurso…) abre la lista de concursos. En la casilla **Cerca** (Buscar) escribe parte del nombre o del código Cabrillo. Es una tabla, una fila por concurso: **Data** (Fecha: la próxima vez que se celebra), **Contest** (Concurso), **Cabrillo / titolo EDI** (Cabrillo / título EDI: el nombre escrito en el archivo del log), **Modi** (Modos), **Bande** (Bandas), **Ore** (Horas). Un clic en el título de una columna ordena, otro clic invierte; por defecto el orden es por fecha, de hoy en adelante, y lo que elijas se mantiene. Una fecha escrita normal es la publicada; **≈** quiere decir calculada a partir de la regla del concurso (p. ej. «segundo fin de semana completo de marzo»), por confirmar; en cursiva, los concursos de los que solo se sabe el mes («giorno da fissare» (día por fijar)) y, al final, aquellos de los que solo se conoce una edición ya pasada. Al dejar el ratón quieto sobre una fila aparece el texto del reglamento. A la derecha se eligen el ámbito (**Tutti** (Todos), **HF**, **VHF / UHF / SHF**) y las fechas (**Tutte le date** (Todas las fechas), **Solo date accertate** (Solo fechas confirmadas), **Prossimi 30 giorni** (Próximos 30 días)). Los concursos reservados a estaciones de otro país, o en los que desde tu país no se hacen puntos, se ven **en gris** con el motivo junto al nombre (p. ej. «in classifica solo stazioni in Germania» (en la clasificación solo estaciones en Alemania), «da fuori W/VE non si fanno punti» (desde fuera de W/VE no se hacen puntos)); el país sale del indicativo en **Stazione** (Estación). Siguen siendo seleccionables.

Al arrancar, el programa reabre el último concurso y el último log. Si se abre un concurso sin indicar un log, el archivo es `CODICE_AAAA.yalog`. Si ese log no se encuentra (memoria USB, disco de red o nube aún no listos) se detiene y pregunta: **Riprova** (Reintentar), **Scegli il log** (Elegir el log) o **Comincia un log nuovo** (Empezar un log nuevo). Si empiezas un log nuevo, el anterior no se olvida: cuando reaparece, el programa te lo propone.

**Concursos por etapas o por veladas.** Si al arrancar la etapa del log abierto ha terminado y otra del mismo concurso está en curso, o empieza antes de 6 horas, el programa abre solo un log nuevo con los mismos datos y lo dice. El log anterior queda intacto: lo encuentras en **File › Apri log…** (Archivo › Abrir log…). No ocurre con un log que hayas abierto tú en las últimas 24 horas; en multioperador, o si las fechas no son seguras, hay solo un aviso. Se desactiva en **Dati e categoria** (Datos y categoría), opción **Contest a tappe** (Concursos por etapas).

**Los datos básicos antes de empezar.** Una vez elegido el concurso con **Avanti** (Siguiente) (o doble clic) se abre la ficha con los datos que irán en el Cabrillo o en el EDI: indicativo, locator, zonas, potencia, antena, dirección, los que este concurso pone en el intercambio (provincia, sección, IOTA, número de socio), bandas y modos, nombre, correo electrónico, club, operadores, categoría o sección EDI. Ya encuentras los valores usados la última vez en ese concurso, o bien los generales; **Rimetti i dati di Impostazioni › Stazione** (Restaurar los datos de Configuración › Estación) vuelve a estos últimos. Al cambiar el indicativo (p. ej. EA8/IC8XYZ) se recalculan las zonas. El nombre del archivo que se va a crear se lee debajo del locator. **Apri il contest** (Abrir el concurso) crea el log; con **Annulla** (Cancelar) sigue abierto el de antes. Justo después se abre **Controlla i messaggi** (Comprueba los mensajes) (capítulo 6).

**File › Apri log…** (Archivo › Abrir log…) abre un log `.yalog` existente: concurso, indicativo, locator y categoría vuelven a ser aquellos con los que se hizo, porque están escritos en el log.

Al abrir un concurso:

- si el modo actual no está entre los del concurso, se pasa al primer modo del concurso;
- si la banda no es del concurso, se va a una banda del concurso;
- los campos del intercambio y las columnas del log siguen el reglamento;
- los datos del encabezado y la categoría vuelven a ser los guardados para ese concurso.

### El archivo del log

El log `.yalog` es un archivo de texto de solo añadido: cada inserción, modificación, borrado y QTC es una línea escrita de inmediato en disco. Se llama `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, por ejemplo `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (la «/» se convierte en «-»): dos logs del mismo concurso, uno desde casa y otro en portable, se distinguen por el nombre. Si corriges el indicativo o el locator con el log abierto, cambia también el nombre del archivo (no en multioperador). En la primera línea están los datos básicos del log. Los logs hechos con versiones anteriores conservan su nombre y reciben los datos la primera vez que los abres. Si el PC se apaga, como mucho se pierde el QSO en curso; una línea que quede a medias tras un fallo se omite al volver a leerlo. **File › Apri cartella dei log** (Archivo › Abrir carpeta de logs) abre la carpeta.

**El mismo log abierto dos veces.** Si el log ya está abierto en otra copia de YA-CONTEST, en este PC o en otro de la red, aquí se abre en **sola lettura** (solo lectura), con una franja roja arriba: puedes verlo y exportarlo, pero no registrar, corregir ni borrar. Así los números de serie no se repiten. Para escribir desde aquí cierra la otra copia y pulsa **Rileggi il log** (Releer el log) en la franja. Tampoco se guarda la configuración cambiada desde una copia en solo lectura. Con dos copias abiertas en logs distintos, cada una guarda solo lo que has cambiado en ella.

**Log hecho con una versión más nueva.** Desde la 1.0 cada log lleva escrito con qué versión de YA-CONTEST se hizo. Si abres un log de una versión más nueva, por ejemplo en un segundo PC sin actualizar, el programa hace antes una copia junto al log, `…_versione-1-2-0.copia-data-ora.yalog`, y luego lo dice en una franja amarilla arriba con la ruta de la copia. Puedes operar enseguida: los datos que esta versión no conoce no se ven, pero al corregir un QSO o un QTC quedan en el log. La copia es una sola por cada log y versión. Si la copia no se consigue hacer, la franja dice por qué, y el log se abre igualmente. El aviso aparece solo cuando el formato del log ha cambiado de verdad, no en cada versión; se quita en **Impostazioni › Rete › Backup** (Configuración › Red › Copia de seguridad), casilla **Log di una versione più nuova** (Log de una versión más nueva), pero la copia se hace de todos modos.

### Datos y categoría de este concurso

**Impostazioni › Dati e categoria di questo contest…** (Configuración › Datos y categoría de este concurso…) contiene el encabezado del Cabrillo, del EDI y de la puntuación en línea. Arriba, **Stazione in questo contest** (Estación en este concurso): indicativo y locator usados solo en este concurso (por defecto los generales de **Impostazioni › Stazione** (Configuración › Estación); por ejemplo un indicativo especial o un locator en portable). En la franja de la radio, antes de la frecuencia, aparecen el indicativo y el locator del concurso abierto. Son los mismos datos de la ficha que se abre antes de un concurso nuevo, y **pertenecen al log abierto**: cambiarlos no afecta a los demás logs. Los que son iguales a los generales siguen a **Impostazioni › Stazione** si la cambias.

Si los vatios superan el límite de la categoría elegida, la ventana lo dice: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (⚠ 1000 W superan el límite de la categoría LOW (100 W): corrige la categoría o los vatios, si es un error.) Es solo un aviso. Si cambias potencia, zona o provincia cuando ya hay QSO, otro aviso dice cuántos tienen todavía el intercambio de antes: el log no cambia solo.

| Casilla | Qué hace |
|---|---|
| Nome, Email, Club (Nombre, Email, Club) | encabezado del log |
| Operatori (multi-op) (Operadores) | indicativos de los operadores |
| Operatore (Operador) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Asistencia) | NON-ASSISTED, ASSISTED (si usas cluster, RBN o skimmer) |
| Banda | ALL o una sola banda (también VHF/UHF/SHF, p. ej. 20M, 2M, 432) |
| Potenza (Potencia) | HIGH, LOW, QRP (los límites están en el reglamento) |
| Modo | MIXED, CW, SSB, RTTY, DIGI, FM; en los concursos de un solo modo vale de todos modos el del concurso |
| Trasmettitori (Transmisores) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Estación) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Tiempo) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (solo si el reglamento las contempla) |
| Progressivo (Número de serie) | solo se lee: único, o desde 001 en cada banda, según el concurso y la categoría |
| Controllo della categoria (Comprobación de la categoría) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Antes del envío, comprobar los QSO fuera de la categoría): activada por defecto, vale para todos los concursos. Activada, la puntuación declarada en el Cabrillo es la de tu categoría; desactivada, la de todo el log (capítulo 14) |
| Promemoria d'invio (Recordatorio de envío) | **All'avvio ricordami i log ancora da mandare** (Al arrancar, recordarme los logs que faltan por enviar): activado por defecto, vale para todos los concursos (capítulo 14) |
| Contest a tappe (Concursos por etapas) | **All'avvio apri un log nuovo se ne comincia un'altra** (Al arrancar, abrir un log nuevo si empieza otra etapa): activado por defecto, vale para todos los concursos por etapas o por veladas |

La categoría también sirve al multioperador para elegir las reglas de transmisión (capítulo 12). Con el overlay **CLASSIC** (CQ WW y CQ WPX) el programa calcula solo también la puntuación Classic, junto a la normal (capítulo 5, *Horas de actividad y pausas*); sin la palabra CLASSIC en la categoría no la calcula. El Cabrillo lleva la categoría que has elegido. En el IOTA la palabra DXPEDITION ya guardada se conserva.

**Log de estación.** **File › Log di stazione** (Archivo › Log de estación) abre el log de todos los días, fuera de los concursos: un solo archivo, `STATION_log.yalog`, que no termina nunca. No tiene puntuación, multiplicadores ni duplicados. Se introducen indicativo, reports, nombre, QTH y notas; bajo los campos se lee «Mai collegato» (Nunca contactado), o cuántas veces y cuándo has trabajado ya esa estación.

**File › Copia questo contest nel log di stazione** (Archivo › Copiar este concurso en el log de estación) añade los QSO del concurso abierto, saltándose los que ya están.

## 5. Introducir los QSO

### El campo del indicativo y el intercambio

Escribe el indicativo: todo pasa a mayúsculas automáticamente. A partir de 3 caracteres aparecen tres líneas debajo de los campos:

1. país, continente, zona CQ, distancia en km y acimut;
2. **DOPPIO su questa banda** (DUPLICADO en esta banda) (gris), o bien **Nuovo moltiplicatore: …** (Nuevo multiplicador: …), o bien **Nuovo · n punti** (Nuevo · n puntos). El indicativo se colorea como en N1MM: **verde** si vale al menos dos multiplicadores distintos (p. ej. zona CQ y país), **rojo** si vale uno, tachado si es un duplicado;
3. con QRZ.com activo, nombre, ciudad, localizador, QSL manager y LoTW (capítulo 13).

Los campos del intercambio cambian según el concurso y, si el reglamento lo prevé, según el indicativo (p. ej. W/VE o DX). En la línea de entrada, tras el indicativo, está primero lo que envías: **RST tx** (se puede cambiar, por ejemplo en un QSO mixto CW/SSB) y en negrita el **número** y los demás datos enviados cuando el concurso los prevé; luego lo que recibes (**RST rx**, número, locator, multiplicador). El campo RST se rellena solo con 599 (59 en fonía) y sigue el cambio de modo: al pasar de CW a SSB el 599 se convierte en 59 y viceversa (un report escrito por ti, distinto de 59/599, se mantiene). El programa propone el intercambio ya conocido, en este orden: el **log de este concurso** (el QSO más reciente con la estación), la **call history** y, para las zonas CQ e ITU, **cty.dat**. Si corriges la zona, se mantiene la tuya. De quien se mueve (/M, /MM, /AM, /R) la posición no se vuelve a proponer a partir del log. En el IARU HF las estaciones de las asociaciones envían la sigla (DARC, R1…): el campo la acepta en lugar de la zona ITU, y a DA0HQ y similares no se les propone ninguna zona. Un valor propuesto por el programa (log, call history, zona, IOTA, locator) aparece **en gris y cursiva** hasta que lo confirmas con Espacio, Tab o Intro en el campo, o lo vuelves a escribir: así distingues lo que has oído de lo que el programa espera. El registro no se detiene; si cambias el indicativo, un valor no confirmado se actualiza o se quita.

**Moverse entre los campos.** Espacio o Tab: campo siguiente, pasando por todos: indicativo, RST tx, RST rx, número, localizador. Shift+Tab: campo anterior. En los dos reportes ya está seleccionada la segunda cifra: con `2` el 59 se convierte en 52. Si prefieres ir directamente al número, en **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Configuración › Radio, manipulador y audio… › Tecla Intro) activa **Con Spazio: Salta i rapporti già scritti** (Con Espacio: Saltar los reportes ya escritos); Tab pasa siempre por todos los campos.

**Cambiar el reporte.** Desde cualquier campo **Alt+V** va al reporte recibido y **Alt+Shift+V** al enviado, con la segunda cifra ya seleccionada; Intro, Espacio o Tab te devuelven adonde estabas. Al final del reporte puedes escribir **s** (scatter), **a** (aurora) o **m** (multipath): `59s`.

**Cambiar de estación.** Si eliges otra estación (un spot, un indicativo en el texto recibido, en el check partial) la línea se limpia y empieza desde cero; si solo estás corrigiendo el indicativo, el intercambio ya escrito se queda. Un QSO completo y aún no registrado no se pierde con un clic: la primera vez aparece «⚠ QSO con … completo ma non registrato» (⚠ QSO con … completo pero no registrado), y solo si repites la misma orden antes de 5 segundos se cambia de estación.

**Números abreviados.** Con **Numeri abbreviati** (Números abreviados) activado (por defecto, capítulo 15) en el número de serie puedes escribir N = 9, T u O = 0, A = 1: «1TN» se convierte en 109 mientras escribes. El log registra las cifras.

### Escritura libre: todo el QSO en una línea

Si prefieres escribirlo todo en una línea, como en TACLog, activa **Scrittura libera** (Escritura libre) en **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Configuración › Radio, manipulador y audio… › Tecla Intro) (por defecto está desactivada). En el campo del indicativo escribe las partes en cualquier orden, separadas por un espacio: `IK1ABC JN45OM 59R 014`. Debajo se lee adónde va cada una: en naranja las dudosas, en rojo las que no se han entendido.

- **Espacio** separa las partes; **Tab** las pone en los campos y pasa a ellos; **Intro** pone cada parte en su campo y el QSO continúa como siempre.
- Una parte que no se ha entendido queda en la línea y el QSO no se registra, ni siquiera con Ctrl+Intro. Para corregir, vuelve a escribir la parte.
- Si una parte es dudosa, para registrar hace falta un segundo Intro.

| Escribes | Significa |
|---|---|
| `59R` | reporte recibido 59 |
| `59SR`, `59AR`, `59MR` | reporte recibido, vía scatter, aurora o multipath |
| `59SS`, `59AS`, `59MS` | reporte enviado, vía scatter, aurora o multipath |
| `59S` | reporte recibido, vía scatter; por debajo de 5 GHz es dudoso, porque puede querer decir «enviado» |
| `45` | el número; si es el reporte escribe `45R` |

### Intro: ESM o estilo CT/QARTest

Se elige en **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Configuración › Radio, manipulador y audio… › Tecla Intro). Por defecto es ESM.

Para encenderlo y apagarlo mientras operas está el botón **ESM** junto a RUN: verde = encendido. Con ESM encendido tienen un borde los botones F que saldrán con el próximo Intro. Funciona en CW, RTTY y fonía.

**De RUN a S&P automáticamente** (solo HF; se desactiva con **Run/S&P automatico** (Run/S&P automático), capítulo 15). F1 pasa a RUN y recuerda la frecuencia del CQ, una por banda. Si giras el VFO más de 300 Hz en CW y RTTY, o de 1 kHz en fonía, se pasa a S&P; el split no cuenta. **Ctrl+Q**, o un clic en la marca **CQ** del bandmap, vuelve a la frecuencia y al modo del CQ, en RUN. Si cambias tú, con el botón o con Alt+U, decides tú hasta que vuelvas a pulsar F1. Si la frecuencia cambia, el CQ automático se detiene.

**ESM (como en N1MM)**, en RUN:

| Situación | Intro hace |
|---|---|
| campo del indicativo vacío | F1 (CQ) |
| indicativo duplicado | como los demás: a menudo quien vuelve a llamar no te tiene en su log. Con **Lavora i doppi in RUN** (Trabajar los duplicados en RUN) desactivado (capítulo 15): la tecla con «QSO B4» (por defecto F7) |
| intercambio incompleto | F5 + F2 (su indicativo e intercambio) y foco en el campo siguiente |
| ya has respondido a ese indicativo y el cursor está en el intercambio, todavía vacío | F8 (AGN): pide que repita |
| como arriba, pero en un concurso con localizador falta solo el localizador, o solo el número | «LOC?», o bien la tecla que tiene «NR?» en el texto o en la etiqueta (por defecto F9): pide solo lo que falta |
| intercambio completo | F3 (TU) y registra el QSO |
| intercambio completo, pero has corregido el indicativo después de la respuesta | F5 + F3 (indicativo correcto y TU) y registra el QSO |
| has escrito otra estación encima de la anterior | F5 + F2 a la estación nueva; el intercambio de la primera se borra |

En S&P:

| Situación | Intro hace |
|---|---|
| campo del indicativo vacío | nada |
| cursor en el indicativo | F4 (mi indicativo), cada vez que pulsas; el cursor se queda ahí |
| cursor en el intercambio, todavía incompleto | F4 (mi indicativo) |
| cursor en el intercambio, completo (aunque sea solo propuesto) | F2 (intercambio) y registra |
| Ctrl+Intro con el intercambio completo | F2 (intercambio) y registra, desde cualquier campo |

Cuando la estación te responde, ve al intercambio con Espacio o Tab. Así, después de una respuesta se sigue adelante solo si lo decides tú, y un intercambio propuesto por el programa no registra nada por sí solo.

**VFO girado en S&P** (solo HF). Si te alejas de una estación escrita pero aún no llamada, el indicativo se quita del campo, así no registras una estación en la frecuencia de otra. Queda en el bandmap, donde estaba, con una marca tenue «non chiamata» (no llamada). Si ya has escrito el intercambio no se toca nada. Se desactiva con **Cambio di stazione in S&P** (Cambio de estación en S&P) (capítulo 15).

**Cuándo va el QSO al log.** El QSO se registra cuando el mensaje que lo cierra sale de verdad. Si no sale (radio o puerto desconectados, PTT no listo, transmisión no permitida, Esc antes de que empiece) los campos quedan llenos y se lee «⚠ … non registrato, il messaggio non è partito» (⚠ … no registrado, el mensaje no ha salido): pulsa de nuevo Intro, o **Ctrl+Intro** para registrar de todos modos. Con Esc cuando el mensaje ya está en el aire, el QSO está en el log, y el programa lo dice. Si no hay nada que transmitir se registra enseguida.

En fonía F5 + F2 son dos mensajes de voz uno tras otro, con el PTT activado.

**LOC? y NR?** En fonía, si el mensaje no tiene un archivo WAV o ninguna tecla se llama «NR?», no se transmite nada y un aviso te dice que lo pidas de viva voz: «Manca il numero: chiedilo a voce» (Falta el número: pídelo de viva voz). Para que lo pida el programa, elige un archivo WAV y escribe `NR?` en su etiqueta. En CW y RTTY sale AGN si el mensaje «LOC?» está vacío o si ninguna tecla tiene «NR?». Para tener siempre AGN desactiva **Manca un pezzo** (Falta una parte) (capítulo 15).

**Estilo CT/QARTest**: Intro registra el QSO cuando el intercambio está completo; Insert = su indicativo e intercambio; + (también el del teclado numérico) = F3 (TU) y registra. Si falta un campo: «⚠ manca …: QSO non registrato» (⚠ falta …: QSO no registrado).

La tecla **Insert** envía «su indicativo + intercambio» también en modo ESM.

**«NR?» después de registrar.** Con el campo del indicativo vacío, F2, Insert y los demás mensajes con número de serie repiten el intercambio del último QSO que has registrado, con su número (F1 y F3 no). En fonía la barra inferior te muestra el número que hay que repetir de viva voz: «Ripeto 123 a …» (Repito 123 a …).

### Indicativos en espera (Alt+A)

Estás en RUN y te llaman dos a la vez: escribe el primer indicativo y pulsa **Alt+A** (o **Modifica › Metti in attesa il nominativo scritto** (Editar › Poner en espera el indicativo escrito)). El indicativo va a la línea «In attesa» (En espera), el campo se libera y trabajas al otro. Registrado el QSO, el primero en espera va **solo al campo**: no se transmite nada, respondes tú con Intro. Vale en CW, SSB y RTTY; en CW y RTTY también se puede hacer **Ctrl + clic** en el indicativo en el texto recibido.

- **Clic** en un indicativo en espera: al campo enseguida; **botón derecho**: se quita. Los colores son los del bandmap.
- Las estaciones ya trabajadas entran con un aviso; con **Lavora i doppi in RUN** (Trabajar los duplicados en RUN) desactivado (capítulo 15) no entran.
- Si ya has escrito el intercambio de esa estación, el indicativo se queda en el campo.
- La línea se vacía si cambias de modo, si te desplazas más de 1 kHz o si pasas a S&P.

**Un solo mensaje.** En RTTY, con alguien en espera, el Intro que cierra el QSO envía en lugar de F3 un mensaje único que llama también al siguiente: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. En CW ocurre solo si activas **Nominativi in attesa in CW** (Indicativos en espera en CW) (capítulo 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. En fonía nunca.

**QSO a medias en VHF.** De 50 MHz en adelante, si ya has respondido a una estación o copiado algo y la señal desaparece, **Alt+A** la pone entre los QSO **Da finire** (Por terminar), bajo los campos. En S&P va siempre ahí. El número vuelve a quedar libre: si la estación vuelve a llamar tendrá uno nuevo.

- **Clic** en un indicativo: frecuencia, modo y lo que habías copiado vuelven a su sitio, también las partes que el programa no había entendido.
- **Botón derecho**: **Gira l'antenna a …°** (Girar la antena a …°), en la dirección de entonces, o **Togli dall'elenco** (Quitar de la lista). La antena gira solo desde aquí.
- Se ven seis; los demás están en **altri … ▾** (otros … ▾).
- La lista se conserva aunque cierres el programa. La estación sale de ella cuando registras el QSO en esa banda, también con el indicativo corregido; si deshaces ese registro vuelve a la lista, mientras el log siga abierto. En grupo en el IAC cada uno ve las suyas.

### Controles antes de registrar

Antes de registrar, el programa comprueba los campos:

| Campo | Control |
|---|---|
| Localizador | 6 caracteres (u 8; 4 donde el reglamento lo admite), válido |
| Cuadrícula de 4 caracteres | si el concurso pide la cuadrícula, válida (p. ej. JN61); si pide 6 caracteres el QSO se registra solo con Ctrl+Intro y vale 0 puntos hasta que lo completes. En 50 MHz, para quien está fuera de la Región 1, bastan 4 |
| Número de serie | solo cifras, como máximo 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 (en el IARU HF también la sigla de una asociación) |
| Campo con lista | el valor está en la lista admitida (provincias, estados, secciones…) |

En los concursos UBA (UBA DX, PSK63, Spring, ON Contest) una **sección UBA que no está en la lista** no bloquea: el QSO se registra tal como está escrito y bajo los campos aparece «⚠ sezione … non in elenco — accettata come scritta» (sección … no está en la lista — aceptada tal como está escrita); el QSO acaba también entre los QSO por revisar (File › Verifica del regolamento (Archivo › Verificación del reglamento)). «XXX» (no socios) está en la lista: ningún aviso, pero en el UBA DX no vale como multiplicador. Los indicativos especiales belgas (OR, OS, OQ, OP0…) cuentan como prefijo aparte, calculado como en el WPX (OR50UBA → OR50, OS0S → OS0).

Lo mismo vale para estados, provincias y secciones en los concursos ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day y en los QSO party: una sigla que no está en la lista se registra tal como está escrita, con el aviso, pero **no da el multiplicador** hasta que la corrijas. Las siglas que indican el mismo lugar cuentan como una sola: PQ y QC, PEI y PE, NWT y NT, y casi en todas partes NL y NF.

Si un campo no es correcto, el QSO no se registra: el mensaje dice qué falla y el foco va al campo. **Ctrl+Intro** registra de todos modos.

Si el **intercambio está incompleto**, con Ctrl+Intro se abre la ventana «QSO incompleto»: dice qué falta y que así el QSO vale 0 puntos. **Salvalo lo stesso (S)** (Guardarlo igualmente (S)) lo pone en el log con «(da completare)» (por completar), **Non salvarlo (N)** (No guardarlo (N)) lo descarta, Esc vuelve a los campos. En **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Configuración › Radio, manipulador y audio… › QSO incompleto) puedes elegir **Salva e consuma il numero** (Guardar y gastar el número): se guarda enseguida, sin preguntas. En ninguno de los dos casos se transmite. Un QSO por completar no convierte en duplicado el bueno hecho después; al completarlo recupera los puntos.

**Indicativo dudoso.** Si el indicativo no está en las bases de datos y hay uno parecido, en cuanto dejas de escribir (o sales del campo) aparece bajo los campos «… non è nel database; forse …» (… no está en la base de datos; quizá …). Es solo un aviso: no detiene Intro.

**País desconocido y portátiles.** Bajo los campos puede aparecer también «paese sconosciuto: controlla il nominativo» (país desconocido: comprueba el indicativo), cuando cty.dat no lo reconoce, y «già collegato come IK1ABC alle 12:34» (ya comunicado como IK1ABC a las 12:34), cuando la estación ya está en el log con o sin /P, /QRP, /M o /A. Se desactivan en **Tasto Invio** (Tecla Intro) (capítulo 15).

Después están los **avisos suaves**, que piden un segundo Intro:

- localizador distinto del conocido para ese indicativo (fuera de los concursos VHF; en VHF ver más abajo);
- número de serie mucho más alto que los recibidos en las últimas dos horas (hacen falta al menos 10 QSO);
- frecuencia fuera de todas las bandas («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz está fuera de todas las bandas: en el log iría a …)).
- reporte imposible (p. ej. 95);
- indicativo que se ha quedado a medias (p. ej. «IK8?»);

- IOTA: referencia que no existe en la lista, de otro país DXCC distinto del indicativo, o distinta de la que consta para ese indicativo (del log, de la call history, de un spot del cluster o del país).

Al primer Intro aparece el aviso (en amarillo, con «Invio di nuovo per registrare» (Intro otra vez para registrar)); al segundo Intro el QSO se registra.

**Concursos VHF: localizador por confirmar.** En los concursos con intercambio de localizador (de 50 MHz para arriba), si el localizador recibido no coincide con el del QSO anterior con la misma estación en este log, de la call history o de las bases de datos (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), antes de registrar aparece una pequeña pregunta, por ejemplo «JN61FW atteso (call history): registro JN61FX?» (se esperaba JN61FW (call history): ¿registro JN61FX?). **Intro** = Sí, el QSO se registra con el localizador escrito; **Esc** = No, se vuelve al campo del localizador para corregirlo. Si la estación se conoce en varios cuadrados y el localizador escrito es uno de ellos, no pregunta nada. Las distancias inusuales no se señalan durante el tráfico, solo en la verificación del reglamento.

**Localizador y país.** Si en esa cuadrícula no se conocen estaciones de ese país, bajo los campos aparece por ejemplo «JN41: qui non si conoscono stazioni DL» (JN41: aquí no se conocen estaciones DL). No detiene Intro; en los concursos vía Luna no está.

**Localizador nunca oído.** Si registras con el localizador todavía en gris, es decir, propuesto por el programa, el QSO queda marcado «(loc. non confermato)» (loc. no confirmado). Para confirmarlo pasa por el campo con Espacio, Tab o Intro antes de registrar; después, usa **Locatore confermato** (Localizador confirmado) (Ctrl+botón derecho en el QSO) o quita la marca en **Modifica QSO** (Modificar QSO). La marca queda en tu log: no sale en los archivos que se envían.

### IOTA: grupo y multiplicador en el otro modo

En los concursos con el campo IOTA (RSGB IOTA):

- cuando el campo tiene una referencia, en la primera línea bajo los campos aparece **referencia · nombre del grupo** (p. ej. «EU-017 · Eolie (Aeolian) Islands»); hace falta la lista IOTA en la carpeta `dati` (capítulo 2);
- escrito el indicativo, el campo IOTA vacío se rellena solo con la referencia esperada: primero la del log del concurso, luego la call history, luego el último spot del cluster con la referencia en el comentario, por último el país DXCC si coincide con un solo grupo IOTA (p. ej. G = EU-005). Si la corriges, queda la tuya;
- en amarillo los avisos: referencia inexistente, de otro país DXCC, distinta de la esperada;
- en los concursos en que el mismo multiplicador cuenta por banda **y por modo** (IOTA: CW y SSB), si la referencia está trabajada en un modo y no en el otro aparece por ejemplo «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 trabajada en CW en 20 m, falta en SSB): es el momento de pedir un QSY a fonía, o de acordarse cuando la estación pase a SSB.

### Comandos en el campo del indicativo

Escribe y pulsa Intro:

| Escribe | Sucede |
|---|---|
| una frecuencia en kHz (p. ej. `14025.3`) | QSY a esa frecuencia |
| una frecuencia inferior a 1000 (p. ej. `025.3`) | QSY en la misma banda: se mantienen los MHz actuales |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | cambio de modo |

### Duplicados, multiplicadores y puntuación

La puntuación se recalcula sola con cada QSO, modificación o borrado. Los duplicados quedan en el log con «(dupe)» y valen cero.

**Estaciones /MM en el CQ WW (CW, SSB y RTTY).** Las marítimas móviles no tienen país: valen solo como multiplicador de zona, nunca como país, sin avisos. La zona es la que recibes (no se propone la del indicativo de casa y no se compara con cty.dat); los puntos se cuentan por el continente de esa zona (I2XYZ/MM en zona 15 vale 1 punto para un italiano, no cero como el mismo país). Las zonas a caballo entre dos continentes (20, 28, 40) y una /MM sin zona valen como otro continente. En el WPX /MM no cambia el prefijo. El número de serie enviado es el más alto ya enviado + 1, por lo que tras un borrado no se repite. Único o desde 001 en cada banda lo decide el reglamento del concurso (IARU R1 VHF/UHF/µW y casi todos los concursos VHF por km: por banda; Field Day di Ferragosto: único). En algunos concursos depende de la **categoría**: en el CQ WPX multi-two y multi-multi, en el ARI DX y en el Russian DX multi-multi, en el OK-OM DX multi-two y en el Trans-Tasman multi-multi vuelve a empezar desde 001 en cada banda, en las demás categorías es único. La elección se ve en **Impostazioni › Dati e categoria di questo contest** (Configuración › Datos y categoría de este concurso), fila «Progressivo» (Número de serie).

### Corregir el log

| Acción | Cómo |
|---|---|
| Modificar un QSO | doble clic en la fila, o **Modifica › Modifica QSO selezionato (o l'ultimo)** (Editar › Modificar QSO seleccionado (o el último)) |
| Borrar un QSO | Supr en la fila, o **Modifica › Cancella QSO selezionato** (Editar › Borrar QSO seleccionado); el programa pide confirmación |
| Deshacer la última modificación | **Ctrl+Shift+Z**, o **Modifica › Annulla ultima modifica al log** (Editar › Deshacer última modificación del log) |
| Borrar la línea de entrada | **Alt+W** |
| Asignar a un indicativo el país correcto | Ctrl+botón derecho en el QSO del log, **… è di…** (… es de…) |

**Antes de borrar** una ventana dice qué QSO es y qué pierdes (multiplicadores y puntos): **Cancella (C)** (Borrar (C)), **Non contare, X-QSO (N)** (No contar, X-QSO (N)), **Annulla (A)** (Cancelar (A)). Intro y Esc cancelan. La pregunta se desactiva en **Modifica › Chiedi prima di cancellare** (Editar › Preguntar antes de borrar).

La ventana **Modifica QSO** (Modificar QSO):

| Casilla | Qué hace |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Hora UTC (aaaa-mm-dd hh:mm:ss)) | hora del QSO |
| Frequenza (Frecuencia) | en kHz (14025.0) o en MHz (14.025); la banda se recalcula a partir de la frecuencia |
| Modo | modo del QSO; al pasar de CW a SSB los reportes estándar 599 se convierten en 59, y viceversa, también en el intercambio enviado |
| Nominativo (Indicativo) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Recibido: RST, Recibido: Locator, …) | una casilla por cada elemento del intercambio del concurso (como los campos separados del ADIF: RST_RCVD, SRX, GRIDSQUARE…); si el QSO tiene valores de más aparece **Ricevuto: altro** (Recibido: otro) |
| RST inviato (RST enviado) | si lo cambias y no tocas el intercambio enviado, también el intercambio se actualiza (RST_SENT en el ADIF) |
| Progressivo inviato (Número de serie enviado) | si cambias el número y no tocas el intercambio enviado, también el intercambio se actualiza |
| Scambio inviato (Intercambio enviado) | tal como aparece en el Cabrillo (p. ej. 599 015) |
| Trasmettitore (Transmisor) | solo en las categorías con dos señales: quién hizo el QSO, TX1 o TX2 (run o mult); es la última columna del Cabrillo |
| Registrato col CAT perso (Registrado con el CAT perdido) | solo en esos QSO: quita la marca después de comprobar banda y frecuencia |
| Locatore non confermato (Localizador no confirmado) | solo en esos QSO: quita la marca si lo has oído de verdad; al cambiar el localizador se quita sola |

Se modifica una copia: el QSO del log cambia solo con OK. Si la hora, la frecuencia o el número de serie no son válidos, la ventana sigue abierta y dice qué falla; un dato imposible (zona 82, provincia que no existe) se puede mantener con **Salva lo stesso** (Guardar igualmente). Deshacer vale para las inserciones, modificaciones y borrados hechos desde que se abrió el log; una serie de QTC guardada junta se quita de una sola vez, y lo mismo una importación. En multioperador deshace solo lo que has hecho en este PC, y llega también a los demás puestos. **Non contare (X-QSO)** (No contar): la casilla de la ventana de edición (botón derecho en la fila), o la opción del menú Modifica, mantiene el QSO en el log con 0 puntos y sin multiplicadores; la fila muestra «(non conta)» y en el Cabrillo sale como `X-QSO:`, así el corresponsal no figura como «no está en el log». La estación se puede volver a trabajar. Las líneas `X-QSO:` de un Cabrillo importado tampoco cuentan. En los archivos EDI sale como línea `ERROR`: 0 puntos, se mantienen la hora y el número que has enviado.

**Este indicativo es de…** Si cty.dat asigna a una estación el país equivocado (una expedición, un indicativo especial), botón derecho en el spot y **… è di…** (… es de…), o bien Ctrl+botón derecho en el QSO del log: busca el país y, si hace falta, escribe zona CQ e ITU. Vale también con /P, /M y /QRP, para todos los concursos; puntos y multiplicadores se recalculan enseguida. Con **Togli l'eccezione** (Quitar la excepción) vuelve a estar como en cty.dat.

### Horas de actividad y pausas (Ctrl+O)

Muchos reglamentos limitan las horas de actividad del operador único: CQ WPX 36 horas de 48, WAE 36 de 48, ARRL 10 m 36 de 48, Sweepstakes 24 de 30 (todas las estaciones), ARRL RTTY Roundup 24 de 30 con dos pausas como máximo, NAQP 10 de 12, IOTA 12 de 24 en la categoría de 12 horas, CQ WW y WPX «Classic» 24 de 48, VHF «6 horas» en dos periodos como máximo. CQ WW, ARRL DX e IARU HF no tienen límites. **Visualizza › Ore di attività e pause** (Ver › Horas de actividad y pausas) (Ctrl+O) muestra, para la categoría elegida en *Dati e categoria di questo contest* (Datos y categoría de este concurso):

- las reglas: horas máximas, pausa mínima, número máximo de pausas o de periodos, regla de los 10 minutos y cambios de banda por hora en multi, con la fuente del reglamento (los límites aún no confirmados se marcan como provisionales);
- en grande las horas usadas, las que quedan (verde, naranja por debajo de 30 minutos, rojo cuando se han acabado), la pausa en curso y cuánta pausa debes hacer todavía para llegar al final;
- la línea de tiempo del concurso: actividad en azul, pausas válidas en verde, huecos demasiado cortos (que cuentan como actividad) en naranja, pausas declaradas encima de la barra, «ahora» en rojo;
- la lista de los tramos sin QSO, con los que valen como pausa y los que no;
- los consejos: a qué hora se acaban las horas si operas sin parar, cuántas pausas quedan, las horas del día con menos QSO hasta ahora (las mejores para parar).

**Cómo se cuentan.** Como hacen los log checkers, cada minuto con al menos un QSO (o un QTC en el WAE) es actividad; una serie de minutos sin QSO es una pausa válida solo si llega a la duración mínima, si no cuenta como actividad. Entre dos QSO deja por tanto un minuto más que el mínimo: para una pausa de 60 minutos, tras un QSO a las 12:00 el siguiente a las 13:01 o después (12:00 → 13:00 deja solo 59 minutos libres). El tiempo antes del primer QSO y después del último es pausa; en el Stew Perry también esos minutos cuentan como actividad si el hueco es más corto de 30 minutos. En el ARRL RTTY Roundup solo valen las dos pausas más largas. Si superas el límite, el programa dice desde qué hora y cuántos QSO corren el riesgo de no contar (muchos reglamentos cuentan solo las primeras horas). Es solo un aviso, salvo en las categorías VHF de 6 horas (aquí abajo): puedes seguir registrando y los QSO de más quedan en el log y en la puntuación (también en el Sweepstakes, 24 horas de 30): decide el log checker.

**Categorías VHF de 6 horas** (Trofeo ARI 59 y 60, Marconi 59, IARU 6H y similares). La cuenta empieza con el primer QSO y no se elige: vale la primera pausa suficientemente larga, medida de un QSO al otro. Aquí los QSO hechos después de las 6 horas quedan en el log pero valen 0 puntos. En el Marconi las 6 horas son seguidas, pausas incluidas. Donde las horas se cuentan banda por banda (Trofeo ARI, Marconi, IARU 6H), también la ventana y los avisos cuentan cada banda por separado: la ventana muestra la banda en uso, o la del último QSO, y escribe cuál es. En la verificación del reglamento la banda va al principio de la línea, p. ej. «2 m: …».

**Puntuación Classic.** Si en la categoría está el overlay CLASSIC (CQ WW, CQ WPX), bajo la puntuación aparece «Classic (prime 24 h di attività)» (Classic (primeras 24 h de actividad)) con la puntuación de solo las primeras 24 horas de actividad, contadas como arriba con pausas de al menos 60 minutos: el reglamento dice que, si el log tiene más, cuentan solo las primeras 24. Si las has superado, la fila dice desde qué hora los QSO no cuentan para el Classic; la puntuación normal sigue siendo la de todo el log. La misma fila está en el resumen y en la verificación del reglamento.

**FT4 Field Day, categorías de 12 horas.** En «Tiempo» elige 12-HOURS: el programa cuenta por sí solo las 12 horas de reloj UTC con más puntos, aunque no sean seguidas; junto a la puntuación lees por ejemplo «(12/20 h)».

**Pausas declaradas.** «Inizio pausa» (Inicio de pausa) y «Fine pausa» (Fin de pausa) marcan la pausa que estás haciendo; «Aggiungi pausa…» (Añadir pausa…) escribe una a mano (`gg/mm hh:mm - gg/mm hh:mm`, o solo `hh:mm - hh:mm`, con una nota después del punto y coma). El programa dice si es válida, si es demasiado corta o si dentro hay un QSO. Cuentan siempre los minutos sin QSO del log: declarar la pausa sirve para seguirla. El inicio del concurso se obtiene del reglamento y del primer QSO; con «Cambia inizio…» (Cambiar inicio…) lo eliges tú. En los concursos por jornadas o por veladas el inicio escrito a mano vale solo para su jornada, la de ese día con la hora más cercana: las demás bandas y las demás veladas mantienen su horario. **QSO de prueba.** A la hora de inicio, si en el log hay pocos QSO (30 como máximo) hechos en las tres horas anteriores, el programa pregunta si los archiva y empieza de nuevo desde 001; una copia completa del log queda en la carpeta de los logs, en un archivo `.prova-….yalog`. La ventana no toma el foco, así que puedes seguir escribiendo. Si el reglamento no indica la hora, la pregunta aparece solo después de elegirla con «Cambia inizio…».

**Pausa en curso.** En los concursos con un límite de horas, tras 10 minutos sin QSO junto al reloj aparece por ejemplo «Pausa 0:42, valida alle 04:01» (Pausa 0:42, válida a las 04:01); cuando vale pasa a «già valida» (ya válida). Si vuelves a empezar en los últimos 20 minutos antes de que valga, y esa pausa te hace falta, el programa avisa y la orden no sale: repítela para volver a empezar, Esc para seguir en pausa. Si ya estás llamando no pregunta nada.

**Tiempos en la banda.** Si tu categoría tiene la regla de los 10 minutos o un máximo de cambios por hora, junto al reloj lees «20 m: libero alle 14:13» (20 m: libre a las 14:13) y «cambi 9/10» (cambios 9/10): vale también para los monooperadores (por ejemplo en el EUHFC, donde cuenta también el cambio de modo). En naranja estás en el límite, en rojo un QSO ahora va contra la regla; si te desplazas demasiado pronto un aviso dice por qué. Con un solo PC la transmisión no se bloquea; con varios puestos en red sí, salvo el micrófono (capítulo 12, **TX VIETATO** (TX PROHIBIDO)).

Las dos cuentas y sus avisos se desactivan en la ventana de las horas de actividad (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** El reglamento permite como máximo 10 minutos desde el primer QSO en 160, luego 10 de pausa; un QSO en otra banda cierra la sesión. Junto al reloj está la cuenta atrás («160 m: hasta las 18:42» o «160 m: pausa hasta las 18:53»), con un aviso 2 minutos antes del final. Un QSO durante la pausa se puede registrar, pero el programa avisa; lo dice también si pasas a los 160 m antes de que termine la pausa. El número MDXC recibido se escribe en el tercer campo: vale 10 puntos (20 para IQ e IY).

Cuando quedan 30 y 10 minutos de actividad, y cuando se acaban, aparece un aviso en la barra inferior (se desactiva en la misma ventana).

**PC despierto.** Durante el concurso, con el log abierto, el PC no entra en suspensión y la pantalla permanece encendida; terminado el concurso, o cerrado el programa, todo vuelve a estar como antes. Por defecto está activado y se desactiva en esta ventana. En Linux hace falta `systemd-inhibit`, en Mac `caffeinate`, normalmente ya presentes; en Linux y Mac todavía no se ha probado.

**Reloj.** Al arrancar y luego cada hora el programa pide la hora a un servidor NTP (pool.ntp.org, después time.google.com) y avisa si el reloj del PC se equivoca en más de 2 segundos, diciendo en cuánto: sincroniza la hora en el sistema operativo, mejor antes del concurso, porque las horas de los QSO vienen del PC. La hora del PC no se cambia. El control se desactiva, o se repite enseguida, en la ventana de las horas de actividad; si no hay red o el puerto UDP 123 está cerrado, el programa lo dice una vez: compara la hora a mano.

### Verificación del reglamento y QSO por revisar

**File › Verifica del regolamento** (Archivo › Verificación del reglamento) controla el log antes del envío: categoría, potencia enviada en el intercambio por encima del máximo de la categoría (ARRL DX desde fuera de W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Potencia enviada 1000 W, categoría LOW (máx. 100 W))), QSO no admitidos o fuera de segmento, horas de actividad y pausas, puntuación Classic si se ha declarado, regla de los 10 minutos y cambios de banda (contados por transmisor, y también por modo donde el reglamento lo dice), números de serie que no crecen, dónde y cuándo enviar el log. Debajo está la lista de los **QSO da rivedere** (QSO por revisar), uno por fila con el motivo:

- indicativo que no está en MASTER.SCP (para /P, /MM y similares vale también el indicativo de casa): «unico, non in MASTER.SCP» (único, no está en MASTER.SCP) si lo has trabajado una sola vez, si no cuántas veces;
- sin MASTER.SCP cargado, todos los indicativos únicos;
- zona CQ o ITU distinta de la esperada: de la call history, o de cty.dat en los países con una sola zona (para EE. UU., Canadá, Rusia asiática, Australia, Brasil y los otros países con varias zonas solo de la call history). Las /MM del CQ WW no se comparan.
- concursos VHF (salvo los que son vía Luna): distancia por encima del máximo plausible para la banda y el modo, «spesso un locatore copiato male» (a menudo un localizador mal copiado). Máximos en fonía y CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 y 9 cm 1000, 6 y 3 cm 900, 24 GHz 600, ondas milimétricas 400–200; con FT8/FT4 y meteor scatter (MSK144, JT6M, FSK441) algo más (2 m: 2500 y 2400 km). Los 6 m (Es, F2) no se controlan.
- ARRL 160 m: sección ARRL/RAC que no coincide con el área del indicativo (p. ej. W1ABC que pasa STX; KH6 = PAC, KL7 = AK, KP4 = PR o VI, VE3 = ONE/ONN/ONS/GH). Durante el QSO el mismo aviso aparece bajo los campos («— accettata come scritta» (aceptada tal como está escrita)) y el QSO se registra tal cual: en EE. UU. se puede operar fuera de la propia área, el portátil «W1ABC/5» vale por el área 5.
- valor aceptado fuera de la lista (p. ej. «sezione QQQ non in elenco» (sección QQQ no está en la lista), o un powiat del SP DX RTTY que no está en la lista oficial);
- QSO registrado con el CAT perdido: «controlla banda e frequenza» (comprueba banda y frecuencia);
- QSO hecho en multioperador mientras la regla prohibía transmitir: «controlla i cambi di banda» (comprueba los cambios de banda) (capítulo 12);
- modo que el concurso no contempla: 0 puntos;
- banda, o modo en esa banda, que el reglamento no admite;
- QSO por completar, con lo que falta, y QSO hechos después del final del concurso;
- localizador no confirmado, y localizador que no cuadra con el país;
- reporte imposible e indicativo incompleto;
- país desconocido, y misma estación trabajada con y sin /P, /QRP, /M o /A;
- zona, provincia, sección, isla o localizador distintos de los que la misma estación ha pasado en los otros QSO: «Zona 04, en los otros QSO 05»;
- indicativo trabajado una sola vez y casi igual a otro comunicado varias veces: «parecido a K5ZD, comunicado 3 veces».

**ARRL 10 m, intercambio mixto.** W/VE y XE (también KH6 y KL7) pasan estado o provincia, los DX un número de serie. Si un DX pasa una sigla o un W/VE/XE pasa un número, el QSO se registra como está escrito, con un aviso bajo los campos («… — accettato come scritto» (… — aceptado tal como está escrito)) que no bloquea; la verificación del reglamento dice cuántos hay. El QSO vale sus puntos; un número en lugar del estado no da multiplicador, mientras que para un DX el multiplicador sale igualmente del indicativo.

**QTC del WAE.** La verificación y las comprobaciones del Cabrillo dicen también si un QTC que has enviado es distinto del QSO tal como está ahora en el log («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (enviado «0648 DL1ABC 12», en el log ahora «0648 DL1ABD 12»)), o si ese QSO ya no está. En el archivo queda el QTC tal como se envió de verdad.

**Doble clic** en una fila abre **Modifica QSO** (Modificar QSO); tras OK la lista se actualiza. Los indicativos correctos quedan como están: la lista sirve para revisarlos, no quita nada.

En el WAE sigue la lista de los **QTC da rivedere** (QTC por revisar), una fila por serie: hora fuera del periodo del concurso; indicativo de una fila recibida que no está en MASTER.SCP (si está cargado); serie incompleta (menos filas de las declaradas en «n/m») o fila sin hora, indicativo o número; numeración de las propias series saltada, repetida o hacia atrás, y serie de la misma estación recibida dos veces; más de 10 QTC con la misma estación; QSO comunicado a la propia estación; QTC en la dirección no admitida (EU-EU, o DX-DX en CW/SSB).

## 6. Macros F1–F12

Las teclas F1–F12 (o los botones a la derecha de la línea de entrada) envían la macro del modo actual: CW, RTTY (también PSK y los demás modos digitales) o el mensaje de voz en SSB, FM y AM. En el botón aparece la etiqueta de la macro.

**Botón derecho sobre un botón**: se abre una ventanita con el mensaje de esa tecla, en el modo y en la serie en uso; **Tutte le macro…** (Todas las macros…) abre la ventana completa.

**Mensajes distintos en S&P.** Cada tecla puede tener un mensaje propio para S&P, en CW, RTTY y fonía. Es opcional: si está vacío, en S&P vale el de RUN, y por defecto están todos vacíos. Para escribirlo pasa a S&P y pulsa el botón derecho sobre el botón: **Messaggio di RUN…** (Mensaje de RUN…) abre el de RUN, **Togli la versione S&P** (Quitar la versión S&P) vuelve al mensaje común. Los botones con un mensaje S&P están en *cursiva*. Si F1 en S&P tiene un mensaje sin «CQ» (por ejemplo `QRL?`) no pasa a RUN. Los mensajes de los QTC son una sola serie.

### Macros por defecto

| Tecla | CW | RTTY | SSB (etiqueta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Intercambio) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mi indicativo) |
| F5 | `!` | `!` | Suo call (Su indicativo) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** es un mensaje sin tecla: lo envía ESM cuando falta solo el localizador. En CW y RTTY se escribe en **Controlla i messaggi** (Comprueba los mensajes) (aquí abajo) o en la ventana de los mensajes, línea **ESM: manca il locatore** (ESM: falta el localizador); en fonía es un archivo WAV, que se elige ahí.

### Comprueba los mensajes

Cada vez que empiezas un concurso nuevo, después de los datos básicos, se abre **Controlla i messaggi** (Comprueba los mensajes). Hay una pestaña por cada modo del concurso: a la izquierda cómo está escrito cada mensaje, a la derecha cómo saldrá al aire, con un indicativo de ejemplo. Aquí no se transmite nada.

- Los problemas se marcan con ⚠: CQ vacío o sin tu indicativo, intercambio vacío o ausente, orden entre llaves no reconocida, archivo WAV que ya no está.
- En CW y RTTY corrige el texto ahí mismo; en fonía **▶** reproduce el archivo, sin PTT.
- En los concursos con localizador la última línea, **ESM**, es el mensaje «LOC?».
- **Vanno bene, comincia** (Están bien, empezar) (también Intro) guarda; **Tutte le macro…** (Todas las macros…) abre la ventana completa; **Chiudi senza cambiare** (Cerrar sin cambiar) lo deja todo como estaba.

### Variables

| Variable | Se convierte en |
|---|---|
| `*` o `{MYCALL}` | tu indicativo |
| `!` o `{CALL}` | el indicativo del campo |
| `#` o `{NR}` | el número de serie que se envía (3 cifras) |
| `{EXCH}` | el intercambio que se envía según el concurso; el reporte es el de la casilla **RST tx** |
| `{LOC}` | tu localizador |
| `{WIPE}` | no transmite: borra la línea de entrada |
| `{SPOT}` | no transmite: envía al cluster el spot del indicativo del campo en la frecuencia actual |
| `{LOG}` | registra el QSO después del mensaje, en CW, RTTY y fonía. Con el intercambio incompleto no transmite y avisa; con el campo del indicativo vacío solo envía el mensaje |
| `<` y `>` (solo CW) | velocidad +2 o −2 WPM desde ese punto; al final del mensaje vuelve a la elegida con RePág / AvPág, aunque la hayas cambiado entretanto |
| `{CR}` (solo RTTY) | salto de línea en ese punto |

En CW 599 se convierte siempre en 5NN; en el número de serie los ceros y los nueves se abrevian según **Numeri tagliati in CW** (Números abreviados en CW) (capítulo 15). Las zonas y los demás campos quedan siempre en cifras: en el CQ WW se envía «5NN 15», incluso cuando el número de serie del QSO es el mismo número que la zona. En el ARRL DX desde fuera de W/VE la potencia se envía exactamente como la escribes en *Potenza (W)* (Potencia (W)) de los datos de la estación («5NN 100», «5NN 1000»): nada de 1K o KW automáticos ni números abreviados; si prefieres «KW» o «1TT» escríbelos en las macros.

Las macros de serie no tienen `{LOG}`: para usarlo escríbelo al final del mensaje de saludo, por ejemplo F3 = `TU * {LOG}`. Con ESM encendido el QSO se registra igualmente una sola vez.

### Salto de línea automático en RTTY

En la sección RTTY de la ventana de macros está **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Salto de línea automático — Salto de línea antes y después de cada macro RTTY (recomendado)), activada por defecto. Cada macro empieza en una línea nueva y termina con un salto de línea, como en MMTTY y en los programas de concurso: quien recibe ve cada pasada en su propia línea. Desactivada, se transmite solo el texto seguido de un espacio.

### Importar las macros de N1MM

**File › Importa › Macro N1MM (.mc)…** (Archivo › Importar › Macros N1MM (.mc)…) lee uno o varios archivos `.mc`. Se usan las teclas F1–F12 de las dos secciones, RUN y S&P; las teclas S&P iguales a las de RUN no se copian. El grupo se deduce así: archivos con WAV o con «SSB» en el nombre → mensajes de voz; «Digi» o «RTTY» en el nombre, o `{TX}` en el texto → RTTY; en otro caso CW. Las variables de N1MM se convierten (`{SENTRST}` → 599, `#` → `{NR}`); las que YA-CONTEST no conoce se eliminan.

## 7. CW

### Transmisión

El manipulador se elige en **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Configuración › Radio, manipulador y audio › Manipulación CW):

| Opción | Cómo transmite |
|---|---|
| none | ningún manipulador |
| winkeyer | WinKeyer en el puerto elegido; velocidad, peso y tiempos del PTT (de la banda en uso) vienen de YA-CONTEST |
| dtr / rts | línea DTR o RTS de un puerto serie (también el mismo del CAT, con el puente interno) |
| audio | tono CW hacia la entrada de audio de la radio, que se queda en USB/AM/FM; los mensajes pulsados uno tras otro se ponen en cola |
| cat | el CW lo genera la radio vía CAT, si Hamlib lo permite |

Con DTR/RTS, si el PTT usa la misma línea que el manipulador, no se usa un PTT separado.

**Velocidad.** RePág / AvPág: ±2 WPM, en seguida también en el manipulador (de 10 a 60 WPM). La velocidad queda guardada. En las macros `<` y `>` la cambian durante un tramo; si pulsas RePág o AvPág durante ese tramo, la diferencia se mantiene.

**CW vía CAT.** La velocidad de YA-CONTEST va también al manipulador de la radio, si acepta el comando; si no, queda la ajustada en la radio. Las **Yaesu** (p. ej. FTDX10, FT-891) solo transmiten palabras enteras: lo que escribes en el teclado CW sale con el espacio, o tras una breve pausa, y cada palabra espera el final de la anterior. Las Icom, Kenwood y Elecraft aceptan también una letra cada vez. **Teclado CW vía CAT** (Configuración › Radio, manipulador y audio) permite elegir: automático, letra a letra, por palabras enteras. Si algo no funciona activa **Registro detallado**: el archivo `dettaglio.log` en la carpeta de diagnóstico dice qué ha salido, cuándo y con qué error.

**Peso.** **Peso del CW**: 50 = normal (raya = 3 puntos), más alto = signos más pesados, de 25 a 75. Vale para DTR/RTS, WinKeyer y audio.

**Esc** detiene en seguida la transmisión, esté donde esté el foco.

El texto transmitido aparece en rojo en el panel **Testo ricevuto** (Texto recibido), en una línea nueva, **carácter a carácter según sale** (con WinKeyer y con el manipulador en DTR/RTS; con el CW vía CAT todo al principio), cuando el panel es visible (CW con el decodificador activado). Si interrumpes con **Esc** ves hasta dónde ha llegado.

### Teclado CW (Ctrl+K o Alt+K)

Solo en CW. **Ctrl+K** o **Alt+K** abre la pequeña ventana **Tastiera CW** (Teclado CW):

- al abrirla se activa el PTT (tras el control del multioperador y del amplificador);
- cada carácter que escribes sale en seguida (con el CW vía CAT de las Yaesu, cada palabra); borrar no recupera lo ya transmitido;
- **Intro**, o de nuevo **Ctrl+K** / **Alt+K**, cierra la ventana tras el último carácter en cola y libera el PTT;
- **Esc** detiene en seguida la transmisión y cierra, también mientras se espera la última palabra;
- el texto enviado aparece en rojo en el Testo ricevuto, según sale.

En RTTY **Ctrl+K** / **Alt+K** lleva en cambio el cursor al cuadro de texto libre (véase el capítulo RTTY).

Hace falta un manipulador CW configurado; en otro modo el programa dice «Tastiera CW: passa prima in CW» (Teclado CW: cambia primero a CW).

### Recepción: decodificador y cascada

Con **Decodificatore CW** (Decodificador CW) activado (por defecto), en modo CW el panel **Testo ricevuto** muestra el texto decodificado desde la entrada de audio de la radio, con la **cascada horizontal** encima. El decodificador procede de CWKey de IZ0JNY.

- El decodificador se engancha a la señal dentro del filtro CW leído de la radio (si la radio no lo comunica, el indicado en **Filtro CW della radio** (Filtro CW de la radio), por defecto 500 Hz) alrededor del **Pitch CW** (Tono CW) (por defecto 600 Hz) y la sigue.
- **DeepCW** (red neuronal de e04, adaptada por IZ0JNY) copia mucho mejor las señales débiles y con QSB, con unos 2 segundos de retraso en el texto; velocidad y enganche siguen siendo los del decodificador clásico. No está en el paquete para Windows 7.
- La línea de estado del panel indica velocidad (con «~» mientras no está enganchado), frecuencia decodificada, tono, SNR y si DeepCW está activo.

**La cascada CW.** El tiempo corre de izquierda a derecha (el presente a la derecha), la frecuencia está en vertical. La franja de la señal decodificada está resaltada y debajo aparecen las letras decodificadas, alineadas con los signos.

| Ratón | Efecto |
|---|---|
| clic en una traza | con la radio conectada, la radio se desplaza sobre la señal, que cae en el pitch (batido cero); sin radio, el decodificador se desplaza a esa frecuencia |
| clic derecho en una traza | split: la frecuencia de transmisión va a la señal pulsada, la recepción se queda donde está; clic derecho en la línea del pitch = split apagado |
| rueda | segundos visibles (de 3 a 20): menos segundos = desplazamiento más rápido y signos más anchos |
| Ctrl + rueda | intensidad |
| Shift + rueda | blanco de las señales fuertes: a 0 la escala se detiene en el verde |

El menú desplegable en el título del panel elige los segundos visibles: 3, 5, 8, 10, 15, 20 s (por defecto 10); la elección se conserva.

El texto decodificado no muestra las horas; con las horas UTC va al archivo `log/decodifica_AAAAMMGG.txt`.

**Indicativos desde el decodificador.** El programa lee el texto decodificado y saca el indicativo incluso cuando llega «pegado», como pasa con las señales reales: en «CQCQW3RJ W3R J W3RJ» separa el CQ pegado delante, vuelve a unir los trozos partidos («W3R J» → W3RJ) y se queda con la forma repetida más veces. Un indicativo vale si ha llegado dos veces o después de CQ, TEST, DE o QRZ; el MASTER.SCP, la call history y el log lo confirman (uno que las bases de datos no conocen debe estar repetido y además después de CQ). Cuando lo reconoce, el indicativo se vuelve **verde** en el texto recibido (el clic sobre «CQCQW3RJ» pone W3RJ en el campo), bajo el campo y arriba del check partial aparece **«Dal decodificatore: W3RJ (CQ)»** (Desde el decodificador) (clic = al campo) y en el bandmap nace un spot **SKM** en su frecuencia. En **S&P**, si el campo del indicativo está vacío, el indicativo va solo (casilla **Nominativo dal decodificatore** (Indicativo desde el decodificador), activada de serie; nunca para un duplicado); en **RUN** el campo no se toca: basta un clic. Tras un QSY de más de 150 Hz se empieza de nuevo.

**Skimmer de audio (banda de paso del receptor).** Con la casilla activada (de serie), el mismo audio de la radio va también a un skimmer que decodifica **a la vez todas las CW dentro del filtro** (de 200 a 3200 Hz de tono, hasta 8 señales, las más fuertes primero, separadas incluso solo 70 Hz), no solo la que está en el pitch. Los indicativos que llaman **CQ o TEST** (p. ej. «CQ IZ0JNY», «TEST IZ0JNY») o que se repiten van al bandmap como spots **SKM** (rombo azul claro, «SKM nn wpm»), en la frecuencia real: dial + (tono − pitch), invertido en CW-R. En HF quien responde a otra estación no va al bandmap; se cambia en **Filtri › Skimmer: anche chi è in QSO** (Filtros › Skimmer: también quien está en QSO) (capítulo 11). Para ver más conviene el filtro ancho (2,4–3 kHz): el filtro dedicado por defecto en CW es de 600 Hz, se ensancha con Ctrl+Shift+F o en la configuración (capítulo 10); mientras se transmite el skimmer no escucha y con cada QSY vuelve a empezar. La línea de estado del panel dice cuántos canales están abiertos y cuántos spots ha dado. Aguanta bien las señales limpias desde unos 5 dB sobre el ruido en 500 Hz (unos 10 dB en su canal de 31 Hz), incluso a 38 WPM; con QRM, QSB fuerte o manipulación manual irregular puede perder o equivocar caracteres, por eso solo vale lo que se repite o sigue a CQ/TEST.

**Decodificación guiada por MASTER.SCP y call history.** Con la casilla activada por defecto (Impostazioni › Radio, keyer e audio (Configuración › Radio, manipulador y audio), vale para CW y RTTY) los indicativos del decodificador y de los skimmers se comparan con los que se espera oír: MASTER.SCP/Master.dta, call history, indicativos ya en el log y los de la band map (estos dos últimos pesan más). La comparación tiene en cuenta los errores típicos del modo: en CW puntos y rayas intercambiados, perdidos o de más (E↔T, S↔H, H↔5), una E o una T espuria delante o detrás, un carácter partido o dos fundidos (W → AT), un carácter no reconocido «*»; en RTTY el cambio letras/cifras perdido (DLQABC → DL1ABC) y los bits erróneos del código; en ambos las palabras pegadas por el espacio perdido («DL1ABCTEST»). Varias copias del mismo indicativo con errores distintos se suman. Las reglas: un indicativo leído que ya está en una lista **no se cambia** salvo pruebas mucho más fuertes; uno con la forma correcta pero que no está en ninguna lista (una **estación nueva**) queda como está, con el **«?»**, y se corrige solo si el candidato ya está en el log o en la band map; un texto que no es un indicativo («TDL1ABC», «W*WP») se corrige solo si el candidato es claramente el más probable. El **texto recibido nunca se reescribe**: en el panel queda el decodificado; la propuesta «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Del decodificador: DL1ABC (CQ · leído TDL1ABC)) muestra al lado el texto leído; un indicativo **incierto** aparece con el **«?»** y más tenue, y en S&P va solo al campo únicamente si ha llegado igual varias veces sin correcciones (estación nueva), nunca si es una corrección incierta; en la band map un spot SKM incierto va en cursiva con «?» y «forse …» (quizá …, la alternativa más probable), uno corregido lleva «letto …» (leído …) en el comentario. En RTTY los indicativos llamados después de CQ/TEST/DE/QRZ o repetidos (también dentro de las palabras { } del Repeat Match) se resaltan y se proponen como en CW, pero el campo no se rellena solo. En los concursos que prohíben las bases de datos (p. ej. WRTC) se usan solo los indicativos del log. Medidas en el banco (`YaBench calls`, audio sintético con indicativos reales del MASTER.SCP, uno de cada cinco quitado de la lista como estación nueva): indicativos correctos en CW del 52 al 55 % (58 % con la band map), en RTTY con DeepRTTY del 66 al 68 % (73 % con la band map; a −12 dB del 24 al 34 %, 48 % con la band map), ningún indicativo correcto cambiado por uno erróneo y ninguna estación nueva estropeada; detalles en tools/bench/README.md.

## 8. RTTY

### Transmisión

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Configuración › Radio, manipulador y audio › Transmisión RTTY):

| Opción | Cómo transmite |
|---|---|
| afsk | tonos de audio (mark y space) hacia la radio, desde la tarjeta de sonido, el audio LAN o el TCI |
| fsk-dtr | FSK en la línea DTR de un puerto serie |
| fsk-rts | FSK en la línea RTS |
| fsk-uart | FSK desde un puerto serie a 45,45 baudios |

**Tono mark** (por defecto 2125 Hz; para radios antiguas se puede usar 1275) y **Shift** (por defecto 170 Hz) valen para la transmisión AFSK y para la recepción. Se cambian también desde la columna RTTY (más abajo, «Recepción»). Hamlib no da el tono mark de la radio: en FSK escribe aquí el mismo valor que en el menú de la radio.

**FSK en DTR/RTS y puerto compartido.** El puerto FSK es el elegido en **Porta FSK** (Puerto FSK); si está vacío, el del PTT por línea, si no el del CW en DTR/RTS (p. ej. una interfaz en COM2), si no el del CAT. Así FSK, CW y PTT pueden estar en el mismo puerto. Si se ha elegido FSK pero la línea o el puerto no están disponibles, el programa **no transmite** y lo indica: con la radio en RTTY el audio AFSK daría solo el mark.

**Ritardo PTT → RTTY** (Retardo PTT → RTTY) (por defecto 150 ms): antes del primer carácter. En AFSK se transmite el tono de mark, en FSK el PTT queda activado en mark; quien recibe se engancha y no pierde las primeras letras. En una banda con el preamplificador en el mástil el retardo no baja del mínimo elegido (capítulo 10). En FSK la radio emite en cuanto se cierra el PTT: ahí hace falta un secuenciador.

El texto transmitido aparece en rojo en el panel **Testo ricevuto** (Texto recibido), en una línea nueva, **según sale**: en FSK carácter a carácter tal como lo envía el manipulador, en AFSK siguiendo los tiempos de la transmisión (retardos del PTT, tono de mark, unos 165 ms por carácter a 45,45 baudios). Un mensaje AFSK pulsado mientras otro está en el aire espera su turno. Con **Esc** se detiene todo, mensajes en espera incluidos, y el eco se detiene donde se ha detenido la transmisión. En el archivo `decodifica_AAAAMMGG.txt` se marca `[TX]`.

### Texto libre RTTY

Debajo del texto recibido, solo en RTTY, hay un cuadro de 2–3 líneas para escribir texto libre, como la ventana de transmisión de MMTTY (una sola en pantallas pequeñas):

| Tecla | Qué hace |
|---|---|
| Intro, o el botón rojo **TX** del cuadro | transmite el texto escrito (con el salto de línea antes y después, si la casilla de las macros RTTY está activada) y vacía el cuadro |
| Shift+Intro | salto de línea dentro del cuadro, sin transmitir |
| Esc | vacía el cuadro |
| Ctrl+K, Alt+K | en RTTY llevan el cursor al cuadro |

**Transmitir mientras escribo** (opcional, ventana de las macros, sección RTTY): el PTT se activa con el primer carácter y las letras salen en seguida, sin esperar a Intro. **Intro** (o **TX**) cierra tras la última, **Esc** detiene todo; tras 20 segundos sin escribir la transmisión se cierra sola. Borrar no recupera lo ya transmitido. En FSK, cuando no escribes, salen los caracteres de reposo que mantienen enganchado a quien recibe; en AFSK el texto sale en grupos y en las pausas no hay tono.

### Recepción

En RTTY el panel **Testo ricevuto** muestra a la izquierda el texto del motor IonoTTY de OK2ZAW y a la derecha una **columna** con el espectro y la **cascada vertical**, la **cruz de sintonía**, los ajustes de RTTY y los mandos de **sintonía de la radio** (debajo de la cruz, o al lado si el panel es bajo). La línea de estado está en el título.

| Control | Qué hace |
|---|---|
| línea de estado | shift, centro del par de tonos (con el desplazamiento del AFC), SNR, enganchado / buscando, invertido, tono excluido |
| decoder: C (DeepRTTY) / A / B | qué decodificador se muestra; la elección se conserva de un arranque a otro (por defecto C) |
| AFC | el decodificador sigue el centro del par dentro de ±60 Hz (desactivado: ±20 Hz). Activado por defecto |
| ATC | nivela los dos tonos: el desvanecimiento selectivo (un tono que desaparece) no hace perder caracteres. Activado por defecto |
| { } | Repeat Match activado o desactivado. Activado por defecto |
| mark / shift | tonos en Hz: se escriben y se confirman con Intro, o bien flechas arriba/abajo y rueda (±5 Hz). El decodificador, la cascada, la cruz y el filtro de la radio los siguen |
| filtro (p. ej. 250 Hz) | ancho leído de la radio; clic = estrecho / ancho |
| Altre… (Otros…) | abre Impostazioni › Radio, keyer e audio (Configuración › Radio, manipulador y audio) |

AFC, ATC, { }, mark y shift se aplican en seguida y quedan guardados.

**Cruz de sintonía.** Como el XY scope de MMTTY: el mark dibuja una elipse horizontal (M) y el space una vertical (S). Con la sintonía correcta las dos elipses están rectas y forman una cruz; si se inclinan y se acortan, la señal está fuera de sintonía; si una desaparece, el shift es distinto o falta ese tono. La cruz usa los tonos ajustados, no los que sigue el AFC, así se ve cuánto falta.

**Sintonía de la radio.** Para quien usa la radio a distancia y no tiene delante el mando de sintonía: **−** y **+** desplazan la radio 1 kHz, 100 Hz o 10 Hz (si se mantienen pulsados, continúan), y la rueda sobre el panel, 10 Hz (con Mayús 100 Hz); la fila RIT desplaza solo la recepción, 10 Hz, y un clic en «RIT» lo pone a cero. **Centra** (Centrar) desplaza la radio hasta que la señal RTTY enganchada cae en los tonos ajustados. En todos los modos la rueda funciona también sobre la frecuencia de arriba: cambia la cifra que está bajo el ratón. Durante la transmisión la radio no se desplaza. Si el panel es demasiado pequeño, los botones no aparecen y queda la rueda sobre la frecuencia.

### Los tres decodificadores

| Decodificador | Qué es |
|---|---|
| A | decodificador de IonoTTY con el filtro de tonos **raised cosine** (−6 dB = baudios), como en 2Tone |
| B | decodificador de IonoTTY con suma móvil, ATC y sincronización bayesiana; resiste mejor el flutter y el desvanecimiento |
| C | **DeepRTTY**, red neuronal de e04: con mucho el mejor a 45,45 Bd y 170 Hz |

El decodificador C trabaja solo a 45,45 Bd con shift de 170 Hz. Si no funciona (shift distinto) o si un tono está excluido, con C elegido se muestra A. Si hay MASTER.SCP, el decodificador C lo usa para corregir los indicativos. En los PC sin AVX2 y con 1–2 procesadores el decodificador C trabaja en modo ligero (texto unos 4 s retrasado).

Medidas del banco de pruebas (diciembre de 2026, errores en los caracteres): con ruido blanco C no se equivoca hasta −6 dB y se equivoca un 2 % a −9 dB, mientras que A y B pierden el 4–14 % incluso con señal fuerte. El único caso en que A supera a C es una portadora CW a 60 Hz junto a la señal. El raised cosine baja el error medio de A del 16,1 al 15,4 %; en B lo empeora, por eso está solo en A.

### La cascada RTTY

Frecuencia en horizontal. Arriba el espectro (10 dB por división), debajo la cascada con la línea más reciente arriba. Las líneas naranjas son mark (continua) y space (discontinua), con una franja de ±0,8 baudios; los triángulos verdes muestran dónde el AFC persigue realmente la señal (cuando está enganchado y el SNR es de al menos 6 dB). Bajo el ratón dos líneas discontinuas muestran dónde irán mark y space al hacer clic, y la frecuencia en Hz. Abajo a la derecha: AFC, SNR, REV si la señal está invertida, ancho.

**Ancho.** Con tarjeta de sonido o audio LAN la ventana es de **600 Hz alrededor del par** (rueda: 600, 500, 350 Hz): la radio ya ha filtrado, los filtros RTTY son estrechos. El SDR hoy en RTTY sirve solo para el skimmer (capítulo 10), no para esta cascada.

| Ratón | Efecto |
|---|---|
| clic a medio camino entre las dos trazas | sintonía: mark y space se desplazan alrededor del punto pulsado |
| clic en un tono (mark o space) | lo **excluye** (silenciamiento al estilo 2Tone), útil con QRM en un tono: se decodifica con el otro |
| clic de nuevo en el tono excluido, o en el centro del par | el tono se recupera: de nuevo en ambos |
| clic derecho | tonos HAM: vuelve al mark y al shift de la configuración |
| rueda | ancho (hacia arriba = más estrecho) |
| Ctrl + rueda | luminosidad |
| Shift + rueda | contraste |

Ancho, luminosidad y contraste quedan guardados. El tono excluido aparece velado en gris con «✕» en la etiqueta; el silenciamiento vale para los decodificadores A y B.

### Repeat Match

Idea de 2Tone (G3YYD). En un concurso indicativos e intercambios se repiten («IC8TEM IC8TEM», «599 123 123»). Cuando una palabra vuelve, las copias se combinan: con A y B **bit a bit** (LLR de los bits), con C **carácter a carácter** (confianza de la red). La palabra combinada aparece **entre { }**, en azul claro, al final de la palabra mostrada, si es distinta de las recibidas justo antes. Cuentan las palabras de al menos 3 caracteres, buscadas entre las últimas 12.

### Texto pulsable, cifras y letras

| Ratón sobre el texto | Efecto |
|---|---|
| clic en una palabra | al campo del indicativo |
| Ctrl + clic en un indicativo | en espera: se trabaja tras el QSO en curso (ver abajo) |
| Shift + clic | todo el intercambio de la fila (ver abajo); si en la fila no hay intercambio, la palabra a un campo del intercambio |
| clic en un número, en un localizador de 6 caracteres, o en una palabra formada solo por las letras Q…P; con el indicativo ya escrito, también en una sigla sin cifras (KR, MA) | todo el intercambio de la fila, como Shift + clic |
| arrastrar | selecciona; el clic usa la selección |
| botón derecho sobre una palabra | letras ↔ cifras (p. ej. «TOO» → «599», «QPQ» → «101»); otra vez, vuelve a como se recibió |

Las palabras convertidas con el botón derecho aparecen en naranja.

**Borrar el texto.** En CW el **botón derecho** sobre el Texto recibido, y en RTTY el botón derecho lejos de las palabras, abre el menú **Borrar el texto**.

**Indicativos en espera.** Mientras trabajas una estación, **Ctrl + clic** en el indicativo de otra la pone en espera; en RTTY la línea está encima del texto libre. Cómo funciona está en el capítulo 5, «Indicativos en espera (Alt+A)».

**Intercambio de toda la fila.** Un clic en el intercambio rellena todos los campos de una vez, tomando una sola vez los valores repetidos: «599 123 123» → 599 y 123; «599 KR KR» → 599 y KR; «599 05 MA 05 MA» → 599, 05 y MA. Los indicativos, TU, DE, BK y las demás palabras de servicio se saltan. Si las repeticiones no coinciden («599 123 128») va al campo el valor más probable (el de la lista, luego el más repetido, luego el más cercano al número ya recibido de la misma estación) y bajo los campos aparece **«scambio incerto: Nr 123/128 — controlla»** (intercambio incierto: Nr 123/128 — comprueba), hasta que cambies los campos. Vale en todos los concursos RTTY y en los demás modos digitales.

**Cifras perdidas (FIGS perdido).** En RTTY un número puede llegar en letras: las diez letras de la fila superior (Q W E R T Y U I O P) son las cifras 1…0. Un valor enviado a un campo numérico (RST, número de serie, zona…) se convierte solo, pero únicamente si el resultado es plausible para ese campo (RST 5x9, zona CQ 1–40…). En los campos alfabéticos y en el indicativo no cambia nada. El valor va al primer campo del intercambio vacío (o con 599/59), saltando el RST.

### QTC en el WAE en RTTY

Con la sesión QTC abierta (Ctrl+Z) en recepción, las líneas del texto recibido rellenan solas la tabla, tanto con espacios (`0000 IC8TEM 999`) como con guiones (`0000-IC8TEM-999`) o con barras; el encabezado `QTC 43/8` rellena la serie.

Las líneas las busca una pequeña **red neuronal** que funciona en el PC, sin Internet: reconoce hora, indicativo y número incluso cuando un carácter está dañado o hay otro texto alrededor. Las líneas de las que está segura se ponen verdes, las demás **amarillas**: mira el texto y luego confirma con **OK** o pide **AGN**. Si la misma línea llega dos veces de forma distinta, sigue amarilla hasta que las dos copias coincidan.

> ⚠ Atención: Con muchos errores de recepción, incluso una línea verde puede estar mal: un carácter cambiado por otro posible (DL5JS → DL6JS) no se nota en el texto. En caso de duda, pide AGN. La red está entrenada con texto RTTY generado por ordenador, no con grabaciones del aire.

## 9. SSB, mensajes de voz y QTC

### Mensajes de voz como en WavPTT

En SSB, FM y AM las teclas F1–F12 reproducen un archivo WAV cada una, con el PTT activado. Una tecla pulsada durante la transmisión va **a la cola**: 50 ms de pausa y el PTT sigue activado. **Esc** interrumpe y vacía la cola.

En **Impostazioni › Macro e messaggi vocali…** (Configuración › Macros y mensajes de voz…), sección Fonia (Fonía):

| Casilla | Qué hace |
|---|---|
| Volume (Volumen) | logarítmico: 0 = silencio, 1 ≈ el archivo tal cual (por defecto), 50 ≈ ×32, 100 = ×1000; los picos por encima del máximo se limitan |
| Filtro | ninguno, 300–2700 Hz (por defecto), 500–2400 Hz, 500–2100 Hz: paso banda Butterworth de 4.º orden, después del compresor |
| Compressore (Compresor) | Spento (Desactivado), 3 (por defecto) … 13 dB: 2:1, los picos más fuertes bajan esos dB, después otros tantos dB de recuperación |
| Ritardo PTT → voce (ms) (Retardo PTT → voz (ms)) | espera entre la activación del PTT y el inicio del mensaje, 0–300 (por defecto 100) |

Para cada tecla, una fila **SSB F1…F12**:

| Elemento | Qué hace |
|---|---|
| Etichetta (Etiqueta) | el texto del botón |
| Testo (Texto) | recordatorio de lo que dice el mensaje |
| File WAV (Archivo WAV) | el archivo; con **…** lo eliges y se copia en la carpeta `WAV` del perfil |
| ▶ | escucha de prueba en la tarjeta de sonido predeterminada, sin PTT, con el volumen, el filtro y el compresor elegidos |
| ■ | detiene la escucha |
| composta (compuesta) | tras el archivo, el indicativo dicho letra por letra |
| registra | la tecla registra también el QSO, como `{LOG}`; vale también sin archivo WAV, si el saludo lo dices de viva voz |

**Voz compuesta.** En la carpeta `voce` del perfil (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Configuración › Macros y mensajes de voz… › Voz compuesta › Abrir la carpeta)) pon una grabación por letra y cifra: `a.wav` … `z.wav`, `0.wav` … `9.wav`, y `stroke.wav` para la barra «/». Un mensaje marcado «composta» dice el indicativo del campo con estas grabaciones.

> ℹ Nota: En Linux y macOS los nombres de archivo distinguen mayúsculas y minúsculas: usa minúsculas (`a.wav`).

**TCI.** Con **Audio e PTT via TCI** (Audio y PTT vía TCI) (capítulo 10) los mensajes van a la radio SunSDR/ExpertSDR vía TCI, PTT incluido, en lugar de salir por la tarjeta de sonido.

El botón F muestra abajo a la derecha `▶ Fn etichetta` (etiqueta) durante la transmisión. Si falta el archivo, el programa lo indica.

### Grabadora de QSO

En **Configuración › Radio, manipulador y audio… › Audio**, **Grabadora de QSO** guarda un fragmento de audio por cada QSO: de serie desde 10 segundos antes hasta 15 segundos después del registro en el log. Está apagada hasta que la enciendas. Toma el audio de la entrada elegida en la misma sección, o de la red en las radios en red.

Los archivos WAV están en una carpeta junto al log, unos 0,4 MB por QSO. Por encima del espacio máximo (de serie 2 GB por log) se borran los más antiguos. Para volver a escuchar: Ctrl+botón derecho en el QSO del log, **▶ Volver a escuchar este QSO**. La reproducción va a los auriculares del PC, nunca a la radio, y se detiene si transmites; si no arranca, elige la **Uscita per l'ascolto** (Salida de escucha) (aquí abajo).

### Reproducción de los últimos 30 segundos

¿No has entendido el indicativo o el número? Con **Riascolto degli ultimi 30 secondi** (Reproducción de los últimos 30 segundos) activado, en **Impostazioni › Radio, keyer e audio… › Audio** (Configuración › Radio, manipulador y audio… › Audio) (por defecto está desactivado), **Alt+Y** te deja volver a oír lo que acabas de recibir; si lo pulsas otra vez, para. **Alt+Shift+Y** lo guarda en un archivo. Lo mismo desde la marca **↺ 30 s** de la barra inferior: clic para volver a escuchar, botón derecho para guardar.

- El audio está solo en memoria hasta que lo guardes. Los archivos, `ascolto_…wav` con fecha, hora, indicativo, banda y modo, van a la carpeta de audio junto al log y no se borran solos.
- Tus transmisiones no están. Si transmites, la reproducción se detiene.
- Se oye por la **Uscita per l'ascolto** (Salida de escucha), es decir, por los auriculares del PC: elígela en la misma sección **Audio**. La reproducción no arranca si esta salida y la **Uscita (verso la radio)** (Salida (hacia la radio)) están las dos en «predefinito» (predeterminado), si son la misma tarjeta o tienen el mismo nombre, o si la tarjeta elegida ya no está. El mensaje «Riascolto fermo: …» (Reproducción detenida: …) dice el motivo. Vale también para los QSO grabados.
- Con la FI a 12 kHz, de la tarjeta de sonido no llega audio que volver a escuchar.

### Reducción de ruido en recepción (RNNoise)

> **IMPORTANTE — se escucha desde el PC, no desde la radio.** El audio limpio sale **solo por los auriculares o los altavoces conectados al PC** (la salida elegida en **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Configuración › Radio, manipulador y audio › Audio › Salida de escucha)). El altavoz y la toma de auriculares **de la radio** siguen dando el audio original, con todo el ruido: el programa no puede cambiarlo. Baja el volumen de la radio (o pasa los auriculares al PC), si no oirás los dos audios juntos, desfasados unas decenas de milisegundos. La primera vez que se activa, el programa lo recuerda con un aviso.

En SSB, AM y FM el programa puede limpiar el audio de recepción con **RNNoise**, una pequeña red neuronal para quitar el ruido de la voz (Xiph.Org, licencia BSD). Es una función de prueba, **desactivada por defecto**.

El recorrido es: audio de la radio (la misma **Ingresso (dalla radio)** (Entrada (desde la radio)) de los decodificadores, o el audio de red de la radio con **Audio dalla rete** (Audio desde la red)) → 48 kHz → RNNoise en trozos de 10 ms → mezcla con el original → **Uscita per l'ascolto** (Salida de escucha) del PC.

| Casilla (Impostazioni › Radio, keyer e audio › Audio) | Por defecto | Qué hace |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Reducción de ruido en SSB (red neuronal RNNoise)) | desactivada | activa la escucha limpia en los auriculares del PC |
| Uscita per l'ascolto (cuffie del PC) (Salida de escucha (auriculares del PC)) | predeterminada | la tarjeta o los auriculares del PC; **no** la tarjeta de sonido conectada a la radio (esa sirve para transmitir). Para volver a escuchar hay que elegirla, no dejarla en predeterminada |
| Miscela (% di audio ripulito) (Mezcla (% de audio limpio)) | 70 | 100 = solo audio limpio; 70 = 70 % limpio y 30 % original; 0 = solo original |
| Riserva audio (ms) (Reserva de audio (ms)) | 30 | margen entre entrada y salida: más alto = menos cortes pero más retardo (con el audio de red de la radio al menos 60) |

**Ctrl+Shift+N** (o un clic en `NR` en la barra inferior, o **Visualizza › Riduzione del rumore in SSB** (Ver › Reducción de ruido en SSB)) la activa y la desactiva.

**Solo en fonía.** En CW, RTTY y los modos digitales el audio pasa **tal cual**: la red toma las notas fijas por ruido y las quita (en las pruebas de 0 a −50 dB según el nivel, por tanto de forma imprevisible). Los auriculares del PC siguen sonando de todos modos.

> ℹ Nota: La tarjeta de entrada queda abierta también por los decodificadores CW y RTTY: Windows y macOS lo permiten siempre; en Linux hace falta PulseAudio o PipeWire (o el dispositivo ALSA «default» con dsnoop), si no uno de los dos no consigue abrirla y el programa lo indica.

**Qué esperar** (medidas con voz sintética filtrada 300–2700 Hz y soplido de la misma banda):

| Señal/ruido | Mezcla 70 % | Mezcla 100 % |
|---|---|---|
| 20 dB | soplido entre palabras −9 dB, voz sin cambios | soplido −16 dB, voz sin cambios, algún artefacto |
| 10 dB | soplido −10 dB, voz −2 dB, inteligibilidad sin cambios | soplido −26 dB, voz −2 dB, inteligibilidad algo más baja |
| 5 dB | soplido −10 dB, voz −4 dB | voz −6 dB: se pierden trozos de palabra |
| 0 dB | ninguna ventaja | quita también la voz (−14 dB) |

En la práctica: con señales **fuertes y medias** la escucha es mucho más descansada (el soplido entre las palabras desaparece); con señales **al límite** baja la mezcla o desactívala, porque la red puede quitar también la voz débil. Por eso la mezcla por defecto es 70 %.

**Retardo y CPU.** Unos 60–70 ms desde la entrada hasta los auriculares (10 ms de tarjeta, 20 ms de la red, la reserva, 10 ms de salida). RNNoise usa alrededor del 1–2 % de un núcleo (0,12 ms cada 10 ms de audio en un Xeon a 2,3 GHz) y menos de 1 MB de memoria. En la barra inferior `NR 1,2 %` muestra la CPU usada; pasando el ratón por encima se ven retardo, pico, probabilidad de voz y cortes del audio (también en el archivo de diagnóstico en caso de error).

**Por qué el modelo de 2018.** El modelo más reciente de RNNoise (2025) quita la voz SSB cuando los graves por debajo de 250–300 Hz están cortados, como hace todo filtro SSB (−20 dB incluso con voz limpia); el de 2018 (RNNoise 0.1.1) la deja intacta. Detalles en `native/rnnoise/README.md`.

### QTC (WAE)

En los concursos WAE la **sesión QTC** se abre con **Ctrl+Z**; mientras está cerrada, su panel no se ve. Cada Ctrl+Z pasa al estado siguiente: **recepción**, **transmisión**, cerrada. Las direcciones que el reglamento no permite se saltan: en CW y SSB un europeo solo tiene la recepción, y quien está fuera de Europa solo la transmisión. Con el ratón están los dos botones **Ricevi QTC** (Recibir QTC) y **Trasmetti QTC** (Transmitir QTC) junto a los campos, solo en los concursos WAE; el que está activo se ve verde, otro clic cierra la sesión.

La estación de la que recibes, o a la que envías, es la del campo **Nominativo** (Indicativo), abajo a la izquierda.

**La serie.** `QTC 43/8` quiere decir: serie número 43, con 8 QTC. El primer número cuenta las series a partir de 1 y lo da quien envía; no tiene nada que ver con los números correlativos de los QSO. En transmisión lo pone el programa, en recepción lo escribes tú (o lo lee del texto RTTY).

**Los colores.** Cada casilla está roja si falta, amarilla si no cuadra o hay que comprobarla, **verde cuando el dato es coherente**: hora entre 0000 y 2359, indicativo verosímil, número de 1 a 4 cifras. Verde quiere decir «escrito de una forma posible», no «bien copiado»: un 5 tomado por un 6 sigue verde. En recepción, un indicativo que no está ni en MASTER.SCP ni en el log sigue amarillo; si es correcto, la línea se guarda igualmente.

**Recibir**

| Botón | Qué hace |
|---|---|
| Pronto (Listo) | dice que estás listo para recibir (`QRV`) |
| Intest. AGN (Encabezado AGN) | vuelve a pedir el encabezado, es decir, la serie y el número de QTC |
| AGN 1 … AGN 10 | vuelve a pedir esa línea; cuando llega de nuevo, ocupa el lugar de la anterior |
| AGN mancanti (AGN de las que faltan) | pide juntas todas las líneas que faltan o están amarillas; con los números de la izquierda eliges tú cuáles |
| Tutto AGN (Todo AGN) | vuelve a pedir toda la serie |
| Roger | confirma la línea; en CW y SSB sale solo con Intro en el número |
| OK | en RTTY: la línea amarilla está bien así |
| Salva (Guardar) | pone los QTC en el log y cierra |

En **CW** y **SSB** escribe la línea dictada y pulsa **Intro** en el número: sale el roger (en CW solo la `R`) y el cursor pasa a la línea siguiente. En SSB el roger se dice de viva voz, o lo dice un archivo WAV elegido con el botón derecho sobre el botón. En **RTTY** las líneas se rellenan solas a partir del texto recibido (véase el capítulo RTTY).

**Transmitir.** Al abrir, las líneas ya están preparadas, con los QSO más antiguos aún no pasados: como máximo 10 por estación, nunca los QSO de la propia estación. Un QSO ya enviado como QTC no se vuelve a enviar, aunque luego corrijas su indicativo, su hora o su número; en los logs hechos con versiones antiguas y en los importados una corrección puede devolverlo a los que faltan por enviar: ahí compruébalo.

| Botón | Qué hace |
|---|---|
| Pronto? (¿Listo?) | pregunta si el otro está listo (`QRV QTC?`, en RTTY `R U QRV BK`) |
| Manda intest. (Enviar encabezado) | envía, o repite, el encabezado |
| Manda 1 … Manda 10 (Enviar 1 … 10) | envía, o repite, esa línea; ✓ = ya enviada |
| Manda tutto (Enviar todo) | solo RTTY: encabezado, todas las líneas y la petición de confirmación |
| Manda scelte (Enviar las elegidas) | repite las líneas elegidas con los números de la izquierda |
| Prepara dal log (Preparar desde el log) | vuelve a componer la serie |
| Salva (Guardar) | pone los QTC en el log |

En CW y SSB se va línea por línea: Intro envía la línea y pasa a la siguiente, y tú esperas el roger. En SSB lees de viva voz; si tienes los archivos WAV de las letras y las cifras, lo hace el programa.

En RTTY cada QTC sale **en su propia línea**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Guardar los QTC recibidos.** Cuando pulsas «Salva» (Guardar), cierras el panel o pasas a otra estación, el programa mira la serie:

- si está **completa y legible** (tantas líneas como dice el encabezado, nada en amarillo) se registra sola;
- si **falta algo** pregunta, por ejemplo «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Recibidas 5 filas de 10 de W1AW: ¿guardarlas o borrarlas?), con los motivos: **Salva** (Guardar) conserva las líneas completas, **Cancella** (Borrar) las descarta, **Continua a copiare** (Seguir copiando) (también Intro y Esc) vuelve a la serie.

Las líneas son siempre de la estación que las envía: si corriges su indicativo lo siguen, si escribes otra estación primero se resuelven esas. Si el programa se cierra con la serie abierta las líneas no se pierden: al volver a abrirlo lees «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… filas QTC de … aún sin guardar: Ctrl+Z para retomarlas).

Los QTC entran en el log, y la puntuación sube, solo cuando están guardados: 1 punto por QTC, para los dos. En transmisión «Salva» (Guardar) comprueba indicativo, serie, horas, números y límite de 10 por estación. Una dirección que el reglamento no admite se señala, pero no se prohíbe. En el Cabrillo salen como líneas `QTC:`.

Los textos de roger, AGN, listo y cierre se cambian con el botón derecho sobre su botón.

**QTC en el log.** Cada QTC tiene su propia fila en el log, en orden cronológico y de otro color: en la columna Modo aparece «RQTC» (recibido) o «SQTC» (enviado), como en N1MM, en Nominativo (Indicativo) la estación con la que lo has intercambiado, en las columnas del intercambio la serie, la hora, el indicativo y el número, y al final «QTC ricevuto» (QTC recibido) o «QTC mandato» (QTC enviado). Doble clic o botón derecho para corregirlo, Supr para borrarlo (pide confirmación); Ctrl+Shift+Z deshace, y quita de una sola vez una serie guardada junta.

**Ventana QTC (Alt+Q).** Abre una ventana aparte para el indicativo del campo o, si está vacío, para el último QSO. Como europeo se abre en **Ricezione** (Recepción): la serie ya tiene el número de filas posibles (p. ej. «/10», o «/3» si ya has recibido 7) y el cursor en el número de la serie, que lo da quien la envía; las filas por encima del límite de 10 QTC por estación están desactivadas. En CW y SSB escribe las filas dictadas (Intro en el número = fila siguiente); en RTTY haz clic en las filas del texto recibido o pégalas en el campo «Riga» (Fila). **Ctrl+Intro** registra la serie; al cerrar la ventana valen las mismas reglas que en el panel. Desde fuera de Europa (o cuando eliges «Invio» (Envío)) la ventana prepara la próxima serie a partir de la **cola** de QSO aún no pasados: como máximo 10, nunca los QSO de la propia estación, dentro de los QTC que quedan con ella, con el número de serie que sigue al último enviado; **Trasmetti serie** (Transmitir serie) la envía (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marcar como pasados) la registra y prepara la siguiente.

**Recordatorio.** Tras un QSO con una estación que todavía puede darte QTC aparece «QTC? 3 ancora possibili con W1AW» (¿QTC? aún 3 posibles con W1AW); **Shift+Alt+Q** envía «QTC?» en CW o RTTY (en fonía se pide de viva voz). Al escribir un indicativo, la fila bajo los campos dice «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 recibidos, aún 3 posibles).

**Dirección de los QTC.** CW y SSB: solo de los no europeos a los europeos. RTTY: el reglamento del DARC (§12) dice «Only QTC traffic must be performed between different continents», es decir entre estaciones de continentes distintos; para un europeo es lo mismo que «solo con el resto del mundo». Un europeo puede, por tanto, intercambiarlos en RTTY con todo el mundo fuera de Europa, pero el reglamento también permite, por ejemplo, Japón–Estados Unidos: el programa sigue el reglamento.

**Peso de los multiplicadores.** En el WAE un país nuevo vale ×4 en 80 m, ×3 en 40 m y ×2 en 20, 15 y 10 m: la fila bajo los campos y la band map lo muestran («+4 molt.» (+4 mult.)). Para los europeos W, VE, VK, ZL, ZS, JA, BY, PY y la Rusia asiática cuentan por área de llamada: un portátil K1ABC/6 vale por el área que sigue a la barra (W6).

## 10. Radio, PTT, TUNE, radios en red, amplificadores, rotores

Todo se configura en **Impostazioni › Radio, keyer e audio…** (Configuración › Radio, manipulador y audio…); con OK la conexión se reinicia en seguida. Cada casilla se describe en el capítulo 15.

### Conexión de la radio

| Conexión | Uso |
|---|---|
| nessuna radio (ninguna radio) | frecuencia y modo se cambian a mano |
| porta COM / USB (Hamlib) (puerto COM / USB) | Hamlib dentro de YA-CONTEST. Con **Porta condivisa** (Puerto compartido) YA-CONTEST abre el puerto y Hamlib pasa por un puente interno: CAT, PTT, CW y FSK pueden estar en el mismo puerto (p. ej. IC-7300) |
| Icom in rete LAN (Icom en red LAN) | protocolo de RS-BA1, como wfview: YA-CONTEST hace el login UDP y Hamlib habla CI-V desde el puente local |
| Kenwood TS-890 / TS-990 in rete LAN (en red LAN) | KNS: YA-CONTEST hace el login y Hamlib habla CAT desde el puente local |
| rigctld esterno (rigctld externo) | el demonio de Hamlib, en la dirección indicada (por defecto 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (servidor remoto) | la radio de la estación a través de un servidor IP-TRX-CTRL junto a la radio: CAT, PTT, CW y audio cifrados en red (ver «Estación remota con IP-TRX-CTRL») |

La lista de radios procede de la biblioteca Hamlib cargada (si no, de `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache arriba, después las demás marcas. Escribe las primeras letras para buscar. El número entre paréntesis es el modelo Hamlib.

Si la radio no responde, o el cable USB se desconecta, el programa lo vuelve a intentar solo: cuando vuelve no hace falta reabrir la configuración. La frecuencia leída va a la franja; el modo de la radio cambia el modo del programa (en un concurso solo FT8/FT4, o con WSJT-X activo, DATA/USB cuenta como FT8/FT4). El programa recuerda la última frecuencia en cada banda y modo. Si la radio rechaza una frecuencia (banda que no tiene, límite superado), la pantalla y el log vuelven a la real.

**DATA significa.** Muchas radios usan el modo DATA (USB-D, LSB-D) tanto para la RTTY como para los mensajes de voz desde el PC. En **Impostazioni › Radio, keyer e audio…** (Configuración › Radio, manipulador y audio…) eliges qué quiere decir para el log: **secondo il contest** (según el concurso) (por defecto), **RTTY** o **SSB**. «Según el concurso» vale SSB en los concursos con fonía y sin RTTY ni digitales, RTTY en los demás. Con SSB la radio sigue en DATA.

**CAT perdido.** Si la radio ya no responde, la frecuencia se vuelve roja con el texto «CAT perso» (CAT perdido) y el log continúa con la última leída. En el primer QSO una ventana pregunta «Su che banda era il QSO con …?» (¿En qué banda era el QSO con …?): ← → cambia la banda, ↑ ↓ el modo, Intro confirma, Esc lo deja como está; después no pregunta más hasta que vuelva el CAT. Los QSO hechos así tienen «⚠» en la columna Banda y acaban entre los que hay que revisar (capítulo 5). Cuando vuelve el CAT, la pantalla se ajusta de nuevo a la radio. Se desactiva con **Se il CAT cade** (Si se cae el CAT) (capítulo 15).

**IC-9700: MAIN y SUB.** El programa trabaja con el MAIN, desde donde se transmite. Cuando cambias de banda desde el panel de la radio, y al conectar, puede aparecer **ascolto 432,200 ?** (escucha 432,200 ?): todavía no se sabe si has elegido el SUB o si es el MAIN el que ha cambiado de banda.

- **Lo comprueba solo** antes de transmitir, de dar un número o de registrar: pasa un instante al MAIN y vuelve al SUB.
- Si el MAIN está en otra banda el mensaje no sale y el QSO no se registra. Log, número y rotor pasan a esa banda: mira el número y repite.
- Si la radio ya está transmitiendo, o no responde, no se transmite y no se registra: suelta el PTT y repite.
- **Un clic en «ascolto»** (escucha) lo decide enseguida: a partir de ahí el MAIN está en la frecuencia que escuchas.

> ⚠ Atención: Con el PTT manual el programa no puede comprobarlo antes. Después de un cambio de banda desde el panel haz clic en **ascolto** (escucha) y luego transmite: hasta entonces amplificador y rotor siguen en la banda anterior.

**RIT.** Ctrl+RePág / Ctrl+AvPág: RIT ±100 Hz (hasta ±9900 Hz), mostrado en el estado de la radio.

**Filtro dedicado para cada modo.** Cuando cambia el modo, desde el programa o desde la radio, YA-CONTEST envía a la radio el ancho del filtro de ese modo: por defecto 600 Hz en CW, 250 Hz en RTTY, 2400 Hz en SSB. **Ctrl+Shift+F** (o un clic en «Filtro … Hz» en la barra inferior) pasa del estrecho al ancho y viceversa; si cambias el filtro desde la radio, tu elección se mantiene hasta el siguiente cambio de modo. Cada radio tiene sus propios anchos: si elige uno más estrecho que el pedido, el programa prueba el siguiente. En transmisión el filtro no se toca; en AM y FM queda el de la radio. Funciona con Hamlib (cable y red), rigctld e IP-TRX-CTRL, si la radio lo permite.

**Filtro RTTY y tonos.** En FSK (radio en modo RTTY) es la radio la que centra el filtro en su propio mark. En AFSK la radio está en LSB datos y su filtro está centrado en 1500 Hz: con mark 2125 un filtro de 250 Hz cortaría los tonos, así que el programa pide el ancho que los contiene (1700 Hz). Para tener de verdad 250 Hz en AFSK usa mark **1415** con shift 170: los tonos caen en el centro del filtro.

### Radios en red con audio LAN

Para Icom y Kenwood en red escribe dirección IP, puerto (0 = estándar: Icom 50001, Kenwood 60000), usuario y contraseña de la radio. Con **Audio dalla rete** (Audio desde la red) la recepción (CW, RTTY, cascada) y la transmisión AFSK, de los mensajes de voz y del TUNE pasan por la LAN, sin tarjeta de sonido. Icom: flujo de audio de la radio (puerto 50003). Kenwood: VoIP KNS (puerto UDP 60001; en el menú de la radio la fuente de modulación debe ponerse en LAN).

> ⚠ Atención: El audio en red está por probar: los formatos se han tomado de wfview y open890. Con el Kenwood, si otro programa (ARCP-890) está conectado a la radio, la radio rechaza la conexión.

**Como en IP-TRX-CTRL.** La conexión directa con las radios en red usa algunas soluciones de IP-TRX-CTRL (de IC8TEM):
- Icom: en la petición de los flujos va siempre el identificador completo de la radio (16 bytes), como en IP-TRX-CTRL y MSHV-IC8TEM: lo necesita el IC-7300MK2;
- Icom: el audio nunca se pide a 24 kHz (las radios aceptan esa combinación pero luego no envían audio): se usa 16 o 48 kHz;
- Icom: el **scope de la radio** (comando CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) llega por el flujo CI-V de red y se convierte en el panadapter: en **Impostazioni › Radio › Panadapter › Sorgente** (Configuración › Radio › Panadapter › Fuente) elige «Spettro della radio» (Espectro de la radio). Las líneas del scope no llegan a Hamlib. Si la radio deja de enviarlas (cambios en los ajustes del scope) el programa las vuelve a activar a los 5 segundos;
- Kenwood TS-890S: el audio hacia la radio sale atenuado (0,09, medida de open890rc retomada por IP-TRX-CTRL), porque la radio llega al fondo de escala mucho antes del PCM pleno. Controla el ALC la primera vez.

### Estación remota con IP-TRX-CTRL

Con **IP-TRX-CTRL** (programa de IC8TEM) un PC junto a la radio hace de **servidor**: controla la radio (Hamlib, Icom o Kenwood en red, TCI) y envía su audio. Con la conexión **IP-TRX-CTRL (server remoto)** (servidor remoto) YA-CONTEST ocupa el lugar del cliente gráfico de IP-TRX-CTRL: habla directamente su protocolo, así que **no hacen falta puertos serie virtuales** ni programas intermedios. El logger está en el PC del operador, la radio en casa o en el club.

**Qué pasa.**
- **CAT**: frecuencia, modo, split (VFO B). La frecuencia de la radio remota es la frecuencia normal del programa: band map, log, cluster, RadioInfo UDP hacia los decodificadores de banda siguen a la radio remota.
- **PTT**: desde el programa (macros, mensajes de voz, TUNE, PTT manual); YA-CONTEST lo renueva cada 250 ms y el servidor lo quita solo tras 1 segundo sin renovación (conexión caída en transmisión). El método PTT del PC (DTR/RTS, VOX) aquí no cuenta: el PTT pasa siempre por el servidor.
- **CW**: macros y texto tecleado salen como texto, con la velocidad de YA-CONTEST. El servidor lo transmite con el método elegido allí (manipulador de la radio vía CAT o manipulación por DTR/RTS): YA-CONTEST no necesita saberlo. En la barra inferior (sugerencia de «Remoto…») y en la configuración se lee cómo trabaja el servidor, por ejemplo «PTT CAT · CW via CAT».
- **Audio en auriculares**: la recepción llega comprimida (Opus, 16 kbit/s, 8 kHz) y va a los decodificadores CW y RTTY, a la cascada y a los **auriculares conectados al PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Configuración › Radio › IP-TRX-CTRL › Auriculares del PC)). Con la reducción de ruido activada (Ctrl+Shift+N) pasa por RNNoise en SSB, AM y FM.
- **Micrófono y mensajes**: en SSB, AM y FM, durante el PTT, el micrófono del PC va a la radio; los mensajes de voz (WAV), el AFSK y el TUNE pasan por el audio de red y tienen prioridad sobre el micrófono.
- **Panadapter** (flujo de banda ancha, opcional): el espectro de la radio, si el servidor lo proporciona (en el servidor: Configuración › Panadapter). Fuente del panadapter: «Spettro della radio» (Espectro de la radio).

> ⚠ Importante: El audio de la radio remota solo se escucha por los auriculares o altavoces **conectados al PC**. La radio está lejos: su toma de auriculares y su altavoz están en la estación.

**Mandos de la radio remota.** En el panel bajo la franja de la radio, mientras el servidor está conectado, están:
- **ATU**: acoplador de antena de la radio, activado o excluido (servidor 0.6.3 o posterior; atenuado si la radio no lo declara);
- **FIL**: la anchura del filtro que la radio tiene de verdad; clic para cambiarla;
- **Desbloquear ROE**: aparece cuando el servidor ha detenido la transmisión por ROE alta. Comprueba la antena y luego desbloquea.

Si el acoplador está disponible, el botón **TUNE** inicia la sintonía de la radio remota. Con el servidor **0.6.3** la sintonía puede bloquear la transmisión durante unos minutos: actualiza el servidor a la 0.6.4. Los rotores de la estación remota están en el apartado «Rotores» (servidor 0.6.5 o posterior).

**Nada de QSY en transmisión.** Mientras se transmite (PTT del programa o radio en transmisión según el servidor) frecuencia, modo y split no se cambian: el programa lo indica con un aviso. También el servidor lo rechaza (opción «sin cambios de frecuencia en transmisión» de IP-TRX-CTRL).

**Preparar el servidor (una vez).**
1. En el PC de la radio instala IP-TRX-CTRL (versión 0.3.6 o posterior; probada la 0.5.4) y configúralo como **servidor** con radio y audio.
2. En **Impostazioni › PORTE APERTE SUL ROUTER** (Configuración › PUERTOS ABIERTOS EN EL ROUTER) elige dos puertos fijos, **Controllo** (Control, TCP) y **Audio** (TCP y UDP), y pulsa **Usa queste porte** (Usar estos puertos). Sin puertos fijos el servidor elige otros nuevos en cada arranque y YA-CONTEST no los conocería.
3. Desde fuera de casa: redirige los dos puertos en el router de la estación hacia el PC del servidor (o usa una VPN). En la red local no hace falta nada.

**Conectar YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Configuración › Radio, manipulador y audio › Conexión): «IP-TRX-CTRL (server remoto)».
2. Pestaña **IP-TRX-CTRL**: dirección del servidor (IP, nombre o dirección VPN), puerto de control y puerto de audio.
3. **Abbinamento** (Emparejamiento), una sola vez: en el servidor abre «Abbina un nuovo client» (Emparejar un cliente nuevo) y escribe en YA-CONTEST el **número de 10 cifras** (vale 10 minutos), luego **Abbina** (Emparejar). Como alternativa el **código fijo de 12 cifras** del servidor, si está activo (los clientes emparejados así suelen arrancar en **solo escucha**: se habilitan en el servidor). Compara la huella mostrada (p. ej. «BA7E 5C3B AB82 5F24») con la del servidor y luego **OK**.
4. Elige los auriculares y el micrófono del PC y el **Flusso a banda larga** (Flujo de banda ancha).

La búsqueda automática del servidor en los brokers MQTT, el ciclo de puertos y el UPnP del cliente gráfico de IP-TRX-CTRL no están en YA-CONTEST: dirección y puertos se escriben a mano.

**Flujo de banda ancha: Automatico / Sempre / Mai (Automático / Siempre / Nunca).** Comandos y audio en auriculares pasan siempre; el panadapter (y un audio hacia la radio algo mejor, Opus 24 en vez de 16 kbit/s) solo si la línea aguanta.
- **Automatico** (Automático, recomendado): cada 2 segundos el programa mide retardo (ping), jitter y pérdida del audio y qué parte del audio esperado llega. Si en dos medidas seguidas la pérdida supera el 3 %, el jitter los 40 ms, el retardo los 400 ms o llega menos del 85 % del audio, la banda ancha se **suspende**: quedan solo comandos y audio en auriculares. Vuelve tras 10 segundos de línea buena (pérdida bajo el 1 %, jitter bajo 20 ms, retardo bajo 250 ms); cada nueva suspensión duplica la espera (hasta 2 minutos), así el panadapter no va y viene. Son los mismos umbrales de IP-TRX-CTRL 0.6.0.
- **Sempre** (Siempre): el panadapter pasa incluso con línea mala (puede quitar ancho de banda al audio).
- **Mai** (Nunca): solo comandos y audio en auriculares (líneas móviles lentas, con tarifa por consumo).

En la **barra inferior** aparece «Remoto: banda larga» (Remoto: banda ancha) o «Remoto: solo comandi e audio» (Remoto: solo comandos y audio, resaltado), con las medidas en la sugerencia; en el panadapter, mientras no llega el espectro, el motivo («banda larga sospesa, collegamento instabile» (banda ancha suspendida, conexión inestable)).

**Otros clientes.** Un servidor IP-TRX-CTRL deja transmitir a un operador cada vez. Si ya hay alguien, YA-CONTEST recibe «server occupato» (servidor ocupado) y reintenta solo cada 30 segundos, o entra en **solo escucha** (audio y radio, sin transmisión). Si en la radio transmite el operador local, el servidor bloquea la transmisión remota durante unos minutos y lo indica.

**Seguridad.**
- Todo el tráfico (comandos, audio, espectro) va cifrado con **AES-256-GCM**; cada sesión tiene claves nuevas (intercambio ECDH P-256 autenticado con la clave del emparejamiento: quien robara la clave no podría descifrar las sesiones grabadas antes).
- La **clave del emparejamiento** está en la configuración de YA-CONTEST (impostazioni.json y sus copias `.buona` y `.illeggibile`) como las contraseñas de las radios y de los servicios: no des esos archivos a otros. Para quitar el acceso: en el servidor «togli l'accesso» (quitar el acceso) a ese cliente, en YA-CONTEST «Dimentica» (Olvidar).
- Números y claves nunca van a los registros: en `diagnosi/remoto.log` solo hay estados y medidas de la línea.
- El **código fijo** del servidor es cómodo pero menos seguro que el número temporal: dalo solo a personas de confianza. El servidor suspende los emparejamientos tras demasiados códigos erróneos.
- Los puertos del servidor abiertos en internet solo aceptan clientes emparejados; con una VPN no hace falta abrirlos.
- El CW y el PTT los decide siempre el servidor: tiempo máximo de transmisión, protección ROE (transmisión bloqueada con ROE alta, desbloqueo desde el servidor), prioridad del operador local.

### SDRplay en recepción CW y diversity

Como en NBMODES-IC8TEM, un receptor SDRplay (RSP1A, RSPdx, RSPduo…) puede acompañar a la radio en la recepción de CW. Hace falta la API de SDRplay, que se instala desde la web de SDRplay: no está incluida en YA-CONTEST. Se activa en **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Configuración › Radio, manipulador y audio… › SDRplay en recepción CW), con el decodificador CW encendido.

- El SDR sigue por sí solo la frecuencia de la radio. Su centro está 25 kHz al lado de la señal, para que la interferencia del centro no la tape.
- **LO lock** (activado por defecto, como el botón LO LOCK de SDRuno): el centro (LO) del SDR se queda quieto y solo se mueve el canal; se recentra solo cuando la frecuencia sale de la banda recibida. Desactivado: se recentra también cuando la señal se acerca al centro.
- Del IQ se obtiene el canal CW, con el filtro tan ancho como el de la radio y en la misma nota (pitch).
- **Diversity** activada: radio y SDR trabajan juntos. El programa mide continuamente el retardo entre los dos (tarjeta de sonido frente a USB) y lo compensa; cada 10 ms el decodificador escucha el receptor con la mejor señal, y cambia en menos de un quinto de segundo cuando uno de los dos sufre desvanecimiento. En la línea de CW se ve quién está recibiendo, la relación señal/ruido de ambos y el retardo.
- Diversity desactivada: el decodificador escucha solo el SDR.

> ℹ Nota: La diversity trabaja con el audio de la radio desde la tarjeta de sonido. Con las radios en red (audio LAN) se puede usar el SDR solo.

**TCI y ExtIO.** Las fuentes I/Q del panadapter y de los skimmers son cuatro: SDRplay, IC-7610 (más abajo), TCI y ExtIO. Se eligen en **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Configuración › Radio, manipulador y audio… › Panadapter › Fuente I/Q).

- **TCI (SunSDR y compatibles)**: el I/Q llega de ExpertSDR por la red, sin otros programas. Activa el TCI en ExpertSDR, comprueba **Indirizzo TCI** (Dirección TCI) y luego elige **TCI: ricevitore** (TCI: receptor; 0 = el primero) y **TCI: larghezza dell'I/Q** (TCI: ancho del I/Q; 48, 96, 192 o 384 kHz). El centro del espectro es el de ExpertSDR; YA-CONTEST lo mueve solo si la frecuencia de la radio se sale de la banda recibida. Si se corta la conexión, lo reintenta por sí solo.
- **ExtIO (DLL de Winrad/HDSDR, solo Windows)**: escribe en **ExtIO: DLL del ricevitore** (ExtIO: DLL del receptor) la ruta de la DLL que proporciona el fabricante, de 32 o de 64 bits. La DLL no está incluida en YA-CONTEST y se ejecuta en un programa aparte: si se bloquea, el log continúa. **ExtIO: finestra della DLL** (ExtIO: ventana de la DLL) muestra sus controles (ganancia, antena, frecuencia de muestreo); sus ajustes se recuerdan para la próxima vez.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Ver › Panadapter (SDRplay / IC-7610)…) abre una ventana aparte (se puede mover a otra pantalla) con el espectro (arriba) y la cascada (abajo) de toda la banda recibida por el SDR (192 kHz por defecto), también fuera del CW: si el SDR no está ya encendido, se enciende para el panadapter. La ventana se abre solo cuando tú lo eliges: si falta la fuente elegida, usa el espectro de la radio o, si no lo hay, su audio.

- la escala de arriba está en la frecuencia real, también con los transverters (el de la radio o el del SDR);
- la **línea naranja** es la frecuencia de la radio; bajo el ratón una línea discontinua indica la frecuencia del punto;
- **clic** sobre una señal: la radio va a esa frecuencia (con el transverter de la radio, a la FI correcta);
- **zoom**: el menú de anchura (**todo**, 100, 50, 20, 10, 5 o **3 kHz**) estrecha el espectro alrededor de la frecuencia de la radio; también con **+ / −** o **Ctrl + rueda**. Por debajo de unos 30 kHz, con un SDR o con la I/Q del IC-7610, el espectro se recalcula con más detalle y dos estaciones de CW a 50 Hz se ven separadas; con un espectro ya calculado por la radio solo se amplía el dibujo. La vista sigue a la radio y la anchura elegida se mantiene;
- **rueda**: dinámica de la escala (de 20 a 100 dB); **Mayús + rueda**: nivel de base;
- con **LO lock** activado la ventana se queda quieta mientras la radio se mueve dentro de la banda recibida; solo se desplaza cuando la frecuencia sale de los bordes.

**Split desde el panadapter.** **Clic derecho** en un punto del espectro: la radio transmite en esa frecuencia y sigue recibiendo donde está (split con el VFO B, vía Hamlib o rigctld). La frecuencia de transmisión es la **línea roja discontinua** (con «TX» y la frecuencia abajo y en la barra de arriba). Para quitar el split: **clic derecho en la línea roja** o el botón **Split off**. Si la transmisión en los segmentos de las balizas está bloqueada (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Configuración › Radio, manipulador y audio… › Transverter › Balizas)), el split en esos segmentos se rechaza con un aviso; en split el bloqueo de las balizas controla la frecuencia de transmisión, no la de recepción. Nada de split durante la transmisión.

**Spots sobre el espectro.** Los spots del cluster aparecen encima del espectro en su frecuencia, como en la band map: indicativo en color según el estado (multiplicador, duplicado tachado, nuevo), etiquetas dispuestas en varias filas para no superponerse (las que no encuentran sitio quedan como un guion en la frecuencia). **Clic en el indicativo** = QSY, indicativo en el campo y S&P, como en la band map; el ratón sobre la etiqueta dice quién lo ha spoteado y el comentario. La casilla **Spot** de la barra las oculta.

**Concursos VHF: chat ON4KST y cluster.** Con el módulo **YA-CONTEST-VHF** abierto y conectado al chat ON4KST, los mensajes que contienen una frecuencia de la banda del concurso («QRV 144.300», «cq 144,050 cw», «144300», también la abreviatura «.370», que vale en la banda actual) llegan al panadapter: la estación aparece en el espectro con la etiqueta **violeta** y un recuadro. En los concursos VHF (bandas de 50 MHz en adelante) a la derecha hay una **columna** con los mensajes ON4KST con frecuencia (marcados KST) y los spots del cluster de la banda, los más recientes arriba; un clic en una fila = QSY e indicativo en el campo. La casilla **Elenco** (Lista) la muestra o la oculta. Si no quieres que el texto del chat mueva las estaciones, en la configuración del módulo VHF desactiva **Reconocer las frecuencias anunciadas en los mensajes**.

**Velocidad, promedio y colores.** En la barra del panadapter, y en **Impostazioni › Radio, keyer e audio… › Panadapter** (Configuración › Radio, manipulador y audio… › Panadapter):

- **righe/s** (filas/s): velocidad de la cascada (de 2 a 40 filas por segundo);
- **media** (promedio): promedio del espectro sobre unas N filas (1 = ninguno): una línea más tranquila deja ver mejor las señales débiles;
- **colori** (colores) de la cascada: **blu notte** (azul noche) (por defecto) y **NBMODES default**, las mismas de NBMODES-IC8TEM, luego clásica, fuego, grises, fósforo, arcoíris; la línea del espectro es verde como en NBMODES-IC8TEM.
- **scala fissa** (escala fija) (no se adapta sola): el **nivel de base** (dB) es el color más oscuro de la cascada y el fondo del espectro, la **dinámica** (dB) va del nivel de base al color más claro. **base − / base +** (o **Mayús + rueda**) desplazan el nivel de base, la **rueda** cambia la dinámica; **base = rumore** (base = ruido) pone una vez el nivel de base justo por debajo del ruido actual, luego queda fijo. La casilla **Auto** (desactivada por defecto) hace que el nivel de base siga al ruido. Nivel y dinámica quedan guardados.

Al abrirse, la cascada se llena desde arriba: debajo está el color más bajo de la paleta hasta que el historial llega al fondo. Con la casilla **Siempre visible**, el panadapter se vuelve a abrir solo con el programa, en el mismo sitio, y queda encima de la ventana principal. **Ver › Log arriba y espectro abajo** coloca las dos ventanas una encima de otra en toda la pantalla (hace falta una pantalla de al menos 1000 puntos de alto).

**Skimmer CW.** En HF y en VHF, en los concursos que tienen CW y con cualquiera de las cuatro fuentes I/Q, mientras el SDR recibe (panadapter abierto o recepción CW desde el SDR), YA-CONTEST decodifica por sí solo el CW de toda la banda recibida: encuentra las portadoras estrechas por encima del ruido (las más fuertes primero, hasta 24 a la vez por defecto), decodifica cada una con el decodificador clásico y obtiene los indicativos. **En VHF no hace falta que llame CQ:** también se señalan los indicativos leídos dentro de un contacto, aunque con la antena girada hacia otro lado oigas a uno solo de los dos. Así puedes girar la antena e intentar trabajar a uno. En HF quien responde a otra estación no entra en el band map. La opción está en **Filtri › Skimmer: anche chi è in QSO** (Filtros › Skimmer: también quien está en QSO) (capítulo 11). Quien llama tiene el rombo **lleno** y la palabra «CQ»; quien está en contacto tiene el rombo **vacío** e «in QSO» (en QSO) (no siempre se sabe cuál de los dos está transmitiendo: «IK1ABC 599012» lo dice el corresponsal de IK1ABC). Cada indicativo se **verifica**: si es conocido (MASTER.SCP, archivos de locators, log, band map, chat ON4KST) entra enseguida; si es desconocido, solo entra si se ha leído dos veces o si llama CQ, y lleva el «?» hasta que se le vuelve a oír pasado más de un minuto. Las copias erróneas de una estación ya verificada en la misma frecuencia se descartan. El locator transmitido justo después va al lado (SKM JN45). Los spots del skimmer tienen un **rombo azul claro** (lleno o vacío) delante del indicativo y «SKM» con la velocidad a la derecha; en el panadapter la etiqueta tiene un recuadro discontinuo y en la columna lateral la sigla SKM. La frecuencia es la real de la portadora (con los transverters). Los indicativos que terminan en **/B** son **balizas**, y también lo son todas las decodificaciones en los segmentos de las balizas (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): en **ámbar**, en cursiva, con la palabra «beacon»; no son ni nuevos ni multiplicadores, Ctrl+Arriba/Abajo los salta y el clic solo lleva la radio a escucharlos, sin indicativo en el campo. Lo mismo vale para las balizas que llegan del cluster: se reconocen por /B, por el segmento o por la palabra «beacon» en el comentario. Si está apagado, **se enciende solo** cuando en el espectro se ven señales CW (**Skimmer CW automático** en los ajustes); si lo apagas a mano, sigue apagado hasta el próximo arranque. La casilla **Skimmer CW** de la barra del panadapter lo activa o lo desactiva (al lado: canales abiertos e indicativos encontrados); en **Impostazioni › Radio, keyer e audio… › Panadapter** (Configuración › Radio, manipulador y audio… › Panadapter) también están el número de **canales** y la **SNR mínima** (10 dB por defecto, medida en el canal de unos 100 Hz). La decodificación aguanta bien las señales desde unos 6 dB sobre el ruido en 500 Hz; por debajo, o con QSB fuerte y manipulación manual irregular, puede perder caracteres o equivocarse: un indicativo con «?» en la band map quizá esté mal (no está en el MASTER.SCP pero uno parecido sí).

**Voces en SSB.** Con el panadapter abierto, en los concursos que tienen SSB, el programa reconoce por el espectro dónde alguien está hablando, sin escuchar la voz, y pone **SSB?** en el band map en esa frecuencia. Si la ocupación llega a 1500 Hz, la frecuencia se asigna a la SSB: la marca pasa a **SSB**, con la anchura al lado, y en el espectro se ve el tramo ocupado. Un clic (o Ctrl+Arriba/Abajo) lleva la radio allí, sin escribir nada en el campo. La marca no dice quién es. A menos de 500 Hz de una estación ya trabajada en S&P y vista hace menos de media hora se vuelve gris, «forse IK2ABC» (quizá IK2ABC): Ctrl+Arriba/Abajo la salta, un clic va igualmente, porque puede ser otra. El gris se desactiva en el menú **Filtros**. Desaparece 20 segundos después de la última voz y vuelve si alguien habla de nuevo. Se desactiva en **Filtros › Señalar las voces vistas en el panadapter (SSB?)**; los segundos se cambian en **Configuración › Red… › Band map**. Hacen falta señales de unos 6–10 dB sobre el ruido y un espectro de al menos 12 kHz de ancho; la frecuencia es correcta con un margen de unos 100–200 Hz. Funciona también desde el panadapter del módulo VHF.

**Skimmer RTTY.** Con las mismas cuatro fuentes, en los concursos que tienen RTTY, encuentra los pares de tonos separados 170 Hz y decodifica hasta 8 estaciones a la vez a 45,45 Bd. Los indicativos van al band map con las mismas reglas del skimmer CW y el comentario «RTTY». La frecuencia del spot es la del **mark**: con un clic la radio va al sitio correcto tanto en FSK como en AFSK sobre LSB. Se activa y se desactiva por separado con la casilla **Skimmer RTTY**, en la barra del panadapter o en la configuración.

**Espectro de la radio con Kenwood y Yaesu.** Con la fuente «Spettro della radio» (Espectro de la radio) el panadapter muestra el scope de la radio también con estos modelos. El CAT sigue funcionando como antes.

- **Kenwood TS-890S y TS-990S en red**: basta con la conexión LAN. Es la vía más rápida.
- **Kenwood TS-890S y TS-990S por USB**: hacen falta el puerto compartido (puente interno) y 115200 baudios, en la radio y en los ajustes. El TS-890S envía aproximadamente una línea por segundo: sirve para mirar la banda, no para el skimmer. El espectro debe estar encendido en la radio; en el TS-890S apaga EXPAND.
- **Yaesu FT-710**: el espectro sale por el mismo cable USB, pero hacen falta las librerías **D2XX** y **LibFT4222** de FTDI. Descárgalas del sitio de FTDI (no están incluidas en YA-CONTEST) y escribe la carpeta en **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: librerías FTDI). En la radio pon **SCU-LAN10** en ON (OPERATION SETTING › GENERAL), apágala, vuelve a encenderla y después desconecta y vuelve a conectar el cable USB. Llegan unas 11 líneas por segundo.
- **Yaesu FTDX10 y FTDX101**: por el cable USB no sale el espectro. Hace falta un adaptador en la toma ACC trasera, como el del proyecto Yaesu_ACC_Spectrum de MM5AGM. Elige su puerto en **Yaesu: porta dell'adattatore** (Yaesu: puerto del adaptador): es distinto del puerto del CAT. Llegan 25 líneas por segundo; en el FTDX101 se ve el receptor Main.
- **Yaesu FTX-1 y FT-991**, **Kenwood TS-590**: no envían el espectro al PC. La caja de red SCU-LAN10 no está soportada.

> ⚠ Atención: estas fuentes se han probado con radios simuladas y, para Yaesu, con grabaciones de radios reales, todavía no con una radio conectada. Comprueba que una señal de frecuencia conocida caiga en el sitio correcto.

**Skimmer CW dallo scopio (beta)** (Skimmer CW desde el scope, beta). Para las radios que muestran el espectro pero no permiten escucharlo, como el IC-7300. Sin SDR, lee el CW a partir de las líneas del scope: Icom con el scope por USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom en red, IP-TRX-CTRL o las radios Kenwood y Yaesu indicadas arriba. Elige la fuente «Spettro della radio» (Espectro de la radio): el skimmer se activa solo cuando el espectro tiene más de 3 kHz de ancho, y se desactiva con la casilla **Skimmer CW dallo scopio (beta)**. Con las Icom por USB hacen falta el puerto compartido (puente interno), 115200 baudios y, en la radio, **CI-V USB Port** en «Unlink from [REMOTE]». Con DeepCW la velocidad máxima legible es de aproximadamente una palabra por minuto por cada línea por segundo (con 25 líneas, unas 25 palabras por minuto); con el decodificador clásico, el único en Windows 7, aproximadamente la mitad. Junto a la casilla se ven las líneas por segundo que llegan y la velocidad máxima.

**SDR sulla presa IF della radio** (SDR en la toma de IF de la radio). Algunas radios tienen una salida de IF para un SDR: el Elecraft K3, a 8215 kHz. Elige como fuente SDRplay o ExtIO, marca **SDR sulla presa IF della radio** y escribe la frecuencia en **IF della radio (kHz)** (IF de la radio, kHz). El SDR se queda fijo en la IF también cuando haces QSY: es el programa el que calcula las frecuencias reales. Un clic en el espectro mueve la radio la diferencia correcta, y los spots de los skimmers llevan la frecuencia real de transmisión de las estaciones.

- **Verso dello spettro sulla IF** (Sentido del espectro en la IF): si una estación que está por encima de la radio se ve por debajo, elige el sentido contrario;
- **Tara qui** (Calibra aquí): la radio desplaza un poco la IF según el modo y el filtro. Sintoniza bien una estación fuerte (en SSB y RTTY una portadora, a batido cero) y pulsa **Tara qui** en la barra del panadapter: el programa mide la diferencia y la guarda para ese modo. Las correcciones también se pueden escribir a mano en la configuración.

**IF de 12 kHz de las Icom (beta).** IC-7300, IC-7300MK2, IC-705 e IC-9700 pueden enviar por el cable USB una IF a 12 kHz en lugar del audio. Con la fuente «IF 12 kHz di una Icom sul cavo USB» (IF 12 kHz de una Icom por el cable USB) se ven y se decodifican unos 10 kHz alrededor de la radio. Esta salida va después del filtro, que en CW es estrecho: por eso la radio recibe en **AM** y vuelve a **CW** con cada mensaje, y después de nuevo a AM. El mensaje sale, por tanto, con un pequeño retraso. El CW se escucha por los auriculares del PC, no por la radio. Al salir del CW o cerrar el panadapter la radio vuelve a quedar como estaba.

**La IF se enciende y se apaga con el modo.** Cuando pasas a CW el programa lee en la radio si la salida USB ya está en IF y la cambia solo si hace falta. Cuando sales de CW la vuelve a poner en audio (AF) y comprueba que la radio lo haya hecho. Al volver a CW la IF se enciende sola. Si el programa se cerró mal y la radio quedó en AM, al reiniciar la devuelve a CW y lo avisa. Con **Icom IF 12 kHz: anche in RTTY (beta)** todo esto vale también para RTTY.

**Quién te llama en split.** En HF, en RUN y con el split activo, la columna **Elenco** del panadapter muestra quién te llama: indicativo, frecuencia y fuerza. Primero los multiplicadores y los nuevos; los ya trabajados están en gris, al final. Con un clic la escucha va ahí y el indicativo entra en el campo; la transmisión se queda donde está. El skimmer debe estar encendido.

**Audio de la radio.** Muestra solo los aproximadamente 3 kHz del filtro. Es el último recurso cuando falta todo lo demás; ahí trabaja el skimmer de audio (capítulo 7).

**Si la fuente elegida falta o se detiene**, el panadapter pasa por sí solo al recurso de reserva. Cuando la fuente vuelve, el programa avisa y detiene el panadapter: pulsa **Riapri con…** (Reabrir con…) en la barra cuando te venga bien.

> ⚠ Atención: la toma de IF y la IF a 12 kHz solo se han probado con señales y radios simuladas. En la primera prueba comprueba que una estación de frecuencia conocida caiga en el sitio correcto.

Al cerrar la ventana el SDR se apaga, si no hace falta para el CW.

### IC-7610: I/Q por el puerto USB 3 para panadapter y skimmer

El IC-7610 tiene detrás una toma **USB 3** que envía el I/Q del receptor: 1,92 millones de muestras por segundo, es decir unos **±960 kHz** alrededor de la frecuencia de la radio. YA-CONTEST puede usarla en lugar de un SDRplay como fuente del **panadapter** y de los **skimmers CW y RTTY**: mismo espectro, cascada, etiquetas de los spots, clic = QSY, botón derecho = split, zoom. En HF se ve casi una banda entera; en VHF, con la radio en la FI de un transverter, la escala muestra las frecuencias reales (144 MHz, no 28 MHz) gracias al transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Configuración › Radio, manipulador y audio… › Transverter › Tabla por banda…)). Los skimmers con el IC-7610 trabajan en unos ±200 kHz alrededor de la frecuencia de la radio (su I/Q se reduce a 480 kS/s para no cargar el PC). El canal CW en diversity sigue siendo solo del SDRplay.

**Qué hace falta.**

- El **driver D3XX de FTDI** (la toma USB 3 del IC-7610 es un chip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Lo instala el usuario desde el sitio de FTDI (página «D3XX drivers»): en Windows FTD3XX.dll, en Linux libftd3xx.so, en macOS libftd3xx.dylib. **No está incluido en YA-CONTEST** y el programa lo carga solo si está; sin él, el panadapter IC-7610 dice que falta y el resto del programa funciona como siempre. Icom distribuye el driver también en su paquete I/Q para HDSDR (a verificar con la versión instalada).
- Un **buen cable USB 3** conectado **directamente** al PC, sin hub. Si el dispositivo desaparece al cabo de un rato, vuelve a conectar el cable o apaga y enciende la radio.
- El CAT de la radio conectado como siempre (USB 2, LAN o COM): el centro del espectro es la frecuencia leída por CAT.
- Ningún otro programa (HDSDR o similares) debe tener abierto el puerto I/Q al mismo tiempo.

**Configuración** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Configuración › Radio, manipulador y audio… › Panadapter)):

- **Sorgente I/Q** (Fuente I/Q): elige **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: biblioteca D3XX): vacío = busca la biblioteca en las rutas estándar; si no, el archivo (p. ej. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) o la carpeta que la contiene. Al lado se indica si la biblioteca se ha encontrado;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: desplazamiento del centro (Hz)) e **IC-7610: spettro invertito** (IC-7610: espectro invertido): ver abajo.

Al abrir el panadapter, YA-CONTEST abre la toma USB 3, enciende la salida I/Q de la radio (comando CI-V 1A 0B 01) y la apaga siempre al cerrar (1A 0B 00), también al salir del programa. Si la radio no está o el cable se suelta, el panadapter lo indica y vuelve a intentarlo solo cada 3 segundos. Cuando la radio cambia de frecuencia el centro del espectro la sigue y la cascada se desplaza de lado en lugar de empezar de nuevo.

**A verificar en la primera prueba con la radio.** Dos cosas no se han podido probar sin un IC-7610:

1. **Dónde está el centro.** YA-CONTEST considera centro del I/Q la frecuencia de la radio leída por CAT (VFO MAIN). Sintoniza una señal conocida (una baliza, una portadora del calibrador, una estación CW a batido cero) y mira si la línea naranja de la radio cae sobre la señal. Si la señal aparece desplazada una cantidad fija, escribe la diferencia en **spostamento del centro (Hz)** (desplazamiento del centro (Hz)) (positiva si el centro del I/Q está por encima de la frecuencia de la radio). Comprueba también si el I/Q sigue al receptor MAIN o al SUB y la frecuencia que muestra la radio (por ejemplo en CW o con el RIT); si sigue al SUB, mantén la frecuencia de trabajo en el MAIN.
2. **Espectro invertido.** Sube la frecuencia de la radio unos kHz: las señales del espectro deben desplazarse hacia la izquierda. O pon la radio unos kHz por debajo de una señal conocida: debe aparecer a la derecha de la línea naranja. Si es al revés, marca **spettro invertito** (espectro invertido).

**Linux: permisos sobre el dispositivo USB.** Sin permisos el IC-7610 aparece pero no se abre (el panadapter lo dice). Crea como administrador el archivo `/etc/udev/rules.d/60-ic7610.rules` con una línea que dé acceso al grupo de tu usuario, no a todos (nada de `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Luego `sudo udevadm control --reload-rules && sudo udevadm trigger`, comprueba que estás en el grupo (`groups`; si falta: `sudo usermod -aG plugdev $USER` y nuevo inicio de sesión) y vuelve a conectar el cable. En lugar de `plugdev` puedes usar un grupo específico al que pertenezca solo tu usuario.

> ℹ Nota: El protocolo de la toma USB 3 (comandos CI-V en el tubo 0x02, respuestas en el 0x82, I/Q de 16 bits en el 0x84) es el documentado por ic7610ftdi de Christoph Berg DF7CB (licencia MIT). Con YA_FAKE_IC7610=1 en el entorno el panadapter IC-7610 usa una radio simulada, para probar la interfaz sin radio.

### Transverter

En **Impostazioni › Radio, keyer e audio… › Transverter** (Configuración › Radio, manipulador y audio… › Transverter):

- **Tabella per banda…** (Tabla por banda…): dice en qué bandas la radio trabaja con el transverter, y con qué oscilador (aquí abajo). La radio trabaja en la frecuencia intermedia (p. ej. 28 MHz) y el transverter lleva a la banda (p. ej. 144 MHz con oscilador a 116 MHz). El programa muestra, registra y envía al cluster la frecuencia real; cuando cambias de frecuencia (bandmap, campo del indicativo, macros) a la radio le llega la frecuencia intermedia correcta.
- **SDR sulla IF della radio** (SDR en la FI de la radio) (activado por defecto): el SDR conectado a la frecuencia intermedia del transverter de la radio hace la misma resta, RF − oscilador: con 144,350 MHz y oscilador de 116 MHz el SDR va a 28,350 MHz, no a 144,350.
- **Sull'SDR** (En el SDR): un SDR que recibe detrás de su propio transverter (tiene prioridad sobre la casilla anterior).
- **Oscillatore sopra** (Oscilador por encima): para los transverters en los que la frecuencia real es oscilador menos FI. En la tabla por banda es la casilla **sopra** (por encima).

### Tabla por banda: transverter, amplificador y PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Configuración › Radio, manipulador y audio… › Transverter › Tabla por banda…) tiene una fila por cada banda. Al cambiar de banda vale sola la fila correcta. Una banda que no toques trabaja como siempre: radio directa, amplificador y tiempos del PTT generales.

| Columna | Qué hace |
|---|---|
| Radio | directa, o con el transverter |
| Oscillatore (MHz) (Oscilador (MHz)) | el oscilador del transverter de esa banda (p. ej. 116 para los 144 MHz desde 28 MHz) |
| sopra (por encima) | el oscilador está por encima: la frecuencia real es oscilador menos FI |
| ampli | desmarcada = en esa banda el amplificador no trabaja |
| W max (W máx.) | potencia máxima desde la radio: un recordatorio cuando llegas a la banda, desde el programa o desde el panel de la radio, y al conectar. El programa no la regula |
| ritardo PTT (ms), coda PTT (ms) (retardo PTT (ms), cola PTT (ms)) | vacíos = los generales |
| preampl. sul palo (preamp. en el mástil) | el PTT permanece cerrado al menos durante el **Ritardo minimo col preamplificatore** (Retardo mínimo con el preamplificador) antes de la señal |

El **Ritardo minimo col preamplificatore** (Retardo mínimo con el preamplificador) está arriba en la misma ventana: 200 ms por defecto, de 50 a 1000. Vale para CW, voz, RTTY y digitales. Si con ese oscilador la radio tuviera que ir a una frecuencia imposible, el programa lo dice, no transmite y no cambia nada: frecuencia, modo e indicativo siguen siendo los de antes. Vale también para spots, skeds y QSO «Da finire» (Por terminar).

**Dos bandas con la misma frecuencia intermedia** (por ejemplo 432 con oscilador 404 y 1296 con 1268, las dos desde 28 MHz): al pasar de una a otra la radio no se mueve, pero el amplificador y el dispositivo SO2R siguen la banda real. Si el amplificador tiene que ir a STBY, las antenas y los transverters controlados por el dispositivo SO2R cambian solo después de la confirmación. Si la confirmación no llega lees «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (El amplificador no confirma el STBY: antenas y transverter (SO2R) siguen en la banda anterior. No transmitas).

### Balizas

En **Impostazioni › Radio, keyer e audio…** (Configuración › Radio, manipulador y audio…) la casilla **Beacon** (Baliza) (activada por defecto) bloquea la transmisión en los segmentos de las balizas: 144,400–144,500, 432,400–432,490 y 1296,800–1296,994 MHz (frecuencia real, también con el transverter). Se puede ir a escuchar allí para comprobar la frecuencia; si se intenta transmitir (macros, CW, voz, TUNE) aparece un aviso y la radio no pasa a transmisión.

### PTT y retardos

| PTT | Cómo |
|---|---|
| cat | comando CAT a la radio |
| dtr / rts | línea del **Porta PTT** (Puerto PTT); vacío = el puerto del CW si el CW está en DTR/RTS (p. ej. DTR = CW, RTS = PTT), si no el puerto del CAT |
| vox | ningún comando del programa |

| Retardo | Por defecto | Qué hace |
|---|---|---|
| Ritardo PTT → CW (Retardo PTT → CW) | 50 ms | espera entre el PTT y el primer signo CW (radio y relé del amplificador) |
| Ritardo PTT → RTTY (Retardo PTT → RTTY) | 150 ms | tono de mark (AFSK) o PTT activado en mark (FSK) antes del primer carácter |
| Ritardo PTT → voce (Retardo PTT → voz) | 100 ms | en la ventana de las macros; se cuenta la parte que el PTT no ha esperado ya |
| Coda del PTT (Cola del PTT) | 30 ms | el PTT sigue activado tras el final del mensaje |

El retardo y la cola se pueden cambiar banda por banda en la **Tabella per banda…** (Tabla por banda…); donde está el preamplificador en el mástil el retardo no baja del mínimo elegido.

**PTT no liberado.** La radiofrecuencia en el cable USB, o el CAT que se cae mientras transmites, puede dejar la radio en transmisión. Si el programa pide volver a recepción y no tiene confirmación, junto a la frecuencia aparece en rojo **«PTT non rilasciato: controlla la radio»** (PTT no liberado: comprueba la radio) y la orden se repite cada segundo hasta que la radio responde; **Esc** lo reintenta enseguida. El texto desaparece solo. Si ocurre a menudo, pon ferritas en los cables.

**Tiempo máximo de transmisión** (por defecto 120 segundos, capítulo 15): si un mensaje o el PTT controlado por el programa sigue en el aire más tiempo, la transmisión se detiene, CQ automático incluido; un aviso llega 10 segundos antes. La cuenta vuelve a empezar con cada mensaje y con cada carácter escrito en directo. El micrófono y el manipulador de la radio no se tocan.

**Guardián.** Junto con el programa arranca un segundo proceso YA-CONTEST, sin ventana. Si el programa se cae o se cierra a la fuerza mientras transmite, el guardián devuelve enseguida la radio a recepción; si el programa se queda bloqueado, lo hace después de 5 segundos. En recepción no hace nada, y se cierra con el programa. Con un puerto serie y el programa bloqueado del todo, puede actuar solo después de que lo cierres desde el Administrador de tareas. Con IP-TRX-CTRL se encarga el servidor.

> ⚠ Atención: Estas protecciones no se han probado con radios reales, y no pueden hacer nada si la radio ya no escucha al PC: ten a mano el interruptor de la radio o del amplificador.

### TUNE

El botón **TUNE** transmite una portadora durante los segundos de **TUNE (secondi)** (TUNE (segundos)) (por defecto 5, de 1 a 60). Pulsa de nuevo TUNE, o Esc, para detenerla. Durante un mensaje TUNE no arranca; una macro CW por DTR/RTS pulsada durante el TUNE sale al final.

| Modo | Qué transmite |
|---|---|
| CW, SSB | la radio pasa a CW con la manipulación activada; con el manipulador de audio un tono continuo al tono del CW, la radio se queda en SSB |
| solo CW vía CAT | portadora fija en RTTY, en mark, con el PTT |
| RTTY | en AFSK solo el tono de mark; en FSK el PTT activado con la línea en reposo en mark |

Al terminar la sintonía la radio vuelve al modo anterior.

### Amplificadores

Sección **Amplificatore** (Amplificador) de la ventana de la radio:

| Modelo | Conexión |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM serie S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, o red |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, o red |
| FlexRadio PowerGenius XL | red |

El estado aparece en la barra inferior: OPER/STBY/TX, banda, potencia, ROE, temperatura y una posible avería (con ⚠, en color de alarma). **Clic** en el estado: OPER/STBY. **Ctrl+clic**: reinicio de las alarmas. Con **Banda automatica** (Banda automática) el amplificador sigue la banda de la radio, nunca durante la transmisión. Con un SPE Expert, el **botón derecho** abre su panel.

**Pannello SPE Expert** (Panel SPE Expert) (Impostazioni › Pannello SPE Expert… (Configuración › Panel SPE Expert…)): OPER, STBY, TUNE, antena, entrada, potencia L/M/H, luz de la pantalla, apagado, y los medidores: potencia, ROE de antena y antes del ATU, tensión, corriente, temperaturas. En transmisión valen solo STBY y luz; TUNE solo en STBY. Si el amplificador no muestra el efecto de una tecla, el programa lo dice y no la repite: mira la pantalla. Con el Taurus 1.0K solo están OPER/STBY, luz y medidores. Se quita con **Pannello SPE Expert** en la sección Amplificatore (Amplificador).

**Accendi…** (Encender…) enciende el Expert desde el PC solo con el cable USB, tras una confirmación. No por red, no con la RS-232, no con el Expert 1K-FA ni con el Taurus 1.0K.

> ⚠ Atención: El encendido desde el PC nunca se ha probado en un amplificador real.

> ⚠ Atención: Los protocolos de los amplificadores se han probado con simuladores construidos a partir de los documentos oficiales, no con un amplificador real. Detalles en `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bandas del amplificador

El amplificador trabaja solo en las bandas **admitidas**: las que cubre el modelo, menos las que excluyas tú en **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Configuración › Radio, manipulador y audio… › Amplificador › Bandas excluidas para el amplificador) (por ejemplo los 6 m sin antena, o los 60 m si no quieres el amplificador allí: en el Italab los 60 m pasan por el filtro de 40 y es decisión tuya). También queda excluida una banda sin la marca **ampli** en la **Tabella per banda…** (Tabla por banda…).

| Modelo | Bandas cubiertas |
|---|---|
| ACOM serie S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, incluidos los 60 m |
| ACOM 2000A | 160–10 m, sin 60 ni 6 m |
| PowerGenius XL | 160–6 m, sin 60 m |

Cuando la radio va a una banda no admitida, según **Fuori dalle bande ammesse** (Fuera de las bandas admitidas):

- **STBY automatico** (STBY automático) (por defecto): el amplificador pasa a STBY y se transmite sin él; ningún comando de banda hacia esa banda. Antes de cada transmisión del programa (CW, RTTY, voz, teclado CW) el programa espera a que el amplificador confirme el STBY: si no lo confirma en un segundo, no transmite. También en una banda admitida espera hasta un segundo a que el amplificador confirme la banda: si no la confirma, lo pone en STBY y transmite solo con la radio.
- **Blocca la trasmissione del programma** (Bloquear la transmisión del programa): nada de PTT hasta que vuelvas a una banda admitida.
- **Solo avviso** (Solo aviso).

Con **Rimetti OPER** (Volver a OPER) el amplificador vuelve solo a OPER al regresar a una banda admitida, pero solo si el STBY lo había puesto el programa, sin alarmas y después de que el amplificador haya confirmado la banda correcta. Nunca comandos de banda, STBY u OPER mientras se transmite. Un cambio de banda o un STBY pedido mientras se transmite sale en cuanto se vuelve a recepción.

Las bandas del concurso **nunca bloquean** el amplificador: fuera del concurso se trabaja también para diplomas, incluidas WARC y 60 m. Con **Avvisa quando la banda non è del contest aperto** (Avisar cuando la banda no es del concurso abierto) solo aparece un aviso.

> ⚠ Atención: El programa controla solo las transmisiones que pasan por él. El PTT de pedal, el VOX o un manipulador conectado a la radio, y los amplificadores que siguen a la radio por su cuenta (CAT, BCD, Flex), escapan al control: el programa solo puede poner el amplificador en STBY. Después de un cambio de banda espera a leer STBY antes de pulsar el PTT. Para un bloqueo seguro hace falta hardware (por ejemplo la línea INHIBIT del KPA500 y del KPA1500).

#### ACOM 2000A: calentamiento, alta tensión y «no responde»

Al encenderlo, las válvulas del 2000A se calientan durante **2 minutos y medio** (manual ACOM, apdo. 4.1; menos si lo vuelves a encender antes de un minuto tras apagarlo). En ese tiempo el amplificador queda en STBY y se transmite solo con la radio.

- En la barra inferior aparece **RISCALDAMENTO 2:13** (CALENTAMIENTO 2:13) con la cuenta atrás. La cuenta parte del mensaje «encendido realizado» del amplificador, o del impulso de encendido enviado por el programa.
- **OPER queda bloqueado** hasta que el amplificador confirma la alta tensión: mensaje «HV ON», paso a OPERATE, o medida de la alta tensión por encima de 1000 V. Si la cuenta llega a cero sin confirmación, la barra muestra **RISCALDAMENTO: attesa alta tensione** (CALENTAMIENTO: esperando alta tensión) y OPER sigue bloqueado. El clic en OPER muestra el motivo.
- Si el programa se conecta a un 2000A ya encendido, la alta tensión llega en un par de segundos por las medidas (par «pl» en las medidas estándar). Mientras no llega, la barra muestra **HV non confermata** (HV no confirmada).
- Tras el apagado (comando o botón del mando a distancia) aparece **RAFFREDDAMENTO** (ENFRIAMIENTO) con los minutos transcurridos: los ventiladores giran hasta que el amplificador se apaga solo.

**Amplificatore non risponde: è acceso?** (El amplificador no responde: ¿está encendido?) Si el amplificador (ACOM S o 2000A) no envía nada durante 5 segundos, aparece este aviso. Si el programa sabe encenderlo (líneas DTR/RTS, por defecto las dos), el aviso tiene el botón **Accendi** (Encender): envía el impulso por las líneas DTR/RTS del puerto (3 segundos para el 2000A, 1 para los S). El protocolo del 2000A no tiene un comando de encendido: hace falta el cable que lleva DTR/RTS a la entrada de encendido. Mientras el amplificador calla, también el **clic en el estado** del amplificador lo enciende en lugar de hacer OPER/STBY. Tras un apagado ordenado el aviso no aparece, pero el clic para encender sigue.

**Mensajes de error del 2000A.** El amplificador envía los errores como número (Exx) y parámetro. Ni el protocolo ni el manual oficial dicen a qué texto corresponde cada número, así que la barra muestra «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Error Exx (parámetro yy): el mensaje está en la pantalla del mando ACOM). El texto real está en la pantalla. Debajo, los mensajes de la tabla 8-1 del manual del ACOM 2000A (julio de 2020), traducidos, con el remedio aconsejado. Los avisos V1–V4 (quita la excitación, excitación demasiado alta, datos de usuario perdidos, aviso de batería) ya tienen su nombre.

| Mensaje en la pantalla | En español | Qué hacer |
|---|---|---|
| ADC - OVERFLOW | convertidor A/D fuera de escala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | avería de la unidad de control de antena | revisa el cable entre la toma INTERFACE y la unidad de antena |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relé de antena cerrado (o abierto) cuando no debería | CTR |
| ARC FAULT | descarga (arco) | reintenta; revisa cable, conmutador, antena y tierra (contactos flojos, aislamiento) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | protección automática: excitación quitada | la excitación no se quitó en los 10 s siguientes a «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | avería del conmutador de banda | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | avería o tensión de polarización demasiado baja | SP5; CTR |
| CAT CONNECTION FAULT | avería de la conexión CAT | revisa el cable CAT y los ajustes CAT del amplificador y de la radio |
| COVER INTERLOCK OPEN | interruptor de seguridad de la tapa abierto | revisa la tapa; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF presente en el momento equivocado | ¿potencia inducida por un transmisor cercano? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frecuencia de excitación fuera de rango | revisa la frecuencia de la radio; SP5 |
| DRIVE POWER TOO HIGH | excitación demasiado alta | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | corriente de rejilla pantalla / de placa excesiva | RPA |
| FREQUENCY VIOLATION | frecuencia no permitida | hace falta la habilitación del distribuidor para esa banda (licencia) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | aire de salida de la válvula delantera / trasera demasiado caliente | tomas de aire (detrás) y salida (sobre las válvulas) libres; RPA |
| G1: EXCESSIVE GRID CURRENT | corriente de rejilla de control excesiva | RPA |
| G2: CURRENT TOO HIGH | corriente de rejilla pantalla demasiado alta | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | avería del circuito de rejilla pantalla | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tensión de rejilla pantalla demasiado alta / baja | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | corriente / tensión de filamentos fuera de límites | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamentos encendidos antes del inicio del tiempo de espera | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | alta tensión demasiado alta / baja | RETE |
| HV TOO LOW AT POWER ON | alta tensión demasiado baja al encender | revisa la conexión del transformador (manual ACOM, apdo. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | corriente de rejilla pantalla / de control / de placa presente cuando debería ser cero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relé de entrada cerrado cuando debería estar abierto | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | avería del condensador LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | datos guardados perdidos: revisa la batería | manual ACOM, apdo. 8.2 |
| LOW BATTERY DATA IS IN DANGER | batería baja, datos en riesgo | manual ACOM, apdo. 8.2 |
| LOW AIRFLOW | flujo de aire insuficiente | tomas de aire libres; RPA |
| LOW GAIN | ganancia baja | RPA; revisa el cable entre la salida de la radio y la entrada del amplificador |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflicto del microprocesador / avería del QSK | SP5 (para el QSK también CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tensión de los motores demasiado alta / baja | RETE (demasiado baja: revisa también el transformador) |
| REFLECTED POWER TOO HIGH | reflejada demasiado alta | revisa cable, conmutador, antena y tierra; ajusta la antena para la ROE mínima o usa un acoplador; prueba otra antena; ¿RF inducida por un transmisor cercano? |
| REMOVE AND REDUCE DRIVE POWER | quita y reduce la excitación | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF en la placa / en la rejilla cuando debería ser cero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tensión de pantalla presente antes del final de la espera | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentación interna fuera de límites | RETE |

Abreviaturas: **SP5** = apaga el amplificador 5 minutos y reintenta; **RPA** = reduce la excitación de la radio y haz el AUTO TUNE; **RETE** = revisa la tensión de red y que coincida con el selector de tensión; **CTR** = revisa el cable de mando desde la radio hasta la entrada KEY-IN.


### Rotores

De uno a cuatro rotores, en **Configuración › Rotores de antena…**. El rotor configurado en las versiones anteriores pasa a ser automáticamente el rotor 1. Sin rotores la ventana principal queda como estaba.

| Tipo | Conexión |
|---|---|
| YA-ROT en este PC | comandos UDP en el puerto 12000 y posición de retorno en el 12001 (en YA-ROT debe estar activa la escucha «PstRotator») |
| YA-ROT servidor en red | protocolo rotctld: puerto 4533 para el primer rotor, 4534 para el segundo… |
| Estación remota (IP-TRX-CTRL) | rotor 1–4 del servidor, o todos juntos, por la misma conexión de la radio (servidor 0.6.5 o posterior) |
| Hamlib | modelo Hamlib del rotor y puerto |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | puerto serie |
| PstRotator | comandos UDP (por defecto 127.0.0.1:12000) |
| Formato N1MM | UDP, puerto 12040 |

**Para cada rotor**: nombre, color (aguja y lóbulo en el mapa), **bandas servidas** (ninguna marcada = todas), anchura del lóbulo, antena bidireccional, corrección de la lectura, **desfase** para cuando se giran juntos (180 = antena montada al revés), elevación (si el rotor la tiene). La **rampa** hace que el rotor arranque y se pare suavemente: 50% de la velocidad, luego 75%, luego 100%, y lo contrario antes de llegar, con los segundos de cada tramo a elegir. Funciona con el Yaesu GS-232B y con rotctld (YA-ROT server): los demás controladores no tienen un comando de velocidad. El lóbulo sirve para el mapa, para el aviso «fuera del haz» y para la rotación automática; de 50 MHz en adelante, con el módulo VHF abierto, vale la anchura por banda escrita en el módulo.

**Panel.** Una fila bajo la franja de la radio: a la izquierda el rotor controlado (**Todos** = los de la banda en uso; al cambiar de banda se vuelve a Todos y ninguna antena se mueve), los grados para escribir a mano (con la elevación: `120/35`), **±°** (pasos de 1, 2, 5 y 10 grados en los dos sentidos: los clics seguidos se suman), **→ DX**, **LP** (camino largo), **⟲** y **⟳** (giro libre) y **STOP**; después un recuadro por rotor con la rosa de los vientos, la posición, el destino y, si hay más de uno, sus propios **→ DX** y **STOP**. Si ningún rotor sirve para la banda en uso, el panel lo dice. Se apaga en la pestaña **Opciones**. Con el **giro libre** la antena gira en ese sentido hasta que pulses STOP, o hasta el fin de carrera o el borde de un sector prohibido; hace falta un rotor que indique su posición. De 50 MHz en adelante, junto a STOP, aparece el aviso cuando la estación escrita está fuera del haz, o la dirección aconsejada por el módulo VHF: **Girar** lleva la antena allí. Con **Viento fuerte** activado en las opciones (de serie está apagado) el programa lee el viento de Open-Meteo cada cuarto de hora y, por encima del umbral, propone poner la antena alineada con el viento; no la mueve solo. Si la ronda de escucha del módulo VHF se detiene porque has girado la antena de otra forma, aparece **Ronda en pausa** con **Reanudar** y **Volver a …°**: la antena se mueve solo con el clic.

| Tecla | Qué hace |
|---|---|
| Alt+L / Alt+Shift+L | gira los rotores de la banda hacia la estación del campo del indicativo / camino largo |
| Ctrl+Shift+B | **detiene todos los rotores** |

Después de un **STOP** el programa dice «fermo» (parado) solo cuando ve la antena parada. Si el STOP no llega, lo repite durante dos minutos y te lo dice; si la antena sigue girando después de tres STOP, corta la corriente al controlador. EasyComm I no tiene el comando de STOP.

**Sectores prohibidos.** Se escriben uno por línea, en grados y en sentido horario, con un nombre si quieres: `120-150 tetto del vicino`. Un segundo intervalo en la misma línea, o un nombre que contenga dos números unidos por un guion (`casa 12-14`), se rechaza. La forma de antes, sin nombres y con punto y coma (`300-20; 90-110`), sigue siendo válida. Se ven en rojo en las rosas y en el mapa (se quitan en la pestaña **Opciones**), y la ronda de escucha salta las etapas que caen dentro. El rotor no va a ellos y, si se controla directamente, elige un camino que no los atraviesa; si no lo hay, no se mueve y el programa dice qué sector lo impide. Con YA-ROT, PstRotator, el formato N1MM y el servidor remoto solo se controla el destino, porque el camino lo deciden ellos.

**Seguridad.** Si el rotor tiene una orden pero la posición no cambia durante 10 segundos, o lleva girando más de 120 segundos, el programa lo detiene y avisa (**Rotor bloqueado** y **Giro más largo**, 0 = control apagado). Hace falta un rotor que indique su posición.

Después de una parada de seguridad la rotación automática, la Luna y la ronda de escucha ya no mueven ese rotor hasta que lo gires tú a mano la primera vez; el STOP no basta. El programa lo recuerda: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: detenido por seguridad. Prueba antes a girarlo a mano).

Si el rotor no arranca en absoluto, la orden puede haberse perdido: el programa la repite dos veces, con un aviso, antes de detenerlo. El tiempo total antes de la parada sigue siendo el mismo.

> ⚠ Importante: El STOP y los controles del programa no sustituyen los topes del rotor.

**Rotación automática** (pestaña **Opciones**): se elige por separado para HF, para 50 y 70 MHz y de 144 MHz en adelante, entre **nunca**, **solo si está fuera del haz** y **siempre**. En HF por defecto es **nunca**, y quien la tenía activada la encuentra de 50 MHz en adelante. Cuando el locator de la estación del campo del indicativo es conocido (escrito, de la call history o del chat KST), tras 1,2 segundos sin escribir el rotor gira hacia ella; no se mueve por diferencias por debajo de 3°. Mientras llamas CQ (RUN) no gira nunca solo, en ninguna banda: aparece «fuera del haz» con **Girar** (en HF solo si para esa banda la rotación automática está activada). Mientras transmites, también con el PTT pulsado a mano, no arranca. Después de un STOP o de una orden manual (grados, **→ DX**, giro libre) la antena no vuelve a arrancar sola para esa estación, ni siquiera si corriges su indicativo: el panel escribe «… è a 45°: fuori dal fascio» (… está a 45°: fuera del haz) con **Girar**, y la rotación automática se reanuda con la estación siguiente. Tampoco arranca para una estación recuperada de los QSO «Da finire» (Por terminar). De 50 MHz en adelante, sin locator, la dirección queda desconocida. En los concursos vía Luna nunca gira solo: ahí está **Luna**, en el panel de los rotores. Con un clic la antena sigue a la Luna, en acimut y, si el rotor la tiene, en elevación, moviéndose cada 2° (el paso y la elevación mínima están en las opciones); si la Luna está baja, espera a que suba. STOP, o cualquier otra orden al rotor, apaga el seguimiento. El botón aparece en los concursos con EME o MOON en el nombre, como el ARRL EME.

**Recorrido y overlap.** El recorrido va por defecto de 0 a 360°. Algunos rotores giran más allá de la vuelta completa, hasta 450° (p. ej. Yaesu G-450/G-800/G-1000 con el GS-232, muchos SPID): con el **Fin del recorrido** por encima de 360 el programa toma el **camino más corto** desde la posición actual. Si la antena está a 400° (es decir, 40° en el overlap) y pides 30°, el rotor va a 390° en lugar de volver atrás 370°; de 350° hacia 10° pasa por el norte y se para en 370°. Vale para GS-232, SPID, EasyComm y Hamlib (comprueba que el modelo acepte más de 359°). **Nord passante (fine corsa a Sud)** (Paso por el Norte (tope al Sur)) es para los rotores que atraviesan el norte; su overlap está al Sur y se escribe en **Overlap a Sud** (Overlap al Sur) (SPID, EasyComm y Hamlib; el GS-232 no). La verificación guiada pide tope, overlap y sectores para cada rotor, y tiene **Prova: gira di 10°** (Prueba: girar 10°), que arranca solo con el clic. YA-ROT, PstRotator y el servidor remoto gestionan el recorrido por sí mismos.

### SO2R: dispositivo OTRSP

YA-CONTEST controla los conmutadores SO2R con el protocolo **OTRSP** (Open Two Radio Switching Protocol de K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI y similares. Se configura en **Impostazioni › Radio, keyer e audio › SO2R** (Configuración › Radio, manipulador y audio › SO2R).

| Casilla | Por defecto | Qué hace |
|---|---|---|
| Dispositivo | ninguno | OTRSP |
| Porta COM del dispositivo (Puerto COM del dispositivo) | | puerto serie (también virtual) del conmutador |
| Velocità (Velocidad) | 9600 | 9600 8N1 según el protocolo |
| Cuffie (Auriculares) | solo la radio con el foco | mono (RX1/RX2), estéreo con la radio 1 a la izquierda (RX1S/RX2S), estéreo invertido (RX1R/RX2R) |
| Banda al dispositivo | apagada | en cada cambio de banda envía BAND1 y AUX1 con el código BCD de Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), para las salidas auxiliares usadas como decodificador de banda |

Qué hace el programa:

- Al arrancar pide nombre y firmware (**?NAME**, **?FW**) y los muestra en la barra; algunos dispositivos no responden, y los comandos salen igualmente. Luego envía **TX1** y la elección de auriculares para la radio con el foco.
- **Antes de cada transmisión** del programa (CW, RTTY, voz, TUNE) lleva el foco de transmisión a la radio que transmite (TX1/TX2) y espera 20 ms por los relés. **Nunca durante la transmisión**: el comando se rechaza.
- Los auriculares siguen a la radio con el foco, en el modo elegido. Si el dispositivo no sabe hacer estéreo, o el invertido, usa lo que sabe hacer (regla del protocolo).
- Si el dispositivo pide interrumpir la transmisión (evento **$AB**, por ejemplo porque cambiaste de radio desde su panel durante el PTT), el programa la interrumpe.
- PTT y CW pueden pasar por las líneas RTS (PTT) y DTR (CW) del mismo puerto: elige ese puerto para el PTT (rts) y para el CW (dtr) en la pestaña **Trasmissione** (Transmisión).

**Prueba manual**: el botón **Prova manuale…** (Prueba manual…) abre un panel con TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, la salida AUX1 y las consultas «?» (ping), ?NAME, ?FW, ?TX y ?RX. Debajo está el registro de lo que pasa por el puerto. Usa el dispositivo ya encendido, o abre el puerto elegido en la ventana.

> ⚠ Atención: Hoy YA-CONTEST controla **una sola radio**: el foco está siempre en la radio 1, y la radio 2 solo se prueba desde el panel manual. Para el SO2R completo faltan la segunda radio (CAT), la segunda línea de entrada, las teclas para intercambiar foco y estéreo (como Ctrl+Alt de DXLog) y el CQ alternado entre las dos radios. El protocolo se ha probado con un dispositivo simulado, no con un conmutador real.

## 11. Cluster y spots

En **Impostazioni › Rete…** (Configuración › Red…), sección **Cluster / RBN / skimmer**, elige un nodo de la lista: 58 nodos públicos con skimmer CW/RTTY (archivo `data/clusters.csv`), primero los servidores RBN, después los nodos italianos, los europeos y el resto del mundo. Junto al nombre está el tipo de skimmer. O bien elige una de tus dos **indirizzi tuoi** (direcciones propias) (host:puerto). Con **Connetti all'avvio** (Conectar al arrancar) el programa se conecta con tu indicativo; por defecto está desactivado. Si el cluster no envía nada durante 15 minutos, el programa se vuelve a conectar solo y lo dice en la barra inferior.

| Actividad | Nodo recomendado |
|---|---|
| Concursos CW | un nodo cercano con skimmer CW |
| Concursos RTTY | `telnet.reversebeacon.net:7000`, o un cluster con RTTY habilitado (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

En un concurso el flujo RBN es de cientos de spots por minuto: mejor un nodo cercano con filtros del lado del servidor. Los comandos de los filtros están en `docs/CLUSTER.md`.

### El bandmap

El panel **Bandmap e cluster** (Bandmap y cluster) muestra los spots de la banda actual en su frecuencia, sin límite de número (un spot desaparece solo cuando caduca, por defecto después de 30 minutos), sobre una regla vertical como en QARTest:

- **regla a la izquierda** con las frecuencias; **clic en la regla**: la radio va a esa frecuencia (la sugerencia bajo el ratón indica adónde);
- **línea naranja**: la frecuencia de la radio; el bandmap la sigue;
- **marca «CQ»** con una línea discontinua (solo HF): donde estabas llamando; un clic vuelve ahí en RUN, como Ctrl+Q;
- **marca tenue «non chiamata»** (no llamada): una estación escrita en S&P y dejada antes de llamarla (capítulo 5). No va al cluster;
- **rueda**: desplaza la banda; **Ctrl + rueda** o los botones **+ / −** del título: zoom (la elección se conserva);
- las etiquetas cercanas no se superponen: bajan una línea, con un trazo que apunta a la frecuencia real;
- en todas las disposiciones automáticas el bandmap es la primera columna a la izquierda;
- **Ctrl+A**: muestra u oculta el bandmap (en la disposición grande la columna se cierra y el log se ensancha);
- en **Impostazioni › Rete…** (Configuración › Red…), sección **Band map**: el **orden** (frecuencias crecientes o decrecientes de arriba abajo) y los **espacios libres**: si la casilla está activada, las zonas de la banda alejadas de cualquier spot al menos 500 Hz (CW, RTTY, digitales) o 3,5 kHz (SSB, AM, FM) se colorean con el color elegido (por defecto verde transparente, #3338B000); los dos valores se cambian allí. Se calculan solo a partir de los spots recibidos: un espacio sin spots no está necesariamente libre en el aire. En VHF y UHF quedan fuera los segmentos de las balizas, lo que está más allá de la banda (146 MHz en 2 m) y, en fonía, la parte baja de CW y EME (por debajo de 144,150). De 50 MHz en adelante, en fonía, la distancia depende de la fuerza vista en el espectro: 3 kHz de las voces débiles, hasta 10 kHz de las fortísimas. Si el CQ automático sale cerca de la frecuencia de llamada (p. ej. 144,300) aparece un aviso, pero el CQ sale igualmente. En la misma sección eliges **cuánto duran los spots**, de 5 a 240 minutos: una duración para los escritos por personas (cluster y chat) y otra para los automáticos (RBN y skimmer), por defecto 30 y 30. La misma duración vale para el panadapter. Si con el RBN el bandmap está demasiado lleno, baja la segunda;

- colores como en N1MM: en verde quien vale al menos dos multiplicadores distintos, en rojo quien vale uno, en azul claro los nuevos, en gris tachados los duplicados; en gris apagado (no tachadas) las estaciones que el reglamento no te deja trabajar (ARRL DX desde Italia: las que no son W/VE). Siguen visibles, cuentan como frecuencias ocupadas en los huecos libres para el CQ y Ctrl+Arriba/Abajo las salta; el estado se recalcula sobre el log con cada cambio, por banda y por modo; Los multiplicadores se destacan: indicativo sobre fondo verde o rojo sólido.
- **el comentario del spot cuenta**: el programa lee en él los valores del intercambio que necesita el concurso abierto y los usa para decir si el spot es un multiplicador. Reconoce las referencias IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), los locators («JN61FW»; con dos locators en la forma «IO91<ES>JN70» vale el segundo, el de la estación spotteada), las zonas CQ («Z14», «zone 14», «CQZ 14») e ITU («ITU 28»), los códigos de las listas del concurso (provincias, estados de EE. UU., provincias VE, secciones…) cuando en el comentario hay solo uno o está la palabra clave («PROV NA», «STATE IN», «DOK P03»). Las palabras comunes que parecen códigos (IN, OR, ME, NA, TO…) valen solo después de la palabra clave. Lo que ha dicho un spot sigue siendo conocido para la estación aunque llegue después un spot sin comentario (p. ej. del RBN); si el comentario no dice nada valen el log, la call history, el país (IOTA) y los locators conocidos;
- en los concursos IOTA junto al indicativo aparece la referencia leída; si el multiplicador ya está trabajado en el modo del spot pero falta en el otro modo en la misma banda aparece **→SSB** (o **→CW**), y a la llegada del spot un breve mensaje abajo («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Vale para todos los concursos cuyos multiplicadores cuentan por modo;
- los spots de bandas fuera del concurso no entran; los spots de modos fuera del concurso no se muestran (el modo es el declarado por el spot, si no se deduce de la frecuencia);
- **un solo lugar**: de una estación queda solo el último spot por banda y modo; si dos spots están a menos de 1 kHz vale la frecuencia más precisa. Los spots inciertos («forse …» (quizá …)) no tienen el fondo lleno de los multiplicadores;
- **clic** en un spot: QSY, indicativo en el campo y paso a S&P, como N1MM. La radio toma también el **modo del spot**, si el spot lo dice, si el concurso tiene un solo modo, o si la frecuencia está en un tramo claro de la banda (20 m: CW hasta 14070, SSB desde 14112; 144, 432 y 1296 MHz: CW por debajo de ,150, SSB de ahí en adelante), y solo si el concurso lo contempla; en los tramos inciertos el modo no cambia;
- **split y RIT** se apagan al ir a un spot, al escribir una frecuencia o al cambiar de banda; al girar el VFO se mantienen. Si el comentario dice dónde escucha la estación («UP 2», «DN 1», «QSX 14205») el spot lo muestra, y **un segundo clic en el mismo spot activa el split** en esa frecuencia. «UP» sin número vale 1 kHz en CW y digitales, 5 kHz en fonía;
- **Ctrl+↑ / Ctrl+↓**: spot anterior o siguiente en la banda, saltando los duplicados, los spots «forse …» (quizá …) y los ocultos por los filtros;
- **botón derecho** en un spot: quitarlo, o **… è di…** (… es de…) para asignar a la estación el país correcto (capítulo 5);
- **durante la transmisión** (mensaje CW, RTTY o de voz, teclado CW, PTT cerrado, o la radio que dice estar en TX, también con el PTT del micrófono o el pedal) el clic en los spots y en la regla, Ctrl+↑/↓, el clic en las etiquetas y en el espectro del panadapter y los QSY pedidos por el módulo VHF **no mueven la radio**: aparece solo el aviso «In trasmissione: QSY bloccato» (En transmisión: QSY bloqueado). Así un clic despistado no cambia la frecuencia (ni la banda del amplificador o del decodificador de banda) mientras sale RF. Se detienen también la ronda de escucha y la rotación automática. Si la radio aparece siempre transmitiendo, desactiva **Trasmissione letta dalla radio** (Transmisión leída de la radio) (capítulo 15).

**Filtros.** El botón **Filtri** (Filtros) en el título del band map abre un menú; las elecciones se conservan de un arranque a otro y valen también para las etiquetas del panadapter (y del panadapter del módulo VHF) y para Ctrl+↑/↓:

- **Mostrar las trabajadas en su frecuencia**: las estaciones trabajadas en S&P se quedan en el band map donde las trabajaste, durante el tiempo elegido en **Conservar las trabajadas durante** (por defecto 1 hora). Si un spot del cluster las da en otro sitio, se mueven enseguida. Los QSO hechos en Run no se marcan: allí la frecuencia es la tuya;
- **Señalar las voces vistas en el panadapter (SSB?)**: ver el panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Voces donde hay una estación ya comunicada: en gris («quizá…») y saltadas con Ctrl+Arriba/Abajo): activado por defecto;
- **Descartar los spots FT8 y FT4**: activado por defecto, quita los spots que los skimmers FT8 de algunos clusters envían por decenas en la misma frecuencia. Se reconocen por el modo, el comentario o la frecuencia. No se aplica si estás trabajando en FT8 o FT4 o en un concurso solo digital;
- **Nascondi i doppi** (Ocultar duplicados);
- **Nascondi i già collegati (banda e modo)** (Ocultar ya trabajados (banda y modo)): también las estaciones que el reglamento permitiría volver a trabajar;
- **Solo moltiplicatori** (Solo multiplicadores);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Ocultar a más de 800 km (de 50 MHz en adelante)): desactivado por defecto; los km se cambian en **Impostazioni › Rete…** (Configuración › Red…). Quien no tiene un localizador conocido se queda, y también quien te ha escrito en el chat o tiene un sked contigo;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Un solo lugar por estación, banda y modo; salta los spots «quizá…»): activado por defecto;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Al ir a un spot, poner la radio en su modo (CW, SSB, RTTY)): activado por defecto;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Al cambiar de estación, apagar split y RIT, y proponer el split de los spots «UP»): activado por defecto;
- **Skimmer: anche chi è in QSO** (Skimmer: también quien está en QSO): si se muestran también las estaciones a las que el skimmer de este PC oye responder a otra, sin llamar CQ. Se elige por separado **en HF** (desactivado por defecto) y **de 50 MHz en adelante** (activado por defecto);
- **Punti minimi** (Puntos mínimos): solo los spots que valdrían al menos esos puntos (las estaciones no trabajables desaparecen);
- las **fuentes**: spots del cluster, RBN y skimmers del cluster, skimmer de este PC, chat ON4KST (solo panadapter);
- **Mostra tutto** (Mostrar todo) quita los filtros.
- **Avisar cuando me spotean**: un aviso cuando tu indicativo aparece en el cluster mientras llamas CQ, y en particular si la frecuencia o el indicativo están mal. De serie está activado. Si el reglamento de tu categoría prohíbe el cluster, no lo uses.

Con un filtro activo el botón está en negrita y dice cuántos spots oculta, p. ej. «Filtri (12)». Las estaciones grises no trabajables siguen visibles hasta que un filtro las quita. Los spots ocultos **cuentan igualmente** como frecuencias ocupadas en los huecos libres para el CQ: un duplicado oculto no hace aparecer un hueco libre donde en el aire hay alguien.

Sin cluster el panel dice «Cluster non collegato: Impostazioni › Rete.» (Cluster no conectado: Configuración › Red.).

**Enviar un spot.** La macro `{SPOT}` (por defecto CW F10) envía `DX frequenza nominativo` para el indicativo del campo. **Alt+F3** hace lo mismo; con el campo vacío envía el último QSO hecho aquí, con **su** frecuencia, si tiene menos de 10 minutos. **Ctrl+Alt+F3** te anuncia a ti mismo: en los concursos donde el programa sabe que está prohibido pide antes confirmación (**Manda lo stesso** (Enviar igualmente) o **Annulla (Esc)** (Cancelar (Esc))); en los demás comprueba tú el reglamento.

### Aperturas de banda (según los spots)

**Ver › Aperturas de banda (según los spots)…** muestra, para cada banda HF de este puesto y continente, cuántas estaciones distintas se han oído desde tu continente en los últimos 10 minutos y la evolución de las últimas 3 horas. Con al menos 5 estaciones la banda queda resaltada: está abierta. Un clic en la banda lleva allí la radio. Hace falta el cluster conectado, mejor si es con el RBN.

### Dónde me oyen (RBN)

**Ver › Dónde me oyen (RBN)…** muestra qué skimmers oyen tu CQ: para cada banda de este puesto y continente cuántos hay en los últimos 15 minutos, la intensidad mediana y la evolución de las últimas 3 horas. Debajo está la lista de skimmers, del más fuerte al más débil. Sirve para elegir banda y antena, o para ver si conviene cambiar de frecuencia. Los skimmers solo oyen CW y RTTY, y hace falta un nodo del cluster que envíe los spots RBN.

## 12. Multioperador

Varias copias de YA-CONTEST en red comparten el log, con interlock de transmisión. Se configura en **Impostazioni › Rete…** (Configuración › Red…), sección **Multi-operatore (più PC in rete)** (Multioperador (varios PC en red)).

1. Todos los puestos abren el mismo concurso.
2. En un puesto: **Collega più postazioni** (Conectar varios puestos) activado, **Questa postazione** (Este puesto) = principale (principal).
3. En los demás: secondaria (secundario), con la **Indirizzo della principale** (Dirección del principal) (p. ej. 192.168.1.10).
4. **Nome della postazione** (Nombre del puesto) distinto en cada uno (p. ej. RUN1, MULT; vacío = nombre del PC). Si dos PC tienen el mismo nombre, el segundo se rechaza con un mensaje que dice que lo cambies.
5. Mismo **Porta TCP** (Puerto TCP) (por defecto 12070). La **Parola segreta** (Palabra secreta) la crea solo el principal: en los demás no hay que escribirla.
6. **Trasmettitore** (Transmisor): 1 (run) o 2 (mult / TX2).

**Dejar entrar un PC.** La primera vez un secundario pide entrar: arriba, en los dos PC, aparece el mismo código de 6 cifras. Si coincide, en el principal pulsa **Accetta** (Aceptar). El PC recibe la palabra y queda entre los **PC di fiducia** (PC de confianza) (**Impostazioni › Rete…** (Configuración › Red…)): las veces siguientes entra solo. Después de un **Rifiuta** (Rechazar) ese PC no insiste: **Chiedi di nuovo** (Pedir de nuevo) lo vuelve a intentar.

Si un PC de confianza se presenta con una clave distinta, la red se detiene y pregunta: **È lo stesso PC** (Es el mismo PC) solo si lo has reinstalado o le has puesto una versión más antigua. **Togli** (Quitar), en el principal, hace salir un PC y cambia la palabra; los demás reciben solos la nueva.

Un PC con una versión más antigua no sabe pedirlo: actualízalo, o copia en él la palabra a mano (**Mostra** (Mostrar) o **Copia** (Copiar) en el principal). Actualiza todos los PC a la vez, nunca con el concurso en curso.

Los QSO y los QTC de cada puesto llegan al log de los demás; también las modificaciones y los borrados. Un log ya lleno empieza con la primera sincronización. El estado de la conexión aparece en la barra inferior. Junto al log está el archivo `.multiop.json` con el estado de la compartición. En los concursos con número de serie, el número **se reserva en el puesto principal** cuando transmites el intercambio (en fonía, cuando pasas del indicativo al intercambio): es el que va al log y, mientras la red funciona, dos operadores nunca envían el mismo. Si el QSO no se completa, el número queda como un hueco en la serie. Si el principal no responde, un aviso dice que se usa el contador de ese PC.

**Log distinto.** Si el log de un secundario tiene otro indicativo (aunque esté vacío), o QSO separados más de 3 horas de los de la red, no se intercambia ningún QSO hasta que elijas: **Log nuovo vuoto** (Log nuevo vacío) (se llena con los QSO de la red; el de ahora queda en el archivo), **Unisci** (Unir) (los dos logs pasan a ser uno, para todos) o **Annulla** (Cancelar) (el puesto sigue desconectado; **Collega** (Conectar), en la franja de arriba, lo vuelve a intentar). Un log de prueba hecho poco antes del concurso puede parecer igual: compruébalo tú.

**Hora de los PC.** Si el reloj de un puesto y el del principal difieren en más de 2 segundos, aparece un aviso. Los relojes no se cambian: sincronízalos en el sistema operativo.

**CLEARLOG y borrados.** En red el log es uno solo. **CLEARLOG** solo se puede dar desde el puesto principal y vacía el log de todos, después de hacer una copia (capítulo 16). También un QSO borrado con Supr desaparece de todos: si lo hizo otro puesto, la pregunta dice cuál.

### Puestos en red y mensajes (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Ver › Puestos en red y mensajes…) (**Alt+J** o **Alt+I**, que también la cierran) abre una ventana que dice qué hace cada puesto: operador, banda, frecuencia, modo, RUN o S&P, QSO hechos, último QSO y las bandas que puede usar (columna **Sue bande** (Sus bandas)). Tu fila está resaltada; el punto amarillo es de quien transmite. Si otro puesto ha elegido bandas que también son tuyas, arriba lo dice una franja: **Va bene così** (Está bien así) la quita. No bloquea nada.

- **Mensajes.** Escribe abajo y pulsa **Intro**: el cursor vuelve al indicativo. **Alt+G** lleva directamente a escribir. En **A:** eliges **tutti** (todos) o un solo puesto, también con un clic en su fila. El asterisco marca los mensajes escritos solo a ti.
- **Passa nominativo** (Pasar indicativo) envía al puesto elegido el indicativo del campo, la frecuencia y el modo. Quien lo recibe encuentra el botón **Vai a …** (Ir a …) y el spot en su bandmap.
- Cuando llega un mensaje la ventana aparece sola y el cursor se queda en el indicativo. Si desmarcas **Compare da sola quando arriva un messaggio** (Aparece sola cuando llega un mensaje), con la ventana cerrada el mensaje se lee en la barra inferior.

Los mensajes se conservan mientras el programa está abierto.

### Si el principal se detiene

Si el principal responde pero no deja entrar al PC, la franja dice «Non collegato» (No conectado) y el motivo: palabra secreta, reloj, nombre ya usado, concurso distinto. En ese caso **Diventa principale** (Pasar a principal) no aparece: habría dos.

Después de 5 segundos sin respuesta, en los secundarios aparece arriba la franja «Rete caduta dalle …» (Red caída desde las …). Cada uno sigue registrando en su PC.

1. En **un solo PC** pulsa **Diventa principale** (Pasar a principal) y confirma: a partir de ahí los números de serie y los permisos para transmitir los da él.
2. Los demás puestos de la misma red local se conectan ahí solos y los QSO se unen, sin repetirse. Con una VPN, o si el cortafuegos bloquea los anuncios (UDP, mismo número que el puerto TCP), cambia a mano la **Indirizzo della principale** (Dirección del principal) en **Impostazioni › Rete…** (Configuración › Red…).
3. Cuando vuelve el antiguo principal, pregunta qué hacer: **Diventa secondaria** (Pasar a secundario) o **Resta principale** (Seguir como principal).

Los números de serie enviados por dos puestos mientras la red estaba caída se señalan (**Vedi** (Ver) muestra la lista), nunca se cambian: los corresponsales han copiado esos. La franja de la red caída se desactiva en **Impostazioni › Rete… › Rete caduta** (Configuración › Red… › Red caída).

### Reglas de transmisión

Con **Regole di trasmissione** (Reglas de transmisión) en «Automatica (dal contest e dalla categoria)» (Automática (según el concurso y la categoría)) las reglas proceden del reglamento del concurso abierto y de la categoría (capítulo 4):

| Categoría | Concurso | Reglas |
|---|---|---|
| single-op | todos | una señal cada vez; los cambios de banda solo si la categoría los limita (p. ej. EUHFC: 10 cambios de banda y modo por hora) |
| MULTI-OP, LIMITED o UNLIMITED | todos | una señal por banda |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dos señales en bandas distintas, como máximo 8 cambios de banda por hora y por transmisor |
| MULTI-OP, TWO | ARRL DX | como arriba, con 6 cambios por hora |
| MULTI-OP, TWO | IARU HF | dos señales en bandas distintas |
| MULTI-OP, ONE | CQ WW CW y SSB, All Asian, ARI DX, Russian DX, SAC | run más estación mult en otra banda, solo nuevos multiplicadores; 10 minutos por banda |
| MULTI-OP, ONE | CQ WW RTTY | run más estación mult en otra banda, solo nuevos multiplicadores; como máximo 8 cambios de banda por hora y por transmisor |
| MULTI-OP | WAE | run más estaciones mult en otras bandas, solo nuevos multiplicadores; 10 minutos por banda solo para la run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | una señal cada vez, como máximo 10 cambios de banda por hora |
| MULTI-OP, ONE | IARU HF | una señal cada vez, 10 minutos por banda |
| MULTI-OP, ONE | WW Digi | una señal a la vez, como máximo 8 cambios de banda por hora |
| MULTI-OP, ONE | ARRL 10 m | una señal cada vez |

Los demás concursos siguen su definición. La ventana indica qué regla vale para el concurso abierto. Las demás opciones de la lista imponen un reglamento.

Antes de cada transmisión (macro, voz, TUNE, teclado CW) el puesto pide permiso; si las reglas no lo permiten, la transmisión no sale y la barra inferior dice por qué. La estación mult transmite solo si el indicativo en curso es un nuevo multiplicador, cuando la regla lo exige.

**TX PROHIBIDO.** Cuando la regla no deja transmitir, encima del log parpadea un recuadro rojo con el texto amarillo **TX VIETATO** (TX PROHIBIDO), el motivo y cuánto falta: «20 m libera alle 18:32 · mancano 4:10» (20 m libre a las 18:32 · faltan 4:10), «cambi finiti: libera alle …» (cambios agotados: libre a las …), «stazione mult: solo nuovi moltiplicatori» (estación mult: solo nuevos multiplicadores), «è la banda della run» (es la banda de la run), o qué puesto está transmitiendo. CW, RTTY, digitales, mensajes de voz y TUNE están bloqueados, aunque la red se caiga; **el micrófono no**: en fonía decides tú. Un QSO hecho mientras la regla lo prohibía queda en el log y acaba entre los que hay que revisar (capítulo 5). El recuadro se desactiva en **Impostazioni › Rete… › TX VIETATO** (Configuración › Red… › TX PROHIBIDO); el bloqueo se mantiene.

**Un operador, dos PC y dos radios.** El mensaje de un QSO detiene el CQ de la otra radio, también el automático; para reanudarlo pulsa F1. Si la otra está enviando el mensaje de un QSO, el tuyo espera y sale solo cuando termina, como máximo durante 30 segundos; **Esc** lo quita. Aquí la señal de la otra radio no hace aparecer **TX VIETATO** (TX PROHIBIDO).

**Varios operadores en la misma banda.** El QSO tiene prioridad sobre el CQ. Si otro puesto está en QSO, tu CQ automático se detiene, la línea de la transmisión dice a quién se espera («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: espero, POSTO2 está en QSO con DL1ABC)) y luego se reanuda solo. El QSO del otro vale mientras tenga el indicativo en el campo, y durante 45 segundos desde su última transmisión. F1 pulsado a mano, sin CQ automático, sale enseguida. Se desactiva en **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Configuración › Red… › CQ automático y QSO de los demás).

**Quién hizo el QSO.** Escribe **RUN** o **MULT** en el campo del indicativo para decir si este PC es el transmisor 1 o 2. También con un solo PC valen para los QSO que siguen, si la categoría tiene dos señales. El número va en la última columna del Cabrillo y se corrige en **Modifica QSO** (Modificar QSO).

> ⚠ Atención: Las reglas proceden de las definiciones de los concursos y los reglamentos cambian de un año a otro: compruébalas antes del concurso. El multioperador se ha probado solo con pruebas simuladas, no con dos PC reales en red: haz una prueba antes del concurso.

### IAC en grupo: varios operadores, cada uno con su indicativo

En el IAC cada indicativo lo usa solo su titular. Un grupo puede operar con un solo log, desde el mismo PC o desde varios PC en red: cada operador tiene sus duplicados, sus bonus, sus puntos y sus archivos EDI. Con un indicativo de sección (IQ) el log sigue siendo único, con los operadores en el campo de operadores.

**Los operadores.** En **Impostazioni › Operatori, ognuno col suo nominativo…** (Configuración › Operadores, cada uno con su indicativo…) pulsa **Aggiungi un operatore** (Añadir un operador) y escribe indicativo, localizador, vatios, nombre, e-mail, PClub (el código de la sección ARI, 3 caracteres) y, si hace falta, la subcategoría. Localizador y vatios vacíos son los del titular del log. Arriba están las reglas que hay que saber antes de empezar. Si corriges un indicativo, también el del titular, cambia en los QSO ya hechos y en las entradas por terminar, aquí y en los demás puestos conectados; quien esté operando allí con ese indicativo toma el correcto. Un log nuevo lo empieza el titular.

**Cambiar de operador.** Clic en el indicativo que está junto a **Operatore:** (Operador:), bajo los campos, y elige quién opera ahora; o bien escribe **OPON** e Intro. A partir de ahí indicativo, localizador y potencia son los suyos en los mensajes, en los QSO y en la puntuación. En el log la columna **Operatore** (Operador) dice de quién es cada QSO. Al reabrir el log se sigue con quien estaba operando.

**Varios PC en red.** Cada QSO sigue siendo de quien lo hizo. Pero **los datos de los operadores no pasan por la red**: indicativo, localizador y lo demás hay que escribirlos en cada PC. Solo pasa la corrección de un indicativo, a los PC conectados en ese momento: en un PC que estaba desconectado, corrígelo también allí. Si llega un QSO de un operador que allí no está, en la línea **Operatore** (Operador) aparece **⚠ NOMINATIVO: da completare** (⚠ INDICATIVO: por completar): clic, comprueba indicativo y localizador, luego **OK**. Sus QSO no cuentan para los demás; mientras el localizador está vacío los km se cuentan desde el del titular. Si en lugar del indicativo hay «?», escribe quién hizo esos QSO.

**Copiar del log anterior.** Prepara una lista, **no registra QSO**: el reglamento exige que cada operador haga de verdad el suyo.

- La lista muestra las estaciones trabajadas por el operador anterior, o por otro que elijas, en esa banda y en esa jornada.
- Un clic en una estación, o **Alt+D** para la primera, pone en los campos el indicativo y el localizador, por confirmar. La frecuencia no cambia y no se transmite nada.
- Llama a la estación y haz el QSO: entra en el log con Intro, con su reporte y su hora. Después la estación desaparece de la lista.

**Un EDI por operador y por banda.** **File › Prepara i log EDI per l'invio…** (Archivo › Preparar los logs EDI para el envío…) los escribe todos a la vez; con **File di:** (Archivos de:) eliges de quién mirar la comprobación. Cada uno envía los suyos. La subcategoría (NEWBIE, PORTATILE) va en las notas del archivo. Si importas el archivo EDI, Cabrillo o ADIF de un operador que no está en el log, entra en el grupo con sus QSO; el resumen previo a la importación lo dice. Después comprueba sus datos entre los operadores.

**Qué sale, y con qué indicativo.** Un QSO sale solo con el indicativo de quien lo hizo. Donde el servicio admite un solo indicativo, los demás QSO quedan fuera y un aviso dice cuántos son.

| Salida | QSO que salen | Indicativo |
|---|---|---|
| LoTW, y QRZ desde la ventana de envío | los de quien opera ahora; para los demás cambia de operador y repite | quien opera, con su Station Location y su clave QRZ |
| QRZ, mientras operas | los del titular | titular |
| Club Log | los de un solo operador | el escrito en **Nominativo del log** (Indicativo del log); si está vacío, el titular |
| QLog, ADIF, CSV, etiquetas QSL | todos | cada uno el suyo |
| Vías de envío UDP | todos; si la vía tiene un **nominativo di stazione** (indicativo de estación), solo los suyos | cada uno el suyo |
| Cabrillo y resumen | los de quien opera ahora | quien opera |
| EDI | todos, un archivo por operador y por banda | cada uno el suyo |
| Puntuación en línea | la puntuación de quien opera ahora | quien opera |
| Copia en el log de estación | los del indicativo de ese log | el del log de estación |

> ℹ Nota: Aparece un aviso si tu indicativo lleva /QRP, /P o /M, o si en grupo estás en CW o en digital: el reglamento los prohíbe, el programa no bloquea. Nunca dos operadores transmitiendo a la vez. La línea **Operatore** (Operador) se desactiva con **Operatori in gruppo** (Operadores en grupo) (capítulo 15).

## 13. Red: Club Log, QRZ, QLog, puntuación en línea, WSJT-X

Todo en **Impostazioni › Rete…** (Configuración › Red…); con OK las conexiones se reinician.

### Otros programas (UDP)

**Messaggi UDP come N1MM** (Mensajes UDP como N1MM) (hacia 127.0.0.1:12060): RadioInfo y spots, para programas como HamContestMap, rotores, estadísticas y **decodificadores de banda en red**. Los QSO salen por las vías de envío. Varios destinos se separan con un espacio, p. ej. `127.0.0.1:12060 192.168.1.255:12060` (el segundo es el broadcast de la red de casa).

**RadioInfo** sale **enseguida** en cada cambio de banda, de modo, de transmisión (inicio y fin de TX), de split o de frecuencia de TX, de Run/S&P, y cuando la frecuencia se mueve más que el umbral **RadioInfo subito oltre (Hz)** (RadioInfo inmediato a partir de (Hz)) (por defecto 1000 Hz; los movimientos pequeños se suman). Los cambios seguidos, como el VFO girado deprisa, se agrupan: como máximo 5 paquetes por segundo, y sale siempre el último estado. Sin cambios sale de todos modos cada 10 segundos, como N1MM. El paquete tiene los campos de la documentación de N1MM: `Freq` y `TXFreq` en **decenas de Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` y `FocusRadioNr` (hoy 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (el operador de turno), `FunctionKeyCaption` (la última tecla F usada), `RadioName` e `IsConnected` (la radio conectada por CAT).

**Decodificadores de banda en red.** Los decodificadores de banda que leen el RadioInfo de N1MM, como el **StationLink 8** y el **GhostBD** de HRS (Ham Radio Server), conmutan antenas y filtros según `Freq` y `RadioNr`: añade al destino la dirección del decodificador (o el broadcast de la red) con el puerto que escucha, normalmente 12060. En el StationLink la escala es «Hz per unit = 10». Con el envío inmediato el decodificador conmuta un instante después del cambio de banda, no hasta 10 segundos después.

**Vie d'invio dei QSO** (Vías de envío de los QSO): cada QSO registrado sale por todas las vías activadas, tantas como se quiera, cada una con su formato, dirección y puerto (varios destinos con «;»):

| Formato | Para | Notas |
|---|---|---|
| N1MM (XML) | HamConnect de HamAward (127.0.0.1:12060), N1MM y programas que lo leen | también las correcciones y los borrados de QSO |
| WSJT-X ADIF | logs de estación que reciben los QSO de WSJT-X (p. ej. Log4OM en el 2237), otras instancias de log | como el mensaje «Logged ADIF» de WSJT-X |
| ADIF | logs que aceptan un QSO en ADIF por UDP | texto ADIF puro |

El **nominativo di stazione** (indicativo de estación) de una vía sustituye al tuyo en esa vía: sirve para un Award en HamAward, que quiere el indicativo de la estación especial. En grupo en el IAC, en cambio, la vía envía solo los QSO de ese indicativo (capítulo 12). Por defecto hay dos vías: HamConnect/N1MM y el log de estación en el 2237 (desactivada).

> ⚠ Atención: No mandes una vía al mismo puerto en el que YA-CONTEST recibe de WSJT-X: dos programas en la misma máquina no pueden escuchar el mismo puerto (salvo con multicast). Los QSO de YA-CONTEST que vuelven se ignoran de todos modos.

**WSJT-X / JTDX / MSHV / NBMODES** (desactivado por defecto, puerto 2237): las decodificaciones aparecen en el Testo ricevuto (Texto recibido), los QSO registrados por WSJT-X entran solos en el log («Registrato da …» (Registrado por …)), con el localizador decodificado si el intercambio no lo contiene; el mismo QSO llegado dos veces se descarta. El modo sigue a WSJT-X solo si la radio está en DATA o si no hay CAT; en CW, SSB y FM sigue siendo el de la radio. En los concursos sin fonía lo sigue también en SSB. Sin CAT la banda la dice WSJT-X: 28,074 MHz son los 10 metros, o los 144 MHz si en la **Tabella per banda…** (Tabla por banda…) está ese transverter y el concurso es solo VHF. Si el concurso no admite ese modo el QSO no entra en el log: queda en el de WSJT-X, y un mensaje lo dice. Si el puerto ya lo usa otro programa (JTAlert, GridTracker, otro logger) usa la **Indirizzo multicast** (Dirección multicast) 224.0.0.1, la misma en WSJT-X (Settings › Reporting › UDP Server): así reciben todos. Cuentan solo los programas que funcionan en este PC; si tu WSJT-X está en otro ordenador activa **Da un altro PC** (Desde otro PC).

### Puntuación en línea

La puntuación en línea publica tu puntuación declarada en marcadores en tiempo real mientras el concurso está en curso. **De serie está desactivada**: YA-CONTEST no envía nada hasta que la activas tú.

**Cómo se activa.** De dos maneras, a elegir:

- para un solo concurso: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Configuración › Datos y categoría de este concurso… › Enviar la puntuación), o **Impostazioni › Rete… › Questo contest** (Configuración › Red… › Este concurso);
- para todos los concursos: **Impostazioni › Rete… › Tutti i contest** (Configuración › Red… › Todos los concursos).

Los concursos nuevos empiezan siempre desactivados, salvo que hayas elegido **Tutti i contest** (Todos los concursos).

**Qué se envía y a quién.** Cada **n minutos** (de serie 5, de 2 a 60) sale un mensaje XML `<dynamicresults>`, el mismo formato de N1MM, Win-Test, DXLog y QARTest. Contiene:

- indicativo, operadores (solo los indicativos) y club;
- la categoría del concurso: operador, asistencia (ASSISTED o NON-ASSISTED), bandas, potencia, modo, transmisores, estación, tiempo y overlay;
- zona CQ e ITU, sección o provincia, prefijo DXCC y locator;
- para cada banda QSO, puntos y multiplicadores; después los totales y la puntuación.

El log no se envía: ningún indicativo trabajado, ningún e-mail, ninguna dirección. Elige los servidores:

| Servidor | Cómo se envía | Cuenta |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST a `https://contestonlinescore.com/post/`, XML en UTF-8, autenticación HTTP Basic | Perfil gratuito en contestonlinescore.com/profile: **Nominativo COSB** (Indicativo COSB) y **Password COSB** (Contraseña COSB). El indicativo principal autentica también los demás indicativos del perfil. |
| **contestscope.com** (ContestScope) | Ningún envío aparte: ContestScope muestra las puntuaciones llegadas a COSB | Marcarlo activa COSB. La cuenta de ContestScope solo sirve para las vistas personales (MY RACE, Cockpit). |
| **contest.run** (Live Score de R4WW) | POST a `http://contest.run`, mismo XML | Opcional. Sin **utente** (usuario) y **password** (contraseña) el envío es anónimo y durante el concurso el indicativo aparece en parte oculto. Con un usuario registrado (gratuito, debe coincidir con el indicativo del concurso) la puntuación está protegida. La dirección documentada no está cifrada. |
| **Altri server** (Otros servidores) | Uno por línea, mismo XML (p. ej. `https://hamscore.com/postxml/`), con **Utente** (Usuario) y **Password** (Contraseña) comunes | Según el servidor. |

Algunos concursos tienen nombres distintos de un servidor a otro, y YA-CONTEST los adapta solo. Por ejemplo el Contest delle Sezioni ARI pasa a ser ARI-SEZIONI. El IARU R1 VHF pasa a ser VHF-REG-1 en COSB y REG1-50, REG1-145 o REG1-432-UP en contest.run, según la banda de la categoría.

**Errores y reintentos.** La barra muestra un aviso solo cuando el resultado cambia. Los avisos están en italiano: indicativo o contraseña no aceptados, concurso cerrado o no reconocido, categoría rechazada, servidor no alcanzable. Sin red, o con el servidor momentáneamente fuera de servicio, el envío se reintenta después de 1, 2, 4… minutos, nunca más a menudo que el intervalo elegido. Los errores que no se resuelven solos, como una contraseña equivocada o un concurso cerrado, se reintentan solo en el intervalo siguiente. Solo cuenta la última puntuación: las intermedias no enviadas se descartan. **Ultimo invio** (Último envío) muestra el resultado e **Invia ora** (Enviar ahora) envía enseguida, con la configuración ya guardada.

**Cuándo sale.** La puntuación sale sola durante el concurso y hasta 6 horas después del final. Si reabres el log más tarde para corregirlo ya no sale nada; **Invia ora** (Enviar ahora) la envía de todos modos, una vez. Si el programa no conoce las fechas del concurso, sale siempre.

> ℹ Nota: Respecto a las versiones anteriores el envío ha pasado al formato documentado por contestonlinescore.com: XML en bruto con indicativo y contraseña. Antes se enviaba un campo de formulario sin autenticación. Si habías activado **Invia il punteggio** (Enviar la puntuación), la elección se mantiene y vale para todos los concursos. En el primer arranque un aviso recuerda introducir el indicativo y la contraseña COSB. Si no lo habías activado, sigue desactivado.

> ⚠ Atención: Algunos reglamentos limitan lo que una estación NON-ASSISTED puede mirar durante el concurso. ContestScope, por ejemplo, oculta los detalles por banda según la categoría declarada. Comprueba el reglamento del concurso.

### Copia de seguridad

**Cartella di copia (anche cloud)** (Carpeta de copia (también en la nube)): por ejemplo la carpeta de OneDrive o Dropbox, o una memoria USB. Escríbela o elígela con **Sfoglia…** (Examinar…). El log se copia cada 10 QSO y cada 10 minutos en un archivo nuevo, `… .copia-data-ora.yalog`; se conservan las últimas 5 copias de cada log.

Si falta la carpeta, cuando abres un concurso nuevo una franja amarilla arriba la propone: **Scegli la cartella…** (Elegir la carpeta…), **Non chiedermelo più** (No preguntármelo más) o **Chiudi** (Cerrar) (casilla **Senza cartella** (Sin carpeta)). Si la copia deja de hacerse, por ejemplo porque la memoria USB se ha desconectado, la franja lo dice con el motivo hasta que se reanuda; el log abierto no se ve afectado.

### Club Log

Con **Invia i QSO a Club Log** (Enviar los QSO a Club Log) cada QSO recién registrado va a clublog.org en el concurso **DXpedition**; con **Anche nei contest** (También en los concursos) en todos los concursos. Sin red los QSO quedan en cola y salen cuando vuelve. Si Club Log rechaza un QSO, la barra inferior dice cuál y por qué, y los demás siguen saliendo. Hacen falta **E-mail**, **Password** (mejor la «Application Password» de Club Log), **Nominativo del log** (Indicativo del log) (vacío = el del concurso abierto) y la **Chiave API** (Clave API), que Club Log facilita a petición a través de su helpdesk.

**File › Invia tutto il log a Club Log** (Archivo › Enviar todo el log a Club Log) envía todo el log en un archivo: para el primer envío o tras una larga ausencia de red. En grupo en el IAC salen solo los QSO de un indicativo (capítulo 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Buscar los indicativos en QRZ): tras una breve pausa al escribir, debajo del campo aparecen nombre, ciudad, localizador, QSL manager y LoTW. Datos completos con la suscripción XML de QRZ; sin ella, solo una parte. **Invia i QSO al logbook QRZ** (Enviar los QSO al logbook de QRZ) (DXpedition, o también en los concursos) con la **Chiave API del logbook** (Clave API del logbook), que se copia de la configuración del logbook en qrz.com. En grupo en el IAC salen solos únicamente los QSO del titular (capítulo 12).

> ℹ Nota: En los concursos que prohíben las bases de datos de indicativos (WRTC) el check partial usa solo los indicativos ya trabajados; N+1 y QRZ están desactivados.

**LoTW y QRZ al terminar el concurso.** **File › Invia i QSO a LoTW e QRZ…** (Archivo › Enviar los QSO a LoTW y QRZ…) envía a las dos plataformas los QSO del log abierto que aún no has enviado. Vale para cualquier concurso y para el log de estación. Marca adónde enviar y pulsa **Invia** (Enviar); debajo de cada opción aparece el resultado, y en el log queda marcado lo que ya se ha enviado. En grupo en el IAC salen solo los QSO del operador de turno (capítulo 12).

- **LoTW** pasa por **TQSL** de la ARRL, que debes tener instalado con tu certificado. Elige la **Station Location** (tiene que ser del indicativo usado en el log). La contraseña del certificado, si la hay, la pide TQSL.
- **QRZ.com** necesita la **Chiave API del logbook** (Clave API del logbook), que está en la configuración del logbook en qrz.com. Los QSO salen uno a uno, unos dos por segundo: 1000 QSO son unos diez minutos. **Ferma** (Detener) interrumpe; la próxima vez se sigue desde donde estabas.

Los duplicados y los QSO «Non contare» (No contar) no se envían. Un QSO corregido después del envío vuelve a estar entre los pendientes de enviar. **Invia di nuovo anche i QSO già inviati** (Enviar de nuevo también los QSO ya enviados) empieza desde cero: QRZ y LoTW reconocen los duplicados.

### QLog

[QLog](https://github.com/foldynl/QLog) es el libro de guardia de estación de OK1MLG. Con **Invia i QSO a QLog** (Enviar los QSO a QLog) (Impostazioni › Rete › QLog (Configuración › Red › QLog)) cada QSO registrado va también al log de QLog, en todos los concursos (los duplicados no). **File › Invia tutto il log a QLog** (Archivo › Enviar todo el log a QLog) envía el log entero y salta los QSO que QLog ya tiene (mismo indicativo, banda, modo y minuto): se puede repetir sin crear duplicados. Hay dos **Metodi** (Métodos):

- **Database (qlog.db)** (Base de datos): YA-CONTEST escribe directamente en el archivo de QLog. **File qlog.db** (Archivo qlog.db) vacío = el predeterminado: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Examinar…) para otro archivo. Antes de escribir YA-CONTEST comprueba la versión del esquema del log (probada hasta la 45) y las columnas necesarias: si no las reconoce no escribe y lo dice. Con **Copia di sicurezza** (Copia de seguridad) activada, antes de la primera escritura de cada sesión copia qlog.db junto al original (`qlog.db.yacontest-data-ora.bak`, se guardan las últimas 5). **Prova** (Probar) abre el archivo en solo lectura y muestra su esquema.
- **UDP (WSJT-X Logged ADIF)**: YA-CONTEST envía cada QSO como lo envía WSJT-X a la **Indirizzo UDP di QLog** (Dirección UDP de QLog) (por defecto 127.0.0.1:2237; en QLog: Configuración › WSJT-X). Es el método más seguro mientras QLog está abierto: QLog registra el QSO por sí mismo, con su perfil de estación. Si YA-CONTEST también recibe de WSJT-X en el 2237, cambia uno de los dos puertos.

Qué pasa: indicativo, fecha y hora, frecuencia, banda, modo y submodo, reportes, intercambio enviado y recibido (STX/SRX y STX_STRING/SRX_STRING), locator y distancia si los hay, CONTEST_ID (nombre Cabrillo del concurso), operador, indicativo y locator de la estación, país DXCC, continente, zonas CQ e ITU (de cty.dat), potencia, comentario. Los campos ADIF sin columna en QLog (como el intercambio completo de YA-CONTEST) van al campo «fields» de QLog y vuelven a salir en sus exportaciones ADIF.

> ⚠ Atención: Con el método Base de datos y QLog abierto, los QSO están en el archivo enseguida, pero la tabla del log de QLog no se actualiza sola: QLog relee la tabla cuando cambias de filtro o buscas, cuando registras un QSO en QLog o al reiniciar. YA-CONTEST escribe solo filas nuevas y nunca toca las de QLog: **las correcciones y los borrados hechos en YA-CONTEST no llegan a QLog** (con ninguno de los dos métodos); hay que repetirlos en QLog.

## 14. Exportaciones y envío del log

Menú **File › Esporta** (Archivo › Exportar):

| Opción | Archivo |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = día del primer QSO), Cabrillo 3 con el encabezado y la categoría del concurso, la puntuación declarada y los QTC. Se abre la misma ventana de **Prepara il Cabrillo per l'invio** (Preparar el Cabrillo para el envío) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | un archivo por banda (REG1TEST), nunca bandas distintas en el mismo archivo: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, en la carpeta que elijas; si el reglamento quiere un nombre propio se usa ese (Romagna: `NOMINATIVO_432F.edi`); el modo de cada QSO en SSB/CW se deduce de los dos reports (2 cifras = fonía, 3 cifras = CW): 1 SSB, 2 CW, 3 transmitido SSB y recibido CW, 4 transmitido CW y recibido SSB. Para un QSO mixto basta con corregir el report recibido. Los reports que terminan en s, a o m (59s, 55a) quedan como los has escrito y no cambian el modo |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Etiquetas QSL (CSV para imprimir)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Resumen de puntuación…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, puntos y multiplicadores por banda, duplicados, QTC, ODX, puntuación |

Particularidades del Cabrillo, según los reglamentos:

- LOCATION: estado o sección para EE. UU. y Canadá, «DX» para los demás; para ARI Sezioni y 40/80 el código ASC (o NM);
- RST en el intercambio solo si el concurso lo prevé;
- número de serie recibido con 3 cifras («7» → «007»);
- referencias IOTA en la forma con guion (EU-031) en los concursos con campo IOTA;
- columna del transmisor para WRTC, para los multi-two y para los multi-single que admiten la estación mult;
- CQ WW RTTY: «DX» para las estaciones fuera de EE. UU. y Canadá; IOTA: CATEGORY-DXPEDITION.

**Importar.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Archivo › Importar › Log Cabrillo, ADIF o EDI…) muestra primero un resumen de todos los archivos elegidos: indicativo, fechas, QSO nuevos y ya en el log, y los avisos (otro concurso, otro indicativo, fuera de horario). Con **Importa** (Importar) el programa hace una copia del log junto al original y añade los QSO, saltando los ya presentes (mismo indicativo, banda, modo y minuto; si en el archivo hay dos en el mismo minuto y en el log uno solo, el otro entra). En los concursos WAE, del Cabrillo (también el de N1MM) entran además los **QTC**, recibidos y enviados, sin repetir los que ya están. **File › Importa › Definizione di contest N1MM (.udc)…** (Archivo › Importar › Definición de concurso N1MM (.udc)…) añade un concurso (guardado en `contest` en el perfil): comprueba puntos y multiplicadores, el UDC no los describe todos. **Modifica › Annulla ultima modifica al log** (Editar › Deshacer última modificación del log) lo quita todo a la vez, incluidos los QTC, también en los demás puestos.

**Importar un archivo EDI.** En el resumen, un QSO ya está en el log si tiene la misma estación y banda con menos de 10 minutos de diferencia (donde el modo cuenta para los duplicados, CW y fonía son dos QSO). Las líneas `ERROR` quedan fuera.

El envío del log al organizador se hace desde su web o por correo electrónico, con el archivo Cabrillo (o EDI) exportado.

### Preparar el Cabrillo para el envío

**File › Prepara il Cabrillo per l'invio…** (Archivo › Preparar el Cabrillo para el envío…) vuelve a comprobar el log y prepara el archivo, en una sola ventana:

- la **categoría** elegida y las demás posibles, con QSO, puntos, multiplicadores y puntuación de cada una y cuántos QSO quedarían fuera; **Passa a questa** (Pasar a esta) la cambia;
- la **puntuación declarada**: la de tu categoría, no la de todo el log (si por ejemplo estás en 20 m cuentan los 20 m);
- **adónde se envía** y el plazo, calculado según el reglamento: compruébalo en el sitio del concurso;
- los **avisos**: datos que faltan (nombre, e-mail, operadores), intercambios incompletos, zonas a 00, QSO fuera de horario, bandas o modos no previstos, y lo que encuentra la verificación del reglamento. Doble clic en una línea: corriges el QSO.

**Salva il Cabrillo…** (Guardar el Cabrillo…) escribe el archivo; se puede guardar aunque queden avisos. **Ricontrolla** (Volver a comprobar) rehace la cuenta. **Log inviato** (Log enviado) marca en el log que lo has enviado, y se quita pulsándolo de nuevo; está también en la ventana de los logs EDI.

**File › Quale categoria?…** (Archivo › ¿Qué categoría?…) muestra solo la comparación entre las categorías, también durante el concurso. La comprobación se desactiva ahí o en **Dati e categoria** (Datos y categoría): entonces la puntuación declarada es la de todo el log.

**Logs por enviar.** Al arrancar una ventana recuerda los logs de concurso terminados y aún no marcados como enviados, con el plazo y el tiempo que queda (hasta 7 días después): **Apri il log** (Abrir el log), **Log inviato** (Log enviado) o **Ricordamelo la prossima volta** (Recordármelo la próxima vez). Se desactiva en la misma ventana o en **Dati e categoria** (Datos y categoría).

### Preparar los logs EDI para el envío

**File › Prepara i log EDI per l'invio…** (Archivo › Preparar los logs EDI para el envío…) escribe enseguida un archivo EDI por cada banda trabajada en `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (en la versión portátil en `profilo/EDI`; con **Cambia cartella…** (Cambiar carpeta…) eliges otra), más el informe `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, y los comprueba como hacen los robots de corrección (robot IARU/ARI, VHFcc, informes UBN). Arriba el resumen por banda: QSO, duplicados, puntos, puntuación, ODX, sección y categoría. Debajo los avisos, banda por banda y primero los errores: locators que faltan, no válidos o de 4 caracteres; locator distinto del de las bases de datos (call history, MasterVHF, CALL3, vhf.csv: se ven los dos) o del dado por la misma estación en otra banda; locator igual al tuyo; frecuencia fuera de la banda del archivo; duplicados no marcados; QSO fuera de las fechas o más largos que la duración del concurso; RST y números de serie que faltan, no numéricos, repetidos o con huecos; código de modo que no cuadra con los RST; indicativos no válidos; encabezado incompleto (PCall, PWWLo, PSect, PBand, RName, e-mail en RHBBS, operadores para el multioperador, TName); puntos, totales y ODX recalculados; distancias inusuales en microondas. En Europa el locator no se cambia durante el concurso: un QSO enviado con otro locator, o archivos de bandas distintas con PWWLo distintos, son errores. Un clic en un aviso selecciona el QSO en el log (doble clic en el log para corregirlo); luego **Ricontrolla e riscrivi** (Volver a comprobar y reescribir). Si no se ha elegido la sección del reglamento, la ventana lo dice y **Dati e categoria…** (Datos y categoría…) permite elegirla. **Apri cartella** (Abrir carpeta) muestra los archivos listos para subir a la web del concurso. Si has cambiado a mano un archivo EDI, el programa no lo reescribe por su cuenta: pregunta **Tieni il mio** (Conservar el mío) o **Riscrivi** (Reescribir). Un archivo conservado se queda como está aunque después corrijas el log; **Ricontrolla e riscrivi** (Volver a comprobar y reescribir) pregunta de nuevo.

**Dónde se envía.** Arriba están la dirección a la que enviar los logs, el plazo y las notas del reglamento, con **Apri** (Abrir) para ir al sitio o al correo. El programa no envía nada por su cuenta. Si las bandas vencen en días distintos, la columna **Entro il** (Fecha límite), junto a cada banda, dice su fecha; arriba y en el recordatorio al arrancar está la más próxima. En grupo en el IAC hay un archivo por cada operador y por cada banda (capítulo 12).

**Sección y datos de la estación.** La sección se elige banda por banda en la tabla. **Stazione per banda…** (Estación por banda…) guarda potencia, antena, altura y radio de cada banda, y vale para todos los concursos; una casilla vacía toma el dato único de la estación. Si los operadores escritos en el archivo no son los que hicieron los QSO, una línea lo dice y **Usa chi ha fatto i QSO** (Usar los que hicieron los QSO) lo arregla; **Elenco della stazione** (Lista de la estación) vuelve a la de antes. Las elecciones hechas banda por banda valen solo para ese log; si cambias sección u operadores en **Dati e categoria** (Datos y categoría), valen los nuevos en todas las bandas.

**QSO de 0 puntos.** Los QSO «Non contare» (No contar) salen como línea `ERROR`. Los hechos después del final, pasadas las 6 horas de la categoría, sin localizador o con el localizador de 4 caracteres donde hacen falta 6 quedan en el archivo con 0 puntos, fuera de los totales.

La verificación señala también: indicativo nunca visto y casi igual a uno conocido desde el mismo localizador, localizador distinto del habitual de una estación, indicativos de más de 14 caracteres, líneas de más de 75 caracteres, letras acentuadas, entradas repetidas o fuera de orden en el encabezado.

### Estadísticas y verificación de los logs

**Archivo › Estadísticas y verificación de los logs…** crea páginas web para publicar: puntuación, QSO por hora y por banda, continentes, multiplicadores, países y un mapa ampliable con países DXCC, call areas, cuadrículas y grupos IOTA. En los concursos con localizador están también las distancias y los QSO más lejanos. Las páginas se abren también sin Internet y se copian tal cual a cualquier espacio web.

**El concurso abierto**: la página de tu log.

**Una carpeta de logs**: los logs Cabrillo, EDI o `.yalog` de varias estaciones, por ejemplo los que recibe quien organiza un concurso. El programa reconoce el concurso, recalcula las puntuaciones y busca cada QSO en el log del corresponsal. Los resultados son:

| Resultado | Significado |
|---|---|
| confirmado | los dos logs concuerdan |
| no verificable | la otra estación no ha enviado el log: el QSO vale |
| indicativo erróneo | el QSO está en el log de una estación con un indicativo casi igual: anulado |
| intercambio erróneo | el intercambio anotado no es el transmitido: anulado |
| no está en el otro log | la otra estación ha enviado el log, pero el QSO no está: anulado |
| banda distinta | las dos estaciones lo han anotado en bandas distintas: anulado |
| hora distinta | las dos horas distan demasiado: el QSO vale, con un aviso |
| no admitido | fuera de horario, banda no prevista o no permitido por el reglamento: anulado |

La diferencia de hora admitida y la penalización se eligen en la ventana. El RST no se compara. Las líneas QTC del WAE no se cruzan. La clasificación es un cálculo del programa, no el resultado oficial del concurso.

**Comparación de 2 a 4 logs del mismo concurso**: una página con puntuación y QSO hora a hora, QSO y multiplicadores por banda, pausas y estaciones trabajadas por uno solo. Para cada estación enumera los multiplicadores perdidos, con la hora y el indicativo de quien los ha trabajado. También sirven tus propios logs de distintos años. La página contiene los QSO de todos los logs comparados: publícala solo si quienes los hicieron están de acuerdo.

Debajo del mapa de cada estación, **Revivir el concurso** muestra los contactos en el orden en que llegaron; con el cursor se va a una hora precisa.

En los concursos de CW la comprobación enumera también los caracteres mal copiados con más frecuencia, por ejemplo 5 escrito H: a cada uno los suyos en el informe privado, los de todos en la página inicial.

El resultado va en `Documenti/YA-CONTEST/statistiche`: la carpeta `sito` es para publicar; la carpeta `rapporti-privati` tiene un archivo por estación con sus errores y **no se debe publicar**: se envía a cada uno el suyo. En las páginas no hay nombres, correo electrónico, direcciones ni localizadores precisos de la estación, solo la cuadrícula (JN70).

Los grupos IOTA aparecen en el mapa si has descargado la lista (**Configuración › Bases de datos**): rellenos los comunicados en la banda elegida, solo con el contorno los comunicados en otras bandas. En las páginas solo aparecen los grupos comunicados, no la lista.

Lo mismo sin ventanas, desde la línea de órdenes:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

El primer comando solo necesita `--statistiche`, el segundo dos logs; el resto se puede omitir.

## 15. Configuración, ventana por ventana

### Bandas de este puesto

Se abre sola la primera vez en cada PC, nunca durante un concurso, y se vuelve a abrir desde **Impostazioni › Bande di questa postazione…** (Configuración › Bandas de este puesto…) (también desde el menú **Aiuto** (Ayuda)). Marca las bandas que puedes usar desde aquí: las demás desaparecen de botones, avisos de los spots y tablas, pero no se bloquean.

- Si la radio va a una banda no elegida, el programa la sigue, registra y lo dice una vez, con **Aggiungila** (Añadirla) o **Nascondi** (Ocultar).
- Los QSO que ya están en el log se ven y cuentan siempre.
- Si cierras la ventana sin responder quedan todas las bandas.
- Para verlo siempre todo desactiva **Impostazioni › Nascondi le bande che questa postazione non usa** (Configuración › Ocultar las bandas que este puesto no usa).

### Verificación guiada

En una instalación nueva se abre sola en el primer arranque; quien actualiza ve en cambio, una sola vez, una guía breve con solo las **opciones nuevas**. No se abre durante un concurso. Se vuelve a abrir cuando quieras desde **Aiuto › Verifica guidata delle impostazioni…** (Ayuda › Verificación guiada de la configuración…), y la breve desde **Aiuto › Opzioni nuove di questa versione…** (Ayuda › Opciones nuevas de esta versión…). Se ven solo los pasos que hacen falta para tus bandas y tus equipos; **Mostra tutto** (Mostrar todo) muestra los 16:

| Paso | Qué comprueba |
|---|---|
| Lingua (Idioma) | idioma de menús y ventanas |
| Stazione (Estación) | indicativo y localizador |
| Bande di questa postazione (Bandas de este puesto) | las bandas que usas desde este PC, y si el módulo VHF se abre solo |
| Radio | conexión CAT, con la prueba «leggi frequenza e modo» (leer frecuencia y modo) (solo lee) |
| Trasmissione (Transmisión) | PTT, CW y RTTY, con una prueba en el aire |
| Audio | tarjeta de sonido de la radio, con la medida del nivel (solo escucha) |
| Messaggi F1–F6 (Mensajes F1–F6) | los seis primeros mensajes |
| Avvisi in gara (Avisos durante el concurso) | modo o banda no admitidos, fin del concurso, voces ya comunicadas en gris |
| Contest VHF (Concursos VHF) | localizadores, QSO a medias, espacio para el CQ, y el asistente del módulo VHF |
| Cluster e rete (Cluster y red) | cluster, puntuación en línea y los demás servicios |
| Rotore e amplificatore (Rotor y amplificador) | solo si los controlas desde el PC: bandas de cada rotor, tope, sectores prohibidos y la prueba de 10° |
| Banche dati e ora (Bases de datos y hora) | cty.dat, MASTER.SCP y el reloj del PC |
| Copia di sicurezza (Copia de seguridad) | la carpeta de las copias del log |
| Aggiornamenti (Actualizaciones) | si buscarlas e instalarlas automáticamente |
| Funzioni facoltative (Funciones opcionales) | escritura libre, Espacio que salta los reportes, reproducción de los últimos 30 segundos, spots lejanos ocultos: todas desactivadas por defecto |
| Riepilogo (Resumen) | qué queda por comprobar |

Junto a cada paso está ✓ (correcto), **!** (por comprobar) o **–** (sin usar). **Avanti** (Siguiente) (también Intro) e **Indietro** (Atrás) se mueven entre los pasos; **Salta questo passo** (Saltar este paso) sigue adelante y el resumen te lo recuerda; **Finisci dopo** (Terminar después) (o Esc) cierra, y en el próximo arranque se continúa desde ahí; **Non mostrarla più** (No mostrarla más) la desactiva. Las opciones son las de las ventanas de este capítulo: la guía abre las mismas ventanas. En el primer arranque se desactiva también desde **Impostazioni › Verifica guidata al primo avvio** (Configuración › Verificación guiada en el primer arranque). En la guía breve **Finisci dopo** (Terminar después) recuerda el paso, pero no se vuelve a abrir sola: la encuentras en **Aiuto** (Ayuda). Se desactiva desde **Impostazioni › Opzioni nuove dopo un aggiornamento** (Configuración › Opciones nuevas tras una actualización).

> ⚠ Atención: En el paso **Trasmissione** (Transmisión) el botón TUNE transmite de verdad, durante los segundos elegidos. Conecta antes una carga artificial, o pon la potencia al mínimo en una frecuencia libre de la banda de tu antena. Arranca solo con un clic o con la barra espaciadora, nunca con Intro; Esc lo detiene. En el paso **Rotore e amplificatore** (Rotor y amplificador) el botón **Prova: gira di 10°** (Prueba: girar 10°) mueve de verdad la antena, solo con un clic; **STOP** la detiene.

### Stazione (Estación)

| Casilla | Qué hace |
|---|---|
| Nominativo (Indicativo) | tu indicativo |
| Locatore (6 caratteri) (Localizador (6 caracteres)) | para distancias, acimutes y concursos VHF |
| Zona CQ, Zona ITU | deducidas del indicativo (cty.dat) en cada cambio; cámbialas solo si operas desde otra zona |
| Sezione / stato (ARRL, RAC…) (Sección / estado) | estado o sección para EE. UU. y Canadá; todos los demás «DX», que se rellena solo |
| Provincia | sigla de la provincia (p. ej. NA): ARI DX, 40/80, concursos italianos |
| Codice ASC Sezione ARI (Código ASC de la Sección ARI) | p. ej. C08: va al campo LOCATION para ARI Sezioni y 40/80; vacío = no socio (NM) |
| Club e numero socio (Club y número de socio) | para los concursos de club (p. ej. INORC 123, MF 456); vacío = número de serie |
| Riferimento IOTA (Referencia IOTA) | solo si transmites desde una isla (p. ej. EU-031) |
| Potenza (W) (Potencia (W)) | |
| Antenna (Antena) | |

Con OK el concurso se reabre y los puntos se recalculan.

### Radio, keyer e audio (Radio, manipulador y audio)

**Radio (CAT con Hamlib)** (Radio (CAT con Hamlib))

| Casilla | Por defecto | Qué hace |
|---|---|---|
| Collegamento (Conexión) | nessuna radio (ninguna radio) | capítulo 10 |
| Radio | | modelo de la lista de Hamlib |
| Porta COM del CAT (Puerto COM del CAT) | | solo para puerto COM/USB |
| Indirizzo IP della radio (Dirección IP de la radio) | | solo para la red LAN |
| Porta di rete (Puerto de red) | 0 | 0 = estándar (Icom 50001, Kenwood 60000) |
| Utente della radio (Usuario de la radio) | | Icom: usuario del menú Red de la radio; Kenwood: administrador o usuario KNS |
| Password della radio (Contraseña de la radio) | | |
| Audio dalla rete (Audio desde la red) | desactivada | recepción y transmisión de audio por LAN |
| Account Kenwood (Cuenta Kenwood) | amministratore (administrador) | desmarcada = usuario registrado KNS (el TS-990S tiene una sola cuenta) |
| Velocità (Velocidad) | 19200 | baudios del puerto CAT |
| Porta condivisa (ponte interno) (Puerto compartido (puente interno)) | activada | necesaria cuando CAT, PTT y manipulación están en el mismo puerto |
| Indirizzo rigctld (Dirección rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Carpeta de Hamlib) | vacía | vacía = libhamlib en la carpeta del programa y en las rutas estándar |
| DATA significa | secondo il contest (según el concurso) | qué quiere decir el modo DATA de la radio: según el concurso, RTTY o SSB (capítulo 10) |
| Se il CAT cade (Si se cae el CAT) | activado | frecuencia en rojo, confirmación de la banda en el primer QSO y QSO marcados por revisar (capítulo 10) |

**Tasto Invio** (Tecla Intro) (capítulo 5)

| Casilla | Por defecto | Qué hace |
|---|---|---|
| Con Invio (Con Intro) | ESM | ESM como N1MM, o estilo CT/QARTest |
| Scrittura libera (Escritura libre) | desactivado | todo el QSO en el campo del indicativo, en cualquier orden (capítulo 5) |
| Con Spazio (Con Espacio) | desactivado | Espacio salta los reportes ya escritos (59, 599); Tab pasa siempre por todos los campos |
| Run/S&P automatico (Run/S&P automático) | activado | F1 pasa a RUN, al girar el VFO fuera del CQ se pasa a S&P; solo en HF |
| Cambio di stazione in S&P (Cambio de estación en S&P) | activado | al girar el VFO el indicativo aún no llamado se quita del campo; solo en HF, a más de 300 Hz en CW y RTTY y de 1 kHz en fonía |
| Paese sconosciuto (País desconocido) | activado | avisa si cty.dat no conoce el indicativo |
| Con e senza /P (Con y sin /P) | activado | avisa si la estación ya está en el log con o sin /P, /QRP, /M, /A |
| Manca un pezzo (Falta una parte) | activado | con ESM en RUN, en los concursos con localizador, Intro pide solo lo que falta: LOC? o NR? |
| Doppi in RUN (Duplicados en RUN) | activado | con ESM Intro trabaja también los duplicados; desactivado, envía la tecla con «QSO B4» (por defecto F7) |
| Modo o banda non ammessi (Modo o banda no admitidos) | activado | aviso bajo los campos, según la banda en uso; el QSO se registra igualmente |
| Fine della gara (Fin del concurso) | activado | cuenta atrás en los últimos 15 minutos; los QSO hechos después valen 0 |
| QSO a metà in VHF (QSO a medias en VHF) | activado | de 50 MHz en adelante Alt+A los pone en la lista «Da finire» (Por terminar) |
| Operatori in gruppo (Operadores en grupo) | activado | en el IAC, la línea «Operatore» (Operador) bajo los campos y las estaciones por repetir (capítulo 12) |
| Locatore mai sentito (Localizador nunca oído) | activado | marca los QSO con el localizador propuesto y no confirmado |
| Locatore e paese (Localizador y país) | activado | avisa si en esa cuadrícula no se conocen estaciones de ese país; no en los concursos vía Luna |
| Nominativi in attesa in CW (Indicativos en espera en CW) | desactivado | en RUN, con un indicativo en espera, Intro cierra el QSO y llama al siguiente en un solo mensaje |
| QSO incompleto | avisa de que el QSO no es válido | con Ctrl+Intro: pregunta, o bien guarda y gasta el número |

**Trasmissione** (Transmisión)

| Casilla | Por defecto | Qué hace |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Retardo PTT → CW (ms)) | 50 | 0–1000; se cambia por banda en la Tabella per banda (Tabla por banda) |
| Ritardo PTT → RTTY (ms) (Retardo PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (Cola del PTT (ms)) | 30 | 0–2000; se cambia por banda en la Tabella per banda (Tabla por banda) |
| Trasmissione letta dalla radio (Transmisión leída de la radio) | activada | pregunta a la radio si está transmitiendo, también con el PTT del micrófono o el pedal; desactívala si la radio aparece siempre transmitiendo |
| IC-9700: MAIN e SUB (IC-9700: MAIN y SUB) | activado | log, números y rotor siguen en el MAIN (capítulo 10); desactivado, siguen el receptor elegido en la radio |
| Tempo massimo di trasmissione (s) (Tiempo máximo de transmisión (s)) | 120 | 0–3600; detiene los mensajes y el PTT del programa que se han quedado en el aire. 0 = sin límite, por debajo de 15 vale 15 (capítulo 10) |
| Porta PTT (DTR/RTS) (Puerto PTT (DTR/RTS)) | vacío | capítulo 10 |
| Manipolazione CW (Manipulación CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (Puerto CW / Winkeyer) | vacío | vacío = puerto del PTT si el PTT está en DTR/RTS de otro puerto (interfaz de dos líneas: DTR = CW, RTS = PTT), si no puerto del CAT |
| Velocità CW (WPM) (Velocidad CW (WPM)) | 28 | 10–60; después se cambia con RePág/AvPág |
| Peso del CW | 50 | 25–75 |
| Audio e PTT via TCI (Audio y PTT vía TCI) | desactivada | SunSDR / ExpertSDR: mensajes de voz, AFSK y TUNE en RTTY vía TCI, PTT incluido |
| Indirizzo TCI (host:porta) (Dirección TCI (host:puerto)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (segundos)) | 5 | 1–60 |
| Numeri tagliati in CW (Números abreviados en CW) | solo 5NN | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» en el número de serie enviado (p. ej. 001 → TT1) |
| Trasmissione RTTY (Transmisión RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (Puerto FSK) | vacío | capítulo 8 |
| Tono mark (Hz) (Tono mark (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Balizas) (activado por defecto), el botón **Tabella per banda…** (Tabla por banda…) (transverter, amplificador, tiempos del PTT y preamplificador de cada banda), SDR en la FI de la radio y el transverter del SDR: capítulo 10.

**Filtri della radio** (Filtros de la radio)

| Casilla | Por defecto | Qué hace |
|---|---|---|
| Filtro per ogni modo (Filtro para cada modo) | activado | en cada cambio de modo la radio toma el filtro de ese modo |
| CW, stretto / largo (Hz) (CW, estrecho / ancho (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, estrecho / ancho (Hz)) | 250 / 500 | 200–3000, alrededor de los tonos |
| SSB, stretto / largo (Hz) (SSB, estrecho / ancho (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Recepción CW)

| Casilla | Por defecto | Qué hace |
|---|---|---|
| Decodificatore CW (Decodificador CW) | activado | texto CW desde la entrada de audio |
| DeepCW | activado donde existe | en gris si faltan el modelo o ONNX Runtime (paquete Windows 7) |
| Numeri abbreviati (Números abreviados) | activado | en el número de serie recibido N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filtro CW de la radio (Hz)) | 500 | ancho usado cuando la radio no comunica el suyo: el decodificador busca ahí y la cascada lo muestra |
| Pitch CW (Hz) (Tono CW (Hz)) | 600 | tono del CW en recepción configurado en la radio |
| Nominativo dal decodificatore (Indicativo desde el decodificador) | activado | en S&P el indicativo reconocido va solo al campo vacío; en RUN solo se propone |
| Decodifica guidata da MASTER.SCP e call history (Decodificación guiada por MASTER.SCP y call history) | activado | indicativos del decodificador y de los skimmers (CW y RTTY) comparados con MASTER.SCP, call history, log y band map; inciertos con «?», texto recibido nunca reescrito |
| Skimmer audio (banda passante del ricevitore) (Skimmer de audio (banda de paso del receptor)) | activado | decodifica a la vez todas las CW dentro del filtro de la radio y las pone en el bandmap (SKM) |
| Canali dello skimmer audio (Canales del skimmer de audio) | 8 | señales decodificadas a la vez (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR mínima del skimmer de audio (dB)) | 10 | 4–30; más bajo = más señales débiles pero más errores |

**Audio**: **Ingresso (dalla radio)** (Entrada (desde la radio)) y **Uscita (verso la radio)** (Salida (hacia la radio)), por defecto las tarjetas predeterminadas. Luego la **riduzione del rumore in SSB** (reducción de ruido en SSB) (RNNoise, desactivada por defecto), la **Uscita per l'ascolto** (Salida de escucha) (los auriculares o altavoces **del PC**: el audio limpio se oye solo ahí, no desde la radio; para volver a escuchar hay que elegirla), la **Miscela** (Mezcla) (70 %) y la **Riserva audio** (Reserva de audio) (30 ms), el **Riascolto degli ultimi 30 secondi** (Reproducción de los últimos 30 segundos) (desactivado por defecto) y el **Registratore dei QSO** (Grabadora de QSO): capítulo 9.

**Schermo** (Pantalla): **Disegno software** (Dibujo por software) para ventana negra, parpadeo o bloqueos con controladores de vídeo antiguos; se aplica a partir del siguiente arranque.

**Amplificatore** (Amplificador): Modello (Modelo), Porta COM dell'ampli (Puerto COM del amplificador), Velocità (Velocidad) (0 = estándar del modelo), Indirizzo IP (Dirección IP) (amplificador en red; vacío = puerto COM), Porta di rete (Puerto de red) (0 = estándar), Banda automatica (Banda automática) (activada por defecto), Pannello SPE Expert (Panel SPE Expert) (activado por defecto).

**SO2R (dispositivo OTRSP)**: Dispositivo (por defecto ninguno), Porta COM del dispositivo (Puerto COM del dispositivo), Velocità (Velocidad) (9600), Cuffie (Auriculares, por defecto solo la radio con el foco), Banda al dispositivo (apagada) y el botón **Prova manuale…** (Prueba manual…). Detalles en el capítulo 10, «SO2R: dispositivo OTRSP».

**Rotores de antena**: ventana aparte (**Configuración › Rotores de antena…**), con la pestaña Opciones (rotación automática, aviso fuera del haz, sectores prohibidos en rojo) y cuatro pestañas Rotor (capítulo 10).

### Rete (Red)

| Sección | Casillas |
|---|---|
| Cluster / RBN / skimmer | Cluster (lista o dirección propia), Indirizzo tuo n. 1 e n. 2 (Dirección propia n.º 1 y n.º 2), Connetti all'avvio (Conectar al arrancar) |
| Band map | orden, espacios libres con color y distancias; Tieni gli spot scritti da persone (Conservar los spots escritos por personas) (30 minutos) y Tieni gli spot automatici (Conservar los spots automáticos) (30 minutos), de 5 a 240; distancia del CQ de 50 MHz en adelante, respecto a una voz débil (3000 Hz) y a una fortísima (10000 Hz); Frequenza di chiamata (Frecuencia de llamada) (aviso, activado); Distanza per «Nascondi oltre… km» (Distancia para «Ocultar a más de… km») (800) (capítulo 11) |
| Altri programmi (Otros programas) | Messaggi UDP come N1MM (Mensajes UDP como N1MM), Destinazione (Destino) y RadioInfo subito oltre (Hz) (RadioInfo inmediato a partir de (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (Desde otro PC) (desactivado), Porta UDP (Puerto UDP), Indirizzo multicast (Dirección multicast) |
| Punteggio online (Puntuación en línea) | Questo contest (Este concurso), Tutti i contest (Todos los concursos), Ogni (minuti) (Cada (minutos)), contestonlinescore.com con Nominativo y Password COSB (Indicativo y contraseña COSB), contestscope.com, contest.run con Utente (Usuario) y Password, Altri server (Otros servidores) con Utente y Password, Ultimo invio (Último envío) e Invia ora (Enviar ahora) |
| Aggiornamento automatico (Actualización automática) | Cerca da solo le versioni nuove (Buscar automáticamente las versiones nuevas); Versione nuova (Versión nueva) (descargarla e instalarla cuando cierre el programa); Questa installazione (Esta instalación): tipo, última comprobación y, si hace falta, orden manual (capítulo 2) |
| Backup (Copia de seguridad) | Cartella di copia (Carpeta de copia); Senza cartella (Sin carpeta) (proponerla cuando abra un concurso nuevo); Log di una versione più nuova (Log de una versión más nueva) (aviso, activado) |
| Club Log | Invia i QSO (Enviar los QSO), Anche nei contest (También en los concursos), E-mail, Password, Nominativo del log (Indicativo del log), Chiave API (Clave API) |
| QRZ.com | Cerca i nominativi (Buscar los indicativos), Utente (Usuario), Password, Invia i QSO al logbook (Enviar los QSO al logbook), Anche nei contest (También en los concursos), Chiave API del logbook (Clave API del logbook) |
| QLog | Invia i QSO a QLog (Enviar los QSO a QLog), Metodo (Método: Database o UDP), File qlog.db y Sfoglia (Examinar), Copia di sicurezza (Copia de seguridad), Schemi più recenti (Esquemas más recientes), Indirizzo UDP di QLog (Dirección UDP de QLog), Prova (Probar) |
| Multi-operatore (Multioperador) | Collega più postazioni (Conectar varios puestos), Questa postazione (Este puesto), Nome (Nombre), Indirizzo della principale (Dirección del principal), Porta TCP (Puerto TCP), Parola segreta (Palabra secreta), PC di fiducia (PC de confianza), Regole di trasmissione (Reglas de transmisión), Trasmettitore (Transmisor); Rete caduta (Red caída) (franja arriba, activada); TX VIETATO (TX PROHIBIDO) (recuadro rojo encima del log, activado); CQ automatico e QSO degli altri (CQ automático y QSO de los demás) (activado) |

El significado está en los capítulos 11, 12 y 13.

### Macro e messaggi vocali (Macros y mensajes de voz)

Secciones **Macro CW** (Macros CW) y **Macro RTTY** (Macros RTTY) (12 filas cada una; en la sección RTTY también **A capo automatico** (Salto de línea automático)) y **Fonia (SSB)** (Fonía (SSB)), cada una también **in S&P** (en S&P) (opcional: vacío = el mismo mensaje de RUN): capítulos 6 y 9. Con el botón derecho sobre un botón F se cambia un solo mensaje.

### Los menús en breve

| Menú | Opciones |
|---|---|
| File (Archivo) | Nuevo concurso, Abrir log, Log de estación, Abrir carpeta de los logs; **Esporta** (Exportar: Cabrillo, ADIF, EDI, CSV, etiquetas QSL, resumen de la puntuación); **Importa** (Importar: log Cabrillo, ADIF o EDI, definición N1MM, macros N1MM); Enviar los QSO a LoTW y QRZ; Copiar este concurso en el log de estación; Enviar todo el log a Club Log; Enviar todo el log a QLog; Preparar los logs EDI para el envío; Preparar el Cabrillo para el envío; ¿Qué categoría?; Verificación del reglamento; Salir (Alt+E); Estadísticas y verificación de los logs |
| Modifica (Editar) | Deshacer el último cambio al log (Ctrl+Shift+Z); Editar el QSO seleccionado o el último (Ctrl+Shift+S); Borrar el QSO seleccionado (Supr); No contar / volver a contar el QSO seleccionado (X-QSO); Preguntar antes de borrar sí/no; Poner en espera el indicativo escrito (Alt+A); Nota para el QSO en curso (Alt+N); Cambiar el reporte recibido (Alt+V); Cambiar el reporte enviado (Alt+Shift+V) |
| Visualizza (Ver) | Multiplicadores por banda y por modo (Ctrl+M); Horas de actividad y pausas (Ctrl+O); Evolución del rate (Ctrl+R); Puestos en red y mensajes (Alt+J); Escribir un mensaje a los puestos (Alt+G); Puntuación (Alt+S); Bandmap mostrar/ocultar (Ctrl+A); Panadapter (SDRplay / IC-7610); Log arriba y espectro abajo; Abrir el módulo VHF; Reducción de ruido en SSB (Ctrl+Shift+N); Filtro de la radio estrecho / ancho (Ctrl+Shift+F); Mapa en los concursos VHF sí/no; Líneas del log (todas, últimas 5, 10, 15, 20); Disposición de paneles; Fuentes y tamaño; **Tema** (los seis temas de NBMODES más Arancione, Verde y Rosso); Aperturas de banda (según los spots); Dónde me oyen (RBN) |
| Impostazioni (Configuración) | Estación; Datos y categoría de este concurso; Operadores, cada uno con su indicativo; Verificación guiada en el primer arranque sí/no; Opciones nuevas tras una actualización sí/no; Bandas de este puesto; Ocultar las bandas que este puesto no usa sí/no; Módulo VHF automático en los concursos VHF sí/no; Radio, manipulador y audio; Rotores de antena; Red; Macros y mensajes de voz (con el botón para la carpeta `voce`); **Banche dati** (Bases de datos: descargar cty.dat y MASTER.SCP, abrir la carpeta `dati`, lista IOTA: página de descargas y carpeta, recargar las bases de datos) |
| Aiuto (Ayuda) | Manual de uso (Shift+F1; búsqueda en el texto Ctrl+F, siguiente resultado F3), Manual en PDF, Atajos de teclado (Alt+H); Verificación guiada de la configuración; Opciones nuevas de esta versión; Bandas de este puesto; Reglamentos cambiados, Comprobar ahora los reglamentos; Actualizaciones del programa (Comprobar ahora, Instalar ahora, Volver a la versión anterior, comprobación automática, instalación al cerrar, versiones de prueba); archivo de diagnóstico; Información y créditos; Registro detallado |

## 16. Atajos de teclado

| Tecla | Qué hace |
|---|---|
| Intro | ESM o registro estilo CT (capítulo 5); tras un clic en el log vuelve al campo del indicativo |
| Ctrl+Intro | registra aunque un campo no supere el control; con el intercambio incompleto pregunta (capítulo 5) |
| Espacio, Tab | campo siguiente, reportes incluidos; con la escritura libre, en el indicativo Espacio separa las partes |
| Shift+Tab | campo anterior |
| Alt+V / Alt+Shift+V | va al reporte recibido / enviado, con la segunda cifra ya seleccionada |
| Insert | su indicativo + intercambio (en fonía F5 + F2); con el campo vacío repite el intercambio del último QSO |
| + (también del teclado numérico) | estilo CT: F3 (TU) y registra |
| F1–F12 | macros CW/RTTY o mensajes de voz |
| Esc | detiene la transmisión (también TUNE y la cola de mensajes de voz), esté donde esté el foco |
| Ctrl+F1 / Ctrl+F2 | modo siguiente / anterior entre los del concurso (como QARTest) |
| Alt+F1 / Alt+F2 | banda siguiente / anterior entre las del concurso y de este puesto |
| Alt+F9 / Alt+F10 | velocidad CW −2 / +2 WPM |
| Ctrl+T | tune (solo en CW) |
| Ctrl+Inicio / Ctrl+Fin | primer / último QSO del log |
| Alt+E | sale del programa; durante el concurso, en transmisión o con un QSO escrito a medias pregunta antes (**Chiudi** (Cerrar) C, **Resta** (Quedarse) R) |
| Ctrl+A | muestra u oculta el bandmap / cluster |
| Ctrl+O | horas de actividad y pausas (capítulo 5) |
| Ctrl+B / Ctrl+Shift+B | gira los rotores de la banda hacia la estación / detiene todos los rotores |
| Ctrl+Shift+F | filtro de la radio estrecho / ancho en CW, RTTY y SSB (capítulo 10) |
| Ctrl+Shift+N | reducción de ruido en SSB (RNNoise) activada / desactivada; se oye solo por los auriculares conectados al PC (capítulo 9) |
| Alt+F3 | spot al cluster del indicativo del campo; con el campo vacío, del último QSO con su frecuencia, si tiene menos de 10 minutos |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: el propio indicativo en la frecuencia actual (pide confirmación donde el programa sabe que está prohibido; en los demás concursos compruébalo tú) |
| Alt+T | comando al cluster |
| Alt+N | nota para el QSO en curso (queda en el log) |
| Ctrl+Shift+S | edita el QSO seleccionado o el último (número de serie enviado) |
| Alt+R / Alt+S / Alt+Z / Alt+M | trae a la vista el panel Punti (Puntos) (rate, resumen, zonas, multiplicadores) |
| Ctrl+R | ventana «Andamento del rate» (Evolución del rate) (QSO por hora, mejores 60/10 minutos, proyección, objetivo) |
| Ctrl+M | ventana de los multiplicadores por banda y por modo |
| Alt+W | borra la línea de entrada |
| Alt+U | RUN / S&P |
| Ctrl+Q | vuelve a la frecuencia y al modo del CQ, en RUN |
| Alt+A | en RUN pone en espera el indicativo escrito y libera el campo; de 50 MHz en adelante, si ya le has respondido, lo pone entre los QSO por terminar |
| Alt+D | en grupo en el IAC, con **Copia dal log precedente** (Copiar del log anterior) abierto: la primera estación por repetir va a los campos (capítulo 12) |
| Alt+O / Alt+P / Alt+X | con un aviso del módulo VHF en pantalla, en la primera línea: Ir, Responder, Mover, Reintentar o Escribir en el chat / esperar 5 minutos (solo skeds) / cerrar |
| Alt+Y / Alt+Shift+Y | reproduce los últimos 30 segundos recibidos / los guarda en un archivo (capítulo 9) |
| Alt+J, Alt+I | multioperador: puestos en red y mensajes, abre y cierra (capítulo 12) |
| Alt+G | multioperador: escribe un mensaje a todos los puestos o a uno solo |
| Ctrl+Shift+Z | deshace la última modificación del log |
| Ctrl+Z | sesión QTC (concursos WAE): recepción, luego transmisión, luego cerrada |
| Alt+Q | ventana QTC del WAE: recepción, o envío de la serie desde fuera de Europa |
| Shift+Alt+Q | pide «QTC?» en CW o RTTY |
| Ctrl+K, Alt+K | en CW el teclado CW; en RTTY el cuadro de texto libre |
| Ctrl+↑ / Ctrl+↓ | spot anterior / siguiente no duplicado, no incierto y no oculto por los filtros (pasa a S&P; no en transmisión) |
| RePág / AvPág | velocidad CW ±2 WPM |
| Ctrl+RePág / Ctrl+AvPág | RIT ±100 Hz |
| Alt+L | rotor hacia la estación |
| Alt+Shift+L | rotor, camino largo |
| Supr (en el log) | borra el QSO seleccionado, tras confirmación |
| Alt+H | ventana de los atajos de teclado (también **Aiuto › Tasti rapidi** (Ayuda › Atajos de teclado)) |

**Comandi nel campo nominativo** (Comandos en el campo del indicativo) (como en QARTest: se escriben y se confirman con Intro):

| Comando | Efecto |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | cambia de modo |
| BM | muestra u oculta el bandmap (= Ctrl+A) |
| RPT / NORPT | CQ automático activado / desactivado: con RPT activado, en RUN, F1 (o Intro con el campo vacío) lanza el CQ, que se repite solo tras una pausa de 3 s desde el final del mensaje; se detiene en cuanto se escribe un indicativo, si cambias de frecuencia, con Esc, con otra macro, pasando a S&P, si el mensaje no sale o con NORPT |
| RPTn | como RPT con una pausa de n segundos (p. ej. RPT5), que queda como ajuste |
| CWABBREV o CWA | números abreviados en el número de serie CW, cada comando pasa al paso siguiente: ninguno → 0 = T → 0 = T y 9 = N |
| NOCWABBREV o NOCWA | número de serie CW con cifras (599 sigue siendo 5NN) |
| LEADINGZERO o LZ / NOLEADINGZERO o NOLZ | número de serie CW con o sin ceros iniciales (001 / 1) |
| IMPORTCAB | importa un log Cabrillo, ADIF o EDI |
| RUN / MULT | este PC es RUN (TX1) o MULT (TX2); con un solo PC vale para los QSO que siguen, si la categoría tiene dos señales |
| OPON | cambia el operador actual (va en los QSO, también en los de WSJT-X); al abrir otro log se vuelve al de la estación. En el IAC elige el operador del grupo, que lleva su indicativo |
| CLEARLOG | borra todos los QSO y los QTC del log, después de escribir CANCELLA para confirmar. Antes hace una copia junto al log (se conservan las últimas 5): si la copia no se consigue hacer no borra nada. En multioperador solo desde el puesto principal |
| SAVELOGX | copia del log en la raíz de la unidad X (solo Windows), p. ej. SAVELOGE; si no lo consigue, lo dice |
| un número | QSY: frecuencia en kHz (o solo los kHz dentro de la banda actual) |

| Ratón | Dónde | Qué hace |
|---|---|---|
| clic / botón derecho | botón del modo | modo siguiente (en HF también RTTY) / todos los modos |
| botón derecho | botón F | abre la macro de esa tecla, en la serie en uso (RUN o S&P) |
| clic | banda en la franja | QSY a esa banda |
| clic / Ctrl+clic | estado del amplificador | OPER/STBY / reinicio de las alarmas |
| botón derecho | estado del amplificador (SPE Expert) | panel del Expert |
| doble clic | fila del log | modifica el QSO |
| clic / botón derecho | estación entre los QSO «Da finire» (Por terminar) | restablece frecuencia, modo y campos / gira la antena o la quita |
| clic / botón derecho | «↺ 30 s» en la barra inferior | reproduce los últimos 30 segundos / los guarda en un archivo |
| clic | indicativo en el Check partial | al campo del indicativo |
| clic | spot | QSY, modo del spot, indicativo, S&P; un segundo clic en un spot «UP 2» activa el split |
| clic | marca «CQ» en el bandmap | vuelve al CQ, como Ctrl+Q |
| clic / Shift+clic / botón derecho | Testo ricevuto (Texto recibido) | indicativo / intercambio / letras ↔ cifras |
| Ctrl+clic | indicativo en el Testo ricevuto (Texto recibido) (CW y RTTY) | en espera (capítulo 5) |
| botón derecho | Texto recibido en CW, o lejos de las palabras en RTTY | menú «Borrar el texto» |
| botón derecho | bandmap | quita el spot bajo el ratón, los de la banda o todos; «… è di…» (… es de…) |
| botón derecho | fila del log | edita el QSO |
| Ctrl+botón derecho | fila del log | menú de ese QSO: editar, no contar, borrar, «… è di…» (… es de…), volver a escuchar; y filas a la vista |
| botón derecho | parte vacía del log | filas a la vista; para el QSO seleccionado: editar, no contar, borrar, «… è di…» (… es de…), volver a escuchar |
| clic en − y +, rueda | velocidad CW junto a TUNE | ±1 WPM |
| clic, rueda | cascadas | capítulos 7 y 8 |

## 17. Reglamentos: comprobación mensual y concursos incluidos

### Concursos incluidos

Las definiciones son 435 archivos JSON en `data/contests/`; la lista completa, con código Cabrillo, modos y estado de las reglas, está en `docs/CONTEST.md`. Cada definición procede del reglamento oficial; las marcadas «da verificare» (por verificar) (una cincuentena) deben compararse con el reglamento antes del concurso. Las listas de valores admitidos (provincias, estados, secciones, condados…) están en `data/lists/`; en la misma carpeta se pueden añadir los archivos `.sec` de N1MM y `.mlt` de QARTest.

### Comprobación mensual

Una vez al mes, dos minutos después del arranque y sin molestar, el programa descarga las páginas oficiales de los reglamentos (301 concursos tienen la dirección) y las compara con la vez anterior. La primera comprobación solo registra la situación de partida.

- **Aiuto › Controlla adesso i regolamenti** (Ayuda › Comprobar ahora los reglamentos): comprobación inmediata (unos minutos).
- **Aiuto › Regolamenti cambiati…** (Ayuda › Reglamentos modificados…): fecha de la última comprobación y los concursos cuya página ha cambiado; un clic en una fila abre la página oficial. Vuelve a revisar el reglamento y, si hace falta, puntos y multiplicadores.

Si hay reglamentos modificados, un mensaje en la barra inferior lo indica.

## 18. Problemas y archivos de diagnóstico

### Errores

Un error inesperado no cierra el programa: la transmisión se detiene, aparece el aviso **Errore imprevisto** (Error inesperado) con el motivo y se continúa.

Los errores se escriben en `errori.log` en la carpeta `diagnosi` del perfil (**Aiuto › Apri cartella della diagnosi** (Ayuda › Abrir carpeta de diagnóstico)). Por encima de 2 MB el archivo pasa a ser `errori.log.1` y se abre uno nuevo.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Ayuda › Crear archivo de diagnóstico (para enviar a los desarrolladores)…) guarda un zip donde elijas, con:

- `sistema.txt`: versión, sistema, procesadores, AVX2, audio, DeepRTTY, DeepCW, concurso, QSO, bases de datos, radio;
- `errori.log` (y `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: la configuración sin contraseñas, claves, correos, usuarios ni direcciones.

Nada se envía solo: el zip lo envías tú si quieres.

### Registro detallado

**Aiuto › Registro dettagliato › Acceso** (Ayuda › Registro detallado › Activado) escribe en `dettaglio.log` (carpeta `diagnosi`) lo que hace el programa, con tiempos y errores. Viene desactivado: actívalo, repite el problema y crea el archivo de diagnóstico. En el mismo menú eliges los temas (radio, audio, red, panadapter, concurso) y borras el registro.

El tema **Todos los spots y el band map** escribe cada línea del cluster, los spots descartados con el motivo, las estaciones movidas, las marcas SSB? y los clics. Son muchas líneas: si no las necesitas, desactívalo.

Las horas están en UTC y las líneas iguales y seguidas se cuentan. Quedan como máximo 4 archivos de 5 MB. Se quitan contraseñas, claves y correos, y el locator se acorta a 6 caracteres; quedan los indicativos y los mensajes transmitidos.

Si el programa no se abre, inícialo con `--verboso`: registra todo desde el primer instante, solo por esa vez. El módulo VHF escribe en `dettaglio-vhf.log`.

### Problemas frecuentes

| Problema | Qué hacer |
|---|---|
| «il PTT non è pronto» (el PTT no está listo) | el puerto del PTT no está o la radio no responde: comprueba el cable y **PTT** en Impostazioni › Radio (Configuración › Radio). En el mensaje siguiente el programa lo vuelve a intentar |
| «Hamlib non trovata» (Hamlib no encontrada) | Windows: Hamlib está en el paquete; Linux: instala `libhamlib4`; macOS: Hamlib de Homebrew; o bien indica la **Cartella di Hamlib** (Carpeta de Hamlib) |
| «La porta del CAT è aperta da Hamlib» (El puerto del CAT lo tiene abierto Hamlib) | activa **Porta condivisa (ponte interno)** (Puerto compartido (puente interno)) para usar DTR/RTS en el mismo puerto |
| «CAT perso» (CAT perdido), frecuencia en rojo | la radio no responde: comprueba cable, alimentación y puerto. El log continúa; confirma la banda en el primer QSO (capítulo 10) |
| «PTT non rilasciato: controlla la radio» (PTT no liberado: comprueba la radio) | mira si la radio sigue en transmisión y, si hace falta, apágala; Esc lo reintenta. A menudo es radiofrecuencia en el cable USB (capítulo 10) |
| el puerto serie no se abre en Linux | añade el usuario al grupo `dialout` |
| RTTY en FSK no transmite | comprueba el puerto y la línea FSK, o elige AFSK |
| «WSJT-X non collegato» (WSJT-X no conectado) | el puerto 2237 lo usa otro programa: usa la dirección multicast 224.0.0.1 |
| decodificador CW no disponible | la entrada de audio puede estar ocupada: el programa lo intenta 5 veces; comprueba la **Ingresso** (Entrada) de audio |
| ventana negra, parpadeo, bloqueos | **Disegno software** (Dibujo por software) en Radio, keyer e audio; o arranca con `--render=software` (o `--render=wgl` para OpenGL) |
| el PC va lento con el decodificador C | el modo ligero se activa solo en los PC sin AVX2 con 1–2 procesadores; la variable `YA_DEEPRTTY=low` lo fuerza, `full` lo quita |
| «Nessuna banca dati» (Ninguna base de datos) | copia Master.dta, MASTER.SCP o call history en la carpeta `dati`, o descarga MASTER.SCP desde el menú |
| «Cluster non collegato» (Cluster no conectado) | elige un nodo y activa **Connetti all'avvio** (Conectar al arrancar); hace falta el indicativo en Stazione (Estación) |

### Pruebas sin radio

Las variables de entorno `YA_RTTY_WAV` y `YA_CW_WAV`, con la ruta de un archivo WAV, hacen de audio de la radio, en tiempo real y en bucle: sirven para probar los decodificadores RTTY y CW sin radio.

## 19. Licencia y créditos

YA-CONTEST es software libre: GNU General Public License v3.0 o posterior (archivo `LICENSE`). Sin ninguna garantía. Autor: IC8TEM.

| Parte | Créditos |
|---|---|
| Motor RTTY | IonoTTY de OK2ZAW (GPL-3) |
| Decodificador C | DeepRTTY de e04, ejecutado como en IonoSpotter |
| Decodificador y cascada CW | CWKey de IZ0JNY (GPL-3), codesarrollo IC8TEM; paleta de IP-TRX-CTRL de IC8TEM |
| DeepCW | red de e04 (deepcw-engine, MIT), adaptación a C# de IZ0JNY, con ONNX Runtime (MIT, Microsoft) |
| CAT y rotores | Hamlib (LGPL-2.1) |
| Rotores y CALL3 | ideas y controladores de YA-ROT de IC8TEM |
| Icom en red | adaptación de wfview (GPL-3), basado a su vez en kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope Kenwood y Yaesu | manuales de comandos de Kenwood; formatos (solo los datos) de wfview y n1mm-scope-bridge de N0RC (GPL-3), Yaesu_ACC_Spectrum de MM5AGM (GPL-3), open890 y ts890-n1mm-spectrum de G4IVV (MIT) |
| Estación remota IP-TRX-CTRL | protocolo, cifrado, emparejamiento, códec y scope Icom tomados de IP-TRX-CTRL de IC8TEM (AGPL-3.0, reutilizado por el autor en YA-CONTEST bajo GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), a partir de libopus de Xiph.Org y otros |
| Italab | de PC Controller 1K de IC8TEM |
| Agradecimientos | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Reducción de ruido en SSB | RNNoise 0.1.1 de Jean-Marc Valin, Xiph.Org y Mozilla (BSD-3-Clause, archivo `RNNOISE-BSD.txt`) |
| Países | cty.dat de AD1C (country-files.com) |
| Zonas CQ e ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa de las estadísticas | costas y fronteras de Natural Earth (dominio público); estilo del mapa y call areas de YA-PROP de IC8TEM (GPL-3), áreas obtenidas del sitio de Tim Makins EI8IC |
| Envío a QLog | formato de la base de datos y de los mensajes UDP derivado del código de QLog de OK1MLG (GPL-3) |
| Interfaz | Avalonia (MIT); fuentes Inter y Roboto Mono (SIL Open Font License) |
| Ideas para RTTY | MMTTY (AFC, ATC, cascada), 2Tone de G3YYD (raised cosine, silenciamiento de un tono, Repeat Match) |
| Mensajes de voz | como en WavPTT |
| Módulo VHF | chat ON4KST y aircraft scatter de NBMODES-IC8TEM (GPL-3, IC8TEM); formato del protocolo ON4KST de KST4Contest de DO5AMF (GPL-3); formato UDP de AirScout de DL2ALF; bandas a partir del nombre en el chat, idea y ejemplos de wtKST de DL2ALF y DL8AAU (GPL-3); terreno Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspiración | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Reglas de los concursos | de los reglamentos oficiales de los organizadores |

**Aiuto › Informazioni e crediti** (Ayuda › Información y créditos) muestra la versión y los créditos dentro del programa.

## 20. Módulo VHF: chat ON4KST y aircraft scatter

El módulo VHF es un segundo programa, **YA-CONTEST-VHF**, pensado para una segunda pantalla durante los concursos VHF/UHF. Se instala junto con YA-CONTEST (en el menú Inicio: «YA-CONTEST VHF») pero solo arranca si YA-CONTEST ya está en marcha: si no, muestra un aviso y se cierra. Solo se abre uno a la vez: si lo abres de nuevo, un aviso te dice que ya está. Así el programa principal sigue siendo ligero. En los concursos VHF que usan una de las bandas de este puesto se abre solo, sin tomar el teclado, y se cierra junto con el programa. En los concursos que tienen también bandas HF se abre solo cuando la radio va a una de esas bandas de 50 MHz en adelante. Si lo cierras tú, no vuelve hasta que cambies de concurso. Se abre también desde **Visualizza › Apri il modulo VHF** (Ver › Abrir el módulo VHF); se desactiva desde **Impostazioni › Modulo VHF da solo nei contest VHF** (Configuración › Módulo VHF automático en los concursos VHF).

> ℹ Nota: La conexión entre los dos programas es local (127.0.0.1, puerto 12071). Se activa en **Impostazioni › Rete… › Collegamento modulo VHF** (Configuración › Red… › Conexión del módulo VHF) (activada por defecto).

### Qué toma de YA-CONTEST

- tu indicativo y tu locator, el concurso y sus bandas;
- el log: con quién ya has comunicado y en qué bandas;
- la banda de la radio;
- el indicativo que estás escribiendo en el campo: si está en el chat, pasa a ser la estación elegida.

Desde el módulo puedes mandar a YA-CONTEST el indicativo elegido (**Metti nel campo** (Poner en el campo), o doble clic sobre el usuario) y hacer girar el rotor hacia él (**Gira il rotore** (Girar el rotor)); desde los skeds también la frecuencia y el modo (ver **Sked** más abajo). El localizador entra como propuesto, por confirmar. Si en los campos hay un QSO completo no registrado, la primera orden avisa y la segunda se ejecuta; en transmisión la orden no se ejecuta.

### Asistente del módulo VHF

**Procedura guidata** (Asistente), junto a **Impostazioni…** (Configuración…), configura el módulo página a página: conexión, chat, avisos, aviones, antena, ronda de escucha, terreno y tropo, panadapter, funciones opcionales. Muestra solo las páginas útiles para las bandas del concurso y los equipos conectados; **Mostra tutto** (Mostrar todo) las muestra todas.

- **Avanti** (Siguiente) confirma y guarda la página; **Salta** (Saltar) la deja como estaba.
- **Finisci dopo** (Terminar después) (o Esc) sale y conserva lo que has confirmado; **Annulla** (Cancelar) lo deja todo como estaba.
- **Prova la chat** (Probar el chat) y **Prova le fonti** (Probar las fuentes) arrancan solo con el clic.
- La primera vez una línea arriba lo propone, nunca durante un concurso: **Comincia** (Empezar) lo abre, **Togli questa riga** (Quitar esta línea) la quita para siempre.

### Chat ON4KST

Hace falta una cuenta en on4kst.org (indicativo y contraseña). Escríbelos en la **Procedura guidata** (Asistente) o en las **Impostazioni…** (Configuración…) del módulo; la contraseña viaja en claro, así que usa una solo para el chat. La sala se elige sola según la banda (50/70 MHz, 144/432 MHz, microondas…) o a mano, y está siempre escrita en la barra de estado. Si cambias de banda y hace falta otra aparece **Passa a …** (Pasar a …): se cambia solo si lo pulsas.

- A la izquierda los mensajes: en naranja los dirigidos a ti, en amarillo los de la estación elegida, en gris los tuyos.
- A la derecha los usuarios con locator, distancia IARU en km, acimut, próxima ventana de aircraft scatter (✈) y bandas ya comunicadas. En **verde** los que faltan por comunicar en la banda actual, en **gris** los ya comunicados; en cursiva los ausentes. **Nascondi già collegati** (Ocultar los ya comunicados) los quita de la lista. Muchos escriben las bandas en el nombre («Ronny 2m-9cm», «23/13/6/3», «SWL»): el módulo las muestra después de un «+», y en **azul claro** a quienes declaran solo otras bandas. Encima de la lista eliges el orden (indicativo, acimut, distancia), la distancia máxima en km, **Nascondi assenti** (Ocultar ausentes) y **Solo questa banda** (Solo esta banda); quien no declara bandas permanece siempre en la lista.
- **Intro** envía el mensaje; con **Diretto a …** (Directo a …) activado se convierte en un «/cq INDICATIVO …» solo para la estación escrita ahí al lado. Ese indicativo lo cambias tú eligiendo una estación; mientras escribes no cambia solo, ni siquiera si en YA-CONTEST pones otro indicativo en el campo.
- Los **botones de los mensajes preparados** (Sked ahora, Te llamo, Espera, Gracias…) escriben el texto en la línea: lo relees y lo envías tú. Se cambian en **Impostazioni…** (Configuración…), uno por línea, «rótulo | texto», como máximo 12; en el texto valen `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` y `{TIME+10}`. Lista vacía = ningún botón.
- En concurso, si en el mensaje están los datos del QSO (reporte con número o localizador) un aviso lo dice, porque muchos reglamentos prohíben pasarlos por el chat; para enviarlo hace falta un segundo Intro.
- Si estás leyendo los mensajes antiguos la lista no se mueve: **↓ N nuovi** (↓ N nuevos) lleva al final.
- Cuando alguien te escribe, o el chat se cae, aparece una franja amarilla también en YA-CONTEST: **Rispondi** (Responder) (Alt+O) prepara la respuesta. Si en la casilla ya hay un mensaje para otra estación se queda ahí, y el módulo lo dice: envíalo o bórralo, y luego responde.

> ⚠ Atención: El módulo nunca escribe en el chat por su cuenta: cada mensaje sale de ti.

### Sked

Debajo de los usuarios está el panel **Sked**. El módulo lee los mensajes entre tú y otra estación (directos, o públicos con tu indicativo) y reconoce las propuestas de sked con frecuencia y hora, por ejemplo «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Entiende las palabras de los skeds (propuestas, confirmaciones, «gracias por el QSO», renuncias, «dentro de 5 minutos», «ahora») en inglés, italiano, alemán (también suizo, austriaco y luxemburgués), francés (también belga), neerlandés/flamenco, danés, sueco, noruego, islandés, finés, estonio, letón, lituano, polaco, checo, eslovaco, esloveno, croata, serbio, bosnio, montenegrino, macedonio, búlgaro, ruso, ucraniano, bielorruso, rumano, húngaro, albanés, griego, turco, español, catalán, gallego, vasco, portugués, maltés, irlandés, galés, georgiano y armenio (también escritos en letras latinas y sin acentos). Para cada sked: hora UTC, indicativo, locator (del mensaje o de la lista de usuarios), frecuencia, banda, modo y estado.

| Estado | Cuándo |
|---|---|
| proposto (propuesto) | una de las dos estaciones ha propuesto frecuencia y hora |
| confermato (confirmado) | ha llegado un «ok», «cfm», «rr», «va bene»… (también en el mismo mensaje de la propuesta) |
| fatto (hecho) | el QSO con esa estación en esa banda está en el log de YA-CONTEST, o en el chat ha llegado «tnx qso» |
| scaduto (vencido) | han pasado 15 minutos desde la hora fijada sin QSO |
| annullato (cancelado) | una de las dos estaciones ha renunciado en el chat |

- Tres minutos antes (se cambia en **Impostazioni…** (Configuración…)) y a la hora aparece una franja amarilla, aquí y en YA-CONTEST, que se queda hasta que respondas: **Vai** (Ir) (Alt+O), **Aspetta** (Esperar) 2, 5 (Alt+P) o 10 minutos, o ✕ (Alt+X). La línea del sked se vuelve **naranja**, y a la hora **violeta** durante dos minutos. Con **Suono** (Sonido) se oye también el sonido de aviso del sistema.
- Avisan los skeds confirmados y las propuestas de los demás, no tus invitaciones sin respuesta: esas se quedan en amarillo y se quitan 5 minutos después de la hora.
- Aparece un aviso también si dos skeds están a menos de 5 minutos, o si pasados 5 minutos el QSO no está: **Sposta …** (Mover …) y **Riprova…** (Reintentar…) preparan el mensaje, lo envías tú.
- **Vai** (Ir) (o doble clic sobre la línea, o Enter): YA-CONTEST va a la frecuencia del sked (la real: del transverter se encarga el programa), pone el modo, el indicativo y el locator en el campo y, con **Gira il rotore** (Girar el rotor) activo y un rotor configurado, gira la antena hacia la estación. **Shift+clic** en Vai (o la opción del menú con el botón derecho) gira por el camino largo. En transmisión **Vai** (Ir) no hace nada y el aviso se queda.
- **Nuovo…** (Nuevo…), **Modifica…** (Editar…) y **Elimina** (Eliminar) (o la tecla Supr) sirven para los skeds acordados de viva voz, por teléfono o en otro chat. Con el botón derecho puedes también cambiar el estado.
- Los skeds se guardan por sesión, en la carpeta `sked` del perfil: al reabrir el mismo log vuelves a encontrar la lista.

> ℹ Nota: El reconocimiento es prudente: un mensaje sin frecuencia dentro de las bandas del concurso, o sin una hora o una palabra de sked (sked, QRV, pse, try, ok…), no crea nada. Si falta un sked, añádelo con **Nuovo…** (Nuevo…).

### Aircraft scatter

Elegida una estación, el módulo busca los aviones que en los próximos 15 minutos pasan por encima del horizonte radio de ambas, cerca del trayecto (corredor de 25 km). Para cada uno muestra el inicio, la duración, el vuelo, el nivel de vuelo, la distancia al trayecto y la elevación vista desde ti y desde el DX. En violeta las ventanas abiertas ahora, en rojo las que se abren en menos de 3 minutos. **Testo AS in chat** (Texto AS en el chat) prepara un mensaje con la hora de la reflexión más fuerte entre 2 y 15 minutos, para releer y enviar; la línea **Da proporre** (Por proponer) dice qué avión y a qué hora.

**Aviso de la reflexión.** Un minuto antes de la reflexión más fuerte hacia la estación elegida aparece un aviso, sin sonido: **Scrivi in chat…** (Escribir en el chat…) (Alt+O) prepara el mensaje. Antena y radio no se mueven. Se desactiva en **Impostazioni…** (Configuración…), sección **Avvisi** (Avisos).

**Zona forte** dice durante cuántos segundos el avión pasa muy cerca de la línea entre las dos estaciones, donde la reflexión es mucho más fuerte: a mitad de un trayecto de 650 km son unos 5 km por lado en 144 MHz y 1,7 km en 432 MHz. **Riflessi laterali (beta)**, que se activa en los ajustes, sirve cuando un monte cierra la línea directa: enumera los aviones fuera de la línea vistos por las dos estaciones. Debéis apuntar los dos al avión, no a la otra estación; un clic en la fila gira tu antena. La pérdida tiene dos estimaciones, una optimista y otra prudente, porque aún faltan medidas. Los montes solo cuentan con el terreno Copernicus; con AirScout activo la lista no aparece.

**Rain scatter y FM.** En microondas, cuando la señal rebota en la lluvia, la voz en SSB suele llegar distorsionada: en FM normalmente se entiende mejor. El reglamento IARU Región 1 admite CW, SSB y FM; otros concursos limitan la FM a algunas bandas, y el programa avisa solo donde no está admitida (en el Contest Romagna vale de 10 GHz en adelante). El reporte de una señal reflejada se puede terminar con «s», por ejemplo 59s; con «a» si llega vía aurora.

Las fuentes de los aviones, probadas en este orden:

| Fuente | Qué hace falta |
|---|---|
| servidor VRS (Virtual Radar Server) | dirección, usuario y contraseña; **Importa il file .feed di AirScout** (Importar el archivo .feed de AirScout) los lee del archivo que ya usas con AirScout |
| airplanes.live | una clave API (hoy los planes son de pago) |
| adsb.fi | nada: datos abiertos, solo para uso personal |
| OpenSky | client_id y client_secret de tu cuenta; las peticiones consumen créditos diarios |

Las credenciales se quedan en el archivo `modulo-vhf.json` de tu perfil, en este ordenador: no acaban en los logs ni en los archivos de diagnóstico.

### AirScout

Si usas AirScout de DL2ALF, activa su servidor en las opciones de AirScout (UDP, puerto 9872): el módulo le pide el trayecto hacia la estación elegida y muestra los aviones más cercanos con su «potencial» (100 = útil ahora, 50 = puede llegar a serlo). **Mostra in AirScout** (Mostrar en AirScout) abre el trayecto en su mapa. Si AirScout no responde durante 30 segundos, el módulo usa el cálculo interno.

### Terreno (Copernicus)

Sin AirScout el módulo también puede comprobar la visibilidad óptica sobre el terreno, la tuya y la del DX hacia el avión, con el modelo digital Copernicus (GLO-90, unos 90 m; GLO-30 a petición). Las teselas se descargan solo si activas **Scarica il terreno Copernicus** (Descargar el terreno Copernicus) y solo a lo largo del trayecto; se quedan en la carpeta `dem` del perfil. En memoria el terreno ocupa como máximo 300 MB. En **Impostazioni…** (Configuración…), en el apartado **Terreno sul disco** (Terreno en el disco), lees cuánto espacio ocupa y con **Svuota** (Vaciar) lo borras (el primer clic pide confirmación); las zonas que hacen falta se vuelven a descargar. La altura de tu antena se escribe en la **Procedura guidata** (Asistente) o en las **Impostazioni…** (Configuración…), donde está también el factor k (4/3 por defecto).

> ℹ Nota: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Herramientas VHF: Tropo, En el haz, Multibanda, MS / EME

Abajo, junto a la pestaña **Aircraft scatter**, hay cinco pestañas de ayuda para el concurso. Los ajustes están al final de **Impostazioni…** (Configuración…) del módulo, en la parte «Strumenti VHF» (Herramientas VHF). La primera, **Apuntamiento**, dice hacia dónde conviene girar la antena: suma los kilómetros de las estaciones aún por trabajar en cada dirección (chat ON4KST, cluster, skeds de los próximos 10 minutos y, con poco peso, las bases de datos de localizadores) y hace bajar las direcciones escuchadas hace poco. **Girar**, o un clic en la rosa, lleva la antena allí. La **Ronda de escucha** pasa de una dirección a otra con los tiempos que escribas (acimut/segundos, p. ej. `325/60, 0/60`), con los tomados **De las mejores direcciones** o **De las subcuadrículas más pobladas**: espera mientras transmites o hay un indicativo en el campo, y queda en pausa si giras la antena de otra forma. Las etapas en los sectores prohibidos se saltan. Mientras llamas CQ la antena no se mueve sola, ni siquiera en las pausas, y la ronda se reanuda un minuto después del último CQ. Con **Girar también mientras llamo CQ, cada N CQ** (desactivada por defecto, N = 3) hace N CQ por dirección, escucha toda la pausa después del último y luego gira; el CQ automático espera a que la antena haya llegado, como máximo un minuto y medio. Si pulsas F1 tú, el CQ sale enseguida. Junto a cada etapa aparecen la ciudad y las subcuadrículas de 6 caracteres con más estaciones en esa dirección (p. ej. «Roma JN61FU 23, JN61GV 23»), contadas en la base de datos del robot de la IARU (iaru.oevsv.at) a menos de 750 km de ti; la distancia se cambia en **Subcuadrículas hasta km**. **Todas las subcuadrículas** abre la lista completa, cuadrícula por cuadrícula y para todos los países: un clic gira la antena allí. Debajo están los pasos de **±1, ±2, ±5 y ±10** grados, el **giro libre** en los dos sentidos y el **STOP**. Con **Tener en cuenta la previsión tropo** las estaciones a más de 200 km pesan más donde la tropo está abierta. Vale de 144 MHz en adelante; en 50 y 70 MHz con su casilla; en HF está desactivado. Sin rotor queda como recordatorio para girar a mano.

**Tropo** — previsión de la propagación troposférica para las próximas 72 horas, calculada con el motor de **LIVETROPOVHF** de IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): los mapas del índice tropo de William Hepburn (dxinfocentre.com) y de F5LEN (tropo.f5len.org) se leen color por color y se muestrean a lo largo del círculo máximo desde tu locator hacia los países principales (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Norte de África…). En la casilla junto a **Actualizar** se elige la fuente: los dos mapas o uno solo, o bien **propia (GFS)**, la que viene por defecto: la previsión «Propia» de LIVETROPOVHF calculada por el módulo con los perfiles del modelo GFS (NOAA). Cubre unos 1000 km alrededor de tu cuadrícula de 4 caracteres, cada 3 horas durante 3 días, con el mismo índice de 0 a 10, para los 144 MHz. Descarga cerca de 1,5 MB en un minuto y medio, si la descarga está activada, en cada nueva pasada del modelo (cuatro al día); si NOAA no responde prueba con Open-Meteo. Los conductos finos cerca del suelo pueden escapársele.

- La tabla tiene una fila por dirección (acimut y distancia) y una columna cada 6 horas; el número es el índice medio en el trayecto, con los colores de la leyenda de Hepburn. «Fino a» (Hasta) es la distancia hasta la que la media se mantiene en 3 o más.
- La rosa de la izquierda muestra las mismas direcciones a la hora elegida en **Ora** (Hora): el radio coloreado llega hasta donde el conducto sigue abierto.
- Arriba la mejor apertura prevista, con el acimut al que girar la antena y las bandas que probar (índice 2–4: 144; 4–6: también 432; 6–8: también 1296; desde 8: conducto, también las microondas), limitadas a las bandas del concurso.
- Clic en una fila (o en el radio): detalles y **Gira il rotore** (Girar el rotor) hacia esa dirección.
- Los mapas se descargan como lo hace LIVETROPOVHF (mismas páginas, mismos archivos, cada 6 horas) y se guardan en la carpeta `tropo` del perfil: al reabrir el módulo antes de 6 horas no se vuelven a descargar. Si la línea se corta a medias, para las horas que faltan quedan los mapas anteriores y se vuelve a intentar al cabo de una hora. Si indicas la carpeta de un **LIVETROPOVHF** instalado y allí hay mapas recientes (carpeta `Dati`), el módulo usa esos sin descargar nada; **Apri LIVETROPOVHF** (Abrir LIVETROPOVHF) inicia el programa para el mapa completo y los spots en tiempo real.

**Mappa tropo** (Mapa tropo), el botón de arriba en el módulo, abre una ventana con la previsión calculada por YA-CONTEST a partir de los datos del modelo meteorológico GFS. Los colores van de débil a muy fuerte: con las flechas miras las próximas 24 horas, con los botones de arriba cambias de banda. La ventana no quita el teclado al campo del QSO y la pones donde quieras.

En cuanto se abre, el módulo busca solo los conductos, es decir, las capas de aire que llevan la señal lejos. Línea verde hacia un país: conducto probable; naranja: posible; violeta discontinua: datos insuficientes; gris fina: ningún conducto. Una línea verde o naranja discontinua quiere decir que el conducto llega más tarde, a las horas escritas bajo el país. Con un clic en un país lees abajo entre qué cotas está el conducto, si tu antena está dentro, a qué horas (UTC) y en qué bandas. **Gira a…** (Girar a…) gira la antena; sola no se mueve nunca.

La primera vez hacen falta unos dos minutos para descargar los datos, y puedes cancelarlo; después, como máximo una vez cada 6 horas. En **Impostazioni…** (Configuración…), en la parte «Strumenti VHF» (Herramientas VHF), desactivas el botón, la búsqueda automática o la descarga, y escribes la cota del terreno: si está vacía vale la del terreno ya descargado o, si falta, la del modelo, que cerca de costas y montes puede estar lejos de la real. Las celdas son de unos 100 km: la previsión dice dónde probar, no garantiza el contacto.

> ℹ Nota: El índice es una previsión de un modelo: confirma siempre con las balizas y con los spots del cluster.

**Nel fascio** (En el haz) — quién está ahora dentro del lóbulo de la antena. El acimut llega del rotor de YA-CONTEST (con **Segui il rotore** (Seguir el rotor)); sin rotor lo eliges a mano. La anchura del haz por banda se ajusta en **Impostazioni…** (Configuración…) (de serie 30° en 144, 20° en 432, 12° en 1296). Mientras el módulo está abierto vale también para el aviso «fuera del haz» de YA-CONTEST.

- Fuentes: usuarios del chat ON4KST (en negrita), spots del cluster desde 50 MHz hacia arriba con locator (del comentario o de las bases de datos), bases de datos de locators (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, de las mismas carpetas que YA-CONTEST).
- En gris los que ya has trabajado en la banda actual, en naranja con ★ los cuadrados nuevos; abajo la lista de los cuadrados nuevos en esa dirección. Orden por puntos (primero los nuevos) o por distancia.
- Un clic en una fila pone indicativo y locator en el campo de YA-CONTEST.

**Multibanda** (Multibanda) — después de cada QSO aparecen las bandas más altas del concurso con esa estación: ya hechas o por hacer, dónde aparece activa (chat ON4KST ahora, base de datos EME/GHz, logs de concursos anteriores en la carpeta de los logs) y los puntos (km IARU). Clic en una banda para preparar el mensaje (de serie «QSY 432.200?», modificable). **Invia in chat e crea gli sked** (Enviar en el chat y crear los skeds) lo manda en privado en el chat ON4KST y añade a la lista Sked una entrada por cada banda por hacer (la primera dentro de 3 minutos, luego cada 3); **Solo sked** (Solo skeds) no escribe en el chat. Las bandas que la estación declara en su nombre del chat llevan la marca «dichiarata in chat» (declarada en el chat).

**MS / EME** — escribe el locator del corresponsal (o elige una estación en el chat).

- A la izquierda los próximos máximos de las principales lluvias de meteoros (Cuadrántidas, Líridas, Eta Acuáridas, Ariétidas y Zeta Perseidas diurnas, Delta Acuáridas del Sur, Perseidas, Dracónidas, Oriónidas, Leónidas, Gemínidas, Úrsidas), con la fecha calculada cada año a partir de la longitud solar y la THZ (ZHR) del calendario de la IMO (International Meteor Organization). Clic en una lluvia para elegirla.
- En el centro, hora por hora, la posición del radiante vista desde el punto medio del enlace y una estimación del rendimiento (en amarillo las mejores horas): el radiante debe estar sobre el horizonte, mejor a media altura y de lado respecto al trayecto. El lado indica hacia dónde desplazar la antena unos grados.
- A la derecha la Luna (acimut y elevación desde ti y desde el corresponsal) y las ventanas EME de las próximas 48 horas, es decir cuando la Luna está por encima de la elevación mínima (de serie 5°) desde las dos estaciones. La posición de la Luna viene de LIVETROPOVHF (precisión de unos 0,3°). Arriba están también el Doppler de tu eco y el del corresponsal, y **Seguir la Luna**, que hace que el rotor de YA-CONTEST la siga (capítulo 10, «Rotores»).

### Panadapter en el módulo VHF

La pestaña **Panadapter** (abajo, junto a **Aircraft scatter**) muestra el mismo panadapter de YA-CONTEST — espectro, cascada, zoom, escala fija, colores, etiquetas del cluster, chat ON4KST (en violeta) y skimmer — pero en la segunda pantalla, junto con el chat. **Stacca in una finestra** (Separar en una ventana) lo lleva a una ventana aparte; al cerrarla vuelve a la pestaña.

- **Solo un programa a la vez usa el SDR.** **Apri il panadapter** (Abrir el panadapter) pide el SDR a YA-CONTEST: allí el panadapter (y la recepción CW desde el SDR) se cierra y el SDR se abre en el módulo. Si vuelves a abrir el panadapter en YA-CONTEST, el módulo cierra el suyo y el SDR vuelve al principal; al cerrar el módulo el SDR queda libre. Para tener siempre el SDR en el principal quita la marca de **Panadapter nel modulo VHF** (Panadapter en el módulo VHF) en **Impostazioni › Radio, keyer e audio… › Panadapter** (Configuración › Radio, manipulador y audio… › Panadapter): el módulo recibe un no con el motivo.
- **Fuente y ajustes** (SDRplay, IC-7610, TCI o ExtIO, ganancias, transverter, toma de IF de la radio, desplazamiento e inversión del IC-7610, canales y umbral del skimmer) siguen siendo los de YA-CONTEST: el módulo los recibe con el enlace. Desde el módulo solo se eligen la velocidad de la cascada, el promedio, los colores, la escala, los spots y el skimmer.
- **Los clics los ejecuta YA-CONTEST**: clic = QSY, botón derecho = split (TX en la frecuencia pulsada; botón derecho en la línea roja = split apagado), clic en una etiqueta = QSY e indicativo en el campo como en el bandmap. Valen las mismas reglas que en el principal: nada de transmisión en los segmentos de las balizas, ningún comando durante la transmisión.
- **Skimmers CW y RTTY**: funcionan en el módulo sobre el I/Q que el módulo recibe, con una casilla cada uno; los indicativos van al bandmap de YA-CONTEST (SKM, balizas en ámbar) y vuelven al panadapter como etiquetas.

**IC-7610 por encima de 50 MHz.** El IC-7610 recibe hasta 60 MHz (HF y 6 m). De 4 m hacia arriba (70, 144, 432 MHz…) hace falta el transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Configuración › Radio, manipulador y audio… › Transverter › Tabla por banda…)): la escala muestra entonces la frecuencia real (FI + oscilador) y los clics vuelven a la FI. Si falta el transverter, o su oscilador no lleva la banda dentro de la cobertura de la radio, en lugar de la escala aparece el aviso «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 por encima de 50 MHz: hace falta el transverter … para la banda …) con el botón **Apri le impostazioni…** (Abrir la configuración…) (abre la pestaña Transverter en YA-CONTEST); el skimmer se detiene hasta que la escala sea real. La misma regla vale en el panadapter de YA-CONTEST.
