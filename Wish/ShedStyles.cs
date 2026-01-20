// Decompiled with JetBrains decompiler
// Type: Wish.ShedStyles
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class ShedStyles
{
  public Sprite shedStyles;
  public GameObject shedLights;
  public bool hasAnimation;
  public bool lightsAlwaysOn;
  public Sprite shedStylesDaySprite;
  public Sprite shedStylesNightSprite;
  public UnityEngine.AnimationClip shedStylesDayClip;
  public UnityEngine.AnimationClip shedStylesNightClip;
}
