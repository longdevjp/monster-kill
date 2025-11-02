using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCollect : MonoBehaviour
{
public Manager manager;
public ParticleSystem Health_Particle;
private void OnTriggerEnter2D(Collider2D other)
{
    if (other.gameObject.tag == "Coin")
    {
        other.GetComponent<CircleCollider2D>().enabled = false;

        manager.AddCoins(Random.Range(10,17));

        Destroy(other.gameObject, 0f);
    }
    if (other.gameObject.tag == "Health")
    {
        other.GetComponent<Animator>().SetTrigger("Get");
        other.GetComponent<CircleCollider2D>().enabled = false; 
        GetComponent<PlayerHealth>().TakeDamage(-100);
        Health_Particle.Play();
        Destroy(other.gameObject, 1.5f);
    }
}
}
