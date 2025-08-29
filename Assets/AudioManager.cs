using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public Sound[] musicSounds, sfxSounds;
    public AudioSource musicSource, oneShotSFX;

    public Dictionary<string, AudioSource> sfxSources = new Dictionary<string, AudioSource>();

    private void Awake()
    {
        if (Instance != null && Instance != this) 
        {
            Destroy(gameObject);
            return;            
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

    }

    private void Start()
    {
        PlayMusic("MainMenu");
    }
    public void PlayMusic(string name)
    {
        Sound sound = Array.Find(musicSounds, s => s.name == name);
        if (sound != null)
        {
            musicSource.clip = sound.clip;
            
            musicSource.Play();
        }

    }

    public void StopMusic(string name)
    {
        Sound sound = Array.Find(musicSounds, s => s.name == name);
        if (sound != null)
        {
            musicSource.clip = sound.clip;
            musicSource.Stop();
        }
    }

    public void MuteMusic()
    {
        musicSource.mute= true;
    }

    public void UnMuteMusic()
    {
        musicSource.mute= false;
    }

    public void MuteSFX()
    {
        foreach (AudioSource sfxSource in sfxSources.Values)
            sfxSource.mute= true;
        oneShotSFX.mute= true;
    }

    public void UnMuteSFX()
    {
        foreach (AudioSource sfxSource in sfxSources.Values)
            sfxSource.mute= false;
        oneShotSFX.mute = false;
    }

    public void PlaySFX(string name)
    {
        Sound sound = Array.Find(sfxSounds, x => x.name == name);
        if (sound != null)
        {
            if(sfxSources.ContainsKey(name))
            {
                sfxSources[name].clip = sound.clip;
            }
            else
            {
                GameObject newAudioSourceObj = new GameObject();
                newAudioSourceObj.transform.parent = transform;
                AudioSource newSource = newAudioSourceObj.AddComponent<AudioSource>();
                newSource.clip = sound.clip;
                newSource.mute = oneShotSFX.mute;
                sfxSources.Add(name, newSource);
            }
            sfxSources[name].volume = sound.volume;
            sfxSources[name].Play();
        }
    }

    public void PauseSFX(string name)
    {
        sfxSources[name].Pause();
    }

    public void StopSFX(string name)
    {

    }

    public void StopAllSFX()
    {
        foreach (AudioSource sfxSource in sfxSources.Values)
            sfxSource.Stop();
    }
    public void PlayOneShot(string name)
    {
        Sound sound = Array.Find(sfxSounds, x => x.name == name);
        if(sound != null)
        {
            oneShotSFX.PlayOneShot(sound.clip, sound.volume);
        }
    }

    public void FadeOut(string musicSound)
    {
        Debug.Log("In FadeOut");
        Sound sound = Array.Find(musicSounds, s => s.name == name);
        if (sound != null)
        {
            musicSource.clip = sound.clip;
            musicSource.Stop();
        }
        StartCoroutine(FadingOut(musicSource));
        Debug.Log("musicVolume: " +musicSource.volume);
    }

    IEnumerator FadingOut(AudioSource musicSource)
    {
        float startVolume = musicSource.volume;
        Debug.Log("Volume " + startVolume);
        while (musicSource.volume > 0)
        {
            musicSource.volume -= startVolume * Time.deltaTime / 0.2f;
            yield return null;
        }
        musicSource.Stop();
        musicSource.volume = startVolume;
    }
}
