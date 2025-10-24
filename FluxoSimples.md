# Fluxo Simples – Guia Detalhado (Cena `FormulasSimples.unity`)

Este roteiro descreve como montar, no Unity Editor, uma experiencia minima focada no enigma `P -> Q, P |- Q`. Ele parte das estruturas ja usadas em **Agent.md** e **Phase2a_Plan.md**, mas limita-se a um unico fluxo para que voce corrija o problema dos totems sem `Item Data` e tenha um portal logico funcional. Nesta versao, vamos representar `P` pelo totem `TotemCoruja.prefab` (coruja) e `Q` pelo totem `TotemEsqueleto.prefab` (esqueleto), reaproveitando os assets existentes.

---

## 0. Antes de Começar
- Abra o projeto no Unity, carregue a cena `Assets/Scenes/FormulasSimples.unity`.
- Verifique no Console se há erros além de `TotemController ... Nenhum ItemData ...`. Este guia cuida desse aviso.
- Confirme que o modo de serialização de cenas está em *Force Text* (`Edit → Project Settings → Editor → Asset Serialization`), para facilitar versionamento.

---

## 1. Ajustar os Totems (Resolver o erro de Item Data)

### 1.1 Localizar os ScriptableObjects de Totem
1. Abra `Assets/ScriptableObjects/Totens/`.  
2. Confirme que os assets `TotemCorujaData.asset` e `TotemEsqueleto.asset` estao presentes; eles serao usados como representantes de `P` (coruja) e `Q` (esqueleto).  
3. No Inspector, revise se `trueTotemSprite`, `falseTotemSprite` e os icones de UI estao preenchidos. Aproveite para ajustar `gameObjectName` ou as descricoes caso queira que o codinome P/Q apareca na UI.  
4. Caso algum asset falte, duplique um totem existente (`Create > Items > Totem`) e configure-o com os sprites adequados antes de prosseguir.

### 1.2 Atualizar os prefabs dos Totens
1. Abra `Assets/Prefabs/Totens/`.  
2. Para cada prefab reutilizado (`TotemCoruja.prefab` para P, `TotemEsqueleto.prefab` para Q):  
   - Selecione o prefab -> Inspector -> componente `TotemController`.  
   - Confirme que o campo `Item Data` aponta para `TotemCorujaData.asset` ou `TotemEsqueleto.asset`, conforme o totem.  
   - Ajuste `Is True In World` conforme o estado inicial desejado (True/False).  
   - Clique em `Overrides -> Apply All` para garantir que o prefab salve as alteracoes.

### 1.3 Atualizar instâncias na cena
1. Se o prefab já estava colocado na cena antes de corrigir o Item Data, selecione o GameObject na Hierarchy.  
2. Confirme se o campo `Item Data` no `TotemController` não está vazio (ele deve puxar automaticamente do prefab; caso contrário, arraste manualmente o `TotemData`).  
3. Renomeie os objetos para facilitar ("TotemCoruja_true_spawn", "TotemEsqueleto_false_spawn").

> **Resultado esperado:** ao dar Play, o Console não terá mais o erro de `Nenhum ItemData ...`, e os totems mudarão de sprite conforme `Is True In World`.

---

## 2. Revisar Estruturas Auxiliares (Alavanca e Placas de Pressão)

Embora o fluxo simples não dependa diretamente do sistema de alavanca ou do `GroundOfTruth`, é útil garantir que eles funcionem caso você reutilize a cena.

### 2.1 Alavanca (`AlavancaController.cs`)
- Verifique o objeto com `AlavancaController` na cena.
- Confirme se há `Collider2D` configurado como Trigger e se os sprites de estados (ativado/desativado) estão atribuídos no Inspector.
- Se a alavanca for disparar outro objeto (porta, luz), certifique-se de configurar o evento ou `Dynamic Structure Manager` conforme a lógica existente.

### 2.2 Placas de pressão (`GroundOfTruth.cs` / `PressurePlate.cs`)
- Se houver um objeto `GroundOfTruth`, abra no Inspector:
  - `Operator Type`: escolha `AND` ou outro operador se quiser treinar combinações.
  - `PressurePlate Prefab`: certifique-se de apontar para `Assets/Prefabs/Structures/PressurePlate.prefab`.
  - `Padding`: ajuste a distância entre placas.
- As placas criadas usam `PressurePlate.cs`; verifique se os sprites `true/false` estão definidos no prefab.
- Se não for usar essa estrutura no fluxo P→Q, deixe desativada ou remova da cena para evitar confusão.

---

## 3. Montar o Fluxo `P -> Q, P |- Q`

### 3.1 Organizacao basica
1. Crie um GameObject vazio `LogicFlow_Root` na Hierarchy para agrupar tudo.
2. Sob ele, adicione:
   - `TotemSpawn_Coruja` (spawn do totem da coruja, que representa P verdadeiro).
   - `TotemSpawn_Esqueleto` (opcional, caso queira oferecer Q diretamente).
   - `NegationTunnel`.
   - `Portal_Coruja_para_Esqueleto` (porta intermediaria).
   - `LogicPortal_End`.

### 3.2 Totem Coruja (P verdadeiro)
- Instancie `TotemCoruja.prefab` e posicione em `TotemSpawn_Coruja`.
- Defina `Is True In World = true` para o representante de P.
- Marque esse local com alguma sinalizacao ("Pegue a coruja (P)").

### 3.3 Negation Tunnel (opcional neste fluxo)
- Caso ja exista na cena: posicione proximo ao caminho entre a coruja (P) e o esqueleto (Q).
- Se precisar criar:
  - Use `Assets/Prefabs/Structures/PortalDaNegacao.prefab`.
  - Verifique se o script `PortalDaNegacao` esta configurado e se o collider envolve a area desejada.
  - Opcional: adicione uma placa com instrucoes ("Use para inverter um totem").

### 3.4 Porta intermediaria "P -> Q"
- Utilize uma estrutura simples:
  - Um arco/corredor com `SpriteRenderer`.
  - Um componente de interacao que represente a checagem de P (voce pode usar alavanca, portal ou apenas colocar um texto orientando o jogador a continuar).
- Para sinalizacao:
  - Adicione um objeto filho com `TextMeshPro - Text (World Space)`.
  - Escreva "Coruja implica Esqueleto (P -> Q). Se tiver a coruja verdadeira, avance para buscar o esqueleto".
- **Logica sugerida:** quando o jogador pega a coruja verdadeira, apenas permita que adentre a area onde o totem esqueleto esta disponivel (pode ser uma barreira invisivel controlada por `DynamicStructure` ou simplesmente design espacial).

### 3.5 Totem Esqueleto (Q)
- Use o prefab `TotemEsqueleto.prefab` com `Is True In World` ajustado para o estado desejado (por exemplo, False, para incentivar o uso do tunel de negacao).
- Adicione placa "Converta o esqueleto para True antes de levar ao portal" se necessario.

### 3.6 Parede de Modus Ponens
- Arraste o prefab `Assets/Prefabs/Structures/ModusPonensWall.prefab` para a area entre o totem coruja e o caminho até o totem esqueleto.
- Mantenha o `Collider2D` como trigger para detectar quando o jogador passa com o item correto e adicione o script de controle (ex.: `ModusPonensWallController`).
- No inspector configure:
  - Qual totem precisa estar selecionado (normalmente o totem coruja verdadeiro) para liberar a travessia.
  - Os GameObjects que devem ser desativados ou animados quando a condicao e satisfeita (a propria parede, faixas de luz, particulas etc.).
- Teste o fluxo: atravesse sem o totem para confirmar que a barreira permanece ativa e, em seguida, selecione o totem necessario e toque nela para ver a parede se dissipar antes de continuar rumo ao esqueleto.

### 3.7 Portal logico final (`LogicPortalController.cs`)
1. Posicione proximo ao objetivo final.
2. Estrutura minima:
   - Base grafica (portal/altar).
   - `Collider2D` para zona de interacao.
3. Adicione o script `LogicPortalController` (ou use prefab existente de portal logico).
4. Prepare o desafio:
   - Crie um ScriptableObject em `Assets/ScriptableObjects/Challenges/` chamado `CorujaParaEsqueleto.asset`.
   - Configure `LogicalChallengeData` com:
     - `Challenge ID`: `CorujaParaEsqueleto`.
     - `Challenge Name`: "Validar Esqueleto a partir da Coruja".
     - `UI Description`: "P -> Q, P |- Q. Entregue o totem Esqueleto em estado verdadeiro.".
     - `playerSlots`: um elemento com `expectedSpecificItem = TotemEsqueleto.asset`, `requireSpecificTotemState = true`, `expectedTotemStateIsTruly = true`.
     - `solutionRule`: `OrderedExactMatchSolution.asset`.
   - Vincule esse challenge no objeto que instancia os desafios (ver proximo item).

### 3.8 Vincular ao `ActiveChallengeHandler`
- Na cena, localize o GameObject com `SceneChallengeManager` (ou crie um vazio `ChallengeSystem`).
- No Inspector:
  - Arraste o asset `CorujaParaEsqueleto.asset` para a lista `Challenge Sequence` (se houver varios, coloque este como primeiro).
  - Certifique-se de que `ActiveChallengeHandler` esta na cena e sem referencias quebradas.
- Se a cena devera carregar automaticamente esse desafio:
  - Confirme que `SceneChallengeManager` esta habilitado e a lista nao esta vazia.
  - Ao entrar em Play, `ActiveChallengeHandler.LoadChallenge` sera chamado.

### 3.9 Portal logico informativo
- Posicione o prefab `Assets/Prefabs/Structures/PortalLogico.prefab` em um ponto visivel para o jogador, normalmente antes da parede ou do portal final.
- Esse quadro serve para comunicar a formula ativa (por exemplo, `P -> Q`); ajuste o `SpriteRenderer` ou um TextMeshPro filho para mostrar as pistas de qual totem deve ser entregue.
- O prefab ja possui `LogicPortalController`; se quiser apenas exibir informacao, mantenha o collider como trigger e desative qualquer acao de deposito, usando-o como um display.
- Opcional: ajuste os valores do `Light2D` ou adicione particulas para destacar o local onde o jogador confirma o objetivo atual.

### 3.10 Sinalizacao do objetivo
- No portal final, adicione texto: "Entregue o totem Esqueleto (True)".
- Use TextMeshPro ou UI Canvas.
- Se quiser mostrar a formula completa, configure `FormulaDisplaySequence` no `LogicalChallengeData`.

---

## 4. Testes

### 4.1 Play Mode
- Pressione Play.
- Passo a passo:
  1. Pegue o totem da coruja (P verdadeiro) para iniciar o fluxo.
  2. Caso o totem esqueleto esteja falso, use o tunel de negacao para converte-lo em verdadeiro.
  3. Abra o inventario com a tecla configurada, selecione o totem esqueleto verdadeiro.
  4. Interaja com o portal (`LogicPortalController`).  
     - Se correto, `ActiveChallengeHandler` dispara sucesso.
     - Observe mensagens no Console ou UI (ajuste scripts de feedback conforme necessario).

### 4.2 Console
- Verifique ausência de erros (`Item Data`, `EventManager`, etc.).
- Se ainda receber warnings, abra o objeto correspondente e confira campos nulos.

### 4.3 Ajustes finos
- Layout: reposicione totems, portal e túnel para o fluxo ficar natural.
- Feedback: adicione áudio ou partículas para sucesso/falha.
- Bloqueios: garanta respawn de totems ou que o inventário devolva itens em falha (`returnItemsOnFail = true`).

---

## 5. Checklist Final
- [X] Todos os totens da cena tem `Item Data` configurado.
- [X] `TotemCorujaData.asset` e `TotemEsqueleto.asset` exibem sprites e icones corretos.
- [X] Portal de negacao funciona e inverte o estado no inventario.
- [ ] `LogicalChallengeData` foi criado e ligado ao `SceneChallengeManager`.
- [ ] Portal final aceita apenas o totem Esqueleto verdadeiro e devolve itens errados.
- [ ] UI/placas explicam como a coruja (P) leva ao esqueleto (Q).
- [ ] Nenhum erro critico no Console apos resolver o puzzle.

Concluindo esses passos, voce tera um fluxo funcional que demonstra `P -> Q, P |- Q`, com as bases prontas para expandir para formulas adicionais.

---

## 6. Evoluindo Para `GaleriaDasFormulas/Cena1`
Com o pacote do branch `feat/modusponens` importado para `feat/formulasimples`, voce ja possui a cena de vitrine `Assets/Scenes/GaleriaDasFormulas/Cena1.unity` e todos os assets de suporte. Use esta secao como checklist para encaixar o fluxo simples dentro da experiencia didatica completa.

### 6.1 Carregar a cena e validar dependencias
1. Abra `Cena1.unity` e aguarde o Unity resolver as referencias.  
2. Se o console acusar scripts faltando, confirme que os arquivos `PlayerCombat.cs`, `ActiveChallengeHandler.cs` e `GameTime.cs` estao iguais aos do branch Modus Ponens (devem conter o evento `ChallengeFailedEvent` e as novas corrotinas).  
3. Caso algum componente ainda aponte para `Missing (Mono Script)`, arraste o script correspondente com base nos GUIDs abaixo:  
   - `PlayerCombat`: `Assets/Scripts/Player/PlayerCombat.cs`  
   - `LogicPortalController`: `Assets/Scripts/Structures/DynamicStructures/LogicPortalController.cs`  
   - `GameTime`: `Assets/Scripts/Scene Management/GameTime.cs`

### 6.2 Recarregar o desafio Modus Ponens
1. No Project, abra `Assets/ScriptableObjects/Challenges/GaleriaDasFormulas/Desafio1.asset`.  
2. Confirme:
   - `solutionRule` apontando para `Assets/ScriptableObjects/Challenges/Rules/ModusPonensSolution.asset`.  
   - `playerSlots[0].expectedSpecificItem` referenciando o totem Q (Esqueleto) e `requireSpecificTotemState = true`.  
   - `timePenaltyOnFail` com o valor desejado (padrão `60`).  
3. Verifique se o `SceneChallengeManager` na cena referencia `Desafio1` na lista de desafios carregados.

### 6.3 Portais e HUD
1. O portal principal usa `LogicPortalController` + `PortalLogicoData.asset` para mostrar a formula. Ajuste os sprites no Scriptable `PortalLogicoData.asset` se quiser trocar os icones (`P`, `→`, `Q`, etc.).  
2. Certifique-se de que o prefab `PortalLogico.prefab` (na cena) tem o campo `Current Challenge` apontando para o asset correto.

### 6.4 Inventario e totems
1. Os totens `P` e `Q` na cena sao instancias dos prefabs em `Assets/Prefabs/Totens/`. Revise os campos `Item Data` e `Is True In World`.  
2. Se precisar clonar totems adicionais, use o mesmo Scriptable `TotemEsqueleto.asset` para garantir o GUID correto nas instancias.

### 6.5 Timer e penalidade
1. Verifique o objeto `GameTime` na cena. Ele deve estar em `DontDestroyOnLoad` ou no root com o script configurado.  
2. O evento de falha (`ChallengeFailedEvent`) ja reduz o tempo restante usando `timePenaltyOnFail`. Ajuste `initialTimeInSeconds` no inspector para calibrar a dificuldade.

### 6.6 Ghost e feedback
1. A cena inclui o prefab do Ghost e animacoes (`Assets/Animations/Actors/Ghost`). Se quiser remover o mentor, desative o GameObject `Ghost` ou substitua a animacao em `Ghost.controller`.
2. Em `CallGhost.cs`, o campo `enableGhostRequests` fica desativado por padrao para evitar erros de conexao. Ative-o somente quando o backend estiver rodando e `endpointRunStart` apontar para o host correto.
3. Mesmo com o envio desligado, os eventos de observacao/analise continuam registrados pelo `GameStateManager`, permitindo reativar o Ghost depois sem perda de historico.


> **Teste final:** execute a cena, colete o totem `P`, obtenha (ou negue) o totem `Q` e deposite-o no portal. O desafio deve completar, o timer deve descontar em caso de falha, e o console não deve mostrar erros de scripts ausentes.
