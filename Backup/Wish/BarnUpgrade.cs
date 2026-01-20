// Decompiled with JetBrains decompiler
// Type: Wish.BarnUpgrade
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BarnUpgrade : Selectable<Barn>
{
  [SerializeField]
  private int houseTier = 2;
  [SerializeField]
  private string barnType;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration || !(this._currentDecoration.BarnType == this.barnType) || !this._currentDecoration.Upgrade(this.houseTier))
      return;
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
    PlayerFarmQuestManager.UpdateHouseProgress();
  }
}
