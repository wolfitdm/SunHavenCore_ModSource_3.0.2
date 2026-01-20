// Decompiled with JetBrains decompiler
// Type: Wish.ChestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Wish;

public static class ChestManager
{
  public static HashSet<Inventory> inventories = new HashSet<Inventory>();
  public static Dictionary<Inventory, Chest> associatedChests = new Dictionary<Inventory, Chest>();
  public static Action OnChangedInventories;

  public static void AddInventory(Inventory inventory, Chest chest)
  {
    ChestManager.inventories.Add(inventory);
    ChestManager.associatedChests[inventory] = chest;
    Action changedInventories = ChestManager.OnChangedInventories;
    if (changedInventories == null)
      return;
    changedInventories();
  }

  public static void RemoveInventory(Inventory inventory, Chest chest)
  {
    if (!ChestManager.inventories.Contains(inventory))
      return;
    ChestManager.inventories.Remove(inventory);
    ChestManager.associatedChests.Remove(inventory);
    Action changedInventories = ChestManager.OnChangedInventories;
    if (changedInventories == null)
      return;
    changedInventories();
  }
}
