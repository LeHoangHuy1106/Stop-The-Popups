using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GamePlay : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Dot prefabDot;
    [SerializeField] private GridLayoutGroup gridLayoutGroup;

    [Header("UI")]
    [SerializeField] private TMP_Text txtProcessing;
    [SerializeField] private TMP_Text txtLives;
    [SerializeField] private TMP_Text txtNotifi;

    [Header("Settings")]
    [SerializeField] private int maxLives = 5;

    private readonly List<Dot> dots = new();

    private int count;
    private int trueCount;
    private int lives;

    public void Init(int size, int inputTrueCount)
    {
        ClearGrid();

        count = 0;
        trueCount = inputTrueCount;
        maxLives = inputTrueCount;
        lives = maxLives;

        gridLayoutGroup.constraintCount = size;
        UpdateGridVisual(size);
        RefreshUI();

        int total = size * size;

        // Random true indexes
        List<int> randomIndexes = new();

        while (randomIndexes.Count < trueCount)
        {
            int random = Random.Range(0, total);

            if (!randomIndexes.Contains(random))
            {
                randomIndexes.Add(random);
            }
        }

        // Spawn dots
        for (int i = 0; i < total; i++)
        {
            Dot dot = Instantiate(
                prefabDot,
                gridLayoutGroup.transform
            );

            Dot.DotType type =
                randomIndexes.Contains(i)
                ? Dot.DotType.True
                : Dot.DotType.False;

            dot.Init(
                type,
                () => OnClickDot(dot)
            );

            // Disable click lúc đầu
            dot.SetInteractable(false);

            // Show đúng type
            dot.ShowType();

            dots.Add(dot);
        }

        // Start memorize phase
        StartCoroutine(
            CoStartGame(inputTrueCount)
        );
    }
    private void UpdateGridVisual(int size)
    {
        // Size <= 5 giữ nguyên
        if (size < 6)
        {
            gridLayoutGroup.cellSize =
                new Vector2(100, 100);

            gridLayoutGroup.spacing =
                new Vector2(50, 50);

            return;
        }

        // Nội suy từ size 6 -> 10
        float t =
            Mathf.InverseLerp(6, 10, size);

        float cell =
            Mathf.Lerp(100, 80, t);

        float spacing =
            Mathf.Lerp(50, 10, t);

        gridLayoutGroup.cellSize =
            new Vector2(cell, cell);

        gridLayoutGroup.spacing =
            new Vector2(spacing, spacing);
    }
    IEnumerator CoStartGame(int typeCount)
    {
        float time = typeCount;
        if (time > 15) time = 15;
        txtNotifi.gameObject.SetActive(true);

        float currentTime = time;

        while (currentTime > 0)
        {
            txtNotifi.color = Color.white;
            txtNotifi.text =
                $"You have {Mathf.CeilToInt(currentTime)} seconds to memorize";

            currentTime -= Time.deltaTime;

            yield return null;
        }


        txtNotifi.text =
    "Select the YELLOW dots to unlock";
        foreach (Dot dot in dots)
        {
            // Hide về default
            dot.Hide();

            // Enable click
            dot.SetInteractable(true);
        }
    }

    private void OnClickDot(Dot dot)
    {
        if (dot.IsTrue())
        {
            count++;
            AudioController.Instance.PlaySound(ClipSound.Normal);
            RefreshUI();

            if (count >= trueCount)
            {
                AudioController.Instance.PlaySound(ClipSound.Good);
                Win();
            }
        }
        else
        {
            lives--;
            AudioController.Instance.PlaySound(ClipSound.Jump);
            RefreshUI();

            if (lives <= 0)
            {
                AudioController.Instance.PlaySound(ClipSound.Over);
                Lose();
            }
        }
    }

    private void RefreshUI()
    {
        txtProcessing.text =
            $"{count}/{trueCount}";

        txtLives.text =
            $"Lives: {lives}";
    }

    private void Win()
    {
        StartCoroutine(CoWin());
    }

    IEnumerator CoWin()
    {
        // Disable toàn bộ dot
        foreach (Dot dot in dots)
        {
            dot.SetInteractable(false);
        }

        txtNotifi.gameObject.SetActive(true);

        txtNotifi.color = Color.green;

        txtNotifi.text =
            "Phone unlocked successfully!";

        // Level +1
        GameData.Instance.Level++;

        // Highscore += số mạng còn lại
        GameData.Instance.SaveHighScore(
            GameData.Instance.HighScore + lives
        );

        yield return new WaitForSeconds(2f);

        // Reload scene
        SceneManager.LoadScene("GameScene");
    }

    private void Lose()
    {
        StartCoroutine(CoLose());
    }

    IEnumerator CoLose()
    {
        // Disable toàn bộ dot
        foreach (Dot dot in dots)
        {
            dot.SetInteractable(false);
        }

        txtNotifi.gameObject.SetActive(true);

        txtNotifi.color = Color.red;

        txtNotifi.text =
            "Unlock failed!";

        yield return new WaitForSeconds(2f);

        // Xóa toàn bộ dot
        ClearGrid();

        // Tắt gameplay
        gameObject.SetActive(false);
    }
    private void ClearGrid()
    {
        for (int i = 0; i < gridLayoutGroup.transform.childCount; i++)
        {
            Destroy(
                gridLayoutGroup.transform
                    .GetChild(i)
                    .gameObject
            );
        }

        dots.Clear();
    }
}