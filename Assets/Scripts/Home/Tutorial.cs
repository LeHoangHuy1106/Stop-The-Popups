using UnityEngine;
using UnityEngine.UI;

public class Tutorial : MonoBehaviour
{
    [Header("UI")]
    public GameObject panel;
    public Button buttonOpen;
    public Button buttonClose;

    private void Start()
    {
        // Open
        if (buttonOpen != null)
        {
            buttonOpen.onClick.RemoveAllListeners();
            buttonOpen.onClick.AddListener(Open);
        }

        // Close
        if (buttonClose != null)
        {
            buttonClose.onClick.RemoveAllListeners();
            buttonClose.onClick.AddListener(Close);
        }

        // Default hide
        Close();
    }

    // =========================
    // OPEN
    // =========================

    public void Open()
    {
        if (panel != null)
        {
            AudioController.Instance.PlaySound(ClipSound.Button);
            panel.SetActive(true);
        }
    }

    // =========================
    // CLOSE
    // =========================

    public void Close()
    {
        if (panel != null)
        {
            AudioController.Instance.PlaySound(ClipSound.Button);
            panel.SetActive(false);
        }
    }
}