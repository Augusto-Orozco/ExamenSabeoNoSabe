using UnityEngine;

/// <summary>
/// Música y efectos de sonido. Persiste entre escenas (la música no se corta al cambiar de escena).
/// Ponlo en un objeto vacío de la primera escena. Si otra escena trae otro AudioManager con otra
/// 'startMusic', cambia la canción y el duplicado se destruye.
///   AudioManager.Play(clip);                        // efecto (funciona aunque no haya AudioManager)
///   AudioManager.Instance.PlayMusic(clip);
///   AudioManager.Instance.SetMusicVolume(0.5f);     // conectable a un Slider
/// </summary>
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Música")]
    public AudioClip startMusic;
    [Range(0f, 1f)] public float musicVolume = 0.5f;

    [Header("Efectos")]
    [Range(0f, 1f)] public float sfxVolume = 1f;
    [Tooltip("Variación de tono aleatoria en PlaySFXRandomPitch")]
    public float pitchVariation = 0.1f;

    [Tooltip("Guardar volúmenes en PlayerPrefs")]
    public bool saveVolumes = true;

    const string MusicKey = "Vol_Music";
    const string SfxKey = "Vol_SFX";

    AudioSource musicSource;
    AudioSource sfxSource;

    public bool IsMuted => AudioListener.volume <= 0f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Instance = null;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (startMusic != null) Instance.PlayMusic(startMusic);
            Destroy(gameObject);
            return;
        }

        Instance = this;
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.loop = true;
        musicSource.playOnAwake = false;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;

        if (saveVolumes)
        {
            musicVolume = PlayerPrefs.GetFloat(MusicKey, musicVolume);
            sfxVolume = PlayerPrefs.GetFloat(SfxKey, sfxVolume);
        }
        ApplyVolumes();

        if (startMusic != null) PlayMusic(startMusic);
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    // ---------------- Música ----------------

    public void PlayMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (musicSource.clip == clip && musicSource.isPlaying) return;
        musicSource.clip = clip;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();
    public void PauseMusic() => musicSource.Pause();
    public void ResumeMusic() => musicSource.UnPause();

    // ---------------- Efectos ----------------

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.pitch = 1f;
        sfxSource.PlayOneShot(clip);
    }

    public void PlaySFXRandomPitch(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        sfxSource.PlayOneShot(clip);
    }

    /// Reproduce un efecto aunque no exista AudioManager en la escena.
    public static void Play(AudioClip clip)
    {
        if (clip == null) return;
        if (Instance != null)
        {
            Instance.PlaySFX(clip);
            return;
        }
        Camera cam = Camera.main;
        AudioSource.PlayClipAtPoint(clip, cam != null ? cam.transform.position : Vector3.zero);
    }

    // ---------------- Volumen (conectar a Sliders con Dynamic float) ----------------

    public void SetMusicVolume(float value)
    {
        musicVolume = Mathf.Clamp01(value);
        ApplyVolumes();
        Save();
    }

    public void SetSfxVolume(float value)
    {
        sfxVolume = Mathf.Clamp01(value);
        ApplyVolumes();
        Save();
    }

    public void ToggleMute() => AudioListener.volume = IsMuted ? 1f : 0f;
    public void SetMuted(bool muted) => AudioListener.volume = muted ? 0f : 1f;

    void ApplyVolumes()
    {
        musicSource.volume = musicVolume;
        sfxSource.volume = sfxVolume;
    }

    void Save()
    {
        if (!saveVolumes) return;
        PlayerPrefs.SetFloat(MusicKey, musicVolume);
        PlayerPrefs.SetFloat(SfxKey, sfxVolume);
        PlayerPrefs.Save();
    }
}
