using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotator : MonoBehaviour
{
    public enum FitMode { PreserveHeight, PreserveWidth }

    [Header("Reference")]

    [Tooltip("Reference screen resolution in portrait.")]
    [SerializeField] Vector2 referenceResolution = new Vector2(1080, 1920);

    [Tooltip("Preserve height or preserve width across rotations.")]
    [SerializeField] FitMode fit = FitMode.PreserveWidth;

    float referenceOrthoSize;
    Camera cam;
    float lastAspect = -1f;

    void Start()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = true;
        referenceOrthoSize = cam.orthographicSize;
        Apply();
    }

    void Update()
    {
        float aspect = (float)Screen.width / Mathf.Max(1, Screen.height);
        if (!Mathf.Approximately(aspect, lastAspect)) Apply();
    }

    void Apply()
    {
        if (!cam) cam = GetComponent<Camera>();

        float currentAspect   = (float)Screen.width / Mathf.Max(1, Screen.height);
        float referenceAspect = referenceResolution.x / Mathf.Max(1f, referenceResolution.y);

        float size = referenceOrthoSize;
        if (fit == FitMode.PreserveWidth) size = referenceOrthoSize * (referenceAspect / currentAspect);

        cam.orthographicSize = size;
        lastAspect = currentAspect;
    }
}
