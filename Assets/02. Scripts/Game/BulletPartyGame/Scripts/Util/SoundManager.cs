using UnityEngine;

public class SoundManager : MonoBehaviour
{
    //public static SoundManager Instance { get; private set; }

    //private AudioSource audioSource;

    //private void Awake()
    //{
    //    if (Instance == null)
    //    {
    //        Instance = this;
    //        // 다른 씬으로 넘어가더라도 SoundManager 오브젝트를 유지하고 싶다면 아래 라인을 활성화
    //        //DontDestroyOnLoad(gameObject);
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //        return;
    //    }

    //    audioSource = GetComponent<AudioSource>();
    //    if (audioSource == null)
    //    {
    //        audioSource = gameObject.AddComponent<AudioSource>();
    //    }
    //}

    ///// <summary>
    ///// 단발성 사운드를 재생합니다.
    ///// </summary>
    //public void PlaySound(AudioClip clip, float volume = 1.0f)
    //{
    //    if (clip == null)
    //    {
    //        Debug.LogWarning("SoundManager: 재생할 AudioClip이 없습니다.");
    //        return;
    //    }
    //    audioSource.PlayOneShot(clip, volume);
    //}

    ///// <summary>
    ///// 루프 사운드를 재생합니다. (예: 이동 중 사운드)
    ///// </summary>
    //public void PlayLoopSound(AudioClip clip, float volume = 1.0f)
    //{
    //    if (clip == null)
    //    {
    //        Debug.LogWarning("SoundManager: 재생할 루프 AudioClip이 없습니다.");
    //        return;
    //    }
    //    // 이미 동일한 클립이 재생 중이면 새로 재생하지 않음
    //    if (audioSource.isPlaying && audioSource.clip == clip)
    //        return;

    //    audioSource.clip = clip;
    //    audioSource.volume = volume;
    //    audioSource.loop = true;
    //    audioSource.Play();
    //}

    ///// <summary>
    ///// 루프 사운드를 중지합니다.
    ///// </summary>
    //public void StopLoopSound()
    //{
    //    if (audioSource.isPlaying)
    //    {
    //        audioSource.Stop();
    //        audioSource.loop = false;
    //        audioSource.clip = null;
    //    }
    //}
}
