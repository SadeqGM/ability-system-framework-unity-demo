using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
namespace UltimateArcadeShooter
{
    public class PlayerControl : MonoBehaviour
    {

        [HideInInspector]
        public GameObject m_PlayerCharacter;


        [HideInInspector]
        public bool m_IsDead = false;


        
        [HideInInspector]
        public Transform m_SpawnPoint;

        [HideInInspector]
        public Vector3 LastDeathPosition;


        public static PlayerControl m_Main;

        public GameObject m_PlayerPrefab;

        public GameplayCamera m_GameplayCamera;
        void Awake()
        {
            m_Main = this;
        }

        void Start()
        {
            Respawn();
        }

        // Update is called once per frame
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.H))
            {
                if (m_PlayerCharacter.TryGetComponent(out Health health))
                {
                    health.TakeDamage(1, gameObject);
                }
            }
        }

        public void HandlePlayerDamage(DamageEvent damageEvent)
        {
            GameEventsSystem.CallPlayerDamaged(damageEvent);
        }

        public void HandlePlayerDead(DamageEvent damageEvent)
        {
            m_IsDead = true;
            PlayerCameraControl.Instance.SetDeadCamera();
            GameEventsSystem.CallPlayerDead();
        }


        public void Kill()
        {
            m_IsDead = true;

        }


        public void EnablePlayer(bool enable)
        {
            m_PlayerCharacter.SetActive(enable);
        }
        public void Respawn()
        {
            Vector3 position = m_SpawnPoint.position + new Vector3(0, .1f, 0);
            m_PlayerCharacter = Instantiate(m_PlayerPrefab, position,Quaternion.identity);

            m_PlayerCharacter.GetComponent<CharacterController>().enabled = false;
            //m_PlayerCharacter.transform.position =;
            //m_PlayerCharacter.GetComponent<CharacterController>().enabled = true;


            m_GameplayCamera.targetTransform = m_PlayerCharacter.transform;

            if (m_PlayerCharacter.TryGetComponent(out Health health))
            {
                health.OnDamaged += HandlePlayerDamage;
                health.OnDie += HandlePlayerDead;
                health.OnUpdateHealth += HandleHealthChanged;
            }
        }

        public void HandleHealthChanged(float percent)
        {
            GameEventsSystem.OnPlayerHealthChanged?.Invoke(percent);
        }
        public void FindSpawnPoint()
        {

        }


    }
}