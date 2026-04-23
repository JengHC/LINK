using System.Collections;
using UnityEngine;

public class CrossEnemySpawner : MonoBehaviour
{

    [SerializeField] private GameObject enemyGameObject;

    [SerializeField] private float interval;

    public Direction direction;
    public float moveSpeed;
    public float destroyTime;

    void Start()
    {
        StartCoroutine(SpawnCrossEnemy());
    }

    IEnumerator SpawnCrossEnemy()
    {
        while (true)
        {
            Instantiate(enemyGameObject, transform.position, Quaternion.identity, this.transform).GetComponent<CrossEnemy>();

            yield return new WaitForSeconds(interval);
        }
    }

    public void setCrossEnemySpawner(float interval, Direction direction, float moveSpeed, float destroyTime)
    {
        this.interval = interval;

        this.direction = direction;
        this.moveSpeed = moveSpeed;
        this.destroyTime = destroyTime;

    }

}
