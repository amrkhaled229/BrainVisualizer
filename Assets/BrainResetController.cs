using UnityEngine;
using System.Collections;

public class BrainResetController : MonoBehaviour
{
    private Vector3 defaultPosition;
    private Quaternion defaultRotation;
    private Vector3 defaultScale;

    [SerializeField] private Transform brainTransform; // Assign the brain object in the Inspector

    void Start()
    {
        // Store the default values
        if (brainTransform == null)
        {
            brainTransform = transform; // Use the object this script is attached to if none is assigned
        }

        defaultPosition = brainTransform.position;
        defaultRotation = brainTransform.rotation;
        defaultScale = brainTransform.localScale;
    }

    public void ResetBrain()
    {
        // Start the smooth reset coroutine
        StartCoroutine(SmoothReset());
    }

    private IEnumerator SmoothReset()
    {
        float duration = 0.7f; // Duration of the reset animation
        Vector3 startPos = brainTransform.position;
        Quaternion startRot = brainTransform.rotation;
        Vector3 startScale = brainTransform.localScale;

        float elapsedTime = 0;

        while (elapsedTime < duration)
        {
            // Calculate normalized time (t) with ease-in and ease-out
            float t = elapsedTime / duration;
            t = Mathf.SmoothStep(0f, 1f, t); // SmoothStep provides ease-in and ease-out

            // Smoothly interpolate position, rotation, and scale
            brainTransform.position = Vector3.Lerp(startPos, defaultPosition, t);
            brainTransform.rotation = Quaternion.Lerp(startRot, defaultRotation, t);
            brainTransform.localScale = Vector3.Lerp(startScale, defaultScale, t);

            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // Ensure final values are set accurately
        brainTransform.position = defaultPosition;
        brainTransform.rotation = defaultRotation;
        brainTransform.localScale = defaultScale;

        Debug.Log("Brain has been smoothly reset with ease-in and ease-out.");
    }
}
