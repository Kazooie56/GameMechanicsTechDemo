using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;

public class CollectableUI : MonoBehaviour
{
    public static CollectableUI Instance;

    public TMP_Text countText;
    public CanvasGroup canvasGroup;

    public float fadeDuration = 0.27f;
    public float visibleTime = 1.5f;

    private int count = 0;

    private Coroutine fadeRoutine;

    // create UI and make it invisable
    void Awake()
    {
        Instance = this;
        canvasGroup.alpha = 0f;
    }

    // code for whenever any amount is added. Plan on using this for balloon in the future
    public void AddCollectable(int amount)
    {
        count += amount;
        countText.text = count.ToString();

        // TODO: Make it so if you collect a new item while it's still out, keep it active.

        // this cancels it instead, which is bad
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
        }

        fadeRoutine = StartCoroutine(UIPopup());
    }

    IEnumerator UIPopup()
    {
        // fade in
        if (canvasGroup.alpha < 1f)                     // if it's not fully opaque
        {
            yield return Fade(canvasGroup.alpha, 1f);   // fade in until it is
        }

        float timer = visibleTime;
        while (timer > 0f)                  // wait for as long as timer / visibleTime is not at zero
        {
            timer -= Time.deltaTime;
            yield return null;              // do nothing, aka wait
        }

        // fade out
        yield return Fade(1f, 0f);
    }

    IEnumerator Fade(float start, float end)
    {
        float time = 0f;

        while (time < fadeDuration)
        {
            canvasGroup.alpha = Mathf.Lerp(start, end, time / fadeDuration);
            time += Time.deltaTime;
            yield return null;
        }

        canvasGroup.alpha = end;
    }
}
