using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Settings;
using System.Collections;

public class UIScreenSwitcher : MonoBehaviour
{
    [Header("Screens")]
    public GameObject screenA;
    public GameObject screenB;

    [Header("Fade")]
    public float fadeDuration = 0.3f;

    CanvasGroup groupA;
    CanvasGroup groupB;

    bool isScreenAActive = true;
    bool isSwitching = false;
    bool localizationReady = false;

    void Awake()
    {
        groupA = screenA.GetComponent<CanvasGroup>();
        groupB = screenB.GetComponent<CanvasGroup>();

        // Init trạng thái UI (chưa fade)
        screenA.SetActive(true);
        screenB.SetActive(false);

        groupA.alpha = 1f;
        groupB.alpha = 0f;
    }

    void Start()
    {
        // Đợi Localization sẵn sàng
        StartCoroutine(WaitForLocalization());
    }

    IEnumerator WaitForLocalization()
    {
        yield return LocalizationSettings.InitializationOperation;
        localizationReady = true;
    }

    void Update()
    {
        if (!localizationReady || isSwitching)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.mKey.wasPressedThisFrame)
        {
            StartCoroutine(SwitchWithFade());
        }
    }

    IEnumerator SwitchWithFade()
    {
        isSwitching = true;

        CanvasGroup outGroup = isScreenAActive ? groupA : groupB;
        CanvasGroup inGroup  = isScreenAActive ? groupB : groupA;

        GameObject outScreen = isScreenAActive ? screenA : screenB;
        GameObject inScreen  = isScreenAActive ? screenB : screenA;

        // Fade out
        yield return Fade(outGroup, 1f, 0f);

        outScreen.SetActive(false);
        inScreen.SetActive(true);

        // Fade in
        yield return Fade(inGroup, 0f, 1f);

        isScreenAActive = !isScreenAActive;
        isSwitching = false;
    }

    IEnumerator Fade(CanvasGroup group, float from, float to)
    {
        float t = 0f;
        group.alpha = from;

        while (t < fadeDuration)
        {
            t += Time.deltaTime;
            group.alpha = Mathf.Lerp(from, to, t / fadeDuration);
            yield return null;
        }

        group.alpha = to;
    }
}
