using TMPro;
using UnityEngine;

public class ShowTextMenager : MonoBehaviour
{
    /// <summary>
    ///  좌측 상단 텍스트
    /// </summary>
    [SerializeField] TMP_Text AlertText;

    //public static ShowTextMenager Instance { get => instance; }
    //private static ShowTextMenager instance;

    //private void Awake()
    //{
    //    if (instance == null)
    //    {
    //        instance = this;
    //        DontDestroyOnLoad(gameObject);
    //    }
    //    else
    //    {
    //        Destroy(gameObject);
    //    }
    //}

    /// <summary>
    ///  UI 좌측 상단 페이드 아웃 텍스트 표시
    /// </summary>
    /// <param name="text"></param>
    public void ShowAlertText(string text)
    {
        if (AlertText == null) return;

        AlertText.text = text;
        AlertText.CrossFadeAlpha(1.0f, 0.01f, true);
        AlertText.CrossFadeAlpha(0.0f, 3f, true);
    }
}
