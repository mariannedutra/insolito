using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
[RequireComponent(typeof(CanvasScaler))]
[RequireComponent(typeof(GraphicRaycaster))]
public class TouchGameplayOverlay : MonoBehaviour
{
    private const string FloatingModePrefKey = "insolito.touch.joystick.floating";
    private const float JoystickRadius = 110f;
    private const float PromptMargin = 32f;

    private static TouchGameplayOverlay instance;
    private static Sprite whiteSprite;

    private Canvas canvas;
    private RectTransform canvasRect;
    private RectTransform joystickZoneRect;
    private RectTransform joystickBaseRect;
    private RectTransform joystickKnobRect;
    private RectTransform interactionButtonRect;
    private RectTransform promptLayerRect;
    private FloatingJoystickTouchZone joystickZone;
    private Button interactionButton;

    private PlayerInteraction playerInteraction;
    private Vector2 currentJoystickOrigin;
    private bool joystickFloatingMode;
    private bool joystickActive;
    private bool showJoystickControls;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStaticState()
    {
        instance = null;
        whiteSprite = null;
        TouchGameplayInput.ClearMovement();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Bootstrap()
    {
        if (instance == null)
        {
            GameObject root = new GameObject(
                "TouchGameplayOverlay",
                typeof(RectTransform),
                typeof(Canvas),
                typeof(CanvasScaler),
                typeof(GraphicRaycaster),
                typeof(TouchGameplayOverlay));

            instance = root.GetComponent<TouchGameplayOverlay>();
            DontDestroyOnLoad(root);
        }

        instance.RefreshSceneBindings();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        canvas = GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -100;
        canvas.pixelPerfect = false;

        CanvasScaler scaler = GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        canvasRect = GetComponent<RectTransform>();
        showJoystickControls = Application.isMobilePlatform || Application.isEditor || Debug.isDebugBuild;
        joystickFloatingMode = PlayerPrefs.GetInt(FloatingModePrefKey, 1) == 1;

        BuildOverlay();
        SceneManager.sceneLoaded += OnSceneLoaded;
        RefreshSceneBindings();
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }
    }

    private void Update()
    {
        if (playerInteraction == null)
        {
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        }

        UpdateInteractionPrompt();
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshSceneBindings();
    }

    private void RefreshSceneBindings()
    {
        EnsureEventSystem();
        playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        EndJoystick();

        if (interactionButton != null)
        {
            interactionButton.gameObject.SetActive(false);
        }
    }

    private void BuildOverlay()
    {
        joystickZoneRect = CreateRect("JoystickZone", transform);
        joystickZoneRect.anchorMin = new Vector2(0f, 0f);
        joystickZoneRect.anchorMax = new Vector2(0.45f, 1f);
        joystickZoneRect.offsetMin = Vector2.zero;
        joystickZoneRect.offsetMax = Vector2.zero;

        Image zoneImage = joystickZoneRect.gameObject.AddComponent<Image>();
        zoneImage.sprite = GetWhiteSprite();
        zoneImage.color = new Color(1f, 1f, 1f, 0.002f);
        zoneImage.raycastTarget = true;

        joystickZone = joystickZoneRect.gameObject.AddComponent<FloatingJoystickTouchZone>();
        joystickZone.Configure(this);

        joystickBaseRect = CreateRect("JoystickBase", transform);
        joystickBaseRect.anchorMin = new Vector2(0f, 0f);
        joystickBaseRect.anchorMax = new Vector2(0f, 0f);
        joystickBaseRect.sizeDelta = new Vector2(JoystickRadius * 2f, JoystickRadius * 2f);

        Image joystickBaseImage = joystickBaseRect.gameObject.AddComponent<Image>();
        joystickBaseImage.sprite = GetWhiteSprite();
        joystickBaseImage.color = new Color(0.08f, 0.08f, 0.12f, 0.42f);
        joystickBaseImage.raycastTarget = false;

        joystickKnobRect = CreateRect("JoystickKnob", joystickBaseRect);
        joystickKnobRect.anchorMin = new Vector2(0.5f, 0.5f);
        joystickKnobRect.anchorMax = new Vector2(0.5f, 0.5f);
        joystickKnobRect.pivot = new Vector2(0.5f, 0.5f);
        joystickKnobRect.sizeDelta = new Vector2(90f, 90f);
        joystickKnobRect.anchoredPosition = Vector2.zero;

        Image joystickKnobImage = joystickKnobRect.gameObject.AddComponent<Image>();
        joystickKnobImage.sprite = GetWhiteSprite();
        joystickKnobImage.color = new Color(1f, 1f, 1f, 0.88f);
        joystickKnobImage.raycastTarget = false;

        promptLayerRect = CreateRect("PromptLayer", transform);
        promptLayerRect.anchorMin = Vector2.zero;
        promptLayerRect.anchorMax = Vector2.one;
        promptLayerRect.offsetMin = Vector2.zero;
        promptLayerRect.offsetMax = Vector2.zero;

        Canvas promptCanvas = promptLayerRect.gameObject.AddComponent<Canvas>();
        promptCanvas.overrideSorting = true;
        promptCanvas.sortingOrder = 100;
        promptLayerRect.gameObject.AddComponent<GraphicRaycaster>();

        interactionButtonRect = CreateRect("InteractionButton", promptLayerRect);
        interactionButtonRect.anchorMin = new Vector2(0.5f, 0.5f);
        interactionButtonRect.anchorMax = new Vector2(0.5f, 0.5f);
        interactionButtonRect.pivot = new Vector2(0.5f, 0.5f);
        interactionButtonRect.sizeDelta = new Vector2(92f, 92f);

        Image interactionButtonImage = interactionButtonRect.gameObject.AddComponent<Image>();
        interactionButtonImage.sprite = GetWhiteSprite();
        interactionButtonImage.color = new Color(0.12f, 0.16f, 0.1f, 0.92f);

        interactionButton = interactionButtonRect.gameObject.AddComponent<Button>();
        interactionButton.targetGraphic = interactionButtonImage;
        interactionButton.onClick.AddListener(TriggerExplicitInteraction);

        TextMeshProUGUI interactionLabel = CreateLabel(interactionButtonRect, 44f);
        interactionLabel.text = "E";

        interactionButton.gameObject.SetActive(false);
        ApplyJoystickModeVisuals();
    }

    public void BeginJoystick(Vector2 screenPosition)
    {
        if (!showJoystickControls)
        {
            return;
        }

        joystickActive = true;

        if (joystickFloatingMode)
        {
            currentJoystickOrigin = ClampToCanvas(ScreenToCanvasPoint(screenPosition), joystickBaseRect.sizeDelta * 0.5f + Vector2.one * PromptMargin);
            joystickBaseRect.anchoredPosition = currentJoystickOrigin;
            joystickBaseRect.gameObject.SetActive(true);
        }
        else
        {
            currentJoystickOrigin = GetFixedJoystickAnchor();
            joystickBaseRect.anchoredPosition = currentJoystickOrigin;
            joystickBaseRect.gameObject.SetActive(true);
        }
    }

    public void MoveJoystick(Vector2 screenPosition)
    {
        if (!showJoystickControls || !joystickActive)
        {
            return;
        }

        Vector2 localPoint = ScreenToCanvasPoint(screenPosition);
        Vector2 delta = Vector2.ClampMagnitude(localPoint - currentJoystickOrigin, JoystickRadius);

        joystickKnobRect.anchoredPosition = delta;
        TouchGameplayInput.SetMovement(delta / JoystickRadius);
    }

    public void EndJoystick()
    {
        joystickActive = false;
        TouchGameplayInput.ClearMovement();

        if (joystickKnobRect != null)
        {
            joystickKnobRect.anchoredPosition = Vector2.zero;
        }

        if (joystickBaseRect == null)
        {
            return;
        }

        if (!showJoystickControls || joystickFloatingMode)
        {
            joystickBaseRect.gameObject.SetActive(false);
            return;
        }

        joystickBaseRect.gameObject.SetActive(true);
        joystickBaseRect.anchoredPosition = GetFixedJoystickAnchor();
    }

    private void ApplyJoystickModeVisuals()
    {
        if (joystickZoneRect != null)
        {
            joystickZoneRect.gameObject.SetActive(showJoystickControls);
        }

        if (!showJoystickControls || joystickBaseRect == null)
        {
            if (joystickBaseRect != null)
            {
                joystickBaseRect.gameObject.SetActive(false);
            }
            return;
        }

        if (joystickFloatingMode)
        {
            joystickBaseRect.gameObject.SetActive(false);
        }
        else
        {
            joystickBaseRect.gameObject.SetActive(true);
            joystickBaseRect.anchoredPosition = GetFixedJoystickAnchor();
        }
    }

    private void TriggerExplicitInteraction()
    {
        if (playerInteraction == null)
        {
            playerInteraction = FindFirstObjectByType<PlayerInteraction>();
        }

        playerInteraction?.TryInteractWithClosestObject();
    }

    private void UpdateInteractionPrompt()
    {
        if (interactionButton == null ||
            playerInteraction == null ||
            !playerInteraction.ShowFloatingInteractionButton ||
            !playerInteraction.HasExplicitInteractableInRange ||
            playerInteraction.CurrentExplicitInteractableTransform == null)
        {
            if (interactionButton != null)
            {
                interactionButton.gameObject.SetActive(false);
            }
            return;
        }

        Camera worldCamera = Camera.main;
        if (worldCamera == null)
        {
            interactionButton.gameObject.SetActive(false);
            return;
        }

        Vector3 worldPoint = playerInteraction.CurrentExplicitInteractableTransform.position + Vector3.up * 0.8f;
        Vector3 screenPoint = worldCamera.WorldToScreenPoint(worldPoint);
        if (screenPoint.z <= 0f)
        {
            interactionButton.gameObject.SetActive(false);
            return;
        }

        Vector2 localPoint = ScreenToCanvasPoint(screenPoint);
        Vector2 clampedPoint = ClampToCanvas(localPoint, interactionButtonRect.sizeDelta * 0.5f + Vector2.one * PromptMargin);

        interactionButtonRect.anchoredPosition = clampedPoint;
        if (!interactionButton.gameObject.activeSelf)
        {
            interactionButton.gameObject.SetActive(true);
        }
    }

    private void EnsureEventSystem()
    {
        EventSystem existingEventSystem = EventSystem.current;
        if (existingEventSystem == null)
        {
            existingEventSystem = FindFirstObjectByType<EventSystem>();
        }

        if (existingEventSystem != null)
        {
            return;
        }

        GameObject eventSystemObject = new GameObject(
            "RuntimeEventSystem",
            typeof(EventSystem),
            typeof(StandaloneInputModule));

        SceneManager.MoveGameObjectToScene(eventSystemObject, SceneManager.GetActiveScene());
    }

    private Vector2 ScreenToCanvasPoint(Vector2 screenPoint)
    {
        Camera eventCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect, screenPoint, eventCamera, out Vector2 localPoint);
        return localPoint;
    }

    private Vector2 GetFixedJoystickAnchor()
    {
        return new Vector2(220f, 220f);
    }

    private Vector2 ClampToCanvas(Vector2 localPoint, Vector2 margins)
    {
        Rect rect = canvasRect.rect;
        float minX = rect.xMin + margins.x;
        float maxX = rect.xMax - margins.x;
        float minY = rect.yMin + margins.y;
        float maxY = rect.yMax - margins.y;

        return new Vector2(
            Mathf.Clamp(localPoint.x, minX, maxX),
            Mathf.Clamp(localPoint.y, minY, maxY));
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        return go.GetComponent<RectTransform>();
    }

    private static TextMeshProUGUI CreateLabel(RectTransform parent, float fontSize)
    {
        RectTransform labelRect = CreateRect("Label", parent);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = Vector2.zero;
        labelRect.offsetMax = Vector2.zero;

        TextMeshProUGUI label = labelRect.gameObject.AddComponent<TextMeshProUGUI>();
        if (TMP_Settings.defaultFontAsset != null)
        {
            label.font = TMP_Settings.defaultFontAsset;
        }

        label.text = string.Empty;
        label.fontSize = fontSize;
        label.alignment = TextAlignmentOptions.Center;
        label.color = Color.white;
        label.raycastTarget = false;
        return label;
    }

    private static Sprite GetWhiteSprite()
    {
        if (whiteSprite == null)
        {
            Texture2D texture = Texture2D.whiteTexture;
            whiteSprite = Sprite.Create(
                texture,
                new Rect(0f, 0f, texture.width, texture.height),
                new Vector2(0.5f, 0.5f));
        }

        return whiteSprite;
    }
}
