using UnityEngine;
using UnityEngine.AddressableAssets;
using System.Threading.Tasks;

public static class UniversalSpriteLoader 
{
    public static async Task<Sprite> LoadSprite(string address)
    {
        if (string.IsNullOrEmpty(address))
        {
            Debug.LogError("Address is empty!");
            return null;
        }

        try
        {
            var handle = Addressables.LoadAssetAsync<Sprite>(address);
            Sprite sprite = await handle.Task;
            
            if (sprite != null)
            {
                Debug.Log($"Successfully loaded: {address}");
                return sprite;
            }
            else
            {
                Debug.LogError($"Sprite is null for address: {address}");
                return null;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Load failed for '{address}': {e.Message}");
            return null;
        }
    }
}