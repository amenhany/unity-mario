using System.Collections.Generic;
using UnityEngine;

namespace Mario.Audio {

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Sound Table")]
    public AudioKeyClip[] audioClips;

    private Dictionary<AudioKey, AudioClip> clipDict;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            BuildClipDictionary();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void BuildClipDictionary()
    {
        clipDict = new Dictionary<AudioKey, AudioClip>();
        foreach (var entry in audioClips)
        {
            if (!clipDict.ContainsKey(entry.key))
                clipDict.Add(entry.key, entry.clip);
        }
    }

    public void PlaySFX(AudioKey key)
    {
        if (clipDict.TryGetValue(key, out var clip) && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    public void PlayMusic(AudioClip clip, bool loop = true)
    {
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();
}
}
