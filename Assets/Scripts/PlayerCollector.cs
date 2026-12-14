using UnityEngine;

public class PlayerCollector : MonoBehaviour
{
    [SerializeField] RoundController round;
    [SerializeField] PlayerController player;

    void OnTriggerEnter(Collider other)
    {
        var crystal = other.GetComponent<Crystal>();
        if (crystal == null) return;

        round.AddScore(crystal.Points);
        if (crystal.IsGolden) player.ApplyBoost(5f);

        // сообщаем спавнеру, что кристалл исчез
        var spawner = FindObjectOfType<CrystalSpawner>();
        spawner?.Remove(crystal);

        Destroy(crystal.gameObject);
    }
}
