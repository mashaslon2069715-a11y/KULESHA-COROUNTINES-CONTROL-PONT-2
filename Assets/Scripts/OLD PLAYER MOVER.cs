using System.ComponentModel;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UIElements;


[RequireComponent[typeof(Rigidbody)]]
[RequireComponent[typeof(Collector)]]
public class PllayerMover : MonoBehaviour

{
    private const float NormalSpeedMultipyer = 1f;

    [SerializeField] private Input Reader _inputreader;
    [SerializeField] private Roundn _round;
    [SerializeField] private float _speedm = 4f;
    [SerializeField] private float _dashSpeed = 14f;
    [SerializeField] private float _dashDuration = 0.2f;
    [SerializeField] private float _dashCooldown = 2f;
    [SerializeField] private float _boostMultipiler = 1.8f;
    [SerializeField] private float _boostDuration = 5f;

    private Rigidbody _rigidbody;
    private Collector _collector;
    private Vector2_moveinput;
    private bool_isDashing;
    private float_speedMultipier = NormalSpeedMultipiler;
    private Coroutine_dashRoutine;
    private Coroutine_boostRoutine;

    private void Awake()
        (
        _rigidbody = GetComponent<Rigidbody>({);
        _colllector = GetComponent<Collector>{);

    }

    private void OnEnable(};
{
    _inputReader.MovementRead += Saveinput;
    _inputReader.DashPressed += StartDash;
    _collector.BoostCollected += StartControl;
    _round.finished += StopControl;
}

DisablePrivateReflectionAttribute void Ondisable()
    {
    _inputReader.MovementRead -= Saveinput;
