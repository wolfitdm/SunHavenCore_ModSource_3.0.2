// Decompiled with JetBrains decompiler
// Type: Wish.Notification
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using PSS;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Notification : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI notificationTextTMP;
  [SerializeField]
  private TextMeshProUGUI amountTMP;
  [SerializeField]
  private GameObject notificationImageGameObject;
  [SerializeField]
  private Image notificationImage;
  [SerializeField]
  private CanvasGroup canvasGroup;
  [SerializeField]
  private Image backgroundImage;
  private Tween fadeTween;

  public float Amount { get; set; }

  public void SetupNotification(
    Transform parent,
    string text,
    Sprite background,
    int id = 0,
    float amount = 0.0f)
  {
    this.canvasGroup.transform.SetParent(parent);
    this.backgroundImage.sprite = background;
    this.notificationTextTMP.text = text;
    if (id != 0)
    {
      Database.GetData<ItemData>(id, (Action<ItemData>) (data =>
      {
        this.notificationImageGameObject.SetActive(true);
        this.notificationImage.sprite = data.icon;
        this.notificationImage.preserveAspect = true;
      }));
      if ((double) amount != 0.0)
      {
        if ((double) amount < 0.0)
          this.amountTMP.text = amount.ToString();
        else
          this.amountTMP.text = "x" + amount.ToString();
      }
      else
        this.amountTMP.text = "";
    }
    else
    {
      this.notificationImageGameObject.SetActive(false);
      this.amountTMP.text = "";
    }
    this.Amount = amount;
    this.StopFade();
  }

  public void Fade(float duration)
  {
    this.canvasGroup.alpha = 1f;
    this.fadeTween = (Tween) this.canvasGroup.DOFade(0.0f, duration).SetUpdate<TweenerCore<float, float, FloatOptions>>(true);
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
    if (!((UnityEngine.Object) this.canvasGroup.gameObject != (UnityEngine.Object) null))
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.canvasGroup.gameObject);
  }
}
