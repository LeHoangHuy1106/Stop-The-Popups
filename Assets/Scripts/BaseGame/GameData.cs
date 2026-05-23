using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    private const string HIGH_SCORE_KEY =
        "HIGH_SCORE";

    private const string LEVEL_KEY =
        "LEVEL";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // =========================
    // HIGH SCORE
    // =========================

    public int HighScore
    {
        get
        {
            return PlayerPrefs.GetInt(
                HIGH_SCORE_KEY,
                0
            );
        }

        private set
        {
            PlayerPrefs.SetInt(
                HIGH_SCORE_KEY,
                value
            );

            PlayerPrefs.Save();
        }
    }

    // =========================
    // LEVEL
    // =========================

    public int Level
    {
        get
        {
            return PlayerPrefs.GetInt(
                LEVEL_KEY,
                0
            );
        }

        set
        {
            PlayerPrefs.SetInt(
                LEVEL_KEY,
                value
            );

            PlayerPrefs.Save();
        }
    }

    // =========================
    // SAVE
    // =========================

    public void SaveHighScore(int score)
    {
        if (score > HighScore)
        {
            HighScore = score;
        }
    }

    public void NextLevel()
    {
        Level++;
    }

    public void ResetLevel()
    {
        Level = 0;
    }
}