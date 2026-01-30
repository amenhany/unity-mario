using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

namespace Mario.Player {

public class PlayerAnimationController : MonoBehaviour
{
    #region Animator Controller
    private Animator _animator;
    private SpriteRenderer _sr;

    private Rigidbody2D _rb;
    private PlayerMovement _movement;
    private PlayerJump _jump;
    #endregion

    #region Sprite Swapping
    [System.Serializable]
    public struct PowerStateSprites
    {
        public PowerState state;
        public SpriteLibraryAsset asset;
    }

    public PowerStateSprites[] powerStateSprites;

    private PlayerPowerStateMachine _state;
    private SpriteLibrary _spriteLibrary;
    #endregion


    private void Awake()
    {
        _animator = GetComponent<Animator>();
        _sr = GetComponent<SpriteRenderer>();

        _rb = GetComponent<Rigidbody2D>();
        _movement = GetComponent<PlayerMovement>();
        _jump = GetComponent<PlayerJump>();

        _state = GetComponent<PlayerPowerStateMachine>();
        _spriteLibrary = GetComponent<SpriteLibrary>();
    }

    private void OnEnable()
    {
        _state.OnPowerStateChanged += ApplyAnimationController;
        _state.OnPlayerDeath += ApplyDeathAnimation;
    }

    private void Update()
    {
        if (TimeController.IsFrozen) return;

        _animator.SetBool("isWalking", Mathf.Abs(_movement.Input) > 0.01f);
        _animator.SetBool("isSprinting", (_movement.sprintSpeed/2 - Mathf.Abs(_rb.linearVelocityX)) < 3f);
        _animator.SetBool("isJumping", _jump.IsJumping);
        _animator.SetBool("isGrounded", _jump.IsGrounded);
        _animator.SetBool("isCrouching", _movement.IsCrouching);
        _animator.SetBool("isTurning", Mathf.Sign(_movement.Input) != Mathf.Sign(_rb.linearVelocityX));

        _animator.SetFloat("velocityX", Mathf.Abs(_rb.linearVelocityX));
        _animator.SetFloat("velocityY", _rb.linearVelocityY);

        _animator.SetFloat("sprintMultiplier", Mathf.Clamp(Mathf.Abs(_rb.linearVelocityX)/4, 1, 2));

        if (_rb.linearVelocityX > 0.01f && _sr.flipX) _sr.flipX = false;
        else if (_rb.linearVelocityX < -0.01f && !_sr.flipX) _sr.flipX = true;
    }

    public void ApplyAnimationController(PowerState newState, PowerState oldState)
    {
        string power = newState > oldState ? "PowerUp" : "PowerDown";
        _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        TimeController.Freeze();

        Debug.Log($"New State: {newState}, Old State: {oldState}, Power: {power}");

        foreach (var c in powerStateSprites)
        {
            if (c.state == newState)
            {
                _spriteLibrary.spriteLibraryAsset = c.asset;
                break;
            }
        }

        _animator.ResetTrigger("PowerUp");
        _animator.ResetTrigger("PowerDown");
        _animator.SetTrigger(power);
    }

    public void OnPowerAnimationEnd()
    {
        TimeController.Unfreeze();
        _animator.updateMode = AnimatorUpdateMode.Normal;
    }

    public void ApplyDeathAnimation()
    {
        _animator.updateMode = AnimatorUpdateMode.UnscaledTime;
        _animator.ResetTrigger("Death");
        _animator.SetTrigger("Death");
    }
}
}
