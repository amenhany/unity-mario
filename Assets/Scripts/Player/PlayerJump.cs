using Mario.Audio;
using UnityEngine;

namespace Mario.Player {

    public class PlayerJump : MonoBehaviour
    {
        public float jumpPower = 15f;
        [Range(0f, 1f)]
        public float jumpCutMultiplier = 0.5f;
        public float coyoteTime = 0.15f;
        public float jumpBuffer = 0.1f;

        public float groundCheckRadius = 0.1f;
        public LayerMask groundLayer;

        private Rigidbody2D _rb;
        private Collider2D _collider;

        private float _coyoteCounter;
        private float _jumpBufferCounter;
        private bool _isJumping;

        #region Animator Variables
        public bool IsJumping => _isJumping;
        public bool IsGrounded { get; private set; }
        #endregion

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
        }

        private void OnEnable()
        {
            var input = GetComponent<PlayerInputHandler>();
            input.OnJumpPressed += () => _jumpBufferCounter = jumpBuffer;
            input.OnJumpReleased += OnJumpReleased;
        }

        private void FixedUpdate()
        {
            var bottom = _collider.bounds.center - new Vector3(0, _collider.bounds.extents.y, 0);
            IsGrounded = Physics2D.OverlapCircle(bottom, groundCheckRadius, groundLayer);

            if (IsGrounded) _coyoteCounter = coyoteTime;
            else _coyoteCounter -= Time.fixedDeltaTime;

            _jumpBufferCounter -= Time.fixedDeltaTime;

            if (_jumpBufferCounter > 0 && _coyoteCounter > 0)
            {
                _rb.linearVelocity = new Vector2(_rb.linearVelocityX, jumpPower);
                _isJumping = true;
                _jumpBufferCounter = 0;

                AudioManager.Instance.PlaySFX(AudioKey.Jump);
            }
        }

        private void OnJumpReleased()
        {
            if (_isJumping && _rb.linearVelocityY > 0)
            {
                _rb.AddForce(Vector2.down * _rb.linearVelocityY * (1 - jumpCutMultiplier), ForceMode2D.Impulse);
            }
        }
    }

}
