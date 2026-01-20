// Decompiled with JetBrains decompiler
// Type: Wish.DataTile
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;
using UnityEngine.Tilemaps;

#nullable disable
namespace Wish;

[Serializable]
public class DataTile : TileBase, ICloneable
{
  public static DataBrushType dataBrushType;
  public TreeType treeType;
  public bool farmable;
  public ForageType forageType;
  public WaterType waterType;
  public PlacementType placementType;
  public FoliageType foliageType;

  public override void GetTileData(Vector3Int location, ITilemap tilemap, ref TileData tileData)
  {
    tileData.color = Color.blue;
    tileData.flags = TileFlags.None;
    if (Application.isPlaying || !(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance)
      return;
    tileData.sprite = SingletonBehaviour<GameManager>.Instance.dataTileSprite;
    Color color = this.ColorByBrushType();
    tileData.color = color;
    if (!((UnityEngine.Object) SingletonBehaviour<GameManager>.Instance.dataLayer != (UnityEngine.Object) null))
      return;
    SingletonBehaviour<GameManager>.Instance.dataLayer.SetTileFlags(location, TileFlags.None);
    SingletonBehaviour<GameManager>.Instance.dataLayer.SetColor(location, color);
  }

  private Color ColorByBrushType()
  {
    return Color.white with { a = 0.2f };
  }

  public object Clone()
  {
    return (object) new DataTile()
    {
      treeType = this.treeType,
      farmable = this.farmable,
      forageType = this.forageType,
      waterType = this.waterType,
      placementType = this.placementType,
      foliageType = this.foliageType
    };
  }

  public SerializedDataTile2 ToSerializedDataTile()
  {
    return new SerializedDataTile2()
    {
      treeType = this.treeType,
      farmable = this.farmable,
      forageType = this.forageType,
      waterType = this.waterType,
      placementType = this.placementType,
      foliageType = this.foliageType
    };
  }
}
