using System.Collections;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public Rigidbody2D rb;
    public Transform target;
    public float damage;
    public Vector2 direction;
    public GameObject hitParticle;
    public int numOfParticles = 5;

    public virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        Destroy(gameObject, 3);
    }

    public virtual void Shoot()
    {
        if (target != null)
        {
            direction = (target.position - transform.position).normalized;
        }
        
        rb.linearVelocity = direction * 25;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // Apply rotation
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    public virtual void OnTriggerEnter2D(Collider2D actor)
    {

        IDamageable damageable = actor.GetComponent<IDamageable>();
        if (damageable != null)
        {
            damageable.TakeDamage(damage);
            SpawnParticle();
            Destroy(gameObject);
        }

    }

    public void SpawnParticle()
    {
        if (hitParticle != null)
        {
            for (int i = 0; i < numOfParticles; i++)
            {
                GameObject particle = Instantiate(hitParticle, transform.position, Quaternion.identity);
                SpriteRenderer particleSR = particle.GetComponent<SpriteRenderer>();
                particleSR.color = GetComponent<SpriteRenderer>().color;
                Rigidbody2D particleRB = particle.GetComponent<Rigidbody2D>();
                float randomX = Random.Range(-10f, 11f);
                float randomY = Random.Range(-10f, 11f);
                particleRB.linearVelocity = new Vector2(randomX, randomY);
                Destroy(particle, 0.5f);
            }
        }
    }


}
