using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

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

    public async Task Initialize()
    {
        if (IsInitialized) return;

        ShowProgress(true);
        
        try
        {
            CDNAvailable = await CheckCDNAvailability();
            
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
            Debug.LogError($"Initialization error: {e}");
            ShowError(true);
        }
        finally
        {
            HideProgress();
        }

        IsInitialized = true;
        Debug.Log("Addressables initialized");
    }

    private async Task<bool> CheckCDNAvailability()
    {
        string testUrl = $"{cdnBaseUrl}/WebGL/catalog.json";
        var webRequest = UnityEngine.Networking.UnityWebRequest.Get(testUrl);
        var operation = webRequest.SendWebRequest();

        while (!operation.isDone)
            await Task.Yield();

        bool success = webRequest.result == UnityEngine.Networking.UnityWebRequest.Result.Success;
        webRequest.Dispose();
        
        return success;
    }

    private async Task InitializeWithCDN()
    {
        string remoteCatalogPath = $"{cdnBaseUrl}/WebGL/catalog.json";
        var operation = Addressables.LoadContentCatalogAsync(remoteCatalogPath, true);
        
        InitializeProgressBar();
        
        while (!operation.IsDone)
        {
            UpdateProgress(operation.PercentComplete);
            await Task.Yield();
        }
        
        if (operation.Status == AsyncOperationStatus.Succeeded)
        {
            Debug.Log("Addressables loaded successfully from CDN");
            ShowSuccessLoader(true);
            this.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError($"Failed to load Addressables: {operation.OperationException}");
            ShowError(true);
        }
        
        operation.Release();
    }
    
    private async Task InitializeLocal()
    {
        Debug.Log("CDN not available, using local Addressables");
        UpdateProgress(1f);
        await Task.Yield();
        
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
}