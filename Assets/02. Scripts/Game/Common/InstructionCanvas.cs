using TMPro;
using UnityEngine;

public class InstructionCanvas : MonoBehaviour
{
    float activeSecond;
    [SerializeField] TextMeshProUGUI gameTitleTmp;
    [SerializeField] TextMeshProUGUI descriptionTmp;

    public void ShowInstructionCanvas(float second)
    {
        gameObject.SetActive(true);
        activeSecond = second;

    }

    public void SetGameTmp(string gameTitle,string description)
    {
        gameTitleTmp.text = gameTitle;
        descriptionTmp.text = description;
    }

    private void Update()
    {
        if (activeSecond < 0)
        {
            gameObject.SetActive(false);
            return;
        }
        activeSecond -= Time.deltaTime;

    }
}
