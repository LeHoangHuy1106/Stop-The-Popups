using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Loading : MonoBehaviour
{
    public Scrollbar loadingBar; // Gán Scrollbar UI ở đây

    private float totalTime = 3f;
    private float timer = 0f;

    void Start()
    {
        if (loadingBar != null)
            loadingBar.size = 0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = CalculateProgress(timer);

        if (loadingBar != null)
            loadingBar.size = progress;

        if (progress >= 1f)
        {
            SceneManager.LoadScene("Home");
        }
    }

    float CalculateProgress(float t)
    {
        if (t >= totalTime)
            return 1f;

        if (t <= 2f)
        {
            return Mathf.Lerp(0f, 0.8f, t / 2f);
        }
        else
        {
            return Mathf.Lerp(0.8f, 1f, (t - 2f) / 1f);
        }
    }
}
