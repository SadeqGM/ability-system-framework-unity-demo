using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace UltimateArcadeShooter
{
    public class Pickup : MonoBehaviour
    {
        public GameObject m_ScoreParticle;
        bool picked = false;
        public float m_PickRadius = 8;


        PlayerItemReciever playerItemReciever;

        [Space]
        public string m_ItemType = "Cash";
        public int m_ItemCount = 1;

        public bool m_CanPick = false;
        // Start is called before the first frame update
        void Start()
        {
            m_CanPick = false;
            Invoke("AllowPick", .5f);
        }

        // Update is called once per frame
        void Update()
        {
            //CheckPickup();
        }

        

        public bool TryPickup(PlayerItemReciever itemReciever)
        {
            if (picked ) return false;

            playerItemReciever = itemReciever;
            picked = true;
            StartCoroutine(Co_Pull());
            return true;
        }

        public virtual void HandlePickupComplete()
        {
            if (playerItemReciever == null) return;

            CreatePickParticle();
            playerItemReciever.HandleItemRecieved(this);
            Destroy(gameObject);
        }

        IEnumerator Co_Pull()
        {
            Vector3 startPos = transform.position;
            float lerp = 0;
            while (lerp <= 1)
            {
                transform.position = Vector3.Lerp(startPos, playerItemReciever.transform.position + new Vector3(0, .5f, 0), lerp);
                lerp += 5 * Time.deltaTime;
                yield return null;
            }
            transform.position = playerItemReciever.transform.position + new Vector3(0, 0.5f, 0);


            HandlePickupComplete();

        }

        public void CreatePickParticle()
        {
            GameObject obj = Instantiate(m_ScoreParticle, playerItemReciever.transform.position+new Vector3(0,1,0),Quaternion.identity);
            obj.transform.SetParent(playerItemReciever.transform,true);
            Destroy(obj, 5);
        }

        private void AllowPick()
        {
            m_CanPick = true;
        }
    }
}
