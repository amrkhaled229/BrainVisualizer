using UnityEngine;
using UnityEngine.UI;

public class ChangeObjectColor : MonoBehaviour
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private ToggleGroup toggleGroup;

    private Toggle[] toggles;
    private Material objectSharedMaterial;

    private void Start()
    {
        objectSharedMaterial = objectPrefab.GetComponent<MeshRenderer>().sharedMaterial;
        toggles = toggleGroup.GetComponentsInChildren<Toggle>();

        foreach (var toggle in toggles)
        {
            toggle.onValueChanged.AddListener(delegate { OnToggleValueChanged(toggle); });
        }
    }

    private void OnToggleValueChanged(Toggle changedToggle)
    {
        if (changedToggle.isOn && objectSharedMaterial != null)
        {
            // Retain the current alpha while changing color
            Color currentColor = objectSharedMaterial.color;
            Color newColor = changedToggle.colors.normalColor;
            newColor.a = currentColor.a; // Preserve alpha

            objectSharedMaterial.color = newColor;

            // Debugging
            Debug.Log($"ChangeObjectColor: New Color {newColor}");
        }
    }
}
