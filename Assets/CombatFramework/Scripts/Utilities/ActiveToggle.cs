using UnityEngine;

public class ActiveToggle : MonoBehaviour
{
    public bool m_StartActive = true;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(m_StartActive);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
