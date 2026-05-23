using System;
using UnityEngine;
using UnityEngine.UI;

public class Dot : MonoBehaviour
{
    public enum DotType
    {
        False,
        True
    }

    [Header("References")]
    [SerializeField] private Button button;
    [SerializeField] private Image image;

    [Header("Sprites")]
    [SerializeField] private Sprite spriteTrue;
    [SerializeField] private Sprite spriteFalse;
    [SerializeField] private Sprite spriteDefault;

    [Header("Objects")]
    [SerializeField] private GameObject objX;

    private DotType currentType;
    private Action onClick;

    public void Init(DotType type, Action eventClick)
    {
        currentType = type;
        onClick = eventClick;

        // Default state
        image.sprite = spriteDefault;

        objX.SetActive(false);

        button.interactable = true;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        if (currentType == DotType.True)
        {
            image.sprite = spriteTrue;
            button.interactable = false;
        }
        else
        {
            objX.SetActive(true);
            button.interactable = false;
        }

        onClick?.Invoke();
    }

    public bool IsTrue()
    {
        return currentType == DotType.True;
    }

    public void SetInteractable(bool value)
    {
        button.interactable = value;
    }

    public void ShowType()
    {
        image.sprite =
            currentType == DotType.True
            ? spriteTrue
            : spriteFalse;
    }

    public void Hide()
    {
        image.sprite = spriteDefault;
    }
}