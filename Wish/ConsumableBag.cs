// Decompiled with JetBrains decompiler
// Type: Wish.ConsumableBag
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

#nullable disable
namespace Wish;

public class ConsumableBag : UseItem
{
  [SerializeField]
  protected List<RandomArray> _drops;
  [SerializeField]
  protected List<SerializedItemDataAmount> _guaranteedDrops;
  [SerializeField]
  protected ItemData itemData;
  public AudioClip audio;

  public override bool HasConsume => true;

  public override void Consume(int slot)
  {
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
          Player.Instance.Inventory.AddItem(itemData.GenerateItem(), amount, true);
      }
    }
    if (this._guaranteedDrops != null)
    {
      foreach (SerializedItemDataAmount guaranteedDrop in this._guaranteedDrops)
      {
        if (guaranteedDrop != null && guaranteedDrop.amount > 0)
        {
          ItemData itemData = this.LoadItemData(guaranteedDrop.id);
          if ((Object) itemData != (Object) null)
            Player.Instance.Inventory.AddItem(itemData.GenerateItem(), guaranteedDrop.amount, true);
        }
      }
    }
    if (this.itemData.id == 18000 && GameSave.Exploration.GetNode("Exploration2c"))
      Player.Instance.Inventory.AddItem(60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, true);
    if ((bool) (Object) this.audio)
      AudioManager.Instance.PlayAudio(this.audio);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1, slot);
  }

  public override void Use1()
  {
    if (!MouseVisualManager.UsingController)
      return;
    foreach (RandomArray drop in this._drops)
    {
      if (drop.Length > 0)
      {
        int amount;
        ItemData itemData = drop.RandomItem(out amount);
        if ((Object) itemData != (Object) null)
          Player.Instance.Inventory.AddItem(itemData.GenerateItem(), amount, true);
      }
    }
    if (this._guaranteedDrops != null)
    {
      foreach (SerializedItemDataAmount guaranteedDrop in this._guaranteedDrops)
      {
        if (guaranteedDrop != null && guaranteedDrop.amount > 0)
        {
          ItemData itemData = this.LoadItemData(guaranteedDrop.id);
          if ((Object) itemData != (Object) null)
            Player.Instance.Inventory.AddItem(itemData.GenerateItem(), guaranteedDrop.amount, true);
        }
      }
    }
    if (this.itemData.id == 18000 && GameSave.Exploration.GetNode("Exploration2c"))
      Player.Instance.Inventory.AddItem(60000, 40 + GameSave.Exploration.GetNodeAmount("Exploration2c") * 40, true);
    if ((bool) (Object) this.audio)
      AudioManager.Instance.PlayAudio(this.audio);
    Player.Instance.Inventory.RemoveItem(this.itemData.id, 1);
  }

  private ItemData LoadItemData(int itemId)
  {
    if (itemId == 0)
      return (ItemData) null;
    AsyncOperationHandle<ItemData> handle = Addressables.LoadAssetAsync<ItemData>((object) itemId.ToString());
    ItemData itemData = handle.WaitForCompletion();
    if (handle.Status == AsyncOperationStatus.Succeeded && (Object) itemData != (Object) null)
    {
      Addressables.Release<ItemData>(handle);
      return itemData;
    }
    Addressables.Release<ItemData>(handle);
    return (ItemData) null;
  }
}
