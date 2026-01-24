using UnityEngine;

namespace PlayerController {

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

    private void Awake() => _rb = GetComponent<Rigidbody2D>();

    private void OnEnable()
    {
        var input = GetComponent<PlayerInputHandler>();
        input.OnMove += val => _moveInput = val;

        input.OnSprintPressed += () => _isSprinting = true;
        input.OnSprintReleased += () => _isSprinting = false;

        input.OnCrouchPressed += () => _isCrouching = true;
        input.OnCrouchReleased += () => _isCrouching = false;
    }

    private void FixedUpdate()
    {
        if (_isCrouching) return;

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
}

}
