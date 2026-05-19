using UnityEngine;

public class RuneFire : RuneBase
{
    [SerializeField] private GameObject _distractionPrefab;
    [SerializeField] private float _spawnDistance = 3f;

    public override void Activate(GameObject activator)
    {
        if (_distractionPrefab == null)
        {
            return;
        }

        Vector3 spawnPos = activator.transform.position + activator.transform.forward * _spawnDistance;
        Instantiate(_distractionPrefab, spawnPos, Quaternion.identity);
    }
}
