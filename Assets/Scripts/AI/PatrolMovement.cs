using UnityEngine;

namespace Mario {

    public class PatrolMover : MonoBehaviour
    {
        [SerializeField] private float speed = 2f;
        private int dir = 1;

        void FixedUpdate()
        {
            transform.Translate(Vector2.right * dir * speed * Time.fixedDeltaTime);
        }

        void OnCollisionEnter2D(Collision2D col)
        {
            if (col.contacts[0].normal.x != 0)
                dir *= -1;
        }
    }
}