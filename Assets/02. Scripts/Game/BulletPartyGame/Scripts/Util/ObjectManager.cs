using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject bulletBossAPrefab;
    public GameObject bulletBossBPrefab;

    GameObject[] bulletBossA;
    GameObject[] bulletBossB;

    GameObject[] targetPool;

    [SerializeField] Transform bulletParent;

    void Awake()
    {
        bulletBossA = new GameObject[50];
        bulletBossB = new GameObject[1000];

        Generate();
    }

    public void Generate()
    {
        for (int index = 0; index < bulletBossA.Length; index++)
        {
            bulletBossA[index] = Instantiate(bulletBossAPrefab, bulletParent);
            bulletBossA[index].SetActive(false);
        }

        for (int index = 0; index < bulletBossB.Length; index++)
        {
            bulletBossB[index] = Instantiate(bulletBossBPrefab, bulletParent);
            bulletBossB[index].SetActive(false);
        }
    }

    public GameObject MakeObj(string type)
    {
        switch (type)
        {
            case "BulletBossA":
                targetPool = bulletBossA;
                break;
            case "BulletBossB":
                targetPool = bulletBossB;
                break;
            default:
                Debug.LogWarning("[ObjectManager] 지정된 타입이 올바르지 않습니다: " + type);
                return null;
        }

        // 풀에서 비활성화된 오브젝트 찾기
        for (int index = 0; index < targetPool.Length; index++)
        {
            if (!targetPool[index].activeSelf)
            {
                targetPool[index].SetActive(true);
                return targetPool[index];
            }
        }

        // 비활성 오브젝트가 없으면 새로 생성하여 반환 (풀 크기 초과)
        GameObject newObj = null;
        if (type == "BulletBossA")
        {
            newObj = Instantiate(bulletBossAPrefab);
        }
        else if (type == "BulletBossB")
        {
            newObj = Instantiate(bulletBossBPrefab);
        }
        if (newObj != null)
        {
            newObj.SetActive(true);
        }
        return newObj;
    }

    public GameObject[] GetPool(string type)
    {
        switch (type)
        {
            case "BulletBossA":
                targetPool = bulletBossA;
                break;
            case "BulletBossB":
                targetPool = bulletBossB;
                break;
            default:
                Debug.LogWarning("[ObjectManager] 지정된 타입이 올바르지 않습니다: " + type);
                break;
        }
        return targetPool;
    }

    public void DisableAllProjectiles()
    {
        foreach (GameObject go in bulletBossA)
        {
            if (go.activeSelf)
            {
                go.SetActive(false);
            }
        }
        foreach (GameObject go in bulletBossB)
        {
            if (go.activeSelf)
            {
                go.SetActive(false);
            }
        }
    }
}
