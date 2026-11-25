
using UnityEngine;
using UnityEngine.UI;

public class CustomToggleVisual : MonoBehaviour
{
    public Toggle toggle;
    public Image targetImage;

    public Sprite uncheckedSprite;
    public Sprite checkedSprite;

    private void Start()
    {
        toggle.onValueChanged.AddListener(UpdateVisual);

        UpdateVisual(toggle.isOn);
    }

    private void UpdateVisual(bool isOn)
    {
        targetImage.sprite = isOn
            ? checkedSprite
            : uncheckedSprite;
    }
}