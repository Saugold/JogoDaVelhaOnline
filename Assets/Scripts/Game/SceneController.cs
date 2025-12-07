using Unity.Netcode;
using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneController : MonoBehaviour
{
    public static SceneController instance;
    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
    }
    public void ChangeScene(string sceneName)
    {
        GameModeManager.StartMultiplayer();
        if (NetworkManager.Singleton.IsServer)
        {

            NetworkManager.Singleton.SceneManager.LoadScene(sceneName, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("Apenas o servidor pode iniciar a troca de cena.");
        }
    }
    public void ReloadScene()
    {
        if (GameModeManager.IsMultiplayer == false)
        {
            Debug.LogWarning("Recarregamento de cena offline.");
            string currentScene = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(currentScene);
            return;
        }
        if (NetworkManager.Singleton.IsServer)
        {
            string currentScene = SceneManager.GetActiveScene().name;
            NetworkManager.Singleton.SceneManager.LoadScene(currentScene, LoadSceneMode.Single);
        }
        else
        {
            Debug.LogWarning("Apenas o servidor pode reiniciar a cena.");
        }
    }
    public void OfflineChangeScene(string sceneName)
    {
        GameModeManager.StartSingleplayer();
        SceneManager.LoadScene(sceneName);
    }
}
