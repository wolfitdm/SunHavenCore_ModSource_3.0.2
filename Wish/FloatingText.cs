// Decompiled with JetBrains decompiler
// Type: Wish.FloatingText
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class FloatingText : MonoBehaviour
{
  [Header("UI References")]
  [SerializeField]
  private TextMeshProUGUI _damageText;

  public void SetFloatingText(
    string damage,
    float height,
    float duration,
    Ease ease,
    Color color,
    float fontSize)
  {
    this._damageText.text = damage;
    this._damageText.color = color;
    this._damageText.fontSize = fontSize;
    this.transform.DOMoveY(this.transform.position.y + height, duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(ease).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    Vector3 localScale = this.transform.localScale;
    this.transform.localScale *= 1.4f;
    this.transform.DOScale(localScale, duration / 2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InOutBounce).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
    DOVirtual.DelayedCall(duration, (TweenCallback) (() =>
    {
      if (!(bool) (Object) this.gameObject)
        return;
      DestroyUtilities.DestroyDebug((Object) this.gameObject);
    })).SetUpdate<Tween>(true);
  }
}
