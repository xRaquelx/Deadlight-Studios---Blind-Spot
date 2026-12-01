using UnityEngine;
using System.Collections;

public class BloodEffect : MonoBehaviour
{
    [Header("Blood Images")]
    public CanvasGroup vignette;
    public CanvasGroup smallSplats;
    public CanvasGroup largeSplats;
    public CanvasGroup bloodSmear;

    [Header("Smear Reveal Mask")]
    public RectTransform smearRevealMask;

    [Header("Timing")]
    public float smallSplatDelay = 5f;
    public float largeSplatDelay = 8f;
    public float smearDelay = 15f;
    public float holdDuration = 1.5f;
    public float fadeOutDuration = 1.2f;

    [Header("Impact Animation")]
    public float smallSplatDuration = 0.12f;
    public float largeSplatDuration = 0.12f;
    public float smearDuration = 0.8f;

    [Header("Vignette Pulse")]
    public float pulseSpeed = 2f;
    public float pulseAmount = 0.15f;

    private Coroutine bloodRoutine;
    private Coroutine vignettePulseRoutine;

    private void Start()
    {
        ResetBlood();

        // TESTING ONLY:
        // Remove this line when you want the effect
        // to trigger only when the Jester attacks.
        ShowBlood();
    }

    private void ResetBlood()
    {
        CanvasGroup[] groups =
        {
            vignette, smallSplats, largeSplats, bloodSmear
        };

        foreach (CanvasGroup group in groups)
        {
            if (group == null) continue;

            group.alpha = 0f;
            group.transform.localScale = Vector3.one;
        }

        if (smearRevealMask != null)
        {
            smearRevealMask.localScale =
                new Vector3(0.01f, 0.01f, 1f);
        }
    }

    public void ShowBlood()
    {
        if (bloodRoutine != null)
            StopCoroutine(bloodRoutine);

        bloodRoutine = StartCoroutine(BloodSequence());
        
    }

    private IEnumerator BloodSequence()
    {
        ResetBlood();

        // Vignette appears immediately
        yield return StartCoroutine(FadeIn(vignette, 0.12f));
        vignettePulseRoutine = StartCoroutine(PulseVignette());

        // Start small and large splat timers independently
        StartCoroutine(ShowSplatAfterDelay(
            smallSplats, smallSplatDelay, smallSplatDuration));

        StartCoroutine(ShowSplatAfterDelay(
            largeSplats, largeSplatDelay, largeSplatDuration));

        // Wait until the smear's scheduled appearance time
        yield return new WaitForSeconds(smearDelay);

        // Reveal the smear from bottom-right to top-left
        yield return StartCoroutine(SmearAcrossScreen(smearDuration));

        // Make sure all splats have finished appearing
        float lastSplatEnd = Mathf.Max(
            smallSplatDelay + smallSplatDuration,
            largeSplatDelay + largeSplatDuration
        );

        float remainingTime = lastSplatEnd - smearDelay - smearDuration;

        if (remainingTime > 0f)
            yield return new WaitForSeconds(remainingTime);

        // Keep everything visible
        yield return new WaitForSeconds(holdDuration);

        // Stop the vignette pulsing
        if (vignettePulseRoutine != null)
        {
            StopCoroutine(vignettePulseRoutine);
            vignettePulseRoutine = null;
        }

        // Fade everything away
        yield return StartCoroutine(FadeOutAll());

        ResetBlood();
        bloodRoutine = null;
    }

    private IEnumerator ShowSplatAfterDelay(
        CanvasGroup group, float delay, float duration)
    {
        yield return new WaitForSeconds(delay);

        yield return StartCoroutine(SplatImpact(group, duration));
    }

    private IEnumerator FadeIn(CanvasGroup group, float duration)
    {
        if (group == null) yield break;

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            group.alpha = Mathf.Lerp(
                0f, 1f, timer / duration);

            yield return null;
        }

        group.alpha = 1f;
    }

    private IEnumerator SplatImpact(CanvasGroup group, float duration)
    {
        if (group == null) yield break;

        float timer = 0f;

        group.alpha = 0f;
        group.transform.localScale = Vector3.one * 0.65f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(timer / duration);

            // Quick scale-up with slight overshoot
            float scale = Mathf.Lerp(0.65f, 1.12f, progress);

            if (progress > 0.7f)
            {
                scale = Mathf.Lerp(
                    1.12f, 1f, (progress - 0.7f) / 0.3f);
            }

            group.transform.localScale = Vector3.one * scale;

            // Quickly reveal the blood
            group.alpha = Mathf.Clamp01(progress * 5f);

            yield return null;
        }

        group.alpha = 1f;
        group.transform.localScale = Vector3.one;
    }

    private IEnumerator SmearAcrossScreen(float duration)
    {
        if (bloodSmear == null || smearRevealMask == null)
            yield break;

        // Show the blood image, but keep it hidden by the collapsed mask
        bloodSmear.alpha = 1f;

        smearRevealMask.localScale =
            new Vector3(0.01f, 0.01f, 1f);

        float timer = 0f;

        while (timer < duration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(timer / duration);

            // Smoothly expand the reveal mask
            float easedProgress =
                Mathf.SmoothStep(0f, 1f, progress);

            smearRevealMask.localScale = new Vector3(
                Mathf.Lerp(0.01f, 1f, easedProgress),
                Mathf.Lerp(0.01f, 1f, easedProgress),
                1f
            );

            yield return null;
        }

        smearRevealMask.localScale = Vector3.one;
        bloodSmear.alpha = 1f;
    }

    private IEnumerator FadeOutAll()
    {
        CanvasGroup[] groups =
        {
            vignette, smallSplats, largeSplats, bloodSmear
        };

        float[] startingAlphas = new float[groups.Length];

        for (int i = 0; i < groups.Length; i++)
        {
            if (groups[i] != null)
                startingAlphas[i] = groups[i].alpha;
        }

        float timer = 0f;

        while (timer < fadeOutDuration)
        {
            timer += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                timer / fadeOutDuration);

            for (int i = 0; i < groups.Length; i++)
            {
                if (groups[i] != null)
                {
                    groups[i].alpha = Mathf.Lerp(
                        startingAlphas[i], 0f, progress);
                }
            }

            yield return null;
        }

        foreach (CanvasGroup group in groups)
        {
            if (group != null)
                group.alpha = 0f;
        }
    }

    private IEnumerator PulseVignette()
    {
        while (true)
        {
            float pulse = (Mathf.Sin(Time.unscaledTime * pulseSpeed) + 1f) / 2f;

            vignette.alpha = Mathf.Lerp(
                1f - pulseAmount,
                1f,
                pulse
            );

            yield return null;
        }
    }
}
