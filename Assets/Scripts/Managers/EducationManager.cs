using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EducationManager : MonoBehaviour
{
    public static EducationManager Instance;

    [Header("UI Edukasi Layar Hasil (Win / Lose)")]
    public TMP_Text winEducationText;
    public TMP_Text loseEducationText;

    [Header("UI Edukasi Real-Time Saat Bermain (Opsional)")]
    public TMP_Text hudEducationText;

    [Header("Daftar Konten Edukasi SDG 12 (Minimal 5 Fakta)")]
    [TextArea(2, 4)]
    public List<string> sdg12Facts = new List<string>()
    {
        "1. Dampak Daur Ulang Anorganik: Memilah 1 ton sampah plastik dan logam secara tepat mampu menghemat hingga 5.774 kWh energi listrik serta mencegah pencemaran mikroplastik di tanah dan laut.",
        "2. Bahaya Gas Metana Organik: Sampah organik yang tercampur dan membusuk tanpa oksigen di TPA menghasilkan gas metana—gas rumah kaca yang daya rusaknya 25 kali lebih kuat dari CO2.",
        "3. Ancaman Limbah Berbahaya (B3): Satu buah baterai bekas atau lampu neon yang dibuang sembarangan dapat mencemari ribuan liter air tanah dengan logam berat merkuri dan timbal.",
        "4. Prinsip 3R (Reduce, Reuse, Recycle): SDG Target 12.5 mendorong pengurangan timbulan limbah secara substansial melalui pencegahan, pengurangan, daur ulang, dan penggunaan kembali.",
        "5. Nilai Ekonomi Sirkular: Sampah terpilah dari sumbernya menjaga kualitas bahan baku daur ulang sehingga tidak berakhir menjadi residu yang menumpuk di tempat pembuangan akhir.",
        "6. Jejak Sampah Harian: Rata-rata setiap orang menghasilkan sekitar 0,7 kg sampah per hari; memilahnya menjadi Organik, Bahan Berbahaya, dan Anorganik memotong lebih dari 60% beban TPA."
    };

    private int currentFactIndex = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    private void Start()
    {
        // Tampilkan fakta pertama jika ada UI HUD edukasi
        if (hudEducationText != null && sdg12Facts.Count > 0)
        {
            hudEducationText.text = sdg12Facts[0];
        }
    }

    // Dipanggil setiap kali pemain berhasil/gagal memilah sampah agar edukasi berganti-ganti
    public void ShowNextHudFact()
    {
        if (sdg12Facts.Count == 0) return;

        currentFactIndex = (currentFactIndex + 1) % sdg12Facts.Count;

        if (hudEducationText != null)
        {
            hudEducationText.text = sdg12Facts[currentFactIndex];
        }
    }

    // Dipanggil saat game berakhir (Win / Lose)
    public void ShowEducationSummary(bool isWin, int correct, int wrong)
    {
        if (sdg12Facts.Count == 0) return;

        // Ambil 2 fakta berbeda secara acak dari 6 daftar fakta SDG 12 agar selalu bervariasi
        int firstIndex = Random.Range(0, sdg12Facts.Count);
        int secondIndex = (firstIndex + 1) % sdg12Facts.Count;

        string selectedFacts = $"{sdg12Facts[firstIndex]}\n\n{sdg12Facts[secondIndex]}";
        string headerStatus = isWin
            ? $"[Misi SDG 12 Tercapai] Kamu berhasil menyelamatkan {correct} dari {correct + wrong} sampah dengan pemilahan tepat!\n\n"
            : $"[Evaluasi SDG 12] Baru {correct} sampah terpilah benar dan {wrong} masih keliru tercampur. Minimal 10 benar untuk menyelamatkan lingkungan!\n\n";

        string fullMessage = headerStatus + selectedFacts;

        if (isWin && winEducationText != null)
            winEducationText.text = fullMessage;

        if (!isWin && loseEducationText != null)
            loseEducationText.text = fullMessage;
    }
}