
using AndroidShooter;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class EnemySpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;

    [Header("Spawn Settings")]
    [SerializeField] private float activationDistance = 10f;
    [SerializeField] private GameObject[] enemyPrefabs;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject spawnFX;

    [Header("Events")]
    public  UnityEvent AllEnemiesDead;

    private readonly List<Health> spawnedEnemies = new();

    private bool hasSpawned;
    private bool allEnemiesDeadInvoked;

    private int enemyCount = 0;

    private void Update()
    {
        if (hasSpawned || player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance <= activationDistance)
            SpawnEnemies();
    }

    private void SpawnEnemies()
    {
        if (hasSpawned)
            return;

        hasSpawned = true;

        int count = Mathf.Min(
            enemyPrefabs.Length,
            spawnPoints.Length
        );

        for (int i = 0; i < count; i++)
        {
            if (enemyPrefabs[i] == null || spawnPoints[i] == null)
                continue;

            Transform spawnPoint = spawnPoints[i];

            Vector3 direction = player.position - spawnPoint.position;
            direction.y = 0;
            Quaternion rotation = Quaternion.LookRotation(direction);

            // Spawn FX
            if (spawnFX != null)
            {
                Instantiate(
                    spawnFX,
                    spawnPoint.position,
                    rotation
                );
            }

            // Spawn enemy
            GameObject enemy = Instantiate(
                enemyPrefabs[i],
                spawnPoint.position,
                rotation
            );
            Health enemyHealth = enemy.GetComponent<Health>();

            if (enemyHealth == null)
            {
                Debug.LogWarning(
                    $"Enemy {enemy.name} has no EnemyHealth component.",
                    enemy
                );

                continue;
            }

            enemyHealth.OnDie += HandleEnemyDeath;
            spawnedEnemies.Add(enemyHealth);
        }

        enemyCount = spawnedEnemies.Count;
        CheckAllEnemiesDead();
    }

    private void HandleEnemyDeath(DamageEvent damageEvent)
    {
        enemyCount--;
        CheckAllEnemiesDead();
    }

    private void CheckAllEnemiesDead()
    {
        

        if (allEnemiesDeadInvoked)
            return;

        if (enemyCount > 0)
            return;

        Debug.Log("All Enemy Dead");
        allEnemiesDeadInvoked = true;
        AllEnemiesDead?.Invoke();
    }

    private void OnDestroy()
    {
        foreach (Health enemy in spawnedEnemies)
        {
            if (enemy != null)
                enemy.OnDie -= HandleEnemyDeath;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Activation distance
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, activationDistance);

        // Spawn points and connecting lines
        if (spawnPoints == null)
            return;

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            Transform point = spawnPoints[i];

            if (point == null)
                continue;

            Gizmos.color = Color.cyan;

            Gizmos.DrawLine(
                transform.position,
                point.position
            );

            Gizmos.DrawWireSphere(point.position, 0.3f);

            // Direction indicator
            Gizmos.DrawRay(
                point.position,
                point.forward * 0.75f
            );
        }
    }
}
