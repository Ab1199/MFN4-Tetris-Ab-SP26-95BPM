using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WwiseMusicManager : MonoBehaviour
{
    public static WwiseMusicManager instance;

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        
       /* AkSoundEngine.SetRTPCValue("PauseFilter", 0, null);
        AkSoundEngine.PostEvent("Start", this.gameObject);*/
    }

    public void StartTheMusic()
    {
        AkSoundEngine.SetRTPCValue("PauseFilter", 0, null);
        AkSoundEngine.PostEvent("Start", this.gameObject);
    }

    public void PauseTheMusic()
    {
        AkSoundEngine.PostEvent("pause", null);
    }

    public void UnPauseTheMusic()
    {
        AkSoundEngine.PostEvent("unpause", null);
    }

    public void StopTheMusic()
    {
        AkSoundEngine.PostEvent("Stop", this.gameObject);
    }

}
