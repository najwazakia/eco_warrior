using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance;

    public int currentScore = 0;
    public int correctCount = 0;
    public int wrongCount = 0;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void AddCorrectSort()
    {
        currentScore += 10; // Pilah benar +10[cite: 13]
        correctCount++;
        Debug.Log("Pilah BENAR! Skor sekarang: " + currentScore);
    }

    public void AddWrongSort()
    {
        currentScore = Mathf.Max(0, currentScore - 5); // Pilah salah -5, minimal 0[cite: 13]
        wrongCount++;
        Debug.Log("Pilah SALAH! Skor sekarang: " + currentScore);
    }

    public void AddCompletionBonus()
    {
        currentScore += 20; // Bonus selesai semua +20[cite: 13]
        Debug.Log("BONUS SELESAI! Total Skor: " + currentScore);
    }

    public float GetAccuracy()
    {
        int total = correctCount + wrongCount;
        if (total == 0) return 0f;
        return ((float)correctCount / total) * 100f;
    }
}