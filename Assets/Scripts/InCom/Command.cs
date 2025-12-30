using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class Command : MonoBehaviour
{
    public InputField inputField;
    
    private bool inp = false;
    private string s;
    private string[] s_split;

    public Text txt;

    public GameObject black;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        txt.text = "C:\\>";
        s = "";
        inp = true;
        
        black.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.instance.LoadSceneAsync("InCom");
            SceneManager.UnloadSceneAsync("Command");
        }
        
        if (inp)
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                inp = false;
                Debug.Log(s);
                Enter();
            }
            else if (Input.GetKeyDown(KeyCode.Backspace) && s.Length > 0)
            {
                Debug.Log("back");
                s = s.Substring(0, s.Length - 1);
                txt.text = txt.text.Substring(0, txt.text.Length - 1);
            }
            else if (Input.anyKeyDown && !Input.GetKeyDown(KeyCode.Backspace))
            {
                s += Input.inputString;
                txt.text += Input.inputString;
            }
        }
    }
    
    void Enter()
    {
        s_split = s.Split(' ');
        // command processing
        if (s == "help")
        {
            txt.text += "\ncls : 화면을 지웁니다.\necho text : 문자열 \"text\"를 출력합니다.\nshutdown : 컴퓨터를 종료합니다.\n";
        }
        else if (s == "cls")
        {
            txt.text = "";
        }
        else if (s_split[0] == "echo")
        {
            txt.text += "\n" + s.Replace("echo ", "") + "\n";
        }
        else if (s == "shutdown")
        {
            gameObject.SetActive(false);
            black.SetActive(true);
            Invoke("Shutdown", 2.0f);
        }
        else
        {
            txt.text += "\n잘못된 명령입니다.\n";
        }
        
        txt.text += "C:\\>";
        s = "";
        inp = true;
    }

    public void Shutdown()
    {
        SceneManager.UnloadSceneAsync("Command");
        Player.isSchool = true;
        
        if (GameManager.instance.eventCnt == 0) GameManager.instance.Event(1);
    }
}