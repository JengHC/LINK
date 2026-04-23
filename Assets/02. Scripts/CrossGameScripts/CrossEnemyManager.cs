using UnityEngine;

public class CrossEnemyManager : MonoBehaviour
{

    [SerializeField] private GameObject enemySpawnerGameObject;

    [SerializeField] private CrossEnemyData[] crossEnemyDatas;

    //[SerializeField] private float PosX = 0.0f;
    //[SerializeField] private float PosY = 0.0f;

    void Start()
    {

        for (int i = 0; i < crossEnemyDatas.Length; i++)
        {
            Instantiate(enemySpawnerGameObject, new Vector3(crossEnemyDatas[i].posX, 0.0f, crossEnemyDatas[i].posY) + Vector3.up, Quaternion.identity, this.transform).GetComponent<CrossEnemySpawner>().setCrossEnemySpawner(crossEnemyDatas[i].interval, crossEnemyDatas[i].direction, crossEnemyDatas[i].moveSpeed, crossEnemyDatas[i].destroyTime);
        }

        //Instantiate(enemySpawnerGameObject, new Vector3(5.0f, 0.0f, 5.0f) + Vector3.up, Quaternion.identity, this.transform).GetComponent<CrossEnemySpawner>().setCrossEnemySpawner(1.5f, Direction.Down, 5.0f, 2.0f);

        //Instantiate(enemySpawnerGameObject, new Vector3(9.0f, 0.0f, -5.0f) + Vector3.up, Quaternion.identity, this.transform).GetComponent<CrossEnemySpawner>().setCrossEnemySpawner(1.0f, Direction.Up, 7.0f, 3.0f);

    }

}
