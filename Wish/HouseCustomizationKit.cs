// Decompiled with JetBrains decompiler
// Type: Wish.HouseCustomizationKit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using UnityEngine;

#nullable disable
namespace Wish;

public class HouseCustomizationKit : Selectable<PlayerHouse>
{
  [SerializeField]
  private HouseObject houseObject;
  [SerializeField]
  private PlayerHouseStructureData itemData;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration)
      return;
    if (this._currentDecoration.canCustomize)
    {
      switch (this.houseObject)
      {
        case HouseObject.Roof:
          this._currentDecoration.SetRoofSprite(this.itemData.id);
          break;
        case HouseObject.Patio:
          this._currentDecoration.SetPatioSprite(this.itemData.id);
          break;
        case HouseObject.Wall:
          this._currentDecoration.SetWallSprite(this.itemData.id);
          break;
        case HouseObject.Window:
          this._currentDecoration.SetWindowSprite(this.itemData.id);
          break;
        case HouseObject.Door:
          this._currentDecoration.SetDoorSprite(this.itemData.id);
          break;
      }
      Player.Instance.RemoveSelectedItem();
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sfx_buildingCustomization, this.transform.position);
    }
    else
      Player.Instance.PausePlayerWithDialogue("housecustom", ScriptLocalization.House_Warning_03);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    Player.Instance.RemovePauseObject("housecustom");
  }
}
