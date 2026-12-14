using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class WorldLifeBar : MonoBehaviour
{
    public Image m_LifeBar;
    public Image m_LifeBarGlow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_LifeBar.fillAmount = 1;
        m_LifeBarGlow.fillAmount = 1;
        m_LifeBarGlow.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateHealth(float percent)
    {
        if (!gameObject.activeSelf) return;

        m_LifeBar.fillAmount = percent;
        m_LifeBarGlow.fillAmount = percent;
        StopAllCoroutines();
        StartCoroutine(CoShake());
    }

    IEnumerator CoShake()
    {
        m_LifeBarGlow.gameObject.SetActive(true);
        yield return new WaitForSeconds(.2f);
        m_LifeBarGlow.gameObject.SetActive(false);
    }
}
