using UnityEngine;
using System.Collections;
using TMPro;

public class PlaneButtonG : MonoBehaviour
{
    public GameObject ShowMirror;  // 거울 오브젝트
    private Collider mirrorCollider; // 거울의 콜라이더


    private float activeDuration = 0.25f; //트리거 시간
    private float cooldownDuration = 1.0f; // G 키 쿨타임
    public TextMeshProUGUI cooldownText; // 쿨타임 피드백 TMP

    private int objectsOnButton = 0; // 발판 위에 있는 오브젝트 개수


    private bool isOnCooldown = false; // G 키 입력 가능 여부
    private Color originalColor; //캐릭터 원래 색 저장



    private void Start()
    {
        if (ShowMirror != null)
        {
            mirrorCollider = ShowMirror.GetComponent<Collider>();
            if (mirrorCollider != null)
            {
                mirrorCollider.enabled = true; // 항상 활성화
                mirrorCollider.isTrigger = true; // 기본적으로 트리거 모드 => 통과해야 실패한걸 아니까
            }
            Renderer CharacterRenderer = ShowMirror.GetComponent<Renderer>();
            if (CharacterRenderer != null)
            {
                originalColor = CharacterRenderer.material.color;
            }
            else
            {
                Debug.LogError("오브젝트 없음 PlaneButtonG");
            }
        }

        if(cooldownText != null)
        {
            cooldownText.gameObject.SetActive(false); //시작할땐 쿨타임 안뜨게
        }

    }

    private void OnTriggerEnter(Collider other)
    {
        objectsOnButton++; // 발판 위에 있는 오브젝트 개수 증가

    }

    private void OnTriggerExit(Collider other)
    {
        objectsOnButton--; // 발판에서 나간 오브젝트 개수 감소

    }

    private void Update()
    {
        if (objectsOnButton > 0 && Input.GetKeyDown(KeyCode.G) && !isOnCooldown) // 발판 위에 있고 쿨타임이 아닐 때만 실행
        {

            StartCoroutine(ActivateMirrorCollider());
        }
    }

    private IEnumerator ActivateMirrorCollider()
    {
        if (mirrorCollider != null)
        {
            isOnCooldown = true; // G 키 입력 제한 시작
            mirrorCollider.isTrigger = false; // 물리적으로 충돌 가능하게 변경
 

            Renderer CharacterRenderer = ShowMirror.GetComponent<Renderer>(); //색 변경
            if (CharacterRenderer != null)
            {
                CharacterRenderer.material.color = Color.blue;// 파란색으로 변경
            }

            yield return new WaitForSeconds(activeDuration); // 0.25초 대기
            mirrorCollider.isTrigger = true; // 다시 트리거 모드로 변경


            if (CharacterRenderer != null)
            {
                CharacterRenderer.material.color = originalColor; //원래색으로 변경
            }

            //저가 쿨 UI 표시

            if (cooldownText != null)
            {
                cooldownText.gameObject.SetActive(true);
            }

            float cooldownTimeLeft = cooldownDuration;
            while (cooldownTimeLeft > 0)
            {
                cooldownTimeLeft -= Time.deltaTime;
                UpdateCooldownUI(cooldownTimeLeft);
                yield return null;
            }

            // 쿨다운 종료 후 UI 숨기기
            if (cooldownText != null)
            {
                cooldownText.gameObject.SetActive(false);
            }




            yield return new WaitForSeconds(cooldownDuration); // 1초 동안 추가 입력 제한
            isOnCooldown = false; // 다시 G 키 입력 가능
        }



    }

    private void UpdateCooldownUI(float timeLeft)
    {
        if (cooldownText != null)
        {
            cooldownText.text = $"다시 튕기기 까지 : {timeLeft:F1}S"; 
        }
    }

}
