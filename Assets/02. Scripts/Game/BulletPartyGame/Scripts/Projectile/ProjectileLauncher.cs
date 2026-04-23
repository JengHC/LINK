using System.Collections;
using Unity.Netcode;
using UnityEngine;

public class ProjectileLauncher : NetworkBehaviour
{
    [SerializeField] GameObject projectilePrefab;        // 발사체 prefab

    [SerializeField] GameObject serverProjectilePrefab;        // 발사체 prefab
    [SerializeField] GameObject clientProjectilePrefab;        // 발사체 prefab

    [SerializeField] float projectileSpeed = 20f;        // 발사체 속도
    [SerializeField] float initialDistance = 1f;         // 캐릭터에서 떨어진 위치에 발사체 생성
    [SerializeField] private AudioClip projectileSound;  // 발사체 사운드 클립

    PlayerController playerController;

    private void Start()
    {
        playerController = GetComponent<PlayerController>();
    }

    // targetPosition: 공격 대상 위치
    public void Attack(Vector3 targetPosition)
    {
        // 캐릭터에서 목표까지의 방향 계산
        Vector3 direction = (targetPosition - transform.position).normalized;

        // 발사체 생성 위치 계산 (캐릭터에서 initialDistance만큼 떨어진 위치, 높이 보정)
        Vector3 spawnPoint = transform.position + direction * initialDistance;
        spawnPoint.y += 1f;

        if (AudioManager.Instance != null && projectileSound != null)
        {
            AudioManager.Instance.PlaySound(projectileSound);
        }
        // 약간의 지연 후 발사 (지연 시간은 필요에 따라 조정)
        StartCoroutine(FireAfterDelay(spawnPoint, direction));
    }

    IEnumerator FireAfterDelay(Vector3 spawnPoint, Vector3 direction)
    {
        //SpawnProjectile(spawnPoint, direction);
        FireServerRpc(spawnPoint, direction);
        yield return new WaitForSeconds(0.5f);
        playerController.moveRestricted = false;
    }

    void SpawnProjectile(Vector3 spawnPoint, Vector3 direction)
    {
        // 발사체 생성
        GameObject projectile = Instantiate(projectilePrefab, spawnPoint, Quaternion.identity);

        // 발사체와 캐릭터의 Collider 간 충돌 무시
        Collider characterCollider = GetComponent<Collider>();
        Collider projectileCollider = projectile.GetComponent<Collider>();
        if (characterCollider && projectileCollider)
        {
            Physics.IgnoreCollision(characterCollider, projectileCollider);
        }

        // Rigidbody가 있으면 linearVelocity 설정
        Rigidbody rb = projectile.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = direction * projectileSpeed;
        }

        // SoundManager를 통해 발사체 사운드 재생
        if (AudioManager.Instance != null && projectileSound != null)
        {
            AudioManager.Instance.PlaySound(projectileSound);
        }
    }


    [ServerRpc(RequireOwnership = false)]
    void FireServerRpc(Vector3 spawnPoint, Vector3 direction)
    {
        GameObject projectile = Instantiate(serverProjectilePrefab, spawnPoint, default);
        projectile.GetComponent<Rigidbody>().linearVelocity = direction * projectileSpeed;
        FireClientRpc(spawnPoint, direction);
    }

    //  발사를 요청하면 서버에서 데미지 판정을 가진 오브젝트를 발사해주고,
    //  각자 클라이언트에서 더미 프로젝타일을 발사
    [ClientRpc]
    void FireClientRpc(Vector3 spawnPoint, Vector3 direction)
    {
        SpawnDummyProjectile(spawnPoint, direction);
    }

    void SpawnDummyProjectile(Vector3 spawnPoint, Vector3 direction)
    {
        GameObject projectile = Instantiate(clientProjectilePrefab, spawnPoint, default);
        projectile.GetComponent<Rigidbody>().linearVelocity = direction * projectileSpeed;
    }

}
