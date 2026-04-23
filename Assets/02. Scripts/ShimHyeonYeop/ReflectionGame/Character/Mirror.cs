using UnityEngine;
using System.Collections;
using Unity.Netcode;

public class Mirror : NetworkBehaviour
{
    public GameObject MirrorObject;  // 거울 오브젝트
    [SerializeField] Collider playerCollider; // 거울의 콜라이더

    private float activeDuration = 0.5f; //트리거 시간
    private float cooldownDuration = 1.5f; // G 키 쿨타임

    private bool isOnCooldown = false; // G 키 입력 가능 여부

    PlayerController playerController;

    CooldownUI cooldownUI;

    private void Start()
    {
        if (IsOwner)
        {
            playerController = GetComponent<PlayerController>();
            cooldownUI = ((ReflectionGameManager)BaseGameManager.Instance).cooldownUI;
        }
    }

    private void Update()
    {
        if (!IsOwner)
        {
            return;
        }
        if (Input.GetMouseButtonDown(0) && !isOnCooldown) // 발판 위에 있고 쿨타임이 아닐 때만 실행
        {
            if (playerController.moveRestricted)
            {
                return;
            }
            ActivateMirrorServerRpc();
        }
    }

    [ServerRpc(RequireOwnership = false)]
    void ActivateMirrorServerRpc()
    {
        ActivateMirrorClientRpc();
    }

    [ClientRpc]
    void ActivateMirrorClientRpc()
    {
        StartCoroutine(ActivateMirrorCollider());
    }

    private IEnumerator ActivateMirrorCollider()
    {
        isOnCooldown = true; // G 키 입력 제한 시작

        MirrorObject.SetActive(true);
        playerCollider.enabled = true;

        if (playerController != null)
        {
            playerController.moveRestricted = true;
            playerController.SetTriggerServerRpc("Idle");
        }

        yield return new WaitForSeconds(activeDuration);

        MirrorObject.SetActive(false);
        playerCollider.enabled = false;

        if (playerController != null)
        {
            playerController.moveRestricted = false;
        }

        if (cooldownUI != null)
        {
            if (IsOwner)
            {
                cooldownUI.SetActive(cooldownDuration);
            }
        }

        yield return new WaitForSeconds(cooldownDuration);

        isOnCooldown = false;

    }
}

