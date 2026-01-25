using Mario.Player;
using UnityEngine;

namespace Mario {

public class Item : MonoBehaviour
{
    [SerializeField] private PowerState power;

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerPowerStateMachine>().SetState(power);
            Destroy(gameObject);
        }
    }
}
}
