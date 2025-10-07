using System;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    [SerializeField] private List<Sprite> idleAnimation = new List<Sprite>();
    [SerializeField] private List<Sprite> runAnimation = new List<Sprite>();

    private void Awake()
    {
        foreach (var sprite in idleAnimation)
        {
            string nameS = sprite.name.Remove(sprite.name.Length - 2);
            Debug.Log(nameS);
            Debug.Log(SpriteCacheManager.Instance.GetCachedSprite("Idle/"+nameS+".png").texture);
            ReplaceSpriteTexture(sprite, SpriteCacheManager.Instance.GetCachedSprite("Idle/"+nameS+".png").texture);
        }
        
        foreach (var sprite in runAnimation)
        {
            string nameS = sprite.name.Remove(sprite.name.Length - 2);
            Debug.Log(nameS);
            Debug.Log(SpriteCacheManager.Instance.GetCachedSprite("Run/"+nameS+".png").texture);
            ReplaceSpriteTexture(sprite, SpriteCacheManager.Instance.GetCachedSprite("Run/"+nameS+".png").texture);
        }
    }
    
    private void ReplaceSpriteTexture(Sprite sprite, Texture2D newTexture)
    {
        Color[] newPixels = newTexture.GetPixels();
        sprite.texture.SetPixels(newPixels);
        sprite.texture.Apply();
    }
}
