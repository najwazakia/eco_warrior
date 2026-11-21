using UnityEngine;

public class EducationManager : MonoBehaviour
{
    public static EducationManager Instance;

    [TextArea(2, 4)]
    public string[] educationalFacts = new string[]
    {
        "Tahukah kamu? Memilah sampah membantu daur ulang dan mengurangi pencemaran lingkungan.",
        "Sampah organik seperti kulit pisang, daun, dan sisa makanan dapat diolah menjadi kompos.",
        "Botol plastik, kaleng, dan kertas bersih termasuk sampah Recyclable yang dapat didaur ulang.",
        "Tisu bekas dan bungkus makanan multilapis masuk kategori Residual karena sulit didaur ulang.",
        "Membiasakan memilah sampah mendukung target SDG 12: Konsumsi dan Produksi yang Bertanggung Jawab."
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