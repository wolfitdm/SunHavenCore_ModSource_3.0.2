// Decompiled with JetBrains decompiler
// Type: Wish.SerializedDataTile2
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public struct SerializedDataTile2
{
  [SerializeField]
  private ushort combinedData;

  public ushort GetCombinedData() => this.combinedData;

  public void SetCombinedData(ushort data) => this.combinedData = data;

  public void Debug()
  {
    UnityEngine.Debug.Log((object) $"Debug {this.treeType.ToString()} {this.farmable.ToString()} {this.forageType.ToString()} {this.waterType.ToString()} {this.placementType.ToString()} {this.foliageType.ToString()}");
  }

  public TreeType treeType
  {
    get => (TreeType) ((uint) this.combinedData & 3U);
    set
    {
      this.combinedData = (ushort) ((TreeType) ((int) this.combinedData & -4) | value & TreeType.Withergate);
    }
  }

  public bool farmable
  {
    get => ((uint) this.combinedData & 4U) > 0U;
    set
    {
      if (value)
        this.combinedData |= (ushort) 4;
      else
        this.combinedData &= (ushort) 65531;
    }
  }

  public ForageType forageType
  {
    get => (ForageType) ((int) this.combinedData >> 3 & 7);
    set => this.combinedData = (ushort) ((int) this.combinedData & -121 | (int) value << 3);
  }

  public WaterType waterType
  {
    get => (WaterType) ((int) this.combinedData >> 11 & 3);
    set
    {
      this.combinedData = (ushort) ((int) this.combinedData & -6145 | (int) (value & (WaterType.Water | WaterType.FishableWater)) << 11);
    }
  }

  public PlacementType placementType
  {
    get => (PlacementType) ((int) this.combinedData >> 13 & 3);
    set
    {
      this.combinedData = (ushort) ((int) this.combinedData & -24577 | (int) (value & PlacementType.Water) << 13);
    }
  }

  public FoliageType foliageType
  {
    get
    {
      return ((int) this.combinedData & 32768 /*0x8000*/) == 0 ? FoliageType.None : FoliageType.Normal;
    }
    set
    {
      this.combinedData = (ushort) ((int) this.combinedData & -32769 | (value == FoliageType.Normal ? 32768 /*0x8000*/ : 0));
    }
  }
}
