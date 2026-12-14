using System.Collections;
using UnityEngine;

public class TimeScaleControl : MonoBehaviour
{
    public static TimeScaleControl m_Main;
    [HideInInspector] public bool m_IsInSlowMotion = false;
    private void Awake()
    {
        m_Main = this; 
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartSlowMotion(float scale=.5f, float time=1)
    {
        //if (m_IsInSlowMotion) return; 
        StopAllCoroutines();
        StartCoroutine(Co_StartSlowMotion(scale, time));
    }

    IEnumerator Co_StartSlowMotion(float scale = .5f, float time = 1)
    {
        float realTime = time * scale;
        m_IsInSlowMotion = true;
        Time.timeScale = scale;
        yield return new WaitForSeconds(realTime);
        Time.timeScale = 1;
        m_IsInSlowMotion = false;
    }
}
