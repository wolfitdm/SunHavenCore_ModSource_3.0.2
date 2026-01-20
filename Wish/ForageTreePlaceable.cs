// Decompiled with JetBrains decompiler
// Type: Wish.ForageTreePlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class ForageTreePlaceable : Placeable
{
  protected override void ModifyMeta(ref byte[] meta, Vector3Int placeSpot)
  {
    ForageTreeSaveData forageTreeSaveData = new ForageTreeSaveData()
    {
      golden = false,
      stage = 1,
      spot1 = false,
      spot2 = false,
      spot3 = false
    };
    meta = ZeroFormatterSerializer.Serialize<ForageTreeSaveData>(forageTreeSaveData);
  }
}
