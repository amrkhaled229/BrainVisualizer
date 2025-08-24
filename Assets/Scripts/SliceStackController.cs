// Assets/Scripts/SliceStackController.cs
using System.IO;
using UnityEngine;
using UnityEngine.UI;

public class SliceStackController : MonoBehaviour
{
    [SerializeField] Slider slider;          // assign in Inspector
    [SerializeField] float sliceGap = 0.001f;
    Texture2D[] textures;
    GameObject[] quads;

    public void BuildStack(string dir)
    {
        var files = Directory.GetFiles(dir, "slice_*.png");
        System.Array.Sort(files);                            // z-order
        textures = new Texture2D[files.Length];
        quads = new GameObject[files.Length];

        for (int i = 0; i < files.Length; i++)
        {
            byte[] bytes = File.ReadAllBytes(files[i]);
            textures[i] = new Texture2D(2, 2); textures[i].LoadImage(bytes);

            quads[i] = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quads[i].transform.SetParent(transform, false);
            quads[i].transform.localPosition = new Vector3(0, 0, -i * sliceGap);
            quads[i].GetComponent<MeshRenderer>().material.mainTexture = textures[i];
        }
        slider.minValue = 0; slider.maxValue = quads.Length; slider.onValueChanged.AddListener(UpdateVisibility);
        UpdateVisibility(quads.Length);                      // show all at start
    }

    public void UpdateVisibility(float topVisible)
    {
        int hideFrom = Mathf.FloorToInt(topVisible);
        for (int i = 0; i < quads.Length; i++)
            quads[i].SetActive(i >= hideFrom);               // hide top N slices
    }
}
