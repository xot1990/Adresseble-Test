using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;
using TMPro;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Serialization;

public class InitSceneLoader : MonoBehaviour
{
    [Header("UI")]
    public Slider progressBar;
    public TMP_Text progressText;
    public TMP_Text statusText;
    
    [Header("Scenes")]
    public string sceneKey;
    
    [Header("Essential Sprites")]
    public List<string> spritesToCache = new List<string>
    {
        "UI/fon",
        "UI/Pic", 
        "UI/play",
        "UI/Skins", 
        "UI/exit", 
    };
    
    private AsyncOperationHandle<UnityEngine.ResourceManagement.ResourceProviders.SceneInstance> sceneHandle;

    private async void Start()
    {
        await LoadAndCacheEverything();
    }

    private async Task LoadAndCacheEverything()
    {
        SpriteCacheManager.Instance.ClearCache();
        
        UpdateProgress(0, "Initializing...");

        await Task.Delay(TimeSpan.FromSeconds(1));
        UpdateProgress(0.2f, "Caching sprites...");
        await SpriteCacheManager.Instance.PreloadSprites(spritesToCache);
        
        await Task.Delay(TimeSpan.FromSeconds(1));
        UpdateProgress(0.8f, "Loading scene...");
        await PreloadMainScene();
        
        UpdateProgress(1f, "Complete!");
        await Task.Delay(TimeSpan.FromSeconds(1));
        await sceneHandle.Result.ActivateAsync();
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(gameObject.scene);
    }
    
    private async Task PreloadMainScene()
    {
        if (sceneKey == null)
        {
            Debug.LogError("mainSceneRef is not set!");
            return;
        }

        try
        {
            
            sceneHandle = Addressables.LoadSceneAsync(sceneKey, 
                UnityEngine.SceneManagement.LoadSceneMode.Additive, 
                false); 
            
            await sceneHandle.Task;
            Debug.Log("Main scene preloaded and ready!");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to preload scene: {e.Message}");
        }
    }

    private void UpdateProgress(float progress, string status)
    {
        if (progressBar != null)
            progressBar.value = progress;
        
        if (progressText != null)
            progressText.text = $"{progress * 100:F0}%";
        
        if (statusText != null)
            statusText.text = status;
    }
}
