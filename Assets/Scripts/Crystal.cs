using UnityEngine;
using System;

public class Crystal : MonoBehaviour
{
    [SerializeField] int points = 10;
    [SerializeField] bool isGolden = false;
    [SerializeField] float lifetime = 8f;
    [SerializeField] float growTime = 0.5f;
    [SerializeField] float blinkBefore = 2f;
    [SerializeField] float rotateSpeed = 60f;

    public event Action<Crystal> OnExpired;
    public int Points => points;
    public bool IsGolden => isGolden;

    float timer;
    Vector3 targetScale;
    Renderer rend;

    void Awake()
    {
        rend = GetComponentInChildren<Renderer>();
        targetScale = transform.localScale;
        transform.localScale = Vector3.zero;
    }

    void Update()
    {
        
        if (timer < growTime)
        {
            timer += Time.deltaTime;
            transform.localScale = Vector3.Lerp(Vector3.zero, targetScale, timer / growTime);
        }
        else
        {
            transform.Rotate(Vector3.up, rotateSpeed * Time.deltaTime);
        }

        
        float remaining = lifetime - timer;
        if (remaining < blinkBefore && rend != null)
        {
            float blink = Mathf.PingPong(Time.time * 8f, 1f);
            rend.enabled = blink > 0.5f;
        }

        
        if (timer >= lifetime)
        {
            OnExpired?.Invoke(this);
            Destroy(gameObject);
        }
    }
}