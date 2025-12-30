using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class PoolManager : MonoBehaviour
{
    [System.Serializable]
    public class Pool
    {
        public string tag;
        public GameObject prefab;
        public int size;
    }
    
    #region Singleton
    
    public static PoolManager instance;

    private void Awake()
    {
        instance = this;
    }
    
    #endregion
    
    public List<Pool> pools;
    public Dictionary<string, Queue<GameObject>> poolDict; // 오브젝트 풀의 자료형은 큐!
    public Dictionary<string, int> countActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        poolDict = new Dictionary<string, Queue<GameObject>>(); // 초기화
        countActive = new Dictionary<string, int>(); // 초기화
        
        foreach (Pool pool in pools) // pool에 사전 할당된 pools 객체 할당
        {
            Queue<GameObject> objPool = new Queue<GameObject>(); // 임시 풀을 큐 형태로 생성, 초기화 (temp 같은 느낌)

            for (int i = 0; i < pool.size; i++) // 오브젝트 복제 후 풀 채우기
            {
                GameObject obj = Instantiate(pool.prefab);
                obj.SetActive(false);
                objPool.Enqueue(obj);
            }
            
            poolDict.Add(pool.tag, objPool); // 임시 풀(큐)을 풀들 저장하는 딕셔너리에 할당
            countActive.Add(pool.tag, 0); // 풀 내의 Active 상태인 오브젝트 수 기록
        }
    }

    public GameObject GetObj(string tag, Vector3 pos, Quaternion rot) // 풀들 저장해놓은 poolDict에서 tag에 해당하는 풀의 오브젝트 꺼내기
    {
        if (!poolDict.ContainsKey(tag))
        {
            Debug.LogWarning("Pool with tag " + tag + " doesn't exist");
            return null;
        }

        GameObject obj = null;

        if (countActive[tag] >= poolDict[tag].Count) // Active 상태인 오브젝트 수가 풀 안의 오브젝트 수 이상이면 (더이상 풀 안에서 오브젝트 꺼낼 수 없음)
        {
            obj = Instantiate(poolDict[tag].Dequeue()); // 어쩔 수 없이 Instantiate
            obj.tag = "PoolOverObj"; // 풀에서 꺼내지 않은 오브젝트
        }
        else
        {
            obj = poolDict[tag].Dequeue(); // 생성할 오브젝트 풀에서 꺼내기(pop)
            obj.tag = tag;
            countActive[tag]++; // Active 상태인 오브젝트 수 +1
        }
        
        obj.SetActive(true); // 활성화
        obj.transform.position = pos;
        obj.transform.rotation = rot;

        IPooledObject pooledObj = obj.GetComponent<IPooledObject>();

        if (pooledObj != null)
        {
            pooledObj.OnNoteSet();
        }
        
        poolDict[tag].Enqueue(obj); // 오브젝트 풀에 다시 넣기(풀 내의 오브젝트 수 유지)

        return obj;
    }

    public void ReleaseObj(GameObject obj)
    {
        if (obj.CompareTag("PoolOverObj")) // 풀에서 꺼내지 않은 오브젝트
        {
            Destroy(obj); // Instantiate 했으니 그냥 Destroy
        }
        else
        {
            obj.SetActive(false); // 비활
            countActive[obj.tag]--; // Active 상태인 오브젝트 수 -1
        }
    }
}
