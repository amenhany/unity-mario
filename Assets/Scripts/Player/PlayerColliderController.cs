using UnityEngine;

namespace Mario.Player {

public class PlayerColliderController : MonoBehaviour
{
    public CapsuleCollider2D capsuleCollider;

    [System.Serializable]
    public struct ColliderSize
    {
        public PowerState state;
        public Vector2 offset;
        public Vector2 size;
    }

    public ColliderSize[] sizes;

    private PlayerPowerStateMachine _state;
    private bool _isCrouching;

    private void Awake() => _state = GetComponent<PlayerPowerStateMachine>();

    private void OnEnable()
    {
        var input = GetComponent<PlayerInputHandler>();

        input.OnCrouchPressed += () => _isCrouching = true;
        input.OnCrouchReleased += () => _isCrouching = false;

        _state.OnPowerStateChanged += ApplyCollider;
    }

    public void ApplyCollider(PowerState newState, PowerState _)
    {
        foreach (var c in sizes)
        {
            if (_isCrouching && c.state != PowerState.Small) continue;

            if (_isCrouching || c.state == newState)
            {
                capsuleCollider.size = c.size;
                capsuleCollider.offset = c.offset;
                return;
            }
        }
    }
}
}
