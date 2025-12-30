using UnityEngine;
using System.Collections.Generic;
using System.Data;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;

public class Txt : MonoBehaviour
{
    public static string file;
    
    public Text txt;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (file == "readme")
        {
            txt.text = "CereNet\u2122 HN-23\n\n사용법\n\n" +
                       "1. 텍스트 파일(.txt) 읽기\n텍스트 파일 선택 후 Enter를 누르면 텍스트 파일을 열 수 있습니다. 스크롤을 통해 모든 텍스트를 볼 수 있습니다.\n\n" +
                       "2. 텍스트 파일 쓰기\n텍스트 파일은 COMMAND.COM을 통해 생성할 수 있습니다.\n\n" +
                       "3. COMMAND.COM\n명령 프롬프트입니다. help 입력 시 사용 가능한 명령어를 볼 수 있습니다.";
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.UnloadSceneAsync("Txt");
            SceneManager.LoadScene("InCom", LoadSceneMode.Additive);
        }
    }
}
