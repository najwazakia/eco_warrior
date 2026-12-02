using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Memutar bunyi klik (bubble) untuk SEMUA Button dan Toggle di scene,
/// termasuk yang sedang nonaktif (panel Pause, Settings, hasil misi, dll).
///
/// Taruh satu di setiap scene. Instance pertama bertahan antar scene
/// (DontDestroyOnLoad) sehingga bunyi tidak terpotong saat tombol memuat
/// scene lain; instance duplikat di scene berikutnya otomatis dihapus.
/// </summary>
[DisallowMultipleComponent]
public class UIClickSound : MonoBehaviour
{
    public static UIClickSound Instance { get; private set; }

    [Header("Audio")]
    public AudioClip clickClip;

    [Range(0f, 1f)]
    public float volume = 0.8f;

    [Tooltip("Variasi pitch acak kecil agar bunyi tidak terasa monoton.")]
    [Range(0f, 0.3f)]
    public float pitchVariation = 0.08f;

    [Header("Cakupan")]
    public bool includeToggles = true;

    private AudioSource audioSource;

    // Abaikan perubahan Toggle dari script saat scene baru dimuat
    // (mis. SettingsManager mengisi nilai awal) agar tidak berbunyi sendiri.
    private const float StartupMuteSeconds = 0.25f;
    private float muteUntil;
    private readonly HashSet<Selectable> hooked = new HashSet<Selectable>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            // Instance dari scene sebelumnya sudah ada; ia yang akan
            // memasang bunyi ke tombol scene ini lewat sceneLoaded.
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (transform.parent != null)
            transform.SetParent(null);

        DontDestroyOnLoad(gameObject);

        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.spatialBlend = 0f; // bunyi UI = 2D
        audioSource.ignoreListenerPause = true;

        SceneManager.sceneLoaded += OnSceneLoaded;
        muteUntil = Time.unscaledTime + StartupMuteSeconds;

        HookScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            Instance = null;
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        hooked.RemoveWhere(s => s == null);
        muteUntil = Time.unscaledTime + StartupMuteSeconds;
        HookScene(scene);
    }

    /// <summary>
    /// Pasang bunyi klik ke semua Button/Toggle di scene (aktif maupun nonaktif).
    /// </summary>
    public void HookScene(Scene scene)
    {
        if (!scene.IsValid())
            return;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            foreach (Button button in root.GetComponentsInChildren<Button>(true))
                Hook(button);

            if (includeToggles)
            {
                foreach (Toggle toggle in root.GetComponentsInChildren<Toggle>(true))
                    Hook(toggle);
            }
        }
    }

    /// <summary>
    /// Pasang bunyi ke satu tombol (berguna untuk tombol yang dibuat saat runtime).
    /// </summary>
    public void Hook(Selectable selectable)
    {
        if (selectable == null || !hooked.Add(selectable))
            return;

        if (selectable is Button button)
            button.onClick.AddListener(PlayClick);
        else if (selectable is Toggle toggle)
            toggle.onValueChanged.AddListener(_ =>
            {
                if (Time.unscaledTime >= muteUntil)
                    PlayClick();
            });
    }

    public void PlayClick()
    {
        if (clickClip == null || audioSource == null)
            return;

        audioSource.pitch = 1f + Random.Range(-pitchVariation, pitchVariation);
        audioSource.PlayOneShot(clickClip, volume);
    }
}
