using UnityEngine;

public class DungPlayer : MonoBehaviour
{
    //Vector3 targetPosition;
    [SerializeField] float moveSpeed = 10.0f;

    public static DungPlayer instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Update()
    {

        /*
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000, LayerMask.GetMask("Ground")))
            {
                targetPosition = hit.point;
            }
        }
        */

    }

    private void FixedUpdate()
    {

        Move();

        /*
        Vector3 direction = targetPosition - transform.position;
        if (direction.magnitude > moveSpeed * Time.fixedDeltaTime)
        {
            Vector3 movementVector = direction.normalized * moveSpeed * Time.fixedDeltaTime;
            GetComponent<Rigidbody>().MovePosition(transform.position + movementVector);
        }
        */

    }

    private void Move()
    {
        float x = Input.GetAxisRaw("Horizontal");
        //float y = Input.GetAxisRaw("Vertical");

        //transform.position += new Vector3(x, 0, y) * moveSpeed * Time.deltaTime;
        //transform.position += new Vector3(x, 0, y).normalized * moveSpeed * Time.fixedDeltaTime;
        transform.position += new Vector3(x, 0.0f, 0.0f).normalized * moveSpeed * Time.fixedDeltaTime;
    }

}
