using UnityEngine;

/// <summary>
/// 폭탄피하기 미니게임에서 플레이어가 두 명 이상 올라와 있는지 감지하는 각각의 바닥
/// </summary>
public class DetectionFloor : MonoBehaviour
{
    int playerLimit = 5;
    /// <summary>
    ///  현재 올라와있는 플레이어의 수, 2명 이상이 되면 플레이어가 죽고, 처음부터 다시 시작.
    /// </summary>
    private int playersOnFloor = 0;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playersOnFloor++;
            //Debug.Log("OnTriggerEnter : " + playersOnFloor);

            if (playersOnFloor > playerLimit)
            {
                if (BaseGameManager.Instance.isGameOver)
                {
                    return;
                }
                Debug.Log("발판에 두명 이상 올라왔어요");
                //AvoidBombGameManager.Instance.RestartMiniGame();
                BaseGameManager.Instance.SendGameOverServerRpc();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        //Debug.Log("OnTriggerExit");
        if (other.CompareTag("Player"))
        {
            playersOnFloor--;
        }
    }

    public void SetPlayerLimit(int limit)
    {
        playerLimit = limit;
    }
}
