using UnityEngine;

public class Collapse : MonoBehaviour
{
    private Rigidbody[] rbs;
    public GameObject wall;

    private bool isCollapse = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rbs = GetComponentsInChildren<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isCollapse && GameManager.instance.eventCnt == 11)
        {
            isCollapse = true;

            wall.SetActive(true);
            foreach (Rigidbody rb in rbs)
            {
                rb.isKinematic = false;
            }
        }
    }
}
