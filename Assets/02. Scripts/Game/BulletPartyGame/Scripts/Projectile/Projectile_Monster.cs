using UnityEngine;

public class Projectile_Monster : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Wall")
        {
            gameObject.SetActive(false);
        }

        //if (other.CompareTag("Player"))
        //{            
        //    LifeUI lifeUI = other.GetComponent<LifeUI>();
        //    if (lifeUI == null)
        //    {
        //        lifeUI = other.GetComponentInParent<LifeUI>();
        //    }

        //    if (lifeUI != null)
        //    {
        //        // Debug.Log("Player에서 LifeUI 찾음. LoseLife() 호출");
        //        lifeUI.LoseLife();
        //    }

        //    // HitEffect 스크립트를 찾아 피격 효과를 실행
        //    HitEffect hitEffect = other.GetComponent<HitEffect>();
        //    if (hitEffect != null)
        //    {
        //        hitEffect.TriggerHitEffect();
        //    }

        //    gameObject.SetActive(false);
        //}
    }
}
