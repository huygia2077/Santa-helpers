using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using EpicTransport;

public class MirrorLoading : MonoBehaviour
{
    public string nextSceneName = "Connector";

    private IEnumerator Start()
    {
        if (!EOSSDKComponent.Initialized)
        {
            EOSSDKComponent.Initialize();
        }

        yield return new WaitUntil(() => EOSSDKComponent.Initialized);
        SceneManager.LoadScene(nextSceneName);
    }
}
