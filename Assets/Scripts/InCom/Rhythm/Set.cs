using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Set : MonoBehaviour
{
    PoolManager poolManager;

    private const float judgeDist = 770; // 노트 생성 위치에서 판정선(보다 조금 위)까지의 거리
    
    public List<NoteData> noteList;
    public int noteIdx;
    public bool noteEnd;
    //public bool isPlaying;
    public double curTime; //ms
    public double songTime; //ms
    public double tickTime; //ms
    public double judgeTime;
    public double offset; //ms

    public List<GameObject> note;
    
    /*#region Singleton
    public static Set instance { get; private set; }
    
    private void Start()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    #endregion*/
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void Awake()
    {
        poolManager = PoolManager.instance;
        
        noteList = new List<NoteData>();
        //isPlaying = false;
        
        ReadChart(RhythmGameManager.instance.song);
        
        curTime = 0;
        songTime = -4000;
        
        Invoke("PlaySong", 4f);
    }

    void Update() //FixedUpdate 쓰면 안됨! (생성 타이밍 정확하지 않음)
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Quit();
        }
        
        if (noteEnd)
            return;
        
        songTime += Time.deltaTime * 1000;
        curTime += Time.deltaTime * 1000;
        if (noteIdx == 0) // 첫 노트
        {
            judgeTime = offset;
            tickTime = offset;
        }
        else
        {
            judgeTime = offset + (60 / RhythmGameManager.instance.bpm * 4 * (noteList[noteIdx].m - 1) + 60 / (RhythmGameManager.instance.bpm * noteList[noteIdx].beat) * (noteList[noteIdx].tick - 1)) * 1000;
            tickTime = 60 / (RhythmGameManager.instance.bpm * noteList[noteIdx].beat) * 1000;
        }
        
        if (curTime >= tickTime + 4000 - 800 / ((double)RhythmGameManager.instance.speed * 192.5) * judgeDist)
        {
            SetNote();
            curTime -= tickTime;
            noteIdx++;
        }
        if (noteIdx >= noteList.Count)
        {
            noteEnd = true;
        }
    }
    
    void ReadChart(string s)
    {
        noteList.Clear();
        noteIdx = 0;
        noteEnd = false;
        
        TextAsset txtFile = Resources.Load("Dos/Rhythm/" + s) as TextAsset;
        StringReader reader = new StringReader(txtFile.text);

        offset = double.Parse(reader.ReadLine()); // 채보 맨 첫번째 줄 : 오프셋
        
        while (reader != null)
        {
            string line = reader.ReadLine();

            if (line == null)
                break;
            
            NoteData noteData = new NoteData();
            noteData.m = int.Parse(line.Split(',')[0]);
            noteData.beat = int.Parse(line.Split(',')[1]);
            noteData.tick = int.Parse(line.Split(',')[2]);
            noteData.keyPos = int.Parse(line.Split(',')[3]);
            noteList.Add(noteData);
        }

        foreach (NoteData data in noteList)
        {
            Debug.Log(data.m);
            Debug.Log(data.beat);
            Debug.Log(data.keyPos);
        }
        reader.Close();
    }

    void SetNote()
    {
        int pos = noteList[noteIdx].keyPos;
        int i;
        while (pos > 0)
        {
            i = (int)Math.Truncate(Math.Log10(pos));
            pos %= (int)Math.Pow(10, i);
            PoolManager.instance.GetObj("Note" + i.ToString(), note[i].transform.position, Quaternion.Euler(note[i].transform.rotation.x, note[i].transform.rotation.y, note[i].transform.rotation.z));
        }
    }
    
    void PlaySong()
    {
        switch (RhythmGameManager.instance.song) //AudioManager가 먼저 있어야함! (Title 씬 먼저 켜야 함)
        {
            case "Memoir":
                AudioManager.instance.InitializeBGM(FMODEvents.instance.Memoir);
                break;
            case "R (8bit Ver.)":
                AudioManager.instance.InitializeBGM(FMODEvents.instance.R);
                break;
        }
    }
    
    void Quit()
    {
        AudioManager.instance.StopBGM();
        GameManager.instance.LoadSceneAsync("RhythmMania");
        SceneManager.UnloadSceneAsync("InGame");
    }
}
