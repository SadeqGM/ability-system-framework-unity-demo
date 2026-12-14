using UltimateArcadeShooter;
using UnityEngine;

public class ItemDrop : MonoBehaviour
{
    public GameObject[] m_DropItemPrefabs;
    public Transform m_DropPoint;
    public int m_ItemDropCount = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
      if (  TryGetComponent(out Health health))
        {
            health.OnDie += HandleDead;
        }
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public virtual void HandleDead(DamageEvent damage)
    {
        DropItem();
    }

    public virtual void DropItem()
    {
        if (m_DropItemPrefabs == null || m_DropItemPrefabs.Length == 0)
            return;

        Vector3 pos = transform.position;
        if (m_DropPoint!=null)
        {
            pos = m_DropPoint.position;
        }

        for (int i = 0; i < m_ItemDropCount; i++)
        {
            GameObject obj1 = Instantiate(m_DropItemPrefabs[0], pos,Quaternion.identity);
            obj1.GetComponent<Rigidbody>().linearVelocity = new Vector3(Random.Range(-5, 5), Random.Range(10, 20), Random.Range(-5, 5));
            //obj1.GetComponent<Rigidbody>().angularVelocity = new Vector3(Random.Range(-20, 20), Random.Range(-20, 20), Random.Range(-20, 20));
        }
    }
}
