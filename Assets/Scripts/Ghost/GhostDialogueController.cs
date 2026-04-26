using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GhostDialogueController : MonoBehaviour
{
    [System.Serializable]
    private class DialogueSet
    {
        [TextArea(2, 4)] public string praise;
        [TextArea(2, 4)] public string hint;

        public string GetPraise()
        {
            return praise;
        }

        public string GetHint(bool remind)
        {
            if (string.IsNullOrWhiteSpace(hint) || !remind || hint.StartsWith("Lembre-se"))
            {
                return hint;
            }

            return $"Lembre-se: {hint}";
        }
    }

    [Header("UI References")]
    [SerializeField] private GameObject panel;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private GameObject portraitRoot;
    [SerializeField] private float portraitUiSizeMultiplier = 2f;

    [Header("Timing")]
    [SerializeField] private float charsPerSecond = 40f;

    [Header("Optional")]
    [SerializeField] private GameCountdownUI countdownRef;

    [Header("Dialogue Templates")]
    [SerializeField] private DialogueSet unknownMessages = new DialogueSet
    {
        praise = "Muito bem. Voce acertou.",
        hint = "Observe o operador com calma."
    };

    [SerializeField] private DialogueSet negationMessages = new DialogueSet
    {
        praise = "Boa. Voc\u00ea percebeu r\u00e1pido: esse portal muda o valor l\u00f3gico do totem.",
        hint = "Negar \u00e9 mudar o valor do totem. Se V, ao negar fica F, e vice-versa."
    };

    [SerializeField] private DialogueSet conjunctionMessages = new DialogueSet
    {
        praise = "Excelente. Voc\u00ea entendeu a conjun\u00e7\u00e3o: os dois totens precisam ser verdadeiros.",
        hint = "A conjun\u00e7\u00e3o (\u2227) s\u00f3 \u00e9 V se os dois totens forem V."
    };

    [SerializeField] private DialogueSet disjunctionMessages = new DialogueSet
    {
        praise = "\u00d3timo. Voc\u00ea entendeu a disjun\u00e7\u00e3o: pelo menos um totem tem quer ser V.",
        hint = "A disjun\u00e7\u00e3o (\u2228) precisa de pelo menos 1 totem V. Logo, \u00e9 mais flex\u00edvel."
    };

    [SerializeField] private DialogueSet conditionalMessages = new DialogueSet
    {
        praise = "Muito bem. Voc\u00ea encontrou o \u00fanico caso que derruba o condicional: V \u2192 F.",
        hint = "Como o desafio nega o condicional, procure o caso em que ele fica falso: V \u2192 F."
    };

    [SerializeField] private DialogueSet biconditionalMessages = new DialogueSet
    {
        praise = "Perfeito. Voc\u00ea entendeu o bicondicional: voc\u00ea fez os dois lados ficarem equivalentes.",
        hint = "No bicondicional (\u2194), os dois lados precisam ficar iguais: ou V e V, ou F e F."
    };

    [Header("Phase Closure")]
    [SerializeField, TextArea(2, 4)] private string phaseClosureMessage =
        "Parabens. Voce concluiu todos os desafios de operadores logicos.";

    private readonly Queue<string> pendingMessages = new Queue<string>();
    private readonly Dictionary<string, int> attemptsByChallengeId = new Dictionary<string, int>();

    private string currentChallengeId = "";
    private bool isShowing;
    private Coroutine typingRoutine;
    private Coroutine phaseClosureRoutine;
    private CanvasGroup panelCanvasGroup;
    private GameObject portraitVisual;
    private CanvasGroup phaseClosureCanvasGroup;
    private TextMeshProUGUI phaseClosureText;
    private Coroutine phaseClosureDismissRoutine;
    private bool gamePausedForDialogue;
    private float previousTimeScale = 1f;

    public bool IsDialogueActive =>
        isShowing ||
        pendingMessages.Count > 0 ||
        phaseClosureRoutine != null ||
        phaseClosureDismissRoutine != null;

    private void Awake()
    {
        ApplyMessageTextFormatting();
        InitializePortraitVisual();
        InitializePhaseClosureVisual();

        if (panel != null)
        {
            panelCanvasGroup = panel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = panel.AddComponent<CanvasGroup>();
            }

            SetPanelVisible(false);
        }
        SetPanelVisible(false);
    }

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
            EventManager.StartListening(SceneChallengeManager.SequenceCompletedEvent, OnSequenceCompleted);
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeAttemptResultEvent, OnChallengeAttemptResult);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
            EventManager.StopListening(SceneChallengeManager.SequenceCompletedEvent, OnSequenceCompleted);
        }

        ReleaseGamePauseForDialogue();
    }

    private void OnChallengeLoaded(Dictionary<string, object> payload)
    {
        if (payload != null &&
            payload.TryGetValue("challengeData", out var challengeObject) &&
            challengeObject is LogicalChallengeData challengeData &&
            !string.IsNullOrEmpty(challengeData.challengeID))
        {
            string loadedChallengeId = challengeData.challengeID.ToUpperInvariant();
            bool isNewChallenge = loadedChallengeId != currentChallengeId
                || !attemptsByChallengeId.ContainsKey(loadedChallengeId);

            currentChallengeId = loadedChallengeId;

            if (!isNewChallenge)
            {
                return;
            }

            attemptsByChallengeId[currentChallengeId] = 0;
        }
    }

    private void OnChallengeAttemptResult(Dictionary<string, object> payload)
    {
        string challengeId = ExtractChallengeId(payload);
        if (string.IsNullOrEmpty(challengeId))
        {
            return;
        }

        bool wasSuccessful = payload != null &&
            payload.TryGetValue("wasSuccessful", out object successObject) &&
            successObject is bool success &&
            success;

        int updatedAttempts = attemptsByChallengeId.TryGetValue(challengeId, out int attempts)
            ? attempts + 1
            : 1;

        attemptsByChallengeId[challengeId] = updatedAttempts;

        string finalText = ChooseTemplate(updatedAttempts, challengeId, wasSuccessful);
        StartDialogue(finalText);
    }

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        string completedChallengeId = ExtractChallengeId(payload);
        attemptsByChallengeId.Remove(completedChallengeId);

        if (completedChallengeId == currentChallengeId)
        {
            currentChallengeId = "";
        }
    }

    private void OnSequenceCompleted(Dictionary<string, object> payload)
    {
        if (phaseClosureRoutine != null)
        {
            StopCoroutine(phaseClosureRoutine);
        }

        phaseClosureRoutine = StartCoroutine(ShowPhaseClosureWhenReady());
    }

    private string ChooseTemplate(int attempts, string opId, bool wasSuccessful)
    {
        if (wasSuccessful)
        {
            return GetPraiseMessage(opId);
        }

        return GetHintMessage(opId, attempts > 1);
    }

    private string GetPraiseMessage(string opId)
    {
        return GetDialogueSet(opId).GetPraise();
    }

    private string GetHintMessage(string opId, bool remind)
    {
        return GetDialogueSet(opId).GetHint(remind);
    }

    private DialogueSet GetDialogueSet(string opId)
    {
        opId = (opId ?? "").Trim().ToUpperInvariant();

        if (opId.Contains("NEG"))
        {
            return negationMessages;
        }

        if (opId.Contains("CONJ"))
        {
            return conjunctionMessages;
        }

        if (opId.Contains("DISJ"))
        {
            return disjunctionMessages;
        }

        if (opId.Contains("BICOND") || opId.Contains("BICON"))
        {
            return biconditionalMessages;
        }

        if (opId.Contains("COND"))
        {
            return conditionalMessages;
        }

        return unknownMessages;
    }

    private void StartDialogue(string text)
    {
        text = SanitizeDialogueText(text);
        if (string.IsNullOrWhiteSpace(text))
        {
            return;
        }

        if (isShowing)
        {
            pendingMessages.Enqueue(text);
            return;
        }

        PauseGameForDialogue();
        SetPanelVisible(true);
        if (messageText != null)
        {
            messageText.text = text;
            messageText.maxVisibleCharacters = 0;
        }

        isShowing = true;

        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
        }

        typingRoutine = StartCoroutine(TypeText(text));
    }

    private IEnumerator TypeText(string text)
    {
        if (messageText == null)
        {
            CloseDialogue();
            yield break;
        }

        float delay = charsPerSecond <= 0f ? 0f : 1f / charsPerSecond;
        messageText.text = text;
        messageText.maxVisibleCharacters = 0;
        messageText.ForceMeshUpdate();

        int visibleCharacterCount = messageText.textInfo.characterCount;
        bool skipTyping = false;

        for (int i = 1; i <= visibleCharacterCount && !skipTyping; i++)
        {
            if (IsDismissPointerPressed())
            {
                skipTyping = true;
                break;
            }

            messageText.maxVisibleCharacters = i;
            if (delay > 0f)
            {
                float elapsed = 0f;
                while (elapsed < delay)
                {
                    if (IsDismissPointerPressed())
                    {
                        skipTyping = true;
                        break;
                    }

                    elapsed += Time.unscaledDeltaTime;
                    yield return null;
                }
            }
            else
            {
                yield return null;
            }
        }

        if (skipTyping)
        {
            messageText.maxVisibleCharacters = visibleCharacterCount;
            yield return WaitUntilDismissPointerReleased();
        }

        yield return WaitForDismissClick();

        CloseDialogue();
    }

    private IEnumerator WaitForDismissClick()
    {
        yield return null;
        yield return WaitUntilDismissPointerReleased();

        while (!IsDismissPointerPressed())
        {
            yield return null;
        }

        yield return WaitUntilDismissPointerReleased();
    }

    private IEnumerator WaitUntilDismissPointerReleased()
    {
        while (IsDismissPointerHeld())
        {
            yield return null;
        }
    }

    private bool IsDismissPointerPressed()
    {
        if (Input.GetMouseButtonDown(0))
        {
            return true;
        }

        if (Input.touchCount <= 0)
        {
            return false;
        }

        for (int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).phase == TouchPhase.Began)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsDismissPointerHeld()
    {
        if (Input.GetMouseButton(0))
        {
            return true;
        }

        return Input.touchCount > 0;
    }

    private void CloseDialogue()
    {
        SetPanelVisible(false);
        isShowing = false;
        typingRoutine = null;

        if (pendingMessages.Count > 0)
        {
            StartDialogue(pendingMessages.Dequeue());
            return;
        }

        ReleaseGamePauseForDialogue();
    }

    private void SetPanelVisible(bool visible)
    {
        if (portraitVisual != null)
        {
            portraitVisual.SetActive(visible);
        }

        if (portraitRoot != null && portraitRoot != portraitVisual)
        {
            portraitRoot.SetActive(false);
        }

        if (panel == null)
        {
            return;
        }

        if (!panel.activeSelf)
        {
            panel.SetActive(true);
        }

        if (panelCanvasGroup != null)
        {
            panelCanvasGroup.alpha = visible ? 1f : 0f;
            panelCanvasGroup.interactable = visible;
            panelCanvasGroup.blocksRaycasts = visible;
            return;
        }

        panel.SetActive(visible);
    }

    private IEnumerator ShowPhaseClosureWhenReady()
    {
        while (isShowing)
        {
            yield return null;
        }

        ShowPhaseClosureMessage(phaseClosureMessage);
        phaseClosureRoutine = null;
    }

    private void InitializePhaseClosureVisual()
    {
        if (phaseClosureCanvasGroup != null || messageText == null)
        {
            return;
        }

        Transform parent = ResolveOverlayParent();
        if (parent == null)
        {
            return;
        }

        GameObject root = new GameObject("PhaseClosureMessage", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(CanvasGroup));
        RectTransform rootRect = root.GetComponent<RectTransform>();
        rootRect.SetParent(parent, false);
        rootRect.anchorMin = new Vector2(0.5f, 0.5f);
        rootRect.anchorMax = new Vector2(0.5f, 0.5f);
        rootRect.pivot = new Vector2(0.5f, 0.5f);
        rootRect.sizeDelta = new Vector2(980f, 220f);
        rootRect.anchoredPosition = Vector2.zero;

        Image background = root.GetComponent<Image>();
        background.color = new Color(0f, 0f, 0f, 0.72f);
        background.raycastTarget = false;

        phaseClosureCanvasGroup = root.GetComponent<CanvasGroup>();
        phaseClosureCanvasGroup.alpha = 0f;
        phaseClosureCanvasGroup.interactable = false;
        phaseClosureCanvasGroup.blocksRaycasts = false;

        GameObject textObject = new GameObject("Message", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.SetParent(root.transform, false);
        textRect.anchorMin = new Vector2(0f, 0f);
        textRect.anchorMax = new Vector2(1f, 1f);
        textRect.offsetMin = new Vector2(40f, 24f);
        textRect.offsetMax = new Vector2(-40f, -24f);

        phaseClosureText = textObject.GetComponent<TextMeshProUGUI>();
        phaseClosureText.font = messageText.font;
        phaseClosureText.fontSize = 36f;
        phaseClosureText.fontStyle = FontStyles.Bold;
        phaseClosureText.alignment = TextAlignmentOptions.Center;
        phaseClosureText.textWrappingMode = TextWrappingModes.Normal;
        phaseClosureText.color = Color.white;
        phaseClosureText.raycastTarget = false;

        root.SetActive(false);
    }

    private Transform ResolveOverlayParent()
    {
        if (panel != null && panel.transform.parent != null)
        {
            return panel.transform.parent;
        }

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas != null)
        {
            return canvas.transform;
        }

        return null;
    }

    private void ShowPhaseClosureMessage(string text)
    {
        text = SanitizeDialogueText(text);
        if (string.IsNullOrWhiteSpace(text) || phaseClosureCanvasGroup == null || phaseClosureText == null)
        {
            return;
        }

        phaseClosureText.text = text;
        phaseClosureCanvasGroup.gameObject.SetActive(true);
        phaseClosureCanvasGroup.alpha = 1f;
        PauseGameForDialogue();

        if (typingRoutine != null)
        {
            StopCoroutine(typingRoutine);
            typingRoutine = null;
        }

        SetPanelVisible(false);
        isShowing = false;
        pendingMessages.Clear();

        if (phaseClosureDismissRoutine != null)
        {
            StopCoroutine(phaseClosureDismissRoutine);
        }

        phaseClosureDismissRoutine = StartCoroutine(HidePhaseClosureOnClick());
    }

    private IEnumerator HidePhaseClosureOnClick()
    {
        yield return WaitForDismissClick();

        if (phaseClosureCanvasGroup != null)
        {
            phaseClosureCanvasGroup.alpha = 0f;
            phaseClosureCanvasGroup.gameObject.SetActive(false);
        }

        phaseClosureDismissRoutine = null;
        ReleaseGamePauseForDialogue();
    }

    private void PauseGameForDialogue()
    {
        if (gamePausedForDialogue)
        {
            return;
        }

        previousTimeScale = Time.timeScale;
        Time.timeScale = 0f;
        gamePausedForDialogue = true;
    }

    private void ReleaseGamePauseForDialogue()
    {
        if (!gamePausedForDialogue)
        {
            return;
        }

        Time.timeScale = previousTimeScale;
        gamePausedForDialogue = false;
    }

    private string ExtractChallengeId(Dictionary<string, object> payload)
    {
        if (payload != null &&
            payload.TryGetValue("challengeData", out var challengeObject) &&
            challengeObject is LogicalChallengeData challengeData &&
            !string.IsNullOrEmpty(challengeData.challengeID))
        {
            return challengeData.challengeID.ToUpperInvariant();
        }

        return currentChallengeId;
    }

    private string SanitizeDialogueText(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return text;
        }

        string sanitized = RemoveParentheticalSegments(text)
            .Replace("∧", " e ")
            .Replace("∨", " ou ")
            .Replace("→", " leva a ")
            .Replace("↔", " equivale a ")
            .Replace("¬", " nao ")
            .Replace("~", " nao ")
            .Replace("⊢", " ");

        return NormalizeDialogueSpacing(sanitized);
    }

    private string RemoveParentheticalSegments(string text)
    {
        StringBuilder builder = new StringBuilder(text.Length);
        int parenthesisDepth = 0;

        foreach (char c in text)
        {
            if (c == '(')
            {
                parenthesisDepth++;
                continue;
            }

            if (c == ')')
            {
                if (parenthesisDepth > 0)
                {
                    parenthesisDepth--;
                }

                continue;
            }

            if (parenthesisDepth == 0)
            {
                builder.Append(c);
            }
        }

        return builder.ToString();
    }

    private string NormalizeDialogueSpacing(string text)
    {
        string normalized = text.Trim();

        while (normalized.Contains("  "))
        {
            normalized = normalized.Replace("  ", " ");
        }

        return normalized
            .Replace(" ,", ",")
            .Replace(" .", ".")
            .Replace(" :", ":")
            .Replace(" ;", ";")
            .Replace(" !", "!")
            .Replace(" ?", "?");
    }

    private void ApplyMessageTextFormatting()
    {
        if (messageText == null)
        {
            return;
        }

        messageText.fontSize = 24f;
        messageText.fontStyle = FontStyles.Bold;
        messageText.alignment = TextAlignmentOptions.Center;
        messageText.textWrappingMode = TextWrappingModes.Normal;
    }

    private void InitializePortraitVisual()
    {
        portraitVisual = null;

        if (portraitRoot == null)
        {
            return;
        }

        if (portraitRoot.GetComponent<Graphic>() != null)
        {
            portraitVisual = portraitRoot;
            return;
        }

        SpriteRenderer spriteRenderer = portraitRoot.GetComponent<SpriteRenderer>();
        if (spriteRenderer == null || spriteRenderer.sprite == null || panel == null)
        {
            return;
        }

        portraitVisual = CreateRuntimePortraitGraphic(spriteRenderer);
        spriteRenderer.enabled = false;
    }

    private GameObject CreateRuntimePortraitGraphic(SpriteRenderer sourceSpriteRenderer)
    {
        string runtimePortraitName = $"{sourceSpriteRenderer.gameObject.name}_UI";
        Transform existing = panel.transform.Find(runtimePortraitName);
        if (existing != null)
        {
            RectTransform existingRect = existing.GetComponent<RectTransform>();
            if (existingRect != null)
            {
                existingRect.anchoredPosition = new Vector2(sourceSpriteRenderer.transform.localPosition.x, sourceSpriteRenderer.transform.localPosition.y);
                existingRect.sizeDelta = ResolvePortraitSize(sourceSpriteRenderer);
            }

            Image existingImage = existing.GetComponent<Image>();
            if (existingImage != null)
            {
                existingImage.sprite = sourceSpriteRenderer.sprite;
                existingImage.preserveAspect = true;
            }

            return existing.gameObject;
        }

        GameObject portraitObject = new GameObject(runtimePortraitName, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(LayoutElement));
        RectTransform rectTransform = portraitObject.GetComponent<RectTransform>();
        rectTransform.SetParent(panel.transform, false);
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.anchoredPosition = new Vector2(sourceSpriteRenderer.transform.localPosition.x, sourceSpriteRenderer.transform.localPosition.y);
        rectTransform.sizeDelta = ResolvePortraitSize(sourceSpriteRenderer);

        Image image = portraitObject.GetComponent<Image>();
        image.sprite = sourceSpriteRenderer.sprite;
        image.preserveAspect = true;
        image.raycastTarget = false;

        LayoutElement layoutElement = portraitObject.GetComponent<LayoutElement>();
        layoutElement.ignoreLayout = true;

        return portraitObject;
    }

    private Vector2 ResolvePortraitSize(SpriteRenderer sourceSpriteRenderer)
    {
        float derivedHeight = Mathf.Clamp(
            Mathf.Max(Mathf.Abs(sourceSpriteRenderer.transform.localScale.x), Mathf.Abs(sourceSpriteRenderer.transform.localScale.y)) * 5f,
            96f,
            220f);

        if (sourceSpriteRenderer.sprite == null || sourceSpriteRenderer.sprite.rect.height <= 0f)
        {
            return new Vector2(derivedHeight, derivedHeight);
        }

        float aspect = sourceSpriteRenderer.sprite.rect.width / sourceSpriteRenderer.sprite.rect.height;
        float multiplier = Mathf.Max(0.1f, portraitUiSizeMultiplier);
        return new Vector2(derivedHeight * aspect * multiplier, derivedHeight * multiplier);
    }
}
