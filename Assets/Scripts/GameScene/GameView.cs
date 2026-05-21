using System.Collections;
using TMPro;
using UnityEngine;

public class GameView : MonoBehaviour
{
    [Header("UI")]
    public TMP_Text txtCountdown;
    public TMP_Text txtPopupActive;
    public TMP_Text txtCount;
    public TMP_Text txtCountAddTime;

    [Header("Countdown FX")]
    public float punchScale = 1.15f;
    public float animDuration = 0.12f;

    [Header("Add Time FX")]
    public float addTimeScale = 1.3f;
    public float addTimeDuration = 0.18f;

    private Coroutine countdownAnimRoutine;
    private Coroutine addTimeAnimRoutine;

    private int lastCountdownValue = -1;
    private int lastScore = -1;
    // =========================
    // COUNTDOWN
    // =========================

    public void Countdown(float second)
    {
        int value =
            Mathf.CeilToInt(second);

        value = Mathf.Clamp(value, 0, 99);

        // 01, 02, 10...
        txtCountdown.text =
            value.ToString("00");

        // Only animate when value changed
        if (value != lastCountdownValue)
        {
            lastCountdownValue = value;

            if (countdownAnimRoutine != null)
            {
                StopCoroutine(countdownAnimRoutine);
            }

            countdownAnimRoutine =
                StartCoroutine(CoCountdownAnim());
        }
    }

    IEnumerator CoCountdownAnim()
    {
        Vector3 startScale = Vector3.one;
        Vector3 targetScale = Vector3.one * punchScale;

        float time = 0f;

        // Scale up
        while (time < animDuration)
        {
            time += Time.deltaTime;

            float t = time / animDuration;

            txtCountdown.transform.localScale =
                Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        time = 0f;

        // Scale down
        while (time < animDuration)
        {
            time += Time.deltaTime;

            float t = time / animDuration;

            txtCountdown.transform.localScale =
                Vector3.Lerp(targetScale, startScale, t);

            yield return null;
        }

        txtCountdown.transform.localScale =
            Vector3.one;
    }

    // =========================
    // ACTIVE POPUP
    // =========================

    public void PopupActive(int value)
    {
        value = Mathf.Clamp(value, 0, 999);

        // 001, 010, 999
        txtPopupActive.text =
            value.ToString("000");
    }



    public void Count(int value)
    {
        // Prevent update every frame
        if (lastScore == value)
            return;

        lastScore = value;

        // Score
        txtCount.text =
            value.ToString();

        // Start = 3
        // Every 10 score => +1
        int rewardStep =
            3 + Mathf.FloorToInt(value / 10f);

        int current =
            value % rewardStep;

        // Update text
        SetAddTimeText(current, rewardStep);

        // Reward reached
        if (current == 0 && value > 0)
        {
            if (addTimeAnimRoutine != null)
            {
                StopCoroutine(addTimeAnimRoutine);
            }

            addTimeAnimRoutine =
                StartCoroutine(CoAddTimeAnim(rewardStep));
        }
    }

    // =========================
    // ADD TIME FX
    // =========================

    // REPLACE CoAddTimeAnim()

    IEnumerator CoAddTimeAnim(int rewardStep)
    {
        Vector3 startScale = Vector3.one;
        Vector3 targetScale = Vector3.one * addTimeScale;

        float time = 0f;

        // Zoom in
        while (time < addTimeDuration)
        {
            time += Time.deltaTime;

            float t = time / addTimeDuration;

            txtCountAddTime.transform.localScale =
                Vector3.Lerp(startScale, targetScale, t);

            yield return null;
        }

        time = 0f;

        // Zoom out
        while (time < addTimeDuration)
        {
            time += Time.deltaTime;

            float t = time / addTimeDuration;

            txtCountAddTime.transform.localScale =
                Vector3.Lerp(targetScale, startScale, t);

            yield return null;
        }

        txtCountAddTime.transform.localScale =
            Vector3.one;

        // Back to 0/x
        SetAddTimeText(0, rewardStep);

    }
    void SetAddTimeText(int current, int max)
    {
        txtCountAddTime.text =
            current.ToString() + "/" + max.ToString();
    }
}