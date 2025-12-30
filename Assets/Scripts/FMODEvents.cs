using UnityEngine;
using FMODUnity;

public class FMODEvents : MonoBehaviour
{
    [field: Header("BGM")]
    [field: SerializeField] public EventReference Jazz { get; private set; }
    [field: SerializeField] public EventReference Cosmic { get; private set; }
    //[field: SerializeField] public EventReference Cosmic { get; private set; }

    [field: Header("RhythmGame")]
    [field: SerializeField] public EventReference Memoir { get; private set; }
    [field: SerializeField] public EventReference R { get; private set; }

    public static FMODEvents instance { get; private set; }

    private void Awake()
    {
        if (instance != null)
        {
            Debug.LogError("Found more than one FMODEvents in the scene.");
        }
        instance = this;
    }
}
