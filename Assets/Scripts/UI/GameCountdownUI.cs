using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameCountdownUI : MonoBehaviour
{
    [SerializeField] private Text uiText;
    [SerializeField] private TextMeshProUGUI tmpText;

    private void Update()
    {
        string time = GameTime.Instance.GetFormattedTime();

        if (uiText != null)
            uiText.text = time;

        if (tmpText != null)
            tmpText.text = time;
    }
}
