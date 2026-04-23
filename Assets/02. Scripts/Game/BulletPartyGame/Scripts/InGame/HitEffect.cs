using System.Collections;
using UnityEngine;

public class HitEffect : MonoBehaviour
{
    private Renderer objectRenderer;
    private Color originalColor;

    [SerializeField]
    private AudioClip hitSound; // Inspector에서 할당할 수 있는 효과음

    private void Start()
    {
        objectRenderer = GetComponent<Renderer>();
        if (objectRenderer != null)
        {
            originalColor = objectRenderer.material.color;
        }
    }

    // 외부에서 호출할 수 있는 메서드
    public void TriggerHitEffect()
    {
        if (objectRenderer != null)
        {
            StopAllCoroutines();
            StartCoroutine(HitEffectCoroutine());
        }

        // SoundManager를 통해 효과음 재생
        //PlayHitSound();
    }

    // 색상을 빨간색으로 변경 후 복원
    private IEnumerator HitEffectCoroutine()
    {
        objectRenderer.material.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        objectRenderer.material.color = originalColor;
    }

    // 효과음 재생 메서드
    //private void PlayHitSound()
    //{
    //    if (hitSound != null && SoundManager.Instance != null)
    //    {
    //        SoundManager.Instance.PlaySound(hitSound);
    //    }
    //}
}
