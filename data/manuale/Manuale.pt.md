# YA-CONTEST - Manual do utilizador

## 1. O que é o YA-CONTEST

O YA-CONTEST ("Yet Another CONTEST logger") é um programa de registo (logger) para concursos (contests) de radioamadores em HF e VHF, escrito por IC8TEM. Funciona em Windows (do Windows 7 SP1 ao Windows 11), Linux e macOS, em C# com .NET 8 e Avalonia. É software livre: GNU General Public License v3.0 ou posterior.

O programa tem **uma única janela**, que se adapta ao ecrã: do portátil de 1024×768 ao monitor de 1920×1080 e mais. Dentro da janela estão o log, o campo do indicativo com a troca (exchange), as macros F1–F12, o check partial, a pontuação, o cluster, o mapa, o texto recebido em RTTY e CW com a sua cascata, e o painel dos QTC no WAE.

O que faz, em resumo:

| Parte | O que contém |
|---|---|
| Concursos | 435 definições de concursos em `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE com QTC, concursos RTTY, VHF IARU e ARI, QSO party…); também se importam as definições UDC do N1MM |
| Pontuação | em tempo real: duplicados, multiplicadores, estado do indicativo em cada banda, distâncias e azimutes, rate, ODX |
| Introdução | Enter ESM como no N1MM ou estilo CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, verificação da troca antes de registar |
| Rádio | CAT com Hamlib (porta COM/USB com ponte interna, ou rigctld), rádios em rede Icom e Kenwood TS-890/TS-990 com áudio LAN, PTT, TUNE |
| CW | WinKeyer, linhas DTR/RTS, tom de áudio ou CW via CAT; descodificador CW com cascata horizontal e DeepCW; teclado CW |
| RTTY | receção com o motor IonoTTY (descodificadores A, B e C = DeepRTTY), cascata vertical como no MMTTY, AFC, ATC, silenciamento de um tom, Repeat Match; transmissão AFSK ou FSK |
| SSB | mensagens de voz WAV processadas como no WavPTT (volume, filtro, compressor), voz composta letra a letra, TCI |
| Periféricos | amplificadores (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotores (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Rede | cluster telnet com skimmer, UDP como o N1MM, WSJT-X/JTDX/MSHV, pontuação online, Club Log, QRZ.com, multioperador com interlock |
| Exportações | Cabrillo 3, ADIF, EDI (um ficheiro por banda), CSV, etiquetas QSL, resumo; importação de Cabrillo, ADIF e EDI |
| Segurança do log | cada QSO é escrito de imediato no disco, anular, cópia de segurança numa pasta |

**Créditos principais.** Motor RTTY: IonoTTY de OK2ZAW (GPL-3). Descodificador C: DeepRTTY de e04. Descodificador CW: CWKey de IZ0JNY (GPL-3), codesenvolvimento IC8TEM; DeepCW de e04 (MIT) com ONNX Runtime. CAT e rotores: Hamlib (LGPL). Protocolos dos rotores e CALL3 do YA-ROT de IC8TEM. Icom em rede: adaptação do wfview. Países: cty.dat de AD1C. Limites das zonas CQ e ITU: HB9HIL (MIT). Interface: Avalonia; tipos de letra Inter e Roboto Mono. Inspiração: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). A lista completa está no capítulo 19.

> ⚠ Atenção: As regras dos concursos marcadas «da verificare» (a verificar) na lista de concursos devem ser comparadas com o regulamento oficial antes da prova.

## 2. Instalação e primeiro arranque

### Pacotes

Não é preciso instalar o .NET: cada pacote já contém tudo.

| Pacote | Sistema | Notas |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bits | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bits | instalador do mesmo pacote |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bits | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 e posteriores, 32 bits | .NET 6, Hamlib incluído, **sem DeepCW**. As ligações à internet usam TLS 1.2: não testado no Windows 7 |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 e posteriores | instalador do mesmo pacote. As ligações à internet usam TLS 1.2: não testado no Windows 7 |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 e posteriores, 64 bits | .NET 6, Hamlib incluído, **sem DeepCW**. As ligações à internet usam TLS 1.2: não testado no Windows 7 |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bits | Hamlib do pacote `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib do pacote `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib do pacote `libhamlib4`, **sem DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **sem DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib do Homebrew; aplicação não assinada |

Os pacotes estão na página *Releases* do projeto no GitHub.

**Windows.** Com o zip: descomprima a pasta e execute `YA-CONTEST.exe`. Com o instalador: siga as páginas (italiano, inglês ou espanhol); pode escolher o ícone no ambiente de trabalho. O instalador pede permissões de administrador, ou então instala só para si.

**Aviso do Windows na primeira instalação.** O YA-CONTEST para Windows não tem a assinatura digital paga. Da primeira vez o Windows pode mostrar «O Windows protegeu o seu PC» com «fabricante desconhecido». Descarregue o programa só da página oficial, `https://github.com/ic8tem/YA-CONTEST/releases`. Se o foi buscar aí, prima **Mais informações** e depois **Executar mesmo assim**. Para ter a certeza de que o ficheiro é o publicado, abra a Linha de comandos na pasta do ficheiro e escreva `certutil -hashfile YA-CONTEST-x.y.z-win-x64-setup.exe SHA256`: o número tem de ser igual ao que está ao lado do nome do ficheiro em `SHA256SUMS.txt`, na mesma página. Se for diferente, não o abra e descarregue-o de novo.

**Linux.** Descomprima e execute `./YA-CONTEST`. Para o rádio é necessário o pacote `libhamlib4`; para as portas série o seu utilizador tem de pertencer ao grupo `dialout`.

**macOS.** Descomprima; a aplicação não está assinada, por isso o sistema pede confirmação na primeira abertura. O Hamlib instala-se com o Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Pastas de dados

Definições, logs e bases de dados não ficam na pasta do programa, mas na pasta do perfil:

| Sistema | Pasta do perfil |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux e macOS | `~/.config/YA-CONTEST` |
| Versão portátil | `profilo` dentro da pasta do programa |

Dentro da pasta do perfil:

| Ficheiro ou pasta | Conteúdo |
|---|---|
| `impostazioni.json` | todas as definições |
| `impostazioni.buona.json` | cópia das definições feita no último arranque bem-sucedido: usa-se sozinha se o ficheiro se danificar |
| `impostazioni.illeggibile-DATA.json` | o ficheiro danificado, posto de lado |
| `edi-scritti.json` | serve para reconhecer os ficheiros EDI alterados à mão |
| `log` | os logs (`.yalog`) e o texto descodificado do dia (`decodifica_AAAAMMGG.txt`) |
| `dati` | bases de dados: Master.dta, MASTER.SCP, call history, CALL3, ficheiros VHF |
| `voce` | letras e algarismos gravados para a voz composta |
| `WAV` | os ficheiros das mensagens de voz |
| `contest` | definições de concursos importadas (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat descarregado (tem prioridade sobre o do programa) |
| `regolamenti.json` | resultado da última verificação dos regulamentos |
| `eccezioni-nominativi.txt` | os países que atribuiu aos indicativos («… è di…» (… é de…), capítulo 5) |

**Versão portátil.** No pacote existe o ficheiro `portable.txt.esempio`. Mude-lhe o nome para `portable.txt`: a partir desse momento as definições e os logs ficam na pasta `profilo` junto ao programa, por exemplo numa pen USB. O instalador não copia `portable.txt`.

### Primeiro arranque

1. Da primeira vez em cada PC abre-se **Bande di questa postazione** (Bandas deste posto): marque as que pode usar daqui. Depois, numa instalação nova, abre-se a **Verifica guidata** (Verificação guiada): um passo de cada vez, verifica indicativo, rádio, transmissão, áudio e o resto (capítulo 15). Se a desligou e falta o indicativo, abre-se a janela **Stazione** (Estação): escreva indicativo e locator.
2. **File › Nuovo contest…** (Ficheiro › Novo concurso…): escolha o concurso (capítulo 4).
3. **Impostazioni › Radio, keyer e audio…** (Definições › Rádio, manipulador e áudio…): ligação do rádio, PTT, CW, RTTY, áudio.
4. **Impostazioni › Rete…** (Definições › Rede…): cluster, UDP, pontuação online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Definições › Bases de dados › Descarregar cty.dat e MASTER.SCP atualizados).
6. Para fonia: **Impostazioni › Macro e messaggi vocali…** (Definições › Macros e mensagens de voz…).

### Atualizar as bases de dados

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Definições › Bases de dados › Descarregar cty.dat e MASTER.SCP atualizados) descarrega `cty.dat` de country-files.com (AD1C) e `MASTER.SCP` de supercheckpartial.com. Os ficheiros vão para o perfil; o programa volta a lê-los de imediato, mesmo durante a prova: países e pontos são recalculados e o log aberto fica como está, com a sua função Anular. Uma mensagem na barra inferior indica o que foi atualizado. Os países que corrigiu («… è di…» (… é de…)) mantêm-se.

**Atualizações do programa.** Em cada arranque (após 15 segundos) e depois a cada 6 horas, o YA-CONTEST verifica no GitHub se há uma versão mais recente. Por predefinição faz tudo sozinho e **nunca durante o concurso**: durante a prova não procura nem descarrega nada, espera pelo fim (**Controlla adesso** (Verificar agora) funciona sempre). Depois descarrega a nova versão em segundo plano, verifica que o ficheiro é idêntico ao publicado (SHA-256 declarado pelo GitHub), avisa com uma mensagem em baixo e instala-a **quando fecha o programa**; da vez seguinte abre já atualizado. Se o concurso do log aberto estiver a decorrer, ou se o último QSO tiver menos de uma hora, não instala nada e espera pelo fecho seguinte. O mesmo se estiver a desligar o PC. Se da mesma pasta estiver aberta outra cópia do YA-CONTEST, ou o módulo VHF aberto por si, a atualização espera pelo fecho seguinte: nesse caso feche o módulo antes do programa. O que foi aberto pelo programa fecha-se sozinho. O log, as definições e o perfil portátil mantêm-se. As mesmas opções estão em **Impostazioni › Rete… › Aggiornamento automatico** (Definições › Rede… › Atualização automática), com o tipo de instalação e a data da última verificação. A forma de atualizar depende de como o instalou:

| Instalação | Como se atualiza |
|---|---|
| Windows com o setup | Ao fechar, o novo setup arranca em silêncio (se tinha instalado para todos os utilizadores, o Windows pede permissão de administrador). |
| Linux com o pacote .deb | Com o apt, como o resto do sistema: o pacote adiciona sozinho o repositório assinado do YA-CONTEST, por isso chega com **Atualizações de software** ou com `sudo apt update && sudo apt upgrade`. As atualizações automáticas do sistema (unattended-upgrades) não lhe tocam, para que não mude em plena prova. Além disso, o próprio programa também o faz: descarrega o pacote novo e instala-o ao fechar; o sistema pede-lhe a palavra-passe. Se o apt já o tiver atualizado, não pede nada. |
| Linux: `.rpm`, Arch, Slackware | O programa descarrega o pacote novo e instala-o ao fechar; o sistema pede-lhe a palavra-passe. |
| Pasta portátil (zip do Windows, tar.gz do Linux, zip do macOS), `.AppImage`, `YA-CONTEST.app` | Ao fechar, a versão nova toma o lugar da antiga: os seus ficheiros (perfil, portable.txt, log) não são tocados. Se algo correr mal, volta sozinha a versão anterior. Com `.AppImage` e `YA-CONTEST.app` a antiga fica ao lado, com o nome a terminar em `.vecchio`, enquanto a nova não tiver aberto: se a nova não arrancar, apague-a e retire `.vecchio` do nome. A pasta tem de ser gravável; se não for, abre-se a página da release. |

**Quanto tempo demora.** A troca dos ficheiros é normalmente questão de segundos; num PC lento ou sobrecarregado pode demorar uns dois minutos. Se entretanto fizer duplo clique no YA-CONTEST, não abre logo: espera pelo fim e abre sozinho, uma só vez.

**Se a atualização se interromper** (corrente, antivírus), com a pasta ou com o setup do Windows, no primeiro arranque o YA-CONTEST repõe a versão anterior, reabre e diz-lho. Se, pelo contrário, não abrir, na pasta dele encontra `RIPRISTINA-YA-CONTEST.cmd` (`ripristina-ya-contest.sh` no Linux e no Mac): faça duplo clique e volta a versão anterior. O ficheiro só existe enquanto a versão nova não tiver aberto bem. Com o setup, o Windows repõe a versão anterior também sozinho, da primeira vez que voltar a iniciar sessão; se tiver instalado para todos os utilizadores, pode pedir-lhe a autorização de administrador.

> ℹ Nota: se o caminho do Windows tiver um acento (por exemplo o utilizador «Nicolò»), até à 0.9.9 a atualização automática não se instalava: descarregue esta versão à mão, as seguintes chegam sozinhas.

**Aiuto › Aggiornamenti del programma** (Ajuda › Atualizações do programa) tem: **Controlla adesso** (Verificar agora); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalar agora a atualização descarregada (e reabrir)); **Torna alla versione precedente…** (Voltar à versão anterior…); **Controllo automatico all'avvio e ogni 6 ore** (Verificação automática no arranque e a cada 6 horas) sim/não; **Scarica da solo e installa alla chiusura** (Descarregar sozinho e instalar ao fechar) sim/não (com «não» abre-se uma janela que pergunta: **Installa ora e riapri** (Instalar agora e reabrir), **Alla chiusura** (Ao fechar), **Più tardi** (Mais tarde), **Salta questa versione** (Ignorar esta versão)); **Anche le versioni di prova** (Também as versões de teste) sim/não (com «não» chegam só as versões oficiais).

**Voltar à versão anterior.** Se uma versão nova não lhe servir, **Aiuto › Aggiornamenti del programma › Torna alla versione precedente…** (Ajuda › Atualizações do programa › Voltar à versão anterior…) descarrega a que tinha antes, verifica-a e repõe-na; log e definições mantêm-se. A versão rejeitada já não se instala sozinha: o programa espera pela seguinte. É precisa internet e não se desce abaixo da 0.9.5. Se com a versão nova abriu logs, faça primeiro uma cópia deles. Com os pacotes Linux o programa descarrega o ficheiro e dá-lhe o comando a escrever.

**Pacotes de Linux.** Quem pede a palavra-passe é o sistema (polkit, comando `pkexec`), não o YA-CONTEST. Se cancelar, se a palavra-passe estiver errada ou se o sistema estiver ocupado, fica a versão anterior e o programa di-lo uma vez; essa versão não volta a ser proposta sozinha. Em **Impostazioni › Rete… › Aggiornamento automatico** (Definições › Rede… › Atualização automática) encontra o motivo e o comando a dar à mão; para tentar de novo: **Aiuto › Aggiornamenti del programma › Controlla adesso** (Ajuda › Atualizações do programa › Verificar agora). Se faltar o `pkexec`, o pacote é descarregado e instala-o você com esse comando. Onde os pacotes não se podem instalar assim (por exemplo no Fedora Silverblue) abre-se a página da release.

> ℹ Nota: Com `.rpm`, Arch e Slackware a atualização automática começa na versão que a contém: essa instala-a à mão, as seguintes chegam sozinhas. A instalação dos pacotes Linux a partir do programa ainda não foi testada em sistemas reais.

Para instalar no Linux com o apt (uma só vez; depois as atualizações chegam sozinhas):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Ou descarregue `ya-contest_<versione>_amd64.deb` da página da release e instale-o com `sudo apt install ./ya-contest_<versione>_amd64.deb`: o repositório adiciona-se sozinho, da primeira vez; se depois o retirar, não volta. Os comandos são `ya-contest` e `ya-contest-vhf`, e as duas entradas estão no menu de aplicações (Radioamadores). Para remover tudo: `sudo apt purge ya-contest`.

**Bases de dados incluídas.** O pacote já contém `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locators VHF) e `vhfdb_eme_ghz.txt` (EME e GHz), na pasta `data/db` do programa: o check partial, o N+1 e os locators funcionam logo. `vhf.csv` e `MasterVHF.dta` provêm da base de dados dos concursos europeus VHF da IARU Região 1. Um ficheiro com o mesmo nome na pasta `dati` do perfil substitui o incluído. No primeiro arranque, e depois a cada 7 dias, o programa descarrega sozinho `cty.dat` e `MASTER.SCP` atualizados (em silêncio; só aparece uma mensagem se houver algo novo). Os locators VHF do robot IARU não são descarregados sozinhos, porque o site não o permite aos programas: fica a cópia incluída até pôr uma nova na pasta `dati`. Se o check partial não encontrar nenhuma base de dados, aparece no painel um aviso com a solução.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Definições › Bases de dados › Abrir pasta das bases de dados…) abre a pasta `dati`. Pode copiar para lá manualmente:

| Ficheiro | Utilização |
|---|---|
| `*.dta` (Master.dta) | check partial; um nome com «VHF» conta como base de dados VHF |
| `*.scp` (MASTER.SCP) | check partial e N+1; o descodificador C do RTTY usa-o para corrigir os indicativos |
| `*history*.txt` | call history: troca já conhecida do indicativo. Se o nome começar pelo código do concurso (p. ex. `CQWWCW_history.txt`) só vale para esse concurso |
| `CALL3*` | locators dos indicativos (VHF) |
| `*VHF*.csv` | locators dos indicativos (VHF) |
| `*EME*.txt` | locators das estações EME |
| `groups.json`, `dxcc_matches_one_iota.json` | lista oficial IOTA: nome do grupo, verificação da referência, referência proposta (ver abaixo) |

As bases de dados são lidas no arranque, em segundo plano; **Impostazioni › Banche dati › Ricarica le banche dati** (Definições › Bases de dados › Recarregar as bases de dados) volta a lê-las sem reiniciar.

**Lista IOTA.** Os ficheiros oficiais de iota-world.org são para uso pessoal não comercial, por isso não estão no pacote e o programa não os descarrega sozinho. Descarregue-os da página **Downloads** de iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…**): são precisos `groups.json` e `dxcc_matches_one_iota.json`. Coloque-os na pasta `dati` (**Elenco IOTA: apri la cartella dove metterlo…**, Lista IOTA: abrir a pasta onde o pôr) e recarregue as bases de dados. Se faltarem, ao abrir um concurso com o campo IOTA aparece uma vez o aviso com a solução; o programa funciona na mesma, sem nomes dos grupos e sem a verificação das referências.

## 3. A janela principal

De cima para baixo:

| Zona | O que contém |
|---|---|
| Barra de menus | File (Ficheiro), Modifica (Editar), Visualizza (Ver), Impostazioni (Definições), Aiuto (Ajuda); à direita nome do concurso, indicativo e relógio UTC; ao lado, quando são precisos, a pausa em curso, os tempos na banda e a contagem decrescente para o fim da prova (capítulo 5) |
| Faixa do rádio | frequência, botão do modo, RUN/S&P, TUNE, estado do rádio; à direita as bandas do concurso entre as deste posto |
| Área dos painéis | log, texto recebido, QTC, check partial, pontos, cluster, mapa |
| Linha de introdução | indicativo, campos da troca, três linhas de informação e, quando são precisos, os avisos e os QSO «Da finire» (Por terminar); à direita as macros F1–F12 em 3 linhas × 4 colunas |
| Barra de estado | QSO, pontos, multiplicadores, QTC, ODX, rate; pontuação; amplificador; à direita o texto transmitido e as mensagens |

### Faixa do rádio

- **Frequência** em kHz, lida do rádio. Fica vermelha, com a indicação «CAT perso» (CAT perdido), quando o rádio já não responde (capítulo 10). Ao lado pode aparecer a vermelho «PTT non rilasciato: controlla la radio» (PTT não solto: verifique o rádio) (capítulo 10). Com o IC-9700, se no rádio estiver escolhido o SUB, na linha de baixo aparece **ascolto 432,200 ⇄** (escuta 432,200 ⇄): log, números e rotor ficam no MAIN, e um clique troca-os. Com o «?» no fim, o programa ainda não sabe qual dos dois recetores mudou de banda (capítulo 10).
- **Botão do modo**. Clique: modo seguinte entre os do concurso; em HF passa-se também pelo RTTY quando o concurso não o prevê (um aviso lembra que os QSO valem 0 pontos). Botão direito: todos os modos (CW, SSB, RTTY, PSK, FT8, FT4, FM, MSK144, JT6M, FSK441). Um modo que o regulamento não prevê é marcado «non previsto dal regolamento: QSO a 0 punti» (não previsto no regulamento: QSO a 0 pontos): esses QSO não dão multiplicadores e a estação pode voltar a ser contactada no modo certo. Um modo não admitido só na banda em uso tem escrito ao lado «solo un avviso» (só um aviso): o QSO regista-se na mesma. FM e AM valem como SSB.
- **RUN / S&P**. Clique: alterna entre um e outro (também Alt+U). Em RUN o botão fica amarelo. Em HF muda também sozinho: F1 põe em RUN e, ao rodar o VFO para fora da frequência do CQ, passa-se a S&P. **Ctrl+Q** volta à frequência e ao modo do CQ, em RUN (capítulo 5).
- **TUNE**: portadora para sintonizar (capítulo 10). Durante a sintonia o botão muda de cor e conta os segundos.
- **− 28 WPM +** (só em CW, ao lado de TUNE): a velocidade do CW com o rato, 1 WPM por clique ou com a roda; PgUp / PgDn mudam 2.
- **Painel da estação** (opcional): uma linha por baixo da faixa, só se houver um rotor (capítulo 10, «Rotores») ou um rádio remoto com IP-TRX-CTRL.
- **Estado do rádio**: nome do rádio e estado da ligação, split, RIT, manipulador e velocidade CW, azimute do rotor, eventuais erros do RTTY.
- **Bandas do concurso** (à direita, no máximo 10), entre as deste posto (capítulo 15). A banda em uso está realçada; para o indicativo que está a escrever, as outras bandas ficam coloridas: multiplicador, novo, duplicado (riscado). Clique numa banda: QSY para a última frequência usada nessa banda no modo atual, ou então para uma frequência típica.

### Barra de estado

À esquerda: `QSO`, `Punti` (Pontos), `Molt.` (Mult.), `QTC`, `ODX` (VHF), `Rate` sobre os últimos 10 QSO; depois a pontuação em grande, o estado do amplificador e, se ligada, a redução de ruído `NR 1,2 %` (CPU usada; clique = liga/desliga). Com a reescuta ligada há também **↺ 30 s** (capítulo 9). À direita: o texto da última transmissão (`TX: …` ou `▶ F1 …` em fonia) e as mensagens do programa, que desaparecem ao fim de 8 segundos.

### Disposição automática

Com **Visualizza › Disposizione pannelli…** (Ver › Disposição dos painéis…) em «automatica» (automática) (predefinição) a disposição depende da largura da janela, dividida pelo tamanho escolhido em Caratteri e dimensione (Tipos de letra e tamanho):

| Largura | Disposição |
|---|---|
| menos de 1200 px (compacta) | à esquerda o bandmap; depois o log, por baixo o texto recebido nos modos digitais; à direita separadores: Check, QTC, Punti (Pontos), Mappa (Mapa) |
| 1200–1700 px (média) | à esquerda o bandmap; log, Check partial fixo, separadores (Mappa, QTC, Punti) |
| mais de 1700 px (larga) | à esquerda o bandmap; ao centro o log com, por baixo, o texto recebido e os QTC lado a lado; à direita Check em cima e separadores em baixo (nos concursos VHF com o mapa: mapa grande em cima à direita, Check e Punti em separadores por baixo) |

Nos concursos VHF o mapa é facultativo: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Ver › Mapa nos concursos VHF: sim/não — mudar) (por omissão sim).

Entre uma coluna e outra há uma divisória que se arrasta com o rato para alargar ou estreitar as colunas (band map, log, check, pontos/mapa); as larguras escolhidas mantêm-se, para cada disposição.

O painel **Testo ricevuto** (Texto recebido) só aparece nos modos digitais (RTTY, PSK, FT8, FT4) e em CW com o descodificador ligado. O painel **QTC** só aparece nos concursos que têm QTC (WAE). Nos concursos com locators o mapa é o dos locators. O mapa dos locators desloca-se arrastando-o com o rato; a roda muda o zoom (fica parado o ponto sob o rato); duplo clique = de novo centrado no seu locator. Um clique num ponto mostra durante 15 segundos os detalhes do QSO: indicativo, hora, banda, modo, troca enviada e recebida, km, pontos e bónus. No título do mapa: **Etichette** (Etiquetas) (nomes dos quadrados, quando há espaço) e **Confini** (Fronteiras) (costas e fronteiras dos Estados, também nos mapas das zonas); as escolhas mantêm-se. A escolha **Stati USA** (Estados dos EUA) mostra os 50 estados (Alasca e Havai no quadro em baixo): a verde os trabalhados (pela troca recebida), com a contagem em baixo.

**Faixa da pontuação.** Por baixo da faixa do rádio, em grande: QSO, pontos, multiplicadores (se o concurso os tiver), QTC e rate. Na faixa do rádio, ao lado do estado do rádio: nos concursos VHF o **ODX** (indicativo e km), com a pontuação à direita na faixa; em HF a **pontuação**. No log a última coluna mostra os multiplicadores novos e, nos concursos com bónus (IAC: quadrado novo), o bónus obtido com esse QSO (p. ex. «bonus +500 JN61»).

**Modo ou banda não admitidos.** Se o regulamento não quiser o modo em que está nessa banda, por baixo dos campos aparece uma linha com contorno e o motivo, por exemplo «⚠ 2 m FM: …». É só um aviso: o QSO regista-se na mesma. Onde a FM é admitida de 10 GHz para cima, nessas bandas não avisa. Desliga-se em **Tasto Invio** (Tecla Enter) (capítulo 15).

**Fim da prova.** Nos últimos 15 minutos, ao lado do relógio, lê-se «Fine fra 12 min» (Fim dentro de 12 min) e depois «GARA FINITA» (PROVA TERMINADA). Os QSO feitos a seguir ficam no log com «(dopo la fine)» (depois do fim) e valem 0 pontos. Só acontece onde as datas e a duração do concurso são certas; o início corrige-se nas horas de atividade (Ctrl+O). Desliga-se em **Tasto Invio** (Tecla Enter) (capítulo 15).

**Linhas do log.** O clique direito numa linha do log abre a janela de edição desse QSO (OK guarda, Cancelar deixa como estava; a pontuação é recalculada do zero em qualquer caso). O clique direito na parte vazia do log abre o menu para escolher quantas linhas mostrar (todas, últimas 5, 10, 15, 20), com as opções para o QSO selecionado; **Ctrl+botão direito** numa linha abre-o para esse QSO. **Visualizza › Righe del log: … — cambia** (Ver › Linhas do log: … — mudar) alterna entre as mesmas opções. Com um número, o log ocupa a altura dessas linhas e o resto do espaço vai para o texto recebido e para a cascata.

### Disposição por zonas personalizada

Em **Visualizza › Disposizione pannelli…** assinale **Personalizzata** (Personalizada) e escolha uma zona para cada painel:

| Zona | Posição |
|---|---|
| Sinistra (Esquerda) | coluna da esquerda |
| Centro | parte superior do centro |
| Centro in basso (Centro em baixo) | parte inferior do centro |
| Destra in alto (Direita em cima) | coluna da direita, em cima |
| Destra in basso (Direita em baixo) | coluna da direita, em baixo |
| Nascosto (Oculto) | o painel não se vê |

| Painel | Zona predefinida |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Texto RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Pontos) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Mapa) | Destra in basso |

Vários painéis na mesma zona tornam-se separadores. Uma zona vazia desaparece; sem centro, a última coluna ocupa o resto do espaço. Os divisores entre as zonas arrastam-se com o rato e as medidas mantêm-se de um arranque para o outro. **Ripristina le zone di serie** (Repor as zonas predefinidas) repõe a tabela acima.

> ℹ Nota: Se tiver posto o QTC em «Nascosto», Ctrl+Z no WAE devolve-o à sua zona predefinida.

### Tipos de letra e tamanho

**Visualizza › Caratteri e dimensione…** (Ver › Tipos de letra e tamanho…):

| Caixa | O que faz |
|---|---|
| Interfaccia (Interface) | tipo de letra de menus, painéis, botões e janelas. Predefinido Inter (incluído, zero cortado); ou um tipo de letra do sistema |
| Spaziatura fissa (Espaçamento fixo) | tipo de letra dos indicativos, campos da troca, log, texto recebido. Predefinido Roboto Mono (incluído, zero cortado) |
| Dimensione (Tamanho) | 80, 90, 100, 110, 125, 140, 160 %: amplia ou reduz toda a janela, texto incluído |
| Anteprima (Pré-visualização) | uma linha de teste com o tipo de letra de espaçamento fixo |

O tipo de letra da interface aplica-se por completo a partir do próximo arranque; o tamanho e o espaçamento fixo de imediato (alguns campos a partir do próximo arranque).

**Por secção da janela.** Por baixo das caixas gerais há uma tabela com uma linha para cada parte da janela: Log, Bandmap e cluster, Check partial, Texto recebido (RTTY/CW), Pontos, QTC, Mapa e Linha de introdução (indicativo, campos da troca e as linhas de informação por baixo; as teclas F1–F12 não). Para cada uma escolha o **tipo de letra** («come il resto» (como o resto) = o geral) e o **tamanho** em pontos, referido ao texto principal da secção (por exemplo os indicativos do check partial ou o campo do indicativo); «auto» = tamanho predefinido, escrito entre parênteses. O resto da secção (títulos, cabeçalhos, campos) cresce ou diminui em proporção, incluindo os indicativos desenhados na bandmap e os textos do mapa. A pré-visualização mostra a escolha; **Ripristina** (Repor) repõe uma linha em «come il resto / auto», **Ripristina tutte le sezioni** (Repor todas as secções) repõe-nas todas. As escolhas valem logo depois de OK, sem reiniciar, e somam-se ao Tamanho geral (%).

**Tema** (menu Visualizza › Tema, Ver › Tema) escolhe um dos seis temas do NBMODES-IC8TEM: **Chiaro** (Claro), **Notte** (Noite), **Nero** (Preto), **Pastello azzurro** (Azul pastel), **Malva** (Malva) e **Scia meteorica** (Rasto meteórico) (Notte, Nero e Scia meteorica são escuros), ou, depois da linha de separação, um dos três temas próprios do YA-CONTEST, todos escuros e pensados para as sessões longas: **Arancione** (Laranja: fundo castanho quente, comandos em laranja, avisos em amarelo dourado), **Verde** (Verde: consola verde-escura, multiplicadores da segunda série em verde-lima) e **Rosso** (Vermelho: fundo quase preto com acentos vermelhos, pouca luz azul: adequado para a noite). Nos três temas as cores de estado continuam distintas: novo indicativo em azul-claro (em Rosso em dourado pálido), novo multiplicador em vermelho, duplicado em cinzento riscado. O ponto marca o tema em uso; a mudança vale de imediato, sem reiniciar, também para a band map, os mapas e as janelas de diálogo, e fica guardada. Por predefinição o tema é Notte; quem usava o antigo tema escuro encontra Notte, quem usava o claro encontra Chiaro.

### Os painéis

**Log.** Colunas: UTC, Banda, Modo, Nominativo (Indicativo) (com «(dupe)» para os duplicados), Inviato (Enviado), depois um campo recebido por coluna com as etiquetas do concurso, Pt (pontos) e Molt. (multiplicadores novos; «×2», «×3» se o QSO trouxer mais do que um). Na coluna Banda, «⚠» marca um QSO feito com o CAT perdido; «(da completare)» (a completar) um QSO guardado com a troca incompleta; «(dopo la fine)» (depois do fim) um QSO feito já com a prova terminada, que vale 0 pontos; «(loc. non confermato)» (loc. não confirmado) um locator proposto pelo programa e nunca ouvido. Duplo clique numa linha: edição do QSO. Botão direito numa linha: o mesmo. Delete: apaga o QSO selecionado, depois de uma pergunta. Para as outras opções, entre elas **Locatore confermato** (Locator confirmado) e **… è di…** (… é de…; o país certo, capítulo 5), Ctrl+botão direito na linha. Depois de um clique no log basta escrever: letras, algarismos e Enter voltam ao campo do indicativo.

**Check partial.** Quatro grupos: indicativos do MASTER.SCP/Master.dta que contêm o que escreve (o idêntico a cores), **N+1** (indicativos que diferem num sinal, ordenados pelo erro típico do modo), **Nel log** (No log) (últimos QSO com indicativos semelhantes; a cinzento os da banda atual), **Call history / locatore** (Call history / locator). Clique num indicativo: vai para o campo do indicativo.

**Multiplicadores por banda e por modo** (**Visualizza › Moltiplicatori per banda e per modo…** (Ver › Multiplicadores por banda e por modo…) ou **Ctrl+M**): uma janela com uma tabela para cada tipo de multiplicador (país, zona, IOTA, província…); para cada valor trabalhado um visto nas colunas das bandas e dos modos (CW, SSB, DIG) onde já o trabalhou, e em baixo os totais. Onde o multiplicador vale por banda **e** por modo, na casa da banda estão as letras dos modos: **C** = CW, **S** = SSB, **R** = RTTY (**D** = digitais, se o concurso admitir mais do que um); cheia = feito, ténue = falta. Ao passar com o rato lê-se por extenso. As letras existem também no ARI DX (C, S, R), onde porém o multiplicador vale uma só vez por banda. Atualiza-se sozinha a cada QSO; a caixa **Cerca** (Procurar) filtra (p. ex. DL, 14, EU-031). Por baixo de cada tabela há o resumo: quantos trabalhou do total possível e a lista dos que faltam, quando o conjunto é conhecido (províncias, estados dos EUA, secções e as outras listas do concurso; zonas CQ 1–40 e ITU 1–90); no IOTA, com a lista oficial carregada, a contagem por continente (EU, AF, AS, NA, OC, SA, AN). Para os multiplicadores que contam por banda (por exemplo os powiat do SP DX RTTY, 380 siglas) há também uma linha por banda, «20 m: lavorati 12 su 380, mancano 368» (trabalhados 12 de 380, faltam 368): um clique abre-a com a lista dos que faltam nessa banda. No mapa, a opção **Isole IOTA** (Ilhas IOTA) mostra os grupos trabalhados a laranja sobre todos os grupos da lista.

**Andamento del rate** (Evolução do rate) (**Visualizza › Andamento del rate…** (Ver › Evolução do rate…) ou **Ctrl+R**): uma janela que se atualiza sozinha depois de cada QSO (e a cada 30 segundos, porque o rate dos últimos minutos muda mesmo sem QSO novos). Os duplicados não contam.

- Em cima os rates em QSO/hora: **ultimi 10 QSO** (últimos 10 QSO) e **ultimi 100 QSO** (últimos 100 QSO) (como na barra de estado: os QSO divididos pelo tempo desde o mais antigo deles até agora), **ultimi 60 minuti** (últimos 60 minutos), **ultimi 10 minuti** (últimos 10 minutos), e os **migliori 60 minuti** (melhores 60 minutos) e **migliori 10 minuti** (melhores 10 minutos) do concurso com a hora em que terminaram.
- O gráfico de cima: os QSO de cada hora UTC, divididos por **banda**, por **modo** ou em **run / S&P** (escolha **Barre** (Barras)). Cores fixas e distinguíveis também por quem não vê bem as cores; acima de oito bandas ou modos os últimos vão para «outras». Ao passar o rato sobre uma hora aparece o detalhe: QSO, pontos, multiplicadores novos, a divisão por banda/modo, run e S&P, os acumulados e, se existir, o log anterior à mesma hora.
- O gráfico de baixo, com o mesmo eixo do tempo: os **QSO**, os **pontos dos QSO** ou a **pontuação** acumulados (escolha **Cumulato** (Acumulado)). A linha ponteada continua até ao fim do concurso ao rate dos últimos 60 minutos.
- **Confronta con** (Comparar com): um log do mesmo concurso (normalmente o do ano anterior) da pasta dos logs, ou **Altro file…** (Outro ficheiro…); vê-se tracejado, alinhado por horas desde o início, com os QSO ou os pontos acumulados. **Togli** (Retirar) esconde-o.
- As tabelas **Per banda** (Por banda) e **Per modo** (Por modo): QSO, pontos, multiplicadores novos, quota sobre o total e QSO da última hora.
- **Proiezione a fine contest** (Projeção no fim do concurso): início (a hora inteira do primeiro QSO) e fim (pela duração do regulamento, se a definição a indicar), rate médio e atual, quantos QSO no fim da prova ao rate atual e ao rate médio, e uma pontuação estimada com os multiplicadores de agora (na realidade ainda crescem: é uma estimativa prudente).
- **Obiettivo** (Objetivo): escreva um número de QSO ou de pontos; a janela diz quantos faltam e que rate é preciso até ao fim, comparando-o com o atual. O objetivo fica guardado.

**Punteggio (Pontuação).** Tabela por banda com QSO, pontos e uma coluna para cada tipo de multiplicador, depois os totais, a pontuação, a fórmula, (dos 50 MHz para cima) as colunas **Media pt** (Média pts) (pontos por QSO, com o cálculo do regulamento) e **Media km** (Média km) (média real da distância, sem multiplicadores nem pontos de bónus), os duplicados, o rate sobre os últimos 10 e 100 QSO e a duração.

**Bandmap e cluster.** Os spots da banda atual (por predefinição dos últimos 30 minutos), numa régua de frequências clicável (capítulo 11).

**Mappa (Mapa).** Três vistas, a partir do menu pendente do painel: **Locatori (VHF)** (Locators (VHF)), **Zone CQ** (Zonas CQ), **Zone ITU** (Zonas ITU). A vista inicial depende do concurso.

- Locators: quadrículas contactadas a verde, círculos a 250, 500, 750 e 1000 km, uma linha para cada QSO (a mais longa, o ODX, a amarelo), o setor do rotor, a estação procurada como um pequeno quadrado violeta, o ODX escrito em baixo. É necessário o seu locator em Stazione.
- Zonas: planisfério com as zonas contactadas a verde e a zona do indicativo em curso a amarelo; em baixo «zone lavorate: n/40» (zonas contactadas: n/40) (ou n/90).

## 4. Abrir um concurso e cabeçalho Cabrillo

### Novo concurso

**File › Nuovo contest…** (Ficheiro › Novo concurso…) abre a lista de concursos. Na caixa **Cerca** (Procurar) escreva parte do nome ou do código Cabrillo. É uma tabela, uma linha por concurso: **Data** (a próxima vez que se realiza), **Contest** (Concurso), **Cabrillo / titolo EDI** (Cabrillo / título EDI: o nome escrito no ficheiro do log), **Modi** (Modos), **Bande** (Bandas), **Ore** (Horas). Um clique no título de uma coluna ordena, outro clique inverte; por predefinição a ordem é por data, de hoje em diante, e a escolha mantém-se. Uma data escrita normalmente é a publicada; **≈** quer dizer calculada a partir da regra do concurso (p. ex. «segundo fim de semana completo de março»), a confirmar; em itálico, os concursos de que só se sabe o mês («giorno da fissare» (dia a definir)) e, no fim, aqueles de que só se conhece uma edição já passada. Parando o rato sobre uma linha aparece o texto do regulamento. À direita escolhem-se o âmbito (**Tutti** (Todos), **HF**, **VHF / UHF / SHF**) e as datas (**Tutte le date** (Todas as datas), **Solo date accertate** (Só datas confirmadas), **Prossimi 30 giorni** (Próximos 30 dias)). Os concursos reservados às estações de outro país, ou em que a partir do seu país não se fazem pontos, aparecem **a cinzento** com o motivo ao lado do nome (p. ex. «in classifica solo stazioni in Germania» (na classificação só estações na Alemanha), «da fuori W/VE non si fanno punti» (de fora de W/VE não se fazem pontos)); o país vem do indicativo em **Stazione** (Estação). Continuam selecionáveis.

No arranque o programa reabre o último concurso e o último log. Se se abrir um concurso sem indicar um log, o ficheiro é `CODICE_AAAA.yalog`. Se esse log não se encontrar (pen USB, disco de rede ou nuvem ainda não prontos), para e pergunta: **Riprova** (Tentar de novo), **Scegli il log** (Escolher o log) ou **Comincia un log nuovo** (Começar um log novo). Se começar um log novo, o anterior não fica esquecido: quando reaparecer, o programa propõe-lho.

**Concursos por etapas ou por noites.** Se no arranque a etapa do log aberto tiver acabado e outra do mesmo concurso estiver em curso, ou começar dentro de 6 horas, o programa abre sozinho um log novo com os mesmos dados e di-lo. O log anterior fica intacto: volta a encontrá-lo em **File › Apri log…** (Ficheiro › Abrir log…). Não acontece com um log que tenha aberto nas últimas 24 horas; em multioperador, ou se as datas não forem certas, há só um aviso. Desliga-se em **Dati e categoria** (Dados e categoria), opção **Contest a tappe** (Concurso por etapas).

**Os dados de base antes de começar.** Escolhido o concurso com **Avanti** (Seguinte) (ou duplo clique), abre-se a ficha com os dados que irão para o Cabrillo ou para o EDI: indicativo, locator, zonas, potência, antena, morada, os que este concurso põe na troca (província, secção, IOTA, número de sócio), bandas e modos, nome, e-mail, clube, operadores, categoria ou secção EDI. Já lá encontra os valores usados da última vez nesse concurso, ou então os gerais; **Rimetti i dati di Impostazioni › Stazione** (Repor os dados de Definições › Estação) volta a estes últimos. Ao mudar o indicativo (p. ex. EA8/IC8XYZ) as zonas são recalculadas. O nome do ficheiro que será criado lê-se por baixo do locator. **Apri il contest** (Abrir o concurso) cria o log; com **Annulla** (Cancelar) continua aberto o anterior. Logo a seguir abre-se **Controlla i messaggi** (Verificar as mensagens) (capítulo 6).

**File › Apri log…** (Ficheiro › Abrir log…) abre um log `.yalog` existente: concurso, indicativo, locator e categoria voltam a ser aqueles com que foi feito, porque estão escritos no log.

Quando abre um concurso:

- se o modo atual não estiver entre os do concurso, passa-se para o primeiro modo do concurso;
- se a banda não for do concurso, passa-se para uma banda do concurso;
- os campos da troca e as colunas do log seguem o regulamento;
- os dados do cabeçalho e a categoria voltam a ser os guardados para esse concurso.

### O ficheiro do log

O log `.yalog` é um ficheiro de texto só de acrescento: cada introdução, alteração, eliminação e QTC é uma linha escrita de imediato no disco. Chama-se `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, por exemplo `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (a «/» passa a «-»): dois logs do mesmo concurso, um de casa e outro em portátil, distinguem-se pelo nome. Se corrigir o indicativo ou o locator com o log aberto, muda também o nome do ficheiro (não em multioperador). Na primeira linha estão os dados de base do log. Os logs feitos com as versões anteriores mantêm o seu nome e recebem os dados na primeira vez que os abrir. Se o PC se desligar, perde-se no máximo o QSO em curso; uma linha que tenha ficado a meio depois de uma falha é ignorada na releitura. **File › Apri cartella dei log** (Ficheiro › Abrir pasta dos logs) abre a pasta.

**O mesmo log aberto duas vezes.** Se o log já estiver aberto noutra cópia do YA-CONTEST, neste PC ou noutro da rede, aqui abre-se **só para leitura**, com uma faixa vermelha em cima: pode vê-lo e exportá-lo, mas não registar, corrigir ou apagar. Assim os números de série não se repetem. Para escrever daqui, feche a outra cópia e prima **Rileggi il log** (Reler o log) na faixa. As definições alteradas numa cópia só de leitura também não se guardam. Com duas cópias abertas em logs diferentes, cada uma guarda só o que alterou nela.

**Log feito com uma versão mais recente.** A partir da 1.0 cada log traz escrito com que versão do YA-CONTEST foi feito. Se abrir um log de uma versão mais recente, por exemplo num segundo PC não atualizado, o programa faz primeiro uma cópia ao lado do log, `…_versione-1-2-0.copia-data-ora.yalog`, e depois di-lo numa faixa amarela em cima, com o caminho da cópia. Pode trabalhar de imediato: os dados que esta versão não conhece não se veem, mas ao corrigir um QSO ou um QTC ficam no log. A cópia é uma só por cada log e versão. Se a cópia falhar, a faixa diz porquê, e o log abre-se na mesma. O aviso só aparece quando o formato do log mudou de facto, não a cada versão; retira-se em **Impostazioni › Rete › Backup** (Definições › Rede › Cópia de segurança), caixa **Log di una versione più nuova** (Log de uma versão mais recente), mas a cópia faz-se de qualquer modo.

### Dados e categoria deste concurso

**Impostazioni › Dati e categoria di questo contest…** (Definições › Dados e categoria deste concurso…) contém o cabeçalho do Cabrillo, do EDI e da pontuação online. Em cima, **Stazione in questo contest** (Estação neste concurso): indicativo e locator usados só neste concurso (por predefinição os gerais de **Impostazioni › Stazione** (Definições › Estação); por exemplo um indicativo especial ou um locator em portátil). Na faixa do rádio, antes da frequência, aparecem o indicativo e o locator do concurso aberto. São os mesmos dados da ficha que se abre antes de um concurso novo, e **pertencem ao log aberto**: mudá-los não afeta os outros logs. Os que são iguais aos gerais acompanham **Impostazioni › Stazione** se a mudar.

Se os watts excederem o limite da categoria escolhida, a janela di-lo: «⚠ 1000 W superano il limite della categoria LOW (100 W): correggi la categoria o i watt, se è un errore.» (⚠ 1000 W excedem o limite da categoria LOW (100 W): corrija a categoria ou os watts, se for um erro.) É só um aviso. Se mudar potência, zona ou província quando já há QSO, outro aviso diz quantos têm ainda a troca anterior: o log não muda sozinho.

| Caixa | O que faz |
|---|---|
| Nome, Email, Club (Nome, Email, Clube) | cabeçalho do log |
| Operatori (multi-op) (Operadores) | indicativos dos operadores |
| Operatore (Operador) | SINGLE-OP, MULTI-OP, CHECKLOG |
| Assistenza (Assistência) | NON-ASSISTED, ASSISTED (se usar cluster, RBN ou skimmer) |
| Banda | ALL ou uma só banda (também VHF/UHF/SHF, p. ex. 20M, 2M, 432) |
| Potenza (Potência) | HIGH, LOW, QRP (os limites estão no regulamento) |
| Modo | MIXED, CW, SSB, RTTY, DIGI, FM; nos concursos de um só modo vale de qualquer forma o do concurso |
| Trasmettitori (Transmissores) | ONE (multi-single), TWO (multi-two), LIMITED, UNLIMITED (multi-multi), SWL |
| Stazione (Estação) | FIXED, PORTABLE, MOBILE, ROVER, ROVER-LIMITED, ROVER-UNLIMITED, EXPEDITION, HQ, SCHOOL, EXPLORER |
| Overlay | —, CLASSIC, ROOKIE, YOUTH, TB-WIRES, NOVICE-TECH, OVER-50 |
| Tempo | —, 6-HOURS, 8-HOURS, 12-HOURS, 24-HOURS (só se o regulamento as previr) |
| Progressivo (Número de série) | só se lê: único, ou a partir de 001 em cada banda, conforme o concurso e a categoria |
| Controllo della categoria (Verificação da categoria) | **Prima dell'invio controlla i QSO fuori dalla categoria** (Antes do envio, verificar os QSO fora da categoria): ligado por predefinição, vale para todos os concursos. Ligado, a pontuação declarada no Cabrillo é a da sua categoria; desligado, a de todo o log (capítulo 14) |
| Promemoria d'invio (Lembrete de envio) | **All'avvio ricordami i log ancora da mandare** (No arranque, lembrar-me dos logs ainda por enviar): ligado por predefinição, vale para todos os concursos (capítulo 14) |
| Contest a tappe (Concurso por etapas) | **All'avvio apri un log nuovo se ne comincia un'altra** (No arranque, abrir um log novo se estiver a começar outra): ligado por predefinição, vale para todos os concursos por etapas ou por noites |

A categoria serve também ao multioperador para escolher as regras de transmissão (capítulo 12). Com o overlay **CLASSIC** (CQ WW e CQ WPX) o programa calcula sozinho também a pontuação Classic, ao lado da normal (capítulo 5, *Horas de atividade e pausas*); sem a palavra CLASSIC na categoria não a calcula. O Cabrillo leva a categoria que escolheu. No IOTA a palavra DXPEDITION já guardada mantém-se.

**Log de estação.** **File › Log di stazione** (Ficheiro › Log de estação) abre o log de todos os dias, fora dos concursos: um só ficheiro, `STATION_log.yalog`, que nunca acaba. Não tem pontuação, multiplicadores nem duplicados. Introduzem-se indicativo, relatórios, nome, QTH e notas; por baixo dos campos lê-se «Mai collegato» (Nunca contactado), ou quantas vezes e quando já trabalhou essa estação.

**File › Copia questo contest nel log di stazione** (Ficheiro › Copiar este concurso para o log de estação) acrescenta os QSO do concurso aberto, saltando os que já lá estão.

## 5. Introduzir os QSO

### O campo do indicativo e a troca

Escreva o indicativo: tudo passa automaticamente a maiúsculas. A partir de 3 caracteres aparecem três linhas por baixo dos campos:

1. país, continente, zona CQ, distância em km e azimute;
2. **DOPPIO su questa banda** (DUPLICADO nesta banda) (cinzento), ou **Nuovo moltiplicatore: …** (Novo multiplicador: …), ou **Nuovo · n punti** (Novo · n pontos). O indicativo é colorido como no N1MM: **verde** se vale pelo menos dois multiplicadores diferentes (ex. zona CQ e país), **vermelho** se vale um, riscado se é um duplicado;
3. com o QRZ.com ativo, nome, cidade, locator, QSL manager e LoTW (capítulo 13).

Os campos da troca mudam conforme o concurso e, se o regulamento o previr, conforme o indicativo (p. ex. W/VE ou DX). Na linha de introdução, depois do indicativo, vem primeiro o que envia: **RST tx** (pode ser alterado, por exemplo num QSO misto CW/SSB) e a negrito o **número** e os outros dados enviados quando o concurso os prevê; depois o que recebe (**RST rx**, número, locator, multiplicador). O campo RST preenche-se sozinho com 599 (59 em fonia) e segue a mudança de modo: ao passar de CW para SSB o 599 passa a 59 e vice-versa (um reporte escrito por si, diferente de 59/599, mantém-se). O programa propõe a troca já conhecida, por esta ordem: o **log deste concurso** (o QSO mais recente com a estação), a **call history** e, para as zonas CQ e ITU, o **cty.dat**. Se corrigir a zona, fica a sua. De quem está em movimento (/M, /MM, /AM, /R) a posição não volta a ser proposta a partir do log. No IARU HF as estações das associações enviam a sigla (DARC, R1…): o campo aceita-a no lugar da zona ITU, e para DA0HQ e semelhantes não se propõe nenhuma zona. Um valor proposto pelo programa (log, call history, zona, IOTA, locator) fica **a cinzento e em itálico** até ser confirmado com Espaço, Tab ou Enter no campo, ou escrito de novo: assim distingue-se o que se ouviu do que o programa espera. O registo não é bloqueado; se mudar o indicativo, um valor não confirmado é atualizado ou retirado.

**Passar de um campo para outro.** Espaço ou Tab: campo seguinte, passando por todos: indicativo, RST tx, RST rx, número, locator. Shift+Tab: campo anterior. Nos dois reportes já está selecionado o segundo algarismo: com `2` o 59 passa a 52. Se preferir ir logo para o número, em **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Definições › Rádio, manipulador e áudio… › Tecla Enter) ligue **Con Spazio: Salta i rapporti già scritti** (Com Espaço: Saltar os reportes já escritos); Tab passa sempre por todos os campos.

**Mudar o reporte.** De qualquer campo, **Alt+V** vai para o reporte recebido e **Alt+Shift+V** para o enviado, com o segundo algarismo já selecionado; Enter, Espaço ou Tab levam-no de volta aonde estava. No fim do reporte pode escrever **s** (scatter), **a** (aurora) ou **m** (multipath): `59s`.

**Mudar de estação.** Se escolher outra estação (um spot, um indicativo no texto recebido, no check partial) a linha limpa-se e recomeça do zero; se estiver só a corrigir o indicativo, a troca já escrita mantém-se. Um QSO completo e ainda não registado não se perde com um clique: da primeira vez aparece «⚠ QSO con … completo ma non registrato» (⚠ QSO com … completo mas não registado), e só repetindo o mesmo comando dentro de 5 segundos se sai dali.

**Números abreviados.** Com **Numeri abbreviati** (Números abreviados) ligado (predefinição, capítulo 15) pode escrever no número de série N = 9, T ou O = 0, A = 1: «1TN» passa a 109 enquanto escreve. O log regista os algarismos.

### Escrita livre: todo o QSO numa linha

Se preferir escrever tudo numa linha, como no TACLog, ligue **Scrittura libera** (Escrita livre) em **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Definições › Rádio, manipulador e áudio… › Tecla Enter) (por predefinição está desligada). No campo do indicativo escreva as partes por qualquer ordem, separadas por um espaço: `IK1ABC JN45OM 59R 014`. Por baixo lê-se para onde vai cada uma: a laranja as duvidosas, a vermelho as que não foram entendidas.

- **Espaço** separa as partes; **Tab** põe-nas nos campos e passa para lá; **Enter** põe cada parte no seu campo e o QSO prossegue como sempre.
- Uma parte não entendida fica na linha e o QSO não se regista, nem com Ctrl+Enter. Para corrigir, escreva a parte de novo.
- Se uma parte for duvidosa, para registar é preciso um segundo Enter.

| Escreva | Quer dizer |
|---|---|
| `59R` | reporte recebido 59 |
| `59SR`, `59AR`, `59MR` | reporte recebido, via scatter, aurora ou multipath |
| `59SS`, `59AS`, `59MS` | reporte enviado, via scatter, aurora ou multipath |
| `59S` | reporte recebido, via scatter; abaixo dos 5 GHz é duvidoso, porque pode querer dizer «enviado» |
| `45` | o número; se for o reporte, escreva `45R` |

### Enter: ESM ou estilo CT/QARTest

Escolhe-se em **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Definições › Rádio, manipulador e áudio… › Tecla Enter). A predefinição é ESM.

Para o ligar e desligar enquanto opera há o botão **ESM** ao lado de RUN: verde = ligado. Com o ESM ligado, têm um contorno os botões F que partirão no próximo Enter. Funciona em CW, RTTY e fonia.

**De RUN para S&P sozinho** (só HF; desliga-se em **Run/S&P automatico** (Run/S&P automático), capítulo 15). F1 põe em RUN e memoriza a frequência do CQ, uma por banda. Se rodar o VFO mais de 300 Hz em CW e RTTY, ou 1 kHz em fonia, passa-se a S&P; o split não conta. **Ctrl+Q**, ou um clique na marca **CQ** na band map, volta à frequência e ao modo do CQ, em RUN. Se for você a mudar, com o botão ou com Alt+U, é você que decide até premir de novo F1. Se a frequência mudar, o CQ automático interrompe-se.

**ESM (como no N1MM)**, em RUN:

| Situação | O Enter faz |
|---|---|
| campo do indicativo vazio | F1 (CQ) |
| indicativo duplicado | como os outros: muitas vezes quem volta a chamar não o tem no log dele. Com **Lavora i doppi in RUN** (Trabalhar os duplicados em RUN) desligado (capítulo 15): a tecla com «QSO B4» (por predefinição F7) |
| troca incompleta | F5 + F2 (o indicativo dele e a troca) e foco no campo seguinte |
| já respondeu a esse indicativo e o cursor está na troca, ainda vazia | F8 (AGN): pede para repetir |
| como acima, mas num concurso com locator falta só o locator, ou só o número | «LOC?», ou a tecla que tem «NR?» no texto ou na etiqueta (por predefinição F9): pede só o que falta |
| troca completa | F3 (TU) e regista o QSO |
| troca completa, mas corrigiu o indicativo depois da resposta | F5 + F3 (indicativo certo e TU) e regista o QSO |
| escreveu outra estação por cima da anterior | F5 + F2 à estação nova; a troca da primeira apaga-se |

Em S&P:

| Situação | O Enter faz |
|---|---|
| campo do indicativo vazio | nada |
| cursor no indicativo | F4 (o meu indicativo), sempre que premir; o cursor fica aí |
| cursor na troca, ainda incompleta | F4 (o meu indicativo) |
| cursor na troca, completa (mesmo que só proposta) | F2 (troca) e regista |
| Ctrl+Enter com a troca completa | F2 (troca) e regista, de qualquer campo |

Quando a estação lhe responder, vá para a troca com Espaço ou Tab. Depois de uma resposta só se avança, portanto, se você o decidir, e uma troca proposta pelo programa não regista nada sozinha.

**VFO rodado em S&P** (só HF). Se se afastar de uma estação escrita mas ainda não chamada, o indicativo retira-se do campo, para não registar uma estação na frequência de outra. Fica na band map, onde estava, com uma marca ténue «non chiamata» (não chamada). Se já escreveu a troca, não se mexe em nada. Desliga-se em **Cambio di stazione in S&P** (Mudança de estação em S&P) (capítulo 15).

**Quando o QSO vai para o log.** O QSO regista-se quando a mensagem que o fecha sai de facto. Se não sair (rádio ou porta desligados, PTT não pronto, transmissão não permitida, Esc antes de começar), os campos ficam preenchidos e lê-se «⚠ … non registrato, il messaggio non è partito» (⚠ … não registado, a mensagem não saiu): prima de novo Enter, ou **Ctrl+Enter** para registar na mesma. Com Esc já com a mensagem no ar, o QSO está no log, e o programa di-lo. Se não houver nada para transmitir, regista-se logo.

Em fonia F5 + F2 são duas mensagens de voz uma a seguir à outra, com o PTT ativado.

**LOC? e NR?** Em fonia, se a mensagem não tiver um ficheiro WAV ou nenhuma tecla se chamar «NR?», não se transmite nada e um aviso diz-lhe para o pedir de viva voz: «Manca il numero: chiedilo a voce» (Falta o número: peça-o de viva voz). Para que seja o programa a pedi-lo, escolha um ficheiro WAV e escreva `NR?` na etiqueta dele. Em CW e RTTY sai AGN se a mensagem «LOC?» estiver vazia ou se nenhuma tecla tiver «NR?». Para ter sempre AGN desligue **Manca un pezzo** (Falta uma parte) (capítulo 15).

**Estilo CT/QARTest**: o Enter regista o QSO quando a troca está completa; Insert = o indicativo dele e a troca; + (também o do teclado numérico) = F3 (TU) e regista. Se faltar um campo: «⚠ manca …: QSO non registrato» (⚠ falta …: QSO não registado).

A tecla **Insert** envia «indicativo dele + troca» também no modo ESM.

**«NR?» depois de registar.** Com o campo do indicativo vazio, F2, Insert e as outras mensagens com o número de série repetem a troca do último QSO que registou, com o número dele (F1 e F3 não). Em fonia a barra inferior mostra-lhe o número a repetir de viva voz: «Ripeto 123 a …» (Repito 123 a …).

### Indicativos em espera (Alt+A)

Está em RUN e chamam-no duas estações: escreva o primeiro indicativo e prima **Alt+A** (ou **Modifica › Metti in attesa il nominativo scritto** (Editar › Pôr em espera o indicativo escrito)). O indicativo vai para a linha «In attesa» (Em espera), o campo fica livre e trabalha a outra. Registado o QSO, o primeiro em espera vai **sozinho para o campo**: não se transmite nada, é você que responde com Enter. Vale em CW, SSB e RTTY; em CW e RTTY também se pode fazer **Ctrl + clique** no indicativo no texto recebido.

- **Clique** num indicativo em espera: para o campo já; **botão direito**: retira-se. As cores são as da band map.
- As estações já contactadas entram com um aviso; com **Lavora i doppi in RUN** (Trabalhar os duplicados em RUN) desligado (capítulo 15) não entram.
- Se já escreveu a troca dessa estação, o indicativo fica no campo.
- A linha esvazia-se se mudar de modo, se se deslocar mais de 1 kHz ou se passar a S&P.

**Uma só mensagem.** Em RTTY, com alguém em espera, o Enter que fecha o QSO envia em vez de F3 uma mensagem única que chama também o seguinte: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Em CW só acontece se ligar **Nominativi in attesa in CW** (Indicativos em espera em CW) (capítulo 15): `DL1ABC TU NOW OK2XYZ 5NN 124`. Em fonia nunca.

**QSO a meio em VHF.** De 50 MHz para cima, se já respondeu a uma estação ou copiou alguma coisa e o sinal desaparece, **Alt+A** põe-na entre os QSO **Da finire** (Por terminar), por baixo dos campos. Em S&P vai sempre para lá. O número fica de novo livre: se a estação voltar a chamar, terá um novo.

- **Clique** num indicativo: frequência, modo e o que tinha copiado voltam ao seu lugar, mesmo as partes que o programa não tinha entendido.
- **Botão direito**: **Gira l'antenna a …°** (Rodar a antena para …°), na direção de então, ou **Togli dall'elenco** (Retirar da lista). A antena só roda a partir daqui.
- Veem-se seis; os outros estão em **altri … ▾** (outros … ▾).
- A lista mantém-se mesmo que feche o programa. A estação sai dela quando registar o QSO nessa banda, mesmo com o indicativo corrigido; se anular esse registo, volta à lista enquanto o log continuar aberto. Em grupo no IAC cada um vê as suas.

### Verificações antes de registar

Antes de registar, o programa verifica os campos:

| Campo | Verificação |
|---|---|
| Locator | 6 caracteres (ou 8; 4 onde o regulamento o admita), válido |
| Quadrado de 4 caracteres | se o concurso quiser o quadrado, válido (p. ex. JN61); se quiser 6 caracteres, o QSO só se regista com Ctrl+Enter e vale 0 pontos enquanto não o completar. Em 50 MHz, para quem está fora da Região 1, bastam 4 |
| Número de série | só algarismos, no máximo 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 (no IARU HF também a sigla de uma associação) |
| Campo com lista | o valor está na lista admitida (províncias, estados, secções…) |

Nos concursos UBA (UBA DX, PSK63, Spring, ON Contest) uma **secção UBA que não está na lista** não bloqueia: o QSO é registado tal como escrito e por baixo dos campos aparece «⚠ sezione … non in elenco — accettata come scritta» (secção … fora da lista — aceite como escrita); o QSO fica também entre os QSO a rever (File › Verifica del regolamento). «XXX» (não sócios) está na lista: nenhum aviso, mas no UBA DX não vale como multiplicador. Os indicativos especiais belgas (OR, OS, OQ, OP0…) contam como prefixo à parte, calculado como no WPX (OR50UBA → OR50, OS0S → OS0).

O mesmo vale para estados, províncias e secções nos concursos ARRL (10 m, 160 m, DX, Field Day, RTTY Roundup, Rookie Roundup, Sweepstakes), CQ 160, CQ WW RTTY, NAQP, North American Sprint, RAC, Russian DX, Winter Field Day e nas QSO party: uma sigla fora da lista regista-se tal como está escrita, com o aviso, mas **não dá o multiplicador** enquanto não a corrigir. As siglas que indicam o mesmo lugar contam como uma só: PQ e QC, PEI e PE, NWT e NT, e quase em todo o lado NL e NF.

Se um campo não estiver correto, o QSO não é registado: a mensagem diz o que está mal e o foco vai para o campo. **Ctrl+Enter** regista na mesma.

Se a **troca estiver incompleta**, com Ctrl+Enter abre-se a janela «QSO incompleto»: diz o que falta e que assim o QSO vale 0 pontos. **Salvalo lo stesso (S)** (Guardar mesmo assim (S)) põe-no no log com «(da completare)» (a completar), **Non salvarlo (N)** (Não guardar (N)) abandona-o, Esc volta aos campos. Em **Impostazioni › Radio, keyer e audio… › QSO incompleto** (Definições › Rádio, manipulador e áudio… › QSO incompleto) pode escolher **Salva e consuma il numero** (Guardar e gastar o número): guarda-se logo, sem perguntas. Em nenhum dos dois casos se transmite. Um QSO a completar não torna duplicado o bom feito depois; ao completá-lo recupera os pontos.

**Indicativo duvidoso.** Se o indicativo não estiver nas bases de dados e houver um parecido, assim que parar de escrever (ou sair do campo) aparece por baixo dos campos «… non è nel database; forse …» (… não está na base de dados; talvez …). É só um aviso: não trava o Enter.

**País desconhecido e portáteis.** Por baixo dos campos pode aparecer também «paese sconosciuto: controlla il nominativo» (país desconhecido: verifique o indicativo), quando o cty.dat não o reconhece, e «già collegato come IK1ABC alle 12:34» (já contactado como IK1ABC às 12:34), quando a estação já está no log com ou sem /P, /QRP, /M ou /A. Desligam-se em **Tasto Invio** (Tecla Enter) (capítulo 15).

Depois há os **avisos suaves**, que pedem um segundo Enter:

- locator diferente do conhecido para esse indicativo (fora dos concursos VHF; em VHF ver abaixo);
- número de série muito mais alto do que os recebidos nas últimas duas horas (são necessários pelo menos 10 QSO);
- frequência fora de todas as bandas («… kHz è fuori da ogni banda: nel log andrebbe nei …» (… kHz está fora de todas as bandas: no log iria para os …)).
- reporte impossível (p. ex. 95);
- indicativo que ficou a meio (p. ex. «IK8?»);

- IOTA: referência que não existe na lista, de outro país DXCC em relação ao indicativo, ou diferente da que resulta para esse indicativo (do log, da call history, de um spot do cluster ou do país).

Ao primeiro Enter aparece o aviso (a amarelo, com «Invio di nuovo per registrare» (Enter outra vez para registar)); ao segundo Enter o QSO é registado.

**Concursos VHF: locator a confirmar.** Nos concursos com troca de locator (de 50 MHz para cima), se o locator recebido não coincidir com o do QSO anterior com a mesma estação neste log, da call history ou das bases de dados (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), antes de registar aparece uma pequena pergunta, por exemplo «JN61FW atteso (call history): registro JN61FX?» (JN61FW esperado (call history): registo JN61FX?). **Enter** = Sim, o QSO é registado com o locator escrito; **Esc** = Não, volta-se ao campo do locator para o corrigir. Se a estação for conhecida em vários quadrados e o locator escrito for um deles, não pergunta nada. As distâncias invulgares não são assinaladas durante o tráfego, só na verificação do regulamento.

**Locator e país.** Se nesse quadrado não se conhecerem estações desse país, por baixo dos campos aparece por exemplo «JN41: qui non si conoscono stazioni DL» (JN41: aqui não se conhecem estações DL). Não trava o Enter; nos concursos via Lua não existe.

**Locator nunca ouvido.** Se registar com o locator ainda a cinzento, portanto proposto pelo programa, o QSO fica marcado «(loc. non confermato)» (loc. não confirmado). Para o confirmar, passe pelo campo com Espaço, Tab ou Enter antes de registar; depois, use **Locatore confermato** (Locator confirmado) (Ctrl+botão direito no QSO) ou retire a marca em **Modifica QSO** (Editar QSO). A marca fica no seu log: não sai nos ficheiros a enviar.

### IOTA: grupo e multiplicador no outro modo

Nos concursos com o campo IOTA (RSGB IOTA):

- quando o campo tem uma referência, na primeira linha por baixo dos campos aparece **riferimento · nome del gruppo** (referência · nome do grupo) (p. ex. «EU-017 · Eolie (Aeolian) Islands»); é precisa a lista IOTA na pasta `dati` (capítulo 2);
- escrito o indicativo, o campo IOTA vazio preenche-se sozinho com a referência esperada: primeiro a do log do concurso, depois a call history, depois o último spot do cluster com a referência no comentário, por fim o país DXCC se coincidir com um único grupo IOTA (p. ex. G = EU-005). Se a corrigir, fica a sua;
- a amarelo os avisos: referência inexistente, de outro país DXCC, diferente da esperada;
- nos concursos em que o mesmo multiplicador conta por banda **e por modo** (IOTA: CW e SSB), se a referência foi trabalhada num modo e não no outro aparece por exemplo «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 trabalhada em CW nos 20 m, falta em SSB): é o momento de pedir um QSY para fonia, ou de se lembrar disso quando a estação passar para SSB.

### Comandos no campo do indicativo

Escreva e prima Enter:

| Escreva | O que acontece |
|---|---|
| uma frequência em kHz (p. ex. `14025.3`) | QSY para essa frequência |
| uma frequência abaixo de 1000 (p. ex. `025.3`) | QSY na mesma banda: mantêm-se os MHz atuais |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | mudança de modo |

### Duplicados, multiplicadores e pontuação

A pontuação recalcula-se sozinha a cada QSO, alteração ou eliminação. Os duplicados ficam no log com «(dupe)» e valem zero.

**Estações /MM no CQ WW (CW, SSB e RTTY).** As móveis marítimas não têm país: valem só como multiplicador de zona, nunca como país, sem avisos. A zona é a que recebe (não se propõe a do indicativo de casa e não se compara com o cty.dat); os pontos contam-se a partir do continente dessa zona (I2XYZ/MM na zona 15 vale 1 ponto para um italiano, não zero como o mesmo país). As zonas entre dois continentes (20, 28, 40) e uma /MM sem zona valem como outro continente. No WPX /MM não muda o prefixo. O número de série enviado é o mais alto já enviado + 1, pelo que depois de uma eliminação não se repete. Único ou a partir de 001 em cada banda decide-o o regulamento do concurso (IARU R1 VHF/UHF/µW e quase todos os concursos VHF por km: por banda; Field Day di Ferragosto: único). Nalguns concursos depende da **categoria**: no CQ WPX multi-two e multi-multi, no ARI DX e no Russian DX multi-multi, no OK-OM DX multi-two e no Trans-Tasman multi-multi recomeça em 001 em cada banda, nas outras categorias é único. A escolha lê-se em **Impostazioni › Dati e categoria di questo contest** (Definições › Dados e categoria deste concurso), linha «Progressivo» (Número de série).

### Corrigir o log

| Ação | Como |
|---|---|
| Alterar um QSO | duplo clique na linha, ou **Modifica › Modifica QSO selezionato (o l'ultimo)** (Editar › Editar o QSO selecionado (ou o último)) |
| Apagar um QSO | Delete na linha, ou **Modifica › Cancella QSO selezionato** (Editar › Apagar o QSO selecionado); o programa pede confirmação |
| Anular a última alteração | **Ctrl+Shift+Z**, ou **Modifica › Annulla ultima modifica al log** (Editar › Anular a última alteração ao log) |
| Limpar a linha de introdução | **Alt+W** |
| Dar a um indicativo o país certo | Ctrl+botão direito no QSO no log, **… è di…** (… é de…) |

**Antes de apagar**, uma janela diz qual é o QSO e o que perde (multiplicadores e pontos): **Cancella (C)** (Eliminar (C)), **Non contare, X-QSO (N)** (Não contar, X-QSO (N)), **Annulla (A)** (Anular (A)). Enter e Esc anulam. A pergunta desliga-se em **Modifica › Chiedi prima di cancellare** (Editar › Perguntar antes de eliminar).

A janela **Modifica QSO** (Editar QSO):

| Caixa | O que faz |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Hora UTC (aaaa-mm-dd hh:mm:ss)) | hora do QSO |
| Frequenza (Frequência) | em kHz (14025.0) ou em MHz (14.025); a banda é recalculada a partir da frequência |
| Modo | modo do QSO; ao passar de CW para SSB os reportes predefinidos 599 passam a 59, e vice-versa, também na troca enviada |
| Nominativo (Indicativo) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Recebido: RST, Recebido: Locator, …) | uma caixa para cada elemento da troca do concurso (como os campos separados do ADIF: RST_RCVD, SRX, GRIDSQUARE…); se o QSO tiver valores a mais aparece **Ricevuto: altro** (Recebido: outro) |
| RST inviato (RST enviado) | se o alterar e não tocar na troca enviada, também a troca é atualizada (RST_SENT no ADIF) |
| Progressivo inviato (Número de série enviado) | se mudar o número sem mexer na troca enviada, também a troca é atualizada |
| Scambio inviato (Troca enviada) | tal como aparece no Cabrillo (p. ex. 599 015) |
| Trasmettitore (Transmissor) | só nas categorias com dois sinais: quem fez o QSO, TX1 ou TX2 (run ou mult); é a última coluna do Cabrillo |
| Registrato col CAT perso (Registado com o CAT perdido) | só nesses QSO: retire a marca depois de verificar banda e frequência |
| Locatore non confermato (Locator não confirmado) | só nesses QSO: retire a marca se o ouviu de facto; ao mudar o locator retira-se sozinha |

Altera-se uma cópia: o QSO no log só muda com OK. Se a hora, a frequência ou o número de série não forem válidos, a janela fica aberta e diz o que está mal; um dado impossível (zona 82, província que não existe) pode manter-se com **Salva lo stesso** (Guardar mesmo assim). O anular vale para as introduções, alterações e eliminações feitas desde que o log foi aberto; uma série de QTC guardada em conjunto retira-se de uma só vez, e o mesmo acontece com uma importação. Em multioperador anula só o que fez neste PC, e chega também aos outros postos. **Non contare (X-QSO):** (Não contar) a caixa na janela de edição (botão direito na linha), ou a entrada do menu Modifica, mantém o QSO no log com 0 pontos e sem multiplicadores; a linha mostra «(non conta)» (não conta) e no Cabrillo sai como `X-QSO:`, assim o correspondente não fica como «não está no log». A estação pode ser trabalhada de novo. As linhas `X-QSO:` de um Cabrillo importado também não contam. Nos ficheiros EDI sai como linha `ERROR`: 0 pontos, ficam a hora e o número que enviou.

**Este indicativo é de…** Se o cty.dat der a uma estação o país errado (uma expedição, um indicativo especial), botão direito no spot e **… è di…** (… é de…), ou Ctrl+botão direito no QSO no log: procure o país e, se for preciso, escreva zona CQ e ITU. Vale também com /P, /M e /QRP, para todos os concursos; pontos e multiplicadores recalculam-se logo. Com **Togli l'eccezione** (Retirar a exceção) volta a ser como no cty.dat.

### Horas de atividade e pausas (Ctrl+O)

Muitos regulamentos limitam as horas de atividade do operador individual: CQ WPX 36 horas em 48, WAE 36 em 48, ARRL 10 m 36 em 48, Sweepstakes 24 em 30 (todas as estações), ARRL RTTY Roundup 24 em 30 com no máximo duas pausas, NAQP 10 em 12, IOTA 12 em 24 na categoria 12 horas, CQ WW e WPX «Classic» 24 em 48, VHF «6 horas» em no máximo dois períodos. CQ WW, ARRL DX e IARU HF não têm limites. **Visualizza › Ore di attività e pause** (Ver › Horas de atividade e pausas) (Ctrl+O) mostra, para a categoria escolhida em *Dati e categoria di questo contest* (Dados e categoria deste concurso):

- as regras: horas máximas, pausa mínima, número máximo de pausas ou de períodos, regra dos 10 minutos e mudanças de banda por hora nos multi, com a fonte do regulamento (os limites ainda não confirmados são marcados como provisórios);
- em grande as horas usadas, as que restam (verde, laranja abaixo dos 30 minutos, vermelho quando acabaram), a pausa em curso e quanta pausa ainda tem de fazer para chegar ao fim;
- a linha do tempo do concurso: atividade a azul, pausas válidas a verde, intervalos demasiado curtos (que contam como atividade) a laranja, pausas declaradas por cima da barra, «agora» a vermelho;
- a lista dos troços sem QSO, com os que valem como pausa e os que não;
- os conselhos: a que horas acabam as horas se operar sem parar, quantas pausas restam, as horas do dia com menos QSO até agora (as melhores para parar).

**Como se contam.** Como fazem os log checkers, cada minuto com pelo menos um QSO (ou um QTC no WAE) é atividade; uma série de minutos sem QSO é uma pausa válida só se chegar à duração mínima, caso contrário conta como atividade. Entre dois QSO deixe portanto um minuto a mais do que o mínimo: para uma pausa de 60 minutos, de um QSO às 12:00 o seguinte às 13:01 ou depois (12:00 → 13:00 deixa só 59 minutos livres). O tempo antes do primeiro QSO e depois do último é pausa; no Stew Perry também esses minutos contam como atividade se o intervalo for mais curto do que 30 minutos. No ARRL RTTY Roundup valem só as duas pausas mais longas. Se ultrapassar o limite, o programa diz a partir de que hora e quantos QSO arriscam não contar (muitos regulamentos contam só as primeiras horas). É só um aviso, exceto nas categorias VHF de 6 horas (aqui em baixo): pode continuar a registar e os QSO a mais ficam no log e na pontuação (também no Sweepstakes, 24 horas em 30): quem decide é o log checker.

**Categorias VHF de 6 horas** (Trofeo ARI 59 e 60, Marconi 59, IARU 6H e semelhantes). A contagem parte do primeiro QSO e não se escolhe: vale a primeira pausa suficientemente longa, medida de um QSO ao outro. Aqui os QSO feitos depois das 6 horas ficam no log mas valem 0 pontos. No Marconi as 6 horas são seguidas, pausas incluídas. Onde as horas se contam banda a banda (Trofeo ARI, Marconi, IARU 6H), também a janela e os avisos contam cada banda por si: a janela mostra a banda em uso, ou a do último QSO, e escreve qual é. Na verificação do regulamento a banda está antes da linha, p. ex. «2 m: …».

**Pontuação Classic.** Se a categoria tiver o overlay CLASSIC (CQ WW, CQ WPX), por baixo da pontuação aparece «Classic (prime 24 h di attività)» (Classic, primeiras 24 h de atividade) com a pontuação só das primeiras 24 horas de atividade, contadas como acima com pausas de pelo menos 60 minutos: o regulamento diz que, se o log tiver mais, só contam as primeiras 24. Se as ultrapassou, a linha diz a partir de que hora os QSO não contam para o Classic; a pontuação normal continua a ser a de todo o log. A mesma linha está no resumo e na verificação do regulamento.

**FT4 Field Day, categorias de 12 horas.** Em «Tempo» escolhe 12-HOURS: o programa conta sozinho as 12 horas de relógio UTC com mais pontos, mesmo não seguidas; ao lado da pontuação lês por exemplo «(12/20 h)».

**Pausas declaradas.** «Inizio pausa» (Início da pausa) e «Fine pausa» (Fim da pausa) marcam a pausa que está a fazer; «Aggiungi pausa…» (Adicionar pausa…) escreve uma à mão (`gg/mm hh:mm - gg/mm hh:mm`, ou só `hh:mm - hh:mm`, com uma nota depois do ponto e vírgula). O programa diz se é válida, se é demasiado curta ou se tem um QSO dentro. Contam sempre os minutos sem QSO do log: declarar a pausa serve para a acompanhar. O início do concurso deduz-se do regulamento e do primeiro QSO; com «Cambia inizio…» (Mudar início…) escolhe-o o operador. Nos concursos por sessões ou por noites, o início escrito à mão vale só para a sua sessão, a desse dia com a hora mais próxima: as outras bandas e as outras noites mantêm o seu horário. **QSO de teste.** À hora de início, se no log houver poucos QSO (no máximo 30) feitos nas três horas anteriores, o programa pergunta se deve arquivá-los e recomeçar em 001; uma cópia completa do log fica na pasta dos logs, num ficheiro `.prova-….yalog`. A janela não toma o foco, por isso pode continuar a escrever. Se o regulamento não indicar a hora, a pergunta só aparece depois de a escolher com «Cambia inizio…».

**Pausa em curso.** Nos concursos com um limite de horas, após 10 minutos sem QSO aparece ao lado do relógio, por exemplo, «Pausa 0:42, valida alle 04:01» (Pausa 0:42, válida às 04:01); quando passa a valer, torna-se «già valida» (já válida). Se retomar nos últimos 20 minutos antes de ela valer, e essa pausa lhe fizer falta, o programa avisa e o comando não sai: repita-o para retomar, Esc para continuar em pausa. Se já estiver a chamar, não pergunta nada.

**Tempos na banda.** Se a sua categoria tiver a regra dos 10 minutos ou um máximo de mudanças por hora, ao lado do relógio lê-se «20 m: libero alle 14:13» (20 m: livre às 14:13) e «cambi 9/10» (mudanças 9/10): vale também para os operadores individuais (por exemplo no EUHFC, onde conta também a mudança de modo). A laranja está no limite, a vermelho um QSO agora está fora da regra; se mudar cedo demais, um aviso diz porquê. Com um só PC a transmissão não se bloqueia; com vários postos em rede sim, exceto o microfone (capítulo 12, **TX VIETATO** (TX PROIBIDO)).

As duas contagens e os respetivos avisos desligam-se na janela das horas de atividade (Ctrl+O).

**CQ Bande Basse Italia, 160 m.** O regulamento permite no máximo 10 minutos desde o primeiro QSO em 160, depois 10 de pausa; um QSO noutra banda encerra a sessão. Ao lado do relógio há a contagem decrescente («160 m: até às 18:42» ou «160 m: pausa até às 18:53»), com um aviso 2 minutos antes do fim. Um QSO durante a pausa pode ser registado, mas o programa avisa; di-lo também se passar para os 160 m antes de a pausa acabar. O número MDXC recebido escreve-se no terceiro campo: vale 10 pontos (20 para IQ e IY).

Quando restam 30 e 10 minutos de atividade, e quando acabam, aparece um aviso na barra de baixo (desliga-se na mesma janela).

**PC acordado.** Durante a prova, com o log aberto, o PC não entra em suspensão e o ecrã fica ligado; terminada a prova, ou fechado o programa, tudo volta a ser como antes. Por predefinição está ligado e desliga-se nesta janela. No Linux é preciso o `systemd-inhibit`, no Mac o `caffeinate`, normalmente já presentes; no Linux e no Mac ainda não foi testado.

**Relógio.** No arranque e depois a cada hora o programa pede a hora a um servidor NTP (pool.ntp.org, depois time.google.com) e avisa se o relógio do PC errar mais de 2 segundos, dizendo por quanto: sincronize a hora no sistema operativo, de preferência antes do concurso, porque as horas dos QSO vêm do PC. A hora do PC não é alterada. A verificação desliga-se, ou refaz-se de imediato, na janela das horas de atividade; se não houver rede ou a porta UDP 123 estiver fechada, o programa di-lo uma vez: compare a hora à mão.

### Verificação do regulamento e QSO a rever

**File › Verifica del regolamento** (Ficheiro › Verificação do regulamento) verifica o log antes do envio: categoria, potência enviada na troca acima do máximo da categoria (ARRL DX de fora de W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)»), QSO não admitidos ou fora do segmento, horas de atividade e pausas, pontuação Classic se declarada, regra dos 10 minutos e mudanças de banda (contadas por transmissor, e também por modo onde o regulamento o diz), números de série que não crescem, onde e quando enviar o log. Por baixo está a lista dos **QSO da rivedere** (QSO a rever), um por linha com o motivo:

- indicativo que não está no MASTER.SCP (para /P, /MM e semelhantes vale também o indicativo de casa): «unico, non in MASTER.SCP» (único, não está no MASTER.SCP) se só o trabalhou uma vez, caso contrário quantas vezes;
- sem MASTER.SCP carregado, todos os indicativos únicos;
- zona CQ ou ITU diferente da esperada: da call history, ou do cty.dat nos países com uma só zona (para EUA, Canadá, Rússia asiática, Austrália, Brasil e os outros países com várias zonas só da call history). As /MM do CQ WW não se comparam.
- concursos VHF (não os via Lua): distância acima do máximo plausível para a banda e o modo, «spesso un locatore copiato male» (muitas vezes um locator mal copiado). Máximos em fonia e CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 e 9 cm 1000, 6 e 3 cm 900, 24 GHz 600, ondas milimétricas 400–200; com FT8/FT4 e meteor scatter (MSK144, JT6M, FSK441) um pouco mais (2 m: 2500 e 2400 km). Os 6 m (Es, F2) não se verificam.
- ARRL 160 m: secção ARRL/RAC que não coincide com a área do indicativo (p. ex. W1ABC que passa STX; KH6 = PAC, KL7 = AK, KP4 = PR ou VI, VE3 = ONE/ONN/ONS/GH). Durante o QSO o mesmo aviso aparece por baixo dos campos («— accettata come scritta», aceite como escrita) e o QSO é registado tal como está: nos EUA pode-se operar fora da própria área, o portátil «W1ABC/5» vale para a área 5.
- valor aceite fora da lista (p. ex. «sezione QQQ non in elenco» (secção QQQ fora da lista), ou um powiat do SP DX RTTY que não está na lista oficial);
- QSO registado com o CAT perdido: «controlla banda e frequenza» (verifique a banda e a frequência);
- QSO feito em multioperador enquanto a regra proibia transmitir: «controlla i cambi di banda» (verifique as mudanças de banda) (capítulo 12);
- modo que o concurso não prevê: 0 pontos;
- banda, ou modo nessa banda, que o regulamento não admite;
- QSO a completar, com o que falta, e QSO feitos depois do fim da prova;
- locator não confirmado, e locator que não bate com o país;
- reporte impossível e indicativo incompleto;
- país desconhecido, e mesma estação contactada com e sem /P, /QRP, /M ou /A;
- zona, província, secção, ilha ou locator diferentes dos que a mesma estação enviou nos outros QSO: «Zona 04, nos outros QSO 05»;
- indicativo trabalhado uma só vez e quase igual a outro contactado várias vezes: «semelhante a K5ZD, contactado 3 vezes».

**ARRL 10 m, troca mista.** W/VE e XE (também KH6 e KL7) enviam estado ou província, os DX um número de série. Se um DX enviar uma sigla ou um W/VE/XE enviar um número, o QSO é registado como escrito, com um aviso por baixo dos campos («… — accettato come scritto», aceite como escrito) que não bloqueia; a verificação do regulamento diz quantos são. O QSO vale os seus pontos; um número no lugar do estado não dá o multiplicador, enquanto para um DX o multiplicador vem de qualquer forma do indicativo.

**QTC do WAE.** A verificação e os controlos do Cabrillo dizem também se um QTC que enviou é diferente do QSO tal como está agora no log («mandato «0648 DL1ABC 12», nel log adesso «0648 DL1ABD 12»» (enviado «0648 DL1ABC 12», no log agora «0648 DL1ABD 12»)), ou se esse QSO já não existe. No ficheiro fica o QTC tal como foi realmente enviado.

**Duplo clique** numa linha abre **Modifica QSO** (Editar QSO); depois de OK a lista atualiza-se. Os indicativos certos ficam como estão: a lista serve para os voltar a verificar, não remove nada.

No WAE segue-se a lista dos **QTC da rivedere** (QTC a rever), uma linha por série: hora fora do período do concurso; indicativo de uma linha recebida que não está no MASTER.SCP (se carregado); série incompleta (menos linhas do que as declaradas em «n/m») ou linha sem hora, indicativo ou número; numeração das próprias séries saltada, repetida ou para trás, e série da mesma estação recebida duas vezes; mais de 10 QTC com a mesma estação; QSO reportado à própria estação; QTC na direção não admitida (EU-EU, ou DX-DX em CW/SSB).

## 6. Macros F1–F12

As teclas F1–F12 (ou os botões à direita da linha de introdução) enviam a macro do modo atual: CW, RTTY (também PSK e os outros modos digitais) ou a mensagem de voz em SSB, FM e AM. No botão aparece a etiqueta da macro.

**Botão direito sobre um botão**: abre-se uma janelinha com a mensagem dessa tecla, no modo e na série em uso; **Tutte le macro…** (Todas as macros…) abre a janela completa.

**Mensagens diferentes em S&P.** Cada tecla pode ter uma mensagem própria para S&P, em CW, RTTY e fonia. É opcional: se estiver vazia, em S&P vale a de RUN, e por predefinição estão todas vazias. Para a escrever, passe a S&P e prima o botão direito sobre o botão: **Messaggio di RUN…** (Mensagem de RUN…) abre a de RUN, **Togli la versione S&P** (Retirar a versão S&P) volta à mensagem comum. Os botões com uma mensagem S&P estão em *itálico*. Se F1 em S&P tiver uma mensagem sem «CQ» (por exemplo `QRL?`), não põe em RUN. As mensagens dos QTC são uma série só.

### Macros predefinidas

| Tecla | CW | RTTY | SSB (etiqueta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Troca) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (O meu indicativo) |
| F5 | `!` | `!` | Suo call (O indicativo dele) |
| F6 | `?` | `?` | ? |
| F7 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

**LOC?** é uma mensagem sem tecla: envia-a o ESM quando falta só o locator. Em CW e RTTY escreve-se em **Controlla i messaggi** (Verificar as mensagens) (aqui em baixo) ou na janela das mensagens, linha **ESM: manca il locatore** (ESM: falta o locator); em fonia é um ficheiro WAV, que se escolhe aí.

### Verificar as mensagens

Sempre que começa um concurso novo, depois dos dados de base, abre-se **Controlla i messaggi** (Verificar as mensagens). Há um separador para cada modo do concurso: à esquerda como está escrita cada mensagem, à direita como irá para o ar, com um indicativo de exemplo. Aqui não se transmite nada.

- Os problemas estão assinalados com ⚠: CQ vazio ou sem o seu indicativo, troca vazia ou em falta, comando entre chavetas não reconhecido, ficheiro WAV que já não existe.
- Em CW e RTTY corrija o texto aí; em fonia **▶** faz ouvir o ficheiro, sem PTT.
- Nos concursos com locator a última linha, **ESM**, é a mensagem «LOC?».
- **Vanno bene, comincia** (Estão bem, começar) (também Enter) guarda; **Tutte le macro…** (Todas as macros…) abre a janela completa; **Chiudi senza cambiare** (Fechar sem alterar) deixa tudo como estava.

### Variáveis

| Variável | Passa a |
|---|---|
| `*` ou `{MYCALL}` | o seu indicativo |
| `!` ou `{CALL}` | o indicativo que está no campo |
| `#` ou `{NR}` | o número de série a enviar (3 algarismos) |
| `{EXCH}` | a troca a enviar conforme o concurso; o reporte é o da caixa **RST tx** |
| `{LOC}` | o seu locator |
| `{WIPE}` | não transmite: limpa a linha de introdução |
| `{SPOT}` | não transmite: envia ao cluster o spot do indicativo do campo na frequência atual |
| `{LOG}` | regista o QSO depois da mensagem, em CW, RTTY e fonia. Com a troca incompleta não transmite e avisa; com o campo do indicativo vazio envia apenas a mensagem |
| `<` e `>` (só CW) | velocidade +2 ou −2 WPM a partir desse ponto; no fim da mensagem volta à escolhida com PgUp / PgDn, mesmo que a tenha mudado entretanto |
| `{CR}` (só RTTY) | mudança de linha nesse ponto |

Em CW 599 passa sempre a 5NN; no número de série os zeros e os noves abreviam-se segundo **Numeri tagliati in CW** (Números abreviados em CW) (capítulo 15). As zonas e os outros campos ficam sempre em algarismos: no CQ WW envia-se «5NN 15», mesmo quando o número de série do QSO é o mesmo número da zona. No ARRL DX de fora de W/VE a potência envia-se exatamente como a escreve em *Potenza (W)* (Potência (W)) dos dados da estação («5NN 100», «5NN 1000»): nada de 1K ou KW automáticos e nada de números abreviados; se preferir «KW» ou «1TT» escreva-os nas macros.

As macros de origem não têm `{LOG}`: para o usar, escreva-o no fim da mensagem de despedida, por exemplo F3 = `TU * {LOG}`. Com o ESM ligado o QSO é registado na mesma uma só vez.

### Mudança de linha automática em RTTY

Na secção RTTY da janela das macros existe **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Mudança de linha automática — Mudança de linha antes e depois de cada macro RTTY (recomendado)), ligada por predefinição. Cada macro começa numa linha nova e termina com uma mudança de linha, como no MMTTY e nos programas de concurso: quem recebe vê cada passagem na sua própria linha. Desligada, transmite-se só o texto seguido de um espaço.

### Importar as macros do N1MM

**File › Importa › Macro N1MM (.mc)…** (Ficheiro › Importar › Macros N1MM (.mc)…) lê um ou mais ficheiros `.mc`. Usam-se as teclas F1–F12 das duas secções, RUN e S&P; as teclas S&P iguais às de RUN não são copiadas. O grupo deduz-se assim: ficheiros com WAV ou com «SSB» no nome → mensagens de voz; «Digi» ou «RTTY» no nome, ou `{TX}` no texto → RTTY; caso contrário CW. As variáveis do N1MM são convertidas (`{SENTRST}` → 599, `#` → `{NR}`); as que o YA-CONTEST não conhece são removidas.

## 7. CW

### Transmissão

O manipulador escolhe-se em **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Definições › Rádio, manipulador e áudio › Manipulação CW):

| Opção | Como transmite |
|---|---|
| none | nenhum manipulador |
| winkeyer | WinKeyer na porta escolhida; velocidade, peso e tempos do PTT (da banda em uso) vêm do YA-CONTEST |
| dtr / rts | linha DTR ou RTS de uma porta série (também a mesma do CAT, com a ponte interna) |
| audio | tom CW para a entrada de áudio do rádio, que fica em USB/AM/FM; as mensagens premidas umas a seguir às outras ficam em fila |
| cat | o CW é gerado pelo rádio via CAT, se o Hamlib o permitir |

Com DTR/RTS, se o PTT usar a mesma linha do manipulador, não se usa um PTT separado.

**Velocidade.** PgUp / PgDn: ±2 WPM, de imediato também no manipulador (de 10 a 60 WPM). A velocidade fica guardada. Nas macros `<` e `>` alteram-na durante um trecho; se premir PgUp ou PgDn durante esse trecho, a diferença mantém-se.

**CW via CAT.** A velocidade do YA-CONTEST vai também para o manipulador do rádio, se este aceitar o comando; caso contrário fica a definida no rádio. Os **Yaesu** (p. ex. FTDX10, FT-891) só transmitem palavras inteiras: o que escreve no teclado CW sai com o espaço, ou após uma breve pausa, e cada palavra espera pelo fim da anterior. Os Icom, Kenwood e Elecraft aceitam também uma letra de cada vez. **Teclado CW via CAT** (Definições › Rádio, manipulador e áudio) permite escolher: automático, letra a letra, por palavras inteiras. Se algo não funcionar ligue **Registo detalhado**: o ficheiro `dettaglio.log` na pasta de diagnóstico diz o que saiu, quando e com que erro.

**Peso.** **Peso del CW** (Peso do CW): 50 = normal (traço = 3 pontos), mais alto = sinais mais pesados, de 25 a 75. Vale para DTR/RTS, WinKeyer e áudio.

**Esc** para de imediato a transmissão, esteja onde estiver o foco.

O texto transmitido aparece a vermelho no painel **Testo ricevuto** (Texto recebido), numa linha nova, **carácter a carácter à medida que sai** (com WinKeyer e com o manipulador em DTR/RTS; com o CW via CAT tudo no início), quando o painel está visível (CW com o descodificador ligado). Se interromper com **Esc** vê até onde chegou.

### Teclado CW (Ctrl+K ou Alt+K)

Só em CW. **Ctrl+K** ou **Alt+K** abre a pequena janela **Tastiera CW** (Teclado CW):

- ao abrir, o PTT é ativado (depois da verificação do multioperador e do amplificador);
- cada carácter que escreve sai de imediato (com o CW via CAT dos Yaesu, cada palavra); apagar não recupera o que já foi transmitido;
- **Enter**, ou de novo **Ctrl+K** / **Alt+K**, fecha a janela depois do último carácter em fila e liberta o PTT;
- **Esc** para de imediato a transmissão e fecha, mesmo enquanto se espera pela última palavra;
- o texto enviado aparece a vermelho no Testo ricevuto, à medida que sai.

Em RTTY **Ctrl+K** / **Alt+K** leva, em vez disso, o cursor para a caixa de texto livre (ver o capítulo RTTY).

É necessário um manipulador CW configurado; noutro modo o programa diz «Tastiera CW: passa prima in CW» (Teclado CW: passe primeiro para CW).

### Receção: descodificador e cascata

Com o **Decodificatore CW** (Descodificador CW) ligado (predefinição), em modo CW o painel **Testo ricevuto** mostra o texto descodificado a partir da entrada de áudio do rádio, com a **cascata horizontal** por cima. O descodificador vem do CWKey de IZ0JNY.

- O descodificador engata o sinal dentro do filtro CW lido do rádio (se o rádio não o comunicar, o indicado em **Filtro CW della radio** (Filtro CW do rádio), predefinido 500 Hz) em torno do **Pitch CW** (Tom CW) (predefinido 600 Hz) e segue-o.
- O **DeepCW** (rede neuronal de e04, adaptação de IZ0JNY) copia muito melhor os sinais fracos e com QSB, com cerca de 2 segundos de atraso no texto; a velocidade e o engate continuam a ser os do descodificador clássico. Não existe no pacote para Windows 7.
- A linha de estado do painel indica a velocidade (com «~» enquanto não estiver engatado), a frequência descodificada, o tom, a SNR e se o DeepCW está ativo.

**A cascata CW.** O tempo corre da esquerda para a direita (o presente à direita), a frequência está na vertical. A faixa do sinal descodificado está realçada e por baixo aparecem as letras descodificadas, alinhadas com os sinais.

| Rato | Efeito |
|---|---|
| clique num traço | com o rádio ligado, o rádio desloca-se para o sinal, que fica no pitch (batimento zero); sem rádio, o descodificador desloca-se para essa frequência |
| clique direito num traço | split: a frequência de emissão vai para o sinal clicado, a receção fica onde está; clique direito na linha do pitch = split desligado |
| roda | segundos visíveis (de 3 a 20): menos segundos = desliza mais depressa e os sinais ficam mais largos |
| Ctrl + roda | intensidade |
| Shift + roda | branco dos sinais fortes: a 0 a escala para no verde |

O menu pendente no título do painel escolhe os segundos visíveis: 3, 5, 8, 10, 15, 20 s (predefinido 10); a escolha mantém-se.

O texto descodificado não mostra as horas; com as horas UTC vai para o ficheiro `log/decodifica_AAAAMMGG.txt`.

**Indicativos do descodificador.** O programa lê o texto descodificado e extrai o indicativo mesmo quando chega «colado», como acontece com sinais reais: em «CQCQW3RJ W3R J W3RJ» separa o CQ colado à frente, volta a juntar os pedaços partidos («W3R J» → W3RJ) e fica com a forma repetida mais vezes. Um indicativo vale se chegou duas vezes ou depois de CQ, TEST, DE ou QRZ; o MASTER.SCP, a call history e o log confirmam-no (um que as bases de dados não conhecem tem de ser repetido e vir depois de CQ). Quando o reconhece, o indicativo fica **verde** no texto recebido (o clique em «CQCQW3RJ» põe W3RJ no campo), por baixo do campo e no topo do check partial aparece **«Dal decodificatore: W3RJ (CQ)»** (Do descodificador; clique = no campo) e na band map nasce um spot **SKM** na sua frequência. Em **S&P**, se o campo do indicativo estiver vazio, o indicativo vai para lá sozinho (caixa **Nominativo dal decodificatore** (Indicativo do descodificador), ligada por predefinição; nunca para um duplicado); em **RUN** o campo não é tocado: basta um clique. Depois de um QSY de mais de 150 Hz recomeça-se do início.

**Skimmer de áudio (banda passante do recetor).** Com a caixa ligada por predefinição, o mesmo áudio do rádio vai também para um skimmer que descodifica **juntos todos os CW dentro do filtro** (de 200 a 3200 Hz de nota, até 8 sinais, os mais fortes primeiro, separados até por apenas 70 Hz), não só o que está no pitch. Os indicativos que chamam **CQ ou TEST** (p. ex. «CQ IZ0JNY», «TEST IZ0JNY») ou que se repetem vão para a band map como spots **SKM** (losango azul-claro, «SKM nn wpm»), na frequência verdadeira: dial + (nota − pitch), invertido em CW-R. Em HF quem responde a outra estação não vai para lá; muda-se em **Filtri › Skimmer: anche chi è in QSO** (Filtros › Skimmer: também quem está em QSO) (capítulo 11). Para ver mais convém o filtro largo (2,4–3 kHz): o filtro dedicado predefinido em CW é de 600 Hz, alarga-se com Ctrl+Shift+F ou nas definições (capítulo 10); enquanto se transmite o skimmer não escuta e a cada QSY recomeça. A linha de estado do painel diz quantos canais estão abertos e quantos spots deu. Aguenta bem sinais limpos a partir de cerca de 5 dB acima do ruído em 500 Hz (cerca de 10 dB no seu canal de 31 Hz), mesmo a 38 WPM; com QRM, QSB forte ou manipulação manual irregular pode perder ou errar caracteres, por isso só vale o que se repete ou vem depois de CQ/TEST.

**Descodificação guiada pelo MASTER.SCP e pela call history.** Com a caixa ligada por predefinição (Impostazioni › Radio, keyer e audio, vale para CW e RTTY) os indicativos do descodificador e dos skimmers são comparados com os que se espera ouvir: MASTER.SCP/Master.dta, call history, indicativos já no log e os da band map (estes dois últimos contam mais). A comparação tem em conta os erros típicos do modo: em CW pontos e traços trocados, perdidos ou a mais (E↔T, S↔H, H↔5), um E ou um T espúrio antes ou depois, um carácter partido ou dois fundidos (W → AT), um carácter não reconhecido «*»; em RTTY a mudança letras/algarismos perdida (DLQABC → DL1ABC) e os bits errados do código; em ambos as palavras coladas pelo espaço perdido («DL1ABCTEST»). Várias cópias do mesmo indicativo com erros diferentes somam-se. As regras: um indicativo lido que já está numa lista **não é alterado** salvo provas muito mais fortes; um que tem a forma certa mas não está em nenhuma lista (uma **estação nova**) fica como está, com o **«?»**, e só é corrigido se o candidato já estiver no log ou na band map; um texto que não é um indicativo («TDL1ABC», «W*WP») só é corrigido se o candidato for claramente o mais provável. O **texto recebido nunca é reescrito**: no painel fica o descodificado; a proposta «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» mostra o texto lido ao lado; um indicativo **incerto** aparece com o **«?»** e mais esbatido, e em S&P vai sozinho para o campo só se chegou igual várias vezes sem correções (estação nova), nunca se for uma correção incerta; na band map um spot SKM incerto está em itálico com «?» e «forse …» (talvez …, a alternativa mais provável), um corrigido traz «letto …» (lido …) no comentário. Em RTTY os indicativos chamados depois de CQ/TEST/DE/QRZ ou repetidos (também dentro das palavras { } do Repeat Match) são realçados e propostos como em CW, mas o campo não se preenche sozinho. Nos concursos que proíbem as bases de dados (p. ex. WRTC) usam-se só os indicativos do log. Medições no banco de ensaio (`YaBench calls`, áudio sintético com indicativos verdadeiros do MASTER.SCP, um em cada cinco retirado da lista como estação nova): indicativos certos em CW de 52 para 55 % (58 % com a band map), em RTTY com DeepRTTY de 66 para 68 % (73 % com a band map; a −12 dB de 24 para 34 %, 48 % com a band map), nenhum indicativo certo mudado para um errado e nenhuma estação nova estragada; detalhes em tools/bench/README.md.

## 8. RTTY

### Transmissão

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Definições › Rádio, manipulador e áudio › Transmissão RTTY):

| Opção | Como transmite |
|---|---|
| afsk | tons de áudio (mark e space) para o rádio, a partir da placa de som, do áudio LAN ou do TCI |
| fsk-dtr | FSK na linha DTR de uma porta série |
| fsk-rts | FSK na linha RTS |
| fsk-uart | FSK a partir de uma porta série a 45,45 baud |

**Tono mark** (Tom mark) (predefinido 2125 Hz; para rádios antigos pode usar-se 1275) e **Shift** (predefinido 170 Hz) valem para a transmissão AFSK e para a receção. Mudam-se também a partir da coluna RTTY (mais abaixo, «Receção»). O Hamlib não fornece o tom mark do rádio: em FSK escreve aqui o mesmo valor do menu do rádio.

**FSK em DTR/RTS e porta partilhada.** A porta FSK é a escolhida em **Porta FSK**; se estiver vazia, a do PTT por linha, ou então a do CW em DTR/RTS (p. ex. uma interface em COM2), ou então a do CAT. Assim FSK, CW e PTT podem estar na mesma porta. Se o FSK estiver escolhido mas a linha ou a porta não estiverem disponíveis, o programa **não transmite** e indica-o: com o rádio em RTTY o áudio AFSK daria só o mark.

**Ritardo PTT → RTTY** (Atraso PTT → RTTY) (predefinido 150 ms): antes do primeiro carácter. Em AFSK transmite-se o tom do mark, em FSK o PTT fica ativado no mark; quem recebe engata e não perde as primeiras letras. Numa banda com o pré-amplificador no mastro o atraso não desce abaixo do mínimo escolhido (capítulo 10). Em FSK o rádio emite assim que o PTT é ativado: aí é preciso um sequenciador.

O texto transmitido aparece a vermelho no painel **Testo ricevuto** (Texto recebido), numa linha nova, **à medida que sai**: em FSK carácter a carácter tal como o manipulador o envia, em AFSK seguindo os tempos da transmissão (atrasos do PTT, tom do mark, cerca de 165 ms por carácter a 45,45 baud). Uma mensagem AFSK premida enquanto outra está no ar espera pela sua vez. Com **Esc** interrompe-se tudo, incluindo as mensagens em espera, e o eco para onde a transmissão parou. No ficheiro `decodifica_AAAAMMGG.txt` fica marcado `[TX]`.

### Texto livre RTTY

Por baixo do texto recebido, só em RTTY, existe uma caixa de 2–3 linhas para escrever texto livre, como a janela de transmissão do MMTTY (uma só em ecrãs pequenos):

| Tecla | O que faz |
|---|---|
| Enter, ou o botão vermelho **TX** na caixa | transmite o texto escrito (com a mudança de linha antes e depois, se a caixa das macros RTTY estiver ligada) e esvazia a caixa |
| Shift+Enter | muda de linha dentro da caixa, sem transmitir |
| Esc | esvazia a caixa |
| Ctrl+K, Alt+K | em RTTY levam o cursor para a caixa |

**Transmitir enquanto escrevo** (opcional, janela das macros, secção RTTY): o PTT é ativado no primeiro carácter e as letras saem de imediato, sem esperar pelo Enter. **Enter** (ou **TX**) fecha depois da última, **Esc** para tudo; após 20 segundos sem escrever a transmissão fecha-se sozinha. Apagar não recupera o que já foi transmitido. Em FSK, quando não escreve, saem os caracteres de repouso que mantêm sincronizado quem recebe; em AFSK o texto sai em grupos e nas pausas não há tom.

### Receção

Em RTTY o painel **Testo ricevuto** mostra à esquerda o texto do motor IonoTTY de OK2ZAW e à direita uma **coluna** com o espetro e a **cascata vertical**, a **cruz de sintonia**, as definições de RTTY e os comandos de **sintonia do rádio** (por baixo da cruz, ou ao lado se o painel for baixo). A linha de estado está no título.

| Comando | O que faz |
|---|---|
| linha de estado | shift, centro do par (com o desvio do AFC), SNR, engatado / em procura, invertido, tom excluído |
| decoder: C (DeepRTTY) / A / B | qual descodificador é mostrado; a escolha mantém-se de um arranque para o outro (predefinido C) |
| AFC | o descodificador segue o centro do par dentro de ±60 Hz (desligado: ±20 Hz). Ligado por predefinição |
| ATC | nivela os dois tons: o desvanecimento seletivo (um tom que desaparece) não faz perder caracteres. Ligado por predefinição |
| { } | Repeat Match ligado ou desligado. Ligado por predefinição |
| mark / shift | tons em Hz: escrevem-se e confirmam-se com Enter, ou então setas para cima/baixo e roda (±5 Hz). O descodificador, a cascata, a cruz e o filtro do rádio seguem-nos |
| filtro (p. ex. 250 Hz) | largura lida do rádio; clique = estreito / largo |
| Altre… (Outras…) | abre Impostazioni › Radio, keyer e audio (Definições › Rádio, manipulador e áudio) |

AFC, ATC, { }, mark e shift aplicam-se de imediato e ficam guardados.

**Cruz de sintonia.** Como o XY scope do MMTTY: o mark desenha uma elipse horizontal (M), o space uma vertical (S). Com a sintonia certa as duas elipses ficam direitas e em cruz; se se inclinam e encurtam, o sinal está fora de sintonia; se uma desaparece, o shift é diferente ou falta esse tom. A cruz usa os tons definidos, não os que o AFC segue, por isso vê-se quanto falta.

**Sintonia do rádio.** Para quem usa o rádio à distância e não tem à frente o botão de sintonia: **−** e **+** deslocam o rádio 1 kHz, 100 Hz ou 10 Hz (mantendo-os premidos, continuam), e a roda do rato sobre o painel, 10 Hz (com Shift 100 Hz); a linha RIT desloca só a receção, 10 Hz, e um clique em «RIT» põe-no a zero. **Centra** (Centrar) desloca o rádio até o sinal RTTY captado cair nos tons definidos. Em todos os modos a roda funciona também sobre a frequência em cima: muda o algarismo que está sob o rato. Durante a transmissão o rádio não se desloca. Se o painel for demasiado pequeno, os botões não aparecem e fica a roda sobre a frequência.

### Os três descodificadores

| Descodificador | O que é |
|---|---|
| A | descodificador do IonoTTY com o filtro de tons **raised cosine** (−6 dB = baud), como no 2Tone |
| B | descodificador do IonoTTY com soma móvel, ATC e sincronização bayesiana; aguenta melhor o flutter e o desvanecimento |
| C | **DeepRTTY**, rede neuronal de e04: de longe o melhor a 45,45 Bd e 170 Hz |

O descodificador C só funciona a 45,45 Bd com shift de 170 Hz. Se não funcionar (shift diferente) ou se um tom estiver excluído, com C escolhido mostra-se o A. Se existir MASTER.SCP, o descodificador C usa-o para corrigir os indicativos. Nos PC sem AVX2 e com 1–2 processadores o descodificador C trabalha em modo leve (texto cerca de 4 s atrasado).

Medições na bancada de testes (dezembro de 2026, erros nos caracteres): com ruído branco o C não erra até −6 dB e erra 2 % a −9 dB, enquanto A e B perdem 4–14 % mesmo com sinal forte. O único caso em que o A supera o C é uma portadora CW a 60 Hz ao lado do sinal. O raised cosine baixa o erro médio do A de 16,1 para 15,4 %; no B piora, por isso só está no A.

### A cascata RTTY

Frequência na horizontal. Em cima o espetro (10 dB por divisão), por baixo a cascata com a linha mais recente em cima. As linhas cor de laranja são o mark (contínua) e o space (tracejada), com uma faixa de ±0,8 baud; os triângulos verdes mostram onde o AFC segue realmente o sinal (quando está engatado e a SNR é de pelo menos 6 dB). Por baixo do rato, duas linhas tracejadas mostram onde ficarão o mark e o space com o clique, e a frequência em Hz. Em baixo à direita: AFC, SNR, REV se o sinal estiver invertido, largura.

**Largura.** Com placa de som ou áudio LAN a janela é de **600 Hz em torno do par** (roda: 600, 500, 350 Hz): o rádio já filtrou, os filtros RTTY são estreitos. O SDR hoje em RTTY serve só para o skimmer (capítulo 10), não para esta cascata.

| Rato | Efeito |
|---|---|
| clique a meio entre os dois traços | sintonia: mark e space deslocam-se em torno do ponto clicado |
| clique num tom (mark ou space) | **exclui-o** (silenciamento à 2Tone), útil com QRM num tom: descodifica-se com o outro |
| novo clique no tom excluído, ou no centro do par | o tom é retomado: de novo em ambos |
| clique direito | tons HAM: volta ao mark e ao shift das definições |
| roda | largura (para cima = mais estreita) |
| Ctrl + roda | luminosidade |
| Shift + roda | contraste |

Largura, luminosidade e contraste ficam guardados. O tom excluído aparece velado a cinzento com «✕» na etiqueta; o silenciamento vale para os descodificadores A e B.

### Repeat Match

Ideia do 2Tone (G3YYD). Num concurso, indicativos e trocas repetem-se («IC8TEM IC8TEM», «599 123 123»). Quando uma palavra volta, as cópias são combinadas: com A e B **bit a bit** (LLR dos bits), com C **carácter a carácter** (confiança da rede). A palavra combinada aparece **entre { }**, a azul-claro, no fim da palavra mostrada, se for diferente das recebidas imediatamente antes. Contam as palavras de pelo menos 3 caracteres, procuradas entre as últimas 12.

### Texto clicável, algarismos e letras

| Rato sobre o texto | Efeito |
|---|---|
| clique numa palavra | para o campo do indicativo |
| Ctrl + clique num indicativo | em espera: trabalha-se depois do QSO em curso (ver abaixo) |
| Shift + clique | toda a troca da linha (ver abaixo); se na linha não houver uma troca, a palavra para um campo da troca |
| clique num número, num locator de 6 caracteres, ou numa palavra formada só pelas letras Q…P; com o indicativo já escrito, também numa sigla sem algarismos (KR, MA) | toda a troca da linha, como Shift + clique |
| arrastar | seleciona; o clique usa a seleção |
| botão direito sobre uma palavra | letras ↔ algarismos (p. ex. «TOO» → «599», «QPQ» → «101»); de novo, volta a como foi recebida |

As palavras convertidas com o botão direito aparecem a cor de laranja.

**Apagar o texto.** Em CW o **botão direito** no Texto recebido, e em RTTY o botão direito longe das palavras, abre o menu **Apagar o texto**.

**Indicativos em espera.** Enquanto trabalha uma estação, **Ctrl + clique** no indicativo de outra coloca-a em espera; em RTTY a linha está acima do texto livre. Como funciona está no capítulo 5, «Indicativos em espera (Alt+A)».

**Troca de toda a linha.** Um clique na troca preenche todos os campos de uma vez, tomando os valores repetidos uma só vez: «599 123 123» → 599 e 123; «599 KR KR» → 599 e KR; «599 05 MA 05 MA» → 599, 05 e MA. Indicativos, TU, DE, BK e as outras palavras de serviço são saltados. Se as repetições não coincidirem («599 123 128») vai para o campo o valor mais provável (o que está na lista, depois o mais repetido, depois o mais próximo do número de série já recebido da mesma estação) e por baixo dos campos aparece **«scambio incerto: Nr 123/128 — controlla»** (troca incerta: verifique), até alterar os campos. Vale em todos os concursos RTTY e nos outros modos digitais.

**Algarismos perdidos (FIGS perdido).** Em RTTY um número pode chegar em letras: as dez letras da fila de cima (Q W E R T Y U I O P) são os algarismos 1…0. Um valor enviado para um campo numérico (RST, número de série, zona…) é convertido sozinho, mas só se o resultado for plausível para esse campo (RST 5x9, zona CQ 1–40…). Nos campos alfabéticos e no indicativo nada muda. O valor vai para o primeiro campo da troca vazio (ou com 599/59), saltando o RST.

### QTC no WAE em RTTY

Com a sessão QTC aberta (Ctrl+Z) em receção, as linhas do texto recebido preenchem sozinhas a tabela, tanto com espaços (`0000 IC8TEM 999`) como com hífenes (`0000-IC8TEM-999`) ou com barras; o cabeçalho `QTC 43/8` preenche a série.

Quem procura as linhas é uma pequena **rede neuronal** que corre no PC, sem Internet: reconhece hora, indicativo e número mesmo quando um carácter está estragado ou há outro texto à volta. As linhas de que tem a certeza ficam verdes, as outras **amarelas**: olhe para o texto e depois confirme com **OK** ou peça **AGN**. Se a mesma linha chegar duas vezes diferente, fica amarela enquanto as duas cópias não coincidirem.

> ⚠ Atenção: Com muitos erros de receção, até uma linha verde pode estar errada: um carácter trocado por outro possível (DL5JS → DL6JS) não se nota no texto. Na dúvida, peça AGN. A rede foi treinada com texto RTTY construído no computador, não com gravações do ar.

## 9. SSB, mensagens de voz e QTC

### Mensagens de voz como no WavPTT

Em SSB, FM e AM as teclas F1–F12 reproduzem um ficheiro WAV cada uma, com o PTT ativado. Uma tecla premida durante a transmissão vai **para a fila**: 50 ms de pausa e o PTT continua ativado. **Esc** interrompe e esvazia a fila.

Em **Impostazioni › Macro e messaggi vocali…** (Definições › Macros e mensagens de voz…), secção Fonia:

| Caixa | O que faz |
|---|---|
| Volume | logarítmico: 0 = silêncio, 1 ≈ o ficheiro tal como está (predefinição), 50 ≈ ×32, 100 = ×1000; os picos acima do máximo são limitados |
| Filtro | nenhum, 300–2700 Hz (predefinição), 500–2400 Hz, 500–2100 Hz: passa-banda Butterworth de 4.ª ordem, depois do compressor |
| Compressore (Compressor) | Spento (Desligado), 3 (predefinição) … 13 dB: 2:1, os picos mais fortes descem esses dB, depois outros tantos dB de recuperação |
| Ritardo PTT → voce (ms) (Atraso PTT → voz (ms)) | espera entre a ativação do PTT e o início da mensagem, 0–300 (predefinido 100) |

Para cada tecla, uma linha **SSB F1…F12**:

| Elemento | O que faz |
|---|---|
| Etichetta (Etiqueta) | o texto no botão |
| Testo (Texto) | lembrete do que diz a mensagem |
| File WAV (Ficheiro WAV) | o ficheiro; com **…** escolhe-o e é copiado para a pasta `WAV` do perfil |
| ▶ | audição de teste na placa de som predefinida, sem PTT, com o volume, o filtro e o compressor escolhidos |
| ■ | para a audição |
| composta | depois do ficheiro, o indicativo dito letra a letra |
| regista | a tecla regista também o QSO, como `{LOG}`; vale mesmo sem ficheiro WAV, se disser a despedida de viva voz |

**Voz composta.** Na pasta `voce` do perfil (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Definições › Macros e mensagens de voz… › Voz composta › Abrir a pasta)) coloque uma gravação por letra e algarismo: `a.wav` … `z.wav`, `0.wav` … `9.wav`, e `stroke.wav` para a barra «/». Uma mensagem marcada «composta» diz o indicativo do campo com estas gravações.

> ℹ Nota: Em Linux e macOS os nomes dos ficheiros distinguem maiúsculas e minúsculas: use minúsculas (`a.wav`).

**TCI.** Com **Audio e PTT via TCI** (Áudio e PTT via TCI) (capítulo 10) as mensagens vão para o rádio SunSDR/ExpertSDR via TCI, PTT incluído, em vez de saírem pela placa de som.

O botão F mostra em baixo à direita `▶ Fn etichetta` (etiqueta) durante a transmissão. Se o ficheiro faltar, o programa indica-o.

### Gravador de QSO

Em **Definições › Rádio, manipulador e áudio… › Áudio**, **Gravador de QSO** guarda um excerto de áudio por cada QSO: de origem, desde 10 segundos antes até 15 segundos depois do registo no log. Está desligado até o ligar. Recolhe o áudio da entrada escolhida na mesma secção, ou da rede nos rádios em rede.

Os ficheiros WAV ficam numa pasta junto ao log, cerca de 0,4 MB por QSO. Acima do espaço máximo (de origem 2 GB por log) são apagados os mais antigos. Para voltar a ouvir: Ctrl+botão direito no QSO do log, **▶ Voltar a ouvir este QSO**. A reprodução vai para os auscultadores do PC, nunca para o rádio, e para se transmitir; se não arrancar, escolha a **Uscita per l'ascolto** (Saída para a escuta) (aqui em baixo).

### Reescuta dos últimos 30 segundos

Não percebeu o indicativo ou o número? Com **Riascolto degli ultimi 30 secondi** (Reescuta dos últimos 30 segundos) ligado, em **Impostazioni › Radio, keyer e audio… › Audio** (Definições › Rádio, manipulador e áudio… › Áudio) (por predefinição está desligado), **Alt+Y** faz-lhe ouvir outra vez o que acabou de receber; premido de novo, interrompe. **Alt+Shift+Y** guarda-o num ficheiro. O mesmo a partir da marca **↺ 30 s** na barra inferior: clique para voltar a ouvir, botão direito para guardar.

- O áudio fica só na memória enquanto não o guardar. Os ficheiros, `ascolto_…wav` com data, hora, indicativo, banda e modo, vão para a pasta de áudio junto ao log e não se apagam sozinhos.
- As suas transmissões não estão lá. Se transmitir, a reescuta interrompe-se.
- Ouve-se na **Uscita per l'ascolto** (Saída para a escuta), ou seja, nos auscultadores do PC: escolha-a na mesma secção **Audio** (Áudio). A reescuta não arranca se esta saída e a **Uscita (verso la radio)** (Saída (para o rádio)) estiverem ambas em «predefinito» (predefinido), se forem a mesma placa ou tiverem o mesmo nome, ou se a placa escolhida já não existir. A mensagem «Riascolto fermo: …» (Reescuta parada: …) diz o motivo. Vale também para os QSO gravados.
- Com a IF a 12 kHz não chega da placa áudio para voltar a ouvir.

### Redução de ruído na receção (RNNoise)

> **IMPORTANTE — ouve-se no PC, não no rádio.** O áudio limpo sai **só pelos auscultadores ou altifalantes ligados ao PC** (a saída escolhida em **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Definições › Rádio, manipulador e áudio › Áudio › Saída para a escuta)). O altifalante e a tomada de auscultadores **do rádio** continuam a dar o áudio original, com todo o ruído: o programa não o pode alterar. Baixe o volume do rádio (ou passe os auscultadores para o PC), caso contrário ouve os dois áudios juntos, desfasados de algumas dezenas de milissegundos. Na primeira ativação o programa lembra-o com um aviso.

Em SSB, AM e FM o programa pode limpar o áudio de receção com o **RNNoise**, uma pequena rede neuronal para remover o ruído da voz (Xiph.Org, licença BSD). É uma função experimental, **desligada por predefinição**.

O percurso é: áudio do rádio (a mesma **Ingresso (dalla radio)** (Entrada (do rádio)) dos descodificadores, ou o áudio de rede do rádio com **Audio dalla rete** (Áudio da rede)) → 48 kHz → RNNoise em blocos de 10 ms → mistura com o original → **Uscita per l'ascolto** (Saída para a escuta) do PC.

| Caixa (Impostazioni › Radio, keyer e audio › Audio) | Predefinição | O que faz |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Redução de ruído em SSB, rede neuronal RNNoise) | desligada | liga a escuta limpa nos auscultadores do PC |
| Uscita per l'ascolto (cuffie del PC) (Saída para a escuta, auscultadores do PC) | predefinida | a placa ou os auscultadores do PC; **não** a placa de som ligada ao rádio (essa serve para transmitir). Para a reescuta tem de ser escolhida, não deixada na predefinida |
| Miscela (% di audio ripulito) (Mistura, % de áudio limpo) | 70 | 100 = só áudio limpo; 70 = 70 % limpo e 30 % original; 0 = só original |
| Riserva audio (ms) (Reserva de áudio (ms)) | 30 | margem entre entrada e saída: mais alta = menos falhas mas mais atraso (com o áudio de rede do rádio pelo menos 60) |

**Ctrl+Shift+N** (ou um clique em `NR` na barra em baixo, ou **Visualizza › Riduzione del rumore in SSB** (Ver › Redução de ruído em SSB)) liga-a e desliga-a.

**Só em fonia.** Em CW, RTTY e nos modos digitais o áudio passa **tal como está**: a rede confunde as notas fixas com ruído e remove-as (nos testes de 0 a −50 dB conforme o nível, portanto de forma imprevisível). Os auscultadores do PC continuam de qualquer forma a tocar.

> ℹ Nota: A placa de entrada continua aberta também pelos descodificadores CW e RTTY: o Windows e o macOS permitem-no sempre; no Linux é preciso PulseAudio ou PipeWire (ou o dispositivo ALSA «default» com dsnoop), caso contrário um dos dois não a consegue abrir e o programa assinala-o.

**O que esperar** (medições com voz sintética filtrada a 300–2700 Hz e sopro da mesma banda):

| Sinal/ruído | Mistura 70 % | Mistura 100 % |
|---|---|---|
| 20 dB | sopro entre as palavras −9 dB, voz inalterada | sopro −16 dB, voz inalterada, alguns artefactos |
| 10 dB | sopro −10 dB, voz −2 dB, inteligibilidade inalterada | sopro −26 dB, voz −2 dB, inteligibilidade um pouco mais baixa |
| 5 dB | sopro −10 dB, voz −4 dB | voz −6 dB: perdem-se partes de palavras |
| 0 dB | nenhuma vantagem | remove também a voz (−14 dB) |

Na prática: com sinais **fortes e médios** a escuta é muito mais repousante (o sopro entre as palavras desaparece); com sinais **no limite** baixe a mistura ou desligue-a, porque a rede pode remover também a voz fraca. Por isso a mistura predefinida é 70 %.

**Atraso e CPU.** Cerca de 60–70 ms da entrada aos auscultadores (10 ms de placa, 20 ms da rede, a reserva, 10 ms de saída). O RNNoise usa cerca de 1–2 % de um núcleo (0,12 ms por cada 10 ms de áudio num Xeon a 2,3 GHz) e menos de 1 MB de memória. Na barra em baixo `NR 1,2 %` mostra a CPU usada; passando o rato por cima veem-se atraso, pico, probabilidade de voz e falhas do áudio (também no ficheiro de diagnóstico em caso de erro).

**Porquê o modelo de 2018.** O modelo mais recente do RNNoise (2025) remove a voz SSB quando os graves abaixo de 250–300 Hz estão cortados, como faz qualquer filtro SSB (−20 dB mesmo em voz limpa); o de 2018 (RNNoise 0.1.1) deixa-a intacta. Detalhes em `native/rnnoise/README.md`.

### QTC (WAE)

Nos concursos WAE a **sessão QTC** abre-se com **Ctrl+Z**; enquanto está fechada, o seu painel não se vê. Cada Ctrl+Z passa ao estado seguinte: **receção**, **transmissão**, fechada. As direções que o regulamento não permite são saltadas: em CW e SSB um europeu só tem a receção, quem está fora da Europa só a transmissão. Com o rato há os dois botões **Ricevi QTC** (Receber QTC) e **Trasmetti QTC** (Transmitir QTC) ao lado dos campos, só nos concursos WAE; o que está ligado fica verde, outro clique fecha a sessão.

A estação de que recebe, ou para a qual envia, é a do campo **Nominativo** (Indicativo), em baixo à esquerda.

**A série.** `QTC 43/8` quer dizer: série número 43, com 8 QTC. O primeiro número conta as séries a partir de 1 e é dado por quem envia; não tem nada a ver com os números sequenciais dos QSO. Em transmissão é o programa que o põe, em receção escreve-o você (ou é lido do texto RTTY).

**As cores.** Cada casa fica vermelha se faltar, amarela se não bater certo ou for para verificar, **verde quando o dado é coerente**: hora entre 0000 e 2359, indicativo plausível, número de 1 a 4 algarismos. Verde quer dizer «escrito de forma possível», não «bem copiado»: um 5 tomado por um 6 continua verde. Em receção, um indicativo que não está nem no MASTER.SCP nem no log fica amarelo; se estiver certo, a linha guarda-se na mesma.

**Receber**

| Botão | O que faz |
|---|---|
| Pronto | diz que está pronto para receber (`QRV`) |
| Intest. AGN (Cabeçalho AGN) | pede de novo o cabeçalho, ou seja, a série e o número de QTC |
| AGN 1 … AGN 10 | pede de novo essa linha; quando voltar, ocupa o lugar da anterior |
| AGN mancanti (AGN em falta) | pede em conjunto todas as linhas em falta ou amarelas; com os números à esquerda escolhe quais |
| Tutto AGN (Tudo AGN) | pede de novo a série toda |
| Roger | confirma a linha; em CW e SSB sai sozinho com Enter no número |
| OK | em RTTY: a linha amarela está bem assim |
| Salva (Guardar) | põe os QTC no log e fecha |

Em **CW** e **SSB** escreva a linha ditada e carregue em **Enter** no número: sai o roger (em CW só o `R`) e o cursor passa à linha seguinte. Em SSB o roger diz-se de viva voz, ou di-lo um ficheiro WAV escolhido com o botão direito sobre o botão. Em **RTTY** as linhas preenchem-se sozinhas a partir do texto recebido (ver o capítulo RTTY).

**Transmitir.** Ao abrir, as linhas já estão prontas, com os QSO mais antigos ainda não passados: no máximo 10 por estação, nunca os QSO da própria estação. Um QSO já enviado como QTC não volta a ser enviado, mesmo que depois lhe corrija o indicativo, a hora ou o número; nos logs feitos com versões antigas e nos importados uma correção pode fazê-lo voltar aos que estão por enviar: aí verifique.

| Botão | O que faz |
|---|---|
| Pronto? | pergunta se o outro está pronto (`QRV QTC?`, em RTTY `R U QRV BK`) |
| Manda intest. (Enviar cabeçalho) | envia, ou repete, o cabeçalho |
| Manda 1 … Manda 10 (Enviar 1 … 10) | envia, ou repete, essa linha; ✓ = já enviada |
| Manda tutto (Enviar tudo) | só RTTY: cabeçalho, todas as linhas e o pedido de confirmação |
| Manda scelte (Enviar escolhidas) | repete as linhas escolhidas com os números à esquerda |
| Prepara dal log (Preparar a partir do log) | recompõe a série |
| Salva (Guardar) | põe os QTC no log |

Em CW e SSB vai-se uma linha de cada vez: Enter envia a linha e passa à seguinte, e você espera pelo roger. Em SSB lê de viva voz; se tiver os ficheiros WAV das letras e dos algarismos, é o programa que o faz.

Em RTTY cada QTC sai **na sua própria linha**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Guardar os QTC recebidos.** Quando prime «Salva» (Guardar), fecha o painel ou passa a outra estação, o programa examina a série:

- se estiver **completa e legível** (tantas linhas quantas diz o cabeçalho, nada a amarelo), regista-se sozinha;
- se **faltar alguma coisa**, pergunta, por exemplo «Ricevute 5 righe su 10 da W1AW: salvarle o cancellarle?» (Recebidas 5 linhas de 10 de W1AW: guardá-las ou apagá-las?), com os motivos: **Salva** (Guardar) fica com as linhas completas, **Cancella** (Apagar) deita-as fora, **Continua a copiare** (Continuar a copiar) (também Enter e Esc) volta à série.

As linhas são sempre da estação que as envia: se corrigir o indicativo dela, acompanham-na; se escrever outra estação, primeiro resolvem-se essas. Se o programa se fechar com a série aberta, as linhas não se perdem: ao reabrir lê-se «… righe QTC di … non ancora salvate: Ctrl+Z per riprenderle» (… linhas QTC de … ainda não guardadas: Ctrl+Z para as retomar).

Os QTC entram no log, e a pontuação sobe, só quando são guardados: 1 ponto por QTC, para ambos. Em transmissão «Salva» verifica indicativo, série, horas, números e limite de 10 por estação. Uma direção que o regulamento não admite é assinalada, mas não proibida. No Cabrillo saem como linhas `QTC:`.

Os textos de roger, AGN, pronto e fecho mudam-se com o botão direito sobre o respetivo botão.

**QTC no log.** Cada QTC tem a sua própria linha no log, por ordem cronológica e de outra cor: na coluna Modo aparece «RQTC» (recebido) ou «SQTC» (enviado), como no N1MM, em Nominativo (Indicativo) a estação com quem o trocou, nas colunas da troca a série, a hora, o indicativo e o número, e no fim «QTC ricevuto» (QTC recebido) ou «QTC mandato» (QTC enviado). Duplo clique ou botão direito para o corrigir, Delete para o apagar (pede confirmação); Ctrl+Shift+Z anula, e retira de uma só vez uma série guardada em conjunto.

**Janela QTC (Alt+Q).** Abre uma janela à parte para o indicativo no campo ou, se estiver vazio, para o último QSO. Como europeu abre em **Ricezione** (Receção): a série já tem o número de linhas possíveis (p. ex. «/10», ou «/3» se já recebeu 7) e o cursor no número da série, que é dado por quem a envia; as linhas além do limite de 10 QTC por estação estão desativadas. Em CW e SSB escreva as linhas ditadas (Enter no número = linha seguinte); em RTTY clique nas linhas do texto recebido ou cole-as no campo «Riga» (Linha). **Ctrl+Enter** regista a série; ao fechar a janela valem as mesmas regras do painel. De fora da Europa (ou quando escolhe «Invio» (Envio)) a janela prepara a próxima série a partir da **fila** dos QSO ainda não passados: no máximo 10, nunca os QSO da própria estação, dentro dos QTC que restam com ela, com o número de série a seguir ao último enviado; **Trasmetti serie** (Transmitir série) envia-a (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marcar como passados) regista-a e prepara a seguinte.

**Lembrete.** Depois de um QSO com uma estação que ainda lhe pode dar QTC aparece «QTC? 3 ancora possibili con W1AW» (ainda 3 possíveis com W1AW); **Shift+Alt+Q** envia «QTC?» em CW ou RTTY (em fonia pede-se de viva voz). Ao escrever um indicativo, a linha por baixo dos campos diz «QTC: 7 ricevuti, 3 ancora possibili» (7 recebidos, ainda 3 possíveis).

**Direção dos QTC.** CW e SSB: só dos extraeuropeus para os europeus. RTTY: o regulamento DARC (§12) diz «Only QTC traffic must be performed between different continents», ou seja entre estações de continentes diferentes; para um europeu é o mesmo que «só com o resto do mundo». Um europeu pode, portanto, trocá-los em RTTY com todo o mundo fora da Europa, mas o regulamento também permite, por exemplo, Japão–Estados Unidos: o programa segue o regulamento.

**Peso dos multiplicadores.** No WAE um país novo vale ×4 nos 80 m, ×3 nos 40 m e ×2 em 20, 15 e 10 m: a linha por baixo dos campos e a band map mostram-no («+4 molt.»). Para os europeus W, VE, VK, ZL, ZS, JA, BY, PY e a Rússia asiática contam por área de chamada: um portátil K1ABC/6 vale a área depois da barra (W6).

## 10. Rádio, PTT, TUNE, rádios em rede, amplificadores, rotores

Tudo se configura em **Impostazioni › Radio, keyer e audio…** (Definições › Rádio, manipulador e áudio…); com OK a ligação reinicia de imediato. Cada caixa está descrita no capítulo 15.

### Ligação do rádio

| Ligação | Utilização |
|---|---|
| nessuna radio (nenhum rádio) | frequência e modo mudam-se manualmente |
| porta COM / USB (Hamlib) (porta COM / USB) | Hamlib dentro do YA-CONTEST. Com **Porta condivisa** (Porta partilhada) o YA-CONTEST abre a porta e o Hamlib passa por uma ponte interna: CAT, PTT, CW e FSK podem estar na mesma porta (p. ex. IC-7300) |
| Icom in rete LAN (Icom em rede LAN) | protocolo do RS-BA1, como o wfview: o YA-CONTEST faz o login UDP e o Hamlib fala CI-V a partir da ponte local |
| Kenwood TS-890 / TS-990 in rete LAN (em rede LAN) | KNS: o YA-CONTEST faz o login e o Hamlib fala CAT a partir da ponte local |
| rigctld esterno (rigctld externo) | o daemon do Hamlib, no endereço indicado (predefinido 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (servidor remoto) | o rádio da estação através de um servidor IP-TRX-CTRL junto ao rádio: CAT, PTT, CW e áudio cifrados em rede (ver «Estação remota com IP-TRX-CTRL») |

A lista de rádios vem da biblioteca Hamlib carregada (ou então de `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache no topo, depois as outras marcas. Escreva as primeiras letras para procurar. O número entre parênteses é o modelo Hamlib.

Se o rádio não responder, ou o cabo USB se soltar, o programa volta a tentar sozinho: quando voltar, não é preciso reabrir as definições. A frequência lida vai para a faixa; o modo do rádio muda o modo do programa (num concurso só FT8/FT4, ou com o WSJT-X ativo, DATA/USB vale como FT8/FT4). O programa recorda a última frequência em cada banda e modo. Se o rádio recusar uma frequência (banda que não tem, limite ultrapassado), o ecrã e o log voltam à verdadeira.

**DATA significa.** Muitos rádios usam o modo DATA (USB-D, LSB-D) tanto para a RTTY como para as mensagens de voz do PC. Em **Impostazioni › Radio, keyer e audio…** (Definições › Rádio, manipulador e áudio…) escolha o que quer dizer para o log: **secondo il contest** (conforme o concurso) (predefinido), **RTTY** ou **SSB**. «Conforme o concurso» vale SSB nos concursos com fonia e sem RTTY nem digitais, RTTY nos outros. Com SSB o rádio fica em DATA.

**CAT perdido.** Se o rádio já não responder, a frequência fica vermelha com a indicação «CAT perso» (CAT perdido) e o log continua com a última lida. No primeiro QSO uma janela pergunta «Su che banda era il QSO con …?» (Em que banda foi o QSO com …?): ← → muda a banda, ↑ ↓ o modo, Enter confirma, Esc deixa como está; depois não volta a perguntar enquanto o CAT não regressar. Os QSO feitos assim têm «⚠» na coluna Banda e vão para os QSO a rever (capítulo 5). Quando o CAT regressa, o ecrã volta a acertar-se pelo rádio. Desliga-se em **Se il CAT cade** (Se o CAT cair) (capítulo 15).

**IC-9700: MAIN e SUB.** O programa trabalha com o MAIN, de onde se transmite. Quando muda de banda no painel do rádio, e ao ligar, pode aparecer **ascolto 432,200 ?** (escuta 432,200 ?): ainda não se sabe se escolheu o SUB ou se foi o MAIN que mudou de banda.

- **Verifica-o sozinho** antes de transmitir, de dar um número ou de registar: passa um instante ao MAIN e volta ao SUB.
- Se o MAIN estiver noutra banda, a mensagem não sai e o QSO não se regista. Log, número e rotor passam para essa banda: veja o número e repita.
- Se o rádio já estiver a transmitir, ou não responder, não se transmite nem se regista: solte o PTT e repita.
- **Um clique em «ascolto»** (escuta) decide-o logo: daí em diante o MAIN está na frequência que escuta.

> ⚠ Atenção: Com o PTT à mão o programa não pode verificar antes. Depois de uma mudança de banda no painel do rádio clique em **ascolto** (escuta) e só depois transmita: até lá o amplificador e o rotor ficam na banda anterior.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (até ±9900 Hz), mostrado no estado do rádio.

**Filtro dedicado para cada modo.** Quando o modo muda, a partir do programa ou do rádio, o YA-CONTEST envia ao rádio a largura do filtro desse modo: por predefinição 600 Hz em CW, 250 Hz em RTTY, 2400 Hz em SSB. **Ctrl+Shift+F** (ou um clique em «Filtro … Hz» na barra de baixo) passa do estreito ao largo e vice-versa; se mudares o filtro no rádio, a tua escolha mantém-se até à próxima mudança de modo. Cada rádio tem as suas larguras: se escolher uma mais estreita do que a pedida, o programa tenta a seguinte. Em transmissão não se mexe no filtro; em AM e FM fica o do rádio. Funciona com Hamlib (cabo e rede), rigctld e IP-TRX-CTRL, se o rádio o permitir.

**Filtro RTTY e tons.** Em FSK (rádio em modo RTTY) é o rádio que centra o filtro no seu próprio mark. Em AFSK o rádio está em LSB dados e o seu filtro está centrado em 1500 Hz: com mark 2125 um filtro de 250 Hz cortaria os tons, por isso o programa pede a largura que os contém (1700 Hz). Para ter mesmo 250 Hz em AFSK usa mark **1415** com shift 170: os tons caem no centro do filtro.

### Rádios em rede com áudio LAN

Para Icom e Kenwood em rede escreva o endereço IP, a porta (0 = padrão: Icom 50001, Kenwood 60000), o utilizador e a palavra-passe do rádio. Com **Audio dalla rete** (Áudio pela rede) a receção (CW, RTTY, cascata) e a transmissão AFSK, das mensagens de voz e do TUNE passam pela LAN, sem placa de som. Icom: fluxo de áudio do rádio (porta 50003). Kenwood: VoIP KNS (porta UDP 60001; no menu do rádio a fonte de modulação deve estar em LAN).

> ⚠ Atenção: O áudio em rede ainda está por testar: os formatos foram retirados do wfview e do open890. Com o Kenwood, se outro programa (ARCP-890) estiver ligado ao rádio, o rádio recusa a ligação.

**Como no IP-TRX-CTRL.** A ligação direta aos rádios em rede usa algumas soluções do IP-TRX-CTRL (de IC8TEM):
- Icom: no pedido dos fluxos vai sempre o identificador completo do rádio (16 bytes), como no IP-TRX-CTRL e no MSHV-IC8TEM: é necessário para o IC-7300MK2;
- Icom: o áudio nunca é pedido a 24 kHz (os rádios aceitam essa combinação mas depois não enviam áudio): usa-se 16 ou 48 kHz;
- Icom: o **espetro do rádio** (comando CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) chega pelo fluxo CI-V de rede e torna-se o panadapter: em **Impostazioni › Radio › Panadapter › Sorgente** (Definições › Rádio › Panadapter › Fonte) escolhe «Spettro della radio» (Espetro do rádio). As linhas do espetro não chegam ao Hamlib. Se o rádio deixar de as enviar (alterações nas definições do espetro) o programa volta a ligá-las ao fim de 5 segundos;
- Kenwood TS-890S: o áudio para o rádio sai atenuado (0,09, medida do open890rc retomada pelo IP-TRX-CTRL), porque o rádio chega ao fim de escala muito antes do PCM pleno. Verifica o ALC da primeira vez.

### Estação remota com IP-TRX-CTRL

Com o **IP-TRX-CTRL** (programa de IC8TEM) um PC junto ao rádio faz de **servidor**: comanda o rádio (Hamlib, Icom ou Kenwood em rede, TCI) e envia o seu áudio. Com a ligação **IP-TRX-CTRL (server remoto)** (servidor remoto) o YA-CONTEST ocupa o lugar do cliente gráfico do IP-TRX-CTRL: fala diretamente o seu protocolo, por isso **não são precisas portas série virtuais** nem programas intermédios. O logger está no PC do operador, o rádio em casa ou no clube.

**O que passa.**
- **CAT**: frequência, modo, split (VFO B). A frequência do rádio remoto é a frequência normal do programa: band map, log, cluster, RadioInfo UDP para os band decoders seguem o rádio remoto.
- **PTT**: a partir do programa (macros, mensagens de voz, TUNE, PTT manual); o YA-CONTEST renova-o a cada 250 ms e o servidor retira-o sozinho após 1 segundo sem renovação (ligação caída durante a transmissão). O método PTT do PC (DTR/RTS, VOX) aqui não conta: o PTT passa sempre pelo servidor.
- **CW**: macros e texto escrito partem como texto, com a velocidade do YA-CONTEST. O servidor transmite-o com o método escolhido lá (keyer do rádio via CAT ou manipulação por DTR/RTS): o YA-CONTEST não precisa de o saber. Na barra inferior (dica de «Remoto…») e nas definições lê-se como trabalha o servidor, por exemplo «PTT CAT · CW via CAT».
- **Áudio nos auscultadores**: a receção chega comprimida (Opus, 16 kbit/s, 8 kHz) e vai para os descodificadores CW e RTTY, para a cascata e para os **auscultadores ligados ao PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC — Definições › Rádio › IP-TRX-CTRL › Auscultadores do PC). Com a redução de ruído ligada (Ctrl+Shift+N) passa pelo RNNoise em SSB, AM e FM.
- **Microfone e mensagens**: em SSB, AM e FM, durante o PTT, o microfone do PC vai para o rádio; as mensagens de voz (WAV), o AFSK e o TUNE passam pelo áudio de rede e têm prioridade sobre o microfone.
- **Panadapter** (fluxo de banda larga, opcional): o espetro do rádio, se o servidor o fornecer (no servidor: Impostazioni › Panadapter). Fonte do panadapter: «Spettro della radio» (Espetro do rádio).

> ⚠ Importante: O áudio do rádio remoto só se ouve nos auscultadores ou altifalantes **ligados ao PC**. O rádio está longe: a sua tomada de auscultadores e o seu altifalante estão na estação.

**Comandos do rádio remoto.** No painel por baixo da faixa do rádio, enquanto o servidor estiver ligado, existem:
- **ATU**: sintonizador de antena do rádio, inserido ou excluído (servidor 0.6.3 ou posterior; esbatido se o rádio não o declarar);
- **FIL**: a largura do filtro que o rádio tem realmente; clique para a mudar;
- **Desbloquear ROE**: aparece quando o servidor parou a transmissão por ROE alta. Verifique a antena e depois desbloqueie.

Se o sintonizador estiver disponível, o botão **TUNE** inicia a sintonia do rádio remoto. Com o servidor **0.6.3** a sintonia pode bloquear a transmissão durante alguns minutos: atualize o servidor para a 0.6.4. Os rotores da estação remota estão na secção «Rotores» (servidor 0.6.5 ou posterior).

**Nada de QSY durante a transmissão.** Enquanto se transmite (PTT do programa ou rádio em transmissão segundo o servidor) a frequência, o modo e o split não mudam: o programa avisa. O servidor também o recusa (opção «sem mudanças de frequência durante a transmissão» do IP-TRX-CTRL).

**Preparar o servidor (uma vez).**
1. No PC do rádio instala o IP-TRX-CTRL (versão 0.3.6 ou posterior; testada a 0.5.4) e configura-o como **servidor** com rádio e áudio.
2. Em **Impostazioni › PORTE APERTE SUL ROUTER** (Definições › Portas abertas no router) escolhe duas portas fixas, **Controllo** (Controlo, TCP) e **Audio** (Áudio, TCP e UDP), e carrega em **Usa queste porte** (Usar estas portas). Sem portas fixas o servidor escolhe portas novas a cada arranque e o YA-CONTEST não as conheceria.
3. De fora de casa: reencaminha as duas portas no router da estação para o PC do servidor (ou usa uma VPN). Na rede local não é preciso nada.

**Ligar o YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Definições › Rádio, keyer e áudio › Ligação): «IP-TRX-CTRL (server remoto)».
2. Separador **IP-TRX-CTRL**: endereço do servidor (IP, nome ou endereço VPN), porta de controlo e porta de áudio.
3. **Abbinamento** (Emparelhamento), uma só vez: no servidor abre «Abbina un nuovo client» (Emparelhar um novo cliente) e escreve no YA-CONTEST o **número de 10 algarismos** (válido 10 minutos), depois **Abbina** (Emparelhar). Em alternativa o **código fixo de 12 algarismos** do servidor, se estiver ativo (os clientes emparelhados assim normalmente começam em **só escuta**: habilitam-se no servidor). Compara a impressão digital mostrada (ex. «BA7E 5C3B AB82 5F24») com a do servidor, depois **OK**.
4. Escolhe os auscultadores e o microfone do PC e o **Flusso a banda larga** (Fluxo de banda larga).

A descoberta automática do servidor nos brokers MQTT, o ciclo das portas e o UPnP do cliente gráfico do IP-TRX-CTRL não existem no YA-CONTEST: endereço e portas escrevem-se à mão.

**Flusso a banda larga: Automatico / Sempre / Mai.** (Fluxo de banda larga: Automático / Sempre / Nunca) Comandos e áudio nos auscultadores passam sempre; o panadapter (e um áudio para o rádio um pouco melhor, Opus 24 em vez de 16 kbit/s) só se a linha aguentar.
- **Automatico** (Automático, recomendado): a cada 2 segundos o programa mede atraso (ping), jitter e perda do áudio e que parte do áudio esperado chega. Se em duas medições seguidas a perda passar 3 %, o jitter 40 ms, o atraso 400 ms ou chegar menos de 85 % do áudio, a banda larga **suspende-se**: ficam só comandos e áudio nos auscultadores. Volta após 10 segundos de linha boa (perda abaixo de 1 %, jitter abaixo de 20 ms, atraso abaixo de 250 ms); cada nova suspensão duplica a espera (até 2 minutos), para o panadapter não ir e vir. São os mesmos limiares do IP-TRX-CTRL 0.6.0.
- **Sempre**: o panadapter passa mesmo com linha má (pode tirar banda ao áudio).
- **Mai** (Nunca): só comandos e áudio nos auscultadores (linhas móveis lentas, pagas ao consumo).

Na **barra inferior** aparece «Remoto: banda larga» (banda larga) ou «Remoto: solo comandi e audio» (só comandos e áudio, realçado), com as medições na dica; no panadapter, enquanto o espetro não chega, o motivo («banda larga sospesa, collegamento instabile»: banda larga suspensa, ligação instável).

**Outros clientes.** Um servidor IP-TRX-CTRL deixa transmitir um operador de cada vez. Se já houver alguém, o YA-CONTEST recebe «server occupato» (servidor ocupado) e tenta de novo sozinho a cada 30 segundos, ou entra em **só escuta** (áudio e rádio, sem transmissão). Se o operador local transmitir no rádio, o servidor bloqueia a transmissão remota durante alguns minutos e diz isso.

**Segurança.**
- Todo o tráfego (comandos, áudio, espetro) é cifrado com **AES-256-GCM**; cada sessão tem chaves novas (troca ECDH P-256 autenticada com a chave do emparelhamento: quem roubasse a chave não conseguiria decifrar as sessões gravadas antes).
- A **chave do emparelhamento** está nas definições do YA-CONTEST (impostazioni.json e as suas cópias `.buona` e `.illeggibile`), tal como as palavras-passe dos rádios e dos serviços: não dê esses ficheiros a ninguém. Para retirar o acesso: no servidor «togli l'accesso» (retirar o acesso) a esse cliente, no YA-CONTEST «Dimentica» (Esquecer).
- Números e chaves nunca vão para os registos: em `diagnosi/remoto.log` há só estados e medições da linha.
- O **código fixo** do servidor é cómodo mas menos seguro do que o número temporário: dá-o só a pessoas de confiança. O servidor suspende os emparelhamentos após demasiados códigos errados.
- As portas do servidor abertas na internet só aceitam clientes emparelhados; com uma VPN não é preciso abri-las.
- O CW e o PTT decide-os sempre o servidor: tempo máximo de transmissão, proteção de ROE (transmissão bloqueada com ROE alta, desbloqueio no servidor), operador local com prioridade.

### SDRplay na receção CW e diversity

Como no NBMODES-IC8TEM, um recetor SDRplay (RSP1A, RSPdx, RSPduo…) pode acompanhar o rádio na receção de CW. É necessária a API da SDRplay, que se instala a partir do site da SDRplay: não está incluída no YA-CONTEST. Liga-se em **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Definições › Rádio, manipulador e áudio… › SDRplay na receção CW), com o descodificador CW ligado.

- O SDR segue sozinho a frequência do rádio. O seu centro fica 25 kHz ao lado do sinal, para que a perturbação no centro não o cubra.
- **LO lock** (ligado por predefinição, como o botão LO LOCK do SDRuno): o centro (LO) do SDR fica parado e só o canal se desloca; volta a centrar-se só quando a frequência sai da banda recebida. Desligado: volta a centrar-se também quando o sinal se aproxima do centro.
- Do IQ obtém-se o canal CW, com o filtro tão largo como o do rádio e na mesma nota (pitch).
- **Diversity** ligada: rádio e SDR trabalham em conjunto. O programa mede continuamente o atraso entre os dois (placa de som contra USB) e compensa-o; a cada 10 ms o descodificador ouve o recetor com o melhor sinal, e muda em menos de um quinto de segundo quando um dos dois entra em desvanecimento. Na linha do CW vê-se quem está a receber, a relação sinal/ruído dos dois e o atraso.
- Diversity desligada: o descodificador ouve só o SDR.

> ℹ Nota: A diversity trabalha com o áudio do rádio a partir da placa de som. Com os rádios em rede (áudio LAN) pode-se usar o SDR sozinho.

**TCI e ExtIO.** As fontes I/Q do panadapter e dos skimmers são quatro: SDRplay, IC-7610 (mais abaixo), TCI e ExtIO. Escolhem-se em **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Definições › Rádio, manipulador e áudio… › Panadapter › Fonte I/Q).

- **TCI (SunSDR e compatíveis)**: o I/Q chega do ExpertSDR pela rede, sem outros programas. Ative o TCI no ExpertSDR, verifique **Indirizzo TCI** (Endereço TCI) e depois escolha **TCI: ricevitore** (TCI: recetor; 0 = o primeiro) e **TCI: larghezza dell'I/Q** (TCI: largura do I/Q; 48, 96, 192 ou 384 kHz). O centro do espetro é o do ExpertSDR; o YA-CONTEST só o desloca se a frequência do rádio sair da banda recebida. Se a ligação cair, volta a tentar sozinho.
- **ExtIO (DLL do Winrad/HDSDR, só Windows)**: escreva em **ExtIO: DLL del ricevitore** (ExtIO: DLL do recetor) o caminho da DLL fornecida pelo fabricante, de 32 ou de 64 bits. A DLL não está incluída no YA-CONTEST e corre num programa separado: se bloquear, o log continua. **ExtIO: finestra della DLL** (ExtIO: janela da DLL) mostra os seus comandos (ganho, antena, taxa de amostragem); as suas definições ficam guardadas para a vez seguinte.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Ver › Panadapter (SDRplay / IC-7610)…) abre uma janela à parte (pode ser movida para outro ecrã) com o espectro (em cima) e a cascata (em baixo) de toda a banda recebida pelo SDR (192 kHz por predefinição), também fora do CW: se o SDR ainda não estiver ligado, liga-se para o panadapter. A janela só se abre quando o escolhe: se a fonte escolhida faltar, usa o espectro do rádio ou, se não houver, o áudio dele.

- a escala em cima está na frequência real, também com os transverters (do rádio ou do SDR);
- a **linha laranja** é a frequência do rádio; sob o rato uma linha tracejada indica a frequência do ponto;
- **clique** num sinal: o rádio vai para essa frequência (com o transverter do rádio, para a FI certa);
- **zoom**: o menu da largura (**tudo**, 100, 50, 20, 10, 5 ou **3 kHz**) estreita o espectro em torno da frequência do rádio; também com **+ / −** ou **Ctrl + roda**. Abaixo de cerca de 30 kHz, com um SDR ou com o I/Q do IC-7610, o espectro é recalculado com mais detalhe e duas estações CW a 50 Hz veem-se separadas; com um espectro já calculado pelo rádio, só o desenho é ampliado. A vista segue o rádio e a largura escolhida mantém-se;
- **roda do rato**: dinâmica da escala (de 20 a 100 dB); **Shift + roda do rato**: nível de base;
- com o **LO lock** ligado a janela fica parada enquanto o rádio se desloca dentro da banda recebida; só se desloca quando a frequência sai dos limites.

**Split a partir do panadapter.** **Botão direito** num ponto do espetro: o rádio transmite nessa frequência e continua a receber onde está (split com o VFO B, via Hamlib ou rigctld). A frequência de transmissão é a **linha vermelha tracejada** (com «TX» e a frequência em baixo e na barra em cima). Para desligar o split: **botão direito na linha vermelha** ou o botão **Split off**. Se a transmissão nos segmentos dos beacons estiver bloqueada (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Definições › Rádio, manipulador e áudio… › Transverter › Beacons)), o split nesses segmentos é recusado com um aviso; em split o bloqueio dos beacons controla a frequência de transmissão, não a de receção. Nada de split durante a transmissão.

**Spots no espetro.** Os spots do cluster aparecem por cima do espetro na sua frequência, como na band map: indicativo a cores segundo o estado (multiplicador, duplicado riscado, novo), etiquetas dispostas em várias linhas para não se sobreporem (as que não encontram espaço ficam um traço na frequência). **Clique no indicativo** = QSY, indicativo no campo e S&P, como na band map; o rato sobre a etiqueta diz quem fez o spot e o comentário. A caixa **Spot** na barra esconde-as.

**Concursos VHF: chat ON4KST e cluster.** Com o módulo **YA-CONTEST-VHF** aberto e ligado ao chat ON4KST, as mensagens que contêm uma frequência da banda do concurso («QRV 144.300», «cq 144,050 cw», «144300», também a abreviatura «.370», que vale na banda atual) chegam ao panadapter: a estação aparece no espetro com a etiqueta **violeta** e um quadro. Nos concursos VHF (bandas dos 50 MHz para cima) à direita há uma **coluna** com as mensagens ON4KST com frequência (marcadas KST) e os spots do cluster da banda, os mais recentes em cima; um clique numa linha = QSY e indicativo no campo. A caixa **Elenco** (Lista) mostra-a ou esconde-a. Se não quiser que o texto do chat mova as estações, nas definições do módulo VHF desligue **Reconhecer as frequências anunciadas nas mensagens**.

**Velocidade, média e cores.** Na barra do panadapter, e em **Impostazioni › Radio, keyer e audio… › Panadapter** (Definições › Rádio, manipulador e áudio… › Panadapter):

- **righe/s** (linhas/s): velocidade da cascata (de 2 a 40 linhas por segundo);
- **media** (média): média do espetro sobre cerca de N linhas (1 = nenhuma): uma linha mais calma deixa ver melhor os sinais fracos;
- **colori** (cores) da cascata: **blu notte** (azul noite) (predefinida) e **NBMODES default**, as mesmas do NBMODES-IC8TEM, depois clássica, fogo, cinzentos, fósforo, arco-íris; a linha do espetro é verde como no NBMODES-IC8TEM.
- **scala fissa** (escala fixa) (não se adapta sozinha): o **nível de base** (dB) é a cor mais escura da cascata e o fundo do espetro, a **dinâmica** (dB) vai do nível de base à cor mais clara. **base − / base +** (ou **Shift + roda do rato**) deslocam o nível de base, a **roda do rato** muda a dinâmica; **base = rumore** (base = ruído) põe uma vez o nível de base logo abaixo do ruído atual, depois fica fixo. A caixa **Auto** (desligada por predefinição) faz o nível de base seguir o ruído. Nível e dinâmica ficam guardados.

Ao abrir, a cascata enche-se de cima: por baixo fica a cor mais baixa da paleta até o histórico chegar ao fundo. Com a caixa **Sempre visível**, o panadapter reabre sozinho com o programa, no mesmo sítio, e fica por cima da janela principal. **Ver › Log em cima e espetro em baixo** dispõe as duas janelas uma por cima da outra em todo o ecrã (é preciso um ecrã com pelo menos 1000 pontos de altura).

**Skimmer CW.** Em HF e em VHF, nos concursos que têm CW e com qualquer das quatro fontes I/Q, enquanto o SDR recebe (panadapter aberto ou receção CW a partir do SDR), o YA-CONTEST descodifica sozinho o CW de toda a banda recebida: encontra as portadoras estreitas acima do ruído (as mais fortes primeiro, até 24 ao mesmo tempo por predefinição), descodifica cada uma com o descodificador clássico e tira delas os indicativos. **Em VHF não é preciso que chame CQ:** também são assinalados os indicativos lidos dentro de um contacto, mesmo que, com a antena virada para outro lado, só ouça um dos dois. Assim pode rodar a antena e tentar trabalhar um deles. Em HF quem responde a outra estação não entra na band map. A opção está em **Filtri › Skimmer: anche chi è in QSO** (Filtros › Skimmer: também quem está em QSO) (capítulo 11). Quem chama tem o losango **cheio** e a palavra «CQ»; quem está em contacto tem o losango **vazio** e «in QSO» (em QSO) (nem sempre se sabe qual dos dois está a transmitir: «IK1ABC 599012» é dito pelo correspondente de IK1ABC). Cada indicativo é **verificado**: se for conhecido (MASTER.SCP, arquivos de locators, log, band map, chat ON4KST), entra logo; se for desconhecido, só entra se tiver sido lido duas vezes ou se chamar CQ, e leva o «?» até voltar a ser ouvido passado mais de um minuto. As cópias erradas de uma estação já verificada na mesma frequência são descartadas. O locator transmitido logo a seguir vai ao lado (SKM JN45). Os spots do skimmer têm um **losango azul-claro** (cheio ou vazio) antes do indicativo e «SKM» com a velocidade à direita; no panadapter a etiqueta tem um quadro tracejado e na coluna lateral a sigla SKM. A frequência é a verdadeira da portadora (com os transverters). Os indicativos que terminam em **/B** são **beacons**, e também o são todas as descodificações nos segmentos dos beacons (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): em **âmbar**, em itálico, com a palavra «beacon»; não são nem novos nem multiplicadores, Ctrl+Cima/Baixo salta-os e o clique só leva o rádio a ouvi-los, sem indicativo no campo. O mesmo vale para os beacons que chegam do cluster: reconhecem-se pelo /B, pelo segmento ou pela palavra «beacon» no comentário. Se estiver desligado, **liga-se sozinho** quando se veem sinais CW no espetro (**Skimmer CW automático** nas definições); se o desligar à mão, fica desligado até ao próximo arranque. A caixa **Skimmer CW** na barra do panadapter liga-o ou desliga-o (ao lado: canais abertos e indicativos encontrados); em **Impostazioni › Radio, keyer e audio… › Panadapter** (Definições › Rádio, manipulador e áudio… › Panadapter) há também o número de **canais** e o **SNR mínimo** (10 dB por predefinição, medido no canal de cerca de 100 Hz). A descodificação aguenta bem os sinais a partir de cerca de 6 dB acima do ruído em 500 Hz; abaixo disso, ou com QSB forte e manipulação manual irregular, pode perder caracteres ou errá-los: um indicativo com «?» na band map talvez esteja errado (não está no MASTER.SCP mas um parecido está).

**Vozes em SSB.** Com o panadapter aberto, nos concursos que têm SSB, o programa reconhece pelo espectro onde alguém está a falar, sem escutar a voz, e coloca **SSB?** na band map nessa frequência. Se a ocupação chegar aos 1500 Hz, a frequência é atribuída à SSB: a marca passa a **SSB**, com a largura ao lado, e no espetro vê-se o troço ocupado. Um clique (ou Ctrl+↑/↓) leva o rádio até lá, sem escrever nada no campo. A marca não diz quem é. A menos de 500 Hz de uma estação já contactada em S&P e vista há menos de meia hora fica cinzenta, «forse IK2ABC» (talvez IK2ABC): Ctrl+↑/↓ salta-a, um clique vai lá na mesma, porque pode ser outra. O cinzento desliga-se no menu **Filtros**. Desaparece 20 segundos depois da última voz e volta se alguém falar de novo. Desliga-se em **Filtros › Assinalar as vozes vistas no panadapter (SSB?)**; os segundos alteram-se em **Definições › Rede… › Band map**. São precisos sinais cerca de 6–10 dB acima do ruído e um espectro com pelo menos 12 kHz de largura; a frequência está certa com uma margem de cerca de 100–200 Hz. Funciona também a partir do panadapter do módulo VHF.

**Skimmer RTTY.** Com as mesmas quatro fontes, nos concursos que têm RTTY, encontra os pares de tons separados por 170 Hz e descodifica até 8 estações ao mesmo tempo a 45,45 Bd. Os indicativos vão para a band map com as mesmas regras do skimmer CW e o comentário «RTTY». A frequência do spot é a do **mark**: com um clique o rádio vai para o sítio certo tanto em FSK como em AFSK em LSB. Liga-se e desliga-se em separado com a caixa **Skimmer RTTY**, na barra do panadapter ou nas definições.

**Espetro do rádio com Kenwood e Yaesu.** Com a fonte «Spettro della radio» (Espetro do rádio) o panadapter mostra o espetro do rádio também com estes modelos. O CAT continua a funcionar como antes.

- **Kenwood TS-890S e TS-990S em rede**: basta a ligação LAN. É a via mais rápida.
- **Kenwood TS-890S e TS-990S por USB**: são precisos a porta partilhada (ponte interna) e 115200 baud, no rádio e nas definições. O TS-890S envia cerca de uma linha por segundo: serve para observar a banda, não para o skimmer. No rádio o espetro tem de estar ligado; no TS-890S desligue EXPAND.
- **Yaesu FT-710**: o espetro sai pelo mesmo cabo USB, mas são precisas as bibliotecas **D2XX** e **LibFT4222** da FTDI. Descarregue-as do site da FTDI (não estão incluídas no YA-CONTEST) e escreva a pasta em **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: bibliotecas FTDI). No rádio ponha **SCU-LAN10** em ON (OPERATION SETTING › GENERAL), desligue-o, volte a ligá-lo e depois desligue e volte a ligar o cabo USB. Chegam cerca de 11 linhas por segundo.
- **Yaesu FTDX10 e FTDX101**: pelo cabo USB o espetro não sai. É preciso um adaptador na tomada ACC traseira, como o do projeto Yaesu_ACC_Spectrum de MM5AGM. Escolha a porta dele em **Yaesu: porta dell'adattatore** (Yaesu: porta do adaptador): é diferente da do CAT. Chegam 25 linhas por segundo; no FTDX101 vê-se o recetor Main.
- **Yaesu FTX-1 e FT-991**, **Kenwood TS-590**: não enviam o espetro para o PC. A caixa de rede SCU-LAN10 não é suportada.

> ⚠ Atenção: estas fontes foram testadas com rádios simulados e, para Yaesu, com gravações de rádios reais, ainda não com um rádio ligado. Verifique se um sinal de frequência conhecida cai no sítio certo.

**Skimmer CW dallo scopio (beta)** (Skimmer CW a partir do espetro do rádio, beta). Para os rádios que mostram o espetro mas não permitem ouvi-lo, como o IC-7300. Sem SDR, lê o CW a partir das linhas do espetro do rádio: Icom com o espetro por USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom em rede, IP-TRX-CTRL ou os rádios Kenwood e Yaesu indicados acima. Escolha a fonte «Spettro della radio» (Espetro do rádio): o skimmer liga-se sozinho quando o espetro tem mais de 3 kHz de largura, e desliga-se com a caixa **Skimmer CW dallo scopio (beta)**. Com os Icom por USB são precisos a porta partilhada (ponte interna), 115200 baud e, no rádio, **CI-V USB Port** em «Unlink from [REMOTE]». Com DeepCW a velocidade máxima legível é de cerca de uma palavra por minuto por cada linha por segundo (com 25 linhas, cerca de 25 palavras por minuto); com o descodificador clássico, o único no Windows 7, cerca de metade. Ao lado da caixa estão as linhas por segundo que chegam e a velocidade máxima.

**SDR na saída IF do rádio.** Alguns rádios têm uma saída IF para um SDR: o Elecraft K3 em 8215 kHz. Escolha como fonte SDRplay ou ExtIO, assinale **SDR sulla presa IF della radio** (SDR na saída IF do rádio) e escreva a frequência em **IF della radio (kHz)** (IF do rádio, kHz). O SDR fica parado na IF mesmo quando faz QSY: é o programa que calcula as frequências verdadeiras. Um clique no espectro desloca o rádio da diferença certa, e os spots dos skimmers têm a frequência verdadeira de emissão das estações.

- **Verso dello spettro sulla IF** (Sentido do espectro na IF): se uma estação acima da frequência do rádio aparecer abaixo, escolha o sentido oposto;
- **Tara qui** (Calibrar aqui): o rádio desloca um pouco a IF consoante o modo e o filtro. Sintonize bem uma estação forte (em SSB e RTTY uma portadora, em batimento zero) e prima **Tara qui** na barra do panadapter: o programa mede a diferença e guarda-a para esse modo. As correções também podem ser escritas à mão nas definições.

**IF de 12 kHz dos Icom (beta).** O IC-7300, o IC-7300MK2, o IC-705 e o IC-9700 podem enviar pelo cabo USB uma IF de 12 kHz em vez do áudio. Com a fonte «IF 12 kHz di una Icom sul cavo USB» (IF de 12 kHz de um Icom pelo cabo USB) veem-se e descodificam-se cerca de 10 kHz em torno da frequência do rádio. Esta saída vem depois do filtro, que em CW é estreito: por isso o rádio recebe em **AM** e volta a **CW** a cada mensagem, depois de novo a AM. Assim, a mensagem parte com um pequeno atraso. O CW ouve-se nos auscultadores do PC, não no rádio. Ao sair do CW ou ao fechar o panadapter, o rádio volta a ficar como estava.

**A IF liga-se e desliga-se com o modo.** Quando passa para CW, o programa lê no rádio se a saída USB já está em IF e só a muda se for preciso. Quando sai do CW, repõe-na em áudio (AF) e verifica se o rádio o fez. Ao voltar ao CW a IF liga-se sozinha. Se o programa fechou mal e o rádio ficou em AM, no arranque seguinte repõe-no em CW e avisa. Com **Icom IF 12 kHz: anche in RTTY (beta)** tudo isto vale também para RTTY.

**Quem o chama em split.** Em HF, em RUN e com o split ligado, a coluna **Elenco** do panadapter mostra quem o chama: indicativo, frequência e força. Primeiro os multiplicadores e os novos; os já trabalhados estão a cinzento, no fim. Com um clique a escuta vai para lá e o indicativo entra no campo; a emissão fica onde está. O skimmer tem de estar ligado.

**Áudio do rádio.** Mostra só os cerca de 3 kHz do filtro. É o recurso de reserva quando falta tudo o resto; aí trabalha o skimmer de áudio (capítulo 7).

**Se a fonte escolhida faltar ou parar**, o panadapter passa sozinho para a fonte de reserva. Quando a fonte regressa, o programa avisa e interrompe o panadapter: prima **Riapri con…** (Reabrir com…) na barra quando lhe der jeito.

> ⚠ Atenção: a saída IF e a IF de 12 kHz só foram testadas com sinais e rádios simulados. Na primeira vez, confirme que uma estação de frequência conhecida aparece no sítio certo.

Ao fechar a janela o SDR desliga-se, se não for necessário para o CW.

### IC-7610: I/Q pela porta USB 3 para panadapter e skimmer

O IC-7610 tem na traseira uma tomada **USB 3** que envia o I/Q do recetor: 1,92 milhões de amostras por segundo, ou seja cerca de **±960 kHz** à volta da frequência do rádio. O YA-CONTEST pode usá-la em vez de um SDRplay como fonte do **panadapter** e dos **skimmers CW e RTTY**: mesmo espectro, cascata, etiquetas dos spots, clique = QSY, botão direito = split, zoom. Em HF vê-se quase uma banda inteira; em VHF, com o rádio na FI de um transverter, a escala mostra as frequências verdadeiras (144 MHz, não 28 MHz) graças ao transverter do rádio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…**, Definições › Rádio, manipulador e áudio… › Transverter › Tabela por banda…). Os skimmers com o IC-7610 funcionam em cerca de ±200 kHz à volta da frequência do rádio (o I/Q deles é reduzido a 480 kS/s para não pesar no PC). O canal CW em diversity continua a ser só do SDRplay.

**O que é preciso.**

- O **driver D3XX da FTDI** (a tomada USB 3 do IC-7610 é um chip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). É o utilizador que o instala a partir do site da FTDI (página «D3XX drivers»): no Windows FTD3XX.dll, no Linux libftd3xx.so, no macOS libftd3xx.dylib. **Não está incluído no YA-CONTEST** e o programa só o carrega se existir; sem ele, o panadapter IC-7610 diz que falta e o resto do programa funciona como sempre. A Icom distribui o driver também no seu pacote I/Q para o HDSDR (a verificar com a versão instalada).
- Um **bom cabo USB 3** ligado **diretamente** ao PC, sem hub. Se o dispositivo desaparecer passado algum tempo, volte a ligar o cabo ou desligue e volte a ligar o rádio.
- O CAT do rádio ligado como sempre (USB 2, LAN ou COM): o centro do espectro é a frequência lida por CAT.
- Nenhum outro programa (HDSDR ou semelhantes) deve manter aberta a porta I/Q ao mesmo tempo.

**Definições** (**Impostazioni › Radio, keyer e audio… › Panadapter**):

- **Sorgente I/Q** (Fonte I/Q): escolha **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: biblioteca D3XX): vazio = procura a biblioteca nos caminhos padrão; caso contrário o ficheiro (p. ex. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) ou a pasta que a contém. Ao lado está escrito se a biblioteca foi encontrada;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: desvio do centro) e **IC-7610: spettro invertito** (IC-7610: espectro invertido): ver abaixo.

Ao abrir o panadapter, o YA-CONTEST abre a tomada USB 3, liga a saída I/Q do rádio (comando CI-V 1A 0B 01) e desliga-a sempre ao fechar (1A 0B 00), também quando se sai do programa. Se o rádio não estiver presente ou o cabo se soltar, o panadapter indica-o e volta a tentar sozinho a cada 3 segundos. Quando o rádio muda de frequência o centro do espectro segue-a e a cascata desliza para o lado em vez de recomeçar.

**A verificar no primeiro ensaio com o rádio.** Duas coisas não puderam ser testadas sem um IC-7610:

1. **Onde fica o centro.** O YA-CONTEST considera centro do I/Q a frequência do rádio lida por CAT (VFO MAIN). Sintonize um sinal conhecido (um beacon, uma portadora do calibrador, uma estação em CW em batimento zero) e veja se a linha laranja do rádio cai sobre o sinal. Se o sinal aparecer deslocado de uma quantidade fixa, escreva a diferença em **spostamento del centro (Hz)** (positiva se o centro do I/Q estiver acima da frequência do rádio). Verifique também se o I/Q segue o recetor MAIN ou o SUB e a frequência mostrada pelo rádio (por exemplo em CW ou com o RIT); se seguir o SUB, mantenha a frequência de trabalho no MAIN.
2. **Espectro invertido.** Suba a frequência do rádio alguns kHz: os sinais no espectro devem deslocar-se para a esquerda. Ou ponha o rádio alguns kHz abaixo de um sinal conhecido: deve aparecer à direita da linha laranja. Se for ao contrário, assinale **spettro invertito**.

**Linux: permissões no dispositivo USB.** Sem permissões o IC-7610 aparece mas não abre (o panadapter indica-o). Crie como administrador o ficheiro `/etc/udev/rules.d/60-ic7610.rules` com uma linha que dá acesso ao grupo do seu utilizador, não a todos (nada de `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Depois `sudo udevadm control --reload-rules && sudo udevadm trigger`, verifique que está no grupo (`groups`; se não estiver: `sudo usermod -aG plugdev $USER` e nova sessão) e volte a ligar o cabo. Em vez de `plugdev` pode usar um grupo próprio a que só o seu utilizador pertença.

> ℹ Nota: O protocolo da tomada USB 3 (comandos CI-V no tubo 0x02, respostas no 0x82, I/Q de 16 bits no 0x84) é o documentado por ic7610ftdi de Christoph Berg DF7CB (licença MIT). Com YA_FAKE_IC7610=1 no ambiente, o panadapter IC-7610 usa um rádio simulado, para testar a interface sem rádio.

### Transverter

Em **Impostazioni › Radio, keyer e audio… › Transverter** (Definições › Rádio, manipulador e áudio… › Transverter):

- **Tabella per banda…** (Tabela por banda…): diz em que bandas o rádio trabalha com o transverter, e com que oscilador (aqui em baixo). O rádio trabalha na frequência intermédia (ex. 28 MHz) e o transverter leva à banda (ex. 144 MHz com oscilador a 116 MHz). O programa mostra, regista e envia ao cluster a frequência real; quando muda de frequência (bandmap, campo do indicativo, macros) o rádio recebe a frequência intermédia certa.
- **SDR sulla IF della radio** (SDR na FI do rádio) (ligado por predefinição): o SDR ligado à frequência intermédia do transverter do rádio faz a mesma subtração, RF − oscilador: com 144,350 MHz e oscilador de 116 MHz o SDR vai para 28,350 MHz, não para 144,350.
- **Sull'SDR** (No SDR): um SDR que recebe atrás de um transverter próprio (tem prioridade sobre a caixa acima).
- **Oscillatore sopra** (Oscilador acima): para os transverters em que a frequência real é oscilador menos FI. Na tabela por banda é a caixa **sopra** (acima).

### Tabela por banda: transverter, amplificador e PTT

**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Definições › Rádio, manipulador e áudio… › Transverter › Tabela por banda…) tem uma linha para cada banda. Ao mudar de banda passa a valer sozinha a linha certa. Uma banda em que não mexa trabalha como sempre: rádio direto, amplificador e tempos do PTT gerais.

| Coluna | O que faz |
|---|---|
| Radio (Rádio) | direto, ou com o transverter |
| Oscillatore (MHz) (Oscilador (MHz)) | o oscilador do transverter dessa banda (p. ex. 116 para os 144 MHz a partir de 28 MHz) |
| sopra (acima) | o oscilador está acima: a frequência real é oscilador menos FI |
| ampli (amplif.) | desmarcada = nessa banda o amplificador não trabalha |
| W max (W máx.) | potência máxima do rádio: um lembrete quando chega à banda, a partir do programa ou do painel do rádio, e ao ligar. O programa não a regula |
| ritardo PTT (ms), coda PTT (ms) (atraso PTT (ms), cauda PTT (ms)) | vazios = os gerais |
| preampl. sul palo (pré-amplif. no mastro) | o PTT fica ativado pelo menos durante o **Ritardo minimo col preamplificatore** (Atraso mínimo com o pré-amplificador) antes do sinal |

O **Ritardo minimo col preamplificatore** (Atraso mínimo com o pré-amplificador) está em cima na mesma janela: 200 ms por predefinição, de 50 a 1000. Vale para CW, voz, RTTY e digitais. Se com esse oscilador o rádio tivesse de ir para uma frequência impossível, o programa di-lo, não transmite e não muda nada: frequência, modo e indicativo ficam os de antes. Vale também para spots, skeds e QSO «Da finire» (Por terminar).

**Duas bandas com a mesma frequência intermédia** (por exemplo 432 com oscilador 404 e 1296 com 1268, ambas a partir de 28 MHz): ao passar de uma para a outra o rádio fica parado, mas o amplificador e o dispositivo SO2R seguem a banda verdadeira. Se o amplificador tiver de ir para STBY, as antenas e os transverters comandados pelo dispositivo SO2R só mudam depois da confirmação. Se a confirmação não chegar, lê-se «L'amplificatore non conferma lo STBY: antenne e transverter (SO2R) restano sulla banda di prima. Non trasmettere» (O amplificador não confirma o STBY: as antenas e o transverter (SO2R) ficam na banda anterior. Não transmita).

### Balizas

Em **Impostazioni › Radio, keyer e audio…** (Definições › Rádio, manipulador e áudio…) a caixa **Beacon** (Baliza) (ligada por predefinição) bloqueia a transmissão nos segmentos das balizas: 144,400–144,500, 432,400–432,490 e 1296,800–1296,994 MHz (frequência real, também com o transverter). Pode-se ir lá ouvir para verificar a frequência; se se tentar transmitir (macros, CW, voz, TUNE) aparece um aviso e o rádio não entra em transmissão.

### PTT e atrasos

| PTT | Como |
|---|---|
| cat | comando CAT para o rádio |
| dtr / rts | linha da **Porta PTT**; vazia = a porta do CW se o CW estiver em DTR/RTS (p. ex. DTR = CW, RTS = PTT), ou então a porta do CAT |
| vox | nenhum comando do programa |

| Atraso | Predefinição | O que faz |
|---|---|---|
| Ritardo PTT → CW (Atraso PTT → CW) | 50 ms | espera entre o PTT e o primeiro sinal CW (rádio e relé do amplificador) |
| Ritardo PTT → RTTY (Atraso PTT → RTTY) | 150 ms | tom do mark (AFSK) ou PTT ativado no mark (FSK) antes do primeiro carácter |
| Ritardo PTT → voce (Atraso PTT → voz) | 100 ms | na janela das macros; conta-se a parte que o PTT ainda não esperou |
| Coda del PTT (Cauda do PTT) | 30 ms | o PTT continua ativado depois do fim da mensagem |

O atraso e a cauda podem mudar-se banda a banda na **Tabella per banda…** (Tabela por banda…); onde há o pré-amplificador no mastro, o atraso não desce abaixo do mínimo escolhido.

**PTT não solto.** A radiofrequência no cabo USB, ou o CAT que cai enquanto transmite, pode deixar o rádio em transmissão. Se o programa pedir para voltar à receção e não tiver confirmação, ao lado da frequência aparece a vermelho **«PTT non rilasciato: controlla la radio»** (PTT não solto: verifique o rádio) e o comando repete-se a cada segundo até o rádio responder; **Esc** tenta de novo de imediato. A indicação desaparece sozinha. Se acontecer muitas vezes, ponha ferrites nos cabos.

**Tempo máximo de transmissão** (por predefinição 120 segundos, capítulo 15): se uma mensagem ou o PTT comandado pelo programa ficar no ar mais tempo, a transmissão para, CQ automático incluído; um aviso chega 10 segundos antes. A contagem recomeça a cada mensagem e a cada carácter escrito em direto. No microfone e no manipulador do rádio não se mexe.

**Guardião.** Juntamente com o programa arranca um segundo processo YA-CONTEST, sem janela. Se o programa for abaixo ou for fechado à força enquanto transmite, o guardião repõe logo o rádio em receção; se o programa ficar bloqueado, fá-lo ao fim de 5 segundos. Em receção não faz nada, e fecha-se com o programa. Com uma porta série e o programa totalmente bloqueado, só pode agir depois de o fechar no Gestor de Tarefas. Com o IP-TRX-CTRL, é o servidor que trata disso.

> ⚠ Atenção: Estas proteções não foram testadas com rádios reais, e nada podem fazer se o rádio já não ouvir o PC: tenha à mão o interruptor do rádio ou do amplificador.

### TUNE

O botão **TUNE** transmite uma portadora durante os segundos de **TUNE (secondi)** (TUNE (segundos)) (predefinido 5, de 1 a 60). Prima de novo TUNE, ou Esc, para parar. Durante uma mensagem o TUNE não arranca; uma macro CW em DTR/RTS premida durante o TUNE sai no fim.

| Modo | O que transmite |
|---|---|
| CW, SSB | o rádio passa para CW com a manipulação em baixo; com o manipulador de áudio, um tom contínuo no tom do CW, o rádio fica em SSB |
| só CW via CAT | portadora fixa em RTTY, no mark, com o PTT |
| RTTY | em AFSK só o tom do mark; em FSK o PTT ativado com a linha em repouso no mark |

No fim da sintonia o rádio volta ao modo anterior.

### Amplificadores

Secção **Amplificatore** (Amplificador) da janela do rádio:

| Modelo | Ligação |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM série S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, ou rede |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, ou rede |
| FlexRadio PowerGenius XL | rede |

O estado aparece na barra inferior: OPER/STBY/TX, banda, potência, ROE, temperatura e uma eventual avaria (com ⚠, na cor de alarme). **Clique** no estado: OPER/STBY. **Ctrl+clique**: reposição dos alarmes. Com **Banda automatica** (Banda automática) o amplificador segue a banda do rádio, nunca durante a transmissão. Com um SPE Expert o **botão direito** abre o painel dele.

**Pannello SPE Expert** (Painel SPE Expert) (Impostazioni › Pannello SPE Expert… (Definições › Painel SPE Expert…)): OPER, STBY, TUNE, antena, entrada, potência L/M/H, luz do visor, desligar, e os instrumentos: potência, ROE da antena e antes do ATU, tensão, corrente, temperaturas. Em transmissão só valem STBY e luz; TUNE só em STBY. Se o amplificador não mostrar o efeito de uma tecla, o programa di-lo e não a repete: veja o visor. Com o Taurus 1.0K só há OPER/STBY, luz e instrumentos. Retira-se com **Pannello SPE Expert** (Painel SPE Expert) na secção Amplificatore (Amplificador).

**Accendi…** (Ligar…) liga o Expert a partir do PC só com o cabo USB, depois de uma confirmação. Não pela rede, não com a RS-232, não com o Expert 1K-FA nem com o Taurus 1.0K.

> ⚠ Atenção: Ligar a partir do PC nunca foi testado num amplificador real.

> ⚠ Atenção: Os protocolos dos amplificadores foram testados com simuladores construídos a partir dos documentos oficiais, não num amplificador real. Pormenores em `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bandas do amplificador

O amplificador trabalha só nas bandas **admitidas**: as que o modelo cobre, menos as que exclui em **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Definições › Rádio, manipulador e áudio… › Amplificador › Bandas excluídas para o amplificador) (por exemplo os 6 m sem antena, ou os 60 m se não quiser o amplificador aí: no Italab os 60 m passam pelo filtro dos 40 e a escolha é sua). Também uma banda sem o visto em **ampli** (amplif.) na **Tabella per banda…** (Tabela por banda…) fica excluída.

| Modelo | Bandas cobertas |
|---|---|
| ACOM série S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, incluindo 60 m |
| ACOM 2000A | 160–10 m, sem 60 nem 6 m |
| PowerGenius XL | 160–6 m, sem 60 m |

Quando o rádio vai para uma banda não admitida, conforme **Fuori dalle bande ammesse** (Fora das bandas admitidas):

- **STBY automatico** (STBY automático) (predefinido): o amplificador passa a STBY e transmite-se sem ele; nenhum comando de banda para essa banda. Antes de cada transmissão do programa (CW, RTTY, voz, teclado CW) o programa espera que o amplificador confirme o STBY: se não o confirmar dentro de um segundo, não transmite. Também numa banda admitida espera até um segundo que o amplificador confirme a banda: se não a confirmar, põe-no em STBY e transmite só com o rádio.
- **Blocca la trasmissione del programma** (Bloquear a transmissão do programa): nenhum PTT até voltar a uma banda admitida.
- **Solo avviso** (Só aviso).

Com **Rimetti OPER** (Repor OPER) o amplificador volta sozinho a OPER ao regressar a uma banda admitida, mas só se o STBY tiver sido posto pelo programa, sem alarmes e depois de o amplificador ter confirmado a banda certa. Nunca comandos de banda, STBY ou OPER durante a transmissão. Uma mudança de banda ou um STBY pedidos durante a transmissão saem assim que se volta à receção.

As bandas do concurso **nunca bloqueiam** o amplificador: fora do concurso trabalha-se também para diplomas, incluindo WARC e 60 m. Com **Avvisa quando la banda non è del contest aperto** (Avisar quando a banda não é do concurso aberto) aparece só um aviso.

> ⚠ Atenção: O programa controla só as transmissões que passam por ele. PTT de pedal, VOX ou manipulador ligado ao rádio, e os amplificadores que seguem o rádio sozinhos (CAT, BCD, Flex), escapam ao controlo: o programa só pode pôr o amplificador em STBY. Depois de uma mudança de banda espere até ler STBY antes de premir o PTT. Para um bloqueio seguro é preciso hardware (por exemplo a linha INHIBIT do KPA500 e do KPA1500).

#### ACOM 2000A: aquecimento, alta tensão e «non risponde» (não responde)

Ao ligar, as válvulas do 2000A aquecem durante **2 minutos e meio** (manual ACOM, par. 4.1; menos se voltares a ligá-lo até um minuto depois de desligar). Durante este tempo o amplificador fica em STBY e só se transmite com o rádio.

- Na barra inferior aparece **RISCALDAMENTO 2:13** (aquecimento) com a contagem decrescente. A contagem parte da mensagem «accensione eseguita» (ligação efetuada) do amplificador, ou do impulso de ligação enviado pelo programa.
- **OPER fica bloqueado** até o amplificador confirmar a alta tensão: mensagem «HV ON», passagem a OPERATE, ou medição da alta tensão acima de 1000 V. Se a contagem chegar a zero sem confirmação, a barra mostra **RISCALDAMENTO: attesa alta tensione** (aquecimento: à espera da alta tensão) e OPER fica bloqueado. O clique em OPER mostra o motivo.
- Se o programa se ligar a um 2000A já ligado, a alta tensão chega em poucos segundos pelas medições (par «pl» nas medições predefinidas). Enquanto não chegar, a barra mostra **HV non confermata** (HV não confirmada).
- Depois de desligar (comando ou botão do comando remoto) aparece **RAFFREDDAMENTO** (arrefecimento) com os minutos passados: os ventiladores rodam até o amplificador se desligar sozinho.

**Amplificatore non risponde: è acceso?** (O amplificador não responde: está ligado?) Se o amplificador (ACOM S ou 2000A) não enviar nada durante 5 segundos, aparece este aviso. Se o programa souber ligá-lo (linhas DTR/RTS, por predefinição as duas), o aviso tem o botão **Accendi** (Ligar): envia o impulso nas linhas DTR/RTS da porta (3 segundos para o 2000A, 1 para os S). O protocolo do 2000A não tem comando de ligação: é preciso o cabo que leva DTR/RTS à entrada de ligação. Enquanto o amplificador estiver calado, também o **clique no estado** do amplificador o liga em vez de fazer OPER/STBY. Depois de um desligar comandado o aviso não aparece, mas o clique para ligar mantém-se.

**Mensagens de erro do 2000A.** O amplificador envia os erros como número (Exx) e parâmetro. Nem o protocolo nem o manual oficial dizem a que texto corresponde cada número, por isso a barra mostra «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Erro Exx, parâmetro yy: a mensagem está no visor do comando remoto ACOM). O texto verdadeiro está no visor. Abaixo, as mensagens da tabela 8-1 do manual ACOM 2000A (julho de 2020), traduzidas, com o remédio aconselhado. Os avisos V1–V4 (retira a excitação, excitação demasiado alta, dados do utilizador perdidos, aviso de bateria) já têm o seu nome.

| Mensagem no visor | Em português | O que fazer |
|---|---|---|
| ADC - OVERFLOW | conversor A/D fora de escala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | avaria da unidade de controlo de antena | verifica o cabo entre a tomada INTERFACE e a unidade de antena |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relé de antena fechado (ou aberto) quando não devia | CTR |
| ARC FAULT | descarga (arco) | tenta de novo; verifica cabo, comutador, antena e terra (contactos soltos, isolamento) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | proteção automática: excitação retirada | a excitação não foi retirada em 10 s após «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | avaria do comutador de banda | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | avaria ou tensão de polarização demasiado baixa | SP5; CTR |
| CAT CONNECTION FAULT | avaria da ligação CAT | verifica o cabo CAT e as definições CAT do amplificador e do rádio |
| COVER INTERLOCK OPEN | interruptor de segurança da tampa aberto | verifica a tampa; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF presente no momento errado | potência induzida por um transmissor próximo? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frequência de excitação fora de gama | verifica a frequência do rádio; SP5 |
| DRIVE POWER TOO HIGH | excitação demasiado alta | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | corrente de grelha écran / anódica excessiva | RPA |
| FREQUENCY VIOLATION | frequência não permitida | é precisa a habilitação do revendedor para essa banda (licença) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | ar de saída da válvula dianteira / traseira demasiado quente | entradas de ar (atrás) e saída (por cima das válvulas) desimpedidas; RPA |
| G1: EXCESSIVE GRID CURRENT | corrente de grelha de controlo excessiva | RPA |
| G2: CURRENT TOO HIGH | corrente de grelha écran demasiado alta | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | avaria do circuito da grelha écran | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tensão de grelha écran demasiado alta / baixa | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | corrente / tensão dos filamentos fora dos limites | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamentos ligados antes do início do tempo de espera | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | alta tensão demasiado alta / baixa | RETE |
| HV TOO LOW AT POWER ON | alta tensão demasiado baixa ao ligar | verifica a ligação do transformador (manual ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | corrente de grelha écran / de controlo / anódica presente quando devia ser zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relé de entrada fechado quando devia estar aberto | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | avaria do condensador LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | dados memorizados perdidos: verifica a bateria | manual ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | bateria fraca, dados em risco | manual ACOM, par. 8.2 |
| LOW AIRFLOW | fluxo de ar insuficiente | entradas de ar desimpedidas; RPA |
| LOW GAIN | ganho baixo | RPA; verifica o cabo entre a saída do rádio e a entrada do amplificador |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflito do microprocessador / avaria do QSK | SP5 (para o QSK também CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tensão dos motores demasiado alta / baixa | RETE (demasiado baixa: verifica também o transformador) |
| REFLECTED POWER TOO HIGH | refletida demasiado alta | verifica cabo, comutador, antena e terra; ajusta a antena para a ROE mínima ou usa um acoplador; experimenta outra antena; RF induzida por um transmissor próximo? |
| REMOVE AND REDUCE DRIVE POWER | retira e reduz a excitação | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF no ânodo / na grelha quando devia ser zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tensão de écran presente antes do fim da espera | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentação interna fora dos limites | RETE |

Abreviaturas: **SP5** = desliga o amplificador durante 5 minutos e tenta de novo; **RPA** = reduz a excitação do rádio e faz o AUTO TUNE; **RETE** = verifica a tensão da rede e se corresponde ao seletor de tensão; **CTR** = verifica o cabo de comando do rádio para a entrada KEY-IN.


### Rotores

De um a quatro rotores, em **Definições › Rotores de antena…**. O rotor configurado nas versões anteriores passa automaticamente a ser o rotor 1. Sem rotores a janela principal fica como estava.

| Tipo | Ligação |
|---|---|
| YA-ROT neste PC | comandos UDP na porta 12000 e posição de retorno na 12001 (no YA-ROT tem de estar ativa a escuta «PstRotator») |
| YA-ROT servidor em rede | protocolo rotctld: porta 4533 para o primeiro rotor, 4534 para o segundo… |
| Estação remota (IP-TRX-CTRL) | rotor 1–4 do servidor, ou todos em conjunto, na mesma ligação do rádio (servidor 0.6.5 ou posterior) |
| Hamlib | modelo Hamlib do rotor e porta |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | porta série |
| PstRotator | comandos UDP (predefinido 127.0.0.1:12000) |
| Formato N1MM | UDP, porta 12040 |

**Para cada rotor**: nome, cor (ponteiro e lóbulo no mapa), **bandas servidas** (nenhuma assinalada = todas), largura do lóbulo, antena bidirecional, correção da leitura, **desvio** para quando rodam em conjunto (180 = antena montada ao contrário), elevação (se o rotor a tiver). A **rampa** faz o rotor arrancar e parar suavemente: 50% da velocidade, depois 75%, depois 100%, e o contrário antes de chegar, com os segundos de cada troço à escolha. Funciona com o Yaesu GS-232B e com o rotctld (YA-ROT server): os outros controladores não têm um comando de velocidade. O lóbulo serve para o mapa, para o aviso «fora do feixe» e para a rotação automática; de 50 MHz para cima, com o módulo VHF aberto, vale a largura por banda escrita no módulo.

**Painel.** Uma linha por baixo da faixa do rádio: à esquerda o rotor comandado (**Todos** = os da banda em uso; ao mudar de banda volta-se a Todos e nenhuma antena se move), os graus para escrever à mão (com a elevação: `120/35`), **±°** (passos de 1, 2, 5 e 10 graus nos dois sentidos: os cliques seguidos somam-se), **→ DX**, **LP** (caminho longo), **⟲** e **⟳** (rotação livre) e **STOP**; depois uma caixa por rotor com a rosa dos ventos, a posição, o destino e, se houver mais do que um, os seus próprios **→ DX** e **STOP**. Se nenhum rotor servir a banda em uso, o painel di-lo. Desliga-se no separador **Opções**. Com a **rotação livre** a antena roda nesse sentido até premir STOP, ou até ao fim de curso ou à margem de um setor proibido; é preciso um rotor que indique a sua posição. A partir de 50 MHz, ao lado de STOP, surge o aviso quando a estação escrita está fora do feixe, ou a direção sugerida pelo módulo VHF: **Rodar** leva a antena para lá. Com **Vento forte** ligado nas opções (por predefinição está desligado) o programa lê o vento do Open-Meteo a cada quarto de hora e, acima do limiar, propõe pôr a antena alinhada com o vento; não a move sozinho. Se a ronda de escuta do módulo VHF parar porque rodou a antena de outra forma, aparece **Ronda em pausa** com **Retomar** e **Voltar a …°**: a antena só se move com o clique.

| Tecla | O que faz |
|---|---|
| Alt+L / Alt+Shift+L | roda os rotores da banda para a estação no campo do indicativo / caminho longo |
| Ctrl+Shift+B | **para todos os rotores** |

Depois de um **STOP** o programa diz «fermo» (parado) só quando vê a antena parada. Se o STOP não chegar, repete-o durante dois minutos e diz-lho; se a antena ainda estiver a rodar depois de três STOP, corte a corrente ao controlador. O EasyComm I não tem o comando de STOP.

**Setores proibidos.** Escrevem-se um por linha, em graus e no sentido horário, com um nome se quiser: `120-150 tetto del vicino`. Um segundo intervalo na mesma linha, ou um nome que contenha dois números unidos por hífen (`casa 12-14`), é recusado. A forma anterior, sem nomes e com ponto e vírgula (`300-20; 90-110`), continua a servir. Veem-se a vermelho nas rosas dos ventos e no mapa (retiram-se no separador **Opções**), e a ronda de escuta salta as etapas que caem dentro deles. O rotor não vai para lá e, se for comandado diretamente, escolhe um caminho que não os atravessa; se não houver, não se move e o programa diz que setor o impede. Com YA-ROT, PstRotator, o formato N1MM e o servidor remoto só se verifica o destino, porque são eles que decidem o caminho.

**Segurança.** Se o rotor for comandado mas a posição não mudar durante 10 segundos, ou se rodar há mais de 120 segundos, o programa para-o e avisa (**Rotor bloqueado** e **Rotação mais longa**, 0 = controlo desligado). É preciso um rotor que indique a sua posição.

Depois de uma paragem de segurança, a rotação automática, a Lua e a ronda de escuta já não movem esse rotor enquanto não o rodar você à mão uma primeira vez; o STOP não basta. O programa lembra-o: «Rotore …: fermato per sicurezza. Prova prima a girarlo a mano» (Rotor …: parado por segurança. Experimente primeiro rodá-lo à mão).

Se o rotor não arrancar de todo, o comando pode ter-se perdido: o programa repete-o duas vezes, com um aviso, antes de o parar. O tempo total antes da paragem mantém-se.

> ⚠ Importante: O STOP e os controlos do programa não substituem os batentes do rotor.

**Rotação automática** (separador **Opções**): escolhe-se separadamente para HF, para 50 e 70 MHz e a partir de 144 MHz, entre **nunca**, **só se estiver fora do feixe** e **sempre**. Em HF, por omissão, é **nunca**, e quem a tinha ligado volta a encontrá-la a partir de 50 MHz. Quando o locator da estação no campo do indicativo é conhecido (escrito, da call history ou do chat KST), após 1,2 segundos sem escrever o rotor roda para ela; não se move para diferenças abaixo de 3°. Enquanto chama CQ (RUN) nunca roda sozinha, em nenhuma banda: aparece «fora do feixe» com **Rodar** (em HF só se para essa banda a rotação automática estiver ligada). Enquanto transmite, mesmo com o PTT premido à mão, não arranca. Depois de um STOP ou de um comando à mão (graus, **→ DX**, rotação livre) a antena não volta a arrancar sozinha para essa estação, nem que lhe corrija o indicativo: o painel escreve «… è a 45°: fuori dal fascio» (… está a 45°: fora do feixe) com **Rodar**, e a rotação automática recomeça com a estação seguinte. Também não arranca para uma estação retomada dos QSO «Da finire» (Por terminar). De 50 MHz para cima, sem locator, a direção continua desconhecida. Nos concursos via Lua nunca roda sozinho: aí há **Lua**, no painel dos rotores. Com um clique a antena segue a Lua, em azimute e, se o rotor a tiver, em elevação, deslocando-se a cada 2° (o passo e a elevação mínima estão nas opções); se a Lua estiver baixa, espera que suba. STOP, ou qualquer outro comando ao rotor, desliga o seguimento. O botão aparece nos concursos com EME ou MOON no nome, como o ARRL EME.

**Curso e overlap.** O curso predefinido vai de 0 a 360°. Alguns rotores rodam além da volta completa, até 450° (p. ex. Yaesu G-450/G-800/G-1000 com o GS-232, muitos SPID): com o **Fim do curso** acima de 360 o programa escolhe o **caminho mais curto** a partir da posição atual. Se a antena está a 400° (isto é, 40° no overlap) e pede 30°, o rotor vai para 390° em vez de voltar atrás 370°; de 350° para 10° passa pelo norte e para em 370°. Vale para GS-232, SPID, EasyComm e Hamlib (verifique que o modelo aceita mais de 359°). **Passagem pelo Norte (batente a Sul)** é para os rotores que atravessam o norte; o overlap deles fica a Sul e escreve-se em **Overlap a Sul** (SPID, EasyComm e Hamlib; o GS-232 não). A verificação guiada pede fim de curso, overlap e setores para cada rotor, e tem **Teste: rodar 10°**, que só arranca com o clique. YA-ROT, PstRotator e o servidor remoto gerem o curso sozinhos.

### SO2R: dispositivo OTRSP

O YA-CONTEST comanda os comutadores SO2R com o protocolo **OTRSP** (Open Two Radio Switching Protocol de K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI e semelhantes. Configura-se em **Impostazioni › Radio, keyer e audio › SO2R** (Definições › Rádio, keyer e áudio › SO2R).

| Caixa | Predefinição | O que faz |
|---|---|---|
| Dispositivo | nenhum | OTRSP |
| Porta COM del dispositivo (Porta COM do dispositivo) | | porta série (também virtual) do comutador |
| Velocità (Velocidade) | 9600 | 9600 8N1 segundo o protocolo |
| Cuffie (Auscultadores) | só o rádio com o foco | mono (RX1/RX2), estéreo com o rádio 1 à esquerda (RX1S/RX2S), estéreo invertido (RX1R/RX2R) |
| Banda al dispositivo (Banda para o dispositivo) | desligada | a cada mudança de banda envia BAND1 e AUX1 com o código BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), para as saídas auxiliares usadas como descodificador de banda |

O que faz o programa:

- Ao arrancar pede nome e firmware (**?NAME**, **?FW**) e mostra-os na barra; alguns dispositivos não respondem, e os comandos partem na mesma. Depois envia **TX1** e a escolha dos auscultadores para o rádio com o foco.
- **Antes de cada transmissão** do programa (CW, RTTY, voz, TUNE) leva o foco de transmissão para o rádio que transmite (TX1/TX2) e espera 20 ms pelos relés. **Nunca durante a transmissão**: o comando é recusado.
- Os auscultadores seguem o rádio com o foco, no modo escolhido. Se o dispositivo não souber fazer estéreo, ou o invertido, usa o que souber fazer (regra do protocolo).
- Se o dispositivo pedir para interromper a transmissão (evento **$AB**, por exemplo porque mudaste de rádio no seu painel durante o PTT), o programa interrompe-a.
- PTT e CW podem passar pelas linhas RTS (PTT) e DTR (CW) da mesma porta: escolhe essa porta para o PTT (rts) e para o CW (dtr) no separador **Trasmissione** (Transmissão).

**Prova manuale** (Teste manual): o botão **Prova manuale…** (Teste manual…) abre um painel com TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, a saída AUX1 e as consultas «?» (ping), ?NAME, ?FW, ?TX e ?RX. Por baixo está o registo do que passa na porta. Usa o dispositivo já ligado, ou abre a porta escolhida na janela.

> ⚠ Atenção: Hoje o YA-CONTEST comanda **um só rádio**: o foco está sempre no rádio 1, e o rádio 2 só se testa pelo painel manual. Para o SO2R completo faltam o segundo rádio (CAT), a segunda linha de entrada, as teclas para trocar o foco e o estéreo (como o Ctrl+Alt do DXLog) e o CQ alternado entre os dois rádios. O protocolo foi testado com um dispositivo simulado, não com um comutador real.

## 11. Cluster e spots

Em **Impostazioni › Rete…** (Definições › Rede…), secção **Cluster / RBN / skimmer**, escolha um nó da lista: 58 nós públicos com skimmer CW/RTTY (ficheiro `data/clusters.csv`), primeiro os servidores RBN, depois os nós italianos, os europeus e o resto do mundo. Ao lado do nome está o tipo de skimmer. Ou então escolha um dos seus dois **indirizzi tuoi** (endereços próprios) (host:porta). Com **Connetti all'avvio** (Ligar no arranque) o programa liga-se com o seu indicativo; por predefinição está desligado. Se o cluster não enviar nada durante 15 minutos, o programa volta a ligar-se sozinho e di-lo na barra inferior.

| Atividade | Nó recomendado |
|---|---|
| Concursos CW | um nó próximo com skimmer CW |
| Concursos RTTY | `telnet.reversebeacon.net:7000`, ou um cluster com RTTY ativado (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Em concurso o fluxo RBN é de centenas de spots por minuto: é melhor um nó próximo com filtros do lado do servidor. Os comandos dos filtros estão em `docs/CLUSTER.md`.

### O bandmap

O painel **Bandmap e cluster** mostra os spots da banda atual na sua frequência, sem limite de número (um spot só desaparece quando expira, por predefinição após 30 minutos), numa régua vertical como no QARTest:

- **régua à esquerda** com as frequências; **clique na régua**: o rádio vai para essa frequência (a dica sob o rato indica para onde);
- **linha laranja**: a frequência do rádio; o bandmap segue-a;
- **marca «CQ»** com uma linha tracejada (só HF): onde estava a chamar; um clique volta lá em RUN, como Ctrl+Q;
- **marca ténue «non chiamata»** (não chamada): uma estação escrita em S&P e deixada antes de a chamar (capítulo 5). Não vai para o cluster;
- **roda do rato**: percorre a banda; **Ctrl + roda** ou os botões **+ / −** no título: zoom (a escolha mantém-se);
- as etiquetas próximas não se sobrepõem: descem uma linha, com um traço que aponta para a frequência real;
- em todas as disposições automáticas o bandmap é a primeira coluna à esquerda;
- **Ctrl+A**: faz aparecer ou desaparecer o bandmap (na disposição grande a coluna fecha-se e o log alarga-se);
- em **Impostazioni › Rete…** (Definições › Rede…), secção **Band map**: a **ordem** (frequências crescentes ou decrescentes de cima para baixo) e os **espaços livres**: se a caixa estiver ativa, as zonas da banda afastadas de qualquer spot pelo menos 500 Hz (CW, RTTY, digitais) ou 3,5 kHz (SSB, AM, FM) são coloridas com a cor escolhida (por predefinição verde transparente, #3338B000); os dois valores alteram-se aí. São calculados apenas a partir dos spots recebidos: um espaço sem spots não está forçosamente livre no ar. Em VHF e UHF ficam de fora os segmentos dos beacons, o que está para além da banda (146 MHz nos 2 m) e, em fonia, a parte baixa de CW e EME (abaixo de 144,150). De 50 MHz para cima, em fonia, a distância depende da força vista no espetro: 3 kHz das vozes fracas, até 10 kHz das fortíssimas. Se o CQ automático arrancar perto da frequência de chamada (p. ex. 144,300) aparece um aviso, mas o CQ sai na mesma. Na mesma secção escolhe **quanto tempo ficam os spots**, de 5 a 240 minutos: uma duração para os escritos por pessoas (cluster e chat) e uma para os automáticos (RBN e skimmer), por predefinição 30 e 30. A mesma duração vale para o panadapter. Se com o RBN a band map estiver demasiado cheia, baixe a segunda;

- cores como no N1MM: a verde quem vale pelo menos dois multiplicadores diferentes, a vermelho quem vale um, a azul-claro os novos, a cinzento riscados os duplicados; a cinzento esbatido (não riscadas) as estações que o regulamento não lhe deixa contactar (ARRL DX a partir de Itália: quem não é W/VE). Continuam visíveis, contam como frequências ocupadas nos espaços livres para o CQ e Ctrl+Cima/Baixo salta-as; o estado é recalculado sobre o log a cada alteração, por banda e por modo; Os multiplicadores ficam em destaque: indicativo sobre fundo verde ou vermelho sólido.
- **o comentário do spot conta**: o programa lê nele os valores da troca que servem ao concurso aberto e usa-os para dizer se o spot é um multiplicador. Reconhece as referências IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), os locators («JN61FW»; com dois locators na forma «IO91<ES>JN70» vale o segundo, o da estação anunciada), as zonas CQ («Z14», «zone 14», «CQZ 14») e ITU («ITU 28»), os códigos das listas do concurso (províncias, estados dos EUA, províncias VE, secções…) quando no comentário há só um ou há a palavra-chave («PROV NA», «STATE IN», «DOK P03»). As palavras comuns que se parecem com códigos (IN, OR, ME, NA, TO…) só valem depois da palavra-chave. O que um spot disse fica conhecido para a estação mesmo quando chega um spot posterior sem comentário (p. ex. do RBN); se o comentário não disser nada valem o log, a call history, o país (IOTA) e os locators conhecidos;
- nos concursos IOTA ao lado do indicativo está a referência lida; se o multiplicador já foi trabalhado no modo do spot mas falta no outro modo na mesma banda aparece **→SSB** (ou **→CW**), e à chegada do spot uma breve mensagem em baixo («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Vale para todos os concursos cujos multiplicadores contam por modo;
- os spots de bandas fora do concurso não entram; os spots de modos fora do concurso não são mostrados (o modo é o declarado pelo spot, ou então deduz-se da frequência);
- **uma só entrada**: de uma estação fica só o último spot por banda e modo; se dois spots estiverem a menos de 1 kHz, vale a frequência mais precisa. Os spots incertos («forse …» (talvez …)) não têm o fundo cheio dos multiplicadores;
- **clique** num spot: QSY, indicativo no campo e passagem a S&P, como no N1MM. O rádio assume também o **modo do spot**, se o spot o disser, se o concurso tiver um só modo, ou se a frequência estiver num troço claro da banda (20 m: CW até 14070, SSB a partir de 14112; 144, 432 e 1296 MHz: CW abaixo de ,150, SSB daí para cima), e só se o concurso o prevê; nos troços incertos o modo não muda;
- **split e RIT** desligam-se ao ir para um spot, ao escrever uma frequência ou ao mudar de banda; ao rodar o VFO mantêm-se. Se o comentário disser onde a estação escuta («UP 2», «DN 1», «QSX 14205»), o spot mostra-o, e **um segundo clique no mesmo spot liga o split** nessa frequência. «UP» sem número vale 1 kHz em CW e digitais, 5 kHz em fonia;
- **Ctrl+↑ / Ctrl+↓**: spot anterior ou seguinte na banda, saltando os duplicados, os spots «forse …» (talvez …) e os escondidos pelos filtros;
- **botão direito** num spot: retirá-lo, ou **… è di…** (… é de…) para dar à estação o país certo (capítulo 5);
- **durante a transmissão** (mensagem CW, RTTY ou de voz, teclado CW, PTT fechado, ou o rádio a dizer que está em TX, mesmo com o PTT do microfone ou o pedal) o clique nos spots e na régua, Ctrl+↑/↓, o clique nas etiquetas e no espetro do panadapter e os QSY pedidos pelo módulo VHF **não mudam o rádio**: aparece só o aviso «In trasmissione: QSY bloccato» (em transmissão: QSY bloqueado). Assim um clique distraído não muda a frequência (nem a banda do amplificador ou do band decoder) enquanto sai RF. Param também a ronda de escuta e a rotação automática. Se o rádio aparecer sempre em transmissão, desligue **Trasmissione letta dalla radio** (Transmissão lida do rádio) (capítulo 15).

**Filtros.** O botão **Filtri** (Filtros) no título da band map abre um menu; as escolhas mantêm-se de um arranque para o outro e valem também para as etiquetas do panadapter (e do panadapter do módulo VHF) e para Ctrl+↑/↓:

- **Mostrar as estações contactadas na respetiva frequência**: as estações contactadas em S&P ficam na band map onde as trabalhou, durante o tempo escolhido em **Manter as contactadas durante** (predefinição 1 hora). Se um spot do cluster as indicar noutro sítio, mudam de imediato. Os QSO feitos em Run não são marcados: aí a frequência é sua;
- **Assinalar as vozes vistas no panadapter (SSB?)**: ver o panadapter;
- **Voci dove c'è un collegato: in grigio («forse…») e saltate con Ctrl+Su/Giù** (Vozes onde há uma estação já contactada: a cinzento («talvez…») e saltadas com Ctrl+Cima/Baixo): ligado por predefinição;
- **Rejeitar os spots FT8 e FT4**: ligado por predefinição, retira os spots que os skimmers FT8 de alguns clusters enviam às dezenas na mesma frequência. Reconhecem-se pelo modo, pelo comentário ou pela frequência. Não se aplica se estiver a trabalhar em FT8 ou FT4 ou num concurso só digital;
- **Nascondi i doppi** (Esconder os duplicados);
- **Nascondi i già collegati (banda e modo)** (Esconder os já contactados, banda e modo): também as estações que o regulamento deixaria contactar de novo;
- **Solo moltiplicatori** (Só multiplicadores);
- **Nascondi oltre 800 km (dai 50 MHz in su)** (Esconder além de 800 km (a partir de 50 MHz)): desligado por predefinição; os km alteram-se em **Impostazioni › Rete…** (Definições › Rede…). Quem não tem um locator conhecido fica, e também quem lhe escreveu no chat ou tem um sked consigo;
- **Un posto solo per stazione, banda e modo; salta gli spot «forse…»** (Uma só entrada por estação, banda e modo; salta os spots «talvez…»): ligado por predefinição;
- **Andando su uno spot metti la radio nel suo modo (CW, SSB, RTTY)** (Ao ir para um spot, pôr o rádio no modo dele (CW, SSB, RTTY)): ligado por predefinição;
- **Cambiando stazione spegni split e RIT, e proponi lo split degli spot «UP»** (Ao mudar de estação, desligar o split e o RIT, e propor o split dos spots «UP»): ligado por predefinição;
- **Skimmer: anche chi è in QSO** (Skimmer: também quem está em QSO): se deve mostrar também as estações que o skimmer deste PC ouve responder a outra, sem chamar CQ. Escolhe-se à parte **em HF** (desligado por predefinição) e **a partir de 50 MHz** (ligado por predefinição);
- **Punti minimi** (Pontos mínimos): só os spots que valeriam pelo menos esses pontos (as estações não contactáveis desaparecem);
- as **fontes**: spots do cluster, RBN e skimmer do cluster, skimmer deste PC, chat ON4KST (só panadapter);
- **Mostra tutto** (Mostrar tudo) retira os filtros.
- **Avisar quando me fazem spot**: um aviso quando o seu indicativo aparece no cluster enquanto chama CQ, em particular se a frequência ou o indicativo estiverem errados. De origem está ligado. Se o regulamento da sua categoria proibir o cluster, não o use.

Com um filtro ligado o botão fica a negrito e diz quantos spots esconde, ex. «Filtri (12)». As estações cinzentas não contactáveis ficam visíveis até um filtro as retirar. Os spots escondidos **contam na mesma** como frequências ocupadas nos espaços livres para o CQ: um duplicado escondido não faz aparecer um espaço livre onde no ar há alguém.

Sem cluster o painel diz «Cluster non collegato: Impostazioni › Rete.» (Cluster não ligado: Definições › Rede.).

**Enviar um spot.** A macro `{SPOT}` (por predefinição CW F10) envia `DX frequenza nominativo` para o indicativo no campo. **Alt+F3** faz o mesmo; com o campo vazio envia o último QSO feito aqui, com a frequência **dele**, se tiver menos de 10 minutos. **Ctrl+Alt+F3** assinala-o a si próprio: nos concursos em que o programa sabe que é proibido, pede primeiro confirmação (**Manda lo stesso** (Enviar mesmo assim) ou **Annulla (Esc)** (Cancelar (Esc))); nos outros verifique você o regulamento.

### Aberturas de banda (pelos spots)

**Ver › Aberturas de banda (pelos spots)…** mostra, para cada banda HF deste posto e continente, quantas estações diferentes foram ouvidas a partir do seu continente nos últimos 10 minutos e a evolução das últimas 3 horas. Com pelo menos 5 estações a banda fica em destaque: está aberta. Um clique na banda leva o rádio até lá. É preciso o cluster ligado, de preferência com o RBN.

### Onde me ouvem (RBN)

**Ver › Onde me ouvem (RBN)…** mostra que skimmers ouvem o seu CQ: para cada banda deste posto e continente quantos são nos últimos 15 minutos, a intensidade mediana e a evolução das últimas 3 horas. Por baixo está a lista dos skimmers, do mais forte para o mais fraco. Serve para escolher banda e antena, ou para ver se vale a pena mudar de frequência. Os skimmers só ouvem CW e RTTY, e é necessário um nó do cluster que envie os spots RBN.

## 12. Multioperador

Várias cópias do YA-CONTEST em rede partilham o log, com interlock de transmissão. Configura-se em **Impostazioni › Rete…** (Definições › Rede…), secção **Multi-operatore (più PC in rete)** (Multioperador (vários PC em rede)).

1. Todos os postos abrem o mesmo concurso.
2. Num posto: **Collega più postazioni** (Ligar vários postos) ligado, **Questa postazione** (Este posto) = principale (principal).
3. Nos outros: secondaria (secundário), com o **Indirizzo della principale** (Endereço do principal) (p. ex. 192.168.1.10).
4. **Nome della postazione** (Nome do posto) diferente em cada um (p. ex. RUN1, MULT; vazio = nome do PC). Se dois PC tiverem o mesmo nome, o segundo é recusado com uma mensagem que diz para o mudar.
5. A mesma **Porta TCP** (predefinida 12070). A **Parola segreta** (Palavra secreta) é criada sozinha pelo principal: nos outros não se escreve.
6. **Trasmettitore** (Transmissor): 1 (run) ou 2 (mult / TX2).

**Fazer entrar um PC.** Da primeira vez, um posto secundário pede para entrar: em cima, nos dois PC, aparece o mesmo código de 6 algarismos. Se coincidir, no principal prima **Accetta** (Aceitar). O PC recebe a palavra e fica entre os **PC di fiducia** (PC de confiança) (**Impostazioni › Rete…** (Definições › Rede…)): das vezes seguintes entra sozinho. Depois de um **Rifiuta** (Recusar) esse PC não insiste: **Chiedi di nuovo** (Pedir de novo) volta a tentar.

Se um PC de confiança se apresentar com uma chave diferente, a rede para e pergunta: **È lo stesso PC** (É o mesmo PC) só se o tiver reinstalado ou lhe tiver posto uma versão mais antiga. **Togli** (Retirar), no principal, faz sair um PC e muda a palavra; os outros recebem a nova sozinhos.

Um PC com uma versão mais antiga não sabe pedir: atualize-o, ou copie-lhe a palavra à mão (**Mostra** (Mostrar) ou **Copia** (Copiar) no principal). Atualize todos os PC ao mesmo tempo, nunca com a prova a decorrer.

Os QSO e os QTC de cada posto chegam ao log dos outros; as alterações e eliminações também. Um log já preenchido começa com a primeira sincronização. O estado da ligação aparece na barra inferior. Junto ao log existe o ficheiro `.multiop.json` com o estado da partilha. Nos concursos com número de série, o número é **reservado no posto principal** quando transmite a troca (em fonia, quando passa do indicativo para a troca): é esse que vai para o log e, enquanto a rede funcionar, dois operadores nunca enviam o mesmo. Se o QSO não se completar, o número fica como uma falha na série. Se o principal não responder, um aviso diz que se usa o contador desse PC.

**Log diferente.** Se o log de um posto secundário tiver outro indicativo (mesmo que esteja vazio), ou QSO afastados mais de 3 horas dos da rede, não se troca nenhum QSO enquanto não escolher: **Log nuovo vuoto** (Log novo vazio) (enche-se com os QSO da rede; o de agora fica em arquivo), **Unisci** (Juntar) (os dois logs passam a um só, para todos) ou **Annulla** (Cancelar) (o posto fica desligado; **Collega** (Ligar), na faixa de cima, tenta de novo). Um log de teste feito pouco antes da prova pode parecer igual: verifique você.

**Hora dos PC.** Se o relógio de um posto e o do principal diferirem mais de 2 segundos, aparece um aviso. Os relógios não são alterados: sincronize-os no sistema operativo.

**CLEARLOG e eliminações.** Em rede o log é um só. O **CLEARLOG** só se pode dar a partir do posto principal e esvazia o log de todos, depois de fazer uma cópia (capítulo 16). Também um QSO apagado com Delete desaparece de todos: se foi feito por outro posto, a pergunta diz qual.

### Postos em rede e mensagens (Alt+J)

**Visualizza › Postazioni in rete e messaggi…** (Ver › Postos em rede e mensagens…) (**Alt+J** ou **Alt+I**, que também a fecham) abre uma janela que diz o que faz cada posto: operador, banda, frequência, modo, RUN ou S&P, QSO feitos, último QSO e as bandas que pode usar (coluna **Sue bande** (Bandas dele)). A sua linha está realçada; a bolinha amarela é de quem transmite. Se outro posto tiver escolhido bandas que também são suas, di-lo em cima uma faixa: **Va bene così** (Está bem assim) retira-a. Não bloqueia nada.

- **Mensagens.** Escreva em baixo e prima **Enter**: o cursor volta ao indicativo. **Alt+G** leva logo à escrita. Em **A:** (Para:) escolha **tutti** (todos) ou um só posto, também com um clique na linha dele. O asterisco marca as mensagens escritas só para si.
- **Passa nominativo** (Passar indicativo) envia ao posto escolhido o indicativo do campo, a frequência e o modo. Quem o recebe encontra o botão **Vai a …** (Ir para …) e o spot na sua band map.
- Quando chega uma mensagem, a janela aparece sozinha e o cursor fica no indicativo. Se desmarcar **Compare da sola quando arriva un messaggio** (Aparece sozinha quando chega uma mensagem), com a janela fechada a mensagem lê-se na barra inferior.

As mensagens mantêm-se enquanto o programa estiver aberto.

### Se o principal parar

Se o principal responder mas não deixar entrar o PC, a faixa diz «Non collegato» (Não ligado) e o motivo: palavra secreta, relógio, nome já usado, concurso diferente. Nesse caso **Diventa principale** (Passar a principal) não aparece: ficariam dois.

Ao fim de 5 segundos sem resposta, nos postos secundários aparece em cima a faixa «Rete caduta dalle …» (Rede em baixo desde as …). Cada um continua a registar no seu PC.

1. Num **só PC** prima **Diventa principale** (Passar a principal) e confirme: daí em diante é ele que dá os números de série e as autorizações para transmitir.
2. Os outros postos da mesma rede local ligam-se a ele sozinhos e os QSO juntam-se, sem repetições. Com uma VPN, ou se a firewall bloquear os anúncios (UDP, mesmo número da porta TCP), mude à mão o **Indirizzo della principale** (Endereço do principal) em **Impostazioni › Rete…** (Definições › Rede…).
3. Quando o antigo principal regressar, pergunta o que fazer: **Diventa secondaria** (Passar a secundário) ou **Resta principale** (Continuar principal).

Os números de série enviados por dois postos enquanto a rede estava em baixo são assinalados (**Vedi** (Ver) mostra a lista), nunca alterados: foram esses que os correspondentes copiaram. A faixa da rede em baixo desliga-se em **Impostazioni › Rete… › Rete caduta** (Definições › Rede… › Rede em baixo).

### Regras de transmissão

Com **Regole di trasmissione** (Regras de transmissão) em «Automatica (dal contest e dalla categoria)» (Automática (a partir do concurso e da categoria)) as regras vêm do regulamento do concurso aberto e da categoria (capítulo 4):

| Categoria | Concurso | Regras |
|---|---|---|
| single-op | todos | um sinal de cada vez; as mudanças de banda só se a categoria as limitar (p. ex. EUHFC: 10 mudanças de banda e modo por hora) |
| MULTI-OP, LIMITED ou UNLIMITED | todos | um sinal por banda |
| MULTI-OP, TWO | CQ WW, CQ WPX, WW Digi, Russian DX, OK-OM DX | dois sinais em bandas diferentes, no máximo 8 mudanças de banda por hora e por transmissor |
| MULTI-OP, TWO | ARRL DX | como acima, com 6 mudanças por hora |
| MULTI-OP, TWO | IARU HF | dois sinais em bandas diferentes |
| MULTI-OP, ONE | CQ WW CW e SSB, All Asian, ARI DX, Russian DX, SAC | run mais estação mult noutra banda, só novos multiplicadores; 10 minutos por banda |
| MULTI-OP, ONE | CQ WW RTTY | run mais estação mult noutra banda, só novos multiplicadores; no máximo 8 mudanças de banda por hora e por transmissor |
| MULTI-OP | WAE | run mais estações mult noutras bandas, só novos multiplicadores; 10 minutos por banda só para a run |
| MULTI-OP, ONE | CQ WPX, ARRL DX | um sinal de cada vez, no máximo 10 mudanças de banda por hora |
| MULTI-OP, ONE | IARU HF | um sinal de cada vez, 10 minutos por banda |
| MULTI-OP, ONE | WW Digi | um sinal de cada vez, no máximo 8 mudanças de banda por hora |
| MULTI-OP, ONE | ARRL 10 m | um sinal de cada vez |

Os outros concursos seguem a sua definição. A janela indica qual regra vale para o concurso aberto. As outras opções da lista impõem um regulamento.

Antes de cada transmissão (macro, voz, TUNE, teclado CW) o posto pede autorização; se as regras não o permitirem, a transmissão não arranca e a barra inferior diz porquê. A estação mult só transmite se o indicativo em curso for um novo multiplicador, onde a regra o exija.

**TX PROIBIDO.** Quando a regra não deixa transmitir, por cima do log pisca um painel vermelho com a indicação amarela **TX VIETATO** (TX PROIBIDO), o motivo e quanto falta: «20 m libera alle 18:32 · mancano 4:10» (20 m livre às 18:32 · faltam 4:10), «cambi finiti: libera alle …» (mudanças esgotadas: livre às …), «stazione mult: solo nuovi moltiplicatori» (estação mult: só novos multiplicadores), «è la banda della run» (é a banda da run), ou que posto está a transmitir. CW, RTTY, digitais, mensagens de voz e TUNE ficam bloqueados, mesmo que a rede caia; **o microfone não**: em fonia é você que decide. Um QSO feito enquanto a regra o proibia fica no log e vai para os QSO a rever (capítulo 5). O painel desliga-se em **Impostazioni › Rete… › TX VIETATO** (Definições › Rede… › TX PROIBIDO); o bloqueio mantém-se.

**Um operador, dois PC e dois rádios.** A mensagem de um QSO interrompe o CQ do outro rádio, também o automático; para o retomar prima F1. Se o outro estiver a enviar a mensagem de um QSO, a sua mensagem espera e sai sozinha quando ele acabar, no máximo durante 30 segundos; **Esc** retira-a. Aqui o sinal do outro rádio não faz aparecer **TX VIETATO** (TX PROIBIDO).

**Vários operadores na mesma banda.** O QSO ganha ao CQ. Se outro posto estiver em QSO, o seu CQ automático interrompe-se, a linha da transmissão diz por quem se espera («CQ: aspetto, POSTO2 è in QSO con DL1ABC» (CQ: à espera, POSTO2 está em QSO com DL1ABC)) e depois recomeça sozinho. O QSO do outro vale enquanto tiver o indicativo no campo, e durante 45 segundos desde a sua última transmissão. F1 premido à mão, sem CQ automático, sai logo. Desliga-se em **Impostazioni › Rete… › CQ automatico e QSO degli altri** (Definições › Rede… › CQ automático e QSO dos outros).

**Quem fez o QSO.** Escreva **RUN** ou **MULT** no campo do indicativo para dizer se este PC é o transmissor 1 ou 2. Mesmo com um só PC valem para os QSO que se seguem, se a categoria tiver dois sinais. O número vai para a última coluna do Cabrillo e corrige-se em **Modifica QSO** (Editar QSO).

> ⚠ Atenção: As regras vêm das definições dos concursos e os regulamentos mudam de um ano para o outro: verifique-as antes da prova. O multioperador só foi testado com ensaios simulados, não com dois PC reais em rede: faça um teste antes do concurso.

### IAC em grupo: vários operadores, cada um com o seu indicativo

No IAC cada indicativo só é usado pelo seu titular. Um grupo pode operar com um só log, a partir do mesmo PC ou de vários PC em rede: cada operador tem os seus duplicados, os seus bónus, os seus pontos e os seus ficheiros EDI. Com um indicativo de secção (IQ) o log continua único, com os operadores no campo dos operadores.

**Os operadores.** Em **Impostazioni › Operatori, ognuno col suo nominativo…** (Definições › Operadores, cada um com o seu indicativo…) prima **Aggiungi un operatore** (Adicionar um operador) e escreva indicativo, locator, watts, nome, e-mail, PClub (o código da secção ARI, 3 caracteres) e, se for preciso, a subcategoria. Locator e watts vazios são os do titular do log. No topo estão as regras a saber antes de começar. Se corrigir um indicativo, mesmo o do titular, muda nos QSO já feitos e nas entradas por terminar, aqui e nos outros postos ligados; quem aí estiver a operar com esse indicativo fica com o certo. Um log novo é começado pelo titular.

**Mudar de operador.** Clique no indicativo ao lado de **Operatore:** (Operador:), por baixo dos campos, e escolha quem opera agora; ou então escreva **OPON** e Enter. A partir daí indicativo, locator e potência são os dele nas mensagens, nos QSO e na pontuação. No log a coluna **Operatore** (Operador) diz de quem é cada QSO. Ao reabrir o log recomeça-se com quem estava a operar.

**Vários PC em rede.** Cada QSO fica de quem o fez. Mas **os dados dos operadores não passam pela rede**: indicativo, locator e o resto têm de ser escritos em cada PC. Só passa a correção de um indicativo, para os PC ligados nesse momento: num PC que estava desligado, corrija-o também aí. Se chegar um QSO de um operador que aí não existe, na linha **Operatore** (Operador) aparece **⚠ NOMINATIVO: da completare** (⚠ INDICATIVO: a completar): clique, verifique indicativo e locator, depois **OK**. Os QSO dele não contam para os outros; enquanto o locator estiver vazio, os km contam-se a partir do do titular. Se no lugar do indicativo houver «?», escreva quem fez esses QSO.

**Copia dal log precedente (Copiar do log anterior).** Prepara uma lista, **não regista QSO**: o regulamento quer que cada operador faça de facto o seu.

- A lista mostra as estações contactadas pelo operador anterior, ou por outro que escolha, nessa banda e nessa sessão.
- Um clique numa estação, ou **Alt+D** para a primeira, põe nos campos o indicativo e o locator, a confirmar. A frequência não muda e não se transmite nada.
- Chame a estação e faça o QSO: entra no log com Enter, com o seu reporte e a sua hora. Depois a estação desaparece da lista.

**Um EDI por operador e por banda.** **File › Prepara i log EDI per l'invio…** (Ficheiro › Preparar os logs EDI para envio…) escreve-os todos juntos; com **File di:** (Ficheiros de:) escolha de quem ver a verificação. Cada um envia os seus. A subcategoria (NEWBIE, PORTATILE) vai para as notas do ficheiro. Se importar o ficheiro EDI, Cabrillo ou ADIF de um operador que não existe no log, ele entra no grupo com os seus QSO; o resumo antes da importação di-lo. Depois verifique os dados dele entre os operadores.

**O que sai, e com que indicativo.** Um QSO só sai com o indicativo de quem o fez. Onde o serviço só aceita um indicativo, os outros QSO ficam de fora e um aviso diz quantos são.

| Saída | QSO que saem | Indicativo |
|---|---|---|
| LoTW, e QRZ a partir da janela de envio | os de quem opera agora; para os outros mude de operador e repita | quem opera, com a sua Station Location e a sua chave do QRZ |
| QRZ, enquanto opera | os do titular | titular |
| Club Log | os de um só operador | o escrito em **Nominativo del log** (Indicativo do log); se estiver vazio, o titular |
| QLog, ADIF, CSV, etiquetas QSL | todos | cada um o seu |
| Vias de envio UDP | todos; se a via tiver um **nominativo di stazione** (indicativo de estação), só os dele | cada um o seu |
| Cabrillo e resumo | os de quem opera agora | quem opera |
| EDI | todos, um ficheiro por operador e por banda | cada um o seu |
| Pontuação online | a pontuação de quem opera agora | quem opera |
| Cópia para o log de estação | os do indicativo desse log | o do log de estação |

> ℹ Nota: Aparece um aviso se o seu indicativo tiver /QRP, /P ou /M, ou se em grupo estiver em CW ou em digital: o regulamento proíbe-os, o programa não bloqueia. Nunca dois operadores em transmissão ao mesmo tempo. A linha **Operatore** (Operador) desliga-se em **Operatori in gruppo** (Operadores em grupo) (capítulo 15).

## 13. Rede: Club Log, QRZ, QLog, pontuação online, WSJT-X

Tudo em **Impostazioni › Rete…** (Definições › Rede…); com OK as ligações reiniciam.

### Outros programas (UDP)

**Messaggi UDP come N1MM** (Mensagens UDP como o N1MM) (para 127.0.0.1:12060): RadioInfo e spots, para programas como HamContestMap, rotores, estatísticas e **band decoders de rede**. Os QSO saem pelas vias de envio. Vários destinos separam-se com um espaço, ex. `127.0.0.1:12060 192.168.1.255:12060` (o segundo é o broadcast da rede de casa).

**RadioInfo** parte **imediatamente** a cada mudança de banda, de modo, de transmissão (início e fim de TX), de split ou de frequência de TX, de Run/S&P, e quando a frequência se desloca mais do que o limiar **RadioInfo subito oltre (Hz)** (RadioInfo imediato acima de, Hz) (predefinido 1000 Hz; os deslocamentos pequenos somam-se). As mudanças seguidas, como o VFO rodado depressa, agrupam-se: no máximo 5 pacotes por segundo, e parte sempre o último estado. Sem mudanças parte na mesma a cada 10 segundos, como no N1MM. O pacote tem os campos da documentação do N1MM: `Freq` e `TXFreq` em **dezenas de Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` e `FocusRadioNr` (hoje 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (o operador de turno), `FunctionKeyCaption` (a última tecla F usada), `RadioName` e `IsConnected` (o rádio ligado via CAT).

**Band decoders de rede.** Os band decoders que leem o RadioInfo do N1MM, como o **StationLink 8** e o **GhostBD** da HRS (Ham Radio Server), comutam antenas e filtros a partir de `Freq` e `RadioNr`: acrescenta ao destino o endereço do band decoder (ou o broadcast da rede) com a porta em que escuta, normalmente 12060. No StationLink a escala é «Hz per unit = 10». Com o envio imediato o band decoder comuta logo a seguir à mudança de banda, e não até 10 segundos depois.

**Vie d'invio dei QSO** (Vias de envio dos QSO): cada QSO registado sai por todas as vias ligadas, tantas quantas se queira, cada uma com o seu formato, endereço e porta (vários destinos com «;»):

| Formato | Para | Notas |
|---|---|---|
| N1MM (XML) | HamConnect do HamAward (127.0.0.1:12060), N1MM e programas que o leem | também as correções e apagamentos de QSO |
| WSJT-X ADIF | logs de estação que recebem os QSO do WSJT-X (ex. Log4OM na 2237), outras instâncias de log | como a mensagem «Logged ADIF» do WSJT-X |
| ADIF | logs que aceitam um QSO em ADIF por UDP | texto ADIF puro |

O **nominativo di stazione** (indicativo de estação) de uma via substitui o seu nessa via: serve para um Award no HamAward, que quer o indicativo da estação especial. Em grupo no IAC, pelo contrário, a via envia só os QSO desse indicativo (capítulo 12). Por predefinição há duas vias: HamConnect/N1MM e o log de estação na 2237 (desligada).

> ⚠ Atenção: Não envie uma via para a mesma porta em que o YA-CONTEST recebe do WSJT-X: dois programas na mesma máquina não podem escutar a mesma porta (salvo com multicast). Os QSO do YA-CONTEST que voltam para trás são de qualquer modo ignorados.

**WSJT-X / JTDX / MSHV / NBMODES** (desligado por predefinição, porta 2237): as descodificações aparecem no Testo ricevuto (Texto recebido), os QSO registados pelo WSJT-X entram sozinhos no log («Registrato da …» (Registado por …)), com o locator descodificado se a troca não o contiver; o mesmo QSO chegado duas vezes é descartado. O modo só segue o WSJT-X se o rádio estiver em DATA ou se não houver CAT; em CW, SSB e FM fica o do rádio. Nos concursos sem fonia segue-o também em SSB. Sem CAT, a banda é dita pelo WSJT-X: 28,074 MHz são os 10 metros, ou os 144 MHz se na **Tabella per banda…** (Tabela por banda…) houver esse transverter e o concurso for só VHF. Se o concurso não admitir esse modo, o QSO não entra no log: fica no do WSJT-X, e uma mensagem di-lo. Se a porta já estiver a ser usada por outro programa (JTAlert, GridTracker, outro logger) use o **Indirizzo multicast** (Endereço multicast) 224.0.0.1, o mesmo no WSJT-X (Settings › Reporting › UDP Server): assim todos recebem. Contam só os programas que correm neste PC; se o seu WSJT-X estiver noutro computador, ligue **Da un altro PC** (De outro PC).

### Pontuação online

A pontuação online publica a sua pontuação declarada em quadros em tempo real enquanto o concurso decorre. **Por predefinição está desligada**: o YA-CONTEST não envia nada enquanto não a ligar.

**Como se liga.** De dois modos, à escolha:

- para um só concurso: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Definições › Dados e categoria deste concurso… › Enviar a pontuação), ou **Impostazioni › Rete… › Questo contest** (Definições › Rede… › Este concurso);
- para todos os concursos: **Impostazioni › Rete… › Tutti i contest** (Definições › Rede… › Todos os concursos).

Os concursos novos começam sempre desligados, a menos que tenha escolhido **Tutti i contest** (Todos os concursos).

**O que se envia e a quem.** A cada **n minutos** (predefinido 5, de 2 a 60) parte uma mensagem XML `<dynamicresults>`, o mesmo formato do N1MM, Win-Test, DXLog e QARTest. Contém:

- indicativo, operadores (só os indicativos) e clube;
- a categoria do concurso: operador, assistência (ASSISTED ou NON-ASSISTED), bandas, potência, modo, transmissores, estação, tempo e overlay;
- zona CQ e ITU, secção ou província, prefixo DXCC e locator;
- para cada banda QSO, pontos e multiplicadores; depois os totais e a pontuação.

O log não é enviado: nenhum indicativo contactado, nenhum e-mail, nenhum endereço. Escolha os servidores:

| Servidor | Como se envia | Conta |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST para `https://contestonlinescore.com/post/`, XML em UTF-8, autenticação HTTP Basic | Perfil gratuito em contestonlinescore.com/profile: **Nominativo COSB** (Indicativo COSB) e **Password COSB** (Palavra-passe COSB). O indicativo principal autentica também os outros indicativos do perfil. |
| **contestscope.com** (ContestScope) | Nenhum envio à parte: o ContestScope mostra as pontuações que chegaram ao COSB | Marcá-lo liga o COSB. A conta ContestScope serve só para as vistas pessoais (MY RACE, Cockpit). |
| **contest.run** (Live Score de R4WW) | POST para `http://contest.run`, o mesmo XML | Facultativo. Sem **utente** (utilizador) e **password** (palavra-passe) o envio é anónimo e durante a prova o indicativo aparece parcialmente escondido. Com um utilizador registado (gratuito, deve coincidir com o indicativo do concurso) a pontuação fica protegida. O endereço documentado não é cifrado. |
| **Altri server** (Outros servidores) | Um por linha, o mesmo XML (ex. `https://hamscore.com/postxml/`), com **Utente** (Utilizador) e **Password** (Palavra-passe) comuns | Conforme o servidor. |

Alguns concursos têm nomes diferentes de um servidor para outro, e o YA-CONTEST adapta-os sozinho. Por exemplo o Contest delle Sezioni ARI torna-se ARI-SEZIONI. O IARU R1 VHF torna-se VHF-REG-1 no COSB e REG1-50, REG1-145 ou REG1-432-UP no contest.run, conforme a banda da categoria.

**Erros e novas tentativas.** A barra mostra um aviso só quando o resultado muda. Os avisos são em italiano: indicativo ou palavra-passe não aceites, concurso fechado ou não reconhecido, categoria recusada, servidor inalcançável. Sem rede, ou com o servidor momentaneamente em baixo, o envio volta a ser tentado após 1, 2, 4… minutos, nunca mais frequentemente do que o intervalo escolhido. Os erros que não se resolvem sozinhos, como uma palavra-passe errada ou um concurso fechado, voltam a ser tentados só no intervalo seguinte. Conta só a última pontuação: as intermédias não enviadas são descartadas. **Ultimo invio** (Último envio) mostra o resultado e **Invia ora** (Enviar agora) envia de imediato, com as definições já guardadas.

**Quando é enviada.** A pontuação sai sozinha durante a prova e até 6 horas depois do fim. Se reabrir o log mais tarde para o corrigir, já não sai nada; **Invia ora** (Enviar agora) envia-a na mesma, uma vez. Se o programa não conhecer as datas do concurso, sai sempre.

> ℹ Nota: Em relação às versões anteriores o envio passou para o formato documentado por contestonlinescore.com: XML em bruto com indicativo e palavra-passe. Antes enviava-se um campo de formulário sem autenticação. Se tinha ligado **Invia il punteggio** (Enviar a pontuação), a escolha mantém-se e vale para todos os concursos. No primeiro arranque um aviso lembra de introduzir o indicativo e a palavra-passe COSB. Se não o tinha ligado, continua desligado.

> ⚠ Atenção: Alguns regulamentos limitam o que uma estação NON-ASSISTED pode ver durante a prova. O ContestScope, por exemplo, esconde os detalhes de banda conforme a categoria declarada. Verifique o regulamento do concurso.

### Cópia de segurança

**Cartella di copia (anche cloud)** (Pasta de cópia (também na nuvem)): por exemplo a pasta do OneDrive ou do Dropbox, ou uma pen USB. Escreva-a ou escolha-a com **Sfoglia…** (Procurar…). O log é copiado a cada 10 QSO e a cada 10 minutos para um ficheiro novo, `… .copia-data-ora.yalog`; ficam as últimas 5 cópias de cada log.

Se faltar a pasta, quando abre um concurso novo uma faixa amarela em cima propõe-na: **Scegli la cartella…** (Escolher a pasta…), **Non chiedermelo più** (Não voltar a perguntar) ou **Chiudi** (Fechar) (caixa **Senza cartella** (Sem pasta)). Se a cópia deixar de funcionar, por exemplo porque a pen USB se soltou, a faixa di-lo com o motivo até recomeçar; no log aberto não se toca.

### Club Log

Com **Invia i QSO a Club Log** (Enviar os QSO para o Club Log) cada QSO acabado de registar vai para clublog.org no concurso **DXpedition**; com **Anche nei contest** (Também nos concursos) em todos os concursos. Sem rede os QSO ficam em fila e partem quando ela volta. Se o Club Log recusar um QSO, a barra inferior diz qual e porquê, e os outros continuam a sair. São necessários **E-mail**, **Password** (de preferência a «Application Password» do Club Log), **Nominativo del log** (Indicativo do log) (vazio = o do concurso aberto) e a **Chiave API** (Chave API), que o Club Log fornece mediante pedido ao seu helpdesk.

**File › Invia tutto il log a Club Log** (Ficheiro › Enviar todo o log para o Club Log) envia todo o log num ficheiro: para o primeiro envio ou depois de uma longa ausência de rede. Em grupo no IAC saem só os QSO de um indicativo (capítulo 12).

### QRZ.com

**Cerca i nominativi su QRZ** (Procurar os indicativos no QRZ): depois de uma breve pausa na escrita, por baixo do campo aparecem nome, cidade, locator, QSL manager e LoTW. Dados completos com a subscrição XML do QRZ; sem ela, só uma parte. **Invia i QSO al logbook QRZ** (Enviar os QSO para o logbook do QRZ) (DXpedition, ou também nos concursos) com a **Chiave API del logbook** (Chave API do logbook), que se copia das definições do logbook em qrz.com. Em grupo no IAC só saem sozinhos os QSO do titular (capítulo 12).

> ℹ Nota: Nos concursos que proíbem as bases de dados de indicativos (WRTC) o check partial usa só os indicativos já contactados; o N+1 e o QRZ estão desligados.

**LoTW e QRZ no fim do concurso.** **File › Invia i QSO a LoTW e QRZ…** (Ficheiro › Enviar os QSO para LoTW e QRZ…) envia para as duas plataformas os QSO do log aberto que ainda não enviou. Vale para qualquer concurso e para o log de estação. Marque para onde enviar e carregue em **Invia** (Enviar); por baixo de cada opção aparece o resultado, e no log fica marcado o que já seguiu. Em grupo no IAC saem só os QSO de quem opera nesse momento (capítulo 12).

- **LoTW** passa pelo **TQSL** da ARRL, que tem de estar instalado com o seu certificado. Escolha a **Station Location** (tem de ser do indicativo usado no log). A palavra-passe do certificado, se existir, é pedida pelo TQSL.
- **QRZ.com** precisa da **Chiave API del logbook** (Chave API do logbook), que está nas definições do logbook em qrz.com. Os QSO seguem um de cada vez, cerca de dois por segundo: 1000 QSO demoram uma dezena de minutos. **Ferma** (Parar) interrompe; da próxima vez recomeça-se de onde estava.

Os duplicados e os QSO «Non contare» (Não contar) não são enviados. Um QSO corrigido depois do envio volta a estar entre os que faltam enviar. **Invia di nuovo anche i QSO già inviati** (Enviar de novo também os QSO já enviados) recomeça do princípio: o QRZ e o LoTW reconhecem os duplicados.

### QLog

[QLog](https://github.com/foldynl/QLog) é o logbook de estação de OK1MLG. Com **Invia i QSO a QLog** (Enviar os QSO para o QLog) (Impostazioni › Rete › QLog — Definições › Rede › QLog) cada QSO registado vai também para o log do QLog, em todos os concursos (os duplicados não). **File › Invia tutto il log a QLog** (Ficheiro › Enviar todo o log para o QLog) envia o log inteiro e salta os QSO que o QLog já tem (mesmo indicativo, banda, modo e minuto): pode repetir-se sem criar duplicados. Há dois **Métodos**:

- **Database (qlog.db)** (Base de dados): o YA-CONTEST escreve diretamente no ficheiro do QLog. **File qlog.db** (Ficheiro qlog.db) vazio = o predefinido: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Procurar…) para outro ficheiro. Antes de escrever o YA-CONTEST verifica a versão do esquema do log (testada até à 45) e as colunas necessárias: se não as reconhecer não escreve e avisa. Com **Copia di sicurezza** (Cópia de segurança) ligada, antes da primeira escrita de cada sessão copia o qlog.db para junto do original (`qlog.db.yacontest-data-ora.bak`, guardam-se as últimas 5). **Prova** (Testar) abre o ficheiro só para leitura e mostra o seu esquema.
- **UDP (WSJT-X Logged ADIF)**: o YA-CONTEST envia cada QSO como o WSJT-X o envia para o **Indirizzo UDP di QLog** (Endereço UDP do QLog) (predefinido 127.0.0.1:2237; no QLog: Definições › WSJT-X). É o método mais seguro com o QLog aberto: o QLog regista o QSO ele próprio, com o seu perfil de estação. Se o YA-CONTEST também receber do WSJT-X na 2237, muda uma das duas portas.

O que passa: indicativo, data e hora, frequência, banda, modo e submodo, relatórios, troca enviada e recebida (STX/SRX e STX_STRING/SRX_STRING), locator e distância se existirem, CONTEST_ID (nome Cabrillo do concurso), operador, indicativo e locator da estação, país DXCC, continente, zonas CQ e ITU (do cty.dat), potência, comentário. Os campos ADIF sem coluna no QLog (como a troca completa do YA-CONTEST) vão para o campo «fields» do QLog e voltam a sair nas suas exportações ADIF.

> ⚠ Atenção: Com o método Database e o QLog aberto, os QSO estão no ficheiro logo, mas a tabela do log do QLog não se atualiza sozinha: o QLog relê a tabela quando mudas de filtro ou procuras, quando registas um QSO no QLog ou ao reiniciar. O YA-CONTEST escreve só linhas novas e nunca toca nas do QLog: **as correções e os apagamentos feitos no YA-CONTEST não chegam ao QLog** (com nenhum dos dois métodos); têm de ser repetidos no QLog.

## 14. Exportações e envio do log

Menu **File › Esporta** (Ficheiro › Exportar):

| Opção | Ficheiro |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dia do primeiro QSO), Cabrillo 3 com o cabeçalho e a categoria do concurso, a pontuação declarada e os QTC. Abre-se a mesma janela de **Prepara il Cabrillo per l'invio** (Preparar o Cabrillo para envio) |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | um ficheiro por banda (REG1TEST), nunca bandas diferentes no mesmo ficheiro: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, na pasta que escolher; se o regulamento quiser um nome próprio, usa-se esse (Romagna: `NOMINATIVO_432F.edi`); o modo de cada QSO em SSB/CW deduz-se dos dois reportes (2 algarismos = fonia, 3 algarismos = CW): 1 SSB, 2 CW, 3 transmitido SSB e recebido CW, 4 transmitido CW e recebido SSB. Para um QSO misto basta corrigir o reporte recebido. Os reportes que terminam em s, a ou m (59s, 55a) ficam como os escreveu e não alteram o modo |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Etiquetas QSL (CSV para impressão)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Resumo da pontuação…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, pontos e multiplicadores por banda, duplicados, QTC, ODX, pontuação |

Particularidades do Cabrillo, segundo os regulamentos:

- LOCATION: estado ou secção para EUA e Canadá, «DX» para os outros; para ARI Sezioni e 40/80 o código ASC (ou NM);
- RST na troca só se o concurso o previr;
- número de série recebido com 3 algarismos («7» → «007»);
- referências IOTA na forma com hífen (EU-031) nos concursos com campo IOTA;
- coluna do transmissor para WRTC, para os multi-two e para os multi-single que admitem a estação mult;
- CQ WW RTTY: «DX» para as estações fora dos EUA e do Canadá; IOTA: CATEGORY-DXPEDITION.

**Importar.** **File › Importa › Log Cabrillo, ADIF o EDI…** (Ficheiro › Importar › Log Cabrillo, ADIF ou EDI…) mostra primeiro um resumo de todos os ficheiros escolhidos: indicativo, datas, QSO novos e já no log, e os avisos (outro concurso, outro indicativo, fora de horas). Com **Importa** (Importar) o programa faz uma cópia do log ao lado do original e acrescenta os QSO, saltando os já presentes (mesmo indicativo, banda, modo e minuto; se no ficheiro houver dois no mesmo minuto e no log só um, o outro entra). Nos concursos WAE, do Cabrillo (também o do N1MM) entram ainda os **QTC**, recebidos e enviados, sem repetir os que já lá estão. **File › Importa › Definizione di contest N1MM (.udc)…** (Ficheiro › Importar › Definição de concurso N1MM (.udc)…) acrescenta um concurso (guardado em `contest` no perfil): verifique pontos e multiplicadores, o UDC não os descreve todos. **Modifica › Annulla ultima modifica al log** (Editar › Anular a última alteração ao log) retira tudo junto, QTC incluídos, também nos outros postos.

**Importar um ficheiro EDI.** No resumo um QSO já está no log se tiver a mesma estação e banda a menos de 10 minutos (onde o modo conta para os duplicados, CW e fonia são dois QSO). As linhas `ERROR` ficam de fora.

O envio do log ao organizador faz-se a partir do seu site ou por e-mail, com o ficheiro Cabrillo (ou EDI) exportado.

### Preparar o Cabrillo para envio

**File › Prepara il Cabrillo per l'invio…** (Ficheiro › Preparar o Cabrillo para envio…) volta a verificar o log e prepara o ficheiro, numa só janela:

- a **categoria** escolhida e as outras possíveis, com QSO, pontos, multiplicadores e pontuação de cada uma e quantos QSO ficariam de fora; **Passa a questa** (Passar a esta) muda-a;
- a **pontuação declarada**: a da sua categoria, não a de todo o log (se por exemplo está em 20 m, contam os 20 m);
- **para onde se envia** e o prazo, calculado a partir do regulamento: verifique-o no site do concurso;
- os **avisos**: dados em falta (nome, e-mail, operadores), trocas incompletas, zonas a 00, QSO fora do horário, bandas ou modos não previstos, e o que a verificação do regulamento encontrar. Duplo clique numa linha: corrige o QSO.

**Salva il Cabrillo…** (Guardar o Cabrillo…) escreve o ficheiro; pode guardar-se mesmo que restem avisos. **Ricontrolla** (Verificar de novo) refaz a contagem. **Log inviato** (Log enviado) marca no log que o enviou, e retira-se premindo de novo; existe também na janela dos logs EDI.

**File › Quale categoria?…** (Ficheiro › Que categoria?…) mostra só a comparação entre as categorias, também durante a prova. A verificação desliga-se aí ou em **Dati e categoria** (Dados e categoria): então a pontuação declarada é a de todo o log.

**Logs ainda por enviar.** No arranque uma janela lembra os logs de provas já terminadas e ainda não marcados como enviados, com o prazo e o tempo que resta (até 7 dias depois): **Apri il log** (Abrir o log), **Log inviato** (Log enviado) ou **Ricordamelo la prossima volta** (Lembrar-me da próxima vez). Desliga-se na mesma janela ou em **Dati e categoria** (Dados e categoria).

### Preparar os logs EDI para envio

**File › Prepara i log EDI per l'invio…** (Ficheiro › Preparar os logs EDI para envio…) escreve logo um ficheiro EDI para cada banda trabalhada em `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (na versão portátil em `profilo/EDI`; com **Cambia cartella…** (Mudar de pasta…) escolhe outra), mais o relatório `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, e verifica-os como fazem os robots de correção (robot IARU/ARI, VHFcc, relatórios UBN). Em cima o resumo por banda: QSO, duplicados, pontos, pontuação, ODX, secção e categoria. Por baixo os avisos, banda a banda e primeiro os erros: locators em falta, inválidos ou de 4 caracteres; locator diferente do das bases de dados (call history, MasterVHF, CALL3, vhf.csv: veem-se os dois) ou do dado pela mesma estação noutra banda; locator igual ao seu; frequência fora da banda do ficheiro; duplicados não marcados; QSO fora das datas ou mais longos do que a duração do concurso; RST e números de série em falta, não numéricos, repetidos ou com falhas; código de modo que não bate com os RST; indicativos inválidos; cabeçalho incompleto (PCall, PWWLo, PSect, PBand, RName, e-mail em RHBBS, operadores para o multioperador, TName); pontos, totais e ODX recalculados; distâncias invulgares nas micro-ondas. Na Europa o locator não muda durante o concurso: um QSO enviado com outro locator, ou ficheiros de bandas diferentes com PWWLo diferentes, são erros. Um clique num aviso seleciona o QSO no log (duplo clique no log para o corrigir); depois **Ricontrolla e riscrivi** (Verificar de novo e reescrever). Se a secção do regulamento não foi escolhida, a janela di-lo e **Dati e categoria…** (Dados e categoria…) permite escolhê-la. **Apri cartella** (Abrir pasta) mostra os ficheiros prontos para carregar no site do concurso. Se tiver alterado à mão um ficheiro EDI, o programa não o reescreve sozinho: pergunta **Tieni il mio** (Manter o meu) ou **Riscrivi** (Reescrever). Um ficheiro mantido fica como está mesmo que depois corrija o log; **Ricontrolla e riscrivi** (Verificar de novo e reescrever) volta a perguntar.

**Para onde se envia.** Em cima estão o endereço para onde enviar os logs, o prazo e as notas do regulamento, com **Apri** (Abrir) para ir ao site ou ao correio. O programa não envia nada sozinho. Se as bandas tiverem prazos em dias diferentes, a coluna **Entro il** (Até), ao lado de cada banda, diz a data dela; em cima e no lembrete do arranque está a mais próxima. Em grupo no IAC há um ficheiro para cada operador e para cada banda (capítulo 12).

**Secção e dados da estação.** A secção escolhe-se banda a banda na tabela. **Stazione per banda…** (Estação por banda…) guarda potência, antena, altura e rádio de cada banda, e vale para todos os concursos; uma caixa vazia usa o dado único da estação. Se os operadores escritos no ficheiro não forem os que fizeram os QSO, uma linha di-lo e **Usa chi ha fatto i QSO** (Usar quem fez os QSO) corrige-os; **Elenco della stazione** (Lista da estação) volta à anterior. As escolhas feitas banda a banda valem só para esse log; se mudar secção ou operadores em **Dati e categoria** (Dados e categoria), valem os novos em todas as bandas.

**QSO a 0 pontos.** Os QSO «Non contare» (Não contar) saem como linha `ERROR`. Os feitos depois do fim, para além das 6 horas da categoria, sem locator ou com o locator de 4 caracteres onde são precisos 6 ficam no ficheiro com 0 pontos, fora dos totais.

A verificação assinala ainda: indicativo nunca visto e quase igual a um conhecido do mesmo locator, locator diferente do habitual de uma estação, indicativos com mais de 14 caracteres, linhas com mais de 75 caracteres, letras acentuadas, entradas repetidas ou fora de ordem no cabeçalho.

### Estatísticas e verificação dos logs

**Ficheiro › Estatísticas e verificação dos logs…** cria páginas web para publicar: pontuação, QSO por hora e por banda, continentes, multiplicadores, países e um mapa ampliável com países DXCC, call areas, quadrados e grupos IOTA. Nos concursos com locator há também as distâncias e os QSO mais distantes. As páginas abrem mesmo sem Internet e copiam-se tal como estão para qualquer alojamento web.

**O concurso aberto**: a página do seu log.

**Uma pasta de logs**: os logs Cabrillo, EDI ou `.yalog` de várias estações, por exemplo os recebidos por quem organiza um concurso. O programa reconhece o concurso, recalcula as pontuações e procura cada QSO no log do correspondente. Os resultados são:

| Resultado | Significado |
|---|---|
| confirmado | os dois logs concordam |
| não verificável | a outra estação não enviou o log: o QSO conta |
| indicativo errado | o QSO está no log de uma estação com um indicativo quase igual: anulado |
| troca errada | a troca registada não é a transmitida: anulado |
| não está no outro log | a outra estação enviou o log, mas o QSO não está lá: anulado |
| banda diferente | as duas estações registaram-no em bandas diferentes: anulado |
| hora diferente | as duas horas distam demasiado: o QSO conta, com um aviso |
| não admitido | fora do horário, banda não prevista ou não permitido pelo regulamento: anulado |

A diferença de hora admitida e a penalização escolhem-se na janela. O RST não é comparado. As linhas QTC do WAE não são cruzadas. A classificação é um cálculo do programa, não o resultado oficial do concurso.

**Comparação de 2 a 4 logs do mesmo concurso**: uma página com pontuação e QSO hora a hora, QSO e multiplicadores por banda, pausas e estações contactadas por um só. Para cada estação lista os multiplicadores falhados, com a hora e o indicativo de quem os contactou. Também servem os seus próprios logs de anos diferentes. A página contém os QSO de todos os logs comparados: publique-a só se quem os fez concordar.

Por baixo do mapa de cada estação, **Rever o concurso** mostra os contactos pela ordem em que chegaram; com o cursor vai-se a uma hora precisa.

Nos concursos de CW a verificação lista também os caracteres mais frequentemente mal copiados, por exemplo 5 escrito H: a cada um os seus no relatório privado, os de todos na página inicial.

O resultado vai para `Documenti/YA-CONTEST/statistiche`: a pasta `sito` é para publicar; a pasta `rapporti-privati` tem um ficheiro por estação com os seus erros e **não deve ser publicada**: envia-se a cada um o seu. Nas páginas não há nomes, e-mail, moradas nem locators precisos da estação, apenas o quadrado (JN70).

Os grupos IOTA aparecem no mapa se tiver descarregado a lista (**Definições › Bases de dados**): preenchidos os contactados na banda escolhida, só com o contorno os contactados noutras bandas. Nas páginas entram apenas os grupos contactados, não a lista.

O mesmo sem janelas, a partir da linha de comandos:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

O primeiro comando só precisa de `--statistiche`, o segundo de dois logs; o resto pode ser omitido.

## 15. Definições, uma janela de cada vez

### Bandas deste posto

Abre-se sozinha da primeira vez em cada PC, nunca durante um concurso, e volta a abrir-se em **Impostazioni › Bande di questa postazione…** (Definições › Bandas deste posto…) (também no menu **Aiuto** (Ajuda)). Marque as bandas que pode usar daqui: as outras desaparecem dos botões, dos avisos dos spots e das tabelas, mas não se bloqueiam.

- Se o rádio for para uma banda não escolhida, o programa segue-a, regista e di-lo uma vez, com **Aggiungila** (Adicioná-la) ou **Nascondi** (Esconder).
- Os QSO já no log veem-se e contam sempre.
- Se fechar a janela sem responder, ficam todas as bandas.
- Para ver sempre tudo, desligue **Impostazioni › Nascondi le bande che questa postazione non usa** (Definições › Esconder as bandas que este posto não usa).

### Verificação guiada

Numa instalação nova abre-se sozinha no primeiro arranque; quem atualiza vê, em vez disso, uma só vez, um guia curto só com as **opções novas**. Não se abre durante um concurso. Volta a abrir-se quando quiser em **Aiuto › Verifica guidata delle impostazioni…** (Ajuda › Verificação guiada das definições…), e o curto em **Aiuto › Opzioni nuove di questa versione…** (Ajuda › Opções novas desta versão…). Só se veem os passos que servem às suas bandas e aos seus aparelhos; **Mostra tutto** (Mostrar tudo) mostra-os todos, os 16:

| Passo | O que verifica |
|---|---|
| Lingua (Língua) | língua dos menus e das janelas |
| Stazione (Estação) | indicativo e locator |
| Bande di questa postazione (Bandas deste posto) | as bandas que usa a partir deste PC, e se o módulo VHF se abre sozinho |
| Radio (Rádio) | ligação CAT, com o teste «leggi frequenza e modo» (ler frequência e modo) (só lê) |
| Trasmissione (Transmissão) | PTT, CW e RTTY, com um teste no ar |
| Audio (Áudio) | placa de som do rádio, com a medição do nível (só escuta) |
| Messaggi F1–F6 (Mensagens F1–F6) | as primeiras seis mensagens |
| Avvisi in gara (Avisos na prova) | modo ou banda não admitidos, fim da prova, vozes já contactadas a cinzento |
| Contest VHF (Concursos VHF) | locators, QSO a meio, espaço para o CQ, e o assistente do módulo VHF |
| Cluster e rete (Cluster e rede) | cluster, pontuação online e os outros serviços |
| Rotore e amplificatore (Rotor e amplificador) | só se os comandar a partir do PC: bandas de cada rotor, fim de curso, setores proibidos e o teste de 10° |
| Banche dati e ora (Bases de dados e hora) | cty.dat, MASTER.SCP e o relógio do PC |
| Copia di sicurezza (Cópia de segurança) | a pasta das cópias do log |
| Aggiornamenti (Atualizações) | se deve procurá-las e instalá-las sozinho |
| Funzioni facoltative (Funções opcionais) | escrita livre, Espaço que salta os reportes, reescuta dos últimos 30 segundos, spots distantes escondidos: todas desligadas por predefinição |
| Riepilogo (Resumo) | o que falta verificar |

Ao lado de cada passo há ✓ (em ordem), **!** (a verificar) ou **–** (não usado). **Avanti** (Seguinte) (também Enter) e **Indietro** (Anterior) mudam de passo; **Salta questo passo** (Saltar este passo) segue em frente e o resumo lembra-lho; **Finisci dopo** (Acabar depois) (ou Esc) fecha, e no próximo arranque recomeça-se daí; **Non mostrarla più** (Não voltar a mostrar) desliga-a. As opções são as das janelas deste capítulo: o guia abre as mesmas janelas. No primeiro arranque desliga-se também em **Impostazioni › Verifica guidata al primo avvio** (Definições › Verificação guiada no primeiro arranque). No guia curto **Finisci dopo** memoriza o passo, mas não se reabre sozinho: volta a encontrá-lo em **Aiuto** (Ajuda). Desliga-se em **Impostazioni › Opzioni nuove dopo un aggiornamento** (Definições › Opções novas depois de uma atualização).

> ⚠ Atenção: No passo **Trasmissione** (Transmissão) o botão TUNE transmite mesmo, durante os segundos escolhidos. Ligue primeiro uma carga fictícia, ou ponha a potência no mínimo numa frequência livre da banda da sua antena. Só arranca com um clique ou com a barra de espaços, nunca com Enter; Esc interrompe-o. No passo **Rotore e amplificatore** (Rotor e amplificador) o botão **Prova: gira di 10°** (Teste: rodar 10°) move mesmo a antena, só com um clique; **STOP** detém-na.

### Stazione (Estação)

| Caixa | O que faz |
|---|---|
| Nominativo (Indicativo) | o seu indicativo |
| Locatore (6 caratteri) (Locator (6 caracteres)) | para distâncias, azimutes e concursos VHF |
| Zona CQ, Zona ITU | deduzidas do indicativo (cty.dat) a cada alteração; altere-as só se operar a partir de outra zona |
| Sezione / stato (ARRL, RAC…) (Secção / estado) | estado ou secção para EUA e Canadá; todos os outros «DX», que se preenche sozinho |
| Provincia (Província) | sigla da província (p. ex. NA): ARI DX, 40/80, concursos italianos |
| Codice ASC Sezione ARI (Código ASC da Secção ARI) | p. ex. C08: vai para o campo LOCATION para ARI Sezioni e 40/80; vazio = não sócio (NM) |
| Club e numero socio (Clube e número de sócio) | para os concursos de clube (p. ex. INORC 123, MF 456); vazio = número de série |
| Riferimento IOTA (Referência IOTA) | só se transmitir a partir de uma ilha (p. ex. EU-031) |
| Potenza (W) (Potência (W)) | |
| Antenna (Antena) | |

Com OK o concurso é reaberto e os pontos são recalculados.

### Radio, keyer e audio (Rádio, manipulador e áudio)

**Radio (CAT con Hamlib)** (Rádio (CAT com Hamlib))

| Caixa | Predefinição | O que faz |
|---|---|---|
| Collegamento (Ligação) | nessuna radio (nenhum rádio) | capítulo 10 |
| Radio (Rádio) | | modelo da lista do Hamlib |
| Porta COM del CAT (Porta COM do CAT) | | só para porta COM/USB |
| Indirizzo IP della radio (Endereço IP do rádio) | | só para a rede LAN |
| Porta di rete (Porta de rede) | 0 | 0 = padrão (Icom 50001, Kenwood 60000) |
| Utente della radio (Utilizador do rádio) | | Icom: utilizador do menu Rede do rádio; Kenwood: administrador ou utilizador KNS |
| Password della radio (Palavra-passe do rádio) | | |
| Audio dalla rete (Áudio pela rede) | desligada | receção e transmissão de áudio pela LAN |
| Account Kenwood (Conta Kenwood) | amministratore (administrador) | desmarcada = utilizador registado KNS (o TS-990S tem uma só conta) |
| Velocità (Velocidade) | 19200 | baud da porta CAT |
| Porta condivisa (ponte interno) (Porta partilhada (ponte interna)) | ligada | necessária quando CAT, PTT e manipulação estão na mesma porta |
| Indirizzo rigctld (Endereço rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Pasta do Hamlib) | vazia | vazia = libhamlib na pasta do programa e nos caminhos padrão |
| DATA significa | secondo il contest (conforme o concurso) | o que quer dizer o modo DATA do rádio: conforme o concurso, RTTY ou SSB (capítulo 10) |
| Se il CAT cade (Se o CAT cair) | ligado | frequência a vermelho, confirmação da banda no primeiro QSO e QSO marcados para rever (capítulo 10) |

**Tasto Invio** (Tecla Enter) (capítulo 5)

| Caixa | Predefinição | O que faz |
|---|---|---|
| Con Invio (Com Enter) | ESM | ESM como no N1MM, ou estilo CT/QARTest |
| Scrittura libera (Escrita livre) | desligado | todo o QSO no campo do indicativo, por qualquer ordem (capítulo 5) |
| Con Spazio (Com Espaço) | desligado | o Espaço salta os reportes já escritos (59, 599); Tab passa sempre por todos os campos |
| Run/S&P automatico (Run/S&P automático) | ligado | F1 põe em RUN, ao rodar o VFO para fora do CQ passa-se a S&P; só em HF |
| Cambio di stazione in S&P (Mudança de estação em S&P) | ligado | ao rodar o VFO o indicativo ainda não chamado retira-se do campo; só em HF, acima de 300 Hz em CW e RTTY e de 1 kHz em fonia |
| Paese sconosciuto (País desconhecido) | ligado | avisa se o cty.dat não conhecer o indicativo |
| Con e senza /P (Com e sem /P) | ligado | avisa se a estação já estiver no log com ou sem /P, /QRP, /M, /A |
| Manca un pezzo (Falta uma parte) | ligado | com o ESM em RUN, nos concursos com locator, o Enter pede só o que falta: LOC? ou NR? |
| Doppi in RUN (Duplicados em RUN) | ligado | com o ESM o Enter trabalha também os duplicados; desligado, envia a tecla com «QSO B4» (por predefinição F7) |
| Modo o banda non ammessi (Modo ou banda não admitidos) | ligado | aviso por baixo dos campos, conforme a banda em uso; o QSO regista-se na mesma |
| Fine della gara (Fim da prova) | ligado | contagem nos últimos 15 minutos; os QSO feitos depois valem 0 |
| QSO a metà in VHF (QSO a meio em VHF) | ligado | de 50 MHz para cima Alt+A põe-nos na lista «Da finire» (Por terminar) |
| Operatori in gruppo (Operadores em grupo) | ligado | no IAC, a linha «Operatore» (Operador) por baixo dos campos e as estações a refazer (capítulo 12) |
| Locatore mai sentito (Locator nunca ouvido) | ligado | marca os QSO com o locator proposto e não confirmado |
| Locatore e paese (Locator e país) | ligado | avisa se nesse quadrado não se conhecerem estações desse país; não nos concursos via Lua |
| Nominativi in attesa in CW (Indicativos em espera em CW) | desligado | em RUN, com um indicativo em espera, o Enter fecha o QSO e chama o seguinte numa só mensagem |
| QSO incompleto | avisa que o QSO não é válido | com Ctrl+Enter: pergunta, ou então guarda e gasta o número |

**Trasmissione** (Transmissão)

| Caixa | Predefinição | O que faz |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Atraso PTT → CW (ms)) | 50 | 0–1000; muda-se por banda na Tabella per banda (Tabela por banda) |
| Ritardo PTT → RTTY (ms) (Atraso PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (Cauda do PTT (ms)) | 30 | 0–2000; muda-se por banda na Tabella per banda (Tabela por banda) |
| Trasmissione letta dalla radio (Transmissão lida do rádio) | ligada | pergunta ao rádio se está a transmitir, mesmo com o PTT do microfone ou o pedal; desligue-a se o rádio aparecer sempre em transmissão |
| IC-9700: MAIN e SUB | ligado | log, números e rotor ficam no MAIN (capítulo 10); desligado, seguem o recetor escolhido no rádio |
| Tempo massimo di trasmissione (s) (Tempo máximo de transmissão (s)) | 120 | 0–3600; interrompe mensagens e PTT do programa que ficaram no ar. 0 = sem limite, abaixo de 15 vale 15 (capítulo 10) |
| Porta PTT (DTR/RTS) (Porta PTT (DTR/RTS)) | vazia | capítulo 10 |
| Manipolazione CW (Manipulação CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer | vazia | vazia = porta do PTT se o PTT estiver em DTR/RTS de outra porta (interface de duas linhas: DTR = CW, RTS = PTT), caso contrário porta do CAT |
| Velocità CW (WPM) (Velocidade CW (WPM)) | 28 | 10–60; depois muda-se com PgUp/PgDn |
| Peso del CW (Peso do CW) | 50 | 25–75 |
| Audio e PTT via TCI (Áudio e PTT via TCI) | desligada | SunSDR / ExpertSDR: mensagens de voz, AFSK e TUNE em RTTY via TCI, PTT incluído |
| Indirizzo TCI (host:porta) (Endereço TCI (host:porta)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (segundos)) | 5 | 1–60 |
| Numeri tagliati in CW (Números abreviados em CW) | solo 5NN (só 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» no número de série enviado (p. ex. 001 → TT1) |
| Trasmissione RTTY (Transmissão RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK | vazia | capítulo 8 |
| Tono mark (Hz) (Tom mark (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Transverter**: Beacon (Baliza) (ligado por predefinição), o botão **Tabella per banda…** (Tabela por banda…) (transverter, amplificador, tempos do PTT e pré-amplificador de cada banda), SDR na IF do rádio e o transverter do SDR: capítulo 10.

**Filtri della radio** (Filtros do rádio)

| Caixa | Predefinição | O que faz |
|---|---|---|
| Filtro per ogni modo (Filtro para cada modo) | ligado | a cada mudança de modo o rádio assume o filtro desse modo |
| CW, stretto / largo (Hz) (CW, estreito / largo (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, estreito / largo (Hz)) | 250 / 500 | 200–3000, em torno dos tons |
| SSB, stretto / largo (Hz) (SSB, estreito / largo (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Receção CW)

| Caixa | Predefinição | O que faz |
|---|---|---|
| Decodificatore CW (Descodificador CW) | ligado | texto CW a partir da entrada de áudio |
| DeepCW | ligado onde existe | a cinzento se faltarem o modelo ou o ONNX Runtime (pacote Windows 7) |
| Numeri abbreviati (Números abreviados) | ligado | no número de série recebido N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filtro CW do rádio (Hz)) | 500 | largura usada quando o rádio não comunica a sua: o descodificador procura aí e a cascata mostra-a |
| Pitch CW (Hz) (Tom CW (Hz)) | 600 | tom do CW em receção definido no rádio |
| Nominativo dal decodificatore (Indicativo do descodificador) | ligado | em S&P o indicativo reconhecido vai sozinho para o campo vazio; em RUN é só proposto |
| Decodifica guidata da MASTER.SCP e call history (Descodificação guiada pelo MASTER.SCP e pela call history) | ligado | indicativos do descodificador e dos skimmers (CW e RTTY) comparados com MASTER.SCP, call history, log e band map; incertos com «?», texto recebido nunca reescrito |
| Skimmer audio (banda passante del ricevitore) (Skimmer de áudio (banda passante do recetor)) | ligado | descodifica juntos todos os CW dentro do filtro do rádio e põe-nos na band map (SKM) |
| Canali dello skimmer audio (Canais do skimmer de áudio) | 8 | sinais descodificados em conjunto (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR mínimo do skimmer de áudio) | 10 | 4–30; mais baixo = mais sinais fracos mas mais erros |

**Audio** (Áudio): **Ingresso (dalla radio)** (Entrada (do rádio)) e **Uscita (verso la radio)** (Saída (para o rádio)), por predefinição as placas predefinidas. Depois a **redução de ruído em SSB** (RNNoise, desligada por predefinição), a **Uscita per l'ascolto** (Saída para a escuta: os auscultadores ou altifalantes **do PC**; o áudio limpo só se ouve aí, não no rádio; para a reescuta tem de ser escolhida), a **Miscela** (Mistura, 70 %) e a **Riserva audio** (Reserva de áudio, 30 ms), a **Riascolto degli ultimi 30 secondi** (Reescuta dos últimos 30 segundos, desligada por predefinição) e o **Registratore dei QSO** (Gravador de QSO): capítulo 9.

**Schermo** (Ecrã): **Disegno software** (Desenho por software) para janela preta, cintilação ou bloqueios com controladores de vídeo antigos; aplica-se a partir do próximo arranque.

**Amplificatore** (Amplificador): Modello (Modelo), Porta COM dell'ampli (Porta COM do amplificador), Velocità (Velocidade) (0 = padrão do modelo), Indirizzo IP (Endereço IP) (amplificador em rede; vazio = porta COM), Porta di rete (Porta de rede) (0 = padrão), Banda automatica (Banda automática) (ligada por predefinição), Pannello SPE Expert (Painel SPE Expert) (ligado por predefinição).

**SO2R (dispositivo OTRSP)** (SO2R, dispositivo OTRSP): Dispositivo (predefinido nenhum), Porta COM del dispositivo (Porta COM do dispositivo), Velocità (Velocidade, 9600), Cuffie (Auscultadores; predefinido só o rádio com o foco), Banda al dispositivo (Banda para o dispositivo, desligada) e o botão **Prova manuale…** (Teste manual…). Pormenores no capítulo 10, «SO2R: dispositivo OTRSP».

**Rotores de antena**: janela à parte (**Definições › Rotores de antena…**), com o separador Opções (rotação automática, aviso fora do feixe, setores proibidos a vermelho) e quatro separadores Rotor (capítulo 10).

### Rete (Rede)

| Secção | Caixas |
|---|---|
| Cluster / RBN / skimmer | Cluster (lista ou endereço próprio), Indirizzo tuo n. 1 e n. 2 (Endereço próprio n.º 1 e n.º 2), Connetti all'avvio (Ligar no arranque) |
| Band map | ordem, espaços livres com cor e distâncias; Tieni gli spot scritti da persone (Manter os spots escritos por pessoas) (30 minutos) e Tieni gli spot automatici (Manter os spots automáticos) (30 minutos), de 5 a 240; distância do CQ a partir de 50 MHz, de uma voz fraca (3000 Hz) e de uma fortíssima (10000 Hz); Frequenza di chiamata (Frequência de chamada) (aviso, ligado); Distanza per «Nascondi oltre… km» (Distância para «Esconder além de… km») (800) (capítulo 11) |
| Altri programmi (Outros programas) | Messaggi UDP come N1MM (Mensagens UDP como o N1MM), Destinazione (Destino) e RadioInfo subito oltre (Hz) (RadioInfo imediato acima de, Hz); WSJT-X / JTDX / MSHV / NBMODES, Da un altro PC (De outro PC) (desligado), Porta UDP, Indirizzo multicast (Endereço multicast) |
| Punteggio online (Pontuação online) | Questo contest (Este concurso), Tutti i contest (Todos os concursos), Ogni (minuti) (A cada (minutos)), contestonlinescore.com com Nominativo e Password COSB (Indicativo e Palavra-passe COSB), contestscope.com, contest.run com Utente e Password (Utilizador e Palavra-passe), Altri server (Outros servidores) com Utente e Password, Ultimo invio (Último envio) e Invia ora (Enviar agora) |
| Aggiornamento automatico (Atualização automática) | Cerca da solo le versioni nuove (Procurar sozinho as versões novas); Versione nuova (Versão nova) (descarregar e instalar quando fechar o programa); Questa installazione (Esta instalação): tipo, última verificação e eventual comando à mão (capítulo 2) |
| Backup (Cópia de segurança) | Cartella di copia (Pasta de cópia); Senza cartella (Sem pasta) (propô-la quando abro um concurso novo); Log di una versione più nuova (Log de uma versão mais recente) (aviso, ligado) |
| Club Log | Invia i QSO (Enviar os QSO), Anche nei contest (Também nos concursos), E-mail, Password, Nominativo del log (Indicativo do log), Chiave API (Chave API) |
| QRZ.com | Cerca i nominativi (Procurar os indicativos), Utente (Utilizador), Password, Invia i QSO al logbook (Enviar os QSO para o logbook), Anche nei contest (Também nos concursos), Chiave API del logbook (Chave API do logbook) |
| QLog | Invia i QSO a QLog (Enviar os QSO para o QLog), Metodo (Método: Database ou UDP), File qlog.db (Ficheiro qlog.db) e Sfoglia (Procurar), Copia di sicurezza (Cópia de segurança), Schemi più recenti (Esquemas mais recentes), Indirizzo UDP di QLog (Endereço UDP do QLog), Prova (Testar) |
| Multi-operatore (Multioperador) | Collega più postazioni (Ligar vários postos), Questa postazione (Este posto), Nome, Indirizzo della principale (Endereço do principal), Porta TCP, Parola segreta (Palavra secreta), PC di fiducia (PC de confiança), Regole di trasmissione (Regras de transmissão), Trasmettitore (Transmissor); Rete caduta (Rede em baixo) (faixa em cima, ligada); TX VIETATO (TX PROIBIDO) (painel vermelho por cima do log, ligado); CQ automatico e QSO degli altri (CQ automático e QSO dos outros) (ligado) |

O significado está nos capítulos 11, 12 e 13.

### Macro e messaggi vocali (Macros e mensagens de voz)

Secções **Macro CW** (Macros CW) e **Macro RTTY** (Macros RTTY) (12 linhas cada; na secção RTTY também **A capo automatico** (Mudança de linha automática)) e **Fonia (SSB)**, cada uma também **in S&P** (em S&P) (opcional: vazio = a mesma mensagem de RUN): capítulos 6 e 9. Com o botão direito sobre um botão F muda-se uma só mensagem.

### Os menus em resumo

| Menu | Opções |
|---|---|
| File (Ficheiro) | Novo concurso, Abrir log, Log de estação, Abrir pasta dos logs; **Esporta** (Exportar: Cabrillo, ADIF, EDI, CSV, etiquetas QSL, resumo); **Importa** (Importar: log Cabrillo, ADIF ou EDI, definição N1MM, macros N1MM); Enviar os QSO para LoTW e QRZ; Copiar este concurso para o log de estação; Enviar todo o log para o Club Log; Enviar todo o log para o QLog; Preparar os logs EDI para envio; Preparar o Cabrillo para envio; Que categoria?; Verificação do regulamento; Sair (Alt+E); Estatísticas e verificação dos logs |
| Modifica (Editar) | Anular a última alteração ao log (Ctrl+Shift+Z); Editar o QSO selecionado ou o último (Ctrl+Shift+S); Apagar o QSO selecionado (Delete); Não contar / voltar a contar o QSO selecionado (X-QSO); Perguntar antes de eliminar sim/não; Pôr em espera o indicativo escrito (Alt+A); Nota para o QSO em curso (Alt+N); Mudar o reporte recebido (Alt+V); Mudar o reporte enviado (Alt+Shift+V) |
| Visualizza (Ver) | Multiplicadores por banda e por modo (Ctrl+M); Horas de atividade e pausas (Ctrl+O); Evolução do rate (Ctrl+R); Postos em rede e mensagens (Alt+J); Escrever uma mensagem aos postos (Alt+G); Pontuação (Alt+S); Mostrar/ocultar a band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Log em cima e espetro em baixo; Abrir o módulo VHF; Redução de ruído em SSB (Ctrl+Shift+N); Filtro do rádio estreito / largo (Ctrl+Shift+F); Mapa nos concursos VHF sim/não; Linhas do log (todas, últimas 5, 10, 15, 20); Disposição dos painéis; Tipos de letra e tamanho; **Tema** (os seis temas do NBMODES mais Arancione, Verde e Rosso); Aberturas de banda (pelos spots); Onde me ouvem (RBN) |
| Impostazioni (Definições) | Estação; Dados e categoria deste concurso; Operadores, cada um com o seu indicativo; Verificação guiada no primeiro arranque sim/não; Opções novas depois de uma atualização sim/não; Bandas deste posto; Esconder as bandas que este posto não usa sim/não; Abrir sozinho o módulo VHF nos concursos VHF sim/não; Rádio, manipulador e áudio; Rotores de antena; Rede; Macros e mensagens de voz (com o botão para a pasta `voce`); **Banche dati** (Bases de dados: descarregar cty.dat e MASTER.SCP, abrir a pasta `dati`, lista IOTA: página de downloads e pasta, recarregar as bases de dados) |
| Aiuto (Ajuda) | Manual de utilização (Shift+F1; pesquisa no texto Ctrl+F, ocorrência seguinte F3), Manual em PDF, Teclas de atalho (Alt+H); Verificação guiada das definições; Opções novas desta versão; Bandas deste posto; Regulamentos alterados, Verificar agora os regulamentos; Atualizações do programa (Verificar agora, Instalar agora, Voltar à versão anterior, verificação automática, instalação ao fechar, versões de teste); ficheiro de diagnóstico; Informações e créditos; Registo detalhado |

## 16. Atalhos de teclado

| Tecla | O que faz |
|---|---|
| Enter | ESM ou registo estilo CT (capítulo 5); depois de um clique no log volta ao campo do indicativo |
| Ctrl+Enter | regista mesmo que um campo não passe a verificação; com a troca incompleta pergunta (capítulo 5) |
| Espaço, Tab | campo seguinte, incluindo os reportes; com a escrita livre, no indicativo o Espaço separa as partes |
| Shift+Tab | campo anterior |
| Alt+V / Alt+Shift+V | vai para o reporte recebido / enviado, com o segundo algarismo já selecionado |
| Insert | indicativo dele + troca (em fonia F5 + F2); com o campo vazio repete a troca do último QSO |
| + (também do teclado numérico) | estilo CT: F3 (TU) e regista |
| F1–F12 | macros CW/RTTY ou mensagens de voz |
| Esc | para a transmissão (também TUNE e a fila das mensagens de voz), esteja onde estiver o foco |
| Ctrl+F1 / Ctrl+F2 | modo seguinte / anterior entre os do concurso (como no QARTest) |
| Alt+F1 / Alt+F2 | banda seguinte / anterior entre as do concurso e deste posto |
| Alt+F9 / Alt+F10 | velocidade CW −2 / +2 WPM |
| Ctrl+T | tune (só em CW) |
| Ctrl+Home / Ctrl+End | primeiro / último QSO do log |
| Alt+E | sai do programa; durante a prova, em transmissão ou com um QSO escrito a meio pergunta primeiro (**Chiudi** (Fechar) C, **Resta** (Ficar) R) |
| Ctrl+A | faz aparecer ou desaparecer o bandmap / cluster |
| Ctrl+O | horas de atividade e pausas (capítulo 5) |
| Ctrl+B / Ctrl+Shift+B | roda os rotores da banda para a estação / para todos os rotores |
| Ctrl+Shift+F | filtro do rádio estreito / largo em CW, RTTY e SSB (capítulo 10) |
| Ctrl+Shift+N | redução de ruído em SSB (RNNoise) ligada / desligada; ouve-se só nos auscultadores ligados ao PC (capítulo 9) |
| Alt+F3 | spot ao cluster do indicativo no campo; com o campo vazio, do último QSO com a frequência dele, se tiver menos de 10 minutos |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: o próprio indicativo na frequência atual (pede confirmação onde o programa sabe que é proibido; nos outros concursos verifique você) |
| Alt+T | comando ao cluster |
| Alt+N | nota para o QSO em curso (fica no log) |
| Ctrl+Shift+S | edita o QSO selecionado ou o último (número de série enviado) |
| Alt+R / Alt+S / Alt+Z / Alt+M | traz à vista o painel Punti (Pontos) (rate, resumo, zonas, multiplicadores) |
| Ctrl+R | janela «Andamento del rate» (Evolução do rate) (QSO por hora, melhores 60/10 minutos, projeção, objetivo) |
| Ctrl+M | janela dos multiplicadores por banda e por modo |
| Alt+W | limpa a linha de introdução |
| Alt+U | RUN / S&P |
| Ctrl+Q | volta à frequência e ao modo do CQ, em RUN |
| Alt+A | em RUN põe em espera o indicativo escrito e liberta o campo; de 50 MHz para cima, se já lhe respondeu, põe-no entre os QSO por terminar |
| Alt+D | em grupo no IAC, com **Copia dal log precedente** (Copiar do log anterior) aberto: a primeira estação a refazer vai para os campos (capítulo 12) |
| Alt+O / Alt+P / Alt+X | com um aviso do módulo VHF no ecrã, na primeira linha: Ir, Responder, Reagendar, Tentar de novo ou Escrever no chat / esperar 5 minutos (só skeds) / fechar |
| Alt+Y / Alt+Shift+Y | volta a ouvir os últimos 30 segundos recebidos / guarda-os num ficheiro (capítulo 9) |
| Alt+J, Alt+I | multioperador: postos em rede e mensagens, abre e fecha (capítulo 12) |
| Alt+G | multioperador: escreve uma mensagem a todos os postos ou a um só |
| Ctrl+Shift+Z | anula a última alteração ao log |
| Ctrl+Z | sessão QTC (concursos WAE): receção, depois transmissão, depois fechada |
| Alt+Q | janela QTC do WAE: receção, ou envio da série de fora da Europa |
| Shift+Alt+Q | pede «QTC?» em CW ou RTTY |
| Ctrl+K, Alt+K | em CW o teclado CW; em RTTY a caixa de texto livre |
| Ctrl+↑ / Ctrl+↓ | spot anterior / seguinte não duplicado, não incerto e não escondido pelos filtros (passa para S&P; não durante a transmissão) |
| PgUp / PgDn | velocidade CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor para a estação |
| Alt+Shift+L | rotor, caminho longo |
| Delete (no log) | apaga o QSO selecionado, depois de confirmação |
| Alt+H | janela dos atalhos de teclado (também **Aiuto › Tasti rapidi** (Ajuda › Atalhos de teclado)) |

**Comandi nel campo nominativo** (Comandos no campo do indicativo) (como no QARTest: escrevem-se e confirmam-se com Enter):

| Comando | Efeito |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | muda de modo |
| BM | faz aparecer ou desaparecer o bandmap (= Ctrl+A) |
| RPT / NORPT | CQ automático ligado / desligado: com RPT ligado, em RUN, F1 (ou Enter com o campo vazio) inicia o CQ, que se repete sozinho após uma pausa de 3 s a partir do fim da mensagem; para logo que se escreve um indicativo, se mudar de frequência, com Esc, com outra macro, ao passar para S&P, se a mensagem não sair ou com NORPT |
| RPTn | como RPT com uma pausa de n segundos (ex. RPT5), que fica como definição |
| CWABBREV ou CWA | números abreviados no número de série CW, cada comando passa ao passo seguinte: nenhum → 0 = T → 0 = T e 9 = N |
| NOCWABBREV ou NOCWA | número de série CW com algarismos (599 continua 5NN) |
| LEADINGZERO ou LZ / NOLEADINGZERO ou NOLZ | número de série CW com ou sem zeros à esquerda (001 / 1) |
| IMPORTCAB | importa um log Cabrillo, ADIF ou EDI |
| RUN / MULT | este PC é RUN (TX1) ou MULT (TX2); com um só PC vale para os QSO que se seguem, se a categoria tiver dois sinais |
| OPON | muda o operador atual (vai para os QSO, também para os do WSJT-X); ao abrir outro log volta-se ao da estação. No IAC escolhe o operador do grupo, que traz o seu indicativo |
| CLEARLOG | apaga todos os QSO e os QTC do log, depois de escrever CANCELLA para confirmar. Primeiro faz uma cópia ao lado do log (ficam as últimas 5): se a cópia falhar, não apaga nada. Em multioperador só a partir do posto principal |
| SAVELOGX | cópia do log na raiz da unidade X (só Windows), ex. SAVELOGE; se falhar, di-lo |
| um número | QSY: frequência em kHz (ou só os kHz dentro da banda atual) |

| Rato | Onde | O que faz |
|---|---|---|
| clique / botão direito | botão do modo | modo seguinte (em HF também RTTY) / todos os modos |
| botão direito | botão F | abre a macro dessa tecla, na série em uso (RUN ou S&P) |
| clique | banda na faixa | QSY para essa banda |
| clique / Ctrl+clique | estado do amplificador | OPER/STBY / reposição dos alarmes |
| botão direito | estado do amplificador (SPE Expert) | painel do Expert |
| duplo clique | linha do log | edita o QSO |
| clique / botão direito | estação entre os QSO «Da finire» (Por terminar) | repõe frequência, modo e campos / roda a antena ou retira-a |
| clique / botão direito | «↺ 30 s» na barra inferior | volta a ouvir os últimos 30 segundos / guarda-os num ficheiro |
| clique | indicativo no Check partial | para o campo do indicativo |
| clique | spot | QSY, modo do spot, indicativo, S&P; um segundo clique num spot «UP 2» liga o split |
| clique | marca «CQ» na band map | volta ao CQ, como Ctrl+Q |
| clique / Shift+clique / botão direito | Testo ricevuto (Texto recebido) | indicativo / troca / letras ↔ algarismos |
| Ctrl+clique | indicativo no Testo ricevuto (Texto recebido) (CW e RTTY) | em espera (capítulo 5) |
| botão direito | Texto recebido em CW, ou longe das palavras em RTTY | menu «Apagar o texto» |
| botão direito | bandmap | remove o spot sob o rato, os da banda ou todos; «… è di…» (… é de…) |
| botão direito | linha do log | edita o QSO |
| Ctrl+botão direito | linha do log | menu desse QSO: editar, não contar, apagar, «… è di…» (… é de…), voltar a ouvir; e linhas à vista |
| botão direito | parte vazia do log | linhas à vista; para o QSO selecionado: editar, não contar, apagar, «… è di…» (… é de…), voltar a ouvir |
| clique em − e +, roda | velocidade CW ao lado de TUNE | ±1 WPM |
| clique, roda | cascatas | capítulos 7 e 8 |

## 17. Regulamentos: verificação mensal e concursos incluídos

### Concursos incluídos

As definições são 435 ficheiros JSON em `data/contests/`; a lista completa, com código Cabrillo, modos e estado das regras, está em `docs/CONTEST.md`. Cada definição vem do regulamento oficial; as marcadas «da verificare» (a verificar) (cerca de cinquenta) devem ser comparadas com o regulamento antes da prova. As listas dos valores admitidos (províncias, estados, secções, condados…) estão em `data/lists/`; na mesma pasta podem acrescentar-se os ficheiros `.sec` do N1MM e `.mlt` do QARTest.

### Verificação mensal

Uma vez por mês, dois minutos depois do arranque e sem incomodar, o programa descarrega as páginas oficiais dos regulamentos (301 concursos têm o endereço) e compara-as com a vez anterior. A primeira verificação só regista a situação de partida.

- **Aiuto › Controlla adesso i regolamenti** (Ajuda › Verificar agora os regulamentos): verificação imediata (alguns minutos).
- **Aiuto › Regolamenti cambiati…** (Ajuda › Regulamentos alterados…): data da última verificação e os concursos cuja página mudou; um clique numa linha abre a página oficial. Volte a verificar o regulamento e, se necessário, pontos e multiplicadores.

Se houver regulamentos alterados, uma mensagem na barra inferior indica-o.

## 18. Problemas e ficheiros de diagnóstico

### Erros

Um erro inesperado não fecha o programa: a transmissão para, aparece o aviso **Errore imprevisto** (Erro inesperado) com o motivo e continua-se.

Os erros são escritos em `errori.log` na pasta `diagnosi` do perfil (**Aiuto › Apri cartella della diagnosi** (Ajuda › Abrir pasta de diagnóstico)). Acima de 2 MB o ficheiro passa a `errori.log.1` e abre-se um novo.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Ajuda › Criar ficheiro de diagnóstico (para enviar aos programadores)…) guarda um zip onde escolher, com:

- `sistema.txt`: versão, sistema, processadores, AVX2, áudio, DeepRTTY, DeepCW, concurso, QSO, bases de dados, rádio;
- `errori.log` (e `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: as definições sem palavras-passe, chaves, e-mails, utilizadores e endereços.

Nada é enviado sozinho: o zip é enviado por si, se quiser.

### Registo detalhado

**Aiuto › Registro dettagliato › Acceso** (Ajuda › Registo detalhado › Ligado) escreve em `dettaglio.log` (pasta `diagnosi`) o que o programa faz, com tempos e erros. Vem desligado: ligue-o, repita o problema e crie o ficheiro de diagnóstico. No mesmo menu escolhe os assuntos (rádio, áudio, rede, panadapter, concurso) e apaga o registo.

O tópico **Todos os spots e a band map** escreve cada linha do cluster, os spots rejeitados com o motivo, as estações movidas, as marcas SSB? e os cliques. São muitas linhas: se não forem precisas, desligue-o.

As horas estão em UTC e as linhas iguais e próximas são contadas. Ficam no máximo 4 ficheiros de 5 MB. As palavras-passe, chaves e e-mails são retirados e o locator é encurtado para 6 caracteres; ficam os indicativos e as mensagens transmitidas.

Se o programa não abrir, inicie-o com `--verboso`: regista tudo desde o primeiro instante, só dessa vez. O módulo VHF escreve em `dettaglio-vhf.log`.

### Problemas frequentes

| Problema | O que fazer |
|---|---|
| «il PTT non è pronto» (o PTT não está pronto) | a porta do PTT não existe ou o rádio não responde: verifique o cabo e **PTT** em Impostazioni › Radio (Definições › Rádio). Na mensagem seguinte o programa tenta de novo |
| «Hamlib non trovata» (Hamlib não encontrado) | Windows: o Hamlib está no pacote; Linux: instale `libhamlib4`; macOS: Hamlib do Homebrew; ou então indique a **Cartella di Hamlib** (Pasta do Hamlib) |
| «La porta del CAT è aperta da Hamlib» (A porta do CAT está aberta pelo Hamlib) | ligue **Porta condivisa (ponte interno)** (Porta partilhada (ponte interna)) para usar DTR/RTS na mesma porta |
| «CAT perso» (CAT perdido), frequência a vermelho | o rádio não responde: verifique cabo, alimentação e porta. O log continua; confirme a banda no primeiro QSO (capítulo 10) |
| «PTT non rilasciato: controlla la radio» (PTT não solto: verifique o rádio) | veja se o rádio ainda está em transmissão e, se for preciso, desligue-o; Esc tenta de novo. Muitas vezes é radiofrequência no cabo USB (capítulo 10) |
| a porta série não abre em Linux | acrescente o utilizador ao grupo `dialout` |
| o RTTY em FSK não transmite | verifique a porta e a linha FSK, ou escolha AFSK |
| «WSJT-X non collegato» (WSJT-X não ligado) | a porta 2237 está a ser usada por outro programa: use o endereço multicast 224.0.0.1 |
| descodificador CW não disponível | a entrada de áudio pode estar ocupada: o programa tenta 5 vezes; verifique a **Ingresso** (Entrada) de áudio |
| janela preta, cintilação, bloqueios | **Disegno software** (Desenho por software) em Radio, keyer e audio; ou arranque com `--render=software` (ou `--render=wgl` para OpenGL) |
| o PC fica lento com o descodificador C | o modo leve arranca sozinho nos PC sem AVX2 com 1–2 processadores; a variável `YA_DEEPRTTY=low` força-o, `full` retira-o |
| «Nessuna banca dati» (Nenhuma base de dados) | copie Master.dta, MASTER.SCP ou a call history para a pasta `dati`, ou descarregue o MASTER.SCP a partir do menu |
| «Cluster non collegato» (Cluster não ligado) | escolha um nó e ligue **Connetti all'avvio** (Ligar no arranque); é necessário o indicativo em Stazione (Estação) |

### Testes sem rádio

As variáveis de ambiente `YA_RTTY_WAV` e `YA_CW_WAV`, com o caminho de um ficheiro WAV, fazem de áudio do rádio, em tempo real e em repetição: servem para testar os descodificadores RTTY e CW sem rádio.

## 19. Licença e créditos

O YA-CONTEST é software livre: GNU General Public License v3.0 ou posterior (ficheiro `LICENSE`). Sem qualquer garantia. Autor: IC8TEM.

| Parte | Créditos |
|---|---|
| Motor RTTY | IonoTTY de OK2ZAW (GPL-3) |
| Descodificador C | DeepRTTY de e04, executado como no IonoSpotter |
| Descodificador e cascata CW | CWKey de IZ0JNY (GPL-3), codesenvolvimento IC8TEM; paleta do IP-TRX-CTRL de IC8TEM |
| DeepCW | rede de e04 (deepcw-engine, MIT), adaptação para C# de IZ0JNY, com ONNX Runtime (MIT, Microsoft) |
| CAT e rotores | Hamlib (LGPL-2.1) |
| Rotores e CALL3 | ideias e controladores do YA-ROT de IC8TEM |
| Icom em rede | adaptação do wfview (GPL-3), por sua vez baseado no kappanhang (HA2NON, ES1AKOS, W6EL) |
| Espetro Kenwood e Yaesu | manuais de comandos Kenwood; formatos (apenas os dados) do wfview e do n1mm-scope-bridge de N0RC (GPL-3), Yaesu_ACC_Spectrum de MM5AGM (GPL-3), open890 e ts890-n1mm-spectrum de G4IVV (MIT) |
| Estação remota IP-TRX-CTRL | protocolo, cifragem, emparelhamento, codec e espetro Icom retomados do IP-TRX-CTRL de IC8TEM (AGPL-3.0, reutilizado pelo autor no YA-CONTEST sob GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), a partir do libopus da Xiph.Org e outros |
| Italab | do PC Controller 1K de IC8TEM |
| Agradecimentos | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Áudio | miniaudio |
| Redução de ruído em SSB | RNNoise 0.1.1 de Jean-Marc Valin, Xiph.Org e Mozilla (BSD-3-Clause, ficheiro `RNNOISE-BSD.txt`) |
| Países | cty.dat de AD1C (country-files.com) |
| Zonas CQ e ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa das estatísticas | costas e fronteiras Natural Earth (domínio público); estilo do mapa e call areas do YA-PROP de IC8TEM (GPL-3), áreas obtidas do site de Tim Makins EI8IC |
| Envio para o QLog | formato da base de dados e das mensagens UDP obtido do código do QLog de OK1MLG (GPL-3) |
| Interface | Avalonia (MIT); tipos de letra Inter e Roboto Mono (SIL Open Font License) |
| Ideias para o RTTY | MMTTY (AFC, ATC, cascata), 2Tone de G3YYD (raised cosine, silenciamento de um tom, Repeat Match) |
| Mensagens de voz | como o WavPTT |
| Módulo VHF | chat ON4KST e aircraft scatter do NBMODES-IC8TEM (GPL-3, IC8TEM); formato do protocolo ON4KST do KST4Contest de DO5AMF (GPL-3); formato UDP do AirScout de DL2ALF; bandas a partir do nome no chat, ideia e exemplos do wtKST de DL2ALF e DL8AAU (GPL-3); terreno Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspiração | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Regras dos concursos | dos regulamentos oficiais dos organizadores |

**Aiuto › Informazioni e crediti** (Ajuda › Informações e créditos) mostra a versão e os créditos dentro do programa.

## 20. Módulo VHF: chat ON4KST e aircraft scatter

O módulo VHF é um segundo programa, **YA-CONTEST-VHF**, pensado para um segundo ecrã durante os concursos VHF/UHF. Instala-se juntamente com o YA-CONTEST (no menu Iniciar: «YA-CONTEST VHF») mas só arranca se o YA-CONTEST já estiver em execução: caso contrário mostra um aviso e fecha-se. Abre-se só um de cada vez: ao abri-lo de novo, um aviso diz-lhe que já existe um. Assim o programa principal continua leve. Nos concursos VHF que usam uma das bandas deste posto abre-se sozinho, sem tomar o teclado, e fecha-se juntamente com o programa. Nos concursos que têm também bandas HF só se abre quando o rádio vai para uma dessas bandas de 50 MHz para cima. Se for você a fechá-lo, não volta enquanto não mudar de concurso. Abre-se também em **Visualizza › Apri il modulo VHF** (Ver › Abrir o módulo VHF); desliga-se em **Impostazioni › Modulo VHF da solo nei contest VHF** (Definições › Abrir sozinho o módulo VHF nos concursos VHF).

> ℹ Nota: A ligação entre os dois programas é local (127.0.0.1, porta 12071). Ativa-se em **Impostazioni › Rete… › Collegamento modulo VHF** (Definições › Rede… › Ligação do módulo VHF) (ligada por predefinição).

### O que recebe do YA-CONTEST

- o seu indicativo e o seu locator, o concurso e as suas bandas;
- o log: com quem já contactou e em que bandas;
- a banda do rádio;
- o indicativo que está a escrever no campo: se estiver no chat, passa a ser a estação escolhida.

A partir do módulo pode enviar ao YA-CONTEST o indicativo escolhido (**Metti nel campo** (Pôr no campo), ou duplo clique no utilizador) e rodar o rotor para ele (**Gira il rotore** (Rodar o rotor)); a partir dos skeds também a frequência e o modo (ver **Sked** mais abaixo). O locator entra como proposto, a confirmar. Se nos campos houver um QSO completo não registado, o primeiro comando avisa e o segundo avança; em transmissão o comando não é executado.

### Assistente do módulo VHF

**Procedura guidata** (Assistente), ao lado de **Impostazioni…** (Definições…), configura o módulo uma página de cada vez: ligação, chat, avisos, aviões, antena, ronda de escuta, terreno e tropo, panadapter, funções opcionais. Mostra só as páginas úteis às bandas do concurso e aos aparelhos ligados; **Mostra tutto** (Mostrar tudo) mostra-as todas.

- **Avanti** (Seguinte) confirma e guarda a página; **Salta** (Saltar) deixa-a como estava.
- **Finisci dopo** (Acabar depois) (ou Esc) sai e mantém o que confirmou; **Annulla** (Cancelar) repõe tudo como estava.
- **Prova la chat** (Testar o chat) e **Prova le fonti** (Testar as fontes) só arrancam com o clique.
- Da primeira vez uma linha em cima propõe-no, nunca durante um concurso: **Comincia** (Começar) abre-o, **Togli questa riga** (Retirar esta linha) retira-a para sempre.

### Chat ON4KST

É preciso uma conta em on4kst.org (indicativo e palavra-passe). Escreva-os na **Procedura guidata** (Assistente) ou nas **Impostazioni…** (Definições…) do módulo; a palavra-passe viaja em claro, por isso use uma só para o chat. A sala é escolhida automaticamente conforme a banda (50/70 MHz, 144/432 MHz, micro-ondas…) ou à mão, e está sempre escrita na barra de estado. Se mudar de banda e for precisa outra, aparece **Passa a …** (Passar a …): só se muda se o premir.

- À esquerda as mensagens: a laranja as dirigidas a si, a amarelo as da estação escolhida, a cinzento as suas.
- À direita os utilizadores com locator, distância IARU em km, azimute, próxima janela de aircraft scatter (✈) e bandas já contactadas. A **verde** quem falta contactar na banda atual, a **cinzento** quem já foi contactado; em itálico os ausentes. **Nascondi già collegati** (Ocultar já contactados) retira-os da lista. Muitos escrevem as bandas no nome («Ronny 2m-9cm», «23/13/6/3», «SWL»): o módulo mostra-as depois de um «+», e a **azul-claro** quem declara só outras bandas. Por cima da lista escolhe-se a ordem (indicativo, azimute, distância), a distância máxima em km, **Nascondi assenti** (Ocultar ausentes) e **Solo questa banda** (Só esta banda); quem não declara bandas fica sempre na lista.
- **Enter** envia a mensagem; com **Diretto a …** (Direto a …) ligado passa a ser um «/cq INDICATIVO …» só para a estação escrita ali ao lado. Esse indicativo muda-o você ao escolher uma estação; enquanto escreve não muda sozinho, nem que no YA-CONTEST ponha outro indicativo no campo.
- Os **botões das mensagens prontas** (Sked ora (Sked agora), Ti chiamo (Chamo-te), Aspetta (Espera), Grazie (Obrigado)…) escrevem o texto na linha: relê-o e envia-o você. Alteram-se em **Impostazioni…** (Definições…), uma por linha, «scritta | testo» (etiqueta | texto), no máximo 12; no texto valem `{CALL}`, `{FREQ}`, `{MODE}`, `{TIME}` e `{TIME+10}`. Lista vazia = nenhum botão.
- Em concurso, se na mensagem houver os dados do QSO (reporte com número ou locator), um aviso di-lo, porque muitos regulamentos proíbem passá-los no chat; para a enviar é preciso um segundo Enter.
- Se estiver a ler as mensagens antigas, a lista não se desloca: **↓ N nuovi** (↓ N novas) leva ao fim.
- Quando alguém lhe escreve, ou o chat cai, aparece uma faixa amarela também no YA-CONTEST: **Rispondi** (Responder) (Alt+O) prepara a resposta. Se na caixa já houver uma mensagem para outra estação, fica lá, e o módulo di-lo: envie-a ou apague-a, e depois responda.

> ⚠ Atenção: O módulo nunca escreve no chat sozinho: cada mensagem parte de si.

### Sked

Por baixo dos utilizadores está o painel **Sked**. O módulo lê as mensagens entre si e outra estação (diretas, ou públicas com o seu indicativo) e reconhece as propostas de sked com frequência e hora, por exemplo «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Entende as palavras dos skeds (propostas, confirmações, «obrigado pelo QSO», desistências, «daqui a 5 minutos», «agora») em inglês, italiano, alemão (também suíço, austríaco e luxemburguês), francês (também belga), neerlandês/flamengo, dinamarquês, sueco, norueguês, islandês, finlandês, estónio, letão, lituano, polaco, checo, eslovaco, esloveno, croata, sérvio, bósnio, montenegrino, macedónio, búlgaro, russo, ucraniano, bielorrusso, romeno, húngaro, albanês, grego, turco, espanhol, catalão, galego, basco, português, maltês, irlandês, galês, georgiano e arménio (também escritos em letras latinas e sem acentos). Para cada sked: hora UTC, indicativo, locator (da mensagem ou da lista de utilizadores), frequência, banda, modo e estado.

| Estado | Quando |
|---|---|
| proposto (proposto) | uma das duas estações propôs frequência e hora |
| confermato (confirmado) | chegou um «ok», «cfm», «rr», «va bene»… (também na mesma mensagem da proposta) |
| fatto (feito) | o QSO com essa estação nessa banda está no log do YA-CONTEST, ou na chat chegou «tnx qso» |
| scaduto (expirado) | passaram 15 minutos da hora marcada sem QSO |
| annullato (cancelado) | um dos dois desistiu no chat |

- Três minutos antes (altera-se em **Impostazioni…** (Definições…)) e à hora aparece uma faixa amarela, aqui e no YA-CONTEST, que fica até responder: **Vai** (Ir) (Alt+O), **Aspetta** (Esperar) 2, 5 (Alt+P) ou 10 minutos, ou então ✕ (Alt+X). A linha do sked fica **laranja**, e à hora **violeta** durante dois minutos. Com **Suono** (Som) ouve-se também o som de aviso do sistema.
- Avisam os skeds confirmados e as propostas dos outros, não os seus convites sem resposta: esses ficam a amarelo e retiram-se 5 minutos depois da hora.
- Aparece também um aviso se dois skeds estiverem a menos de 5 minutos, ou se ao fim de 5 minutos o QSO não existir: **Sposta …** (Reagendar …) e **Riprova…** (Tentar de novo…) preparam a mensagem, quem a envia é você.
- **Vai** (Ir; ou duplo clique na linha, ou Enter): o YA-CONTEST vai para a frequência do sked (a verdadeira: do transverter trata o programa), põe o modo, o indicativo e o locator no campo e, com **Gira il rotore** (Rodar o rotor) ativo e um rotor configurado, roda a antena para a estação. **Shift+clique** em Vai (ou a opção do menu do botão direito) roda pelo percurso longo. Em transmissão **Vai** não faz nada e o aviso fica.
- **Nuovo…** (Novo…), **Modifica…** (Editar…) e **Elimina** (Eliminar; ou a tecla Canc) servem para os skeds combinados de viva voz, por telefone ou noutra chat. Com o botão direito também pode mudar o estado.
- Os skeds são guardados por sessão, na pasta `sked` do perfil: ao reabrir o mesmo log encontra a lista.

> ℹ Nota: O reconhecimento é prudente: uma mensagem sem frequência dentro das bandas do concurso, ou sem uma hora ou uma palavra de sked (sked, QRV, pse, try, ok…), não cria nada. Se faltar um sked, acrescente-o com **Nuovo…** (Novo…).

### Aircraft scatter

Escolhida uma estação, o módulo procura os aviões que nos próximos 15 minutos passam acima do horizonte rádio de ambas, perto do percurso (corredor de 25 km). Para cada um mostra o início, a duração, o voo, o nível de voo, a distância ao percurso e a elevação vista de si e do DX. A violeta as janelas abertas agora, a vermelho as que abrem dentro de 3 minutos. **Testo AS in chat** (Texto AS no chat) prepara uma mensagem com a hora da reflexão mais forte entre 2 e 15 minutos, para reler e enviar; a linha **Da proporre** (A propor) diz que avião e a que horas.

**Aviso da reflexão.** Um minuto antes da reflexão mais forte para a estação escolhida aparece um aviso, sem som: **Scrivi in chat…** (Escrever no chat…) (Alt+O) prepara a mensagem. A antena e o rádio não se movem. Desliga-se em **Impostazioni…** (Definições…), secção **Avvisi** (Avisos).

**Zona forte** diz durante quantos segundos o avião passa muito perto da linha entre as duas estações, onde a reflexão é muito mais forte: a meio de um percurso de 650 km são cerca de 5 km para cada lado em 144 MHz e 1,7 km em 432 MHz. **Riflessi laterali (beta)**, a ligar nas definições, serve quando um monte fecha a linha direta: lista os aviões fora da linha vistos pelas duas estações. Têm ambos de apontar para o avião, não para a outra estação; um clique na linha roda a sua antena. A perda tem duas estimativas, uma otimista e uma prudente, porque ainda faltam medições. Os montes só contam com o terreno Copernicus; com o AirScout ativo a lista não aparece.

**Rain scatter e FM.** Em micro-ondas, quando o sinal se reflete na chuva, a voz em SSB chega muitas vezes empastada: em FM normalmente percebe-se melhor. O regulamento da IARU Região 1 admite CW, SSB e FM; outros concursos limitam a FM a algumas bandas, e o programa avisa só onde não é admitida (no Contest Romagna vale de 10 GHz para cima). O reporte de um sinal refletido pode terminar com «s», por exemplo 59s; com «a» se chegar via aurora.

As fontes dos aviões, tentadas por esta ordem:

| Fonte | O que é preciso |
|---|---|
| servidor VRS (Virtual Radar Server) | endereço, utilizador e palavra-passe; **Importa il file .feed di AirScout** (Importar o ficheiro .feed do AirScout) lê-os do ficheiro que já usa com o AirScout |
| airplanes.live | uma chave API (hoje os planos são pagos) |
| adsb.fi | nada: dados abertos, só para uso pessoal |
| OpenSky | client_id e client_secret da sua conta; os pedidos consomem créditos diários |

As credenciais ficam no ficheiro `modulo-vhf.json` do seu perfil, neste computador: não vão parar aos logs nem aos ficheiros de diagnóstico.

### AirScout

Se usa o AirScout de DL2ALF, ative o servidor dele nas opções do AirScout (UDP, porta 9872): o módulo pede-lhe o percurso até à estação escolhida e mostra os aviões mais próximos com o seu «potencial» (100 = útil agora, 50 = pode vir a ser). **Mostra in AirScout** (Mostrar no AirScout) abre o percurso no mapa dele. Se o AirScout não responder durante 30 segundos, o módulo usa o cálculo interno.

### Terreno (Copernicus)

Sem o AirScout o módulo pode também verificar a visibilidade ótica sobre o terreno, a sua e a do DX até ao avião, com o modelo digital Copernicus (GLO-90, cerca de 90 m; GLO-30 a pedido). Os mosaicos só são descarregados se ativar **Scarica il terreno Copernicus** (Descarregar o terreno Copernicus) e só ao longo do percurso; ficam na pasta `dem` do perfil. Na memória o terreno ocupa no máximo 300 MB. Nas **Impostazioni…** (Definições…), na entrada **Terreno sul disco** (Terreno no disco), lê quanto espaço ocupa e com **Svuota** (Esvaziar) apaga-o (o primeiro clique pede confirmação); as zonas necessárias voltam a descarregar-se. A altura da sua antena escreve-se na **Procedura guidata** (Assistente) ou nas **Impostazioni…** (Definições…), onde há também o fator k (4/3 por predefinição).

> ℹ Nota: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Ferramentas VHF: Tropo, Nel fascio, Multibanda, MS / EME

Em baixo, ao lado do separador **Aircraft scatter**, há cinco separadores de ajuda para o concurso. As definições estão no fundo das **Impostazioni…** (Definições…) do módulo, na parte «Strumenti VHF» (Ferramentas VHF). O primeiro, **Apontamento**, diz para onde convém rodar a antena: soma os quilómetros das estações ainda por contactar em cada direção (chat ON4KST, cluster, skeds dos próximos 10 minutos e, com pouco peso, as bases de dados de locators) e faz descer as direções escutadas há pouco. **Rodar**, ou um clique na rosa, leva a antena para lá. A **Ronda de escuta** passa de uma direção para outra com os tempos que escrever (azimute/segundos, ex. `325/60, 0/60`), com os obtidos **Das melhores direções** ou **Dos subquadrados mais povoados**: espera enquanto transmite ou há um indicativo no campo, e fica em pausa se rodar a antena de outra forma. As etapas nos setores proibidos saltam-se. Enquanto chama CQ a antena não se move sozinha, nem nas pausas, e a ronda recomeça um minuto depois do último CQ. Com **Rodar também enquanto chamo CQ, a cada N CQ** (desligada por predefinição, N = 3) faz N CQ por direção, escuta toda a pausa depois do último e só então roda; o CQ automático espera que a antena tenha chegado, no máximo um minuto e meio. Se for você a premir F1, o CQ sai logo. Ao lado de cada etapa estão a cidade e os subquadrados de 6 caracteres com mais estações nessa direção (ex. «Roma JN61FU 23, JN61GV 23»), contados na base de dados do robô da IARU (iaru.oevsv.at) a menos de 750 km de si; a distância muda-se em **Subquadrados até km**. **Todos os subquadrados** abre a lista completa, quadrado a quadrado e para todos os países: um clique roda a antena para lá. Por baixo estão os passos de **±1, ±2, ±5 e ±10** graus, a **rotação livre** nos dois sentidos e o **STOP**. Com **Ter em conta a previsão tropo** as estações a mais de 200 km pesam mais onde a tropo está aberta. Vale a partir de 144 MHz; em 50 e 70 MHz com a sua caixa; em HF está desligado. Sem rotor fica como lembrete para rodar à mão.

**Tropo** — previsão da propagação troposférica para as próximas 72 horas, calculada com o motor do **LIVETROPOVHF** de IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): os mapas do índice tropo de William Hepburn (dxinfocentre.com) e de F5LEN (tropo.f5len.org) leem-se cor a cor e amostram-se ao longo do círculo máximo desde o seu locator para os principais países (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Norte de África…). Na caixa ao lado de **Atualizar** escolhe-se a fonte: os dois mapas ou só um, ou então **própria (GFS)**, a predefinida: a previsão «Própria» do LIVETROPOVHF calculada pelo módulo com os perfis do modelo GFS (NOAA). Cobre cerca de 1000 km em torno do seu quadrado de 4 caracteres, de 3 em 3 horas durante 3 dias, com o mesmo índice de 0 a 10, para os 144 MHz. Descarrega cerca de 1,5 MB num minuto e meio, se o descarregamento estiver ligado, a cada nova corrida do modelo (quatro por dia); se a NOAA não responder, tenta o Open-Meteo. Os condutos finos junto ao solo podem escapar-lhe.

- A tabela tem uma linha por direção (azimute e distância) e uma coluna a cada 6 horas; o número é o índice médio no percurso, com as cores da legenda de Hepburn. «Fino a» (Até) é a distância até onde a média se mantém de 3 para cima.
- A rosa à esquerda mostra as mesmas direções à hora escolhida em **Ora** (Hora): o raio colorido chega até onde a conduta se mantém aberta.
- Em cima a melhor abertura prevista, com o azimute para onde rodar a antena e as bandas a experimentar (índice 2–4: 144; 4–6: também 432; 6–8: também 1296; a partir de 8: conduta, também as micro-ondas), limitadas às bandas do concurso.
- Clique numa linha (ou no raio): detalhes e **Gira il rotore** (Rodar o rotor) para essa direção.
- Os mapas descarregam-se como faz o LIVETROPOVHF (as mesmas páginas, os mesmos ficheiros, a cada 6 horas) e guardam-se na pasta `tropo` do perfil: reabrindo o módulo dentro de 6 horas não se descarregam de novo. Se a linha cair a meio, para as horas em falta ficam os mapas anteriores e tenta-se de novo ao fim de uma hora. Se indicar a pasta de um **LIVETROPOVHF** instalado e lá houver mapas recentes (pasta `Dati`), o módulo usa esses sem descarregar nada; **Apri LIVETROPOVHF** (Abrir LIVETROPOVHF) inicia o programa para o mapa completo e os spots em tempo real.

**Mappa tropo** (Mapa tropo), o botão em cima no módulo, abre uma janela com a previsão calculada pelo YA-CONTEST a partir dos dados do modelo meteorológico GFS. As cores vão de fraco a muito forte: com as setas vê as próximas 24 horas, com os botões em cima muda de banda. A janela não retira o teclado ao campo do QSO e põe-na onde quiser.

Assim que se abre, o módulo procura sozinho os condutos, ou seja, as camadas de ar que levam o sinal longe. Linha verde para um país: conduto provável; laranja: possível; violeta tracejada: dados insuficientes; cinzenta fina: nenhum conduto. Uma linha verde ou laranja tracejada quer dizer que o conduto chega mais tarde, às horas escritas por baixo do país. Com um clique num país lê em baixo entre que cotas está o conduto, se a sua antena está dentro, a que horas (UTC) e em que bandas. **Gira a…** (Rodar para…) roda a antena; sozinha nunca se move.

Da primeira vez são precisos cerca de dois minutos para descarregar os dados, o que pode cancelar; depois, no máximo uma vez a cada 6 horas. Nas **Impostazioni…** (Definições…), na parte «Strumenti VHF» (Ferramentas VHF), desliga o botão, a procura automática ou o descarregamento, e escreve a cota do terreno: se estiver vazia vale a do terreno já descarregado ou, se faltar, a do modelo, que perto de costas e montes pode estar longe da verdadeira. As células são de cerca de 100 km: a previsão diz onde tentar, não garante o contacto.

> ℹ Nota: O índice é uma previsão de modelo: confirme sempre com os faróis e com os spots do cluster.

**Nel fascio** (No feixe) — quem está agora dentro do lóbulo da antena. O azimute vem do rotor do YA-CONTEST (com **Segui il rotore** (Seguir o rotor)); sem rotor escolhe-o à mão. A largura do feixe por banda define-se nas **Impostazioni…** (Definições…) (por predefinição 30° nos 144, 20° nos 432, 12° nos 1296). Enquanto o módulo estiver aberto vale também para o aviso «fora do feixe» do YA-CONTEST.

- Fontes: utilizadores do chat ON4KST (a negrito), spots do cluster a partir dos 50 MHz com locator (do comentário ou das bases de dados), bases de dados dos locators (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, das mesmas pastas do YA-CONTEST).
- A cinzento quem já contactou na banda atual, a laranja com ★ os quadrados novos; no fundo a lista dos quadrados novos nessa direção. Ordem por pontos (primeiro os novos) ou por distância.
- Um clique numa linha põe indicativo e locator no campo do YA-CONTEST.

**Multibanda** — depois de cada QSO aparecem as bandas mais altas do concurso com essa estação: já feitas ou por fazer, onde consta ativa (chat ON4KST agora, base de dados EME/GHz, logs dos concursos anteriores na pasta dos logs) e os pontos (km IARU). Clique numa banda para preparar a mensagem (por predefinição «QSY 432.200?», modificável). **Invia in chat e crea gli sked** (Enviar no chat e criar os skeds) envia-a em privado no chat ON4KST e acrescenta à lista Sked uma entrada para cada banda por fazer (a primeira daqui a 3 minutos, depois a cada 3); **Solo sked** (Só sked) não escreve no chat. As bandas que a estação declara no nome do chat são marcadas com «dichiarata in chat» (declarada no chat).

**MS / EME** — escreva o locator do correspondente (ou escolha uma estação no chat).

- À esquerda os próximos máximos das principais chuvas de meteoros (Quadrântidas, Líridas, Eta Aquáridas, Arietidas e Zeta Perseidas diurnas, Delta Aquáridas Sul, Perseidas, Dracónidas, Oriónidas, Leónidas, Gemínidas, Úrsidas), com data calculada todos os anos a partir da longitude solar e ZHR do calendário da IMO (International Meteor Organization). Clique numa chuva para a escolher.
- Ao centro, hora a hora, a posição do radiante vista do ponto médio da ligação e uma estimativa do rendimento (a amarelo as melhores horas): o radiante deve estar acima do horizonte, melhor a meia altura e de lado em relação ao percurso. O lado diz para que lado deslocar a antena alguns graus.
- À direita a Lua (azimute e elevação a partir de si e do correspondente) e as janelas EME das próximas 48 horas, ou seja quando a Lua está acima da elevação mínima (por predefinição 5°) a partir de ambas as estações. A posição da Lua vem do LIVETROPOVHF (precisão de cerca de 0,3°). Em cima estão também o Doppler do seu eco e o do correspondente, e **Seguir a Lua**, que faz o rotor do YA-CONTEST segui-la (capítulo 10, «Rotores»).

### Panadapter no módulo VHF

O separador **Panadapter** (em baixo, ao lado de **Aircraft scatter**) mostra o mesmo panadapter do YA-CONTEST — espetro, cascata, zoom, escala fixa, cores, etiquetas de cluster, chat ON4KST (a violeta) e skimmer — mas no segundo ecrã, junto com o chat. **Stacca in una finestra** (Destacar numa janela) leva-o para uma janela à parte; fechando-a volta ao separador.

- **Só um programa de cada vez usa o SDR.** **Apri il panadapter** (Abrir o panadapter) pede o SDR ao YA-CONTEST: lá o panadapter (e a receção CW a partir do SDR) fecha-se e o SDR abre-se no módulo. Se reabrir o panadapter no YA-CONTEST, o módulo fecha o seu e o SDR volta ao principal; fechando o módulo o SDR fica livre. Para manter sempre o SDR no principal desmarque **Panadapter nel modulo VHF** (Panadapter no módulo VHF) em **Impostazioni › Radio, keyer e audio… › Panadapter** (Definições › Rádio, manipulador e áudio… › Panadapter): o módulo recebe um não com o motivo.
- **Fonte e definições** (SDRplay, IC-7610, TCI ou ExtIO, ganhos, transverter, saída IF do rádio, desvio e inversão do IC-7610, canais e limiar do skimmer) continuam a ser as do YA-CONTEST: o módulo recebe-as com a ligação. No módulo escolhem-se só a velocidade da cascata, a média, as cores, a escala, os spots e o skimmer.
- **Os cliques são executados pelo YA-CONTEST**: clique = QSY, botão direito = split (TX na frequência clicada; botão direito na linha vermelha = split desligado), clique numa etiqueta = QSY e indicativo no campo como na band map. Valem as mesmas regras do principal: nenhuma transmissão nos segmentos dos faróis, nenhum comando durante a transmissão.
- **Skimmers CW e RTTY**: correm no módulo sobre o I/Q que o módulo recebe, com uma caixa para cada um; os indicativos vão para a band map do YA-CONTEST (SKM, faróis em âmbar) e voltam ao panadapter como etiquetas.

**IC-7610 acima dos 50 MHz.** O IC-7610 recebe até 60 MHz (HF e 6 m). Dos 4 m para cima (70, 144, 432 MHz…) é preciso o transverter do rádio (**Impostazioni › Radio, keyer e audio… › Transverter › Tabella per banda…** (Definições › Rádio, manipulador e áudio… › Transverter › Tabela por banda…)): a escala mostra então a frequência verdadeira (IF + oscilador) e os cliques voltam à IF. Se faltar o transverter, ou o seu oscilador não trouxer a banda para dentro da cobertura do rádio, no lugar da escala aparece o aviso «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 acima dos 50 MHz: é preciso o transverter… para a banda …) com o botão **Apri le impostazioni…** (Abrir as definições…) (abre o separador Transverter no YA-CONTEST); o skimmer para até a escala ser verdadeira. A mesma regra vale no panadapter do YA-CONTEST.
