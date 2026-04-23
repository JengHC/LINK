using System;
using UnityEngine;

public enum Direction
{
    Up,
    Down,
    Left,
    Right
}

public class CrossEnemy : MonoBehaviour
{

    [SerializeField] private Direction direction;
    [SerializeField] private float moveSpeed;
    [SerializeField] private float destroyTime;

    private void Start()
    {
        SetCrossEnemy();

        Destroy(gameObject, destroyTime);
    }

    private void SetCrossEnemy()
    {
        direction = transform.parent.gameObject.GetComponent<CrossEnemySpawner>().direction;
        moveSpeed = transform.parent.gameObject.GetComponent<CrossEnemySpawner>().moveSpeed;
        destroyTime = transform.parent.gameObject.GetComponent<CrossEnemySpawner>().destroyTime;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        switch (direction)
        {
            case Direction.Up:
                transform.position += moveSpeed * Time.deltaTime * Vector3.forward;
                break;
            case Direction.Down:
                transform.position += moveSpeed * Time.deltaTime * Vector3.back;
                break;
            case Direction.Left:
                transform.position += moveSpeed * Time.deltaTime * Vector3.left;
                break;
            case Direction.Right:
                transform.position += moveSpeed * Time.deltaTime * Vector3.right;
                break;
        }

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            BaseGameManager.Instance.SendGameOverServerRpc();
        }
    }

}
