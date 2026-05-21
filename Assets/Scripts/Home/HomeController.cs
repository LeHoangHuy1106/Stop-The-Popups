using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class HomeController : MonoBehaviour
{
    [Header("UI")]
    public Button buttonPlay;
    public TMP_Text txtHighScore;

    [Header("Scene")]
    public string gameSceneName = "GameScene";

    private void Start()
    {
        // Button
        if (buttonPlay != null)
        {
            buttonPlay.onClick.RemoveAllListeners();
            buttonPlay.onClick.AddListener(OnClickPlay);
        }

        // High score
        RefreshHighScore();
    }

    void RefreshHighScore()
    {
        int highScore =
            GameData.Instance.HighScore;

        // 0001, 0010, 0100...
        txtHighScore.text =
            highScore.ToString("0000");
    }

    void OnClickPlay()
    {
        AudioController.Instance.PlaySound(ClipSound.Button);
        SceneManager.LoadScene(gameSceneName);
    }
}