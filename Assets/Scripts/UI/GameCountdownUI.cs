using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Countdown that resets for each logical operator currently shown in the panel.
/// It stays visible as mm:ss at all times and freezes on the last value until the next challenge loads.
/// </summary>
public class GameCountdownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text uiText;
    [SerializeField] private TextMeshProUGUI tmpText;

    [Header("Contagem")]
    [SerializeField] private float startSeconds = 120f;
    [SerializeField] private bool autoStart = true;

    private float remaining;
    private bool running;
    private string activeChallengeId = "";

    public float RemainingAtFinish { get; private set; } = float.NaN;
    public float ElapsedAtFinish => Mathf.Max(0f, startSeconds - (float.IsNaN(RemainingAtFinish) ? remaining : RemainingAtFinish));

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeUIDataReadyEvent, OnChallengeLoaded);
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void Start()
    {
        ResetCountdown();
    }

    private void Update()
    {
        if (!running)
        {
            return;
        }

        remaining -= Time.deltaTime;
        if (remaining <= 0f)
        {
            remaining = 0f;
            running = false;
        }

        UpdateDisplay();
    }

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        if (payload != null &&
            payload.TryGetValue("challengeData", out var challengeObj) &&
            challengeObj is LogicalChallengeData challengeData &&
            !string.IsNullOrEmpty(activeChallengeId) &&
            challengeData.challengeID != activeChallengeId)
        {
            return;
        }

        RemainingAtFinish = remaining;
        running = false;
        UpdateDisplay();
    }

    private void OnChallengeLoaded(Dictionary<string, object> payload)
    {
        if (payload != null &&
            payload.TryGetValue("challengeData", out var challengeObj) &&
            challengeObj is LogicalChallengeData challengeData &&
            !string.IsNullOrEmpty(challengeData.challengeID))
        {
            string loadedChallengeId = challengeData.challengeID;
            bool isNewChallenge = loadedChallengeId != activeChallengeId;
            activeChallengeId = loadedChallengeId;

            if (isNewChallenge)
            {
                ResetCountdown();
            }
        }
    }

    private void UpdateDisplay()
    {
        int minutes = Mathf.FloorToInt(remaining / 60f);
        int seconds = Mathf.FloorToInt(remaining % 60f);
        SetText($"{minutes:00}:{seconds:00}");
    }

    private void SetText(string value)
    {
        if (uiText != null)
        {
            uiText.text = value;
        }

        if (tmpText != null)
        {
            tmpText.text = value;
        }
    }

    private void ResetCountdown()
    {
        remaining = Mathf.Max(0f, startSeconds);
        RemainingAtFinish = float.NaN;
        running = autoStart;
        UpdateDisplay();
    }
}
