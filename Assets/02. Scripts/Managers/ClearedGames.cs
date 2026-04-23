using System.Collections.Generic;
using UnityEngine;

public class ClearedGames : MonoBehaviour
{
    static ClearedGames instance;
    public static ClearedGames Instance
    {
        get
        {
            if (instance == null)
            {
                GameObject singletonObject = new GameObject("ClearedGames");
                instance = singletonObject.AddComponent<ClearedGames>();
                DontDestroyOnLoad(singletonObject);
            }
            return instance;
        }
    }

    public HashSet<GameName> clearedGames = new HashSet<GameName>();
}
