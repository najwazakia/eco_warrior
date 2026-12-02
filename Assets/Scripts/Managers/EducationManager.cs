using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EducationManager : MonoBehaviour
{
    public static EducationManager Instance { get; private set; }

    [Header("UI Edukasi Layar Hasil (Win / Lose)")]
    public TMP_Text winEducationText;
    public TMP_Text loseEducationText;

    [Header("UI Edukasi Real-Time Saat Bermain")]
    public TMP_Text hudEducationText;
    public float hudDisplayDuration = 4f;

    [Header("Daftar Konten Edukasi SDG 12 (Minimal 5 Fakta)")]
    [TextArea(2, 4)]
    public List<string> sdg12Facts = new List<string>()
    {
        "1. Dampak Daur Ulang Anorganik: Memilah 1 ton sampah plastik dan logam secara tepat mampu menghemat hingga 5.774 kWh energi listrik serta mencegah pencemaran mikroplastik di laut.",
        "2. Manfaat Kompos Sampah Organik: Sampah organik mencakup lebih dari 50% limbah rumah tangga; mengolahnya menjadi kompos menekan emisi gas metana penyebab pemanasan global.",
        "3. Bahaya Limbah B3: Satu baterai bekas yang dibuang sembarangan dapat mencemari hingga 167.000 liter air tanah akibat kandungan logam berat merkuri dan kadmium.",
        "4. Prinsip 3R (Reduce, Reuse, Recycle): Mengurangi penggunaan plastik sekali pakai dari sumbernya jauh lebih efektif menekan volume TPA dibanding sekadar mendaur ulang.",
        "5. Mendukung Target SDG 12: Pemilahan sampah dari rumah adalah kontribusi nyata dalam mewujudkan Konsumsi dan Produksi yang Bertanggung Jawab (SDG 12.5)."
    };

    private int currentFactIndex = 0;
    private Coroutine hideHudCoroutine;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        // Pastikan teks edukasi HUD kosong saat permainan baru dimulai
        if (hudEducationText != null)
        {
            hudEducationText.text = "";
            hudEducationText.gameObject.SetActive(false);
        }
    }

    public void ShowNextFactOnHud()
    {
        if (sdg12Facts == null || sdg12Facts.Count == 0 || hudEducationText == null) return;

        hudEducationText.gameObject.SetActive(true);
        hudEducationText.text = sdg12Facts[currentFactIndex];
        currentFactIndex = (currentFactIndex + 1) % sdg12Facts.Count;

        if (hideHudCoroutine != null)
            StopCoroutine(hideHudCoroutine);

        hideHudCoroutine = StartCoroutine(HideHudAfterDelay());
    }

    private IEnumerator HideHudAfterDelay()
    {
        yield return new WaitForSeconds(hudDisplayDuration);
        if (hudEducationText != null)
        {
            hudEducationText.text = "";
            hudEducationText.gameObject.SetActive(false);
        }
    }

   public void ShowEducationSummary(bool isWin, int correctCount = 0, int totalTrash = 15)
    {
        if (hudEducationText != null)
            hudEducationText.gameObject.SetActive(false);

        if (sdg12Facts == null || sdg12Facts.Count == 0)
            return;

        // Panel hasil hanya punya satu kotak "FunFact",
        // jadi tampilkan satu fakta acak agar tidak meluber.
        string summary = sdg12Facts[Random.Range(0, sdg12Facts.Count)];

        if (isWin && winEducationText != null)
            winEducationText.text = summary;
        else if (!isWin && loseEducationText != null)
            loseEducationText.text = summary;
    }
}