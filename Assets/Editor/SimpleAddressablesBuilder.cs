using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

public class SimpleAddressablesBuilder
{
    [MenuItem("Addressables/Quick Build/Development")]
    public static void QuickBuildDevelopment()
    {
        BuildAddressablesForProfile("Development");
    }
    
    [MenuItem("Addressables/Quick Build/Production")]
    public static void QuickBuildProduction()
    {
        BuildAddressablesForProfile("Production");
    }
    
    private static void BuildAddressablesForProfile(string profileName)
    {
        // Устанавливаем профиль
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var profileId = settings.profileSettings.GetProfileId(profileName);
        
        if (!string.IsNullOrEmpty(profileId))
        {
            settings.activeProfileId = profileId;
            Debug.Log($"Building Addressables with profile: {profileName}");
        }
        
        // Билдим
        AddressableAssetSettings.CleanPlayerContent();
        AddressableAssetSettings.BuildPlayerContent();
        
        Debug.Log($"✅ Addressables built with {profileName} profile");
    }
}