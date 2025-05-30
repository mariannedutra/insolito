using UnityEngine;

public class GameTime : Singleton<GameTime>
{
    [Header("Game Time Settings")]
    [SerializeField] private float initialTimeInSeconds = 300f; // Default 5 minutes
    [SerializeField] private bool startAutomatically = true;

    private float remainingTime;
    private bool isCounting = false;

    private SceneManagement SceneManagement;

    private void Start()
    {
        remainingTime = initialTimeInSeconds;

        if (startAutomatically)
            StartCountdown();
    }

    private void Update()
    {
        if (!isCounting) return;

        remainingTime -= Time.deltaTime;

        if (remainingTime <= 0f)
        {
            remainingTime = 0f;
            isCounting = false;
            EndStageByTime();
        }
    }

    public void StartCountdown()
    {
        isCounting = true;
    }

    public void PauseCountdown()
    {
        isCounting = false;
    }

    public void AddTime(float seconds)
    {
        remainingTime += seconds;
    }

    public void RemoveTime(float seconds)
    {
        remainingTime -= seconds;
        if (remainingTime < 0f) remainingTime = 0f;
    }

    public float GetRemainingTime()
    {
        return remainingTime;
    }

    // Returns formatted time (00:00)
    public string GetFormattedTime()
    {
        int minutes = Mathf.FloorToInt(remainingTime / 60f);
        int seconds = Mathf.FloorToInt(remainingTime % 60f);
        return $"{minutes:00}:{seconds:00}";
    }

    private void EndStageByTime()
    {
        Debug.Log($"[GameTime] Stage ended due to time. Jogador sobreviveu durante {initialTimeInSeconds - remainingTime:F2} segundos.");
        SceneManagement.Instance.EndLevel();
    }

    public void EndStageManually()
    {
        isCounting = false;
        Debug.Log($"[GameTime] Stage ended manually. Jogador sobreviveu durante {initialTimeInSeconds - remainingTime:F2} segundos.");
        SceneManagement.Instance.EndLevel();
    }

    public void PlayerDied()
    {
        isCounting = false;
        Debug.Log($"[GameTime] Jogador sobreviveu durante {initialTimeInSeconds - remainingTime:F2} segundos.");
        SceneManagement.Instance.EndLevel();
    }

    private void OnApplicationQuit()
    {
        isCounting = false;
        Debug.Log($"[GameTime] Jogador sobreviveu durante {initialTimeInSeconds - remainingTime:F2} segundos.");
        SceneManagement.Instance.EndLevel();
    }
}
