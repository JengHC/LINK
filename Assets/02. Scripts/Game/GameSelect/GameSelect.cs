using TMPro;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class GameSelect : MonoBehaviour
{
    public GameName gameName;

    [SerializeField] TextMeshProUGUI gameNameTmp;
    //  0번이 클리어 안한 거, 1번이 클리어 한 거
    [SerializeField] GameObject[] clearedStart;
    [SerializeField] GameObject gameSelected;
    

    public void SetGameName()
    {
        gameNameTmp.text = gameName.ToString();
    }

    public void SetThisGameClear()
    {
        clearedStart[0].SetActive(false);
        clearedStart[1].SetActive(true);
    }

    public void OnGameClick()
    {
        GameSelectManager.Instance.HandleGameSelected(gameName);
    }

    public void EnableClick()
    {
        GetComponent<Button>().interactable = true;
    }
    public void DisableClick()
    {
        GetComponent<Button>().interactable = false;
    }
    public void ShowSelected()
    {
        gameSelected.SetActive(true);
    }
}
