using Unity.Netcode;
using UnityEngine;

public enum State
{
    Idle,
    Move,
    Attack,
    Dying
}

public class BulletParty_PlayerController : PlayerController
{
    [Header("Move Sound Settings")]
    [SerializeField] private AudioClip moveSound;
    private AudioSource audioSource;

    //Vector3 targetPosition;
    Vector3 attackTargetPosition;
    //State state;
    //Animator animator;

    bool isWaitingAttackInput;

    public NetworkVariable<int> currentHealth;

    [SerializeField] GameObject[] hpImage;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    //private void Start()
    //{
    //    state = State.Idle;
    //    animator = GetComponent<Animator>();
    //    targetPosition = transform.position;
    //}

    public override void OnNetworkSpawn()
    {
        base.OnNetworkSpawn();
        BaseGameManager.Instance.OnGameStartHandler += ResetStatus;
    }
    public override void OnNetworkDespawn()
    {
        base.OnNetworkDespawn();
        BaseGameManager.Instance.OnGameStartHandler -= ResetStatus;
    }

    public void TakeDamage()
    {
        currentHealth.Value -= 1;
        UpdateHpImageClientRpc(currentHealth.Value);
        if (currentHealth.Value <= 0)
        {
            playerDisableClientRpc();
        }
    }
    [ClientRpc]
    void UpdateHpImageClientRpc(int value)
    {
        if (value <= 1)
        {
            hpImage[1].SetActive(false);
        }
    }

    [ClientRpc]
    void playerDisableClientRpc()
    {
        gameObject.SetActive(false);
    }

    public void ResetStatus()
    {
        currentHealth.Value = 2;
        playerEnableClientRpc();
    }

    [ClientRpc]
    void playerEnableClientRpc()
    {
        gameObject.SetActive(true);
        hpImage[1].SetActive(true);
    }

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
        // A키를 누르면 공격 입력 대기 상태로 전환
        //if (Input.GetKeyDown(KeyCode.A))
        //{
        //    isWaitingAttackInput = true;
        //}

        // A키 입력 후 좌클릭 시
        // Monster 레이어에 있는 오브젝트를 클릭하면 해당 적을 대상으로 투사체 발사
        // Ground 레이어(땅)를 클릭하면, 클릭 위치 근처의 적(Monster 태그가 있는 오브젝트)을 찾아 공격
        if (Input.GetKeyDown(KeyCode.A) && (state == State.Idle || state == State.Move))
        {
            //isWaitingAttackInput = false;

            moveRestricted = true;
            transform.LookAt(Vector3.zero);
            GetComponent<ProjectileLauncher>().Attack(Vector3.zero);
            SetState(State.Attack);
            //Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            //RaycastHit hit;

            //// Monster 레이어 체크
            //if (Physics.Raycast(ray, out hit, 1000f, LayerMask.GetMask("Monster")))
            //{
            //    // 클릭한 오브젝트가 Monster 레이어라면, 해당 오브젝트의 중심으로 공격
            //    attackTargetPosition = hit.collider.gameObject.transform.position;
            //    // 몬스터 방향으로 회전
            //    transform.LookAt(attackTargetPosition);

            //    SetState(State.Attack);
            //    targetPosition = transform.position;
            //    GetComponent<ProjectileLauncher>().Attack(attackTargetPosition);
            //}
            //// Ground 레이어 체크
            //else if (Physics.Raycast(ray, out hit, 1000f, LayerMask.GetMask("Ground")))
            //{
            //    // 땅을 클릭했으면, 클릭 위치 근처의 가장 가까운 적(Monster 태그 대상)을 찾음
            //    GameObject nearestEnemy = FindMonster(hit.point);
            //    if (nearestEnemy != null)
            //    {
            //        attackTargetPosition = nearestEnemy.transform.position;
            //        SetState(State.Attack);
            //        targetPosition = transform.position;
            //        GetComponent<ProjectileLauncher>().Attack(attackTargetPosition);
            //    }
            //    else
            //    {
            //        Debug.Log("클릭한 위치 근처에 적이 없습니다.");
            //    }
            //}
        }

        // 우클릭 시 이동
        if (Input.GetMouseButtonDown(1))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, LayerMask.GetMask("Ground")))
            {
                targetPosition = hit.point;
                SetState(State.Move);
            }
        }
    }

    public override void FixedUpdate()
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

    public void AttackEnded()
    {
        SetState(State.Idle);
    }

    public override void SetState(State newState)
    {
        switch (state)
        {
            case State.Idle:
                if (newState == State.Attack)
                {
                    //animator.SetTrigger("Attack");
                    SetTriggerServerRpc("Attack");
                }
                else if (newState == State.Move)
                {
                    //animator.SetTrigger("Move");
                    SetTriggerServerRpc("Move");
                    // 이동 상태일 때 사운드 계속 재생
                    //audioSource.clip = moveSound;
                    //audioSource.loop = true;
                    //if (!audioSource.isPlaying)
                    //{
                    //    audioSource.Play();
                    //}
                }
                break;

            case State.Move:
                if (newState == State.Attack)
                {
                    //animator.SetTrigger("Attack");
                    SetTriggerServerRpc("Attack");
                    // 이동 상태에서 공격 상태 전환시 이동 사운드 정지
                    //if (audioSource.isPlaying)
                    //{
                    //    audioSource.Stop();
                    //}
                }
                else if (newState == State.Idle)
                {
                    //animator.SetTrigger("Idle");
                    SetTriggerServerRpc("Idle");
                    // 이동 종료 시 사운드 정지
                    //if (audioSource.isPlaying)
                    //{
                    //    audioSource.Stop();
                    //}
                }
                break;

            case State.Attack:               
                //animator.SetTrigger("Idle");
                SetTriggerServerRpc("Idle");
                break;
        }
        state = newState;
    }


    GameObject FindMonster(Vector3 point, float maxRange = 10.0f)
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Monster");
        if (enemies.Length == 0)
            return null;

        GameObject nearest = null;
        float minDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector3.Distance(point, enemy.transform.position);
            if (distance < maxRange && distance < minDistance)
            {
                minDistance = distance;
                nearest = enemy;
            }
        }
        return nearest;
    }
}

//using UnityEngine;

//public class BulletParty_PlayerController : MonoBehaviour
//{
//    public static BulletParty_PlayerController Instance { get; private set; }

//    enum State
//    {
//        Idle,
//        Move,
//        Attack,
//        Dying
//    }

//    [SerializeField] float moveSpeed = 5f;
//    // [SerializeField] GameObject projectilePrefab;  // ProjectileLauncher를 통해 발사하므로 필요 없음

//    Vector3 targetPosition;
//    Vector3 attackTargetPosition;
//    State state;
//    Animator animator;

//    bool isWaitingAttackInput;

//    private void Awake()
//    {
//        // 싱글톤 패턴 적용: 인스턴스가 없으면 자기 자신을 할당
//        if (Instance == null)
//        {
//            Instance = this;
//        }
//        else
//        {
//            Destroy(gameObject);
//        }
//    }

//    private void Start()
//    {
//        state = State.Idle;
//        animator = GetComponent<Animator>();
//        targetPosition = transform.position;
//    }

//    void Update()
//    {
//        // A키를 누르면 공격 입력 대기 상태로 전환
//        if (Input.GetKeyDown(KeyCode.A))
//        {
//            isWaitingAttackInput = true;
//        }

//        // A키 입력 후 좌클릭 시
//        // Enemy 레이어에 있는 오브젝트를 클릭하면 해당 적을 대상으로 투사체 발사
//        // Ground 레이어(땅)를 클릭하면, 클릭 위치 근처의 적(Monster 태그가 있는 오브젝트)을 찾아 공격
//        if (Input.GetMouseButtonDown(0) &&
//            isWaitingAttackInput && (state == State.Idle || state == State.Move))
//        {
//            isWaitingAttackInput = false;

//            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//            RaycastHit hit;

//            // Monster 레이어 체크
//            if (Physics.Raycast(ray, out hit, 1000f, LayerMask.GetMask("Monster")))
//            {
//                // 클릭한 오브젝트가 Monster 레이어라면, 해당 오브젝트의 중심으로 공격
//                attackTargetPosition = hit.collider.gameObject.transform.position;
//                SetState(State.Attack);
//                targetPosition = transform.position;
//                GetComponent<ProjectileLauncher>().Attack(attackTargetPosition);
//            }
//            // Ground 레이어 체크
//            else if (Physics.Raycast(ray, out hit, 1000f, LayerMask.GetMask("Ground")))
//            {
//                // 땅을 클릭했으면, 클릭 위치 근처의 가장 가까운 적(Enemy 태그 대상)을 찾음
//                GameObject nearestEnemy = FindMonster(hit.point);
//                if (nearestEnemy != null)
//                {
//                    attackTargetPosition = nearestEnemy.transform.position;
//                    SetState(State.Attack);
//                    targetPosition = transform.position;
//                    GetComponent<ProjectileLauncher>().Attack(attackTargetPosition);
//                }
//                else
//                {
//                    Debug.Log("클릭한 위치 근처에 적이 없습니다.");
//                }
//            }
//        }

//        // 우클릭 시 이동
//        if (Input.GetMouseButtonDown(1))
//        {
//            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//            if (Physics.Raycast(ray, out RaycastHit hit, 1000f, LayerMask.GetMask("Ground")))
//            {
//                targetPosition = hit.point;
//                SetState(State.Move);
//            }
//        }
//    }

//    private void FixedUpdate()
//    {
//        // 이동 상태일 때만 이동 적용
//        if (state == State.Move)
//        {
//            Vector3 direction = targetPosition - transform.position;
//            if (direction.magnitude > moveSpeed * Time.fixedDeltaTime)
//            {
//                Vector3 movementVector = direction.normalized * moveSpeed * Time.fixedDeltaTime;
//                GetComponent<Rigidbody>().MovePosition(transform.position + movementVector);
//            }
//            else
//            {
//                // 목적지 도착 시 Idle 상태로 전환
//                SetState(State.Idle);
//            }
//        }
//    }

//    public void AttackEnded()
//    {
//        SetState(State.Idle);
//    }

//    void SetState(State newState)
//    {
//        switch (state)
//        {
//            case State.Idle:
//                if (newState == State.Attack)
//                {
//                    animator.SetTrigger("Attack");
//                }
//                else if (newState == State.Move)
//                {
//                    animator.SetTrigger("Move");
//                }
//                break;
//            case State.Move:
//                if (newState == State.Attack)
//                {
//                    animator.SetTrigger("Attack");
//                }
//                else if (newState == State.Idle)
//                {
//                    animator.SetTrigger("Idle");
//                }
//                break;
//            case State.Attack:
//                animator.SetTrigger("Idle");
//                break;
//        }
//        state = newState;
//    }

//    GameObject FindMonster(Vector3 point, float maxRange = 10.0f)
//    {
//        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Monster");
//        if (enemies.Length == 0)
//            return null;

//        GameObject nearest = null;
//        float minDistance = float.MaxValue;

//        foreach (GameObject enemy in enemies)
//        {
//            float distance = Vector3.Distance(point, enemy.transform.position);
//            if (distance < maxRange && distance < minDistance)
//            {
//                minDistance = distance;
//                nearest = enemy;
//            }
//        }
//        return nearest;
//    }
//}