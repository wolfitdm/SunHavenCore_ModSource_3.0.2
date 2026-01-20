// Decompiled with JetBrains decompiler
// Type: Wish.FishSpawner
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class FishSpawner : MonoBehaviour
{
  public RandomStringArray _fish;
  public RandomFishArray fish;
  public bool hasSeasonalFish;
  public RandomFishArray fishSpring;
  public RandomFishArray fishSummer;
  public RandomFishArray fishFall;
  public RandomFishArray fishWinter;
  public RandomFishArray currentFishSeason;

  public ushort ID { get; set; }

  public Fish CurrentFish { get; set; }

  public FishData GetFish()
  {
    if (this.hasSeasonalFish)
    {
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Spring:
          this.currentFishSeason = this.fishSpring;
          break;
        case Season.Summer:
          this.currentFishSeason = this.fishSummer;
          break;
        case Season.Fall:
          this.currentFishSeason = this.fishFall;
          break;
        case Season.Winter:
          this.currentFishSeason = this.fishWinter;
          break;
      }
    }
    else
      this.currentFishSeason = this.fish;
    return (bool) (Object) Player.Instance ? this.currentFishSeason.RandomItem(Player.Instance.FishingSkill) : (FishData) null;
  }

  private void OnDrawGizmos() => Gizmos.DrawIcon(this.transform.position, "Fish.png");
}
