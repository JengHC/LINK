using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    #region 싱글톤 처리
    private static AudioManager instance;

    public static AudioManager Instance
    {
        get
        {
            return instance;
        }
    }
    #endregion

    [Header("========== Audio Source ==========")]
    [SerializeField] AudioSource bgmSource;
    [SerializeField] AudioSource sfxSource;

    [Header("========== Audio Clip ==========")]
    public AudioClip bgmClip;       // 배경음
    // 효과음 타입, 리소스 설정
    [Serializable]
    private struct SFXData
    {
        public SFXType type;
        public AudioClip clip;
    }

    // 효과음 리스트
    [SerializeField] private SFXData[] sfxClipsArray;
    private Dictionary<SFXType, AudioClip> sfxClipsDict;

    public AudioSource BgmSource => bgmSource;
    public AudioSource SfxSource => sfxSource;

    // PlayerPrefs 키
    private const string MASTER_VOLUME_KEY = "MasterVolume";
    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(instance);

            // 볼륨 초기 설정
            InitVolume();

            // 효과음 초기화
            InitSFX();

            // 배경음 호출
            PlayBGM();
        }
        else
        {
            Destroy(instance);
        }
    }

    private void InitVolume()
    {
        // 저장된 값을 불러오기. 디폴트 값 0.5f
        float masterVolume = PlayerPrefs.GetFloat(MASTER_VOLUME_KEY, 0.5f);
        float bgmVolume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 0.5f);
        float sfxVolume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 0.5f);

        SetMasterVolume(masterVolume);
        SetBGMVolume(bgmVolume);
        SetSFXVolume(sfxVolume);

        // 음소거 상태 초기화
        AudioListener.volume = masterVolume > 0 ? masterVolume : 0;
        bgmSource.volume = bgmVolume > 0 ? bgmVolume : 0;
        sfxSource.volume = sfxVolume > 0 ? sfxVolume : 0;
    }

    private void InitSFX()
    {
        sfxClipsDict = new Dictionary<SFXType, AudioClip>();
        foreach (SFXData sfxClip in sfxClipsArray)
        {
            sfxClipsDict[sfxClip.type] = sfxClip.clip;
        }
    }

    public void PlaySound(AudioClip clip, float volume = 1.0f)
    {
        if (clip == null)
        {
            Debug.LogWarning("SoundManager: 재생할 AudioClip이 없습니다.");
            return;
        }
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlayBGM()
    {
        bgmSource.clip = bgmClip;   // 배경음 클립 설정
        bgmSource.Play();           // 배경음 재생
    }

    public void PlaySFX(SFXType type)
    {
        if (sfxClipsDict.TryGetValue(type, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    public void PlayConfirmSFX()
    {
        if (sfxClipsDict.TryGetValue(SFXType.Confirm, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }
    public void PlayCancelSFX()
    {
        if (sfxClipsDict.TryGetValue(SFXType.Cancel, out AudioClip clip))
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void SetMasterVolume(float volume)
    {   // 전체 볼륨 설정
        AudioListener.volume = volume;
    }

    public void SetBGMVolume(float volume)
    {   // 배경음 볼륨 설정
        bgmSource.volume = volume;
    }

    public void SetSFXVolume(float volume)
    {   // 효과음 볼륨 설정
        sfxSource.volume = volume;
    }
}
