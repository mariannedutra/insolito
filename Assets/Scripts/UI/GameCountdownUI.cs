using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// Simple local countdown that starts at a configurable time,
/// stops when the active challenge completes, and shows "finalizado".
/// </summary>
public class GameCountdownUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Text uiText;
    [SerializeField] private TextMeshProUGUI tmpText;

    [Header("Contagem")]
    [SerializeField] private float startSeconds = 120f; // 2 minutos
    [SerializeField] private bool autoStart = true;

    private float remaining;
    private bool running;
    private bool finished;
    public float RemainingAtFinish { get; private set; } = float.NaN;
    public float ElapsedAtFinish => Mathf.Max(0f, startSeconds - (float.IsNaN(RemainingAtFinish) ? remaining : RemainingAtFinish));

    private void OnEnable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StartListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void OnDisable()
    {
        if (EventManager.Instance != null)
        {
            EventManager.StopListening(ActiveChallengeHandler.ChallengeCompletedEvent, OnChallengeCompleted);
        }
    }

    private void Start()
    {
        remaining = Mathf.Max(0f, startSeconds);
        running = autoStart;
        finished = false;
        UpdateDisplay();
    }

    private void Update()
    {
        if (!running || finished) return;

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
        RemainingAtFinish = remaining;
        finished = true;
        running = false;
        ShowFinished();
    }

    private void ShowFinished()
    {
        // Exibe o tempo em que o desafio foi concluído.
        int minutes = Mathf.FloorToInt(remaining / 60f);
        int seconds = Mathf.FloorToInt(remaining % 60f);
        SetText($"finalizado em {minutes:00}:{seconds:00}");
    }

    private void UpdateDisplay()
    {
        if (finished)
        {
            ShowFinished();
            return;
        }

        int minutes = Mathf.FloorToInt(remaining / 60f);
        int seconds = Mathf.FloorToInt(remaining % 60f);
        SetText($"{minutes:00}:{seconds:00}");
    }

    private void SetText(string value)
    {
        if (uiText != null) uiText.text = value;
        if (tmpText != null) tmpText.text = value;
    }
}
