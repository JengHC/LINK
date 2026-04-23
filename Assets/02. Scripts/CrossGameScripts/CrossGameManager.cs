using UnityEngine;

public class CrossGameManager : BaseGameManager
{
    //[SerializeField] private GameObject playerGameObject;
    private Vector3 startPos = Vector3.up;

    [SerializeField] private GameObject finishGameObject;
    [SerializeField] private float finishPosX;
    [SerializeField] private float finishPosY;

    public override void GameRoutine()
    {
    }
}
