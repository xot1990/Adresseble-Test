using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using TMPro;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;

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
    
    private AsyncOperationHandle<SceneInstance> sceneHandle;

    private async void Start()
    {
        await LoadAndCacheEverything();
    }

    private async UniTask LoadAndCacheEverything()
    {
        SpriteCacheManager.Instance.ClearCache();
        
        UpdateProgress(0, "Initializing...");

        await UniTask.Delay(TimeSpan.FromSeconds(1));
        UpdateProgress(0.2f, "Caching sprites...");
        
        float startTime = Time.realtimeSinceStartup;
        await SpriteCacheManager.Instance.PreloadSprites(spritesToCache);
        float spriteLoadTime = Time.realtimeSinceStartup - startTime;
        Debug.Log($"Sprite assets loaded: Keys={string.Join(", ", spritesToCache)}, Load Time={spriteLoadTime:F3}s");

        await UniTask.Delay(TimeSpan.FromSeconds(1));
        UpdateProgress(0.8f, "Loading scene...");
        
        startTime = Time.realtimeSinceStartup;
        await PreloadMainScene();
        float sceneLoadTime = Time.realtimeSinceStartup - startTime;
        Debug.Log($"Scene loaded: Key={sceneKey}, Load Time={sceneLoadTime:F3}s");

        UpdateProgress(1f, "Complete!");
        await UniTask.Delay(TimeSpan.FromSeconds(1));
        
        if (!sceneHandle.IsValid() || sceneHandle.Status != AsyncOperationStatus.Succeeded)
        {
            Debug.LogError("sceneHandle is invalid or failed to load");
            return;
        }
    
        await sceneHandle.Result.ActivateAsync();
        Debug.Log("Scene activated");
        
        // Log all loaded asset keys
        LogLoadedAssets();
        
        await sceneHandle.Result.ActivateAsync();
        UnityEngine.SceneManagement.SceneManager.UnloadSceneAsync(gameObject.scene);
    }
    
    private async UniTask PreloadMainScene()
    {
        if (string.IsNullOrEmpty(sceneKey))
        {
            Debug.LogError("sceneKey is not set!");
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