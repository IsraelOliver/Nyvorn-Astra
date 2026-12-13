# Relatório de entrega e matriz de cobertura

Astra foi escrita a partir do diretório vazio. A consulta à cópia local de IsraelOliver/Nyvorn limitou-se à revisão, origem, localização dos gráficos e licenças, PNGs e referências visuais. Não consultei código, shaders, testes ou documentação de arquitetura do original. Não houve importação de regras ou de scripts. O repositório de referência permaneceu intacto. A Bíblia V2 foi identificada como a referência narrativa. Não implementei o arco futuro.

Examinei individualmente Docs/Images/nyvorn-superficie.png, Docs/Images/nyvorn-cavernas.png e a imagem de referência cave 1.png. Considerei o enquadramento amplo, Ekko com cerca de três blocos de altura, fundo montanhoso, contraste das paredes e predomínio de luz quente localizada. A busca externa por [KYORA](https://store.steampowered.com/app/3337850/) foi exclusivamente visual. Não recebi outra série de capturas de gameplay separada. A comparação qualitativa não estabelece paridade nem aprovação artística.

## Integração arquitetural

| Etapa | Investigação, integração e decisão | Verificação e limites |
|---|---|---|
| 0–1 | Diretório vazio, SDK 8.0.133, DesktopGL em cache e PNGs. Projeto novo, Actor e World para separar desenho e colisão. | Janela Linux e leitura de atlas reais, travessia horizontal, salto e pouso. |
| 2 | Terrain preenche World. Session.Edit centraliza coleta, estoque, distância, ocupação e camadas. | Seeds 71 e 72, árvore, parede, bloco e rejeição sobre Ekko. Não há prova para todas as seeds. |
| 3 | Lighting usa a mesma geometria de colisão. View compõe no GPU e reutiliza o campo. | Corrigi linhas magenta dos módulos e texturas repetidas. A combinação inicial pelo maior valor perdeu a contribuição da segunda tocha. Troquei por união limitada e reinspecionei as cenas. Há aproximações em cantos e fachadas. |
| 4 | Combat reutiliza Actor para IA e jogador. Craft compartilha receitas e quantidades com Hud. | Ferramenta, bancada, porta, plataforma, combate e recompensa. Um inimigo básico. |
| 5 | Environment reutiliza as grades e Occupied. | Queda livre e bloqueada, água liberada, umidade e conservação. Sem fluido contínuo. |
| 6 | Tissue registra estado e sinal na mesma topologia consultada pela apresentação. | Pulso, ativação, alteração por mineração, morte e viagem em cenário controlado. As fibras ficaram menos pontilhadas após revisão visual. |
| 7 | Desktop e Saves preservam a mesma Session. Testes de entrada percorrem o mesmo tratamento de teclas. | Criação, perfis, pausa, inventário, ajuda, retorno, morte, arquivo inválido e carga em outro processo. |
| 8 | Audit conduz as regras de jogo existentes. Desktop.Diagnostics isola entrada sintética e medição. | Compilação Release sem erros ou avisos. Executável local dependente do runtime. Sem publicação e sem commits. |

## Cobertura

| Área | Estado | Evidência ou pendência |
|---|---|---|
| Mundo por seed, continuidade, terreno e cavernas | Implementado e testado | Superfície, árvores, materiais, paredes, túneis e escavação. Variação por profundidade ainda limitada. |
| Ekko e combate | Implementado em nível básico | Aceleração, salto, esquiva, golpes, IA, vida, reação, morte e retorno. Conjunto parcial de animações. |
| Inventário, crafting, estruturas | Implementado em nível básico | Pilhas por tipo, nove atalhos, dez receitas, níveis de ferramenta, portas de três células e plataformas. Mesa e cadeira decorativas. Bancada e forno habilitam receitas. Móveis grandes ocupam uma âncora e podem se sobrepor. Nem toda receita foi exercitada. |
| Iluminação e atmosfera | Implementado e inspecionado | Dia, noite, duas luas, parallax, chuva e eclipse periódico. Oclusão discretizada, clima simples, sem simulação meteorológica. |
| Ambiente | Parcial | Areia e água por tile, umidade e grama locais. Sem pressão, volumes fracionários ou simulação distante. |
| Tissue | Parcial | Rede, revelação, dano, memória numérica, fluxo, mutação, hubs e viagem. Sem restauração avançada ou corrupção global. |
| Interface e jogador | Parcial | Três perfis fixos de Ekko. Estado por mundo. Sem editor de personagem, remapeamento ou preferências persistentes. Minimapa local. |
| Persistência | Implementada e testada | Arquivo integral por perfil e seed. Sem salvamento incremental ou migrações. Estado interno ainda exposto em campos serializáveis. |
| Ausentes | Fora da primeira versão | Abertura incorpórea, campanha, chefes, áudio, poderes cósmicos e outros planetas. |
| Não validado | Pendente | Windows, controle físico por pessoa, sessões longas, todas as receitas e seeds, paridade completa, direitos de redistribuição e estabilidade a 60 FPS. |

## Auditoria funcional e visual

Os arquivos de evidência ficam na pasta local ignorada pelo Git. test.log e ui.log registram os testes. A sequência de audit.log é uma sessão automatizada por chamadas às operações reais da simulação. Avança passos sem aguardar o relógio da parede. O teste de interface usa estados sintéticos de teclado. Nenhum dos dois equivale a uma partida manual.

Na seed 71, Ekko caminhou à direita, voltou, coletou árvores e cogumelos, fabricou uma picareta, uma bancada, tochas e porta, minerou, ergueu um abrigo e esperou a noite. Para enfrentar os inimigos que se agruparam à esquerda foi aberta a parede desse lado. A descida deixou a passagem vulnerável em uma tentativa. Na execução final, as plataformas foram recolocadas após descer. Ekko ativou um hub, chegou à caverna, soltou areia coletada, colocou três tochas e emitiu outro pulso. O arquivo journey.astra foi salvo e a aplicação encerrou após as cenas auxiliares.

O processo seguinte verificou teto, bancada, tocha, escavação, hub, profundidade, nível da ferramenta e noite. Os arquivos tissue.png e reloaded.png foram idênticos em SHA-256, com valor 3c463c35647f31d9c919260e0a1d10edd8194b8b436f719b559213ea29f255af. O teste de arquivo inválido confirmou preservação do conteúdo existente.

* A sessão gerou day, entry, shelter, inventory, rain, night, combat, network, single, overlap e tissue em PNG.
* Os cenários controlados complementares geraram eclipse, materials, settled, barrier, closed, vertical, mixed, blocked, lateral, reopened e camera. Usam o mesmo renderizador com condições montadas para isolar os efeitos. O eclipse foi posicionado por avanço direto do relógio. Os cenários de iluminação foram inspecionados após a revisão.
* A captura do HUD inicial hud.png remonta à primeira inspeção. As imagens day e night representam o estado revisado.

## Desempenho observado

Linux, Intel Core i3-8130U, controlador Intel UHD 620 listado pelo sistema, MonoGame DesktopGL Release. A GPU efetivamente escolhida pelo driver não foi consultada. Janela 1920 × 1080, alvo 640 × 360. O ensaio percorre a superfície da seed 71 com câmera, HUD e minimapa. Usa 30 intervalos de aquecimento e 300 intervalos entre chamadas a Draw, com um passo de simulação por quadro no ensaio. Não mede tempo isolado de GPU nem apresentação física no monitor.

A primeira medição com janela deu 57,17 FPS e pior intervalo de 49,69 ms. Após trocar milhares de desenhos de mapa por uma textura e omitir tiles sem luz, a última execução registrou **57,70 FPS**, mediana de **16,68 ms**, p95 de **24,13 ms**, máximo de **34,74 ms** e RSS de **129 MiB**. A variação entre execuções impede atribuir ganhos precisos. A meta de 60 FPS estáveis continua aberta.

Na última auditoria, criação da sessão em 25,41 ms, gravação com validação do arquivo anterior em 186,39 ms e abertura em novo processo em 147,93 ms. São amostras únicas com custos de inicialização. Não isolei custos de edições, luz, ambiente e multidões. O salvamento síncrono pode pausar brevemente a interação.
