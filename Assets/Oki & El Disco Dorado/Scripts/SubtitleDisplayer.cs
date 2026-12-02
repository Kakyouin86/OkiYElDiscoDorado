using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SubtitleDisplayer : MonoBehaviour
{
  [Tooltip("Spanish subtitles of this video: an .srt file (times + lines).")] // Rev-2026-12-02 #OKI-TIPS1
  public TextAsset Subtitle;
  // English subtitles, used when the game language (AC Options) is not the original Spanish. (Rev-2026-12-01 #OKI-EN1)
  [Tooltip("English .srt, used when the game language is not Spanish. Empty = the Spanish one is used.")] // Rev-2026-12-02 #OKI-TIPS1
  public TextAsset SubtitleEnglish;
  [Tooltip("First of the two UI Texts the subtitles cross-fade between (the new line fades in while the old one fades out).")] // Rev-2026-12-02 #OKI-TIPS1
  public Text Text;
  [Tooltip("Second UI Text of the cross-fade. Same position and style as Text.")] // Rev-2026-12-02 #OKI-TIPS1
  public Text Text2;

  [Tooltip("Seconds each line takes to fade in or out (rounded down to 0.1).")] // Rev-2026-12-02 #OKI-TIPS1
  [Range(0, 1)]
  public float FadeTime;

  public IEnumerator Begin()
  {
    var currentlyDisplayingText = Text;
    var fadedOutText = Text2;

    currentlyDisplayingText.text = string.Empty;
    fadedOutText.text = string.Empty;

    currentlyDisplayingText.gameObject.SetActive(true);
    fadedOutText.gameObject.SetActive(true);

    yield return FadeTextOut(currentlyDisplayingText);
    yield return FadeTextOut(fadedOutText);

    var parser = new SRTParser((AC.Options.GetLanguage() > 0 && SubtitleEnglish != null) ? SubtitleEnglish : Subtitle);

    // Time the subtitles from the video's own clock when there is one: on WebGL the movie streams by URL and can
    // start late, which pushed the subtitles ahead of it. Falls back to Time.time without a video. (Rev-2026-12-01 #OKI-AUDIT#M7)
    var video = FindObjectOfType<UnityEngine.Video.VideoPlayer>();
    var waited = 0f;
    while (video != null && !video.isPlaying && waited < 15f)
    {
      waited += Time.deltaTime;
      yield return null;
    }

    var startTime = Time.time;
    SubtitleBlock currentSubtitle = null;
    while (true)
    {
      var elapsed = (video != null && video.isPlaying) ? (float)video.time : Time.time - startTime;
      var subtitle = parser.GetForTime(elapsed);
      if (subtitle != null)
      {
        if (!subtitle.Equals(currentSubtitle))
        {
          currentSubtitle = subtitle;

          // Swap references around
          var temp = currentlyDisplayingText;
          currentlyDisplayingText = fadedOutText;
          fadedOutText = temp;

          // Switch subtitle text
          currentlyDisplayingText.text = currentSubtitle.Text;

          // And fade out the old one. Yield on this one to wait for the fade to finish before doing anything else.
          StartCoroutine(FadeTextOut(fadedOutText));

          // Yield a bit for the fade out to get part-way
          yield return new WaitForSeconds(FadeTime / 3);

          // Fade in the new current
          yield return FadeTextIn(currentlyDisplayingText);
        }
        yield return null;
      }
      else
      {
        Debug.Log("Subtitles ended");
        StartCoroutine(FadeTextOut(currentlyDisplayingText));
        yield return FadeTextOut(fadedOutText);
        currentlyDisplayingText.gameObject.SetActive(false);
        fadedOutText.gameObject.SetActive(false);
        yield break;
      }
    }
  }

  void OnValidate()
  {
    FadeTime = ((int)(FadeTime * 10)) / 10f;
  }

  IEnumerator FadeTextOut(Text text)
  {
    var toColor = text.color;
    toColor.a = 0;
    yield return Fade(text, toColor, Ease.OutSine);
  }

  IEnumerator FadeTextIn(Text text)
  {
    var toColor = text.color;
    toColor.a = 1;
    yield return Fade(text, toColor, Ease.InSine);
  }

  IEnumerator Fade(Text text, Color toColor, Ease ease)
  {
    // Rev-2026-12-02 #OKI-DOTW1: leaving the scene mid-fade (skipping the video) destroyed the Text while the tween
    // still set its colour ("DOTWEEN ► Target or field is missing/null ... 'Text' has been destroyed"). SetLink kills
    // the tween together with the Text's GameObject.
    // Original: yield return DOTween.To(() => text.color, color => text.color = color, toColor, FadeTime).SetEase(ease).WaitForCompletion();
    yield return DOTween.To(() => text.color, color => text.color = color, toColor, FadeTime).SetEase(ease)
      .SetTarget(text).SetLink(text.gameObject).WaitForCompletion();
  }
}
