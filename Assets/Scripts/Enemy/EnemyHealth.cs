using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private float _maxHealth = 3f;
    [SerializeField] private ParticleSystem _damageParticles;

    private ParticleSystem _damageParticlesInst;

    private float _currentHealth;

    private void Start()
    {
        _currentHealth = _maxHealth;
    }
    public void Damage(float damageAmount)
    {
        //damage the enemy
        _currentHealth -= damageAmount;

        //damage particles
        SpawnParticles();

        if (_currentHealth <= 0)
        {
            Die();
        }
        
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private void SpawnParticles()
    {
        _damageParticlesInst = Instantiate(_damageParticles, transform.position, Quaternion.identity);
    }
}
