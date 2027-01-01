# YA-CONTEST - Manual do usuário

## 1. O que é o YA-CONTEST

O YA-CONTEST ("Yet Another CONTEST logger") é um programa de registro (logger) para concursos (contests) de radioamadores em HF e VHF, escrito por IC8TEM. Funciona em Windows (do Windows 7 SP1 ao Windows 11), Linux e macOS, em C# com .NET 8 e Avalonia. É software livre: GNU General Public License v3.0 ou posterior.

O programa tem **uma única janela**, que se adapta à tela: do notebook de 1024×768 ao monitor de 1920×1080 e mais. Dentro da janela estão o log, o campo do indicativo com a troca (exchange), as macros F1–F12, o check partial, a pontuação, o cluster, o mapa, o texto recebido em RTTY e CW com a sua cascata, e o painel dos QTC no WAE.

O que faz, em resumo:

| Parte | O que contém |
|---|---|
| Concursos | 303 definições de concursos em `data/contests/` (CQ WW, WPX, ARRL, IARU, ARI DX, IOTA, WAE com QTC, concursos RTTY, VHF IARU e ARI, QSO party…); também se importam as definições UDC do N1MM |
| Pontuação | em tempo real: duplicados, multiplicadores, estado do indicativo em cada banda, distâncias e azimutes, rate, ODX |
| Entrada | Enter ESM como no N1MM ou estilo CT/QARTest, check partial (Master.dta, MASTER.SCP), N+1, call history, locators, verificação da troca antes de registrar |
| Rádio | CAT com Hamlib (porta COM/USB com ponte interna, ou rigctld), rádios em rede Icom e Kenwood TS-890/TS-990 com áudio LAN, PTT, TUNE |
| CW | WinKeyer, linhas DTR/RTS, tom de áudio ou CW via CAT; decodificador CW com cascata horizontal e DeepCW; teclado CW |
| RTTY | recepção com o motor IonoTTY (decodificadores A, B e C = DeepRTTY), cascata vertical como no MMTTY, AFC, ATC, silenciamento de um tom, Repeat Match; transmissão AFSK ou FSK |
| SSB | mensagens de voz WAV processadas como no WavPTT (volume, filtro, compressor), voz composta letra a letra, TCI |
| Periféricos | amplificadores (Italab, ACOM, SPE, Elecraft, PowerGenius XL), rotores (Hamlib, GS-232, SPID, EasyComm, Prosistel, DCU-1, UDP) |
| Rede | cluster telnet com skimmer, UDP como o N1MM, WSJT-X/JTDX/MSHV, pontuação online, Club Log, QRZ.com, multioperador com interlock |
| Exportações | Cabrillo 3, ADIF, EDI (um arquivo por banda), CSV, etiquetas QSL, resumo; importação de Cabrillo e ADIF |
| Segurança do log | cada QSO é escrito imediatamente no disco, desfazer, cópia de segurança em uma pasta |

**Créditos principais.** Motor RTTY: IonoTTY de OK2ZAW (GPL-3). Decodificador C: DeepRTTY de e04. Decodificador CW: CWKey de IZ0JNY (GPL-3), codesenvolvimento IC8TEM; DeepCW de e04 (MIT) com ONNX Runtime. CAT e rotores: Hamlib (LGPL). Protocolos dos rotores e CALL3 do YA-ROT de IC8TEM. Icom em rede: adaptação do wfview. Países: cty.dat de AD1C. Limites das zonas CQ e ITU: HB9HIL (MIT). Interface: Avalonia; fontes Inter e Roboto Mono. Inspiração: QARTest (IK3QAR), N1MM Logger+, CT (K1EA). A lista completa está no capítulo 19.

> ⚠ Atenção: As regras dos concursos marcadas «da verificare» (a verificar) na lista de concursos devem ser comparadas com o regulamento oficial antes da prova.

## 2. Instalação e primeira inicialização

### Pacotes

Não é preciso instalar o .NET: cada pacote já contém tudo.

| Pacote | Sistema | Notas |
|---|---|---|
| `YA-CONTEST-x.y.z-win-x64.zip` | Windows 10/11 64 bits | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win-x64-setup.exe` | Windows 10/11 64 bits | instalador do mesmo pacote |
| `YA-CONTEST-x.y.z-win-x86.zip` / `win-x86-setup.exe` | Windows 10/11 32 bits | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win-arm64.zip` / `win-arm64-setup.exe` | Windows 11 ARM64 (Snapdragon) | Hamlib incluído, com DeepCW |
| `YA-CONTEST-x.y.z-win7-x86.zip` | Windows 7 SP1 e posteriores, 32 bits | .NET 6, Hamlib incluído, **sem DeepCW** |
| `YA-CONTEST-x.y.z-win7-x86-setup.exe` | Windows 7 SP1 e posteriores | instalador do mesmo pacote |
| `YA-CONTEST-x.y.z-win7-x64.zip` / `win7-x64-setup.exe` | Windows 7 SP1 e posteriores, 64 bits | .NET 6, Hamlib incluído, **sem DeepCW** |
| `YA-CONTEST-x.y.z-linux-x64.tar.gz` | Linux 64 bits | Hamlib do pacote `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-arm64.tar.gz` | Raspberry Pi OS 64 bit, Linux ARM64 | Hamlib do pacote `libhamlib4` |
| `YA-CONTEST-x.y.z-linux-armv7l.tar.gz` | Raspberry Pi OS 32 bit, Linux ARMv7 | Hamlib do pacote `libhamlib4`, **sem DeepCW** |
| `YA-CONTEST-x.y.z-alpine-x64.tar.gz` / `alpine-arm64.tar.gz` | Alpine, musl | `apk add icu-libs libstdc++ libgcc fontconfig libx11 libice libsm`; **sem DeepCW** |
| `ya-contest_x.y.z_amd64.deb` / `arm64.deb` / `armhf.deb` | Debian, Ubuntu, Mint, Raspberry Pi OS | `sudo apt install ./ya-contest_…deb` |
| `ya-contest-x.y.z.x86_64.rpm` / `aarch64.rpm` / `armv7hl.rpm` | Fedora, openSUSE | `sudo dnf install ./ya-contest-…rpm`, `sudo zypper install ./ya-contest-…rpm` |
| `ya-contest-x.y.z-1-x86_64.pkg.tar.zst` / `aarch64.pkg.tar.zst` | Arch, Manjaro, EndeavourOS, Arch Linux ARM | `sudo pacman -U ya-contest-…pkg.tar.zst` |
| `ya-contest-x.y.z-x86_64-1_ic8tem.txz` / `aarch64-1_ic8tem.txz` | Slackware | `installpkg ya-contest-…txz`, `upgradepkg ya-contest-…txz` |
| `YA-CONTEST-x.y.z-x86_64.AppImage` / `aarch64.AppImage` | Linux (AppImage) | `chmod +x YA-CONTEST-…AppImage`; YA-CONTEST-VHF: `--vhf` |
| `YA-CONTEST-x.y.z-mac-apple-silicon.dmg` / `mac-intel.dmg` / `…-app.zip` | macOS Apple Silicon / Intel | Hamlib do Homebrew; aplicativo não assinado |

Os pacotes estão na página *Releases* do projeto no GitHub.

**Windows.** Com o zip: descompacte a pasta e execute `YA-CONTEST.exe`. Com o instalador: siga as páginas (italiano, inglês ou espanhol); pode escolher o ícone na área de trabalho. O instalador pede permissões de administrador, ou então instala só para você.

**Linux.** Descompacte e execute `./YA-CONTEST`. Para o rádio é necessário o pacote `libhamlib4`; para as portas seriais o seu usuário precisa pertencer ao grupo `dialout`.

**macOS.** Descompacte; o aplicativo não está assinado, por isso o sistema pede confirmação na primeira abertura. O Hamlib é instalado com o Homebrew. `.dmg` → YA-CONTEST.app → `/Applications`.

### Pastas de dados

Configurações, logs e bancos de dados não ficam na pasta do programa, mas na pasta do perfil:

| Sistema | Pasta do perfil |
|---|---|
| Windows | `%APPDATA%\YA-CONTEST` |
| Linux e macOS | `~/.config/YA-CONTEST` |
| Versão portátil | `profilo` dentro da pasta do programa |

Dentro da pasta do perfil:

| Arquivo ou pasta | Conteúdo |
|---|---|
| `impostazioni.json` | todas as configurações |
| `log` | os logs (`.yalog`) e o texto decodificado do dia (`decodifica_AAAAMMGG.txt`) |
| `dati` | bancos de dados: Master.dta, MASTER.SCP, call history, CALL3, arquivos VHF |
| `voce` | letras e algarismos gravados para a voz composta |
| `WAV` | os arquivos das mensagens de voz |
| `contest` | definições de concursos importadas (UDC) |
| `diagnosi` | `errori.log`, `dettaglio.log` |
| `cty.dat` | cty.dat baixado (tem prioridade sobre o do programa) |
| `regolamenti.json` | resultado da última verificação dos regulamentos |

**Versão portátil.** No pacote existe o arquivo `portable.txt.esempio`. Renomeie-o para `portable.txt`: a partir desse momento as configurações e os logs ficam na pasta `profilo` junto ao programa, por exemplo em um pendrive USB. O instalador não copia `portable.txt`.

### Primeira inicialização

1. Se o indicativo ainda não estiver definido, se abre sozinha a janela **Stazione** (Estação): escreva o indicativo e o locator (capítulo 15).
2. **File › Nuovo contest…** (Arquivo › Novo concurso…): escolha o concurso (capítulo 4).
3. **Impostazioni › Radio, keyer e audio…** (Configurações › Rádio, manipulador e áudio…): conexão do rádio, PTT, CW, RTTY, áudio.
4. **Impostazioni › Rete…** (Configurações › Rede…): cluster, UDP, pontuação online.
5. **Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** (Configurações › Bancos de dados › Baixar cty.dat e MASTER.SCP atualizados).
6. Para fonia: **Impostazioni › Macro e messaggi vocali…** (Configurações › Macros e mensagens de voz…).

### Atualizar os bancos de dados

**Impostazioni › Banche dati › Scarica cty.dat e MASTER.SCP aggiornati** baixa `cty.dat` de country-files.com (AD1C) e `MASTER.SCP` de supercheckpartial.com. Os arquivos vão para o perfil; o programa os relê imediatamente e reabre o concurso, para que países e pontos sejam recalculados. Uma mensagem na barra inferior indica o que foi atualizado.

**Atualizações do programa.** A cada inicialização (após 15 segundos) e depois a cada 6 horas, o YA-CONTEST verifica no GitHub se há uma versão mais recente. Por padrão faz tudo sozinho e **nunca durante o concurso**: baixa a versão nova em segundo plano, verifica se o arquivo é idêntico ao publicado (SHA-256 declarado pelo GitHub), avisa com um texto embaixo e a instala **quando você fecha o programa**; na vez seguinte ele já abre atualizado. O log, as configurações e o perfil portátil são mantidos. O modo de atualizar depende de como você o instalou:

| Instalação | Como se atualiza |
|---|---|
| Windows com o setup | Ao fechar, o setup novo é executado em silêncio (se você instalou para todos os usuários, o Windows pede permissão de administrador). |
| Linux com o pacote .deb | Com o apt, como o resto do sistema: o pacote adiciona sozinho o repositório assinado do YA-CONTEST, então a atualização chega pelas **Atualizações de software** ou com `sudo apt update && sudo apt upgrade`; se o sistema tiver as atualizações automáticas (unattended-upgrades), ela também se instala sozinha. Aqui o programa só avisa. |
| Linux: `.rpm`, Arch, Slackware | Instalado com um pacote rpm, Arch ou Slackware: baixe o novo na página da versão e instale-o por cima. |
| Pasta portátil (zip do Windows, tar.gz do Linux, zip do macOS), `.AppImage`, `YA-CONTEST.app` | Ao fechar, o pacote novo é copiado por cima da pasta: os seus arquivos (perfil, portable.txt) não são tocados. A pasta precisa ser gravável; se não for, abre a página da release. |

**Aiuto › Aggiornamenti del programma** (Ajuda › Atualizações do programa) tem: **Controlla adesso** (Verificar agora); **Installa ora l'aggiornamento scaricato (e riapri)** (Instalar agora a atualização baixada (e reabrir)); **Controllo automatico all'avvio e ogni 6 ore** (Verificação automática na inicialização e a cada 6 horas) sim/não; **Scarica da solo e installa alla chiusura** (Baixar sozinho e instalar ao fechar) sim/não (com «não» abre uma janela que pergunta: **Installa ora e riapri** (Instalar agora e reabrir), **Alla chiusura** (Ao fechar), **Più tardi** (Mais tarde), **Salta questa versione** (Ignorar esta versão)); **Anche le versioni di prova** (Também as versões de teste) sim/não (com «não» chegam só as versões oficiais).

Para instalar no Linux com o apt (uma vez só; depois as atualizações chegam sozinhas):

```
wget https://github.com/ic8tem/YA-CONTEST/releases/download/apt/ya-contest-archive-keyring.gpg
sudo install -m 644 ya-contest-archive-keyring.gpg /usr/share/keyrings/
echo "deb [arch=$(dpkg --print-architecture) signed-by=/usr/share/keyrings/ya-contest-archive-keyring.gpg] https://github.com/ic8tem/YA-CONTEST/releases/download/apt ./" | sudo tee /etc/apt/sources.list.d/ya-contest.list
sudo apt update && sudo apt install ya-contest
```

Ou baixe `ya-contest_<versione>_amd64.deb` da página da release e instale-o com `sudo apt install ./ya-contest_<versione>_amd64.deb`: o repositório é adicionado sozinho. Os comandos são `ya-contest` e `ya-contest-vhf`, e as duas entradas ficam no menu de aplicativos (Radioamadores). Para remover tudo: `sudo apt purge ya-contest`.

**Bases de dados incluídas.** O pacote já contém `Master.dta`, `MasterVHF.dta`, `MASTER.SCP`, `vhf.csv` (locators VHF) e `vhfdb_eme_ghz.txt` (EME e GHz), na pasta `data/db` do programa: o check partial, o N+1 e os locators funcionam na hora. Um arquivo com o mesmo nome na pasta `dati` do perfil substitui o incluído. Na primeira inicialização, e depois a cada 7 dias, o programa baixa sozinho `cty.dat` e `MASTER.SCP` atualizados (em silêncio; só aparece uma mensagem se houver algo novo). Os locators VHF do robot IARU não são baixados sozinhos, porque o site não o permite aos programas: fica a cópia incluída até você pôr uma nova na pasta `dati`. Se o check partial não encontrar nenhuma base de dados, aparece no painel um aviso com a solução.

**Impostazioni › Banche dati › Apri cartella banche dati…** (Configurações › Bancos de dados › Abrir pasta dos bancos de dados…) abre a pasta `dati`. Pode copiar para lá manualmente:

| Arquivo | Utilização |
|---|---|
| `*.dta` (Master.dta) | check partial; um nome com «VHF» conta como banco de dados VHF |
| `*.scp` (MASTER.SCP) | check partial e N+1; o decodificador C do RTTY o usa para corrigir os indicativos |
| `*history*.txt` | call history: troca já conhecida do indicativo. Se o nome começar pelo código do concurso (p. ex. `CQWWCW_history.txt`) só vale para esse concurso |
| `CALL3*` | locators dos indicativos (VHF) |
| `*VHF*.csv` | locators dos indicativos (VHF) |
| `*EME*.txt` | locators das estações EME |
| `groups.json`, `dxcc_matches_one_iota.json` | lista oficial IOTA: nome do grupo, verificação da referência, referência proposta (veja abaixo) |

Os bancos de dados são lidos na inicialização, em segundo plano; **Impostazioni › Banche dati › Ricarica le banche dati** (Configurações › Bancos de dados › Recarregar os bancos de dados) os relê sem reiniciar.

**Lista IOTA.** Os arquivos oficiais de iota-world.org são para uso pessoal não comercial, por isso não estão no pacote e o programa não os baixa sozinho. Baixe-os você mesmo da página **Downloads** de iota-world.org (**Impostazioni › Banche dati › Elenco IOTA: pagina Downloads di iota-world.org…** (Configurações › Bancos de dados › Lista IOTA: página Downloads de iota-world.org…)): são necessários `groups.json` e `dxcc_matches_one_iota.json`. Coloque-os na pasta `dati` (**Elenco IOTA: apri la cartella dove metterlo…** (Lista IOTA: abrir a pasta onde colocá-lo…)) e recarregue os bancos de dados. Se faltarem, ao abrir um concurso com o campo IOTA aparece uma vez o aviso com a solução; o programa funciona do mesmo jeito, sem os nomes dos grupos e sem a verificação das referências.

## 3. A janela principal

De cima para baixo:

| Zona | O que contém |
|---|---|
| Barra de menus | File (Arquivo), Modifica (Editar), Impostazioni (Configurações), Aiuto (Ajuda); à direita nome do concurso, indicativo e relógio UTC |
| Faixa do rádio | frequência, botão do modo, RUN/S&P, TUNE, estado do rádio; à direita as bandas do concurso |
| Área dos painéis | log, texto recebido, QTC, check partial, pontos, cluster, mapa |
| Linha de introdução | indicativo, campos da troca, três linhas de informação; à direita as macros F1–F12 em 3 linhas × 4 colunas |
| Barra de estado | QSO, pontos, multiplicadores, QTC, ODX, rate; pontuação; amplificador; à direita o texto transmitido e as mensagens |

### Faixa do rádio

- **Frequência** em kHz, lida do rádio.
- **Botão do modo**. Clique: modo seguinte entre os do concurso; em HF passa-se também pelo RTTY quando o concurso não o prevê (um aviso lembra que os QSOs valem 0 pontos). Botão direito: todos os modos (CW, SSB, RTTY, PSK, FT8, FT4, FM). Um modo que o regulamento não prevê é marcado «non previsto dal regolamento: QSO a 0 punti» (não previsto pelo regulamento: QSO com 0 pontos).
- **RUN / S&P**. Clique: alterna entre um e outro (também Alt+U). Em RUN o botão ficem amarelo.
- **TUNE**: portadora para sintonizar (capítulo 10). Durante a sintonia o botão muda de cor e conta os segundos.
- **− 28 WPM +** (só em CW, ao lado de TUNE): a velocidade do CW com o mouse, 1 WPM por clique ou com a roda; PgUp / PgDn mudam 2.
- **Painel da estação** (opcional): uma linha abaixo da faixa, só se houver um rotor (capítulo 10, «Rotores») ou um rádio remoto com IP-TRX-CTRL.
- **Estado do rádio**: nome do rádio e estado da conexão, split, RIT, manipulador e velocidade CW, azimute do rotor, eventuais erros do RTTY.
- **Bandas do concurso** (à direita, no máximo 10). A banda em uso está realçada; para o indicativo que está digitando, as outras bandas ficam coloridas: multiplicador, novo, duplicado (riscado). Clique em uma banda: QSY para a última frequência usada nessa banda no modo atual, ou então para uma frequência típica.

### Barra de estado

À esquerda: `QSO`, `Punti` (Pontos), `Molt.` (Mult.), `QTC`, `ODX` (VHF), `Rate` sobre os últimos 10 QSO; depois a pontuação em grande, o estado do amplificador e, se ligada, a redução de ruído `NR 1,2 %` (CPU usada; clique = liga/desliga). À direita: o texto da última transmissão (`TX: …` ou `▶ F1 …` em fonia) e as mensagens do programa, que desaparecem ao fim de 8 segundos.

### Disposição automática

Com **Visualizza › Disposizione pannelli…** (Exibir › Disposição dos painéis…) em «automatica» (automática) (padrão) a disposição depende da largura da janela, dividida pelo tamanho escolhido em Caratteri e dimensione (Fontes e tamanho):

| Largura | Disposição |
|---|---|
| menos de 1200 px (compacta) | à esquerda o bandmap; depois o log, por baixo o texto recebido nos modos digitais; à direita abas: Check, QTC, Punti (Pontos), Mappa (Mapa) |
| 1200–1700 px (média) | à esquerda o bandmap; log, Check partial fixo, abas (Mappa, QTC, Punti) |
| mais de 1700 px (larga) | à esquerda o bandmap; ao centro o log com, por baixo, o texto recebido e os QTC lado a lado; à direita Check em cima e abas embaixo (nos concursos VHF com o mapa: mapa grande no canto superior direito, Check e Punti em abas embaixo) |

Nos concursos VHF o mapa é opcional: **Visualizza › Mappa nei contest VHF: sì/no — cambia** (Exibir › Mapa nos concursos VHF: sim/não — mudar) (padrão sim).

Entre uma coluna e outra há uma divisória que se arrasta com o mouse para alargar ou estreitar as colunas (band map, log, check, pontos/mapa); as larguras escolhidas são mantidos, para cada disposição.

O painel **Testo ricevuto** (Texto recebido) só aparece nos modos digitais (RTTY, PSK, FT8, FT4) e em CW com o decodificador ativado. O painel **QTC** só aparece nos concursos que têm QTC (WAE). Nos concursos com locators o mapa é o dos locators. O mapa dos locators é deslocado arrastando com o mouse; a roda muda o zoom (fica parado o ponto sob o mouse); duplo clique = de novo centrado no seu locator. Um clique num ponto mostra durante 15 segundos os detalhes do QSO: indicativo, hora, banda, modo, troca enviada e recebida, km, pontos e bônus. No título do mapa: **Etichette** (Etiquetas) (nomes dos quadrados, quando há espaço) e **Confini** (Fronteiras) (costas e fronteiras dos Estados, também nos mapas das zonas); as escolhas são mantidos. A escolha **Stati USA** (Estados dos EUA) mostra os 50 estados (Alasca e Havaí no quadro embaixo): a verde os trabalhados (pela troca recebida), com a contagem embaixo.

**Faixa da pontuação.** Embaixo da faixa do rádio, em grande: QSO, pontos, multiplicadores (se o concurso os tiver), QTC e rate. Na faixa do rádio, ao lado do estado do rádio: nos concursos VHF o **ODX** (indicativo e km), com a pontuação à direita na faixa; em HF a **pontuação**. No log a última coluna mostra os multiplicadores novos e, nos concursos com bônus (IAC: quadrado novo), o bônus obtido com esse QSO (p. ex. «bonus +500 JN61»).

**Linhas do log.** O clique direito numa linha do log abre a janela de edição daquele QSO (OK salva, Cancelar deixa como estava; a pontuação é recalculada do zero em qualquer caso). O clique direito na parte vazia do log abre o menu para escolher quantas linhas mostrar (todas, últimas 5, 10, 15, 20). **Visualizza › Righe del log: … — cambia** (Exibir › Linhas do log: … — mudar) alterna entre todas, últimas 5, 10, 15, 20. Com um número, o log ocupa a altura dessas linhas e o resto do espaço vai para o texto recebido e para a cascata.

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

| Painel | Zona padrão |
|---|---|
| Log | Centro |
| Testo RTTY/CW (Texto RTTY/CW) | Centro in basso |
| QTC | Centro in basso |
| Check partial | Destra in alto |
| Punti (Pontos) | Destra in basso |
| Cluster | Sinistra |
| Mappa (Mapa) | Destra in basso |

Vários painéis na mesma zona viram abas. Uma zona vazia desaparece; sem centro, a última coluna ocupa o resto do espaço. Os divisores entre as zonas são arrastados com o mouse e as medidas são mantidas de uma inicialização para a outra. **Ripristina le zone di serie** (Restaurar as zonas padrão) restaura a tabela acima.

> ℹ Nota: Se tiver posto o QTC em «Nascosto», Ctrl+Z no WAE o devolve à sua zona padrão.

### Fontes e tamanho

**Visualizza › Caratteri e dimensione…** (Exibir › Fontes e tamanho…):

| Caixa | O que faz |
|---|---|
| Interfaccia (Interface) | fonte de menus, painéis, botões e janelas. Padrão: Inter (incluída, zero cortado); ou uma fonte do sistema |
| Spaziatura fissa (Espaçamento fixo) | fonte dos indicativos, campos da troca, log, texto recebido. Padrão: Roboto Mono (incluída, zero cortado) |
| Dimensione (Tamanho) | 80, 90, 100, 110, 125, 140, 160 %: amplia ou reduz toda a janela, texto incluído |
| Anteprima (Pré-visualização) | uma linha de teste com a fonte de espaçamento fixo |

A fonte da interface é aplicada por completo a partir da próxima inicialização; o tamanho e o espaçamento fixo imediatamente (alguns campos a partir da próxima inicialização).

**Por seção da janela.** Embaixo das caixas gerais há uma tabela com uma linha para cada parte da janela: Log, Bandmap e cluster, Check partial, Texto recebido (RTTY/CW), Pontos, QTC, Mapa e Linha de entrada (indicativo, campos da troca e as linhas de informação embaixo; as teclas F1–F12 não). Para cada uma escolha a **fonte** («come il resto» (como o resto) = a geral) e o **tamanho** em pontos, referido ao texto principal da seção (por exemplo os indicativos do check partial ou o campo do indicativo); «auto» = tamanho padrão, escrito entre parênteses. O resto da seção (títulos, cabeçalhos, campos) cresce ou diminui em proporção, incluindo os indicativos desenhados na bandmap e os textos do mapa. A pré-visualização mostra a escolha; **Ripristina** (Repor) repõe uma linha em «come il resto / auto», **Ripristina tutte le sezioni** (Repor todas as seções) repõe todas. As escolhas valem logo depois de OK, sem reiniciar, e se somam ao Tamanho geral (%).

**Tema** (menu Visualizza › Tema (Exibir › Tema)) escolhe um dos seis temas do NBMODES-IC8TEM: **Chiaro** (Claro), **Notte** (Noite), **Nero** (Preto), **Pastello azzurro** (Azul pastel), **Malva** (Malva) e **Scia meteorica** (Rastro de meteoro) (Notte, Nero e Scia meteorica são escuros) ou, depois da linha de separação, um dos três temas próprios do YA-CONTEST, todos escuros e pensados para sessões longas: **Arancione** (Laranja: fundo marrom quente, comandos em laranja, avisos em amarelo-ouro), **Verde** (console verde-escuro, multiplicadores da segunda série em verde-limão) e **Rosso** (Vermelho: fundo quase preto com detalhes vermelhos, pouca luz azul: adequado à noite). Nos três temas as cores de estado continuam distintas: indicativo novo em azul-claro (no Rosso em dourado pálido), multiplicador novo em vermelho, duplicado em cinza riscado. O ponto marca o tema em uso; a troca vale na hora, sem reiniciar, também para band map, mapas e janelas de diálogo, e fica salva. Por padrão o tema é Notte; quem usava o antigo tema escuro encontra Notte, quem usava o claro encontra Chiaro.

### Os painéis

**Log.** Colunas: UTC, Banda, Modo, Nominativo (Indicativo) (com «(dupe)» para os duplicados), Inviato (Enviado), depois um campo recebido por coluna com as etiquetas do concurso, Pt (pontos) e Molt. (multiplicadores novos; «×2», «×3» se o QSO trouxer mais do que um). Duplo clique em uma linha: edição do QSO. Delete: apaga o QSO selecionado. Depois de um clique no log basta escrever: letras, algarismos e Enter voltam ao campo do indicativo.

**Check partial.** Quatro grupos: indicativos do MASTER.SCP/Master.dta que contêm o que escreve (o idêntico em cores), **N+1** (indicativos que diferem em um sinal, ordenados pelo erro típico do modo), **Nel log** (No log) (últimos QSO com indicativos semelhantes; em cinza os da banda atual), **Call history / locatore** (Call history / locator). Clique em um indicativo: vai para o campo do indicativo.

**Multiplicadores por banda e por modo** (**Visualizza › Moltiplicatori per banda e per modo…** (Exibir › Multiplicadores por banda e por modo…) ou **Ctrl+M**): uma janela com uma tabela para cada tipo de multiplicador (país, zona, IOTA, província…); para cada valor trabalhado uma marca nas colunas das bandas e dos modos (CW, SSB, DIG) onde você já o trabalhou, e embaixo os totais. Atualiza sozinha a cada QSO; a caixa **Cerca** (Procurar) filtra (p. ex. DL, 14, EU-031). Embaixo de cada tabela há o resumo: quantos você trabalhou dentre quantos possíveis e a lista dos que faltam, quando o conjunto é conhecido (províncias, estados dos EUA, seções e as outras listas do concurso; zonas CQ 1–40 e ITU 1–90); no IOTA, com a lista oficial carregada, a contagem por continente (EU, AF, AS, NA, OC, SA, AN). Para os multiplicadores que contam por banda (por exemplo os powiat do SP DX RTTY, 380 siglas) há também uma linha por banda, «20 m: lavorati 12 su 380, mancano 368» (20 m: trabalhados 12 de 380, faltam 368): um clique a abre com a lista dos que faltam nessa banda. No mapa, a opção **Isole IOTA** (Ilhas IOTA) mostra os grupos trabalhados em laranja sobre todos os grupos da lista.

**Andamento do rate** (**Visualizza › Andamento del rate…** (Exibir › Andamento do rate…) ou **Ctrl+R**): uma janela que se atualiza sozinha após cada QSO (e a cada 30 segundos, porque o rate dos últimos minutos muda mesmo sem QSOs novos). Os duplicados não contam.

- No alto os rates em QSO/hora: **ultimi 10 QSO** (últimos 10 QSOs) e **ultimi 100 QSO** (últimos 100 QSOs) (como na barra de status: os QSOs divididos pelo tempo do mais antigo deles até agora), **ultimi 60 minuti** (últimos 60 minutos), **ultimi 10 minuti** (últimos 10 minutos), e os **migliori 60 minuti** (melhores 60 minutos) e **migliori 10 minuti** (melhores 10 minutos) do concurso com a hora em que terminaram.
- O gráfico de cima: os QSOs de cada hora UTC, divididos por **banda**, por **modo** ou em **run / S&P** (opção **Barre** (Barras)). Cores fixas e distinguíveis também por quem não enxerga bem as cores; acima de oito bandas ou modos os últimos vão para «altre» (outras). Passando o mouse sobre uma hora aparece o detalhe: QSOs, pontos, multiplicadores novos, a divisão por banda/modo, run e S&P, os acumulados e, se houver, o log anterior na mesma hora.
- O gráfico de baixo, com o mesmo eixo do tempo: os **QSO** (QSOs), os **punti dei QSO** (pontos dos QSOs) ou a **punteggio** (pontuação) acumulados (opção **Cumulato** (Acumulado)). A linha pontilhada continua até o fim do concurso com o rate dos últimos 60 minutos.
- **Confronta con** (Comparar com): um log do mesmo concurso (em geral o do ano anterior) da pasta dos logs, ou **Altro file…** (Outro arquivo…); aparece tracejado, alinhado por horas desde o início, com os QSOs ou os pontos acumulados. **Togli** (Remover) o oculta.
- As tabelas **Per banda** (Por banda) e **Per modo** (Por modo): QSOs, pontos, multiplicadores novos, parcela do total e QSOs da última hora.
- **Proiezione a fine contest** (Projeção para o fim do concurso): início (a hora cheia do primeiro QSO) e fim (pela duração do regulamento, se a definição a indicar), rate médio e atual, quantos QSOs no fim da prova ao rate atual e ao rate médio, e uma pontuação estimada com os multiplicadores de agora (na realidade ainda crescem: é uma estimativa prudente).
- **Obiettivo** (Meta): escreva um número de QSOs ou de pontos; a janela diz quantos faltam e que rate é preciso até o fim, comparando-o com o atual. A meta fica salva.

**Punteggio (Pontuação).** Tabela por banda com QSO, pontos e uma coluna para cada tipo de multiplicador, depois os totais, a pontuação, a fórmula, (dos 50 MHz para cima) as colunas **Media pt** (Média pts) (pontos por QSO, com o cálculo do regulamento) e **Media km** (Média km) (média real da distância, sem multiplicadores nem pontos de bônus), os duplicados, o rate sobre os últimos 10 e 100 QSO e a duração.

**Bandmap e cluster.** Os spots da banda atual dos últimos 30 minutos, em uma régua de frequências clicável (capítulo 11).

**Mappa (Mapa).** Três vistas, a partir do menu pendente do painel: **Locatori (VHF)** (Locators (VHF)), **Zone CQ** (Zonas CQ), **Zone ITU** (Zonas ITU). A vista inicial depende do concurso.

- Locators: quadrículas trabalhadas em verde, círculos a 250, 500, 750 e 1000 km, uma linha para cada QSO (a mais longa, o ODX, em amarelo), o setor do rotor, a estação procurada como um pequeno quadrado violeta, o ODX escrito embaixo. É necessário o seu locator em Stazione.
- Zonas: planisfério com as zonas trabalhadas em verde e a zona do indicativo em curso em amarelo; embaixo «zone lavorate: n/40» (zonas trabalhadas: n/40) (ou n/90).

## 4. Abrir um concurso e cabeçalho Cabrillo

### Novo concurso

**File › Nuovo contest…** (Arquivo › Novo concurso…) abre a lista de concursos. Na caixa **Cerca** (Procurar) escreva parte do nome ou do código Cabrillo. É uma tabela, uma linha por concurso: **Data** (a próxima vez que ele acontece), **Contest** (Concurso), **Cabrillo / titolo EDI** (Cabrillo / título EDI: o nome escrito no arquivo do log), **Modi** (Modos), **Bande** (Bandas), **Ore** (Horas). Um clique no título de uma coluna ordena, outro clique inverte; por padrão a ordem é por data, de hoje em diante, e a escolha é mantida. Uma data escrita normalmente é a publicada; **≈** quer dizer calculada a partir da regra do concurso (p. ex. «segundo fim de semana completo de março»), a confirmar; em itálico, os concursos dos quais só se sabe o mês («giorno da fissare» (dia a definir)) e, no fim, aqueles dos quais só se conhece uma edição já passada. Parando o mouse sobre uma linha aparece o texto do regulamento. À direita se escolhem o âmbito (**Tutti** (Todos), **HF**, **VHF / UHF / SHF**) e as datas (**Tutte le date** (Todas as datas), **Solo date accertate** (Só datas confirmadas), **Prossimi 30 giorni** (Próximos 30 dias)). Os concursos reservados às estações de outro país, ou em que do seu país não se fazem pontos, aparecem **em cinza** com o motivo ao lado do nome (p. ex. «in classifica solo stazioni in Germania» (na classificação só estações na Alemanha), «da fuori W/VE non si fanno punti» (de fora de W/VE não se fazem pontos)); o país vem do indicativo em **Stazione** (Estação). Continuam selecionáveis.

Na inicialização o programa reabre o último concurso e o último log. Se se abrir um concurso sem indicar um log, o arquivo é `CODICE_AAAA.yalog`.

**Os dados básicos antes de começar.** Escolhido o concurso com **Avanti** (Avançar) (ou duplo clique), abre-se a ficha com os dados que irão para o Cabrillo ou para o EDI: indicativo, locator, zonas, potência, antena, endereço, os que este concurso coloca na troca (província, seção, IOTA, número de sócio), bandas e modos, nome, e-mail, clube, operadores, categoria ou seção EDI. Você já encontra os valores usados da última vez nesse concurso, ou então os gerais; **Rimetti i dati di Impostazioni › Stazione** (Restaurar os dados de Configurações › Estação) volta a estes últimos. Ao mudar o indicativo (p. ex. EA8/IC8XYZ) as zonas são recalculadas. O nome do arquivo que será criado aparece embaixo do locator. **Apri il contest** (Abrir o concurso) cria o log; com **Annulla** (Cancelar) continua aberto o anterior.

**File › Apri log…** (Arquivo › Abrir log…) abre um log `.yalog` existente: concurso, indicativo, locator e categoria voltam a ser aqueles com que foi feito, porque estão escritos no log.

Quando abre um concurso:

- se o modo atual não estiver entre os do concurso, passa-se ao primeiro modo do concurso;
- se a banda não for do concurso, passa-se para uma banda do concurso;
- os campos da troca e as colunas do log seguem o regulamento;
- os dados do cabeçalho e a categoria voltam a ser os salvos para esse concurso.

### O arquivo do log

O log `.yalog` é um arquivo de texto só de acrescento: cada inserção, alteração, exclusão e QTC é uma linha escrita imediatamente no disco. Ele se chama `CONTEST_NOMINATIVO_LOCATORE_data_ora.yalog`, por exemplo `IARUR1VHF_IC8XYZ-P_JN71AA_20270306_1355.yalog` (a «/» vira «-»): dois logs do mesmo concurso, um de casa e outro em portátil, se distinguem pelo nome. Se você corrigir o indicativo ou o locator com o log aberto, muda também o nome do arquivo (não em multioperador). Na primeira linha estão os dados básicos do log. Os logs feitos com as versões anteriores mantêm o nome e recebem os dados na primeira vez que você os abre. Se o PC desligar, perde-se no máximo o QSO em curso; uma linha que tenha ficado pela metade depois de uma falha é ignorada na releitura. **File › Apri cartella dei log** (Arquivo › Abrir pasta dos logs) abre a pasta.

### Dados e categoria deste concurso

**Impostazioni › Dati e categoria di questo contest…** (Configurações › Dados e categoria deste concurso…) contém o cabeçalho do Cabrillo, do EDI e da pontuação online. Em cima, **Stazione in questo contest** (Estação neste concurso): indicativo e locator usados só neste concurso (por padrão os gerais de **Impostazioni › Stazione** (Configurações › Estação); por exemplo um indicativo especial ou um locator em portátil). Na faixa do rádio, antes da frequência, aparecem o indicativo e o locator do concurso aberto. São os mesmos dados da ficha que se abre antes de um concurso novo, e **pertencem ao log aberto**: mudá-los não afeta os outros logs. Os que são iguais aos gerais acompanham **Impostazioni › Stazione** se você a mudar.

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

A categoria serve também ao multioperador para escolher as regras de transmissão (capítulo 12). Com o overlay **CLASSIC** (CQ WW e CQ WPX) o programa calcula sozinho também a pontuação Classic, ao lado da normal (capítulo 5, *Ore di attività e pause* (Horas de atividade e pausas)); sem a palavra CLASSIC na categoria não a calcula. O Cabrillo leva a categoria que você escolheu. No IOTA a palavra DXPEDITION já salva é mantida.

**Log da estação.** **File › Log di stazione** (Arquivo › Log da estação) abre o log do dia a dia, fora dos concursos: um único arquivo, `STATION_log.yalog`, que nunca termina. Não tem pontuação, multiplicadores nem duplicados. São inseridos indicativo, relatórios, nome, QTH e notas; embaixo dos campos aparece «Mai collegato» (Nunca contatado), ou quantas vezes e quando você já trabalhou essa estação.

**File › Copia questo contest nel log di stazione** (Arquivo › Copiar este concurso para o log da estação) acrescenta os QSO do concurso aberto, pulando os que já estão lá.

## 5. Inserir os QSO

### O campo do indicativo e a troca

Escreva o indicativo: tudo passa automaticamente a maiúsculas. A partir de 3 caracteres aparecem três linhas por baixo dos campos:

1. país, continente, zona CQ, distância em km e azimute;
2. **DOPPIO su questa banda** (DUPLICADO nesta banda) (cinza), ou **Nuovo moltiplicatore: …** (Novo multiplicador: …), ou **Nuovo · n punti** (Novo · n pontos). O indicativo é colorido como no N1MM: **verde** se vale pelo menos dois multiplicadores diferentes (ex. zona CQ e país), **vermelho** se vale um, riscado se é um duplicado;
3. com o QRZ.com ativo, nome, cidade, locator, QSL manager e LoTW (capítulo 13).

Os campos da troca mudam conforme o concurso e, se o regulamento o previr, conforme o indicativo (p. ex. W/VE ou DX). Na linha de entrada, depois do indicativo, vem primeiro o que você envia: **RST tx** (pode ser alterado, por exemplo num QSO misto CW/SSB) e em negrito o **número** e os outros dados enviados quando o concurso os prevê; depois o que você recebe (**RST rx**, número, locator, multiplicador). O campo RST é preenchido sozinho com 599 (59 em fonia) e segue a mudança de modo: ao passar de CW para SSB o 599 passa a 59 e vice-versa (um relatório escrito por você, diferente de 59/599, é mantido). Os campos da zona CQ e ITU são preenchidos a partir do cty.dat; se corrigir a zona, fica a sua. A call history preenche os campos vazios com a troca já conhecida. Um valor proposto pelo programa (call history, zona, IOTA, locator) fica **em cinza e itálico** até você confirmá-lo com Espaço, Tab ou Enter no campo, ou digitá-lo de novo: assim você distingue o que ouviu do que o programa espera. O registro não é bloqueado; se você mudar o indicativo, um valor não confirmado é atualizado ou removido.

**Mover-se entre os campos.** Espaço ou Tab: campo seguinte; para a frente o campo RST já preenchido é pulado. Shift+Tab: campo anterior.

**Números abreviados.** Com **Numeri abbreviati** (Números abreviados) ativado (padrão, capítulo 15) pode escrever no número de série N = 9, T ou O = 0, A = 1: «1TN» passa a 109 enquanto escreve. O log registra os algarismos.

### Enter: ESM ou estilo CT/QARTest

Escolhe-se em **Impostazioni › Radio, keyer e audio… › Tasto Invio** (Configurações › Rádio, manipulador e áudio… › Tecla Enter). O padrão é ESM.

Para ligar e desligar enquanto opera há o botão **ESM** ao lado de RUN: verde = ligado. Com o ESM ligado, têm uma borda os botões F que sairão no próximo Enter. Funciona em CW, RTTY e fonia.

**ESM (como no N1MM)**, em RUN:

| Situação | O Enter faz |
|---|---|
| campo do indicativo vazio | F1 (CQ) |
| indicativo duplicado | F6 (QSO B4) |
| troca incompleta | F5 + F2 (o indicativo dele e a troca) e foco no campo seguinte |
| você já respondeu a esse indicativo e o cursor está na troca, ainda vazia | F8 (AGN): pede para repetir |
| troca completa | F3 (TU) e registra o QSO |
| troca completa, mas você corrigiu o indicativo depois da resposta | F5 + F3 (indicativo certo e TU) e registra o QSO |

Em S&P:

| Situação | O Enter faz |
|---|---|
| campo do indicativo vazio | nada |
| troca incompleta | F4 (o meu indicativo) e foco no campo seguinte |
| troca completa | F2 (troca) e registra |

Em fonia F5 + F2 são duas mensagens de voz uma após a outra, com o PTT ativado.

**Estilo CT/QARTest**: o Enter registra o QSO quando a troca está completa; Insert = o indicativo dele e a troca; + = F3 (TU) e registra.

A tecla **Insert** envia «indicativo dele + troca» também no modo ESM.

### Verificações antes de registrar

Antes de registrar, o programa verifica os campos:

| Campo | Verificação |
|---|---|
| Locator | 6 caracteres (ou 8; 4 onde o regulamento o admita), válido |
| Quadrícula de 4 caracteres | válida (p. ex. JN61) |
| Número de série | só algarismos, no máximo 5 |
| Zona CQ | 1–40 |
| Zona ITU | 1–90 |
| Campo com lista | o valor está na lista admitida (províncias, estados, seções…) |

Nos concursos UBA (UBA DX, PSK63, Spring, ON Contest) uma **seção UBA que não está na lista** não bloqueia: o QSO é registrado como foi escrito e embaixo dos campos aparece «⚠ sezione … non in elenco — accettata come scritta» (seção … fora da lista — aceita como escrita); o QSO também entra nos QSOs a revisar (File › Verifica del regolamento (Arquivo › Verificação do regulamento)). «XXX» (não sócios) está na lista: nenhum aviso, mas no UBA DX não vale como multiplicador. Os indicativos especiais belgas (OR, OS, OQ, OP0…) contam como prefixo à parte, calculado como no WPX (OR50UBA → OR50, OS0S → OS0).

Se um campo não estiver correto, o QSO não é registrado: a mensagem diz o que está mal e o foco vai para o campo. **Ctrl+Enter** registra na mesma.

Depois vêm os **avisos suaves**, os erros mais frequentes na verificação dos logs:

- indicativo ausente dos bancos de dados, com outros semelhantes presentes («forse …» (talvez …));
- locator diferente do conhecido para esse indicativo (fora dos concursos VHF; em VHF veja abaixo);
- número de série muito mais alto do que os recebidos nas últimas duas horas (são necessários pelo menos 10 QSO).

- IOTA: referência que não existe na lista, de um país DXCC diferente do do indicativo, ou diferente da que consta para aquele indicativo (do log, do call history, de um spot do cluster ou do país).

Ao primeiro Enter aparece o aviso (em amarelo, com «Invio di nuovo per registrare» (Enter outra vez para registrar)); ao segundo Enter o QSO é registrado.

**Concursos VHF: locator a confirmar.** Nos concursos com troca de locator (de 50 MHz para cima), se o locator recebido não bater com o do QSO anterior com a mesma estação neste log, da call history ou dos bancos de dados (MasterVHF.dta, CALL3, EME/GHz, vhf.csv), antes de registrar aparece uma pequena pergunta, por exemplo «JN61FW atteso (call history): registro JN61FX?» (JN61FW esperado (call history): registro JN61FX?). **Enter** = Sim, o QSO é registrado com o locator escrito; **Esc** = Não, volta-se ao campo do locator para corrigi-lo. Se a estação é conhecida em mais quadrados e o locator escrito é um deles, não pergunta nada. As distâncias incomuns não são sinalizadas durante o tráfego, só na verificação do regulamento.

### IOTA: grupo e multiplicador no outro modo

Nos concursos com o campo IOTA (RSGB IOTA):

- quando o campo tem uma referência, na primeira linha abaixo dos campos aparece **referência · nome do grupo** (p. ex. «EU-017 · Eolie (Aeolian) Islands»); é preciso ter a lista IOTA na pasta `dati` (capítulo 2);
- digitado o indicativo, o campo IOTA vazio se preenche sozinho com a referência esperada: primeiro a do log do concurso, depois o call history, depois o último spot do cluster com a referência no comentário, por fim o país DXCC se corresponder a um único grupo IOTA (p. ex. G = EU-005). Se você corrigir, fica a sua;
- em amarelo os avisos: referência inexistente, de outro país DXCC, diferente da esperada;
- nos concursos em que o mesmo multiplicador conta por banda **e por modo** (IOTA: CW e SSB), se a referência foi trabalhada num modo e não no outro aparece por exemplo «IOTA EU-005 lavorata in CW su 20 m, manca in SSB» (IOTA EU-005 trabalhada em CW em 20 m, falta em SSB): é a hora de pedir um QSY para fonia, ou de lembrar disso quando a estação passar para SSB.

### Comandos no campo do indicativo

Escreva e pressione Enter:

| Escreva | O que acontece |
|---|---|
| uma frequência em kHz (p. ex. `14025.3`) | QSY para essa frequência |
| uma frequência abaixo de 1000 (p. ex. `025.3`) | QSY na mesma banda: os MHz atuais são mantidos |
| `CW`, `SSB`, `USB`, `LSB`, `RTTY`, `FT8`, `FT4`, `PSK` | mudança de modo |

### Duplicados, multiplicadores e pontuação

A pontuação é recalculada sozinha a cada QSO, alteração ou exclusão. Os duplicados ficam no log com «(dupe)» e valem zero.

**Estações /MM no CQ WW (CW, SSB e RTTY).** As marítimas móveis não têm país: valem só como multiplicador de zona, nunca como país, sem avisos. A zona é a que você recebe (não se propõe a do indicativo de casa e não se compara com o cty.dat); os pontos são contados pelo continente dessa zona (I2XYZ/MM na zona 15 vale 1 ponto para um italiano, não zero como o mesmo país). As zonas entre dois continentes (20, 28, 40) e uma /MM sem zona valem como outro continente. No WPX /MM não muda o prefixo. O número de série enviado é o mais alto já enviado + 1, portanto depois de uma exclusão não se repete. Se é único ou começa em 001 em cada banda é o regulamento do concurso que decide (IARU R1 VHF/UHF/µW e quase todos os concursos VHF por km: por banda; Field Day di Ferragosto: único): a escolha pode ser lida em **Impostazioni › Dati e categoria di questo contest** (Configurações › Dados e categoria deste concurso), linha «Progressivo» (Número de série).

### Corrigir o log

| Ação | Como |
|---|---|
| Alterar um QSO | duplo clique na linha, ou **Modifica › Modifica QSO selezionato (o l'ultimo)** (Editar › Editar o QSO selecionado (ou o último)) |
| Apagar um QSO | Delete na linha, ou **Modifica › Cancella QSO selezionato** (Editar › Apagar o QSO selecionado) |
| Desfazer a última alteração | **Ctrl+Shift+Z**, ou **Modifica › Annulla ultima modifica al log** (Editar › Desfazer a última alteração no log) |
| Limpar a linha de entrada | **Alt+W** |

A janela **Modifica QSO** (Editar QSO):

| Caixa | O que faz |
|---|---|
| Ora UTC (aaaa-mm-gg hh:mm:ss) (Hora UTC (aaaa-mm-dd hh:mm:ss)) | hora do QSO |
| Frequenza (kHz) (Frequência (kHz)) | a banda é recalculada a partir da frequência |
| Modo | modo do QSO |
| Nominativo (Indicativo) | |
| Ricevuto: RST, Ricevuto: Locatore, … (Recebido: RST, Recebido: Locator, …) | uma caixa para cada elemento da troca do concurso (como os campos separados do ADIF: RST_RCVD, SRX, GRIDSQUARE…); se o QSO tiver valores a mais aparece **Ricevuto: altro** (Recebido: outro) |
| RST inviato (RST enviado) | se você o alterar e não mexer na troca enviada, também a troca é atualizada (RST_SENT no ADIF) |
| Progressivo inviato (Número de série enviado) | se mudar o número sem alterar a troca enviada, também a troca é atualizada |
| Scambio inviato (Troca enviada) | tal como aparece no Cabrillo (p. ex. 599 015) |

Uma cópia é alterada: o QSO no log só muda com OK. O desfazer vale para as inserções, alterações e exclusões feitas desde que o log foi aberto. **Non contare (X-QSO)** (Não contar): a caixa na janela de edição (botão direito na linha), ou o item do menu Modifica, mantém o QSO no log com 0 pontos e sem multiplicadores; a linha mostra «(non conta)» e no Cabrillo ele sai como `X-QSO:`, assim o correspondente não aparece como «não está no log». A estação pode ser trabalhada de novo. As linhas `X-QSO:` de um Cabrillo importado também não contam. Nos arquivos EDI, que não têm X-QSO, o QSO sai com 0 pontos.

### Horas de atividade e pausas (Ctrl+O)

Muitos regulamentos limitam as horas de atividade do operador único: CQ WPX 36 horas de 48, WAE 36 de 48, ARRL 10 m 36 de 48, Sweepstakes 24 de 30 (todas as estações), ARRL RTTY Roundup 24 de 30 com no máximo duas pausas, NAQP 10 de 12, IOTA 12 de 24 na categoria 12 horas, CQ WW e WPX «Classic» 24 de 48, VHF «6 horas» em no máximo dois períodos. CQ WW, ARRL DX e IARU HF não têm limites. **Visualizza › Ore di attività e pause** (Exibir › Horas de atividade e pausas) (Ctrl+O) mostra, para a categoria escolhida em *Dati e categoria di questo contest* (Dados e categoria deste concurso):

- as regras: horas máximas, pausa mínima, número máximo de pausas ou de períodos, regra dos 10 minutos e trocas de banda por hora nos multi, com a fonte do regulamento (os limites ainda não confirmados são marcados como provisórios);
- em destaque as horas usadas, as que restam (verde, laranja abaixo de 30 minutos, vermelho quando acabaram), a pausa em curso e quanta pausa você ainda precisa fazer para chegar ao fim;
- a linha do tempo do concurso: atividade em azul, pausas válidas em verde, intervalos curtos demais (que contam como atividade) em laranja, pausas declaradas acima da barra, «agora» em vermelho;
- a lista dos trechos sem QSO, com os que valem como pausa e os que não;
- as dicas: a que horas acabam as horas se você operar sem parar, quantas pausas restam, as horas do dia com menos QSOs até agora (as melhores para parar).

**Como se contam.** Como fazem os log checkers, cada minuto com pelo menos um QSO (ou um QTC no WAE) é atividade; uma série de minutos sem QSO é uma pausa válida só se atingir a duração mínima, senão conta como atividade. Entre dois QSOs deixe, portanto, um minuto a mais que o mínimo: para uma pausa de 60 minutos, depois de um QSO às 12:00 o seguinte às 13:01 ou depois (12:00 → 13:00 deixa só 59 minutos livres). O tempo antes do primeiro QSO e depois do último é pausa; no Stew Perry também esses minutos contam como atividade se o intervalo for menor que 30 minutos. No ARRL RTTY Roundup valem só as duas pausas mais longas. Se você ultrapassar o limite, o programa diz a partir de que hora e quantos QSOs correm o risco de não contar (muitos regulamentos contam só as primeiras horas). É só um aviso: você pode continuar registrando e os QSOs a mais ficam no log e na pontuação (também no Sweepstakes, 24 horas de 30): quem decide é o log checker.

**Pontuação Classic.** Se na categoria houver o overlay CLASSIC (CQ WW, CQ WPX), embaixo da pontuação aparece «Classic (prime 24 h di attività)» (Classic (primeiras 24 h de atividade)) com a pontuação só das primeiras 24 horas de atividade, contadas como acima com pausas de pelo menos 60 minutos: o regulamento diz que, se o log tiver mais, contam só as primeiras 24. Se você as ultrapassou, a linha diz a partir de que hora os QSOs não contam para o Classic; a pontuação normal continua sendo a do log inteiro. A mesma linha está no resumo e na verificação do regulamento.

**FT4 Field Day, categorias de 12 horas.** Em «Tempo» escolha 12-HOURS: o programa conta sozinho as 12 horas de relógio UTC com mais pontos, mesmo que não sejam seguidas; ao lado da pontuação você lê por exemplo «(12/20 h)».

**Pausas declaradas.** «Inizio pausa» (Início da pausa) e «Fine pausa» (Fim da pausa) marcam a pausa que você está fazendo; «Aggiungi pausa…» (Adicionar pausa…) registra uma à mão (`gg/mm hh:mm - gg/mm hh:mm`, ou só `hh:mm - hh:mm`, com uma nota depois do ponto e vírgula). O programa diz se é válida, se é curta demais ou se há um QSO dentro dela. Contam sempre os minutos sem QSO do log: declarar a pausa serve para acompanhá-la. O início do concurso é obtido do regulamento e do primeiro QSO; com «Cambia inizio…» (Mudar início…) você o escolhe. **QSOs de teste.** Na hora de início, se no log houver poucos QSOs (no máximo 30) feitos nas três horas anteriores, o programa pergunta se deve arquivá-los e recomeçar de 001; uma cópia completa do log fica na pasta dos logs, em um arquivo `.prova-….yalog`. A janela não toma o foco, então você pode continuar digitando. Se o regulamento não indicar a hora, a pergunta só aparece depois que você a escolher com «Cambia inizio…».

**CQ Bande Basse Italia, 160 m.** O regulamento permite no máximo 10 minutos desde o primeiro QSO em 160, depois 10 de pausa; um QSO em outra banda encerra a sessão. Ao lado do relógio há a contagem regressiva («160 m: até 18:42» ou «160 m: pausa até 18:53»), com um aviso 2 minutos antes do fim. Um QSO durante a pausa pode ser registrado, mas o programa avisa. O número MDXC recebido é escrito no terceiro campo: vale 10 pontos (20 para IQ e IY).

Quando restam 30 e 10 minutos de atividade, e quando acabam, aparece um aviso na barra de baixo (pode ser desligado na mesma janela).

**Relógio.** Ao iniciar, o programa pede a hora a um servidor NTP (pool.ntp.org, depois time.google.com) e avisa se o relógio do PC errar mais de 2 segundos, dizendo quanto: corrija-o no Windows antes do concurso, porque os horários dos QSOs vêm do PC. A hora do PC não é alterada. A verificação pode ser desligada, ou refeita na hora, na janela das horas de atividade; se não houver rede ou a porta UDP 123 estiver fechada, nada acontece.

### Verificação do regulamento e QSOs a revisar

**File › Verifica del regolamento** (Arquivo › Verificação do regulamento) verifica o log antes do envio: categoria, potência enviada na troca acima do máximo da categoria (ARRL DX de fora de W/VE: «Potenza inviata 1000 W, categoria LOW (max 100 W)» (Potência enviada 1000 W, categoria LOW (máx. 100 W))), QSOs não admitidos ou fora do segmento, horas de atividade e pausas, pontuação Classic se declarada, regra dos 10 minutos e mudanças de banda nos multi, números de série que não crescem, onde e quando enviar o log. Embaixo fica a lista dos **QSO da rivedere** (QSOs a revisar), um por linha com o motivo:

- indicativo que não está no MASTER.SCP (para /P, /MM e similares vale também o indicativo de casa): «unico, non in MASTER.SCP» (único, fora do MASTER.SCP) se você o trabalhou uma vez só, senão quantas vezes;
- sem MASTER.SCP carregado, todos os indicativos únicos;
- zona CQ ou ITU diferente da esperada: da call history, ou do cty.dat nos países com uma zona só (para EUA, Canadá, Rússia asiática, Austrália, Brasil e os outros países com várias zonas só da call history). As /MM do CQ WW não são comparadas.
- concursos VHF: distância acima do máximo plausível para a banda e o modo, «spesso un locatore copiato male» (muitas vezes um locator copiado errado). Máximos em fonia e CW: 4 m 6000 km, 2 m 2000, 70 cm 1500, 23 cm 1200, 13 e 9 cm 1000, 6 e 3 cm 900, 24 GHz 600, ondas milimétricas 400–200; com FT8/FT4 e meteor scatter (MSK144, JT6M, FSK441) um pouco mais (2 m: 2500 e 2400 km). Os 6 m (Es, F2) não são verificados.
- ARRL 160 m: seção ARRL/RAC que não bate com a área do indicativo (p. ex. W1ABC que passa STX; KH6 = PAC, KL7 = AK, KP4 = PR ou VI, VE3 = ONE/ONN/ONS/GH). Durante o QSO o mesmo aviso aparece embaixo dos campos («— accettata come scritta» (aceita como escrita)) e o QSO é registrado como está: nos EUA pode-se operar fora da própria área, o portátil «W1ABC/5» vale para a área 5.
- valor aceito fora da lista (p. ex. «sezione QQQ non in elenco» (seção QQQ fora da lista) nos concursos UBA, ou um powiat do SP DX RTTY que não está na lista oficial).
- zona, província, seção, ilha ou locator diferentes dos que a mesma estação passou nos outros QSOs: «Zona 04, nos outros QSOs 05»;
- indicativo trabalhado uma única vez e quase igual a outro contatado várias vezes: «parecido com K5ZD, contatado 3 vezes».

**ARRL 10 m, troca mista.** W/VE e XE (também KH6 e KL7) passam estado ou província, os DX um número de série. Se um DX passa uma sigla ou um W/VE/XE passa um número, o QSO é registrado como escrito, com um aviso embaixo dos campos («… — accettato come scritto» (aceito como escrito)) que não bloqueia; a verificação do regulamento diz quantos são. O QSO vale os seus pontos; um número no lugar do estado não dá o multiplicador, enquanto para um DX o multiplicador vem de qualquer modo do indicativo.

**Duplo clique** em uma linha abre **Modifica QSO** (Editar QSO); depois do OK a lista é atualizada. Os indicativos certos ficam como estão: a lista serve para conferi-los, não remove nada.

No WAE vem em seguida a lista dos **QTC da rivedere** (QTCs a revisar), uma linha por série: hora fora do período do concurso; indicativo de uma linha recebida que não está no MASTER.SCP (se carregado); série incompleta (menos linhas do que as declaradas em «n/m») ou linha sem hora, indicativo ou número; numeração das próprias séries pulada, repetida ou para trás, e série da mesma estação recebida duas vezes; mais de 10 QTCs com a mesma estação; QSO informado à própria estação; QTC na direção não admitida (EU-EU, ou DX-DX em CW/SSB).

## 6. Macros F1–F12

As teclas F1–F12 (ou os botões à direita da linha de entrada) enviam a macro do modo atual: CW, RTTY (também PSK e os outros modos digitais) ou a mensagem de voz em SSB, FM e AM. No botão aparece a etiqueta da macro.

**Botão direito sobre um botão**: se abre **Macro e messaggi vocali** (Macros e mensagens de voz) precisamente no campo dessa tecla e desse modo.

### Macros padrão

| Tecla | CW | RTTY | SSB (etiqueta) |
|---|---|---|---|
| F1 | `CQ TEST * * TEST` | `CQ TEST * * TEST` | CQ |
| F2 | `{EXCH}` | `! {EXCH} {EXCH} !` | Scambio (Troca) |
| F3 | `TU *` | `TU * TEST` | TU |
| F4 | `*` | `* *` | Mio call (O meu indicativo) |
| F5 | `!` | `!` | Suo call (O indicativo dele) |
| F6 | `QSO B4` | `QSO B4 TU` | QSO B4 |
| F7 | `?` | `AGN?` | ? |
| F8 | `AGN` | `AGN AGN` | AGN |
| F9 | `NR?` | `NR? NR?` | NR? |
| F10 | `{SPOT}` | `QRV QTC?` | Spot |
| F11 | `{WIPE}` | `{WIPE}` | Wipe |
| F12 | `QRZ? *` | `QRZ? *` | QRZ |

### Variáveis

| Variável | Passa a |
|---|---|
| `*` ou `{MYCALL}` | o seu indicativo |
| `!` ou `{CALL}` | o indicativo que está no campo |
| `#` ou `{NR}` | o número de série a enviar (3 algarismos) |
| `{EXCH}` | a troca a enviar conforme o concurso |
| `{LOC}` | o seu locator |
| `{WIPE}` | não transmite: limpa a linha de entrada |
| `{SPOT}` | não transmite: envia ao cluster o spot do indicativo do campo na frequência atual |
| `{LOG}` | registra o QSO depois da mensagem, em CW, RTTY e fonia. Com a troca incompleta não transmite e avisa; com o campo do indicativo vazio envia apenas a mensagem |
| `<` e `>` (só CW) | velocidade +2 ou −2 WPM a partir desse ponto; no fim da mensagem volta à anterior |
| `{CR}` (só RTTY) | quebra de linha nesse ponto |

Em CW 599 passa sempre a 5NN; no número de série os zeros e os noves são abreviados segundo **Numeri tagliati in CW** (Números abreviados em CW) (capítulo 15). As zonas e os outros campos ficam sempre em algarismos: no CQ WW se envia «5NN 15», mesmo quando o número de série do QSO é o mesmo número da zona. No ARRL DX de fora de W/VE a potência é enviada exatamente como você a escreve em *Potenza (W)* (Potência (W)) nos dados da estação («5NN 100», «5NN 1000»): nada de 1K ou KW automáticos e nada de números abreviados; se preferir «KW» ou «1TT», escreva-os nas macros.

As macros de fábrica não têm `{LOG}`: para usá-lo, escreva-o no fim da mensagem de despedida, por exemplo F3 = `TU * {LOG}`. Com o ESM ligado o QSO é registrado de qualquer forma uma única vez.

### Quebra de linha automática em RTTY

Na seção RTTY da janela das macros existe **A capo automatico — A capo prima e dopo ogni macro RTTY (consigliato)** (Quebra de linha automática — Quebra de linha antes e depois de cada macro RTTY (recomendado)), ativada por padrão. Cada macro começa em uma linha nova e termina com uma quebra de linha, como no MMTTY e nos programas de concurso: quem recebe vê cada passagem na sua própria linha. Desativada, só é transmitido o texto seguido de um espaço.

### Importar as macros do N1MM

**File › Importa › Macro N1MM (.mc)…** (Arquivo › Importar › Macros N1MM (.mc)…) lê um ou mais arquivos `.mc`. São usadas as teclas F1–F12 da primeira seção (RUN); as macros S&P que se seguem não são lidas. O grupo é deduzido assim: arquivos com WAV ou com «SSB» no nome → mensagens de voz; «Digi» ou «RTTY» no nome, ou `{TX}` no texto → RTTY; caso contrário CW. As variáveis do N1MM são convertidas (`{SENTRST}` → 599, `#` → `{NR}`); as que o YA-CONTEST não conhece são removidas.

## 7. CW

### Transmissão

O manipulador é escolhido em **Impostazioni › Radio, keyer e audio › Manipolazione CW** (Configurações › Rádio, manipulador e áudio › Manipulação CW):

| Opção | Como transmite |
|---|---|
| none | nenhum manipulador |
| winkeyer | WinKeyer na porta escolhida; velocidade, peso e tempos do PTT vêm do YA-CONTEST |
| dtr / rts | linha DTR ou RTS de uma porta serial (também a mesma do CAT, com a ponte interna) |
| audio | tom CW para a entrada de áudio do rádio, que fica em USB/AM/FM |
| cat | o CW é gerado pelo rádio via CAT, se o Hamlib o permitir |

Com DTR/RTS, se o PTT usar a mesma linha do manipulador, não se usa um PTT separado.

**Velocidade.** PgUp / PgDn: ±2 WPM, imediatamente também no manipulador (de 10 a 60 WPM). A velocidade fica salva. Nas macros `<` e `>` a alteram durante um trecho.

**CW via CAT.** A velocidade do YA-CONTEST vai também para o manipulador do rádio, se ele aceitar o comando; caso contrário fica a definida no rádio. Os **Yaesu** (p. ex. FTDX10, FT-891) só transmitem palavras inteiras: o que você digita no teclado CW sai com o espaço, ou após uma breve pausa, e cada palavra espera o fim da anterior. Os Icom, Kenwood e Elecraft também aceitam uma letra de cada vez. **Teclado CW via CAT** (Configurações › Rádio, manipulador e áudio) permite escolher: automático, letra por letra, por palavras inteiras. Se algo não funcionar ligue **Registro detalhado**: o arquivo `dettaglio.log` na pasta de diagnóstico diz o que saiu, quando e com qual erro.

**Peso.** **Peso del CW** (Peso do CW): 50 = normal (traço = 3 pontos), mais alto = sinais mais pesados, de 25 a 75. Vale para DTR/RTS, WinKeyer e áudio.

**Esc** para imediatamente a transmissão, esteja onde estiver o foco.

O texto transmitido aparece em vermelho no painel **Testo ricevuto** (Texto recebido), em uma linha nova, **caractere a caractere à medida que sai** (com WinKeyer e com o manipulador em DTR/RTS; com o CW via CAT tudo no início), quando o painel está visível (CW com o decodificador ativado). Se interromper com **Esc** vê até onde chegou.

### Teclado CW (Ctrl+K ou Alt+K)

Só em CW. **Ctrl+K** ou **Alt+K** abre a pequena janela **Tastiera CW** (Teclado CW):

- ao abrir, o PTT é ativado (depois da verificação do multioperador e do amplificador);
- cada caractere que você digita sai imediatamente (com o CW via CAT dos Yaesu, cada palavra); apagar não recupera o que já foi transmitido;
- **Enter**, ou de novo **Ctrl+K** / **Alt+K**, fecha a janela depois do último caractere em fila e liberta o PTT;
- **Esc** para imediatamente a transmissão e fecha, mesmo enquanto se espera a última palavra;
- o texto enviado aparece em vermelho no Testo ricevuto, à medida que sai.

Em RTTY **Ctrl+K** / **Alt+K** leva, em vez disso, o cursor para a caixa de texto livre (ver o capítulo RTTY).

É necessário um manipulador CW configurado; em outro modo o programa diz «Tastiera CW: passa prima in CW» (Teclado CW: passe primeiro para CW).

### Recepção: decodificador e cascata

Com o **Decodificatore CW** (Decodificador CW) ativado (padrão), em modo CW o painel **Testo ricevuto** mostra o texto decodificado a partir da entrada de áudio do rádio, com a **cascata horizontal** por cima. O decodificador vem do CWKey de IZ0JNY.

- O decodificador engata o sinal dentro do filtro CW lido do rádio (se o rádio não o informar, o indicado em **Filtro CW della radio** (Filtro CW do rádio), padrão 500 Hz) em torno do **Pitch CW** (Tom CW) (padrão 600 Hz) e o acompanha.
- O **DeepCW** (rede neuronal de e04, adaptação de IZ0JNY) copia muito melhor os sinais fracos e com QSB, com cerca de 2 segundos de atraso no texto; a velocidade e o engate continuam a ser os do decodificador clássico. Não existe no pacote para Windows 7.
- A linha de estado do painel indica a velocidade (com «~» enquanto não estiver engatado), a frequência decodificada, o tom, a SNR e se o DeepCW está ativo.

**A cascata CW.** O tempo corre da esquerda para a direita (o presente à direita), a frequência está na vertical. A faixa do sinal decodificado está realçada e por baixo aparecem as letras decodificadas, alinhadas com os sinais.

| Mouse | Efeito |
|---|---|
| clique em um traço | com o rádio conectado, o rádio se desloca para o sinal, que cai no pitch (batimento zero); sem rádio, o decodificador se desloca para essa frequência |
| clique direito em um traço | split: a frequência de transmissão vai para o sinal clicado, a recepção fica onde está; clique direito na linha do pitch = split desligado |
| roda | segundos visíveis (de 3 a 20): menos segundos = desliza mais depressa e os sinais ficam mais largos |
| Ctrl + roda | intensidade |
| Shift + roda | branco dos sinais fortes: a 0 a escala para no verde |

O menu pendente no título do painel escolhe os segundos visíveis: 3, 5, 8, 10, 15, 20 s (padrão 10); a escolha é mantida.

O texto decodificado não mostra as horas; com as horas UTC vai para o arquivo `log/decodifica_AAAAMMGG.txt`.

**Indicativos do descodificador.** O programa lê o texto descodificado e tira dele o indicativo mesmo quando chega «grudado», como acontece com sinais reais: em «CQCQW3RJ W3R J W3RJ» separa o CQ colado na frente, junta os pedaços partidos («W3R J» → W3RJ) e fica com a forma repetida mais vezes. Um indicativo vale se chegou duas vezes ou depois de CQ, TEST, DE ou QRZ; o MASTER.SCP, o call history e o log o confirmam (um que os bancos de dados não conhecem precisa ser repetido e vir depois de CQ). Quando o reconhece, o indicativo fica **verde** no texto recebido (o clique em «CQCQW3RJ» põe W3RJ no campo), embaixo do campo e no topo do check partial aparece **«Dal decodificatore: W3RJ (CQ)»** (Do descodificador) (clique = no campo) e na band map nasce um spot **SKM** na sua frequência. Em **S&P**, se o campo do indicativo estiver vazio, o indicativo vai para lá sozinho (caixa **Nominativo dal decodificatore** (Indicativo do descodificador), ligada por padrão; nunca para um duplicado); em **RUN** o campo não é tocado: basta um clique. Depois de um QSY de mais de 150 Hz recomeça do zero.

**Skimmer de áudio (banda passante do receptor).** Com a caixa ligada (padrão), o mesmo áudio do rádio vai também para um skimmer que descodifica **ao mesmo tempo todos os CW dentro do filtro** (de 200 a 3200 Hz de tom, até 8 sinais, os mais fortes primeiro, separados até por só 70 Hz), não só o que está no pitch. Os indicativos que chamam **CQ ou TEST** (p. ex. «CQ IZ0JNY», «TEST IZ0JNY») ou que se repetem vão para a band map como spots **SKM** (losango azul-claro, «SKM nn wpm»), na frequência verdadeira: dial + (tom − pitch), invertido em CW-R. Para ver mais deles convém o filtro largo (2,4–3 kHz): o filtro dedicado padrão em CW é de 600 Hz e pode ser alargado com Ctrl+Shift+F ou nas configurações (capítulo 10); enquanto se transmite o skimmer não escuta e a cada QSY recomeça. A linha de estado do painel diz quantos canais estão abertos e quantos spots ele deu. Aguenta bem os sinais limpos a partir de cerca de 5 dB acima do ruído em 500 Hz (cerca de 10 dB no seu canal de 31 Hz), mesmo a 38 WPM; com QRM, QSB forte ou manipulação manual irregular pode perder ou errar caracteres, por isso só vale o que se repete ou vem depois de CQ/TEST.

**Descodificação guiada pelo MASTER.SCP e pela call history.** Com a caixa ligada (padrão; Impostazioni › Radio, keyer e audio (Configurações › Rádio, manipulador e áudio), vale para CW e RTTY) os indicativos do descodificador e dos skimmers são comparados com os que se espera ouvir: MASTER.SCP/Master.dta, call history, indicativos já no log e os que estão na band map (estes dois últimos pesam mais). A comparação leva em conta os erros típicos do modo: em CW pontos e traços trocados, perdidos ou a mais (E↔T, S↔H, H↔5), um E ou um T espúrio na frente ou atrás, um caractere partido ou dois fundidos (W → AT), um caractere não reconhecido «*»; em RTTY a troca letras/algarismos perdida (DLQABC → DL1ABC) e os bits errados do código; em ambos as palavras coladas pelo espaço perdido («DL1ABCTEST»). Várias cópias do mesmo indicativo com erros diferentes se somam. As regras: um indicativo lido que já está em uma lista **não é alterado** salvo provas muito mais fortes; um que tem a forma certa mas não está em nenhuma lista (uma **estação nova**) fica como está, com o **«?»**, e só é corrigido se o candidato já estiver no log ou na band map; um texto que não é um indicativo («TDL1ABC», «W*WP») só é corrigido se o candidato for claramente o mais provável. O **texto recebido nunca é reescrito**: no painel fica o que foi descodificado; a proposta «Dal decodificatore: DL1ABC (CQ · letto TDL1ABC)» (Do descodificador: DL1ABC (CQ · lido TDL1ABC)) mostra o texto lido ao lado; um indicativo **incerto** aparece com o **«?»** e mais apagado, e em S&P só vai sozinho para o campo se chegou igual várias vezes sem correções (estação nova), nunca se for uma correção incerta; na band map um spot SKM incerto fica em itálico com «?» e «forse …» (talvez …, a alternativa mais provável), um corrigido traz «letto …» (lido …) no comentário. Em RTTY os indicativos chamados depois de CQ/TEST/DE/QRZ ou repetidos (também dentro das palavras { } do Repeat Match) são destacados e propostos como em CW, mas o campo não é preenchido sozinho. Nos concursos que proíbem os bancos de dados (p. ex. WRTC) usam-se só os indicativos do log. Medidas no banco de testes (`YaBench calls`, áudio sintético com indicativos verdadeiros do MASTER.SCP, um em cada cinco tirado da lista como estação nova): indicativos certos em CW de 52 para 55 % (58 % com a band map), em RTTY com DeepRTTY de 66 para 68 % (73 % com a band map; a −12 dB de 24 para 34 %, 48 % com a band map), nenhum indicativo certo trocado por um errado e nenhuma estação nova estragada; detalhes em tools/bench/README.md.

## 8. RTTY

### Transmissão

**Impostazioni › Radio, keyer e audio › Trasmissione RTTY** (Configurações › Rádio, manipulador e áudio › Transmissão RTTY):

| Opção | Como transmite |
|---|---|
| afsk | tons de áudio (mark e space) para o rádio, a partir da placa de som, do áudio LAN ou do TCI |
| fsk-dtr | FSK na linha DTR de uma porta serial |
| fsk-rts | FSK na linha RTS |
| fsk-uart | FSK a partir de uma porta serial a 45,45 baud |

**Tono mark** (Tom mark) (padrão 2125 Hz; para rádios antigos pode ser usado 1275) e **Shift** (padrão 170 Hz) valem para a transmissão AFSK e para a recepção. Também podem ser alterados na coluna RTTY (mais abaixo, «Recepção»). O Hamlib não fornece o tom mark do rádio: em FSK, escreva aqui o mesmo valor do menu do rádio.

**FSK em DTR/RTS e porta compartilhada.** A porta FSK é a escolhida em **Porta FSK**; se estiver vazia, a do PTT por linha, ou então a do CW em DTR/RTS (p. ex. uma interface em COM2), ou então a do CAT. Assim FSK, CW e PTT podem estar na mesma porta. Se o FSK estiver selecionado mas a linha ou a porta não estiverem disponíveis, o programa **não transmite** e informa isso: com o rádio em RTTY o áudio AFSK daria só o mark.

**Ritardo PTT → RTTY** (Atraso PTT → RTTY) (padrão 150 ms): antes do primeiro caractere. Em AFSK é transmitido o tom do mark, em FSK o PTT fica ativado no mark; quem recebe engata e não perde as primeiras letras.

O texto transmitido aparece em vermelho no painel **Testo ricevuto** (Texto recebido), em uma linha nova, **à medida que sai**: em FSK caractere a caractere tal como o manipulador o envia, em AFSK seguindo os tempos da transmissão (atrasos do PTT, tom do mark, cerca de 165 ms por caractere a 45,45 baud). Com **Esc** o eco para onde a transmissão parou. No arquivo `decodifica_AAAAMMGG.txt` fica marcado `[TX]`.

### Texto livre RTTY

Por baixo do texto recebido, só em RTTY, existe uma caixa de 2–3 linhas para escrever texto livre, como a janela de transmissão do MMTTY (uma só em telas pequenas):

| Tecla | O que faz |
|---|---|
| Enter, ou o botão vermelho **TX** na caixa | transmite o texto escrito (com a quebra de linha antes e depois, se a caixa das macros RTTY estiver ativada) e esvazia a caixa |
| Shift+Enter | quebra a linha dentro da caixa, sem transmitir |
| Esc | esvazia a caixa |
| Ctrl+K, Alt+K | em RTTY levam o cursor para a caixa |

**Transmitir enquanto digito** (opcional, janela das macros, seção RTTY): o PTT é ativado no primeiro caractere e as letras saem imediatamente, sem esperar o Enter. **Enter** (ou **TX**) fecha depois da última, **Esc** para tudo; após 20 segundos sem digitar a transmissão se encerra sozinha. Apagar não recupera o que já foi transmitido. Em FSK, quando você não digita, saem os caracteres de repouso que mantêm sincronizado quem recebe; em AFSK o texto sai em grupos e nas pausas não há tom.

### Recepção

Em RTTY o painel **Testo ricevuto** mostra à esquerda o texto do motor IonoTTY de OK2ZAW e à direita uma **coluna** com o espectro e a **cascata vertical**, a **cruz de sintonia**, as configurações de RTTY e os controles de **sintonia do rádio** (abaixo da cruz, ou ao lado se o painel for baixo). A linha de estado fica no título.

| Comando | O que faz |
|---|---|
| linha de estado | shift, centro do par (com o desvio do AFC), SNR, engatado / em procura, invertido, tom excluído |
| decoder: C (DeepRTTY) / A / B | qual decodificador é mostrado; a escolha é mantida de uma inicialização para a outra (padrão C) |
| AFC | o decodificador segue o centro do par dentro de ±60 Hz (desativado: ±20 Hz). Ativado por padrão |
| ATC | nivela os dois tons: o desvanecimento seletivo (um tom que desaparece) não faz perder caracteres. Ativado por padrão |
| { } | Repeat Match ativado ou desativado. Ativado por padrão |
| mark / shift | tons em Hz: digite e confirme com Enter, ou use as setas para cima/baixo e a roda (±5 Hz). O decodificador, a cascata, a cruz e o filtro do rádio os acompanham |
| filtro (p. ex. 250 Hz) | largura lida do rádio; clique = estreito / largo |
| Altre… (Outras…) | abre Impostazioni › Radio, keyer e audio (Configurações › Rádio, manipulador e áudio) |

AFC, ATC, { }, mark e shift são aplicados imediatamente e ficam salvos.

**Cruz de sintonia.** Como o XY scope do MMTTY: o mark desenha uma elipse horizontal (M), o space uma vertical (S). Com a sintonia certa as duas elipses ficam retas e em cruz; se elas se inclinam e encurtam, o sinal está fora de sintonia; se uma desaparece, o shift é diferente ou falta esse tom. A cruz usa os tons configurados, não os que o AFC acompanha, e assim dá para ver quanto falta.

**Sintonia do rádio.** Para quem usa o rádio a distância e não tem o botão de sintonia à sua frente: **−** e **+** deslocam o rádio em 1 kHz, 100 Hz ou 10 Hz (mantidos pressionados, continuam), e a roda do mouse sobre o painel, em 10 Hz (com Shift 100 Hz); a linha RIT desloca só a recepção, em 10 Hz, e um clique em «RIT» zera o valor. **Centra** (Centralizar) desloca o rádio até o sinal RTTY captado cair nos tons configurados. Em todos os modos a roda funciona também sobre a frequência no alto: muda o algarismo que está sob o mouse. Durante a transmissão o rádio não se desloca. Se o painel for pequeno demais, os botões não aparecem e resta a roda sobre a frequência.

### Os três decodificadores

| Decodificador | O que é |
|---|---|
| A | decodificador do IonoTTY com o filtro de tons **raised cosine** (−6 dB = baud), como no 2Tone |
| B | decodificador do IonoTTY com soma móvel, ATC e sincronização bayesiana; suporta melhor o flutter e o desvanecimento |
| C | **DeepRTTY**, rede neuronal de e04: de longe o melhor a 45,45 Bd e 170 Hz |

O decodificador C só funciona a 45,45 Bd com shift de 170 Hz. Se não funcionar (shift diferente) ou se um tom estiver excluído, com C escolhido é mostrado o A. Se existir MASTER.SCP, o decodificador C o usa para corrigir os indicativos. Nos PC sem AVX2 e com 1–2 processadores o decodificador C trabalha em modo leve (texto cerca de 4 s atrasado).

Medições na bancada de testes (dezembro de 2026, erros nos caracteres): com ruído branco o C não erra até −6 dB e erra 2 % a −9 dB, enquanto A e B perdem 4–14 % mesmo com sinal forte. O único caso em que o A supera o C é uma portadora CW a 60 Hz ao lado do sinal. O raised cosine baixa o erro médio do A de 16,1 para 15,4 %; no B piora, por isso só está no A.

### A cascata RTTY

Frequência na horizontal. Em cima o espectro (10 dB por divisão), por baixo a cascata com a linha mais recente em cima. As linhas laranja são o mark (contínua) e o space (tracejada), com uma faixa de ±0,8 baud; os triângulos verdes mostram onde o AFC segue realmente o sinal (quando está engatado e a SNR é de pelo menos 6 dB). Sob o mouse, duas linhas tracejadas mostram onde ficarão o mark e o space com o clique, e a frequência em Hz. Embaixo à direita: AFC, SNR, REV se o sinal estiver invertido, largura.

**Largura.** Com placa de som ou áudio LAN a janela é de **600 Hz em torno do par** (roda: 600, 500, 350 Hz): o rádio já filtrou, os filtros RTTY são estreitos. Toda a banda 0–3000 Hz servirá com um SDR, que hoje ainda não é uma fonte de recepção.

| Mouse | Efeito |
|---|---|
| clique no meio entre os dois traços | sintonia: mark e space se deslocam em torno do ponto clicado |
| clique em um tom (mark ou space) | **o exclui** (silenciamento à 2Tone), útil com QRM em um tom: a decodificação usa o outro |
| novo clique no tom excluído, ou no centro do par | o tom é retomado: de novo em ambos |
| clique direito | tons HAM: volta ao mark e ao shift das configurações |
| roda | largura (para cima = mais estreita) |
| Ctrl + roda | luminosidade |
| Shift + roda | contraste |

Largura, luminosidade e contraste ficam salvos. O tom excluído aparece velado em cinza com «✕» na etiqueta; o silenciamento vale para os decodificadores A e B.

### Repeat Match

Ideia do 2Tone (G3YYD). Em um concurso, indicativos e trocas se repetem («IC8TEM IC8TEM», «599 123 123»). Quando uma palavra volta, as cópias são combinadas: com A e B **bit a bit** (LLR dos bits), com C **caractere a caractere** (confiança da rede). A palavra combinada aparece **entre { }**, em azul-claro, no fim da palavra mostrada, se for diferente das recebidas imediatamente antes. Contam as palavras de pelo menos 3 caracteres, procuradas entre as últimas 12.

### Texto clicável, algarismos e letras

| Mouse sobre o texto | Efeito |
|---|---|
| clique em uma palavra | para o campo do indicativo |
| Ctrl + clique em um indicativo | em espera: trabalha-se depois do QSO em andamento (veja abaixo) |
| Shift + clique | toda a troca da linha (veja abaixo); se na linha não houver troca, a palavra para um campo da troca |
| clique em um número, em um locator de 6 caracteres, ou em uma palavra formada só pelas letras Q…P; com o indicativo já escrito, também em uma sigla sem algarismos (KR, MA) | toda a troca da linha, como Shift + clique |
| arrastar | seleciona; o clique usa a seleção |
| botão direito sobre uma palavra | letras ↔ algarismos (p. ex. «TOO» → «599», «QPQ» → «101»); de novo, volta a como foi recebida |

As palavras convertidas com o botão direito aparecem em laranja.

**Apagar o texto.** Em CW o **botão direito** no Texto recebido, e em RTTY o botão direito longe das palavras, abre o menu **Apagar o texto**.

**Indicativos em espera.** Enquanto você trabalha uma estação, **Ctrl + clique** em outro indicativo o coloca em espera, em uma linha acima do texto livre, com as cores do band map. Em RUN, registrado o QSO, o próximo vai sozinho para o campo; com Enter (ESM) sai uma única mensagem no lugar de F3: `DL1ABC TU NOW OK2XYZ 599 124 124 OK2XYZ`. Clique em um indicativo em espera: para o campo agora; botão direito: remove. As estações já trabalhadas não entram; ao mudar de modo, ou de frequência em mais de 1 kHz, a linha é esvaziada.

**Troca da linha inteira.** Um clique na troca preenche todos os campos de uma vez, pegando os valores repetidos uma vez só: «599 123 123» → 599 e 123; «599 KR KR» → 599 e KR; «599 05 MA 05 MA» → 599, 05 e MA. Indicativos, TU, DE, BK e as outras palavras de serviço são pulados. Se as repetições não coincidem («599 123 128»), vai para o campo o valor mais provável (o que está na lista, depois o mais repetido, depois o mais próximo do número de série já recebido da mesma estação) e embaixo dos campos aparece **«scambio incerto: Nr 123/128 — controlla»** (troca incerta: Nr 123/128 — confira), até você alterar os campos. Vale em todos os concursos RTTY e nos outros modos digitais.

**Algarismos perdidos (FIGS perdido).** Em RTTY um número pode chegar em letras: as dez letras da fila de cima (Q W E R T Y U I O P) são os algarismos 1…0. Um valor enviado para um campo numérico (RST, número de série, zona…) é convertido sozinho, mas só se o resultado for plausível para esse campo (RST 5x9, zona CQ 1–40…). Nos campos alfabéticos e no indicativo nada muda. O valor vai para o primeiro campo da troca vazio (ou com 599/59), saltando o RST.

### QTC no WAE em RTTY

Com a sessão QTC aberta (Ctrl+Z) em recepção, as linhas do texto recebido preenchem sozinhas a tabela, tanto com espaços (`0000 IC8TEM 999`) quanto com hifens (`0000-IC8TEM-999`) ou com barras; o cabeçalho `QTC 43/8` preenche a série.

Quem procura as linhas é uma pequena **rede neural** que roda no PC, sem Internet: ela reconhece hora, indicativo e número mesmo quando um caractere está corrompido ou há outro texto em volta. As linhas das quais tem certeza ficam verdes, as outras **amarelas**: olhe o texto e depois confirme com **OK** ou peça **AGN**. Se a mesma linha chegar duas vezes diferente, fica amarela enquanto as duas cópias não coincidirem.

> ⚠ Atenção: Com muitos erros de recepção, até uma linha verde pode estar errada: um caractere trocado por outro possível (DL5JS → DL6JS) não se percebe no texto. Na dúvida, peça AGN. A rede foi treinada com texto RTTY gerado no computador, não com gravações do ar.

## 9. SSB, mensagens de voz e QTC

### Mensagens de voz como no WavPTT

Em SSB, FM e AM as teclas F1–F12 reproduzem um arquivo WAV cada uma, com o PTT ativado. Uma tecla pressionada durante a transmissão vai **para a fila**: 50 ms de pausa e o PTT continua ativado. **Esc** interrompe e esvazia a fila.

Em **Impostazioni › Macro e messaggi vocali…** (Configurações › Macros e mensagens de voz…), seção Fonia:

| Caixa | O que faz |
|---|---|
| Volume | logarítmico: 0 = silêncio, 1 ≈ o arquivo tal como está (padrão), 50 ≈ ×32, 100 = ×1000; os picos acima do máximo são limitados |
| Filtro | nenhum, 300–2700 Hz (padrão), 500–2400 Hz, 500–2100 Hz: passa-banda Butterworth de 4.ª ordem, depois do compressor |
| Compressore (Compressor) | Spento (Desativado), 3 (padrão) … 13 dB: 2:1, os picos mais fortes descem esses dB, depois outros tantos dB de recuperação |
| Ritardo PTT → voce (ms) (Atraso PTT → voz (ms)) | espera entre a ativação do PTT e o início da mensagem, 0–300 (padrão 100) |

Para cada tecla, uma linha **SSB F1…F12**:

| Elemento | O que faz |
|---|---|
| Etichetta (Etiqueta) | o texto no botão |
| Testo (Texto) | lembrete do que diz a mensagem |
| File WAV (Arquivo WAV) | o arquivo; com **…** você o escolhe e ele é copiado para a pasta `WAV` do perfil |
| ▶ | audição de teste na placa de som padrão, sem PTT, com o volume, o filtro e o compressor escolhidos |
| ■ | para a audição |
| composta | depois do arquivo, o indicativo dito letra a letra |
| registra | a tecla também registra o QSO, como `{LOG}`; vale mesmo sem arquivo WAV, se você disser a despedida de viva voz |

**Voz composta.** Na pasta `voce` do perfil (**Impostazioni › Macro e messaggi vocali… › Voce composta › Apri la cartella** (Configurações › Macros e mensagens de voz… › Voz composta › Abrir a pasta)) coloque uma gravação por letra e algarismo: `a.wav` … `z.wav`, `0.wav` … `9.wav`, e `stroke.wav` para a barra «/». Uma mensagem marcada «composta» diz o indicativo do campo com estas gravações.

> ℹ Nota: Em Linux e macOS os nomes dos arquivos distinguem maiúsculas e minúsculas: use minúsculas (`a.wav`).

**TCI.** Com **Audio e PTT via TCI** (Áudio e PTT via TCI) (capítulo 10) as mensagens vão para o rádio SunSDR/ExpertSDR via TCI, PTT incluído, em vez de saírem pela placa de som.

O botão F mostra embaixo à direita `▶ Fn etichetta` (etiqueta) durante a transmissão. Se o arquivo faltar, o programa avisa.

### Gravador de QSOs

Em **Configurações › Rádio, manipulador e áudio… › Áudio**, **Gravador de QSOs** salva um trecho de áudio para cada QSO: de fábrica, de 10 segundos antes a 15 segundos depois do registro no log. Fica desligado até você ligá-lo. Pega o áudio da entrada escolhida na mesma seção, ou da rede nos rádios em rede.

Os arquivos WAV ficam em uma pasta ao lado do log, cerca de 0,4 MB por QSO. Acima do espaço máximo (de fábrica 2 GB por log) os mais antigos são apagados. Para ouvir de novo: botão direito no QSO do log, **▶ Ouvir este QSO de novo**. A reprodução vai para os fones do PC, nunca para o rádio, e para se você transmitir.

### Redução de ruído na recepção (RNNoise)

> **IMPORTANTE — ouve-se pelo PC, não pelo rádio.** O áudio limpo sai **só dos fones ou dos alto-falantes ligados ao PC** (a saída escolhida em **Impostazioni › Radio, keyer e audio › Audio › Uscita per l'ascolto** (Configurações › Rádio, manipulador e áudio › Áudio › Saída para a escuta)). O alto-falante e a tomada de fones **do rádio** continuam dando o áudio original, com todo o ruído: o programa não pode mudá-lo. Abaixe o volume do rádio (ou passe os fones para o PC), senão você ouve os dois áudios juntos, defasados de algumas dezenas de milissegundos. Na primeira vez que for ligada, o programa lembra isso com um aviso.

Em SSB, AM e FM o programa pode limpar o áudio de recepção com o **RNNoise**, uma pequena rede neural para tirar o ruído da voz (Xiph.Org, licença BSD). É uma função de teste, **desligada por padrão**.

O percurso é: áudio do rádio (a mesma **Ingresso (dalla radio)** (Entrada (do rádio)) dos descodificadores, ou o áudio de rede do rádio com **Audio dalla rete** (Áudio da rede)) → 48 kHz → RNNoise em pedaços de 10 ms → mistura com o original → **Uscita per l'ascolto** (Saída para a escuta) do PC.

| Caixa (Impostazioni › Radio, keyer e audio › Audio) | Padrão | O que faz |
|---|---|---|
| Riduzione del rumore in SSB (rete neurale RNNoise) (Redução de ruído em SSB (rede neural RNNoise)) | desligada | liga a escuta limpa nos fones do PC |
| Uscita per l'ascolto (cuffie del PC) (Saída para a escuta (fones do PC)) | padrão | a placa ou os fones do PC; **não** a placa de áudio ligada ao rádio (essa serve para transmitir) |
| Miscela (% di audio ripulito) (Mistura (% de áudio limpo)) | 70 | 100 = só áudio limpo; 70 = 70 % limpo e 30 % original; 0 = só original |
| Riserva audio (ms) (Reserva de áudio (ms)) | 30 | margem entre entrada e saída: mais alta = menos falhas mas mais atraso (com o áudio de rede do rádio pelo menos 60) |

**Ctrl+Shift+N** (ou um clique em `NR` na barra de baixo, ou **Visualizza › Riduzione del rumore in SSB** (Exibir › Redução de ruído em SSB)) a liga e a desliga.

**Só em fonia.** Em CW, RTTY e nos modos digitais o áudio passa **como está**: a rede toma os tons fixos por ruído e os tira (nos testes de 0 a −50 dB conforme o nível, portanto de modo imprevisível). Os fones do PC continuam tocando de qualquer forma.

> ℹ Nota: A placa de entrada fica aberta também pelos descodificadores CW e RTTY: Windows e macOS sempre o permitem; no Linux é preciso PulseAudio ou PipeWire (ou o dispositivo ALSA «default» com dsnoop), senão um dos dois não consegue abri-la e o programa avisa.

**O que esperar** (medidas com voz sintética filtrada 300–2700 Hz e chiado da mesma banda):

| Sinal/ruído | Mistura 70 % | Mistura 100 % |
|---|---|---|
| 20 dB | chiado entre as palavras −9 dB, voz inalterada | chiado −16 dB, voz inalterada, alguns artefatos |
| 10 dB | chiado −10 dB, voz −2 dB, inteligibilidade inalterada | chiado −26 dB, voz −2 dB, inteligibilidade um pouco menor |
| 5 dB | chiado −10 dB, voz −4 dB | voz −6 dB: perdem-se pedaços de palavras |
| 0 dB | nenhuma vantagem | tira também a voz (−14 dB) |

Na prática: com sinais **fortes e médios** a escuta fica muito mais descansada (o chiado entre as palavras some); com sinais **no limite** abaixe a mistura ou desligue, porque a rede pode tirar também a voz fraca. Por isso a mistura padrão é 70 %.

**Atraso e CPU.** Cerca de 60–70 ms da entrada aos fones (10 ms de placa, 20 ms da rede, a reserva, 10 ms de saída). O RNNoise usa cerca de 1–2 % de um núcleo (0,12 ms a cada 10 ms de áudio em um Xeon de 2,3 GHz) e menos de 1 MB de memória. Na barra de baixo `NR 1,2 %` mostra a CPU usada; passando o mouse por cima vê-se atraso, pico, probabilidade de voz e falhas do áudio (também no arquivo de diagnóstico em caso de erro).

**Por que o modelo de 2018.** O modelo mais recente do RNNoise (2025) tira a voz SSB quando os graves abaixo de 250–300 Hz estão cortados, como faz todo filtro SSB (−20 dB mesmo em voz limpa); o de 2018 (RNNoise 0.1.1) a deixa intacta. Detalhes em `native/rnnoise/README.md`.

### QTC (WAE)

Nos concursos WAE a **sessão QTC** é aberta com **Ctrl+Z**; enquanto está fechada, o painel dela não aparece. Cada Ctrl+Z passa ao estado seguinte: **recepção**, **transmissão**, fechada. As direções que o regulamento não permite são puladas: em CW e SSB um europeu só tem a recepção, quem está fora da Europa só a transmissão. Com o mouse há os dois botões **Ricevi QTC** (Receber QTC) e **Trasmetti QTC** (Transmitir QTC) ao lado dos campos, só nos concursos WAE; o que está ligado fica verde, outro clique fecha a sessão.

A estação da qual você recebe, ou para a qual envia, é a do campo **Nominativo** (Indicativo), embaixo à esquerda.

**A série.** `QTC 43/8` quer dizer: série número 43, com 8 QTC. O primeiro número conta as séries a partir de 1 e é dado por quem envia; não tem nada a ver com os números sequenciais dos QSO. Na transmissão é o programa que o coloca, na recepção você o escreve (ou ele é lido do texto RTTY).

**As cores.** Cada campo fica vermelho se faltar, amarelo se não conferir ou precisar ser verificado, **verde quando o dado é coerente**: hora entre 0000 e 2359, indicativo plausível, número de 1 a 4 algarismos. Verde quer dizer «escrito de forma possível», não «copiado certo»: um 5 tomado por um 6 continua verde. Na recepção, um indicativo que não está nem no MASTER.SCP nem no log fica amarelo; se estiver certo, a linha é salva do mesmo jeito.

**Receber**

| Botão | O que faz |
|---|---|
| Pronto | diz que você está pronto para receber (`QRV`) |
| Intest. AGN (Cabeçalho AGN) | pede de novo o cabeçalho, ou seja, a série e o número de QTC |
| AGN 1 … AGN 10 | pede de novo essa linha; quando ela volta, ocupa o lugar da anterior |
| AGN mancanti (AGN das que faltam) | pede de uma vez todas as linhas que faltam ou estão amarelas; com os números à esquerda você escolhe quais |
| Tutto AGN (Tudo AGN) | pede de novo a série inteira |
| Roger | confirma a linha; em CW e SSB sai sozinho com Enter no número |
| OK | em RTTY: a linha amarela está boa assim |
| Salva (Salvar) | coloca os QTC no log |

Em **CW** e **SSB** escreva a linha ditada e pressione **Enter** no número: sai o roger (em CW só o `R`) e o cursor passa para a linha seguinte. Em SSB o roger é dito de viva voz, ou por um arquivo WAV escolhido com o botão direito sobre o botão. Em **RTTY** as linhas são preenchidas sozinhas a partir do texto recebido (veja o capítulo RTTY).

**Transmitir.** Ao abrir, as linhas já estão prontas, com os QSO mais antigos ainda não passados: no máximo 10 por estação, nunca os QSO da própria estação.

| Botão | O que faz |
|---|---|
| Pronto? | pergunta se o outro está pronto (`QRV QTC?`, em RTTY `R U QRV BK`) |
| Manda intest. (Enviar cabeçalho) | envia, ou repete, o cabeçalho |
| Manda 1 … Manda 10 (Enviar 1 … 10) | envia, ou repete, essa linha; ✓ = já enviada |
| Manda tutto (Enviar tudo) | só RTTY: cabeçalho, todas as linhas e o pedido de confirmação |
| Manda scelte (Enviar escolhidas) | repete as linhas escolhidas com os números à esquerda |
| Prepara dal log (Preparar a partir do log) | recompõe a série |
| Salva (Salvar) | coloca os QTC no log |

Em CW e SSB se vai uma linha de cada vez: Enter envia a linha e passa para a seguinte, e você espera o roger. Em SSB você lê de viva voz; se tiver os arquivos WAV das letras e dos algarismos, o programa faz isso.

Em RTTY cada QTC sai **em sua própria linha**:

```
QTC 1/10 QTC 1/10
0648-DG6CHI-00
0650-DL5JS-042
QSL?? BK DE IC8TEM K
```

**Salvar.** Só com «Salva» os QTC entram no log e a pontuação sobe: 1 ponto por QTC, para os dois. Antes são verificados indicativo, série, horas, números, duplicados e limite de 10 por estação. Se houver menos linhas do que as anunciadas, o programa avisa; pressione «Salva» mais uma vez para ficar com as copiadas. No Cabrillo saem como linhas `QTC:`.

Os textos de roger, AGN, pronto e encerramento são alterados com o botão direito sobre o respectivo botão.

**QTC no log.** Cada QTC tem sua própria linha no log, em ordem cronológica e de outra cor: na coluna Modo aparece «RQTC» (recebido) ou «SQTC» (enviado), como no N1MM, em Nominativo (Indicativo) a estação com quem você o trocou, nas colunas da troca a série, a hora, o indicativo e o número, e no fim «QTC ricevuto» (QTC recebido) ou «QTC mandato» (QTC enviado). Duplo clique ou botão direito para corrigi-lo, Delete para apagá-lo; Ctrl+Shift+Z desfaz.

**Janela QTC (Alt+Q).** Abre uma janela separada para o indicativo do campo ou, se estiver vazio, para o último QSO. Para um europeu abre em **Ricezione** (Recepção): a série já tem o número de linhas possíveis (p. ex. «/10», ou «/3» se você já recebeu 7) e o cursor no número da série, que é dado por quem a envia; as linhas além do limite de 10 QTC por estação ficam desativadas. Em CW e SSB escreva as linhas ditadas (Enter no número = linha seguinte); em RTTY clique nas linhas do texto recebido ou cole-as no campo «Riga» (Linha). **Ctrl+Enter** registra a série. De fora da Europa (ou quando você escolhe «Invio» (Envio)) a janela prepara a próxima série a partir da **fila** dos QSOs ainda não passados: no máximo 10, nunca os QSOs da própria estação, dentro dos QTC que restam com ela, com o número de série seguinte ao último enviado; **Trasmetti serie** (Transmitir série) a envia (`QTC 3/10 3/10 1234 DL1ABC 567 …`), **Segna come passati** (Marcar como passados) a registra e prepara a seguinte.

**Lembrete.** Depois de um QSO com uma estação que ainda pode lhe dar QTC aparece «QTC? 3 ancora possibili con W1AW» (QTC? mais 3 possíveis com W1AW); **Shift+Alt+Q** envia «QTC?» em CW ou RTTY (em fonia pede-se de viva voz). Ao escrever um indicativo, a linha embaixo dos campos diz «QTC: 7 ricevuti, 3 ancora possibili» (QTC: 7 recebidos, mais 3 possíveis).

**Direção dos QTC.** CW e SSB: só dos não europeus para os europeus. RTTY: o regulamento DARC (§12) diz «Only QTC traffic must be performed between different continents», ou seja, entre estações de continentes diferentes; para um europeu é o mesmo que «só com o resto do mundo». Um europeu pode, portanto, trocá-los em RTTY com o mundo todo fora da Europa, mas o regulamento também permite, por exemplo, Japão–Estados Unidos: o programa segue o regulamento.

**Peso dos multiplicadores.** No WAE um país novo vale ×4 em 80 m, ×3 em 40 m e ×2 em 20, 15 e 10 m: a linha embaixo dos campos e a band map o mostram («+4 molt.»). Para os europeus W, VE, VK, ZL, ZS, JA, BY, PY e a Rússia asiática contam por área de chamada: um portátil K1ABC/6 vale a área depois da barra (W6).

## 10. Rádio, PTT, TUNE, rádios em rede, amplificadores, rotores

Tudo se configura em **Impostazioni › Radio, keyer e audio…** (Configurações › Rádio, manipulador e áudio…); com OK a conexão reinicia imediatamente. Cada caixa está descrita no capítulo 15.

### Conexão do rádio

| Conexão | Utilização |
|---|---|
| nessuna radio (nenhum rádio) | frequência e modo são mudados manualmente |
| porta COM / USB (Hamlib) (porta COM / USB) | Hamlib dentro do YA-CONTEST. Com **Porta condivisa** (Porta compartilhada) o YA-CONTEST abre a porta e o Hamlib passa por uma ponte interna: CAT, PTT, CW e FSK podem estar na mesma porta (p. ex. IC-7300) |
| Icom in rete LAN (Icom em rede LAN) | protocolo do RS-BA1, como o wfview: o YA-CONTEST faz o login UDP e o Hamlib fala CI-V a partir da ponte local |
| Kenwood TS-890 / TS-990 in rete LAN (em rede LAN) | KNS: o YA-CONTEST faz o login e o Hamlib fala CAT a partir da ponte local |
| rigctld esterno (rigctld externo) | o daemon do Hamlib, no endereço indicado (padrão 127.0.0.1:4532) |
| IP-TRX-CTRL (server remoto) (servidor remoto) | o rádio da estação através de um servidor IP-TRX-CTRL ao lado do rádio: CAT, PTT, CW e áudio cifrados pela rede (veja «Estação remota com IP-TRX-CTRL») |

A lista de rádios vem da biblioteca Hamlib carregada (ou então de `data/hamlib_rigs.csv`): Icom, Kenwood, Yaesu, Elecraft, FlexRadio, Apache no topo, depois as outras marcas. Escreva as primeiras letras para procurar. O número entre parênteses é o modelo Hamlib.

Se o rádio não responder, o programa volta a tentar sozinho. A frequência lida vai para a faixa; o modo do rádio muda o modo do programa (em um concurso só FT8/FT4, ou com o WSJT-X ativo, DATA/USB vale como FT8/FT4). O programa recorda a última frequência em cada banda e modo.

**RIT.** Ctrl+PgUp / Ctrl+PgDn: RIT ±100 Hz (até ±9900 Hz), mostrado no estado do rádio.

**Filtro dedicado para cada modo.** Quando o modo muda, pelo programa ou pelo rádio, o YA-CONTEST envia ao rádio a largura do filtro desse modo: por padrão 600 Hz em CW, 250 Hz em RTTY, 2400 Hz em SSB. **Ctrl+Shift+F** (ou um clique em «Filtro … Hz» na barra inferior) passa do estreito para o largo e vice-versa; se você mudar o filtro no rádio, a sua escolha é mantida até a próxima mudança de modo. Cada rádio tem as suas larguras: se ele escolher uma mais estreita do que a pedida, o programa tenta a seguinte. Na transmissão o filtro não é alterado; em AM e FM fica o do rádio. Funciona com Hamlib (cabo e rede), rigctld e IP-TRX-CTRL, se o rádio permitir.

**Filtro RTTY e tons.** Em FSK (rádio no modo RTTY) é o próprio rádio que centraliza o filtro no seu mark. Em AFSK o rádio está em LSB dados e o seu filtro é centrado em 1500 Hz: com mark 2125, um filtro de 250 Hz cortaria os tons, por isso o programa pede a largura que os contém (1700 Hz). Para ter mesmo 250 Hz em AFSK, use mark **1415** com shift 170: os tons caem no centro do filtro.

### Rádios em rede com áudio LAN

Para Icom e Kenwood em rede escreva o endereço IP, a porta (0 = padrão: Icom 50001, Kenwood 60000), o usuário e a senha do rádio. Com **Audio dalla rete** (Áudio pela rede) a recepção (CW, RTTY, cascata) e a transmissão AFSK, das mensagens de voz e do TUNE passam pela LAN, sem placa de som. Icom: fluxo de áudio do rádio (porta 50003). Kenwood: VoIP KNS (porta UDP 60001; no menu do rádio a fonte de modulação deve estar em LAN).

> ⚠ Atenção: O áudio em rede ainda está por testar: os formatos foram retirados do wfview e do open890. Com o Kenwood, se outro programa (ARCP-890) estiver conectado ao rádio, o rádio recusa a conexão.

**Como no IP-TRX-CTRL.** A conexão direta aos rádios em rede usa algumas soluções do IP-TRX-CTRL (de IC8TEM):
- Icom: no pedido dos fluxos vai sempre o identificador completo do rádio (16 bytes), como no IP-TRX-CTRL e no MSHV-IC8TEM: é necessário para o IC-7300MK2;
- Icom: o áudio nunca é pedido a 24 kHz (os rádios aceitam essa combinação, mas depois não enviam áudio): usa-se 16 ou 48 kHz;
- Icom: o **scope do rádio** (comando CI-V 27 00, IC-9700, IC-7610, IC-7760, IC-7300MK2, IC-705) chega pelo fluxo CI-V da rede e vira o panadapter: em **Impostazioni › Radio › Panadapter › Sorgente** (Configurações › Rádio › Panadapter › Fonte) escolha «Spettro della radio» (Espectro do rádio). As linhas do scope não chegam ao Hamlib. Se o rádio parar de enviá-las (mudanças nas configurações do scope), o programa as religa após 5 segundos;
- Kenwood TS-890S: o áudio para o rádio sai atenuado (0,09, medida do open890rc retomada pelo IP-TRX-CTRL), porque o rádio chega ao fundo de escala muito antes do PCM cheio. Verifique o ALC na primeira vez.

### Estação remota com IP-TRX-CTRL

Com o **IP-TRX-CTRL** (programa de IC8TEM) um PC ao lado do rádio faz de **servidor**: comanda o rádio (Hamlib, Icom ou Kenwood em rede, TCI) e envia o seu áudio. Com a conexão **IP-TRX-CTRL (server remoto)** (servidor remoto) o YA-CONTEST toma o lugar do cliente gráfico do IP-TRX-CTRL: fala diretamente o seu protocolo, portanto **não são necessárias portas seriais virtuais** nem programas intermediários. O logger fica no PC do operador, o rádio em casa ou no clube.

**O que passa.**
- **CAT**: frequência, modo, split (VFO B). A frequência do rádio remoto é a frequência normal do programa: band map, log, cluster e RadioInfo UDP para os band decoders seguem o rádio remoto.
- **PTT**: do programa (macros, mensagens de voz, TUNE, PTT manual); o YA-CONTEST o renova a cada 250 ms e o servidor o retira sozinho após 1 segundo sem renovação (conexão caída durante a transmissão). O método PTT do PC (DTR/RTS, VOX) aqui não conta: o PTT passa sempre pelo servidor.
- **CW**: macros e texto digitado saem como texto, com a velocidade do YA-CONTEST. O servidor o transmite com o método escolhido lá (keyer do rádio via CAT ou manipulação em DTR/RTS): o YA-CONTEST não precisa saber. Na barra inferior (dica de «Remoto…») e nas configurações se lê como o servidor trabalha, por exemplo «PTT CAT · CW via CAT».
- **Áudio nos fones**: a recepção chega comprimida (Opus, 16 kbit/s, 8 kHz) e vai para os decodificadores CW e RTTY, para a cascata e para os **fones ligados ao PC** (Impostazioni › Radio › IP-TRX-CTRL › Cuffie del PC (Configurações › Rádio › IP-TRX-CTRL › Fones do PC)). Com a redução de ruído ligada (Ctrl+Shift+N) passa pelo RNNoise em SSB, AM e FM.
- **Microfone e mensagens**: em SSB, AM e FM, durante o PTT, o microfone do PC vai para o rádio; as mensagens de voz (WAV), o AFSK e o TUNE passam pelo áudio de rede e têm prioridade sobre o microfone.
- **Panadapter** (fluxo de banda larga, opcional): o espectro do rádio, se o servidor o fornecer (no servidor: Configurações › Panadapter). Fonte do panadapter: «Spettro della radio» (Espectro do rádio).

> ℹ Importante: O áudio do rádio remoto só se ouve pelos fones ou alto-falantes **ligados ao PC**. O rádio está longe: a sua saída de fones e o seu alto-falante estão na estação.

**Comandos do rádio remoto.** No painel abaixo da faixa do rádio, enquanto o servidor estiver conectado, há:
- **ATU**: acoplador de antena do rádio, inserido ou excluído (servidor 0.6.3 ou posterior; esmaecido se o rádio não o declarar);
- **FIL**: a largura do filtro que o rádio realmente tem; clique para mudá-la;
- **Desbloquear ROE**: aparece quando o servidor parou a transmissão por ROE alta. Verifique a antena e depois desbloqueie.

Se o acoplador estiver disponível, o botão **TUNE** inicia a sintonia do rádio remoto. Com o servidor **0.6.3** a sintonia pode bloquear a transmissão por alguns minutos: atualize o servidor para a 0.6.4. Os rotores da estação remota estão na seção «Rotores» (servidor 0.6.5 ou posterior).

**Nada de QSY em transmissão.** Enquanto se transmite (PTT do programa ou rádio em transmissão segundo o servidor), frequência, modo e split não mudam: o programa avisa com uma mensagem. O servidor também recusa (opção «nenhuma mudança de frequência em transmissão» do IP-TRX-CTRL).

**Preparar o servidor (uma vez).**
1. No PC do rádio instale o IP-TRX-CTRL (versão 0.3.6 ou posterior; testada a 0.5.4) e configure-o como **servidor** com rádio e áudio.
2. Em **Impostazioni › PORTE APERTE SUL ROUTER** (Configurações › PORTAS ABERTAS NO ROTEADOR) escolha duas portas fixas, **Controllo** (Controle, TCP) e **Audio** (Áudio, TCP e UDP), e pressione **Usa queste porte** (Usar estas portas). Sem portas fixas o servidor escolhe novas a cada início e o YA-CONTEST não as conheceria.
3. Fora de casa: encaminhe as duas portas no roteador da estação para o PC do servidor (ou use uma VPN). Na rede local não é preciso nada.

**Conectar o YA-CONTEST.**
1. **Impostazioni › Radio, keyer e audio › Collegamento** (Configurações › Rádio, manipulador e áudio › Conexão): «IP-TRX-CTRL (server remoto)».
2. Aba **IP-TRX-CTRL**: endereço do servidor (IP, nome ou endereço VPN), porta de controle e porta de áudio.
3. **Abbinamento** (Pareamento), uma única vez: no servidor abra «Abbina un nuovo client» (Parear um novo cliente) e escreva no YA-CONTEST o **número de 10 dígitos** (vale 10 minutos), depois **Abbina** (Parear). Em alternativa, o **código fixo de 12 dígitos** do servidor, se estiver ativo (os clientes pareados assim normalmente começam em **só escuta**: são habilitados no servidor). Compare a impressão digital mostrada (ex. «BA7E 5C3B AB82 5F24») com a do servidor, depois **OK**.
4. Escolha os fones e o microfone do PC e o **Flusso a banda larga** (Fluxo de banda larga).

A descoberta automática do servidor nos brokers MQTT, o ciclo das portas e o UPnP do cliente gráfico do IP-TRX-CTRL não existem no YA-CONTEST: endereço e portas se escrevem à mão.

**Fluxo de banda larga: Automatico / Sempre / Mai (Automático / Sempre / Nunca).** Comandos e áudio nos fones passam sempre; o panadapter (e um áudio para o rádio um pouco melhor, Opus 24 em vez de 16 kbit/s) só se a linha aguentar.
- **Automatico** (Automático, recomendado): a cada 2 segundos o programa mede atraso (ping), jitter e perda do áudio e quanto do áudio esperado chega. Se em duas medidas seguidas a perda passar de 3 %, o jitter de 40 ms, o atraso de 400 ms ou chegar menos de 85 % do áudio, a banda larga é **suspensa**: ficam só comandos e áudio nos fones. Volta após 10 segundos de linha boa (perda abaixo de 1 %, jitter abaixo de 20 ms, atraso abaixo de 250 ms); cada nova suspensão dobra a espera (até 2 minutos), assim o panadapter não fica indo e vindo. São os mesmos limiares do IP-TRX-CTRL 0.6.0.
- **Sempre** (Sempre): o panadapter passa mesmo com linha ruim (pode tirar banda do áudio).
- **Mai** (Nunca): só comandos e áudio nos fones (linhas móveis lentas, tarifadas por consumo).

Na **barra inferior** aparece «Remoto: banda larga» ou «Remoto: solo comandi e audio» (Remoto: só comandos e áudio, destacado), com as medidas na dica; no panadapter, enquanto o espectro não chega, o motivo («banda larga sospesa, collegamento instabile», banda larga suspensa, conexão instável).

**Outros clientes.** Um servidor IP-TRX-CTRL deixa transmitir um operador por vez. Se já houver alguém, o YA-CONTEST recebe «servidor ocupado» e tenta de novo sozinho a cada 30 segundos, ou entra em **só escuta** (áudio e rádio, sem transmissão). Se o operador local transmitir no rádio, o servidor bloqueia a transmissão remota por alguns minutos e avisa.

**Segurança.**
- Todo o tráfego (comandos, áudio, espectro) é cifrado com **AES-256-GCM**; cada sessão tem chaves novas (troca ECDH P-256 autenticada com a chave do pareamento: quem roubasse a chave não poderia decifrar as sessões gravadas antes).
- A **chave do pareamento** fica nas configurações do YA-CONTEST (impostazioni.json), como as senhas dos rádios e dos serviços: não entregue esse arquivo a outros. Para retirar o acesso: no servidor «retirar o acesso» desse cliente, no YA-CONTEST «Dimentica» (Esquecer).
- Números e chaves nunca vão para os registros: em `diagnosi/remoto.log` há só estados e medidas da linha.
- O **código fixo** do servidor é cômodo, mas menos seguro que o número temporário: dê-o só a pessoas de confiança. O servidor suspende os pareamentos após muitos códigos errados.
- As portas do servidor abertas na internet aceitam só clientes pareados; com uma VPN não é preciso abri-las.
- O CW e o PTT são sempre decididos pelo servidor: tempo máximo de transmissão, proteção de ROE (transmissão bloqueada com ROE alta, desbloqueio pelo servidor), operador local com prioridade.

### SDRplay na recepção CW e diversity

Como no NBMODES-IC8TEM, um receptor SDRplay (RSP1A, RSPdx, RSPduo…) pode acompanhar o rádio na recepção de CW. É necessária a API da SDRplay, que se instala a partir do site da SDRplay: não está incluída no YA-CONTEST. Liga-se em **Impostazioni › Radio, keyer e audio… › SDRplay in ricezione CW** (Configurações › Rádio, manipulador e áudio… › SDRplay na recepção CW), com o decodificador CW ligado.

- O SDR segue sozinho a frequência do rádio. Seu centro fica 25 kHz ao lado do sinal, para que a interferência no centro não o cubra.
- **LO lock** (ligado por padrão, como o botão LO LOCK do SDRuno): o centro (LO) do SDR fica parado e só o canal se desloca; ele se recentraliza só quando a frequência sai da banda recebida. Desligado: recentraliza também quando o sinal se aproxima do centro.
- Do IQ obtém-se o canal CW, com o filtro tão largo quanto o do rádio e na mesma nota (pitch).
- **Diversity** ligada: rádio e SDR trabalham juntos. O programa mede continuamente o atraso entre os dois (placa de som contra USB) e o compensa; a cada 10 ms o decodificador ouve o receptor com o melhor sinal, e troca em menos de um quinto de segundo quando um dos dois entra em desvanecimento. Na linha do CW vê-se quem está recebendo, a relação sinal/ruído dos dois e o atraso.
- Diversity desligada: o decodificador ouve só o SDR.

> ℹ Nota: A diversity trabalha com o áudio do rádio vindo da placa de som. Com os rádios em rede (áudio LAN) pode-se usar o SDR sozinho.

**TCI e ExtIO.** As fontes I/Q do panadapter e dos skimmers são quatro: SDRplay, IC-7610 (mais abaixo), TCI e ExtIO. Elas são escolhidas em **Impostazioni › Radio, keyer e audio… › Panadapter › Sorgente I/Q** (Configurações › Rádio, manipulador e áudio… › Panadapter › Fonte I/Q).

- **TCI (SunSDR e compatíveis)**: o I/Q chega do ExpertSDR pela rede, sem outros programas. Ative o TCI no ExpertSDR, confira **Indirizzo TCI** (Endereço TCI) e depois escolha **TCI: ricevitore** (TCI: receptor; 0 = o primeiro) e **TCI: larghezza dell'I/Q** (TCI: largura do I/Q; 48, 96, 192 ou 384 kHz). O centro do espectro é o do ExpertSDR; o YA-CONTEST só o desloca se a frequência do rádio sair da banda recebida. Se a conexão cair, ele tenta de novo sozinho.
- **ExtIO (DLL do Winrad/HDSDR, só Windows)**: escreva em **ExtIO: DLL del ricevitore** (ExtIO: DLL do receptor) o caminho da DLL fornecida pelo fabricante, de 32 ou de 64 bits. A DLL não vem incluída no YA-CONTEST e roda em um programa separado: se ela travar, o log continua. **ExtIO: finestra della DLL** (ExtIO: janela da DLL) mostra os controles dela (ganho, antena, taxa de amostragem); as configurações ficam salvas para a próxima vez.

**Panadapter.** **Visualizza › Panadapter (SDRplay / IC-7610)…** (Exibir › Panadapter (SDRplay / IC-7610)…) abre uma janela separada (pode ser movida para outra tela) com o espectro (em cima) e a cascata (embaixo) de toda a banda recebida pelo SDR (192 kHz por padrão), também fora do CW: se o SDR ainda não estiver ligado, ele é ligado para o panadapter. A janela só se abre quando você escolhe: se a fonte escolhida estiver faltando, usa o espectro do rádio ou, se não houver, o áudio dele.

- a escala em cima está na frequência real, também com os transverters (do rádio ou do SDR);
- a **linha laranja** é a frequência do rádio; sob o mouse uma linha tracejada indica a frequência do ponto;
- **clique** em um sinal: o rádio vai para essa frequência (com o transverter do rádio, para a FI certa);
- **zoom**: o menu de largura (**tudo**, 100, 50, 20, 10, 5 ou **3 kHz**) estreita o espectro em torno da frequência do rádio; também com **+ / −** ou **Ctrl + roda**. Abaixo de cerca de 30 kHz, com um SDR ou com o I/Q do IC-7610, o espectro é recalculado com mais detalhe e duas estações de CW a 50 Hz aparecem separadas; com um espectro já calculado pelo rádio, só o desenho é ampliado. A vista acompanha o rádio e a largura escolhida é mantida;
- **roda do mouse**: dinâmica da escala (de 20 a 100 dB); **Shift + roda do mouse**: nível de base;
- com o **LO lock** ligado a janela fica parada enquanto o rádio se desloca dentro da banda recebida; só se desloca quando a frequência sai das bordas.

**Split a partir do panadapter.** **Botão direito** num ponto do espectro: o rádio transmite nessa frequência e continua a receber onde está (split com o VFO B, via Hamlib ou rigctld). A frequência de transmissão é a **linha vermelha tracejada** (com «TX» e a frequência embaixo e na barra em cima). Para desligar o split: **botão direito na linha vermelha** ou o botão **Split off**. Se a transmissão nos segmentos dos beacons estiver bloqueada (**Impostazioni › Radio, keyer e audio… › Transverter › Beacon** (Configurações › Rádio, manipulador e áudio… › Transverter › Beacons)), o split nesses segmentos é recusado com um aviso; em split o bloqueio dos beacons controla a frequência de transmissão, não a de recepção. Nada de split durante a transmissão.

**Spots no espectro.** Os spots do cluster aparecem por cima do espectro na sua frequência, como na band map: indicativo em cores segundo o estado (multiplicador, duplicado riscado, novo), etiquetas dispostas em várias linhas para não se sobreporem (as que não encontram espaço ficam um traço na frequência). **Clique no indicativo** = QSY, indicativo no campo e S&P, como na band map; o mouse sobre a etiqueta diz quem fez o spot e o comentário. A caixa **Spot** na barra as esconde.

**Concursos VHF: chat ON4KST e cluster.** Com o módulo **YA-CONTEST-VHF** aberto e conectado ao chat ON4KST, as mensagens que contêm uma frequência da banda do concurso («QRV 144.300», «cq 144,050 cw», «144300», também a abreviatura «.370», que vale na banda atual) chegam ao panadapter: a estação aparece no espectro com a etiqueta **violeta** e um quadro. Nos concursos VHF (bandas dos 50 MHz para cima) à direita há uma **coluna** com as mensagens ON4KST com frequência (marcadas KST) e os spots do cluster da banda, os mais recentes em cima; um clique numa linha = QSY e indicativo no campo. A caixa **Elenco** (Lista) a mostra ou esconde. Se não quiser que o texto do chat mova as estações, nas configurações do módulo VHF desligue **Reconhecer as frequências anunciadas nas mensagens**.

**Velocidade, média e cores.** Na barra do panadapter, e em **Impostazioni › Radio, keyer e audio… › Panadapter** (Configurações › Rádio, manipulador e áudio… › Panadapter):

- **righe/s** (linhas/s): velocidade da cascata (de 2 a 40 linhas por segundo);
- **media** (média): média do espectro sobre cerca de N linhas (1 = nenhuma): uma linha mais calma deixa ver melhor os sinais fracos;
- **colori** (cores) da cascata: **blu notte** (azul noite) (padrão) e **NBMODES default**, as mesmas do NBMODES-IC8TEM, depois clássica, fogo, cinzas, fósforo, arco-íris; a linha do espectro é verde como no NBMODES-IC8TEM.
- **scala fissa** (escala fixa) (não se adapta sozinha): o **nível de base** (dB) é a cor mais escura da cascata e o fundo do espectro, a **dinâmica** (dB) vai do nível de base à cor mais clara. **base − / base +** (ou **Shift + roda do mouse**) deslocam o nível de base, a **roda do mouse** muda a dinâmica; **base = rumore** (base = ruído) põe uma vez o nível de base logo abaixo do ruído atual, depois fica fixo. A caixa **Auto** (desligada por padrão) faz o nível de base seguir o ruído. Nível e dinâmica ficam guardados.

Ao abrir, a cascata se enche de cima: embaixo fica a cor mais baixa da paleta até o histórico chegar ao fundo. Com a caixa **Sempre visível**, o panadapter reabre sozinho com o programa, no mesmo lugar, e fica por cima da janela principal. **Exibir › Log em cima e espectro embaixo** organiza as duas janelas uma sobre a outra na tela inteira (é necessária uma tela com pelo menos 1000 pontos de altura).

**Skimmer CW.** Em HF e em VHF, nos concursos que têm CW e com qualquer uma das quatro fontes I/Q, enquanto o SDR recebe (panadapter aberto ou recepção CW a partir do SDR), o YA-CONTEST descodifica sozinho o CW de toda a banda recebida: encontra as portadoras estreitas acima do ruído (as mais fortes primeiro, até 24 ao mesmo tempo por padrão), descodifica cada uma com o descodificador clássico e tira delas os indicativos. **Não é preciso que chame CQ:** também são sinalizados os indicativos lidos dentro de um contato, mesmo que, com a antena virada para outro lado, você ouça só um dos dois. Assim você pode girar a antena e tentar trabalhar um deles. Quem chama tem o losango **cheio** e a palavra «CQ»; quem está em contato tem o losango **vazio** e «in QSO» (em QSO) (nem sempre se sabe qual dos dois está transmitindo: «IK1ABC 599012» é dito pelo correspondente de IK1ABC). Cada indicativo é **verificado**: se for conhecido (MASTER.SCP, arquivos de locators, log, band map, chat ON4KST), entra logo; se for desconhecido, só entra se tiver sido lido duas vezes ou se chamar CQ, e leva o «?» até ser ouvido de novo depois de mais de um minuto. As cópias erradas de uma estação já verificada na mesma frequência são descartadas. O locator transmitido logo a seguir vai ao lado (SKM JN45). Os spots do skimmer têm um **losango azul-claro** (cheio ou vazio) antes do indicativo e «SKM» com a velocidade à direita; no panadapter a etiqueta tem um quadro tracejado e na coluna lateral a sigla SKM. A frequência é a verdadeira da portadora (com os transverters). Os indicativos que terminam em **/B** são **beacons**, e também o são todas as descodificações nos segmentos dos beacons (144,400–144,500, 432,400–432,490, 1296,800–1296,994 MHz): em **âmbar**, em itálico, com a palavra «beacon»; não são nem novos nem multiplicadores, Ctrl+Cima/Baixo os pula e o clique só leva o rádio a ouvi-los, sem indicativo no campo. Se estiver desligado, **liga sozinho** quando aparecem sinais CW no espectro (**Skimmer CW automático** nas configurações); se você o desligar manualmente, ele fica desligado até a próxima inicialização. A caixa **Skimmer CW** na barra do panadapter o liga ou desliga (ao lado: canais abertos e indicativos encontrados); em **Impostazioni › Radio, keyer e audio… › Panadapter** (Configurações › Rádio, manipulador e áudio… › Panadapter) há também o número de **canais** e o **SNR mínimo** (10 dB por padrão, medido no canal de cerca de 100 Hz). A descodificação aguenta bem os sinais a partir de cerca de 6 dB acima do ruído em 500 Hz; abaixo disso, ou com QSB forte e manipulação manual irregular, pode perder caracteres ou errar: um indicativo com «?» na band map talvez esteja errado (não está no MASTER.SCP mas um parecido está).

**Vozes em SSB.** Com o panadapter aberto, nos concursos que têm SSB, o programa reconhece pelo espectro onde alguém está falando, sem escutar a voz, e coloca **SSB?** na band map nessa frequência. Se a ocupação chegar a 1500 Hz, a frequência é atribuída à SSB: a marca passa a **SSB**, com a largura ao lado, e no espectro aparece o trecho ocupado. Um clique (ou Ctrl+↑/↓) leva o rádio para lá, sem escrever nada no campo. A marca não diz quem é: aparece também na frequência de uma estação já contatada, porque pode ser outra. Desaparece 20 segundos depois da última voz e volta se alguém falar de novo. Desliga-se em **Filtros › Assinalar as vozes vistas no panadapter (SSB?)**; os segundos são alterados em **Configurações › Rede… › Band map**. São necessários sinais cerca de 6–10 dB acima do ruído e um espectro de pelo menos 12 kHz de largura; a frequência está certa dentro de cerca de 100–200 Hz. Funciona também a partir do panadapter do módulo VHF.

**Skimmer RTTY.** Com as mesmas quatro fontes, nos concursos que têm RTTY, encontra os pares de tons separados por 170 Hz e decodifica até 8 estações ao mesmo tempo a 45,45 Bd. Os indicativos vão para a band map com as mesmas regras do skimmer CW e o comentário «RTTY». A frequência do spot é a do **mark**: com um clique o rádio vai para o lugar certo tanto em FSK quanto em AFSK em LSB. Ele é ligado e desligado separadamente com a caixa **Skimmer RTTY**, na barra do panadapter ou nas configurações.

**Espectro do rádio com Kenwood e Yaesu.** Com a fonte «Spettro della radio» (Espectro do rádio) o panadapter mostra o scope do rádio também com estes modelos. O CAT continua funcionando como antes.

- **Kenwood TS-890S e TS-990S em rede**: basta a conexão LAN. É o caminho mais rápido.
- **Kenwood TS-890S e TS-990S via USB**: são necessários a porta compartilhada (ponte interna) e 115200 baud, no rádio e nas configurações. O TS-890S envia cerca de uma linha por segundo: serve para observar a banda, não para o skimmer. No rádio o espectro precisa estar ligado; no TS-890S desligue EXPAND.
- **Yaesu FT-710**: o espectro sai pelo mesmo cabo USB, mas são necessárias as bibliotecas **D2XX** e **LibFT4222** da FTDI. Baixe-as no site da FTDI (não vêm incluídas no YA-CONTEST) e escreva a pasta em **Yaesu FT-710: librerie FTDI** (Yaesu FT-710: bibliotecas FTDI). No rádio coloque **SCU-LAN10** em ON (OPERATION SETTING › GENERAL), desligue-o, ligue-o de novo e depois desconecte e reconecte o cabo USB. Chegam cerca de 11 linhas por segundo.
- **Yaesu FTDX10 e FTDX101**: pelo cabo USB o espectro não sai. É preciso um adaptador no conector ACC traseiro, como o do projeto Yaesu_ACC_Spectrum de MM5AGM. Escolha a porta dele em **Yaesu: porta dell'adattatore** (Yaesu: porta do adaptador): ela é diferente da do CAT. Chegam 25 linhas por segundo; no FTDX101 vê-se o receptor Main.
- **Yaesu FTX-1 e FT-991**, **Kenwood TS-590**: não enviam o espectro para o PC. A caixa de rede SCU-LAN10 não é suportada.

> ⚠ Atenção: essas fontes foram testadas com rádios simulados e, para Yaesu, com gravações de rádios reais, ainda não com um rádio conectado. Verifique se um sinal de frequência conhecida cai no lugar certo.

**Skimmer CW dallo scopio (beta)** (Skimmer CW a partir do scope, beta). Para os rádios que mostram o espectro mas não permitem ouvi-lo, como o IC-7300. Sem SDR, lê o CW a partir das linhas do scope: Icom com o scope por USB (IC-7300, IC-7300MK2, IC-705, IC-7610, IC-7760, IC-7850/7851, IC-9700, IC-905, IC-R8600), Icom em rede, IP-TRX-CTRL ou os rádios Kenwood e Yaesu listados acima. Escolha a fonte «Spettro della radio» (Espectro do rádio): o skimmer se liga sozinho quando o espectro tem mais de 3 kHz de largura, e se desliga com a caixa **Skimmer CW dallo scopio (beta)**. Com os Icom via USB são necessários a porta compartilhada (ponte interna), 115200 baud e, no rádio, **CI-V USB Port** em «Unlink from [REMOTE]». Com DeepCW a velocidade máxima legível é de cerca de uma palavra por minuto para cada linha por segundo (com 25 linhas, cerca de 25 palavras por minuto); com o descodificador clássico, o único no Windows 7, cerca da metade. Ao lado da caixa ficam as linhas por segundo que chegam e a velocidade máxima.

**SDR na saída IF do rádio.** Alguns rádios têm uma saída IF para um SDR: o Elecraft K3 em 8215 kHz. Escolha como fonte SDRplay ou ExtIO, marque **SDR sulla presa IF della radio** (SDR na saída IF do rádio) e escreva a frequência em **IF della radio (kHz)** (IF do rádio, kHz). O SDR fica parado na IF mesmo quando você faz QSY: é o programa que calcula as frequências verdadeiras. Um clique no espectro desloca o rádio da diferença certa, e os spots dos skimmers trazem a frequência verdadeira de transmissão das estações.

- **Verso dello spettro sulla IF** (Sentido do espectro na IF): se uma estação acima da frequência do rádio aparecer abaixo, escolha o sentido oposto;
- **Tara qui** (Calibrar aqui): o rádio desloca um pouco a IF conforme o modo e o filtro. Sintonize bem uma estação forte (em SSB e RTTY uma portadora, em batimento zero) e pressione **Tara qui** na barra do panadapter: o programa mede a diferença e a salva para aquele modo. As correções também podem ser escritas à mão nas configurações.

**IF de 12 kHz dos Icom (beta).** O IC-7300, o IC-7300MK2, o IC-705 e o IC-9700 podem enviar pelo cabo USB uma IF de 12 kHz no lugar do áudio. Com a fonte «IF 12 kHz di una Icom sul cavo USB» (IF de 12 kHz de um Icom pelo cabo USB) veem-se e decodificam-se cerca de 10 kHz em torno da frequência do rádio. Essa saída vem depois do filtro, que em CW é estreito: por isso o rádio recebe em **AM** e volta para **CW** a cada mensagem, depois de novo para AM. Assim, a mensagem parte com um pequeno atraso. O CW é ouvido nos fones do PC, não no rádio. Ao sair do CW ou fechar o panadapter, o rádio volta a ficar como estava.

**A IF liga e desliga com o modo.** Quando você passa para CW, o programa lê no rádio se a saída USB já está em IF e só a muda se for preciso. Quando você sai do CW, ele a volta para áudio (AF) e confere se o rádio fez isso. Ao voltar ao CW a IF liga sozinha. Se o programa fechou mal e o rádio ficou em AM, na próxima abertura ele o coloca de volta em CW e avisa. Com **Icom IF 12 kHz: anche in RTTY (beta)** tudo isso vale também para RTTY.

**Quem chama você em split.** Em HF, em RUN e com o split ligado, a coluna **Elenco** do panadapter mostra quem está chamando: indicativo, frequência e força. Primeiro os multiplicadores e os novos; os já trabalhados ficam em cinza, no fim. Com um clique a escuta vai para lá e o indicativo entra no campo; a transmissão fica onde está. O skimmer precisa estar ligado.

**Áudio do rádio.** Mostra só os cerca de 3 kHz do filtro. É o fallback quando falta todo o resto; ali trabalha o skimmer de áudio (capítulo 7).

**Se a fonte escolhida faltar ou parar**, o panadapter passa sozinho para o fallback. Quando a fonte volta, o programa avisa e interrompe o panadapter: pressione **Riapri con…** (Reabrir com…) na barra quando for conveniente.

> ⚠ Atenção: a saída IF e a IF de 12 kHz foram testadas somente com sinais e rádios simulados. Na primeira vez, confira se uma estação de frequência conhecida aparece no lugar certo.

Ao fechar a janela o SDR é desligado, se não for necessário para o CW.

### IC-7610: I/Q pela porta USB 3 para panadapter e skimmer

O IC-7610 tem na traseira uma tomada **USB 3** que envia o I/Q do receptor: 1,92 milhão de amostras por segundo, ou seja, cerca de **±960 kHz** em torno da frequência do rádio. O YA-CONTEST pode usá-la no lugar de um SDRplay como fonte do **panadapter** e dos **skimmers CW e RTTY**: mesmo espectro, cascata, etiquetas dos spots, clique = QSY, botão direito = split, zoom. Em HF se vê quase uma banda inteira; em VHF, com o rádio na FI de um transverter, a escala mostra as frequências verdadeiras (144 MHz, não 28 MHz) graças ao transverter do rádio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Configurações › Rádio, manipulador e áudio… › Transverter › No rádio)). Os skimmers com o IC-7610 funcionam em cerca de ±200 kHz em torno da frequência do rádio (o I/Q deles é reduzido a 480 kS/s para não pesar no PC). O canal CW em diversity continua sendo só do SDRplay.

**O que é preciso.**

- O **driver D3XX da FTDI** (a tomada USB 3 do IC-7610 é um chip FTDI FT60x, «IC-7610 SuperSpeed-FIFO Bridge», USB 0c26:0029). Quem o instala é o usuário, a partir do site da FTDI (página «D3XX drivers»): no Windows FTD3XX.dll, no Linux libftd3xx.so, no macOS libftd3xx.dylib. **Não vem incluído no YA-CONTEST** e o programa só o carrega se ele existir; sem ele, o panadapter IC-7610 avisa que falta e o resto do programa funciona como sempre. A Icom distribui o driver também no seu pacote I/Q para o HDSDR (a verificar com a versão instalada).
- Um **bom cabo USB 3** ligado **diretamente** ao PC, sem hub. Se o dispositivo sumir depois de um tempo, reconecte o cabo ou desligue e ligue de novo o rádio.
- O CAT do rádio conectado como sempre (USB 2, LAN ou COM): o centro do espectro é a frequência lida via CAT.
- Nenhum outro programa (HDSDR ou parecidos) deve manter aberta a porta I/Q ao mesmo tempo.

**Configurações** (**Impostazioni › Radio, keyer e audio… › Panadapter** (Configurações › Rádio, manipulador e áudio… › Panadapter)):

- **Sorgente I/Q** (Fonte I/Q): escolha **IC-7610 (USB 3 I/Q)**;
- **IC-7610: libreria D3XX** (IC-7610: biblioteca D3XX): vazio = procura a biblioteca nos caminhos padrão; senão o arquivo (p. ex. `C:\Program Files\FTDI\FTD3XX.dll`, `/usr/local/lib/libftd3xx.so`) ou a pasta que a contém. Ao lado aparece se a biblioteca foi encontrada;
- **IC-7610: spostamento del centro (Hz)** (IC-7610: deslocamento do centro (Hz)) e **IC-7610: spettro invertito** (IC-7610: espectro invertido): veja abaixo.

Ao abrir o panadapter, o YA-CONTEST abre a tomada USB 3, liga a saída I/Q do rádio (comando CI-V 1A 0B 01) e sempre a desliga ao fechar (1A 0B 00), inclusive ao sair do programa. Se o rádio não estiver lá ou o cabo se soltar, o panadapter avisa e tenta de novo sozinho a cada 3 segundos. Quando o rádio muda de frequência o centro do espectro acompanha e a cascata desliza para o lado em vez de recomeçar.

**A verificar no primeiro teste com o rádio.** Duas coisas não puderam ser testadas sem um IC-7610:

1. **Onde fica o centro.** O YA-CONTEST considera centro do I/Q a frequência do rádio lida via CAT (VFO MAIN). Sintonize um sinal conhecido (um beacon, uma portadora do calibrador, uma estação em CW em batimento zero) e veja se a linha laranja do rádio cai sobre o sinal. Se o sinal aparecer deslocado de uma quantidade fixa, escreva a diferença em **spostamento del centro (Hz)** (deslocamento do centro (Hz)) (positiva se o centro do I/Q estiver acima da frequência do rádio). Verifique também se o I/Q segue o receptor MAIN ou o SUB e a frequência mostrada pelo rádio (por exemplo em CW ou com o RIT); se seguir o SUB, mantenha a frequência de trabalho no MAIN.
2. **Espectro invertido.** Suba a frequência do rádio alguns kHz: os sinais no espectro devem se deslocar para a esquerda. Ou ponha o rádio alguns kHz abaixo de um sinal conhecido: ele deve aparecer à direita da linha laranja. Se for o contrário, marque **spettro invertito** (espectro invertido).

**Linux: permissões no dispositivo USB.** Sem permissões o IC-7610 aparece mas não abre (o panadapter avisa). Crie como administrador o arquivo `/etc/udev/rules.d/60-ic7610.rules` com uma linha que dá acesso ao grupo do seu usuário, não a todos (nada de `0666`):

```
SUBSYSTEM=="usb", ATTRS{idVendor}=="0c26", ATTRS{idProduct}=="0029", GROUP="plugdev", MODE="0660"
```

Depois `sudo udevadm control --reload-rules && sudo udevadm trigger`, verifique se você está no grupo (`groups`; se não estiver: `sudo usermod -aG plugdev $USER` e novo login) e reconecte o cabo. No lugar de `plugdev` você pode usar um grupo próprio ao qual só o seu usuário pertença.

> ℹ Nota: O protocolo da tomada USB 3 (comandos CI-V no pipe 0x02, respostas no 0x82, I/Q de 16 bits no 0x84) é o documentado pelo ic7610ftdi de Christoph Berg DF7CB (licença MIT). Com YA_FAKE_IC7610=1 no ambiente, o panadapter IC-7610 usa um rádio simulado, para testar a interface sem rádio.

### Transverter

Em **Impostazioni › Radio, keyer e audio… › Transverter** (Configurações › Rádio, manipulador e áudio… › Transverter):

- **Sulla radio** (No rádio): o rádio trabalha na frequência intermediária (ex. 28 MHz) e o transverter leva à banda (ex. 144 MHz com oscilador em 116 MHz). O programa mostra, registra e envia ao cluster a frequência real; quando você muda de frequência (bandmap, campo do indicativo, macros) o rádio recebe a frequência intermediária certa.
- **SDR sulla IF della radio** (SDR na FI do rádio) (ligado por padrão): o SDR conectado à frequência intermediária do transverter do rádio faz a mesma subtração, RF − oscilador: com 144,350 MHz e oscilador de 116 MHz o SDR vai para 28,350 MHz, não para 144,350.
- **Sull'SDR** (No SDR): um SDR que recebe atrás de um transverter próprio (tem prioridade sobre a caixa acima).
- **Oscillatore sopra** (Oscilador acima): para os transverters em que a frequência real é oscilador menos FI.

### Beacons

Em **Impostazioni › Radio, keyer e audio…** (Configurações › Rádio, manipulador e áudio…) a caixa **Beacon** (ligada por padrão) bloqueia a transmissão nos segmentos dos beacons: 144,400–144,500, 432,400–432,490 e 1296,800–1296,994 MHz (frequência real, também com o transverter). Pode-se ir lá ouvir para conferir a frequência; se você tentar transmitir (macros, CW, voz, TUNE) aparece um aviso e o rádio não entra em transmissão.

### PTT e atrasos

| PTT | Como |
|---|---|
| cat | comando CAT para o rádio |
| dtr / rts | linha da **Porta PTT**; vazia = a porta do CW se o CW estiver em DTR/RTS (p. ex. DTR = CW, RTS = PTT), ou então a porta do CAT |
| vox | nenhum comando do programa |

| Atraso | Padrão | O que faz |
|---|---|---|
| Ritardo PTT → CW (Atraso PTT → CW) | 50 ms | espera entre o PTT e o primeiro sinal CW (rádio e relé do amplificador) |
| Ritardo PTT → RTTY (Atraso PTT → RTTY) | 150 ms | tom do mark (AFSK) ou PTT ativado no mark (FSK) antes do primeiro caractere |
| Ritardo PTT → voce (Atraso PTT → voz) | 100 ms | na janela das macros; conta a parte que o PTT ainda não esperou |
| Coda del PTT (Cauda do PTT) | 30 ms | o PTT continua ativado depois do fim da mensagem |

### TUNE

O botão **TUNE** transmite uma portadora durante os segundos de **TUNE (secondi)** (TUNE (segundos)) (padrão 5, de 1 a 60). Pressione de novo TUNE, ou Esc, para parar.

| Modo | O que transmite |
|---|---|
| CW, SSB | o rádio passa para CW com a manipulação em baixo; com o manipulador de áudio, um tom contínuo no tom do CW, o rádio fica em SSB |
| só CW via CAT | portadora fixa em RTTY, no mark, com o PTT |
| RTTY | em AFSK só o tom do mark; em FSK o PTT ativado com a linha em repouso no mark |

No fim da sintonia o rádio volta ao modo anterior.

### Amplificadores

Seção **Amplificatore** (Amplificador) da janela do rádio:

| Modelo | Conexão |
|---|---|
| Italab (Silent Remote Control ITB) | COM, 115200 |
| ACOM série S (500S…2020S) | COM, 9600 |
| ACOM 2000A | COM, 1200 |
| SPE Expert 1.3K / 1.5K / 2K-FA / Taurus | COM 115200, ou rede |
| Elecraft KPA500 | COM, 38400 |
| Elecraft KPA1500 | COM 38400, ou rede |
| FlexRadio PowerGenius XL | rede |

O estado aparece na barra inferior: OPER/STBY/TX, banda, potência, ROE, temperatura e uma eventual avaria (com ⚠, na cor de alarme). **Clique** no estado: OPER/STBY. **Ctrl+clique**: reset dos alarmes. Com **Banda automatica** (Banda automática) o amplificador segue a banda do rádio, nunca durante a transmissão.

> ⚠ Atenção: Os protocolos dos amplificadores foram testados com simuladores construídos a partir dos documentos oficiais, não em um amplificador real. Detalhes em `docs/AMPLIFICATORI.md`, `docs/ITALAB.md`, `docs/ACOM.md`.

#### Bandas do amplificador

O amplificador trabalha só nas bandas **permitidas**: as que o modelo cobre, menos as que você exclui em **Impostazioni › Radio, keyer e audio… › Amplificatore › Bande escluse per l'ampli** (Configurações › Rádio, manipulador e áudio… › Amplificador › Bandas excluídas para o amplificador) (por exemplo os 6 m sem antena, ou os 60 m se você não quiser o amplificador ali: no Italab os 60 m passam pelo filtro dos 40 e a escolha é sua).

| Modelo | Bandas cobertas |
|---|---|
| ACOM série S, KPA500, KPA1500, SPE Expert, Italab | 160–6 m, incluindo 60 m |
| ACOM 2000A | 160–10 m, sem 60 nem 6 m |
| PowerGenius XL | 160–6 m, sem 60 m |

Quando o rádio vai para uma banda não permitida, conforme **Fuori dalle bande ammesse** (Fora das bandas permitidas):

- **STBY automatico** (STBY automático) (padrão): o amplificador vai para STBY e transmite-se sem ele; nenhum comando de banda para essa banda. Antes de cada transmissão do programa (CW, RTTY, voz, teclado CW) o programa espera o amplificador confirmar o STBY: se ele não confirmar dentro de um segundo, não transmite.
- **Blocca la trasmissione del programma** (Bloquear a transmissão do programa): nenhum PTT até você voltar a uma banda permitida.
- **Solo avviso** (Só aviso).

Com **Rimetti OPER** (Voltar a OPER) o amplificador volta sozinho para OPER ao retornar a uma banda permitida, mas só se o STBY tiver sido colocado pelo programa, sem alarmes e depois que o amplificador confirmou a banda certa. Nunca comandos de banda, STBY ou OPER durante a transmissão.

As bandas do concurso **nunca bloqueiam** o amplificador: fora do concurso também se opera para diplomas, incluindo WARC e 60 m. Com **Avvisa quando la banda non è del contest aperto** (Avisar quando a banda não é do concurso aberto) aparece só um aviso.

> ⚠ Atenção: O programa controla só as transmissões que passam por ele. PTT de pedal, VOX ou manipulador ligado ao rádio, e os amplificadores que seguem o rádio sozinhos (CAT, BCD, Flex), escapam ao controle: o programa só pode colocar o amplificador em STBY. Para um bloqueio seguro é preciso hardware (por exemplo a linha INHIBIT do KPA500 e do KPA1500).

#### ACOM 2000A: aquecimento, alta tensão e «não responde»

Ao ligar, as válvulas do 2000A aquecem por **2 minutos e meio** (manual ACOM, par. 4.1; menos se for religado até um minuto depois de desligado). Nesse tempo o amplificador fica em STBY e se transmite só com o rádio.

- Na barra inferior aparece **RISCALDAMENTO 2:13** (aquecimento) com a contagem regressiva. A contagem começa com a mensagem «ligação executada» do amplificador, ou com o pulso de ligação enviado pelo programa.
- **OPER fica bloqueado** até o amplificador confirmar a alta tensão: mensagem «HV ON», passagem para OPERATE, ou medida da alta tensão acima de 1000 V. Se a contagem chegar a zero sem confirmação, a barra mostra **RISCALDAMENTO: attesa alta tensione** (aquecimento: aguardando alta tensão) e OPER continua bloqueado. O clique em OPER mostra o motivo.
- Se o programa se conectar a um 2000A já ligado, a alta tensão chega em uns dois segundos pelas medidas (par «pl» nas medidas em série). Enquanto não chega, a barra mostra **HV non confermata** (HV não confirmada).
- Depois do desligamento (comando ou botão do controle remoto) aparece **RAFFREDDAMENTO** (resfriamento) com os minutos passados: as ventoinhas giram até o amplificador se desligar sozinho.

**Amplificatore non risponde: è acceso?** (O amplificador não responde: está ligado?) Se o amplificador (ACOM S ou 2000A) não enviar nada por 5 segundos, aparece este aviso. Se o programa souber ligá-lo (linhas DTR/RTS, por padrão as duas), o aviso tem o botão **Accendi** (Ligar): envia o pulso nas linhas DTR/RTS da porta (3 segundos para o 2000A, 1 para os S). O protocolo do 2000A não tem comando de ligação: é preciso o cabo que leva DTR/RTS à entrada de ligação. Enquanto o amplificador estiver calado, também o **clique no estado** do amplificador o liga em vez de fazer OPER/STBY. Depois de um desligamento comandado o aviso não aparece, mas o clique para ligar continua.

**Mensagens de erro do 2000A.** O amplificador envia os erros como número (Exx) e parâmetro. Nem o protocolo nem o manual oficial dizem a que texto corresponde cada número, por isso a barra mostra «Errore Exx (parametro yy): il messaggio è sul display del telecomando ACOM» (Erro Exx (parâmetro yy): a mensagem está no display do controle remoto ACOM). O texto verdadeiro está no display. Abaixo, as mensagens da tabela 8-1 do manual ACOM 2000A (julho de 2020), traduzidas, com a solução recomendada. Os avisos V1–V4 (retire a excitação, excitação alta demais, dados do usuário perdidos, aviso de bateria) já têm o seu nome.

| Mensagem no display | Em português | O que fazer |
|---|---|---|
| ADC - OVERFLOW | conversor A/D fora de escala | SP5 |
| ANTENNA CONTROL UNIT MALFUNCTION | falha da unidade de controle de antena | verifique o cabo entre a tomada INTERFACE e a unidade de antena |
| ANTENNA RELAY CLOSED IT SHOULD BE OPEN / OPEN IT SHOULD BE CLOSED | relé de antena fechado (ou aberto) quando não deveria | CTR |
| ARC FAULT | descarga (arco) | tente de novo; verifique cabo, seletor, antena e terra (contatos frouxos, isolamento) |
| AUTOMATIC PROTECTION DRIVE POWER REMOVED | proteção automática: excitação retirada | a excitação não foi retirada em 10 s após «REMOVE AND REDUCE DRIVE POWER» |
| BAND SWITCH SYSTEM MALFUNCTION | falha do comutador de banda | SP5 |
| BIAS CONTROL MALFUNCTION / BIAS TOO LOW AT POWER ON / BIAS VOLTAGE TOO LOW | falha ou tensão de polarização baixa demais | SP5; CTR |
| CAT CONNECTION FAULT | falha da conexão CAT | verifique o cabo CAT e as configurações CAT do amplificador e do rádio |
| COVER INTERLOCK OPEN | interruptor de segurança da tampa aberto | verifique a tampa; SP5 |
| DETECTED RF POWER AT WRONG TIME | RF presente no momento errado | potência induzida por um transmissor próximo? CTR; SP5 |
| DRIVE FREQUENCY OUT OF RANGE | frequência de excitação fora da faixa | verifique a frequência do rádio; SP5 |
| DRIVE POWER TOO HIGH | excitação alta demais | RPA |
| EXCESSIVE G2 CURRENT / EXCESSIVE PLATE CURRENT | corrente de grade de blindagem / anódica excessiva | RPA |
| FREQUENCY VIOLATION | frequência não permitida | é necessária a habilitação do revendedor para essa banda (licença) |
| FRONT / REAR TUBE EXHAUST TEMP TOO HIGH | ar de saída da válvula dianteira / traseira quente demais | entradas de ar (atrás) e saída (sobre as válvulas) livres; RPA |
| G1: EXCESSIVE GRID CURRENT | corrente de grade de controle excessiva | RPA |
| G2: CURRENT TOO HIGH | corrente de grade de blindagem alta demais | RPA |
| G2 CONTROL CIRCUIT MALFUNCTION | falha do circuito da grade de blindagem | SP5 |
| G2 VOLTAGE TOO HIGH / TOO LOW | tensão de grade de blindagem alta / baixa demais | SP5; RPA |
| HEATER CURRENT / VOLTAGE TOO HIGH / TOO LOW | corrente / tensão dos filamentos fora do limite | RETE |
| HEATERS ON BEFORE TIMEOUT STARTED | filamentos ligados antes do início do tempo de espera | SP5 |
| HIGH VOLTAGE TOO HIGH / TOO LOW | alta tensão alta / baixa demais | RETE |
| HV TOO LOW AT POWER ON | alta tensão baixa demais ao ligar | verifique a ligação do transformador (manual ACOM, par. 2.3); RETE |
| IG2 / IG1 / Ip = … mA SHOULD BE ZERO, Ip PRESENT: SHOULD BE ZERO | corrente de grade de blindagem / controle / anódica presente quando deveria ser zero | SP5 |
| INPUT RELAY CLOSED IT SHOULD BE OPEN | relé de entrada fechado quando deveria estar aberto | CTR; SP5 |
| LOAD / TUNE CAPACITOR SYSTEM MALFUNCTION | falha do capacitor LOAD / TUNE | SP5 |
| LOSS OF STORED DATA CHECK BATTERY PLEASE | dados memorizados perdidos: verifique a bateria | manual ACOM, par. 8.2 |
| LOW BATTERY DATA IS IN DANGER | bateria fraca, dados em risco | manual ACOM, par. 8.2 |
| LOW AIRFLOW | fluxo de ar insuficiente | entradas de ar livres; RPA |
| LOW GAIN | ganho baixo | RPA; verifique o cabo entre a saída do rádio e a entrada do amplificador |
| MICROPROCESSOR CONFLICT / QSK BREAK in FAULT PROCESSOR CONFLICT | conflito do microprocessador / falha do QSK | SP5 (para o QSK também CTR) |
| MOTOR VOLTAGE TOO HIGH / TOO LOW | tensão dos motores alta / baixa demais | RETE (baixa demais: verifique também o transformador) |
| REFLECTED POWER TOO HIGH | refletida alta demais | verifique cabo, seletor, antena e terra; ajuste a antena para a ROE mínima ou use um acoplador; tente outra antena; RF induzida por um transmissor próximo? |
| REMOVE AND REDUCE DRIVE POWER | retire e reduza a excitação | RPA |
| RF PLATE = … V / RF GRID = … W SHOULD BE ZERO | RF no anodo / na grade quando deveria ser zero | SP5; CTR |
| SCREEN VOLTAGE ON BEFORE TIMEOUT OVER | tensão de blindagem presente antes do fim da espera | SP5 |
| +5V, +/-12V, +24V/+48V TOO HIGH (TOO LOW) | alimentação interna fora do limite | RETE |

Abreviações: **SP5** = desligue o amplificador por 5 minutos e tente de novo; **RPA** = reduza a excitação do rádio e faça o AUTO TUNE; **RETE** = verifique a tensão da rede elétrica e se corresponde ao seletor de tensão; **CTR** = verifique o cabo de comando do rádio à entrada KEY-IN.


### Rotores

De um a quatro rotores, em **Configurações › Rotores de antena…**. O rotor configurado nas versões anteriores passa automaticamente a ser o rotor 1. Sem rotores a janela principal fica como era.

| Tipo | Conexão |
|---|---|
| YA-ROT neste PC | comandos UDP na porta 12000 e posição de retorno na 12001 (no YA-ROT a escuta «PstRotator» deve estar ativa) |
| YA-ROT servidor em rede | protocolo rotctld: porta 4533 para o primeiro rotor, 4534 para o segundo… |
| Estação remota (IP-TRX-CTRL) | rotor 1–4 do servidor, ou todos juntos, na mesma conexão do rádio (servidor 0.6.5 ou posterior) |
| Hamlib | modelo Hamlib do rotor e porta |
| GS-232, SPID, EasyComm, Prosistel, DCU-1 | porta serial |
| PstRotator | comandos UDP (padrão 127.0.0.1:12000) |
| Formato N1MM | UDP, porta 12040 |

**Para cada rotor**: nome, cor (ponteiro e lóbulo no mapa), **bandas atendidas** (nenhuma marcada = todas), largura do lóbulo, antena bidirecional, correção da leitura, **deslocamento** para quando giram juntos (180 = antena montada ao contrário), elevação (se o rotor tiver). A **rampa** faz o rotor partir e parar suavemente: 50% da velocidade, depois 75%, depois 100%, e o contrário antes de chegar, com os segundos de cada trecho à escolha. Funciona com o Yaesu GS-232B e com o rotctld (YA-ROT server): os outros controladores não têm um comando de velocidade.

**Painel.** Uma linha abaixo da faixa do rádio: à esquerda o rotor comandado (**Todos** = os da banda em uso), os graus para digitar à mão (com a elevação: `120/35`), **±°** (passos de 1, 2, 5 e 10 graus nos dois sentidos: cliques seguidos se somam), **→ DX**, **LP** (caminho longo), **⟲** e **⟳** (rotação livre) e **STOP**; depois uma caixa por rotor com a rosa dos ventos, a posição, o destino e, se houver mais de um, os seus próprios **→ DX** e **STOP**. É desligado na aba **Opções**. Com a **rotação livre** a antena gira nesse sentido até você pressionar STOP, ou até o fim de curso ou a borda de um setor proibido; é necessário um rotor que informe sua posição. A partir de 50 MHz, ao lado de STOP, aparece o aviso quando a estação digitada está fora do feixe, ou a direção sugerida pelo módulo VHF: **Girar** leva a antena para lá. Com **Vento forte** ligado nas opções (por padrão fica desligado) o programa lê o vento do Open-Meteo a cada quinze minutos e, acima do limite, sugere colocar a antena alinhada com o vento; não a move sozinho.

| Tecla | O que faz |
|---|---|
| Alt+L / Alt+Shift+L | gira os rotores da banda para a estação no campo do indicativo / caminho longo |
| Ctrl+Shift+B | **para todos os rotores** |

**Setores proibidos.** São escritos em graus, no sentido horário e separados por «;»: `300-20; 90-110`. O rotor não vai até eles e, se for comandado diretamente, escolhe um caminho que não os atravessa; se não houver, não se move e o programa avisa. Com YA-ROT, PstRotator, o formato N1MM e o servidor remoto só se verifica o destino, porque são eles que decidem o caminho.

**Segurança.** Se o rotor for comandado mas a posição não mudar por 10 segundos, ou se estiver girando há mais de 120 segundos, o programa o para e avisa (**Rotor travado** e **Giro mais longo**, 0 = controle desligado). É preciso um rotor que informe a sua posição.

Se o rotor não der partida de jeito nenhum, o comando pode ter se perdido: o programa o repete duas vezes, com um aviso, antes de pará-lo. O tempo total antes da parada continua o mesmo.

> ⚠ Importante: O STOP e os controles do programa não substituem os batentes do rotor.

**Rotação automática** (aba **Opções**): é escolhida separadamente para HF, para 50 e 70 MHz e a partir de 144 MHz, entre **nunca**, **só se estiver fora do feixe** e **sempre**. Em HF o padrão é **nunca**, e quem a tinha ligada a reencontra a partir de 50 MHz. Quando o locator da estação no campo do indicativo é conhecido (digitado, da call history ou do chat KST), após 1,2 segundo sem digitar o rotor gira na direção dela; não se move para diferenças abaixo de 3°. Nos concursos via Lua ele nunca gira sozinho: ali há **Lua**, no painel dos rotores. Com um clique a antena acompanha a Lua, em azimute e, se o rotor tiver, em elevação, movendo-se a cada 2° (o passo e a elevação mínima estão nas opções); se a Lua estiver baixa, espera que suba. STOP, ou qualquer outro comando ao rotor, desliga o rastreamento. O botão aparece nos concursos com EME ou MOON no nome, como o ARRL EME.

**Curso e overlap.** O curso padrão vai de 0 a 360°. Alguns rotores giram além da volta completa, até 450° (p. ex. Yaesu G-450/G-800/G-1000 com o GS-232, muitos SPID): com o **Fim do curso** acima de 360 o programa escolhe o **caminho mais curto** a partir da posição atual. Se a antena está em 400° (isto é, 40° no overlap) e você pede 30°, o rotor vai a 390° em vez de voltar 370°; de 350° para 10° passa pelo norte e para em 370°. Vale para GS-232, SPID, EasyComm e Hamlib (verifique se o modelo aceita mais de 359°). **Batente ao Sul** é para os rotores que atravessam o norte. YA-ROT, PstRotator e o servidor remoto controlam o curso sozinhos.

### SO2R: dispositivo OTRSP

O YA-CONTEST comanda os comutadores SO2R com o protocolo **OTRSP** (Open Two Radio Switching Protocol de K1XM): YCCC SO2R Box, SO2RDuino, PIEXX SO2RXlate, SO2R MINI e semelhantes. Configura-se em **Impostazioni › Radio, keyer e audio › SO2R** (Configurações › Rádio, manipulador e áudio › SO2R).

| Campo | Padrão | O que faz |
|---|---|---|
| Dispositivo | nenhum | OTRSP |
| Porta COM del dispositivo (Porta COM do dispositivo) | | porta serial (também virtual) do comutador |
| Velocità (Velocidade) | 9600 | 9600 8N1 segundo o protocolo |
| Cuffie (Fones) | só o rádio com o foco | mono (RX1/RX2), estéreo com o rádio 1 à esquerda (RX1S/RX2S), estéreo invertido (RX1R/RX2R) |
| Banda al dispositivo (Banda ao dispositivo) | desligada | a cada mudança de banda envia BAND1 e AUX1 com o código BCD Yaesu (160 m = 1, 80 = 2, 40 = 3, 30 = 4, 20 = 5, 17 = 6, 15 = 7, 12 = 8, 10 = 9, 6 m = 10), para as saídas auxiliares usadas como decodificador de banda |

O que o programa faz:

- Ao iniciar pede nome e firmware (**?NAME**, **?FW**) e os mostra na barra; alguns dispositivos não respondem, e os comandos saem de qualquer jeito. Depois envia **TX1** e a escolha dos fones para o rádio com o foco.
- **Antes de cada transmissão** do programa (CW, RTTY, voz, TUNE) leva o foco de transmissão para o rádio que transmite (TX1/TX2) e espera 20 ms pelos relés. **Nunca durante a transmissão**: o comando é recusado.
- Os fones seguem o rádio com o foco, no modo escolhido. Se o dispositivo não souber fazer o estéreo, ou o invertido, usa o que souber fazer (regra do protocolo).
- Se o dispositivo pedir para interromper a transmissão (evento **$AB**, por exemplo porque você trocou de rádio no painel dele durante o PTT), o programa a interrompe.
- PTT e CW podem passar pelas linhas RTS (PTT) e DTR (CW) da mesma porta: escolha essa porta para o PTT (rts) e para o CW (dtr) na aba **Trasmissione** (Transmissão).

**Prova manuale** (Teste manual): o botão **Prova manuale…** abre um painel com TX1, TX2, RX1, RX2, RX1S, RX2S, RX1R, RX2R, a saída AUX1 e as consultas «?» (ping), ?NAME, ?FW, ?TX e ?RX. Abaixo fica o registro do que passa pela porta. Usa o dispositivo já ligado, ou abre a porta escolhida na janela.

> ⚠ Atenção: Hoje o YA-CONTEST comanda **um rádio só**: o foco está sempre no rádio 1, e o rádio 2 só se testa pelo painel manual. Para o SO2R completo faltam o segundo rádio (CAT), a segunda linha de entrada, as teclas para trocar o foco e o estéreo (como Ctrl+Alt do DXLog) e o CQ alternado entre os dois rádios. O protocolo foi testado com um dispositivo simulado, não com um comutador real.

## 11. Cluster e spots

Em **Impostazioni › Rete…** (Configurações › Rede…), seção **Cluster / RBN / skimmer**, escolha um nó da lista: 58 nós públicos com skimmer CW/RTTY (arquivo `data/clusters.csv`), primeiro os servidores RBN, depois os nós italianos, os europeus e o resto do mundo. Ao lado do nome está o tipo de skimmer. Ou então escolha um dos seus dois **indirizzi tuoi** (endereços próprios) (host:porta). Com **Connetti all'avvio** (Conectar na inicialização) o programa se conecta com o seu indicativo; por padrão está desativado.

| Atividade | Nó recomendado |
|---|---|
| Concursos CW | um nó próximo com skimmer CW |
| Concursos RTTY | `telnet.reversebeacon.net:7000`, ou um cluster com RTTY ativado (CC Cluster `SET/SKIMMER`, DXSpider `SET/SKIMMER CW RTTY`) |
| FT8/FT4 | `telnet.reversebeacon.net:7001` |

Em concurso o fluxo RBN é de centenas de spots por minuto: é melhor um nó próximo com filtros do lado do servidor. Os comandos dos filtros estão em `docs/CLUSTER.md`.

### O bandmap

O painel **Bandmap e cluster** mostra os spots da banda atual dos últimos 30 minutos (no máximo 200) na sua frequência, em uma régua vertical como no QARTest:

- **régua à esquerda** com as frequências; **clique na régua**: o rádio vai para essa frequência (a dica sob o mouse indica para onde);
- **linha laranja**: a frequência do rádio; o bandmap a acompanha;
- **roda do mouse**: percorre a banda; **Ctrl + roda** ou os botões **+ / −** no título: zoom (a escolha é mantida);
- as etiquetas próximas não se sobrepõem: descem uma linha, com um traço que aponta para a frequência real;
- em todas as disposições automáticas o bandmap é a primeira coluna à esquerda;
- **Ctrl+A**: faz aparecer ou desaparecer o bandmap (na disposição grande a coluna se fecha e o log se alarga);
- em **Impostazioni › Rete…** (Configurações › Rede…), seção **Band map**: a **ordem** (frequências crescentes ou decrescentes de cima para baixo) e os **espaços livres**: se a caixa estiver marcada, as zonas da banda afastadas de qualquer spot pelo menos 500 Hz (CW, RTTY, digitais) ou 3,5 kHz (SSB, AM, FM) são coloridas com a cor escolhida (padrão verde transparente, #3338B000); os dois valores são alterados ali. São calculados apenas a partir dos spots recebidos: um espaço sem spots não está necessariamente livre no ar;

- cores como no N1MM: em verde quem vale pelo menos dois multiplicadores diferentes, em vermelho quem vale um, em azul-claro os novos, em cinza riscados os duplicados; em cinza apagado (não riscadas) as estações que o regulamento não deixa você contatar (ARRL DX a partir da Itália: quem não é W/VE). Continuam visíveis, contam como frequências ocupadas nos espaços livres para o CQ e Ctrl+Cima/Baixo as pula; o estado é recalculado sobre o log a cada alteração, por banda e por modo; Os multiplicadores ficam em destaque: indicativo sobre fundo verde ou vermelho sólido.
- **o comentário do spot conta**: o programa lê nele os valores da troca de que o concurso aberto precisa e os usa para dizer se o spot é um multiplicador. Reconhece as referências IOTA («IOTA EU-123», «EU123», «EU-123 Isle of X»), os locators («JN61FW»; com dois locators na forma «IO91<ES>JN70» vale o segundo, o da estação spotada), as zonas CQ («Z14», «zone 14», «CQZ 14») e ITU («ITU 28»), os códigos das listas do concurso (províncias, estados dos EUA, províncias VE, seções…) quando no comentário há um só ou aparece a palavra-chave («PROV NA», «STATE IN», «DOK P03»). As palavras comuns que parecem códigos (IN, OR, ME, NA, TO…) só valem depois da palavra-chave. O que um spot disse continua conhecido para a estação mesmo quando chega um spot depois sem comentário (p. ex. do RBN); se o comentário não diz nada, valem o log, o call history, o país (IOTA) e os locators conhecidos;
- nos concursos IOTA ao lado do indicativo aparece a referência lida; se o multiplicador já foi trabalhado no modo do spot mas falta no outro modo na mesma banda aparece **→SSB** (ou **→CW**), e na chegada do spot uma breve mensagem embaixo («Spot … IOTA EU-005 lavorata in CW su 20 m, manca in SSB»). Vale para todos os concursos cujos multiplicadores contam por modo;
- os spots de bandas fora do concurso não entram; os spots de modos fora do concurso não são mostrados (o modo é o declarado pelo spot, ou então é deduzido da frequência);
- **clique** em um spot: QSY, indicativo no campo e passagem para S&P, como no N1MM;
- **Ctrl+↑ / Ctrl+↓**: spot anterior ou seguinte na banda, saltando os duplicados e os spots escondidos pelos filtros;
- **durante a transmissão** (mensagem CW, RTTY ou de voz, teclado CW, PTT fechado, ou o rádio que diz estar em TX) o clique nos spots e na régua, Ctrl+↑/↓, o clique nas etiquetas e no espectro do panadapter e os QSY pedidos pelo módulo VHF **não movem o rádio**: aparece só o aviso «In trasmissione: QSY bloccato» (Em transmissão: QSY bloqueado). Assim um clique distraído não muda a frequência (e a banda do amplificador ou do band decoder) enquanto sai RF.

**Filtros.** O botão **Filtri** (Filtros) no título da band map abre um menu; as escolhas ficam de uma execução para outra e valem também para as etiquetas do panadapter (e do panadapter do módulo VHF) e para Ctrl+↑/↓:

- **Mostrar as estações contatadas na frequência delas**: as estações contatadas em S&P ficam na band map onde você as trabalhou, pelo tempo escolhido em **Manter as contatadas por** (padrão 1 hora). Se um spot do cluster as der em outro lugar, mudam na hora. Os QSO feitos em Run não são marcados: ali a frequência é sua;
- **Assinalar as vozes vistas no panadapter (SSB?)**: veja o panadapter;
- **Descartar os spots FT8 e FT4**: ligado por padrão, retira os spots que os skimmers FT8 de alguns clusters mandam às dezenas na mesma frequência. São reconhecidos pelo modo, pelo comentário ou pela frequência. Não vale se você estiver trabalhando em FT8 ou FT4 ou em um concurso só digital;
- **Nascondi i doppi** (Esconder os duplicados);
- **Nascondi i già collegati (banda e modo)** (Esconder os já contatados (banda e modo)): também as estações que o regulamento deixaria contatar de novo;
- **Solo moltiplicatori** (Só multiplicadores);
- **Punti minimi** (Pontos mínimos): só os spots que valeriam pelo menos esses pontos (as estações que não podem ser contatadas somem);
- as **fontes**: spots do cluster, RBN e skimmer do cluster, skimmer deste PC, chat ON4KST (só panadapter);
- **Mostra tutto** (Mostrar tudo) retira os filtros.
- **Avisar quando me spotarem**: um aviso quando o seu indicativo aparece no cluster enquanto você chama CQ, em especial se a frequência ou o indicativo estiverem errados. De fábrica vem ligado. Se o regulamento da sua categoria proibir o cluster, não o use.

Com um filtro ligado o botão fica em negrito e diz quantos spots esconde, ex. «Filtri (12)». As estações cinzentas que não podem ser contatadas continuam visíveis até um filtro as tirar. Os spots escondidos **contam mesmo assim** como frequências ocupadas nos espaços livres para o CQ: um duplicado escondido não faz aparecer um espaço livre onde no ar há alguém.

Sem cluster o painel diz «Cluster non collegato: Impostazioni › Rete.» (Cluster não conectado: Configurações › Rede.).

**Enviar um spot.** A macro `{SPOT}` (padrão CW F10) envia `DX frequenza nominativo` (DX frequência indicativo) para o indicativo do campo.

### Aberturas de banda (pelos spots)

**Exibir › Aberturas de banda (pelos spots)…** mostra, para cada banda HF e continente, quantas estações diferentes foram ouvidas a partir do seu continente nos últimos 10 minutos e a evolução das últimas 3 horas. Com pelo menos 5 estações a banda fica em destaque: está aberta. Um clique na banda leva o rádio para lá. É preciso o cluster conectado, de preferência com o RBN.

### Onde estão me ouvindo (RBN)

**Exibir › Onde estão me ouvindo (RBN)…** mostra quais skimmers ouvem o seu CQ: para cada banda e continente quantos são nos últimos 15 minutos, a intensidade mediana e a evolução das últimas 3 horas. Abaixo está a lista dos skimmers, do mais forte para o mais fraco. Serve para escolher banda e antena, ou para ver se vale a pena mudar de frequência. Os skimmers só ouvem CW e RTTY, e é necessário um nó do cluster que envie os spots RBN.

## 12. Multioperador

Várias cópias do YA-CONTEST em rede compartilham o log, com interlock de transmissão. É configurado em **Impostazioni › Rete…** (Configurações › Rede…), seção **Multi-operatore (più PC in rete)** (Multioperador (vários PC em rede)).

1. Todos os postos abrem o mesmo concurso.
2. Em um posto: **Collega più postazioni** (Conectar vários postos) ativado, **Questa postazione** (Este posto) = principale (principal).
3. Nos outros: secondaria (secundário), com o **Indirizzo della principale** (Endereço do principal) (p. ex. 192.168.1.10).
4. **Nome della postazione** (Nome do posto) diferente em cada um (p. ex. RUN1, MULT; vazio = nome do PC).
5. A mesma **Porta TCP** (padrão 12070) e a mesma **Parola segreta** (Palavra secreta) em todos.
6. **Trasmettitore** (Transmissor): 1 (run) ou 2 (mult / TX2).

Os QSO de cada posto chegam ao log dos outros; as alterações e exclusões também. Um log já preenchido começa com a primeira sincronização. O estado da conexão e as mensagens de chat recebidas aparecem na barra inferior. Junto ao log existe o arquivo `.multiop.json` com o estado do compartilhamento. Nos concursos com número sequencial, o número é **reservado na estação principal** quando você transmite a troca (em fonia, quando passa do indicativo para a troca): é ele que vai para o log, e dois operadores nunca enviam o mesmo. Se o QSO não se completar, o número fica como uma lacuna na série. Se a principal não responder, um aviso diz que está sendo usado o contador daquele PC.

### Regras de transmissão

Com **Regole di trasmissione** (Regras de transmissão) em «Automatica (dal contest e dalla categoria)» (Automática (a partir do concurso e da categoria)) as regras vêm do regulamento do concurso aberto e da categoria (capítulo 4):

| Categoria | Concurso | Regras |
|---|---|---|
| single-op | todos | Multi-Single (10 minutos): um sinal de cada vez |
| MULTI-OP, LIMITED ou UNLIMITED | todos | sem limites (multi-multi): um sinal por banda |
| MULTI-OP, TWO | CQ WW, CQ WPX | Multi-Two do concurso: dois sinais em bandas diferentes, 8 mudanças de banda por hora de relógio e por transmissor |
| MULTI-OP, TWO | outros | Multi-Two genérico (8 mudanças/hora por TX) |
| MULTI-OP, ONE | CQ WW, CQ WPX, ARRL DX | Multi-Single com estação mult em outra banda só para multiplicadores novos, regra dos 10 minutos |
| MULTI-OP, ONE | IARU HF, WAE, All Asian | um sinal de cada vez, 10 minutos por banda, nenhuma estação mult |
| MULTI-OP, ONE | WW Digi | um sinal de cada vez, no máximo 8 mudanças de banda por hora |
| MULTI-OP, ONE | outros | Multi-Single (10 minutos) |

A janela indica qual regra vale para o concurso aberto. As outras opções da lista impõem um regulamento.

Antes de cada transmissão (macro, voz, TUNE, teclado CW) o posto pede autorização; se as regras não o permitirem, a transmissão não começa e a barra inferior diz porquê. O posto TX2 só transmite se o indicativo em curso for um novo multiplicador, onde a regra o exija.

> ⚠ Atenção: As regras de ARRL DX, WAE, All Asian e WW Digi estão marcadas no código como a verificar no regulamento em vigor.

## 13. Rede: Club Log, QRZ, QLog, pontuação online, WSJT-X

Tudo em **Impostazioni › Rete…** (Configurações › Rede…); com OK as conexões reiniciam.

### Outros programas (UDP)

**Messaggi UDP come N1MM** (Mensagens UDP como o N1MM) (para 127.0.0.1:12060): RadioInfo e spots, para programas como HamContestMap, rotores, estatísticas e **band decoders de rede**. Os QSOs saem pelas vias de envio. Vários destinos se separam com um espaço, ex. `127.0.0.1:12060 192.168.1.255:12060` (o segundo é o broadcast da rede de casa).

**RadioInfo** sai **imediatamente** a cada mudança de banda, de modo, de transmissão (início e fim de TX), de split ou de frequência de TX, de Run/S&P, e quando a frequência se desloca mais que o limiar **RadioInfo subito oltre (Hz)** (RadioInfo imediato acima de (Hz); padrão 1000 Hz; os deslocamentos pequenos se somam). As mudanças rápidas, como o VFO girado depressa, são agrupadas: no máximo 5 pacotes por segundo, e sai sempre o último estado. Sem mudanças sai mesmo assim a cada 10 segundos, como no N1MM. O pacote tem os campos da documentação do N1MM: `Freq` e `TXFreq` em **dezenas de Hz** (14025,37 kHz = 1402537), `Mode` (CW, USB, LSB, RTTY…), `RadioNr`, `ActiveRadioNr` e `FocusRadioNr` (hoje 1), `IsTransmitting`, `IsRunning` (Run = True, S&P = False), `IsSplit`, `OpCall` (o operador de turno), `FunctionKeyCaption` (a última tecla F usada), `RadioName` e `IsConnected` (o rádio conectado via CAT).

**Band decoders de rede.** Os band decoders que leem o RadioInfo do N1MM, como o **StationLink 8** e o **GhostBD** da HRS (Ham Radio Server), comutam antenas e filtros a partir de `Freq` e `RadioNr`: acrescente ao destino o endereço do band decoder (ou o broadcast da rede) com a porta em que ele escuta, normalmente 12060. No StationLink a escala é «Hz per unit = 10». Com o envio imediato o band decoder comuta logo após a mudança de banda, não até 10 segundos depois.

**Vie d'invio dei QSO** (Vias de envio dos QSOs): cada QSO registrado sai por todas as vias ligadas, quantas você quiser, cada uma com seu formato, endereço e porta (vários destinos com «;»):

| Formato | Para | Notas |
|---|---|---|
| N1MM (XML) | HamConnect do HamAward (127.0.0.1:12060), N1MM e programas que o leem | também as correções e exclusões de QSOs |
| WSJT-X ADIF | logs de estação que recebem os QSOs do WSJT-X (ex. Log4OM na 2237), outras instâncias de log | como a mensagem «Logged ADIF» do WSJT-X |
| ADIF | logs que aceitam um QSO em ADIF via UDP | texto ADIF puro |

O **nominativo di stazione** (indicativo de estação) de uma via substitui o seu nessa via: serve para um Award no HamAward, que quer o indicativo da estação especial. Por padrão há duas vias: HamConnect/N1MM e o log de estação na 2237 (desligada).

> ⚠ Atenção: Não envie uma via para a mesma porta em que o YA-CONTEST recebe do WSJT-X: dois programas na mesma máquina não podem escutar a mesma porta (exceto com multicast). Os QSOs do YA-CONTEST que voltam são ignorados de qualquer forma.

**WSJT-X / JTDX / MSHV / NBMODES** (desativado por padrão, porta 2237): as decodificações aparecem no Testo ricevuto (Texto recebido), os QSO registrados pelo WSJT-X entram sozinhos no log («Registrato da …» (Registrado por …)), com o locator decodificado se a troca não o contiver; o mesmo QSO chegado duas vezes é descartado. O modo segue o WSJT-X. Se a porta já estiver sendo usada por outro programa (JTAlert, GridTracker, outro logger) use o **Indirizzo multicast** (Endereço multicast) 224.0.0.1, o mesmo no WSJT-X (Settings › Reporting › UDP Server): assim todos recebem.

### Pontuação online

A pontuação online publica a sua pontuação declarada em placares em tempo real enquanto o concurso está em andamento. **Por padrão está desligada**: o YA-CONTEST não envia nada até você ligá-la.

**Como ligar.** De duas formas, à escolha:

- para um só concurso: **Impostazioni › Dati e categoria di questo contest… › Invia il punteggio** (Configurações › Dados e categoria deste concurso… › Enviar a pontuação), ou **Impostazioni › Rete… › Questo contest** (Configurações › Rede… › Este concurso);
- para todos os concursos: **Impostazioni › Rete… › Tutti i contest** (Configurações › Rede… › Todos os concursos).

Os concursos novos começam sempre desligados, a menos que você tenha escolhido **Tutti i contest** (Todos os concursos).

**O que se envia e para quem.** A cada **n minutos** (padrão 5, de 2 a 60) sai uma mensagem XML `<dynamicresults>`, o mesmo formato do N1MM, Win-Test, DXLog e QARTest. Contém:

- indicativo, operadores (só os indicativos) e clube;
- a categoria do concurso: operador, assistência (ASSISTED ou NON-ASSISTED), bandas, potência, modo, transmissores, estação, tempo e overlay;
- zona CQ e ITU, seção ou província, prefixo DXCC e locator;
- para cada banda QSOs, pontos e multiplicadores; depois os totais e a pontuação.

O log não é enviado: nada de indicativos contatados, nada de e-mail, nada de endereço. Escolha os servidores:

| Servidor | Como se envia | Conta |
|---|---|---|
| **contestonlinescore.com** (COSB) | POST para `https://contestonlinescore.com/post/`, XML em UTF-8, autenticação HTTP Basic | Perfil gratuito em contestonlinescore.com/profile: **Nominativo COSB** (Indicativo COSB) e **Password COSB** (Senha COSB). O indicativo principal autentica também os outros indicativos do perfil. |
| **contestscope.com** (ContestScope) | Nenhum envio à parte: o ContestScope mostra as pontuações que chegam ao COSB | Marcá-lo liga o COSB. A conta ContestScope só serve para as visões pessoais (MY RACE, Cockpit). |
| **contest.run** (Live Score do R4WW) | POST para `http://contest.run`, mesmo XML | Opcional. Sem **utente** (usuário) e **password** (senha) o envio é anônimo e durante a prova o indicativo aparece parcialmente oculto. Com um usuário registrado (gratuito, deve coincidir com o indicativo do concurso) a pontuação fica protegida. O endereço documentado não é criptografado. |
| **Altri server** (Outros servidores) | Um por linha, mesmo XML (ex. `https://hamscore.com/postxml/`), com **Utente** (Usuário) e **Password** (Senha) comuns | Depende do servidor. |

Alguns concursos têm nomes diferentes de um servidor para outro, e o YA-CONTEST os adapta sozinho. Por exemplo, o Concurso das Seções ARI vira ARI-SEZIONI. O IARU R1 VHF vira VHF-REG-1 no COSB e REG1-50, REG1-145 ou REG1-432-UP no contest.run, conforme a banda da categoria.

**Erros e novas tentativas.** A barra mostra um aviso só quando o resultado muda. Os avisos estão em italiano: indicativo ou senha não aceitos, concurso fechado ou não reconhecido, categoria recusada, servidor inacessível. Sem rede, ou com o servidor momentaneamente fora do ar, o envio é tentado de novo após 1, 2, 4… minutos, nunca mais vezes que o intervalo escolhido. Os erros que não se resolvem sozinhos, como uma senha errada ou um concurso fechado, só são tentados de novo no intervalo seguinte. Conta só a última pontuação: as intermediárias não enviadas são descartadas. **Ultimo invio** (Último envio) mostra o resultado e **Invia ora** (Enviar agora) envia na hora, com as configurações já salvas.

> ℹ Nota: Em relação às versões anteriores, o envio passou para o formato documentado por contestonlinescore.com: XML puro com indicativo e senha. Antes era enviado um campo de formulário sem autenticação. Se você tinha ligado **Invia il punteggio** (Enviar a pontuação), a escolha permanece e vale para todos os concursos. Na primeira inicialização um aviso lembra de inserir o indicativo e a senha COSB. Se não tinha ligado, continua desligado.

> ⚠ Atenção: Alguns regulamentos limitam o que uma estação NON-ASSISTED pode olhar durante a prova. O ContestScope, por exemplo, oculta os detalhes de banda conforme a categoria declarada. Verifique o regulamento do concurso.

### Cópia de segurança

**Cartella di copia (anche cloud)** (Pasta de cópia (também na nuvem)): por exemplo a pasta do OneDrive ou do Dropbox. O log é copiado a cada 10 QSO e a cada 10 minutos.

### Club Log

Com **Invia i QSO a Club Log** (Enviar os QSO para o Club Log) cada QSO acabado de registrar vai para clublog.org no concurso **DXpedition**; com **Anche nei contest** (Também nos concursos) em todos os concursos. Sem rede os QSO ficam em fila e partem quando ela volta. São necessários **E-mail**, **Password** (de preferência a «Application Password» do Club Log), **Nominativo del log** (Indicativo do log) (vazio = o da estação) e a **Chiave API** (Chave API), que o Club Log fornece mediante pedido ao seu helpdesk.

**File › Invia tutto il log a Club Log** (Arquivo › Enviar todo o log para o Club Log) envia todo o log em um arquivo: para o primeiro envio ou depois de uma longa ausência de rede.

### QRZ.com

**Cerca i nominativi su QRZ** (Procurar os indicativos no QRZ): depois de uma breve pausa na escrita, por baixo do campo aparecem nome, cidade, locator, QSL manager e LoTW. Dados completos com a assinatura XML do QRZ; sem ela, só uma parte. **Invia i QSO al logbook QRZ** (Enviar os QSO para o logbook do QRZ) (DXpedition, ou também nos concursos) com a **Chiave API del logbook** (Chave API do logbook), que se copia das configurações do logbook em qrz.com.

> ℹ Nota: Nos concursos que proíbem os bancos de dados de indicativos (WRTC) o check partial usa só os indicativos já trabalhados; o N+1 e o QRZ ficam desativados.

**LoTW e QRZ no fim do concurso.** **File › Invia i QSO a LoTW e QRZ…** (Arquivo › Enviar os QSO para LoTW e QRZ…) envia para as duas plataformas os QSO do log aberto que você ainda não enviou. Vale para qualquer concurso e para o log da estação. Marque para onde enviar e pressione **Invia** (Enviar); embaixo de cada opção aparece o resultado, e no log fica marcado o que já foi enviado.

- **LoTW** passa pelo **TQSL** da ARRL, que você precisa ter instalado com o seu certificado. Escolha a **Station Location** (tem de ser do indicativo usado no log). A senha do certificado, se houver, é pedida pelo TQSL.
- **QRZ.com** precisa da **Chiave API del logbook** (Chave API do logbook), que fica nas configurações do logbook em qrz.com. Os QSO são enviados um de cada vez, cerca de dois por segundo: 1000 QSO levam uns dez minutos. **Ferma** (Parar) interrompe; da próxima vez se recomeça de onde você estava.

Os duplicados e os QSO «Non contare» (Não contar) não são enviados. Um QSO corrigido depois do envio volta para a lista dos que faltam enviar. **Invia di nuovo anche i QSO già inviati** (Enviar de novo também os QSO já enviados) recomeça do zero: o QRZ e o LoTW reconhecem os duplicados.

### QLog

[QLog](https://github.com/foldynl/QLog) é o logbook de estação de OK1MLG. Com **Invia i QSO a QLog** (Enviar os QSOs ao QLog; Impostazioni › Rete › QLog) cada QSO registrado vai também para o log do QLog, em todos os concursos (os duplicados não). **File › Invia tutto il log a QLog** (Arquivo › Enviar todo o log ao QLog) envia o log inteiro e pula os QSOs que o QLog já tem (mesmo indicativo, banda, modo e minuto): pode-se repetir sem criar duplicatas. Há dois **Metodi** (Métodos):

- **Database (qlog.db)** (Banco de dados): o YA-CONTEST escreve diretamente no arquivo do QLog. **File qlog.db** (Arquivo qlog.db) vazio = o padrão: Windows `%LOCALAPPDATA%\hamradio\QLog\qlog.db`, Linux `~/.local/share/hamradio/QLog/qlog.db` (Flatpak `~/.var/app/io.github.foldynl.QLog/data/hamradio/QLog/qlog.db`), macOS `~/Library/Application Support/hamradio/QLog/qlog.db`; **Sfoglia…** (Procurar…) para outro arquivo. Antes de escrever, o YA-CONTEST verifica a versão do esquema do log (testada até a 45) e as colunas necessárias: se não as reconhece, não escreve e avisa. Com **Copia di sicurezza** (Cópia de segurança) ligada, antes da primeira escrita de cada sessão copia o qlog.db ao lado do original (`qlog.db.yacontest-data-ora.bak`, guardam-se as últimas 5). **Prova** (Testar) abre o arquivo só para leitura e mostra o seu esquema.
- **UDP (WSJT-X Logged ADIF)**: o YA-CONTEST envia cada QSO como o WSJT-X o envia ao **Indirizzo UDP di QLog** (Endereço UDP do QLog; padrão 127.0.0.1:2237; no QLog: Configurações › WSJT-X). É o método mais seguro enquanto o QLog está aberto: o QLog registra o QSO por si, com o seu perfil de estação. Se o YA-CONTEST também recebe do WSJT-X na 2237, mude uma das duas portas.

O que passa: indicativo, data e hora, frequência, banda, modo e submodo, reportagens, troca enviada e recebida (STX/SRX e STX_STRING/SRX_STRING), locator e distância se houver, CONTEST_ID (nome Cabrillo do concurso), operador, indicativo e locator da estação, entidade DXCC, continente, zonas CQ e ITU (do cty.dat), potência, comentário. Os campos ADIF sem coluna no QLog (como a troca completa do YA-CONTEST) vão para o campo «fields» do QLog e voltam a sair nas suas exportações ADIF.

> ⚠ Atenção: Com o método Database e o QLog aberto, os QSOs ficam no arquivo imediatamente, mas a tabela do log do QLog não se atualiza sozinha: o QLog relê a tabela quando você muda o filtro ou pesquisa, quando registra um QSO no QLog ou ao reiniciar. O YA-CONTEST escreve só linhas novas e nunca toca nas do QLog: **as correções e os cancelamentos feitos no YA-CONTEST não chegam ao QLog** (com nenhum dos dois métodos); devem ser repetidos no QLog.

## 14. Exportações e envio do log

Menu **File › Esporta** (Arquivo › Exportar):

| Opção | Arquivo |
|---|---|
| Cabrillo… | `NOMINATIVO_LOCATORE_CONTEST_DATA.log` (DATA = dia do primeiro QSO), Cabrillo 3 com o cabeçalho e a categoria do concurso, a pontuação declarada e os QTC |
| ADIF… | `NOMINATIVO_LOCATORE_CONTEST_DATA.adi` |
| EDI (VHF)… | um arquivo por banda (REG1TEST), nunca bandas diferentes no mesmo arquivo: `NOMINATIVO_LOCATORE_DATA_145MHz.edi`, `…_435MHz.edi`, `…_1_3GHz.edi`…, na pasta que escolher; o modo de cada QSO em SSB/CW é deduzido dos dois relatórios (2 algarismos = fonia, 3 algarismos = CW): 1 SSB, 2 CW, 3 transmitido SSB e recebido CW, 4 transmitido CW e recebido SSB. Para um QSO misto basta corrigir o relatório recebido |
| CSV (Excel)… | `NOMINATIVO_LOCATORE_CONTEST_DATA.csv` |
| Etichette QSL (CSV per la stampa)… (Etiquetas QSL (CSV para impressão)…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_QSL.csv` |
| Riepilogo punteggio… (Resumo da pontuação…) | `NOMINATIVO_LOCATORE_CONTEST_DATA_riepilogo.txt`: QSO, pontos e multiplicadores por banda, duplicados, QTC, ODX, pontuação |

Particularidades do Cabrillo, segundo os regulamentos:

- LOCATION: estado ou seção para EUA e Canadá, «DX» para os outros; para ARI Sezioni e 40/80 o código ASC (ou NM);
- RST na troca só se o concurso o previr;
- número de série recebido com 3 algarismos («7» → «007»);
- referências IOTA na forma com hífen (EU-031) nos concursos com campo IOTA;
- coluna do transmissor para WRTC e multi-two;
- CQ WW RTTY: «DX» para as estações fora dos EUA e do Canadá; IOTA: CATEGORY-DXPEDITION.

**Importar.** **File › Importa › Log Cabrillo o ADIF…** (Arquivo › Importar › Log Cabrillo ou ADIF…) acrescenta os QSO ao concurso aberto, saltando os já presentes (mesmo indicativo, banda, modo e hora). Nos concursos WAE, do Cabrillo (inclusive o do N1MM) entram também os **QTC**, recebidos e enviados, sem repetir os que já estão lá. **File › Importa › Definizione di contest N1MM (.udc)…** (Arquivo › Importar › Definição de concurso N1MM (.udc)…) acrescenta um concurso (salvo em `contest` no perfil): verifique pontos e multiplicadores, o UDC não os descreve todos.

O envio do log ao organizador é feito pelo site dele ou por e-mail, com o arquivo Cabrillo (ou EDI) exportado.

### Preparar os logs EDI para envio

**File › Prepara i log EDI per l'invio…** (Arquivo › Preparar os logs EDI para envio…) grava na hora um arquivo EDI para cada banda trabalhada em `Documenti/YA-CONTEST/EDI/CONTEST_NOMINATIVO_LOCATORE_DATA` (com **Cambia cartella…** (Mudar pasta…) você escolhe outra), mais o relatório `NOMINATIVO_LOCATORE_DATA_CONTEST_controllo.txt`, e os verifica como fazem os robôs de correção (robô IARU/ARI, VHFcc, relatórios UBN). No alto o resumo por banda: QSO, duplicados, pontos, pontuação, ODX, seção e categoria. Embaixo os avisos, banda por banda e primeiro os erros: locators ausentes, inválidos ou de 4 caracteres; locator diferente do das bases de dados (call history, MasterVHF, CALL3, vhf.csv: aparecem os dois) ou do informado pela mesma estação em outra banda; locator igual ao seu; frequência fora da banda do arquivo; duplicados não marcados; QSO fora das datas ou mais longos que a duração do concurso; RST e números de série ausentes, não numéricos, repetidos ou com lacunas; código de modo que não confere com os RST; indicativos inválidos; cabeçalho incompleto (PCall, PWWLo, PSect, PBand, RName, e-mail em RHBBS, operadores para o multioperador, TName); pontos, totais e ODX recalculados; distâncias incomuns nas micro-ondas. Na Europa o locator não muda durante o concurso: um QSO enviado com outro locator, ou arquivos de bandas diferentes com PWWLo diferentes, são erros. Um clique em um aviso seleciona o QSO no log (clique duplo no log para corrigi-lo); depois **Ricontrolla e riscrivi** (Verificar de novo e regravar). Se a seção do regulamento não foi escolhida, a janela avisa e **Dati e categoria…** (Dados e categoria…) permite escolhê-la. **Apri cartella** (Abrir pasta) mostra os arquivos prontos para enviar ao site do concurso.

A verificação também aponta: indicativo nunca visto e quase igual a um conhecido do mesmo locator, locator diferente do habitual de uma estação, indicativos com mais de 14 caracteres, linhas com mais de 75 caracteres, letras acentuadas, itens repetidos ou fora de ordem no cabeçalho.

### Estatísticas e verificação dos logs

**Arquivo › Estatísticas e verificação dos logs…** cria páginas web para publicar: pontuação, QSOs por hora e por banda, continentes, multiplicadores, países e um mapa ampliável com países DXCC, call areas, quadrados e grupos IOTA. Nos concursos com locator há também as distâncias e os QSOs mais distantes. As páginas abrem mesmo sem Internet e podem ser copiadas como estão para qualquer hospedagem web.

**O concurso aberto**: a página do seu log.

**Uma pasta de logs**: os logs Cabrillo, EDI ou `.yalog` de várias estações, por exemplo os recebidos por quem organiza um concurso. O programa reconhece o concurso, recalcula as pontuações e procura cada QSO no log do correspondente. Os resultados são:

| Resultado | Significado |
|---|---|
| confirmado | os dois logs concordam |
| não verificável | a outra estação não enviou o log: o QSO vale |
| indicativo errado | o QSO está no log de uma estação com um indicativo quase igual: anulado |
| troca errada | a troca anotada não é a transmitida: anulado |
| não está no outro log | a outra estação enviou o log, mas o QSO não está lá: anulado |
| banda diferente | as duas estações o anotaram em bandas diferentes: anulado |
| horário diferente | os dois horários estão distantes demais: o QSO vale, com um aviso |
| não admitido | fora do horário, banda não prevista ou não permitido pelo regulamento: anulado |

A diferença de horário admitida e a penalidade são escolhidas na janela. O RST não é comparado. As linhas QTC do WAE não são cruzadas. A classificação é um cálculo do programa, não o resultado oficial do concurso.

**Comparação de 2 a 4 logs do mesmo concurso**: uma página com pontuação e QSO hora a hora, QSO e multiplicadores por banda, pausas e estações contatadas por um só. Para cada estação ela lista os multiplicadores perdidos, com o horário e o indicativo de quem os contatou. Também servem os seus próprios logs de anos diferentes. A página contém os QSO de todos os logs comparados: publique-a somente se quem os fez concordar.

Abaixo do mapa de cada estação, **Rever o concurso** mostra os contatos na ordem em que chegaram; com o cursor vai-se a um horário preciso.

Nos concursos de CW a verificação lista também os caracteres mais frequentemente mal copiados, por exemplo 5 escrito H: a cada um os seus no relatório privado, os de todos na página inicial.

O resultado vai para `Documenti/YA-CONTEST/statistiche`: a pasta `sito` é para publicar; a pasta `rapporti-privati` tem um arquivo por estação com os seus erros e **não deve ser publicada**: envia-se a cada um o seu. Nas páginas não há nomes, e-mail, endereços nem locators precisos da estação, apenas o quadrado (JN70).

Os grupos IOTA aparecem no mapa se você baixou a lista (**Configurações › Bancos de dados**): preenchidos os contatados na banda escolhida, só com o contorno os contatados em outras bandas. Nas páginas entram apenas os grupos contatados, não a lista.

O mesmo sem janelas, pela linha de comando:

```
YA-CONTEST --statistiche CARTELLA --uscita CARTELLA --contest ID --inizio "2027-01-09 12:00" --tolleranza 10 --penalita 1
YA-CONTEST --confronta LOG1 LOG2 LOG3 --uscita CARTELLA
```

O primeiro comando precisa apenas de `--statistiche`, o segundo de dois logs; o resto pode ser omitido.

## 15. Configurações, uma janela de cada vez

### Stazione (Estação)

| Caixa | O que faz |
|---|---|
| Nominativo (Indicativo) | o seu indicativo |
| Locatore (6 caratteri) (Locator (6 caracteres)) | para distâncias, azimutes e concursos VHF |
| Zona CQ, Zona ITU | deduzidas do indicativo (cty.dat) a cada alteração; altere-as só se operar a partir de outra zona |
| Sezione / stato (ARRL, RAC…) (Seção / estado) | estado ou seção para EUA e Canadá; todos os outros «DX», que se preenche sozinho |
| Provincia (Província) | sigla da província (p. ex. NA): ARI DX, 40/80, concursos italianos |
| Codice ASC Sezione ARI (Código ASC da Seção ARI) | p. ex. C08: vai para o campo LOCATION para ARI Sezioni e 40/80; vazio = não sócio (NM) |
| Club e numero socio (Clube e número de sócio) | para os concursos de clube (p. ex. INORC 123, MF 456); vazio = número de série |
| Riferimento IOTA (Referência IOTA) | só se transmitir a partir de uma ilha (p. ex. EU-031) |
| Potenza (W) (Potência (W)) | |
| Antenna (Antena) | |

Com OK o concurso é reaberto e os pontos são recalculados.

### Radio, keyer e audio (Rádio, manipulador e áudio)

**Radio (CAT con Hamlib)** (Rádio (CAT com Hamlib))

| Caixa | Padrão | O que faz |
|---|---|---|
| Collegamento (Conexão) | nessuna radio (nenhum rádio) | capítulo 10 |
| Radio (Rádio) | | modelo da lista do Hamlib |
| Porta COM del CAT (Porta COM do CAT) | | só para porta COM/USB |
| Indirizzo IP della radio (Endereço IP do rádio) | | só para a rede LAN |
| Porta di rete (Porta de rede) | 0 | 0 = padrão (Icom 50001, Kenwood 60000) |
| Utente della radio (Usuário do rádio) | | Icom: usuário do menu Rede do rádio; Kenwood: administrador ou usuário KNS |
| Password della radio (Senha do rádio) | | |
| Audio dalla rete (Áudio pela rede) | desativada | recepção e transmissão de áudio pela LAN |
| Account Kenwood (Conta Kenwood) | amministratore (administrador) | desmarcada = usuário registrado KNS (o TS-990S tem uma só conta) |
| Velocità (Velocidade) | 19200 | baud da porta CAT |
| Porta condivisa (ponte interno) (Porta compartilhada (ponte interna)) | ativada | necessária quando CAT, PTT e manipulação estão na mesma porta |
| Indirizzo rigctld (Endereço rigctld) | 127.0.0.1:4532 | |
| Cartella di Hamlib (Pasta do Hamlib) | vazia | vazia = libhamlib na pasta do programa e nos caminhos padrão |

**Trasmissione** (Transmissão)

| Caixa | Padrão | O que faz |
|---|---|---|
| PTT | cat | cat, dtr, rts, vox |
| Ritardo PTT → CW (ms) (Atraso PTT → CW (ms)) | 50 | 0–1000 |
| Ritardo PTT → RTTY (ms) (Atraso PTT → RTTY (ms)) | 150 | 0–2000 |
| Coda del PTT (ms) (Cauda do PTT (ms)) | 30 | 0–2000 |
| Porta PTT (DTR/RTS) (Porta PTT (DTR/RTS)) | vazia | capítulo 10 |
| Manipolazione CW (Manipulação CW) | none | none, winkeyer, dtr, rts, audio, cat |
| Porta CW / Winkeyer | vazia | vazia = porta do PTT se o PTT estiver em DTR/RTS de outra porta (interface de duas linhas: DTR = CW, RTS = PTT), caso contrário porta do CAT |
| Velocità CW (WPM) (Velocidade CW (WPM)) | 28 | 10–60; depois é alterada com PgUp/PgDn |
| Peso del CW (Peso do CW) | 50 | 25–75 |
| Audio e PTT via TCI (Áudio e PTT via TCI) | desativada | SunSDR / ExpertSDR: mensagens de voz, AFSK e TUNE em RTTY via TCI, PTT incluído |
| Indirizzo TCI (host:porta) (Endereço TCI (host:porta)) | 127.0.0.1:40001 | |
| TUNE (secondi) (TUNE (segundos)) | 5 | 1–60 |
| Numeri tagliati in CW (Números abreviados em CW) | solo 5NN (só 5NN) | «solo 5NN», «5NN, 0 → T», «5NN, 0 → T, 9 → N» no número de série enviado (p. ex. 001 → TT1) |
| Trasmissione RTTY (Transmissão RTTY) | afsk | afsk, fsk-dtr, fsk-rts, fsk-uart |
| Porta FSK | vazia | capítulo 8 |
| Tono mark (Hz) (Tom mark (Hz)) | 2125 | 300–3000 |
| Shift (Hz) | 170 | 50–1000 |

**Filtri della radio** (Filtros do rádio)

| Caixa | Padrão | O que faz |
|---|---|---|
| Filtro per ogni modo (Filtro para cada modo) | ativado | a cada mudança de modo o rádio assume o filtro desse modo |
| CW, stretto / largo (Hz) (CW, estreito / largo (Hz)) | 600 / 1200 | 50–3000 |
| RTTY, stretto / largo (Hz) (RTTY, estreito / largo (Hz)) | 250 / 500 | 200–3000, em torno dos tons |
| SSB, stretto / largo (Hz) (SSB, estreito / largo (Hz)) | 2400 / 3000 | 1000–4000 |
| FT8, FT4, PSK (Hz) | 3000 | 500–4000 |

**Ricezione CW** (Recepção CW)

| Caixa | Padrão | O que faz |
|---|---|---|
| Decodificatore CW (Decodificador CW) | ativado | texto CW a partir da entrada de áudio |
| DeepCW | ativado onde existe | em cinza se faltarem o modelo ou o ONNX Runtime (pacote Windows 7) |
| Numeri abbreviati (Números abreviados) | ativado | no número de série recebido N = 9, T = 0, A = 1 |
| Filtro CW della radio (Hz) (Filtro CW do rádio (Hz)) | 500 | largura usada quando o rádio não informa a sua: o decodificador procura aí e a cascata a mostra |
| Pitch CW (Hz) (Tom CW (Hz)) | 600 | tom do CW em recepção definido no rádio |
| Nominativo dal decodificatore (Indicativo do descodificador) | ligado | em S&P o indicativo reconhecido vai sozinho para o campo vazio; em RUN é só proposto |
| Decodifica guidata da MASTER.SCP e call history (Descodificação guiada pelo MASTER.SCP e pela call history) | ligado | indicativos do descodificador e dos skimmers (CW e RTTY) comparados com MASTER.SCP, call history, log e band map; incertos com «?», texto recebido nunca reescrito |
| Skimmer audio (banda passante del ricevitore) (Skimmer de áudio, banda passante do receptor) | ligado | descodifica ao mesmo tempo todos os CW dentro do filtro do rádio e os põe na band map (SKM) |
| Canali dello skimmer audio (Canais do skimmer de áudio) | 8 | sinais descodificados ao mesmo tempo (1–16) |
| SNR minimo dello skimmer audio (dB) (SNR mínimo do skimmer de áudio, dB) | 10 | 4–30; mais baixo = mais sinais fracos, mas mais erros |

**Audio** (Áudio): **Ingresso (dalla radio)** (Entrada (do rádio)) e **Uscita (verso la radio)** (Saída (para o rádio)), por padrão as placas padrão. Depois a **riduzione del rumore in SSB** (redução de ruído em SSB; RNNoise, desligada por padrão), a **Uscita per l'ascolto** (Saída para a escuta: os fones ou os alto-falantes **do PC**; o áudio limpo só se ouve ali, não pelo rádio), a **Miscela** (Mistura, 70 %) e a **Riserva audio** (Reserva de áudio, 30 ms): capítulo 9.

**Schermo** (Tela): **Disegno software** (Desenho por software) para janela preta, cintilação ou bloqueios com drivers de vídeo antigos; vale a partir da próxima inicialização.

**Amplificatore** (Amplificador): Modello (Modelo), Porta COM dell'ampli (Porta COM do amplificador), Velocità (Velocidade) (0 = padrão do modelo), Indirizzo IP (Endereço IP) (amplificador em rede; vazio = porta COM), Porta di rete (Porta de rede) (0 = padrão), Banda automatica (Banda automática) (ativada por padrão).

**SO2R (dispositivo OTRSP)**: Dispositivo (padrão nenhum), Porta COM del dispositivo (Porta COM do dispositivo), Velocità (Velocidade; 9600), Cuffie (Fones; padrão só o rádio com o foco), Banda al dispositivo (Banda ao dispositivo; desligada) e o botão **Prova manuale…** (Teste manual…). Detalhes no capítulo 10, «SO2R: dispositivo OTRSP».

**Rotores de antena**: janela à parte (**Configurações › Rotores de antena…**), com a aba Opções e quatro abas Rotor (capítulo 10).

### Rete (Rede)

| Seção | Caixas |
|---|---|
| Cluster / RBN / skimmer | Cluster (lista ou endereço próprio), Indirizzo tuo n. 1 e n. 2 (Endereço próprio n.º 1 e n.º 2), Connetti all'avvio (Conectar na inicialização) |
| Altri programmi (Outros programas) | Messaggi UDP come N1MM (Mensagens UDP como o N1MM), Destinazione (Destino) e RadioInfo subito oltre (Hz) (RadioInfo imediato acima de (Hz)); WSJT-X / JTDX / MSHV / NBMODES, Porta UDP, Indirizzo multicast (Endereço multicast) |
| Punteggio online (Pontuação online) | Questo contest (Este concurso), Tutti i contest (Todos os concursos), Ogni (minuti) (A cada (minutos)), contestonlinescore.com com Nominativo e Password COSB (Indicativo e Senha COSB), contestscope.com, contest.run com Utente e Password (Usuário e Senha), Altri server (Outros servidores) com Utente e Password, Ultimo invio (Último envio) e Invia ora (Enviar agora) |
| Backup (Cópia de segurança) | Cartella di copia (Pasta de cópia) |
| Club Log | Invia i QSO (Enviar os QSO), Anche nei contest (Também nos concursos), E-mail, Password, Nominativo del log (Indicativo do log), Chiave API (Chave API) |
| QRZ.com | Cerca i nominativi (Procurar os indicativos), Utente (Usuário), Password, Invia i QSO al logbook (Enviar os QSO para o logbook), Anche nei contest (Também nos concursos), Chiave API del logbook (Chave API do logbook) |
| QLog | Invia i QSO a QLog (Enviar os QSOs ao QLog), Metodo (Método: Database ou UDP), File qlog.db (Arquivo qlog.db) e Sfoglia (Procurar), Copia di sicurezza (Cópia de segurança), Schemi più recenti (Esquemas mais recentes), Indirizzo UDP di QLog (Endereço UDP do QLog), Prova (Testar) |
| Multi-operatore (Multioperador) | Collega più postazioni (Conectar vários postos), Questa postazione (Este posto), Nome, Indirizzo della principale (Endereço do principal), Porta TCP, Parola segreta (Palavra secreta), Regole di trasmissione (Regras de transmissão), Trasmettitore (Transmissor) |

O significado está nos capítulos 11, 12 e 13.

### Macro e messaggi vocali (Macros e mensagens de voz)

Seções **Macro CW** (Macros CW) e **Macro RTTY** (Macros RTTY) (12 linhas cada; na seção RTTY também **A capo automatico** (Quebra de linha automática)) e **Fonia (SSB)**: capítulos 6 e 9. A janela também se abre com o botão direito sobre um botão F.

### Os menus em resumo

| Menu | Opções |
|---|---|
| File (Arquivo) | Novo concurso, Abrir log, Abrir pasta dos logs; **Esporta** (Exportar: Cabrillo, ADIF, EDI, CSV, etiquetas QSL, resumo da pontuação); **Importa** (Importar: log Cabrillo ou ADIF, definição N1MM, macros N1MM); Enviar todo o log para o Club Log; Enviar todo o log para o QLog; Preparar os logs EDI para o envio; Verificação do regulamento; Sair (Alt+E); Estatísticas e verificação dos logs |
| Modifica (Editar) | Desfazer a última alteração no log (Ctrl+Shift+Z); Editar o QSO selecionado ou o último (Ctrl+Shift+S); Apagar o QSO selecionado (Del); Não contar / contar de novo o QSO selecionado (X-QSO); Nota para o QSO em curso (Alt+N) |
| Visualizza (Exibir) | Multiplicadores por banda e por modo (Ctrl+M); Horas de atividade e pausas (Ctrl+O); Andamento do rate (Ctrl+R); Pontuação (Alt+S); Mostrar/ocultar band map (Ctrl+A); Panadapter (SDRplay / IC-7610); Filtro do rádio estreito / largo (Ctrl+Shift+F); Mapa nos concursos VHF sim/não; Linhas do log (todas, últimas 5, 10, 15, 20); Disposição dos painéis; Fontes e tamanho; **Tema** (os seis temas do NBMODES mais Arancione, Verde e Rosso); Aberturas de banda (pelos spots); Onde estão me ouvindo (RBN) |
| Impostazioni (Configurações) | Estação; Dados e categoria deste concurso; Rádio, manipulador e áudio; Rede; Macros e mensagens de voz (com o botão para a pasta `voce`); **Banche dati** (Bancos de dados: baixar cty.dat e MASTER.SCP, abrir a pasta `dati`, lista IOTA: página de downloads e pasta, recarregar os bancos de dados) |
| Aiuto (Ajuda) | Manual de uso (Shift+F1; busca no texto Ctrl+F, próxima ocorrência F3), Manual em PDF, Teclas de atalho (Alt+H); Regulamentos alterados, Verificar agora os regulamentos; Atualizações do programa (Verificar agora, Instalar agora, verificação automática, instalação ao fechar, versões de teste); arquivo de diagnóstico; Sobre e créditos; Registro detalhado |

## 16. Atalhos de teclado

| Tecla | O que faz |
|---|---|
| Enter | ESM ou registro estilo CT (capítulo 5); depois de um clique no log volta ao campo do indicativo |
| Ctrl+Enter | registra mesmo que um campo não passe a verificação |
| Espaço, Tab | campo seguinte (salta o RST já preenchido) |
| Shift+Tab | campo anterior |
| Insert | indicativo dele + troca (em fonia F5 + F2) |
| + | estilo CT: F3 (TU) e registra |
| F1–F12 | macros CW/RTTY ou mensagens de voz |
| Esc | para a transmissão (também TUNE e a fila das mensagens de voz), esteja onde estiver o foco |
| Ctrl+F1 / Ctrl+F2 | modo seguinte / anterior entre os do concurso (como no QARTest) |
| Alt+F1 / Alt+F2 | banda seguinte / anterior entre as do concurso |
| Alt+F9 / Alt+F10 | velocidade CW −2 / +2 WPM |
| Ctrl+T | tune (só em CW) |
| Ctrl+Home / Ctrl+End | primeiro / último QSO do log |
| Alt+E | sai do programa |
| Ctrl+A | faz aparecer ou desaparecer o bandmap / cluster |
| Ctrl+O | horas de atividade e pausas (capítulo 5) |
| Ctrl+B / Ctrl+Shift+B | gira os rotores da banda para a estação / para todos os rotores |
| Ctrl+Shift+F | filtro do rádio estreito / largo em CW, RTTY e SSB (capítulo 10) |
| Ctrl+Shift+N | redução de ruído em SSB (RNNoise) ligada / desligada; só se ouve nos fones ligados ao PC (capítulo 9) |
| Alt+F3 | spot ao cluster do indicativo no campo (ou do último QSO) |
| Ctrl+Alt+F3 (AltGr+F3) | self-spot: o próprio indicativo na frequência atual (verificar se o regulamento permite) |
| Alt+T | comando ao cluster |
| Alt+N | nota para o QSO em andamento (fica no log) |
| Ctrl+Shift+S | edita o QSO selecionado ou o último (número de série enviado) |
| Alt+R / Alt+S / Alt+Z / Alt+M | traz à vista o painel Punti (Pontos) (rate, resumo, zonas, multiplicadores) |
| Ctrl+R | janela «Andamento del rate» (Andamento do rate: QSOs por hora, melhores 60/10 minutos, projeção, meta) |
| Ctrl+M | janela dos multiplicadores por banda e por modo |
| Alt+W | limpa a linha de entrada |
| Alt+U | RUN / S&P |
| Ctrl+Shift+Z | desfaz a última alteração no log |
| Ctrl+Z | sessão QTC (concursos WAE): recepção, depois transmissão, depois fechada |
| Alt+Q | janela QTC do WAE: recepção, ou envio da série de fora da Europa |
| Shift+Alt+Q | pede «QTC?» em CW ou RTTY |
| Ctrl+K, Alt+K | em CW o teclado CW; em RTTY a caixa de texto livre |
| Ctrl+↑ / Ctrl+↓ | spot anterior / seguinte não duplicado e não escondido pelos filtros (passa para S&P; não durante a transmissão) |
| PgUp / PgDn | velocidade CW ±2 WPM |
| Ctrl+PgUp / Ctrl+PgDn | RIT ±100 Hz |
| Alt+L | rotor para a estação |
| Alt+Shift+L | rotor, caminho longo |
| Delete (no log) | apaga o QSO selecionado |
| Alt+H | janela dos atalhos de teclado (também **Aiuto › Tasti rapidi** (Ajuda › Atalhos de teclado)) |

**Comandi nel campo nominativo** (Comandos no campo do indicativo) (como no QARTest: são digitados e confirmados com Enter):

| Comando | Efeito |
|---|---|
| CW, SSB, RTTY, FT8, FT4, PSK | muda o modo |
| BM | faz aparecer ou desaparecer o bandmap (= Ctrl+A) |
| RPT / NORPT | CQ automático ligado / desligado: com RPT ligado, em RUN, F1 (ou Enter com o campo vazio) inicia o CQ, que se repete sozinho após uma pausa de 3 s a partir do fim da mensagem; ele para assim que você digita um indicativo, com Esc, com outra macro, passando para S&P ou com NORPT |
| RPTn | como RPT com uma pausa de n segundos (ex. RPT5), que fica como configuração |
| CWABBREV ou CWA | números abreviados no número de série CW, cada comando passa ao passo seguinte: nenhum → 0 = T → 0 = T e 9 = N |
| NOCWABBREV ou NOCWA | número de série CW com algarismos (599 continua 5NN) |
| LEADINGZERO ou LZ / NOLEADINGZERO ou NOLZ | número de série CW com ou sem zeros à esquerda (001 / 1) |
| IMPORTCAB | importa um log Cabrillo ou ADIF |
| RUN / MULT | multioperador: este PC é RUN (TX1) ou MULT (TX2) |
| OPON | muda o operador atual (vai para os QSOs) |
| CLEARLOG | apaga todos os QSOs do log, depois de digitar CANCELLA para confirmar |
| SAVELOGX | cópia do log na raiz da unidade X (só Windows), ex. SAVELOGE |
| um número | QSY: frequência em kHz (ou só os kHz dentro da banda atual) |

| Mouse | Onde | O que faz |
|---|---|---|
| clique / botão direito | botão do modo | modo seguinte (em HF também RTTY) / todos os modos |
| botão direito | botão F | abre a macro dessa tecla |
| clique | banda na faixa | QSY para essa banda |
| clique / Ctrl+clique | estado do amplificador | OPER/STBY / reset dos alarmes |
| duplo clique | linha do log | edita o QSO |
| clique | indicativo no Check partial | para o campo do indicativo |
| clique | spot | QSY, indicativo, S&P |
| clique / Shift+clique / botão direito | Testo ricevuto (Texto recebido) | indicativo / troca / letras ↔ algarismos |
| botão direito | Texto recebido em CW, ou longe das palavras em RTTY | menu «Apagar o texto» |
| botão direito | bandmap | remove o spot sob o mouse, os da banda ou todos |
| clique em − e +, roda | velocidade CW ao lado de TUNE | ±1 WPM |
| clique, roda | cascatas | capítulos 7 e 8 |

## 17. Regulamentos: verificação mensal e concursos incluídos

### Concursos incluídos

As definições são 303 arquivos JSON em `data/contests/`; a lista completa, com código Cabrillo, modos e estado das regras, está em `docs/CONTEST.md`. Cada definição vem do regulamento oficial; as marcadas «da verificare» (a verificar) (cerca de cinquenta) devem ser comparadas com o regulamento antes da prova. As listas dos valores admitidos (províncias, estados, seções, condados…) estão em `data/lists/`; na mesma pasta podem ser acrescentados os arquivos `.sec` do N1MM e `.mlt` do QARTest.

### Verificação mensal

Uma vez por mês, dois minutos depois da inicialização e sem incomodar, o programa baixa as páginas oficiais dos regulamentos (301 concursos têm o endereço) e as compara com a vez anterior. A primeira verificação só registra a situação de partida.

- **Aiuto › Controlla adesso i regolamenti** (Ajuda › Verificar agora os regulamentos): verificação imediata (alguns minutos).
- **Aiuto › Regolamenti cambiati…** (Ajuda › Regulamentos alterados…): data da última verificação e os concursos cuja página mudou; um clique em uma linha abre a página oficial. Volte a verificar o regulamento e, se necessário, pontos e multiplicadores.

Se houver regulamentos alterados, uma mensagem na barra inferior avisa.

## 18. Problemas e arquivos de diagnóstico

### Erros

Os erros são escritos em `errori.log` na pasta `diagnosi` do perfil (**Aiuto › Apri cartella della diagnosi** (Ajuda › Abrir pasta de diagnóstico)). Acima de 2 MB o arquivo passa a `errori.log.1` e um novo é aberto.

**Aiuto › Crea file di diagnosi (da mandare a chi sviluppa)…** (Ajuda › Criar arquivo de diagnóstico (para enviar aos desenvolvedores)…) salva um zip onde escolher, com:

- `sistema.txt`: versão, sistema, processadores, AVX2, áudio, DeepRTTY, DeepCW, concurso, QSO, bancos de dados, rádio;
- `errori.log` (e `errori.log.1`), `dettaglio.log`, `dettaglio-vhf.log`;
- `impostazioni-senza-password.json`: as configurações sem senhas, chaves, e-mails, usuários e endereços.

Nada é enviado sozinho: o zip é enviado por você, se quiser.

### Registro detalhado

**Aiuto › Registro dettagliato › Acceso** (Ajuda › Registro detalhado › Ligado) escreve em `dettaglio.log` (pasta `diagnosi`) o que o programa faz, com tempos e erros. Vem desativado: ative-o, repita o problema e crie o arquivo de diagnóstico. No mesmo menu você escolhe os assuntos (rádio, áudio, rede, panadapter, contest) e apaga o registro.

O tópico **Todos os spots e a band map** grava cada linha do cluster, os spots descartados com o motivo, as estações movidas, as marcas SSB? e os cliques. São muitas linhas: se não forem necessárias, desligue-o.

Os horários estão em UTC e as linhas iguais e próximas são contadas. Ficam no máximo 4 arquivos de 5 MB. Senhas, chaves e e-mails são removidos e o locator é encurtado para 6 caracteres; ficam os indicativos e as mensagens transmitidas.

Se o programa não abrir, inicie-o com `--verboso`: ele registra tudo desde o primeiro instante, só naquela vez. O módulo VHF escreve em `dettaglio-vhf.log`.

### Problemas frequentes

| Problema | O que fazer |
|---|---|
| «Hamlib non trovata» (Hamlib não encontrado) | Windows: o Hamlib está no pacote; Linux: instale `libhamlib4`; macOS: Hamlib do Homebrew; ou então indique a **Cartella di Hamlib** (Pasta do Hamlib) |
| «La porta del CAT è aperta da Hamlib» (A porta do CAT está aberta pelo Hamlib) | ative **Porta condivisa (ponte interno)** (Porta compartilhada (ponte interna)) para usar DTR/RTS na mesma porta |
| a porta serial não abre em Linux | acrescente o usuário ao grupo `dialout` |
| o RTTY em FSK não transmite | verifique a porta e a linha FSK, ou escolha AFSK |
| «WSJT-X non collegato» (WSJT-X não conectado) | a porta 2237 está sendo usada por outro programa: use o endereço multicast 224.0.0.1 |
| decodificador CW não disponível | a entrada de áudio pode estar ocupada: o programa tenta 5 vezes; verifique a **Ingresso** (Entrada) de áudio |
| janela preta, cintilação, bloqueios | **Disegno software** (Desenho por software) em Radio, keyer e audio; ou inicie com `--render=software` (ou `--render=wgl` para OpenGL) |
| o PC fica lento com o decodificador C | o modo leve é ativado sozinho nos PC sem AVX2 com 1–2 processadores; a variável `YA_DEEPRTTY=low` o força, `full` o desativa |
| «Nessuna banca dati» (Nenhum banco de dados) | copie Master.dta, MASTER.SCP ou a call history para a pasta `dati`, ou baixe o MASTER.SCP a partir do menu |
| «Cluster non collegato» (Cluster não conectado) | escolha um nó e ative **Connetti all'avvio** (Conectar na inicialização); é necessário o indicativo em Stazione (Estação) |

### Testes sem rádio

As variáveis de ambiente `YA_RTTY_WAV` e `YA_CW_WAV`, com o caminho de um arquivo WAV, fazem de áudio do rádio, em tempo real e em repetição: servem para testar os decodificadores RTTY e CW sem rádio.

## 19. Licença e créditos

O YA-CONTEST é software livre: GNU General Public License v3.0 ou posterior (arquivo `LICENSE`). Sem nenhuma garantia. Autor: IC8TEM.

| Parte | Créditos |
|---|---|
| Motor RTTY | IonoTTY de OK2ZAW (GPL-3) |
| Decodificador C | DeepRTTY de e04, executado como no IonoSpotter |
| Decodificador e cascata CW | CWKey de IZ0JNY (GPL-3), codesenvolvimento IC8TEM; paleta do IP-TRX-CTRL de IC8TEM |
| DeepCW | rede de e04 (deepcw-engine, MIT), adaptação para C# de IZ0JNY, com ONNX Runtime (MIT, Microsoft) |
| CAT e rotores | Hamlib (LGPL-2.1) |
| Rotores e CALL3 | ideias e drivers do YA-ROT de IC8TEM |
| Icom em rede | adaptação do wfview (GPL-3), por sua vez baseado no kappanhang (HA2NON, ES1AKOS, W6EL) |
| Scope Kenwood e Yaesu | manuais de comandos Kenwood; formatos (somente os dados) do wfview e do n1mm-scope-bridge de N0RC (GPL-3), Yaesu_ACC_Spectrum de MM5AGM (GPL-3), open890 e ts890-n1mm-spectrum de G4IVV (MIT) |
| Estação remota IP-TRX-CTRL | protocolo, cifragem, pareamento, codec e scope Icom retomados do IP-TRX-CTRL de IC8TEM (AGPL-3.0, reutilizado pelo autor no YA-CONTEST sob GPL-3.0) |
| Opus | Concentus (BSD-3-Clause, Logan Stromberg), a partir do libopus da Xiph.Org e outros |
| Italab | do PC Controller 1K de IC8TEM |
| Agradecimentos | IU1DOF Mario, IV3FSG Elvira, KR4RLU Robert, S55OO Goran |
| Áudio | miniaudio |
| Redução de ruído em SSB | RNNoise 0.1.1 de Jean-Marc Valin, Xiph.Org e Mozilla (BSD-3-Clause, arquivo `RNNOISE-BSD.txt`) |
| Países | cty.dat de AD1C (country-files.com) |
| Zonas CQ e ITU | HB9HIL/hamradio-zones-geojson (MIT) |
| Mapa das estatísticas | costas e fronteiras Natural Earth (domínio público); estilo do mapa e call areas do YA-PROP de IC8TEM (GPL-3), áreas obtidas do site de Tim Makins EI8IC |
| Envio ao QLog | formato do banco de dados e das mensagens UDP obtido do código do QLog de OK1MLG (GPL-3) |
| Interface | Avalonia (MIT); fontes Inter e Roboto Mono (SIL Open Font License) |
| Ideias para o RTTY | MMTTY (AFC, ATC, cascata), 2Tone de G3YYD (raised cosine, silenciamento de um tom, Repeat Match) |
| Mensagens de voz | como o WavPTT |
| Módulo VHF | chat ON4KST e aircraft scatter do NBMODES-IC8TEM (GPL-3, IC8TEM); formato do protocolo ON4KST do KST4Contest de DO5AMF (GPL-3); formato UDP do AirScout de DL2ALF; bandas a partir do nome no chat, ideia e exemplos do wtKST de DL2ALF e DL8AAU (GPL-3); terreno Copernicus DEM (DLR, Airbus, UE/ESA) |
| Inspiração | QARTest (IK3QAR), N1MM Logger+, CT (K1EA) |
| Regras dos concursos | dos regulamentos oficiais dos organizadores |

**Aiuto › Informazioni e crediti** (Ajuda › Informações e créditos) mostra a versão e os créditos dentro do programa.

## 20. Módulo VHF: chat ON4KST e aircraft scatter

O módulo VHF é um segundo programa, **YA-CONTEST-VHF**, pensado para uma segunda tela durante os concursos VHF/UHF. Ele é instalado junto com o YA-CONTEST (no menu Iniciar: «YA-CONTEST VHF») mas só inicia se o YA-CONTEST já estiver em execução: caso contrário mostra um aviso e fecha. Assim o programa principal continua leve.

> ℹ Nota: A conexão entre os dois programas é local (127.0.0.1, porta 12071). Ela é ativada em **Impostazioni › Rete e cluster… › Collegamento modulo VHF** (Configurações › Rede e cluster… › Conexão do módulo VHF) (ligada por padrão).

### O que ele recebe do YA-CONTEST

- seu indicativo e seu locator, o concurso e suas bandas;
- o log: com quem você já fez contato e em quais bandas;
- a banda do rádio;
- o indicativo que você está digitando no campo: se ele estiver no chat, passa a ser a estação escolhida.

A partir do módulo você pode enviar ao YA-CONTEST o indicativo escolhido (**Metti nel campo** (Pôr no campo), ou clique duplo no usuário) e girar o rotor para ele (**Gira il rotore** (Girar o rotor)); dos skeds também a frequência e o modo (veja **Sked** mais abaixo).

### Chat ON4KST

É preciso uma conta em on4kst.org (indicativo e senha). Digite-os nas **Impostazioni…** (Configurações…) do módulo; a senha trafega em texto puro, então use uma só para o chat. A sala é escolhida automaticamente conforme a banda (50/70 MHz, 144/432 MHz, micro-ondas…) ou manualmente.

- À esquerda as mensagens: em laranja as dirigidas a você, em amarelo as da estação escolhida, em cinza as suas.
- À direita os usuários com locator, distância IARU em km, azimute, próxima janela de aircraft scatter (✈) e bandas já contatadas. Em **verde** quem falta contatar na banda atual, em **cinza** quem já foi contatado; em itálico os ausentes. **Nascondi già collegati** (Ocultar já contatados) os tira da lista. Muitos escrevem as bandas no nome («Ronny 2m-9cm», «23/13/6/3», «SWL»): o módulo as mostra depois de um «+», e em **azul-claro** quem declara só outras bandas. Acima da lista você escolhe a ordem (indicativo, azimute, distância), a distância máxima em km, **Nascondi assenti** (Ocultar ausentes) e **Solo questa banda** (Só esta banda); quem não declara bandas fica sempre na lista.
- **Enter** envia a mensagem; com **Diretto alla stazione scelta** (Direto à estação escolhida) ela vira um «/cq INDICATIVO …» só para essa estação.

> ⚠ Atenção: O módulo nunca escreve no chat sozinho: toda mensagem parte de você.

### Sked

Embaixo dos usuários fica o painel **Sked**. O módulo lê as mensagens entre você e outra estação (diretas, ou públicas com o seu indicativo) e reconhece as propostas de sked com frequência e hora, por exemplo «sked 144.360 at 2130», «QRV 432.200 in 5 min», «pse sked 2m 144300 now», «1296.200 20:45z», «ok 144.370 cw 21.30». Entende as palavras dos skeds (propostas, confirmações, «obrigado pelo QSO», desistências, «daqui a 5 minutos», «agora») em inglês, italiano, alemão (também suíço, austríaco e luxemburguês), francês (também belga), holandês/flamengo, dinamarquês, sueco, norueguês, islandês, finlandês, estoniano, letão, lituano, polonês, tcheco, eslovaco, esloveno, croata, sérvio, bósnio, montenegrino, macedônio, búlgaro, russo, ucraniano, bielorrusso, romeno, húngaro, albanês, grego, turco, espanhol, catalão, galego, basco, português, maltês, irlandês, galês, georgiano e armênio (também escritos em letras latinas e sem acentos). Para cada sked: hora UTC, indicativo, locator (da mensagem ou da lista de usuários), frequência, banda, modo e estado.

| Estado | Quando |
|---|---|
| proposto (proposto) | uma das duas estações propôs frequência e hora |
| confermato (confirmado) | chegou um «ok», «cfm», «rr», «va bene»… (também na mesma mensagem da proposta) |
| fatto (feito) | o QSO com aquela estação naquela banda está no log do YA-CONTEST, ou no chat chegou «tnx qso» |
| scaduto (expirado) | passaram 15 minutos da hora marcada sem QSO |

- Um minuto antes da hora a linha fica **laranja**, na hora **roxa** (por dois minutos); aparece um aviso acima da lista e na linha de mensagens do YA-CONTEST. Com **Suono** (Som) ouve-se também o som de aviso do sistema.
- **Vai** (Ir) (ou clique duplo na linha, ou Enter): o YA-CONTEST vai para a frequência do sked (a verdadeira: o programa cuida do transverter), põe o modo, o indicativo e o locator no campo e, com **Gira il rotore** (Girar o rotor) ativo e um rotor configurado, gira a antena para a estação. **Shift+clique** em Vai (ou a opção do menu com o botão direito) gira pelo caminho longo.
- **Nuovo…** (Novo…), **Modifica…** (Editar…) e **Elimina** (Excluir) (ou a tecla Del) servem para os skeds combinados de viva voz, por telefone ou em outro chat. Com o botão direito você também pode mudar o estado.
- Os skeds são salvos por sessão, na pasta `sked` do perfil: reabrindo o mesmo log, você encontra a lista de novo.

> ℹ Nota: O reconhecimento é prudente: uma mensagem sem frequência dentro das bandas do concurso, ou sem uma hora ou uma palavra de sked (sked, QRV, pse, try, ok…), não cria nada. Se faltar um sked, acrescente-o com **Nuovo…** (Novo…).

### Aircraft scatter

Escolhida uma estação, o módulo procura os aviões que nos próximos 15 minutos passam acima do horizonte de rádio de ambas, perto do percurso (corredor de 25 km). Para cada um mostra o início, a duração, o voo, o nível de voo, a distância do percurso e a elevação vista por você e pelo DX. Em roxo as janelas abertas agora, em vermelho as que abrem em até 3 minutos. **Testo AS in chat** (Texto AS no chat) prepara uma mensagem com a próxima janela, para reler e enviar.

**Zona forte** diz por quantos segundos o avião passa muito perto da linha entre as duas estações, onde a reflexão é muito mais forte: no meio de um percurso de 650 km são cerca de 5 km de cada lado em 144 MHz e 1,7 km em 432 MHz. **Riflessi laterali (beta)**, a ligar nas configurações, serve quando uma montanha fecha a linha direta: lista os aviões fora da linha vistos pelas duas estações. Os dois devem apontar para o avião, não para a outra estação; um clique na linha gira sua antena. A perda tem duas estimativas, uma otimista e uma prudente, porque ainda faltam medições. As montanhas só contam com o terreno Copernicus; com o AirScout ativo a lista não aparece.

As fontes dos aviões, tentadas nesta ordem:

| Fonte | O que é preciso |
|---|---|
| servidor VRS (Virtual Radar Server) | endereço, usuário e senha; **Importa il file .feed di AirScout** (Importar o arquivo .feed do AirScout) os lê do arquivo que você já usa com o AirScout |
| airplanes.live | uma chave de API (hoje os planos são pagos) |
| adsb.fi | nada: dados abertos, só para uso pessoal |
| OpenSky | client_id e client_secret da sua conta; as requisições consomem créditos diários |

As credenciais ficam no arquivo `modulo-vhf.json` do seu perfil, neste computador: não vão parar nos logs nem nos arquivos de diagnóstico.

### AirScout

Se você usa o AirScout de DL2ALF, ative o servidor dele nas opções do AirScout (UDP, porta 9872): o módulo pede a ele o percurso até a estação escolhida e mostra os aviões mais próximos com seu «potencial» (100 = útil agora, 50 = pode vir a ser). **Mostra in AirScout** (Mostrar no AirScout) abre o percurso no mapa dele. Se o AirScout não responder por 30 segundos, o módulo usa o cálculo interno.

### Terreno (Copernicus)

Sem o AirScout o módulo também pode verificar a visibilidade óptica sobre o terreno, a sua e a do DX até o avião, com o modelo digital Copernicus (GLO-90, cerca de 90 m; GLO-30 sob demanda). Os blocos só são baixados se você ativar **Scarica il terreno Copernicus** (Baixar o terreno Copernicus) e só ao longo do percurso; ficam na pasta `dem` do perfil. Nas **Impostazioni…** (Configurações…) você escolhe também a altura da sua antena e o fator k (4/3 por padrão).

> ℹ Nota: Copernicus DEM © DLR e.V. 2010-2014 and © Airbus Defence and Space GmbH 2014-2018 provided under COPERNICUS by the European Union and ESA; all rights reserved.

### Ferramentas VHF: Tropo, No feixe, Multibanda, MS / EME

Embaixo, ao lado da aba **Aircraft scatter**, há cinco abas de ajuda para o concurso. As configurações ficam no fim de **Impostazioni…** (Configurações…) do módulo, na parte «Strumenti VHF» (Ferramentas VHF). A primeira, **Apontamento**, diz para onde vale a pena girar a antena: soma os quilômetros das estações ainda a contatar em cada direção (chat ON4KST, cluster, skeds dos próximos 10 minutos e, com pouco peso, os bancos de dados de locators) e faz cair as direções ouvidas há pouco. **Girar**, ou um clique na rosa, leva a antena para lá. A **Ronda de escuta** passa de uma direção para outra com os tempos que você digitar (azimute/segundos, ex. `325/60, 0/60`), com os obtidos **Das melhores direções** ou **Dos subquadrados mais povoados**: espera enquanto você transmite ou há um indicativo no campo, e entra em pausa se você girar a antena de outra forma. Ao lado de cada etapa aparecem a cidade e os subquadrados de 6 caracteres com mais estações naquela direção (ex. «Roma JN61FU 23, JN61GV 23»), contados no banco de dados do robô da IARU (iaru.oevsv.at) a até 750 km de você; a distância é alterada em **Subquadrados até km**. **Todos os subquadrados** abre a lista completa, quadrado por quadrado e para todos os países: um clique gira a antena para lá. Abaixo ficam os passos de **±1, ±2, ±5 e ±10** graus, a **rotação livre** nos dois sentidos e o **STOP**. Com **Considerar a previsão tropo**, as estações a mais de 200 km pesam mais onde a tropo está aberta. Vale a partir de 144 MHz; em 50 e 70 MHz com sua própria caixa; em HF fica desligado. Sem rotor fica como lembrete para girar manualmente.

**Tropo** — previsão da propagação troposférica para as próximas 72 horas, calculada com o motor do **LIVETROPOVHF** de IC8TEM (GPL-3.0, github.com/ic8tem/LIVETROPOVHF): os mapas do índice tropo de William Hepburn (dxinfocentre.com) e de F5LEN (tropo.f5len.org) são lidos cor por cor e amostrados ao longo do círculo máximo do seu locator rumo aos principais países (I, 9A, S5, OE, HA, YU, OK, OM, SP, YO, LZ, SV, HB9, F, DL, G, EA, CT, 9H, Norte da África…). Na caixa ao lado de **Atualizar** escolhe-se a fonte: os dois mapas ou apenas um, ou então **própria (GFS)**, a previsão «Própria» do LIVETROPOVHF calculada pelo módulo com os perfis do modelo GFS (NOAA). Cobre cerca de 1000 km em torno do seu quadrado de 4 caracteres, a cada 3 horas durante 3 dias, com o mesmo índice de 0 a 10, para os 144 MHz. Baixa cerca de 1,5 MB em um minuto e meio, só se você a escolher, a cada nova rodada do modelo (quatro por dia); se a NOAA não responder, tenta o Open-Meteo. Os dutos finos perto do solo podem escapar dela.

- A tabela tem uma linha por direção (azimute e distância) e uma coluna a cada 6 horas; o número é o índice médio no percurso, com as cores da legenda de Hepburn. «Fino a» (Até) é a distância até onde a média fica em 3 ou mais.
- A rosa à esquerda mostra as mesmas direções na hora escolhida em **Ora** (Hora): o raio colorido chega até onde o duto fica aberto.
- No alto a melhor abertura prevista, com o azimute para onde girar a antena e as bandas a experimentar (índice 2–4: 144; 4–6: também 432; 6–8: também 1296; a partir de 8: duto, também as micro-ondas), limitadas às bandas do concurso.
- Clique numa linha (ou no raio): detalhes e **Gira il rotore** (Girar o rotor) para aquela direção.
- Os mapas são baixados como faz o LIVETROPOVHF (mesmas páginas, mesmos arquivos, a cada 6 horas) e guardados na pasta `tropo` do perfil: reabrindo o módulo dentro de 6 horas não são baixados de novo. Se você indicar a pasta de um **LIVETROPOVHF** instalado e lá houver mapas recentes (pasta `Dati`), o módulo usa esses sem baixar nada; **Apri LIVETROPOVHF** (Abrir LIVETROPOVHF) inicia o programa para o mapa completo e os spots em tempo real.

> ℹ Nota: O índice é uma previsão de modelo: confirme sempre com os beacons e com os spots do cluster.

**No feixe** — quem está agora dentro do lóbulo da antena. O azimute vem do rotor do YA-CONTEST (com **Segui il rotore** (Seguir o rotor)); sem rotor você o escolhe à mão. A largura do feixe por banda se ajusta em **Impostazioni…** (Configurações…) (padrão 30° em 144, 20° em 432, 12° em 1296).

- Fontes: usuários do chat ON4KST (em negrito), spots do cluster de 50 MHz para cima com locator (do comentário ou dos bancos de dados), bancos de dados de locators (MasterVHF.dta, CALL3.TXT, vhf.csv, EME/GHz, call history, das mesmas pastas do YA-CONTEST).
- Em cinza quem você já contatou na banda atual, em laranja com ★ os quadrados novos; no fim a lista dos quadrados novos naquela direção. Ordem por pontos (primeiro os novos) ou por distância.
- Um clique numa linha põe indicativo e locator no campo do YA-CONTEST.

**Multibanda** — após cada QSO aparecem as bandas mais altas do concurso com aquela estação: já feitas ou a fazer, onde ela consta como ativa (chat ON4KST agora, banco de dados EME/GHz, logs dos concursos anteriores na pasta dos logs) e os pontos (km IARU). Clique numa banda para preparar a mensagem (padrão «QSY 432.200?», editável). **Invia in chat e crea gli sked** (Enviar no chat e criar os skeds) a manda em privado no chat ON4KST e acrescenta à lista Sked um item para cada banda a fazer (o primeiro daqui a 3 minutos, depois a cada 3); **Solo sked** (Só sked) não escreve no chat. As bandas que a estação declara no nome do chat são marcadas com «dichiarata in chat» (declarada no chat).

**MS / EME** — escreva o locator do correspondente (ou escolha uma estação no chat).

- À esquerda os próximos máximos das principais chuvas de meteoros (Quadrântidas, Líridas, Eta Aquáridas, Arietídeas e Zeta Perseídas diurnas, Delta Aquáridas do Sul, Perseidas, Dracônidas, Oriônidas, Leônidas, Gemínidas, Úrsidas), com a data calculada a cada ano pela longitude solar e a ZHR do calendário da IMO (International Meteor Organization). Clique numa chuva para escolhê-la.
- No centro, hora a hora, a posição do radiante vista do ponto médio do contato e uma estimativa do rendimento (em amarelo as melhores horas): o radiante precisa estar acima do horizonte, de preferência a meia altura e de lado em relação ao percurso. O lado diz para onde deslocar a antena alguns graus.
- À direita a Lua (azimute e elevação a partir de você e do correspondente) e as janelas EME das próximas 48 horas, isto é, quando a Lua está acima da elevação mínima (padrão 5°) nas duas estações. A posição da Lua vem do LIVETROPOVHF (precisão de cerca de 0,3°). No alto há também o Doppler do seu eco e o do correspondente, e **Acompanhar a Lua**, que faz o rotor do YA-CONTEST segui-la (capítulo 10, «Rotores»).

### Panadapter no módulo VHF

A aba **Panadapter** (embaixo, ao lado de **Aircraft scatter**) mostra o mesmo panadapter do YA-CONTEST — espectro, cascata, zoom, escala fixa, cores, etiquetas do cluster, chat ON4KST (em roxo) e skimmer — mas na segunda tela, junto com o chat. **Stacca in una finestra** (Destacar numa janela) o leva para uma janela separada; fechando-a ele volta para a aba.

- **Um só programa por vez usa o SDR.** **Apri il panadapter** (Abrir o panadapter) pede o SDR ao YA-CONTEST: lá o panadapter (e a recepção CW pelo SDR) se fecha e o SDR se abre no módulo. Se você reabrir o panadapter no YA-CONTEST, o módulo fecha o seu e o SDR volta ao principal; fechando o módulo o SDR fica livre. Para manter sempre o SDR no principal, desmarque **Panadapter nel modulo VHF** (Panadapter no módulo VHF) em **Impostazioni › Radio, keyer e audio… › Panadapter** (Configurações › Rádio, manipulador e áudio… › Panadapter): o módulo recebe um não com o motivo.
- **Fonte e configurações** (SDRplay, IC-7610, TCI ou ExtIO, ganhos, transverter, saída IF do rádio, deslocamento e inversão do IC-7610, canais e limiar do skimmer) continuam sendo as do YA-CONTEST: o módulo as recebe com a conexão. No módulo se escolhem só velocidade da cascata, média, cores, escala, spots e skimmer.
- **Os cliques são executados pelo YA-CONTEST**: clique = QSY, botão direito = split (TX na frequência clicada; botão direito na linha vermelha = split desligado), clique numa etiqueta = QSY e indicativo no campo como na band map. Valem as mesmas regras do principal: nada de transmissão nos segmentos dos beacons, nenhum comando durante a transmissão.
- **Skimmers CW e RTTY**: rodam no módulo sobre o I/Q que o módulo recebe, com uma caixa para cada um; os indicativos vão para a band map do YA-CONTEST (SKM, beacons em âmbar) e voltam ao panadapter como etiquetas.

**IC-7610 acima de 50 MHz.** O IC-7610 recebe até 60 MHz (HF e 6 m). De 4 m para cima (70, 144, 432 MHz…) é necessário o transverter do rádio (**Impostazioni › Radio, keyer e audio… › Transverter › Sulla radio** (Configurações › Rádio, manipulador e áudio… › Transverter › No rádio)): a escala mostra então a frequência real (FI + oscilador) e os cliques voltam para a FI. Se o transverter faltar, ou o seu oscilador não levar a banda para dentro da cobertura do rádio, no lugar da escala aparece o aviso «IC-7610 sopra i 50 MHz: serve il transverter (Impostazioni › Radio › Transverter) per la banda …» (IC-7610 acima de 50 MHz: é preciso o transverter para a banda …) com o botão **Apri le impostazioni…** (Abrir as configurações…) (abre a aba Transverter no YA-CONTEST); o skimmer para enquanto a escala não for real. A mesma regra vale no panadapter do YA-CONTEST.
