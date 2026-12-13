# Diretrizes permanentes de arquitetura e engenharia de software

## 1. Filosofia de desenvolvimento

O projeto deverá priorizar código simples, legível, sustentável, testável e preparado para expansão gradual.

A arquitetura deve evoluir junto com as necessidades reais do jogo, evitando tanto soluções improvisadas quanto estruturas excessivamente complexas.

Princípios fundamentais:

- KISS: manter as soluções simples.
- DRY: evitar duplicação de regras e comportamentos.
- YAGNI: não implementar funcionalidades antes que sejam necessárias.
- SRP: atribuir responsabilidades claras aos componentes.
- SoC: separar responsabilidades distintas.
- Preferir composição quando apropriado.
- Priorizar configurações orientadas a dados quando houver conteúdo reutilizável.

Esses princípios são ferramentas de engenharia, não dogmas. Sua aplicação deve produzir código mais compreensível e funcional.

## 2. Investigar antes de implementar

Antes de desenvolver qualquer funcionalidade:

- Inspecionar o código-fonte existente.
- Compreender a arquitetura atual.
- Identificar os componentes envolvidos.
- Verificar se a funcionalidade já existe total ou parcialmente.
- Identificar possibilidades de reutilização.
- Compreender os impactos sobre os demais sistemas.

Não utilizar somente a documentação como substituto da inspeção do código.

Não presumir que um sistema precisa ser criado antes de verificar sua existência.

## 3. Planejar a integração

Antes de escrever código, determinar:

- Onde a funcionalidade deverá ser implementada.
- Quais componentes existentes podem ser reutilizados.
- Quais componentes precisam ser modificados.
- Se novos arquivos ou sistemas são realmente necessários.
- Quais responsabilidades deverão permanecer separadas.
- Quais testes serão necessários.

O planejamento deverá ser proporcional à complexidade da tarefa.

Alterações simples não devem exigir processos excessivamente burocráticos.

## 4. Reutilização antes da criação

Seguir esta ordem de preferência:

1. Reutilizar um componente existente.
2. Estender um componente existente, respeitando sua responsabilidade.
3. Extrair lógica compartilhada quando houver duplicação real.
4. Criar um novo componente quando as alternativas anteriores forem inadequadas.

Não forçar reutilização quando isso comprometer a separação de responsabilidades.

Todo novo sistema deverá possuir uma justificativa técnica concreta.

## 5. Simplicidade arquitetural

Não é permitido:

- Criar sistemas paralelos para funcionalidades existentes.
- Duplicar regras de negócio.
- Introduzir abstrações sem necessidade demonstrada.
- Criar interfaces, factories, managers ou serviços apenas por convenção.
- Adicionar frameworks ou dependências quando os recursos existentes forem suficientes.
- Antecipar sistemas complexos para funcionalidades hipotéticas.
- Contornar problemas estruturais acumulando novas camadas de código.
- Concentrar responsabilidades incompatíveis em um único componente.
- Realizar grandes refatorações fora do escopo autorizado.

Simplicidade não significa utilizar a menor quantidade possível de arquivos.

Criar um componente independente é adequado quando ele representa uma responsabilidade real.

## 6. Separação de responsabilidades

Manter fronteiras claras entre:

- Regras do jogo.
- Simulação.
- Apresentação gráfica.
- Interface.
- Entrada do jogador.
- Áudio.
- Persistência.
- Ferramentas de desenvolvimento.
- Diagnósticos.

As regras fundamentais do jogo não devem depender de detalhes da interface, renderização ou dispositivos de entrada.

A apresentação representa os resultados da simulação, sem reproduzir ou modificar suas regras por conta própria.

Ferramentas de desenvolvimento devem reutilizar os sistemas reais do jogo.

## 7. Fonte única de verdade

Cada regra ou informação deverá possuir uma origem claramente identificável.

Exemplos:

- O cálculo de dano pertence ao sistema de combate.
- A colisão pertence ao sistema de geometria e movimentação.
- Os atributos pertencem às definições e estados das entidades.
- As preferências do jogador pertencem ao sistema de configurações.
- A interface apresenta informações dos sistemas responsáveis.
- Os efeitos audiovisuais respondem aos acontecimentos reais da simulação.

Não manter cópias independentes da mesma regra em sistemas diferentes.

Não recalcular informações que já são fornecidas pelo componente responsável.

## 8. Encapsulamento de estados

Cada componente deve conhecer apenas as informações necessárias para cumprir sua responsabilidade.

Proteger o estado interno contra modificações indevidas.

Sempre que adequado:

- Expor informações somente para leitura.
- Utilizar operações explícitas para modificações.
- Validar mudanças antes de aplicá-las.
- Evitar exposição desnecessária de coleções mutáveis.
- Definir claramente quem possui autoridade para modificar cada estado.

Nenhum componente deverá assumir responsabilidades de outro apenas por conveniência.

## 9. Direção das dependências

Manter dependências claras e previsíveis.

Evitar dependências circulares e acoplamento desnecessário entre sistemas.

Componentes de apresentação poderão depender das regras do jogo, mas as regras fundamentais não deverão depender da apresentação.

Não utilizar variáveis globais, singletons ou eventos globais como solução automática para comunicação entre componentes.

Escolher o mecanismo de comunicação mais simples que preserve as responsabilidades envolvidas.

## 10. Coordenação e execução

Distinguir os componentes que coordenam operações daqueles que executam funcionalidades.

O coordenador principal da aplicação deverá organizar o ciclo de execução e delegar responsabilidades aos sistemas apropriados.

Não transformar a classe principal do jogo em um componente responsável por toda a lógica, interface, áudio, física, entidades e persistência.

A extração de responsabilidades deverá ocorrer quando houver necessidade concreta, evitando fragmentação artificial.

## 11. Arquitetura orientada a dados

Sempre que diferentes conteúdos compartilharem o mesmo comportamento, priorizar definições configuráveis.

Exemplos:

- Personagens.
- Criaturas.
- Habilidades.
- Armas.
- Itens.
- Recursos.
- Mapas.
- Atributos.
- Efeitos audiovisuais.

Evitar criar uma classe exclusiva para cada conteúdo quando um comportamento compartilhado for suficiente.

Separar:

- Identidade e definição compartilhada.
- Instância individual.
- Estado temporário.
- Comportamento.
- Recursos de apresentação.

Validar referências, identificadores, valores e recursos durante o carregamento.

Não criar um editor completo ou sistema universal de configuração antes que exista uma necessidade real.

## 12. Composição de comportamentos

Priorizar a combinação de comportamentos reutilizáveis em vez de hierarquias extensas de herança.

Entidades diferentes poderão utilizar os mesmos mecanismos com parâmetros distintos.

Não utilizar verificações específicas por nome ou identificador para determinar comportamentos que poderiam ser representados por dados.

Introduzir novos comportamentos somente quando os existentes não forem suficientes.

## 13. Ciclo de vida dos componentes

Todo sistema que mantém estado ou recursos deverá possuir responsabilidades claras relacionadas a:

- Inicialização.
- Entrada em funcionamento.
- Atualização.
- Pausa.
- Retomada.
- Reinício.
- Encerramento.
- Descarte de recursos.

Distinguir recursos compartilhados de recursos pertencentes a uma sessão ou componente específico.

Não destruir e recriar recursos desnecessariamente.

Garantir que mudanças de estado não deixem comandos, efeitos, sons ou operações residuais.

## 14. Navegação e estados da aplicação

Separar os estados da aplicação dos estados internos das entidades e da simulação.

Quando houver necessidade de interfaces sobrepostas, considerar uma máquina de estados baseada em pilha.

Uma implementação em pilha poderá utilizar:

- Push: adicionar um estado.
- Pop: remover o estado superior.
- Replace: substituir o estado superior.
- Clear: encerrar os estados existentes.

Definir explicitamente:

- Propagação de entrada.
- Propagação de atualização.
- Propagação de desenho.
- Bloqueio de estados inferiores.
- Preservação de estados cobertos.
- Ciclo de vida dos recursos.
- Aplicação segura de transições.

Não implementar um framework genérico de cenas quando uma estrutura concreta e pequena for suficiente.

## 15. Consistência da simulação

Manter uma única implementação das regras fundamentais do jogo.

Controles manuais, inteligência artificial, ferramentas de diagnóstico e simuladores deverão utilizar os mesmos mecanismos de execução sempre que aplicável.

A inteligência artificial deve escolher ações, não substituir as regras que as executam.

Separar acontecimentos reais da simulação de efeitos exclusivamente decorativos.

Quando necessário para testes e reprodução de resultados, utilizar atualizações controladas e geradores aleatórios com sementes explícitas.

Não introduzir sistemas paralelos de física, combate ou movimentação apenas para ferramentas de desenvolvimento.

## 16. Recursos externos e substituíveis

Priorizar recursos externos substituíveis quando adequado:

- Sprites.
- Texturas.
- Sons.
- Músicas.
- Fontes.
- Elementos de interface.
- Configurações.
- Mapas.

Não vincular desnecessariamente a identidade de uma entidade ao formato, dimensão ou origem de seus recursos gráficos.

Documentar os contratos necessários para substituição de recursos.

Validar arquivos carregados e fornecer mensagens claras quando forem inválidos ou estiverem ausentes.

Registrar procedência, autoria, licenças e revisões de recursos externos.

## 17. Configuração e persistência

Distinguir:

- Dados canônicos do jogo.
- Preferências pessoais do jogador.
- Configurações experimentais de desenvolvimento.
- Argumentos de inicialização.
- Estados de sessões salvas, quando existirem.

Não misturar preferências pessoais com arquivos canônicos versionados.

Validar dados antes de carregá-los ou aplicá-los.

Preservar arquivos pessoais incompatíveis ou inválidos.

Não realizar migrações, substituições ou exclusões silenciosas.

Operações permanentes devem possuir comportamento explícito e previsível.

## 18. Portabilidade

Manter uma única base de código para as plataformas suportadas.

Evitar APIs específicas de plataforma nas regras fundamentais do jogo.

Utilizar caminhos portáveis e respeitar a grafia exata dos arquivos.

Justificar dependências específicas de sistema operacional.

Distinguir claramente:

- Compilação bem-sucedida.
- Publicação bem-sucedida.
- Execução nativa.
- Validação visual e funcional.

Não declarar compatibilidade validada em uma plataforma que não foi efetivamente testada.

## 19. Testes e validação

Toda implementação deverá possuir validação proporcional ao seu impacto.

Durante o desenvolvimento:

- Executar testes pertinentes.
- Acrescentar casos que protejam o novo comportamento.
- Verificar possíveis regressões nos sistemas afetados.
- Compilar o projeto.

Nos marcos relevantes:

- Executar regressão completa.
- Validar integrações.
- Publicar as plataformas necessárias.
- Realizar avaliação funcional e visual.

Não alterar testes ou resultados históricos apenas para esconder regressões.

Mudanças legítimas de comportamento devem ser identificadas e justificadas.

Não inventar evidências, resultados ou aprovações.

## 20. Revisão após implementação

Após cada tarefa:

- Revisar os arquivos alterados.
- Identificar duplicações introduzidas.
- Verificar responsabilidades.
- Identificar código que perdeu sua utilidade.
- Confirmar que a integração respeita a arquitetura.
- Executar os testes pertinentes.
- Registrar limitações encontradas.

Não remover código funcional nem realizar refatorações amplas sem justificativa e autorização.

## 21. Dívida técnica

Limitações arquiteturais identificadas deverão ser documentadas.

Não corrigir antecipadamente toda limitação encontrada.

Avaliar:

- Impacto atual.
- Risco de regressão.
- Necessidade concreta.
- Custo da alteração.
- Momento adequado para resolução.

Não acumular remendos permanentes para evitar corrigir um problema estrutural quando sua correção se tornar necessária.

## 22. Desenvolvimento incremental

Dividir funcionalidades complexas em etapas pequenas, verificáveis e com objetivos definidos.

Cada etapa deverá possuir:

- Objetivo.
- Escopo.
- Restrições.
- Critérios de validação.
- Entrega verificável.

Preservar funcionalidades aprovadas.

Não antecipar etapas futuras sem autorização.

Evitar implementar simultaneamente diversos sistemas que dificultem a identificação da origem de erros.

## 23. Versionamento e segurança do trabalho

Preservar alterações existentes do responsável.

Não executar automaticamente:

- Commits.
- Pushes.
- Force push.
- Exclusão de branches.
- Reescrita de histórico.
- Reset destrutivo.
- Exclusão de arquivos importantes.
- Instalação ou remoção de ferramentas globais.

Essas operações exigem autorização quando aplicáveis.

Versionar os insumos necessários ao desenvolvimento, compilação, execução e compreensão do projeto.

Manter fora do versionamento, por padrão:

- Executáveis.
- Capturas.
- Vídeos.
- Logs.
- Caches.
- Backups.
- Evidências reproduzíveis.
- Preferências pessoais.

Preservar código, testes, recursos necessários, scripts, configurações canônicas, manifestos, créditos e licenças.

## 24. Documentação

Manter responsabilidades distintas entre os documentos:

- AGENTS.md: regras permanentes de desenvolvimento.
- ARCHITECTURE.md: arquitetura efetivamente implementada.
- ROADMAP.md: planejamento e etapas futuras.
- CHANGELOG.md: alterações relevantes entre versões.
- README.md: apresentação e instruções de execução.
- Relatórios técnicos: histórico das implementações e decisões.

Não transformar as regras permanentes em um histórico de tarefas antigas.

Atualizar a documentação diretamente afetada, sem duplicar informações desnecessariamente.

## 25. Relatório de implementação

Cada etapa relevante deverá apresentar um relatório proporcional à sua complexidade.

Incluir uma seção denominada Integração arquitetural, contendo:

- Sistemas investigados.
- Componentes reutilizados.
- Componentes modificados.
- Novos componentes e suas justificativas.
- Duplicações evitadas.
- Decisões arquiteturais.
- Resultados dos testes.
- Limitações e pendências.

Relatórios devem ser objetivos e acompanhados apenas das evidências necessárias.

## Princípio fundamental

Primeiro compreender.

Depois planejar.

Somente então implementar.

O objetivo não é apenas produzir código funcional, mas construir um projeto coerente, compreensível e sustentável, capaz de evoluir continuamente sem exigir reconstruções desnecessárias.

## Independência de Ny’vorn
Aplicam-se integralmente as diretrizes 22.1 a 22.25 do pedido, organizadas acima de 1 a 25. Do original consultar apenas recursos gráficos, metadados visuais, autoria, licenças e capturas artísticas. Nunca consultar nem importar código, shaders, regras, documentação técnica, testes ou scripts. Não publicar, instalar ferramentas globais nem realizar commits automáticos.
