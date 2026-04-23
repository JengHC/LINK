using System.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.AI;

public class BlockPathGameEnemy : NetworkBehaviour
{
    NavMeshAgent agent;

    private void Start()
    {
        if (IsHost)
        {
            agent = GetComponent<NavMeshAgent>();
            StartCoroutine(SetDestination());

            Invoke("DestroySelf", 5f);
        }
    }
    public void SetFast()
    {
        GetComponent<NavMeshAgent>().speed = 6;
    }
    IEnumerator SetDestination()
    {
        while (true)
        {
            agent.destination = Vector3.zero;
            yield return new WaitForSeconds(0.5f);
        }
    }

    void DestroySelf()
    {
        NetworkObject.Despawn(gameObject);
        Destroy(gameObject);
    }
}
