using UnityEngine;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;

public static class AddressablesProfileManager
{
    private const string DEVELOPMENT_PROFILE = "Development";
    private const string PRODUCTION_PROFILE = "Production";
    
    [MenuItem("Addressables/Switch to Development")]
    public static void SwitchToDevelopment()
    {
        SwitchProfile(DEVELOPMENT_PROFILE);
    }
    
    [MenuItem("Addressables/Switch to Production")]
    public static void SwitchToProduction()
    {
        SwitchProfile(PRODUCTION_PROFILE);
    }
    
    private static void SwitchProfile(string profileName)
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        var profileId = settings.profileSettings.GetProfileId(profileName);
        
        if (string.IsNullOrEmpty(profileId))
        {
            Debug.LogError($"Profile '{profileName}' not found!");
            return;
        }
        
        settings.activeProfileId = profileId;
        Debug.Log($"Switched to {profileName} profile");
    }
    
    // Автоматическое переключение при билде
    public static void SetProfileForBuild(bool isDevelopment)
    {
        var profileName = isDevelopment ? DEVELOPMENT_PROFILE : PRODUCTION_PROFILE;
        SwitchProfile(profileName);
    }
}