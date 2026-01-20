// Decompiled with JetBrains decompiler
// Type: Wish.FishingNetPlaceable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;

#nullable disable
namespace Wish;

public class FishingNetPlaceable : Placeable
{
  protected override void PlaceDecoration()
  {
    if (SingletonBehaviour<FarmAnimalHandler>.Instance.CanPlaceNewFishNet(1))
    {
      base.PlaceDecoration();
      DOVirtual.DelayedCall(0.02f, (TweenCallback) (() => SingletonBehaviour<FarmAnimalHandler>.Instance.SetupFishNetCapacity()));
    }
    else
      Player.Instance.PausePlayerWithDialogue("fishnet", ScriptLocalization.FishingNet_Warning);
  }
}
