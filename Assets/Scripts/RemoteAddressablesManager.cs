using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class RemoteAddressablesManager : MonoBehaviour
{
    private void Start()
    {
        // Проверяем доступность обновлений
        CheckForUpdates();
    }
    
    private async void CheckForUpdates()
    {
        try
        {
            // Получаем размер обновления
            var downloadSize = await Addressables.GetDownloadSizeAsync(0).Task;
            
            if (downloadSize > 0)
            {
                Debug.Log($"Need to download: {downloadSize} bytes");
                
                // Скачиваем обновления
                var downloadOperation = Addressables.DownloadDependenciesAsync(0);
                await downloadOperation.Task;
                
                if (downloadOperation.Status == AsyncOperationStatus.Succeeded)
                {
                    Debug.Log("Download completed successfully");
                }
            }
            else
            {
                Debug.Log("No updates required");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Download failed: {e.Message}");
        }
    }
}