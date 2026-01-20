// Decompiled with JetBrains decompiler
// Type: Wish.ShedCustomizationKit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ShedCustomizationKit : Selectable<Shed>
{
  public int styleIndex;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration)
      return;
    this._currentDecoration.SetShedStyle(this.styleIndex);
    Player.Instance.RemoveSelectedItem();
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.sfx_buildingCustomization, this.transform.position);
  }
}
