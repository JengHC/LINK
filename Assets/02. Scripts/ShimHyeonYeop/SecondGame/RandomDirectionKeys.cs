using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class RandomDirectionKeys : MonoBehaviour
{
    public TextMeshProUGUI directionText;
    public GameObject[] tiles; // 4개의 장판
    public Transform player; // 플레이어 오브젝트

    private string[] directions = { "Up", "Down", "Left", "Right" };
    private List<int> tileSequence = new List<int>(); // 타일 순서
    private List<string> directionSequence = new List<string>(); // 방향키 순서
    private int playerInputIndex = 0;
    private bool isPlayerTurn = false;
    private Dictionary<int, Color> originalColors = new Dictionary<int, Color>(); // 원래 색 저장용
    private int currentTileIndex = -1; // 플레이어가 서 있는 타일 번호

    void Start()
    {
        // 각 타일의 원래 색을 저장
        for (int i = 0; i < tiles.Length; i++)
        {
            originalColors[i] = tiles[i].GetComponent<Renderer>().material.color;
        }

        StartCoroutine(ShowSequence());
    }

    IEnumerator ShowSequence()
    {
        // 기존 데이터 초기화
        tileSequence.Clear();
        directionSequence.Clear();
        directionText.text = "";

        // 0~3까지의 타일 순서를 2번 반복 (총 8개)
        for (int i = 0; i < 4; i++)
            tileSequence.Add(i);
        for (int i = 0; i < 4; i++)
            tileSequence.Add(i);

        // 8개의 랜덤 방향 생성
        for (int i = 0; i < 8; i++)
            directionSequence.Add(directions[Random.Range(0, directions.Length)]);

        //타일과 방향 표시
        for (int i = 0; i < tileSequence.Count; i++)
        {
            int tileIndex = tileSequence[i];
            string direction = directionSequence[i];

            // 타일 및 방향
            HighlightTile(tileIndex, Color.white);
            directionText.text = direction;

            yield return new WaitForSeconds(0.5f);

            // 타일 꺼짐 및 원래 색으로
            HighlightTile(tileIndex, originalColors[tileIndex]);
            directionText.text = "";

            yield return new WaitForSeconds(0.2f);
        }

        //입력
        isPlayerTurn = true;
        playerInputIndex = 0;
        directionText.text = "Your Turn!";
    }

    void Update()
    {
        if (!isPlayerTurn) return;

        // 현재 플레이어가 서 있는 타일 번호
        currentTileIndex = GetPlayerTileIndex();

        // 타일위에 있을때만 되게
        if (currentTileIndex == tileSequence[playerInputIndex])
        {
            if (Input.GetKeyDown(KeyCode.UpArrow)) CheckInput("Up");
            if (Input.GetKeyDown(KeyCode.DownArrow)) CheckInput("Down");
            if (Input.GetKeyDown(KeyCode.LeftArrow)) CheckInput("Left");
            if (Input.GetKeyDown(KeyCode.RightArrow)) CheckInput("Right");
        }
    }

    void CheckInput(string input)
    {
        int tileIndex = tileSequence[playerInputIndex]; // 현재 입력할 타일

        if (input == directionSequence[playerInputIndex])
        {
            // 현재 입력한 타일 밝아지게
            HighlightTile(tileIndex, Color.white);

            playerInputIndex++;

            // 다음 입력할 방향 표시 성공시 석세스
            if (playerInputIndex >= directionSequence.Count)
            {
                directionText.text = "Success!";
                isPlayerTurn = false;
                StartCoroutine(RestartGame());
            }
            else
            {
                StartCoroutine(TurnOffTileAfterDelay(tileIndex, 0.5f)); // 일정 시간 후 끄기
            }
        }
        else
        {
            // 틀리면 해당 타일을 빨간색으로
            HighlightTile(tileIndex, Color.red);
            directionText.text = "Fail!";
            isPlayerTurn = false;
            StartCoroutine(RestoreTileAfterDelay(tileIndex, 1.0f));
            StartCoroutine(RestartGame());
        }
    }

    IEnumerator TurnOffTileAfterDelay(int tileIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        HighlightTile(tileIndex, originalColors[tileIndex]);
    }

    IEnumerator RestoreTileAfterDelay(int tileIndex, float delay)
    {
        yield return new WaitForSeconds(delay);
        HighlightTile(tileIndex, originalColors[tileIndex]); // 틀린 타일 원래 색 복원
    }

    IEnumerator RestartGame()
    {
        yield return new WaitForSeconds(2f);
        directionText.text = "Restarting...";
        yield return new WaitForSeconds(1f);
        StartCoroutine(ShowSequence());
    }

    void HighlightTile(int index, Color color)
    {
        tiles[index].GetComponent<Renderer>().material.color = color;
    }

    // 플레이어가 현재 서 있는 타일
    int GetPlayerTileIndex()
    {
        float minDistance = float.MaxValue;
        int closestTileIndex = -1;

        for (int i = 0; i < tiles.Length; i++)
        {
            float distance = Vector3.Distance(player.position, tiles[i].transform.position);
            if (distance < minDistance)
            {
                minDistance = distance;
                closestTileIndex = i;
            }
        }

        return closestTileIndex;
    }
}
