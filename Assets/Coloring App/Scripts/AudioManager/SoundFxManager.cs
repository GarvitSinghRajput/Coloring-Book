using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundFxManager : MonoBehaviour
{
    [SerializeField] private AudioSource audioSource;

    [SerializeField] private AudioClip[] clips;
    private ClipEnum clipEnum;

    public static Action<ClipEnum> PlaySfx;

    private void OnValidate()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }
    

    private void OnEnable()
    {
        PlaySfx += OnPlaySfx;
    }
    
    private void OnDisable()
    {
        PlaySfx -= OnPlaySfx;
    }
    
    private void OnPlaySfx(ClipEnum _clip)
    {
        if(audioSource.isPlaying)
            audioSource.Stop();

        audioSource.clip = clips[(int)_clip];
        audioSource.Play();
    }
}

public enum ClipEnum
{
    ButtonClick,
    Gliss,
    Negative,
    Popup,
    Book,
    Whoosh
}

