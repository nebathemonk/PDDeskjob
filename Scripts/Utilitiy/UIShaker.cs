using System.Collections;
using UnityEngine;

public class UIShaker : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector3 originalPosition;
    private Coroutine shakeCoroutine;

    void Awake()
    {
        // Cache the RectTransform and its base anchor position
        rectTransform = GetComponent<RectTransform>();
        originalPosition = rectTransform.anchoredPosition;
    }

    private void Start()
    {
        originalPosition = rectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
        originalPosition = rectTransform.anchoredPosition;

    }

    // Call this public function from buttons, damage events, etc.
    public void TriggerShake(float duration = 0.5f, float strength = 2f)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, strength));
    }

    private IEnumerator ShakeRoutine(float duration, float strength)
    {
        float elapsedTime = 0f;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            // Optional: Linearly decay the strength over time
            float currentStrength = Mathf.Lerp(strength, 0, elapsedTime / duration);

            // Generate a random offset inside a unit circle
            Vector2 randomOffset = Random.insideUnitCircle * currentStrength;

            // Apply to the UI anchored position
            rectTransform.anchoredPosition = originalPosition + (Vector3)randomOffset;

            yield return null;
        }

        // Always reset back to the exact initial position
        rectTransform.anchoredPosition = originalPosition;
    }
}