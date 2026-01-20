// Decompiled with JetBrains decompiler
// Type: Wish.GoldenEggRingEquipFunction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "GoldenEggRingEquipFunction", menuName = "ArmorEquipFunction/GoldenEggRingEquipFunction", order = 11)]
[Serializable]
public class GoldenEggRingEquipFunction : ArmorEquipFunction
{
  public bool goldenEgg;

  public override void EquipArmor(Player player, bool vanity)
  {
    if (this.goldenEgg)
      Player.Instance.HasGoldenEggRing = true;
    else
      Player.Instance.HasHardwoodRing = true;
  }

  public override void UnequipArmor(Player player, bool vanity)
  {
    if (this.goldenEgg)
      Player.Instance.HasGoldenEggRing = false;
    else
      Player.Instance.HasHardwoodRing = false;
  }
}
