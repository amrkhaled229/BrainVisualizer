using UnityEngine;
using UnityEngine.UI;

public class BrainOpacityController : MonoBehaviour
{
    [SerializeField] private Slider opacitySlider;
    [SerializeField] private Renderer brainRenderer; // The Renderer for grp9039

    private void Start()
    {
        if (opacitySlider != null)
        {
            opacitySlider.onValueChanged.AddListener(SetOpacity);
        }
    }

    public void SetOpacity(float value)
    {
        if (brainRenderer != null)
        {
            // Use sharedMaterial to apply changes globally
            Material sharedMaterial = brainRenderer.sharedMaterial;

            // Ensure the material is set to transparent mode (for URP Lit Shader)
            sharedMaterial.SetFloat("_Surface", 1); // Transparent
            sharedMaterial.SetFloat("_AlphaClip", 0);

            // Get the current color, modify alpha, and reapply
            Color col = sharedMaterial.color;
            col.a = value;
            sharedMaterial.color = col;

            // Debugging
            Debug.Log($"SetOpacity: New Color {col}");
        }
    }
}
