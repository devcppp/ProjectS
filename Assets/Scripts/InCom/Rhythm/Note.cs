using System;
using UnityEngine;

public class Note : MonoBehaviour, IPooledObject
{
    public GameObject canvas;

    private RectTransform rect;
    
    //public GameObject judgeline;
    private bool judge;
    private float dist;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnNoteSet()
    {
        rect = gameObject.GetComponent<RectTransform>();
        
        transform.SetParent(canvas.transform);
        rect.anchoredPosition = new Vector2(rect.anchoredPosition.x, 550.0f);
        transform.localScale = new Vector3(125.0f, 30.0f, 1.0f);

        /* 속력 확인
        time = 0.0f;
        judge = false;
        dist = rect.anchoredPosition.y - judgeline.GetComponent<RectTransform>().anchoredPosition.y;
        Debug.Log($"{rect.anchoredPosition.y} - {judgeline.GetComponent<RectTransform>().anchoredPosition.y} = {dist}"); */
    }

    // Update is called once per frame
    void Update()
    {
        if (rect == null)
            return;
        
        //transform.Translate(0,-(RhythmGameManager.instance.speed * 10 * Time.deltaTime),0); => 이동 단위 : 유니티 유닛 (픽셀 단위 X, 즉 anchoredPosition과 단위가 같지 않음!)
        rect.anchoredPosition += Vector2.down * ((float)RhythmGameManager.instance.speed * 192.5f * Time.deltaTime); // 이동 단위 : 캔버스 기준 단위(픽셀 단위)!
        
        if (rect.anchoredPosition.y <= -600.0f)
        {
            PoolManager.instance.ReleaseObj(this.gameObject);
        }
        
        // 속력 확인
        if (rect.anchoredPosition.y <= -220.0f && !judge)
        {
            //Debug.Log(Set.instance.songTime);
            judge = true;
        }
    }
}
