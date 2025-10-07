using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SpriteCacheManager : MonoBehaviour
{
    public static SpriteCacheManager Instance { get; private set; }
    
    private Dictionary<string, Sprite> spriteCache = new Dictionary<string, Sprite>();
    private Dictionary<string, AsyncOperationHandle<Sprite>> handleCache = new Dictionary<string, AsyncOperationHandle<Sprite>>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); 
        }
        else
        {
            Destroy(gameObject);
        }
    }

    
    public async Task<Sprite> LoadAndCacheSprite(string address)
    {
        
        if (spriteCache.ContainsKey(address))
        {
            Debug.Log($"Sprite from cache: {address}");
            return spriteCache[address];
        }

        try
        {
            Debug.Log($"Loading sprite: {address}");
            var handle = Addressables.LoadAssetAsync<Sprite>(address);
            Sprite sprite = await handle.Task;
            
            if (sprite != null)
            {
                spriteCache[address] = sprite;
                handleCache[address] = handle;
                Debug.Log($"Sprite cached: {address}");
                return sprite;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load sprite {address}: {e.Message}");
        }
        
        return null;
    }

    public Sprite GetCachedSprite(string address)
    {
        if (spriteCache.ContainsKey(address))
        {
            return spriteCache[address];
        }
        return null;
    }

    
    public async Task PreloadSprites(List<string> addresses)
    {
        var tasks = new List<Task>();
        
        foreach (string address in addresses)
        {
            tasks.Add(LoadAndCacheSprite(address));
        }
        
        await Task.WhenAll(tasks);
        Debug.Log($"Preloaded {addresses.Count} sprites");
    }
    
    public void ReleaseSprite(string address)
    {
        if (handleCache.ContainsKey(address))
        {
            Addressables.Release(handleCache[address]);
            spriteCache.Remove(address);
            handleCache.Remove(address);
            Debug.Log($"🗑️ Released sprite: {address}");
        }
    }
   
    public void ClearCache()
    {
        foreach (var handle in handleCache.Values)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
        
        spriteCache.Clear();
        handleCache.Clear();
        Debug.Log("Sprite cache cleared");
    }
}