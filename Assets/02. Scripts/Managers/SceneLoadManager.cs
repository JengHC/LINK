using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoadManager : MonoBehaviour
{
    private static SceneLoadManager instance;

    public static SceneLoadManager Instance
    {
        get
        {
            return instance;
        }
    }
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            // 게임 첫 실행
            InitGame();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    [SerializeField] GameObject LoadingCanvas;

    [SerializeField] string titleSceneName;
    [SerializeField] string uiSceneName;
    [SerializeField] string lobbySceneName;

    private string currentSceneName;    // 현재 씬이름 저장

    void InitGame()
    {
        SceneManager.LoadSceneAsync(titleSceneName, LoadSceneMode.Additive);
        currentSceneName = titleSceneName;
    }

    public void ToTitle()
    {
        SwitchScene(titleSceneName, currentSceneName);
        currentSceneName = titleSceneName;
    }

    public void ToLobby()
    {
        SwitchScene(lobbySceneName, currentSceneName);
        currentSceneName = lobbySceneName;
    }

    async void SwitchScene(string newScene, string oldScene)
    {
        LoadingCanvas.SetActive(true);

        await SceneManager.LoadSceneAsync(newScene, LoadSceneMode.Additive);
        await SceneManager.UnloadSceneAsync(oldScene);
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(newScene));

        currentSceneName = newScene;    // 새로 로드한 씬을 변수로 저장

        LoadingCanvas.SetActive(false);
    }

}
