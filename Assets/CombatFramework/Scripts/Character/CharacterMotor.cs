using UnityEngine;
namespace AndroidShooter
{
    [RequireComponent(typeof(CharacterController))]
    public class CharacterMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField] private float m_MoveSpeed = 5f;
        [SerializeField] private float m_Acceleration = 20f;
        [SerializeField] private float m_Deceleration = 20f;
        [SerializeField] private float m_RotationSpeed = 720f;

        [Header("Gravity")]
        [SerializeField] private float m_Gravity = -20f;
        [SerializeField] private float m_GroundedForce = -2f;

        //[Header("Animation")]
        //[SerializeField] private CharacterAnimationControl animationControl;

        private CharacterController m_CharacterController;

        private Vector3 m_CurrentVelocity;
        private Vector3 m_Velocity;

        private void Awake()
        {
            m_CharacterController = GetComponent<CharacterController>();
            //animationControl = GetComponent<CharacterAnimationControl>();
        }

        private void Update()
        {
            //if (animationControl == null) return;
            //animationControl.SetWorldVelocity(m_Velocity);
        }
        public void Move(Vector3 direction)
        {
            direction.y = 0f;

            if (direction.sqrMagnitude > 1f)
                direction.Normalize();

            Vector3 targetVelocity = direction * m_MoveSpeed;

            float acceleration = direction.sqrMagnitude > 0f
                ? m_Acceleration
                : m_Deceleration;

            m_CurrentVelocity = Vector3.MoveTowards(
                m_CurrentVelocity,
                targetVelocity,
                acceleration * Time.deltaTime
            );

            m_Velocity.x = m_CurrentVelocity.x;
            m_Velocity.z = m_CurrentVelocity.z;

            ApplyGravity();

            UpdateRotation(direction);
            m_CharacterController.Move(m_Velocity * Time.deltaTime);
        }


        public void SetRotation(Vector3 direction)
        {
            if (direction.sqrMagnitude < .1f) return;

            direction.y = 0;
            transform.rotation= Quaternion.LookRotation(direction);
        }
        private void UpdateRotation(Vector3 direction)
        {
            if (direction.sqrMagnitude < .1f) return;
            direction.y = 0;
            Quaternion targetRotation =
            Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                m_RotationSpeed * Time.deltaTime
            );
        }

        private void ApplyGravity()
        {
            if (m_CharacterController.isGrounded && m_Velocity.y < 0f)
            {
                m_Velocity.y = m_GroundedForce;
            }
            else
            {
                m_Velocity.y += m_Gravity * Time.deltaTime;
            }
        }



        public Vector3 Velocity => m_Velocity;

        public bool IsGrounded => m_CharacterController.isGrounded;

        public void StopMovement()
        {
            m_CurrentVelocity = Vector3.zero;
            m_Velocity = Vector3.zero;
        }
    }
}