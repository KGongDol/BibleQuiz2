using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class TitleAudio : MonoBehaviour
{
    public AudioMixer bcMixer; // Bible Challange Mixer;
    public AudioMixer doozyMixer;

    public AudioClip[] bgmList;
    public AudioSource bgmSource;

    void Start()
    {
        InitSettingValue();

        //if (PlayerPrefs.HasKey("MuteAudio"))
        //    GlobalValue.g_MuteAudio = System.Convert.ToBoolean(PlayerPrefs.GetInt("MuteAudio"));

        //if (PlayerPrefs.HasKey("MasterVolume"))
        //    GlobalValue.g_MasterVolume = PlayerPrefs.GetFloat("MasterVolume");

        //if (PlayerPrefs.HasKey("BgmVolume"))
        //    GlobalValue.g_BgmVolume = PlayerPrefs.GetFloat("BgmVolume");

        //if (PlayerPrefs.HasKey("SfxVolume"))
        //    GlobalValue.g_SfxVolume = PlayerPrefs.GetFloat("SfxVolume");

        // Mute
        Camera.main.GetComponent<AudioListener>().enabled = !GlobalValue.g_MuteAudio;
        bgmSource.enabled = !GlobalValue.g_MuteAudio;

        // ¸¶½ºÅÍ º¼·ý
        bcMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
        doozyMixer.SetFloat("Master", GlobalValue.g_MasterVolume);

        // BGM
        bcMixer.SetFloat("BGM", GlobalValue.g_BgmVolume);

        // SFX
        doozyMixer.SetFloat("UIVolume", GlobalValue.g_SfxVolume);

        int randIdx = Random.Range(0, bgmList.Length);
        bgmSource.clip = bgmList[randIdx];
        bgmSource.Play();
    }

    void InitSettingValue()
    {
        if (PlayerPrefs.HasKey("MuteAudio"))
            GlobalValue.g_MuteAudio = System.Convert.ToBoolean(PlayerPrefs.GetInt("MuteAudio"));

        if (PlayerPrefs.HasKey("MasterVolume"))
            GlobalValue.g_MasterVolume = PlayerPrefs.GetFloat("MasterVolume");

        if (PlayerPrefs.HasKey("BgmVolume"))
            GlobalValue.g_BgmVolume = PlayerPrefs.GetFloat("BgmVolume");

        if (PlayerPrefs.HasKey("SfxVolume"))
            GlobalValue.g_SfxVolume = PlayerPrefs.GetFloat("SfxVolume");

        if (PlayerPrefs.HasKey("Vibration"))
        {
            GlobalValue.g_Vibration = System.Convert.ToBoolean(PlayerPrefs.GetInt("Vibration"));
        }
        else
            GlobalValue.g_Vibration = true;

        // Mute
        //Camera.main.GetComponent<AudioListener>().enabled = !g_MuteAudio;

        if (GlobalValue.g_MuteAudio == false)
        {
            // ¸¶½ºÅÍ º¼·ý
            bcMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
            doozyMixer.SetFloat("Master", GlobalValue.g_MasterVolume);
            // BGM
            bcMixer.SetFloat("BGM", GlobalValue.g_BgmVolume);
            // SFX
            doozyMixer.SetFloat("UIVolume", GlobalValue.g_SfxVolume);
        }
        else
        {
            // ¸¶½ºÅÍ º¼·ý
            bcMixer.SetFloat("Master", -80.0f);
            doozyMixer.SetFloat("Master", -80.0f);
            // BGM
            bcMixer.SetFloat("BGM", -80.0f);
            // SFX
            doozyMixer.SetFloat("UIVolume", -80.0f);
        }
    }
}
