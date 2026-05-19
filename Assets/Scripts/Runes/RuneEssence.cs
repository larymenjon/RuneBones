using System.Collections;
using UnityEngine;

public class RuneEssence : RuneBase
{
    [SerializeField] private float _revealRadius = 12f;
    [SerializeField] private float _duration = 5f;

    public override void Activate(GameObject activator)
    {
        if (!activator.TryGetComponent(out PlayerController player))
        {
            return;
        }

        player.StartCoroutine(RevealEnemies(activator.transform.position));
    }

    private IEnumerator RevealEnemies(Vector3 center)
    {
        VinculadoAI[] enemies = FindObjectsOfType<VinculadoAI>();
        foreach (VinculadoAI enemy in enemies)
        {
            if (Vector3.Distance(center, enemy.transform.position) <= _revealRadius)
            {
                enemy.SetTemporarilyRevealed(true);
            }
        }

        yield return new WaitForSeconds(_duration);

        foreach (VinculadoAI enemy in enemies)
        {
            if (enemy != null)
            {
                enemy.SetTemporarilyRevealed(false);
            }
        }
    }
}
