using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateArcadeShooter
{
    public class HitGlowControl : MonoBehaviour
    {
        public Renderer[] m_MainRenderers;
        [HideInInspector]
        public Material m_OriginalMat;
        public Material m_GlowMaterial;
        // Start is called before the first frame update
        void Start()
        {
            if (m_MainRenderers != null && m_MainRenderers.Length > 0)
            {
                m_OriginalMat = m_MainRenderers[0].material;
            }
        }

        private void OnEnable()
        {
            if (TryGetComponent(out Health damage))
            {
                damage.OnDamaged += StartGlow;
            }
        }

        private void OnDisable()
        {
            if (TryGetComponent(out Health damage))
            {
                damage.OnDamaged -= StartGlow;
            }
        }
        // Update is called once per frame
        void Update()
        {

        }

        public void SetOriginal()
        {
            foreach (var renderer in m_MainRenderers)
            {
                renderer.material = m_OriginalMat;
            }

        }

        public void SetGlow()
        {
            foreach (var renderer in m_MainRenderers)
            {
                renderer.material = m_GlowMaterial;
            }
        }

        public void StartGlow(DamageEvent damage)
        {
            StopAllCoroutines();
            StartCoroutine(Co_HitGlow());
        }

        public IEnumerator Co_HitGlow()
        {
            SetGlow();
            yield return new WaitForSeconds(.2f);
            SetOriginal();
        }
    }
}