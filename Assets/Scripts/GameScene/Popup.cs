using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Popup : MonoBehaviour,
    IPointerDownHandler,
    IDragHandler,
    IBeginDragHandler
{
    [Header("UI")]
    public Image imageAds;
    public List<Sprite> adsSprites = new List<Sprite>();

    public Button buttonX;
    public TMP_Text txtCountdown;
    public GameObject objX;

    [Header("Drag")]
    public bool canDrag = true;

    private RectTransform rectTransform;
    private Canvas canvas;

    private Coroutine countdownRoutine;

    private Action onClickX;

    private bool isClosing;

    private bool canClose;
    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();

        canvas = GetComponentInParent<Canvas>();
    }

    /// <summary>
    /// Init popup
    /// </summary>
    public void Init(int countdown, Action onClick)
    {
        onClickX = onClick;
        canClose = false;

        // Random ads image
        if (imageAds != null && adsSprites.Count > 0)
        {
            imageAds.sprite =
                adsSprites[UnityEngine.Random.Range(0, adsSprites.Count)];
        }

        // Reset UI
        if (txtCountdown != null)
        {
            txtCountdown.gameObject.SetActive(true);
        }

        if (objX != null)
        {
            objX.SetActive(false);
        }

        // Button event
        if (buttonX != null)
        {
            //buttonX.interactable = false;

            buttonX.onClick.RemoveAllListeners();
            buttonX.onClick.AddListener(() =>
            {
                if (canClose)
                    OnClickClose();
            });
        }

        // Open animation
        StartCoroutine(CoOpen(countdown));
    }

    IEnumerator CoOpen(int countdown)
    {
        yield return StartCoroutine(Open());

        // Restart countdown
        if (countdownRoutine != null)
        {
            StopCoroutine(countdownRoutine);
        }

        countdownRoutine = StartCoroutine(CoCountdown(countdown));
    }

    // =========================
    // OPEN
    // =========================

    public IEnumerator Open()
    {
        float duration = 0.2f;

        float time = 0f;
        AudioController.Instance.PlaySound(ClipSound.show);
        Vector3 startScale = Vector3.one * 0.2f;
        Vector3 overscale = Vector3.one * 1.1f;
        Vector3 endScale = Vector3.one;

        transform.localScale = startScale;

        // 0.2 -> 1.1
        while (time < duration * 0.7f)
        {
            time += Time.deltaTime;

            float t = time / (duration * 0.7f);

            transform.localScale =
                Vector3.Lerp(startScale, overscale, t);

            yield return null;
        }

        time = 0f;

        // 1.1 -> 1
        while (time < duration * 0.3f)
        {
            time += Time.deltaTime;

            float t = time / (duration * 0.3f);

            transform.localScale =
                Vector3.Lerp(overscale, endScale, t);

            yield return null;
        }

        transform.localScale = Vector3.one;
    }

    // =========================
    // CLOSE
    // =========================

    public void Close()
    {
        if (isClosing) return;
        if (!canClose) return;

        StartCoroutine(CoClose());
    }

    IEnumerator CoClose()
    {
        isClosing = true;

        float duration = 0.2f;

        float time = 0f;

        Vector3 startScale = Vector3.one;
        Vector3 overscale = Vector3.one * 1.1f;
        Vector3 endScale = Vector3.one * 0.2f;

        // 1 -> 1.1
        while (time < duration * 0.3f)
        {
            time += Time.deltaTime;

            float t = time / (duration * 0.3f);

            transform.localScale =
                Vector3.Lerp(startScale, overscale, t);

            yield return null;
        }

        time = 0f;

        // 1.1 -> 0.2
        while (time < duration * 0.7f)
        {
            time += Time.deltaTime;

            float t = time / (duration * 0.7f);

            transform.localScale =
                Vector3.Lerp(overscale, endScale, t);

            yield return null;
        }

        Destroy(gameObject);
    }

    IEnumerator CoCountdown(int countdown)
    {
        int current = countdown;

        while (current > 0)
        {
            if (txtCountdown != null)
            {
                txtCountdown.text = current.ToString();
            }

            yield return new WaitForSeconds(1f);

            current--;
        }

        // Show 0
        if (txtCountdown != null)
        {
            txtCountdown.text = "0";
        }

        //  yield return new WaitForSeconds(1f);

        // Hide countdown
        if (txtCountdown != null)
        {
            txtCountdown.gameObject.SetActive(false);
        }
        canClose = true;
        if (buttonX != null)
        {
            //buttonX.interactable = true;
        }
        // Show X
        if (objX != null)
        {
            objX.SetActive(true);
        }
    }

    private void OnClickClose()
    {
        onClickX?.Invoke();
    }

    // =========================
    // UI DRAG
    // =========================

    public void OnPointerDown(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!canDrag) return;

        rectTransform.anchoredPosition +=
            eventData.delta / canvas.scaleFactor;
    }
}