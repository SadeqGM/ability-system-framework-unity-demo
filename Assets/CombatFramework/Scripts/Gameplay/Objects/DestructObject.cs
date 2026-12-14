using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateArcadeShooter
{
    public class DestructObject : MonoBehaviour
    {

        public GameObject m_DestroyPrefab;

        [HideInInspector]
        public bool m_IsDead = false;
        // Use this for initialization
        void Start()
        {
            m_IsDead = false;
        }

        private void OnEnable()
        {
            //if (TryGetComponent(out DamageControl damage))
            //{
            //    damage.OnDead += HandleDeath;
            //}
        }

        private void OnDisable()
        {
            //if (TryGetComponent(out DamageControl damage))
            //{
            //    damage.OnDead -= HandleDeath;
            //}
        }

        // Update is called once per frame

        public void HandleDeath(DamageEvent damage)
        {
           CreateDestroyedObject();
            Destroy(gameObject);
        }

        void CreateDestroyedObject()
        {
            if (m_DestroyPrefab == null) return;
            GameObject obj = Instantiate(m_DestroyPrefab, transform.position, transform.rotation);
            Destroy(obj, 5);
            //Rigidbody[] bodies = obj.GetComponentsInChildren<Rigidbody>();
            //foreach (Rigidbody b in bodies)
            //{
            //    b.AddForce(MyDamageControl.LastDamageDirection * 20, ForceMode.VelocityChange);
            //}

        }

    }
}