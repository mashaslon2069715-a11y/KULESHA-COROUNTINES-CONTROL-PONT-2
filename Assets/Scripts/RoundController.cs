using System;
using UnityEngine;

using UnityEngine;
using System;

public class RoundController : MonoBehaviour
{
    public static event Action OnRoundEnded;     
    public static event Action<int> OnScoreChanged; 

    [SerializeField] float roundDuration = 60f;
    int score;
    float timeLeft;
    bool ended;

    void Start() => timeLeft = roundDuration;

    void Update()
    {
        if (ended) return;
        timeLeft -= Time.deltaTime;

        if (Mathf.CeilToInt(timeLeft) != Mathf.CeilToInt(timeLeft + Time.deltaTime))
            Debug.Log($"Осталось: {Mathf.CeilToInt(timeLeft)} сек");

        if (timeLeft <= 0f) EndRound();
    }

    public void AddScore(int points)
    {
        if (ended) return;
        score += points;
        Debug.Log($"Счёт: {score}");
        OnScoreChanged?.Invoke(score);
    }

    void EndRound()
    {
        ended = true;
        Debug.Log($"Итоговый счёт: {score}");
        OnRoundEnded?.Invoke();
    }
}