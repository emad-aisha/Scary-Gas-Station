using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class UIFade : MonoBehaviour {
    [Header("Note: This alters the ALPHA value"), Header("")]

    [Header("Basic Stats")]
    [SerializeField] float fadeTime;
    [Tooltip("This for if you want the final color to stay longer")]
    [SerializeField] float waitTime = 0.1f;

    [Header("")]
    [Tooltip("Set to false if you want it to fadeOut")]
    [SerializeField] bool isFadingIn;
    Image image;
    Color imageColor;

    public delegate void FinishFadeEvent();
    public event FinishFadeEvent OnFinish;

    // Setup
    void Start() {
        image = GetComponent<Image>();
        imageColor = image.color;
    }

    void OnDisable() { OnFinish = null; }


    public void StartFade() { StartCoroutine(Fade()); }
    public void FlipFade() { isFadingIn = !isFadingIn; }


    IEnumerator Fade() {
        float timeFading = 0;

        image.color = StartColor();

        while (timeFading <= fadeTime) {
            yield return new WaitForSeconds(Time.deltaTime);
            timeFading += Time.deltaTime;
            image.color += GetColorToAdd();
        }

        image.color = FinalColor();
        yield return new WaitForSeconds(waitTime);

        OnFinish?.Invoke();
    }

    #region Private Helper Function
    Color GetColorToAdd() {
        float alpha = Time.deltaTime / fadeTime;
        alpha *= isFadingIn ? 1 : -1;

        return new Color(imageColor.r, imageColor.g, imageColor.b, alpha);
    }
    Color StartColor() {
        float alpha = isFadingIn ? 0 : 1;
        return new Color(imageColor.r, imageColor.g, imageColor.b, alpha);
    }
    Color FinalColor() {
        float alpha = isFadingIn ? 1 : 0;
        return new Color(imageColor.r, imageColor.g, imageColor.b, alpha);
    }
    #endregion

}
