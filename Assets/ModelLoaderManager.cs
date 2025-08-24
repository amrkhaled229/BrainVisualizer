// Assets/Scripts/ModelLoaderManager.cs
using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using TMPro;
using Dummiesman;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;

public class ModelLoaderManager : MonoBehaviour
{
    [Header("UI")]
    public Button show3DButton;
    public TextMeshProUGUI statusText;

    [Header("Server")]
    public string modelUrl = "http://192.168.100.9:5000/models/brain.obj";

    [Header("Spawn")]
    public Transform spawnPoint;
    public float uniformScale = 0.1f;

    [Header("Materials")]
    public Material fallbackMaterial;

    private GameObject currentModel;
    private Coroutine runningJob;

    private void Start()
    {
        show3DButton.onClick.AddListener(LoadOrReload);
        UpdateStatus("Ready");
    }

    private void LoadOrReload()
    {
        if (runningJob != null) return;
        if (currentModel != null) Destroy(currentModel);
        runningJob = StartCoroutine(DownloadAndSpawn());
    }

    private IEnumerator DownloadAndSpawn()
    {
        UpdateStatus("Downloading OBJ…");
        using UnityWebRequest req = UnityWebRequest.Get(modelUrl);
        req.timeout = 30;
        yield return req.SendWebRequest();

        if (req.result != UnityWebRequest.Result.Success)
        {
            UpdateStatus("Download failed: " + req.error);
            runningJob = null;
            yield break;
        }

        byte[] bytes = req.downloadHandler.data;
        UpdateStatus("Parsing OBJ…");

        try
        {
            using var mem = new MemoryStream(bytes);
            var loader = new OBJLoader();
            currentModel = loader.Load(mem);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            UpdateStatus($"Parse error:\n{ex.Message}");
            runningJob = null;
            yield break;
        }

        if (!currentModel)
        {
            UpdateStatus("Parse returned null");
            runningJob = null;
            yield break;
        }

        // fallback URP material if Standard shader is stripped
        if (fallbackMaterial)
            foreach (var r in currentModel.GetComponentsInChildren<Renderer>())
                r.sharedMaterial = fallbackMaterial;

        // position & scale
        currentModel.transform.SetParent(spawnPoint, false);
        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;
        currentModel.transform.localScale = Vector3.one * uniformScale;

        // Rigidbody 
        var rb = currentModel.AddComponent<Rigidbody>();
        rb.mass = 1f;
        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Collider
        var mc = currentModel.AddComponent<MeshCollider>();
        mc.convex = true;

        // Hand-tracking grab
        currentModel.AddComponent<HandGrabInteractable>();

        // controller grab
        currentModel.AddComponent<OVRGrabbable>();

        UpdateStatus("Model ready!");
        runningJob = null;
    }

    private void UpdateStatus(string msg)
    {
        if (statusText) statusText.text = msg;
        Debug.Log("[ModelLoader] " + msg);
    }
}