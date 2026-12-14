
using System;
using UnityEngine;
namespace AndroidShooter
{
    [DisallowMultipleComponent]
    public class EnemyController : BaseCharacter
    {
        private EnemyAI ai;
        private EnemyMovement movement;
        //private EnemyAttack attack;
        private Health enemyHealth;
        private EnemyDeath enemyDeath;
        private bool isAlive;
        private bool isInitialized;

        [SerializeField] private Transform castPoint;
        public override Transform CastPoint => castPoint;
        // Properties
        public bool IsAlive => isAlive;
        public bool IsInitialized => isInitialized;


        public EnemyAI AI => ai;
        public EnemyMovement Movement => movement;
        //public EnemyAttack Attack => attack;

        private void Awake()
        {
            CacheComponents();
        }

        private void Start()
        {
            Initialize();

            Debug.Log("Enemy Update");

            PlayerCharacter playerCharacter = PlayerCharacter.Instance;
            if (ai!=null)
                ai.SetTarget(playerCharacter.transform);
        }

        private void CacheComponents()
        {
            if (ai == null)
                ai = GetComponent<EnemyAI>();

            if (movement == null)
                movement = GetComponent<EnemyMovement>();

            //if (attack == null)
                //attack = GetComponent<EnemyAttack>();

            if (enemyHealth == null)
                enemyHealth = GetComponent<Health>();

            if (enemyDeath == null)
                enemyDeath = GetComponent<EnemyDeath>();

            enemyHealth.OnDie += Die;
        }

        /// <summary>
        /// Initializes or resets the enemy.
        /// Call this after spawning or retrieving the enemy from a pool.
        /// </summary>
        public void Initialize()
        {
            CacheComponents();

            if (!ValidateComponents())
                return;

            isAlive = true;
            isInitialized = true;

            // Enable AI in case this enemy was previously killed.
            ai.enabled = true;

            // Initialize AI with its owner.
            ai.Initialize(this);

        }


        /// <summary>
        /// Handles enemy death.
        /// Does not destroy the GameObject, allowing object pooling.
        /// </summary>
        public void Die(DamageEvent damageEvent)
        {
            if (!isAlive)
                return;

            isAlive = false;

            // Stop enemy decision-making.
            ai.enabled = false;

            // Stop ongoing movement and attacks.
            movement.Stop();
            //attack.StopAttack();

            enemyDeath.Die();

        }

        public void HandleEnemyRemoval()
        {

        }

        public void SetTarget(Transform target)
        {
            ai.SetTarget(target);
        }

        private bool ValidateComponents()
        {
            if (ai == null || movement == null )
            {
                Debug.LogError(
                    $"EnemyController on {gameObject.name} is missing required components.",
                    this
                );

                return false;
            }

            return true;
        }
    }
}