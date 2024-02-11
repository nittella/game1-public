using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;
    public AudioSource mainMenuMusic, bossBattleMusic, levelVictoryMusic;
    public AudioSource[] levelTracks;
    public AudioSource[] allSFX;

    void Awake()
    {
        if (instance == null)
        {
            SetupAudioManager();
        } else if (instance != this)
        {
            Destroy(gameObject);
        }

    }

    public void SetupAudioManager()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StopAllMusic()
    {
        mainMenuMusic.Stop();
        bossBattleMusic.Stop();
        levelVictoryMusic.Stop();
        foreach (AudioSource track in levelTracks)
        {
            track.Stop();
        }
    }

    public void PlayMainMenuMusic()
    {
        StopAllMusic();
        mainMenuMusic.Play();
    }

    public void PlayBossBattleMusic()
    {
        StopAllMusic();
        bossBattleMusic.Play();
    }

    public void PlayLevelMusic(int trackNumber)
    {
        StopAllMusic();
        if (trackNumber < levelTracks.Length)
        {
            levelTracks[trackNumber].Play();
        }
    }

    public void PlayLevelVictoryMusic()
    {
        StopAllMusic();
        levelVictoryMusic.Play();
    }

    public void PlaySFX(int sfxToPlay)
    {
        if (sfxToPlay >= 0 & sfxToPlay < allSFX.Length)
        {
            allSFX[sfxToPlay].Stop();
            allSFX[sfxToPlay].Play();
        }
    }

    
    public void PlaySFXPitched(int sfxToPlay)
    {
        if (sfxToPlay >= 0 & sfxToPlay < allSFX.Length)
        {
            allSFX[sfxToPlay].Stop();
            allSFX[sfxToPlay].pitch = Random.Range(0.75f, 1.25f);
            allSFX[sfxToPlay].Play();
        }
    }
}
