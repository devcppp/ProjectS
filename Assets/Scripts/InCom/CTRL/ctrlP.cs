using System;
using System.Collections;
using System.Text;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class ctrlP : MonoBehaviour
{
    TMP_Text playerTxt;
    public GameObject lArrow;
    public GameObject rArrow;
    public GameObject uArrow;
    public GameObject dArrow;

    public VideoPlayer video;
    public GameObject videoCanvas;

    public static string ans = "";

    private string pwd = "rrululdlddrrrruu";
    private bool glitchStarted = false;
    
    StringBuilder sb =  new StringBuilder("P");

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerTxt = GetComponent<TMP_Text>();
        //playerTxt.text = "P";
        
        videoCanvas.SetActive(false);

        ans = "";
        glitchStarted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (glitchStarted) return;
        
        if (ans == pwd)
        {
            glitchStarted = true;
            
            GameManager.instance.Event(14);
            //playerTxt.text = "Ƨ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032b";
            sb = new StringBuilder("Ƨ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032b");
            playerTxt.SetText(sb);
            Invoke("StartGlitch", 1.5f);
        }
        else if (ans.Length >= pwd.Length)
        {
            playerTxt.text = "Ƨɑcʁᴉɻᴉcԍ";
            Invoke("Exit", 2f);
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            Exit();
        }
    }
    
    public void Move(int h, int v)
    {
        GetComponent<RectTransform>().anchoredPosition += new Vector2(h, v) * 100.0f;
        lArrow.GetComponent<RectTransform>().anchoredPosition += new Vector2(h, v) * 100.0f;
        rArrow.GetComponent<RectTransform>().anchoredPosition += new Vector2(h, v) * 100.0f;
        uArrow.GetComponent<RectTransform>().anchoredPosition += new Vector2(h, v) * 100.0f;
        dArrow.GetComponent<RectTransform>().anchoredPosition += new Vector2(h, v) * 100.0f;
        
        Debug.Log(ans);
    }

    private void StartGlitch()
    {
        StartCoroutine(GlitchTxt());
        Invoke("CancelGlitchTxt", 3.08f);
    }
    private IEnumerator GlitchTxt()
    {
        while (true)
        {
            //playerTxt.text += "Ƨ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032b";
            sb.Append(
                "Ƨ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032bƧ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032bƧ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032bƧ\u0336\u0306\u034a\u0340\u033c\u0322ɑ\u0334\u030e\u0315\u0343\u030e\u0319ʌ\u0338\u033d\u031a\u034a\u0358\u0340\u0327\u0323\u0349ԍ\u0338\u0346\u0351\u0318\u0355\u0355\u032b");
            playerTxt.SetText(sb);

            yield return null;
        }
    }

    private void CancelGlitchTxt()
    {
        StopCoroutine(GlitchTxt());
        videoCanvas.SetActive(true);
        Invoke("Basement", 1f);
    }

    private void Exit()
    {
        if (GameManager.instance.eventCnt == 14)
        {
            video.Pause();
            videoCanvas.SetActive(false);
            GameManager.instance.Event(15);
            SceneManager.UnloadSceneAsync("CTRL");
            Player.isSchool = true;
        }
        else
        {
            SceneManager.UnloadSceneAsync("CTRL");
            GameManager.instance.LoadSceneAsync("InCom");
        }
    }

    private void Basement()
    {
        video.Play();
        Invoke("Exit", 15f);
    }
}