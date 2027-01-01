# YA-CONTEST - Manual de usuario

## 1. Qué es YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") es un programa de log para concursos (contests) de radioaficionados en HF y VHF, escrito por IC8TEM. Funciona en Windows (de Windows 7 SP1 a Windows 11), Linux y macOS, en C# con .NET 8 y Avalonia. Es software libre: GNU General Public License v3.0 o posterior.

El programa tiene **una sola ventana**, que se adapta a la pantalla: desde un portátil de 1024×768 hasta un monitor de 1920×1080 y más. Dentro de la ventana están el log, el campo del indicativo con el intercambio, las macros F1–F12, el check partial, la puntuación, el cluster, el mapa, el texto recibido en RTTY y CW con su cascada, y el panel de los QTC en el WAE.

Qué hace, en resumen:

| Parte | Qué contiene |
|---|---|
| Concursos | 303 definiciones de concursos en `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE con QTC, concursos RTTY, VHF IARU y ARI, QSO party…); también se importan las definiciones UDC de N1MM |
| Puntuación | en tiempo real: duplicados, multiplicadores, estado del indicativo en cada banda, distancias y acimutes, ritmo (rate), ODX |
| Introducción de datos | Intro ESM como en N1MM o estilo CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, localizadores, control del intercambio antes de registrar |
| Radio | CAT con Hamlib (puerto COM/USB con puente interno, o rigctld), radios en red Icom y Kenwood TS-890/TS-990 con audio LAN, PTT, TUNE |
| CW | WinKeyer, líneas DTR/RTS, tono de audio o CW vía CAT; decodificador CW con cascada horizontal y DeepCW; teclado CW |
| RTTY | recepción con el motor IonoTTY (decodificadores A, B y C = DeepRTTY), cascada vertical como en MMTTY, AFC, ATC, silenciamiento de un tono, Repeat Match; transmisión AFSK o FSK |
| SSB | mensajes de voz WAV procesados como en WavPTT (volumen, filtro, compresor), voz compuesta letra por letra, TCI |
| Periféricos | amplificadores (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotores (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Red | cluster telnet con skimmer, UDP como N1MM, WSJT-X/JTDX/MSHV, puntuación en línea, Club Log, QRZ.com, multioperador con interlock |
| Exportaciones | Cabrillo 3, ADIF, EDI (un archivo por banda), CSV, etiquetas QSL, resumen; importación de Cabrillo y ADIF |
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
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 y posteriores, 32 bits | .NET 6, Hamlib incluido, **sin DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 y posteriores | instalador del mismo paquete |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 y posteriores, 64 bits | .NET 6, Hamlib incluido, **sin DeepCW** |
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
| `log` | los logs (`.yalog`) y el texto decodificado del día (`decodifica_AAAAMMGG.txt`) |
| `dati` | bases de datos: Master.dta, MASTER.SCP, call history, CALL3, archivos VHF |
| `voce` | letras y cifras grabadas para la voz compuesta |
| `WAV` | los archivos de los mensajes de voz |
| `contest` | definiciones de concursos importadas (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat descargado (tiene prioridad sobre el del programa) |
| `regolamenti.json` | resultado de la última comprobación de los reglamentos |

**Versión portátil.** En el paquete está el archivo `portable.txt.esempio`. Cámbiale el nombre a `portable.txt`: a partir de ese momento la configuración y los logs se guardan en la carpeta `profilo` junto al programa, por ejemplo en una memoria USB. El instalador no copia `portable.txt`.

### Primer arranque

1. Si el indicativo aún no está configurado, se abre sola la ventana **Stazione** (Estación): escribe indicativo y localizador (capítulo 15).
2. **File › Nuovo contest…** (Archivo › Nuevo concurso…): elige el concurso (capítulo 4).
3. **Impostazioni › Radio, keyer e audio…** (Configuración › Radio, manipulador y audio…): conexión de la radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Configuración › Red…): cluster, UDP, puntuación en línea.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Configuración › Bases de datos › Descargar cty.dat y MASTER.SCP actualizados).
6. Para fonía: **Impostazioni › Macro e messaggi vocali…** (Configuración › Macros y mensajes de voz…).

### Actualizar las bases de datos

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** descarga `cty.dat` de country-files.com (AD1C) y `MASTER.SCP` de supercheckpartial.com. Los archivos van al perfil; el programa los vuelve a leer en seguida y reabre el concurso, de modo que países y puntos se recalculan. Un mensaje en la barra inferior indica qué se ha actualizado.

**Actualizaciones del programa.** En cada arranque (tras 15 segundos) y luego cada 6 horas, YA-CONTEST comprueba en GitHub si hay una versión más nueva. Por defecto lo hace todo solo y **nunca durante el concurso**: descarga la versión nueva en segundo plano, comprueba que el archivo sea idéntico al publicado (SHA-256 declarado por GitHub), avisa con un texto abajo y la instala **cuando cierras el programa**; la vez siguiente se abre ya actualizado. El log, la configuración y el perfil portátil se mantienen. Cómo se actualiza depende de cómo lo instalaste:

| Instalación | Cómo se actualiza |
|---|---|
| Windows con el setup | Al cerrar se ejecuta el setup nuevo en silencio (si habías instalado para todos los usuarios, Windows pide permiso de administrador). |
| Linux con el paquete .deb | Con apt, como el resto del sistema: el paquete añade solo el repositorio firmado de YA-CONTEST, así que llega con **Aggiornamenti software** (Actualizaciones de software) o con `sudo apt update && sudo apt upgrade`; si el sistema tiene actualizaciones automáticas (unattended-upgrades) también se instala solo. Aquí el programa solo avisa. |
| Linux: `.rpm`, Arch, Slackware | Instalado con un paquete rpm, Arch o Slackware: descarga el nuevo desde la página de la versión e instálalo encima. |
| Carpeta portátil (zip de Windows, tar.gz de Linux, zip de macOS), `.AppImage`, `YA-CONTEST.app` | Al cerrar, el paquete nuevo se copia encima de la carpeta: tus archivos (perfil, portable.txt) no se tocan. La carpeta debe ser escribible; si no lo es, se abre la página de la release. |

**Aiuto › Aggiornamenti del programma** (Ayuda › Actualizaciones del programa) tiene: **Controlla adesso** (Comprobar ahora); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalar ahora la actualización descargada (y reabrir)); **Controllo automatico all'avvio e ogni 6 ore** (Comprobación automática al arrancar y cada 6 horas) sí/no; **Scarica da solo e installa alla chiusura** (Descargar solo e instalar al cerrar) sí/no (con «no» se abre una ventana que pregunta: **Installa ora e riapri** (Instalar ahora y reabrir), **Alla chiusura** (Al cerrar), **Più tardi** (Más tarde), **Salta questa versione** (Omitir esta versión)); **Anche le versioni di prova** (También las versiones de prueba) sí/no (con «no» llegan solo las versiones oficiales).

Para instalar en Linux con apt (una sola vez; luego las actualizaciones llegan solas):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

O descarga `ya-contest_<versione>_amd64.deb` de la página de la release e instálalo con `sudo apt install ./ya-contest_<versione>_amd64.deb`: el repositorio se añade solo. Los comandos son `ya-contest` y `ya-contest-vhf`, y las dos entradas están en el menú de aplicaciones (Radioaficionados). Para quitarlo todo: `sudo apt purge ya-contest`.

**Bases de datos incluidas.** El paquete ya contiene `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locators VHF) y `vhfdb_eme_ghz.txt` (EME y GHz), en la carpeta `data/db` del programa: el check partial, el N+1 y los locators funcionan enseguida. Un archivo con el mismo nombre en la carpeta `dati` del perfil sustituye al incluido. En el primer arranque, y luego cada 7 días, el programa descarga por sí solo `cty.dat` y `MASTER.SCP` actualizados (en silencio; solo si hay algo nuevo aparece un mensaje). Los locators VHF del robot IARU no se descargan solos, porque el sitio no lo permite a los programas: queda la copia incluida hasta que pongas una nueva en la carpeta `dati`. Si el check partial no encuentra ninguna base de datos, en el panel aparece un aviso con la solución.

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
| Barra de menús | File (Archivo), Modifica (Editar), Impostazioni (Configuración), Aiuto (Ayuda); a la derecha nombre del concurso, indicativo y reloj UTC |
| Franja de la radio | frecuencia, botón del modo, RUN/S&P, TUNE, estado de la radio; a la derecha las bandas del concurso |
| Área de paneles | log, texto recibido, QTC, check partial, puntos, cluster, mapa |
| Línea de entrada | indicativo, campos del intercambio, tres líneas de información; a la derecha las macros F1–F12 en 3 filas × 4 columnas |
| Barra de estado | QSO, puntos, multiplicadores, QTC, ODX, ritmo; puntuación; amplificador; a la derecha el texto transmitido y los mensajes |

### Franja de la radio

- **Frecuencia** en kHz, leída de la radio.
- **Botón del modo**. Clic: modo siguiente entre los del concurso; en HF se pasa también por RTTY cuando el concurso no lo contempla (un aviso recuerda que los QSO valen 0 puntos). Botón derecho: todos los modos (CW, SSB, RTTY, PSK, FT8, FT4, FM). Un modo que el reglamento no contempla se marca «non previsto dal regolamento: QSO a 0 punti» (no previsto por el reglamento: QSO de 0 puntos).
- **RUN / S&P**. Clic: pasa de uno a otro (también Alt+U). En RUN el botón es amarillo.
- **TUNE**: portadora para sintonizar el acoplador (capítulo 10). Durante la sintonía el botón cambia de color y cuenta los segundos.
- **− 28 WPM +** (solo en CW, junto a TUNE): la velocidad del CW con el ratón, 1 WPM por clic o con la rueda; RePág / AvPág en 2.
- **Panel de la estación** (opcional): una fila bajo la franja, solo si hay un rotor (capítulo 10, «Rotores») o una radio remota con IP-TRX-CTRL.
- **Estado de la radio**: nombre de la radio y estado de la conexión, split, RIT, manipulador y velocidad CW, acimut del rotor, posibles errores de RTTY.
- **Bandas del concurso** (a la derecha, como máximo 10). La banda en uso está resaltada; para el indicativo que estás escribiendo las otras bandas se colorean: multiplicador, nuevo, duplicado (tachado). Clic en una banda: QSY a la última frecuencia usada en esa banda en el modo actual, o si no a una frecuencia típica.

### Barra de estado

A la izquierda: `QSO`, `Punti` (Puntos), `Molt.` (Mult.), `QTC`, `ODX` (VHF), `Rate` sobre los últimos 10 QSO; después la puntuación en grande y el estado del amplificador. Si está activada, ahí aparece también la reducción de ruido `NR 1,2 %` (CPU usada; clic = activa/desactiva). A la derecha: el texto de la última transmisión (`TX: …` o `▶ F1 …` en fonía) y los mensajes del programa, que desaparecen tras 8 segundos.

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

**Filas del log.** El clic derecho sobre una fila del log abre la ventana de edición de ese QSO (Aceptar guarda, Cancelar lo deja como estaba; la puntuación se recalcula desde cero en cualquier caso). El clic derecho sobre la parte vacía del log abre el menú para elegir cuántas filas ver (todas, últimas 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (Ver › Filas del log: … — cambiar) alterna entre todas, últimas 5, 10, 15, 20. Con un número el log toma la altura de esas filas y el resto del espacio va al texto recibido y a la cascada.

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

**Log.** Columnas: UTC, Banda, Modo, Nominativo (Indicativo) (con «(dupe)» para los duplicados), Inviato (Enviado), después un campo recibido por columna con las etiquetas del concurso, Pt (puntos) y Molt. (multiplicadores nuevos; «×2», «×3» si el QSO aporta más de uno). Doble clic en una fila: edición del QSO. Supr: borra el QSO seleccionado. Tras un clic en el log basta con escribir: letras, cifras e Intro vuelven al campo del indicativo.

**Check partial.** Cuatro grupos: indicativos de MASTER.SCP/Master.dta que contienen lo que escribes (el idéntico en color), **N+1** (indicativos que difieren en un signo, ordenados por el error típico del modo), **Nel log** (En el log) (últimos QSO con indicativos parecidos; en gris los de la banda actual), **Call history / locatore** (Call history / localizador). Clic en un indicativo: va al campo del indicativo.

**Multiplicadores por banda y por modo** (**Visualizza › Moltiplicatori per banda e per modo…** (Ver › Multiplicadores por banda y por modo…) o **Ctrl+M**): una ventana con una tabla por cada tipo de multiplicador (país, zona, IOTA, provincia…); para cada valor trabajado una marca en las columnas de las bandas y de los modos (CW, SSB, DIG) donde ya lo has trabajado, y abajo los totales. Se actualiza sola en cada QSO; la casilla **Cerca** (Buscar) filtra (p. ej. DL, 14, EU-031). Debajo de cada tabla hay un resumen: cuántos has trabajado de cuántos posibles y la lista de los que faltan, cuando el conjunto es conocido (provincias, estados de EE. UU., secciones y las demás listas del concurso; zonas CQ 1–40 e ITU 1–90); en el IOTA, con la lista oficial cargada, el recuento por continente (EU, AF, AS, NA, OC, SA, AN). Para los multiplicadores que cuentan por banda (por ejemplo los powiat del SP DX RTTY, 380 siglas) hay también una fila por banda, «20 m: lavorati 12 su 380, mancano 368» (20 m: trabajados 12 de 380, faltan 368): un clic la abre con la lista de los que faltan en esa banda. En el mapa, la opción **Isole IOTA** (Islas IOTA) muestra los grupos trabajados en naranja sobre todos los grupos de la lista.

**Evolución del rate** (**Visualizza › Andamento del rate…** (Ver › Evolución del rate…) o **Ctrl+R**): una ventana que se actualiza sola después de cada QSO (y cada 30 segundos, porque el rate de los últimos minutos cambia aunque no haya QSO nuevos). Los duplicados no cuentan.

- Arriba los rates en QSO/hora: **últimos 10 QSO** y **últimos 100 QSO** (como en la barra de estado: los QSO divididos por el tiempo desde el más antiguo de ellos hasta ahora), **últimos 60 minutos**, **últimos 10 minutos**, y los **mejores 60 minutos** y **mejores 10 minutos** del concurso con la hora en que terminaron.
- El gráfico de arriba: los QSO de cada hora UTC, divididos por **banda**, por **modo** o en **run / S&P** (opción **Barre** (Barras)). Colores fijos y distinguibles también para quien no ve bien los colores; más allá de ocho bandas o modos los últimos van a «altre» (otros). Al pasar el ratón sobre una hora aparece el detalle: QSO, puntos, multiplicadores nuevos, la división por banda/modo, run y S&P, los acumulados y, si lo hay, el log anterior a la misma hora.
- El gráfico de abajo, con el mismo eje de tiempo: los **QSO**, los **puntos de los QSO** o la **puntuación** acumulados (opción **Cumulato** (Acumulado)). La línea de puntos continúa hasta el final del concurso al rate de los últimos 60 minutos.
- **Confronta con** (Comparar con): un log del mismo concurso (normalmente el del año anterior) de la carpeta de los logs, o **Altro file…** (Otro archivo…); se ve discontinuo, alineado por horas desde el inicio, con los QSO o los puntos acumulados. **Togli** (Quitar) lo oculta.
- Las tablas **Per banda** (Por banda) y **Per modo** (Por modo): QSO, puntos, multiplicadores nuevos, parte del total y QSO de la última hora.
- **Proiezione a fine contest** (Proyección al final del concurso): inicio (la hora en punto del primer QSO) y final (según la duración del reglamento, si la definición la indica), rate medio y actual, cuántos QSO al final del concurso al rate actual y al rate medio, y una puntuación estimada con los multiplicadores de ahora (en realidad todavía crecen: es una estimación prudente).
- **Obiettivo** (Objetivo): escribe un número de QSO o de puntos; la ventana dice cuántos faltan y qué rate hace falta hasta el final, comparándolo con el actual. El objetivo queda guardado.

**Punteggio (Puntuación).** Tabla por banda con QSO, puntos y una columna para cada tipo de multiplicador, después los totales, la puntuación, la fórmula, (de 50 MHz en adelante) las columnas **Media pt** (Media pts) (puntos por QSO, con el cálculo del reglamento) y **Media km** (media real de la distancia, sin multiplicadores ni puntos de bonus), los duplicados, el ritmo sobre los últimos 10 y 100 QSO y la duración.

**Bandmap e cluster (Bandmap y cluster).** Los spots de la banda actual de los últimos 30 minutos, sobre una regla de frecuencias en la que se puede hacer clic (capítulo 11).

**Mappa (Mapa).** Tres vistas, desde el menú desplegable del panel: **Locatori (VHF)** (Localizadores (VHF)), **Zone CQ** (Zonas CQ), **Zone ITU** (Zonas ITU). La vista inicial depende del concurso.

- Localizadores: cuadrículas trabajadas en verde, círculos a 250, 500, 750 y 1000 km, una línea por cada QSO (la más larga, el ODX, en amarillo), el sector del rotor, la estación buscada como un cuadradito violeta, el ODX escrito abajo. Hace falta tu localizador en Stazione.
- Zonas: planisferio con las zonas trabajadas en verde y la zona del indicativo en curso en amarillo; abajo «zone lavorate: n/40» (zonas trabajadas: n/40) (o n/90).

## 4. Abrir un concurso y encabezado Cabrillo

### Nuevo concurso

**File › Nuovo contest…** (Archivo › Nuevo concurso…) abre la lista de concursos. En la casilla **Cerca** (Buscar) escribe parte del nombre o del código Cabrillo. Es una tabla, una fila por concurso: **Data** (Fecha: la próxima vez que se celebra), **Contest** (Concurso), **Cabrillo / titolo EDI** (Cabrillo / título EDI: el nombre escrito en el archivo del log), **Modi** (Modos), **Bande** (Bandas), **Ore** (Horas). Un clic en el título de una columna ordena, otro clic invierte; por defecto el orden es por fecha, de hoy en adelante, y lo que elijas se mantiene. Una fecha escrita normal es la publicada; **≈** quiere decir calculada a partir de la regla del concurso (p. ej. «segundo fin de semana completo de marzo»), por confirmar; en cursiva, los concursos de los que solo se sabe el mes («giorno da fissare» (día por fijar)) y, al final, aquellos de los que solo se conoce una edición ya pasada. Al dejar el ratón quieto sobre una fila aparece el texto del reglamento. A la derecha se eligen el ámbito (**Tutti** (Todos), **HF**, **VHF / UHF / SHF**) y las fechas (**Tutte le date** (Todas las fechas), **Solo date accertate** (Solo fechas confirmadas), **Prossimi 30 giorni** (Próximos 30 días)). Los concursos reservados a estaciones de otro país, o en los que desde tu país no se hacen puntos, se ven **en gris** con el motivo junto al nombre (p. ej. «in classifica solo stazioni in Germania» (en la clasificación solo estaciones en Alemania), «da fuori W/VE non si fanno punti» (desde fuera de W/VE no se hacen puntos)); el país sale del indicativo en **Stazione** (Estación). Siguen siendo seleccionables.

Al arrancar, el programa reabre el último concurso y el último log. Si se abre un concurso sin indicar un log, el archivo es `CODICE_AAAA.yalog`.

**Los datos básicos antes de empezar.** Una vez elegido el concurso con **Avanti** (Siguiente) (o doble clic) se abre la ficha con los datos que irán en el Cabrillo o en el EDI: indicativo, locator, zonas, potencia, antena, dirección, los que este concurso pone en el intercambio (provincia, sección, IOTA, número de socio), bandas y modos, nombre, correo electrónico, club, operadores, categoría o sección EDI. Ya encuentras los valores usados la última vez en ese concurso, o bien los generales; **Rimetti i dati di Impostazioni › Stazione** (Restaurar los datos de Configuración › Estación) vuelve a estos últimos. Al cambiar el indicativo (p. ej. EA8/IC8XYZ) se recalculan las zonas. El nombre del archivo que se va a crear se lee debajo del locator. **Apri il contest** (Abrir el concurso) crea el log; con **Annulla** (Cancelar) sigue abierto el de antes.

**File › Apri log…** (Archivo › Abrir log…) abre un log `.yalog` existente: concurso, indicativo, locator y categoría vuelven a ser aquellos con los que se hizo, porque están escritos en el log.

Al abrir un concurso:

- si el modo actual no está entre los del concurso, se pasa al primer modo del concurso;
- si la banda no es del concurso, se va a una banda del concurso;
- los campos del intercambio y las columnas del log siguen el reglamento;
- los datos del encabezado y la categoría vuelven a ser los guardados para ese concurso.

### El archivo del log

El log `.yalog` es un archivo de texto de solo añadido: cada inserción, modificación, borrado y QTC es una línea escrita de inmediato en disco. Se llama `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, por ejemplo `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (la «/» se convierte en «-»): dos logs del mismo concurso, uno desde casa y otro en portable, se distinguen por el nombre. Si corriges el indicativo o el locator con el log abierto, cambia también el nombre del archivo (no en multioperador). En la primera línea están los datos básicos del log. Los logs hechos con versiones anteriores conservan su nombre y reciben los datos la primera vez que los abres. Si el PC se apaga, como mucho se pierde el QSO en curso; una línea que quede a medias tras un fallo se omite al volver a leerlo. **File › Apri cartella dei log** (Archivo › Abrir carpeta de logs) abre la carpeta.

### Datos y categoría de este concurso

**Impostazioni › Dati e categoria di questo contest…** (Configuración › Datos y categoría de este concurso…) contiene el encabezado del Cabrillo, del EDI y de la puntuación en línea. Arriba, **Stazione in questo contest** (Estación en este concurso): indicativo y locator usados solo en este concurso (por defecto los generales de **Impostazioni › Stazione** (Configuración › Estación); por ejemplo un indicativo especial o un locator en portable). En la franja de la radio, antes de la frecuencia, aparecen el indicativo y el locator del concurso abierto. Son los mismos datos de la ficha que se abre antes de un concurso nuevo, y **pertenecen al log abierto**: cambiarlos no afecta a los demás logs. Los que son iguales a los generales siguen a **Impostazioni › Stazione** si la cambias.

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

La categoría también sirve al multioperador para elegir las reglas de transmisión (capítulo 12). Con el overlay **CLASSIC** (CQ WW y CQ WPX) el programa calcula solo también la puntuación Classic, junto a la normal (capítulo 5, *Horas de actividad y pausas*); sin la palabra CLASSIC en la categoría no la calcula. El Cabrillo lleva la categoría que has elegido. En el IOTA la palabra DXPEDITION ya guardada se conserva.

**Log de estación.** **File › Log di stazione** (Archivo › Log de estación) abre el log de todos los días, fuera de los concursos: un solo archivo, `STATION_log.yalog`, que no termina nunca. No tiene puntuación, multiplicadores ni duplicados. Se introducen indicativo, reports, nombre, QTH y notas; bajo los campos se lee «Mai collegato» (Nunca contactado), o cuántas veces y cuándo has trabajado ya esa estación.

**File › Copia questo contest nel log di stazione** (Archivo › Copiar este concurso en el log de estación) añade los QSO del concurso abierto, saltándose los que ya están.

## 5. Introducir los QSO

### El campo del indicativo y el intercambio

Escribe el indicativo: todo pasa a mayúsculas automáticamente. A partir de 3 caracteres aparecen tres líneas debajo de los campos:

1. país, continente, zona CQ, distancia en km y acimut;
2. **DOPPIO su questa banda** (DUPLICADO en esta banda) (gris), o bien **Nuovo moltiplicatore: …** (Nuevo multiplicador: …), o bien **Nuovo · n punti** (Nuevo · n puntos). El indicativo se colorea como en N1MM: **verde** si vale al menos dos multiplicadores distintos (p. ej. zona CQ y país), **rojo** si vale uno, tachado si es un duplicado;
3. con QRZ.com activo, nombre, ciudad, localizador, QSL manager y LoTW (capítulo 13).

Los campos del intercambio cambian según el concurso y, si el reglamento lo prevé, según el indicativo (p. ej. W/VE o DX). En la línea de entrada, tras el indicativo, está primero lo que envías: **RST tx** (se puede cambiar, por ejemplo en un QSO mixto CW/SSB) y en negrita el **número** y los demás datos enviados cuando el concurso los prevé; luego lo que recibes (**RST rx**, número, locator, multiplicador). El campo RST se rellena solo con 599 (59 en fonía) y sigue el cambio de modo: al pasar de CW a SSB el 599 se convierte en 59 y viceversa (un report escrito por ti, distinto de 59/599, se mantiene). Los campos de la zona CQ e ITU se rellenan a partir del cty.dat; si corriges la zona, se mantiene la tuya. La call history rellena los campos vacíos con el intercambio ya conocido. Un valor propuesto por el programa (call history, zona, IOTA, locator) aparece **en gris y cursiva** hasta que lo confirmas con Espacio, Tab o Intro en el campo, o lo vuelves a escribir: así distingues lo que has oído de lo que el programa espera. El registro no se detiene; si cambias el indicativo, un valor no confirmado se actualiza o se quita.

**Moverse entre los campos.** Espacio o Tab: campo siguiente; hacia delante se salta el campo RST ya rellenado. Shift+Tab: campo anterior.

**Números abreviados.** Con **Numeri abbreviati** (Números abreviados) activado (por defecto, capítulo 15) en el número de serie puedes escribir N = 9, T u O = 0, A = 1: «1TN» se convierte en 109 mientras escribes. El log registra las cifras.

### Intro: ESM o estilo CT/QARTest

Se elige en **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Configuración › Radio, manipulador y audio… › Tecla Intro). Por defecto es ESM.

Para encenderlo y apagarlo mientras operas está el botón **ESM** junto a RUN: verde = encendido. Con ESM encendido tienen un borde los botones F que saldrán con el próximo Intro. Funciona en CW, RTTY y fonía.

**ESM (como en N1MM)**, en RUN:

| Situación | Intro hace |
|---|---|
| campo del indicativo vacío | F1 (CQ) |
| indicativo duplicado | F6 (QSO B4) |
| intercambio incompleto | F5 + F2 (su indicativo e intercambio) y foco en el campo siguiente |
| ya has respondido a ese indicativo y el cursor está en el intercambio, todavía vacío | F8 (AGN): pide que repita |
| intercambio completo | F3 (TU) y registra el QSO |
| intercambio completo, pero has corregido el indicativo después de la respuesta | F5 + F3 (indicativo correcto y TU) y registra el QSO |

En S&P:

| Situación | Intro hace |
|---|---|
| campo del indicativo vacío | nada |
| intercambio incompleto | F4 (mi indicativo) y foco en el campo siguiente |
| intercambio completo | F2 (intercambio) y registra |

En fonía F5 + F2 son dos mensajes de voz uno tras otro, con el PTT activado.

**Estilo CT/QARTest**: Intro registra el QSO cuando el intercambio está completo; Insert = su indicativo e intercambio; + = F3 (TU) y registra.

La tecla **Insert** envía «su indicativo + intercambio» también en modo ESM.

### Controles antes de registrar

Antes de registrar, el programa comprueba los campos:

| Campo | Control |
|---|---|
| Localizador | 6 caracteres (u 8; 4 donde el reglamento lo admite), válido |
| Cuadrícula de 4 caracteres | válida (p. ej. JN61) |
| Número de serie | solo cifras, como máximo 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 |
| Campo con lista | el valor está en la lista admitida (provincias, estados, secciones…) |

En los concursos UBA (UBA DX, PSK63, Spring, ON Contest) una **sección UBA que no está en la lista** no bloquea: el QSO se registra tal como está escrito y bajo los campos aparece «⚠ sezione … non in elenco — accettata come scritta» (sección … no está en la lista — aceptada tal como está escrita); el QSO acaba también entre los QSO por revisar (File › Verifica del regolamento (Archivo › Verificación del reglamento)). «XXX» (no socios) está en la lista: ningún aviso, pero en el UBA DX no vale como multiplicador. Los indicativos especiales belgas (OR, OS, OQ, OP0…) cuentan como prefijo aparte, calculado como en el WPX (OR50UBA → OR50, OS0S → OS0).

Si un campo no es correcto, el QSO no se registra: el mensaje dice qué falla y el foco va al campo. **Ctrl+Intro** registra de todos modos.

Después están los **avisos suaves**, los errores más frecuentes en la comprobación de los logs:

- indicativo ausente de las bases de datos, con otros parecidos presentes («forse …» (quizá …));
- localizador distinto del conocido para ese indicativo (fuera de los concursos VHF; en VHF ver más abajo);
- número de serie mucho más alto que los recibidos en las últimas dos horas (hacen falta al menos 10 QSO).

- IOTA: referencia que no existe en la lista, de otro país DXCC distinto del indicativo, o distinta de la que consta para ese indicativo (del log, de la call history, de un spot del cluster o del país).

Al primer Intro aparece el aviso (en amarillo, con «Invio di nuovo per registrare» (Intro otra vez para registrar)); al segundo Intro el QSO se registra.

**Concursos VHF: localizador por confirmar.** En los concursos con intercambio de localizador (de 50 MHz para arriba), si el localizador recibido no coincide con el del QSO anterior con la misma estación en este log, de la call history o de las bases de datos (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), antes de registrar aparece una pequeña pregunta, por ejemplo «JN61FW atteso (call history): registro JN61FX?» (se esperaba JN61FW (call history): ¿registro JN61FX?). **Intro** = Sí, el QSO se registra con el localizador escrito; **Esc** = No, se vuelve al campo del localizador para corregirlo. Si la estación se conoce en varios cuadrados y el localizador escrito es uno de ellos, no pregunta nada. Las distancias inusuales no se señalan durante el tráfico, solo en la verificación del reglamento.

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

**Estaciones /MM en el CQ WW (CW, SSB y RTTY).** Las marítimas móviles no tienen país: valen solo como multiplicador de zona, nunca como país, sin avisos. La zona es la que recibes (no se propone la del indicativo de casa y no se compara con cty.dat); los puntos se cuentan por el continente de esa zona (I2XYZ/MM en zona 15 vale 1 punto para un italiano, no cero como el mismo país). Las zonas a caballo entre dos continentes (20, 28, 40) y una /MM sin zona valen como otro continente. En el WPX /MM no cambia el prefijo. El número de serie enviado es el más alto ya enviado + 1, por lo que tras un borrado no se repite. Único o desde 001 en cada banda lo decide el reglamento del concurso (IARU R1 VHF/UHF/µW y casi todos los concursos VHF por km: por banda; Field Day di Ferragosto: único): la elección se ve en **Impostazioni › Dati e categoria di questo contest** (Configuración › Datos y categoría de este concurso), fila «Progressivo» (Número de serie).

### Corregir el log

| Acción | Cómo |
|---|---|
| Modificar un QSO | doble clic en la fila, o **Modifica › Modifica QSO selezionato (o l'ultimo)** (Editar › Modificar QSO seleccionado (o el último)) |
| Borrar un QSO | Supr en la fila, o **Modifica › Cancella QSO selezionato** (Editar › Borrar QSO seleccionado) |
| Deshacer la última modificación | **Ctrl+Shift+Z**, o **Modifica › Annulla ultima modifica al log** (Editar › Deshacer última modificación del log) |
| Borrar la línea de entrada | **Alt+W** |

La ventana **Modifica QSO** (Modificar QSO):

| Casilla | Qué hace |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Hora UTC (aaaa-mm-dd hh:mm:ss)) | hora del QSO |
| Frequenza (kHz) (Frecuencia (kHz)) | la banda se recalcula a partir de la frecuencia |
| Modo | modo del QSO |
| Nominativo (Indicativo) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Recibido: RST, Recibido: Locator, …) | una casilla por cada elemento del intercambio del concurso (como los campos separados del ADIF: RST_RCVD, SRX, GRIDSQUARE…); si el QSO tiene valores de más aparece **Ricevuto: altro** (Recibido: otro) |
| RST inviato (RST enviado) | si lo cambias y no tocas el intercambio enviado, también el intercambio se actualiza (RST_SENT en el ADIF) |
| Progressivo inviato (Número de serie enviado) | si cambias el número y no tocas el intercambio enviado, también el intercambio se actualiza |
| Scambio inviato (Intercambio enviado) | tal como aparece en el Cabrillo (p. ej. 599 015) |

Se modifica una copia: el QSO del log cambia solo con OK. Deshacer vale para las inserciones, modificaciones y borrados hechos desde que se abrió el log. **Non contare (X-QSO)** (No contar): la casilla de la ventana de edición (botón derecho en la fila), o la opción del menú Modifica, mantiene el QSO en el log con 0 puntos y sin multiplicadores; la fila muestra «(non conta)» y en el Cabrillo sale como `X-QSO:`, así el corresponsal no figura como «no está en el log». La estación se puede volver a trabajar. Las líneas `X-QSO:` de un Cabrillo importado tampoco cuentan. En los archivos EDI, que no tienen X-QSO, el QSO sale con 0 puntos.

### Horas de actividad y pausas (Ctrl+O)

Muchos reglamentos limitan las horas de actividad del operador único: CQ WPX 36 horas de 48, WAE 36 de 48, ARRL 10 m 36 de 48, Sweepstakes 24 de 30 (todas las estaciones), ARRL RTTY Roundup 24 de 30 con dos pausas como máximo, NAQP 10 de 12, IOTA 12 de 24 en la categoría de 12 horas, CQ WW y WPX «Classic» 24 de 48, VHF «6 horas» en dos periodos como máximo. CQ WW, ARRL DX e IARU HF no tienen límites. **Visualizza › Ore di attività e pause** (Ver › Horas de actividad y pausas) (Ctrl+O) muestra, para la categoría elegida en *Dati e categoria di questo contest* (Datos y categoría de este concurso):

- las reglas: horas máximas, pausa mínima, número máximo de pausas o de periodos, regla de los 10 minutos y cambios de banda por hora en multi, con la fuente del reglamento (los límites aún no confirmados se marcan como provisionales);
- en grande las horas usadas, las que quedan (verde, naranja por debajo de 30 minutos, rojo cuando se han acabado), la pausa en curso y cuánta pausa debes hacer todavía para llegar al final;
- la línea de tiempo del concurso: actividad en azul, pausas válidas en verde, huecos demasiado cortos (que cuentan como actividad) en naranja, pausas declaradas encima de la barra, «ahora» en rojo;
- la lista de los tramos sin QSO, con los que valen como pausa y los que no;
- los consejos: a qué hora se acaban las horas si operas sin parar, cuántas pausas quedan, las horas del día con menos QSO hasta ahora (las mejores para parar).

**Cómo se cuentan.** Como hacen los log checkers, cada minuto con al menos un QSO (o un QTC en el WAE) es actividad; una serie de minutos sin QSO es una pausa válida solo si llega a la duración mínima, si no cuenta como actividad. Entre dos QSO deja por tanto un minuto más que el mínimo: para una pausa de 60 minutos, tras un QSO a las 12:00 el siguiente a las 13:01 o después (12:00 → 13:00 deja solo 59 minutos libres). El tiempo antes del primer QSO y después del último es pausa; en el Stew Perry también esos minutos cuentan como actividad si el hueco es más corto de 30 minutos. En el ARRL RTTY Roundup solo valen las dos pausas más largas. Si superas el límite, el programa dice desde qué hora y cuántos QSO corren el riesgo de no contar (muchos reglamentos cuentan solo las primeras horas). Es solo un aviso: puedes seguir registrando y los QSO de más quedan en el log y en la puntuación (también en el Sweepstakes, 24 horas de 30): decide el log checker.

**Puntuación Classic.** Si en la categoría está el overlay CLASSIC (CQ WW, CQ WPX), bajo la puntuación aparece «Classic (prime 24 h di attività)» (Classic (primeras 24 h de actividad)) con la puntuación de solo las primeras 24 horas de actividad, contadas como arriba con pausas de al menos 60 minutos: el reglamento dice que, si el log tiene más, cuentan solo las primeras 24. Si las has superado, la fila dice desde qué hora los QSO no cuentan para el Classic; la puntuación normal sigue siendo la de todo el log. La misma fila está en el resumen y en la verificación del reglamento.

**FT4 Field Day, categorías de 12 horas.** En «Tiempo» elige 12-HOURS: el programa cuenta por sí solo las 12 horas de reloj UTC con más puntos, aunque no sean seguidas; junto a la puntuación lees por ejemplo «(12/20 h)».

**Pausas declaradas.** «Inizio pausa» (Inicio de pausa) y «Fine pausa» (Fin de pausa) marcan la pausa que estás haciendo; «Aggiungi pausa…» (Añadir pausa…) escribe una a mano (`gg/mm hh:mm - gg/mm hh:mm`, o solo `hh:mm - hh:mm`, con una nota después del punto y coma). El programa dice si es válida, si es demasiado corta o si dentro hay un QSO. Cuentan siempre los minutos sin QSO del log: declarar la pausa sirve para seguirla. El inicio del concurso se obtiene del reglamento y del primer QSO; con «Cambia inizio…» (Cambiar inicio…) lo eliges tú. **QSO de prueba.** A la hora de inicio, si en el log hay pocos QSO (30 como máximo) hechos en las tres horas anteriores, el programa pregunta si los archiva y empieza de nuevo desde 001; una copia completa del log queda en la carpeta de los logs, en un archivo `.prova-….yalog`. La ventana no toma el foco, así que puedes seguir escribiendo. Si el reglamento no indica la hora, la pregunta aparece solo después de elegirla con «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** El reglamento permite como máximo 10 minutos desde el primer QSO en 160, luego 10 de pausa; un QSO en otra banda cierra la sesión. Junto al reloj está la cuenta atrás («160 m: hasta las 18:42» o «160 m: pausa hasta las 18:53»), con un aviso 2 minutos antes del final. Un QSO durante la pausa se puede registrar, pero el programa avisa. El número MDXC recibido se escribe en el tercer campo: vale 10 puntos (20 para IQ e IY).

Cuando quedan 30 y 10 minutos de actividad, y cuando se acaban, aparece un aviso en la barra inferior (se desactiva en la misma ventana).

**Reloj.** Al arrancar el programa pide la hora a un servidor NTP (pool.ntp.org, después time.google.com) y avisa si el reloj del PC se equivoca en más de 2 segundos, diciendo en cuánto: hay que corregirlo en Windows antes del concurso, porque las horas de los QSO vienen del PC. La hora del PC no se cambia. El control se desactiva, o se repite enseguida, en la ventana de las horas de actividad; si no hay red o el puerto UDP 123 está cerrado, no pasa nada.

### Verificación del reglamento y QSO por revisar

**File › Verifica del regolamento** (Archivo › Verificación del reglamento) controla el log antes del envío: categoría, potencia enviada en el intercambio por encima del máximo de la categoría (ARRL DX desde fuera de W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Potencia enviada 1000 W, categoría LOW (máx. 100 W))), QSO no admitidos o fuera de segmento, horas de actividad y pausas, puntuación Classic si se ha declarado, regla de los 10 minutos y cambios de banda en los multi, números de serie que no crecen, dónde y cuándo enviar el log. Debajo está la lista de los **QSO da rivedere** (QSO por revisar), uno por fila con el motivo:

- indicativo que no está en MASTER.SCP (para /P, /MM y similares vale también el indicativo de casa): «unico, non in MASTER.SCP» (único, no está en MASTER.SCP) si lo has trabajado una sola vez, si no cuántas veces;
- sin MASTER.SCP cargado, todos los indicativos únicos;
- zona CQ o ITU distinta de la esperada: de la call history, o de cty.dat en los países con una sola zona (para EE. UU., Canadá, Rusia asiática, Australia, Brasil y los otros países con varias zonas solo de la call history). Las /MM del CQ WW no se comparan.
- concursos VHF: distancia por encima del máximo plausible para la banda y el modo, «spesso un locatore copiato male» (a menudo un localizador mal copiado). Máximos en fonía y CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 y 9 cm 1000, 6 y 3 cm 900, 24 GHz 600, ondas milimétricas 400–200; con FT8/FT4 y meteor scatter (MSK144, JT6M, FSK441) algo más (2 m: 2500 y 2400 km). Los 6 m (Es, F2) no se controlan.
- ARRL 160 m: sección ARRL/RAC que no coincide con el área del indicativo (p. ej. W1ABC que pasa STX; KH6 = PAC, KL7 = AK, KP4 = PR o VI, VE3 = ONE/ONN/ONS/GH). Durante el QSO el mismo aviso aparece bajo los campos («— accettata come scritta» (aceptada tal como está escrita)) y el QSO se registra tal cual: en EE. UU. se puede operar fuera de la propia área, el portátil «W1ABC/5» vale por el área 5.
- valor aceptado fuera de la lista (p. ej. «sezione QQQ non in elenco» (sección QQQ no está en la lista) en los concursos UBA, o un powiat del SP DX RTTY que no está en la lista oficial).
- zona, provincia, sección, isla o localizador distintos de los que la misma estación ha pasado en los otros QSO: «Zona 04, en los otros QSO 05»;
- indicativo trabajado una sola vez y casi igual a otro comunicado varias veces: «parecido a K5ZD, comunicado 3 veces».

**ARRL 10 m, intercambio mixto.** W/VE y XE (también KH6 y KL7) pasan estado o provincia, los DX un número de serie. Si un DX pasa una sigla o un W/VE/XE pasa un número, el QSO se registra como está escrito, con un aviso bajo los campos («… — accettato come scritto» (… — aceptado tal como está escrito)) que no bloquea; la verificación del reglamento dice cuántos hay. El QSO vale sus puntos; un número en lugar del estado no da multiplicador, mientras que para un DX el multiplicador sale igualmente del indicativo.

**Doble clic** en una fila abre **Modifica QSO** (Modificar QSO); tras OK la lista se actualiza. Los indicativos correctos quedan como están: la lista sirve para revisarlos, no quita nada.

En el WAE sigue la lista de los **QTC da rivedere** (QTC por revisar), una fila por serie: hora fuera del periodo del concurso; indicativo de una fila recibida que no está en MASTER.SCP (si está cargado); serie incompleta (menos filas de las declaradas en «n/m») o fila sin hora, indicativo o número; numeración de las propias series saltada, repetida o hacia atrás, y serie de la misma estación recibida dos veces; más de 10 QTC con la misma estación; QSO comunicado a la propia estación; QTC en la dirección no admitida (EU-EU, o DX-DX en CW/SSB).

## 6. Macros F1–F12

Las teclas F1–F12 (o los botones a la derecha de la línea de entrada) envían la macro del modo actual: CW, RTTY (también PSK y los demás modos digitales) o el mensaje de voz en SSB, FM y AM. En el botón aparece la etiqueta de la macro.

**Botón derecho sobre un botón**: se abre **Macro e messaggi vocali** (Macros y mensajes de voz) justo en el campo de esa tecla y ese modo.

### Macros por defecto

| Tecla | CW | RTTY | SSB (etiqueta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Intercambio) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mi indicativo) |
| F5 | `!` | `!` | Suo call (Su indicativo) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Variables

| Variable | Se convierte en |
|---|---|
| `*` o `{MYCALL}` | tu indicativo |
| `!` o `{CALL}` | el indicativo del campo |
| `#` o `{NR}` | el número de serie que se envía (3 cifras) |
| `{EXCH}` | el intercambio que se envía según el concurso |
| `{LOC}` | tu localizador |
| `{WIPE}` | no transmite: borra la línea de entrada |
| `{SPOT}` | no transmite: envía al cluster el spot del indicativo del campo en la frecuencia actual |
| `{LOG}` | registra el QSO después del mensaje, en CW, RTTY y fonía. Con el intercambio incompleto no transmite y avisa; con el campo del indicativo vacío solo envía el mensaje |
| `<` y `>` (solo CW) | velocidad +2 o −2 WPM desde ese punto; al final del mensaje vuelve a la anterior |
| `{CR}` (solo RTTY) | salto de línea en ese punto |

En CW 599 se convierte siempre en 5NN; en el número de serie los ceros y los nueves se abrevian según **Numeri tagliati in CW** (Números abreviados en CW) (capítulo 15). Las zonas y los demás campos quedan siempre en cifras: en el CQ WW se envía «5NN 15», incluso cuando el número de serie del QSO es el mismo número que la zona. En el ARRL DX desde fuera de W/VE la potencia se envía exactamente como la escribes en *Potenza (W)* (Potencia (W)) de los datos de la estación («5NN 100», «5NN 1000»): nada de 1K o KW automáticos ni números abreviados; si prefieres «KW» o «1TT» escríbelos en las macros.

Las macros de serie no tienen `{LOG}`: para usarlo escríbelo al final del mensaje de saludo, por ejemplo F3 = `TU * {LOG}`. Con ESM encendido el QSO se registra igualmente una sola vez.

### Salto de línea automático en RTTY

En la sección RTTY de la ventana de macros está **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Salto de línea automático — Salto de línea antes y después de cada macro RTTY (recomendado)), activada por defecto. Cada macro empieza en una línea nueva y termina con un salto de línea, como en MMTTY y en los programas de concurso: quien recibe ve cada pasada en su propia línea. Desactivada, se transmite solo el texto seguido de un espacio.

### Importar las macros de N1MM

**File › Importa › Macro N1MM (.mc)…** (Archivo › Importar › Macros N1MM (.mc)…) lee uno o varios archivos `.mc`. Se usan las teclas F1–F12 de la primera sección (RUN); las macros S&P que siguen no se leen. El grupo se deduce así: archivos con WAV o con «SSB» en el nombre → mensajes de voz; «Digi» o «RTTY» en el nombre, o `{TX}` en el texto → RTTY; en otro caso CW. Las variables de N1MM se convierten (`{SENTRST}` → 599, `#` → `{NR}`); las que YA-CONTEST no conoce se eliminan.

## 7. CW

### Transmisión

El manipulador se elige en **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Configuración › Radio, manipulador y audio › Manipulación CW):

| Opción | Cómo transmite |
|---|---|
| none | ningún manipulador |
| winkeyer | WinKeyer en el puerto elegido; velocidad, peso y tiempos del PTT vienen de YA-CONTEST |
| dtr / rts | línea DTR o RTS de un puerto serie (también el mismo del CAT, con el puente interno) |
| audio | tono CW hacia la entrada de audio de la radio, que se queda en USB/AM/FM |
| cat | el CW lo genera la radio vía CAT, si Hamlib lo permite |

Con DTR/RTS, si el PTT usa la misma línea que el manipulador, no se usa un PTT separado.

**Velocidad.** RePág / AvPág: ±2 WPM, en seguida también en el manipulador (de 10 a 60 WPM). La velocidad queda guardada. En las macros `<` y `>` la cambian durante un tramo.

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

**Skimmer de audio (banda de paso del receptor).** Con la casilla activada (de serie), el mismo audio de la radio va también a un skimmer que decodifica **a la vez todas las CW dentro del filtro** (de 200 a 3200 Hz de tono, hasta 8 señales, las más fuertes primero, separadas incluso solo 70 Hz), no solo la que está en el pitch. Los indicativos que llaman **CQ o TEST** (p. ej. «CQ IZ0JNY», «TEST IZ0JNY») o que se repiten van al bandmap como spots **SKM** (rombo azul claro, «SKM nn wpm»), en la frecuencia real: dial + (tono − pitch), invertido en CW-R. Para ver más conviene el filtro ancho (2,4–3 kHz): el filtro dedicado por defecto en CW es de 600 Hz, se ensancha con Ctrl+Shift+F o en la configuración (capítulo 10); mientras se transmite el skimmer no escucha y con cada QSY vuelve a empezar. La línea de estado del panel dice cuántos canales están abiertos y cuántos spots ha dado. Aguanta bien las señales limpias desde unos 5 dB sobre el ruido en 500 Hz (unos 10 dB en su canal de 31 Hz), incluso a 38 WPM; con QRM, QSB fuerte o manipulación manual irregular puede perder o equivocar caracteres, por eso solo vale lo que se repite o sigue a CQ/TEST.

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

**Ritardo PTT → RTTY** (Retardo PTT → RTTY) (por defecto 150 ms): antes del primer carácter. En AFSK se transmite el tono de mark, en FSK el PTT queda activado en mark; quien recibe se engancha y no pierde las primeras letras.

El texto transmitido aparece en rojo en el panel **Testo ricevuto** (Texto recibido), en una línea nueva, **según sale**: en FSK carácter a carácter tal como lo envía el manipulador, en AFSK siguiendo los tiempos de la transmisión (retardos del PTT, tono de mark, unos 165 ms por carácter a 45,45 baudios). Con **Esc** el eco se detiene donde se ha detenido la transmisión. En el archivo `decodifica_AAAAMMGG.txt` se marca `[TX]`.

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

**Ancho.** Con tarjeta de sonido o audio LAN la ventana es de **600 Hz alrededor del par** (rueda: 600, 500, 350 Hz): la radio ya ha filtrado, los filtros RTTY son estrechos. Toda la banda 0–3000 Hz será útil con un SDR, que hoy todavía no es una fuente de recepción.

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

**Indicativos en espera.** Mientras trabajas una estación, **Ctrl + clic** en otro indicativo lo pone en espera, en una línea encima del texto libre, con los colores del band map. En RUN, registrado el QSO, el siguiente pasa solo al campo; con Intro (ESM) sale un único mensaje en lugar de F3: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Clic en un indicativo en espera: al campo ahora; botón derecho: se quita. Las estaciones ya trabajadas no entran; al cambiar de modo, o de frecuencia más de 1 kHz, la línea se vacía.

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

Los archivos WAV están en una carpeta junto al log, unos 0,4 MB por QSO. Por encima del espacio máximo (de serie 2 GB por log) se borran los más antiguos. Para volver a escuchar: botón derecho en el QSO del log, **▶ Volver a escuchar este QSO**. La reproducción va a los auriculares del PC, nunca a la radio, y se detiene si transmites.

### Reducción de ruido en recepción (RNNoise)

> **IMPORTANTE — se escucha desde el PC, no desde la radio.** El audio limpio sale **solo por los auriculares o los altavoces conectados al PC** (la salida elegida en **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Configuración › Radio, manipulador y audio › Audio › Salida de escucha)). El altavoz y la toma de auriculares **de la radio** siguen dando el audio original, con todo el ruido: el programa no puede cambiarlo. Baja el volumen de la radio (o pasa los auriculares al PC), si no oirás los dos audios juntos, desfasados unas decenas de milisegundos. La primera vez que se activa, el programa lo recuerda con un aviso.

En SSB, AM y FM el programa puede limpiar el audio de recepción con **RNNoise**, una pequeña red neuronal para quitar el ruido de la voz (Xiph.Org, licencia BSD). Es una función de prueba, **desactivada por defecto**.

El recorrido es: audio de la radio (la misma **Ingresso (dalla radio)** (Entrada (desde la radio)) de los decodificadores, o el audio de red de la radio con **Audio dalla rete** (Audio desde la red)) → 48 kHz → RNNoise en trozos de 10 ms → mezcla con el original → **Uscita per l'ascolto** (Salida de escucha) del PC.

| Casilla (Impostazioni › Radio, keyer e audio › Audio) | Por defecto | Qué hace |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Reducción de ruido en SSB (red neuronal RNNoise)) | desactivada | activa la escucha limpia en los auriculares del PC |
| Uscita per l'ascolto (cuffie del PC) (Salida de escucha (auriculares del PC)) | predeterminada | la tarjeta o los auriculares del PC; **no** la tarjeta de sonido conectada a la radio (esa sirve para transmitir) |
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
| Salva (Guardar) | pone los QTC en el log |

En **CW** y **SSB** escribe la línea dictada y pulsa **Intro** en el número: sale el roger (en CW solo la `R`) y el cursor pasa a la línea siguiente. En SSB el roger se dice de viva voz, o lo dice un archivo WAV elegido con el botón derecho sobre el botón. En **RTTY** las líneas se rellenan solas a partir del texto recibido (véase el capítulo RTTY).

**Transmitir.** Al abrir, las líneas ya están preparadas, con los QSO más antiguos aún no pasados: como máximo 10 por estación, nunca los QSO de la propia estación.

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

**Guardar.** Solo con «Salva» los QTC entran en el log y la puntuación sube: 1 punto por QTC, para los dos. Antes se comprueban indicativo, serie, horas, números, duplicados y límite de 10 por estación. Si hay menos líneas de las anunciadas, el programa avisa; pulsa «Salva» otra vez para quedarte con las copiadas. En el Cabrillo salen como líneas `QTC:`.

Los textos de roger, AGN, listo y cierre se cambian con el botón derecho sobre su botón.

**QTC en el log.** Cada QTC tiene su propia fila en el log, en orden cronológico y de otro color: en la columna Modo aparece «RQTC» (recibido) o «SQTC» (enviado), como en N1MM, en Nominativo (Indicativo) la estación con la que lo has intercambiado, en las columnas del intercambio la serie, la hora, el indicativo y el número, y al final «QTC ricevuto» (QTC recibido) o «QTC mandato» (QTC enviado). Doble clic o botón derecho para corregirlo, Supr para borrarlo; Ctrl+Shift+Z deshace.

**Ventana QTC (Alt+Q).** Abre una ventana aparte para el indicativo del campo o, si está vacío, para el último QSO. Como europeo se abre en **Ricezione** (Recepción): la serie ya tiene el número de filas posibles (p. ej. «/10», o «/3» si ya has recibido 7) y el cursor en el número de la serie, que lo da quien la envía; las filas por encima del límite de 10 QTC por estación están desactivadas. En CW y SSB escribe las filas dictadas (Intro en el número = fila siguiente); en RTTY haz clic en las filas del texto recibido o pégalas en el campo «Riga» (Fila). **Ctrl+Intro** registra la serie. Desde fuera de Europa (o cuando eliges «Invio» (Envío)) la ventana prepara la próxima serie a partir de la **cola** de QSO aún no pasados: como máximo 10, nunca los QSO de la propia estación, dentro de los QTC que quedan con ella, con el número de serie que sigue al último enviado; **Trasmetti serie** (Transmitir serie) la envía (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marcar como pasados) la registra y prepara la siguiente.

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

Si la radio no responde, el programa lo vuelve a intentar solo. La frecuencia leída va a la franja; el modo de la radio cambia el modo del programa (en un concurso solo FT8/FT4, o con WSJT-X activo, DATA/USB cuenta como FT8/FT4). El programa recuerda la última frecuencia en cada banda y modo.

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
- La **clave del emparejamiento** está en la configuración de YA-CONTEST (impostazioni.json) como las contraseñas de las radios y de los servicios: no des ese archivo a otros. Para quitar el acceso: en el servidor «togli l'accesso» (quitar el acceso) a ese cliente, en YA-CONTEST «Dimentica» (Olvidar).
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

**Skimmer CW.** En HF y en VHF, en los concursos que tienen CW y con cualquiera de las cuatro fuentes I/Q, mientras el SDR recibe (panadapter abierto o recepción CW desde el SDR), YA-CONTEST decodifica por sí solo el CW de toda la banda recibida: encuentra las portadoras estrechas por encima del ruido (las más fuertes primero, hasta 24 a la vez por defecto), decodifica cada una con el decodificador clásico y obtiene los indicativos. **No hace falta que llame CQ:** también se señalan los indicativos leídos dentro de un contacto, aunque con la antena girada hacia otro lado oigas a uno solo de los dos. Así puedes girar la antena e intentar trabajar a uno. Quien llama tiene el rombo **lleno** y la palabra «CQ»; quien está en contacto tiene el rombo **vacío** e «in QSO» (en QSO) (no siempre se sabe cuál de los dos está transmitiendo: «IK1ABC 599012» lo dice el corresponsal de IK1ABC). Cada indicativo se **verifica**: si es conocido (MASTER.SCP, archivos de locators, log, band map, chat ON4KST) entra enseguida; si es desconocido, solo entra si se ha leído dos veces o si llama CQ, y lleva el «?» hasta que se le vuelve a oír pasado más de un minuto. Las copias erróneas de una estación ya verificada en la misma frecuencia se descartan. El locator transmitido justo después va al lado (SKM JN45). Los spots del skimmer tienen un **rombo azul claro** (lleno o vacío) delante del indicativo y «SKM» con la velocidad a la derecha; en el panadapter la etiqueta tiene un recuadro discontinuo y en la columna lateral la sigla SKM. La frecuencia es la real de la portadora (con los transverters). Los indicativos que terminan en **/B** son **balizas**, y también lo son todas las decodificaciones en los segmentos de las balizas (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): en **ámbar**, en cursiva, con la palabra «beacon»; no son ni nuevos ni multiplicadores, Ctrl+Arriba/Abajo los salta y el clic solo lleva la radio a escucharlos, sin indicativo en el campo. Si está apagado, **se enciende solo** cuando en el espectro se ven señales CW (**Skimmer CW automático** en los ajustes); si lo apagas a mano, sigue apagado hasta el próximo arranque. La casilla **Skimmer CW** de la barra del panadapter lo activa o lo desactiva (al lado: canales abiertos e indicativos encontrados); en **Impostazioni › Radio, keyer e audio… › Panadapter** (Configuración › Radio, manipulador y audio… › Panadapter) también están el número de **canales** y la **SNR mínima** (10 dB por defecto, medida en el canal de unos 100 Hz). La decodificación aguanta bien las señales desde unos 6 dB sobre el ruido en 500 Hz; por debajo, o con QSB fuerte y manipulación manual irregular, puede perder caracteres o equivocarse: un indicativo con «?» en la band map quizá esté mal (no está en el MASTER.SCP pero uno parecido sí).

**Voces en SSB.** Con el panadapter abierto, en los concursos que tienen SSB, el programa reconoce por el espectro dónde alguien está hablando, sin escuchar la voz, y pone **SSB?** en el band map en esa frecuencia. Si la ocupación llega a 1500 Hz, la frecuencia se asigna a la SSB: la marca pasa a **SSB**, con la anchura al lado, y en el espectro se ve el tramo ocupado. Un clic (o Ctrl+Arriba/Abajo) lleva la radio allí, sin escribir nada en el campo. La marca no dice quién es: aparece también en la frecuencia de una estación ya trabajada, porque puede ser otra. Desaparece 20 segundos después de la última voz y vuelve si alguien habla de nuevo. Se desactiva en **Filtros › Señalar las voces vistas en el panadapter (SSB?)**; los segundos se cambian en **Configuración › Red… › Band map**. Hacen falta señales de unos 6–10 dB sobre el ruido y un espectro de al menos 12 kHz de ancho; la frecuencia es correcta con un margen de unos 100–200 Hz. Funciona también desde el panadapter del módulo VHF.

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

El IC-7610 tiene detrás una toma **USB 3** que envía el I/Q del receptor: 1,92 millones de muestras por segundo, es decir unos **±960 kHz** alrededor de la frecuencia de la radio. YA-CONTEST puede usarla en lugar de un SDRplay como fuente del **panadapter** y de los **skimmers CW y RTTY**: mismo espectro, cascada, etiquetas de los spots, clic = QSY, botón derecho = split, zoom. En HF se ve casi una banda entera; en VHF, con la radio en la FI de un transverter, la escala muestra las frecuencias reales (144 MHz, no 28 MHz) gracias al transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Configuración › Radio, manipulador y audio… › Transverter › En la radio)). Los skimmers con el IC-7610 trabajan en unos ±200 kHz alrededor de la frecuencia de la radio (su I/Q se reduce a 480 kS/s para no cargar el PC). El canal CW en diversity sigue siendo solo del SDRplay.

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

- **Sulla radio** (En la radio): la radio trabaja en la frecuencia intermedia (p. ej. 28 MHz) y el transverter lleva a la banda (p. ej. 144 MHz con oscilador a 116 MHz). El programa muestra, registra y envía al cluster la frecuencia real; cuando cambias de frecuencia (bandmap, campo del indicativo, macros) a la radio le llega la frecuencia intermedia correcta.
- **SDR sulla IF della radio** (SDR en la FI de la radio) (activado por defecto): el SDR conectado a la frecuencia intermedia del transverter de la radio hace la misma resta, RF − oscilador: con 144,350 MHz y oscilador de 116 MHz el SDR va a 28,350 MHz, no a 144,350.
- **Sull'SDR** (En el SDR): un SDR que recibe detrás de su propio transverter (tiene prioridad sobre la casilla anterior).
- **Oscillatore sopra** (Oscilador por encima): para los transverters en los que la frecuencia real es oscilador menos FI.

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

### TUNE

El botón **TUNE** transmite una portadora durante los segundos de **TUNE (secondi)** (TUNE (segundos)) (por defecto 5, de 1 a 60). Pulsa de nuevo TUNE, o Esc, para detenerla.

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

El estado aparece en la barra inferior: OPER/STBY/TX, banda, potencia, ROE, temperatura y una posible avería (con ⚠, en color de alarma). **Clic** en el estado: OPER/STBY. **Ctrl+clic**: reinicio de las alarmas. Con **Banda automatica** (Banda automática) el amplificador sigue la banda de la radio, nunca durante la transmisión.

> ⚠ Atención: Los protocolos de los amplificadores se han probado con simuladores construidos a partir de los documentos oficiales, no con un amplificador real. Detalles en `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bandas del amplificador

El amplificador trabaja solo en las bandas **admitidas**: las que cubre el modelo, menos las que excluyas tú en **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Configuración › Radio, manipulador y audio… › Amplificador › Bandas excluidas para el amplificador) (por ejemplo los 6 m sin antena, o los 60 m si no quieres el amplificador allí: en el Italab los 60 m pasan por el filtro de 40 y es decisión tuya).

| Modelo | Bandas cubiertas |
|---|---|
| ACOM serie S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, incluidos los 60 m |
| ACOM 2000A | 160–10 m, sin 60 ni 6 m |
| PowerGenius XL | 160–6 m, sin 60 m |

Cuando la radio va a una banda no admitida, según **Fuori dalle bande ammesse** (Fuera de las bandas admitidas):

- **STBY automatico** (STBY automático) (por defecto): el amplificador pasa a STBY y se transmite sin él; ningún comando de banda hacia esa banda. Antes de cada transmisión del programa (CW, RTTY, voz, teclado CW) el programa espera a que el amplificador confirme el STBY: si no lo confirma en un segundo, no transmite.
- **Blocca la trasmissione del programma** (Bloquear la transmisión del programa): nada de PTT hasta que vuelvas a una banda admitida.
- **Solo avviso** (Solo aviso).

Con **Rimetti OPER** (Volver a OPER) el amplificador vuelve solo a OPER al regresar a una banda admitida, pero solo si el STBY lo había puesto el programa, sin alarmas y después de que el amplificador haya confirmado la banda correcta. Nunca comandos de banda, STBY u OPER mientras se transmite.

Las bandas del concurso **nunca bloquean** el amplificador: fuera del concurso se trabaja también para diplomas, incluidas WARC y 60 m. Con **Avvisa quando la banda non è del contest aperto** (Avisar cuando la banda no es del concurso abierto) solo aparece un aviso.

> ⚠ Atención: El programa controla solo las transmisiones que pasan por él. El PTT de pedal, el VOX o un manipulador conectado a la radio, y los amplificadores que siguen a la radio por su cuenta (CAT, BCD, Flex), escapan al control: el programa solo puede poner el amplificador en STBY. Para un bloqueo seguro hace falta hardware (por ejemplo la línea INHIBIT del KPA500 y del KPA1500).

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

**Para cada rotor**: nombre, color (aguja y lóbulo en el mapa), **bandas servidas** (ninguna marcada = todas), anchura del lóbulo, antena bidireccional, corrección de la lectura, **desfase** para cuando se giran juntos (180 = antena montada al revés), elevación (si el rotor la tiene). La **rampa** hace que el rotor arranque y se pare suavemente: 50% de la velocidad, luego 75%, luego 100%, y lo contrario antes de llegar, con los segundos de cada tramo a elegir. Funciona con el Yaesu GS-232B y con rotctld (YA-ROT server): los demás controladores no tienen un comando de velocidad.

**Panel.** Una fila bajo la franja de la radio: a la izquierda el rotor controlado (**Todos** = los de la banda en uso), los grados para escribir a mano (con la elevación: `120/35`), **±°** (pasos de 1, 2, 5 y 10 grados en los dos sentidos: los clics seguidos se suman), **→ DX**, **LP** (camino largo), **⟲** y **⟳** (giro libre) y **STOP**; después un recuadro por rotor con la rosa de los vientos, la posición, el destino y, si hay más de uno, sus propios **→ DX** y **STOP**. Se apaga en la pestaña **Opciones**. Con el **giro libre** la antena gira en ese sentido hasta que pulses STOP, o hasta el fin de carrera o el borde de un sector prohibido; hace falta un rotor que indique su posición. De 50 MHz en adelante, junto a STOP, aparece el aviso cuando la estación escrita está fuera del haz, o la dirección aconsejada por el módulo VHF: **Girar** lleva la antena allí. Con **Viento fuerte** activado en las opciones (de serie está apagado) el programa lee el viento de Open-Meteo cada cuarto de hora y, por encima del umbral, propone poner la antena alineada con el viento; no la mueve solo.

| Tecla | Qué hace |
|---|---|
| Alt+L / Alt+Shift+L | gira los rotores de la banda hacia la estación del campo del indicativo / camino largo |
| Ctrl+Shift+B | **detiene todos los rotores** |

**Sectores prohibidos.** Se escriben en grados, en sentido horario y separados por «;»: `300-20; 90-110`. El rotor no va a ellos y, si se controla directamente, elige un camino que no los atraviesa; si no lo hay, no se mueve y el programa lo dice. Con YA-ROT, PstRotator, el formato N1MM y el servidor remoto solo se controla el destino, porque el camino lo deciden ellos.

**Seguridad.** Si el rotor tiene una orden pero la posición no cambia durante 10 segundos, o lleva girando más de 120 segundos, el programa lo detiene y avisa (**Rotor bloqueado** y **Giro más largo**, 0 = control apagado). Hace falta un rotor que indique su posición.

Si el rotor no arranca en absoluto, la orden puede haberse perdido: el programa la repite dos veces, con un aviso, antes de detenerlo. El tiempo total antes de la parada sigue siendo el mismo.

> ⚠ Importante: El STOP y los controles del programa no sustituyen los topes del rotor.

**Rotación automática** (pestaña **Opciones**): se elige por separado para HF, para 50 y 70 MHz y de 144 MHz en adelante, entre **nunca**, **solo si está fuera del haz** y **siempre**. En HF por defecto es **nunca**, y quien la tenía activada la encuentra de 50 MHz en adelante. Cuando el locator de la estación del campo del indicativo es conocido (escrito, de la call history o del chat KST), tras 1,2 segundos sin escribir el rotor gira hacia ella; no se mueve por diferencias por debajo de 3°. En los concursos vía Luna nunca gira solo: ahí está **Luna**, en el panel de los rotores. Con un clic la antena sigue a la Luna, en acimut y, si el rotor la tiene, en elevación, moviéndose cada 2° (el paso y la elevación mínima están en las opciones); si la Luna está baja, espera a que suba. STOP, o cualquier otra orden al rotor, apaga el seguimiento. El botón aparece en los concursos con EME o MOON en el nombre, como el ARRL EME.

**Recorrido y overlap.** El recorrido va por defecto de 0 a 360°. Algunos rotores giran más allá de la vuelta completa, hasta 450° (p. ej. Yaesu G-450/G-800/G-1000 con el GS-232, muchos SPID): con el **Fin del recorrido** por encima de 360 el programa toma el **camino más corto** desde la posición actual. Si la antena está a 400° (es decir, 40° en el overlap) y pides 30°, el rotor va a 390° en lugar de volver atrás 370°; de 350° hacia 10° pasa por el norte y se para en 370°. Vale para GS-232, SPID, EasyComm y Hamlib (comprueba que el modelo acepte más de 359°). **Tope al Sur** es para los rotores que atraviesan el norte. YA-ROT, PstRotator y el servidor remoto gestionan el recorrido por sí mismos.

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

En **Impostazioni › Rete…** (Configuración › Red…), sección **Cluster / RBN / skimmer**, elige un nodo de la lista: 58 nodos públicos con skimmer CW/RTTY (archivo `data/clusters.csv`), primero los servidores RBN, después los nodos italianos, los europeos y el resto del mundo. Junto al nombre está el tipo de skimmer. O bien elige una de tus dos **indirizzi tuoi** (direcciones propias) (host:puerto). Con **Connetti all'avvio** (Conectar al arrancar) el programa se conecta con tu indicativo; por defecto está desactivado.

| Actividad | Nodo recomendado |
|---|---|
| Concursos CW | un nodo cercano con skimmer CW |
| Concursos RTTY | `telnet.reversebeacon.net:7000`, o un cluster con RTTY habilitado (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

En un concurso el flujo RBN es de cientos de spots por minuto: mejor un nodo cercano con filtros del lado del servidor. Los comandos de los filtros están en `docs/CLUSTER.md`.

### El bandmap

El panel **Bandmap e cluster** (Bandmap y cluster) muestra los spots de la banda actual de los últimos 30 minutos (como máximo 200) en su frecuencia, sobre una regla vertical como en QARTest:

- **regla a la izquierda** con las frecuencias; **clic en la regla**: la radio va a esa frecuencia (la sugerencia bajo el ratón indica adónde);
- **línea naranja**: la frecuencia de la radio; el bandmap la sigue;
- **rueda**: desplaza la banda; **Ctrl + rueda** o los botones **+ / −** del título: zoom (la elección se conserva);
- las etiquetas cercanas no se superponen: bajan una línea, con un trazo que apunta a la frecuencia real;
- en todas las disposiciones automáticas el bandmap es la primera columna a la izquierda;
- **Ctrl+A**: muestra u oculta el bandmap (en la disposición grande la columna se cierra y el log se ensancha);
- en **Impostazioni › Rete…** (Configuración › Red…), sección **Band map**: el **orden** (frecuencias crecientes o decrecientes de arriba abajo) y los **espacios libres**: si la casilla está activada, las zonas de la banda alejadas de cualquier spot al menos 500 Hz (CW, RTTY, digitales) o 3,5 kHz (SSB, AM, FM) se colorean con el color elegido (por defecto verde transparente, #3338B000); los dos valores se cambian allí. Se calculan solo a partir de los spots recibidos: un espacio sin spots no está necesariamente libre en el aire;

- colores como en N1MM: en verde quien vale al menos dos multiplicadores distintos, en rojo quien vale uno, en azul claro los nuevos, en gris tachados los duplicados; en gris apagado (no tachadas) las estaciones que el reglamento no te deja trabajar (ARRL DX desde Italia: las que no son W/VE). Siguen visibles, cuentan como frecuencias ocupadas en los huecos libres para el CQ y Ctrl+Arriba/Abajo las salta; el estado se recalcula sobre el log con cada cambio, por banda y por modo; Los multiplicadores se destacan: indicativo sobre fondo verde o rojo sólido.
- **el comentario del spot cuenta**: el programa lee en él los valores del intercambio que necesita el concurso abierto y los usa para decir si el spot es un multiplicador. Reconoce las referencias IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), los locators («JN61FW»; con dos locators en la forma «IO91<ES>JN70» vale el segundo, el de la estación spotteada), las zonas CQ («Z14», «zone 14», «CQZ 14») e ITU («ITU 28»), los códigos de las listas del concurso (provincias, estados de EE. UU., provincias VE, secciones…) cuando en el comentario hay solo uno o está la palabra clave («PROV NA», «STATE IN», «DOK P03»). Las palabras comunes que parecen códigos (IN, OR, ME, NA, TO…) valen solo después de la palabra clave. Lo que ha dicho un spot sigue siendo conocido para la estación aunque llegue después un spot sin comentario (p. ej. del RBN); si el comentario no dice nada valen el log, la call history, el país (IOTA) y los locators conocidos;
- en los concursos IOTA junto al indicativo aparece la referencia leída; si el multiplicador ya está trabajado en el modo del spot pero falta en el otro modo en la misma banda aparece **→SSB** (o **→CW**), y a la llegada del spot un breve mensaje abajo («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Vale para todos los concursos cuyos multiplicadores cuentan por modo;
- los spots de bandas fuera del concurso no entran; los spots de modos fuera del concurso no se muestran (el modo es el declarado por el spot, si no se deduce de la frecuencia);
- **clic** en un spot: QSY, indicativo en el campo y paso a S&P, como en N1MM;
- **Ctrl+↑ / Ctrl+↓**: spot anterior o siguiente en la banda, saltando los duplicados y los spots ocultos por los filtros;
- **durante la transmisión** (mensaje CW, RTTY o de voz, teclado CW, PTT cerrado, o la radio que dice estar en TX) el clic en los spots y en la regla, Ctrl+↑/↓, el clic en las etiquetas y en el espectro del panadapter y los QSY pedidos por el módulo VHF **no mueven la radio**: aparece solo el aviso «In trasmissione: QSY bloccato» (En transmisión: QSY bloqueado). Así un clic despistado no cambia la frecuencia (ni la banda del amplificador o del decodificador de banda) mientras sale RF.

**Filtros.** El botón **Filtri** (Filtros) en el título del band map abre un menú; las elecciones se conservan de un arranque a otro y valen también para las etiquetas del panadapter (y del panadapter del módulo VHF) y para Ctrl+↑/↓:

- **Mostrar las trabajadas en su frecuencia**: las estaciones trabajadas en S&P se quedan en el band map donde las trabajaste, durante el tiempo elegido en **Conservar las trabajadas durante** (por defecto 1 hora). Si un spot del cluster las da en otro sitio, se mueven enseguida. Los QSO hechos en Run no se marcan: allí la frecuencia es la tuya;
- **Señalar las voces vistas en el panadapter (SSB?)**: ver el panadapter;
- **Descartar los spots FT8 y FT4**: activado por defecto, quita los spots que los skimmers FT8 de algunos clusters envían por decenas en la misma frecuencia. Se reconocen por el modo, el comentario o la frecuencia. No se aplica si estás trabajando en FT8 o FT4 o en un concurso solo digital;
- **Nascondi i doppi** (Ocultar duplicados);
- **Nascondi i già collegati (banda e modo)** (Ocultar ya trabajados (banda y modo)): también las estaciones que el reglamento permitiría volver a trabajar;
- **Solo moltiplicatori** (Solo multiplicadores);
- **Punti minimi** (Puntos mínimos): solo los spots que valdrían al menos esos puntos (las estaciones no trabajables desaparecen);
- las **fuentes**: spots del cluster, RBN y skimmers del cluster, skimmer de este PC, chat ON4KST (solo panadapter);
- **Mostra tutto** (Mostrar todo) quita los filtros.
- **Avisar cuando me spotean**: un aviso cuando tu indicativo aparece en el cluster mientras llamas CQ, y en particular si la frecuencia o el indicativo están mal. De serie está activado. Si el reglamento de tu categoría prohíbe el cluster, no lo uses.

Con un filtro activo el botón está en negrita y dice cuántos spots oculta, p. ej. «Filtri (12)». Las estaciones grises no trabajables siguen visibles hasta que un filtro las quita. Los spots ocultos **cuentan igualmente** como frecuencias ocupadas en los huecos libres para el CQ: un duplicado oculto no hace aparecer un hueco libre donde en el aire hay alguien.

Sin cluster el panel dice «Cluster non collegato: Impostazioni › Rete.» (Cluster no conectado: Configuración › Red.).

**Enviar un spot.** La macro `{SPOT}` (por defecto CW F10) envía `DX frequenza nominativo` (DX frecuencia indicativo) para el indicativo del campo.

### Aperturas de banda (según los spots)

**Ver › Aperturas de banda (según los spots)…** muestra, para cada banda HF y continente, cuántas estaciones distintas se han oído desde tu continente en los últimos 10 minutos y la evolución de las últimas 3 horas. Con al menos 5 estaciones la banda queda resaltada: está abierta. Un clic en la banda lleva allí la radio. Hace falta el cluster conectado, mejor si es con el RBN.

### Dónde me oyen (RBN)

**Ver › Dónde me oyen (RBN)…** muestra qué skimmers oyen tu CQ: para cada banda y continente cuántos hay en los últimos 15 minutos, la intensidad mediana y la evolución de las últimas 3 horas. Debajo está la lista de skimmers, del más fuerte al más débil. Sirve para elegir banda y antena, o para ver si conviene cambiar de frecuencia. Los skimmers solo oyen CW y RTTY, y hace falta un nodo del cluster que envíe los spots RBN.

## 12. Multioperador

Varias copias de YA-CONTEST en red comparten el log, con interlock de transmisión. Se configura en **Impostazioni › Rete…** (Configuración › Red…), sección **Multi-operatore (più PC in rete)** (Multioperador (varios PC en red)).

1. Todos los puestos abren el mismo concurso.
2. En un puesto: **Collega più postazioni** (Conectar varios puestos) activado, **Questa postazione** (Este puesto) = principale (principal).
3. En los demás: secondaria (secundario), con la **Indirizzo della principale** (Dirección del principal) (p. ej. 192.168.1.10).
4. **Nome della postazione** (Nombre del puesto) distinto en cada uno (p. ej. RUN1, MULT; vacío = nombre del PC).
5. Mismo **Porta TCP** (Puerto TCP) (por defecto 12070) y misma **Parola segreta** (Palabra secreta) en todos.
6. **Trasmettitore** (Transmisor): 1 (run) o 2 (mult / TX2).

Los QSO de cada puesto llegan al log de los demás; también las modificaciones y los borrados. Un log ya lleno empieza con la primera sincronización. El estado de la conexión y los mensajes de chat recibidos aparecen en la barra inferior. Junto al log está el archivo `.multiop.json` con el estado de la compartición. En los concursos con número de serie, el número **se reserva en la estación principal** cuando transmites el intercambio (en fonía, cuando pasas del indicativo al intercambio): es el que va al log y dos operadores nunca envían el mismo. Si el QSO no se completa, el número queda como un hueco en la serie. Si la principal no responde, un aviso dice que se usa el contador de ese PC.

### Reglas de transmisión

Con **Regole di trasmissione** (Reglas de transmisión) en «Automatica (dal contest e dalla categoria)» (Automática (según el concurso y la categoría)) las reglas proceden del reglamento del concurso abierto y de la categoría (capítulo 4):

| Categoría | Concurso | Reglas |
|---|---|---|
| single-op | todos | Multi-Single (10 minutos): una señal a la vez |
| MULTI-OP, LIMITED o UNLIMITED | todos | sin límites (multi-multi): una señal por banda |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two del concurso: dos señales en bandas distintas, 8 cambios de banda por hora de reloj y por transmisor |
| MULTI-OP, TWO | otros | Multi-Two genérico (8 cambios/hora por TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single con estación mult en otra banda solo para multiplicadores nuevos, regla de los 10 minutos |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | una señal a la vez, 10 minutos por banda, ninguna estación mult |
| MULTI-OP, ONE | WW Digi | una señal a la vez, como máximo 8 cambios de banda por hora |
| MULTI-OP, ONE | otros | Multi-Single (10 minutos) |

La ventana indica qué regla vale para el concurso abierto. Las demás opciones de la lista imponen un reglamento.

Antes de cada transmisión (macro, voz, TUNE, teclado CW) el puesto pide permiso; si las reglas no lo permiten, la transmisión no sale y la barra inferior dice por qué. El puesto TX2 transmite solo si el indicativo en curso es un nuevo multiplicador, cuando la regla lo exige.

> ⚠ Atención: Las reglas de ARRL DX, WAE, All Asian y WW Digi están marcadas en el código como pendientes de verificar con el reglamento vigente.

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

El **nominativo di stazione** (indicativo de estación) de una vía sustituye al tuyo en esa vía: sirve para un Award en HamAward, que quiere el indicativo de la estación especial. Por defecto hay dos vías: HamConnect/N1MM y el log de estación en el 2237 (desactivada).

> ⚠ Atención: No mandes una vía al mismo puerto en el que YA-CONTEST recibe de WSJT-X: dos programas en la misma máquina no pueden escuchar el mismo puerto (salvo con multicast). Los QSO de YA-CONTEST que vuelven se ignoran de todos modos.

**WSJT-X / JTDX / MSHV / NBMODES** (desactivado por defecto, puerto 2237): las decodificaciones aparecen en el Testo ricevuto (Texto recibido), los QSO registrados por WSJT-X entran solos en el log («Registrato da …» (Registrado por …)), con el localizador decodificado si el intercambio no lo contiene; el mismo QSO llegado dos veces se descarta. El modo sigue a WSJT-X. Si el puerto ya lo usa otro programa (JTAlert, GridTracker, otro logger) usa la **Indirizzo multicast** (Dirección multicast) 224.0.0.1, la misma en WSJT-X (Settings › Reporting › UDP Server): así reciben todos.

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

> ℹ Nota: Respecto a las versiones anteriores el envío ha pasado al formato documentado por contestonlinescore.com: XML en bruto con indicativo y contraseña. Antes se enviaba un campo de formulario sin autenticación. Si habías activado **Invia il punteggio** (Enviar la puntuación), la elección se mantiene y vale para todos los concursos. En el primer arranque un aviso recuerda introducir el indicativo y la contraseña COSB. Si no lo habías activado, sigue desactivado.

> ⚠ Atención: Algunos reglamentos limitan lo que una estación NON-ASSISTED puede mirar durante el concurso. ContestScope, por ejemplo, oculta los detalles por banda según la categoría declarada. Comprueba el reglamento del concurso.

### Copia de seguridad

**Cartella di copia (anche cloud)** (Carpeta de copia (también en la nube)): por ejemplo la carpeta de OneDrive o Dropbox. El log se copia cada 10 QSO y cada 10 minutos.

### Club Log

Con **Invia i QSO a Club Log** (Enviar los QSO a Club Log) cada QSO recién registrado va a clublog.org en el concurso **DXpedition**; con **Anche nei contest** (También en los concursos) en todos los concursos. Sin red los QSO quedan en cola y salen cuando vuelve. Hacen falta **E-mail**, **Password** (mejor la «Application Password» de Club Log), **Nominativo del log** (Indicativo del log) (vacío = el de la estación) y la **Chiave API** (Clave API), que Club Log facilita a petición a través de su helpdesk.

**File › Invia tutto il log a Club Log** (Archivo › Enviar todo el log a Club Log) envía todo el log en un archivo: para el primer envío o tras una larga ausencia de red.

### QRZ.com

**Cerca i nominativi su QRZ** (Buscar los indicativos en QRZ): tras una breve pausa al escribir, debajo del campo aparecen nombre, ciudad, localizador, QSL manager y LoTW. Datos completos con la suscripción XML de QRZ; sin ella, solo una parte. **Invia i QSO al logbook QRZ** (Enviar los QSO al logbook de QRZ) (DXpedition, o también en los concursos) con la **Chiave API del logbook** (Clave API del logbook), que se copia de la configuración del logbook en qrz.com.

> ℹ Nota: En los concursos que prohíben las bases de datos de indicativos (WRTC) el check partial usa solo los indicativos ya trabajados; N+1 y QRZ están desactivados.

**LoTW y QRZ al terminar el concurso.** **File › Invia i QSO a LoTW e QRZ…** (Archivo › Enviar los QSO a LoTW y QRZ…) envía a las dos plataformas los QSO del log abierto que aún no has enviado. Vale para cualquier concurso y para el log de estación. Marca adónde enviar y pulsa **Invia** (Enviar); debajo de cada opción aparece el resultado, y en el log queda marcado lo que ya se ha enviado.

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
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = día del primer QSO), Cabrillo 3 con el encabezado y la categoría del concurso, la puntuación declarada y los QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | un archivo por banda (REG1TEST), nunca bandas distintas en el mismo archivo: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, en la carpeta que elijas; el modo de cada QSO en SSB/CW se deduce de los dos reports (2 cifras = fonía, 3 cifras = CW): 1 SSB, 2 CW, 3 transmitido SSB y recibido CW, 4 transmitido CW y recibido SSB. Para un QSO mixto basta con corregir el report recibido |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Etiquetas QSL (CSV para imprimir)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Resumen de puntuación…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, puntos y multiplicadores por banda, duplicados, QTC, ODX, puntuación |

Particularidades del Cabrillo, según los reglamentos:

- LOCATION: estado o sección para EE. UU. y Canadá, «DX» para los demás; para ARI Sezioni y 40/80 el código ASC (o NM);
- RST en el intercambio solo si el concurso lo prevé;
- número de serie recibido con 3 cifras («7» → «007»);
- referencias IOTA en la forma con guion (EU-031) en los concursos con campo IOTA;
- columna del transmisor para WRTC y multi-two;
- CQ WW RTTY: «DX» para las estaciones fuera de EE. UU. y Canadá; IOTA: CATEGORY-DXPEDITION.

**Importar.** **File › Importa › Log Cabrillo o ADIF…** (Archivo › Importar › Log Cabrillo o ADIF…) añade los QSO al concurso abierto, saltando los ya presentes (mismo indicativo, banda, modo y hora). En los concursos WAE, del Cabrillo (también el de N1MM) entran además los **QTC**, recibidos y enviados, sin repetir los que ya están. **File › Importa › Definizione di contest N1MM (.udc)…** (Archivo › Importar › Definición de concurso N1MM (.udc)…) añade un concurso (guardado en `contest` en el perfil): comprueba puntos y multiplicadores, el UDC no los describe todos.

El envío del log al organizador se hace desde su web o por correo electrónico, con el archivo Cabrillo (o EDI) exportado.

### Preparar los logs EDI para el envío

**File › Prepara i log EDI per l'invio…** (Archivo › Preparar los logs EDI para el envío…) escribe enseguida un archivo EDI por cada banda trabajada en `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (con **Cambia cartella…** (Cambiar carpeta…) eliges otra), más el informe `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, y los comprueba como hacen los robots de corrección (robot IARU/ARI, VHFcc, informes UBN). Arriba el resumen por banda: QSO, duplicados, puntos, puntuación, ODX, sección y categoría. Debajo los avisos, banda por banda y primero los errores: locators que faltan, no válidos o de 4 caracteres; locator distinto del de las bases de datos (call history, MasterVHF, CALL3, vhf.csv: se ven los dos) o del dado por la misma estación en otra banda; locator igual al tuyo; frecuencia fuera de la banda del archivo; duplicados no marcados; QSO fuera de las fechas o más largos que la duración del concurso; RST y números de serie que faltan, no numéricos, repetidos o con huecos; código de modo que no cuadra con los RST; indicativos no válidos; encabezado incompleto (PCall, PWWLo, PSect, PBand, RName, e-mail en RHBBS, operadores para el multioperador, TName); puntos, totales y ODX recalculados; distancias inusuales en microondas. En Europa el locator no se cambia durante el concurso: un QSO enviado con otro locator, o archivos de bandas distintas con PWWLo distintos, son errores. Un clic en un aviso selecciona el QSO en el log (doble clic en el log para corregirlo); luego **Ricontrolla e riscrivi** (Volver a comprobar y reescribir). Si no se ha elegido la sección del reglamento, la ventana lo dice y **Dati e categoria…** (Datos y categoría…) permite elegirla. **Apri cartella** (Abrir carpeta) muestra los archivos listos para subir a la web del concurso.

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

**Trasmissione** (Transmisión)

| Casilla | Por defecto | Qué hace |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Retardo PTT → CW (ms)) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (Retardo PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (Cola del PTT (ms)) | 30 | 0–2000 |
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

**Audio**: **Ingresso (dalla radio)** (Entrada (desde la radio)) y **Uscita (verso la radio)** (Salida (hacia la radio)), por defecto las tarjetas predeterminadas. Luego la **riduzione del rumore in SSB** (reducción de ruido en SSB) (RNNoise, desactivada por defecto), la **Uscita per l'ascolto** (Salida de escucha) (los auriculares o altavoces **del PC**: el audio limpio se oye solo ahí, no desde la radio), la **Miscela** (Mezcla) (70 %) y la **Riserva audio** (Reserva de audio) (30 ms): capítulo 9.

**Schermo** (Pantalla): **Disegno software** (Dibujo por software) para ventana negra, parpadeo o bloqueos con controladores de vídeo antiguos; se aplica a partir del siguiente arranque.

**Amplificatore** (Amplificador): Modello (Modelo), Porta COM dell'ampli (Puerto COM del amplificador), Velocità (Velocidad) (0 = estándar del modelo), Indirizzo IP (Dirección IP) (amplificador en red; vacío = puerto COM), Porta di rete (Puerto de red) (0 = estándar), Banda automatica (Banda automática) (activada por defecto).

**SO2R (dispositivo OTRSP)**: Dispositivo (por defecto ninguno), Porta COM del dispositivo (Puerto COM del dispositivo), Velocità (Velocidad) (9600), Cuffie (Auriculares, por defecto solo la radio con el foco), Banda al dispositivo (apagada) y el botón **Prova manuale…** (Prueba manual…). Detalles en el capítulo 10, «SO2R: dispositivo OTRSP».

**Rotores de antena**: ventana aparte (**Configuración › Rotores de antena…**), con la pestaña Opciones y cuatro pestañas Rotor (capítulo 10).

### Rete (Red)

| Sección | Casillas |
|---|---|
| Cluster / RBN / skimmer | Cluster (lista o dirección propia), Indirizzo tuo n. 1 e n. 2 (Dirección propia n.º 1 y n.º 2), Connetti all'avvio (Conectar al arrancar) |
| Altri programmi (Otros programas) | Messaggi UDP come N1MM (Mensajes UDP como N1MM), Destinazione (Destino) y RadioInfo subito oltre (Hz) (RadioInfo inmediato a partir de (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (Puerto UDP), Indirizzo multicast (Dirección multicast) |
| Punteggio online (Puntuación en línea) | Questo contest (Este concurso), Tutti i contest (Todos los concursos), Ogni (minuti) (Cada (minutos)), contestonlinescore.com con Nominativo y Password COSB (Indicativo y contraseña COSB), contestscope.com, contest.run con Utente (Usuario) y Password, Altri server (Otros servidores) con Utente y Password, Ultimo invio (Último envío) e Invia ora (Enviar ahora) |
| Backup (Copia de seguridad) | Cartella di copia (Carpeta de copia) |
| Club Log | Invia i QSO (Enviar los QSO), Anche nei contest (También en los concursos), E-mail, Password, Nominativo del log (Indicativo del log), Chiave API (Clave API) |
| QRZ.com | Cerca i nominativi (Buscar los indicativos), Utente (Usuario), Password, Invia i QSO al logbook (Enviar los QSO al logbook), Anche nei contest (También en los concursos), Chiave API del logbook (Clave API del logbook) |
| QLog | Invia i QSO a QLog (Enviar los QSO a QLog), Metodo (Método: Database o UDP), File qlog.db y Sfoglia (Examinar), Copia di sicurezza (Copia de seguridad), Schemi più recenti (Esquemas más recientes), Indirizzo UDP di QLog (Dirección UDP de QLog), Prova (Probar) |
| Multi-operatore (Multioperador) | Collega più postazioni (Conectar varios puestos), Questa postazione (Este puesto), Nome (Nombre), Indirizzo della principale (Dirección del principal), Porta TCP (Puerto TCP), Parola segreta (Palabra secreta), Regole di trasmissione (Reglas de transmisión), Trasmettitore (Transmisor) |

El significado está en los capítulos 11, 12 y 13.

### Macro e messaggi vocali (Macros y mensajes de voz)

Secciones **Macro CW** (Macros CW) y **Macro RTTY** (Macros RTTY) (12 filas cada una; en la sección RTTY también **A capo automatico** (Salto de línea automático)) y **Fonia (SSB)** (Fonía (SSB)): capítulos 6 y 9. La ventana también se abre con el botón derecho sobre un botón F.

### Los menús en breve

| Menú | Opciones |
|---|---|
| File (Archivo) | Nuevo concurso, Abrir log, Abrir carpeta de los logs; **Esporta** (Exportar: Cabrillo, ADIF, EDI, CSV, etiquetas QSL, resumen de la puntuación); **Importa** (Importar: log Cabrillo o ADIF, definición N1MM, macros N1MM); Enviar todo el log a Club Log; Enviar todo el log a QLog; Preparar los logs EDI para el envío; Verificación del reglamento; Salir (Alt+E); Estadísticas y verificación de los logs |
| Modifica (Editar) | Deshacer el último cambio al log (Ctrl+Shift+Z); Editar el QSO seleccionado o el último (Ctrl+Shift+S); Borrar el QSO seleccionado (Supr); No contar / volver a contar el QSO seleccionado (X-QSO); Nota para el QSO en curso (Alt+N) |
| Visualizza (Ver) | Multiplicadores por banda y por modo (Ctrl+M); Horas de actividad y pausas (Ctrl+O); Evolución del rate (Ctrl+R); Puntuación (Alt+S); Bandmap mostrar/ocultar (Ctrl+A); Panadapter (SDRplay / IC-7610); Filtro de la radio estrecho / ancho (Ctrl+Shift+F); Mapa en los concursos VHF sí/no; Líneas del log (todas, últimas 5, 10, 15, 20); Disposición de paneles; Fuentes y tamaño; **Tema** (los seis temas de NBMODES más Arancione, Verde y Rosso); Aperturas de banda (según los spots); Dónde me oyen (RBN) |
| Impostazioni (Configuración) | Estación; Datos y categoría de este concurso; Radio, manipulador y audio; Red; Macros y mensajes de voz (con el botón para la carpeta `voce`); **Banche dati** (Bases de datos: descargar cty.dat y MASTER.SCP, abrir la carpeta `dati`, lista IOTA: página de descargas y carpeta, recargar las bases de datos) |
| Aiuto (Ayuda) | Manual de uso (Shift+F1; búsqueda en el texto Ctrl+F, siguiente resultado F3), Manual en PDF, Atajos de teclado (Alt+H); Reglamentos cambiados, Comprobar ahora los reglamentos; Actualizaciones del programa (Comprobar ahora, Instalar ahora, comprobación automática, instalación al cerrar, versiones de prueba); archivo de diagnóstico; Información y créditos; Registro detallado |

## 16. Atajos de teclado

| Tecla | Qué hace |
|---|---|
| Intro | ESM o registro estilo CT (capítulo 5); tras un clic en el log vuelve al campo del indicativo |
| Ctrl+Intro | registra aunque un campo no supere el control |
| Espacio, Tab | campo siguiente (salta el RST ya rellenado) |
| Shift+Tab | campo anterior |
| Insert | su indicativo + intercambio (en fonía F5 + F2) |
| + | estilo CT: F3 (TU) y registra |
| F1–F12 | macros CW/RTTY o mensajes de voz |
| Esc | detiene la transmisión (también TUNE y la cola de mensajes de voz), esté donde esté el foco |
| Ctrl+F1 / Ctrl+F2 | modo siguiente / anterior entre los del concurso (como QARTest) |
| Alt+F1 / Alt+F2 | banda siguiente / anterior entre las del concurso |
| Alt+F9 / Alt+F10 | velocidad CW −2 / +2 WPM |
| Ctrl+T | tune (solo en CW) |
| Ctrl+Inicio / Ctrl+Fin | primer / último QSO del log |
| Alt+E | sale del programa |
| Ctrl+A | muestra u oculta el bandmap / cluster |
| Ctrl+O | horas de actividad y pausas (capítulo 5) |
| Ctrl+B / Ctrl+Shift+B | gira los rotores de la banda hacia la estación / detiene todos los rotores |
| Ctrl+Shift+F | filtro de la radio estrecho / ancho en CW, RTTY y SSB (capítulo 10) |
| Ctrl+Shift+N | reducción de ruido en SSB (RNNoise) activada / desactivada; se oye solo por los auriculares conectados al PC (capítulo 9) |
| Alt+F3 | spot al cluster del indicativo del campo (o del último QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: el propio indicativo en la frecuencia actual (comprobar que el reglamento lo admita) |
| Alt+T | comando al cluster |
| Alt+N | nota para el QSO en curso (queda en el log) |
| Ctrl+Shift+S | edita el QSO seleccionado o el último (número de serie enviado) |
| Alt+R / Alt+S / Alt+Z / Alt+M | trae a la vista el panel Punti (Puntos) (rate, resumen, zonas, multiplicadores) |
| Ctrl+R | ventana «Andamento del rate» (Evolución del rate) (QSO por hora, mejores 60/10 minutos, proyección, objetivo) |
| Ctrl+M | ventana de los multiplicadores por banda y por modo |
| Alt+W | borra la línea de entrada |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | deshace la última modificación del log |
| Ctrl+Z | sesión QTC (concursos WAE): recepción, luego transmisión, luego cerrada |
| Alt+Q | ventana QTC del WAE: recepción, o envío de la serie desde fuera de Europa |
| Shift+Alt+Q | pide «QTC?» en CW o RTTY |
| Ctrl+K, Alt+K | en CW el teclado CW; en RTTY el cuadro de texto libre |
| Ctrl+↑ / Ctrl+↓ | spot anterior / siguiente no duplicado y no oculto por los filtros (pasa a S&P; no en transmisión) |
| RePág / AvPág | velocidad CW ±2 WPM |
| Ctrl+RePág / Ctrl+AvPág | RIT ±100 Hz |
| Alt+L | rotor hacia la estación |
| Alt+Shift+L | rotor, camino largo |
| Supr (en el log) | borra el QSO seleccionado |
| Alt+H | ventana de los atajos de teclado (también **Aiuto › Tasti rapidi** (Ayuda › Atajos de teclado)) |

**Comandi nel campo nominativo** (Comandos en el campo del indicativo) (como en QARTest: se escriben y se confirman con Intro):

| Comando | Efecto |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | cambia de modo |
| BM | muestra u oculta el bandmap (= Ctrl+A) |
| RPT / NORPT | CQ automático activado / desactivado: con RPT activado, en RUN, F1 (o Intro con el campo vacío) lanza el CQ, que se repite solo tras una pausa de 3 s desde el final del mensaje; se detiene en cuanto se escribe un indicativo, con Esc, con otra macro, pasando a S&P o con NORPT |
| RPTn | como RPT con una pausa de n segundos (p. ej. RPT5), que queda como ajuste |
| CWABBREV o CWA | números abreviados en el número de serie CW, cada comando pasa al paso siguiente: ninguno → 0 = T → 0 = T y 9 = N |
| NOCWABBREV o NOCWA | número de serie CW con cifras (599 sigue siendo 5NN) |
| LEADINGZERO o LZ / NOLEADINGZERO o NOLZ | número de serie CW con o sin ceros iniciales (001 / 1) |
| IMPORTCAB | importa un log Cabrillo o ADIF |
| RUN / MULT | multioperador: este PC es RUN (TX1) o MULT (TX2) |
| OPON | cambia el operador actual (va en los QSO) |
| CLEARLOG | borra todos los QSO del log, después de escribir CANCELLA para confirmar |
| SAVELOGX | copia del log en la raíz de la unidad X (solo Windows), p. ej. SAVELOGE |
| un número | QSY: frecuencia en kHz (o solo los kHz dentro de la banda actual) |

| Ratón | Dónde | Qué hace |
|---|---|---|
| clic / botón derecho | botón del modo | modo siguiente (en HF también RTTY) / todos los modos |
| botón derecho | botón F | abre la macro de esa tecla |
| clic | banda en la franja | QSY a esa banda |
| clic / Ctrl+clic | estado del amplificador | OPER/STBY / reinicio de las alarmas |
| doble clic | fila del log | modifica el QSO |
| clic | indicativo en el Check partial | al campo del indicativo |
| clic | spot | QSY, indicativo, S&P |
| clic / Shift+clic / botón derecho | Testo ricevuto (Texto recibido) | indicativo / intercambio / letras ↔ cifras |
| botón derecho | Texto recibido en CW, o lejos de las palabras en RTTY | menú «Borrar el texto» |
| botón derecho | bandmap | quita el spot bajo el ratón, los de la banda o todos |
| clic en − y +, rueda | velocidad CW junto a TUNE | ±1 WPM |
| clic, rueda | cascadas | capítulos 7 y 8 |

## 17. Reglamentos: comprobación mensual y concursos incluidos

### Concursos incluidos

Las definiciones son 303 archivos JSON en `data/contests/`; la lista completa, con código Cabrillo, modos y estado de las reglas, está en `docs/CONTEST.md`. Cada definición procede del reglamento oficial; las marcadas «da verificare» (por verificar) (una cincuentena) deben compararse con el reglamento antes del concurso. Las listas de valores admitidos (provincias, estados, secciones, condados…) están en `data/lists/`; en la misma carpeta se pueden añadir los archivos `.sec` de N1MM y `.mlt` de QARTest.

### Comprobación mensual

Una vez al mes, dos minutos después del arranque y sin molestar, el programa descarga las páginas oficiales de los reglamentos (301 concursos tienen la dirección) y las compara con la vez anterior. La primera comprobación solo registra la situación de partida.

- **Aiuto › Controlla adesso i regolamenti** (Ayuda › Comprobar ahora los reglamentos): comprobación inmediata (unos minutos).
- **Aiuto › Regolamenti cambiati…** (Ayuda › Reglamentos modificados…): fecha de la última comprobación y los concursos cuya página ha cambiado; un clic en una fila abre la página oficial. Vuelve a revisar el reglamento y, si hace falta, puntos y multiplicadores.

Si hay reglamentos modificados, un mensaje en la barra inferior lo indica.

## 18. Problemas y archivos de diagnóstico

### Errores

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
| «Hamlib non trovata» (Hamlib no encontrada) | Windows: Hamlib está en el paquete; Linux: instala `libhamlib4`; macOS: Hamlib de Homebrew; o bien indica la **Cartella di Hamlib** (Carpeta de Hamlib) |
| «La porta del CAT è aperta da Hamlib» (El puerto del CAT lo tiene abierto Hamlib) | activa **Porta condivisa (ponte interno)** (Puerto compartido (puente interno)) para usar DTR/RTS en el mismo puerto |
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

El módulo VHF es un segundo programa, **YA-CONTEST-VHF**, pensado para una segunda pantalla durante los concursos VHF/UHF. Se instala junto con YA-CONTEST (en el menú Inicio: «YA-CONTEST VHF») pero solo arranca si YA-CONTEST ya está en marcha: si no, muestra un aviso y se cierra. Así el programa principal sigue siendo ligero.

> ℹ Nota: La conexión entre los dos programas es local (127.0.0.1, puerto 12071). Se activa en **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Configuración › Red y cluster… › Conexión del módulo VHF) (activada por defecto).

### Qué toma de YA-CONTEST

- tu indicativo y tu locator, el concurso y sus bandas;
- el log: con quién ya has comunicado y en qué bandas;
- la banda de la radio;
- el indicativo que estás escribiendo en el campo: si está en el chat, pasa a ser la estación elegida.

Desde el módulo puedes mandar a YA-CONTEST el indicativo elegido (**Metti nel campo** (Poner en el campo), o doble clic sobre el usuario) y hacer girar el rotor hacia él (**Gira il rotore** (Girar el rotor)); desde los skeds también la frecuencia y el modo (ver **Sked** más abajo).

### Chat ON4KST

Hace falta una cuenta en on4kst.org (indicativo y contraseña). Escríbelos en las **Impostazioni…** (Configuración…) del módulo; la contraseña viaja en claro, así que usa una solo para el chat. La sala se elige sola según la banda (50/70 MHz, 144/432 MHz, microondas…) o a mano.

- A la izquierda los mensajes: en naranja los dirigidos a ti, en amarillo los de la estación elegida, en gris los tuyos.
- A la derecha los usuarios con locator, distancia IARU en km, acimut, próxima ventana de aircraft scatter (✈) y bandas ya comunicadas. En **verde** los que faltan por comunicar en la banda actual, en **gris** los ya comunicados; en cursiva los ausentes. **Nascondi già collegati** (Ocultar los ya comunicados) los quita de la lista. Muchos escriben las bandas en el nombre («Ronny 2m-9cm», «23/13/6/3», «SWL»): el módulo las muestra después de un «+», y en **azul claro** a quienes declaran solo otras bandas. Encima de la lista eliges el orden (indicativo, acimut, distancia), la distancia máxima en km, **Nascondi assenti** (Ocultar ausentes) y **Solo questa banda** (Solo esta banda); quien no declara bandas permanece siempre en la lista.
- **Intro** envía el mensaje; con **Diretto alla stazione scelta** (Directo a la estación elegida) se convierte en un «/cq INDICATIVO …» solo para ella.

> ⚠ Atención: El módulo nunca escribe en el chat por su cuenta: cada mensaje sale de ti.

### Sked

Debajo de los usuarios está el panel **Sked**. El módulo lee los mensajes entre tú y otra estación (directos, o públicos con tu indicativo) y reconoce las propuestas de sked con frecuencia y hora, por ejemplo «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Entiende las palabras de los skeds (propuestas, confirmaciones, «gracias por el QSO», renuncias, «dentro de 5 minutos», «ahora») en inglés, italiano, alemán (también suizo, austriaco y luxemburgués), francés (también belga), neerlandés/flamenco, danés, sueco, noruego, islandés, finés, estonio, letón, lituano, polaco, checo, eslovaco, esloveno, croata, serbio, bosnio, montenegrino, macedonio, búlgaro, ruso, ucraniano, bielorruso, rumano, húngaro, albanés, griego, turco, español, catalán, gallego, vasco, portugués, maltés, irlandés, galés, georgiano y armenio (también escritos en letras latinas y sin acentos). Para cada sked: hora UTC, indicativo, locator (del mensaje o de la lista de usuarios), frecuencia, banda, modo y estado.

| Estado | Cuándo |
|---|---|
| proposto (propuesto) | una de las dos estaciones ha propuesto frecuencia y hora |
| confermato (confirmado) | ha llegado un «ok», «cfm», «rr», «va bene»… (también en el mismo mensaje de la propuesta) |
| fatto (hecho) | el QSO con esa estación en esa banda está en el log de YA-CONTEST, o en el chat ha llegado «tnx qso» |
| scaduto (vencido) | han pasado 15 minutos desde la hora fijada sin QSO |

- Un minuto antes de la hora la línea se vuelve **naranja**, a la hora **violeta** (durante dos minutos); aparece un aviso encima de la lista y en la línea de mensajes de YA-CONTEST. Con **Suono** (Sonido) se oye también el sonido de aviso del sistema.
- **Vai** (Ir) (o doble clic sobre la línea, o Enter): YA-CONTEST va a la frecuencia del sked (la real: del transverter se encarga el programa), pone el modo, el indicativo y el locator en el campo y, con **Gira il rotore** (Girar el rotor) activo y un rotor configurado, gira la antena hacia la estación. **Shift+clic** en Vai (o la opción del menú con el botón derecho) gira por el camino largo.
- **Nuovo…** (Nuevo…), **Modifica…** (Editar…) y **Elimina** (Eliminar) (o la tecla Supr) sirven para los skeds acordados de viva voz, por teléfono o en otro chat. Con el botón derecho puedes también cambiar el estado.
- Los skeds se guardan por sesión, en la carpeta `sked` del perfil: al reabrir el mismo log vuelves a encontrar la lista.

> ℹ Nota: El reconocimiento es prudente: un mensaje sin frecuencia dentro de las bandas del concurso, o sin una hora o una palabra de sked (sked, QRV, pse, try, ok…), no crea nada. Si falta un sked, añádelo con **Nuovo…** (Nuevo…).

### Aircraft scatter

Elegida una estación, el módulo busca los aviones que en los próximos 15 minutos pasan por encima del horizonte radio de ambas, cerca del trayecto (corredor de 25 km). Para cada uno muestra el inicio, la duración, el vuelo, el nivel de vuelo, la distancia al trayecto y la elevación vista desde ti y desde el DX. En violeta las ventanas abiertas ahora, en rojo las que se abren en menos de 3 minutos. **Testo AS in chat** (Texto AS en el chat) prepara un mensaje con la próxima ventana, para releer y enviar.

**Zona forte** dice durante cuántos segundos el avión pasa muy cerca de la línea entre las dos estaciones, donde la reflexión es mucho más fuerte: a mitad de un trayecto de 650 km son unos 5 km por lado en 144 MHz y 1,7 km en 432 MHz. **Riflessi laterali (beta)**, que se activa en los ajustes, sirve cuando un monte cierra la línea directa: enumera los aviones fuera de la línea vistos por las dos estaciones. Debéis apuntar los dos al avión, no a la otra estación; un clic en la fila gira tu antena. La pérdida tiene dos estimaciones, una optimista y otra prudente, porque aún faltan medidas. Los montes solo cuentan con el terreno Copernicus; con AirScout activo la lista no aparece.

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

Sin AirScout el módulo también puede comprobar la visibilidad óptica sobre el terreno, la tuya y la del DX hacia el avión, con el modelo digital Copernicus (GLO-90, unos 90 m; GLO-30 a petición). Las teselas se descargan solo si activas **Scarica il terreno Copernicus** (Descargar el terreno Copernicus) y solo a lo largo del trayecto; se quedan en la carpeta `dem` del perfil. En las **Impostazioni…** (Configuración…) eliges también la altura de tu antena y el factor k (4/3 por defecto).

> ℹ Nota: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Herramientas VHF: Tropo, En el haz, Multibanda, MS / EME

Abajo, junto a la pestaña **Aircraft scatter**, hay cinco pestañas de ayuda para el concurso. Los ajustes están al final de **Impostazioni…** (Configuración…) del módulo, en la parte «Strumenti VHF» (Herramientas VHF). La primera, **Apuntamiento**, dice hacia dónde conviene girar la antena: suma los kilómetros de las estaciones aún por trabajar en cada dirección (chat ON4KST, cluster, skeds de los próximos 10 minutos y, con poco peso, las bases de datos de localizadores) y hace bajar las direcciones escuchadas hace poco. **Girar**, o un clic en la rosa, lleva la antena allí. La **Ronda de escucha** pasa de una dirección a otra con los tiempos que escribas (acimut/segundos, p. ej. `325/60, 0/60`), con los tomados **De las mejores direcciones** o **De las subcuadrículas más pobladas**: espera mientras transmites o hay un indicativo en el campo, y queda en pausa si giras la antena de otra forma. Junto a cada etapa aparecen la ciudad y las subcuadrículas de 6 caracteres con más estaciones en esa dirección (p. ej. «Roma JN61FU 23, JN61GV 23»), contadas en la base de datos del robot de la IARU (iaru.oevsv.at) a menos de 750 km de ti; la distancia se cambia en **Subcuadrículas hasta km**. **Todas las subcuadrículas** abre la lista completa, cuadrícula por cuadrícula y para todos los países: un clic gira la antena allí. Debajo están los pasos de **±1, ±2, ±5 y ±10** grados, el **giro libre** en los dos sentidos y el **STOP**. Con **Tener en cuenta la previsión tropo** las estaciones a más de 200 km pesan más donde la tropo está abierta. Vale de 144 MHz en adelante; en 50 y 70 MHz con su casilla; en HF está desactivado. Sin rotor queda como recordatorio para girar a mano.

**Tropo** — previsión de la propagación troposférica para las próximas 72 horas, calculada con el motor de **LIVETROPOVHF** de IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): los mapas del índice tropo de William Hepburn (dxinfocentre.com) y de F5LEN (tropo.f5len.org) se leen color por color y se muestrean a lo largo del círculo máximo desde tu locator hacia los países principales (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Norte de África…). En la casilla junto a **Actualizar** se elige la fuente: los dos mapas o uno solo, o bien **propia (GFS)**, la previsión «Propia» de LIVETROPOVHF calculada por el módulo con los perfiles del modelo GFS (NOAA). Cubre unos 1000 km alrededor de tu cuadrícula de 4 caracteres, cada 3 horas durante 3 días, con el mismo índice de 0 a 10, para los 144 MHz. Descarga cerca de 1,5 MB en un minuto y medio, solo si la eliges, en cada nueva pasada del modelo (cuatro al día); si NOAA no responde prueba con Open-Meteo. Los conductos finos cerca del suelo pueden escapársele.

- La tabla tiene una fila por dirección (acimut y distancia) y una columna cada 6 horas; el número es el índice medio en el trayecto, con los colores de la leyenda de Hepburn. «Fino a» (Hasta) es la distancia hasta la que la media se mantiene en 3 o más.
- La rosa de la izquierda muestra las mismas direcciones a la hora elegida en **Ora** (Hora): el radio coloreado llega hasta donde el conducto sigue abierto.
- Arriba la mejor apertura prevista, con el acimut al que girar la antena y las bandas que probar (índice 2–4: 144; 4–6: también 432; 6–8: también 1296; desde 8: conducto, también las microondas), limitadas a las bandas del concurso.
- Clic en una fila (o en el radio): detalles y **Gira il rotore** (Girar el rotor) hacia esa dirección.
- Los mapas se descargan como lo hace LIVETROPOVHF (mismas páginas, mismos archivos, cada 6 horas) y se guardan en la carpeta `tropo` del perfil: al reabrir el módulo antes de 6 horas no se vuelven a descargar. Si indicas la carpeta de un **LIVETROPOVHF** instalado y allí hay mapas recientes (carpeta `Dati`), el módulo usa esos sin descargar nada; **Apri LIVETROPOVHF** (Abrir LIVETROPOVHF) inicia el programa para el mapa completo y los spots en tiempo real.

> ℹ Nota: El índice es una previsión de un modelo: confirma siempre con las balizas y con los spots del cluster.

**Nel fascio** (En el haz) — quién está ahora dentro del lóbulo de la antena. El acimut llega del rotor de YA-CONTEST (con **Segui il rotore** (Seguir el rotor)); sin rotor lo eliges a mano. La anchura del haz por banda se ajusta en **Impostazioni…** (Configuración…) (de serie 30° en 144, 20° en 432, 12° en 1296).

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

**IC-7610 por encima de 50 MHz.** El IC-7610 recibe hasta 60 MHz (HF y 6 m). De 4 m hacia arriba (70, 144, 432 MHz…) hace falta el transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Configuración › Radio, manipulador y audio… › Transverter › En la radio)): la escala muestra entonces la frecuencia real (FI + oscilador) y los clics vuelven a la FI. Si falta el transverter, o su oscilador no lleva la banda dentro de la cobertura de la radio, en lugar de la escala aparece el aviso «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 por encima de 50 MHz: hace falta el transverter … para la banda …) con el botón **Apri le impostazioni…** (Abrir la configuración…) (abre la pestaña Transverter en YA-CONTEST); el skimmer se detiene hasta que la escala sea real. La misma regla vale en el panadapter de YA-CONTEST.
