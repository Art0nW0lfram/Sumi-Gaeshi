using UnityEngine;
using UnityEngine.Rendering.Universal;
using System.Collections;

public class AtmosphereChanger : MonoBehaviour
{
    [Header("Ce culoare vrei sa aiba lumina AICI?")]
    public Color targetColor = Color.white;

    [Header("Setări Tranziție")]
    public float fadeDuration = 2.0f;

    [Header("Referinta la Soare")]
    public Light2D globalLight;

    private static Coroutine activeFadeCoroutine;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (globalLight != null)
            {
                StartCoroutine(FadeLightRoutine());
            }
        }
    }

    IEnumerator FadeLightRoutine()
    {
        float timer = 0f;
        Color startColor = globalLight.color;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;

            float progress = timer / fadeDuration;

            globalLight.color = Color.Lerp(startColor, targetColor, progress);

            yield return null;
        }

        globalLight.color = targetColor;
    }
}