// Decompiled with JetBrains decompiler
// Type: Wish.ProfessionBarInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ProfessionBarInfo : MonoBehaviour
{
  public Slider slider;
  public Tween fadeTween;
  public TextMeshProUGUI levelTMP;
  public TextMeshProUGUI expTMP;
  public TextMeshProUGUI currentEXPTMP;
  private Tween expTween;
  private float expStack;

  private void Awake()
  {
    this.expTMP.gameObject.SetActive(true);
    this.currentEXPTMP.gameObject.SetActive(false);
  }

  public void AddEXP(float exp)
  {
    this.expTMP.gameObject.SetActive(true);
    if (this.expTween != null && this.expTween.IsActive())
      this.expStack += exp;
    else
      this.expStack = exp;
    this.expTMP.text = $"+{$"{this.expStack:0.0}"} xp";
    this.expTMP.transform.DOScale(new Vector3(1f, 1f, 1f), 0.2f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
    Tween expTween = this.expTween;
    if (expTween != null)
      expTween.Kill();
    this.expTween = DOVirtual.DelayedCall(5f, (TweenCallback) (() => this.expTMP.gameObject.SetActive(false)));
  }
}
