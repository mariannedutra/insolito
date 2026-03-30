using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Ghost feedback based on operator, time and attempts, with typing animation.
/// </summary>
public class GhostDialogueController : MonoBehaviour
{
    private enum FeedbackType { S1, S2, S3 }

    [System.Serializable]
    private class DialogueSet
    {
        [TextArea(2, 5)] public string praise;
        [TextArea(2, 5)] public string hint;
        [TextArea(2, 5)] public string explanation;

        public string GetMessage(FeedbackType type)
        {
            switch (type)
            {
                case FeedbackType.S1: return praise;
                case FeedbackType.S2: return hint;
                case FeedbackType.S3: return explanation;
                default: return hint;
            }
        }
    }

    [Header("UI References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;

    [Header("Timing")]
    [SerializeField] private float charsPerSecond = 40f;

    [Header("Optional")]
    [SerializeField] private GameCountdownUI countdownRef;

    [Header("Dialogue Templates")]
    [SerializeField] private DialogueSet unknownMessages = new DialogueSet
    {
        praise = "Você terminou em {0:0} segundos! Bom trabalho.",
        hint = "Você terminou em {0:0} segundos. Pense nas combinações e use a negação se precisar.",
        explanation = "Você terminou em {0:0} segundos. Revise a tabela-verdade e tente alinhar os valores."
    };

    [SerializeField] private DialogueSet conjunctionMessages = new DialogueSet
    {
        praise = "Excelente. Você aplicou a conjunção corretamente: aqui, os dois lados precisam ser verdadeiros. Continue assim. Tempo: {0:0}s",
        hint = "Con-junção... pensa no que significa estar junto. Tempo: {0:0}s",
        explanation = "Na conjunção (∧), não basta um verdadeiro: precisa de dois verdadeiros ao mesmo tempo. Tempo: {0:0}s"
    };

    [SerializeField] private DialogueSet disjunctionMessages = new DialogueSet
    {
        praise = "Ótimo. Você entendeu a disjunção: bastou garantir um verdadeiro para o portal aceitar. Tempo: {0:0}s",
        hint = "Dis-junção... algo que se separa. Separado, basta um lado sobreviver. Tempo: {0:0}s",
        explanation = "A disjunção (∨) precisa de pelo menos 1 verdadeiro. Se um lado for verdadeiro, já resolve. Tempo: {0:0}s"
    };

    [SerializeField] private DialogueSet conditionalMessages = new DialogueSet
    {
        praise = "Muito bem. Você evitou o único caso que derruba o condicional. Isso é domínio do operador. Tempo: {0:0}s",
        hint = "Condicional... uma promessa. Promessa só quebra se você a faz e não cumpre. Tempo: {0:0}s",
        explanation = "No condicional (→), só dá errado quando acontece V → F. Evite esse caso. Tempo: {0:0}s"
    };

    [SerializeField] private DialogueSet biconditionalMessages = new DialogueSet
    {
        praise = "Perfeito. Você entendeu o bicondicional: você fez os dois lados ficarem equivalentes. Tempo: {0:0}s",
        hint = "Bi-condicional... duas condições, uma seta para cada lado. Elas precisam se espelhar. Tempo: {0:0}s",
        explanation = "No bicondicional (↔), os dois lados precisam ficar iguais: ou V e V, ou F e F. Tempo: {0:0}s"
    };

    private int attemptsThisChallenge = 0;
    private string currentChallengeId = "";
    private bool isShowing = false;
    private Coroutine typingRoutine;

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
            EventManager.StartListening(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, OnPlayerAttempt);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
            EventManager.StopListening(ActiveChallengeHandler.PlayerAttemptPlaceItemEvent, OnPlayerAttempt);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
        }
    }

    private void OnChallengeLoaded(Dictionary<string, object> payload)
    {
        attemptsThisChallenge = 0;
        if (payload != null &&
            payload.TryGetValue("challengeData", out var chObj) &&
            chObj is LogicalChallengeData lcd &&
            !string.IsNullOrEmpty(lcd.challengeID))
        {
            currentChallengeId = lcd.challengeID.ToUpperInvariant();
        }
        else
        {
            currentChallengeId = "";
        }
    }

    private void OnPlayerAttempt(Dictionary<string, object> payload)
    {
        attemptsThisChallenge++;
    }

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        float elapsed = countdownRef != null ? countdownRef.ElapsedAtFinish : Time.timeSinceLevelLoad;
        string template = ChooseTemplate(elapsed, attemptsThisChallenge, currentChallengeId);
        string finalText = string.Format(template, elapsed);
        StartDialogue(finalText);
    }

    private string ChooseTemplate(float elapsed, int attempts, string opId)
    {
        opId = (opId ?? "").Trim().ToUpperInvariant();

        bool s1 = (elapsed <= 45f && attempts <= 3);
        bool s2 = (attempts >= 4 && elapsed <= 120f);
        bool s3 = (elapsed > 120f) || (attempts >= 7);

        if (s1) return GetOpMessage(opId, FeedbackType.S1);
        if (s3) return GetOpMessage(opId, FeedbackType.S3);
        if (s2) return GetOpMessage(opId, FeedbackType.S2);
        return GetOpMessage(opId, FeedbackType.S2);
    }

    private string GetOpMessage(string opId, FeedbackType ft)
    {
        if (opId.Contains("CONJ"))
        {
            return conjunctionMessages.GetMessage(ft);
        }

        if (opId.Contains("DISJ"))
        {
            return disjunctionMessages.GetMessage(ft);
        }

        if (opId.Contains("COND"))
        {
            return conditionalMessages.GetMessage(ft);
        }

        if (opId.Contains("BICOND") || opId.Contains("BICON"))
        {
            return biconditionalMessages.GetMessage(ft);
        }

        return unknownMessages.GetMessage(ft);
    }

    private void StartDialogue(string text)
    {
        if (isShowing) return;
        if (panel != null) panel.SetActive(true);
        if (messageText != null) messageText.text = string.Empty;

        isShowing = true;

        if (typingRoutine != null) StopCoroutine(typingRoutine);
        typingRoutine = StartCoroutine(TypeText(text));
    }

    private IEnumerator TypeText(string text)
    {
        if (messageText == null)
        {
            yield break;
        }

        float delay = (charsPerSecond <= 0f) ? 0f : 1f / charsPerSecond;
        messageText.text = string.Empty;

        foreach (char c in text)
        {
            messageText.text += c;
            if (delay > 0f)
                yield return new WaitForSeconds(delay);
            else
                yield return null;
        }

        yield return new WaitUntil(() => Input.anyKeyDown);

        CloseDialogue();
    }

    private void CloseDialogue()
    {
        if (panel != null) panel.SetActive(false);
        isShowing = false;
    }
}
