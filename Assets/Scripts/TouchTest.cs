using UnityEngine;
using UnityEngine.InputSystem;

// Minimal device check: a spinning cube that follows your finger, plus on-screen info.
public class TouchTest : MonoBehaviour
{
    Transform cube;
    int taps;
    float smoothedDelta = 1f / 60f;
    GUIStyle style;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create() => new GameObject("TouchTest").AddComponent<TouchTest>();

    void Start()
    {
        Application.targetFrameRate = 60;
        var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
        go.name = "Test Cube";
        cube = go.transform;
        var cam = Camera.main;
        cube.position = cam.transform.position + cam.transform.forward * 6f;
    }

    void Update()
    {
        smoothedDelta = Mathf.Lerp(smoothedDelta, Time.unscaledDeltaTime, 0.05f);
        cube.Rotate(30f * Time.deltaTime, 60f * Time.deltaTime, 0f);

        var pointer = Pointer.current;
        if (pointer == null) return;
        if (pointer.press.wasPressedThisFrame) taps++;
        if (pointer.press.isPressed)
        {
            Vector2 p = pointer.position.ReadValue();
            Vector3 target = Camera.main.ScreenToWorldPoint(new Vector3(p.x, p.y, 6f));
            cube.position = Vector3.Lerp(cube.position, target, 15f * Time.deltaTime);
        }
    }

    void OnGUI()
    {
        style ??= new GUIStyle(GUI.skin.label) { normal = { textColor = Color.white } };
        style.fontSize = Mathf.Max(18, Mathf.Min(Screen.width, Screen.height) / 20);
        Rect s = Screen.safeArea;
        GUI.Label(new Rect(s.x + 20, Screen.height - s.yMax + 20, s.width - 40, s.height),
            $"It works! Drag the cube.\nTaps: {taps}\nFPS: {1f / smoothedDelta:0}\n{SystemInfo.deviceModel}", style);
    }
}
