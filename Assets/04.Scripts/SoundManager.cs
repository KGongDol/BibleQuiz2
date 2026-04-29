using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
public enum SFX
{
    talent,
    heart,

    correct,            // 정답 맞출 때 나는 소리
    incorrect,          // 틀렸을 때 나는 소리

    timerChallenge,     // 퀴즈 도전시 5초 타이머
    challengeStart,     // 퀴즈 0초때 시작 효과음
    timerQuiz,          // 10초 잔여 타이머 알람

    // 퀴즈 맞혔을때 (빠밤~ + 연기pop)
    // 퀴즈 틀렸을때 (띠로링~ + 연기pop)
    pop,                // 퀴즈 정답공개시 혹은 풍선 터트릴시

    perfectResult_Fanfare,      // Fanfare
    perfectResult_Yay,      // Yay
    perfectResult_Cheer,      // Yay

    goodResult_Fanfare,         // 함성     (굿)
    goodResult_Yay,         // 함성     (굿)

    failResult_Fanfare,         // 천둥빗소리 (결과 실패시)
    failResult_Thunder,         // 천둥빗소리 (결과 실패시)

    spotlight, // 랭크 불켜질때
    dialogueMsg, // 캐릭터 말풍선
}

public class SoundManager : MonoBehaviour
{
    internal static SoundManager instance;

    [Header("SFX")]
    public GameObject sfxPlayer;
    public AudioClip[] sfxClips;
    AudioSource[] sfxSources;
    int sfxChannels = 16;
    int curSfxIdx = 0;
    public AudioMixerGroup sfxMixer;

    public SoundManager Instance
    {
        get
        {
            if (instance == null)
                instance = new SoundManager();

            return instance;
        }
    }

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }   
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        SFXPlayerInit();
    }

    private void Update()
    {
        if(minDialogueInterval > 0.0f)
        {
            minDialogueInterval -= Time.deltaTime;
        }
    }

    void SFXPlayerInit()
    {
        sfxSources = new AudioSource[sfxChannels];

        for(int i =0; i < sfxChannels; i++)
        {
            sfxSources[i] = sfxPlayer.AddComponent<AudioSource>();
            sfxSources[i].playOnAwake = false;
            sfxSources[i].loop = false;
            sfxSources[i].outputAudioMixerGroup = sfxMixer;
        }
    }

    public void PlaySFXSound(SFX sfx)
    {
        if(sfx == SFX.talent || sfx == SFX.heart || sfx == SFX.pop)
        {
            int talentSum = 0;
            if(sfxSources != null)
            {
                for(int i=0; i < sfxSources.Length; i++)
                {
                    if(sfxSources[i].isPlaying)
                    {
                        if(sfxSources[i].clip == sfxClips[(int)sfx])
                        {
                            talentSum++;
                        }
                    }
                }
            }

            if (talentSum > 4)
                return;
        }

        if(sfxSources != null)
        { 
            for(int i =0; i < sfxSources.Length; i++)
            {
                int loopIdx = (i + curSfxIdx) % sfxSources.Length;
                if (sfxSources[loopIdx].isPlaying)
                    continue;

                curSfxIdx = loopIdx;
                sfxSources[loopIdx].clip = sfxClips[(int)sfx];
                sfxSources[loopIdx].Play();
                break;
            }
        }
    }
    
    public void PlaySFXSoundDelayDelegate(SFX sfx, float delay)
    {
        StartCoroutine(IPlaySFXSoundDelay(sfx, delay));
    }

    IEnumerator IPlaySFXSoundDelay(SFX sfx, float delay)
    {
        while(delay > 0)
        {
            delay -= Time.deltaTime;
            yield return null;
        }

        PlaySFXSound(sfx);
        yield break;
    }
    
    float minDialogueInterval = 0.0f; // 같은 소리의 효과음이 재생되기 위한 최소한의 시간간격

    public void PlaySFXSoundByInterval(SFX sfx)
    {
        if (minDialogueInterval > 0)
            return;

        if (sfxSources != null)
        {
            for (int i = 0; i < sfxSources.Length; i++)
            {
                int loopIdx = (i + curSfxIdx) % sfxSources.Length;
                if (sfxSources[loopIdx].isPlaying)
                    continue;

                curSfxIdx = loopIdx;
                sfxSources[loopIdx].clip = sfxClips[(int)sfx];
                sfxSources[loopIdx].Play();
                minDialogueInterval = 0.2f;
                break;
            }
        }
    }

    public void StopSFXSound(SFX sfx)
    {
        for(int i =0; i < sfxSources.Length; i++)
        {
            if(sfxSources[i].isPlaying)
            {
                if (sfxSources[i].clip == sfxClips[(int)sfx])
                {
                    sfxSources[i].Stop();
                    break;
                }
            }
        }
    }


    public int GetPlayCountByType(SFX sfx)
    {
        int count = 0;

        if(sfxSources != null)
        { 
            for(int i =0; i < sfxSources.Length; i++)
            {
                if(sfxSources[i].isPlaying)
                {
                    if(sfxSources[i].clip == sfxClips[(int)sfx])
                    {
                        count++;
                    }
                }
            }
        }
        return count;
    }
}
