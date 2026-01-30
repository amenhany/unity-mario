using Mario.Player;
using UnityEngine;

namespace Mario {

public class PowerUpItem : Item
    {
        [SerializeField] private PowerState power;

        protected override void OnPickup(GameObject player)
        {
            PlayerPowerStateMachine sm = player.GetComponent<PlayerPowerStateMachine>();
            if (power > PowerState.Mushroom || power > sm.CurrentState)
                sm.SetState(power);
            // else increase player score

            Destroy(gameObject);
        }
    }
}