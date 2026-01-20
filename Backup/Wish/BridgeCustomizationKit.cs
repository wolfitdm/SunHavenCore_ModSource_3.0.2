// Decompiled with JetBrains decompiler
// Type: Wish.BridgeCustomizationKit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class BridgeCustomizationKit : Selectable<Bridge>
{
  public ItemData newBridge;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration || !this._currentDecoration.canCustomize)
      return;
    this.SwapBridge();
  }

  private void SwapBridge()
  {
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this._currentDecoration.Position, this._currentDecoration.Size, (int) this._currentDecoration.sceneID);
    SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(this._currentDecoration.Position, this.newBridge.id, new byte[0], true, true, false, true);
    Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
  }
}
