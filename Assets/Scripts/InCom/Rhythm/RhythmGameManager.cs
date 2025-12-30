using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;
using UnityEngine.Playables;
using UnityEngine.UI;

public class RhythmGameManager : MonoBehaviour
{
    public string song;
    public decimal speed; // decimal : 고정 소수점 방식
    public float bpm;

    public Text scrollSpeed;
    
    #region Singleton
    public static RhythmGameManager instance { get; private set; }
    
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
    
    void Start()
    {
        speed = 3m;
    }
    
    void Update()
    {
        if (SceneManager.GetActiveScene().name == "Rhythmmania")
        {
            scrollSpeed = GameObject.Find("ScrollSpeedNum").GetComponent<Text>();
            scrollSpeed.text = speed.ToString();
            
            if (Input.GetKeyDown(KeyCode.LeftArrow) && speed > 1)
            {
                speed -= 0.1m;
            }
            else if (Input.GetKeyDown(KeyCode.RightArrow) && speed < 999)
            {
                speed += 0.1m;
            }
        }
    }
}
