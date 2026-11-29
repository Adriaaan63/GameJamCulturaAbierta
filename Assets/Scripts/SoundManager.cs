using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Serializable]
    public struct EntradaSonido
    {
        public string id;
        public AudioClip clip;
    }
    
    [Header("Audio Sources")]
    [SerializeField]private  AudioSource musicSource;
    [SerializeField]private  AudioSource sfxSource;

    [Header("Audios")] 
    public List<EntradaSonido> SFXs;
    public List<EntradaSonido> Tracks;
    
    private Dictionary<string, AudioClip> soundFXs;
    private Dictionary<string, AudioClip> musicTracks;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        soundFXs = new Dictionary<string, AudioClip>();
        foreach (var effect in SFXs)
        {
            if (!string.IsNullOrEmpty(effect.id) || !soundFXs.ContainsKey(effect.id))
            {
                soundFXs.Add(effect.id, effect.clip);
            }
        }
        
        musicTracks = new Dictionary<string, AudioClip>();
        foreach (var track in Tracks)
        {
            if (!string.IsNullOrEmpty(track.id) || !soundFXs.ContainsKey(track.id))
            {
                musicTracks.Add(track.id, track.clip);
            }
        }
        
        SetSFXVolume(1f);
        SetMusicVolume(0.5f);
    }

    public void PlaySFX(string clipName, float volMultiplier = 1f, float pitchVariation = 0f, float volVariation = 0f)
    {
        if (clipName == null || sfxSource == null || !soundFXs.TryGetValue(clipName, out var sfx)) return;

        sfxSource.pitch = 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
        float vol = volMultiplier * (1f + UnityEngine.Random.Range(-volVariation, volVariation));
        sfxSource.PlayOneShot(sfx, Mathf.Clamp01(vol));
    }

    public void PlayMusic(string trackName, bool loop = true)
    {
        if (musicSource == null || !musicTracks.ContainsKey(trackName)) return;
        AudioClip track = musicTracks[trackName];

        if (musicSource.clip == track && musicSource.isPlaying) return;
        Debug.Log("play "+trackName);
        musicSource.clip = track;
        musicSource.loop = loop;
        musicSource.Play();
    }
    
    public static void SetMasterVolume(float value)
    {
        AudioListener.volume = Mathf.Clamp01(value);
        Debug.Log(AudioListener.volume+"master");
    }

    public  void SetMusicVolume(float value)
    {
        if (musicSource != null) musicSource.volume = Mathf.Clamp01(value);
        Debug.Log($"music={musicSource.volume} playing={musicSource.isPlaying} instance={GetEntityId()} esLaInstancia={(this == Instance)}", this);
    }

    public  void SetSFXVolume(float value)
    {
        if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(value);
        Debug.Log(sfxSource.volume+"sfx");
    }

    
}
