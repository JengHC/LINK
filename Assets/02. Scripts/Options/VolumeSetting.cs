using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    //[SerializeField] private AudioMixer audioMixer;
    [Header("========== Slider ==========")]
    [SerializeField] private Slider masterSlider;   // 전체음량 슬라이더
    [SerializeField] private Slider bgmSlider;      // 배경음량 슬라이더
    [SerializeField] private Slider sfxSlider;      // 효과음량 슬라이더
    
    [Header("========== Toggle ==========")]
    [SerializeField] Toggle masterToggle;   // 전체음량 음소거 토글버튼
    [SerializeField] Toggle bgmToggle;      // 배경음량 음소거 토글버튼
    [SerializeField] Toggle sfxToggle;      // 효과음량 음소거 토글버튼

    [Header("========== Value ==========")]
    [SerializeField] TextMeshProUGUI masterValue;   // 전체음량 수치
    [SerializeField] TextMeshProUGUI bgmValue;      // 배경음량 수치
    [SerializeField] TextMeshProUGUI sfxValue;      // 효과음량 수치

    // 마지막 볼륨 값 저장
    private float lastMasterVolume;
    private float lastBGMVolume;
    private float lastSFXVolume;

    private void OnEnable()
    {
        // 현재 설정값으로 UI 초기화
        SyncUI();
        EventListeners();
    }

    // 초기 설정
    private void SyncUI()
    {
        // 현재 설정 값 가져오기
        lastMasterVolume = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        lastBGMVolume = PlayerPrefs.GetFloat("BGMVolume", 0.5f);
        lastSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 0.5f);

        // 슬라이더 초기값 설정
        masterSlider.value = lastMasterVolume;
        bgmSlider.value = lastBGMVolume;
        sfxSlider.value = lastSFXVolume;

        // 토글 초기값 설정
        masterToggle.isOn = lastMasterVolume <= 0;
        bgmToggle.isOn = lastBGMVolume <= 0;
        sfxToggle.isOn = lastSFXVolume <= 0;

        // 볼륨 텍스트 업데이트
        UpdateVolumeText(masterValue, lastMasterVolume);
        UpdateVolumeText(bgmValue, lastBGMVolume);
        UpdateVolumeText(sfxValue, lastSFXVolume);
    }

    // 슬라이더, 토글 이벤트
    private void EventListeners()
    {
        masterSlider.onValueChanged.AddListener(OnMasterVolumeChange);
        bgmSlider.onValueChanged.AddListener(OnBGMVolumeChange);
        sfxSlider.onValueChanged.AddListener(OnSFXVolumeChange);

        masterToggle.onValueChanged.AddListener(OnMasterMuteToggle);
        bgmToggle.onValueChanged.AddListener(OnBGMMuteToggle);
        sfxToggle.onValueChanged.AddListener(OnSFXMuteToggle);
    }

    // 마스터 볼륨 변경 이벤트
    private void OnMasterVolumeChange(float value)
    {
        // 마스터 볼륨이 0보다 클때, 음소거 해제
        if (value > 0)
        {
            masterToggle.isOn = false;
            lastMasterVolume = value;  // 마지막 볼륨 값 업데이트
        }

        AudioManager.Instance.SetMasterVolume(value);
        PlayerPrefs.SetFloat("MasterVolume", value);
        UpdateVolumeText(masterValue, value);
    }

    // 배경음 볼륨 변경 이벤트
    private void OnBGMVolumeChange(float value)
    {
        // 배경음 볼륨이 0보다 클때, 음소거 해제
        if (value > 0)
        {
            bgmToggle.isOn = false;
            lastBGMVolume = value;
        }

        AudioManager.Instance.SetBGMVolume(value);
        PlayerPrefs.SetFloat("BGMVolume", value);
        UpdateVolumeText(bgmValue, value);
    }

    // 효과음 볼륨 변경 이벤트
    private void OnSFXVolumeChange(float value)
    {
        // 효과음 볼륨이 0보다 클때, 음소거 해제
        if (value > 0)
        {
            sfxToggle.isOn = false;
            lastSFXVolume = value;
        }

        AudioManager.Instance.SetSFXVolume(value);
        PlayerPrefs.SetFloat("SFXVolume", value);
        UpdateVolumeText(sfxValue, value);
    }

    // 마스터 음소거 토글 이벤트
    private void OnMasterMuteToggle(bool isMuted)
    {
        masterSlider.value = isMuted ? 0 : lastMasterVolume;
    }

    // 배경음 음소거 토글 이벤트
    private void OnBGMMuteToggle(bool isMuted)
    {
        bgmSlider.value = isMuted ? 0 : lastBGMVolume;
    }

    // 효과음 음소거 토글 이벤트
    private void OnSFXMuteToggle(bool isMuted)
    {
        sfxSlider.value = isMuted ? 0 : lastSFXVolume;
    }

    // 볼륨 텍스트 업데이트
    private void UpdateVolumeText(TextMeshProUGUI text, float value)
    {
        text.text = $"{Math.Truncate(value * 100)}%";
    }
}