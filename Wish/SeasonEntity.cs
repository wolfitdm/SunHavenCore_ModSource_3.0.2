// Decompiled with JetBrains decompiler
// Type: Wish.SeasonEntity
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class SeasonEntity : MonoBehaviour, IInitializeOnSceneLoad
{
  [Header("Spring")]
  public List<GameObject> spring;
  [Header("Summer")]
  public List<GameObject> summer;
  [Header("Fall")]
  public List<GameObject> fall;
  [Header("Winter")]
  public List<GameObject> winter;
  private bool initialized;

  private void Start() => this.Initialize();

  public void Initialize()
  {
    if (this.initialized)
      return;
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    foreach (GameObject gameObject in this.spring)
      gameObject.SetActive(season == Season.Spring);
    foreach (GameObject gameObject in this.summer)
      gameObject.SetActive(season == Season.Summer);
    foreach (GameObject gameObject in this.fall)
      gameObject.SetActive(season == Season.Fall);
    foreach (GameObject gameObject in this.winter)
      gameObject.SetActive(season == Season.Winter);
    this.initialized = true;
  }

  public int Order => 50;
}
