using UnityEngine;
public class ServerProjectile_Client : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Monster"))
        {
            Debug.Log("¸ó½ºÅÍ¶û ºÎµúÈû");
            ((BulletPartyGameManager)BaseGameManager.Instance).BossTakeDamage();
        }
    }
}
