// Decompiled with JetBrains decompiler
// Type: Wish.TreePlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class TreePlaceable : Placeable
{
  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    TreeSaveData treeSaveData = new TreeSaveData()
    {
      fallen = false,
      mushroom = false,
      cobweb = false,
      stage = 2
    };
    meta = ZeroFormatterSerializer.Serialize<TreeSaveData>(treeSaveData);
  }
}
