using UnityEngine;

public class SceneManagement : Singleton<SceneManagement>
{
    public string SceneTransitionName { get; private set; }

    public void SetTransitionName(string transitionName)
    {
        this.SceneTransitionName = transitionName;
    }

    public void EndLevel()
    {
        Time.timeScale = 0f; // Isso aqui vai pausar o jogo
        Application.Quit(); // Depois tem que ver isso aqui melhor, porque vai fechar tudo

        // SceneManager.LoadScene("MainMenu"); // Descomenta isso para mudar para alguma cena padrão
    }
}
