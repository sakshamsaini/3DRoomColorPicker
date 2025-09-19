using UnityEngine;
using UnityEngine.UI;
using System;

public class WallColorPicker : MonoBehaviour
{
    public GameObject panel;
    public Slider redSlider;
    public Slider greenSlider;
    public Slider blueSlider;
    public Button applyButton;
    public Image colorPreview;

    private Material targetMaterial;
    private Color selectedColor;

    public event Action OnApply; // Event to notify WallSelector

    private void Start()
    {
        redSlider.onValueChanged.AddListener(delegate { UpdateSelectedColor(); });
        greenSlider.onValueChanged.AddListener(delegate { UpdateSelectedColor(); });
        blueSlider.onValueChanged.AddListener(delegate { UpdateSelectedColor(); });

        applyButton.onClick.AddListener(ApplyColor);

        panel.SetActive(false);
        UpdateSelectedColor();
    }

    private void UpdateSelectedColor()
    {
        selectedColor = new Color(redSlider.value, greenSlider.value, blueSlider.value);
        if (colorPreview != null)
            colorPreview.color = selectedColor;
    }

    public void ShowForMaterial(Material mat)
    {
        targetMaterial = mat;
        panel.SetActive(true);
        UpdateSelectedColor();
    }

    public void ToggleVisibility()
    {
        panel.SetActive(!panel.activeSelf);
    }

    private void ApplyColor()
    {
        if (targetMaterial != null)
            targetMaterial.color = selectedColor;

        // Hide panel
        panel.SetActive(false);

        // Notify WallSelector to clear highlight
        OnApply?.Invoke();
        targetMaterial = null;
    }
}
