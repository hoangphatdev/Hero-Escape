using UnityEngine;

public class FrameRateSetup : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        QualitySettings.vSyncCount = 0;      // Đảm bảo tắt VSync
        Application.targetFrameRate = 60;    // Khóa mặc định 60 FPS
    } 
}
