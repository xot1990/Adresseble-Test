using UnityEngine;
using System.Collections;

public class GitHubPagesCDNChecker : MonoBehaviour
{
    private const string TEST_URL = "https://xot1990.github.io/addressables-cdn-demo/production/WebGL/catalog.json";
    
    [ContextMenu("Test CDN Connection")]
    public void TestCDNConnection()
    {
        StartCoroutine(TestConnectionCoroutine());
    }
    
    private IEnumerator TestConnectionCoroutine()
    {
        using (var www = new WWW(TEST_URL))
        {
            yield return www;
            
            if (string.IsNullOrEmpty(www.error))
            {
                Debug.Log($"✅ CDN is accessible! Response length: {www.bytesDownloaded} bytes");
            }
            else
            {
                Debug.LogError($"❌ CDN not accessible: {www.error}");
            }
        }
    }
}