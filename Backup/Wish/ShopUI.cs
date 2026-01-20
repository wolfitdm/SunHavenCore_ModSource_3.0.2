// Decompiled with JetBrains decompiler
// Type: Wish.ShopUI
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class ShopUI : MonoBehaviour, IExternalUIHandler
{
  [SerializeField]
  private List<RectTransform> currencyRect;
  [SerializeField]
  private List<GameObject> currencyText;
  public NavigationElement exitNavElement;
  public NavigationElement upNavigationElement;

  public Vector2 UIPosition => new Vector2(0.0f, 6f);

  public void OpenUI()
  {
    for (int index = 0; index < this.currencyRect.Count; ++index)
    {
      this.currencyRect[index].sizeDelta = new Vector2(36f, 26f);
      this.currencyText[index].SetActive(false);
    }
    this.DelayOneFrame((Action) (() =>
    {
      foreach (BuyableItem componentsInChild in this.GetComponentsInChildren<BuyableItem>())
        ;
      for (int index1 = 0; index1 < this.currencyRect.Count; ++index1)
      {
        RectTransform target = this.currencyRect[index1];
        int index = index1;
        Vector2 endValue = new Vector2(103f, 26f);
        target.DOSizeDelta(endValue, 0.4f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector2, Vector2, VectorOptions>>((float) ((double) index1 * 0.039999999105930328 + 0.44999998807907104)).OnStart<TweenerCore<Vector2, Vector2, VectorOptions>>((TweenCallback) (() => this.currencyText[index].SetActive(true))).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
      }
    }));
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.transform);
  }

  public void CloseUI()
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.transform);
  }
}
