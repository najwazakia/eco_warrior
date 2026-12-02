using System.Collections;
using UnityEngine;

/// <summary>
/// Pemutar musik latar (BGM) untuk satu scene. Pasang satu per scene
/// dengan clip yang sesuai; musik berhenti otomatis saat scene diganti.
/// - Fade-in saat mulai
/// - Volume diredam saat game di-pause (PauseManager)
/// - Fade-out saat game selesai agar jingle menang/kalah terdengar jelas
/// </summary>
[DisallowMultipleComponent]
public class BgmPlayer : MonoBehaviour
{
    public static BgmPlayer Instance { get; private set; }

    [Header("Musik")]
    public AudioClip bgmClip;

    [Range(0f, 1f)]
    public float volume = 0.45f;

    [Header("Transisi")]
    public float fadeInDuration = 1.5f;
    public float fadeOutDuration = 1f;

    [Tooltip("Pengali volume saat game di-pause (0 = senyap).")]
    [Range(0f, 1f)]
    public float pausedVolumeMultiplier = 0.4f;

    private AudioSource audioSource;
    private Coroutine fadeCoroutine;
    private float fadeMultiplier = 0f;
    private bool stopped;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = true;
        audioSource.spatialBlend = 0f;
        audioSource.ignoreListenerPause = true;
        audioSource.priority = 0; // musik jangan sampai terpotong SFX
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void Start()
    {
        if (bgmClip == null)
            return;

        audioSource.clip = bgmClip;
        audioSource.volume = 0f;
        audioSource.Play();

        FadeTo(1f, fadeInDuration);
    }

    private void Update()
    {
        if (audioSource == null || !audioSource.isPlaying)
            return;

        bool paused = PauseManager.Instance != null && PauseManager.Instance.IsPaused();
        float pauseMultiplier = paused ? pausedVolumeMultiplier : 1f;

        audioSource.volume = volume * fadeMultiplier * pauseMultiplier;
    }

    /// <summary>
    /// Pelankan lalu hentikan musik (dipakai saat game selesai).
    /// </summary>
    public void FadeOutAndStop()
    {
        if (stopped)
            return;

        stopped = true;
        FadeTo(0f, fadeOutDuration, stopWhenDone: true);
    }

    public static void StopWithFade()
    {
        if (Instance != null)
            Instance.FadeOutAndStop();
    }

    private void FadeTo(float target, float duration, bool stopWhenDone = false)
    {
        if (fadeCoroutine != null)
            StopCoroutine(fadeCoroutine);

        fadeCoroutine = StartCoroutine(FadeRoutine(target, duration, stopWhenDone));
    }

    private IEnumerator FadeRoutine(float target, float duration, bool stopWhenDone)
    {
        float start = fadeMultiplier;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Unscaled: tetap berjalan walau Time.timeScale = 0 (pause).
            elapsed += Time.unscaledDeltaTime;
            fadeMultiplier = Mathf.Lerp(start, target, Mathf.Clamp01(elapsed / Mathf.Max(duration, 0.01f)));
            yield return null;
        }

        fadeMultiplier = target;
        fadeCoroutine = null;

        if (stopWhenDone)
            audioSource.Stop();
    }
}
