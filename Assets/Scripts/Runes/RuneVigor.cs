using System.Collections;
using UnityEngine;

public class RuneVigor : RuneBase
{
    private const float DEFAULT_SPEED_MULTIPLIER = 1f;

    [SerializeField] private float _speedMultiplier = 1.5f;
    [SerializeField] private float _duration = 8f;

    public override void Activate(GameObject activator)
    {
        if (!activator.TryGetComponent(out PlayerController player))
        {
            return;
        }

        player.StartCoroutine(ApplyVigor(player));
    }

    private IEnumerator ApplyVigor(PlayerController player)
    {
        player.SetSpeedMultiplier(_speedMultiplier);
        yield return new WaitForSeconds(_duration);
        player.SetSpeedMultiplier(DEFAULT_SPEED_MULTIPLIER);
    }
}
