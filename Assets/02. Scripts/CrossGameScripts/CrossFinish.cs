using UnityEngine;

public class CrossFinish : MonoBehaviour
{
    public int winCount = 2;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            winCount -= 1;
            if (winCount <= 0)
            {
                BaseGameManager.Instance.GameClear();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            winCount += 1;
        }
    }

}
