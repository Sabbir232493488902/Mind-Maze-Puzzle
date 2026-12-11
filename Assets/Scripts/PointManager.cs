using UnityEngine;
using TMPro;

// Counts collected crystals and gives bonus time for each one.
public class PointManager : MonoBehaviour
{
    public static PointManager Instance { get; private set; }

    public TMP_Text pointsText;
    public LevelTimer levelTimer;
    public float bonusSeconds = 5f;

    public int Points { get; private set; }
    public int TotalCrystals { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        TotalCrystals = FindObjectsByType<Collectible>().Length;
        UpdateUI();
    }

    public void Collect()
    {
        Points++;

        if (levelTimer != null)
            levelTimer.AddTime(bonusSeconds);

        UpdateUI();
    }

    void UpdateUI()
    {
        if (pointsText != null)
            pointsText.text = "Crystals: " + Points + "/" + TotalCrystals;
    }
}
