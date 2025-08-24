/*using UnityEngine;
//using Meta.XR.FileBrowser;  // Ensure MetaFileBrowser is imported
//
public class FileLoader : MonoBehaviour
{
    public void OpenFilePicker()
    {
        MetaFileBrowser.OpenFileBrowser(OnFileSelected, "Select a NIfTI file", "application/gzip");
    }

    private void OnFileSelected(string filePath)
    {
        if (!string.IsNullOrEmpty(filePath))
        {
            Debug.Log(" User selected file: " + filePath);

            // Copy the file into a safe Unity path
            string destPath = System.IO.Path.Combine(Application.persistentDataPath, "scan.nii.gz");
            System.IO.File.Copy(filePath, destPath, true);

            Debug.Log(" File copied to: " + destPath);
        }
        else
        {
            Debug.LogWarning(" No file selected.");
        }
    }
}
*/