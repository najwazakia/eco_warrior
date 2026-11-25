using UnityEngine;

public class EducationManager : MonoBehaviour
{
    public static EducationManager Instance;

    [TextArea(2, 4)]
    public string[] educationalFacts = new string[]
{
    "Satu gerakan kecilmu memisahkan sampah hari ini adalah napas baru bagi bumi esok hari—karena alam tidak pernah meminta kita menyelamatkannya, kitalah yang membutuhkan alam untuk tetap hidup.",
    "Kulit pisang dan sisa makanan bukanlah akhir dari sebuah konsumsi. Di tangan yang peduli, sampah organik kembali ke pelukan tanah sebagai kompos yang menumbuhkan kehidupan baru.",
    "Sebuah botol plastik hanya kita gunakan lima menit, namun butuh ratusan tahun untuk hancur. Memilah sampah Recyclable berarti memutus rantai warisan polusi bagi generasi yang belum lahir.",
    "Tisu bekas dan kemasan berlapis sulit didaur ulang dan berakhir menumpuk di bumi. Memilah sampah Residual mengingatkan kita untuk lebih bijak mengurangi apa yang tak mampu dipulihkan alam.",
    "Bumi ini bukan warisan dari nenek moyang, melainkan titipan anak cucu kita. Setiap sampah yang kamu pilah dengan benar adalah langkah nyata mewujudkan SDG 12 demi masa depan yang lestari."
};

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public string GetRandomEducationalFact()
    {
        if (educationalFacts.Length == 0) return "";
        int index = Random.Range(0, educationalFacts.Length);
        return educationalFacts[index];
    }

    public string GetSortingFeedback(string trashName, string correctCategory, bool isCorrect)
    {
        if (isCorrect)
            return $"Benar! {trashName} adalah sampah {correctCategory}. (+10)";
        else
            return $"Salah! {trashName} seharusnya masuk tempat sampah {correctCategory}. (-5)";
    }
}