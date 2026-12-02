using UnityEngine;

/// <summary>
/// Pemutar SFX gameplay (2D) untuk satu level.
/// Panggil lewat helper statis, mis. GameSfx.PlayPickup().
/// </summary>
[DisallowMultipleComponent]
public class GameSfx : MonoBehaviour
{
    public static GameSfx Instance { get; private set; }

    [Header("Clip")]
    public AudioClip pickupClip;
    public AudioClip binOpenClip;
    public AudioClip sortCorrectClip;
    public AudioClip sortWrongClip;

    [Header("Jingle Akhir Game")]
    public AudioClip winClip;
    public AudioClip loseClip;

    [Tooltip("Jeda sebelum jingle menang/kalah, agar tidak bertumpuk dengan SFX pemilahan terakhir.")]
    public float endJingleDelay = 0.3f;

    [Header("Volume")]
    [Range(0f, 1f)] public float pickupVolume = 0.8f;
    [Range(0f, 1f)] public float binOpenVolume = 0.8f;
    [Range(0f, 1f)] public float sortVolume = 0.8f;
    [Range(0f, 1f)] public float jingleVolume = 0.9f;

    [Range(0f, 0.3f)] public float pitchVariation = 0.05f;

    private AudioSource audioSource;
    private AudioSource jingleSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f;

        // Sumber terpisah untuk jingle menang/kalah (tanpa variasi pitch).
        jingleSource = gameObject.AddComponent<AudioSource>();
        jingleSource.playOnAwake = false;
        jingleSource.spatialBlend = 0f;
        jingleSource.ignoreListenerPause = true;
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public static void PlayPickup()
    {
        if (Instance != null)
            Instance.Play(Instance.pickupClip, Instance.pickupVolume);
    }

    public static void PlayBinOpen()
    {
        if (Instance != null)
            Instance.Play(Instance.binOpenClip, Instance.binOpenVolume);
    }

    public static void PlaySortResult(bool isCorrect)
    {
        if (Instance != null)
            Instance.Play(isCorrect ? Instance.sortCorrectClip : Instance.sortWrongClip, Instance.sortVolume);
    }

    public static void PlayGameResult(bool isWin)
    {
        if (Instance == null)
            return;

        AudioClip clip = isWin ? Instance.winClip : Instance.loseClip;
        if (clip == null || Instance.jingleSource == null)
            return;

        Instance.jingleSource.Stop();
        Instance.jingleSource.clip = clip;
        Instance.jingleSource.volume = Instance.jingleVolume;
        Instance.jingleSource.PlayDelayed(Instance.endJingleDelay);
    }

    public void Play(AudioClip clip, float volume)
    {
        if (clip == null || audioSource == null)
            return;

        audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        audioSource.PlayOneShot(clip, volume);
    }
}
