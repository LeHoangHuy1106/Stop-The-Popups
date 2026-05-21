using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

public enum ClipSound
{
    Button,
    Good,
    Normal,
    Over,
    Jump,
    end,
    show
}

public class AudioController : MonoBehaviour
{
    public static AudioController Instance;

    [Header("Sound Settings")]
    public AudioSource source;
    public List<AudioClip> clips = new List<AudioClip>();
    public Toggle btnSound;

    [Header("Music Settings")]
    public AudioSource sourceMusic;
    public AudioClip clipMusic;
    public Toggle btnMusic;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Setup();

        if (btnSound != null)
            btnSound.onValueChanged.AddListener(_ => SoundEvent());

        if (btnMusic != null)
            btnMusic.onValueChanged.AddListener(_ => MusicEvent());
    }

    // ================= SOUND =================

    private void SoundEvent()
    {
        bool isMute = btnSound.isOn;

        source.volume = isMute ? 0f : 1f;

        DataUser.SetInt(Constants.DataSound, isMute ? 0 : 1);
    }

    // ================= MUSIC =================

    private void MusicEvent()
    {
        bool isMute = btnMusic.isOn;

        sourceMusic.volume = isMute ? 0f : 1f;

        DataUser.SetInt(Constants.DataMusic, isMute ? 0 : 1);
    }

    // ================= SETUP =================

    private void Setup()
    {
        bool isSoundEnable = DataUser.GetInt(Constants.DataSound, 1) == 1;
        bool isMusicEnable = DataUser.GetInt(Constants.DataMusic, 1) == 1;

        if (btnSound != null)
            btnSound.isOn = !isSoundEnable;

        if (btnMusic != null)
            btnMusic.isOn = !isMusicEnable;

        source.volume = isSoundEnable ? 1f : 0f;
        sourceMusic.volume = isMusicEnable ? 1f : 0f;

        PlayMusic();
    }

    // ================= PLAY SOUND =================

    public void PlaySound(ClipSound sound)
    {
        int index = (int)sound;

        if (index >= 0 && index < clips.Count)
        {
            source.PlayOneShot(clips[index]);
        }
    }

    public void Stop() => source.Stop();

    // ================= MUSIC =================

    public void PlayMusic()
    {
        if (clipMusic == null) return;

        sourceMusic.clip = clipMusic;
        sourceMusic.loop = true;
        sourceMusic.Play();
    }
}