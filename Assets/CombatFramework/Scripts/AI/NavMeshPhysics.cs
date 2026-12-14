using UltimateArcadeShooter;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshPhysics : MonoBehaviour
{
    [HideInInspector] public NavMeshAgent m_Agent;

    [HideInInspector] public Vector3 m_Velocity = Vector3.zero;
    private void Awake()
    {
        m_Agent = GetComponent<NavMeshAgent>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    private void OnEnable()
    {
        if (TryGetComponent(out Health damage))
        {
            damage.OnDamaged += ApplyDamageImpulse;
        }
    }

    private void OnDisable()
    {
        if (TryGetComponent(out Health damage))
        {
            damage.OnDamaged += ApplyDamageImpulse;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float friction = 10f;
        m_Velocity -= Time.deltaTime * friction * m_Velocity;


        if ( m_Velocity.magnitude>.05f)
        {
            m_Agent.Move(Time.deltaTime * m_Velocity);
        }
    }

    public void ApplyDamageImpulse(DamageEvent damage)
    {

            //AddImpulse(10*damage.damageForce*damage.direction);
        
    }

    public void AddImpulse(Vector3 impulse)
    {
        m_Velocity += impulse;
    }
}
