using System;
using Mario.Audio;
using UnityEngine;

namespace Mario.Player {

public enum PowerState
{
    Small,
    Mushroom,
    Fire,
    Tanooki
}

public class PlayerPowerStateMachine : MonoBehaviour
{
    [SerializeField] private PowerState currentState = PowerState.Small;
    public PowerState CurrentState { get; private set; } = PowerState.Small;

    public event Action<PowerState, PowerState> OnPowerStateChanged;
    public event Action OnPlayerDeath;

    private void OnValidate() => SetState(currentState);

    public void SetState(PowerState newState)
    {
        if (newState == CurrentState) return;

        if (newState > CurrentState) AudioManager.Instance.PlaySFX(AudioKey.PowerUp);
        else AudioManager.Instance.PlaySFX(AudioKey.PowerDown);

        OnPowerStateChanged?.Invoke(newState, CurrentState);
        CurrentState = newState;
    }

    public void Downgrade()
    {
        switch (CurrentState)
        {
            case PowerState.Tanooki:
            case PowerState.Fire:
                SetState(PowerState.Mushroom);
                break;

            case PowerState.Mushroom:
                SetState(PowerState.Small);
                break;

            case PowerState.Small:
                Die();
                break;
        }
    }

    private void Die()
    {
        AudioManager.Instance.StopMusic();
        AudioManager.Instance.PlaySFX(AudioKey.Death);
        OnPlayerDeath?.Invoke();
    }
}
}
