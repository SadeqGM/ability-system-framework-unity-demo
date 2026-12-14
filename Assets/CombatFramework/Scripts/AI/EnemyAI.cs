
using UnityEngine;
namespace AndroidShooter
{
    public abstract class EnemyAI : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] protected Transform target;

        [Header("AI Settings")]
        [SerializeField] protected float decisionInterval = 0.1f;
        [SerializeField] protected float initDecisionDelay = 1f;

        protected EnemyController controller;
        protected EnemyMovement movement;
        //protected EnemyAttack attack;

        private float nextDecisionTime;

        public Transform Target => target;

        public bool HasTarget => target != null;

        public virtual void Initialize(EnemyController owner)
        {
            controller = owner;

            movement = owner.Movement;
            //attack = owner.Attack;

            nextDecisionTime = Time.time + initDecisionDelay;

            OnInitialize();
        }

        protected virtual void Start()
        {

        }

        protected virtual void Update()
        {
            
            if (controller == null || !controller.IsAlive)
                return;

            

            if (Time.time < nextDecisionTime)
                return;

            nextDecisionTime = Time.time + decisionInterval;

            UpdateBehavior();
        }

        /// <summary>
        /// Called once when the enemy is initialized or respawned.
        /// Override for enemy-specific initialization.
        /// </summary>
        protected virtual void OnInitialize()
        {
        }

        /// <summary>
        /// Implement enemy-specific decision making here.
        /// Called at the configured decision interval.
        /// </summary>
        protected abstract void UpdateBehavior();

        public virtual void SetTarget(Transform newTarget)
        {
            target = newTarget;
        }

        protected virtual void ClearTarget()
        {
            target = null;
        }

        public virtual void SetEnabled(bool value)
        {
            enabled = value;
        }

        protected virtual void OnDisable()
        {
            movement?.Stop();
            //attack?.StopAttack();
        }
    }
}