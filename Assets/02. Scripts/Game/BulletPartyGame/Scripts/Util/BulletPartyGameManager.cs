using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.UI;

public class BulletPartyGameManager : BaseGameManager
{
    public GameObject gameOverPanel;

    private int currentPatternIndex = 0;

    ObjectManager objectManager;
    [SerializeField] GameObject monsterServerProjectile;

    [SerializeField] Transform bossTransform;

    [SerializeField] Image hpBar;

    public int clientAttackDamage = 2;

    public NetworkVariable<int> bossHp;

    List<GameObject> serverBullets;

    [SerializeField] TimerUI timerUI;

    public override void OnNetworkSpawn()
    {
        OnGameStopHandler += ClearAllProjectile;
        OnGameStartHandler += ResetHp;
        OnGameStartHandler += ResetTimer;
        objectManager = gameObject.GetComponent<ObjectManager>();
        base.OnNetworkSpawn();
        serverBullets = new List<GameObject>();
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        OnGameStopHandler -= ClearAllProjectile;
        OnGameStartHandler -= ResetHp;
        OnGameStartHandler -= ResetTimer;
    }

    private void ClearAllProjectile()
    {
        if (serverBullets == null)
        {
            return;
        }
        foreach (GameObject go in serverBullets)
        {
            if (go != null)
            {
                Destroy(go);
            }
        }
        serverBullets.Clear();
        DisableAllProjectilesClientRpc();
    }

    [ClientRpc]
    void DisableAllProjectilesClientRpc()
    {
        objectManager.DisableAllProjectiles();
    }

    private void ResetHp()
    {
        bossHp.Value = 100;
        UpdateHpBarClientRpc();
    }

    void ResetTimer()
    {
        ResetTimerClientRpc();
    }

    [ClientRpc]
    void ResetTimerClientRpc()
    {
        timerUI.ResetTime();
    }

    public override void GameRoutine()
    {
        StartCoroutine(BulletGameRoutine());
    }

    IEnumerator BulletGameRoutine()
    {
        while (!isGameOver)
        {
            currentPatternIndex = (currentPatternIndex + 1) % 3;
            switch (currentPatternIndex)
            {
                case 0:
                    FireShotServerRpc();
                    break;
                case 1:
                    FireArcServerRpc();
                    break;
                case 2:
                    FireAroundServerRpc();
                    break;
            }
            yield return new WaitForSeconds(1f);
        }
        yield break;
    }

    public void BossTakeDamage()
    {
        bossHp.Value -= clientAttackDamage;
        if (bossHp.Value <= 0)
        {
            GameClear();
        }
        UpdateHpBarClientRpc();
    }

    [ClientRpc]
    void UpdateHpBarClientRpc()
    {
        hpBar.fillAmount = (float)bossHp.Value / 100;
    }

    [ServerRpc]
    void FireShotServerRpc()
    {
        bossTransform.Rotate(0f, 45f, 0f);
        //Debug.Log("[FireShot] 실행");
        for (int i = 0; i < 15; i++)
        {
            GameObject serverProjectile = Instantiate(monsterServerProjectile, bossTransform.position, default);
            serverBullets.Add(serverProjectile);

            //  방향 설정
            float angle = Random.Range(0f, 360f);
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Vector3 dirVec = rot * Vector3.forward;  // XZ 평면 내 방향

            Rigidbody rigid = serverProjectile.GetComponent<Rigidbody>();
            rigid.AddForce(dirVec * 4, ForceMode.Impulse);

            FireShotClientRpc(dirVec);
        }
    }

    [ServerRpc]
    void FireArcServerRpc()
    {
        bossTransform.Rotate(0f, 45f, 0f);
        //Debug.Log("[FireArc] 실행");
        int bulletCount = 10;       // 발사할 총알 개수
        float arcAngle = 120f;      // 전체 아크 범위

        for (int i = 0; i < bulletCount; i++)
        {
            GameObject serverProjectile = Instantiate(monsterServerProjectile, bossTransform.position, default);
            serverBullets.Add(serverProjectile);

            Rigidbody rigid = serverProjectile.GetComponent<Rigidbody>();

            float angleOffset = Mathf.Lerp(-arcAngle / 2, arcAngle / 2, (float)i / (bulletCount - 1));
            Vector3 dirVec = Quaternion.AngleAxis(angleOffset, Vector3.up) * transform.forward;

            rigid.AddForce(dirVec.normalized * 5, ForceMode.Impulse);

            FireArcClientRpc(dirVec);
        }
    }

    [ServerRpc]
    void FireAroundServerRpc()
    {        
        //Debug.Log("[FireAround] 실행");
        int bulletCount = 30;       // 발사 총알 개수
        for (int i = 0; i < bulletCount; i++)
        {
            GameObject serverProjectile = Instantiate(monsterServerProjectile, bossTransform.position, default);
            serverBullets.Add(serverProjectile);

            Rigidbody rigid = serverProjectile.GetComponent<Rigidbody>();

            float angle = 360f * i / bulletCount;
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Vector3 dirVec = rot * Vector3.forward;

            rigid.AddForce(dirVec * 5, ForceMode.Impulse);

            FireAroundClientRpc(dirVec);
        }

    }

    #region 이하 세 메서드는 클라이언트에서 보이는 가짜 총알
    [ClientRpc]
    void FireShotClientRpc(Vector3 dirVec)
    {
        GameObject bullet = objectManager.MakeObj("BulletBossB");
        bullet.transform.position = bossTransform.position;

        Rigidbody rigid = bullet.GetComponent<Rigidbody>();

        rigid.linearVelocity = Vector3.zero;
        rigid.angularVelocity = Vector3.zero;

        rigid.AddForce(dirVec * 4, ForceMode.Impulse);
    }

    [ClientRpc]
    void FireArcClientRpc(Vector3 dirVec)
    {
        GameObject bullet = objectManager.MakeObj("BulletBossA");
        bullet.transform.position = bossTransform.position;

        Rigidbody rigid = bullet.GetComponent<Rigidbody>();

        rigid.linearVelocity = Vector3.zero;
        rigid.angularVelocity = Vector3.zero;

        rigid.AddForce(dirVec.normalized * 5, ForceMode.Impulse);
    }

    // FireAround: 오브젝트를 기준으로 XZ 평면에서 360° 방향에 총알 발사
    [ClientRpc]
    void FireAroundClientRpc(Vector3 dirVec)
    {
        GameObject bullet = objectManager.MakeObj("BulletBossB");
        bullet.transform.position = bossTransform.position;

        Rigidbody rigid = bullet.GetComponent<Rigidbody>();

        rigid.linearVelocity = Vector3.zero;
        rigid.angularVelocity = Vector3.zero;

        rigid.AddForce(dirVec * 5, ForceMode.Impulse);
    }
    #endregion
}
