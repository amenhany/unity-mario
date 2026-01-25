using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Mario.Player {

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    public float walkSpeed = 20f;
    public float sprintSpeed = 30f;
    public float acceleration = 7f;
    public float deceleration = 7f;

    private Rigidbody2D _rb;
    private float _moveInput;
    private bool _isSprinting;
    private bool _isCrouching;

    private CapsuleCollider2D _collider;

    #region Animator Variables
    private PlayerPowerStateMachine _state;

    public bool IsWalking => Mathf.Abs(_moveInput) > 0.01f;
    public bool IsCrouching => _isCrouching && _state.CurrentState != PowerState.Small;
    #endregion

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _state = GetComponent<PlayerPowerStateMachine>();
        _collider = GetComponent<CapsuleCollider2D>();
    }

    private void OnEnable()
    {
        var input = GetComponent<PlayerInputHandler>();
        input.OnMove += val => _moveInput = val;

        input.OnSprintPressed += () => _isSprinting = true;
        input.OnSprintReleased += () => _isSprinting = false;

        input.OnCrouchPressed += () => _isCrouching = true;
        input.OnCrouchReleased += () => _isCrouching = false;

        _state.OnPlayerDeath += OnDeath;
    }

    private void FixedUpdate()
    {
        if (IsCrouching) return;

        float maxSpeed = _isSprinting ? sprintSpeed : walkSpeed;
        float targetSpeed = _moveInput * maxSpeed;
        float speedDiff = targetSpeed - _rb.linearVelocityX;
        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        float movement = speedDiff * accelRate * Time.fixedDeltaTime;

        _rb.AddForce(movement * Vector2.right);
        _rb.linearVelocity = new Vector2(
            Mathf.Clamp(_rb.linearVelocity.x, -maxSpeed, maxSpeed),
            _rb.linearVelocityY
        );

        // if (rb.linearVelocityY < 0)
        //     rb.gravityScale = fallGravityMultiplier;
        // else
        //     rb.gravityScale = 1f;
    }

    private void OnDeath() => StartCoroutine(PlayDeathPhysics());

    private IEnumerator PlayDeathPhysics()
    {
        _collider.enabled = false;
        _rb.bodyType = RigidbodyType2D.Static;

        yield return new WaitForSeconds(0.8f);
        _rb.bodyType = RigidbodyType2D.Dynamic;
        _rb.linearVelocity = new Vector2(0f, 12f);

        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}

}
