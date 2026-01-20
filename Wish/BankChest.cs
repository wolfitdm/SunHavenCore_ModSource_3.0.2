// Decompiled with JetBrains decompiler
// Type: Wish.BankChest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class BankChest : Chest
{
  public override void LoadInventoryOnInteract() => this.LoadInventory();

  public override void LoadInventory()
  {
    this.sellingInventory.LoadInventory(GameSave.CurrentCharacter.Bank);
  }

  public override void SaveInventory()
  {
    SingletonBehaviour<GameSave>.Instance.SavePlayerInventory(this.playerInventory.Items);
    SingletonBehaviour<GameSave>.Instance.SaveBankInventory(this.sellingInventory.Items);
    SingletonBehaviour<GameSave>.Instance.LoadPlayerInventory();
    ItemIcon.PrimaryInventory = (Inventory) null;
    ItemIcon.ExternalInventory = (Inventory) null;
    this.data.inUse = false;
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }
}
