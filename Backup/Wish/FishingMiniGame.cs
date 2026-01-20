// Decompiled with JetBrains decompiler
// Type: Wish.FishingMiniGame
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class FishingMiniGame
{
  [Header("Minigame Settings")]
  [Range(0.0f, 1f)]
  public float barMovementSpeed = 0.5f;
  [Range(0.0f, 1f)]
  public float winAreaSize = 0.1f;
  [Range(0.0f, 1f)]
  public float winAreaLocation = 0.5f;
  public List<SweetSpot> sweetSpots = new List<SweetSpot>()
  {
    new SweetSpot()
    {
      sweetSpotOffset = 0.0f,
      sweetSpotSize = 0.05f
    }
  };
}
