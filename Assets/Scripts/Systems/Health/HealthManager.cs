using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections; 
using System.Collections.Generic;

public class HealthManager : MonoBehaviour, IHealthManager
{
    [SerializeField] HealthConfig config;
    [SerializeField] VoidEvent onHealthChangedEvent;
    [SerializeField] VoidEvent onPlayerDiedEvent;

    public int CurrentHealth { get; private set; }
    public int MaxHealth    => config != null ? config.maxHealth : 3;

    bool isInvincible = false;
    float invincibleTimer = 0f;

    void OnEnable()
    {
        CurrentHealth = config != null ? config.startingHealth : MaxHealth;
        RaiseHealthChanged();
    }

    public void TakeDamage(int amount)
    {
        if (amount <= 0) return;
        if (CurrentHealth <= 0) return;

        CurrentHealth -= amount;
        if (CurrentHealth < 0) CurrentHealth = 0;

        RaiseHealthChanged();

        if (CurrentHealth == 0)
        {
            onPlayerDiedEvent?.Raise();
        }
    }

    void RaiseHealthChanged()
    {
        onHealthChangedEvent?.Raise();
    }
}