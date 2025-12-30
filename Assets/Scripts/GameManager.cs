using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
using Unity.VisualScripting;

public class GameManager : MonoBehaviour
{
    #region Singleton
    
    public static GameManager instance { get; private set; }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    #endregion
    
    AsyncOperation async;
    private string activeScene;

    public TMP_Text line;

    public int eventCnt = 0;
    public int lineCnt = 0;

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "School")
        {
            line = GameObject.FindWithTag("line").GetComponent<TMP_Text>();
        }
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void Event(int i) //i가 음수면 event 진행에 영향 안주는거임. i가 양수면 eventCnt가 바뀌면서 event 진행에 영향을 주는 것
    {
        if (i >= 0)
        {
            eventCnt = i;

            switch (eventCnt)
            {
                case 0:
                    lineCnt = 0;
                    break;
                case 1:
                    lineCnt = 1;
                    break;
                case 2:
                    lineCnt = 2;
                    AudioManager.instance.InitializeAmbience(FMODEvents.instance.Jazz, new Vector3(5, 12, -4));
                    break;
                case 3:
                    lineCnt = 3;
                    break;
                case 4:
                    lineCnt = 4;
                    break;
                case 5:
                    lineCnt = 5;
                    break;
                case 6:
                    lineCnt = 6;
                    break;
                case 7:
                    lineCnt = 7;
                    break;
                case 8:
                    AudioManager.instance.StopAmbience();
                    lineCnt = 8;
                    break;
                case 9:
                    lineCnt = 9;
                    break;
                case 10:
                    lineCnt = 10;
                    break;
                case 11:
                    lineCnt = 11;
                    break;
                case 12:
                    lineCnt = -3;
                    break;
                case 13:
                    lineCnt = -3;
                    break;
                case 15:
                    lineCnt = 15;
                    break;
                case 17:
                    lineCnt = 17;
                    break;
            }
        }
        else
        {
            lineCnt = i;
        }

        switch (lineCnt)
        {
            case -3:
                line.text = "";
                break;
            case -2:
                line.text = "메틸 비올로겐 다이클로라이드...? 이게 뭐지?";
                break;
            case -1:
                line.text = "빵이 왜 여기 떨어져 있지?\n...자세히 보니, 4자 모양으로 파여져 있어.";
                break;
            case 1:
                line.text = "헉, 새벽까지 학교에 있었잖아! 빨리 나가야겠다!";
                break;
            case 2:
                line.text = "문이 잠겨있잖아?\n일단 1층에서 뭔가 단서를 찾아보자.";
                break;
            case 3:
                line.text = "회의실?\n그러고 보니 며칠 전에 나도 회의실로 불려갔던\n기억이 나. 거기서 뭘 했었지?";
                break;
            case 4:
                line.text = "여기가 회의실이었던 것 같아.\n근데 이건 무엇에 대한 적합도를 평가한 걸까?\n어쨌든 1층을 충분히 둘러보고 2층을 조사해보자.";
                break;
            case 5:
                line.text = "방향 자물쇠로 잠겨있네...";
                break;
            case 6:
                line.text = "오 열렸다! 여기는 교무실인가 보네.";
                break;
            case 7:
                line.text = "학생한테 ID를 붙인건가?\n근데 ID가 뭐이리 제각각이야;;";
                break;
            case 8:
                line.text = "TURN \u2588\u2588_1 OFF";
                break;
            case 9:
                line.text = "TURN \u2588\u2588_2 OFF";
                break;
            case 10:
                line.text = "TURN \u2588\u2588_3 OFF";
                break;
            case 11:
                line.text = "\u2588\u2588\u2588\u2588 IT \u2588\u2588\u2588";
                break;
            case 15:
                line.text = "어디서 문이 열리는 소리가 들린 것 같은데?";
                break;
            case 17:
                line.text = "RUN";
                break;
        }
        Debug.Log(eventCnt);
    }
    
    public void LoadSceneAsync(string sceneName)
    {
        StartCoroutine(LoadSceneAsyncCo(sceneName));
    }
    
    private IEnumerator LoadSceneAsyncCo(string sceneName)
    {
        activeScene = sceneName;
        AsyncOperation async = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive); //비동기 방식(like 코루틴)
        async.completed += OperationComplete;
        
        while (!async.isDone)
        {
            yield return null;
        }
    }
    
    private void OperationComplete(AsyncOperation op)
    {
        GameObject eventSystem = GameObject.FindWithTag("EventSystem");
        SceneManager.SetActiveScene(SceneManager.GetSceneByName(activeScene));
    }
}
