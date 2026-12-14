using UnityEngine;
namespace AndroidShooter
{
    [DisallowMultipleComponent]
    public class EnemyMovement : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private CharacterMotor motor;

        [Header("Movement")]
        [Min(0f)]
        [SerializeField] private float stoppingDistance = 0.2f;

        [Min(0f)]
        [SerializeField] private float rotationSpeed = 720f;

        private Vector3 destination;
        private Vector3 facingDirection;

        private Transform followTarget;

        private bool hasDestination;
        private bool isFacingDirection;

        public bool IsMoving { get; private set; }
        public bool HasMotor => motor != null;
        public Vector3 Destination => destination;

        private void Awake()
        {
            if (motor == null)
                motor = GetComponent<CharacterMotor>();
        }

        private void Update()
        {
            if (followTarget != null)
                destination = followTarget.position;

            UpdateMovement();
            UpdateRotation();
        }

        public void MoveTo(Vector3 position)
        {
            followTarget = null;
            destination = position;
            hasDestination = true;
        }

        public void CombineMoveTo(Vector3 position)
        {
            followTarget = null;
            destination = (destination+position)/2f;
            hasDestination = true;
        }

        public void Follow(Transform target)
        {
            if (target == null)
            {
                StopMoving();
                return;
            }

            followTarget = target;
            destination = target.position;
            hasDestination = true;
        }

        /// <summary>
        /// Sets the direction the enemy should face.
        /// This does not issue a movement command.
        /// </summary>
        public void Face(Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude < 0.001f)
                return;

            facingDirection = direction.normalized;
            isFacingDirection = true;
        }

        /// <summary>
        /// Stops movement but preserves the current facing direction.
        /// </summary>
        public void StopMoving()
        {
            followTarget = null;
            hasDestination = false;
            IsMoving = false;

            if (motor != null)
                motor.StopMovement();
        }

        /// <summary>
        /// Stops movement and clears the requested facing direction.
        /// </summary>
        public void Stop()
        {
            StopMoving();
            isFacingDirection = false;
        }

        private void UpdateMovement()
        {
            if (!hasDestination || motor == null)
            {
                IsMoving = false;
                return;
            }

            Vector3 offset = destination - transform.position;
            offset.y = 0f;

            if (offset.sqrMagnitude <= stoppingDistance * stoppingDistance)
            {
                IsMoving = false;
                motor.StopMovement();
                return;
            }

            IsMoving = true;
            motor.Move(offset.normalized);
        }

        private void UpdateRotation()
        {
            Vector3 direction = Vector3.zero;

            if (isFacingDirection)
            {
                direction = facingDirection;
            }
            else if (IsMoving)
            {
                direction = destination - transform.position;
                direction.y = 0f;
            }

            if (direction.sqrMagnitude < 0.001f)
                return;

            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        private void OnDisable()
        {
            if (motor != null)
                motor.StopMovement();

            IsMoving = false;
        }
    }
}