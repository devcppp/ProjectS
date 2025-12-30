using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using TMPro;

public class Button : MonoBehaviour
{
    public GameObject screenOFF;
    public GameObject screenON;
    public GameObject titleBlack;

    private Image img;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void Start()
    {
        if (SceneManager.GetActiveScene().name == "Title")
        {
            img = titleBlack.GetComponent<Image>();
            titleBlack.SetActive(false);
        }
        
    }
    public void Update()
    {
        
    }
    
    public void BtStart()
    {
        GameManager.instance.Event(0);
        screenOFF.SetActive(false);
        screenON.SetActive(true);
        titleBlack.SetActive(true);
        StartCoroutine("FadeIn");
        Invoke("GameStart", 2.0f);
    }

    public void BtQuit()
    {
        Application.Quit();
    }

    public void BtRestart()
    {
        SceneManager.LoadScene("Title");
    }

    public void SpeedUp()
    {
        if (RhythmGameManager.instance.speed < 998.6m)
            RhythmGameManager.instance.speed += 0.5m;
        else
            RhythmGameManager.instance.speed = 999m;
        
        EventSystem.current.SetSelectedGameObject(null); // 포커스 제거 (enter 입력 방지)
    }

    public void SpeedDown()
    {
        if (RhythmGameManager.instance.speed > 1.4m)
            RhythmGameManager.instance.speed -= 0.5m;
        else
            RhythmGameManager.instance.speed = 1m;
        
        EventSystem.current.SetSelectedGameObject(null); // 포커스 제거 (enter 입력 방지)
    }

    public void ctrlL()
    {
        ctrlP.ans += "l";
        GameObject.FindWithTag("Player").GetComponent<ctrlP>().Move(-1, 0);
    }

    public void ctrlR()
    {
        ctrlP.ans += "r";
        GameObject.FindWithTag("Player").GetComponent<ctrlP>().Move(1, 0);
    }

    public void ctrlU()
    {
        ctrlP.ans += "u";
        GameObject.FindWithTag("Player").GetComponent<ctrlP>().Move(0, 1);
    }

    public void ctrlD()
    {
        ctrlP.ans += "d";
        GameObject.FindWithTag("Player").GetComponent<ctrlP>().Move(0, -1);
    }

    public void E()
    {
        Player.principalAns += "e";
        GameManager.instance.line.text = Player.principalAns;
    }

    public void W()
    {
        Player.principalAns += "w";
        GameManager.instance.line.text = Player.principalAns;
    }

    public void S()
    {
        Player.principalAns += "s";
        GameManager.instance.line.text = Player.principalAns;
    }

    public void N()
    {
        Player.principalAns += "n";
        GameManager.instance.line.text = Player.principalAns;
    }

    //////

    public void GameStart()
    {
        SceneManager.LoadScene("School");
    }
    
    private IEnumerator FadeIn() // 1.5초 소요
    {
        float fadeCnt = 0;
        while (fadeCnt < 1.0f)
        {
            fadeCnt += 0.01f; // 알파값 100번 바꾸기
            yield return new WaitForSeconds(0.015f); // 총 소요 시간 = 대기시간 * 100
            img.color = new Color(0, 0, 0, fadeCnt);
        }
    }
}
