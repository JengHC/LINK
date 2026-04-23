using System.Collections;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class BlockPathGameManager : BaseGameManager
{
    [SerializeField] GameObject enemy;

    List<GameObject> spawnedEnemies = new List<GameObject>();

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        OnGameStopHandler += DeleteSpawnedEnemies;
    }

    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        OnGameStopHandler -= DeleteSpawnedEnemies;
    }

    void SpawnEnemy(int count, bool isFast)
    {
        HashSet<Vector3> spawnPositionSet = GetSpawnPosition(count);
        GameObject go = null;
        foreach (Vector3 spawnPos in spawnPositionSet)
        {
            go = Instantiate(enemy, spawnPos, Quaternion.identity);
            go.GetComponent<NetworkObject>().Spawn();
            spawnedEnemies.Add(go);
            if (isFast)
            {
                go.GetComponent<BlockPathGameEnemy>().SetFast();
            }
        }
    }
    private HashSet<Vector3> GetSpawnPosition(int count)
    {
        HashSet<Vector3> vectorSet = new HashSet<Vector3>(); 
        //  혹시 탈출 못 할 경우를 대비해 while(true)대신
        for (int i = 0; i < 1000; ++i)
        {
            if (vectorSet.Count >= count)
            {
                return vectorSet;
            }
            switch (Random.Range(0, 4))
            {
                case 0:
                    vectorSet.Add(new Vector3(15f, 1.5f, 0));
                    break;
                case 1:
                    vectorSet.Add(new Vector3(-15f, 1.5f, 0));
                    break;
                case 2:
                    vectorSet.Add(new Vector3(0, 1.5f, 15f));
                    break;
                case 3:
                    vectorSet.Add(new Vector3(0, 1.5f, -15f));
                    break;
                default:
                    Debug.LogError("아니 여길 어떻게 들어온거지??? GetSpawnPosition에러");
                    break;
            }
        }
        Debug.LogError("반복에 실패했을까요..? GetSpawnPosition에러");
        return null;
    }

    public override void GameRoutine()
    {
        StartCoroutine(BlockGameRoutine());
    }

    IEnumerator BlockGameRoutine()
    {
        SpawnEnemy(1, false);
        yield return new WaitForSeconds(5f);
        SpawnEnemy(1, true);
        yield return new WaitForSeconds(5f);
        SpawnEnemy(2, false);
        yield return new WaitForSeconds(5f);
        SpawnEnemy(2, true);
        yield return new WaitForSeconds(5f);
        SpawnEnemy(4, false);
        yield return new WaitForSeconds(5f);
        SpawnEnemy(3, true);
        yield return new WaitForSeconds(5f);
        //  승리 처리
        GameClear();
    }

    void DeleteSpawnedEnemies()
    {
        foreach(GameObject enemy in spawnedEnemies)
        {
            if (!enemy) { continue; }
            enemy.GetComponent<NetworkObject>().Despawn(true);
        }
        spawnedEnemies.Clear();
    }
}
