using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HomeController : MonoBehaviour
{
    [Header("UI")]
    public Button buttonPlay;
    public TMP_Text txtLevel;
    public TMP_Text txtHighScore;

    [Header("References")]
    public GamePlay gamePlay;

    private void Start()
    {
        // Button
        if (buttonPlay != null)
        {
            buttonPlay.onClick.RemoveAllListeners();
            buttonPlay.onClick.AddListener(OnClickPlay);
        }

        RefreshUI();
    }

    void RefreshUI()
    {
        int level =
            GameData.Instance.Level;

        int highScore =
            GameData.Instance.HighScore;

        txtLevel.text =
            $"LEVEL {level+1}";

        txtHighScore.text =
            $"{highScore}";
    }

    void OnClickPlay()
    {
        AudioController.Instance.PlaySound(
            ClipSound.Button
        );

        int level =
            GameData.Instance.Level;

        LevelData data =
            GenerateLevel(level);

        gamePlay.gameObject.SetActive(true);

        gamePlay.Init(
            data.size,
            data.trueCount
        );
    }

    LevelData GenerateLevel(int level)
    {
        int size = 3;
        int trueCount = 3;

        const int MAX_SIZE = 10;
        const int MAX_TRUE = 50;

        // 2 level chung 1 config
        int step =
            level / 2;

        for (int i = 0; i < step; i++)
        {
            int nextTrue =
                trueCount + 1;

            int total =
                size * size;

            int maxAllowed =
                Mathf.FloorToInt(total / 2f);

            // tăng true count
            if (nextTrue <= maxAllowed)
            {
                trueCount = nextTrue;
            }
            else
            {
                // tăng size
                size++;

                if (size > MAX_SIZE)
                {
                    size = MAX_SIZE;
                }

                total =
                    size * size;

                // reset về 1/3
                trueCount =
                    Mathf.FloorToInt(total / 3f);
            }

            // max config
            if (size >= MAX_SIZE &&
                trueCount >= MAX_TRUE)
            {
                size = MAX_SIZE;
                trueCount = MAX_TRUE;
            }
        }

        return new LevelData(
            size,
            trueCount
        );
    }
}

public struct LevelData
{
    public int size;
    public int trueCount;

    public LevelData(
        int size,
        int trueCount
    )
    {
        this.size = size;
        this.trueCount = trueCount;
    }
}