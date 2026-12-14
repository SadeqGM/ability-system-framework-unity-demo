using UltimateArcadeShooter;
using UnityEngine;

public class PlayerItemReciever : MonoBehaviour
{
    public float OverlapRadius = 4;
    public LayerMask ItemLayerMask;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, OverlapRadius, ItemLayerMask);
        foreach (Collider col in hits)
        {
            Pickup pickup = col.gameObject.GetComponent<Pickup>();
            if (pickup != null)
            {
                if (pickup.TryPickup(this))
                    return;
            }
        }
    }

    public void HandleItemRecieved(Pickup pickup)
    {
        if (TryGetComponent(out Health health))
        {
            health.ApplyHeal(pickup.m_ItemCount);
        }
    }
}
