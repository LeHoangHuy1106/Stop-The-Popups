using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PanelWin : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text txtScore;
    public TMP_Text txtHighScore;
    public GameObject panel;
    public Button buttonClose;

    [Header("Scene")]
    public string homeSceneName = "Home";

    private void Start()
    {
        if (buttonClose != null)
        {
            buttonClose.onClick.RemoveAllListeners();
            buttonClose.onClick.AddListener(OnClickClose);
        }
    }

    // =========================
    // SHOW
    // =========================

    public void Show(int score, int highScore)
    {
        panel.SetActive(true);

        // Score
        txtScore.text =
            score.ToString("N0");

        // Best : 1,000
        txtHighScore.text =
            "Best : " + highScore.ToString("N0");
    }

    // =========================
    // CLOSE
    // =========================

    void OnClickClose()
    {
        SceneManager.LoadScene(homeSceneName);
    }
}