// Decompiled with JetBrains decompiler
// Type: Wish.Credits
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Credits : Cutscene
{
  [SerializeField]
  private GameObject credits;
  [SerializeField]
  private RectTransform creditsTMP;
  [SerializeField]
  private AudioClip creditsSong;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.credits.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    Credits credits = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeOut(Color.black, 60f, new UnityAction(((Cutscene) credits).Continue));
    yield return (object) credits.WaitForContinue();
    credits.credits.SetActive(true);
    credits.creditsTMP.anchoredPosition = new Vector2(0.0f, -260f);
    CanvasGroup component = credits.creditsTMP.GetComponent<CanvasGroup>();
    component.alpha = 0.0f;
    component.DOFade(1f, 3.5f).SetDelay<TweenerCore<float, float, FloatOptions>>(2f);
    yield return (object) new WaitForSeconds(10f);
    credits.creditsTMP.DOAnchorPos(new Vector2(0.0f, 1600f), credits.creditsSong.length - 10f).OnComplete<TweenerCore<Vector2, Vector2, VectorOptions>>(new TweenCallback(((Cutscene) credits).Continue)).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.Linear);
    yield return (object) credits.WaitForContinue();
    credits.credits.SetActive(false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeIn(Color.black, 120f, new UnityAction(((Cutscene) credits).Continue));
    yield return (object) credits.WaitForContinue();
    credits.Complete();
  }
}
