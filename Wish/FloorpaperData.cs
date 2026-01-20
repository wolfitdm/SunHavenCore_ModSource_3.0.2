// Decompiled with JetBrains decompiler
// Type: Wish.FloorpaperData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "FloorpaperData", menuName = "Items/FloorpaperData", order = 7)]
[Serializable]
public class FloorpaperData : ItemData
{
  public Sprite floorpaperPreview;
  public Sprite floorpaperTier1;
  public Sprite[] floorpaperTier2;
  public Sprite[] floorpaperTier3;
  public Sprite[] floorpaperNV;
  public Sprite floorpaperWG;
}
