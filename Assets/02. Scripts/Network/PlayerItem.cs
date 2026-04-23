using TMPro;
using UnityEngine;

public class PlayerItem : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI playerNameTmp;
    public void SetItem(string playerName)
    {
        playerNameTmp.text = playerName;
    }
}
