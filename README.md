# Ny’vorn — Echoes of the Hollow Star

Astra é uma implementação independente do sandbox de Elyra. Esta entrega local usa C# 12, .NET 8 e MonoGame DesktopGL 3.8.4.1. A validação disponível é Linux x64.

## Jogar

Abra um terminal na pasta Nyvorn-Astra. A versão compilada requer o runtime .NET 8 e uma sessão gráfica com OpenGL.

```bash
./bin/Release/net8.0/Astra
```

Para reconstruir com o SDK 8 e a dependência disponível no NuGet ou em cache, use `dotnet restore`, `dotnet build -c Release --no-restore` e `dotnet run -c Release --no-build`. Execute sempre da mesma pasta. Os mundos ficam em `saves/` relativo ao diretório de trabalho.

## Primeiros minutos

Tab alterna três perfis de Ekko. Esquerda e direita ajustam a seed e Espaço sorteia outra. Pressione **N** para criar Elyra. Para retomar, escolha o mundo com cima ou baixo e pressione Enter. A mesma combinação de perfil e seed identifica um único arquivo.

Na seed 71, colete a madeira clicando na **base** das árvores próximas. Use I e Enter para criar a picareta de madeira. Crie a bancada na receita seguinte e coloque-a com o botão direito. Fique perto dela para fazer uma porta e a próxima ferramenta. LV no HUD indica o nível da picareta equipada automaticamente. As ferramentas desbloqueiam pedra e ferro. O forno permite a última melhoria.

Caminhe à direita para procurar a entrada natural. Leve tochas e plataformas. Ao escavar para baixo, abra pelo menos duas colunas. Pressione R ao se aproximar da primeira faixa da rede, cerca de 10 a 20 blocos abaixo da superfície inicial. O pulso revela o Tissue e ativa um hub próximo. Cave uma área de chegada com piso estável antes de tentar viajar. A mineração pode reduzir ou interromper a condução.

| Entrada | Ação |
|---|---|
| A ou D, Espaço, Shift esquerdo | Mover, pular, esquivar |
| S | Descer por plataforma |
| F | Golpear na direção de Ekko |
| Mouse esquerdo, direito | Extrair, construir ou alternar porta |
| B | Alternar primeiro plano e parede de fundo |
| 1 a 9 ou roda | Selecionar na barra |
| I, A/D, W/S, Enter | Inventário, item, receita, fabricar |
| R e T | Pulso e viagem ao próximo hub ativo acessível |
| H, M, F11 | Ajuda, minimapa, tela cheia |
| Esc, F5, Q em pausa | Pausar ou retornar, salvar, salvar e voltar ao menu |
| Enter após morrer | Renascimento |

## Verificação

Execute da raiz, na ordem abaixo. Os diagnósticos usam somente arquivos em `evidence/`. As capturas são do alvo de renderização de 640 × 360, antes da ampliação por vizinho mais próximo. A execução gráfica requer uma tela disponível.

```bash
bin/Release/net8.0/Astra --test
bin/Release/net8.0/Astra --ui
bin/Release/net8.0/Astra --audit
bin/Release/net8.0/Astra --reload
bin/Release/net8.0/Astra --bench
```

A auditoria escreve journey.astra. O processo seguinte verifica o arquivo e gera reloaded.png. Consulte [RELATORIO.md](RELATORIO.md) para os resultados, [ARCHITECTURE.md](ARCHITECTURE.md) para o desenho atual e [ASSETS.md](ASSETS.md) para a procedência. Não redistribua o pacote sem verificar os direitos dos gráficos.
