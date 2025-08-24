using UnityEngine;
using UnityEngine.UI;

public class ToggleVisibility : MonoBehaviour
{
    public GameObject targetObject; // The object you want to toggle
    private Toggle toggle;

    void Start()
    {
        // Get the Toggle component
        toggle = GetComponent<Toggle>();

        // Add a listener to handle toggle state changes
        toggle.onValueChanged.AddListener(OnToggleValueChanged);

        // Set the initial state of the target object
        if (targetObject != null)
        {
            targetObject.SetActive(toggle.isOn);
        }
    }

    private void OnToggleValueChanged(bool isOn)
    {
        if (targetObject != null)
        {
            targetObject.SetActive(isOn);
        }
    }

    void OnDestroy()
    {
        // Remove the listener to avoid memory leaks
        if (toggle != null)
        {
            toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
        }
    }
}
