using UnityEngine;

public class LifeTime : MonoBehaviour
{
    float lifeTime = 6;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

}
