using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VideoSetting : MonoBehaviour
{
    [SerializeField] TMP_Dropdown resolutionDropdown;   // 해상도 드롭다운
    [SerializeField] Toggle fullscreenToggle;           // 풀스크린 토글버튼
    [SerializeField] bool filterAspectRatio = false;    // 비율 필터 (true = 16:9만 포함)

    // 해상도 리스트
    private List<Resolution> resolutions = new List<Resolution>();
    private int selectedResolutionIndex = 0;    // 선택한 해상도 인덱스

    private const string RESOLUTION_KEY = "ResolutionIndex";    // PlayerPrefs 저장 키
    private const string FULLSCREEN_KEY = "IsFullscreen";

    bool exists = false;

    void Start()
    {
        LoadSettings();         // 해상도 설정값 불러오기
        InitFullscreenToggle(); // 풀스크린 토글 버튼 초기화
        InitResolutions();      // 사용 가능한 해상도를 필터 후 리스트에 저장
        InitDropdown();         // 드롭다운 옵션 초기화 후 저장된 설정 적용
    }

    // 해상도 설정값 불러오기
    private void LoadSettings()
    {
        Screen.fullScreen = PlayerPrefs.GetInt(FULLSCREEN_KEY, 0) == 1;     // 풀스크린 여부 불러오기
        selectedResolutionIndex = PlayerPrefs.GetInt(RESOLUTION_KEY);       // 해상도 불러오기
    }

    // 사용 가능한 해상도를 필터 후 리스트에 저장
    private void InitResolutions()
    {
        //Resolution[] allResolutions = Screen.resolutions;

        //foreach (Resolution res in allResolutions)
        //{   // 비율 필터 적용 체크
        //    if (filterAspectRatio)
        //    {
        //        float aspectRatio = (float)res.width / res.height;
        //        if (Mathf.Abs(aspectRatio - (16f / 9f)) > 0.01f)
        //        {   // 16:9 비율이 아니면 지나감
        //            continue;
        //        }
        //    }

        //    // 해상도 중복 체크 후 찾으면 루프 중단
        //    foreach (Resolution r in resolutions)
        //    {
        //        if (r.width == res.width && r.height == res.height)
        //        {
        //            exists = true;
        //            break;
        //        }
        //    }

        //    // 해상도 중복이 아니면 리스트에 추가
        //    if (!exists)
        //    {
        //        resolutions.Add(res);
        //    }
        //}

        //// 필터 결과 없을때 현재 해상도 기본값 추가
        //if (resolutions.Count == 0)
        //{
        //    resolutions.Add(Screen.currentResolution);
        //}

        resolutions.Add(new Resolution { width = 1920, height = 1080 });
        resolutions.Add(new Resolution { width = 1366, height = 768 });
        resolutions.Add(new Resolution { width = 1280, height = 720 });
    }

    // 드롭다운 옵션 초기화 후 저장된 설정 적용
    private void InitDropdown()
    {
        resolutionDropdown.ClearOptions();

        // 드롭다운 옵션 생성
        List<string> options = new List<string>();
        for (int i = 0; i < resolutions.Count; i++)
        {
            Resolution res = resolutions[i];
            //string optionText = $"{res.width} x {res.height} {res.refreshRateRatio}Hz";
            string optionText = $"{res.width} x {res.height} ";
            options.Add(optionText);

            // 저장된 해상도 인덱스 찾기
            if (res.width == Screen.width && res.height == Screen.height)
            {
                selectedResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = selectedResolutionIndex;
        resolutionDropdown.RefreshShownValue();
        resolutionDropdown.onValueChanged.AddListener(OnResolutionChange);  // 드롭다운 변경 이벤트
    }

    // 풀스크린 토글 버튼 초기화
    private void InitFullscreenToggle()
    {
        fullscreenToggle.isOn = Screen.fullScreen;
        fullscreenToggle.onValueChanged.AddListener(OnFullscreenToggle);    // 토글 버튼 이벤트
    }

    // 해상도를 변경 했을때 호출
    private void OnResolutionChange(int index)
    {
        selectedResolutionIndex = index;
        ApplyResolution();  // 선택한 해상도 적용
        SaveSettings();     // 설정 저장
    }

    // 풀스크린 토글 상태 변경 했을때 호출
    private void OnFullscreenToggle(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        SaveSettings();     // 설정 저장         
    }

    // 선택한 해상도 적용
    private void ApplyResolution()
    {
        Resolution res = resolutions[selectedResolutionIndex];

        Screen.SetResolution(res.width, res.height, Screen.fullScreen);
    }

    // 설정 저장
    public void SaveSettings()
    {
        PlayerPrefs.SetInt(RESOLUTION_KEY, selectedResolutionIndex);
        PlayerPrefs.SetInt(FULLSCREEN_KEY, Screen.fullScreen ? 1 : 0);

        // 확인
        Resolution res = resolutions[selectedResolutionIndex];
        Debug.Log($"Settings saved Resolution = {res.width} x {res.height}, Fullscreen = {fullscreenToggle.isOn}");
    }
    private void OnApplicationQuit()
    {
        SaveSettings();
    }
}
