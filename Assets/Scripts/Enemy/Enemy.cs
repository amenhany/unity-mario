using Mario.Player;
using UnityEngine;

namespace Mario {

public class Enemy : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            collision.gameObject.GetComponent<PlayerPowerStateMachine>().Downgrade();
        }
    }
}
}
