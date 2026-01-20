// Decompiled with JetBrains decompiler
// Type: Wish.EnemyCanvas
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class EnemyCanvas : MonoBehaviour
{
  public TextMeshProUGUI level;
  public TextMeshProUGUI name;
  public Slider healthSlider;
  public TextMeshProUGUI health;
  public bool fading;
  public Image namePlateImg;
  public Image namePlateBorderImg;
  public Image fillImg;
  public int duration;

  public void FadeInHealthBar()
  {
    DOTweenModuleUI.DOFade(this.fillImg, 1f, (float) this.duration);
    DOTweenModuleUI.DOFade(this.namePlateImg, 1f, (float) this.duration);
    DOTweenModuleUI.DOFade(this.namePlateBorderImg, 1f, (float) this.duration);
    this.name.DOFade(1f, (float) this.duration);
    this.level.DOFade(1f, (float) this.duration);
    this.health.DOFade(1f, (float) this.duration);
  }

  public void FadeOutHealthBar()
  {
    DOTweenModuleUI.DOFade(this.fillImg, 0.0f, (float) this.duration);
    DOTweenModuleUI.DOFade(this.namePlateImg, 0.0f, (float) this.duration);
    DOTweenModuleUI.DOFade(this.namePlateBorderImg, 0.0f, (float) this.duration);
    this.name.DOFade(0.0f, (float) this.duration);
    this.level.DOFade(0.0f, (float) this.duration);
    this.health.DOFade(0.0f, (float) this.duration);
  }
}
