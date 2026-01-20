// Decompiled with JetBrains decompiler
// Type: Wish.RockBreaker
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class RockBreaker : CraftingMachine
{
  [Header("Food Machine Settings")]
  [SerializeField]
  private ItemData foodItem;
  [SerializeField]
  private int craftTime;

  public override void MachineFunction()
  {
    if (Player.Instance.Inventory.HasEnough(2001, 10))
    {
      Player.Instance.Inventory.RemoveItem(2001, 10);
      this.isCrafting = true;
      int amount;
      this.Craft(new ItemInfo()
      {
        item = this.randomItems.RandomItem(out amount),
        amount = amount
      }, 48f);
    }
    else
    {
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification("Need 10 Stones");
    }
  }
}
