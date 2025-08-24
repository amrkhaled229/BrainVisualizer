// Assets/Scripts/BackendClient.cs
using System.Collections;
using System.IO;
using System.IO.Compression;
using UnityEngine;
using UnityEngine.Networking;

public class BackendClient : MonoBehaviour
{
    [SerializeField] string serverIP = "http://192.168.1.10:8000";
    [SerializeField] string jobId = "";           // filled after /predict step
    string LocalSlicesDir => Path.Combine(Application.persistentDataPath, jobId);

    public IEnumerator FetchSlices()
    {
        var url = $"{serverIP}/download/{jobId}";
        using (var uwr = UnityWebRequest.Get(url))
        {
            uwr.downloadHandler = new DownloadHandlerBuffer();
            yield return uwr.SendWebRequest();
            if (uwr.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError(uwr.error); yield break;
            }
            var zipPath = Path.Combine(LocalSlicesDir, "slices.zip");
            Directory.CreateDirectory(LocalSlicesDir);
            File.WriteAllBytes(zipPath, uwr.downloadHandler.data);
            ZipFile.ExtractToDirectory(zipPath, LocalSlicesDir, true);
            GetComponent<SliceStackController>().BuildStack(LocalSlicesDir);
        }
    }
    public void StartDownload()
    {
        StartCoroutine(FetchSlices());
    }
    //amr
}
