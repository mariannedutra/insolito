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
    private const float CanvasMargin = 32f;

    private static TouchGameplayOverlay instance;
    private static Sprite whiteSprite;

    private Canvas canvas;
    private RectTransform canvasRect;
    private RectTransform joystickZoneRect;
    private RectTransform joystickBaseRect;
    private RectTransform joystickKnobRect;
    private FloatingJoystickTouchZone joystickZone;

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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        RefreshSceneBindings();
    }

    private void RefreshSceneBindings()
    {
        EnsureEventSystem();
        EndJoystick();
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
            currentJoystickOrigin = ClampToCanvas(ScreenToCanvasPoint(screenPosition), joystickBaseRect.sizeDelta * 0.5f + Vector2.one * CanvasMargin);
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
