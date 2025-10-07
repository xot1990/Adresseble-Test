using System;
using UnityEngine;

public class GameBuilder : MonoBehaviour
{
    [SerializeField] private SpriteRenderer cloud;
    [SerializeField] private SpriteRenderer cloudSmall;
    [SerializeField] private SpriteRenderer cloudBig;
    [SerializeField] private SpriteRenderer House;
    [SerializeField] private SpriteRenderer Bushes;
    [SerializeField] private SpriteRenderer Bushes2;
    [SerializeField] private SpriteRenderer Flour;
    [SerializeField] private SpriteRenderer Arch;
    [SerializeField] private SpriteRenderer BackGround;
    [SerializeField] private GameObject menu;

    private bool isActiveMenu;

    private void Awake()
    {
        cloud.sprite = SpriteCacheManager.Instance.GetCachedSprite("Cloud");
        cloudBig.sprite = SpriteCacheManager.Instance.GetCachedSprite("CloudBig");
        cloudSmall.sprite = SpriteCacheManager.Instance.GetCachedSprite("CloudSmall");
        House.sprite = SpriteCacheManager.Instance.GetCachedSprite("House");
        Bushes.sprite = SpriteCacheManager.Instance.GetCachedSprite("Bushes");
        Bushes2.sprite = SpriteCacheManager.Instance.GetCachedSprite("Bushes2");
        Flour.sprite = SpriteCacheManager.Instance.GetCachedSprite("Flor");
        Arch.sprite = SpriteCacheManager.Instance.GetCachedSprite("Arch");
        BackGround.sprite = SpriteCacheManager.Instance.GetCachedSprite("Background");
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
