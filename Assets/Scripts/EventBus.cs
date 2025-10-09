using System;
using UnityEngine;

public static class EventBus
{
    public static Action<string, Sprite> setSprite;

    public static void GetSprite(string Type, Sprite sprite)
    {
        setSprite?.Invoke(Type,sprite);
    }
}
