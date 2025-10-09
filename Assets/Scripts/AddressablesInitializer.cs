using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Networking;

public class AddressablesInitializer : MonoBehaviour
{
    [Header("Success Object")]
    public GameObject LoaderObject;
    
    [Header("UI Progress Bar")]
    public Slider progressBar;
    
    [Header("Error UI")]
    public GameObject ErrorObject;
    
    [Header("CDN Settings")]
    public string cdnBaseUrl = "https://xot1990.github.io/addressables-cdn-demo/production";
    
    public static bool IsInitialized { get; private set; }
    public static bool CDNAvailable { get; private set; }

    private async void Start()
    {
        await Initialize();
    }

    public async UniTask Initialize()
    {
        if (IsInitialized)
        {
            Debug.Log("Addressables already initialized, skipping.");
            return;
        }

        ShowProgress(true);
        
        try
        {
            float startTime = Time.realtimeSinceStartup;
            CDNAvailable = await CheckCDNAvailability();
            float cdnCheckTime = Time.realtimeSinceStartup - startTime;
            Debug.Log($"CDN availability check: Available={CDNAvailable}, Time={cdnCheckTime:F3}s");
            
            if (CDNAvailable)
            {
                await InitializeWithCDN();
            }
            else
            {
                await InitializeLocal();
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Addressables initialization failed: {e.Message}");
            ShowError(true);
        }
        finally
        {
            HideProgress();
            LogLoadedAssets();
            IsInitialized = true;
            Debug.Log("Addressables initialization completed");
        }
    }

    private async UniTask<bool> CheckCDNAvailability()
    {
        string testUrl = $"{cdnBaseUrl}/WebGL/catalog_1.0.json";
        var webRequest = UnityWebRequest.Get(testUrl);
        float startTime = Time.realtimeSinceStartup;
        var operation = webRequest.SendWebRequest();

        while (!operation.isDone)
            await UniTask.Yield();

        float loadTime = Time.realtimeSinceStartup - startTime;
        bool success = webRequest.result == UnityWebRequest.Result.Success;
        if (success)
        {
            Debug.Log($"CDN catalog loaded: URL={testUrl}, Size={webRequest.downloadedBytes} bytes, Time={loadTime:F3}s");
        }
        else
        {
            Debug.LogWarning($"CDN catalog check failed: URL={testUrl}, Time={loadTime:F3}s");
        }
        webRequest.Dispose();
        
        return success;
    }

    private async UniTask InitializeWithCDN()
    {
        string remoteCatalogPath = $"{cdnBaseUrl}/WebGL/catalog_1.0.json";
        float startTime = Time.realtimeSinceStartup;
        var operation = Addressables.LoadContentCatalogAsync(remoteCatalogPath, true);
        
        InitializeProgressBar();
        
        while (!operation.IsDone)
        {
            UpdateProgress(operation.PercentComplete);
            await UniTask.Yield();
        }
        
        float loadTime = Time.realtimeSinceStartup - startTime;
        if (operation.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log($"CDN catalog initialized: Path={remoteCatalogPath}, Load Time={loadTime:F3}s");
            ShowSuccessLoader(true);
            this.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError($"Failed to initialize CDN catalog: Path={remoteCatalogPath}, Error={operation.OperationException}, Time={loadTime:F3}s");
            ShowError(true);
        }
        
        operation.Release();
    }
    
    private async UniTask InitializeLocal()
    {
        float startTime = Time.realtimeSinceStartup;
        UpdateProgress(1f);
        await UniTask.Yield();
        float loadTime = Time.realtimeSinceStartup - startTime;
        Debug.Log($"Local Addressables initialized: Load Time={loadTime:F3}s");
        
        ShowSuccessLoader(true);
        this.gameObject.SetActive(false);
    }
    
    private void ShowProgress(bool show)
    {
        if (progressBar != null)
        {
            progressBar.gameObject.SetActive(show);
            if (show)
                InitializeProgressBar();
        }
    }
    
    private void HideProgress()
    {
        ShowProgress(false);
    }
    
    private void ShowSuccessLoader(bool show)
    {
        if (LoaderObject != null)
            LoaderObject.SetActive(show);
    }
    
    private void ShowError(bool show)
    {
        if (ErrorObject != null)
            ErrorObject.SetActive(show);
    }
    
    private void InitializeProgressBar()
    {
        if (progressBar != null)
        {
            progressBar.value = 0f;
            progressBar.maxValue = 1f;
        }
    }
    
    private void UpdateProgress(float progress)
    {
        if (progressBar != null)
        {
            progressBar.value = progress;
        }
    }

    private void LogLoadedAssets()
    {
        foreach (var locator in Addressables.ResourceLocators)
        {
            foreach (var key in locator.Keys)
            {
                Debug.Log($"Loaded Asset Key: {key}");
            }
        }
    }
}