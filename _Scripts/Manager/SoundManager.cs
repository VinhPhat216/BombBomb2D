using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource; // nhạc nền (loop)
    [SerializeField] private AudioSource sfxSource; // hiệu ứng (1 phát)

    [Header("Clips")]
    [SerializeField] private List<AudioClip> bgmClips; // list nhạc nền
    [SerializeField] private List<AudioClip> sfxClips; // list hiệu ứng

    private Dictionary<BGMType, AudioClip> bgmDict;
    private Dictionary<SFXType, AudioClip> sfxDict;

    private void Awake()
    {
        // Singleton
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Khởi tạo Dictionary
        bgmDict = new Dictionary<BGMType, AudioClip>();
        sfxDict = new Dictionary<SFXType, AudioClip>();

        for (int i = 0; i < bgmClips.Count; i++)
            bgmDict[(BGMType)i] = bgmClips[i];

        for (int i = 0; i < sfxClips.Count; i++)
            sfxDict[(SFXType)i] = sfxClips[i];

        // Load volume đã lưu
        bgmSource.volume = PlayerPrefs.GetFloat("BGMVolume", 1f);
        sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1f);
    }

    // ----------------- BGM -----------------
    public void PlayBGM(BGMType type)
    {
        if (bgmDict.ContainsKey(type))
        {
            if (bgmSource.clip == bgmDict[type] && bgmSource.isPlaying) return; // tránh restart liên tục

            bgmSource.clip = bgmDict[type];
            bgmSource.loop = true;
            bgmSource.Play();
        }
        else
        {
            Debug.LogWarning("BGM chưa có: " + type);
        }
    }

    public void StopBGM()
    {
        bgmSource.Stop();
    }

    public void SetBGMVolume(float value)
    {
        bgmSource.volume = value;
        PlayerPrefs.SetFloat("BGMVolume", value);
    }

    // ----------------- SFX -----------------
    public void PlaySFX(SFXType type)
    {
        if (sfxDict.ContainsKey(type))
        {
            sfxSource.PlayOneShot(sfxDict[type], sfxSource.volume);
        }
        else
        {
            Debug.LogWarning("SFX chưa có: " + type);
        }
    }

    public void SetSFXVolume(float value)
    {
        sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }
}

// Enum cho nhạc nền
public enum BGMType
{
    MainMenu,
    Select1,
    Select2,
    GamePlay1,
    GamePlay2,
    GamePlay3,
    Lose,
    Win,
}

// Enum cho hiệu ứng
public enum SFXType
{
    PlaceBomb,
    Explosion,
    PlayerDeath,
    EnemyDeath,
    PickUpItem,
    KickBomb,
    ComTounchPlayer,
    ButtonClick,
}
