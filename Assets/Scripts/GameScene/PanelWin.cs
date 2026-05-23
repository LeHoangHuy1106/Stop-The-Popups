using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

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
        panel.SetActive(false);

        if (buttonClose != null)
        {
            buttonClose.onClick.RemoveAllListeners();
            buttonClose.onClick.AddListener(OnClickClose);
        }

        // Delay 1s rồi show
        StartCoroutine(CoAutoShow());
    }

    IEnumerator CoAutoShow()
    {
        yield return new WaitForSeconds(1f);

        Show(
            GameData.Instance.Level,
            GameData.Instance.HighScore
        );
    }

    // =========================
    // SHOW
    // =========================

    public void Show(int level, int highScore)
    {
        panel.SetActive(true);

        // Level
        txtScore.text =
            $"LEVEL {level}";

        // High score
        txtHighScore.text =
            "" + highScore.ToString("N0");

        // Reset scale
        panel.transform.localScale =
            Vector3.one * 0.3f;

        StartCoroutine(CoPopupAnim());
    }

    IEnumerator CoPopupAnim()
    {
        // 0.3 -> 1.1
        float time = 0f;

        while (time < 0.15f)
        {
            time += Time.deltaTime;

            float t = time / 0.15f;

            panel.transform.localScale =
                Vector3.Lerp(
                    Vector3.one * 0.3f,
                    Vector3.one * 1.1f,
                    t
                );

            yield return null;
        }

        // 1.1 -> 1
        time = 0f;

        while (time < 0.1f)
        {
            time += Time.deltaTime;

            float t = time / 0.1f;

            panel.transform.localScale =
                Vector3.Lerp(
                    Vector3.one * 1.1f,
                    Vector3.one,
                    t
                );

            yield return null;
        }

        panel.transform.localScale =
            Vector3.one;
    }

    // =========================
    // CLOSE
    // =========================

    void OnClickClose()
    {
        SceneManager.LoadScene(homeSceneName);
    }
}