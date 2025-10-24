using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameCountdownUI : MonoBehaviour
{
    [SerializeField] private Text uiText;
    [SerializeField] private TextMeshProUGUI tmpText;

    private bool hasLoggedMissingGameTime;

    private void Update()
    {
        if (GameTime.Instance == null)
        {
            if (!hasLoggedMissingGameTime)
            {
                hasLoggedMissingGameTime = true;
                Debug.LogWarning("GameCountdownUI: GameTime.Instance não está disponível. O contador será atualizado quando o GameTime estiver ativo.", this);
            }
            return;
        }

        string time = GameTime.Instance.GetFormattedTime();

        if (uiText != null)
            uiText.text = time;

        if (tmpText != null)
            tmpText.text = time;
    }
}
