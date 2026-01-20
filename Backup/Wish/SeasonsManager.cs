// Decompiled with JetBrains decompiler
// Type: Wish.SeasonsManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SeasonsManager : MonoBehaviour
{
  public GameObject defaultSeason;
  [Header("Spring")]
  public GameObject spring;
  [Header("Summer")]
  public GameObject summer;
  [Header("Fall")]
  public GameObject fall;
  [Header("Winter")]
  public GameObject winter;
  private GameObject curSeason;

  public void Awake()
  {
    if ((bool) (Object) Player.Instance)
      this.InstantiateSeasonalGameobject();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.InstantiateSeasonalGameobject);
  }

  private void OnDisable() => DestroyUtilities.DestroyDebug((Object) this.curSeason);

  private void InstantiateSeasonalGameobject()
  {
    if ((Object) this.defaultSeason != (Object) null)
      DestroyUtilities.DestroyDebug((Object) this.defaultSeason);
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.curSeason = Object.Instantiate<GameObject>(this.spring, this.transform.position, Quaternion.identity);
        break;
      case Season.Summer:
        this.curSeason = Object.Instantiate<GameObject>(this.summer, this.transform.position, Quaternion.identity);
        break;
      case Season.Fall:
        this.curSeason = Object.Instantiate<GameObject>(this.fall, this.transform.position, Quaternion.identity);
        break;
      case Season.Winter:
        this.curSeason = Object.Instantiate<GameObject>(this.winter, this.transform.position, Quaternion.identity);
        break;
    }
  }
}
