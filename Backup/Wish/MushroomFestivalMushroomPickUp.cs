// Decompiled with JetBrains decompiler
// Type: Wish.MushroomFestivalMushroomPickUp
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class MushroomFestivalMushroomPickUp : Inspectable
{
  [SerializeField]
  private int pickUpAmt;

  public override void InteractionAction()
  {
    if (!this.interacting)
      return;
    Player.Instance.Pickup(4393, this.pickUpAmt);
    MushroomFestivalMiniGame.Instance.UpdateScore(this.pickUpAmt);
    Object.Destroy((Object) this.gameObject);
  }
}
