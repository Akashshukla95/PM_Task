using UnityEngine;
using TMPro;
using System.Collections;

public class TextFadeOut : MonoBehaviour
{
    [Header("Timing")]
    public float visibleDuration = 5f;
    public float fadeDuration = 1.5f;

    private TMP_Text text;

    void Awake()
    {
        text = GetComponent<TMP_Text>();
    }

    void Start()
    {
        StartCoroutine(FadeOutRoutine());
    }

    IEnumerator FadeOutRoutine()
    {
        Color color = text.color;
        color.a = 1f;
        text.color = color;
        yield return new WaitForSeconds(visibleDuration);
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.deltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);

            color.a = alpha;
            text.color = color;

            yield return null;
        }
        color.a = 0f;
        text.color = color;
    }
}
