using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIAnimationControl : MonoBehaviour
{
    public static UIAnimationControl Main;

    void Awake()
    {
        Main = this;
    }
    public static void Move(Transform targetTransform, Vector3 start, Vector3 end, float time)
    {
        Main.StartCoroutine(Co_Move(targetTransform, start, end, time));
    }


    static IEnumerator Co_Move(Transform targetTransform, Vector3 start, Vector3 end, float time)
    {
        float lerp = 0;
        float speed = 1f / time;

        while (true)
        {
            targetTransform.localPosition = Vector3.Lerp(start, end, lerp);
            lerp += speed * Time.deltaTime;
            if (lerp >= 1)
                break;
            yield return null;
        }
        targetTransform.localPosition = end;
    }

    public static void FadeImage(Image uiImage, float start, float end, float time)
    {
        Main.StartCoroutine(Co_FadeImage(uiImage, start, end, time));
    }

    static IEnumerator Co_FadeImage(Image uiImage, float start, float end, float time)
    {
        float lerp = 0;
        float speed = 1f / time;

        Color color = uiImage.color;

        while (true)
        {
            color.a = Mathf.Lerp(start, end, lerp);
            uiImage.color = color;
            lerp += speed * Time.deltaTime;
            if (lerp >= 1)
                break;
            yield return null;
        }
        color.a = end;
        uiImage.color = color;
    }

    public static void Scale(Transform targetTransform,float start,float end, float time)
    {
        Main.StartCoroutine(Co_Scale(targetTransform, start, end, time));
    }

    static IEnumerator Co_Scale(Transform targetTransform, float start, float end, float time)
    {
        float lerp = 0;
        float speed = 1f / time;
        Vector3 startVec = start * Vector3.one;
        Vector3 endVec = end * Vector3.one;
        while (true)
        {
            targetTransform.localScale = Vector3.Lerp(startVec, endVec, lerp);
            lerp += speed * Time.deltaTime;
            if (lerp >= 1)
                break;
            yield return null;
        }
        targetTransform.localScale = endVec;
    }
}
