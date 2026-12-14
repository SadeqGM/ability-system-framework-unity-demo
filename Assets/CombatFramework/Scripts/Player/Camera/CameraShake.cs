using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateArcadeShooter
{
    public class CameraShake : MonoBehaviour
    {
        private float m_ShakeTimer;
        private float m_ShakeArc;
        private float m_ShakeRadius = 1;
        private Vector3 m_ShakeOffset;

        public bool m_InShotShake;
        public float m_ShotShakeLerp = 0;
        public AnimationCurve m_ShotShakeCurve;

        public static CameraShake m_Main;

        private void Awake()
        {
            m_Main = this;
        }


        // Update is called once per frame
        void Update()
        {
            m_ShakeTimer -= Time.deltaTime;
            //ShakeArc += 100 * Time.deltaTime;

            if (m_ShakeTimer <= 0)
                m_ShakeTimer = 0;

            m_ShakeOffset = Vector3.zero;
            float shakeSin = Mathf.Cos(30 * Time.time) * Mathf.Clamp(m_ShakeTimer, 0, 0.5f);
            float shakeCos = Mathf.Sin(50 * Time.time) * Mathf.Clamp(m_ShakeTimer, 0, 0.5f);
            m_ShakeOffset = new Vector3(m_ShakeRadius * shakeCos, m_ShakeRadius * shakeSin, 0);

            Vector3 speedShake = new Vector3(.05f * Mathf.Sin(10 * Time.time), .01f * Mathf.Cos(20 * Time.time), 0);

            Vector3 shotShakeOffset = Vector3.zero;
            float shotShakeAngle = 0;
            if (m_InShotShake)
            {
                m_ShotShakeLerp += 3*Time.deltaTime;
                shotShakeOffset = new Vector3(0, 0, -.1f*m_ShotShakeCurve.Evaluate(m_ShotShakeLerp));
                shotShakeAngle = -.3f * m_ShotShakeCurve.Evaluate(m_ShotShakeLerp);
                if (m_ShotShakeLerp>=1)
                {
                    m_InShotShake = false;
                    m_ShotShakeLerp = 0;
                }
            }


            transform.localPosition = m_ShakeOffset+ shotShakeOffset;
            transform.localRotation = Quaternion.Euler(shotShakeAngle, 0, 0);
        }

        public void StartShake(float t, float r)
        {
            if (m_ShakeTimer == 0 || m_ShakeRadius < r)
                m_ShakeRadius = r;

            m_ShakeTimer = t;
        }

        public void StartShotShake()
        {
            m_InShotShake= true;
            m_ShotShakeLerp = 0;
        }
    }
}