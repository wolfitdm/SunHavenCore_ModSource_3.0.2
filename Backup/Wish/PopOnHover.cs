// Decompiled with JetBrains decompiler
// Type: Wish.PopOnHover
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class PopOnHover : 
  MonoBehaviour,
  IPointerEnterHandler,
  IEventSystemHandler,
  IPointerExitHandler
{
  private Tween expandTween;

  public void OnPointerEnter(PointerEventData eventData) => this.Expand();

  public void OnPointerExit(PointerEventData eventData) => this.Contract();

  public void Expand()
  {
    if (this.expandTween != null)
      return;
    this.expandTween = (Tween) this.transform.DOScale(new Vector3(1.25f, 1.25f * Mathf.Sign(this.transform.localScale.y)), 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public void Contract()
  {
    Tween expandTween = this.expandTween;
    if (expandTween != null)
      expandTween.Kill();
    this.expandTween = (Tween) null;
    this.transform.DOScale(new Vector3(1f, 1f * Mathf.Sign(this.transform.localScale.y)), 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }
}
