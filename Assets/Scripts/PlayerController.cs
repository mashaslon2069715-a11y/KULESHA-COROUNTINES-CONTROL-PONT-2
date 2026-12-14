using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] float moveSpeed = 6f;
    [SerializeField] float dashForce = 12f;
    [SerializeField] float dashCooldown = 2f;
    [SerializeField] float boostMultiplier = 1.5f;
    [SerializeField] float boostDuration = 5f;

    Rigidbody rb;
    Vector2 moveInput;
    float dashReadyTime;
    float boostEndTime = -1f;
    bool inputEnabled = true;

    void Awake() => rb = GetComponent<Rigidbody>();

    public void OnMove(InputAction.CallbackContext ctx) => moveInput = ctx.ReadValue<Vector2>();

    public void OnDash(InputAction.CallbackContext ctx)
    {
        if (!inputEnabled || !ctx.performed) return;
        if (Time.time < dashReadyTime) return; 
        dashReadyTime = Time.time + dashCooldown;
        rb.AddForce(transform.forward * dashForce, ForceMode.VelocityChange);
    }

    void FixedUpdate()
    {
        if (!inputEnabled) { rb.linearVelocity = Vector3.zero; return; }
        float speed = moveSpeed * (Time.time < boostEndTime ? boostMultiplier : 1f);
        Vector3 dir = new Vector3(moveInput.x, 0, moveInput.y);
        rb.linearVelocity = new Vector3(dir.x * speed, rb.linearVelocity.y, dir.z * speed);
    }

    public void ApplyBoost(float duration) => boostEndTime = Time.time + duration; 
    public void OnRoundEnded() => inputEnabled = false;
}
