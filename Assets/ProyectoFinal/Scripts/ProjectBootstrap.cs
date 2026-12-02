using UnityEngine;
using UnityEngine.SceneManagement;

public class ProjectBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Boot()
    {
        if (Object.FindAnyObjectByType<ProjectBootstrap>() != null)
            return;

        var go = new GameObject("ProjectBootstrap");
        DontDestroyOnLoad(go);
        go.AddComponent<ProjectBootstrap>();
    }

    private void Awake()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        HandleScene(SceneManager.GetActiveScene());
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        HandleScene(scene);
    }

    private void HandleScene(Scene scene)
    {
        if (scene.name == "WinnerScene")
        {
            if (Object.FindAnyObjectByType<WinnerScreen>() == null)
                new GameObject("WinnerScreen").AddComponent<WinnerScreen>();
        }
    }
}
