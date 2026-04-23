using UnityEngine;

public class TitleManager : MonoBehaviour
{
    public void StartPressed()
    {
        AudioManager.Instance.PlaySFX(SFXType.Confirm);
        SceneLoadManager.Instance.ToLobby();
    }

    public void OptionPressed()
    {
        AudioManager.Instance.PlaySFX(SFXType.Confirm);
        UIManager.Instance.ActiveSettingCanvas();
    }

    public void QuitPressed()
    {
        AudioManager.Instance.PlaySFX(SFXType.Confirm);
        UIManager.Instance.ActiveQuitConfirmCanvas();
    }
}
