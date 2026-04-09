using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 20; // Set this in the Inspector
    public float lifetime = 2.0f;  // Add a lifetime for the bullet

    void Start()
    {
        Destroy(gameObject, lifetime); // Destroy the bullet after 'lifetime' seconds
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            Damageable damageable = collision.gameObject.GetComponent<Damageable>();
            if (damageable != null)
            {
                damageable.TakeDamage(damage);
            }
        }
        Destroy(gameObject); // Destroy the bullet on collision
    }
}
