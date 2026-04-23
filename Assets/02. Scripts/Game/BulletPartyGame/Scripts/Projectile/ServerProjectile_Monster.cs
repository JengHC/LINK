using UnityEngine;


public class ServerProjectile_Monster : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("ÇÃ·¹ÀÌ¾î¶û ºÎµúÈû");
            if (other.TryGetComponent<BulletParty_PlayerController>(out BulletParty_PlayerController bulletPartyPlayerController)){
                bulletPartyPlayerController.TakeDamage();
            }
        }
    }
}
