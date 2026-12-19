
using UnityEngine;

public class AnimationEventRelay : MonoBehaviour
{
    [SerializeField] private PlayerCombat playerCombat;

    public void EnableHitbox()
    {
        playerCombat.EnableHitbox();
    }

    public void DisableHitbox()
    {
        playerCombat.DisableHitbox();
    }
}
