// Assets/Scripts/Rooms/RoomManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Responsável por transicionar entre salas (cenas) usando o padrão Singleton<T>.
/// </summary>
public class RoomManager : Singleton<RoomManager>
{
    [Header("Configuração inicial")]
    [SerializeField] private RoomData startingRoom;
    [SerializeField] private float fadeTime = 0.5f;
    [SerializeField] private CanvasGroup fader;   // Painel preto no UI

    private RoomData _currentRoom;
    private bool _isTransitioning;

    /*  Awake herdado do Singleton<T>
        — garante Instance e DontDestroyOnLoad.
        — NÃO coloque lógica adicional aqui; use OnEnable/Start. */

    private IEnumerator Start()
    {
        // Carrega a primeira sala após o Core abrir
        if (startingRoom != null)
            yield return LoadRoomAsync(startingRoom, firstLoad: true);
    }

    /* -------------------------- API PÚBLICA -------------------------- */
    /// <summary>Chame para mover o jogador até a próxima sala.</summary>
    public void GoTo(RoomData nextRoom)
    {
        if (_isTransitioning || nextRoom == null || nextRoom == _currentRoom) return;
        StartCoroutine(LoadRoomAsync(nextRoom, firstLoad: false));
    }

    /* ---------------------- LÓGICA DE TRANSIÇÃO ---------------------- */
    private IEnumerator LoadRoomAsync(RoomData targetRoom, bool firstLoad)
    {
        _isTransitioning = true;
        yield return Fade(1);                                  // Fade‑out

        // Carrega cena destino de forma aditiva
        AsyncOperation loadOp =
            SceneManager.LoadSceneAsync(targetRoom.sceneName, LoadSceneMode.Additive);
        while (!loadOp.isDone) yield return null;

        // Posiciona o player na spawnPosition da nova sala
        GameObject player = GameObject.FindWithTag("Player");
        if (player != null) player.transform.position = targetRoom.spawnPosition;

        // Descarrega sala anterior (exceto no primeiro load)
        if (!firstLoad && _currentRoom != null)
            SceneManager.UnloadSceneAsync(_currentRoom.sceneName);

        _currentRoom = targetRoom;
        yield return Fade(0);                                  // Fade‑in
        _isTransitioning = false;
    }

    /* --------------------------- FADE --------------------------- */
    private IEnumerator Fade(float targetAlpha)
    {
        if (fader == null) yield break;
        float start = fader.alpha;

        for (float t = 0; t < fadeTime; t += Time.unscaledDeltaTime)
        {
            fader.alpha = Mathf.Lerp(start, targetAlpha, t / fadeTime);
            yield return null;
        }
        fader.alpha = targetAlpha;
    }
}
