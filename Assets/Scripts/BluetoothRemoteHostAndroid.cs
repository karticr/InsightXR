using System.Collections;
using UnityEngine;

#if UNITY_ANDROID && !UNITY_EDITOR
using UnityEngine.Android;
#endif

/// <summary>
/// Starts the classic Bluetooth SPP server (Java plugin) on Android after runtime permission.
/// Add to the same GameObject as <see cref="keyPressDetection"/> so UnitySendMessage delivers lines.
/// </summary>
[DisallowMultipleComponent]
public class BluetoothRemoteHostAndroid : MonoBehaviour
{
    [Tooltip("Defaults to this GameObject's name; must match the object that implements OnBluetoothLine.")]
    [SerializeField]
    private string messageTargetGameObjectName;

    private void Start()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (string.IsNullOrEmpty(messageTargetGameObjectName))
        {
            messageTargetGameObjectName = gameObject.name;
        }

        if (Permission.HasUserAuthorizedPermission(PermissionBluetoothConnect))
        {
            StartCoroutine(StartBluetoothServerNextFrame());
        }
        else
        {
            var callbacks = new PermissionCallbacks();
            callbacks.PermissionGranted += _ => StartCoroutine(StartBluetoothServerNextFrame());
            callbacks.PermissionDenied += _ =>
                Debug.LogWarning("[BluetoothRemoteHost] BLUETOOTH_CONNECT denied — remote control disabled.");
            callbacks.PermissionDeniedAndDontAskAgain += _ =>
                Debug.LogWarning("[BluetoothRemoteHost] BLUETOOTH_CONNECT denied (don't ask again).");
            Permission.RequestUserPermission(PermissionBluetoothConnect, callbacks);
        }
#else
        Debug.Log("[BluetoothRemoteHost] Editor / non-Android: Bluetooth server not started.");
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private IEnumerator StartBluetoothServerNextFrame()
    {
        yield return null;
        StartBluetoothServer();
    }
#endif

    private void OnDestroy()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var host = new AndroidJavaClass("com.insightxr.bluetooth.BluetoothRemoteHost"))
            {
                host.CallStatic("stopServer");
            }
        }
        catch (AndroidJavaException e)
        {
            Debug.LogWarning("[BluetoothRemoteHost] stopServer: " + e.Message);
        }
#endif
    }

    private void StartBluetoothServer()
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        try
        {
            using (var host = new AndroidJavaClass("com.insightxr.bluetooth.BluetoothRemoteHost"))
            {
                host.CallStatic("startServer", messageTargetGameObjectName);
            }
        }
        catch (AndroidJavaException e)
        {
            Debug.LogError("[BluetoothRemoteHost] startServer failed: " + e.Message);
        }
#endif
    }

#if UNITY_ANDROID && !UNITY_EDITOR
    private const string PermissionBluetoothConnect = "android.permission.BLUETOOTH_CONNECT";
#endif
}
