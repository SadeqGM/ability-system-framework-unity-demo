using System;
using UltimateArcadeShooter;
using UnityEngine;

public class Health : MonoBehaviour, IDamageable
{
    public float maxHealth = 100f;
    [HideInInspector] public float currentHealth;

    public event Action<DamageEvent> OnDie;
    public event Action<DamageEvent> OnDamaged;
    public event Action<float> OnUpdateHealth;

    [HideInInspector] public float DamagePercent = 0;
    [HideInInspector] public bool IsDead = false;

    public bool DestroyOnDeath = false;
    public GameObject DestroyFX;
    private void Awake()
    {
        currentHealth = maxHealth;
        IsDead = false;
        DamagePercent = 1;
    }

    private void Start()
    {
        WorldLifeBar bar = GetComponentInChildren<WorldLifeBar>();
        if (bar != null)
        {
            OnUpdateHealth += bar.UpdateHealth;
        }
    }

    public void ApplyDamage(float amount)
    {
        if (IsDead) return;

        DamageEvent damageEvent = new DamageEvent(amount, Vector3.forward, 1, 1);
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            Die(damageEvent);
        }
        UpdateHealth();
        OnDamaged?.Invoke(damageEvent);
        OnUpdateHealth?.Invoke(DamagePercent);
    }

    public void ApplyHeal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        UpdateHealth();
        OnUpdateHealth?.Invoke(DamagePercent);
    }

    public void UpdateHealth()
    {
        DamagePercent = currentHealth / maxHealth;
    }

    public void TakeDamage(float amount, GameObject source)
    {
        ApplyDamage(amount);
    }
    private void Die(DamageEvent lastDamage)
    {
        IsDead = true;
        OnDie?.Invoke(lastDamage);
        Debug.Log($"{gameObject.name} died");

        if (DestroyOnDeath)
        {
            CreateDestroyFX();
            Destroy(gameObject);
        }
    }

    public void CreateDestroyFX()
    {
        if (DestroyFX == null) return;
        GameObject fx = Instantiate(DestroyFX, transform.position,Quaternion.identity);
        Destroy(fx, 4);
    }
}
