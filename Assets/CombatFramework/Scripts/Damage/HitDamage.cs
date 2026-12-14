using UltimateArcadeShooter;
using UnityEngine;

public class HitDamage : MonoBehaviour
{
    public float m_Damage;
    public float m_OverlapRadius = 1;
    public LayerMask m_LayerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DoOverlapDamage()
    {
        DoOverlapDamage(m_Damage);
    }
    public void DoOverlapDamage(float damageAmount)
    {
        Collider[] colls = Physics.OverlapSphere(transform.position, m_OverlapRadius, m_LayerMask);

        if (colls.Length > 0)
        {
            foreach (Collider coll in colls) 
            {
                //if (coll.gameObject.TryGetComponent(out DamageControl damage))
                //{
                //    Vector3 dir = coll.transform.position - transform.position;
                //    dir.y = 0;
                //    dir.Normalize();
                //    damage.ApplyDamage(damageAmount, dir, 1);
                //}
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.gameObject.tag=="Player")
        {
            //if (collision.collider.gameObject.TryGetComponent(out DamageControl damage))
            //{
            //    damage.ApplyDamage(10, Vector3.forward, 1);
            //}
        }
    }
}
