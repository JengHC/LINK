using UnityEngine;

public class UIManager : MonoBehaviour
{

    #region 教臂沛 贸府
    private static UIManager instance;

    public static UIManager Instance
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
        }
        else
        {
            Destroy(gameObject);
        }
    }
    #endregion 

    async void Start()
    {
        if (await ClientSingleton.Instance.InitAsync())
        {
            Debug.Log("ClientSingleton.InitAsync 己傍");
        }
        else
        {
            Debug.Log("ClientSingleton.InitAsync 角菩");
        }
    }

    [SerializeField] GameObject settingCanvas;
    [SerializeField] GameObject quitConfirmCanvas;
    [SerializeField] GameObject loadingCanvas;

    public void ActiveSettingCanvas()
    {
        settingCanvas.SetActive(true);
    }
    public void ActiveQuitConfirmCanvas()
    {
        quitConfirmCanvas.SetActive(true);
    }
    public void ActiveLoadingCanvas()
    {
        loadingCanvas.SetActive(true);
    }
    public void DeactiveLoadingCanvas()
    {
        loadingCanvas.SetActive(false);
    }
    public void QuitConfirmPressed()
    {
        AudioManager.Instance.PlaySFX(SFXType.Confirm);
        Application.Quit();
    }

    public void QuitCancelPressed()
    {
        AudioManager.Instance.PlaySFX(SFXType.Cancel);
        quitConfirmCanvas.SetActive(false);
    }

}
