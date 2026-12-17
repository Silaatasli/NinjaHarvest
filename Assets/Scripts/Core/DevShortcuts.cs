using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// Test keys for trying late nights quickly. Active in the editor, development builds,
// or a build started with the "-devkeys" launch option.
// F1: end the current day or night. F2: add gold. F3: damage the fence pieces next to the player.
public class DevShortcuts : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Wallet wallet;
    [SerializeField] private Fence fence;
    [SerializeField] private int goldPerPress = 100;
    [SerializeField] private int fencePiecesToDamage = 3;

    private bool enabledByLaunchOption;

    private void Awake()
    {
        // A normal build ignores these keys; starting the game with "-devkeys" turns them on (e.g. for recording).
        enabledByLaunchOption = System.Environment.GetCommandLineArgs().Contains("-devkeys");
    }

    private void Update()
    {
        bool active = Debug.isDebugBuild || enabledByLaunchOption;
        if (!active || Keyboard.current == null || !gameManager.IsPlaying)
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

        if (Keyboard.current.f3Key.wasPressedThisFrame)
        {
            DamageNearbyFence();
        }
    }

    private void DamageNearbyFence()
    {
        Vector2 player = wallet.transform.position;
        var nearest = fence.Segments
            .Where(segment => !segment.IsBroken)
            .OrderBy(segment => Vector2.Distance(player, segment.transform.position))
            .Take(fencePiecesToDamage);

        foreach (FenceSegment segment in nearest)
        {
            Health health = segment.GetComponent<Health>();
            health.TakeDamage(health.Max * 0.5f);
        }
    }
}
