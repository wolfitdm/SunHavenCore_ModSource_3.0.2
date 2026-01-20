// Decompiled with JetBrains decompiler
// Type: Wish.Building
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Building : Decoration
{
  public static Dictionary<string, HashSet<int>> CurrentlyPlacedBuildings = new Dictionary<string, HashSet<int>>();

  public virtual int PlayerNumber { get; }

  public virtual int MaxNumber { get; }

  public virtual string BuildingName { get; }

  public virtual string DemolitionText { get; }

  public virtual string BuildingProgress => this.BuildingName;

  public virtual string SceneToLoad(int tier, int houseNumber)
  {
    return $"Tier1{this.BuildingName}{houseNumber}";
  }

  protected int EnsureNewBuilding(int number)
  {
    if (!Building.CurrentlyPlacedBuildings.ContainsKey(this.BuildingName))
      Building.CurrentlyPlacedBuildings.Add(this.BuildingName, new HashSet<int>());
    while (Building.CurrentlyPlacedBuildings[this.BuildingName].Contains(number))
      ++number;
    if (number >= this.MaxNumber)
    {
      number = 0;
      while (Building.CurrentlyPlacedBuildings[this.BuildingName].Contains(number))
        ++number;
    }
    number = Mathf.Min(number, this.MaxNumber - 1);
    Building.CurrentlyPlacedBuildings[this.BuildingName].Add(number);
    return number;
  }
}
