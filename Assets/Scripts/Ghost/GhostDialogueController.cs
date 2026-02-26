using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows Ghost dialogue when a challenge is completed.
/// Pauses the game while text is typing; unpauses on any key/mouse click.
/// </summary>
public class GhostDialogueController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject panel;               // The rectangle speech panel
    [SerializeField] private TextMeshProUGUI messageText;    // The TMP text inside the panel

    [Header("Timing")]
    [SerializeField] private float charsPerSecond = 40f;

    [Header("Templates")]
    [SerializeField] private string msg_0_45 = "Você terminou em {0:0} segundos! (template 0-45s)";
    [SerializeField] private string msg_46_90 = "Você terminou em {0:0} segundos! (template 46-90s)";
    [SerializeField] private string msg_91_120 = "Você terminou em {0:0} segundos! (template 91-120s)";
    [SerializeField] private string msg_121_plus = "Você terminou em {0:0} segundos! (template 121s+)";

    [Header("Optional")]
    [SerializeField] private GameCountdownUI countdownRef;

    private bool isShowing = false;
    private float previousTimeScale = 1f;
    private Coroutine typingRoutine;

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

    private void OnChallengeCompleted(Dictionary<string, object> payload)
    {
        float elapsed = 0f;
        if (countdownRef != null)
        {
            elapsed = countdownRef.ElapsedAtFinish;
        }
        else
        {
            // Fallback: time since level load
            elapsed = Time.timeSinceLevelLoad;
        }

        string template = ChooseTemplate(elapsed);
        string finalText = string.Format(template, elapsed);
        StartDialogue(finalText);
    }

    private string ChooseTemplate(float elapsed)
    {
        if (elapsed <= 45f) return msg_0_45;
        if (elapsed <= 90f) return msg_46_90;
        if (elapsed <= 120f) return msg_91_120;
        return msg_121_plus;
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

        // Wait for any key/mouse click to close (unpaused, so WaitForSeconds is fine)
        yield return new WaitUntil(() => Input.anyKeyDown);

        CloseDialogue();
    }

    private void CloseDialogue()
    {
        if (panel != null) panel.SetActive(false);
        isShowing = false;
    }
}
