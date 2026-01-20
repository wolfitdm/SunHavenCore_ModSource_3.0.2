// Decompiled with JetBrains decompiler
// Type: Wish.ChatBubble
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ChatBubble : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI notificationTextTMP;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private GameObject tail;
  [SerializeField]
  private Image image;
  [SerializeField]
  private Sprite notLastBubbleImage;
  [SerializeField]
  private AudioClip audio;
  private Tween fadeTween;

  public void SetupNotification(Transform parent, string text)
  {
    this.canvasGroup.transform.SetParent(parent);
    this.notificationTextTMP.text = text;
    this.StopFade();
    AudioManager.Instance.PlayOneShot(this.audio, this.transform.position, 0.4f);
  }

  public void Fade(float duration)
  {
    this.canvasGroup.alpha = 1f;
    this.fadeTween = (Tween) this.canvasGroup.DOFade(0.0f, duration);
  }

  public void StopFade()
  {
    Tween fadeTween = this.fadeTween;
    if (fadeTween != null)
      fadeTween.Kill();
    this.canvasGroup.alpha = 1f;
  }

  private void OnDestroy()
  {
    if (!((Object) this.canvasGroup.gameObject != (Object) null))
      return;
    DestroyUtilities.DestroyDebug((Object) this.canvasGroup.gameObject);
  }

  public void SetAsNotLastBubble()
  {
    this.tail.gameObject.SetActive(false);
    this.image.sprite = this.notLastBubbleImage;
  }
}
