# Plano de Implementação — Fase `operadores-logicos`

## Resumo
- Implementar a cena `Assets/Scenes/Fases/operadores-logicos.unity` como uma fase sequencial de 5 desafios lógicos.
- Reaproveitar `LogicalChallengeData`, `LogicalSolutionRule`, `ActiveChallengeHandler`, `SceneChallengeManager` e `LogicalPortalController`.
- Adicionar uma nova regra de solução para negação e um ciclo físico de respawn/drop dos totems específico desta fase.

## Sequência
1. Negação
2. Conjunção
3. Disjunção
4. Condicional
5. Bicondicional

## Implementação
- Criar `NegationSolutionRule` e seu asset em `Assets/ScriptableObjects/Challenges/Rules`.
- Criar a pasta `Assets/ScriptableObjects/Challenges/OperadoresLogicos` com 5 `LogicalChallengeData`.
- Configurar a cena para usar `SceneChallengeManager` com a sequência acima.
- Atualizar `GhostDialogueController` com as falas finais aprovadas e fechamento narrativo da fase.
- Atualizar o fluxo do portal para:
  - respawnar os totems consumidos na posição original ao acertar
  - dropar os totems perto do portal ao errar
- Manter compatibilidade com as fases antigas.

## Testes
- Validar a tabela-verdade de cada operador.
- Garantir que a sequência carrega corretamente os 5 desafios.
- Garantir que os totems reaparecem no lugar certo em sucesso e falha.
- Garantir que as falas do fantasma respeitam tempo e tentativas.
