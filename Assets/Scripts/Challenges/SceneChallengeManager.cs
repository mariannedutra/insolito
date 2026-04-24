// SceneChallengeManager.cs
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class SceneChallengeManager : MonoBehaviour
{
    public const string SequenceCompletedEvent = "SceneChallengeSequenceCompleted";

    [Tooltip("Lista de desafios a serem carregados sequencialmente nesta cena.")]
    public List<LogicalChallengeData> challengeSequence;

    private ActiveChallengeHandler challengeHandlerInstance;
    private int currentChallengeIndex = 0;

    private void Awake()
    {
        challengeHandlerInstance = ActiveChallengeHandler.Instance;

        if (challengeHandlerInstance == null)
        {
            Debug.LogError("SceneChallengeManager: ActiveChallengeHandler.Instance é nulo! Verifique se há um objeto com ActiveChallengeHandler na cena.", this);
            enabled = false; // Desabilita o script se o handler não estiver presente
            return;
        }

        if (challengeSequence == null || challengeSequence.Count == 0)
        {
            Debug.LogWarning("SceneChallengeManager: Nenhuma sequência de desafios (LogicalChallengeData) atribuída ou a lista está vazia.", this);
            enabled = false; // Desabilita se não houver desafios para carregar
        }
        else
        {
            // Validação opcional para verificar se algum desafio na sequência é nulo
            for (int i = 0; i < challengeSequence.Count; i++)
            {
                if (challengeSequence[i] == null)
                {
                    Debug.LogError($"SceneChallengeManager: O desafio no índice {i} da sequência é nulo! A sequência pode não funcionar como esperado.", this);
                    // Considerar desabilitar o script ou tratar este caso de forma mais robusta se necessário
                }
            }
        }
    }

    private void Start()
    {
        if (enabled && challengeSequence != null && challengeSequence.Count > 0 && currentChallengeIndex == 0)
        {
            // Garante que estamos no início da sequência e que há desafios para carregar
            if (challengeSequence[currentChallengeIndex] != null)
            {
                Debug.Log($"SceneChallengeManager: Iniciando automaticamente o primeiro desafio '{challengeSequence[currentChallengeIndex].challengeName}' (ID: {challengeSequence[currentChallengeIndex].challengeID}).", this);
                challengeHandlerInstance.LoadChallenge(challengeSequence[currentChallengeIndex]);
            }
            else
            {
                Debug.LogError($"SceneChallengeManager: Não foi possível iniciar o primeiro desafio pois o LogicalChallengeData no índice 0 é nulo.", this);
            }
        }
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null && challengeHandlerInstance != null) // Verifica também se challengeHandlerInstance é válido
        {
            // Apenas eventos críticos ou que disparam a lógica principal são ouvidos
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
            // Eventos como ChallengeUIDataReadyEvent, PlayerAttemptPlaceItemEvent, ChallengeSlotUpdatedEvent
            // não terão logs específicos aqui para manter o console limpo,
            // mas ainda são essenciais para o funcionamento do ActiveChallengeHandler e da UI.
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null && challengeHandlerInstance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void OnChallengeAttemptResult(Dictionary<string, object> payload)
    {
        bool success = (bool)payload["wasSuccessful"];
        LogicalChallengeData challenge = payload["challengeData"] as LogicalChallengeData;

        if (challenge != null)
        {
            Debug.Log($"SceneChallengeManager: Tentativa no desafio '{challenge.challengeName}' (ID: {challenge.challengeID}) resultou em: {(success ? "SUCESSO" : "FALHA")}.", this);
        }
        else
        {
            Debug.LogWarning("SceneChallengeManager: OnChallengeAttemptResult recebido, mas challengeData é nulo no payload.", this);
        }
    }

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        LogicalChallengeData completedChallenge = payload["challengeData"] as LogicalChallengeData;

        if (completedChallenge != null)
        {
            Debug.Log($"SceneChallengeManager: Desafio '{completedChallenge.challengeName}' (ID: {completedChallenge.challengeID}) CONCLUÍDO COM SUCESSO!", this);
        }
        else
        {
            Debug.LogWarning("SceneChallengeManager: OnChallengeCompleted recebido, mas challengeData é nulo no payload.", this);
            // Mesmo que o desafio concluído seja nulo (o que não deveria acontecer se carregado corretamente),
            // tentamos avançar a sequência para evitar bloqueio.
        }

        currentChallengeIndex++;

        if (currentChallengeIndex < challengeSequence.Count)
        {
            LogicalChallengeData nextChallenge = challengeSequence[currentChallengeIndex];
            if (nextChallenge != null)
            {
                Debug.Log($"SceneChallengeManager: Carregando próximo desafio da sequência: '{nextChallenge.challengeName}' (ID: {nextChallenge.challengeID}, Índice: {currentChallengeIndex}).", this);
                challengeHandlerInstance.LoadChallenge(nextChallenge);
            }
            else
            {
                Debug.LogError($"SceneChallengeManager: Próximo desafio na sequência (índice {currentChallengeIndex}) é nulo. Interrompendo sequência.", this);
            }
        }
        else
        {
            Debug.Log("SceneChallengeManager: Todos os desafios da sequência foram concluídos com sucesso!", this);
            StartCoroutine(EmitSequenceCompletedNextFrame());
        }
    }

    private IEnumerator EmitSequenceCompletedNextFrame()
    {
        yield return null;

        if (EventManager.Instance != null)
        {
            EventManager.TriggerEvent(SequenceCompletedEvent, new Dictionary<string, object>());
        }
    }
}
