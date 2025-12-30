using System.Collections;
using System.Security.Principal;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    private Rigidbody rb;
    private CharacterController cc;
    private RaycastHit hit;
    private Outline current;
    private Outline last;
    
    public float speed;
    public float mouseSpeed;
    
    public static bool isSchool; // Additive 씬 전환 시 School 씬 비활 유지
    private bool item;
    private bool door;
    
    private Animator DoorAnim;
    private GameObject Door;
    private GameObject pivot;
    private GameObject DoorCol;

    public GameObject principalDoor;
    public GameObject MusicDoor1;
    public GameObject MusicDoor2;
    public GameObject BasementDoor;

    public static string principalAns = "";
    private string principalPwd = "weseenewnews";
    
    //item
    private GameObject i;
    public GameObject letter;
    public GameObject interview;
    public GameObject principal;
    public GameObject students;
    public GameObject satam;

    public GameObject CosmicSound;
    
    Vector2 mouse = Vector2.zero;
    Vector3 dir;

    public Camera cam;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 30;
        
        rb = GetComponent<Rigidbody>();
        cc = GetComponent<CharacterController>();
        
        rb.freezeRotation = true;
        
        //InCom scene load
        GameManager.instance.LoadSceneAsync("InCom");
        isSchool = false;
        item = false;
    }

    // Update is called once per frame
    void FixedUpdate() // Update에 회전 코드 작성하면 중간중간에 끊김
    {
        if (item) return;
        cam.enabled = false;
        if (!isSchool) return;
        cam.enabled = true;
        
        //transform.Translate(Time.deltaTime * speed * dir);
        //Vector3 v = speed * (dir + new Vector3(mouse.x, 0, mouse.y));
        //rb.linearVelocity = v;
        //rb.MovePosition(rb.position + Time.deltaTime * speed * transform.TransformDirection(dir));
        cc.Move(transform.TransformDirection(new Vector3(dir.x * Mathf.Cos(transform.rotation.y * Mathf.Deg2Rad) - dir.z * Mathf.Sin(transform.rotation.y * Mathf.Deg2Rad), dir.y, dir.x * Mathf.Sin(transform.rotation.y * Mathf.Deg2Rad) + dir.z * Mathf.Cos(transform.rotation.y * Mathf.Deg2Rad))) * (speed * Time.fixedDeltaTime)); // 벡터 회전...
        transform.rotation = Quaternion.Euler(0, cam.transform.eulerAngles.y, 0);
        
        cam.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        cam.transform.rotation = Quaternion.Euler(cam.transform.rotation.eulerAngles.x - mouse.y, cam.transform.rotation.eulerAngles.y + mouse.x, 0);
        //mouse.y -> x축 회전에 영향, mouse.x -> y축 회전에 영향
        
        if (!cc.isGrounded)
        {
            dir.y += Physics.gravity.y * Time.fixedDeltaTime;
        }
    }

    void Update()
    {
        if (principalAns == principalPwd && GameManager.instance.eventCnt == 5)
        {
            GameManager.instance.Event(6);
            
            Door = principalDoor;
            DoorAnim = Door.GetComponent<Animator>();
            pivot = Door.transform.GetChild(0).gameObject;
            DoorCol = pivot.transform.GetChild(0).gameObject; // 자식의 자식 오브젝트 불러오기...
            
            DoorCol.GetComponent<BoxCollider>().enabled = false;
            DoorAnim.SetBool("Door", true);

            item = false;
        }
        if (GameManager.instance.eventCnt == 15)
        {
            DoorInteract(BasementDoor);
            GameManager.instance.Event(16);
        }
        if (item)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                item = false;
            }

            return;
        }
        if (!isSchool) return; // Command 씬에서 e키로 상호작용이 되면 InCom 씬이 생겨버림...
        
        Debug.DrawRay(cam.transform.position, cam.transform.forward * 2.5f, Color.cyan);
        if (Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, 2.5f))
        {
            hit.collider.gameObject.TryGetComponent<Outline>(out current); // Outline 스크립트 있으면 on/off 가능

            if (Input.GetKeyDown(KeyCode.E)) // 상호작용
            {
                if (hit.collider.gameObject.CompareTag("Door")) // 문 열기 & 닫기
                {
                    DoorInteract(hit.collider.gameObject);
                }
                else if (hit.collider.gameObject.CompareTag("Monitor"))
                {
                    isSchool = false;
                    GameManager.instance.LoadSceneAsync("InCom");
                }
                else if (hit.collider.gameObject.CompareTag("MainDoor") && GameManager.instance.eventCnt == 1)
                {
                    GameManager.instance.Event(2);
                }
                else if (hit.collider.gameObject.CompareTag("Letter"))
                {
                    if (GameManager.instance.eventCnt < 2) return;
                    if (GameManager.instance.eventCnt == 2) GameManager.instance.Event(3);
                    item = true;
                    StartCoroutine(Item("letter"));
                }
                else if (hit.collider.gameObject.CompareTag("Interview"))
                {
                    if (GameManager.instance.eventCnt < 3) return;
                    if (GameManager.instance.eventCnt == 3) GameManager.instance.Event(4);
                    item = true;
                    StartCoroutine(Item("interview"));
                }
                else if (hit.collider.gameObject.CompareTag("PrincipalDoor"))
                {
                    if (GameManager.instance.eventCnt < 4 || GameManager.instance.eventCnt > 5) return;
                    if (GameManager.instance.eventCnt == 4) GameManager.instance.Event(5);
                    item = true;
                    StartCoroutine(Item("principal"));
                }
                else if (hit.collider.gameObject.CompareTag("Students"))
                {
                    if (GameManager.instance.eventCnt < 6) return;
                    if (GameManager.instance.eventCnt == 6) GameManager.instance.Event(7);
                    item = true;
                    StartCoroutine(Item("students"));
                }
                else if (hit.collider.gameObject.CompareTag("MusicDoor") && GameManager.instance.eventCnt == 7)
                {
                    GameManager.instance.Event(8);
                        
                    cc.enabled = false;
                    transform.position += new Vector3(100.0f, 0.05f, 0f); //cc를 안 꺼주면 cc가 지속적으로 현재 위치를 재할당하기 때문에 이동해도 다시 원래 위치로 돌아옴
                    cc.enabled = true;

                    CosmicSound.SetActive(true);
                    
                    DoorInteract(MusicDoor1);
                    DoorInteract(MusicDoor2);
                }
                else if (hit.collider.gameObject.CompareTag("Gramophone1") && GameManager.instance.eventCnt == 8)
                {
                    CosmicSound.transform.position = new Vector3(105.5f, 10.8f, -67f);
                    
                    DoorInteract(MusicDoor1);
                    DoorInteract(MusicDoor2);
                    GameManager.instance.Event(9);
                }
                else if (hit.collider.gameObject.CompareTag("Gramophone2") && GameManager.instance.eventCnt == 9)
                {
                    CosmicSound.transform.position = new Vector3(173.5f, 10.5f, -27f);
                    
                    GameManager.instance.Event(10);
                }
                else if (hit.collider.gameObject.CompareTag("Gramophone3") && GameManager.instance.eventCnt == 10)
                {
                    CosmicSound.transform.position = new Vector3(101.3f, 12f, 3f);
                    
                    GameManager.instance.Event(11);
                }
                else if (hit.collider.gameObject.CompareTag("MusicDoor") && GameManager.instance.eventCnt >= 11)
                {
                    if (GameManager.instance.eventCnt == 11)
                    {
                        GameManager.instance.Event(12);

                        cc.enabled = false;
                        transform.position +=
                            new Vector3(-100.0f, 0f, 0f); //cc를 안 꺼주면 cc가 지속적으로 현재 위치를 재할당하기 때문에 이동해도 다시 원래 위치로 돌아옴
                        cc.enabled = true;

                        CosmicSound.SetActive(false);
                        
                        DoorInteract(MusicDoor2);
                    }
                    
                    DoorInteract(MusicDoor1);
                }
                else if (hit.collider.gameObject.CompareTag("Satamrun"))
                {
                    if (GameManager.instance.eventCnt < 12) return;
                    if (GameManager.instance.eventCnt == 12) GameManager.instance.Event(13);
                    item = true;
                    StartCoroutine(Item("satam"));
                }
                else if (hit.collider.gameObject.CompareTag("run1"))
                {
                    if (GameManager.instance.eventCnt == 16)
                    {
                        GameManager.instance.Event(17);
                    }
                }
                else if (hit.collider.gameObject.CompareTag("MainDoor") && GameManager.instance.eventCnt == 17)
                {
                    SceneManager.LoadScene("Ending");
                }
                else if (hit.collider.gameObject.CompareTag("Bbang"))
                {
                    GameManager.instance.Event(-1);
                }
                else if (hit.collider.gameObject.CompareTag("Nong"))
                {
                    GameManager.instance.Event(-2);
                }
            }
        }
        else current = null; // raycast에서 벗어난 오브젝트는 outline 활성화 대상에서 제외

        if (current != last) // Outline on/off Logic (feat.ChatGPT)
        {
            if (current != null) current.enabled = true;
            if (last != null) last.enabled = false;

            last = current;
        }
    }

    private void DoorInteract(GameObject obj)
    {
        Door = obj;
        DoorAnim = Door.GetComponent<Animator>();
        pivot = Door.transform.GetChild(0).gameObject;
        DoorCol = pivot.transform.GetChild(0).gameObject; // 자식의 자식 오브젝트 불러오기...
                    
        door = DoorAnim.GetBool("Door");
        DoorCol.GetComponent<BoxCollider>().enabled = door;
        DoorAnim.SetBool("Door", !(door));
    }

    private IEnumerator Item(string name)
    {
        switch (name)
        {
            case "letter":
                i = letter;
                break;
            case "interview":
                i = interview;
                break;
            case "principal":
                i = principal;
                break;
            case "students":
                i = students;
                break;
            case "satam":
                i = satam;
                break;
        }
        
        i.SetActive(true);
        if (i == principal) GameManager.instance.Event(-3);
        yield return new WaitUntil(() => !item); //item이 false가 될 때까지 실행 유예
        if (i == principal)
        {
            principalAns = "";
            GameManager.instance.Event(-3);
        }
        i.SetActive(false);
    }

    public void OnMove(InputValue inputValue) // Input System
    {
        float x = inputValue.Get<Vector2>().x;
        float z = inputValue.Get<Vector2>().y;
        
        dir = new Vector3(x, 0, z);
    }

    public void OnLook(InputValue inputValue) // Input System
    {
        mouse = inputValue.Get<Vector2>() * mouseSpeed * Time.deltaTime;
    }

    public void OnJump() // Input System
    {
        
        //if (!Physics.Raycast(transform.position, Vector3.down, 1.1f)) // 다중 점프 방지
        if (!cc.isGrounded) //Character Conroller 사용
            return;
        
        //rb.AddForce(new Vector3(0, 5, 0), ForceMode.Impulse);
        dir.y = 1.5f;
    }
}