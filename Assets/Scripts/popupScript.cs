using System.Collections;
using UnityEngine;
using TMPro;

public class popupScript : MonoBehaviour
{
    [Header("Popup Settings")]
    [Tooltip("The TextMeshProUGUI component that will display the popup message.")]
    public TextMeshProUGUI textField;

    [Tooltip("The message to reveal while the voice line plays.")]
    [TextArea]
    public string message;

    [Tooltip("Optional AudioSource to play a voice line. If set, the text reveal will sync to the clip length.")]
    public AudioSource voiceSource;

    [Tooltip("How long to wait (seconds) after the reveal completes before hiding the popup.")]
    public float pauseAfterReveal = 1f;

    [Tooltip("Scale animation duration (seconds) when showing/hiding the popup.")]
    public float scaleDuration = 0.15f;

    [Tooltip("How quickly to reveal text characters if no audio clip is provided.")]
    public float minRevealDuration = 1f;

    void Start()
    {
        if (textField == null)
        {
            Debug.LogWarning("popupScript: No TextMeshProUGUI assigned. Disabling popup.", this);
            enabled = false;
            return;
        }

        // Start hidden
        Vector3 s = transform.localScale;
        transform.localScale = new Vector3(s.x, 0f, s.z);

        // Kick off the sequence
        StartCoroutine(PopupRoutine());
    }

    IEnumerator PopupRoutine()
    {
        // Animate in
        yield return AnimateScaleY(0f, 1f, scaleDuration);

        // Play voice if available
        float revealDuration = minRevealDuration;
        if (voiceSource != null && voiceSource.clip != null)
        {
            revealDuration = Mathf.Max(0.01f, voiceSource.clip.length);
            voiceSource.Play();
        }

        // Reveal text over the duration
        yield return RevealText(message, revealDuration);

        // Pause after reveal
        yield return new WaitForSecondsRealtime(pauseAfterReveal);

        // Animate out
        yield return AnimateScaleY(1f, 0f, scaleDuration);

        Destroy(gameObject);
    }

    IEnumerator AnimateScaleY(float from, float to, float duration)
    {
        float elapsed = 0f;
        Vector3 baseScale = transform.localScale;

        while (elapsed < duration)
        {
            float t = duration > 0f ? elapsed / duration : 1f;
            float y = Mathf.Lerp(from, to, t);
            transform.localScale = new Vector3(baseScale.x, y, baseScale.z);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        transform.localScale = new Vector3(baseScale.x, to, baseScale.z);
    }

    IEnumerator RevealText(string fullText, float duration)
    {
        if (string.IsNullOrEmpty(fullText))
        {
            textField.text = "";
            yield break;
        }

        // Use maxVisibleCharacters so we don't rebuild strings each frame.
        textField.text = fullText;
        textField.maxVisibleCharacters = 0;

        float elapsed = 0f;
        int length = fullText.Length;

        while (elapsed < duration)
        {
            float t = duration > 0f ? elapsed / duration : 1f;
            int charCount = Mathf.Clamp(Mathf.FloorToInt(t * length), 0, length);
            textField.maxVisibleCharacters = charCount;
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        textField.maxVisibleCharacters = length;
    }
}
