using System.Runtime.CompilerServices;
using FMOD.Studio;
using UnityEngine;
using FMODUnity;

public class AudioManager : MonoBehaviour
{
    #region Singleton
    
    public static AudioManager instance { get; private set; }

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
    
    private EventInstance bgmEventInstance;
    private EventInstance ambienceEventInstance;
    

    public void PlayOneShot(EventReference sound, Vector3 worldPos)
    {
        RuntimeManager.PlayOneShot(sound, worldPos);
    }

    public void InitializeBGM(EventReference bgmEventReference)
    {
        bgmEventInstance = RuntimeManager.CreateInstance(bgmEventReference);
        bgmEventInstance.start();
    }

    public void InitializeAmbience(EventReference ambienceEventReference, Vector3 pos)
    {
        ambienceEventInstance = RuntimeManager.CreateInstance(ambienceEventReference);
        ambienceEventInstance.set3DAttributes(
            RuntimeUtils.To3DAttributes(pos)
        );
        ambienceEventInstance.start();
    }

    public void StopBGM()
    {
        bgmEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        bgmEventInstance.release();
    }

    public void StopAmbience()
    {
        ambienceEventInstance.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
        ambienceEventInstance.release();
        
        
    }
}
