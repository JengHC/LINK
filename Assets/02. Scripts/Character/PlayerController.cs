using System;
using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    protected Vector3 targetPosition;
    public float moveSpeed = 5;
    [SerializeField] List<Material> playerMaterials;

    public bool moveRestricted = true;

    protected State state;

    protected Animator animator;
    private void Start()
    {
        state = State.Idle;
        animator = GetComponent<Animator>();
        targetPosition = transform.position;
    }

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();

        GetComponent<Renderer>().material = playerMaterials[(int)OwnerClientId];

        BaseGameManager.Instance.OnGameStartHandler += ResetPos;
        BaseGameManager.Instance.OnGameStartHandler += EnableMove;
        BaseGameManager.Instance.OnGameStopHandler += RestrictMove;
        ResetPosClientRpc();
    }

    private void RestrictMove()
    {
        RestrictMoveClientRpc();
    }

    [ClientRpc]
    void RestrictMoveClientRpc()
    {
        moveRestricted = true;

    }
    private void EnableMove()
    {
        EnableMoveClientRpc();
    }
    [ClientRpc]
    void EnableMoveClientRpc()
    {
        moveRestricted = false;
    }

    public override void OnNetworkDespawn()
    {
        String gameName = BaseGameManager.Instance.gameName.ToString();
        Debug.Log("플레이어 뿌셔져요~" + gameName);

        base.OnNetworkDespawn();

        BaseGameManager.Instance.OnGameStartHandler -= ResetPos;
        BaseGameManager.Instance.OnGameStartHandler -= EnableMove;
        BaseGameManager.Instance.OnGameStopHandler -= RestrictMove;
    }

    private void DespawnSelf()
    {
        DespawnSelfClientRpc();
    }

    [ClientRpc]
    private void DespawnSelfClientRpc()
    {
        if (IsHost)
        {
            NetworkObject.Despawn();
        }
    }

    private void ResetPos()
    {
        ResetPosClientRpc();
    }

    [ClientRpc]
    void ResetPosClientRpc()
    {
        if (!IsOwner)
        {
            return;
        }
        targetPosition = BaseGameManager.Instance.startPositions[(int)NetworkManager.Singleton.LocalClientId];
        transform.position = BaseGameManager.Instance.startPositions[(int)NetworkManager.Singleton.LocalClientId];
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
    }

    public virtual void Update()
    {
        if (!IsOwner)
        {
            return;
        }
        if (moveRestricted)
        {
            return;
        }

        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000, LayerMask.GetMask("Ground")))
            {
                targetPosition = hit.point;
                SetState(State.Move);
            }
        }
    }
    public virtual void FixedUpdate()
    {
        if (!IsOwner)
        {
            return;
        }
        if (moveRestricted)
        {
            targetPosition = transform.position;
            return;
        }
        if (state == State.Move)
        {
            Vector3 currentPosition = transform.position;
            Vector3 direction = targetPosition - currentPosition;
            float distance = direction.magnitude;
            if (distance > 0.01f)
            {
                // 회전: 목표 지점을 바로 바라보도록 즉시 회전
                if (direction.sqrMagnitude > 0.001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }

                // MoveTowards를 사용해 부드럽게 이동 처리
                float step = moveSpeed * Time.fixedDeltaTime;
                Vector3 newPos = Vector3.MoveTowards(currentPosition, targetPosition, step);
                GetComponent<Rigidbody>().MovePosition(newPos);

                // 목표 지점에 근접하면 Idle 상태로 전환
                if (Vector3.Distance(newPos, targetPosition) < 0.05f)
                {
                    SetState(State.Idle);
                }
            }
            else
            {
                SetState(State.Idle);
            }
        }
    }
    public virtual void SetState(State newState)
    {
        switch (state)
        {
            case State.Idle:
                if (newState == State.Move)
                {
                    //animator.SetTrigger("Move");
                    SetTriggerServerRpc("Move");
                }
                break;

            case State.Move:
                if (newState == State.Idle)
                {
                    //animator.SetTrigger("Idle");
                    SetTriggerServerRpc("Idle");
                }
                break;
        }
        state = newState;
    }
    [ServerRpc(RequireOwnership = false)]
    public void SetTriggerServerRpc(string trigger)
    {
        SetTriggerClientRpc(trigger);
    }
    [ClientRpc]
    void SetTriggerClientRpc(string trigger)
    {
        animator.SetTrigger(trigger);
    }
}
