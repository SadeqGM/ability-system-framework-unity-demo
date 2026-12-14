using System.Collections;
using System.Collections.Generic;
using UltimateArcadeShooter;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    public bool m_AllowPlayer = true;
    public bool m_AllowBot = false;

    [HideInInspector]
    public bool m_Spawned=false;
    // Start is called before the first frame update
    void Start()
    {
        //if (GameControl.m_Current!=null)
        //{
        //    if (m_AllowPlayer)
        //    {
        //        if (GameControl.m_Current.m_PlayerControlPrefab != null) 
        //        {
        //            GameObject obj = Instantiate(GameControl.m_Current.m_PlayerControlPrefab);
        //            obj.GetComponent<PlayerControl>().m_SpawnPoint = transform;
        //        }
        //    }
        //}
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
