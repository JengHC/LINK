using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Unity.Netcode;
using System.Collections;

public class GameClearCanvas : MonoBehaviour
{
    [SerializeField] List<Button> selectTypeButtons;

    [SerializeField] List<GameObject> selectDisplay;

    [SerializeField] GameSelectCanvas gameSelectCanvas;

    public void EnableSelectButtons()
    {
        foreach (Button button in selectTypeButtons)
        {
            button.interactable = true;
        }
    }

    public void RandomPressed()
    {
        GameSelectManager.Instance.HandleGameSelectMethodSelected(GameSelectMethod.Random);
    }

    public void SelectPressed()
    {
        GameSelectManager.Instance.HandleGameSelectMethodSelected(GameSelectMethod.Select);

    }

    public void ShowSelected(GameSelectMethod gameSelectMethod)
    {
        StartCoroutine(SelectTypeSelected(gameSelectMethod));
    }

    public IEnumerator SelectTypeSelected(GameSelectMethod gameSelectMethod)
    {
        selectDisplay[(int)gameSelectMethod].SetActive(true);
        yield return new WaitForSeconds(2f);
        gameObject.SetActive(false);
        GameSelectManager.Instance.ActiveSelectCanvas(gameSelectMethod);
    }
}
