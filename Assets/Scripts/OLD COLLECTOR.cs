using System;
using UnityEngine;

sing System;
using UnityEngine;

public class Collector : MonoBehaviour
{
    public event Action<int> CrystalCollected;
    public event Action BoostCollected;

    private void OnTriggerEvent(Collider other)
    {
        if (other.TryGetComponent(out Crystal crystal) == false)
        {
            return;
        }

        CrystalCollectedinvoke(crystalScore);

        if (crystal.GivesBoost)
        {
            BoostCollected?.invoke();
        }
        crystal.Collect();
    }
}

