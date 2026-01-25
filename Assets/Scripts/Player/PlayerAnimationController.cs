using UnityEngine;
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
    }

    private void Update()
    {
        _animator.SetBool("isWalking", _movement.IsWalking);
        _animator.SetBool("isSprinting", (_movement.sprintSpeed/2 - Mathf.Abs(_rb.linearVelocityX)) < 3f);
        _animator.SetBool("isJumping", _jump.IsJumping);
        _animator.SetBool("isGrounded", _jump.IsGrounded);
        _animator.SetBool("isCrouching", _movement.IsCrouching);

        _animator.SetFloat("velocityX", _rb.linearVelocityX);
        _animator.SetFloat("velocityY", _rb.linearVelocityY);

        _animator.SetFloat("sprintMultiplier", Mathf.Clamp(_rb.linearVelocityX, 1, 2));

        if (_rb.linearVelocityX > 0.01f && _sr.flipX) _sr.flipX = false;
        else if (_rb.linearVelocityX < -0.01f && !_sr.flipX) _sr.flipX = true;
    }

    public void ApplyAnimationController(PowerState state)
    {
        foreach (var c in powerStateSprites)
        {
            if (c.state == state)
            {
                _spriteLibrary.spriteLibraryAsset = c.asset;
                return;
            }
        }
    }
}
}
