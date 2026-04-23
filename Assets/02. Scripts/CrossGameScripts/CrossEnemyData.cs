using UnityEngine;

[CreateAssetMenu(fileName = "CrossEnemyData", menuName = "Scriptable Object/CrossEnemyData", order = int.MaxValue)]
public class CrossEnemyData : ScriptableObject
{
    public float posX;
    public float posY;
    [Space]
    public float interval;
    [Space]
    public Direction direction;
    public float moveSpeed;
    public float destroyTime;
}
