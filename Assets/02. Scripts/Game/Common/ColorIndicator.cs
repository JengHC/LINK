using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ColorIndicator : MonoBehaviour
{
    [SerializeField] Image playerColor;
    [SerializeField] List<Vector3> playerColors;
    
    public void SetColor(int index)
    {
        Vector3 colorVec = playerColors[index];
        playerColor.color = new Color(colorVec.x, colorVec.y, colorVec.z, 1);
    }
}
