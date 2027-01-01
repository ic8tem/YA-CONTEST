# YA-CONTEST - Manuel d'utilisation

## 1. Qu'est-ce que YA-CONTEST

YA-CONTEST ("Yet Another CONTEST logger") est un logiciel de log pour les concours (contests) radioamateurs HF et VHF, écrit par IC8TEM. Il fonctionne sous Windows (de Windows 7 SP1 à Windows 11), Linux et macOS, en C# avec .NET 8 et Avalonia. C'est un logiciel libre : GNU General Public License v3.0 ou ultérieure.

Le programme n'a **qu'une seule fenêtre**, qui s'adapte à l'écran : du portable en 1024×768 au moniteur en 1920×1080 et au-delà. Dans la fenêtre se trouvent le log, le champ de l'indicatif avec l'échange, les macros F1–F12, le check partial, le score, le cluster, la carte, le texte reçu en RTTY et en CW avec sa cascade, et le panneau des QTC dans le WAE.

Ce qu'il fait, en bref :

| Partie | Contenu |
|---|---|
| Concours | 303 définitions de concours dans `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE avec QTC, concours RTTY, VHF IARU et ARI, QSO parties…) ; on peut aussi importer les définitions UDC de N1MM |
| Score | en temps réel : doublons, multiplicateurs, statut de l'indicatif sur chaque bande, distances et azimuts, rate, ODX |
| Saisie | Entrée ESM comme dans N1MM ou style CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, contrôle de l'échange avant l'enregistrement |
| Radio | CAT avec Hamlib (port COM/USB avec pont interne, ou rigctld), radios en réseau Icom et Kenwood TS-890/TS-990 avec audio LAN, PTT, TUNE |
| CW | WinKeyer, lignes DTR/RTS, tonalité audio ou CW via CAT ; décodeur CW avec cascade horizontale et DeepCW ; clavier CW |
| RTTY | réception avec le moteur IonoTTY (décodeurs A, B et C = DeepRTTY), cascade verticale comme dans MMTTY, AFC, ATC, mute d'une tonalité, Repeat Match ; émission AFSK ou FSK |
| SSB | messages vocaux WAV traités comme dans WavPTT (volume, filtre, compresseur), voix composée lettre par lettre, TCI |
| Périphériques | amplificateurs (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotors (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Réseau | cluster telnet avec skimmer, UDP comme N1MM, WSJT-X/JTDX/MSHV, score en ligne, Club Log, QRZ.com, multi-opérateur avec interlock |
| Exports | Cabrillo 3, ADIF, EDI (un fichier par bande), CSV, étiquettes QSL, récapitulatif ; import de Cabrillo et ADIF |
| Sécurité du log | chaque QSO est écrit immédiatement sur le disque, annulation, copie de sauvegarde dans un dossier |

**Principaux crédits.** Moteur RTTY : IonoTTY d'OK2ZAW (GPL-3). Décodeur C : DeepRTTY d'e04. Décodeur CW : CWKey d'IZ0JNY (GPL-3), co-développement IC8TEM ; DeepCW d'e04 (MIT) avec ONNX Runtime. CAT et rotors : Hamlib (LGPL). Protocoles des rotors et CALL3 issus de YA-ROT d'IC8TEM. Icom en réseau : portage de wfview. Pays : cty.dat d'AD1C. Limites des zones CQ et ITU : HB9HIL (MIT). Interface : Avalonia ; polices Inter et Roboto Mono. Inspiration : QARTest (IK3QAR), N1MM Logger+, CT (K1EA). La liste complète est au chapitre 19.

> ⚠ Attention : Les règles des concours marquées « da verificare » (à vérifier) dans la liste des concours doivent être comparées au règlement officiel avant l'épreuve.

## 2. Installation et premier démarrage

### Paquets

Inutile d'installer .NET : chaque paquet contient déjà tout le nécessaire.

| Paquet | Système | Remarques |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bits | Hamlib inclus, avec DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bits | installeur du même paquet |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bits | Hamlib inclus, avec DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib inclus, avec DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 et ultérieurs, 32 bits | .NET 6, Hamlib inclus, **sans DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 et ultérieurs | installeur du même paquet |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 et ultérieurs, 64 bits | .NET 6, Hamlib inclus, **sans DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bits | Hamlib depuis le paquet `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib depuis le paquet `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib depuis le paquet `libhamlib4`, **sans DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **sans DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib depuis Homebrew ; application non signée |

Les paquets se trouvent sur la page *Releases* du projet sur GitHub.

**Windows.** Avec le zip : décompressez le dossier et lancez `YA-CONTEST.exe`. Avec l'installeur : suivez les pages (italien, anglais ou espagnol) ; vous pouvez choisir l'icône sur le bureau. L'installeur demande les droits d'administrateur, ou bien d'installer pour vous seul.

**Linux.** Décompressez et lancez `./YA-CONTEST`. Pour la radio il faut le paquet `libhamlib4` ; pour les ports série votre utilisateur doit faire partie du groupe `dialout`.

**macOS.** Décompressez ; l'application n'est pas signée, le système demande donc une confirmation à la première ouverture. Hamlib s'installe avec Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Dossiers des données

Paramètres, logs et bases de données ne se trouvent pas dans le dossier du programme, mais dans le dossier du profil :

| Système | Dossier du profil |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux et macOS | `~/.config/YA-CONTEST` |
| Version portable | `profilo` dans le dossier du programme |

Dans le dossier du profil :

| Fichier ou dossier | Contenu |
|---|---|
| `impostazioni.json` | tous les paramètres |
| `log` | les logs (`.yalog`) et le texte décodé du jour (`decodifica_AAAAMMGG.txt`) |
| `dati` | bases de données : Master.dta, MASTER.SCP, call history, CALL3, fichiers VHF |
| `voce` | lettres et chiffres enregistrés pour la voix composée |
| `WAV` | les fichiers des messages vocaux |
| `contest` | définitions de concours importées (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat téléchargé (prioritaire sur celui du programme) |
| `regolamenti.json` | résultat de la dernière vérification des règlements |

**Version portable.** Le paquet contient le fichier `portable.txt.esempio`. Renommez-le en `portable.txt` : dès lors, paramètres et logs sont conservés dans le dossier `profilo` à côté du programme, par exemple sur une clé USB. L'installeur ne copie pas `portable.txt`.

### Premier démarrage

1. Si l'indicatif n'est pas encore défini, la fenêtre **Stazione** (Station) s'ouvre d'elle-même : saisissez indicatif et locator (chapitre 15).
2. **File › Nuovo contest…** (Fichier › Nouveau concours…) : choisissez le concours (chapitre 4).
3. **Impostazioni › Radio, keyer e audio…** (Paramètres › Radio, manipulateur et audio…) : connexion de la radio, PTT, CW, RTTY, audio.
4. **Impostazioni › Rete…** (Paramètres › Réseau…) : cluster, UDP, score en ligne.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Paramètres › Bases de données › Télécharger cty.dat et MASTER.SCP à jour).
6. Pour la phonie : **Impostazioni › Macro e messaggi vocali…** (Paramètres › Macros et messages vocaux…).

### Mettre à jour les bases de données

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** télécharge `cty.dat` depuis country-files.com (AD1C) et `MASTER.SCP` depuis supercheckpartial.com. Les fichiers vont dans le profil ; le programme les relit aussitôt et rouvre le concours, de sorte que pays et points sont recalculés. Un message dans la barre du bas indique ce qui a été mis à jour.

**Mises à jour du programme.** À chaque démarrage (après 15 secondes) puis toutes les 6 heures, YA-CONTEST vérifie sur GitHub s'il existe une version plus récente. Par défaut, il fait tout seul et **jamais pendant le concours** : il télécharge la nouvelle version en arrière-plan, vérifie que le fichier est identique à celui publié (SHA-256 déclaré par GitHub), le signale par un message en bas et l'installe **quand vous fermez le programme** ; la fois suivante, il s'ouvre déjà à jour. Le log, les paramètres et le profil portable sont conservés. La façon de mettre à jour dépend de la façon dont vous l'avez installé :

| Installation | Mise à jour |
|---|---|
| Windows avec le setup | À la fermeture, le nouveau setup se lance en silence (si vous aviez installé pour tous les utilisateurs, Windows demande l'autorisation d'administrateur). |
| Linux avec le paquet .deb | Avec apt, comme le reste du système : le paquet ajoute tout seul le dépôt signé de YA-CONTEST, la mise à jour arrive donc par **Aggiornamenti software** (Mises à jour logicielles) ou avec `sudo apt update && sudo apt upgrade` ; si le système a les mises à jour automatiques (unattended-upgrades), elle s'installe aussi toute seule. Ici, le programme ne fait que prévenir. |
| Linux: `.rpm`, Arch, Slackware | Installé avec un paquet rpm, Arch ou Slackware : téléchargez le nouveau depuis la page de la release et installez-le par-dessus. |
| Dossier portable (zip Windows, tar.gz Linux, zip macOS), `.AppImage`, `YA-CONTEST.app` | À la fermeture, le nouveau paquet est recopié par-dessus le dossier : vos fichiers (profil, portable.txt) ne sont pas touchés. Le dossier doit être accessible en écriture ; sinon, la page de la release s'ouvre. |

**Aiuto › Aggiornamenti del programma** (Aide › Mises à jour du programme) contient : **Controlla adesso** (Vérifier maintenant) ; **Installa ora l'aggiornamento scaricato (e riapri)** (Installer maintenant la mise à jour téléchargée (et rouvrir)) ; **Controllo automatico all'avvio e ogni 6 ore** (Vérification automatique au démarrage et toutes les 6 heures) oui/non ; **Scarica da solo e installa alla chiusura** (Télécharger tout seul et installer à la fermeture) oui/non (avec « non », une fenêtre s'ouvre et demande : **Installa ora e riapri** (Installer maintenant et rouvrir), **Alla chiusura** (À la fermeture), **Più tardi** (Plus tard), **Salta questa versione** (Ignorer cette version)) ; **Anche le versioni di prova** (Aussi les versions de test) oui/non (avec « non », seules les versions officielles arrivent).

Pour installer sous Linux avec apt (une seule fois ; ensuite les mises à jour arrivent toutes seules) :

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Ou téléchargez `ya-contest_<versione>_amd64.deb` depuis la page de la release et installez-le avec `sudo apt install ./ya-contest_<versione>_amd64.deb` : le dépôt s'ajoute tout seul. Les commandes sont `ya-contest` et `ya-contest-vhf`, et les deux entrées se trouvent dans le menu des applications (Radioamateurs). Pour tout supprimer : `sudo apt purge ya-contest`.

**Bases de données incluses.** Le paquet contient déjà `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locators VHF) et `vhfdb_eme_ghz.txt` (EME et GHz), dans le dossier `data/db` du programme : le check partial, le N+1 et les locators fonctionnent tout de suite. Un fichier du même nom dans le dossier `dati` du profil remplace celui qui est inclus. Au premier démarrage, puis tous les 7 jours, le programme télécharge tout seul `cty.dat` et `MASTER.SCP` à jour (en silence ; un message n'apparaît que s'il y a du nouveau). Les locators VHF du robot IARU ne se téléchargent pas tout seuls, car le site ne le permet pas aux programmes : la copie incluse reste jusqu'à ce que vous en mettiez une nouvelle dans le dossier `dati`. Si le check partial ne trouve aucune base de données, un avertissement avec le remède apparaît dans le panneau.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Paramètres › Bases de données › Ouvrir le dossier des bases de données…) ouvre le dossier `dati`. Vous pouvez y copier à la main :

| Fichier | Usage |
|---|---|
| `*.dta` (Master.dta) | check partial ; un nom contenant « VHF » vaut base de données VHF |
| `*.scp` (MASTER.SCP) | check partial et N+1 ; le décodeur C du RTTY l'utilise pour corriger les indicatifs |
| `*history*.txt` | call history : échange déjà connu de l'indicatif. Si le nom commence par le code du concours (ex. `CQWWCW_history.txt`) il ne vaut que pour ce concours |
| `CALL3*` | locators des indicatifs (VHF) |
| `*VHF*.csv` | locators des indicatifs (VHF) |
| `*EME*.txt` | locators des stations EME |
| `groups.json`, `dxcc_matches_one_iota.json` | liste officielle IOTA : nom du groupe, contrôle de la référence, référence proposée (voir plus bas) |

Les bases de données sont lues au démarrage, en arrière-plan ; **Impostazioni › Banche dati › Ricarica le banche dati** (Paramètres › Bases de données › Recharger les bases de données) les relit sans redémarrer.

**Liste IOTA.** Les fichiers officiels de iota-world.org sont destinés à un usage personnel non commercial ; ils ne sont donc pas dans le paquet et le programme ne les télécharge pas tout seul. Téléchargez-les vous-même depuis la page **Downloads** de iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Paramètres › Bases de données › Liste IOTA : page Downloads de iota-world.org…)) : il faut `groups.json` et `dxcc_matches_one_iota.json`. Placez-les dans le dossier `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Liste IOTA : ouvrir le dossier où le placer…)) et rechargez les bases de données. S'ils manquent, à l'ouverture d'un concours avec le champ IOTA l'avertissement avec le remède apparaît une fois ; le programme fonctionne quand même, sans noms des groupes et sans contrôle des références.

## 3. La fenêtre principale

De haut en bas :

| Zone | Contenu |
|---|---|
| Barre de menus | File (Fichier), Modifica (Édition), Impostazioni (Paramètres), Aiuto (Aide) ; à droite nom du concours, indicatif et horloge UTC |
| Bandeau de la radio | fréquence, bouton du mode, RUN/S&P, TUNE, état de la radio ; à droite les bandes du concours |
| Zone des panneaux | log, texte reçu, QTC, check partial, points, cluster, carte |
| Ligne de saisie | indicatif, champs de l'échange, trois lignes d'informations ; à droite les macros F1–F12 en 3 lignes × 4 colonnes |
| Barre d'état | QSO, points, multiplicateurs, QTC, ODX, rate ; score ; amplificateur ; à droite le texte émis et les messages |

### Bandeau de la radio

- **Fréquence** en kHz, lue depuis la radio.
- **Bouton du mode**. Clic : mode suivant parmi ceux du concours ; en HF, on passe aussi par le RTTY quand le concours ne le prévoit pas (un avertissement rappelle que les QSO valent 0 point). Clic droit : tous les modes (CW, SSB, RTTY, PSK, FT8, FT4, FM). Un mode que le règlement ne prévoit pas est marqué « non previsto dal regolamento: QSO a 0 punti » (non prévu par le règlement : QSO à 0 point).
- **RUN / S&P**. Clic : bascule de l'un à l'autre (aussi Alt+U). En RUN le bouton est jaune.
- **TUNE** : porteuse pour l'accord (chapitre 10). Pendant l'accord le bouton change de couleur et compte les secondes.
- **− 28 WPM +** (en CW uniquement, à côté de TUNE) : la vitesse de la CW à la souris, 1 WPM par clic ou avec la molette ; PgPréc / PgSuiv de 2.
- **Panneau de la station** (facultatif) : une ligne sous le bandeau, seulement s'il y a un rotor (chapitre 10, « Rotors ») ou une radio distante avec IP-TRX-CTRL.
- **État de la radio** : nom de la radio et état de la connexion, split, RIT, manipulateur et vitesse CW, azimut du rotor, éventuelles erreurs du RTTY.
- **Bandes du concours** (à droite, 10 au maximum). La bande utilisée est mise en évidence ; pour l'indicatif que vous saisissez les autres bandes sont colorées : multiplicateur, nouveau, doublon (barré). Clic sur une bande : QSY sur la dernière fréquence utilisée sur cette bande dans le mode actuel, sinon sur une fréquence typique.

### Barre d'état

À gauche : `QSO`, `Punti` (Points), `Molt.` (Mult.), `QTC`, `ODX` (VHF), `Rate` sur les 10 derniers QSO ; puis le score en grand et l'état de l'amplificateur. Si elle est active, la réduction du bruit `NR 1,2 %` y figure aussi (CPU utilisé ; clic = active/désactive). À droite : le texte de la dernière émission (`TX: …` ou `▶ F1 …` en phonie) et les messages du programme, qui disparaissent après 8 secondes.

### Disposition automatique

Avec **Visualizza › Disposizione pannelli…** (Affichage › Disposition des panneaux…) sur « automatica » (automatique) (par défaut) la disposition dépend de la largeur de la fenêtre, divisée par la taille choisie dans Caratteri e dimensione (Polices et taille) :

| Largeur | Disposition |
|---|---|
| moins de 1200 px (compacte) | à gauche la bandmap ; puis le log, en dessous le texte reçu dans les modes numériques ; à droite des onglets : Check, QTC, Punti (Points), Mappa (Carte) |
| 1200–1700 px (moyenne) | à gauche la bandmap ; log, Check partial fixe, onglets (Mappa, QTC, Punti) |
| plus de 1700 px (large) | à gauche la bandmap ; au centre le log avec en dessous le texte reçu et les QTC côte à côte ; à droite Check en haut et onglets en bas (dans les concours VHF avec la carte : grande carte en haut à droite, Check et Punti en onglets en dessous) |

Dans les concours VHF la carte est facultative : **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Affichage › Carte dans les concours VHF : oui/non — changer) (par défaut oui).

Entre deux colonnes se trouve un séparateur à faire glisser avec la souris pour élargir ou rétrécir les colonnes (band map, log, check, points/carte) ; les largeurs choisies sont conservées, pour chaque disposition.

Le panneau **Testo ricevuto** (Texte reçu) n'apparaît que dans les modes numériques (RTTY, PSK, FT8, FT4) et en CW avec le décodeur activé. Le panneau **QTC** n'apparaît que dans les concours qui ont des QTC (WAE). Dans les concours avec locators, la carte est celle des locators. La carte des locators se déplace en la faisant glisser avec la souris ; la molette change le zoom (le point sous la souris reste fixe) ; double-clic = de nouveau centrée sur votre locator. Un clic sur un point affiche pendant 15 secondes les détails du QSO : indicatif, heure, bande, mode, échange envoyé et reçu, km, points et bonus. Dans le titre de la carte : **Etichette** (Étiquettes) (noms des carrés, quand il y a de la place) et **Confini** (Frontières) (côtes et frontières des États, aussi sur les cartes des zones) ; les choix sont conservés. Le choix **Stati USA** (États des USA) affiche les 50 États (Alaska et Hawaï dans l'encadré en bas) : en vert ceux qui ont été contactés (d'après l'échange reçu), avec le compte en bas.

**Bandeau du score.** Sous le bandeau de la radio, en grand : QSO, points, multiplicateurs (si le concours en a), QTC et rate. Dans le bandeau de la radio, à côté de l'état de la radio : dans les concours VHF l'**ODX** (indicatif et km), avec le score à droite dans le bandeau ; en HF le **score**. Dans le log, la dernière colonne montre les nouveaux multiplicateurs et, dans les concours avec bonus (IAC : nouveau carré), le bonus obtenu avec ce QSO (ex. «bonus +500 JN61»).

**Lignes du log.** Un clic droit sur une ligne du log ouvre la fenêtre de modification de ce QSO (OK enregistre, Annuler le laisse tel quel ; le score est recalculé depuis le début dans tous les cas). Un clic droit sur la partie vide du log ouvre le menu pour choisir combien de lignes afficher (toutes, les 5, 10, 15, 20 dernières). **Visualizza › Righe del log: … — cambia** (Affichage › Lignes du log : … — changer) passe tour à tour entre toutes, les 5, 10, 15, 20 dernières. Avec un nombre, le log prend la hauteur de ces lignes et le reste de l'espace va au texte reçu et à la cascade.

### Disposition par zones personnalisée

Dans **Visualizza › Disposizione pannelli…** cochez **Personalizzata** (Personnalisée) et choisissez une zone pour chaque panneau :

| Zone | Position |
|---|---|
| Sinistra (Gauche) | colonne de gauche |
| Centro (Centre) | partie haute du centre |
| Centro in basso (Centre bas) | partie basse du centre |
| Destra in alto (Droite haut) | colonne de droite, en haut |
| Destra in basso (Droite bas) | colonne de droite, en bas |
| Nascosto (Masqué) | le panneau n'est pas visible |

| Panneau | Zone par défaut |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Texte RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Points) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Carte) | Destra in basso |

Plusieurs panneaux dans la même zone deviennent des onglets. Une zone vide disparaît ; sans centre, la dernière colonne prend le reste de l'espace. Les séparateurs entre les zones se déplacent à la souris et les dimensions sont conservées d'un démarrage à l'autre. **Ripristina le zone di serie** (Rétablir les zones par défaut) rétablit le tableau ci-dessus.

> ℹ Remarque : Si vous avez placé le QTC sur « Nascosto », Ctrl+Z dans le WAE le ramène dans sa zone par défaut.

### Polices et taille

**Visualizza › Caratteri e dimensione…** (Affichage › Polices et taille…) :

| Case | Fonction |
|---|---|
| Interfaccia (Interface) | police des menus, panneaux, boutons et fenêtres. Par défaut Inter (incluse, zéro barré) ; ou une police du système |
| Spaziatura fissa (Chasse fixe) | police des indicatifs, champs de l'échange, log, texte reçu. Par défaut Roboto Mono (incluse, zéro barré) |
| Dimensione (Taille) | 80, 90, 100, 110, 125, 140, 160 % : agrandit ou réduit toute la fenêtre, texte compris |
| Anteprima (Aperçu) | une ligne d'essai avec la police à chasse fixe |

La police de l'interface s'applique entièrement au prochain démarrage ; la taille et la police à chasse fixe immédiatement (certains champs au prochain démarrage).

**Par section de la fenêtre.** Sous les cases générales se trouve un tableau avec une ligne pour chaque partie de la fenêtre : Log, Bandmap et cluster, Check partial, Texte reçu (RTTY/CW), Points, QTC, Carte et Ligne de saisie (indicatif, champs de l'échange et lignes d'information en dessous ; pas les touches F1–F12). Pour chacune, choisissez la **police** («come il resto» (comme le reste) = la police générale) et la **taille** en points, rapportée au texte principal de la section (par exemple les indicatifs du check partial ou le champ de l'indicatif) ; «auto» = taille par défaut, indiquée entre parenthèses. Le reste de la section (titres, en-têtes, champs) grandit ou diminue en proportion, y compris les indicatifs dessinés dans la bandmap et les inscriptions de la carte. L'aperçu montre le choix ; **Ripristina** (Rétablir) remet une ligne à «come il resto / auto», **Ripristina tutte le sezioni** (Rétablir toutes les sections) les remet toutes. Les choix s'appliquent tout de suite après OK, sans redémarrer, et s'ajoutent à la Taille générale (%).

**Tema** (Thème) (menu Visualizza › Tema (Affichage › Thème)) choisit l'un des six thèmes de NBMODES-IC8TEM : **Chiaro** (Clair), **Notte** (Nuit), **Nero** (Noir), **Pastello azzurro** (Pastel bleu), **Malva** (Mauve) et **Scia meteorica** (Traînée météorique) (Notte, Nero et Scia meteorica sont sombres), ou bien, après la ligne de séparation, l'un des trois thèmes propres à YA-CONTEST, tous sombres et pensés pour les longues sessions : **Arancione** (Orange : fond brun chaud, commandes en orange, avertissements en jaune or), **Verde** (Vert : console vert foncé, multiplicateurs de la deuxième série en vert citron) et **Rosso** (Rouge : fond presque noir avec des accents rouges, peu de lumière bleue : adapté à la nuit). Dans les trois thèmes les couleurs d'état restent distinctes : nouvel indicatif en bleu ciel (en Rosso en or pâle), nouveau multiplicateur en rouge, doublon en gris barré. Le point marque le thème utilisé ; le changement s'applique immédiatement, sans redémarrer, aussi à la bandmap, aux cartes et aux boîtes de dialogue, et reste enregistré. Par défaut le thème est Notte ; qui utilisait l'ancien thème sombre retrouve Notte, qui utilisait le clair retrouve Chiaro.

### Les panneaux

**Log.** Colonnes : UTC, Banda (Bande), Modo (Mode), Nominativo (Indicatif) (avec « (dupe) » pour les doublons), Inviato (Envoyé), puis un champ reçu par colonne avec les libellés du concours, Pt (points) et Molt. (nouveaux multiplicateurs ; « ×2 », « ×3 » si le QSO en apporte plus d'un). Double-clic sur une ligne : modification du QSO. Suppr : supprime le QSO sélectionné. Après un clic sur le log il suffit de taper : lettres, chiffres et Entrée reviennent dans le champ de l'indicatif.

**Check partial.** Quatre groupes : indicatifs de MASTER.SCP/Master.dta qui contiennent ce que vous tapez (l'identique en couleur), **N+1** (indicatifs qui diffèrent d'un signe, triés selon l'erreur typique du mode), **Nel log** (Dans le log) (derniers QSO avec des indicatifs semblables ; en gris ceux de la bande actuelle), **Call history / locatore** (Call history / locator). Clic sur un indicatif : il va dans le champ de l'indicatif.

**Multiplicateurs par bande et par mode** (**Visualizza › Moltiplicatori per banda e per modo…** (Affichage › Multiplicateurs par bande et par mode…) ou **Ctrl+M**) : une fenêtre avec un tableau pour chaque type de multiplicateur (pays, zone, IOTA, province…) ; pour chaque valeur contactée, une coche dans les colonnes des bandes et des modes (CW, SSB, DIG) où vous l'avez déjà contactée, et les totaux en bas. Elle se met à jour toute seule à chaque QSO ; la case **Cerca** (Rechercher) filtre (ex. DL, 14, EU-031). Sous chaque tableau il y a un récapitulatif : combien vous en avez contactés sur combien possibles et la liste de ceux qui manquent, quand l'ensemble est connu (provinces, États des USA, sections et les autres listes du concours ; zones CQ 1–40 et ITU 1–90) ; en IOTA, avec la liste officielle chargée, le décompte par continent (EU, AF, AS, NA, OC, SA, AN). Pour les multiplicateurs qui comptent par bande (par exemple les powiats du SP DX RTTY, 380 sigles), il y a aussi une ligne par bande, « 20 m: lavorati 12 su 380, mancano 368 » (20 m : 12 contactés sur 380, il en manque 368) : un clic l'ouvre avec la liste de ceux qui manquent sur cette bande. Sur la carte, le choix **Isole IOTA** (Îles IOTA) montre les groupes contactés en orange sur tous les groupes de la liste.

**Évolution du rate** (**Visualizza › Andamento del rate…** (Affichage › Évolution du rate…) ou **Ctrl+R**) : une fenêtre qui se met à jour toute seule après chaque QSO (et toutes les 30 secondes, car le rate des dernières minutes change même sans nouveaux QSO). Les doublons ne comptent pas.

- En haut les rates en QSO/heure : **10 derniers QSO** et **100 derniers QSO** (comme dans la barre d'état : les QSO divisés par le temps écoulé depuis le plus ancien d'entre eux jusqu'à maintenant), **60 dernières minutes**, **10 dernières minutes**, et les **meilleures 60 minutes** et **meilleures 10 minutes** du concours avec l'heure à laquelle elles se sont terminées.
- Le graphique du haut : les QSO de chaque heure UTC, répartis par **bande**, par **mode** ou en **run / S&P** (choix **Barre** (Barres)). Couleurs fixes et distinguables même par ceux qui voient mal les couleurs ; au-delà de huit bandes ou modes les derniers vont dans « altre » (autres). En passant la souris sur une heure le détail apparaît : QSO, points, nouveaux multiplicateurs, la répartition par bande/mode, run et S&P, les cumuls et, s'il y en a un, le log précédent à la même heure.
- Le graphique du bas, avec le même axe du temps : les **QSO**, les **points des QSO** ou le **score** cumulés (choix **Cumulato** (Cumulé)). La ligne pointillée se prolonge jusqu'à la fin du concours au rate des 60 dernières minutes.
- **Confronta con** (Comparer avec) : un log du même concours (en général celui de l'année précédente) dans le dossier des logs, ou **Altro file…** (Autre fichier…) ; il s'affiche en tirets, aligné par heures depuis le début, avec les QSO ou les points cumulés. **Togli** (Retirer) le masque.
- Les tableaux **Per banda** (Par bande) et **Per modo** (Par mode) : QSO, points, nouveaux multiplicateurs, part du total et QSO de la dernière heure.
- **Proiezione a fine contest** (Projection à la fin du concours) : début (l'heure pleine du premier QSO) et fin (d'après la durée du règlement, si la définition l'indique), rate moyen et actuel, combien de QSO en fin de concours au rate actuel et au rate moyen, et un score estimé avec les multiplicateurs actuels (en réalité ils augmentent encore : c'est une estimation prudente).
- **Obiettivo** (Objectif) : saisissez un nombre de QSO ou de points ; la fenêtre indique combien il en manque et quel rate il faut jusqu'à la fin, en le comparant au rate actuel. L'objectif reste enregistré.

**Punteggio (Score).** Tableau par bande avec QSO, points et une colonne pour chaque type de multiplicateur, puis les totaux, le score, la formule, (à partir de 50 MHz) les colonnes **Media pt** (Moy. pts) (points par QSO, avec le calcul du règlement) et **Media km** (Moy. km) (moyenne réelle de la distance, sans multiplicateurs ni points de bonus), les doublons, le rate sur les 10 et 100 derniers QSO et la durée.

**Bandmap e cluster (Bandmap et cluster).** Les spots de la bande actuelle des 30 dernières minutes, sur une règle de fréquences cliquable (chapitre 11).

**Mappa (Carte).** Trois vues, depuis le menu déroulant du panneau : **Locatori (VHF)** (Locators (VHF)), **Zone CQ** (Zones CQ), **Zone ITU** (Zones ITU). La vue de départ dépend du concours.

- Locators : carrés contactés en vert, cercles à 250, 500, 750 et 1000 km, une ligne pour chaque QSO (la plus longue, l'ODX, en jaune), le secteur du rotor, la station recherchée sous forme de petit carré violet, l'ODX écrit en bas. Votre locator doit être saisi dans Stazione.
- Zones : planisphère avec les zones contactées en vert et la zone de l'indicatif en cours en jaune ; en bas « zone lavorate: n/40 » (zones contactées : n/40) (ou n/90).

## 4. Ouvrir un concours et en-tête Cabrillo

### Nouveau concours

**File › Nuovo contest…** (Fichier › Nouveau concours…) ouvre la liste des concours. Dans la case **Cerca** (Rechercher) tapez une partie du nom ou du code Cabrillo. C'est un tableau, une ligne par concours : **Data** (Date : la prochaine fois qu'il se dispute), **Contest** (Concours), **Cabrillo / titolo EDI** (Cabrillo / titre EDI : le nom écrit dans le fichier du log), **Modi** (Modes), **Bande** (Bandes), **Ore** (Heures). Un clic sur le titre d'une colonne trie, un autre clic inverse ; par défaut l'ordre est par date, à partir d'aujourd'hui, et votre choix est conservé. Une date écrite normalement est celle qui a été publiée ; **≈** signifie qu'elle est calculée d'après la règle du concours (par ex. « deuxième week-end complet de mars »), donc à confirmer ; en italique, les concours dont on ne connaît que le mois (« giorno da fissare » (jour à fixer)) et, tout en bas, ceux dont on ne connaît qu'une édition déjà passée. En laissant la souris sur une ligne, le texte du règlement apparaît. À droite, on choisit le périmètre (**Tutti** (Tous), **HF**, **VHF / UHF / SHF**) et les dates (**Tutte le date** (Toutes les dates), **Solo date accertate** (Seulement les dates confirmées), **Prossimi 30 giorni** (30 prochains jours)). Les concours réservés aux stations d'un autre pays, ou dans lesquels on ne marque pas de points depuis votre pays, apparaissent **en gris** avec le motif à côté du nom (par ex. « in classifica solo stazioni in Germania » (au classement seulement les stations en Allemagne), « da fuori W/VE non si fanno punti » (hors W/VE pas de points)) ; le pays vient de l'indicatif dans **Stazione** (Station). Ils restent sélectionnables.

Au démarrage, le programme rouvre le dernier concours et le dernier log. Si un concours est ouvert sans log indiqué, le fichier est `CODICE_AAAA.yalog`.

**Les données de base avant de commencer.** Une fois le concours choisi avec **Avanti** (Suivant) (ou par double-clic), une fiche s'ouvre avec les données qui iront dans le Cabrillo ou dans l'EDI : indicatif, locator, zones, puissance, antenne, adresse, celles que ce concours met dans l'échange (province, section, IOTA, numéro de membre), bandes et modes, nom, e-mail, club, opérateurs, catégorie ou section EDI. Vous y trouvez déjà les valeurs utilisées la dernière fois dans ce concours, ou bien les valeurs générales ; **Rimetti i dati di Impostazioni › Stazione** (Remettre les données de Paramètres › Station) revient à ces dernières. Si vous changez l'indicatif (par ex. EA8/IC8XYZ), les zones sont recalculées. Le nom du fichier qui sera créé s'affiche sous le locator. **Apri il contest** (Ouvrir le concours) crée le log ; avec **Annulla** (Annuler), celui d'avant reste ouvert.

**File › Apri log…** (Fichier › Ouvrir un log…) ouvre un log `.yalog` existant : concours, indicatif, locator et catégorie redeviennent ceux avec lesquels il a été fait, car ils sont écrits dans le log.

Quand vous ouvrez un concours :

- si le mode actuel ne fait pas partie de ceux du concours, on passe au premier mode du concours ;
- si la bande n'appartient pas au concours, on passe sur une bande du concours ;
- les champs de l'échange et les colonnes du log suivent le règlement ;
- les données de l'en-tête et la catégorie reprennent les valeurs enregistrées pour ce concours.

### Le fichier du log

Le log `.yalog` est un fichier texte en ajout seul : chaque saisie, modification, suppression et QTC est une ligne écrite immédiatement sur le disque. Il s'appelle `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, par exemple `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (le « / » devient « - ») : deux logs du même concours, l'un depuis la maison et l'autre en portable, se distinguent par leur nom. Si vous corrigez l'indicatif ou le locator avec le log ouvert, le nom du fichier change aussi (pas en multi-opérateur). La première ligne contient les données de base du log. Les logs faits avec les versions précédentes gardent leur nom et reçoivent ces données la première fois que vous les ouvrez. Si le PC s'éteint, on perd au maximum le QSO en cours ; une ligne restée inachevée après un plantage est ignorée à la relecture. **File › Apri cartella dei log** (Fichier › Ouvrir le dossier des logs) ouvre le dossier.

### Données et catégorie de ce concours

**Impostazioni › Dati e categoria di questo contest…** (Paramètres › Données et catégorie de ce concours…) contient l'en-tête du Cabrillo, de l'EDI et du score en ligne. En haut, **Stazione in questo contest** (Station dans ce concours) : indicatif et locator utilisés seulement dans ce concours (par défaut ceux, généraux, de **Impostazioni › Stazione** (Paramètres › Station) ; par exemple un indicatif spécial ou un locator en portable). Dans le bandeau de la radio, avant la fréquence, apparaissent l'indicatif et le locator du concours ouvert. Ce sont les mêmes données que celles de la fiche qui s'ouvre avant un nouveau concours, et elles **appartiennent au log ouvert** : les modifier ne touche pas les autres logs ; celles qui sont identiques aux données générales suivent **Impostazioni › Stazione** si vous la modifiez.

| Case | Fonction |
|---|---|
| Nome, Email, Club (Nom, Email, Club) | en-tête du log |
| Operatori (multi-op) (Opérateurs) | indicatifs des opérateurs |
| Operatore (Opérateur) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistance) | NON-ASSISTED, ASSISTED (si vous utilisez cluster, RBN ou skimmer) |
| Banda (Bande) | ALL ou une seule bande (aussi VHF/UHF/SHF, ex. 20M, 2M, 432) |
| Potenza (Puissance) | HIGH, LOW, QRP (les limites sont dans le règlement) |
| Modo (Mode) | MIXED, CW, SSB, RTTY, DIGI, FM ; dans les concours à mode unique c'est de toute façon celui du concours qui s'applique |
| Trasmettitori (Émetteurs) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Station) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo (Durée) | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (uniquement si le règlement les prévoit) |

La catégorie sert aussi au multi-opérateur pour choisir les règles d'émission (chapitre 12). Avec l'overlay **CLASSIC** (CQ WW et CQ WPX), le programme calcule aussi tout seul le score Classic, à côté du score normal (chapitre 5, *Heures d'activité et pauses*) ; sans le mot CLASSIC dans la catégorie, il ne le calcule pas. Le Cabrillo porte la catégorie que vous avez choisie. Dans l'IOTA le mot DXPEDITION déjà enregistré est conservé.

**Log de station.** **File › Log di stazione** (Fichier › Log de station) ouvre le log de tous les jours, hors concours : un seul fichier, `STATION_log.yalog`, qui ne se termine jamais. Il n'a ni score, ni multiplicateurs, ni doublons. On saisit indicatif, reports, nom, QTH et notes ; sous les champs s'affiche « Mai collegato » (Jamais contacté), ou bien combien de fois et quand vous avez déjà contacté cette station.

**File › Copia questo contest nel log di stazione** (Fichier › Copier ce concours dans le log de station) ajoute les QSO du concours ouvert, en sautant ceux qui y sont déjà.

## 5. Saisir les QSO

### Le champ de l'indicatif et l'échange

Tapez l'indicatif : tout passe automatiquement en majuscules. À partir de 3 caractères, trois lignes apparaissent sous les champs :

1. pays, continent, zone CQ, distance en km et azimut ;
2. **DOPPIO su questa banda** (DOUBLON sur cette bande) (gris), ou **Nuovo moltiplicatore: …** (Nouveau multiplicateur : …), ou **Nuovo · n punti** (Nouveau · n points). L'indicatif se colore comme dans N1MM : **vert** s'il vaut au moins deux multiplicateurs différents (par ex. zone CQ et pays), **rouge** s'il en vaut un, barré si c'est un doublon ;
3. avec QRZ.com activé, nom, ville, locator, QSL manager et LoTW (chapitre 13).

Les champs de l'échange changent selon le concours et, si le règlement le prévoit, selon l'indicatif (ex. W/VE ou DX). Dans la ligne de saisie, après l'indicatif, vient d'abord ce que vous envoyez : **RST tx** (modifiable, par exemple dans un QSO mixte CW/SSB) et en gras le **numéro** et les autres données envoyées quand le concours les prévoit ; puis ce que vous recevez (**RST rx**, numéro, locator, multiplicateur). Le champ RST se remplit tout seul avec 599 (59 en phonie) et suit le changement de mode : en passant de CW à SSB, 599 devient 59 et inversement (un report écrit par vous, autre que 59/599, reste). Les champs de zone CQ et ITU se remplissent à partir du cty.dat ; si vous corrigez la zone, votre valeur est conservée. La call history remplit les champs vides avec l'échange déjà connu. Une valeur proposée par le programme (call history, zone, IOTA, locator) est **en gris et en italique** tant que vous ne la confirmez pas avec Espace, Tab ou Entrée dans le champ, ou que vous ne la réécrivez pas : vous distinguez ainsi ce que vous avez entendu de ce que le programme attend. L'enregistrement n'est pas bloqué ; si vous changez l'indicatif, une valeur non confirmée est mise à jour ou retirée.

**Se déplacer entre les champs.** Espace ou Tab : champ suivant ; vers l'avant, le champ RST déjà rempli est sauté. Shift+Tab : champ précédent.

**Chiffres abrégés.** Avec **Numeri abbreviati** (Chiffres abrégés) activé (par défaut, chapitre 15) vous pouvez taper dans le numéro de série N = 9, T ou O = 0, A = 1 : « 1TN » devient 109 pendant la frappe. Le log enregistre les chiffres.

### Entrée : ESM ou style CT/QARTest

Il se choisit dans **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Paramètres › Radio, manipulateur et audio… › Touche Entrée). Par défaut c'est ESM.

Pour l'activer et le désactiver pendant le trafic, il y a le bouton **ESM** à côté de RUN : vert = activé. Avec ESM activé, les boutons F qui partiront au prochain Entrée ont une bordure. Il fonctionne en CW, RTTY et phonie.

**ESM (comme dans N1MM)**, en RUN :

| Situation | Entrée fait |
|---|---|
| champ de l'indicatif vide | F1 (CQ) |
| indicatif en doublon | F6 (QSO B4) |
| échange incomplet | F5 + F2 (son indicatif et l'échange) et focus sur le champ suivant |
| vous avez déjà répondu à cet indicatif et le curseur est sur l'échange, encore vide | F8 (AGN) : demande de répéter |
| échange complet | F3 (TU) et enregistre le QSO |
| échange complet, mais vous avez corrigé l'indicatif après la réponse | F5 + F3 (indicatif correct et TU) et enregistre le QSO |

En S&P :

| Situation | Entrée fait |
|---|---|
| champ de l'indicatif vide | rien |
| échange incomplet | F4 (mon indicatif) et focus sur le champ suivant |
| échange complet | F2 (échange) et enregistre |

En phonie, F5 + F2 sont deux messages vocaux l'un après l'autre, PTT maintenu.

**Style CT/QARTest** : Entrée enregistre le QSO quand l'échange est complet ; Inser = son indicatif et l'échange ; + = F3 (TU) et enregistre.

La touche **Inser** envoie « son indicatif + échange » également en mode ESM.

### Contrôles avant l'enregistrement

Avant d'enregistrer, le programme contrôle les champs :

| Champ | Contrôle |
|---|---|
| Locator | 6 caractères (ou 8 ; 4 là où le règlement l'admet), valide |
| Carré de 4 caractères | valide (ex. JN61) |
| Numéro de série | chiffres uniquement, 5 au maximum |
| Zone CQ | 1–40 |
| Zone ITU | 1–90 |
| Champ avec liste | la valeur figure dans la liste admise (provinces, États, sections…) |

Dans les concours UBA (UBA DX, PSK63, Spring, ON Contest), une **section UBA qui n'est pas dans la liste** ne bloque pas : le QSO est enregistré tel qu'il est écrit et sous les champs apparaît « ⚠ sezione … non in elenco — accettata come scritta » (section … pas dans la liste — acceptée telle qu'écrite) ; le QSO figure aussi parmi les QSO à revoir (File › Verifica del regolamento (Fichier › Vérification du règlement)). « XXX » (non-membres) est dans la liste : aucun avertissement, mais dans l'UBA DX il ne compte pas comme multiplicateur. Les indicatifs spéciaux belges (OR, OS, OQ, OP0…) comptent comme un préfixe à part, calculé comme dans le WPX (OR50UBA → OR50, OS0S → OS0).

Si un champ n'est pas correct, le QSO n'est pas enregistré : le message indique ce qui ne va pas et le focus va sur le champ. **Ctrl+Entrée** enregistre quand même.

Viennent ensuite les **avertissements souples**, les erreurs les plus fréquentes lors du contrôle des logs :

- indicatif absent des bases de données, avec des indicatifs semblables présents (« forse … » (peut-être …)) ;
- locator différent de celui connu pour cet indicatif (hors concours VHF ; en VHF voir plus bas) ;
- numéro de série bien plus élevé que ceux reçus dans les deux dernières heures (il faut au moins 10 QSO).

- IOTA : référence qui n'existe pas dans la liste, d'un autre pays DXCC que l'indicatif, ou différente de celle connue pour cet indicatif (d'après le log, la call history, un spot du cluster ou le pays).

Au premier Entrée l'avertissement apparaît (en jaune, avec « Invio di nuovo per registrare » (Entrée à nouveau pour enregistrer)) ; au second Entrée le QSO est enregistré.

**Concours VHF : locator à confirmer.** Dans les concours avec échange de locator (à partir de 50 MHz), si le locator reçu ne correspond pas à celui du QSO précédent avec la même station dans ce log, de la call history ou des bases de données (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), une petite question apparaît avant l'enregistrement, par exemple « JN61FW atteso (call history): registro JN61FX? » (JN61FW attendu (call history) : enregistrer JN61FX ?). **Entrée** = Oui, le QSO est enregistré avec le locator écrit ; **Esc** = Non, on revient au champ du locator pour le corriger. Si la station est connue dans plusieurs carrés et que le locator écrit est l'un d'eux, il ne demande rien. Les distances inhabituelles ne sont pas signalées pendant le trafic, seulement dans la vérification du règlement.

### IOTA : groupe et multiplicateur dans l'autre mode

Dans les concours avec le champ IOTA (RSGB IOTA) :

- quand le champ contient une référence, la première ligne sous les champs affiche **référence · nom du groupe** (par ex. « EU-017 · Eolie (Aeolian) Islands ») ; il faut la liste IOTA dans le dossier `dati` (chapitre 2) ;
- une fois l'indicatif saisi, le champ IOTA vide se remplit tout seul avec la référence attendue : d'abord celle du log du concours, puis la call history, puis le dernier spot du cluster avec la référence dans le commentaire, enfin le pays DXCC s'il correspond à un seul groupe IOTA (par ex. G = EU-005). Si vous la corrigez, la vôtre reste ;
- en jaune les avertissements : référence inexistante, d'un autre pays DXCC, différente de celle attendue ;
- dans les concours où le même multiplicateur compte par bande **et par mode** (IOTA : CW et SSB), si la référence est contactée dans un mode et pas dans l'autre, il apparaît par exemple « IOTA EU-005 lavorata in CW su 20 m, manca in SSB » (IOTA EU-005 contactée en CW sur 20 m, manque en SSB) : c'est le moment de demander un QSY en phonie, ou de s'en souvenir quand la station passe en SSB.

### Commandes dans le champ de l'indicatif

Tapez puis appuyez sur Entrée :

| Saisie | Effet |
|---|---|
| une fréquence en kHz (ex. `14025.3`) | QSY sur cette fréquence |
| une fréquence inférieure à 1000 (ex. `025.3`) | QSY dans la même bande : les MHz actuels sont conservés |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | changement de mode |

### Doublons, multiplicateurs et score

Le score est recalculé automatiquement à chaque QSO, modification ou suppression. Les doublons restent dans le log avec « (dupe) » et valent zéro.

**Stations /MM dans le CQ WW (CW, SSB et RTTY).** Les maritimes mobiles n'ont pas de pays : elles ne valent que comme multiplicateur de zone, jamais comme pays, sans avertissement. La zone est celle que vous recevez (celle de l'indicatif d'origine n'est pas proposée et n'est pas comparée avec cty.dat) ; les points se comptent d'après le continent de cette zone (I2XYZ/MM en zone 15 vaut 1 point pour un Italien, pas zéro comme le même pays). Les zones à cheval sur deux continents (20, 28, 40) et une /MM sans zone comptent comme autre continent. Dans le WPX, /MM ne change pas le préfixe. Le numéro de série envoyé est le plus élevé déjà envoyé + 1, il ne se répète donc pas après une suppression. Unique ou à partir de 001 sur chaque bande, c'est le règlement du concours qui le décide (IARU R1 VHF/UHF/µW et presque tous les concours VHF aux km : par bande ; Field Day di Ferragosto : unique) : le choix se lit dans **Impostazioni › Dati e categoria di questo contest** (Paramètres › Données et catégorie de ce concours), ligne « Progressivo » (Numéro de série).

### Corriger le log

| Action | Comment |
|---|---|
| Modifier un QSO | double-clic sur la ligne, ou **Modifica › Modifica QSO selezionato (o l'ultimo)** (Édition › Modifier le QSO sélectionné (ou le dernier)) |
| Supprimer un QSO | Suppr sur la ligne, ou **Modifica › Cancella QSO selezionato** (Édition › Supprimer le QSO sélectionné) |
| Annuler la dernière modification | **Ctrl+Shift+Z**, ou **Modifica › Annulla ultima modifica al log** (Édition › Annuler la dernière modification du log) |
| Effacer la ligne de saisie | **Alt+W** |

La fenêtre **Modifica QSO** (Modifier le QSO) :

| Case | Fonction |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Heure UTC (aaaa-mm-jj hh:mm:ss)) | heure du QSO |
| Frequenza (kHz) (Fréquence (kHz)) | la bande est recalculée à partir de la fréquence |
| Modo (Mode) | mode du QSO |
| Nominativo (Indicatif) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Reçu : RST, Reçu : Locator, …) | une case pour chaque élément de l'échange du concours (comme les champs séparés de l'ADIF : RST_RCVD, SRX, GRIDSQUARE…) ; si le QSO a des valeurs en plus, **Ricevuto: altro** (Reçu : autre) apparaît |
| RST inviato (RST envoyé) | si vous le changez sans toucher à l'échange envoyé, l'échange est mis à jour aussi (RST_SENT dans l'ADIF) |
| Progressivo inviato (Numéro de série envoyé) | si vous changez le numéro sans toucher à l'échange envoyé, l'échange est lui aussi mis à jour |
| Scambio inviato (Échange envoyé) | tel qu'il apparaît dans le Cabrillo (ex. 599 015) |

On modifie une copie : le QSO du log ne change qu'avec OK. L'annulation vaut pour les saisies, modifications et suppressions faites depuis l'ouverture du log. **Non contare (X-QSO)** (Ne pas compter) : la case de la fenêtre de modification (clic droit sur la ligne), ou l'entrée du menu Modifica, garde le QSO dans le log avec 0 point et sans multiplicateurs ; la ligne affiche « (non conta) » et dans le Cabrillo il sort comme `X-QSO:`, ainsi le correspondant n'est pas « absent du log ». La station peut être recontactée. Les lignes `X-QSO:` d'un Cabrillo importé ne comptent pas non plus. Dans les fichiers EDI, qui n'ont pas d'X-QSO, le QSO sort avec 0 point.

### Heures d'activité et pauses (Ctrl+O)

De nombreux règlements limitent les heures d'activité de l'opérateur unique : CQ WPX 36 heures sur 48, WAE 36 sur 48, ARRL 10 m 36 sur 48, Sweepstakes 24 sur 30 (toutes les stations), ARRL RTTY Roundup 24 sur 30 avec au plus deux pauses, NAQP 10 sur 12, IOTA 12 sur 24 dans la catégorie 12 heures, CQ WW et WPX « Classic » 24 sur 48, VHF « 6 heures » en au plus deux périodes. CQ WW, ARRL DX et IARU HF n'ont pas de limite. **Visualizza › Ore di attività e pause** (Affichage › Heures d'activité et pauses) (Ctrl+O) montre, pour la catégorie choisie dans *Dati e categoria di questo contest* (Données et catégorie de ce concours) :

- les règles : heures maximales, pause minimale, nombre maximal de pauses ou de périodes, règle des 10 minutes et changements de bande par heure en multi, avec la source dans le règlement (les limites pas encore confirmées sont marquées comme provisoires) ;
- en grand les heures utilisées, celles qui restent (vert, orange sous les 30 minutes, rouge quand elles sont épuisées), la pause en cours et combien de pause vous devez encore faire pour arriver à la fin ;
- la ligne du temps du concours : activité en bleu, pauses valides en vert, trous trop courts (qui comptent comme activité) en orange, pauses déclarées au-dessus de la barre, « maintenant » en rouge ;
- la liste des intervalles sans QSO, avec ceux qui valent comme pause et ceux qui non ;
- les conseils : à quelle heure les heures s'épuisent si vous opérez sans vous arrêter, combien de pauses restent, les heures de la journée avec le moins de QSO jusqu'ici (les meilleures pour s'arrêter).

**Comment on compte.** Comme le font les log checkers, chaque minute avec au moins un QSO (ou un QTC dans le WAE) est de l'activité ; une série de minutes sans QSO n'est une pause valide que si elle atteint la durée minimale, sinon elle compte comme activité. Entre deux QSO laissez donc une minute de plus que le minimum : pour une pause de 60 minutes, après un QSO à 12:00 le suivant à 13:01 ou après (12:00 → 13:00 ne laisse que 59 minutes libres). Le temps avant le premier QSO et après le dernier est de la pause ; dans le Stew Perry ces minutes comptent aussi comme activité si le trou est plus court que 30 minutes. Dans l'ARRL RTTY Roundup seules les deux pauses les plus longues comptent. Si vous dépassez la limite, le programme indique à partir de quelle heure et combien de QSO risquent de ne pas compter (beaucoup de règlements ne comptent que les premières heures). Ce n'est qu'un avertissement : vous pouvez continuer à enregistrer et les QSO en plus restent dans le log et dans le score (même dans le Sweepstakes, 24 heures sur 30) : c'est le log checker qui décide.

**Score Classic.** Si la catégorie contient l'overlay CLASSIC (CQ WW, CQ WPX), sous le score apparaît « Classic (prime 24 h di attività) » (Classic (24 premières heures d'activité)) avec le score des seules 24 premières heures d'activité, comptées comme ci-dessus avec des pauses d'au moins 60 minutes : le règlement dit que, si le log en a davantage, seules les 24 premières comptent. Si vous les avez dépassées, la ligne indique à partir de quelle heure les QSO ne comptent pas pour le Classic ; le score normal reste celui de tout le log. La même ligne figure dans le récapitulatif et dans la vérification du règlement.

**FT4 Field Day, catégories 12 heures.** Dans « Durée », choisis 12-HOURS : le programme compte de lui-même les 12 heures d'horloge UTC qui ont le plus de points, même non consécutives ; à côté du score tu lis par exemple « (12/20 h) ».

**Pauses déclarées.** « Inizio pausa » (Début de pause) et « Fine pausa » (Fin de pause) marquent la pause que vous êtes en train de faire ; « Aggiungi pausa… » (Ajouter une pause…) en écrit une à la main (`gg/mm hh:mm - gg/mm hh:mm`, ou seulement `hh:mm - hh:mm`, avec une note après le point-virgule). Le programme indique si elle est valide, trop courte ou si elle contient un QSO. Ce sont toujours les minutes sans QSO du log qui comptent : déclarer la pause sert à la suivre. Le début du concours se déduit du règlement et du premier QSO ; avec « Cambia inizio… » (Changer le début…) vous le choisissez vous-même. **QSO d'essai.** À l'heure de début, si le log contient peu de QSO (30 au maximum) faits dans les trois heures précédentes, le programme demande s'il faut les archiver et repartir de 001 ; une copie complète du log reste dans le dossier des logs, dans un fichier `.prova-….yalog`. La fenêtre ne prend pas le focus, vous pouvez donc continuer à écrire. Si le règlement n'indique pas l'heure, la question n'apparaît qu'après l'avoir choisie avec « Cambia inizio… ».

**CQ Bande Basse Italia, 160 m.** Le règlement autorise au maximum 10 minutes à partir du premier QSO sur 160, puis 10 de pause ; un QSO sur une autre bande ferme la session. À côté de l'horloge se trouve le compte à rebours (« 160 m : jusqu'à 18:42 » ou « 160 m : pause jusqu'à 18:53 »), avec un avertissement 2 minutes avant la fin. Un QSO pendant la pause peut être enregistré, mais le programme avertit. Le numéro MDXC reçu s'écrit dans le troisième champ : il vaut 10 points (20 pour IQ et IY).

Quand il reste 30 puis 10 minutes d'activité, et quand elles sont épuisées, un avertissement apparaît dans la barre du bas (on le désactive dans la même fenêtre).

**Horloge.** Au démarrage le programme demande l'heure à un serveur NTP (pool.ntp.org, puis time.google.com) et avertit si l'horloge du PC se trompe de plus de 2 secondes, en indiquant de combien : elle doit être corrigée dans Windows avant le concours, car les heures des QSO viennent du PC. L'heure du PC n'est pas modifiée. Le contrôle se désactive, ou se refait tout de suite, dans la fenêtre des heures d'activité ; s'il n'y a pas de réseau ou si le port UDP 123 est fermé, il ne se passe rien.

### Vérification du règlement et QSO à revoir

**File › Verifica del regolamento** (Fichier › Vérification du règlement) contrôle le log avant l'envoi : catégorie, puissance envoyée dans l'échange au-dessus du maximum de la catégorie (ARRL DX hors W/VE : « Potenza inviata 1000 W, categoria LOW (max 100 W) » (Puissance envoyée 1000 W, catégorie LOW (max 100 W))), QSO non admis ou hors segment, heures d'activité et pauses, score Classic s'il est déclaré, règle des 10 minutes et changements de bande en multi, numéros de série qui n'augmentent pas, où et quand envoyer le log. En dessous figure la liste des **QSO da rivedere** (QSO à revoir), un par ligne avec le motif :

- indicatif absent de MASTER.SCP (pour /P, /MM et similaires, l'indicatif d'origine compte aussi) : « unico, non in MASTER.SCP » (unique, pas dans MASTER.SCP) si vous ne l'avez contacté qu'une fois, sinon combien de fois ;
- sans MASTER.SCP chargé, tous les indicatifs uniques ;
- zone CQ ou ITU différente de celle attendue : d'après la call history, ou d'après cty.dat dans les pays à zone unique (pour les USA, le Canada, la Russie d'Asie, l'Australie, le Brésil et les autres pays à plusieurs zones, seulement d'après la call history). Les /MM du CQ WW ne sont pas comparées.
- concours VHF : distance au-delà du maximum plausible pour la bande et le mode, « spesso un locatore copiato male » (souvent un locator mal copié). Maximums en phonie et CW : 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 et 9 cm 1000, 6 et 3 cm 900, 24 GHz 600, ondes millimétriques 400–200 ; en FT8/FT4 et meteor scatter (MSK144, JT6M, FSK441) un peu plus (2 m : 2500 et 2400 km). Le 6 m (Es, F2) n'est pas contrôlé.
- ARRL 160 m : section ARRL/RAC qui ne correspond pas à la zone de l'indicatif (par ex. W1ABC qui passe STX ; KH6 = PAC, KL7 = AK, KP4 = PR ou VI, VE3 = ONE/ONN/ONS/GH). Pendant le QSO, le même avertissement apparaît sous les champs (« — accettata come scritta » (acceptée telle qu'écrite)) et le QSO est enregistré tel quel : aux USA on peut trafiquer hors de sa propre zone, le portable « W1ABC/5 » vaut pour la zone 5.
- valeur acceptée hors de la liste (par ex. « sezione QQQ non in elenco » (section QQQ pas dans la liste) dans les concours UBA, ou un powiat du SP DX RTTY qui n'est pas dans la liste officielle).
- zone, province, section, île ou locator différents de ceux que la même station a passés dans les autres QSO : « Zone 04, dans les autres QSO 05 » ;
- indicatif contacté une seule fois et presque identique à un autre contacté plusieurs fois : « semblable à K5ZD, contacté 3 fois ».

**ARRL 10 m, échange mixte.** W/VE et XE (ainsi que KH6 et KL7) passent l'État ou la province, les DX un numéro de série. Si un DX passe un sigle ou un W/VE/XE passe un nombre, le QSO est enregistré tel qu'écrit, avec un avertissement sous les champs (« … — accettato come scritto » (… — accepté tel qu'écrit)) qui ne bloque pas ; la vérification du règlement indique combien il y en a. Le QSO vaut ses points ; un nombre à la place de l'État ne donne pas de multiplicateur, alors que pour un DX le multiplicateur vient de toute façon de l'indicatif.

Un **double-clic** sur une ligne ouvre **Modifica QSO** (Modifier le QSO) ; après OK la liste se met à jour. Les indicatifs justes restent tels quels : la liste sert à les revérifier, elle ne supprime rien.

Dans le WAE suit la liste des **QTC da rivedere** (QTC à revoir), une ligne par série : heure hors de la période du concours ; indicatif d'une ligne reçue absent de MASTER.SCP (s'il est chargé) ; série incomplète (moins de lignes que déclaré dans « n/m ») ou ligne sans heure, indicatif ou numéro ; numérotation de vos propres séries sautée, répétée ou à rebours, et série de la même station reçue deux fois ; plus de 10 QTC avec la même station ; QSO rapporté à la station elle-même ; QTC dans le sens non admis (EU-EU, ou DX-DX en CW/SSB).

## 6. Macros F1–F12

Les touches F1–F12 (ou les boutons à droite de la ligne de saisie) envoient la macro du mode actuel : CW, RTTY (aussi PSK et les autres modes numériques) ou le message vocal en SSB, FM et AM. Le libellé de la macro s'affiche sur le bouton.

**Clic droit sur un bouton** : **Macro e messaggi vocali** (Macros et messages vocaux) s'ouvre directement sur le champ de cette touche et de ce mode.

### Macros par défaut

| Touche | CW | RTTY | SSB (libellé) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Échange) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (Mon indicatif) |
| F5 | `!` | `!` | Suo call (Son indicatif) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Variables

| Variable | Devient |
|---|---|
| `*` ou `{MYCALL}` | votre indicatif |
| `!` ou `{CALL}` | l'indicatif du champ |
| `#` ou `{NR}` | le numéro de série à envoyer (3 chiffres) |
| `{EXCH}` | l'échange à envoyer selon le concours |
| `{LOC}` | votre locator |
| `{WIPE}` | n'émet pas : efface la ligne de saisie |
| `{SPOT}` | n'émet pas : envoie au cluster le spot de l'indicatif du champ sur la fréquence actuelle |
| `{LOG}` | enregistre le QSO après le message, en CW, RTTY et phonie. Avec un échange incomplet, il n'émet pas et avertit ; avec le champ indicatif vide, il envoie seulement le message |
| `<` et `>` (CW uniquement) | vitesse +2 ou −2 WPM à partir de ce point ; en fin de message, retour à la vitesse précédente |
| `{CR}` (RTTY uniquement) | retour à la ligne à cet endroit |

En CW, 599 devient toujours 5NN ; dans le numéro de série, les zéros et les neuf sont abrégés selon **Numeri tagliati in CW** (Chiffres abrégés en CW) (chapitre 15). Les zones et les autres champs restent toujours en chiffres : dans le CQ WW on envoie « 5NN 15 », même quand le numéro de série du QSO est le même nombre que la zone. Dans l'ARRL DX hors W/VE, la puissance est envoyée exactement comme vous l'écrivez dans *Potenza (W)* (Puissance (W)) des données de la station (« 5NN 100 », « 5NN 1000 ») : pas de 1K ou KW automatique ni de nombres abrégés ; si vous préférez « KW » ou « 1TT », écrivez-les dans les macros.

Les macros fournies n'ont pas `{LOG}` : pour l'utiliser, écrivez-le à la fin du message de salutation, par exemple F3 = `TU * {LOG}`. Avec ESM activé, le QSO n'est tout de même enregistré qu'une seule fois.

### Retour à la ligne automatique en RTTY

Dans la section RTTY de la fenêtre des macros se trouve **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Retour à la ligne automatique — Retour à la ligne avant et après chaque macro RTTY (recommandé)), activée par défaut. Chaque macro commence sur une nouvelle ligne et se termine par un retour à la ligne, comme dans MMTTY et les logiciels de concours : le correspondant voit chaque passage sur sa propre ligne. Désactivée, seul le texte suivi d'une espace est émis.

### Importer les macros de N1MM

**File › Importa › Macro N1MM (.mc)…** (Fichier › Importer › Macros N1MM (.mc)…) lit un ou plusieurs fichiers `.mc`. Les touches F1–F12 de la première section (RUN) sont utilisées ; les macros S&P qui suivent ne sont pas lues. Le groupe est déterminé ainsi : fichiers avec WAV ou « SSB » dans le nom → messages vocaux ; « Digi » ou « RTTY » dans le nom, ou `{TX}` dans le texte → RTTY ; sinon CW. Les variables de N1MM sont converties (`{SENTRST}` → 599, `#` → `{NR}`) ; celles que YA-CONTEST ne connaît pas sont supprimées.

## 7. CW

### Émission

Le manipulateur se choisit dans **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Paramètres › Radio, manipulateur et audio › Manipulation CW) :

| Choix | Mode d'émission |
|---|---|
| none | aucun manipulateur |
| winkeyer | WinKeyer sur le port choisi ; vitesse, poids et temporisations du PTT viennent de YA-CONTEST |
| dtr / rts | ligne DTR ou RTS d'un port série (y compris celui du CAT, avec le pont interne) |
| audio | tonalité CW vers l'entrée audio de la radio, qui reste en USB/AM/FM |
| cat | la CW est générée par la radio via CAT, si Hamlib le permet |

Avec DTR/RTS, si le PTT utilise la même ligne que le manipulateur, aucun PTT séparé n'est utilisé.

**Vitesse.** PgPréc / PgSuiv : ±2 WPM, appliqué immédiatement au manipulateur aussi (de 10 à 60 WPM). La vitesse est enregistrée. Dans les macros, `<` et `>` la modifient sur une portion.

**CW via CAT.** La vitesse de YA-CONTEST va aussi au manipulateur de la radio, s'il accepte la commande ; sinon, c'est celle réglée sur la radio qui reste. Les **Yaesu** (ex. FTDX10, FT-891) n'émettent que des mots entiers : ce que vous tapez sur le clavier CW part à l'espace, ou après une courte pause, et chaque mot attend la fin du précédent. Les Icom, Kenwood et Elecraft acceptent aussi une lettre à la fois. **Clavier CW via CAT** (Paramètres › Radio, manipulateur et audio) permet de choisir : automatique, lettre par lettre, par mots entiers. Si quelque chose ne va pas, activez **Journal détaillé** : le fichier `dettaglio.log` dans le dossier de diagnostic indique ce qui est parti, quand et avec quelle erreur.

**Poids.** **Peso del CW** (Poids de la CW) : 50 = normal (trait = 3 points), plus élevé = signes plus lourds, de 25 à 75. S'applique à DTR/RTS, WinKeyer et audio.

**Esc** arrête immédiatement l'émission, où que soit le focus.

Le texte émis apparaît en rouge dans le panneau **Testo ricevuto** (Texte reçu), sur une nouvelle ligne, **caractère par caractère au fur et à mesure de l'émission** (avec WinKeyer et avec le manipulateur sur DTR/RTS ; avec la CW via CAT tout au départ), quand le panneau est visible (CW avec le décodeur activé). Si vous interrompez avec **Esc**, vous voyez jusqu'où l'émission est allée.

### Clavier CW (Ctrl+K ou Alt+K)

En CW uniquement. **Ctrl+K** ou **Alt+K** ouvre la petite fenêtre **Tastiera CW** (Clavier CW) :

- à l'ouverture le PTT est activé (après le contrôle du multi-opérateur et de l'amplificateur) ;
- chaque caractère tapé part immédiatement (avec la CW via CAT des Yaesu, chaque mot) ; effacer ne rappelle pas ce qui a déjà été émis ;
- **Entrée**, ou à nouveau **Ctrl+K** / **Alt+K**, ferme la fenêtre après le dernier caractère en file d'attente et relâche le PTT ;
- **Esc** arrête immédiatement l'émission et ferme, même pendant l'attente du dernier mot ;
- le texte envoyé apparaît en rouge dans le Testo ricevuto, au fur et à mesure de l'émission.

En RTTY, **Ctrl+K** / **Alt+K** place en revanche le curseur dans la zone de texte libre (voir le chapitre RTTY).

Un manipulateur CW configuré est nécessaire ; dans un autre mode le programme indique « Tastiera CW: passa prima in CW » (Clavier CW : passez d'abord en CW).

### Réception : décodeur et cascade

Avec **Decodificatore CW** (Décodeur CW) activé (par défaut), en mode CW le panneau **Testo ricevuto** affiche le texte décodé à partir de l'entrée audio de la radio, avec au-dessus la **cascade horizontale**. Le décodeur provient de CWKey d'IZ0JNY.

- Le décodeur s'accroche au signal à l'intérieur du filtre CW lu depuis la radio (si la radio ne le communique pas, celui indiqué dans **Filtro CW della radio** (Filtre CW de la radio), par défaut 500 Hz) autour du **Pitch CW** (Tonalité CW) (par défaut 600 Hz) et le suit.
- **DeepCW** (réseau neuronal d'e04, portage d'IZ0JNY) copie bien mieux les signaux faibles et affectés de QSB, avec environ 2 secondes de retard sur le texte ; vitesse et accrochage restent ceux du décodeur classique. Il n'est pas présent dans le paquet pour Windows 7.
- La ligne d'état du panneau indique la vitesse (avec « ~ » tant qu'il n'est pas accroché), la fréquence décodée, la tonalité, le SNR et si DeepCW est actif.

**La cascade CW.** Le temps défile de gauche à droite (le présent à droite), la fréquence est à la verticale. La bande du signal décodé est mise en évidence et les lettres décodées apparaissent en dessous, alignées sur les signes.

| Souris | Effet |
|---|---|
| clic sur une trace | avec la radio connectée, la radio se cale sur le signal, qui tombe sur le pitch (battement nul) ; sans radio, le décodeur se déplace sur cette fréquence |
| clic droit sur une trace | split : la fréquence d'émission va sur le signal cliqué, la réception reste où elle est ; clic droit sur la ligne du pitch = split coupé |
| molette | secondes visibles (de 3 à 20) : moins de secondes = défilement plus rapide et signes plus larges |
| Ctrl + molette | intensité |
| Shift + molette | blanc des signaux forts : à 0 l'échelle s'arrête au vert |

Le menu déroulant dans le titre du panneau choisit les secondes visibles : 3, 5, 8, 10, 15, 20 s (par défaut 10) ; le choix est conservé.

Le texte décodé n'affiche pas les heures ; avec les heures UTC, il est écrit dans le fichier `log/decodifica_AAAAMMGG.txt`.

**Indicatifs depuis le décodeur.** Le programme lit le texte décodé et en tire l'indicatif même quand il arrive « collé », comme avec les vrais signaux : dans « CQCQW3RJ W3R J W3RJ » il détache le CQ collé devant, recolle les morceaux coupés (« W3R J » → W3RJ) et garde la forme répétée le plus souvent. Un indicatif est valable s'il est arrivé deux fois ou après CQ, TEST, DE ou QRZ ; le MASTER.SCP, la call history et le log le confirment (un indicatif que les bases ne connaissent pas doit être à la fois répété et après CQ). Quand il est reconnu, l'indicatif devient **vert** dans le texte reçu (le clic sur « CQCQW3RJ » met W3RJ dans le champ), sous le champ et en haut du check partial apparaît **« Dal decodificatore: W3RJ (CQ) »** (Depuis le décodeur) (clic = dans le champ) et dans la bandmap naît un spot **SKM** sur sa fréquence. En **S&P**, si le champ indicatif est vide, l'indicatif y va tout seul (case **Nominativo dal decodificatore** (Indicatif depuis le décodeur), activée par défaut ; jamais pour un doublon) ; en **RUN** le champ n'est pas touché : un clic suffit. Après un QSY de plus de 150 Hz tout recommence.

**Skimmer audio (bande passante du récepteur).** Avec la case activée (par défaut), le même audio de la radio va aussi à un skimmer qui décode **ensemble toutes les CW dans le filtre** (de 200 à 3200 Hz de note, jusqu'à 8 signaux, les plus forts d'abord, séparés même de 70 Hz seulement), pas seulement celle sur le pitch. Les indicatifs qui lancent **CQ ou TEST** (par ex. « CQ IZ0JNY », « TEST IZ0JNY ») ou qui se répètent vont dans la bandmap comme spots **SKM** (losange bleu clair, « SKM nn wpm »), à la vraie fréquence : dial + (note − pitch), inversé en CW-R. Pour en voir davantage, mieux vaut un filtre large (2,4–3 kHz) : le filtre dédié par défaut en CW est de 600 Hz, on l'élargit avec Ctrl+Shift+F ou dans les paramètres (chapitre 10) ; pendant l'émission le skimmer n'écoute pas et il repart à chaque QSY. La ligne d'état du panneau indique combien de canaux sont ouverts et combien de spots il a donnés. Il tient bien les signaux propres à partir d'environ 5 dB au-dessus du bruit dans 500 Hz (environ 10 dB dans son canal de 31 Hz), même à 38 WPM ; avec du QRM, un fort QSB ou une manipulation manuelle irrégulière il peut perdre ou mal lire des caractères, c'est pourquoi seul compte ce qui se répète ou suit CQ/TEST.

**Décodage guidé par MASTER.SCP et la call history.** Avec la case activée par défaut (Impostazioni › Radio, keyer e audio (Paramètres › Radio, manipulateur et audio), valable pour la CW et le RTTY), les indicatifs du décodeur et des skimmers sont comparés avec ceux qu'on s'attend à entendre : MASTER.SCP/Master.dta, call history, indicatifs déjà dans le log et ceux de la band map (ces deux derniers pèsent davantage). La comparaison tient compte des erreurs typiques du mode : en CW points et traits inversés, perdus ou en trop (E↔T, S↔H, H↔5), un E ou un T parasite devant ou derrière, un caractère coupé en deux ou deux fusionnés (W → AT), un caractère non reconnu « * » ; en RTTY le changement lettres/chiffres perdu (DLQABC → DL1ABC) et les bits erronés du code ; dans les deux, les mots collés par l'espace perdu (« DL1ABCTEST »). Plusieurs copies du même indicatif avec des erreurs différentes s'additionnent. Les règles : un indicatif lu qui est déjà dans une liste **n'est pas changé** sauf preuves beaucoup plus fortes ; un indicatif de forme correcte mais absent de toute liste (une **nouvelle station**) reste tel quel, avec le **« ? »**, et n'est corrigé que si le candidat est déjà dans le log ou dans la band map ; un texte qui n'est pas un indicatif (« TDL1ABC », « W*WP ») n'est corrigé que si le candidat est clairement le plus probable. Le **texte reçu n'est jamais réécrit** : la fenêtre garde le texte décodé ; la proposition « Dal decodificatore: DL1ABC (CQ · letto TDL1ABC) » (Depuis le décodeur : DL1ABC (CQ · lu TDL1ABC)) montre le texte lu à côté ; un indicatif **incertain** apparaît avec le **« ? »** et plus pâle, et en S&P il ne va tout seul dans le champ que s'il est arrivé identique plusieurs fois sans corrections (nouvelle station), jamais s'il s'agit d'une correction incertaine ; dans la band map un spot SKM incertain est en italique avec « ? » et « forse … » (peut-être …, l'alternative la plus probable), un spot corrigé porte « letto … » (lu …) dans le commentaire. En RTTY, les indicatifs appelés après CQ/TEST/DE/QRZ ou répétés (y compris dans les mots { } du Repeat Match) sont mis en évidence et proposés comme en CW, mais le champ ne se remplit pas tout seul. Dans les concours qui interdisent les bases de données (par ex. WRTC), seuls les indicatifs du log sont utilisés. Mesures au banc (`YaBench calls`, audio synthétique avec de vrais indicatifs de MASTER.SCP, un sur cinq retiré de la liste comme nouvelle station) : indicatifs justes en CW de 52 à 55 % (58 % avec la band map), en RTTY avec DeepRTTY de 66 à 68 % (73 % avec la band map ; à −12 dB de 24 à 34 %, 48 % avec la band map), aucun indicatif juste changé en faux et aucune nouvelle station abîmée ; détails dans tools/bench/README.md.

## 8. RTTY

### Émission

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Paramètres › Radio, manipulateur et audio › Émission RTTY) :

| Choix | Mode d'émission |
|---|---|
| afsk | tonalités audio (mark et space) vers la radio, depuis la carte son, l'audio LAN ou le TCI |
| fsk-dtr | FSK sur la ligne DTR d'un port série |
| fsk-rts | FSK sur la ligne RTS |
| fsk-uart | FSK depuis un port série à 45,45 bauds |

**Tono mark** (Tonalité mark) (par défaut 2125 Hz ; pour les radios anciennes on peut utiliser 1275) et **Shift** (par défaut 170 Hz) s'appliquent à l'émission AFSK et à la réception. On les modifie aussi depuis la colonne RTTY (plus bas, « Réception »). Hamlib ne donne pas la tonalité mark de la radio : en FSK, indiquez ici la même valeur que dans le menu de la radio.

**FSK sur DTR/RTS et port partagé.** Le port FSK est celui choisi dans **Porta FSK** (Port FSK) ; s'il est vide, celui du PTT sur ligne, sinon celui de la CW sur DTR/RTS (ex. une interface sur COM2), sinon celui du CAT. Ainsi FSK, CW et PTT peuvent partager le même port. Si le FSK est choisi mais que la ligne ou le port ne sont pas disponibles, le programme **n'émet pas** et le signale : avec la radio en RTTY, l'audio AFSK ne donnerait que le mark.

**Ritardo PTT → RTTY** (Délai PTT → RTTY) (par défaut 150 ms) : avant le premier caractère. En AFSK on émet la tonalité du mark, en FSK le PTT reste activé sur le mark ; le correspondant s'accroche et ne perd pas les premières lettres.

Le texte émis apparaît en rouge dans le panneau **Testo ricevuto** (Texte reçu), sur une nouvelle ligne, **au fur et à mesure de l'émission** : en FSK caractère par caractère tel que le manipulateur l'envoie, en AFSK en suivant les temps de l'émission (délais du PTT, tonalité du mark, environ 165 ms par caractère à 45,45 bauds). Avec **Esc**, l'écho s'arrête là où l'émission s'est arrêtée. Dans le fichier `decodifica_AAAAMMGG.txt` il est marqué `[TX]`.

### Texte libre RTTY

Sous le texte reçu, en RTTY uniquement, se trouve une zone de 2–3 lignes pour taper du texte libre, comme la fenêtre d'émission de MMTTY (une seule sur les petits écrans) :

| Touche | Fonction |
|---|---|
| Entrée, ou le bouton rouge **TX** dans la zone | émet le texte tapé (avec le retour à la ligne avant et après, si la case des macros RTTY est cochée) et vide la zone |
| Shift+Entrée | retour à la ligne dans la zone, sans émettre |
| Esc | vide la zone |
| Ctrl+K, Alt+K | en RTTY, placent le curseur dans la zone |

**Émettre pendant la frappe** (facultatif, fenêtre des macros, section RTTY) : le PTT est activé au premier caractère et les lettres partent immédiatement, sans attendre Entrée. **Entrée** (ou **TX**) ferme après la dernière, **Esc** arrête tout ; après 20 secondes sans frappe, l'émission se ferme toute seule. Effacer ne rappelle pas ce qui a déjà été émis. En FSK, quand vous ne tapez pas, des caractères de repos sont émis pour que le correspondant reste synchronisé ; en AFSK le texte part par groupes et il n'y a pas de tonalité pendant les pauses.

### Réception

En RTTY, le panneau **Testo ricevuto** affiche à gauche le texte du moteur IonoTTY d'OK2ZAW et à droite une **colonne** avec le spectre et la **cascade verticale**, la **croix d'accord**, les réglages RTTY et les commandes d'**accord de la radio** (sous la croix, ou à côté si le panneau est bas). La ligne d'état est dans le titre.

| Commande | Fonction |
|---|---|
| ligne d'état | shift, centre de la paire (avec le décalage de l'AFC), SNR, accroché / en recherche, inversé, tonalité exclue |
| decoder: C (DeepRTTY) / A / B | quel décodeur est affiché ; le choix est conservé d'un démarrage à l'autre (par défaut C) |
| AFC | le décodeur suit le centre de la paire dans une plage de ±60 Hz (désactivé : ±20 Hz). Activé par défaut |
| ATC | équilibre les deux tonalités : le fading sélectif (une tonalité qui disparaît) ne fait pas perdre de caractères. Activé par défaut |
| { } | Repeat Match activé ou désactivé. Activé par défaut |
| mark / shift | tonalités en Hz : on les saisit et on confirme avec Entrée, ou bien flèches haut/bas et molette (±5 Hz). Le décodeur, la cascade, la croix et le filtre de la radio les suivent |
| filtre (par ex. 250 Hz) | largeur lue depuis la radio ; clic = étroit / large |
| Altre… (Autres…) | ouvre Impostazioni › Radio, keyer e audio (Paramètres › Radio, manipulateur et audio) |

AFC, ATC, { }, mark et shift s'appliquent immédiatement et sont enregistrés.

**Croix d'accord.** Comme le XY scope de MMTTY : le mark dessine une ellipse horizontale (M), le space une ellipse verticale (S). Quand l'accord est bon, les deux ellipses sont droites et forment une croix ; si elles s'inclinent et raccourcissent, le signal est mal accordé ; si l'une disparaît, le shift est différent ou cette tonalité manque. La croix utilise les tonalités réglées, pas celles que suit l'AFC : on voit ainsi l'écart qui reste.

**Accord de la radio.** Pour ceux qui utilisent la radio à distance et n'ont pas le bouton d'accord devant eux : **−** et **+** déplacent la radio de 1 kHz, 100 Hz ou 10 Hz (en les maintenant enfoncés, ils continuent), la molette sur le panneau de 10 Hz (avec Maj 100 Hz) ; la ligne RIT ne déplace que la réception, de 10 Hz, et un clic sur « RIT » le remet à zéro. **Centra** (Centrer) déplace la radio jusqu'à ce que le signal RTTY accroché tombe sur les tonalités réglées. Dans tous les modes, la molette fonctionne aussi sur la fréquence en haut : c'est le chiffre sous la souris qui change. Pendant l'émission, la radio ne se déplace pas. Si le panneau est trop petit, les boutons n'apparaissent pas et il reste la molette sur la fréquence.

### Les trois décodeurs

| Décodeur | Description |
|---|---|
| A | décodeur d'IonoTTY avec le filtre des tonalités **raised cosine** (−6 dB = baud), comme dans 2Tone |
| B | décodeur d'IonoTTY avec somme glissante, ATC et synchronisation bayésienne ; résiste mieux au flutter et au fading |
| C | **DeepRTTY**, réseau neuronal d'e04 : de loin le meilleur à 45,45 Bd et 170 Hz |

Le décodeur C ne fonctionne qu'à 45,45 Bd avec un shift de 170 Hz. S'il ne tourne pas (shift différent) ou si une tonalité est exclue, A est affiché lorsque C est choisi. Si MASTER.SCP est présent, le décodeur C l'utilise pour corriger les indicatifs. Sur les PC sans AVX2 et avec 1–2 processeurs, le décodeur C fonctionne en mode allégé (texte avec environ 4 s de retard).

Mesures au banc d'essai (décembre 2026, erreurs sur les caractères) : avec du bruit blanc, C ne se trompe pas jusqu'à −6 dB et se trompe à 2 % à −9 dB, tandis que A et B perdent 4–14 % même avec un signal fort. Le seul cas où A bat C est une porteuse CW à 60 Hz à côté du signal. Le raised cosine abaisse l'erreur moyenne de A de 16,1 à 15,4 % ; sur B il l'aggrave, c'est pourquoi il n'est que sur A.

### La cascade RTTY

Fréquence à l'horizontale. En haut le spectre (10 dB par division), en dessous la cascade avec la ligne la plus récente en haut. Les lignes orange sont le mark (continue) et le space (pointillée), avec une bande de ±0,8 baud ; les triangles verts montrent où l'AFC suit réellement le signal (quand il est accroché et que le SNR est d'au moins 6 dB). Sous la souris, deux lignes pointillées montrent où iront mark et space au clic, ainsi que la fréquence en Hz. En bas à droite : AFC, SNR, REV si le signal est inversé, largeur.

**Largeur.** Avec une carte son ou l'audio LAN, la fenêtre fait **600 Hz autour de la paire** (molette : 600, 500, 350 Hz) : la radio a déjà filtré, les filtres RTTY sont étroits. Toute la bande 0–3000 Hz servira avec un SDR, qui n'est pas encore aujourd'hui une source de réception.

| Souris | Effet |
|---|---|
| clic à mi-chemin entre les deux traces | accord : mark et space se déplacent autour du point cliqué |
| clic sur une tonalité (mark ou space) | l'**exclut** (mute à la 2Tone), utile avec du QRM sur une tonalité : on décode sur l'autre |
| nouveau clic sur la tonalité exclue, ou au centre de la paire | la tonalité est rétablie : de nouveau sur les deux |
| clic droit | tonalités HAM : retour au mark et au shift des paramètres |
| molette | largeur (vers le haut = plus étroite) |
| Ctrl + molette | luminosité |
| Shift + molette | contraste |

Largeur, luminosité et contraste sont enregistrés. La tonalité exclue apparaît voilée de gris avec « ✕ » sur son libellé ; le mute s'applique aux décodeurs A et B.

### Repeat Match

Idée de 2Tone (G3YYD). En concours, indicatifs et échanges se répètent (« IC8TEM IC8TEM », « 599 123 123 »). Quand un mot revient, les copies sont combinées : avec A et B **bit par bit** (LLR des bits), avec C **caractère par caractère** (confiance du réseau). Le mot combiné apparaît **entre { }**, en bleu clair, à la fin du mot affiché, s'il diffère de ceux reçus juste avant. Les mots d'au moins 3 caractères sont pris en compte, recherchés parmi les 12 derniers.

### Texte cliquable, chiffres et lettres

| Souris sur le texte | Effet |
|---|---|
| clic sur un mot | dans le champ de l'indicatif |
| Ctrl + clic sur un indicatif | en attente : contacté après le QSO en cours (voir plus bas) |
| Shift + clic | tout l'échange de la ligne (voir plus bas) ; si la ligne ne contient pas d'échange, le mot dans un champ de l'échange |
| clic sur un nombre, sur un locator de 6 caractères, ou sur un mot composé uniquement des lettres Q…P ; avec l'indicatif déjà écrit, aussi sur un sigle sans chiffres (KR, MA) | tout l'échange de la ligne, comme Shift + clic |
| glisser | sélectionne ; le clic utilise la sélection |
| clic droit sur un mot | lettres ↔ chiffres (ex. « TOO » → « 599 », « QPQ » → « 101 ») ; une nouvelle fois, retour au texte reçu |

Les mots convertis par clic droit apparaissent en orange.

**Effacer le texte.** En CW le **clic droit** sur le Texte reçu, et en RTTY le clic droit loin des mots, ouvre le menu **Effacer le texte**.

**Indicatifs en attente.** Pendant que vous contactez une station, **Ctrl + clic** sur un autre indicatif le met en attente, sur une ligne au-dessus du texte libre, avec les couleurs de la band map. En RUN, une fois le QSO enregistré, le suivant va tout seul dans le champ ; avec Entrée (ESM), un seul message part à la place de F3 : `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Clic sur un indicatif en attente : dans le champ tout de suite ; clic droit : retiré. Les stations déjà contactées n'entrent pas ; un changement de mode, ou de fréquence de plus de 1 kHz, vide la ligne.

**Échange de toute la ligne.** Un clic sur l'échange remplit tous les champs d'un coup, en prenant une seule fois les valeurs répétées : « 599 123 123 » → 599 et 123 ; « 599 KR KR » → 599 et KR ; « 599 05 MA 05 MA » → 599, 05 et MA. Les indicatifs, TU, DE, BK et les autres mots de service sont ignorés. Si les répétitions ne coïncident pas (« 599 123 128 »), la valeur la plus probable va dans le champ (celle de la liste, puis la plus répétée, puis la plus proche du numéro déjà reçu de la même station) et sous les champs apparaît **« scambio incerto: Nr 123/128 — controlla »** (échange incertain : Nr 123/128 — vérifier), jusqu'à ce que vous changiez les champs. Valable dans tous les concours RTTY et dans les autres modes numériques.

**Chiffres perdus (FIGS perdu).** En RTTY un nombre peut arriver en lettres : les dix lettres de la rangée du haut (Q W E R T Y U I O P) sont les chiffres 1…0. Une valeur envoyée vers un champ numérique (RST, numéro de série, zone…) est convertie automatiquement, mais seulement si le résultat est plausible pour ce champ (RST 5x9, zone CQ 1–40…). Rien ne change dans les champs alphabétiques ni dans l'indicatif. La valeur va dans le premier champ de l'échange vide (ou contenant 599/59), en sautant le RST.

### QTC dans le WAE en RTTY

Avec la session QTC ouverte (Ctrl+Z) en réception, les lignes du texte reçu remplissent toutes seules le tableau, aussi bien avec des espaces (`0000 IC8TEM 999`) qu'avec des tirets (`0000-IC8TEM-999`) ou des barres ; l'en-tête `QTC 43/8` remplit la série.

Les lignes sont repérées par un petit **réseau de neurones** qui tourne sur le PC, sans Internet : il reconnaît l'heure, l'indicatif et le numéro même quand un caractère est abîmé ou qu'il y a d'autre texte autour. Les lignes dont il est sûr deviennent vertes, les autres **jaunes** : regardez le texte, puis confirmez avec **OK** ou demandez **AGN**. Si la même ligne arrive deux fois avec un contenu différent, elle reste jaune tant que les deux copies ne concordent pas.

> ⚠ Attention : Avec beaucoup d'erreurs de réception, même une ligne verte peut être fausse : un caractère changé en un autre possible (DL5JS → DL6JS) ne se voit pas dans le texte. Dans le doute, demandez AGN. Le réseau est entraîné sur du texte RTTY construit par ordinateur, pas sur des enregistrements faits sur l'air.

## 9. SSB, messages vocaux et QTC

### Messages vocaux comme dans WavPTT

En SSB, FM et AM, les touches F1–F12 jouent chacune un fichier WAV, PTT activé. Une touche pressée pendant l'émission est **mise en file d'attente** : 50 ms de pause et le PTT reste activé. **Esc** interrompt et vide la file.

Dans **Impostazioni › Macro e messaggi vocali…** (Paramètres › Macros et messages vocaux…), section Fonia (Phonie) :

| Case | Fonction |
|---|---|
| Volume | logarithmique : 0 = silence, 1 ≈ le fichier tel quel (par défaut), 50 ≈ ×32, 100 = ×1000 ; les crêtes au-delà du maximum sont limitées |
| Filtro (Filtre) | aucun, 300–2700 Hz (par défaut), 500–2400 Hz, 500–2100 Hz : passe-bande Butterworth du 4e ordre, après le compresseur |
| Compressore (Compresseur) | Spento (Désactivé), 3 (par défaut) … 13 dB : 2:1, les crêtes les plus fortes baissent d'autant de dB, puis autant de dB de gain de compensation |
| Ritardo PTT → voce (ms) (Délai PTT → voix (ms)) | attente entre l'activation du PTT et le début du message, 0–300 (par défaut 100) |

Pour chaque touche, une ligne **SSB F1…F12** :

| Élément | Fonction |
|---|---|
| Etichetta (Libellé) | le texte du bouton |
| Testo (Texte) | aide-mémoire de ce que dit le message |
| File WAV (Fichier WAV) | le fichier ; avec **…** vous le choisissez et il est copié dans le dossier `WAV` du profil |
| ▶ | écoute d'essai sur la carte son par défaut, sans PTT, avec le volume, le filtre et le compresseur choisis |
| ■ | arrête l'écoute |
| composta (composée) | après le fichier, l'indicatif épelé lettre par lettre |
| enregistre | la touche enregistre aussi le QSO, comme `{LOG}` ; valable même sans fichier WAV, si vous dites la salutation à la voix |

**Voix composée.** Dans le dossier `voce` du profil (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Paramètres › Macros et messages vocaux… › Voix composée › Ouvrir le dossier)) placez un enregistrement par lettre et par chiffre : `a.wav` … `z.wav`, `0.wav` … `9.wav`, et `stroke.wav` pour la barre « / ». Un message marqué « composta » énonce l'indicatif du champ avec ces enregistrements.

> ℹ Remarque : Sous Linux et macOS les noms de fichiers distinguent majuscules et minuscules : utilisez les minuscules (`a.wav`).

**TCI.** Avec **Audio e PTT via TCI** (Audio et PTT via TCI) (chapitre 10) les messages vont à la radio SunSDR/ExpertSDR via TCI, PTT compris, au lieu de passer par la carte son.

Le bouton F affiche en bas à droite `▶ Fn etichetta` (libellé) pendant l'émission. Si le fichier manque, le programme le signale.

### Enregistreur de QSO

Dans **Paramètres › Radio, manipulateur et audio… › Audio**, **Enregistreur de QSO** sauvegarde un extrait audio pour chaque QSO : par défaut de 10 secondes avant à 15 secondes après son enregistrement dans le log. Il est désactivé tant que vous ne l'activez pas. Il prend l'audio de l'entrée choisie dans la même section, ou du réseau pour les radios en réseau.

Les fichiers WAV sont dans un dossier à côté du log, environ 0,4 Mo par QSO. Au-delà de l'espace maximal (par défaut 2 Go par log), les plus anciens sont supprimés. Pour réécouter : clic droit sur le QSO dans le log, **▶ Réécouter ce QSO**. La réécoute va au casque du PC, jamais à la radio, et s'arrête si vous émettez.

### Réduction du bruit en réception (RNNoise)

> **IMPORTANT — on écoute sur le PC, pas sur la radio.** L'audio nettoyé sort **uniquement par le casque ou les haut-parleurs branchés au PC** (la sortie choisie dans **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Paramètres › Radio, manipulateur et audio › Audio › Sortie d'écoute)). Le haut-parleur et la prise casque **de la radio** continuent de donner l'audio d'origine, avec tout le bruit : le programme ne peut pas le changer. Baissez le volume de la radio (ou branchez le casque sur le PC), sinon vous entendez les deux audios ensemble, décalés de quelques dizaines de millisecondes. À la première activation, le programme le rappelle par un avertissement.

En SSB, AM et FM, le programme peut nettoyer l'audio de réception avec **RNNoise**, un petit réseau neuronal qui enlève le bruit de la voix (Xiph.Org, licence BSD). C'est une fonction de test, **désactivée par défaut**.

Le chemin est : audio de la radio (la même **Ingresso (dalla radio)** (Entrée (depuis la radio)) que les décodeurs, ou l'audio réseau de la radio avec **Audio dalla rete** (Audio depuis le réseau)) → 48 kHz → RNNoise par tranches de 10 ms → mélange avec l'original → **Uscita per l'ascolto** (Sortie d'écoute) du PC.

| Case (Impostazioni › Radio, keyer e audio › Audio) | Par défaut | Fonction |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Réduction du bruit en SSB (réseau neuronal RNNoise)) | désactivée | active l'écoute nettoyée dans le casque du PC |
| Uscita per l'ascolto (cuffie del PC) (Sortie d'écoute (casque du PC)) | par défaut | la carte son ou le casque du PC ; **pas** la carte son reliée à la radio (celle-là sert à émettre) |
| Miscela (% di audio ripulito) (Mélange (% d'audio nettoyé)) | 70 | 100 = audio nettoyé seul ; 70 = 70 % nettoyé et 30 % original ; 0 = original seul |
| Riserva audio (ms) (Réserve audio (ms)) | 30 | marge entre entrée et sortie : plus haut = moins de trous mais plus de retard (avec l'audio réseau de la radio au moins 60) |

**Ctrl+Shift+N** (ou un clic sur `NR` dans la barre du bas, ou **Visualizza › Riduzione del rumore in SSB** (Affichage › Réduction du bruit en SSB)) l'active et la désactive.

**En phonie seulement.** En CW, RTTY et dans les modes numériques, l'audio passe **tel quel** : le réseau prend les notes fixes pour du bruit et les enlève (dans les essais de 0 à −50 dB selon le niveau, donc de façon imprévisible). Le casque du PC continue quand même à jouer.

> ℹ Remarque : La carte d'entrée reste aussi ouverte par les décodeurs CW et RTTY : Windows et macOS le permettent toujours ; sous Linux il faut PulseAudio ou PipeWire (ou le périphérique ALSA « default » avec dsnoop), sinon l'un des deux ne parvient pas à l'ouvrir et le programme le signale.

**À quoi s'attendre** (mesures avec une voix synthétique filtrée 300–2700 Hz et un souffle de la même bande) :

| Signal/bruit | Mélange 70 % | Mélange 100 % |
|---|---|---|
| 20 dB | souffle entre les mots −9 dB, voix inchangée | souffle −16 dB, voix inchangée, quelques artefacts |
| 10 dB | souffle −10 dB, voix −2 dB, intelligibilité inchangée | souffle −26 dB, voix −2 dB, intelligibilité un peu plus basse |
| 5 dB | souffle −10 dB, voix −4 dB | voix −6 dB : des morceaux de mots se perdent |
| 0 dB | aucun avantage | enlève aussi la voix (−14 dB) |

En pratique : avec des signaux **forts et moyens**, l'écoute est beaucoup plus reposante (le souffle entre les mots disparaît) ; avec des signaux **à la limite**, baissez le mélange ou désactivez-la, car le réseau peut enlever aussi la voix faible. C'est pourquoi le mélange par défaut est de 70 %.

**Retard et CPU.** Environ 60–70 ms de l'entrée au casque (10 ms de carte son, 20 ms du réseau, la réserve, 10 ms de sortie). RNNoise utilise environ 1–2 % d'un cœur (0,12 ms toutes les 10 ms d'audio sur un Xeon à 2,3 GHz) et moins de 1 Mo de mémoire. Dans la barre du bas, `NR 1,2 %` indique le CPU utilisé ; en passant la souris dessus, on voit le retard, la crête, la probabilité de voix et les trous de l'audio (aussi dans le fichier de diagnostic en cas d'erreur).

**Pourquoi le modèle de 2018.** Le modèle le plus récent de RNNoise (2025) enlève la voix SSB quand les graves sous 250–300 Hz sont coupés, comme le fait tout filtre SSB (−20 dB même sur une voix propre) ; celui de 2018 (RNNoise 0.1.1) la laisse intacte. Détails dans `native/rnnoise/README.md`.

### QTC (WAE)

Dans les concours WAE, la **session QTC** s'ouvre avec **Ctrl+Z** ; tant qu'elle est fermée, son panneau n'est pas visible. Chaque Ctrl+Z passe à l'état suivant : **réception**, **émission**, fermée. Les sens que le règlement ne permet pas sont sautés : en CW et SSB, un Européen n'a que la réception, une station hors d'Europe que l'émission. À la souris, il y a les deux boutons **Ricevi QTC** (Recevoir des QTC) et **Trasmetti QTC** (Émettre des QTC) à côté des champs, uniquement dans les concours WAE ; celui qui est actif est vert, un autre clic ferme la session.

La station dont vous recevez, ou à laquelle vous envoyez, est celle du champ **Nominativo** (Indicatif) en bas à gauche.

**La série.** `QTC 43/8` signifie : série numéro 43, avec 8 QTC. Le premier numéro compte les séries à partir de 1 et c'est celui qui envoie qui le donne ; il n'a rien à voir avec les numéros de série des QSO. En émission c'est le programme qui le met, en réception c'est vous qui le tapez (ou il est lu dans le texte RTTY).

**Les couleurs.** Chaque case est rouge si elle manque, jaune si elle ne colle pas ou est à vérifier, **verte quand la donnée est cohérente** : heure entre 0000 et 2359, indicatif plausible, numéro de 1 à 4 chiffres. Vert veut dire « écrit d'une façon possible », pas « bien copié » : un 5 pris pour un 6 reste vert. En réception, un indicatif qui n'est ni dans MASTER.SCP ni dans le log reste jaune ; s'il est juste, la ligne est enregistrée quand même.

**Recevoir**

| Bouton | Fonction |
|---|---|
| Pronto (Prêt) | dit que vous êtes prêt à recevoir (`QRV`) |
| Intest. AGN (En-tête AGN) | redemande l'en-tête, c'est-à-dire la série et le nombre de QTC |
| AGN 1 … AGN 10 | redemande cette ligne ; quand elle revient, elle prend la place de la précédente |
| AGN mancanti (AGN manquantes) | redemande ensemble toutes les lignes manquantes ou jaunes ; avec les numéros à gauche, vous choisissez lesquelles |
| Tutto AGN (Tout AGN) | redemande toute la série |
| Roger | confirme la ligne ; en CW et SSB il part tout seul avec Entrée sur le numéro |
| OK | en RTTY : la ligne jaune est bonne telle quelle |
| Salva (Enregistrer) | met les QTC dans le log |

En **CW** et **SSB**, tapez la ligne dictée et appuyez sur **Entrée** sur le numéro : le roger part (en CW, le seul `R`) et le curseur passe à la ligne suivante. En SSB, le roger se dit de vive voix, ou bien c'est un fichier WAV, choisi par clic droit sur le bouton, qui le dit. En **RTTY**, les lignes se remplissent toutes seules à partir du texte reçu (voir le chapitre RTTY).

**Émettre.** À l'ouverture, les lignes sont déjà prêtes, avec les QSO les plus anciens pas encore transmis : au maximum 10 par station, jamais les QSO de la station elle-même.

| Bouton | Fonction |
|---|---|
| Pronto? (Prêt ?) | demande si l'autre est prêt (`QRV QTC?`, en RTTY `R U QRV BK`) |
| Manda intest. (Envoyer l'en-tête) | envoie, ou répète, l'en-tête |
| Manda 1 … Manda 10 (Envoyer 1 … 10) | envoie, ou répète, cette ligne ; ✓ = déjà envoyée |
| Manda tutto (Tout envoyer) | RTTY seulement : en-tête, toutes les lignes et la demande de confirmation |
| Manda scelte (Envoyer les lignes choisies) | répète les lignes choisies avec les numéros à gauche |
| Prepara dal log (Préparer depuis le log) | recompose la série |
| Salva (Enregistrer) | met les QTC dans le log |

En CW et SSB, on avance une ligne à la fois : Entrée envoie la ligne et passe à la suivante, vous attendez le roger. En SSB, vous lisez de vive voix ; si vous avez les fichiers WAV des lettres et des chiffres, le programme le fait.

En RTTY, chaque QTC sort **sur sa propre ligne** :

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Enregistrer.** C'est seulement avec « Salva » que les QTC entrent dans le log et que le score augmente : 1 point par QTC, pour chacun des deux. Avant cela, on contrôle indicatif, série, heures, numéros, doublons et limite de 10 par station. S'il y a moins de lignes que ce qui a été annoncé, le programme avertit ; appuyez encore une fois sur « Salva » pour garder celles que vous avez copiées. Dans le Cabrillo, elles sortent comme lignes `QTC:`.

Les textes de roger, AGN, prêt et clôture se modifient par clic droit sur leur bouton.

**QTC dans le log.** Chaque QTC a sa propre ligne dans le log, dans l'ordre chronologique et d'une autre couleur : dans la colonne Modo (Mode) il y a « RQTC » (reçu) ou « SQTC » (envoyé), comme dans N1MM, dans Nominativo (Indicatif) la station avec laquelle vous l'avez échangé, dans les colonnes de l'échange la série, l'heure, l'indicatif et le numéro, et à la fin « QTC ricevuto » (QTC reçu) ou « QTC mandato » (QTC envoyé). Double-clic ou clic droit pour le corriger, Suppr pour le supprimer ; Ctrl+Shift+Z annule.

**Fenêtre QTC (Alt+Q).** Ouvre une fenêtre séparée pour l'indicatif du champ ou, s'il est vide, pour le dernier QSO. Pour un Européen elle s'ouvre en **Ricezione** (Réception) : la série a déjà le nombre de lignes possibles (par ex. « /10 », ou « /3 » si vous en avez déjà reçu 7) et le curseur sur le numéro de la série, que donne celui qui l'envoie ; les lignes au-delà de la limite de 10 QTC par station sont désactivées. En CW et SSB, tapez les lignes dictées (Entrée sur le numéro = ligne suivante) ; en RTTY, cliquez sur les lignes du texte reçu ou collez-les dans le champ « Riga » (Ligne). **Ctrl+Entrée** enregistre la série. Hors d'Europe (ou quand vous choisissez « Invio » (Envoi)), la fenêtre prépare la prochaine série à partir de la **file** des QSO pas encore transmis : au maximum 10, jamais les QSO de la station elle-même, dans la limite des QTC qui restent avec elle, avec le numéro de série qui suit le dernier envoyé ; **Trasmetti serie** (Transmettre la série) l'envoie (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marquer comme transmis) l'enregistre et prépare la suivante.

**Rappel.** Après un QSO avec une station qui peut encore vous donner des QTC apparaît « QTC? 3 ancora possibili con W1AW » (QTC ? encore 3 possibles avec W1AW) ; **Shift+Alt+Q** envoie « QTC? » en CW ou RTTY (en phonie on demande de vive voix). En tapant un indicatif, la ligne sous les champs indique « QTC: 7 ricevuti, 3 ancora possibili » (QTC : 7 reçus, encore 3 possibles).

**Sens des QTC.** CW et SSB : seulement des non-Européens vers les Européens. RTTY : le règlement du DARC (§12) dit « Only QTC traffic must be performed between different continents », c'est-à-dire entre stations de continents différents ; pour un Européen c'est la même chose que « seulement avec le reste du monde ». Un Européen peut donc en échanger en RTTY avec le monde entier hors d'Europe, mais le règlement permet aussi, par exemple, Japon–États-Unis : le programme suit le règlement.

**Poids des multiplicateurs.** Dans le WAE un nouveau pays vaut ×4 sur 80 m, ×3 sur 40 m et ×2 sur 20, 15 et 10 m : la ligne sous les champs et la band map l'indiquent (« +4 molt. » (+4 mult.)). Pour les Européens, W, VE, VK, ZL, ZS, JA, BY, PY et la Russie d'Asie comptent par zone d'indicatif : un portable K1ABC/6 vaut pour la zone après la barre (W6).

## 10. Radio, PTT, TUNE, radios en réseau, amplificateurs, rotors

Tout se règle dans **Impostazioni › Radio, keyer e audio…** (Paramètres › Radio, manipulateur et audio…) ; avec OK la connexion redémarre aussitôt. Chaque case est décrite au chapitre 15.

### Connexion de la radio

| Connexion | Usage |
|---|---|
| nessuna radio (aucune radio) | fréquence et mode se changent à la main |
| porta COM / USB (Hamlib) (port COM / USB) | Hamlib intégré à YA-CONTEST. Avec **Porta condivisa** (Port partagé) YA-CONTEST ouvre le port et Hamlib passe par un pont interne : CAT, PTT, CW et FSK peuvent partager le même port (ex. IC-7300) |
| Icom in rete LAN (Icom en réseau LAN) | protocole de RS-BA1, comme wfview : YA-CONTEST effectue la connexion UDP et Hamlib parle CI-V via le pont local |
| Kenwood TS-890 / TS-990 in rete LAN (en réseau LAN) | KNS : YA-CONTEST effectue la connexion et Hamlib parle CAT via le pont local |
| rigctld esterno (rigctld externe) | le démon de Hamlib, à l'adresse saisie (par défaut 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (serveur distant) | la radio de la station à travers un serveur IP-TRX-CTRL placé à côté de la radio : CAT, PTT, CW et audio chiffrés sur le réseau (voir « Station distante avec IP-TRX-CTRL ») |

La liste des radios provient de la bibliothèque Hamlib chargée (sinon de `data/hamlib_rigs.csv`) : Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache en tête, puis les autres marques. Tapez les premières lettres pour rechercher. Le nombre entre parenthèses est le modèle Hamlib.

Si la radio ne répond pas, le programme réessaie de lui-même. La fréquence lue s'affiche dans le bandeau ; le mode de la radio change le mode du programme (dans un concours uniquement FT8/FT4, ou avec WSJT-X actif, DATA/USB vaut FT8/FT4). Le programme mémorise la dernière fréquence sur chaque bande et chaque mode.

**RIT.** Ctrl+PgPréc / Ctrl+PgSuiv : RIT ±100 Hz (jusqu'à ±9900 Hz), affiché dans l'état de la radio.

**Filtre dédié à chaque mode.** Quand le mode change, depuis le programme ou depuis la radio, YA-CONTEST envoie à la radio la largeur de filtre de ce mode : par défaut 600 Hz en CW, 250 Hz en RTTY, 2400 Hz en SSB. **Ctrl+Shift+F** (ou un clic sur « Filtro … Hz » (Filtre … Hz) dans la barre du bas) passe de l'étroit au large et inversement ; si vous changez le filtre depuis la radio, votre choix reste jusqu'au prochain changement de mode. Chaque radio a ses propres largeurs : si elle en choisit une plus étroite que celle demandée, le programme essaie la suivante. En émission, le filtre n'est pas modifié ; en AM et FM, celui de la radio est conservé. Fonctionne avec Hamlib (câble et réseau), rigctld et IP-TRX-CTRL, si la radio le permet.

**Filtre RTTY et tonalités.** En FSK (radio en mode RTTY), c'est la radio qui centre le filtre sur son propre mark. En AFSK, la radio est en LSB données et son filtre est centré à 1500 Hz : avec un mark de 2125, un filtre de 250 Hz couperait les tonalités ; le programme demande donc la largeur qui les contient (1700 Hz). Pour avoir vraiment 250 Hz en AFSK, utilisez un mark de **1415** avec un shift de 170 : les tonalités tombent au centre du filtre.

### Radios en réseau avec audio LAN

Pour les Icom et Kenwood en réseau, saisissez l'adresse IP, le port (0 = standard : Icom 50001, Kenwood 60000), l'utilisateur et le mot de passe de la radio. Avec **Audio dalla rete** (Audio par le réseau) la réception (CW, RTTY, cascade) et l'émission AFSK, des messages vocaux et du TUNE passent par le LAN, sans carte son. Icom : flux audio de la radio (port 50003). Kenwood : VoIP KNS (port UDP 60001 ; dans le menu de la radio, la source de modulation doit être réglée sur LAN).

> ⚠ Attention : L'audio en réseau reste à tester : les formats sont repris de wfview et open890. Avec le Kenwood, si un autre programme (ARCP-890) est connecté à la radio, celle-ci refuse la connexion.

**Comme dans IP-TRX-CTRL.** La liaison directe avec les radios en réseau reprend quelques solutions d'IP-TRX-CTRL (d'IC8TEM) :
- Icom : la demande des flux contient toujours l'identifiant complet de la radio (16 octets), comme IP-TRX-CTRL et MSHV-IC8TEM : l'IC-7300MK2 en a besoin ;
- Icom : l'audio n'est jamais demandé à 24 kHz (les radios acceptent cette combinaison mais n'envoient ensuite aucun audio) : on utilise 16 ou 48 kHz ;
- Icom : le **scope de la radio** (commande CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) arrive par le flux CI-V réseau et devient le panadapter : dans **Impostazioni › Radio › Panadapter › Sorgente** (Paramètres › Radio › Panadapter › Source) choisissez « Spettro della radio » (Spectre de la radio). Les lignes du scope n'arrivent pas à Hamlib. Si la radio cesse de les envoyer (changements dans les réglages du scope), le programme les rallume au bout de 5 secondes ;
- Kenwood TS-890S : l'audio vers la radio part atténué (0,09, mesure d'open890rc reprise par IP-TRX-CTRL), car la radio atteint la pleine échelle bien avant le PCM maximal. Contrôlez l'ALC la première fois.

### Station distante avec IP-TRX-CTRL

Avec **IP-TRX-CTRL** (programme d'IC8TEM) un PC à côté de la radio sert de **serveur** : il commande la radio (Hamlib, Icom ou Kenwood en réseau, TCI) et en envoie l'audio. Avec la liaison **IP-TRX-CTRL (server remoto)** (serveur distant), YA-CONTEST prend la place du client graphique d'IP-TRX-CTRL : il parle directement son protocole, donc **aucun port série virtuel n'est nécessaire** ni aucun programme intermédiaire. Le logiciel de log est sur le PC de l'opérateur, la radio à la maison ou au club.

**Ce qui passe.**
- **CAT** : fréquence, mode, split (VFO B). La fréquence de la radio distante est la fréquence normale du programme : band map, log, cluster, RadioInfo UDP vers les décodeurs de bande suivent la radio distante.
- **PTT** : depuis le programme (macros, messages vocaux, TUNE, PTT manuel) ; YA-CONTEST le renouvelle toutes les 250 ms et le serveur le relâche de lui-même après 1 seconde sans renouvellement (liaison coupée en émission). La méthode PTT du PC (DTR/RTS, VOX) ne compte pas ici : le PTT passe toujours par le serveur.
- **CW** : les macros et le texte tapé partent sous forme de texte, à la vitesse de YA-CONTEST. Le serveur le transmet avec la méthode choisie chez lui (manipulateur de la radio via CAT ou manipulation sur DTR/RTS) : YA-CONTEST n'a pas à le savoir. La barre du bas (info-bulle de « Remoto… ») et les paramètres indiquent comment le serveur travaille, par exemple « PTT CAT · CW via CAT ».
- **Audio au casque** : la réception arrive compressée (Opus, 16 kbit/s, 8 kHz) et va aux décodeurs CW et RTTY, à la cascade et au **casque branché sur le PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Paramètres › Radio › IP-TRX-CTRL › Casque du PC)). Avec la réduction de bruit active (Ctrl+Shift+N), il passe par RNNoise en SSB, AM et FM.
- **Micro et messages** : en SSB, AM et FM, pendant le PTT, le micro du PC va à la radio ; les messages vocaux (WAV), l'AFSK et le TUNE passent par l'audio réseau et ont la priorité sur le micro.
- **Panadapter** (flux large bande, facultatif) : le spectre de la radio, si le serveur le fournit (sur le serveur : Paramètres › Panadapter). Source du panadapter : « Spettro della radio » (Spectre de la radio).

> ⚠ Important : L'audio de la radio distante ne s'écoute que dans le casque ou les haut-parleurs **branchés sur le PC**. La radio est loin : sa prise casque et son haut-parleur sont à la station.

**Commandes de la radio distante.** Dans le panneau sous le bandeau de la radio, tant que le serveur est connecté, il y a :
- **ATU** : coupleur d'antenne de la radio, en circuit ou hors circuit (serveur 0.6.3 ou suivant ; grisé si la radio ne le déclare pas) ;
- **FIL** : la largeur du filtre que la radio a réellement ; clic pour la changer ;
- **Débloquer ROS** : apparaît quand le serveur a arrêté l'émission à cause d'un ROS élevé. Vérifiez l'antenne, puis débloquez.

Si le coupleur est disponible, le bouton **TUNE** lance l'accord de la radio distante. Avec le serveur **0.6.3**, l'accord peut bloquer l'émission pendant quelques minutes : mettez le serveur à jour vers la 0.6.4. Les rotors de la station distante sont décrits au paragraphe « Rotors » (serveur 0.6.5 ou suivant).

**Pas de QSY en émission.** Pendant l'émission (PTT du programme ou radio en émission selon le serveur), fréquence, mode et split ne changent pas : le programme le signale par un avertissement. Le serveur le refuse aussi (option « pas de changement de fréquence en émission » d'IP-TRX-CTRL).

**Préparer le serveur (une fois).**
1. Sur le PC de la radio, installez IP-TRX-CTRL (version 0.3.6 ou suivante ; testé avec la 0.5.4) et configurez-le comme **serveur** avec radio et audio.
2. Dans **Impostazioni › PORTE APERTE SUL ROUTER** (Paramètres › PORTS OUVERTS SUR LE ROUTEUR), choisissez deux ports fixes, **Controllo** (Contrôle, TCP) et **Audio** (TCP et UDP), puis appuyez sur **Usa queste porte** (Utiliser ces ports). Sans ports fixes, le serveur en choisit de nouveaux à chaque démarrage et YA-CONTEST ne les connaîtrait pas.
3. Depuis l'extérieur : redirigez les deux ports du routeur de la station vers le PC serveur (ou utilisez un VPN). En réseau local, rien n'est nécessaire.

**Connecter YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Paramètres › Radio, manipulateur et audio › Liaison) : « IP-TRX-CTRL (server remoto) ».
2. Onglet **IP-TRX-CTRL** : adresse du serveur (IP, nom ou adresse VPN), port de contrôle et port audio.
3. **Abbinamento** (Appairage), une seule fois : sur le serveur, ouvrez « Abbina un nuovo client » (Appairer un nouveau client) et tapez dans YA-CONTEST le **numéro à 10 chiffres** (valable 10 minutes), puis **Abbina** (Appairer). Sinon, le **code fixe à 12 chiffres** du serveur, s'il est actif (les clients appairés ainsi démarrent en général en **écoute seule** : on les autorise sur le serveur). Comparez l'empreinte affichée (ex. « BA7E 5C3B AB82 5F24 ») avec celle du serveur, puis **OK**.
4. Choisissez le casque et le micro du PC et le **Flusso a banda larga** (Flux large bande).

La recherche automatique du serveur sur les brokers MQTT, le cycle des ports et l'UPnP du client graphique d'IP-TRX-CTRL n'existent pas dans YA-CONTEST : adresse et ports se saisissent à la main.

**Flux large bande : Automatico / Sempre / Mai (Automatique / Toujours / Jamais).** Les commandes et l'audio au casque passent toujours ; le panadapter (et un audio vers la radio un peu meilleur, Opus 24 au lieu de 16 kbit/s) seulement si la ligne tient.
- **Automatico** (Automatique, conseillé) : toutes les 2 secondes, le programme mesure le délai (ping), la gigue et la perte de l'audio, et quelle part de l'audio attendu arrive. Si, deux mesures de suite, la perte dépasse 3 %, la gigue 40 ms, le délai 400 ms ou s'il arrive moins de 85 % de l'audio, le large bande est **suspendu** : il ne reste que les commandes et l'audio au casque. Il revient après 10 secondes de bonne ligne (perte sous 1 %, gigue sous 20 ms, délai sous 250 ms) ; chaque nouvelle suspension double l'attente (jusqu'à 2 minutes), pour que le panadapter n'aille et ne vienne pas sans cesse. Ce sont les mêmes seuils qu'IP-TRX-CTRL 0.6.0.
- **Sempre** (Toujours) : le panadapter passe même avec une mauvaise ligne (il peut prendre de la bande à l'audio).
- **Mai** (Jamais) : seulement les commandes et l'audio au casque (lignes mobiles lentes, au volume).

Dans la **barre du bas** apparaît « Remoto: banda larga » (Distant : large bande) ou « Remoto: solo comandi e audio » (Distant : commandes et audio seulement, mis en évidence), avec les mesures dans l'info-bulle ; dans le panadapter, tant que le spectre n'arrive pas, la raison (« banda larga sospesa, collegamento instabile » (large bande suspendu, liaison instable)).

**Autres clients.** Un serveur IP-TRX-CTRL ne laisse émettre qu'un opérateur à la fois. S'il y a déjà quelqu'un, YA-CONTEST reçoit « server occupato » (serveur occupé) et réessaie de lui-même toutes les 30 secondes, ou passe en **écoute seule** (audio et radio, pas d'émission). Si l'opérateur local émet à la radio, le serveur bloque l'émission distante pendant quelques minutes et le signale.

**Sécurité.**
- Tout le trafic (commandes, audio, spectre) est chiffré en **AES-256-GCM** ; chaque session a de nouvelles clés (échange ECDH P-256 authentifié avec la clé d'appairage : qui volerait la clé ne pourrait pas déchiffrer les sessions enregistrées auparavant).
- La **clé d'appairage** est dans les paramètres de YA-CONTEST (impostazioni.json), comme les mots de passe des radios et des services : ne donnez pas ce fichier à d'autres. Pour retirer l'accès : sur le serveur « togli l'accesso » (retirer l'accès) à ce client, dans YA-CONTEST « Dimentica » (Oublier).
- Numéros et clés ne vont jamais dans les journaux : `diagnosi/remoto.log` ne contient que des états et des mesures de la ligne.
- Le **code fixe** du serveur est pratique mais moins sûr que le numéro temporaire : ne le donnez qu'à des personnes de confiance. Le serveur suspend les appairages après trop de codes erronés.
- Les ports du serveur ouverts sur internet n'acceptent que les clients appairés ; avec un VPN, inutile de les ouvrir.
- La CW et le PTT sont toujours décidés par le serveur : durée maximale d'émission, protection ROS (émission bloquée avec ROS élevé, déblocage depuis le serveur), priorité à l'opérateur local.

### SDRplay en réception CW et diversity

Comme dans NBMODES-IC8TEM, un récepteur SDRplay (RSP1A, RSPdx, RSPduo…) peut épauler la radio en réception CW. Il faut l'API de SDRplay, qui s'installe depuis le site de SDRplay : elle n'est pas incluse dans YA-CONTEST. Il s'active dans **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Paramètres › Radio, manipulateur et audio… › SDRplay en réception CW), avec le décodeur CW allumé.

- Le SDR suit tout seul la fréquence de la radio. Son centre est placé à 25 kHz à côté du signal, pour que le parasite au centre ne le couvre pas.
- **LO lock** (activé par défaut, comme le bouton LO LOCK de SDRuno) : le centre (LO) du SDR reste fixe et seul le canal se déplace ; il ne se recentre que lorsque la fréquence sort de la bande reçue. Désactivé : il se recentre aussi quand le signal s'approche du centre.
- Le canal CW est tiré de l'IQ, avec un filtre aussi large que celui de la radio et à la même note (pitch).
- **Diversity** activée : radio et SDR travaillent ensemble. Le programme mesure en continu le retard entre les deux (carte son contre USB) et le compense ; toutes les 10 ms le décodeur écoute le récepteur qui a le meilleur signal, et bascule en moins d'un cinquième de seconde quand l'un des deux subit un évanouissement (fading). La ligne CW indique qui reçoit, le rapport signal/bruit des deux et le retard.
- Diversity désactivée : le décodeur n'écoute que le SDR.

> ℹ Remarque : La diversity fonctionne avec l'audio de la radio venant de la carte son. Avec les radios en réseau (audio LAN) on peut utiliser le SDR seul.

**TCI et ExtIO.** Les sources I/Q du panadapter et des skimmers sont au nombre de quatre : SDRplay, IC-7610 (ci-dessous), TCI et ExtIO. On les choisit dans **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Paramètres › Radio, manipulateur et audio… › Panadapter › Source I/Q).

- **TCI (SunSDR et compatibles)** : l'I/Q arrive d'ExpertSDR par le réseau, sans autre programme. Activez le TCI dans ExpertSDR, vérifiez **Indirizzo TCI** (Adresse TCI), puis choisissez **TCI: ricevitore** (TCI : récepteur ; 0 = le premier) et **TCI: larghezza dell'I/Q** (TCI : largeur de l'I/Q ; 48, 96, 192 ou 384 kHz). Le centre du spectre est celui d'ExpertSDR ; YA-CONTEST ne le déplace que si la fréquence de la radio sort de la bande reçue. Si la liaison est coupée, il réessaie tout seul.
- **ExtIO (DLL de Winrad/HDSDR, Windows uniquement)** : indiquez dans **ExtIO: DLL del ricevitore** (ExtIO : DLL du récepteur) le chemin de la DLL fournie par le constructeur, en 32 ou 64 bits. La DLL n'est pas incluse dans YA-CONTEST et tourne dans un programme séparé : si elle se bloque, le log continue. **ExtIO: finestra della DLL** (ExtIO : fenêtre de la DLL) affiche ses commandes (gain, antenne, fréquence d'échantillonnage) ; ses réglages sont mémorisés pour la fois suivante.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Affichage › Panadapter (SDRplay / IC-7610)…) ouvre une fenêtre séparée (on peut la déplacer sur un autre écran) avec le spectre (en haut) et la cascade (en bas) de toute la bande reçue par le SDR (192 kHz par défaut), même en dehors du CW : si le SDR n'est pas déjà allumé, il s'allume pour le panadapter. La fenêtre ne s'ouvre que lorsque vous le choisissez : si la source choisie manque, elle utilise le spectre de la radio ou, à défaut, son audio.

- l'échelle en haut est en fréquence vraie, même avec les transverters (celui de la radio ou celui du SDR) ;
- la **ligne orange** est la fréquence de la radio ; sous la souris une ligne pointillée indique la fréquence du point ;
- **clic** sur un signal : la radio va sur cette fréquence (avec le transverter de la radio, sur la bonne FI) ;
- **zoom** : le menu de largeur (**tout**, 100, 50, 20, 10, 5 ou **3 kHz**) resserre le spectre autour de la fréquence de la radio ; également avec **+ / −** ou **Ctrl + molette**. En dessous d'environ 30 kHz, avec un SDR ou avec l'I/Q de l'IC-7610, le spectre est recalculé plus finement et deux stations CW à 50 Hz apparaissent séparées ; avec un spectre déjà calculé par la radio, seul le dessin est agrandi. La vue suit la radio et la largeur choisie est conservée ;
- **molette** : dynamique de l'échelle (de 20 à 100 dB) ; **Maj + molette** : niveau de base ;
- avec **LO lock** activé la fenêtre reste fixe pendant que la radio se déplace dans la bande reçue ; elle ne se déplace que lorsque la fréquence sort des bords.

**Split depuis le panadapter.** **Clic droit** sur un point du spectre : la radio émet sur cette fréquence et reste en réception là où elle est (split avec le VFO B, via Hamlib ou rigctld). La fréquence d'émission est la **ligne rouge pointillée** (avec «TX» et la fréquence en bas et dans la barre en haut). Pour couper le split : **clic droit sur la ligne rouge** ou le bouton **Split off**. Si l'émission dans les segments des balises est bloquée (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Paramètres › Radio, manipulateur et audio… › Transverter › Balises)), le split dans ces segments est refusé avec un avertissement ; en split, le blocage des balises contrôle la fréquence d'émission, pas celle de réception. Pas de split pendant l'émission.

**Spots sur le spectre.** Les spots du cluster apparaissent au-dessus du spectre sur leur fréquence, comme dans la band map : indicatif en couleur selon l'état (multiplicateur, doublon barré, nouveau), étiquettes disposées sur plusieurs lignes pour ne pas se chevaucher (celles qui ne trouvent pas de place restent un tiret sur la fréquence). **Clic sur l'indicatif** = QSY, indicatif dans le champ et S&P, comme dans la band map ; la souris sur l'étiquette indique qui l'a spotté et le commentaire. La case **Spot** dans la barre les masque.

**Concours VHF : chat ON4KST et cluster.** Avec le module **YA-CONTEST-VHF** ouvert et connecté au chat ON4KST, les messages contenant une fréquence de la bande du concours («QRV 144.300», «cq 144,050 cw», «144300», aussi l'abréviation «.370», valable dans la bande actuelle) arrivent au panadapter : la station apparaît sur le spectre avec l'étiquette **violette** et un cadre. Dans les concours VHF (bandes à partir de 50 MHz), à droite se trouve une **colonne** avec les messages ON4KST avec fréquence (marqués KST) et les spots du cluster de la bande, les plus récents en haut ; un clic sur une ligne = QSY et indicatif dans le champ. La case **Elenco** (Liste) l'affiche ou la masque. Si vous ne voulez pas que le texte du chat déplace les stations, désactivez **Reconnaître les fréquences annoncées dans les messages** dans les paramètres du module VHF.

**Vitesse, moyenne et couleurs.** Dans la barre du panadapter, et dans **Impostazioni › Radio, keyer e audio… › Panadapter** (Paramètres › Radio, manipulateur et audio… › Panadapter) :

- **righe/s** (lignes/s) : vitesse de la cascade (de 2 à 40 lignes par seconde) ;
- **media** (moyenne) : moyenne du spectre sur environ N lignes (1 = aucune) : une ligne plus calme fait mieux voir les signaux faibles ;
- **colori** (couleurs) de la cascade : **blu notte** (bleu nuit) (par défaut) et **NBMODES default**, les mêmes que NBMODES-IC8TEM, puis classique, feu, gris, phosphore, arc-en-ciel ; la ligne du spectre est verte comme dans NBMODES-IC8TEM.
- **scala fissa** (échelle fixe) (elle ne s'adapte pas toute seule) : le **niveau de base** (dB) est la couleur la plus sombre de la cascade et le fond du spectre, la **dynamique** (dB) va du niveau de base à la couleur la plus claire. **base − / base +** (ou **Maj + molette**) déplacent le niveau de base, la **molette** change la dynamique ; **base = rumore** (base = bruit) place une fois le niveau de base juste sous le bruit actuel, puis il reste fixe. La case **Auto** (désactivée par défaut) fait suivre le bruit au niveau de base. Niveau et dynamique restent enregistrés.

À l'ouverture, la cascade se remplit par le haut : en dessous, il y a la couleur la plus basse de la palette tant que l'historique n'arrive pas en bas. Avec la case **Toujours visible**, le panadapter se rouvre tout seul avec le programme, à la même place, et reste au-dessus de la fenêtre principale. **Affichage › Log en haut, spectre en bas** dispose les deux fenêtres l'une au-dessus de l'autre sur tout l'écran (il faut un écran d'au moins 1000 points de haut).

**Skimmer CW.** En HF comme en VHF, dans les concours qui comportent le CW et avec chacune des quatre sources I/Q, tant que le SDR reçoit (panadapter ouvert ou réception CW depuis le SDR), YA-CONTEST décode tout seul le CW de toute la bande reçue : il trouve les porteuses étroites au-dessus du bruit (les plus fortes d'abord, jusqu'à 24 à la fois par défaut), décode chacune avec le décodeur classique et en tire les indicatifs. **Pas besoin que la station appelle CQ :** les indicatifs lus au cours d'une liaison sont signalés aussi, même si, avec l'antenne tournée ailleurs, vous n'entendez qu'un des deux correspondants. Vous pouvez ainsi tourner l'antenne et essayer d'en contacter un. Celui qui appelle a le losange **plein** et la mention « CQ » ; celui qui est en liaison a le losange **vide** et « in QSO » (en QSO) (on ne sait pas toujours lequel des deux émet : « IK1ABC 599012 », c'est le correspondant d'IK1ABC qui le dit). Chaque indicatif est **vérifié** : s'il est connu (MASTER.SCP, archives des locators, log, band map, chat ON4KST), il entre tout de suite ; s'il est inconnu, il n'entre que s'il a été lu deux fois ou s'il appelle CQ, et il porte le « ? » tant qu'on ne l'a pas réentendu plus d'une minute après. Les copies erronées d'une station déjà vérifiée sur la même fréquence sont écartées. Le locator transmis juste après va à côté (SKM JN45). Les spots du skimmer ont un **losange bleu clair** (plein ou vide) devant l'indicatif et «SKM» avec la vitesse à droite ; dans le panadapter, l'étiquette a un cadre pointillé et dans la colonne latérale le sigle SKM. La fréquence est la vraie fréquence de la porteuse (avec les transverters). Les indicatifs qui se terminent par **/B** sont des **balises**, de même que tous les décodages dans les segments des balises (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz) : en **ambre**, en italique, avec la mention «beacon» ; ils ne sont ni nouveaux ni multiplicateurs, Ctrl+Haut/Bas les saute et le clic amène seulement la radio à les écouter, sans indicatif dans le champ. S'il est désactivé, il **s'active tout seul** quand des signaux CW sont visibles sur le spectre (**Skimmer CW automatique** dans les réglages) ; si vous le désactivez à la main, il reste désactivé jusqu'au prochain démarrage. La case **Skimmer CW** dans la barre du panadapter l'active ou le désactive (à côté : canaux ouverts et indicatifs trouvés) ; dans **Impostazioni › Radio, keyer e audio… › Panadapter** (Paramètres › Radio, manipulateur et audio… › Panadapter) se trouvent aussi le nombre de **canaux** et le **SNR minimum** (10 dB par défaut, mesuré dans le canal d'environ 100 Hz). Le décodage tient bien les signaux à partir d'environ 6 dB au-dessus du bruit dans 500 Hz ; en dessous, ou avec un QSB fort et une manipulation manuelle irrégulière, il peut perdre des caractères ou se tromper : un indicatif avec «?» dans la band map est peut-être faux (il n'est pas dans le MASTER.SCP mais un indicatif semblable, oui).

**Voix en SSB.** Avec le panadapter ouvert, dans les concours qui comportent la SSB, le programme reconnaît d'après le spectre où quelqu'un parle, sans écouter la voix, et place **SSB?** sur la band map à cette fréquence. Si la largeur occupée atteint 1500 Hz, la fréquence est attribuée à la SSB : la marque devient **SSB**, avec la largeur à côté, et la portion occupée se voit sur le spectre. Un clic (ou Ctrl+Haut/Bas) y amène la radio, sans rien écrire dans le champ. La marque ne dit pas qui c'est : elle apparaît aussi sur la fréquence d'une station déjà contactée, car il peut s'agir d'une autre. Elle disparaît 20 secondes après la dernière voix et revient si quelqu'un reparle. On la désactive dans **Filtres › Signaler les voix vues sur le panadapter (SSB?)** ; les secondes se changent dans **Paramètres › Réseau… › Band map**. Il faut des signaux d'environ 6–10 dB au-dessus du bruit et un spectre d'au moins 12 kHz de large ; la fréquence est juste à environ 100–200 Hz près. Cela fonctionne aussi depuis le panadapter du module VHF.

**Skimmer RTTY.** Avec les quatre mêmes sources, dans les concours qui comportent le RTTY, il trouve les paires de tons espacés de 170 Hz et décode jusqu'à 8 stations à la fois à 45,45 Bd. Les indicatifs vont dans la band map avec les mêmes règles que pour le skimmer CW et le commentaire « RTTY ». La fréquence du spot est celle du **mark** : d'un clic, la radio va au bon endroit aussi bien en FSK qu'en AFSK sur LSB. Il s'active et se désactive séparément avec la case **Skimmer RTTY**, dans la barre du panadapter ou dans les paramètres.

**Spectre de la radio avec Kenwood et Yaesu.** Avec la source « Spettro della radio » (Spectre de la radio), le panadapter affiche le scope de la radio aussi avec ces modèles. Le CAT continue de fonctionner comme avant.

- **Kenwood TS-890S et TS-990S en réseau** : la liaison LAN suffit. C'est la voie la plus rapide.
- **Kenwood TS-890S et TS-990S par USB** : il faut le port partagé (pont interne) et 115200 bauds, dans la radio et dans les paramètres. Le TS-890S envoie environ une ligne par seconde : c'est suffisant pour surveiller la bande, pas pour le skimmer. Le spectre doit être activé sur la radio ; sur le TS-890S, désactivez EXPAND.
- **Yaesu FT-710** : le spectre sort par le même câble USB, mais il faut les bibliothèques **D2XX** et **LibFT4222** de FTDI. Téléchargez-les sur le site de FTDI (elles ne sont pas incluses dans YA-CONTEST) et indiquez le dossier dans **Yaesu FT-710: librerie FTDI** (Yaesu FT-710 : bibliothèques FTDI). Dans la radio, mettez **SCU-LAN10** sur ON (OPERATION SETTING › GENERAL), éteignez-la, rallumez-la, puis débranchez et rebranchez le câble USB. Il arrive environ 11 lignes par seconde.
- **Yaesu FTDX10 et FTDX101** : le spectre ne sort pas par le câble USB. Il faut un adaptateur sur la prise ACC arrière, comme celui du projet Yaesu_ACC_Spectrum de MM5AGM. Choisissez son port dans **Yaesu: porta dell'adattatore** (Yaesu : port de l'adaptateur) : il est différent de celui du CAT. Il arrive 25 lignes par seconde ; sur le FTDX101, on voit le récepteur Main.
- **Yaesu FTX-1 et FT-991**, **Kenwood TS-590** : ils n'envoient pas le spectre au PC. Le boîtier réseau SCU-LAN10 n'est pas pris en charge.

> ⚠ Attention : ces sources ont été essayées avec des radios simulées et, pour Yaesu, avec des enregistrements de vraies radios, pas encore avec une radio connectée. Vérifiez qu'un signal de fréquence connue tombe au bon endroit.

**Skimmer CW dallo scopio (beta)** (Skimmer CW depuis le scope, bêta). Pour les radios qui montrent le spectre mais ne permettent pas de l'écouter, comme l'IC-7300. Sans SDR, il lit le CW à partir des lignes du scope : Icom avec le scope par USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom en réseau, IP-TRX-CTRL ou les radios Kenwood et Yaesu énumérées ci-dessus. Choisissez la source « Spettro della radio » (Spectre de la radio) : le skimmer s'active tout seul quand le spectre fait plus de 3 kHz de large, et se désactive avec la case **Skimmer CW dallo scopio (beta)**. Avec les Icom par USB, il faut le port partagé (pont interne), 115200 bauds et, dans la radio, **CI-V USB Port** sur « Unlink from [REMOTE] ». Avec DeepCW, la vitesse maximale lisible est d'environ un mot par minute pour chaque ligne par seconde (avec 25 lignes, environ 25 mots par minute) ; avec le décodeur classique, le seul sous Windows 7, environ la moitié. À côté de la case figurent les lignes par seconde reçues et la vitesse maximale.

**SDR sulla presa IF della radio** (SDR sur la prise IF de la radio). Certaines radios ont une sortie IF pour un SDR : l'Elecraft K3 à 8215 kHz. Choisissez comme source SDRplay ou ExtIO, cochez **SDR sulla presa IF della radio** et saisissez la fréquence dans **IF della radio (kHz)** (IF de la radio, kHz). Le SDR reste fixe sur l'IF même quand vous faites QSY : c'est le programme qui calcule les fréquences réelles. Un clic sur le spectre déplace la radio de la bonne différence, et les spots des skimmers portent la fréquence réelle d'émission des stations.

- **Verso dello spettro sulla IF** (Sens du spectre sur l'IF) : si une station située plus haut que la radio apparaît en dessous, choisissez le sens opposé ;
- **Tara qui** (Calibrer ici) : la radio décale un peu l'IF selon le mode et le filtre. Accordez-vous bien sur une station forte (en SSB et RTTY, une porteuse, au battement nul) et appuyez sur **Tara qui** dans la barre du panadapter : le programme mesure l'écart et l'enregistre pour ce mode. Les corrections peuvent aussi être saisies à la main dans les réglages.

**IF 12 kHz des Icom (bêta).** Les IC-7300, IC-7300MK2, IC-705 et IC-9700 peuvent envoyer sur le câble USB une IF à 12 kHz à la place de l'audio. Avec la source « IF 12 kHz di una Icom sul cavo USB » (IF 12 kHz d'une Icom sur le câble USB), on voit et on décode environ 10 kHz autour de la radio. Cette sortie se trouve après le filtre, qui est étroit en CW : c'est pourquoi la radio reçoit en **AM** et revient en **CW** à chaque message, puis de nouveau en AM. Le message part donc avec un léger retard. Le CW s'écoute au casque du PC, pas sur la radio. Lorsqu'on quitte le CW ou qu'on ferme le panadapter, la radio revient comme avant.

**L'IF s'allume et s'éteint avec le mode.** Quand vous passez en CW, le programme lit dans la radio si la sortie USB est déjà sur IF et ne la change que si nécessaire. Quand vous quittez la CW, il la remet sur l'audio (AF) et vérifie que la radio l'a fait. De retour en CW, l'IF se rallume toute seule. Si le programme s'était mal fermé et que la radio est restée en AM, il la remet en CW au démarrage suivant et le signale. Avec **Icom IF 12 kHz: anche in RTTY (beta)**, tout cela vaut aussi pour la RTTY.

**Qui vous appelle en split.** En HF, en RUN et avec le split actif, la colonne **Elenco** du panadapter montre qui vous appelle : indicatif, fréquence et force. D'abord les multiplicateurs et les nouveaux ; ceux déjà contactés sont en gris, à la fin. D'un clic, l'écoute va là et l'indicatif entre dans le champ ; l'émission reste où elle est. Le skimmer doit être allumé.

**Audio de la radio.** Il ne montre que les quelque 3 kHz du filtre. C'est la solution de repli quand tout le reste manque ; c'est là que travaille le skimmer audio (chapitre 7).

**Si la source choisie manque ou s'arrête**, le panadapter passe tout seul à la solution de repli. Quand la source revient, le programme prévient et arrête le panadapter : appuyez sur **Riapri con…** (Rouvrir avec…) dans la barre quand cela vous convient.

> ⚠ Attention : la prise IF et l'IF à 12 kHz n'ont été essayées qu'avec des signaux et des radios simulés. Au premier essai, vérifiez qu'une station de fréquence connue tombe au bon endroit.

À la fermeture de la fenêtre, le SDR s'éteint s'il ne sert pas au CW.

### IC-7610 : I/Q par le port USB 3 pour le panadapter et le skimmer

L'IC-7610 a à l'arrière une prise **USB 3** qui envoie l'I/Q du récepteur : 1,92 million d'échantillons par seconde, soit environ **±960 kHz** autour de la fréquence de la radio. YA-CONTEST peut l'utiliser à la place d'un SDRplay comme source du **panadapter** et des **skimmers CW et RTTY** : même spectre, cascade, étiquettes des spots, clic = QSY, bouton droit = split, zoom. En HF on voit presque une bande entière ; en VHF, avec la radio sur la FI d'un transverter, l'échelle montre les vraies fréquences (144 MHz, pas 28 MHz) grâce au transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Paramètres › Radio, manipulateur et audio… › Transverter › Sur la radio)). Avec l'IC-7610, les skimmers travaillent sur environ ±200 kHz autour de la fréquence de la radio (leur I/Q est réduit à 480 kS/s pour ne pas charger le PC). Le canal CW en diversity reste réservé au SDRplay.

**Ce qu'il faut.**

- Le **pilote D3XX de FTDI** (la prise USB 3 de l'IC-7610 est une puce FTDI FT60x, « IC-7610 SuperSpeed-FIFO Bridge », USB 0c26:0029). L'utilisateur l'installe depuis le site FTDI (page « D3XX drivers ») : sous Windows FTD3XX.dll, sous Linux libftd3xx.so, sous macOS libftd3xx.dylib. **Il n'est pas inclus dans YA-CONTEST** et le programme ne le charge que s'il est présent ; sans lui, le panadapter IC-7610 indique qu'il manque et le reste du programme fonctionne comme toujours. Icom distribue aussi le pilote dans son paquet I/Q pour HDSDR (à vérifier avec la version installée).
- Un **bon câble USB 3** branché **directement** au PC, sans hub. Si le périphérique disparaît au bout d'un moment, rebranchez le câble ou éteignez et rallumez la radio.
- Le CAT de la radio connecté comme d'habitude (USB 2, LAN ou COM) : le centre du spectre est la fréquence lue via CAT.
- Aucun autre programme (HDSDR ou similaire) ne doit tenir ouvert le port I/Q en même temps.

**Paramètres** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Paramètres › Radio, manipulateur et audio… › Panadapter)) :

- **Sorgente I/Q** (Source I/Q) : choisissez **IC-7610 (USB 3 I/Q)** ;
- **IC-7610: libreria D3XX** (IC-7610 : bibliothèque D3XX) : vide = chercher la bibliothèque dans les chemins standard ; sinon le fichier (par ex. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) ou le dossier qui la contient. À côté il est indiqué si la bibliothèque a été trouvée ;
- **IC-7610: spostamento del centro (Hz)** (IC-7610 : décalage du centre (Hz)) et **IC-7610: spettro invertito** (IC-7610 : spectre inversé) : voir plus bas.

À l'ouverture du panadapter, YA-CONTEST ouvre la prise USB 3, active la sortie I/Q de la radio (commande CI-V 1A 0B 01) et la désactive toujours à la fermeture (1A 0B 00), même quand on quitte le programme. Si la radio n'est pas là ou si le câble se débranche, le panadapter l'indique et réessaie tout seul toutes les 3 secondes. Quand la radio change de fréquence, le centre du spectre la suit et la cascade défile de côté au lieu de repartir.

**À vérifier au premier essai avec la radio.** Deux choses n'ont pas pu être essayées sans IC-7610 :

1. **Où est le centre.** YA-CONTEST considère comme centre de l'I/Q la fréquence de la radio lue via CAT (VFO MAIN). Accordez un signal connu (une balise, une porteuse de calibrateur, une station CW au battement nul) et regardez si la ligne orange de la radio tombe sur le signal. Si le signal apparaît décalé d'une quantité fixe, écrivez la différence dans **spostamento del centro (Hz)** (décalage du centre (Hz)) (positive si le centre de l'I/Q est au-dessus de la fréquence de la radio). Vérifiez aussi si l'I/Q suit le récepteur MAIN ou SUB et la fréquence affichée par la radio (par exemple en CW ou avec le RIT) ; s'il suit le SUB, gardez la fréquence de travail sur le MAIN.
2. **Spectre inversé.** Montez la fréquence de la radio de quelques kHz : les signaux sur le spectre doivent se déplacer vers la gauche. Ou mettez la radio quelques kHz sous un signal connu : il doit apparaître à droite de la ligne orange. Si c'est le contraire, cochez **spettro invertito** (spectre inversé).

**Linux : droits sur le périphérique USB.** Sans droits, l'IC-7610 apparaît mais ne s'ouvre pas (le panadapter l'indique). Créez en administrateur le fichier `/etc/udev/rules.d/60-ic7610.rules` avec une ligne qui donne l'accès au groupe de votre utilisateur, pas à tous (pas de `0666`) :

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Puis `sudo udevadm control --reload-rules && sudo udevadm trigger`, vérifiez que vous êtes dans le groupe (`groups` ; sinon : `sudo usermod -aG plugdev $USER` et nouvelle connexion) et rebranchez le câble. À la place de `plugdev` vous pouvez utiliser un groupe dédié auquel seul votre utilisateur appartient.

> ℹ Remarque : Le protocole de la prise USB 3 (commandes CI-V sur le tube 0x02, réponses sur le 0x82, I/Q 16 bits sur le 0x84) est celui documenté par ic7610ftdi de Christoph Berg DF7CB (licence MIT). Avec YA_FAKE_IC7610=1 dans l'environnement, le panadapter IC-7610 utilise une radio simulée, pour essayer l'interface sans radio.

### Transverter

Dans **Impostazioni › Radio, keyer e audio… › Transverter** (Paramètres › Radio, manipulateur et audio… › Transverter) :

- **Sulla radio** (Sur la radio) : la radio travaille sur la fréquence intermédiaire (ex. 28 MHz) et le transverter amène dans la bande (ex. 144 MHz avec un oscillateur à 116 MHz). Le programme affiche, enregistre et envoie au cluster la vraie fréquence ; quand vous changez de fréquence (bandmap, champ indicatif, macros) la radio reçoit la bonne fréquence intermédiaire.
- **SDR sulla IF della radio** (SDR sur la FI de la radio) (activé par défaut) : le SDR branché sur la fréquence intermédiaire du transverter de la radio fait la même soustraction, RF − oscillateur : avec 144,350 MHz et un oscillateur à 116 MHz le SDR va sur 28,350 MHz, pas sur 144,350.
- **Sull'SDR** (Sur le SDR) : un SDR qui reçoit derrière son propre transverter (prioritaire sur la case ci-dessus).
- **Oscillatore sopra** (Oscillateur au-dessus) : pour les transverters où la vraie fréquence est oscillateur moins FI.

### Balises

Dans **Impostazioni › Radio, keyer e audio…** (Paramètres › Radio, manipulateur et audio…) la case **Beacon** (Balise) (activée par défaut) bloque l'émission dans les segments des balises : 144,400–144,500, 432,400–432,490 et 1296,800–1296,994 MHz (vraie fréquence, même avec le transverter). On peut y aller écouter pour contrôler la fréquence ; si l'on essaie d'émettre (macros, CW, voix, TUNE) un avertissement apparaît et la radio ne passe pas en émission.

### PTT et délais

| PTT | Fonctionnement |
|---|---|
| cat | commande CAT à la radio |
| dtr / rts | ligne du **Porta PTT** (Port PTT) ; vide = le port de la CW si la CW est sur DTR/RTS (ex. DTR = CW, RTS = PTT), sinon le port du CAT |
| vox | aucune commande du programme |

| Délai | Par défaut | Fonction |
|---|---|---|
| Ritardo PTT → CW (Délai PTT → CW) | 50 ms | attente entre le PTT et le premier signe CW (radio et relais de l'ampli) |
| Ritardo PTT → RTTY (Délai PTT → RTTY) | 150 ms | tonalité du mark (AFSK) ou PTT activé sur le mark (FSK) avant le premier caractère |
| Ritardo PTT → voce (Délai PTT → voix) | 100 ms | dans la fenêtre des macros ; seule compte la partie que le PTT n'a pas déjà attendue |
| Coda del PTT (Traîne du PTT) | 30 ms | le PTT reste activé après la fin du message |

### TUNE

Le bouton **TUNE** émet une porteuse pendant les secondes de **TUNE (secondi)** (TUNE (secondes)) (par défaut 5, de 1 à 60). Appuyez de nouveau sur TUNE, ou sur Esc, pour arrêter.

| Mode | Émission |
|---|---|
| CW, SSB | la radio passe en CW, manipulateur abaissé ; avec le manipulateur audio une tonalité continue à la tonalité CW, la radio reste en SSB |
| CW via CAT uniquement | porteuse fixe en RTTY, sur le mark, avec le PTT |
| RTTY | en AFSK seulement la tonalité du mark ; en FSK le PTT activé avec la ligne au repos sur le mark |

À la fin de l'accord, la radio revient au mode précédent.

### Amplificateurs

Section **Amplificatore** (Amplificateur) de la fenêtre de la radio :

| Modèle | Connexion |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM série S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, ou réseau |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, ou réseau |
| FlexRadio PowerGenius XL | réseau |

L'état apparaît dans la barre du bas : OPER/STBY/TX, bande, puissance, ROS, température et une éventuelle panne (avec ⚠, en couleur d'alarme). **Clic** sur l'état : OPER/STBY. **Ctrl+clic** : réinitialisation des alarmes. Avec **Banda automatica** (Bande automatique) l'ampli suit la bande de la radio, jamais pendant l'émission.

> ⚠ Attention : Les protocoles des amplificateurs ont été testés avec des simulateurs construits d'après les documents officiels, pas sur un véritable amplificateur. Détails dans `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bandes de l'amplificateur

L'amplificateur ne travaille que sur les bandes **autorisées** : celles que le modèle couvre, moins celles que vous excluez dans **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Paramètres › Radio, manipulateur et audio… › Amplificateur › Bandes exclues pour l'ampli) (par exemple le 6 m sans antenne, ou le 60 m si vous ne voulez pas l'ampli là : sur l'Italab le 60 m passe par le filtre du 40 m et c'est votre choix).

| Modèle | Bandes couvertes |
|---|---|
| ACOM série S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, 60 m compris |
| ACOM 2000A | 160–10 m, sans 60 ni 6 m |
| PowerGenius XL | 160–6 m, sans 60 m |

Quand la radio passe sur une bande non autorisée, selon **Fuori dalle bande ammesse** (Hors des bandes autorisées) :

- **STBY automatico** (STBY automatique) (par défaut) : l'ampli passe en STBY et l'on émet sans lui ; aucune commande de bande vers cette bande. Avant chaque émission du programme (CW, RTTY, voix, clavier CW) le programme attend que l'ampli confirme le STBY : s'il ne le confirme pas dans la seconde, il n'émet pas.
- **Blocca la trasmissione del programma** (Bloquer l'émission du programme) : pas de PTT tant que vous ne revenez pas sur une bande autorisée.
- **Solo avviso** (Avertissement seulement).

Avec **Rimetti OPER** (Remettre OPER) l'ampli repasse tout seul en OPER au retour sur une bande autorisée, mais seulement si le STBY avait été mis par le programme, sans alarme et après que l'ampli a confirmé la bonne bande. Jamais de commandes de bande, STBY ou OPER pendant l'émission.

Les bandes du contest ne **bloquent jamais** l'amplificateur : hors contest on trafique aussi pour les diplômes, WARC et 60 m compris. Avec **Avvisa quando la banda non è del contest aperto** (Avertir quand la bande n'est pas celle du contest ouvert) seul un avertissement apparaît.

> ⚠ Attention : Le programme ne contrôle que les émissions qui passent par lui. Le PTT au pied, le VOX ou un manipulateur branché sur la radio, et les amplificateurs qui suivent la radio tout seuls (CAT, BCD, Flex), échappent au contrôle : le programme peut seulement mettre l'ampli en STBY. Pour un blocage sûr il faut du matériel (par exemple la ligne INHIBIT du KPA500 et du KPA1500).

#### ACOM 2000A : préchauffage, haute tension et « ne répond pas »

À l'allumage, les tubes du 2000A chauffent pendant **2 minutes et demie** (manuel ACOM, § 4.1 ; moins si vous le rallumez moins d'une minute après l'extinction). Pendant ce temps l'amplificateur reste en STBY et on émet seulement avec la radio.

- Dans la barre du bas apparaît **RISCALDAMENTO 2:13** (PRÉCHAUFFAGE 2:13) avec le compte à rebours. Le décompte part du message « allumage effectué » de l'amplificateur, ou de l'impulsion d'allumage envoyée par le programme.
- **OPER reste bloqué** tant que l'amplificateur ne confirme pas la haute tension : message « HV ON », passage en OPERATE, ou mesure de la haute tension au-dessus de 1000 V. Si le décompte arrive à zéro sans confirmation, la barre affiche **RISCALDAMENTO: attesa alta tensione** (PRÉCHAUFFAGE : attente haute tension) et OPER reste bloqué. Le clic sur OPER en montre la raison.
- Si le programme se connecte à un 2000A déjà allumé, la haute tension arrive en quelques secondes par les mesures (couple « pl » dans les mesures standard). Tant qu'elle n'arrive pas, la barre affiche **HV non confermata** (HV non confirmée).
- Après l'extinction (commande ou bouton de la télécommande) apparaît **RAFFREDDAMENTO** (REFROIDISSEMENT) avec les minutes écoulées : les ventilateurs tournent jusqu'à ce que l'amplificateur s'éteigne de lui-même.

**Amplificatore non risponde: è acceso?** (L'amplificateur ne répond pas : est-il allumé ?) Si l'amplificateur (ACOM S ou 2000A) n'envoie rien pendant 5 secondes, cet avertissement apparaît. Si le programme sait l'allumer (lignes DTR/RTS, toutes les deux par défaut), l'avertissement a le bouton **Accendi** (Allumer) : il envoie l'impulsion sur les lignes DTR/RTS du port (3 secondes pour le 2000A, 1 pour les S). Le protocole du 2000A n'a pas de commande d'allumage : il faut le câble qui amène DTR/RTS à l'entrée d'allumage. Tant que l'amplificateur se tait, le **clic sur l'état** de l'ampli l'allume aussi au lieu de basculer OPER/STBY. Après une extinction commandée l'avertissement n'apparaît pas, mais le clic pour allumer reste.

**Messages d'erreur du 2000A.** L'amplificateur envoie les erreurs sous forme de numéro (Exx) et de paramètre. Ni le protocole ni le manuel officiel ne disent à quel texte correspond chaque numéro, donc la barre affiche « Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM » (Erreur Exx (paramètre yy) : le message est sur l'écran de la télécommande ACOM). Le vrai texte est sur l'écran. Ci-dessous, les messages du tableau 8-1 du manuel ACOM 2000A (juillet 2020), traduits, avec le remède conseillé. Les avertissements V1–V4 (retirer l'excitation, excitation trop forte, données utilisateur perdues, avertissement pile) ont déjà leur nom.

| Message à l'écran | En français | Que faire |
|---|---|---|
| ADC - OVERFLOW | convertisseur A/N hors échelle | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | panne de l'unité de commande d'antenne | contrôlez le câble entre la prise INTERFACE et l'unité d'antenne |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relais d'antenne fermé (ou ouvert) alors qu'il ne devrait pas l'être | CTR |
| ARC FAULT | décharge (arc) | réessayez ; contrôlez câble, commutateur, antenne et terre (contacts desserrés, isolement) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | protection automatique : excitation coupée | l'excitation n'a pas été retirée dans les 10 s après « REMOVE AND REDUCE DRIVE POWER » |
| BAND SWITCH SYSTEM MALFUNCTION | panne du commutateur de bande | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | panne ou tension de polarisation trop basse | SP5 ; CTR |
| CAT CONNECTION FAULT | panne de la liaison CAT | contrôlez le câble CAT et les réglages CAT de l'amplificateur et de la radio |
| COVER INTERLOCK OPEN | interrupteur de sécurité du capot ouvert | contrôlez le capot ; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF présente au mauvais moment | puissance induite par un émetteur proche ? CTR ; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | fréquence d'excitation hors gamme | contrôlez la fréquence de la radio ; SP5 |
| DRIVE POWER TOO HIGH | excitation trop forte | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | courant de grille écran / d'anode excessif | RPA |
| FREQUENCY VIOLATION | fréquence non autorisée | il faut l'activation du revendeur pour cette bande (licence) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | air de sortie du tube avant / arrière trop chaud | entrées d'air (derrière) et sortie (au-dessus des tubes) dégagées ; RPA |
| G1: EXCESSIVE GRID CURRENT | courant de grille de commande excessif | RPA |
| G2: CURRENT TOO HIGH | courant de grille écran trop élevé | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | panne du circuit de grille écran | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tension de grille écran trop haute / basse | SP5 ; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | courant / tension des filaments hors limites | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filaments allumés avant le début du temps d'attente | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | haute tension trop haute / basse | RETE |
| HV TOO LOW AT POWER ON | haute tension trop basse à l'allumage | contrôlez le branchement du transformateur (manuel ACOM, § 2.3) ; RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | courant de grille écran / de commande / d'anode présent alors qu'il devrait être nul | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relais d'entrée fermé alors qu'il devrait être ouvert | CTR ; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | panne du condensateur LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | données mémorisées perdues : contrôlez la pile | manuel ACOM, § 8.2 |
| LOW BATTERY DATA IS IN DANGER | pile faible, données en danger | manuel ACOM, § 8.2 |
| LOW AIRFLOW | débit d'air insuffisant | entrées d'air dégagées ; RPA |
| LOW GAIN | gain faible | RPA ; contrôlez le câble entre la sortie de la radio et l'entrée de l'ampli |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflit du microprocesseur / panne du QSK | SP5 (pour le QSK aussi CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tension des moteurs trop haute / basse | RETE (trop basse : contrôlez aussi le transformateur) |
| REFLECTED POWER TOO HIGH | puissance réfléchie trop forte | contrôlez câble, commutateur, antenne et terre ; réglez l'antenne pour le ROS minimal ou utilisez une boîte d'accord ; essayez une autre antenne ; RF induite par un émetteur proche ? |
| REMOVE AND REDUCE DRIVE POWER | retirez et réduisez l'excitation | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF sur l'anode / sur la grille alors qu'elle devrait être nulle | SP5 ; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tension d'écran présente avant la fin de l'attente | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentation interne hors limites | RETE |

Abréviations : **SP5** = éteignez l'amplificateur 5 minutes et réessayez ; **RPA** = réduisez l'excitation de la radio et faites l'AUTO TUNE ; **RETE** = contrôlez la tension secteur et qu'elle corresponde au sélecteur de tension ; **CTR** = contrôlez le câble de commande de la radio vers l'entrée KEY-IN.


### Rotors

D'un à quatre rotors, dans **Paramètres › Rotors d'antenne…**. Le rotor configuré dans les versions précédentes devient automatiquement le rotor 1. Sans rotor, la fenêtre principale reste comme avant.

| Type | Connexion |
|---|---|
| YA-ROT sur ce PC | commandes UDP sur le port 12000 et position en retour sur le 12001 (dans YA-ROT, l'écoute « PstRotator » doit être active) |
| YA-ROT serveur réseau | protocole rotctld : port 4533 pour le premier rotor, 4534 pour le deuxième… |
| Station distante (IP-TRX-CTRL) | rotor 1–4 du serveur, ou tous ensemble, sur la même connexion que la radio (serveur 0.6.5 ou suivant) |
| Hamlib | modèle Hamlib du rotor et port |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | port série |
| PstRotator | commandes UDP (par défaut 127.0.0.1:12000) |
| Format N1MM | UDP, port 12040 |

**Pour chaque rotor** : nom, couleur (aiguille et lobe sur la carte), **bandes desservies** (aucune case cochée = toutes), largeur du lobe, antenne bidirectionnelle, correction de la lecture, **décalage** pour quand ils tournent ensemble (180 = antenne montée à l'envers), élévation (si le rotor en dispose). La **rampe** fait démarrer et s'arrêter le rotor en douceur : 50 % de la vitesse, puis 75 %, puis 100 %, et l'inverse avant d'arriver, avec les secondes de chaque phase au choix. Elle fonctionne avec le Yaesu GS-232B et avec rotctld (YA-ROT server) : les autres contrôleurs n'ont pas de commande de vitesse.

**Panneau.** Une ligne sous le bandeau de la radio : à gauche le rotor commandé (**Tous** = ceux de la bande utilisée), les degrés à taper à la main (avec l'élévation : `120/35`), **±°** (pas de 1, 2, 5 et 10 degrés dans les deux sens : les clics successifs s'additionnent), **→ DX**, **LP** (long path), **⟲** et **⟳** (rotation libre) et **STOP** ; puis un cadre par rotor avec la rose des vents, la position, la destination et, s'il y en a plusieurs, ses propres **→ DX** et **STOP**. Il se désactive dans l'onglet **Options**. Avec la **rotation libre**, l'antenne tourne dans ce sens jusqu'à ce que vous appuyiez sur STOP, ou jusqu'à la butée ou au bord d'un secteur interdit ; il faut un rotor qui indique sa position. À partir de 50 MHz, à côté de STOP, apparaît l'avertissement quand la station saisie est hors du lobe, ou la direction conseillée par le module VHF : **Tourner** y amène l'antenne. Avec **Vent fort** activé dans les options (désactivé par défaut), le programme lit le vent depuis Open-Meteo tous les quarts d'heure et, au-delà du seuil, propose de mettre l'antenne dans le lit du vent ; il ne la bouge pas tout seul.

| Touche | Fonction |
|---|---|
| Alt+L / Alt+Shift+L | tourne les rotors de la bande vers la station du champ de l'indicatif / long path |
| Ctrl+Shift+B | **arrête tous les rotors** |

**Secteurs interdits.** Ils s'écrivent en degrés, dans le sens horaire et séparés par « ; » : `300-20; 90-110`. Le rotor n'y va pas et, s'il est commandé directement, choisit un chemin qui ne les traverse pas ; s'il n'y en a pas, il ne bouge pas et le programme le signale. Avec YA-ROT, PstRotator, le format N1MM et le serveur distant, seule la destination est contrôlée, car ce sont eux qui décident du chemin.

**Sécurité.** Si le rotor est commandé mais que la position ne change pas pendant 10 secondes, ou s'il tourne depuis plus de 120 secondes, le programme l'arrête et avertit (**Rotor bloqué** et **Rotation la plus longue**, 0 = contrôle désactivé). Il faut un rotor qui indique sa position.

Si le rotor ne démarre pas du tout, la commande s'est peut-être perdue : le programme la répète deux fois, avec un avertissement, avant d'arrêter le rotor. Le délai total avant l'arrêt reste le même.

> ⚠ Important : Le STOP et les contrôles du programme ne remplacent pas les butées du rotor.

**Rotation automatique** (onglet **Options**) : se choisit séparément pour la HF, pour 50 et 70 MHz et à partir de 144 MHz, entre **jamais**, **seulement si hors du lobe** et **toujours**. En HF la valeur par défaut est **jamais**, et ceux qui l'avaient activée la retrouvent à partir de 50 MHz. Quand le locator de la station dans le champ de l'indicatif est connu (tapé, issu de la call history ou du chat KST), après 1,2 seconde sans frappe le rotor tourne vers elle ; il ne bouge pas pour des écarts inférieurs à 3°. Dans les concours via la Lune, il ne tourne jamais tout seul : il y a là **Lune**, dans le panneau des rotors. D'un clic, l'antenne suit la Lune, en azimut et, si le rotor en dispose, en élévation, en se déplaçant tous les 2° (le pas et l'élévation minimale sont dans les options) ; si la Lune est basse, elle attend qu'elle monte. STOP, ou toute autre commande au rotor, arrête la poursuite. Le bouton apparaît dans les concours dont le nom contient EME ou MOON, comme l'ARRL EME.

**Course et overlap.** Par défaut, la course va de 0 à 360°. Certains rotors tournent au-delà d'un tour complet, jusqu'à 450° (ex. Yaesu G-450/G-800/G-1000 avec le GS-232, beaucoup de SPID) : avec la **Fin de la course** au-delà de 360, le programme prend le **chemin le plus court** depuis la position actuelle. Si l'antenne est à 400° (c'est-à-dire 40° dans l'overlap) et que vous demandez 30°, le rotor va à 390° au lieu de revenir de 370° ; de 350° vers 10° il passe par le nord et s'arrête à 370°. Valable pour GS-232, SPID, EasyComm et Hamlib (vérifiez que le modèle accepte plus de 359°). **Butée au Sud** est pour les rotors qui traversent le nord. YA-ROT, PstRotator et le serveur distant gèrent eux-mêmes la course.

### SO2R : boîtier OTRSP

YA-CONTEST commande les commutateurs SO2R avec le protocole **OTRSP** (Open Two Radio Switching Protocol de K1XM) : YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI et similaires. Cela se règle dans **Impostazioni › Radio, keyer e audio › SO2R** (Paramètres › Radio, manipulateur et audio › SO2R).

| Case | Par défaut | Ce qu'elle fait |
|---|---|---|
| Dispositivo (Boîtier) | aucun | OTRSP |
| Porta COM del dispositivo (Port COM du boîtier) | | port série (même virtuel) du commutateur |
| Velocità (Vitesse) | 9600 | 9600 8N1 selon le protocole |
| Cuffie (Casque) | seulement la radio qui a le focus | mono (RX1/RX2), stéréo avec la radio 1 à gauche (RX1S/RX2S), stéréo inversée (RX1R/RX2R) |
| Banda al dispositivo (Bande vers le boîtier) | désactivée | à chaque changement de bande envoie BAND1 et AUX1 avec le code BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), pour les sorties auxiliaires utilisées comme décodeur de bande |

Ce que fait le programme :

- Au démarrage il demande le nom et le firmware (**?NAME**, **?FW**) et les affiche dans la barre ; certains boîtiers ne répondent pas, et les commandes partent quand même. Puis il envoie **TX1** et le choix du casque pour la radio qui a le focus.
- **Avant chaque émission** du programme (CW, RTTY, voix, TUNE) il porte le focus d'émission sur la radio qui émet (TX1/TX2) et attend 20 ms pour les relais. **Jamais pendant l'émission** : la commande est refusée.
- Le casque suit la radio qui a le focus, dans le mode choisi. Si le boîtier ne sait pas faire la stéréo, ou l'inversée, il utilise ce qu'il sait faire (règle du protocole).
- Si le boîtier demande d'interrompre l'émission (événement **$AB**, par exemple parce que vous avez changé de radio depuis son panneau pendant le PTT), le programme l'interrompt.
- PTT et CW peuvent passer par les lignes RTS (PTT) et DTR (CW) du même port : choisissez ce port pour le PTT (rts) et pour la CW (dtr) dans l'onglet **Trasmissione** (Émission).

**Test manuel** : le bouton **Prova manuale…** (Test manuel…) ouvre un panneau avec TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, la sortie AUX1 et les requêtes « ? » (ping), ?NAME, ?FW, ?TX et ?RX. En dessous se trouve le journal de ce qui passe sur le port. Il utilise le boîtier déjà allumé, ou ouvre le port choisi dans la fenêtre.

> ⚠ Attention : Aujourd'hui YA-CONTEST commande **une seule radio** : le focus est toujours sur la radio 1, et la radio 2 ne s'essaie que depuis le panneau manuel. Pour le SO2R complet il manque la deuxième radio (CAT), la deuxième ligne de saisie, les touches pour échanger le focus et la stéréo (comme Ctrl+Alt de DXLog) et le CQ alterné entre les deux radios. Le protocole a été testé avec un boîtier simulé, pas avec un vrai commutateur.

## 11. Cluster et spots

Dans **Impostazioni › Rete…** (Paramètres › Réseau…), section **Cluster / RBN / skimmer**, choisissez un nœud dans la liste : 58 nœuds publics avec skimmer CW/RTTY (fichier `data/clusters.csv`), d'abord les serveurs RBN, puis les nœuds italiens, les européens et le reste du monde. À côté du nom figure le type de skimmer. Ou bien choisissez l'une de vos deux **indirizzi tuoi** (adresses personnelles) (hôte:port). Avec **Connetti all'avvio** (Connecter au démarrage) le programme se connecte avec votre indicatif ; par défaut c'est désactivé.

| Activité | Nœud conseillé |
|---|---|
| Concours CW | un nœud proche avec skimmer CW |
| Concours RTTY | `telnet.reversebeacon.net:7000`, ou un cluster avec le RTTY activé (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

En concours, le flux RBN représente des centaines de spots par minute : mieux vaut un nœud proche avec des filtres côté serveur. Les commandes des filtres sont dans `docs/CLUSTER.md`.

### La bandmap

Le panneau **Bandmap e cluster** (Bandmap et cluster) affiche les spots de la bande actuelle des 30 dernières minutes (200 au maximum) à leur fréquence, sur une règle verticale comme dans QARTest :

- **règle à gauche** avec les fréquences ; **clic sur la règle** : la radio va sur cette fréquence (l'info-bulle sous la souris indique où) ;
- **ligne orange** : la fréquence de la radio ; la bandmap la suit ;
- **molette** : fait défiler la bande ; **Ctrl + molette** ou les boutons **+ / −** dans le titre : zoom (le choix est conservé) ;
- les étiquettes voisines ne se chevauchent pas : elles descendent d'une ligne, avec un trait qui pointe vers la vraie fréquence ;
- dans toutes les dispositions automatiques la bandmap est la première colonne à gauche ;
- **Ctrl+A** : fait apparaître ou disparaître la bandmap (dans la disposition large la colonne se ferme et le log s'élargit) ;
- dans **Impostazioni › Rete…** (Paramètres › Réseau…), section **Band map** : l'**ordre** (fréquences croissantes ou décroissantes de haut en bas) et les **espaces libres** : si la case est cochée, les zones de la bande éloignées d'au moins 500 Hz (CW, RTTY, numériques) ou 3,5 kHz (SSB, AM, FM) de tout spot sont colorées avec la couleur choisie (par défaut vert transparent, #3338B000) ; les deux valeurs se modifient là. Ils sont calculés uniquement à partir des spots reçus : un espace sans spot n'est pas forcément libre sur l'air ;

- couleurs comme dans N1MM : en vert les stations qui valent au moins deux multiplicateurs différents, en rouge celles qui en valent un, en bleu clair les nouveaux, en gris barré les doublons ; en gris pâle (non barrées) les stations que le règlement ne vous permet pas de contacter (ARRL DX depuis l'Italie : celles qui ne sont pas W/VE). Elles restent visibles, comptent comme fréquences occupées dans les créneaux libres pour le CQ et Ctrl+Haut/Bas les saute ; l'état est recalculé par rapport au log à chaque changement, par bande et par mode ; Les multiplicateurs sont mis en évidence : indicatif sur fond plein vert ou rouge.
- **le commentaire du spot compte** : le programme y lit les valeurs de l'échange utiles au concours ouvert et s'en sert pour dire si le spot est un multiplicateur. Il reconnaît les références IOTA (« IOTA EU-123 », « EU123 », « EU-123 Isle of X »), les locators (« JN61FW » ; avec deux locators sous la forme « IO91<ES>JN70 » c'est le second qui compte, celui de la station spottée), les zones CQ (« Z14 », « zone 14 », « CQZ 14 ») et ITU (« ITU 28 »), les codes des listes du concours (provinces, États des USA, provinces VE, sections…) quand il n'y en a qu'un dans le commentaire ou que le mot-clé est présent (« PROV NA », « STATE IN », « DOK P03 »). Les mots courants qui ressemblent à des codes (IN, OR, ME, NA, TO…) ne comptent qu'après le mot-clé. Ce qu'un spot a dit reste connu pour la station même quand arrive ensuite un spot sans commentaire (par ex. du RBN) ; si le commentaire ne dit rien, valent le log, la call history, le pays (IOTA) et les locators connus ;
- dans les concours IOTA la référence lue figure à côté de l'indicatif ; si le multiplicateur est déjà contacté dans le mode du spot mais manque dans l'autre mode sur la même bande, **→SSB** (ou **→CW**) apparaît, et à l'arrivée du spot un bref message en bas (« Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB »). Cela vaut pour tous les concours dont les multiplicateurs comptent par mode ;
- les spots des bandes hors concours ne sont pas pris ; les spots des modes hors concours ne sont pas affichés (le mode est celui déclaré par le spot, sinon il est déduit de la fréquence) ;
- **clic** sur un spot : QSY, indicatif dans le champ et passage en S&P, comme dans N1MM ;
- **Ctrl+↑ / Ctrl+↓** : spot précédent ou suivant sur la bande, en sautant les doublons et les spots masqués par les filtres ;
- **pendant l'émission** (message CW, RTTY ou vocal, clavier CW, PTT fermé, ou la radio qui dit être en TX) le clic sur les spots et sur la règle, Ctrl+↑/↓, le clic sur les étiquettes et sur le spectre du panadapter et les QSY demandés par le module VHF **ne déplacent pas la radio** : seul apparaît l'avertissement « In trasmissione: QSY bloccato » (En émission : QSY bloqué). Ainsi un clic distrait ne change pas la fréquence (ni la bande de l'ampli ou du décodeur de bande) pendant que la RF sort.

**Filtres.** Le bouton **Filtri** (Filtres) dans le titre de la band map ouvre un menu ; les choix sont conservés d'un démarrage à l'autre et valent aussi pour les étiquettes du panadapter (et du panadapter du module VHF) et pour Ctrl+↑/↓ :

- **Afficher les stations contactées sur leur fréquence** : les stations contactées en S&P restent sur la band map là où vous les avez contactées, pendant la durée choisie dans **Garder les stations contactées pendant** (1 heure par défaut). Si un spot du cluster les donne ailleurs, elles sont aussitôt déplacées. Les QSO faits en Run ne sont pas marqués : là, la fréquence est la vôtre ;
- **Signaler les voix vues sur le panadapter (SSB?)** : voir le panadapter ;
- **Écarter les spots FT8 et FT4** : activé par défaut, supprime les spots que les skimmers FT8 de certains clusters envoient par dizaines sur la même fréquence. On les reconnaît au mode, au commentaire ou à la fréquence. Ne s'applique pas si vous trafiquez en FT8 ou FT4 ou dans un concours uniquement numérique ;
- **Nascondi i doppi** (Masquer les doublons) ;
- **Nascondi i già collegati (banda e modo)** (Masquer les déjà contactés (bande et mode)) : aussi les stations que le règlement permettrait de recontacter ;
- **Solo moltiplicatori** (Multiplicateurs seulement) ;
- **Punti minimi** (Points minimum) : seulement les spots qui vaudraient au moins ces points (les stations non contactables disparaissent) ;
- les **sources** : spots du cluster, RBN et skimmers du cluster, skimmer de ce PC, chat ON4KST (panadapter seulement) ;
- **Mostra tutto** (Tout afficher) enlève les filtres.
- **M'avertir quand on me spotte** : un avertissement quand votre indicatif apparaît sur le cluster pendant que vous appelez CQ, en particulier si la fréquence ou l'indicatif sont erronés. Activé par défaut. Si le règlement de votre catégorie interdit le cluster, ne l'utilisez pas.

Avec un filtre actif, le bouton est en gras et indique combien de spots il masque, ex. « Filtri (12) ». Les stations grises non contactables restent visibles tant qu'aucun filtre ne les enlève. Les spots masqués **comptent quand même** comme fréquences occupées dans les créneaux libres pour le CQ : un doublon masqué ne fait pas apparaître un créneau libre là où quelqu'un est en l'air.

Sans cluster, le panneau indique « Cluster non collegato: Impostazioni › Rete. » (Cluster non connecté : Paramètres › Réseau.).

**Envoyer un spot.** La macro `{SPOT}` (par défaut CW F10) envoie `DX frequenza nominativo` (DX fréquence indicatif) pour l'indicatif du champ.

### Ouvertures de bande (d'après les spots)

**Affichage › Ouvertures de bande (d'après les spots)…** montre, pour chaque bande HF et continent, combien de stations différentes ont été entendues depuis votre continent au cours des 10 dernières minutes et l'évolution des 3 dernières heures. Avec au moins 5 stations, la bande est mise en évidence : elle est ouverte. Un clic sur la bande y amène la radio. Il faut le cluster connecté, de préférence avec le RBN.

### Où l'on m'entend (RBN)

**Affichage › Où l'on m'entend (RBN)…** montre quels skimmers entendent votre CQ : pour chaque bande et continent, combien il y en a sur les 15 dernières minutes, l'intensité médiane et l'évolution des 3 dernières heures. En dessous figure la liste des skimmers, du plus fort au plus faible. Cela sert à choisir la bande et l'antenne, ou à voir s'il vaut mieux changer de fréquence. Les skimmers n'entendent que la CW et le RTTY, et il faut un nœud du cluster qui envoie les spots RBN.

## 12. Multi-opérateur

Plusieurs copies de YA-CONTEST en réseau partagent le log, avec l'interlock d'émission. Cela se règle dans **Impostazioni › Rete…** (Paramètres › Réseau…), section **Multi-operatore (più PC in rete)** (Multi-opérateur (plusieurs PC en réseau)).

1. Tous les postes ouvrent le même concours.
2. Sur un poste : **Collega più postazioni** (Relier plusieurs postes) activé, **Questa postazione** (Ce poste) = principale (principal).
3. Sur les autres : secondaria (secondaire), avec l'**Indirizzo della principale** (Adresse du poste principal) (ex. 192.168.1.10).
4. **Nome della postazione** (Nom du poste) différent sur chacun (ex. RUN1, MULT ; vide = nom du PC).
5. Même **Porta TCP** (Port TCP) (par défaut 12070) et même **Parola segreta** (Mot secret) sur tous.
6. **Trasmettitore** (Émetteur) : 1 (run) ou 2 (mult / TX2).

Les QSO de chaque poste arrivent dans le log des autres ; les modifications et suppressions aussi. Un log déjà rempli démarre avec la première synchronisation. L'état de la connexion et les messages de chat reçus apparaissent dans la barre du bas. À côté du log se trouve le fichier `.multiop.json` avec l'état du partage. Dans les contests à numéro de série, le numéro est **réservé auprès de la station principale** quand vous transmettez l'échange (en phonie, quand vous passez de l'indicatif à l'échange) : c'est celui qui va dans le log, et deux opérateurs n'envoient jamais le même. Si le QSO n'aboutit pas, le numéro reste un trou dans la série. Si la station principale ne répond pas, un avis indique que le compteur de ce PC est utilisé.

### Règles d'émission

Avec **Regole di trasmissione** (Règles d'émission) sur « Automatica (dal contest e dalla categoria) » (Automatique (d'après le concours et la catégorie)) les règles proviennent du règlement du concours ouvert et de la catégorie (chapitre 4) :

| Catégorie | Concours | Règles |
|---|---|---|
| single-op | tous | Multi-Single (10 minutes) : un signal à la fois |
| MULTI-OP, LIMITED ou UNLIMITED | tous | sans limites (multi-multi) : un signal par bande |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two du concours : deux signaux sur des bandes différentes, 8 changements de bande par heure d'horloge et par émetteur |
| MULTI-OP, TWO | autres | Multi-Two générique (8 changements/heure par TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single avec station mult sur une autre bande uniquement pour les nouveaux multiplicateurs, règle des 10 minutes |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | un signal à la fois, 10 minutes par bande, pas de station mult |
| MULTI-OP, ONE | WW Digi | un signal à la fois, 8 changements de bande par heure au maximum |
| MULTI-OP, ONE | autres | Multi-Single (10 minutes) |

La fenêtre indique quelle règle s'applique au concours ouvert. Les autres entrées de la liste imposent un règlement.

Avant chaque émission (macro, voix, TUNE, clavier CW) le poste demande l'autorisation ; si les règles ne le permettent pas, l'émission ne part pas et la barre du bas en indique la raison. Le poste TX2 n'émet que si l'indicatif en cours est un nouveau multiplicateur, là où la règle l'exige.

> ⚠ Attention : Les règles d'ARRL DX, WAE, All Asian et WW Digi sont marquées dans le code comme à vérifier d'après le règlement en vigueur.

## 13. Réseau : Club Log, QRZ, QLog, score en ligne, WSJT-X

Tout se trouve dans **Impostazioni › Rete…** (Paramètres › Réseau…) ; avec OK les connexions redémarrent.

### Autres programmes (UDP)

**Messaggi UDP come N1MM** (Messages UDP comme N1MM) (vers 127.0.0.1:12060) : RadioInfo et spots, pour des programmes comme HamContestMap, rotors, statistiques et **décodeurs de bande en réseau**. Les QSO partent par les voies d'envoi. Plusieurs destinations se séparent par une espace, ex. `127.0.0.1:12060 192.168.1.255:12060` (la seconde est le broadcast du réseau domestique).

**RadioInfo** part **tout de suite** à chaque changement de bande, de mode, d'émission (début et fin de TX), de split ou de fréquence TX, de Run/S&P, et quand la fréquence se déplace de plus que le seuil **RadioInfo subito oltre (Hz)** (RadioInfo immédiat au-delà de (Hz)) (par défaut 1000 Hz ; les petits déplacements s'additionnent). Les changements rapprochés, comme le VFO tourné vite, sont regroupés : au maximum 5 paquets par seconde, et le dernier état part toujours. Sans changement il part de toute façon toutes les 10 secondes, comme N1MM. Le paquet a les champs de la documentation de N1MM : `Freq` et `TXFreq` en **dizaines de Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` et `FocusRadioNr` (1 pour l'instant), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (l'opérateur de service), `FunctionKeyCaption` (la dernière touche F utilisée), `RadioName` et `IsConnected` (la radio reliée par CAT).

**Décodeurs de bande en réseau.** Les décodeurs de bande qui lisent le RadioInfo de N1MM, comme le **StationLink 8** et le **GhostBD** de HRS (Ham Radio Server), commutent antennes et filtres d'après `Freq` et `RadioNr` : ajoutez à la destination l'adresse du décodeur (ou le broadcast du réseau) avec le port qu'il écoute, en général 12060. Dans StationLink l'échelle est « Hz per unit = 10 ». Avec l'envoi immédiat, le décodeur commute un instant après le changement de bande, et non jusqu'à 10 secondes plus tard.

**Vie d'invio dei QSO** (Voies d'envoi des QSO) : chaque QSO enregistré part sur toutes les voies activées, autant qu'on veut, chacune avec son format, son adresse et son port (plusieurs destinations avec « ; ») :

| Format | Pour | Remarques |
|---|---|---|
| N1MM (XML) | HamConnect de HamAward (127.0.0.1:12060), N1MM et les programmes qui le lisent | aussi les corrections et suppressions de QSO |
| WSJT-X ADIF | logs de station qui reçoivent les QSO de WSJT-X (ex. Log4OM sur le 2237), autres instances de log | comme le message « Logged ADIF » de WSJT-X |
| ADIF | logs qui acceptent un QSO en ADIF par UDP | texte ADIF pur |

Le **nominativo di stazione** (indicatif de station) d'une voie remplace le vôtre sur cette voie : il sert pour un Award sur HamAward, qui veut l'indicatif de la station spéciale. Par défaut il y a deux voies : HamConnect/N1MM et le log de station sur le 2237 (désactivée).

> ⚠ Attention : N'envoyez pas une voie sur le port où YA-CONTEST reçoit de WSJT-X : deux programmes sur la même machine ne peuvent pas écouter le même port (sauf en multicast). Les QSO de YA-CONTEST qui reviennent sont de toute façon ignorés.

**WSJT-X / JTDX / MSHV / NBMODES** (désactivé par défaut, port 2237) : les décodages apparaissent dans le Testo ricevuto (Texte reçu), les QSO enregistrés par WSJT-X entrent d'eux-mêmes dans le log (« Registrato da … » (Enregistré par …)), avec le locator décodé si l'échange ne le contient pas ; le même QSO arrivé deux fois est écarté. Le mode suit WSJT-X. Si le port est déjà utilisé par un autre programme (JTAlert, GridTracker, un autre logiciel de log), utilisez l'**Indirizzo multicast** (Adresse multicast) 224.0.0.1, la même dans WSJT-X (Settings › Reporting › UDP Server) : ainsi tout le monde reçoit.

### Score en ligne

Le score en ligne publie votre score déclaré sur des tableaux en temps réel pendant que le concours se déroule. **Par défaut il est désactivé** : YA-CONTEST n'envoie rien tant que vous ne l'activez pas.

**Comment l'activer.** De deux façons, au choix :

- pour un seul concours : **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Paramètres › Données et catégorie de ce concours… › Envoyer le score), ou **Impostazioni › Rete… › Questo contest** (Paramètres › Réseau… › Ce concours) ;
- pour tous les concours : **Impostazioni › Rete… › Tutti i contest** (Paramètres › Réseau… › Tous les concours).

Les nouveaux concours partent toujours désactivés, sauf si vous avez choisi **Tutti i contest** (Tous les concours).

**Ce qui est envoyé et à qui.** Toutes les **n minutes** (5 par défaut, de 2 à 60) part un message XML `<dynamicresults>`, le même format que N1MM, Win-Test, DXLog et QARTest. Il contient :

- indicatif, opérateurs (seulement les indicatifs) et club ;
- la catégorie du concours : opérateur, assistance (ASSISTED ou NON-ASSISTED), bandes, puissance, mode, émetteurs, station, durée et overlay ;
- zone CQ et ITU, section ou province, préfixe DXCC et locator ;
- pour chaque bande QSO, points et multiplicateurs ; puis les totaux et le score.

Le log n'est pas envoyé : aucun indicatif contacté, aucun e-mail, aucune adresse. Choisissez les serveurs :

| Serveur | Comment on envoie | Compte |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST vers `https://contestonlinescore.com/post/`, XML en UTF-8, authentification HTTP Basic | Profil gratuit sur contestonlinescore.com/profile : **Nominativo COSB** (Indicatif COSB) et **Password COSB** (Mot de passe COSB). L'indicatif principal authentifie aussi les autres indicatifs du profil. |
| **contestscope.com** (ContestScope) | Pas d'envoi séparé : ContestScope affiche les scores arrivés sur COSB | Le cocher active COSB. Le compte ContestScope ne sert que pour les vues personnelles (MY RACE, Cockpit). |
| **contest.run** (Live Score de R4WW) | POST vers `http://contest.run`, même XML | Facultatif. Sans **utente** (utilisateur) ni **password** (mot de passe) l'envoi est anonyme et pendant le concours l'indicatif apparaît en partie masqué. Avec un utilisateur enregistré (gratuit, il doit correspondre à l'indicatif du concours) le score est protégé. L'adresse documentée n'est pas chiffrée. |
| **Altri server** (Autres serveurs) | Un par ligne, même XML (ex. `https://hamscore.com/postxml/`), avec **Utente** (Utilisateur) et **Password** (Mot de passe) communs | Selon le serveur. |

Certains concours ont des noms différents d'un serveur à l'autre, et YA-CONTEST les adapte tout seul. Par exemple le Contest delle Sezioni ARI devient ARI-SEZIONI. L'IARU R1 VHF devient VHF-REG-1 sur COSB et REG1-50, REG1-145 ou REG1-432-UP sur contest.run, selon la bande de la catégorie.

**Erreurs et nouvelles tentatives.** La barre affiche un avertissement seulement quand le résultat change. Les avertissements sont en italien : indicatif ou mot de passe non acceptés, concours fermé ou non reconnu, catégorie refusée, serveur injoignable. Sans réseau, ou avec le serveur momentanément hors service, l'envoi est retenté après 1, 2, 4… minutes, jamais plus souvent que l'intervalle choisi. Les erreurs qui ne se résolvent pas d'elles-mêmes, comme un mot de passe erroné ou un concours fermé, ne sont retentées qu'à l'intervalle suivant. Seul le dernier score compte : les scores intermédiaires non envoyés sont abandonnés. **Ultimo invio** (Dernier envoi) affiche le résultat et **Invia ora** (Envoyer maintenant) envoie tout de suite, avec les réglages déjà enregistrés.

> ℹ Remarque : Par rapport aux versions précédentes l'envoi est passé au format documenté par contestonlinescore.com : XML brut avec indicatif et mot de passe. Avant, on envoyait un champ de formulaire sans authentification. Si vous aviez activé **Invia il punteggio** (Envoyer le score), le choix reste et vaut pour tous les concours. Au premier démarrage un avertissement rappelle de saisir l'indicatif et le mot de passe COSB. Si vous ne l'aviez pas activé, il reste désactivé.

> ⚠ Attention : Certains règlements limitent ce qu'une station NON-ASSISTED peut regarder pendant le concours. ContestScope, par exemple, masque les détails par bande selon la catégorie déclarée. Vérifiez le règlement du concours.

### Sauvegarde

**Cartella di copia (anche cloud)** (Dossier de copie (cloud aussi)) : par exemple le dossier OneDrive ou Dropbox. Le log est copié tous les 10 QSO et toutes les 10 minutes.

### Club Log

Avec **Invia i QSO a Club Log** (Envoyer les QSO à Club Log) chaque QSO qui vient d'être enregistré part vers clublog.org dans le concours **DXpedition** ; avec **Anche nei contest** (Aussi en concours) dans tous les concours. Sans réseau, les QSO restent en file d'attente et partent quand il revient. Il faut **E-mail**, **Password** (de préférence l'« Application Password » de Club Log), **Nominativo del log** (Indicatif du log) (vide = celui de la station) et la **Chiave API** (Clé API), que Club Log fournit sur demande à son helpdesk.

**File › Invia tutto il log a Club Log** (Fichier › Envoyer tout le log à Club Log) envoie tout le log en un fichier : pour le premier envoi ou après une longue absence de réseau.

### QRZ.com

**Cerca i nominativi su QRZ** (Rechercher les indicatifs sur QRZ) : après une courte pause de frappe, nom, ville, locator, QSL manager et LoTW apparaissent sous le champ. Données complètes avec l'abonnement XML de QRZ ; sans lui, seulement une partie. **Invia i QSO al logbook QRZ** (Envoyer les QSO au logbook QRZ) (DXpedition, ou aussi en concours) avec la **Chiave API del logbook** (Clé API du logbook), qui se copie depuis les paramètres du logbook sur qrz.com.

> ℹ Remarque : Dans les concours qui interdisent les bases de données d'indicatifs (WRTC), le check partial n'utilise que les indicatifs déjà contactés ; le N+1 et QRZ sont désactivés.

**LoTW et QRZ une fois le concours terminé.** **File › Invia i QSO a LoTW e QRZ…** (Fichier › Envoyer les QSO à LoTW et QRZ…) envoie aux deux plateformes les QSO du log ouvert que vous n'avez pas encore envoyés. Cela vaut pour tous les concours et pour le log de station. Cochez où envoyer et appuyez sur **Invia** (Envoyer) ; le résultat apparaît sous chaque entrée, et le log garde la trace de ce qui est déjà parti.

- **LoTW** passe par **TQSL** de l'ARRL, que vous devez avoir installé avec votre certificat. Choisissez la **Station Location** (elle doit correspondre à l'indicatif utilisé dans le log). Le mot de passe du certificat, s'il y en a un, est demandé par TQSL.
- **QRZ.com** demande la **Chiave API del logbook** (Clé API du logbook), dans les paramètres du logbook sur qrz.com. Les QSO partent un par un, environ deux par seconde : 1000 QSO prennent une dizaine de minutes. **Ferma** (Arrêter) interrompt ; la fois suivante, on repart de là où vous en étiez.

Les doublons et les QSO « Non contare » (Ne pas compter) ne sont pas envoyés. Un QSO corrigé après l'envoi revient parmi ceux à envoyer. **Invia di nuovo anche i QSO già inviati** (Renvoyer aussi les QSO déjà envoyés) recommence depuis le début : QRZ et LoTW reconnaissent les doublons.

### QLog

[QLog](https://github.com/foldynl/QLog) est le carnet de trafic de station d'OK1MLG. Avec **Invia i QSO a QLog** (Envoyer les QSO à QLog) (Impostazioni › Rete › QLog (Paramètres › Réseau › QLog)) chaque QSO enregistré va aussi dans le log de QLog, dans tous les concours (les doublons non). **File › Invia tutto il log a QLog** (Fichier › Envoyer tout le log à QLog) envoie le log entier et saute les QSO que QLog a déjà (même indicatif, bande, mode et minute) : on peut le répéter sans créer de doublons. Il y a deux **Metodi** (Méthodes) :

- **Database (qlog.db)** (Base de données) : YA-CONTEST écrit directement dans le fichier de QLog. **File qlog.db** (Fichier qlog.db) vide = celui par défaut : Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db` ; **Sfoglia…** (Parcourir…) pour un autre fichier. Avant d'écrire, YA-CONTEST contrôle la version du schéma du log (testé jusqu'à la 45) et les colonnes nécessaires : s'il ne les reconnaît pas, il n'écrit pas et le signale. Avec **Copia di sicurezza** (Copie de sécurité) active, avant la première écriture de chaque session il copie qlog.db à côté de l'original (`qlog.db.yacontest-data-ora.bak`, les 5 dernières sont gardées). **Prova** (Tester) ouvre le fichier en lecture seule et en affiche le schéma.
- **UDP (WSJT-X Logged ADIF)** : YA-CONTEST envoie chaque QSO comme le fait WSJT-X à l'**Indirizzo UDP di QLog** (Adresse UDP de QLog) (par défaut 127.0.0.1:2237 ; dans QLog : Paramètres › WSJT-X). C'est la méthode la plus sûre pendant que QLog est ouvert : QLog enregistre le QSO lui-même, avec son profil de station. Si YA-CONTEST reçoit aussi de WSJT-X sur le 2237, changez l'un des deux ports.

Ce qui passe : indicatif, date et heure, fréquence, bande, mode et sous-mode, reports, échange envoyé et reçu (STX/SRX et STX_STRING/SRX_STRING), locator et distance s'ils existent, CONTEST_ID (nom Cabrillo du concours), opérateur, indicatif et locator de la station, pays DXCC, continent, zones CQ et ITU (d'après cty.dat), puissance, commentaire. Les champs ADIF sans colonne dans QLog (comme l'échange complet de YA-CONTEST) vont dans le champ « fields » de QLog et ressortent dans ses exports ADIF.

> ⚠ Attention : Avec la méthode Base de données et QLog ouvert, les QSO sont tout de suite dans le fichier, mais le tableau du log de QLog ne se met pas à jour tout seul : QLog relit le tableau quand vous changez de filtre ou cherchez, quand vous enregistrez un QSO dans QLog ou au redémarrage. YA-CONTEST n'écrit que de nouvelles lignes et ne touche jamais celles de QLog : **les corrections et les suppressions faites dans YA-CONTEST n'arrivent pas à QLog** (avec aucune des deux méthodes) ; il faut les refaire dans QLog.

## 14. Exports et envoi du log

Menu **File › Esporta** (Fichier › Exporter) :

| Entrée | Fichier |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = jour du premier QSO), Cabrillo 3 avec l'en-tête et la catégorie du concours, le score déclaré et les QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | un fichier par bande (REG1TEST), jamais des bandes différentes dans le même fichier : `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, dans le dossier que vous choisissez ; le mode de chaque QSO en SSB/CW se déduit des deux reports (2 chiffres = phonie, 3 chiffres = CW) : 1 SSB, 2 CW, 3 émis en SSB et reçu en CW, 4 émis en CW et reçu en SSB. Pour un QSO mixte, il suffit de corriger le report reçu |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Étiquettes QSL (CSV pour l'impression)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Récapitulatif du score…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt` : QSO, points et multiplicateurs par bande, doublons, QTC, ODX, score |

Particularités du Cabrillo, selon les règlements :

- LOCATION : État ou section pour les USA et le Canada, « DX » pour les autres ; pour ARI Sezioni et 40/80 le code ASC (ou NM) ;
- RST dans l'échange uniquement si le concours le prévoit ;
- numéro de série reçu sur 3 chiffres (« 7 » → « 007 ») ;
- références IOTA sous la forme avec tiret (EU-031) dans les concours avec un champ IOTA ;
- colonne de l'émetteur pour WRTC et multi-two ;
- CQ WW RTTY : « DX » pour les stations hors USA et Canada ; IOTA : CATEGORY-DXPEDITION.

**Importer.** **File › Importa › Log Cabrillo o ADIF…** (Fichier › Importer › Log Cabrillo ou ADIF…) ajoute les QSO au concours ouvert, en sautant ceux déjà présents (même indicatif, bande, mode et heure). Dans les concours WAE, le Cabrillo (y compris celui de N1MM) apporte aussi les **QTC**, reçus et envoyés, sans répéter ceux qui y sont déjà. **File › Importa › Definizione di contest N1MM (.udc)…** (Fichier › Importer › Définition de concours N1MM (.udc)…) ajoute un concours (enregistré dans `contest` dans le profil) : vérifiez points et multiplicateurs, l'UDC ne les décrit pas tous.

L'envoi du log à l'organisateur se fait depuis son site ou par e-mail, avec le fichier Cabrillo (ou EDI) exporté.

### Préparer les logs EDI pour l'envoi

**File › Prepara i log EDI per l'invio…** (Fichier › Préparer les logs EDI pour l'envoi…) écrit tout de suite un fichier EDI pour chaque bande contactée dans `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (avec **Cambia cartella…** (Changer de dossier…) vous en choisissez un autre), plus le rapport `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, et les contrôle comme le font les robots de correction (robot IARU/ARI, VHFcc, rapports UBN). En haut, le récapitulatif par bande : QSO, doublons, points, score, ODX, section et catégorie. En dessous, les signalements, bande par bande et les erreurs d'abord : locators manquants, non valides ou à 4 caractères ; locator différent de celui des bases de données (call history, MasterVHF, CALL3, vhf.csv : les deux sont affichés) ou de celui donné par la même station sur une autre bande ; locator identique au vôtre ; fréquence hors de la bande du fichier ; doublons non marqués ; QSO hors des dates ou plus longs que la durée du concours ; RST et numéros de série manquants, non numériques, répétés ou avec des trous ; code de mode qui ne correspond pas aux RST ; indicatifs non valides ; en-tête incomplet (PCall, PWWLo, PSect, PBand, RName, e-mail dans RHBBS, opérateurs pour le multi-opérateur, TName) ; points, totaux et ODX recalculés ; distances inhabituelles sur les hyperfréquences. En Europe, le locator ne change pas pendant le concours : un QSO envoyé avec un autre locator, ou des fichiers de bandes différentes avec des PWWLo différents, sont des erreurs. Un clic sur un signalement sélectionne le QSO dans le log (double-clic sur le log pour le corriger) ; puis **Ricontrolla e riscrivi** (Recontrôler et réécrire). Si la section du règlement n'a pas été choisie, la fenêtre le dit et **Dati e categoria…** (Données et catégorie…) permet de la choisir. **Apri cartella** (Ouvrir le dossier) montre les fichiers prêts à être chargés sur le site du concours.

La vérification signale aussi : indicatif jamais vu et presque identique à un indicatif connu depuis le même locator, locator différent de celui habituel d'une station, indicatifs de plus de 14 caractères, lignes de plus de 75 caractères, lettres accentuées, entrées répétées ou dans le désordre dans l'en-tête.

### Statistiques et vérification des logs

**Fichier › Statistiques et vérification des logs…** crée des pages web à publier : score, QSO par heure et par bande, continents, multiplicateurs, pays et une carte zoomable avec pays DXCC, call areas, carrés et groupes IOTA. Dans les concours avec locator, il y a aussi les distances et les QSO les plus lointains. Les pages s'ouvrent même sans Internet et se copient telles quelles sur n'importe quel espace web.

**Le concours ouvert** : la page de votre log.

**Un dossier de logs** : les logs Cabrillo, EDI ou `.yalog` de plusieurs stations, par exemple ceux reçus par l'organisateur d'un concours. Le programme reconnaît le concours, recalcule les scores et recherche chaque QSO dans le log du correspondant. Les résultats sont :

| Résultat | Signification |
|---|---|
| confirmé | les deux logs concordent |
| non vérifiable | l'autre station n'a pas envoyé son log : le QSO compte |
| indicatif erroné | le QSO est dans le log d'une station à l'indicatif presque identique : annulé |
| échange erroné | l'échange noté n'est pas celui transmis : annulé |
| absent de l'autre log | l'autre station a envoyé son log, mais le QSO n'y est pas : annulé |
| bande différente | les deux stations l'ont noté sur des bandes différentes : annulé |
| heure différente | les deux heures sont trop éloignées : le QSO compte, avec un avertissement |
| non admis | hors horaire, bande non prévue ou non permis par le règlement : annulé |

L'écart d'heure admis et la pénalité se choisissent dans la fenêtre. Le RST n'est pas comparé. Les lignes QTC du WAE ne sont pas recoupées. Le classement est un calcul du programme, pas le résultat officiel du concours.

**Comparaison de 2 à 4 logs du même concours** : une page avec le score et les QSO heure par heure, les QSO et les multiplicateurs par bande, les pauses et les stations contactées par un seul. Pour chaque station elle liste les multiplicateurs manqués, avec l'heure et l'indicatif de ceux qui les ont contactés. Vos propres logs de différentes années conviennent aussi. La page contient les QSO de tous les logs comparés : ne la publiez qu'avec l'accord de leurs auteurs.

Sous la carte de chaque station, **Revoir le concours** montre les liaisons dans l'ordre où elles sont arrivées ; le curseur permet d'aller à une heure précise.

Dans les concours CW, la vérification liste aussi les caractères le plus souvent mal copiés, par exemple 5 écrit H : à chacun les siens dans le rapport privé, ceux de tous sur la page d'accueil.

Le résultat va dans `Documenti/YA-CONTEST/statistiche` : le dossier `sito` est à publier ; le dossier `rapporti-privati` contient un fichier par station avec ses erreurs et **ne doit pas être publié** : on envoie à chacun le sien. Les pages ne contiennent ni noms, ni e-mail, ni adresses, ni locators précis de la station, seulement le carré (JN70).

Les groupes IOTA apparaissent sur la carte si vous avez téléchargé la liste (**Paramètres › Bases de données**) : pleins ceux contactés sur la bande choisie, avec le seul contour ceux contactés sur d'autres bandes. Seuls les groupes contactés figurent dans les pages, pas la liste.

La même chose sans fenêtres, en ligne de commande :

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

La première commande n'a besoin que de `--statistiche`, la seconde de deux logs ; le reste peut être omis.

## 15. Paramètres, fenêtre par fenêtre

### Stazione (Station)

| Case | Fonction |
|---|---|
| Nominativo (Indicatif) | votre indicatif |
| Locatore (6 caratteri) (Locator (6 caractères)) | pour les distances, les azimuts et les concours VHF |
| Zona CQ, Zona ITU (Zone CQ, Zone ITU) | déduites de l'indicatif (cty.dat) à chaque changement ; ne les modifiez que si vous opérez depuis une autre zone |
| Sezione / stato (ARRL, RAC…) (Section / État) | État ou section pour les USA et le Canada ; tous les autres « DX », qui se remplit tout seul |
| Provincia (Province) | sigle de la province (ex. NA) : ARI DX, 40/80, concours italiens |
| Codice ASC Sezione ARI (Code ASC de la section ARI) | ex. C08 : va dans le champ LOCATION pour ARI Sezioni et 40/80 ; vide = non membre (NM) |
| Club e numero socio (Club et numéro de membre) | pour les concours de club (ex. INORC 123, MF 456) ; vide = numéro de série |
| Riferimento IOTA (Référence IOTA) | uniquement si vous émettez depuis une île (ex. EU-031) |
| Potenza (W) (Puissance (W)) | |
| Antenna (Antenne) | |

Avec OK le concours est rouvert et les points sont recalculés.

### Radio, keyer e audio (Radio, manipulateur et audio)

**Radio (CAT con Hamlib)** (Radio (CAT avec Hamlib))

| Case | Par défaut | Fonction |
|---|---|---|
| Collegamento (Connexion) | nessuna radio (aucune radio) | chapitre 10 |
| Radio | | modèle de la liste Hamlib |
| Porta COM del CAT (Port COM du CAT) | | uniquement pour port COM/USB |
| Indirizzo IP della radio (Adresse IP de la radio) | | uniquement pour le réseau LAN |
| Porta di rete (Port réseau) | 0 | 0 = standard (Icom 50001, Kenwood 60000) |
| Utente della radio (Utilisateur de la radio) | | Icom : utilisateur du menu Réseau de la radio ; Kenwood : administrateur ou utilisateur KNS |
| Password della radio (Mot de passe de la radio) | | |
| Audio dalla rete (Audio par le réseau) | désactivée | réception et émission audio via LAN |
| Account Kenwood (Compte Kenwood) | amministratore (administrateur) | décochée = utilisateur enregistré KNS (le TS-990S n'a qu'un seul compte) |
| Velocità (Vitesse) | 19200 | bauds du port CAT |
| Porta condivisa (ponte interno) (Port partagé (pont interne)) | activée | nécessaire quand CAT, PTT et manipulation sont sur le même port |
| Indirizzo rigctld (Adresse rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Dossier de Hamlib) | vide | vide = libhamlib dans le dossier du programme et dans les chemins standard |

**Trasmissione** (Émission)

| Case | Par défaut | Fonction |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Délai PTT → CW (ms)) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (Délai PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (Traîne du PTT (ms)) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) (Port PTT (DTR/RTS)) | vide | chapitre 10 |
| Manipolazione CW (Manipulation CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer (Port CW / Winkeyer) | vide | vide = port du PTT si le PTT est sur DTR/RTS d'un autre port (interface à deux lignes : DTR = CW, RTS = PTT), sinon port du CAT |
| Velocità CW (WPM) (Vitesse CW (WPM)) | 28 | 10–60 ; ensuite on la change avec PgPréc/PgSuiv |
| Peso del CW (Poids de la CW) | 50 | 25–75 |
| Audio e PTT via TCI (Audio et PTT via TCI) | désactivée | SunSDR / ExpertSDR : messages vocaux, AFSK et TUNE en RTTY via TCI, PTT compris |
| Indirizzo TCI (host:porta) (Adresse TCI (hôte:port)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (secondes)) | 5 | 1–60 |
| Numeri tagliati in CW (Chiffres abrégés en CW) | solo 5NN (5NN seulement) | « solo 5NN », « 5NN, 0 → T », « 5NN, 0 → T, 9 → N » dans le numéro de série envoyé (ex. 001 → TT1) |
| Trasmissione RTTY (Émission RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK (Port FSK) | vide | chapitre 8 |
| Tono mark (Hz) (Tonalité mark (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Filtres de la radio)

| Case | Par défaut | Fonction |
|---|---|---|
| Filtro per ogni modo (Filtre pour chaque mode) | activé | à chaque changement de mode, la radio prend le filtre de ce mode |
| CW, stretto / largo (Hz) (CW, étroit / large (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, étroit / large (Hz)) | 250 / 500 | 200–3000, autour des tonalités |
| SSB, stretto / largo (Hz) (SSB, étroit / large (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Réception CW)

| Case | Par défaut | Fonction |
|---|---|---|
| Decodificatore CW (Décodeur CW) | activé | texte CW depuis l'entrée audio |
| DeepCW | activé là où il existe | grisée si le modèle ou ONNX Runtime sont absents (paquet Windows 7) |
| Numeri abbreviati (Chiffres abrégés) | activé | dans le numéro de série reçu N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filtre CW de la radio (Hz)) | 500 | largeur utilisée quand la radio ne communique pas la sienne : le décodeur cherche dans cette plage et la cascade l'affiche |
| Pitch CW (Hz) (Tonalité CW (Hz)) | 600 | tonalité de la CW en réception réglée sur la radio |
| Nominativo dal decodificatore (Indicatif depuis le décodeur) | activé | en S&P l'indicatif reconnu va tout seul dans le champ vide ; en RUN il est seulement proposé |
| Decodifica guidata da MASTER.SCP e call history (Décodage guidé par MASTER.SCP et la call history) | activé | indicatifs du décodeur et des skimmers (CW et RTTY) comparés avec MASTER.SCP, call history, log et band map ; incertains avec « ? », texte reçu jamais réécrit |
| Skimmer audio (banda passante del ricevitore) (Skimmer audio (bande passante du récepteur)) | activé | décode ensemble toutes les CW dans le filtre de la radio et les met dans la bandmap (SKM) |
| Canali dello skimmer audio (Canaux du skimmer audio) | 8 | signaux décodés ensemble (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR minimal du skimmer audio (dB)) | 10 | 4–30 ; plus bas = plus de signaux faibles mais plus d'erreurs |

**Audio** : **Ingresso (dalla radio)** (Entrée (depuis la radio)) et **Uscita (verso la radio)** (Sortie (vers la radio)), par défaut les cartes son par défaut. Ensuite la **riduzione del rumore in SSB** (réduction du bruit en SSB) (RNNoise, désactivée par défaut), la **Uscita per l'ascolto** (Sortie d'écoute) (le casque ou les haut-parleurs **du PC** : l'audio nettoyé ne s'entend que là, pas sur la radio), la **Miscela** (Mélange) (70 %) et la **Riserva audio** (Réserve audio) (30 ms) : chapitre 9.

**Schermo** (Écran) : **Disegno software** (Rendu logiciel) en cas de fenêtre noire, de scintillement ou de blocages avec d'anciens pilotes vidéo ; s'applique au prochain démarrage.

**Amplificatore** (Amplificateur) : Modello (Modèle), Porta COM dell'ampli (Port COM de l'ampli), Velocità (Vitesse) (0 = standard du modèle), Indirizzo IP (Adresse IP) (ampli en réseau ; vide = port COM), Porta di rete (Port réseau) (0 = standard), Banda automatica (Bande automatique) (activée par défaut).

**SO2R (dispositivo OTRSP)** (SO2R (boîtier OTRSP)) : Dispositivo (Boîtier, par défaut aucun), Porta COM del dispositivo (Port COM du boîtier), Velocità (Vitesse) (9600), Cuffie (Casque, par défaut seulement la radio qui a le focus), Banda al dispositivo (Bande vers le boîtier) (désactivée) et le bouton **Prova manuale…** (Test manuel…). Détails au chapitre 10, « SO2R : boîtier OTRSP ».

**Rotors d'antenne** : fenêtre à part (**Paramètres › Rotors d'antenne…**), avec l'onglet Options et quatre onglets Rotor (chapitre 10).

### Rete (Réseau)

| Section | Cases |
|---|---|
| Cluster / RBN / skimmer | Cluster (liste ou adresse personnelle), Indirizzo tuo n. 1 e n. 2 (Adresse personnelle n° 1 et n° 2), Connetti all'avvio (Connecter au démarrage) |
| Altri programmi (Autres programmes) | Messaggi UDP come N1MM (Messages UDP comme N1MM), Destinazione (Destination) et RadioInfo subito oltre (Hz) (RadioInfo immédiat au-delà de (Hz)) ; WSJT-X / JTDX / MSHV / NBMODES, Porta UDP (Port UDP), Indirizzo multicast (Adresse multicast) |
| Punteggio online (Score en ligne) | Questo contest (Ce concours), Tutti i contest (Tous les concours), Ogni (minuti) (Toutes les (minutes)), contestonlinescore.com avec Nominativo et Password COSB (Indicatif et mot de passe COSB), contestscope.com, contest.run avec Utente (Utilisateur) et Password, Altri server (Autres serveurs) avec Utente et Password, Ultimo invio (Dernier envoi) et Invia ora (Envoyer maintenant) |
| Backup (Sauvegarde) | Cartella di copia (Dossier de copie) |
| Club Log | Invia i QSO (Envoyer les QSO), Anche nei contest (Aussi en concours), E-mail, Password, Nominativo del log (Indicatif du log), Chiave API (Clé API) |
| QRZ.com | Cerca i nominativi (Rechercher les indicatifs), Utente (Utilisateur), Password, Invia i QSO al logbook (Envoyer les QSO au logbook), Anche nei contest (Aussi en concours), Chiave API del logbook (Clé API du logbook) |
| QLog | Invia i QSO a QLog (Envoyer les QSO à QLog), Metodo (Méthode : Database ou UDP), File qlog.db et Sfoglia (Parcourir), Copia di sicurezza (Copie de sécurité), Schemi più recenti (Schémas plus récents), Indirizzo UDP di QLog (Adresse UDP de QLog), Prova (Tester) |
| Multi-operatore (Multi-opérateur) | Collega più postazioni (Relier plusieurs postes), Questa postazione (Ce poste), Nome (Nom), Indirizzo della principale (Adresse du poste principal), Porta TCP (Port TCP), Parola segreta (Mot secret), Regole di trasmissione (Règles d'émission), Trasmettitore (Émetteur) |

La signification est donnée aux chapitres 11, 12 et 13.

### Macro e messaggi vocali (Macros et messages vocaux)

Sections **Macro CW** (Macros CW) et **Macro RTTY** (Macros RTTY) (12 lignes chacune ; dans la section RTTY aussi **A capo automatico** (Retour à la ligne automatique)) et **Fonia (SSB)** (Phonie (SSB)) : chapitres 6 et 9. La fenêtre s'ouvre aussi par un clic droit sur un bouton F.

### Les menus en bref

| Menu | Entrées |
|---|---|
| File (Fichier) | Nouveau concours, Ouvrir un log, Ouvrir le dossier des logs ; **Esporta** (Exporter : Cabrillo, ADIF, EDI, CSV, étiquettes QSL, récapitulatif du score) ; **Importa** (Importer : log Cabrillo ou ADIF, définition N1MM, macros N1MM) ; Envoyer tout le log à Club Log ; Envoyer tout le log à QLog ; Préparer les logs EDI pour l'envoi ; Vérification du règlement ; Quitter (Alt+E); Statistiques et vérification des logs |
| Modifica (Édition) | Annuler la dernière modification du log (Ctrl+Shift+Z) ; Modifier le QSO sélectionné ou le dernier (Ctrl+Shift+S) ; Supprimer le QSO sélectionné (Suppr) ; Ne pas compter / compter à nouveau le QSO sélectionné (X-QSO) ; Note pour le QSO en cours (Alt+N) |
| Visualizza (Affichage) | Multiplicateurs par bande et par mode (Ctrl+M) ; Heures d'activité et pauses (Ctrl+O) ; Évolution du rate (Ctrl+R) ; Score (Alt+S) ; Bandmap afficher/masquer (Ctrl+A) ; Panadapter (SDRplay / IC-7610) ; Filtre de la radio étroit / large (Ctrl+Shift+F) ; Carte dans les concours VHF oui/non ; Lignes du log (toutes, les 5, 10, 15, 20 dernières) ; Disposition des panneaux ; Polices et taille ; **Tema** (Thème : les six thèmes de NBMODES plus Arancione, Verde et Rosso); Ouvertures de bande (d'après les spots); Où l'on m'entend (RBN) |
| Impostazioni (Paramètres) | Station ; Données et catégorie de ce concours ; Radio, manipulateur et audio ; Réseau ; Macros et messages vocaux (avec le bouton pour le dossier `voce`) ; **Banche dati** (Bases de données : télécharger cty.dat et MASTER.SCP, ouvrir le dossier `dati`, liste IOTA : page de téléchargement et dossier, recharger les bases de données) |
| Aiuto (Aide) | Manuel d'utilisation (Shift+F1; recherche dans le texte Ctrl+F, occurrence suivante F3), Manuel en PDF, Raccourcis clavier (Alt+H) ; Règlements modifiés, Vérifier les règlements maintenant ; Mises à jour du programme (Vérifier maintenant, Installer maintenant, vérification automatique, installation à la fermeture, versions de test) ; fichier de diagnostic ; À propos et crédits; Journal détaillé |

## 16. Raccourcis clavier

| Touche | Fonction |
|---|---|
| Entrée | ESM ou enregistrement style CT (chapitre 5) ; après un clic sur le log, revient au champ de l'indicatif |
| Ctrl+Entrée | enregistre même si un champ ne passe pas le contrôle |
| Espace, Tab | champ suivant (saute le RST déjà rempli) |
| Shift+Tab | champ précédent |
| Inser | son indicatif + échange (en phonie F5 + F2) |
| + | style CT : F3 (TU) et enregistre |
| F1–F12 | macros CW/RTTY ou messages vocaux |
| Esc | arrête l'émission (aussi TUNE et la file des messages vocaux), où que soit le focus |
| Ctrl+F1 / Ctrl+F2 | mode suivant / précédent parmi ceux du contest (comme QARTest) |
| Alt+F1 / Alt+F2 | bande suivante / précédente parmi celles du contest |
| Alt+F9 / Alt+F10 | vitesse CW −2 / +2 WPM |
| Ctrl+T | tune (seulement en CW) |
| Ctrl+Origine / Ctrl+Fin | premier / dernier QSO du log |
| Alt+E | quitte le programme |
| Ctrl+A | fait apparaître ou disparaître la bandmap / cluster |
| Ctrl+O | heures d'activité et pauses (chapitre 5) |
| Ctrl+B / Ctrl+Shift+B | tourne les rotors de la bande vers la station / arrête tous les rotors |
| Ctrl+Shift+F | filtre de la radio étroit / large en CW, RTTY et SSB (chapitre 10) |
| Ctrl+Shift+N | réduction du bruit en SSB (RNNoise) activée / désactivée ; ne s'entend que dans le casque branché au PC (chapitre 9) |
| Alt+F3 | spot au cluster de l'indicatif du champ (ou du dernier QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot : son propre indicatif sur la fréquence actuelle (vérifier que le règlement l'autorise) |
| Alt+T | commande au cluster |
| Alt+N | note pour le QSO en cours (reste dans le log) |
| Ctrl+Shift+S | modifie le QSO sélectionné ou le dernier (numéro de série envoyé) |
| Alt+R / Alt+S / Alt+Z / Alt+M | affiche le panneau Punti (Points) (rate, résumé, zones, multiplicateurs) |
| Ctrl+R | fenêtre « Andamento del rate » (Évolution du rate) (QSO par heure, meilleures 60/10 minutes, projection, objectif) |
| Ctrl+M | fenêtre des multiplicateurs par bande et par mode |
| Alt+W | efface la ligne de saisie |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | annule la dernière modification du log |
| Ctrl+Z | session QTC (concours WAE) : réception, puis émission, puis fermée |
| Alt+Q | fenêtre QTC du WAE : réception, ou envoi de la série hors d'Europe |
| Shift+Alt+Q | demande « QTC? » en CW ou RTTY |
| Ctrl+K, Alt+K | en CW le clavier CW ; en RTTY la zone de texte libre |
| Ctrl+↑ / Ctrl+↓ | spot précédent / suivant non doublon et non masqué par les filtres (passe en S&P ; pas en émission) |
| PgPréc / PgSuiv | vitesse CW ±2 WPM |
| Ctrl+PgPréc / Ctrl+PgSuiv | RIT ±100 Hz |
| Alt+L | rotor vers la station |
| Alt+Shift+L | rotor, long path |
| Suppr (sur le log) | supprime le QSO sélectionné |
| Alt+H | fenêtre des raccourcis clavier (aussi **Aiuto › Tasti rapidi** (Aide › Raccourcis clavier)) |

**Comandi nel campo nominativo** (Commandes dans le champ indicatif) (comme dans QARTest : on les tape et on confirme avec Entrée) :

| Commande | Effet |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | change de mode |
| BM | fait apparaître ou disparaître la bandmap (= Ctrl+A) |
| RPT / NORPT | CQ automatique activé / désactivé : avec RPT activé, en RUN, F1 (ou Entrée avec le champ vide) lance le CQ, qui se répète tout seul après une pause de 3 s à la fin du message ; il s'arrête dès qu'on tape un indicatif, avec Échap, avec une autre macro, en passant en S&P ou avec NORPT |
| RPTn | comme RPT avec une pause de n secondes (ex. RPT5), qui reste comme réglage |
| CWABBREV ou CWA | chiffres abrégés dans le numéro de série CW, chaque commande passe à l'étape suivante : aucun → 0 = T → 0 = T et 9 = N |
| NOCWABBREV ou NOCWA | numéro de série CW en chiffres (599 reste 5NN) |
| LEADINGZERO ou LZ / NOLEADINGZERO ou NOLZ | numéro de série CW avec ou sans zéros initiaux (001 / 1) |
| IMPORTCAB | importe un log Cabrillo ou ADIF |
| RUN / MULT | multi-opérateur : ce PC est RUN (TX1) ou MULT (TX2) |
| OPON | change l'opérateur actuel (va dans les QSO) |
| CLEARLOG | efface tous les QSO du log, après avoir tapé CANCELLA pour confirmer |
| SAVELOGX | copie du log à la racine du lecteur X (Windows seulement), ex. SAVELOGE |
| un nombre | QSY : fréquence en kHz (ou seulement les kHz dans la bande actuelle) |

| Souris | Où | Fonction |
|---|---|---|
| clic / clic droit | bouton du mode | mode suivant (en HF aussi le RTTY) / tous les modes |
| clic droit | bouton F | ouvre la macro de cette touche |
| clic | bande dans le bandeau | QSY sur cette bande |
| clic / Ctrl+clic | état de l'ampli | OPER/STBY / réinitialisation des alarmes |
| double-clic | ligne du log | modifie le QSO |
| clic | indicatif dans le Check partial | dans le champ de l'indicatif |
| clic | spot | QSY, indicatif, S&P |
| clic / Shift+clic / clic droit | Testo ricevuto (Texte reçu) | indicatif / échange / lettres ↔ chiffres |
| clic droit | Texte reçu en CW, ou loin des mots en RTTY | menu « Effacer le texte » |
| clic droit | bandmap | retire le spot sous la souris, ceux de la bande ou tous |
| clic sur − et +, molette | vitesse CW à côté de TUNE | ±1 WPM |
| clic, molette | cascades | chapitres 7 et 8 |

## 17. Règlements : vérification mensuelle et concours inclus

### Concours inclus

Les définitions sont 303 fichiers JSON dans `data/contests/` ; la liste complète, avec code Cabrillo, modes et état des règles, se trouve dans `docs/CONTEST.md`. Chaque définition provient du règlement officiel ; celles marquées « da verificare » (à vérifier) (une cinquantaine) doivent être comparées au règlement avant l'épreuve. Les listes des valeurs admises (provinces, États, sections, comtés…) sont dans `data/lists/` ; dans le même dossier on peut ajouter les fichiers `.sec` de N1MM et `.mlt` de QARTest.

### Vérification mensuelle

Une fois par mois, deux minutes après le démarrage et sans gêner, le programme télécharge les pages officielles des règlements (301 concours ont l'adresse) et les compare à la fois précédente. La première vérification enregistre seulement la situation de départ.

- **Aiuto › Controlla adesso i regolamenti** (Aide › Vérifier maintenant les règlements) : vérification immédiate (quelques minutes).
- **Aiuto › Regolamenti cambiati…** (Aide › Règlements modifiés…) : date de la dernière vérification et les concours dont la page a changé ; un clic sur une ligne ouvre la page officielle. Revérifiez le règlement et, si nécessaire, points et multiplicateurs.

S'il y a des règlements modifiés, un message dans la barre du bas l'indique.

## 18. Problèmes et fichiers de diagnostic

### Erreurs

Les erreurs sont écrites dans `errori.log` dans le dossier `diagnosi` du profil (**Aiuto › Apri cartella della diagnosi** (Aide › Ouvrir le dossier de diagnostic)). Au-delà de 2 Mo, le fichier devient `errori.log.1` et un nouveau est ouvert.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Aide › Créer un fichier de diagnostic (à envoyer aux développeurs)…) enregistre un zip à l'endroit choisi, avec :

- `sistema.txt` : version, système, processeurs, AVX2, audio, DeepRTTY, DeepCW, concours, QSO, bases de données, radio ;
- `errori.log` (et `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log` ;
- `impostazioni-senza-password.json` : les paramètres sans mots de passe, clés, adresses e-mail, utilisateurs ni adresses.

Rien n'est envoyé automatiquement : c'est vous qui envoyez le zip si vous le souhaitez.

### Journal détaillé

**Aiuto › Registro dettagliato › Acceso** (Aide › Journal détaillé › Activé) écrit dans `dettaglio.log` (dossier `diagnosi`) ce que fait le programme, avec les temps et les erreurs. Il est désactivé par défaut : activez-le, reproduisez le problème et créez le fichier de diagnostic. Dans le même menu, vous choisissez les sujets (radio, audio, réseau, panadapter, contest) et effacez le journal.

Le sujet **Tous les spots et la band map** écrit chaque ligne du cluster, les spots écartés avec le motif, les stations déplacées, les marques SSB? et les clics. Cela fait beaucoup de lignes : si vous n'en avez pas besoin, désactivez-le.

Les heures sont en UTC et les lignes identiques rapprochées sont comptées. Il reste au plus 4 fichiers de 5 Mo. Mots de passe, clés et e-mails sont retirés et le locator est raccourci à 6 caractères ; les indicatifs et les messages émis restent.

Si le programme ne s'ouvre pas, lancez-le avec `--verboso` : il enregistre tout dès le premier instant, pour cette fois seulement. Le module VHF écrit dans `dettaglio-vhf.log`.

### Problèmes fréquents

| Problème | Que faire |
|---|---|
| « Hamlib non trovata » (Hamlib introuvable) | Windows : Hamlib est dans le paquet ; Linux : installez `libhamlib4` ; macOS : Hamlib depuis Homebrew ; ou bien saisissez le **Cartella di Hamlib** (Dossier de Hamlib) |
| « La porta del CAT è aperta da Hamlib » (Le port du CAT est ouvert par Hamlib) | activez **Porta condivisa (ponte interno)** (Port partagé (pont interne)) pour utiliser DTR/RTS sur le même port |
| le port série ne s'ouvre pas sous Linux | ajoutez l'utilisateur au groupe `dialout` |
| le RTTY en FSK n'émet pas | vérifiez le port et la ligne FSK, ou choisissez l'AFSK |
| « WSJT-X non collegato » (WSJT-X non connecté) | le port 2237 est utilisé par un autre programme : utilisez l'adresse multicast 224.0.0.1 |
| décodeur CW non disponible | l'entrée audio peut être occupée : le programme réessaie 5 fois ; vérifiez l'**Ingresso** (Entrée) audio |
| fenêtre noire, scintillement, blocages | **Disegno software** (Rendu logiciel) dans Radio, keyer e audio ; ou lancez avec `--render=software` (ou `--render=wgl` pour OpenGL) |
| le PC est lent avec le décodeur C | le mode allégé s'active tout seul sur les PC sans AVX2 avec 1–2 processeurs ; la variable `YA_DEEPRTTY=low` le force, `full` le supprime |
| « Nessuna banca dati » (Aucune base de données) | copiez Master.dta, MASTER.SCP ou la call history dans le dossier `dati`, ou téléchargez MASTER.SCP depuis le menu |
| « Cluster non collegato » (Cluster non connecté) | choisissez un nœud et activez **Connetti all'avvio** (Connecter au démarrage) ; l'indicatif doit être saisi dans Stazione (Station) |

### Essais sans radio

Les variables d'environnement `YA_RTTY_WAV` et `YA_CW_WAV`, contenant le chemin d'un fichier WAV, tiennent lieu d'audio de la radio, en temps réel et en boucle : elles servent à tester les décodeurs RTTY et CW sans radio.

## 19. Licence et crédits

YA-CONTEST est un logiciel libre : GNU General Public License v3.0 ou ultérieure (fichier `LICENSE`). Aucune garantie. Auteur : IC8TEM.

| Partie | Crédits |
|---|---|
| Moteur RTTY | IonoTTY d'OK2ZAW (GPL-3) |
| Décodeur C | DeepRTTY d'e04, exécuté comme dans IonoSpotter |
| Décodeur et cascade CW | CWKey d'IZ0JNY (GPL-3), co-développement IC8TEM ; palette issue d'IP-TRX-CTRL d'IC8TEM |
| DeepCW | réseau d'e04 (deepcw-engine, MIT), portage en C# d'IZ0JNY, avec ONNX Runtime (MIT, Microsoft) |
| CAT et rotors | Hamlib (LGPL-2.1) |
| Rotors et CALL3 | idées et pilotes issus de YA-ROT d'IC8TEM |
| Icom en réseau | portage de wfview (GPL-3), lui-même basé sur kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope Kenwood et Yaesu | manuels des commandes Kenwood ; formats (uniquement les données) tirés de wfview et de n1mm-scope-bridge de N0RC (GPL-3), Yaesu_ACC_Spectrum de MM5AGM (GPL-3), open890 et ts890-n1mm-spectrum de G4IVV (MIT) |
| Station distante IP-TRX-CTRL | protocole, chiffrement, appairage, codec et scope Icom repris d'IP-TRX-CTRL d'IC8TEM (AGPL-3.0, réutilisé par l'auteur dans YA-CONTEST sous GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), d'après libopus de Xiph.Org et d'autres |
| Italab | d'après PC Controller 1K d'IC8TEM |
| Remerciements | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Audio | miniaudio |
| Réduction du bruit en SSB | RNNoise 0.1.1 de Jean-Marc Valin, Xiph.Org et Mozilla (BSD-3-Clause, fichier `RNNOISE-BSD.txt`) |
| Pays | cty.dat d'AD1C (country-files.com) |
| Zones CQ et ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Carte des statistiques | côtes et frontières Natural Earth (domaine public) ; style de la carte et call areas de YA-PROP d'IC8TEM (GPL-3), zones tirées du site de Tim Makins EI8IC |
| Envoi à QLog | format de la base de données et des messages UDP tiré du code de QLog d'OK1MLG (GPL-3) |
| Interface | Avalonia (MIT) ; polices Inter et Roboto Mono (SIL Open Font License) |
| Idées pour le RTTY | MMTTY (AFC, ATC, cascade), 2Tone de G3YYD (raised cosine, mute d'une tonalité, Repeat Match) |
| Messages vocaux | comme WavPTT |
| Module VHF | chat ON4KST et aircraft scatter de NBMODES-IC8TEM (GPL-3, IC8TEM) ; format du protocole ON4KST d'après KST4Contest de DO5AMF (GPL-3) ; format UDP d'AirScout de DL2ALF ; bandes d'après le nom dans le chat, idée et exemples de wtKST de DL2ALF et DL8AAU (GPL-3) ; terrain Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspiration | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Règles des concours | d'après les règlements officiels des organisateurs |

**Aiuto › Informazioni e crediti** (Aide › À propos et crédits) affiche la version et les crédits dans le programme.

## 20. Module VHF : chat ON4KST et aircraft scatter

Le module VHF est un second programme, **YA-CONTEST-VHF**, conçu pour un second écran pendant les contests VHF/UHF. Il s'installe avec YA-CONTEST (dans le menu Démarrer : « YA-CONTEST VHF ») mais ne démarre que si YA-CONTEST est déjà lancé : sinon un avertissement et il se ferme. Ainsi le programme principal reste léger.

> ℹ Remarque : La liaison entre les deux programmes est locale (127.0.0.1, port 12071). Elle s'active dans **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Paramètres › Réseau et cluster… › Liaison du module VHF) (activée par défaut).

### Ce qu'il prend de YA-CONTEST

- votre indicatif et votre locator, le contest et ses bandes ;
- le log : qui vous avez déjà contacté et sur quelles bandes ;
- la bande de la radio ;
- l'indicatif que vous écrivez dans le champ : s'il est dans le chat, il devient la station choisie.

Depuis le module vous pouvez envoyer à YA-CONTEST l'indicatif choisi (**Metti nel campo** (Mettre dans le champ), ou double clic sur l'utilisateur) et faire tourner le rotor vers lui (**Gira il rotore** (Tourner le rotor)) ; depuis les skeds aussi la fréquence et le mode (voir **Sked** plus bas).

### Chat ON4KST

Il faut un compte sur on4kst.org (indicatif et mot de passe). Saisissez-les dans les **Impostazioni…** (Paramètres…) du module ; le mot de passe circule en clair, utilisez-en donc un réservé au chat. Le salon est choisi tout seul selon la bande (50/70 MHz, 144/432 MHz, hyperfréquences…) ou à la main.

- À gauche les messages : en orange ceux qui vous sont adressés, en jaune ceux de la station choisie, en gris les vôtres.
- À droite les utilisateurs avec locator, distance IARU en km, azimut, prochaine fenêtre d'aircraft scatter (✈) et bandes déjà contactées. En **vert** ceux à contacter sur la bande actuelle, en **gris** ceux déjà contactés ; en italique les absents. **Nascondi già collegati** (Masquer les déjà contactés) les retire de la liste. Beaucoup écrivent leurs bandes dans le nom (« Ronny 2m-9cm », « 23/13/6/3 », « SWL ») : le module les affiche après un « + », et en **bleu clair** ceux qui ne déclarent que d'autres bandes. Au-dessus de la liste, vous choisissez l'ordre (indicatif, azimut, distance), la distance maximale en km, **Nascondi assenti** (Masquer les absents) et **Solo questa banda** (Cette bande seulement) ; qui ne déclare aucune bande reste toujours dans la liste.
- **Entrée** envoie le message ; avec **Diretto alla stazione scelta** (Direct à la station choisie) il devient un « /cq INDICATIF … » pour elle seule.

> ⚠ Attention : Le module n'écrit jamais dans le chat tout seul : chaque message part de vous.

### Sked

Sous les utilisateurs se trouve le panneau **Sked**. Le module lit les messages entre vous et une autre station (directs, ou publics avec votre indicatif) et reconnaît les propositions de sked avec fréquence et heure, par exemple « sked 144.360 at 2130 », « QRV 432.200 in 5 min », « pse sked 2m 144300 now », « 1296.200 20:45z », « ok 144.370 cw 21.30 ». Il comprend les mots des skeds (propositions, confirmations, « merci pour le QSO », renoncements, « dans 5 minutes », « maintenant ») en anglais, italien, allemand (aussi suisse, autrichien et luxembourgeois), français (aussi belge), néerlandais/flamand, danois, suédois, norvégien, islandais, finnois, estonien, letton, lituanien, polonais, tchèque, slovaque, slovène, croate, serbe, bosnien, monténégrin, macédonien, bulgare, russe, ukrainien, biélorusse, roumain, hongrois, albanais, grec, turc, espagnol, catalan, galicien, basque, portugais, maltais, irlandais, gallois, géorgien et arménien (même écrits en lettres latines et sans accents). Pour chaque sked : heure UTC, indicatif, locator (du message ou de la liste des utilisateurs), fréquence, bande, mode et état.

| État | Quand |
|---|---|
| proposto (proposé) | l'une des deux stations a proposé fréquence et heure |
| confermato (confirmé) | un « ok », « cfm », « rr », « va bene »… est arrivé (même dans le message de la proposition) |
| fatto (fait) | le QSO avec cette station sur cette bande est dans le log de YA-CONTEST, ou « tnx qso » est arrivé dans le chat |
| scaduto (expiré) | 15 minutes sont passées depuis l'heure fixée sans QSO |

- Une minute avant l'heure la ligne devient **orange**, à l'heure **violette** (pendant deux minutes) ; un avertissement apparaît au-dessus de la liste et dans la ligne des messages de YA-CONTEST. Avec **Suono** (Son) on entend aussi le son d'avertissement du système.
- **Vai** (Aller) (ou double clic sur la ligne, ou Entrée) : YA-CONTEST va sur la fréquence du sked (la vraie : le programme s'occupe du transverter), règle le mode, met l'indicatif et le locator dans le champ et, avec **Gira il rotore** (Tourner le rotor) actif et un rotor configuré, tourne l'antenne vers la station. **Shift+clic** sur Vai (ou l'entrée du menu au bouton droit) tourne par le chemin long.
- **Nuovo…** (Nouveau…), **Modifica…** (Modifier…) et **Elimina** (Supprimer) (ou la touche Suppr) servent pour les skeds pris à la voix, par téléphone ou dans un autre chat. Au bouton droit vous pouvez aussi changer l'état.
- Les skeds sont enregistrés par session, dans le dossier `sked` du profil : en rouvrant le même log vous retrouvez la liste.

> ℹ Remarque : La reconnaissance est prudente : un message sans fréquence dans les bandes du concours, ou sans heure ni mot de sked (sked, QRV, pse, try, ok…), ne crée rien. S'il manque un sked, ajoutez-le avec **Nuovo…** (Nouveau…).

### Aircraft scatter

Une station choisie, le module cherche les avions qui, dans les 15 prochaines minutes, passent au-dessus de l'horizon radio des deux stations, près du trajet (couloir de 25 km). Pour chacun il affiche le début, la durée, le vol, le niveau de vol, la distance au trajet et l'élévation vue de chez vous et du DX. En violet les fenêtres ouvertes maintenant, en rouge celles qui s'ouvrent dans les 3 minutes. **Testo AS in chat** (Texte AS dans le chat) prépare un message avec la prochaine fenêtre, à relire et envoyer.

**Zona forte** dit pendant combien de secondes l'avion passe tout près de la ligne entre les deux stations, là où la réflexion est bien plus forte : au milieu d'un trajet de 650 km, environ 5 km de chaque côté à 144 MHz et 1,7 km à 432 MHz. **Riflessi laterali (beta)**, à activer dans les réglages, sert quand une montagne bouche la ligne directe : il liste les avions hors de la ligne vus par les deux stations. Vous devez tous les deux pointer l'avion, pas l'autre station ; un clic sur la ligne tourne votre antenne. La perte a deux estimations, une optimiste et une prudente, car les mesures manquent encore. Les montagnes ne comptent qu'avec le relief Copernicus ; avec AirScout actif, la liste n'apparaît pas.

Les sources des avions, essayées dans cet ordre :

| Source | Ce qu'il faut |
|---|---|
| serveur VRS (Virtual Radar Server) | adresse, utilisateur et mot de passe ; **Importa il file .feed di AirScout** (Importer le fichier .feed d'AirScout) les lit dans le fichier que vous utilisez déjà avec AirScout |
| airplanes.live | une clé API (les formules sont aujourd'hui payantes) |
| adsb.fi | rien : données ouvertes, pour usage personnel seulement |
| OpenSky | client_id et client_secret de votre compte ; les requêtes consomment des crédits quotidiens |

Les identifiants restent dans le fichier `modulo-vhf.json` de votre profil, sur cet ordinateur : ils ne finissent ni dans les logs ni dans les fichiers de diagnostic.

### AirScout

Si vous utilisez AirScout de DL2ALF, activez son serveur dans les options d'AirScout (UDP, port 9872) : le module lui demande le trajet vers la station choisie et affiche les avions les plus proches avec leur « potentiel » (100 = utile maintenant, 50 = peut le devenir). **Mostra in AirScout** (Afficher dans AirScout) ouvre le trajet sur sa carte. Si AirScout ne répond pas pendant 30 secondes, le module utilise le calcul interne.

### Terrain (Copernicus)

Sans AirScout le module peut aussi vérifier la visibilité optique sur le terrain, la vôtre et celle du DX vers l'avion, avec le modèle numérique Copernicus (GLO-90, environ 90 m ; GLO-30 sur demande). Les tuiles ne se téléchargent que si vous activez **Scarica il terreno Copernicus** (Télécharger le terrain Copernicus) et seulement le long du trajet ; elles restent dans le dossier `dem` du profil. Dans les **Impostazioni…** (Paramètres…) vous choisissez aussi la hauteur de votre antenne et le facteur k (4/3 par défaut).

> ℹ Remarque : Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Outils VHF : Tropo, Dans le lobe, Multibande, MS / EME

En bas, à côté de l'onglet **Aircraft scatter**, il y a cinq onglets d'aide pour le concours. Les réglages se trouvent à la fin de **Impostazioni…** (Paramètres…) du module, dans la partie « Strumenti VHF » (Outils VHF). Le premier, **Pointage**, dit où il vaut la peine de tourner l'antenne : il additionne les kilomètres des stations restant à contacter dans chaque direction (chat ON4KST, cluster, skeds des 10 prochaines minutes et, avec un faible poids, les bases de locators) et fait descendre les directions écoutées récemment. **Tourner**, ou un clic sur la rose, y amène l'antenne. Le **Tour d'écoute** passe d'une direction à l'autre avec les durées que vous saisissez (azimut/secondes, ex. `325/60, 0/60`), avec celles prises **Des meilleures directions** ou **Des sous-carrés les plus peuplés** : il attend pendant que vous émettez ou qu'un indicatif est dans le champ, et se met en pause si vous tournez l'antenne autrement. À côté de chaque étape figurent la ville et les sous-carrés à 6 caractères comptant le plus de stations dans cette direction (ex. «Roma JN61FU 23, JN61GV 23»), comptés dans la base de données du robot IARU (iaru.oevsv.at) à moins de 750 km de vous ; la distance se change dans **Sous-carrés jusqu'à km**. **Tous les sous-carrés** ouvre la liste complète, carré par carré et pour tous les pays : un clic y tourne l'antenne. En dessous se trouvent les pas de **±1, ±2, ±5 et ±10** degrés, la **rotation libre** dans les deux sens et le **STOP**. Avec **Tenir compte de la prévision tropo**, les stations à plus de 200 km pèsent davantage là où la tropo est ouverte. Valable à partir de 144 MHz ; sur 50 et 70 MHz avec sa case ; en HF il est désactivé. Sans rotor, il reste un pense-bête pour tourner à la main.

**Tropo** — prévision de la propagation troposphérique pour les 72 prochaines heures, calculée avec le moteur de **LIVETROPOVHF** d'IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF) : les cartes de l'indice tropo de William Hepburn (dxinfocentre.com) et de F5LEN (tropo.f5len.org) sont lues couleur par couleur et échantillonnées le long du grand cercle depuis votre locator vers les principaux pays (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Afrique du Nord…). Dans la case à côté de **Actualiser**, on choisit la source : les deux cartes ou une seule, ou bien **propre (GFS)**, la prévision « Propre » de LIVETROPOVHF calculée par le module à partir des profils du modèle GFS (NOAA). Elle couvre environ 1000 km autour de votre carré à 4 caractères, toutes les 3 heures pendant 3 jours, avec le même indice de 0 à 10, pour le 144 MHz. Elle télécharge environ 1,5 Mo en une minute et demie, seulement si vous la choisissez, à chaque nouveau calcul du modèle (quatre par jour) ; si la NOAA ne répond pas, elle essaie Open-Meteo. Les conduits minces près du sol peuvent lui échapper.

- Le tableau a une ligne par direction (azimut et distance) et une colonne toutes les 6 heures ; le nombre est l'indice moyen sur le trajet, avec les couleurs de la légende de Hepburn. « Fino a » (Jusqu'à) est la distance jusqu'où la moyenne reste à 3 ou plus.
- La rose à gauche montre les mêmes directions à l'heure choisie dans **Ora** (Heure) : le rayon coloré va jusqu'où le conduit reste ouvert.
- En haut la meilleure ouverture prévue, avec l'azimut vers lequel tourner l'antenne et les bandes à essayer (indice 2–4 : 144 ; 4–6 : aussi 432 ; 6–8 : aussi 1296 ; à partir de 8 : conduit, aussi les hyperfréquences), limitées aux bandes du concours.
- Clic sur une ligne (ou sur le rayon) : détails et **Gira il rotore** (Tourner le rotor) vers cette direction.
- Les cartes se téléchargent comme le fait LIVETROPOVHF (mêmes pages, mêmes fichiers, toutes les 6 heures) et se conservent dans le dossier `tropo` du profil : en rouvrant le module dans les 6 heures elles ne sont pas retéléchargées. Si vous indiquez le dossier d'un **LIVETROPOVHF** installé et qu'il contient des cartes récentes (dossier `Dati`), le module utilise celles-ci sans rien télécharger ; **Apri LIVETROPOVHF** (Ouvrir LIVETROPOVHF) lance le programme pour la carte complète et les spots en temps réel.

> ℹ Remarque : L'indice est une prévision issue d'un modèle : confirmez toujours avec les balises et avec les spots du cluster.

**Nel fascio** (Dans le lobe) — qui se trouve en ce moment dans le lobe de l'antenne. L'azimut vient du rotor de YA-CONTEST (avec **Segui il rotore** (Suivre le rotor)) ; sans rotor vous le choisissez à la main. La largeur du lobe par bande se règle dans **Impostazioni…** (Paramètres…) (par défaut 30° sur 144, 20° sur 432, 12° sur 1296).

- Sources : utilisateurs du chat ON4KST (en gras), spots du cluster à partir de 50 MHz avec locator (du commentaire ou des bases de données), bases de données des locators (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, des mêmes dossiers que YA-CONTEST).
- En gris ceux que vous avez déjà contactés sur la bande actuelle, en orange avec ★ les nouveaux carrés ; en bas la liste des nouveaux carrés dans cette direction. Tri par points (les nouveaux d'abord) ou par distance.
- Un clic sur une ligne met l'indicatif et le locator dans le champ de YA-CONTEST.

**Multibanda** (Multibande) — après chaque QSO apparaissent les bandes plus hautes du concours avec cette station : déjà faites ou à faire, où elle apparaît active (chat ON4KST en ce moment, base EME/GHz, logs des concours précédents dans le dossier des logs) et les points (km IARU). Clic sur une bande pour préparer le message (par défaut « QSY 432.200? », modifiable). **Invia in chat e crea gli sked** (Envoyer dans le chat et créer les skeds) l'envoie en privé dans le chat ON4KST et ajoute à la liste Sked une entrée pour chaque bande à faire (la première dans 3 minutes, puis toutes les 3) ; **Solo sked** (Skeds seulement) n'écrit pas dans le chat. Les bandes que la station déclare dans son nom de chat sont marquées « dichiarata in chat » (déclarée dans le chat).

**MS / EME** — saisissez le locator du correspondant (ou choisissez une station dans le chat).

- À gauche les prochains maxima des principaux essaims météoriques (Quadrantides, Lyrides, Êta Aquarides, Arietides et Zêta Perséides diurnes, Delta Aquarides Sud, Perséides, Draconides, Orionides, Léonides, Géminides, Ursides), avec la date calculée chaque année à partir de la longitude solaire et le ZHR du calendrier de l'IMO (International Meteor Organization). Clic sur un essaim pour le choisir.
- Au centre, heure par heure, la position du radiant vue depuis le point milieu de la liaison et une estimation du rendement (en jaune les meilleures heures) : le radiant doit être au-dessus de l'horizon, de préférence à mi-hauteur et sur le côté par rapport au trajet. Le côté indique de quel côté décaler l'antenne de quelques degrés.
- À droite la Lune (azimut et élévation chez vous et chez le correspondant) et les fenêtres EME des 48 prochaines heures, c'est-à-dire quand la Lune est au-dessus de l'élévation minimale (5° par défaut) pour les deux stations. La position de la Lune vient de LIVETROPOVHF (précision d'environ 0,3°). En haut figurent aussi le Doppler de votre écho et celui avec le correspondant, ainsi que **Suivre la Lune**, qui la fait suivre par le rotor de YA-CONTEST (chapitre 10, « Rotors »).

### Panadapter dans le module VHF

L'onglet **Panadapter** (en bas, à côté de **Aircraft scatter**) montre le même panadapter que YA-CONTEST — spectre, cascade, zoom, échelle fixe, couleurs, étiquettes du cluster, chat ON4KST (en violet) et skimmer — mais sur le second écran, avec le chat. **Stacca in una finestra** (Détacher dans une fenêtre) le place dans une fenêtre séparée ; en la fermant il revient dans l'onglet.

- **Un seul programme à la fois utilise le SDR.** **Apri il panadapter** (Ouvrir le panadapter) demande le SDR à YA-CONTEST : là le panadapter (et la réception CW depuis le SDR) se ferme et le SDR s'ouvre dans le module. Si vous rouvrez le panadapter dans YA-CONTEST, le module ferme le sien et le SDR revient au programme principal ; en fermant le module le SDR redevient libre. Pour garder toujours le SDR dans le programme principal décochez **Panadapter nel modulo VHF** (Panadapter dans le module VHF) dans **Impostazioni › Radio, keyer e audio… › Panadapter** (Paramètres › Radio, manipulateur et audio… › Panadapter) : le module reçoit un refus avec le motif.
- **Source et réglages** (SDRplay, IC-7610, TCI ou ExtIO, gains, transverter, prise IF de la radio, décalage et inversion de l'IC-7610, canaux et seuil du skimmer) restent ceux de YA-CONTEST : le module les reçoit avec la liaison. Depuis le module on choisit seulement la vitesse de la cascade, la moyenne, les couleurs, l'échelle, les spots et le skimmer.
- **Les clics sont exécutés par YA-CONTEST** : clic = QSY, clic droit = split (TX sur la fréquence cliquée ; clic droit sur la ligne rouge = split désactivé), clic sur une étiquette = QSY et indicatif dans le champ comme dans la bandmap. Les mêmes règles que dans le programme principal s'appliquent : pas d'émission dans les segments des balises, aucune commande pendant l'émission.
- **Skimmers CW et RTTY** : ils tournent dans le module sur l'I/Q que le module reçoit, avec une case chacun ; les indicatifs vont dans la bandmap de YA-CONTEST (SKM, balises en ambre) et reviennent sur le panadapter comme étiquettes.

**IC-7610 au-dessus de 50 MHz.** L'IC-7610 reçoit jusqu'à 60 MHz (HF et 6 m). À partir de 4 m (70, 144, 432 MHz…) il faut le transverter de la radio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Paramètres › Radio, manipulateur et audio… › Transverter › Sur la radio)) : l'échelle montre alors la vraie fréquence (FI + oscillateur) et les clics reviennent sur la FI. Si le transverter manque, ou si son oscillateur n'amène pas la bande dans la couverture de la radio, à la place de l'échelle apparaît l'avertissement « IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda … » (IC-7610 au-dessus de 50 MHz : il faut le transverter … pour la bande …) avec le bouton **Apri le impostazioni…** (Ouvrir les réglages…) (il ouvre l'onglet Transverter dans YA-CONTEST) ; le skimmer s'arrête tant que l'échelle n'est pas vraie. La même règle vaut dans le panadapter de YA-CONTEST.
