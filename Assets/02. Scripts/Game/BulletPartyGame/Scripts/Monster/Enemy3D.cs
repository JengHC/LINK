using UnityEngine;

public class Enemy3D : MonoBehaviour
{
    [SerializeField] private ObjectManager objectManager;

    private Transform target;

    // 0: FireShot, 1: FireArc, 2: FireAround �� ���������� ����
    private int currentPatternIndex = 0;

    void Start()
    {
        // źȯ���� �浹 ����
        //Physics.IgnoreLayerCollision(LayerMask.NameToLayer("Bullet"), LayerMask.NameToLayer("Bullet"), true);

        target = FindAnyObjectByType<BulletParty_PlayerController>().transform;

        // ���� ���� ����
        NextAttack();
    }

    // ���� ���� ���� ���� (��ȯ)
    void NextAttack()
    {
        // UI Ÿ�̸Ӱ� �����ٸ� ���� �ߴ�
        //if (BulletPartyGameManager.Instance.isGameOver)
        //{
        //    CancelInvoke("NextAttack"); // ����� Invoke ���
        //    return;
        //}
        switch (currentPatternIndex)
        {
            case 0:
                FireShot();
                break;
            case 1:
                FireArc();
                break;
            case 2:
                FireAround();
                break;
        }

        // ���� �������� ��ȯ (0,1,2 �ݺ�)
        currentPatternIndex = (currentPatternIndex + 1) % 3;
    }

    // FireShot: 15���� �Ѿ��� ������ ���� ����(360��)���� �߻�
    void FireShot()
    {
        transform.Rotate(0f, 45f, 0f);
        //Debug.Log("[FireShot] ����");
        for (int i = 0; i < 15; i++)
        {
            GameObject bullet = objectManager.MakeObj("BulletBossB");
            bullet.transform.position = transform.position;
            Rigidbody rigid = bullet.GetComponent<Rigidbody>();

            // ���� �ӵ� �ʱ�ȭ
            rigid.linearVelocity = Vector3.zero;
            rigid.angularVelocity = Vector3.zero;

            // 0~360�� �� ���� ������ �����Ͽ� ����(��, Y�� ����) ���� ����
            float angle = Random.Range(0f, 360f);
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Vector3 dirVec = rot * Vector3.forward;  // XZ ��� �� ����
            bullet.transform.rotation = Quaternion.LookRotation(dirVec);
            rigid.AddForce(dirVec * 4, ForceMode.Impulse);
        }
        // 1�� �� ���� ���� ���� ����
        Invoke("NextAttack", 1.0f);
    }

    void FireArc()
    {
        transform.Rotate(0f, 45f, 0f);
        //Debug.Log("[FireArc] ����");
        int bulletCount = 10;       // �߻��� �Ѿ� ����
        float arcAngle = 120f;      // ��ü ��ũ ����

        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = objectManager.MakeObj("BulletBossA");
            bullet.transform.position = transform.position;
            Rigidbody rigid = bullet.GetComponent<Rigidbody>();

            // ���� �ӵ� �ʱ�ȭ
            rigid.linearVelocity = Vector3.zero;
            rigid.angularVelocity = Vector3.zero;

            // �� �Ѿ˸��� �߻� ������ ���� �������� ���
            // i = 0: -arcAngle/2, i = bulletCount-1: +arcAngle/2
            float angleOffset = Mathf.Lerp(-arcAngle / 2, arcAngle / 2, (float)i / (bulletCount - 1));

            // ���� ��ũ�� ���� Vector3.up(������ ����)�� ȸ�� ������ ���
            Vector3 direction = Quaternion.AngleAxis(angleOffset, Vector3.up) * transform.forward;

            bullet.transform.rotation = Quaternion.LookRotation(direction);
            rigid.AddForce(direction.normalized * 5, ForceMode.Impulse);

            // ���� ������ ������ ����(��ũ)�� ���Ѵٸ� �߷��� Ȱ��ȭ
            rigid.useGravity = true;
        }
        // 1�� �� ���� ���� ���� ����
        Invoke("NextAttack", 1.0f);
    }




    // FireAround: ������Ʈ�� �������� XZ ��鿡�� 360�� ���⿡ �Ѿ� �߻�
    void FireAround()
    {
        //Debug.Log("[FireAround] ����");
        int bulletCount = 40;       // �߻� �Ѿ� ����
        for (int i = 0; i < bulletCount; i++)
        {
            GameObject bullet = objectManager.MakeObj("BulletBossB");
            bullet.transform.position = transform.position;
            Rigidbody rigid = bullet.GetComponent<Rigidbody>();

            // ���� �ӵ� �ʱ�ȭ
            rigid.linearVelocity = Vector3.zero;
            rigid.angularVelocity = Vector3.zero;

            float angle = 360f * i / bulletCount;
            Quaternion rot = Quaternion.Euler(0, angle, 0);
            Vector3 dir = rot * Vector3.forward;
            bullet.transform.rotation = Quaternion.LookRotation(dir);
            rigid.AddForce(dir * 5, ForceMode.Impulse);
        }
        // 1�� �� ���� ���� ���� ����
        Invoke("NextAttack", 1.0f);
    }
}
