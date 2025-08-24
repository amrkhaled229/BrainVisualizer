using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;

public class ImageSliderManager : MonoBehaviour
{
    public RawImage displayImage;
    public Slider slider;
    public Button switchButton;
    public TextMeshProUGUI statusText;
    public string serverBaseUrl = "http://192.168.100.9:5000";

    private List<string> imageFiles = new List<string>();
    private bool showFlair = true;
    private int currentIndex = 0;

    void Start()
    {
        slider.onValueChanged.AddListener(OnSliderChanged);
        if (switchButton != null)
            switchButton.onClick.AddListener(ToggleFolder);
        StartCoroutine(FetchImageList());
    }

    private void ToggleFolder()
    {
        showFlair = !showFlair;
        StartCoroutine(FetchImageList());
    }

    IEnumerator FetchImageList()
    {
        imageFiles.Clear();
        string folder = showFlair ? "flair" : "predicted";
        string listUrl = $"{serverBaseUrl.TrimEnd('/')}/images/{folder}";
        using (var req = UnityWebRequest.Get(listUrl))
        {
            yield return req.SendWebRequest();
            if (req.result != UnityWebRequest.Result.Success)
                yield break;
            string wrapped = "{\"items\":" + req.downloadHandler.text + "}";
            var wrapper = JsonUtility.FromJson<Wrapper>(wrapped);
            if (wrapper?.items == null)
                yield break;
            imageFiles.AddRange(wrapper.items);
            currentIndex = Mathf.Min(currentIndex, imageFiles.Count - 1);
            slider.value = imageFiles.Count > 1
                ? currentIndex / (float)(imageFiles.Count - 1)
                : 0;
            LoadImageAtIndex(currentIndex);
        }
    }

    IEnumerator DownloadAndDisplay(string filename)
    {
        string folder = showFlair ? "flair" : "predicted";
        string url = $"{serverBaseUrl.TrimEnd('/')}/images/{folder}/{filename}";
        using (var req = UnityWebRequestTexture.GetTexture(url))
        {
            yield return req.SendWebRequest();
            if (req.result == UnityWebRequest.Result.Success)
            {
                displayImage.texture = DownloadHandlerTexture.GetContent(req);
                if (statusText != null)
                    statusText.text = filename + " loaded";
            }
        }
    }

    void OnSliderChanged(float val)
    {
        if (imageFiles.Count == 0) return;
        currentIndex = Mathf.RoundToInt(val * (imageFiles.Count - 1));
        LoadImageAtIndex(currentIndex);
    }

    void LoadImageAtIndex(int idx)
    {
        StartCoroutine(DownloadAndDisplay(imageFiles[idx]));
    }

    [Serializable]
    private class Wrapper { public string[] items; }
}
