// Decompiled with JetBrains decompiler
// Type: Wish.Staff
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Staff : UseItem
{
  public List<Stat> statChanges = new List<Stat>();

  public override void SetPlayer(Player player)
  {
    base.SetPlayer(player);
    if (!(bool) (Object) player || !player.IsOwner)
      return;
    foreach (Stat statChange in this.statChanges)
      player.Stats.Add(statChange);
  }

  private void OnDestroy()
  {
    if (!(bool) (Object) this.player || !this.player.IsOwner)
      return;
    foreach (Stat statChange in this.statChanges)
      this.player.Stats.Remove(statChange);
  }
}
