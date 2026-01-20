// Decompiled with JetBrains decompiler
// Type: Wish.CropInfo
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;

#nullable disable
namespace Wish;

public class CropInfo
{
  public int[] cropStages;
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
}
