using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DayNightLighting : MonoBehaviour
{
    [SerializeField] private GameManager gameManager;
    [SerializeField] private Light2D globalLight;

    [SerializeField] private Light2D playerLight;
    [SerializeField] private float playerLightIntensity = 0.8f;

    [Header("Colors")]
    [SerializeField] private Color dayColor = Color.white;
    [SerializeField] private Color nightColor = new Color(0.35f, 0.4f, 0.7f);
    [SerializeField] private float dayIntensity = 1f;
    [SerializeField] private float nightIntensity = 0.25f;
    [SerializeField] private float fadeDuration = 2f;

    [Header("Sunrise (victory)")]
    [SerializeField] private Color sunriseColor = new Color(1f, 0.68f, 0.55f);
    [SerializeField] private float sunriseIntensity = 0.7f;
    [SerializeField] private float sunriseDuration = 4f;

    private void OnEnable()
    {
        gameManager.DayStarted += HandleDayStarted;
        gameManager.NightStarted += HandleNightStarted;
        gameManager.GameWon += HandleGameWon;
    }

    private void OnDisable()
    {
        gameManager.DayStarted -= HandleDayStarted;
        gameManager.NightStarted -= HandleNightStarted;
        gameManager.GameWon -= HandleGameWon;
    }

    private void HandleDayStarted(int day)
    {
        FadeTo(dayColor, dayIntensity, 0f);
    }

    private void HandleGameWon()
    {
        FadeTo(sunriseColor, sunriseIntensity, 0f, sunriseDuration);
    }

    private void HandleNightStarted(int night)
    {
        FadeTo(nightColor, nightIntensity, playerLightIntensity);
    }

    private void FadeTo(Color targetColor, float targetIntensity, float targetPlayerLight)
    {
        FadeTo(targetColor, targetIntensity, targetPlayerLight, fadeDuration);
    }

    private void FadeTo(Color targetColor, float targetIntensity, float targetPlayerLight, float duration)
    {
        StopAllCoroutines();
        StartCoroutine(Fade(targetColor, targetIntensity, targetPlayerLight, duration));
    }

    private IEnumerator Fade(Color targetColor, float targetIntensity, float targetPlayerLight, float duration)
    {
        Color startColor = globalLight.color;
        float startIntensity = globalLight.intensity;
        float startPlayerLight = playerLight.intensity;
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / duration;
            globalLight.color = Color.Lerp(startColor, targetColor, t);
            globalLight.intensity = Mathf.Lerp(startIntensity, targetIntensity, t);
            playerLight.intensity = Mathf.Lerp(startPlayerLight, targetPlayerLight, t);
            yield return null;
        }
    }
}