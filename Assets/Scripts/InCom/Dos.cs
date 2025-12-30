using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using System.Net;
using UnityEngine.SceneManagement;

public class Dos : MonoBehaviour
{
    public string programsPth;
    public InputField inputField;

    public List<string> programs = new List<string>();
    //private bool inp = false;
    private bool select;
    private string ans;
    private int programsIdx;

    public List<Text> DosTxts;

    public GameObject selectUI;
    public GameObject access;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadTxt();
        
        access.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        /*if (inp) Keyboard Input
        {
            if (Input.GetKeyDown(KeyCode.Return))
            {
                inp = false;
            }
            else if (Input.GetKeyDown(KeyCode.Backspace) && ans.Length > 0)
            {
                Debug.Log("back");
                ans = ans.Substring(0, ans.Length - 1);
            }
            else if (Input.anyKeyDown)
            {
                ans += Input.inputString;
            }
            Debug.Log(ans);
            DosTxts.text = txt + ans;
        }*/
        if (select)
        {
            gameObject.SetActive(true);
            // 상하방향키로 프로그램 선택
            if (Input.GetKeyDown(KeyCode.UpArrow)) {
                programsIdx = (programsIdx - 1 + programs.Count) % programs.Count;
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow)) {
                programsIdx = (programsIdx + 1) % programs.Count;
            }
            if (Input.GetKeyDown(KeyCode.Return))
                Select();
				
            //선택된 텍스트 강조
            for (int i = 0; i < programs.Count; i++)
            {
                if (i == programsIdx)
                    DosTxts[i].GetComponent<Text>().color = new Color32(43, 43, 43, 255);
                else
                    DosTxts[i].GetComponent<Text>().color = Color.white;
            }
            
            selectUI.GetComponent<RectTransform>().anchoredPosition = new Vector2(0, 300.0f - programsIdx * 80.0f);
        }
    }

    void Select()
    {
        Debug.Log(programs[programsIdx]);
        switch (programs[programsIdx])
        {
            case "COMMAND.COM":
                GameManager.instance.LoadSceneAsync("Command");
                break;
            case "\u2588\u2588\u2588\u2588":
                if (GameManager.instance.eventCnt >= 12) GameManager.instance.LoadSceneAsync("CTRL");
                else
                {
                    access.SetActive(true);
                    return;
                }
                break;
            case "Rhythmmania.exe":
                GameManager.instance.LoadSceneAsync("Rhythmmania");
                break;
            case "README.txt":
                Txt.file = "readme";
                GameManager.instance.LoadSceneAsync("Txt");
                break;
        }
        select = false;
        SceneManager.UnloadSceneAsync("InCom");
    }
    
    void LoadTxt()
    {
        programs.Clear();
        using (StreamReader sr = new StreamReader(programsPth))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                programs.Add(line);
            }
        }
        Debug.Log(DosTxts);
        if (DosTxts == null || DosTxts.Count == 0)
        {
            Debug.Log("DosTxts 리스트가 비어있습니다!");
            return;
        }
        
        for (int i = 0; i < DosTxts.Count; i++)
        {
            DosTxts[i].text = i < programs.Count ? programs[i] : "";
        }
        
        select = true;
        programsIdx = 0;
    }
}
