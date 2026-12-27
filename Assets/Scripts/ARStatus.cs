using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;
#if UNITY_ANDROID
using UnityEngine.Android;
#endif

public class ARStatus : MonoBehaviour
{
    public TMP_Text label;
    public ARPlaneManager planes;

    void Update()
    {
        string cam = "n/a";
#if UNITY_ANDROID
        cam = Permission.HasUserAuthorizedPermission(Permission.Camera) ? "allowed" : "NOT allowed";
#endif
        label.text = "AR: " + ARSession.state + "\nSurfaces: " + (planes != null ? planes.trackables.count : 0) + "\nCamera: " + cam;
    }
}