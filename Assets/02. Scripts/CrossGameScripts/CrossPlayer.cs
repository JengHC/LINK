using UnityEngine;

public class CrossPlayer : PlayerController
{
    CrossCamera crossCamera;
    private Vector3 moveDir = Vector3.zero;

    public override void Update()
    {
        if (!IsOwner)
        {
            return;
        }

        if (moveRestricted)
        {
            return;
        }

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");

        moveDir = new Vector3(x, 0, y).normalized;
    }

    public override void OnNetworkSpawn()
    {
        moveSpeed = 7.0f;
        base.OnNetworkSpawn();
        if (IsOwner)
        {
            crossCamera = Camera.main.gameObject.GetComponent<CrossCamera>();
            crossCamera.SetCamera(transform);
        }
    }

    public override void FixedUpdate()
    {
        Move();
        RotateCharacter();
    }

    private void Move()
    {
        if (!IsOwner)
        {
            return;
        }

        if (moveRestricted)
        {
            return;
        }

        transform.position += moveDir * moveSpeed * Time.fixedDeltaTime; 
        
        if (moveDir.magnitude > 0)
        {
            SetState(State.Move);
        }
        else
        {
            SetState(State.Idle);
        }
    }
    private void RotateCharacter()
    {
        if (moveDir.sqrMagnitude < 0.01f) return; // 미세한 움직임이면 무시

        Quaternion targetRotation = Quaternion.LookRotation(moveDir);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 10f);
    }
}
