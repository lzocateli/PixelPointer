# Guia de uso

**Português (Brasil)** · [English](en/usage.md) · [Español](es/uso.md)

**Versão funcional de referência:** `v0.1.2`, primeira versão funcional aceita
como estável pelo mantenedor em 2026-10-30 no Ubuntu 24.04.5/GNOME X11 e Ubuntu
26.04/GNOME Wayland. O aceite é manual e limitado aos fluxos exercitados;
Windows/macOS, outros compositores e a matriz completa permanecem pendentes.
Consulte o [registro de evidências](plano-e2e-grafico-uv.md). O relatório da F0
é histórico; esse aceite não altera os limites dos backends descritos abaixo.

## Primeiro uso opcional

Execute `pixelpointer setup` numa sessão gráfica para abrir a janela de
primeiro uso. É um fluxo explícito: não aparece automaticamente ao iniciar
o daemon e não substitui os comandos existentes. Abrir, fechar ou pressionar
Esc não registra o aplicativo, não solicita captura e não inicia o daemon.
“Fechar” é a ação inicialmente selecionada.

- “Verificar ambiente” executa o diagnóstico existente; a saída fica no terminal.
- “Registrar aplicativo no desktop” é oferecido somente no Linux e preserva conflitos.
- “Solicitar captura de tela” é oferecido somente no Linux/Wayland; abre o fluxo
   `grant` existente, exigindo confirmação na janela e no portal. “Solicitação
   finalizada” não significa que a permissão foi concedida; confira o resultado
   do comando e a decisão do desktop.
- “Iniciar daemon” é oferecido apenas se não houver daemon ativo. A janela
   fecha e o daemon segue em primeiro plano, como no comando `daemon` atual.

As ações são escolhidas por clique ou navegação Tab/setas e Enter. O fluxo não
altera PATH, perfis, início automático ou configurações, nem grava um marcador
de primeiro uso. Registro e permissões só ocorrem após sua escolha explícita.
Se já há daemon, fechar `setup` não o encerra. Para diagnosticar, prefira
executar a partir de um terminal; os detalhes e erros ficam nessa saída.

## Versão e atalhos no menu

Com o daemon ativo e a tray disponível, abra **Sobre e atalhos** no menu do
ícone do PixelPointer. O submenu mostra a versão completa do executável e os
seis atalhos globais padrão, de Ctrl+1 a Ctrl+6, sem executar comandos ou pedir
permissões. O desktop pode redefinir essas combinações; a lista não confirma
vínculos ativos nem disponibilidade de recursos na plataforma. Sem tray, use
`pixelpointer --version` e a tabela de comandos abaixo.

## Comandos

| Comando | Função |
| --- | --- |
| `pixelpointer daemon` | Fica em execução, registra os atalhos globais (Ctrl+1 lupa, Ctrl+2 desenho, Ctrl+3 timer, Ctrl+4 Live Zoom, Ctrl+5 gravação, Ctrl+6 recorte) e o canal local de comandos; Ctrl+C ou SIGTERM encerra |
| `pixelpointer zoom` | Abre a lupa agora: um círculo que segue o cursor e amplia a tela congelada sob ele; roda/setas mudam a ampliação, Shift+roda ou `-`/`=` mudam o tamanho, F alterna para o zoom em tela cheia, clique desenha, botão direito volta à lupa e Esc sai; com o `daemon` em execução, envia o comando a ele |
| `pixelpointer draw` | Abre o desenho sem zoom; mesma regra do `zoom` |
| `pixelpointer timer` | Abre o timer de intervalo (10 min) sobre a tela escurecida; setas ou roda ajustam os minutos e reiniciam, R/G/B/Y/O/P mudam a cor, Esc ou botão direito saem; mesma regra do `zoom` |
| `pixelpointer livezoom` | Com o `daemon` em execução, liga ou desliga o Live Zoom (também Ctrl+4 ou tray): no Windows, a lupa de tela cheia acompanha o cursor; mouse e teclado continuam funcionando. Encerrar o daemon restaura a tela. No X11 e macOS, é uma lupa em janela (um terço da tela), marcada com uma cruz e com a região ampliada seguindo o cursor; ela some durante zoom, desenho, timer e recorte. No macOS, ScreenCaptureKit exclui as janelas do PixelPointer e captura apenas o monitor principal; exige permissão de Gravação de Tela. No Wayland, é best effort: usa ScreenCast e só segue o cursor quando o portal oferece metadata; exige um monitor, no GNOME a sessão ScreenCast fica aberta (com o indicador de compartilhamento) até encerrar, como na gravação. O E2E Sway verifica recusa controlada quando metadata não é oferecido; no GNOME, o aceite visual foi feito manualmente na 1.1.0 |
| `pixelpointer record` | Com o `daemon` em execução, inicia ou salva uma gravação GIF (8 quadros/s, até 1280 px de largura, limite de 5 min, paleta fixa de 252 cores) na pasta de capturas; também por Ctrl+5 ou pela tray. No X11 e Windows, grava somente o monitor sob o cursor ao iniciar e mantém esse monitor até salvar, mesmo que o cursor mude de monitor; anotações abertas nele entram no GIF. No Wayland a gravação usa uma sessão ScreenCast aberta até salvar, inclui o cursor quando o portal permite e pede o monitor (ou reaproveita a autorização salva); o indicador de compartilhamento fica ativo durante a gravação |
| `pixelpointer snip` | Recorte: no X11 e Windows, abre no monitor sob o cursor ao acionar; no Wayland, o compositor escolhe o monitor da janela. Arraste uma área da captura para copiá-la como PNG (sem anotações); segure Shift ao soltar para salvar na pasta de capturas; Esc ou botão direito cancelam; mesma regra do `zoom` |
| `pixelpointer status` | Informa se o daemon está em execução, sem abrir uma sobreposição |
| `pixelpointer quit` | Encerra o daemon e uma sobreposição ativa |
| `pixelpointer overlay [--image arq.png] [--mode zoom\|draw\|timer\|snip]` | Abre a sobreposição sobre uma captura nova ou sobre uma imagem |
| `pixelpointer capture [--out arq.png]` | Captura a tela e informa a latência |
| `pixelpointer probe` | Diagnóstico: SO, sessão, monitores, versões dos portais |
| `pixelpointer install-desktop-file` | Linux: instala a entrada visível do menu e o ícone próprio com o app id `io.github.lzocateli.PixelPointer` |
| `pixelpointer uninstall-desktop-file` | Linux: remove os recursos por usuário somente se forem idênticos aos esperados; preserva arquivos modificados |
| `pixelpointer grant` | Linux: pede a permissão de captura pelo portal com uma janela focada |
| `pixelpointer setup` | Primeiro uso opcional com ações explícitas de diagnóstico, registro, solicitação de captura e início do daemon |
| `pixelpointer selftest` | Confere as bibliotecas nativas sem tela (usado pelos testes de pacote) |
| `pixelpointer update [status\|check\|install\|apply\|auto-check on\|off\|auto-install on\|off]` | Atualização opt-in; ver [Atualizar](#atualizar) |
| `pixelpointer --version` / `--help` | Versão e ajuda |

Teclas na sobreposição: roda do mouse ou setas para o zoom, clique e arraste
para desenhar, Shift/Ctrl/Ctrl+Shift/Tab ao começar a arrastar para linha
reta/retângulo/seta/elipse, R/G/B/Y/O/P para cores, Shift+cor para marca-texto
translúcido, X/Shift+X para desfoque/desfoque forte, T para texto, Ctrl+roda para a espessura,
Ctrl+Z para desfazer, E para apagar, W/K para quadro branco/preto, Ctrl+S para
salvar PNG na pasta de capturas do usuário, Ctrl+C para copiar a imagem para a
área de transferência, Esc ou botão direito para sair.

O Ctrl+C copia a imagem visível, com anotações, como PNG. A cópia continua
disponível enquanto o `daemon` estiver em execução; numa sobreposição aberta
sem daemon, ela se perde ao sair do PixelPointer.

As formas seguem o ZoomIt: segure a tecla ao começar a arrastar; a forma
acompanha o mouse até soltar o botão e usa a cor e a espessura atuais.
O desfoque age sobre a captura e as anotações já feitas; retângulo e elipse com
desfoque são preenchidos, úteis para ocultar dados. No desenho transparente não
há captura para desfocar. Uma tecla de cor volta à caneta normal.

O texto começa na posição do ponteiro com a cor atual; o tamanho acompanha a
espessura (Ctrl+roda antes de pressionar T). Enquanto digita, as teclas viram
texto: Enter quebra a linha, Backspace apaga, Esc ou um clique termina. Ctrl+Z
depois de terminar remove o texto inteiro.

## Diagnóstico de teclas, mouse e salvamento

Ao executar `pixelpointer daemon` em um terminal, o PixelPointer imprime eventos
diagnósticos com sequência crescente e horário local, por exemplo:

```text
[DIAG #000123 2026-11-04T08:04:23.659-03:00] INPUT key-down key=S modifiers=SDL_KMOD_LCTRL
[DIAG #000124 2026-11-04T08:04:23.701-03:00] SNAPSHOT saved
```

O log inclui atalhos globais recebidos, encaminhamento ou descarte de comandos,
início/fim de sobreposição, teclas pressionadas/soltas enquanto a sobreposição
está ativa, botões e roda do mouse, foco/visibilidade da janela e etapas/erros do
Ctrl+S. Não captura movimentos individuais do mouse nem digitação fora da
sobreposição, não grava arquivo e não envia os eventos pela rede. As teclas são
registradas pelo nome, inclusive no modo de texto; não digite senhas, tokens ou
outro conteúdo sensível enquanto o log estiver visível. O número sequencial
reinicia quando o daemon é iniciado. Atalhos globais aparecem como comandos
recebidos com o identificador da combinação, não como captura geral do teclado.
O contexto `DISPLAY` registra a posição global do cursor e os limites do monitor
sob ele e do monitor da janela ao abrir a sobreposição e antes/depois do Ctrl+S.

### Roteiro para investigar Ctrl+S e os atalhos

Use uma janela sem conteúdo sensível e execute o mesmo binário que deseja testar.
No Linux, na raiz do repositório, por exemplo:

```bash
./artifacts/package/linux-x64/pixelpointer quit
./artifacts/package/linux-x64/pixelpointer daemon
```

Se `quit` disser que o daemon não está em execução, prossiga. Mantenha o segundo
comando em primeiro plano para acompanhar o log. Em outra janela:

1. Pressione `Ctrl+2`; confirme `COMMAND received ... id=draw` e
   `OVERLAY start mode=Draw`.
2. Faça um traço com o botão esquerdo e solte-o. Confirme no log
   `mouse-button-down` e `mouse-button-up`.
3. Pressione `Ctrl+S` uma vez e aguarde a mensagem `Salvo:`. Confirme
   `key-down key=S`, `SNAPSHOT start` e `SNAPSHOT saved`; se houver falha,
   anote a linha `SNAPSHOT failed`.
4. Pressione `Esc` e espere `OVERLAY finish mode=Draw reason=closed` e o resumo
   `--- sessão draw ---`.
5. Pressione `Ctrl+1`, espere `OVERLAY start mode=Zoom`, pressione `Esc` e espere
   o encerramento. Repita com `Ctrl+3` para Timer.
6. Pare o daemon pelo comando `pixelpointer quit` em outro terminal; não use
   `Ctrl+C` antes de terminar o roteiro.

Envie as linhas `[DIAG ...]` junto com o resultado de cada etapa, além do erro
visível, se houver. Se o comando global não aparecer, investigue o vínculo do
atalho no desktop. Se aparecer como recebido mas não for encaminhado, procure
`COMMAND discarded`; se `SNAPSHOT start` não tiver `saved` nem `failed`, informe
o trecho desde a tecla `S` até o fim da sessão.

## Onde o Ctrl+S salva

| Sistema | Destino |
| --- | --- |
| Windows | Pasta especial **Imagens** do usuário + `Screenshots`, respeitando redirecionamentos, inclusive OneDrive |
| macOS | Preferência `location` de `com.apple.screencapture`; quando ausente, Área de Trabalho do usuário |
| Linux (X11 e Wayland) | Pasta `PICTURES` de XDG User Directories + `Screenshots` |

No Linux, a configuração é lida de `$XDG_CONFIG_HOME/user-dirs.dirs` ou,
na ausência de `XDG_CONFIG_HOME`, de `~/.config/user-dirs.dirs`. Por exemplo,
`XDG_PICTURES_DIR="$HOME/Imagens"` resulta em `~/Imagens/Screenshots`.
Se a pasta de imagens estiver ausente ou desabilitada, configure-a nas
preferências do desktop ou com a ferramenta XDG da distribuição antes de salvar.
Não há um destino universal compartilhado com outras ferramentas de captura.

A configuração é consultada a cada Ctrl+S. O aplicativo cria o destino quando
necessário, usa nomes exclusivos e não sobrescreve capturas anteriores. No Linux
e no macOS, os novos PNGs permitem leitura e escrita apenas ao usuário (0600).
O caminho final ou o erro aparece na própria sobreposição, sem bloquear o daemon;
também é informado no terminal quando houver. Em caso de erro, não há salvamento
silencioso no diretório atual nem em uma pasta alternativa.

O PNG contém a tela e as anotações da sobreposição, sem o cursor ou a mensagem de
salvamento. No desenho transparente X11, Ctrl+S oculta brevemente a sobreposição,
aguarda o compositor atualizar a tela e captura a imagem composta pelo portal
Screenshot, recortando somente o monitor em que ela está, com o traço alinhado.
Assim, janelas como o VS Code aparecem no PNG, em vez de apenas o fundo da área
de trabalho. O portal pode solicitar autorização na primeira captura;
`pixelpointer grant` permite concedê-la antes do desenho.
Se o portal não estiver disponível ou a autorização for recusada, o salvamento
mostra o erro em vez de gerar uma imagem incompleta. A transparência ao vivo
continua ativa durante o desenho. No zoom, o PNG contém a captura congelada com
as anotações; W/K exportam o quadro branco/preto explicitamente.

## Configurações

O arquivo `settings.json` é opcional; sem ele, valem os padrões abaixo. O
aplicativo só lê o arquivo, a cada sobreposição, e nunca o cria nem o regrava.
`pixelpointer probe` mostra o caminho efetivo e se o arquivo foi carregado.

| Sistema | Caminho |
| --- | --- |
| Windows | `%APPDATA%\PixelPointer\settings.json` |
| macOS | `~/Library/Application Support/PixelPointer/settings.json` |
| Linux | `$XDG_CONFIG_HOME/pixelpointer/settings.json` ou `~/.config/pixelpointer/settings.json` |

```json
{
  "version": 1,
  "pen": { "color": "red", "width": 6 },
  "zoom": { "initial": 2 }
}
```

| Campo | Valores | Padrão |
| --- | --- | --- |
| `version` | `1` | `1` |
| `pen.color` | `red`, `green`, `blue`, `yellow`, `orange`, `pink` | `red` |
| `pen.width` | 1 a 60 | 6 |
| `zoom.initial` | 1 a 16, ampliação ao abrir a lupa (Ctrl+1) e do Live Zoom (Ctrl+4); ambos usam no mínimo 1,25 | 2 |
| `rendering.gpu` | `true` ou `false`; desenha com OpenGL | `false` |

Campos omitidos usam o padrão; comentários `//` e vírgulas finais são aceitos.
Campo desconhecido, valor fora da faixa, JSON malformado, arquivo acima de
64 KiB ou fora de UTF-8 invalidam o arquivo inteiro: a sobreposição abre com os
padrões e o motivo aparece no terminal e no `probe`. As teclas continuam alterando
cor e espessura durante a sessão sem gravar no arquivo.

`rendering.gpu` é experimental e está desligado por padrão. Quando ligado, a
sobreposição tenta OpenGL e volta à renderização em CPU, com aviso no terminal,
se a janela ou o contexto OpenGL não puderem ser criados. O desenho transparente
X11 e `SDL_RENDER_DRIVER=software` continuam em CPU. A linha `quadros` do
terminal informa o caminho usado.

## Permissões por sistema

### Linux com Wayland (GNOME, KDE, Hyprland)

O Wayland não permite que um programa veja a tela ou o teclado de outros; o
PixelPointer usa os portais XDG do desktop.
O desenho em Wayland usa a captura autorizada pelo portal e permanece
congelado; transparência sobre conteúdo ao vivo não está implementada nesse
backend.

1. `pixelpointer install-desktop-file`: sem o `.desktop`, o desktop não associa
   permissões e atalhos ao PixelPointer. O pacote `.deb` já instala esse arquivo.
2. `pixelpointer grant` (GNOME): abre uma janela do PixelPointer; pressione
   Enter e clique em **Permitir**. O GNOME só mostra esse diálogo para o
   aplicativo focado, por isso ele não pode ser pedido a partir do terminal.
3. `pixelpointer daemon`: na primeira vez, o desktop mostra os atalhos propostos
   (Ctrl+1 e Ctrl+2) para você confirmar ou trocar. Nas próximas, o vínculo é
   imediato.

Se o desktop não oferece o portal GlobalShortcuts (Sway, GNOME anterior ao 48),
crie atalhos do próprio desktop que executem o comando:

| Desktop | Configuração |
| --- | --- |
| GNOME | Configurações → Teclado → Atalhos personalizados: comando `pixelpointer zoom`, atalho Ctrl+1 |
| KDE Plasma | Configurações do sistema → Atalhos → Adicionar comando: `pixelpointer zoom` |
| Sway | `bindsym Ctrl+1 exec pixelpointer zoom` em `~/.config/sway/config` |

Com o `daemon` em execução, `pixelpointer zoom` só envia o comando pelo socket
local (`$XDG_RUNTIME_DIR/pixelpointer.sock`) e termina em milissegundos.

**Hyprland.** O portal do Hyprland registra os atalhos, mas não associa teclas a
eles. Por isso o `daemon` cria em tempo de execução, pelo socket IPC do
Hyprland, os binds Ctrl+1…Ctrl+6 com o dispatcher `global`, sem alterar seus
arquivos de configuração. Os binds são refeitos a cada recarga da configuração
e removidos quando o daemon termina. Uma tecla que você já usa no Hyprland é
mantida, e o daemon avisa qual ficou de fora. Para associar as teclas você
mesmo, defina `PIXELPOINTER_HYPRLAND_BINDS=0` e use, por exemplo,
`hl.bind("SUPER + ALT + 1", hl.dsp.global("io.github.lzocateli.PixelPointer:zoom"))`
na configuração em Lua ou
`bind = SUPER ALT, 1, global, io.github.lzocateli.PixelPointer:zoom` em
`hyprland.conf`. Os ids são `zoom`, `draw`, `timer`, `livezoom`, `record` e
`snip`; `hyprctl globalshortcuts` lista os registrados.

**Captura por ScreenCast.** Fora do GNOME, com um único monitor, cada Ctrl+1/Ctrl+2 abre uma
sessão do portal ScreenCast, lê um quadro pelo PipeWire (`libpipewire-0.3` do
sistema) e encerra a sessão; o indicador de compartilhamento de tela aparece
apenas durante essa captura. Na primeira vez o desktop pede para escolher e
autorizar o monitor. O *restore token* devolvido pelo portal fica em
`$XDG_STATE_HOME/pixelpointer/screencast-restore-token` (ou
`~/.local/state/...`), com permissão 0600, e evita repetir o diálogo; apague o
arquivo para revogar. Cancelar o diálogo cancela a sobreposição. Com mais de um
monitor, sem PipeWire ou sem o portal ScreenCast, a captura usa o portal
Screenshot. Em compositores wlroots (Sway, Hyprland), o quadro só chega após
alguma mudança na tela; sem ela, a captura usa o Screenshot após 2 s. O terminal
informa o caminho usado e o tempo do portal e do primeiro quadro.

No GNOME (`XDG_CURRENT_DESKTOP` com `GNOME`), a captura usa sempre o portal
Screenshot, autorizado uma vez por `pixelpointer grant`: no GNOME 46 o indicador
de compartilhamento ficava preso após capturas ScreenCast curtas, mesmo sem
sessão ativa. A latência do Screenshot é maior.

Com vários monitores, ScreenCast não é usado silenciosamente para capturar
apenas um deles: o caminho selecionado é Screenshot. Erros D-Bus desse portal
são apresentados como erro de captura controlado, sem exceção não tratada.
Se nenhum caminho estiver disponível para esse cenário, a captura falha;
isso não equivale a suporte multi-monitor validado em todos os desktops.

O nome da fonte acompanha a última captura concluída: se o ScreenCast voltar
a funcionar depois de um fallback, o diagnóstico volta a indicar ScreenCast.
Falha do fallback não informa uma fonte como concluída e cancelamento não
aciona outra captura para contornar a recusa.

**Diagnóstico por etapas.** Os totais `portal` e `primeiro quadro` são
preservados: `portal` cobre criação da sessão, seleção/início do portal e
persistência da autorização; `primeiro quadro` inclui abertura do remoto
PipeWire e leitura/conversão. A mensagem também detalha as durações:

| Campo | Etapa |
| --- | --- |
| `sessao` | Criar a sessão ScreenCast |
| `fontes` | Selecionar fontes de captura |
| `inicio` | Iniciar a sessão; inclui espera pelo consentimento se o portal mostrar diálogo |
| `persistencia` | Tentar salvar a autorização para a próxima captura |
| `remoto` | Abrir a conexão PipeWire |
| `leitura` | Obter e converter o primeiro quadro |
| `restore solicitado` | `sim`/`nao`: foi fornecida uma autorização anterior; nunca mostra seu conteúdo |

Os valores em milissegundos são arredondados independentemente; a soma das
etapas pode diferir dos totais exibidos.

`restore solicitado sim` não comprova que o portal reutilizou a autorização
nem que dispensou o diálogo. Essas medições não incluem consultas iniciais de
capacidades, leitura da autorização, fechamento da sessão ou apresentação da
sobreposição; não são a latência completa do atalho até o quadro visível.
Não compare uma captura com diálogo a outra sem diálogo como se fossem o
mesmo cenário. O diagnóstico não altera consentimento, backend, timeout ou
fallback e não expõe tokens ou conteúdo da tela.

**Consulta de capacidades.** A captura tenta ler `version`,
`AvailableSourceTypes` e `AvailableCursorModes` em uma única chamada
`Properties.GetAll`. Valores não ficam em cache entre capturas. Se `GetAll`
falhar, não for suportado ou devolver propriedades ausentes/tipos inesperados,
a conexão usa as leituras `Get` anteriores, preservando ordem e saídas
antecipadas; uma conexão nova volta a tentar `GetAll`. A primeira sondagem
incompatível custa uma chamada extra, mas não é repetida nessa conexão.
Permissões, consentimento, cursor, persistência e fallback de captura não mudam.

A linha `ScreenCast capacidades: ... ms; consulta GetAll` indica leitura
agrupada; `consulta Get` indica compatibilidade pelas leituras individuais.
Esse tempo separado não faz parte dos totais legados e não é a latência
completa do atalho. Menos consultas não comprova, por si só, melhora perceptível
ou a meta de desempenho no seu desktop.

### Linux com X11

Os atalhos globais usam XGrabKey e não precisam de permissão. Se outra aplicação
já registrou Ctrl+1 ou Ctrl+2, o daemon informa o conflito e não anuncia o atalho
como disponível. Em modo de desenho, um compositor X11 permite anotações
transparentes sobre o conteúdo atual. Ao salvar com Ctrl+S, o aplicativo oculta
a sobreposição, captura o fundo com `XGetImage` e recorta somente o monitor da
sobreposição antes de compor as anotações. Esse fluxo não chama o portal
Screenshot nem exige `pixelpointer grant`. Sem compositor, o aplicativo avisa
e usa uma captura congelada, não transparência ao vivo.

### Execução em segundo plano e encerramento

Esc ou o fechamento da sobreposição encerra somente a sessão visual; o daemon
continua ativo. Use `pixelpointer status` para consultar o estado e
`pixelpointer quit` para encerrar o daemon, inclusive quando uma sobreposição
estiver aberta. O menu da tray oferece **Zoom**, **Desenhar** e **Sair** quando
o SDL e o desktop disponibilizam a tray. Ctrl+C ou SIGTERM também encerra o
daemon. Se a tray estiver indisponível (por exemplo, em desktops sem suporte a
ícones de bandeja), use `status` e `quit`; no GNOME, uma extensão de tray pode
ser necessária.
A mensagem **Tray registrada** confirma o registro no backend, não a exibição
efetiva no painel. O daemon deve permanecer em execução após essa mensagem.

### macOS

Na primeira captura ou ao iniciar o Live Zoom, o macOS pede a permissão de
**Gravação de Tela** em Ajustes do Sistema → Privacidade e Segurança. A versão 1 não é assinada com
Developer ID: o macOS pode pedir a permissão de novo após cada atualização.
Os atalhos globais nativos chegam numa próxima versão; até lá, use
`pixelpointer zoom`, `pixelpointer draw` ou `pixelpointer livezoom` num atalho do
sistema (Atalhos/Automator) ou num utilitário como Raycast. O Live Zoom também
fica disponível pela tray.

### Windows

Não há permissões adicionais. Ctrl+1 e Ctrl+2 são registrados com
`RegisterHotKey`; se outro programa já usa a combinação, o `daemon` informa a
falha.

## Verificar os downloads

```bash
sha256sum --check --ignore-missing SHA256SUMS
gh attestation verify pixelpointer-linux-x64.tar.gz --repo lzocateli/PixelPointer
gh attestation verify pixelpointer-linux-x64.tar.gz --repo lzocateli/PixelPointer \
  --predicate-type https://spdx.dev/Document/v2.2
```

## Atualizar

O PixelPointer só consulta a rede quando você pede ou depois de ativar a
verificação automática; não envia telemetria nem identificadores pessoais.

| Instalação | Como atualizar |
| --- | --- |
| `install.sh` ou `install.ps1` no diretório do usuário | `pixelpointer update install` ou instalação automática opcional |
| `install.sh --global` ou `install.ps1` em sessão elevada | Reexecute o instalador com os mesmos privilégios |
| `.deb` | Baixe o novo `.deb` da release e use `sudo apt install ./pixelpointer-<rid>.deb` |
| Homebrew | `brew upgrade pixelpointer` |
| winget | `winget upgrade lzocateli.PixelPointer` |
| Cópia portátil ou origem desconhecida | Reinstale com `install.sh`/`install.ps1` ou atualize pelo meio usado na instalação |

Os comandos funcionam em qualquer diretório e exigem HTTPS para `api.github.com`
e `github.com`:

```bash
pixelpointer update status            # versão, origem detectada, preferências e atualização preparada
pixelpointer update check             # consulta agora a release estável mais recente
pixelpointer update install           # baixa, valida, prepara e aplica (ou deixa para quando o daemon encerrar)
pixelpointer update apply             # aplica uma atualização já preparada, com o daemon encerrado
pixelpointer update auto-check on     # verificação automática no daemon (padrão: off)
pixelpointer update auto-install on   # instalação automática; exige auto-check on (padrão: off)
```

Resultado esperado de `update install` numa instalação de usuário: mensagens de
download, verificação Sigstore e `selftest`, seguidas de
`PixelPointer atualizado para X.Y.Z` e código 0. Com o daemon em execução, a
mensagem informa que a troca ocorrerá quando ele encerrar. Erros retornam 1;
uso inválido, 2.

- **Origem:** `install.sh` e `install.ps1` gravam `install-receipt.json` ao lado do
  executável. O atualizador só substitui uma instalação com esse recibo, de escopo
  de usuário, gravável pelo usuário atual, sem escrita de grupo ou outros, fora
  dos diretórios do `.deb`, Homebrew e winget e com o processo sem privilégios
  elevados. Nos demais casos, avisa e indica o comando do canal. Instalações
  anteriores a este recurso não têm recibo: reexecute o instalador uma vez.
- **Validação:** a tag vem de `releases/latest` (somente estáveis); o pacote é
  baixado do caminho da tag e precisa ter o tamanho publicado, o SHA-256 do
  `SHA256SUMS` e uma atestação de proveniência Sigstore verificada pelo próprio
  aplicativo: cadeia Fulcio, SCT, SET e prova de inclusão do Rekor, assinatura
  DSSE e identidade do workflow `gw-github-assets.yml` deste repositório, em
  `main` ou numa tag `v*`. Nenhum script remoto é executado e o `gh` não é usado.
- **Staging e troca:** os arquivos ficam em `<pai>/.pixelpointer.update`, no mesmo
  volume da instalação, e a versão nova executa `--version` e `selftest` antes da
  troca. No Linux e no macOS a troca é uma renomeação atômica; no Windows, a versão
  nova conclui a troca depois que o processo anterior encerra. Se a conferência
  falhar depois da troca, a versão anterior é restaurada.
- **Quando aplica:** imediatamente com `update install` ou `update apply` se o
  daemon não estiver em execução; com o daemon, ao sair pela tray, por
  `pixelpointer quit` ou Ctrl+C. Logout e `SIGTERM` não aplicam. Nada é
  reiniciado automaticamente; a próxima abertura do daemon informa o resultado.
- **Automático:** com a verificação automática, o daemon consulta 5 minutos após
  iniciar e depois a cada 24 horas (ou 1 hora após uma falha). Com a instalação
  automática, também baixa e prepara a versão, sem interromper sobreposições,
  gravação ou Live Zoom. Desativar a verificação desativa a instalação. O submenu
  **Atualizações** da tray mostra o status, as duas opções e **Verificar agora**;
  **Instalar automaticamente** fica indisponível quando a origem não permite.
- **Preferências:** `update.json`, ao lado do `settings.json`; o caminho aparece em
  `pixelpointer update status`. O aplicativo grava esse arquivo por troca
  atômica e não sobrescreve um arquivo inválido nem alterado por outro processo.

Limitações: somente o canal estável é consultado; a API anônima do GitHub limita
consultas por IP (HTTP 403 ou 429 resulta em "tente mais tarde"); a confiança do
Sigstore (Fulcio, Rekor v1 e log CT) está embutida no binário, então uma rotação
dessas chaves, a migração da atestação para o Rekor v2 ou uma mudança na
identidade do workflow de release fazem a verificação falhar fechada até que se
atualize pelo instalador. A troca foi validada de ponta a ponta somente no Linux
x64; Windows e macOS ainda não foram validados.

## Desinstalar

Se o daemon estiver em execução, encerre-o primeiro com `pixelpointer quit`.
Depois, remova o PixelPointer pelo mesmo método usado para instalá-lo:

| Instalação | Remoção |
| --- | --- |
| `install.sh` (Linux/macOS, prefixo padrão) | No Linux, execute `pixelpointer uninstall-desktop-file` se registrou a entrada do menu; depois `rm -f -- "$HOME/.local/bin/pixelpointer"` e `rm -r -- "$HOME/.local/lib/pixelpointer"` |
| `install.sh --prefix <dir>` | Remova `<dir>/bin/pixelpointer` e `<dir>/lib/pixelpointer`, substituindo `<dir>` pelo prefixo usado na instalação |
| `install.sh --global` | Remova `/usr/local/bin/pixelpointer` e `/usr/local/lib/pixelpointer` com `sudo`; antes, remova a entrada desktop no Linux pelo binário instalado |
| `install.ps1` | PowerShell: `Remove-Item -LiteralPath "$env:LOCALAPPDATA\Programs\pixelpointer" -Recurse` |
| `.deb` | `sudo apt remove pixelpointer` |
| Homebrew | `brew uninstall pixelpointer` |
| winget | `winget uninstall lzocateli.PixelPointer` |

Se adicionou manualmente a linha de inicialização ao perfil do PowerShell, remova
essa linha de `$PROFILE.CurrentUserAllHosts`. No Linux, se tiver usado
`install-desktop-file`, execute `pixelpointer uninstall-desktop-file` **antes de
remover o executável**, com o mesmo binário e `XDG_DATA_HOME`. O comando remove
somente a entrada e o ícone idênticos aos recursos esperados pela instalação
atual. Se encontrar arquivo modificado, link simbólico ou recurso de outra
versão/localização, recusa a operação e preserva os arquivos para revisão manual.
Não remove diretórios nem capturas PNG. O pacote `.deb` gerencia separadamente os
recursos instalados em `/usr/share`. Se usou o atualizador, remova também, se
existir, o diretório `.pixelpointer.update` ao lado do diretório do aplicativo e,
se quiser, o `update.json` indicado por `pixelpointer update status`.
No GNOME, os atalhos vinculados podem ser
removidos nas Configurações; a permissão de captura, com:

```bash
gdbus call --session --dest org.freedesktop.impl.portal.PermissionStore \
  --object-path /org/freedesktop/impl/portal/PermissionStore \
  --method org.freedesktop.impl.portal.PermissionStore.DeletePermission \
  screenshot screenshot io.github.lzocateli.PixelPointer
```

## Solução de problemas

| Sintoma | Causa provável e solução |
| --- | --- |
| `erro: O portal recusou a solicitação (código 2)` | O portal encerrou a interação sem sucesso; o código sozinho não identifica a causa. No GNOME, teste `grant` com o mesmo executável/pacote usado pelo daemon e confirme o diálogo. Se persistir, registre a sequência e o trecho de diagnóstico de `SNAPSHOT`, sem conteúdo capturado nem tokens |
| Registro do app id falhou | Verifique a entrada desktop com `pixelpointer install-desktop-file` e consulte `pixelpointer probe`; ausência da interface Registry é informada como limitação do portal, não como erro de instalação |
| Atalhos indisponíveis no Wayland | Desktop sem o portal GlobalShortcuts: use um atalho do desktop (tabela acima) |
| A janela abre mas não recebe o teclado | Compositor sem activation token; clique na janela uma vez |
| Daemon aborta após registrar a tray, com `_dbus_check_is_valid_utf8` | Corrigido o tempo de vida dos textos do menu no SDL 3.5.0; use um pacote reconstruído após essa correção. A interrupção do daemon também inutiliza os atalhos registrados |
| Tray registrada, mas ícone ausente no GNOME | Confirme primeiro que `status` responde e o daemon não abortou. A exibição depende do suporte StatusNotifier/AppIndicator do painel; sem ele, use a CLI. O aplicativo não instala extensões |
| Ctrl+S informa destino inválido ou inacessível | Verifique a configuração da pasta de imagens/capturas e suas permissões; o aplicativo não tenta outro destino |
| `selftest falhou` no Linux | glibc anterior a 2.34 ou `libfontconfig` ausente: use Ubuntu 22.04, Debian 12, RHEL 9 ou mais novos e instale `libfontconfig1` |
| Atraso de ~0,5 s ao abrir no Wayland | Custo do portal Screenshot; a captura contínua por PipeWire está planejada para a F2 |

Para relatar um problema, inclua a saída de `pixelpointer probe` e siga o
[suporte](../.github/SUPPORT.md).

### Recuperar depois de um abort do daemon

Um abort nativo pode deixar o socket no disco, embora o processo e os grabs X11
tenham terminado. O próximo daemon recusa esse caminho por segurança; não o
remove automaticamente. Execute `pixelpointer status` e verifique os processos
do seu usuário com o monitor do sistema. Somente depois de confirmar que não há
daemon ativo e que o caminho pertence ao seu usuário, remova **apenas**
`$XDG_RUNTIME_DIR/pixelpointer.sock` (quando `XDG_RUNTIME_DIR` estiver definido)
ou `~/.cache/pixelpointer/run/pixelpointer.sock` (fallback). Não remova diretórios
nem sockets de outras aplicações. Reinicie o daemon pelo pacote corrigido.

## Limitações atuais

- O Live Zoom (Ctrl+4) existe no Windows, macOS (monitor principal) e X11 (lupa em janela). No Wayland é best effort, condicionado a cursor metadata do portal: o GNOME oferece e foi validado; o Sway/wlr testado anuncia `AvailableCursorModes=0x3` e não oferece metadata. DemoType (Ctrl+7) ainda não existe e
  a gravação (Ctrl+5) é só em GIF e ainda não existe no macOS. Veja o
  [plano](plano-implementacao.md).
- Com vários monitores, no X11 e no Windows a sobreposição abre no monitor do
   cursor; no Wayland o compositor escolhe o monitor da janela. A lupa macOS e a
   captura usada por ela cobrem somente o monitor principal.
- macOS sem atalhos globais nativos e sem assinatura na versão 1.

## Roteiro manual de aceite no X11

Use uma sessão **X11 real**, sem `SDL_VIDEODRIVER=dummy`, com conteúdo de teste
sem dados pessoais. O roteiro requer o binário Native AOT linux-x64 da compilação
local (para outra arquitetura, gere o RID correspondente). A partir da raiz do
repositório, gere e valide em containers:

```bash
pwsh ./tools/scripts/Invoke-Validation.ps1 -Aot -Engine podman
pwsh ./tools/scripts/Publish-Aot.ps1 -Rid linux-x64 -Engine podman
pwsh ./tools/scripts/Test-AotPackage.ps1 -Rid linux-x64 -Engine podman
```

Resultado esperado: build e testes aprovados e pacote válido. Os comandos geram
artefatos locais; não instalam o aplicativo no host nem comprovam o fluxo gráfico.
Docker pode substituir Podman com `-Engine docker`.

Na sessão gráfica do usuário, a partir da raiz do repositório, use o pacote
gerado, sem `sudo`:

```bash
./artifacts/publish/linux-x64/pixelpointer probe
./artifacts/publish/linux-x64/pixelpointer daemon
```

1. **Diagnóstico:** `probe` deve identificar X11 e informar se há compositor.
   Ctrl+S e os atalhos X11 não precisam de permissão do portal.
   Falta de Registry não deve recomendar reinstalar a entrada desktop; erro real
   de registro deve continuar distinguível.
2. **Atalhos e captura:** pressione Ctrl+1, anote sobre uma imagem conhecida,
   amplie e feche com Esc. O daemon deve continuar ativo. Compare com
   `./artifacts/publish/linux-x64/pixelpointer zoom` em outro terminal.
   Repita Ctrl+1 e Ctrl+2 nas quatro combinações de CapsLock/NumLock.
3. **Desenho ao vivo:** com compositor, deixe um relógio ou animação visível e
   pressione Ctrl+2. O conteúdo deve continuar se movendo sob os traços, sem
   fundo opaco. W/K devem alternar somente os quadros explicitamente acionados.
   Sem compositor, espere aviso e captura congelada, não transparência.
4. **PNG:** no desenho transparente X11, deixe uma janela de teste visível no
   monitor do cursor, pressione Ctrl+S duas vezes e confira que cada PNG contém
   somente esse monitor, o conteúdo da janela e os traços alinhados. No zoom, o
   PNG deve conter a captura congelada e os traços. Confira a mensagem, os dois
   arquivos distintos e a pasta XDG configurada. Não deve haver solicitação ao
   portal. Com destino sem permissão, espere erro na
   sobreposição e nenhum arquivo em outra pasta.
   Use um usuário sem privilégios para esse teste.
5. **Tray e saída:** abra e feche Zoom/Desenhar pela tray. Use **Sair** com e sem
   sobreposição aberta. Se não houver suporte à tray, confirme o aviso e use
   `./artifacts/publish/linux-x64/pixelpointer quit` em outro terminal.
   Consulte `status` antes e depois; após sair, o retorno deve ser 1 e nenhum
   daemon deve permanecer.
6. **Instância única e reinício:** com o daemon ativo, execute `daemon` em outro
   terminal. Ele deve falhar sem afetar a primeira instância. Encerre a primeira
   e reinicie; os atalhos devem voltar sem grabs residuais.
7. **Menu sem terminal:** encerre o daemon, execute `install-desktop-file` pelo
   mesmo binário e abra **PixelPointer** no menu de aplicativos. Confirme ícone,
   Ctrl+S com feedback visível e saída pela tray/CLI, sem terminal aberto.
   Se houver conflito com uma entrada existente, preserve-a e revise a mensagem;
   não apague arquivos para forçar a instalação. Para desfazer apenas essa
   integração, execute `uninstall-desktop-file` pelo mesmo binário.
8. **Conflitos e monitores:** em uma sessão de teste, reserve Ctrl+1 para outro
   aplicativo antes de iniciar o daemon; confirme o conflito e que Ctrl+2 ainda
   funciona, se livre. Repita captura, alinhamento dos traços e salvamento com
   monitores de escalas/resoluções diferentes e posições negativas.

Registre SO, arquitetura, desktop/compositor, versão do PixelPointer, escala,
monitores e resultado de cada etapa; não publique capturas sensíveis, tokens ou
logs integrais. Compositor, tray, atalhos físicos e múltiplos monitores ainda
dependem desse aceite manual; SDL dummy não os valida.
