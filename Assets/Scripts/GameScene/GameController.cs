using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    [Header("Popup")]
    public Popup popupPrefab;

    [Header("Spawn")]
    public RectTransform popupParent;

    [Header("View")]
    public GameView gameView;

    [Header("Gameplay")]
    public int count;

    [Header("Timer")]
    public float countdown = 30f;
    public float maxCountdown = 30f;

    [Header("Popup Active")]
    public int activePopupCount;

    private RectTransform parentRect;

    private bool isGameOver;

    public Button buttonClose;
    [Header("Panel")]
    public PanelWin panelWin;
    private void Start()
    {
        parentRect = popupParent;

        RefreshView();
        if (buttonClose != null)
        {
            buttonClose.onClick.RemoveAllListeners();
            buttonClose.onClick.AddListener(OnClickClose);
        }
        StartCoroutine(CoSpawnPopup());
        StartCoroutine(CoCountdown());
    }
    void OnClickClose()
    {
        // Stop all coroutines in scene
        MonoBehaviour[] monoBehaviours =
            FindObjectsOfType<MonoBehaviour>();

        for (int i = 0; i < monoBehaviours.Length; i++)
        {
            StopAllCoroutines();
        }

        SceneManager.LoadScene("Home");
    }
    // =========================
    // GAME TIMER
    // =========================

    IEnumerator CoCountdown()
    {
        while (!isGameOver)
        {
            countdown -= Time.deltaTime;

            if (countdown <= 0)
            {
                countdown = 0;

                RefreshView();

                GameOver();

                yield break;
            }

            RefreshView();

            yield return null;
        }
    }

    // REPLACE GameOver()


    void GameOver()
    {
        if (isGameOver)
            return;

        isGameOver = true;

        // Save highscore
        GameData.Instance.SaveHighScore(count);
        ShowPanelWin();
        StartCoroutine(CoCloseAllPopup());
    }

    // REPLACE CoCloseAllPopup()

    IEnumerator CoCloseAllPopup()
    {
        Popup[] popups =
            popupParent.GetComponentsInChildren<Popup>();

        int totalPopup = popups.Length;

        // No popup
        if (totalPopup <= 0)
        {
            ShowPanelWin();

            yield break;
        }

        // Total close duration = 4 seconds
        float delayPerPopup =
            4f / totalPopup;

        for (int i = 0; i < totalPopup; i++)
        {
            if (popups[i] != null)
            {
                popups[i].Close();
            }

            yield return new WaitForSeconds(delayPerPopup);
        }

        // Wait popup animation finish
        yield return new WaitForSeconds(0.3f);

       
    }
    // ADD

    void ShowPanelWin()
    {
        if (panelWin == null)
            return;

        panelWin.Show(
            count,
            GameData.Instance.HighScore
        );
    }
    IEnumerator CoSpawnPopup()
    {
        yield return new WaitForSeconds(2f);
        while (!isGameOver)
        {
            SpawnPopup();

            yield return new WaitForSeconds(GetSpawnInterval());
        }
    }

    void SpawnPopup()
    {
        Popup popup =
            Instantiate(popupPrefab, popupParent);

        activePopupCount++;

        RefreshView();

        RectTransform popupRect =
            popup.GetComponent<RectTransform>();

        // Random UI position
        popupRect.anchoredPosition =
            GetRandomAnchoredPosition(popupRect);

        // Random countdown
        int randomCountdown =
            GetRandomCountdown();

        popup.Init(randomCountdown, () =>
        {
            if (isGameOver) return;
            // Score
            count++;
            int rewardStep =
                3 + Mathf.FloorToInt(count / 10f);

            // Example:
            // rewardStep = 3
            // => every 3 popup get reward

            if (count % rewardStep == 0)
            {
                countdown += 5f;

                // Clamp max time
                countdown =
                    Mathf.Clamp(countdown, 0, maxCountdown);
            }

            // Active popup --
            if (activePopupCount> 0 )
            activePopupCount--;

            RefreshView();
            AudioController.Instance.PlaySound(ClipSound.Button);
            popup.Close();
        });
    }

    // =========================
    // VIEW
    // =========================

    void RefreshView()
    {
        if (gameView == null)
            return;

        gameView.Countdown(countdown);
        gameView.PopupActive(activePopupCount);
        gameView.Count(count);
    }

    // =========================
    // SPAWN SPEED
    // =========================

    float GetSpawnInterval()
    {
        // Every 5 points reduce 0.1s
        float interval =
            1.5f - Mathf.Floor(count / 5f) * 0.1f;

        // Clamp
        interval = Mathf.Clamp(interval, 0.2f, 2f);

        return interval;
    }

    // =========================
    // COUNTDOWN LOGIC
    // =========================

    int GetRandomCountdown()
    {
        // count <= 5 => always 0
        if (count <= 5)
            return 0;

        // Every 5 score increase max
        int max =
            3 + Mathf.FloorToInt(count / 5f);

        max = Mathf.Clamp(max, 3, 10);

        // If max <= 3
        if (max <= 3)
        {
            return Random.Range(0, 4);
        }

        // 50% chance:
        // range 0-3
        // OR
        // range 4-max

        bool lowRange =
            Random.value <= 0.8f;

        if (lowRange)
        {
            return Random.Range(0, 4);
        }
        else
        {
            return Random.Range(4, max + 1);
        }
    }

    // =========================
    // RANDOM POSITION
    // =========================

    Vector2 GetRandomAnchoredPosition(RectTransform popupRect)
    {
        float parentWidth = parentRect.rect.width;
        float parentHeight = parentRect.rect.height;

        float popupWidth = popupRect.rect.width;
        float popupHeight = popupRect.rect.height;

        float minX =
            -parentWidth * 0.5f + popupWidth * 0.5f;

        float maxX =
            parentWidth * 0.5f - popupWidth * 0.5f;

        float minY =
            -parentHeight * 0.5f + popupHeight * 0.5f;

        float maxY =
            parentHeight * 0.5f - popupHeight * 0.5f;

        float randomX =
            Random.Range(minX, maxX);

        float randomY =
            Random.Range(minY, maxY);

        return new Vector2(randomX, randomY);
    }
}