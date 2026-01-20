// Decompiled with JetBrains decompiler
// Type: Wish.SeedData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Seed", menuName = "Items/Seed", order = 5)]
[Serializable]
public class SeedData : DecorationData
{
  public CropStage[] cropStages;
  public Vector2 dropRange = new Vector2(1f, 1.999f);
  public float exp = 5f;
  public bool alwaysWatered;
  public bool neverWatered;
  public bool isFlower;
  public FarmType farmType;
  public List<Season> seasons = new List<Season>()
  {
    Season.Spring
  };
  public bool pickUpAble;
  public bool manaInfusable;
  public bool regrowable;
  public int daysToRegrow = 1;
  public CropStage deadStage;
}
