using System.Collections;
using UnityEngine;

public class DungGameManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyGameObject;

    [SerializeField] private float time = 30.0f;

    public static DungGameManager instance;

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
    }

    void Start()
    {

        StartCoroutine("StartDungGame");

    }

    IEnumerator StartDungGame()
    {
        Debug.Log("3");
        yield return new WaitForSeconds(1.0f);
        Debug.Log("2");
        yield return new WaitForSeconds(1.0f);
        Debug.Log("1");
        yield return new WaitForSeconds(1.0f);
        Debug.Log("StartGame!");

        StartCoroutine("SpawnDungEnemy");

        StartCoroutine("GameTimer");
    }

    IEnumerator SpawnDungEnemy()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(0.5f - 0.1f, 0.5f + 0.1f));

            Instantiate(enemyGameObject, new Vector3(Random.Range(-5.0f - 1.0f, 5.0f + 1.0f), 0.0f, 21.0f) + Vector3.up, Quaternion.identity, this.transform).GetComponent<DungEnemy>().setDungEnemy(Random.Range(10.0f - 0.0f, 10.0f + 2.0f));
        }
    }

    IEnumerator GameTimer()
    {
        yield return new WaitForSeconds(time);

        AllDungEnemyDestroy();

        StopCoroutine("SpawnDungEnemy");

        Win();
    }

    void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Win();
        //}
    }

    public void Win()
    {
        Debug.Log("WinNextGame");
        //UnityEngine.SceneManagement.SceneManager.LoadScene("");
    }

    public void RestartGame()
    {
        Debug.Log("RestartGame");

        AllDungEnemyDestroy();

        StopCoroutine("StartDungGame");
        StopCoroutine("SpawnDungEnemy");
        StopCoroutine("GameTimer");

        StartCoroutine("StartDungGame");
    }

    private void AllDungEnemyDestroy()
    {
        foreach (Transform child in this.transform)
        {
            Destroy(child.gameObject);
        }
    }

}
