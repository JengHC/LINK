using System.Collections;
using UnityEngine;

/// <summary>
/// 폭탄, 생성 후 StartBomb을 한 번 해줘야함
/// 폭탄 터지는 지연시간을 파라미터로 받기 위해
/// </summary>
public class TimeBomb : MonoBehaviour
{
    /// <summary>
    ///  폭탄 범위 안에 있는 
    /// </summary>
    private int playersInExplosionArea = 0;

    public void StartBomb(int seconds)
    {
        StartCoroutine(StartBombCoroutine(seconds));
    }

    IEnumerator StartBombCoroutine(int seconds)
    {
        yield return new WaitForSeconds(seconds);

        Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Instantiate(
            ((AvoidBombGameManager)BaseGameManager.Instance).ExplosionEffect, transform.position, Quaternion.identity);
        StopAllCoroutines();
        CheckPlayerInArea();
    }

    /// <summary>
    ///  폭탄 터지는 범위 안에 플레이어가 있는지 확인하고 게임 재시작
    /// </summary>
    private void CheckPlayerInArea()
    {
        if(playersInExplosionArea > 0)
        {
            Debug.Log("폭탄 맞음");
            //AvoidBombGameManager.Instance.RestartMiniGame();
            BaseGameManager.Instance.SendGameOverServerRpc();
        }
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playersInExplosionArea++;
            //Debug.Log("In : " + playersInExplosionArea);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playersInExplosionArea--;
            //Debug.Log("Out : " + playersInExplosionArea);
        }
    }
}
