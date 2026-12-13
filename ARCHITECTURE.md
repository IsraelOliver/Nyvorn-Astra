# Arquitetura de Astra

Program escolhe o jogo ou o teste sem GPU. Desktop coordena MonoGame, teclado e mouse, alterna entre Menu, Play, Bag, Help, Pause e Dead e mantém uma Session enquanto o mundo está aberto. Apenas Play avança a simulação. As telas de jogo usam a mesma cena de fundo e suspendem entradas incompatíveis. Desktop.Diagnostics executa testes de interface e medição. Não há pilha de cenas porque a interface só precisa de uma sobreposição de cada vez.

## Dados e regras

* World representa 768 × 224 células de 8 pixels. At normaliza a coluna e Delta calcula a menor distância na circunferência. Front e Wall distinguem colisão e fundo. Set atualiza a revisão de oclusão e fontes. Terrain constrói as duas grades por semente com ondas periódicas, escavações conectadas e bolsões de material. Não há streaming.
* Session reúne os dados serializáveis. As partes de Session separam edição e passo fixo de 60 Hz, relógio, combate, fabricação, ambiente e rede. Actor usa subpassos e a mesma geometria para Ekko e inimigos. Combat controla acertos e recompensas. O nível da ferramenta afeta velocidade, acesso e dano. Craft usa receitas de Content/recipes.json, IDs numéricos de Tile e nível de melhoria. O índice zero indica ausência de estação ou de produto físico.
* Environment visita uma janela de 97 × 60 a cada seis passos e vegetação a cada segundo. Os materiais trocam células e a água busca uma saída próxima. Umidade é um byte por célula. Time deriva iluminação, chuva e eclipse do passo salvo. O dia dura 21.600 passos.
* Tissue representa presença por chave espacial, com vizinhança de oito direções. A cada cinco passos um conjunto temporário guarda o máximo recebido por destino antes de aplicar o novo sinal. Fluxo determina perda por passo. Mutação e dano aumentam a atenuação. Vitalidade zero interrompe transmissão e viagem. Memory registra a história local. A interface lê essa mesma rede.
* Saves grava cabeçalho ASTRA01, SHA-256 e JSON UTF-8 da sessão completa. Antes de trocar o destino, valida a sessão e qualquer arquivo anterior, grava um temporário adjacente e força a descarga. O checksum detecta corrupção acidental. Não há migração automática. Preferências de tela e mapa duram a execução.

## Apresentação

View é dona das texturas, SpriteBatch e alvo de 640 × 360. Hud desenha menus, inventário, radar e a percepção do Tissue após a composição. O minimapa usa uma textura de 103 × 51. A câmera arredonda a posição em pixels. O atlas de cada PNG usa o nome base como chave única. ASSETS.md registra dimensões. Personagens usam frames de 32 × 32, terreno de 8 × 8 com separadores de 1 pixel, copa de 42 × 41 e tronco de 8 × 10. Os três planos de fundo de 512 × 256 repetem na horizontal. Substituições precisam preservar as regiões lidas em View e Hud.

Lighting mantém uma janela com margem de 120 × 86. A varredura vertical consulta inclusive o teto fora da tela. Um percurso por vizinhos permite luz indireta com perda por distância, impede diagonais por cantos sólidos e termina na superfície do bloco. As fontes quentes são calculadas individualmente e combinadas por energia limitada. A geometria só é recalculada por revisão, troca de mundo ou deslocamento além da margem de cinco células. A textura de luz usa interpolação linear e mistura multiplicativa de hardware. A cena e os sprites usam amostragem pontual. Não foi necessário HLSL próprio.
