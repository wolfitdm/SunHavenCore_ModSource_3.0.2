// Decompiled with JetBrains decompiler
// Type: Wish.CropSaveData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
[Serializable]
public class CropSaveData
{
  [Index(0)]
  public virtual int dayPlanted { get; set; }

  [Index(2)]
  public virtual int stage { get; set; }

  [Index(3)]
  public virtual FertilizerType fertilizerType { get; set; }

  [Index(4)]
  public virtual bool watered { get; set; }

  [Index(5)]
  public virtual bool manaInfused { get; set; }

  [Index(6)]
  public virtual bool dead { get; set; }

  [Index(7)]
  public virtual bool stolen { get; set; }

  [Index(8)]
  public virtual IList<ScareCrowEffect> scareCrowEffects { get; set; } = (IList<ScareCrowEffect>) new List<ScareCrowEffect>();

  [Index(9)]
  public virtual bool frozen { get; set; }

  [Index(10)]
  public virtual bool onFire { get; set; }

  [Index(11)]
  public virtual bool entangled { get; set; }

  [Index(12)]
  public virtual int daysGeneratingGold { get; set; }
}
