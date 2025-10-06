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
            ReplaceSpriteTexture(sprite, SpriteCacheManager.Instance.GetCachedSprite("Idle/"+sprite.name).texture);
        }
        
        foreach (var sprite in runAnimation)
        {
            ReplaceSpriteTexture(sprite, SpriteCacheManager.Instance.GetCachedSprite("Run/"+sprite.name).texture);
        }
    }
    
    private void ReplaceSpriteTexture(Sprite sprite, Texture2D newTexture)
    {
        Color[] newPixels = newTexture.GetPixels();
        sprite.texture.SetPixels(newPixels);
        sprite.texture.Apply();
    }
}
