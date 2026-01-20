// Decompiled with JetBrains decompiler
// Type: Wish.ScrollButtonController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ScrollButtonController : MonoBehaviour
{
  [SerializeField]
  private ScrollButton upScrollButton;
  [SerializeField]
  private ScrollButton downScrollButton;
  [SerializeField]
  private ScrollButton leftScrollButton;
  [SerializeField]
  private ScrollButton rightScrollButton;
  [SerializeField]
  private bool scrollInChunks;
  [SerializeField]
  private float scrollSpeed = 1f;
  private ScrollRect scrollRect;
  private Slider slider;
  private float lastTimeScrolled;

  private void Awake()
  {
    this.scrollRect = this.GetComponent<ScrollRect>();
    this.slider = this.GetComponent<Slider>();
  }

  private void Update()
  {
    if ((Object) this.upScrollButton != (Object) null && this.upScrollButton.isDown)
      this.ScrollUp();
    if ((Object) this.downScrollButton != (Object) null && this.downScrollButton.isDown)
      this.ScrollDown();
    if ((Object) this.leftScrollButton != (Object) null && this.leftScrollButton.isDown)
      this.ScrollLeft();
    if (!((Object) this.rightScrollButton != (Object) null) || !this.rightScrollButton.isDown)
      return;
    this.ScrollRight();
  }

  private void ScrollLeft()
  {
    if ((Object) this.scrollRect != (Object) null && (double) this.scrollRect.horizontalNormalizedPosition > 0.0)
      this.scrollRect.horizontalNormalizedPosition -= Time.unscaledDeltaTime * this.scrollSpeed / (((RectTransform) this.scrollRect.transform.GetChild(0).GetChild(0)).sizeDelta.y / 500f);
    if (!((Object) this.slider != (Object) null) || (double) this.slider.value <= 0.0)
      return;
    if (this.scrollInChunks)
    {
      if ((double) Time.unscaledTime - (double) this.lastTimeScrolled <= 0.5)
        return;
      this.slider.value -= this.scrollSpeed;
      this.lastTimeScrolled = Time.unscaledTime;
    }
    else
      this.slider.value -= Time.unscaledDeltaTime * this.scrollSpeed;
  }

  private void ScrollRight()
  {
    if ((Object) this.scrollRect != (Object) null && (double) this.scrollRect.horizontalNormalizedPosition < 1.0)
      this.scrollRect.horizontalNormalizedPosition += Time.unscaledDeltaTime * this.scrollSpeed / (((RectTransform) this.scrollRect.transform.GetChild(0).GetChild(0)).sizeDelta.y / 500f);
    if (!((Object) this.slider != (Object) null) || (double) this.slider.value >= 1.0)
      return;
    if (this.scrollInChunks)
    {
      if ((double) Time.unscaledTime - (double) this.lastTimeScrolled <= 0.5)
        return;
      this.slider.value += this.scrollSpeed;
      this.lastTimeScrolled = Time.unscaledTime;
    }
    else
      this.slider.value += Time.unscaledDeltaTime * this.scrollSpeed;
  }

  private void ScrollUp()
  {
    if (!((Object) this.scrollRect != (Object) null) || (double) this.scrollRect.verticalNormalizedPosition >= 1.0)
      return;
    this.scrollRect.verticalNormalizedPosition += Time.unscaledDeltaTime * this.scrollSpeed / (((RectTransform) this.scrollRect.transform.GetChild(0).GetChild(0)).sizeDelta.y / 500f);
  }

  private void ScrollDown()
  {
    if (!((Object) this.scrollRect != (Object) null) || (double) this.scrollRect.verticalNormalizedPosition <= 0.0)
      return;
    this.scrollRect.verticalNormalizedPosition -= Time.unscaledDeltaTime * this.scrollSpeed / (((RectTransform) this.scrollRect.transform.GetChild(0).GetChild(0)).sizeDelta.y / 500f);
  }
}
