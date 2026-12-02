using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WinnerScreen : MonoBehaviour
{
    private void Start()
    {
        if (Object.FindAnyObjectByType<Camera>() == null)
        {
            var cameraObject = new GameObject("WinnerCamera", typeof(Camera));
            cameraObject.tag = "MainCamera";

            var camera = cameraObject.GetComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.02f, 0.03f, 0.08f);
        }

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        RuntimeUI.EnsureEventSystem(transform);

        var canvas = RuntimeUI.CreateCanvas("WinnerCanvas", 1000);
        canvas.transform.SetParent(transform, false);

        var root = RuntimeUI.CreatePanel(canvas.transform, "Root", new Vector2(1200f, 720f), new Color(0f, 0f, 0f, 0f));

        RuntimeUI.CreateText(root, "Title", "¡GANASTE!", 96, TextAnchor.MiddleCenter, new Vector2(1120f, 180f), new Vector2(0f, 160f), new Color(1f, 0.85f, 0.2f));
        RuntimeUI.CreateText(root, "Subtitle", "Recogiste todas las monedas y llegaste al punto final.", 32, TextAnchor.MiddleCenter, new Vector2(1120f, 120f), new Vector2(0f, 20f), Color.white);
        RuntimeUI.CreateButton(root, "Replay", "Volver a jugar", new Vector2(440f, 92f), new Vector2(0f, -150f), new Color(0.15f, 0.5f, 0.85f), Color.white, Replay);
    }

    private void Replay()
    {
        if (Application.CanStreamedLevelBeLoaded("PROYECTOFINAL"))
            SceneManager.LoadScene("PROYECTOFINAL");
        else
            Debug.LogError("La escena 'PROYECTOFINAL' no está en Build Settings.");
    }
}
