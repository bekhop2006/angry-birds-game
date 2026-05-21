using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BlackBird : Bird
{
    public float fieldOfImpact;
    public LayerMask LayerToHit;
    public float force = 100;
    public bool isExplode = false;
    public GameObject ExplosionEffect;
    /// <summary>Spawns explosion VFX and applies blast force only to colliders that have a Rigidbody2D.</summary>
    public void Explode()
    {
        if (isExplode == false)
        {
            isExplode = true;
            GameObject ExplosionEffectIns = Instantiate(ExplosionEffect, transform.position, Quaternion.identity);
            Destroy(ExplosionEffectIns, 10);

            Collider2D[] objects = Physics2D.OverlapCircleAll(transform.position, fieldOfImpact, LayerToHit);
        
            foreach (Collider2D obj in objects)
            {
                Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
                if (rb == null) continue;

                Vector2 direction = obj.transform.position - transform.position;
                rb.AddForce(direction * force);
            }
            
        }

    }

    /// <summary>Triggers explosion when the bird collides with anything.</summary>
    void OnCollisionEnter2D(Collision2D _other)
    {
        Explode();
    }
}
