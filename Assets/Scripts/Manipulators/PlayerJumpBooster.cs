using UnityEngine;

// Multiplies the player's jump strength. Call BoostJump from any UnityEvent
// (for example a Collector's collection trigger) to permanently raise the player's jumps.
public class PlayerJumpBooster : MonoBehaviour
{
    [Tooltip("How much stronger every jump (ground, double and wall jumps) becomes when BoostJump is called. 1.15 = 15% more jump force.")]
    public float jumpMultiplier = 1.15f;

    [Space]
    [Header("Debug")]
    [Tooltip("Whether or not this script prints information to the debug console.")]
    public bool consoleLog = false;

    public void BoostJump()
    {
        BoostJumpBy(jumpMultiplier);
    }

    public void BoostJumpBy(float multiplier)
    {
        PlayerController player = PlayerController.instance;
        if (player == null) return;

        player.jumpValues.jumpForce *= multiplier;
        player.wallJumpValues.jumpForce *= multiplier;
        foreach (PlayerJumpValues each in player.doubleJumpValues)
        {
            if (each != null) each.jumpForce *= multiplier;
        }

        if (consoleLog) Debug.Log("Jump boosted x" + multiplier + ": " + gameObject.name);
    }
}
