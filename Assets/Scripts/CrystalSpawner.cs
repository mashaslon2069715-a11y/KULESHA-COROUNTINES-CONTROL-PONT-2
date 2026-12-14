using UnityEngine;
using System.Collections.Generic;

public class CrystalSpawner : MonoBehaviour
{
    [SerializeField] GameObject crystalPrefab;
    [SerializeField] GameObject goldenPrefab;
    [SerializeField] BoxCollider area;
    [SerializeField] float spawnInterval = 1.5f;
    [SerializeField] int maxAlive = 5;
    [SerializeField] float goldenChance = 0.15f;

    readonly List<Crystal> alive = new();
    float nextSpawn;
    bool running = true;

    void OnEnable() => RoundController.OnRoundEnded += StopSpawning;
    void OnDisable() => RoundController.OnRoundEnded -= StopSpawning;

    void Update()
    {
        if (!running || Time.time < nextSpawn || alive.Count >= maxAlive) return;
        nextSpawn = Time.time + spawnInterval;
        Spawn();
    }

    void Spawn()
    {
        Vector3 p = RandomPointInBounds();
        var prefab = Random.value < goldenChance ? goldenPrefab : crystalPrefab;
        var c = Instantiate(prefab, p, Quaternion.identity).GetComponent<Crystal>();
        alive.Add(c);
        c.OnExpired += Remove; 
    }

    public void Remove(Crystal c)
    {
        alive.Remove(c);
    }

    Vector3 RandomPointInBounds()
    {
        var b = area.bounds;
        return new Vector3(
            Random.Range(b.min.x, b.max.x),
            b.center.y,
            Random.Range(b.min.z, b.max.z));
    }

    void StopSpawning() => running = false;
}
