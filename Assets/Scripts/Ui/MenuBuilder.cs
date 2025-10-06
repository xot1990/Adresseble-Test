using System;
using UnityEngine;
using UnityEngine.UI;

public class MenuBuilder : MonoBehaviour
{
    [SerializeField] private Image BG;
    [SerializeField] private Image Pic;
    [SerializeField] private Button PlayB;
    [SerializeField] private Button SkinsB;
    [SerializeField] private Button ExitB;
    
    private void Awake()
    {
        LoadContent();
    }

    private void LoadContent()
    {
        BG.sprite = SpriteCacheManager.Instance.GetCachedSprite("UI/fon");
        Pic.sprite = SpriteCacheManager.Instance.GetCachedSprite("UI/Pic");
        PlayB.image.sprite = SpriteCacheManager.Instance.GetCachedSprite("UI/play");
        SkinsB.image.sprite = SpriteCacheManager.Instance.GetCachedSprite("UI/Skins");
        ExitB.image.sprite = SpriteCacheManager.Instance.GetCachedSprite("UI/exit");
    }
}
