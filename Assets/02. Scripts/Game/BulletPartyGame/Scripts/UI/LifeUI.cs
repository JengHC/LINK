using UnityEngine;

public class LifeUI : MonoBehaviour
{
    public LifeDisplayer LifeDisplayerInstance;
    int life = 2;

    void Start()
    {
        //LifeDisplayerInstance.SetLives(life);
    }

    public void LoseLife()
    {
        // Debug.Log("LoseLife() 호출됨. 현재 life: " + life);
        life--;
        LifeDisplayerInstance.SetLives(life);

        if (life <= 0)
        {
            // GameManager를 통해 게임 오버 처리
            //BulletPartyGameManager.Instance.GameOver();
        }
    }
}
