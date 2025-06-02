// LoadSceneRewardSO.cs
using UnityEngine;
using UnityEngine.SceneManagement; // Necessário para carregar cenas

[CreateAssetMenu(fileName = "NewLoadSceneReward", menuName = "Challenges/Rewards/Load Scene")]
public class LoadSceneRewardSO : ChallengeReward
{
    [Header("Configuração da Recompensa de Carregar Cena")]
    [Tooltip("Nome da cena a ser carregada. Deve corresponder exatamente ao nome da cena no Build Settings.")]
    public string sceneNameToLoad;

    public override void GrantReward(PlayerController player)
    {
        if (string.IsNullOrEmpty(sceneNameToLoad))
        {
            Debug.LogError($"LoadSceneRewardSO: 'sceneNameToLoad' não está definido em '{this.name}'. Não é possível carregar a cena.", this);
            return;
        }

        Debug.Log($"LoadSceneRewardSO: Carregando cena '{sceneNameToLoad}'.");
        // Local para adicionar lógica de transição de cena (fade, tela de loading) aqui se desejar.
        SceneManager.LoadScene(sceneNameToLoad);
    }
}