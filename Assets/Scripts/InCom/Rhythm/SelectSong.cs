using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UI;
using System.IO;
using UnityEngine.SceneManagement;

public class SelectSong : MonoBehaviour
{
    public string songsPth;
    public InputField inputField;

    public List<Dictionary<string, string>> songs = new List<Dictionary<string, string>>();
    //private bool inp = false;
    private bool select;
    private string ans;
    private int songsIdx;

    public List<Text> DosTxts;

    public Text songInfo;
    public GameObject selectUI;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadTxt();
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
            // 상하방향키로 난이도 선택
            if (Input.GetKeyDown(KeyCode.UpArrow)) {
                songsIdx = (songsIdx - 1 + songs.Count) % songs.Count;
                Debug.Log(songsIdx);
            }
            else if (Input.GetKeyDown(KeyCode.DownArrow)) {
                songsIdx = (songsIdx + 1) % songs.Count;
                Debug.Log(songsIdx);
            }
            if (Input.GetKeyDown(KeyCode.Return))
                Select();
				
            //선택된 텍스트 강조
            for (int i = 0; i < songs.Count; i++)
            {
                if (i == songsIdx)
                    DosTxts[i].GetComponent<Text>().color = new Color32(43, 43, 43, 255);
                else
                    DosTxts[i].GetComponent<Text>().color = Color.white;
            }
            
            selectUI.GetComponent<RectTransform>().anchoredPosition = new Vector2(-334.0f, 300.0f - songsIdx * 80.0f);
            
            songInfo.text = songs[songsIdx]["Artist"] + "\n" + songs[songsIdx]["Title"] + "\n" + songs[songsIdx]["BPM"] + "BPM\nLv." + songs[songsIdx]["Lv"];
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GameManager.instance.LoadSceneAsync("InCom");
            SceneManager.UnloadSceneAsync("RhythmMania");
        }
    }

    void Select()
    {
        select = false;
        Debug.Log(songs[songsIdx]["Title"]);
        RhythmGameManager.instance.song = songs[songsIdx]["Title"];
        RhythmGameManager.instance.bpm = float.Parse(songs[songsIdx]["BPM"]);
        GameManager.instance.LoadSceneAsync("InGame");
        SceneManager.UnloadSceneAsync("RhythmMania");
    }
    
    void LoadTxt()
    {
        songs.Clear();
        using (StreamReader sr = new StreamReader(songsPth))
        {
            string line;
            int i = 0;
            Dictionary<string, string> d = null;
            while ((line = sr.ReadLine()) != null)
            {
                if (i % 4 == 0)
                {
                    d = new Dictionary<string, string>(); //d.Clear()를 하면 값은 초기화되지만 인스턴스는 사라지지 않고 그대로이기 때문에 리스트의 원소의 값이 모두 마지막에 저장한 딕셔너리의 값이 됨(그래서 모든 원소의 값이 같은 것!)
                    d.Add("Artist", line);
                }
                else if (i % 4 == 1)
                {
                    d.Add("Title", line);
                }
                else if (i % 4 == 2)
                {
                    d.Add("BPM", line);
                }
                else if (i % 4 == 3)
                {
                    d.Add("Lv", line);
                    songs.Add(d); //d의 값을 추가하는게 아니라 d가 저장된 메모리의 주솟값을 추가! (class, List, Dictionary와 같은 타입은 참조형 타입(reference types)이기 때문!)
                }

                i++;
            }
        }
        if (DosTxts == null || DosTxts.Count == 0)
        {
            Debug.Log("DosTxts 리스트가 비어있습니다!");
            return;
        }
        
        for (int i = 0; i < DosTxts.Count; i++)
        {
            DosTxts[i].text = i < songs.Count ? songs[i]["Title"] : "";
        }
        
        select = true;
        songsIdx = 0;
    }
}
