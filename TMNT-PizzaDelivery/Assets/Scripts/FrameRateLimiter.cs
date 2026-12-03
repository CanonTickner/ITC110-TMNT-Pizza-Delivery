using UnityEngine;

public class FrameRateLimiter : MonoBehaviour
{
    [Header("Frame Rate Settings")]
    [Tooltip("60 is ideal for a 2D pixel-art runner without overworking laptops.")]
    [SerializeField] private int targetFPS = 60;

    private void Awake()
    {
        // Disable VSync so Unity respects Application.targetFrameRate
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFPS;
    }
}