using UnityEngine;

public enum Sfx { Kick, Miss, Push, PushWarning, Steal, GoldSteal, Out, Count, Go, Win }

// روی Managers
public class AudioManager : MonoBehaviour
{
    [Header("Music")]
    public AudioClip music;
    [Range(0f, 1f)] public float musicVolume = 0.35f;

    [Header("SFX")]
    public AudioClip kick, miss, push, pushWarning, steal, goldSteal, eliminated, count, go, win;

    [Header("UI")]
    public AudioClip menuClick;

    private static AudioManager instance;
    private AudioSource sfxSource;
    private AudioSource musicSource;

    void Awake()
    {
        instance = this;
        sfxSource = gameObject.AddComponent<AudioSource>();

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = music;
        musicSource.loop = true;
        ApplyVolumes();
        if (music != null) musicSource.Play();
    }

    public static void ApplyVolumes()
    {
        if (instance == null) return;
        instance.musicSource.volume = instance.musicVolume * PlayerPrefs.GetFloat("music", 1f);
        instance.sfxSource.volume = PlayerPrefs.GetFloat("sfx", 1f);
    }

    public static void PlayClick()
    {
        if (instance != null && instance.menuClick != null) instance.sfxSource.PlayOneShot(instance.menuClick, 1f);
    }

    // برای OnClick دکمه‌هایی که صحنه عوض نمی‌کنن
    public void Click() => PlayClick();

    public static void Play(Sfx sfx, float volume = 1f)
    {
        if (instance == null) return;
        AudioClip clip = instance.Clip(sfx);
        if (clip != null) instance.sfxSource.PlayOneShot(clip, volume);
    }

    private AudioClip Clip(Sfx sfx)
    {
        switch (sfx)
        {
            case Sfx.Kick: return kick;
            case Sfx.Miss: return miss;
            case Sfx.Push: return push;
            case Sfx.PushWarning: return pushWarning;
            case Sfx.Steal: return steal;
            case Sfx.GoldSteal: return goldSteal;
            case Sfx.Out: return eliminated;
            case Sfx.Count: return count;
            case Sfx.Go: return go;
            default: return win;
        }
    }
}
