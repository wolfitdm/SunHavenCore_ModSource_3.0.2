// Decompiled with JetBrains decompiler
// Type: Wish.AirDashEquipFunction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "AirDashEquipFunction", menuName = "ArmorEquipFunction/AirDashEquipFunction", order = 9)]
[Serializable]
public class AirDashEquipFunction : ArmorEquipFunction
{
  [SerializeField]
  public int airSkips = 1;

  public override void EquipArmor(Player player, bool vanity)
  {
    if (vanity)
      return;
    player.MaxAirSkips += this.airSkips;
  }

  public override void UnequipArmor(Player player, bool vanity)
  {
    if (vanity)
      return;
    player.MaxAirSkips -= this.airSkips;
  }
}
