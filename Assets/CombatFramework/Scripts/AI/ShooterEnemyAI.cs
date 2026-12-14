
using UnityEngine;

namespace AndroidShooter
{
    public class ShooterEnemyAI : EnemyAI
    {
        [Header("Shooter Settings")]
        [Min(0f)]
        [SerializeField] private float preferredRange = 6f;

        [Min(0f)]
        [SerializeField] private float rangeTolerance = 1f;

        [Min(0f)]
        [SerializeField] private float attackRange = 9f;

        [Min(0f)]
        [SerializeField] private float retreatDistance = 3f;

        [Header("Strafing")]
        [SerializeField] private bool enableStrafing = true;
        [Min(0f)]
        [SerializeField] private float strafeDistance = 3f;
        [Min(0.1f)]
        [SerializeField] private float strafeInterval = 3f;
        [Min(0f)]
        [SerializeField] private float strafeChance = 0.7f;

        [Header("Enemy Separation")]
        [SerializeField] private bool enableSeparation = true;
        [Min(0f)]
        [SerializeField] private float separationRadius = 2f;
        [Min(0f)]
        [SerializeField] private float separationStrength = 2f;
        [SerializeField] private LayerMask enemyLayer;

        private float strafeTimer;
        private Vector3 strafeDirection;

        protected override void UpdateBehavior()
        {
            if (target == null)
            {
                movement.StopMoving();
                return;
            }

            Vector3 direction = target.position - transform.position;
            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance > preferredRange + rangeTolerance)
            {
                movement.Follow(target);
                strafeTimer = 0f;
            }
            else if (distance < preferredRange - rangeTolerance)
            {
                Vector3 retreatDirection = -direction.normalized;

                Vector3 retreatPosition =
                    transform.position + retreatDirection * retreatDistance;

                movement.MoveTo(retreatPosition);
                strafeTimer = 0f;
            }
            else
            {
                UpdateStrafing(direction);
            }

            // Keep enemies from stacking together.
            if (enableSeparation)
            {
                ApplySeparation();
            }

            movement.Face(direction);

            if (distance <= attackRange)
            {
                TryAttack();
            }
        }

        private void UpdateStrafing(Vector3 targetDirection)
        {
            if (!enableStrafing)
            {
                movement.StopMoving();
                return;
            }

            strafeTimer -= Time.deltaTime;

            if (strafeTimer <= 0f)
            {
                strafeTimer = strafeInterval;

                // Randomly decide whether to strafe.
                if (Random.value <= strafeChance)
                {
                    float side = Random.value > 0.5f ? 1f : -1f;

                    Vector3 right =
                        Vector3.Cross(Vector3.up, targetDirection.normalized);

                    strafeDirection = right * side;
                }
                else
                {
                    strafeDirection = Vector3.zero;
                }
            }

            if (strafeDirection.sqrMagnitude > 0.01f)
            {
                Vector3 strafePosition =
                    transform.position + strafeDirection * strafeDistance;

                movement.MoveTo(strafePosition);
            }
            else
            {
                movement.StopMoving();
            }
        }

        private void ApplySeparation()
        {
            Collider[] nearbyEnemies = Physics.OverlapSphere(
                transform.position,
                separationRadius,
                enemyLayer
            );

            Vector3 separation = Vector3.zero;
            int count = 0;

            foreach (Collider enemy in nearbyEnemies)
            {
                if (enemy.transform == transform ||
                    enemy.transform.IsChildOf(transform))
                    continue;

                Vector3 away =
                    transform.position - enemy.transform.position;

                away.y = 0f;

                float distance = away.magnitude;

                if (distance > 0.01f)
                {
                    separation += away.normalized / distance;
                    count++;
                }
            }

            if (count == 0)
                return;

            separation /= count;

            Vector3 repositionPosition =
                transform.position +
                separation.normalized * separationStrength;

            movement.CombineMoveTo(repositionPosition);
        }

        protected void TryAttack()
        {
            Vector3 direction = target.position - transform.position;
            direction.y = 0f;
            direction.Normalize();

            TargetingController targetingController =
                GetComponent<TargetingController>();

            targetingController.UpdateInput(
                new TargetingInputContext(
                    target.position,
                    direction,
                    target.gameObject
                )
            );

            AbilityController abilityController =
                GetComponent<AbilityController>();

            abilityController.ConfirmTargetAndExecute();
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, separationRadius);
        }
    }
}
