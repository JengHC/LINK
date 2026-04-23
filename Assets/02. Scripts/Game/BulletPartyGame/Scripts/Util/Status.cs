using UnityEngine;

[CreateAssetMenu(fileName = "Status", menuName = "Scriptable Objects/Status")]
public class Status : ScriptableObject
{
    [SerializeField] private GameObject prefab;
    [SerializeField] private int maxHealth;
    [SerializeField] private int attack;


    public GameObject Prefab
    { get { return prefab; } }
    public int MaxHealth
    { get { return maxHealth; } }
    public int Attack
    { get { return attack; } }

}
