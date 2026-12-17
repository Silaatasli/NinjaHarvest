using UnityEngine;
using UnityEngine.InputSystem;

// Test keys for trying late nights quickly. Only active in the editor and development builds.
public class DevShortcuts : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Wallet wallet;
    [SerializeField] private int goldPerPress = 100;

    private void Update()
    {
        if (!Debug.isDebugBuild || Keyboard.current == null || !gameManager.IsPlaying)
        {
            return;
        }

        if (Keyboard.current.f1Key.wasPressedThisFrame)
        {
            gameManager.SkipPhase();
        }

        if (Keyboard.current.f2Key.wasPressedThisFrame)
        {
            wallet.Add(goldPerPress);
        }
    }
}
