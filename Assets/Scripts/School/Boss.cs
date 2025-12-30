using UnityEngine;
using UnityEngine.AI;


public class Boss : MonoBehaviour
{
    public GameObject cam;
    public Transform player;
    public GameObject boss;

    private NavMeshAgent agent;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        boss.SetActive(false);
        
        agent = boss.GetComponent<NavMeshAgent>();
        if (cam == null)
        {
            cam = GameObject.Find("Main Camera");
        }
    }

    // Update is called once per frame
    void Update()
    {
        boss.transform.LookAt(cam.transform.position);
        boss.transform.position = new Vector3(boss.transform.position.x, 0f, boss.transform.position.z);

        if (GameManager.instance.eventCnt >= 17)
        {
            boss.SetActive(true);
            agent.SetDestination(player.position);
        }
            
    }
}
