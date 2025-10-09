using System;
using UnityEngine;

public class SetSprite : MonoBehaviour
{
    [SerializeField] private string Type;
    private SpriteRenderer Renderer;

    private void Awake()
    {
        Renderer = GetComponent<SpriteRenderer>();
    }

    private void OnEnable()
    {
        EventBus.setSprite += SetContent;
    }

    private void OnDisable()
    {
        EventBus.setSprite -= SetContent;
    }

    public void SetContent(string T,Sprite sprite)
    {
        if(T == Type)
            Renderer.sprite = sprite;
    }
}
