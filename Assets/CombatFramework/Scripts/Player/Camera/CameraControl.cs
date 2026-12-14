using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateArcadeShooter
{
    public class CameraControl : MonoBehaviour
    {

        public static CameraControl m_Current;
        private Vector3 m_InitPosition;

        public Camera m_Camera;
        // Start is called before the first frame update
        void Awake()
        {
            m_Current = this;
        }

        void Start()
        {
            m_InitPosition = transform.position;
        }

        void Update()
        {



        }

        private void FixedUpdate()

        {

        }

    }
}
