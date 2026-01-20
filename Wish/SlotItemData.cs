// Decompiled with JetBrains decompiler
// Type: Wish.SlotItemData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public class SlotItemData
{
  public Item item;
  public int id;
  public int amount;
  public int slotNumber;
  public Slot slot;

  public SlotItemData(Item item, int amount, int slotNumber, Slot slot)
  {
    this.item = item;
    this.amount = amount;
    this.slotNumber = slotNumber;
    this.slot = slot;
    this.id = item.ID();
  }

  public void RemoveItem()
  {
    this.item = (Item) new NormalItem(0);
    this.amount = 0;
    this.id = 0;
  }
}
