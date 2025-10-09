using System;
using UnityEngine;

public class GameBuilder : MonoBehaviour
{
    [SerializeField] private GameObject menu;

    private bool isActiveMenu;

    private void Awake()
    {
        EventBus.GetSprite("Cloud",SpriteCacheManager.Instance.GetCachedSprite("Cloud"));
        EventBus.GetSprite("CloudBig",SpriteCacheManager.Instance.GetCachedSprite("CloudBig"));
        EventBus.GetSprite("CloudSmall",SpriteCacheManager.Instance.GetCachedSprite("CloudSmall"));
        EventBus.GetSprite("House",SpriteCacheManager.Instance.GetCachedSprite("House"));
        EventBus.GetSprite("Bushes",SpriteCacheManager.Instance.GetCachedSprite("Bushes"));
        EventBus.GetSprite("Bushes2",SpriteCacheManager.Instance.GetCachedSprite("Bushes2"));
        EventBus.GetSprite("Flor",SpriteCacheManager.Instance.GetCachedSprite("Flor"));
        EventBus.GetSprite("Arch",SpriteCacheManager.Instance.GetCachedSprite("Arch"));
        EventBus.GetSprite("Background",SpriteCacheManager.Instance.GetCachedSprite("Background"));
        EventBus.GetSprite("Fence",SpriteCacheManager.Instance.GetCachedSprite("Fence"));
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(isActiveMenu)
            {
                menu.SetActive(false);
                isActiveMenu = false;
            }
            else
            {
                menu.SetActive(true);
                isActiveMenu = true;
            }
        }
    }
}
