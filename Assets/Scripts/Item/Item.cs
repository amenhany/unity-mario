using Mario.Player;
using UnityEngine;

namespace Mario {
    public abstract class Item : MonoBehaviour
    {
        // [SerializeField] private ItemType type;

        protected abstract void OnPickup(GameObject player);

        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.tag == "Player")
                OnPickup(collision.gameObject);
        }
    }
}
