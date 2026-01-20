// Decompiled with JetBrains decompiler
// Type: Wish.MainUIManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class MainUIManager : 
  SingletonBehaviour<MainUIManager>,
  IInitializeOnSceneLoad,
  IDisableOnSceneUnload
{
  [SerializeField]
  private Material blurMaterial;
  [SerializeField]
  private Image blurBG;
  private Tween bgColorTween;

  private new void Awake()
  {
    if ((Object) this.blurBG == (Object) null)
      this.CreateBackgroundBlur();
    this.ResetBackgroundBlur();
  }

  public void Initialize() => this.ResetBackgroundBlur();

  public void Disable() => this.ResetBackgroundBlur();

  public int Order => 1;

  public void SetBackgroundBlur(bool active, Transform brother)
  {
    if ((Object) this.blurBG == (Object) null)
      this.CreateBackgroundBlur();
    Tween bgColorTween = this.bgColorTween;
    if (bgColorTween != null)
      bgColorTween.Kill();
    if (active)
    {
      this.blurBG.transform.SetParent(brother.parent);
      this.blurBG.transform.localPosition = new Vector3(this.blurBG.transform.localPosition.x, this.blurBG.transform.localPosition.y, 0.0f);
      this.blurBG.transform.SetSiblingIndex(Mathf.Max(0, brother.GetSiblingIndex() - 1));
      this.blurBG.gameObject.SetActive(true);
      this.bgColorTween = (Tween) this.blurBG.material.DOColor(new Color(0.0f, 0.0235294122f, 0.117647059f, 0.607843161f), 0.75f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
    }
    else
      this.bgColorTween = (Tween) this.blurBG.material.DOColor(new Color(0.0f, 0.0235294122f, 0.117647059f, 0.0f), 0.25f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() =>
      {
        this.blurBG.gameObject.SetActive(false);
        this.blurBG.transform.parent = this.transform;
      }));
  }

  private void ResetBackgroundBlur()
  {
    if ((Object) this.blurBG == (Object) null)
      this.CreateBackgroundBlur();
    Tween bgColorTween = this.bgColorTween;
    if (bgColorTween != null)
      bgColorTween.Kill();
    this.blurBG.transform.SetParent(this.transform);
    this.blurBG.transform.localPosition = new Vector3(this.blurBG.transform.localPosition.x, this.blurBG.transform.localPosition.y, 0.0f);
    this.blurBG.gameObject.SetActive(false);
    this.blurBG.material.SetColor("_Color", new Color(0.0f, 0.0235294122f, 0.117647059f, 0.0f));
  }

  private void CreateBackgroundBlur()
  {
    this.blurBG = new GameObject("BlurBG").AddComponent<Image>();
    this.blurBG.material = this.blurMaterial;
    this.blurBG.transform.SetParent(this.transform);
    this.blurBG.GetComponent<RectTransform>().sizeDelta = new Vector2(50000f, 50000f);
    this.blurBG.raycastTarget = false;
  }
}
