using UnityEngine;

/// <summary>Plays looping background music across scene loads.</summary>
public class MusicManager : MonoBehaviour
{
    public static MusicManager Instance { get; private set; }

    [SerializeField] private AudioClip _musicClip;
    [SerializeField] [Range(0f, 1f)] private float _volume = 0.4f;
    [SerializeField] private bool _playOnAwake = true;
    [SerializeField] private bool _persistBetweenScenes = true;

    private AudioSource _audioSource;

    /// <summary>Ensures a single music manager exists and starts playback.</summary>
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (_persistBetweenScenes)
            DontDestroyOnLoad(gameObject);

        if (_musicClip == null)
            _musicClip = Resources.Load<AudioClip>("Audio/Music/background");

        _audioSource = GetComponent<AudioSource>();
        if (_audioSource == null)
            _audioSource = gameObject.AddComponent<AudioSource>();

        _volume = AudioSettings.GetVolume();

        _audioSource.clip = _musicClip;
        _audioSource.loop = true;
        _audioSource.playOnAwake = false;
        _audioSource.volume = _volume;

        if (_playOnAwake && _musicClip != null)
            Play();
    }

    /// <summary>Starts or resumes background music if a clip is assigned.</summary>
    public void Play()
    {
        if (_musicClip == null || _audioSource == null) return;
        if (!_audioSource.isPlaying)
            _audioSource.Play();
    }

    /// <summary>Stops background music.</summary>
    public void Stop()
    {
        if (_audioSource != null)
            _audioSource.Stop();
    }

    /// <summary>Sets music volume (0–1).</summary>
    public void SetVolume(float volume)
    {
        _volume = Mathf.Clamp01(volume);
        if (_audioSource != null)
            _audioSource.volume = _volume;
    }

    /// <summary>Replaces the current track and optionally starts playing it.</summary>
    public void SetClip(AudioClip clip, bool playImmediately = true)
    {
        _musicClip = clip;
        if (_audioSource == null) return;

        _audioSource.clip = clip;
        if (playImmediately && clip != null)
            Play();
    }
}
