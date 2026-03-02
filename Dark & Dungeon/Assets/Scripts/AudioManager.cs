using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static float globalVolume = 1f;
    private List<AudioSource> audioSources = new List<AudioSource>();

    void Start()
    {
        AudioSource[] sources = FindObjectsOfType<AudioSource>();
        foreach (AudioSource source in sources)
        {
            audioSources.Add(source);
        }

        UpdateVolume();
    }

    public static void SetGlobalVolume(float volume)
    {
        globalVolume = volume;
        FindObjectOfType<AudioManager>().UpdateVolume();
    }

    void UpdateVolume()
    {
        foreach (AudioSource source in audioSources)
        {
            source.volume = globalVolume;
        }
    }
}
