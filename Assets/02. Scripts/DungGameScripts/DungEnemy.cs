using UnityEngine;

public class DungEnemy : MonoBehaviour
{
    [SerializeField] private float moveSpeed;

    private void Start()
    {
        Destroy(gameObject, 5.0f);
    }

    public void setDungEnemy(float moveSpeed)
    {
        this.moveSpeed = moveSpeed;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        transform.position += Vector3.back * moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            DungGameManager.instance.RestartGame();
        }
    }

}
