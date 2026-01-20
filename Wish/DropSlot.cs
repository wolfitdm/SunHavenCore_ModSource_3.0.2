// Decompiled with JetBrains decompiler
// Type: Wish.DropSlot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class DropSlot : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, ISubmitHandler
{
  public Inventory inventory;

  public void OnSubmit(BaseEventData eventData)
  {
    ItemIcon currentItemIcon = Inventory.CurrentItemIcon;
    if ((Object) currentItemIcon == (Object) null)
      return;
    ItemData itemData = currentItemIcon.itemData;
    if (!itemData.canTrash || !itemData.canTrade)
      return;
    this.StartCoroutine(this.DropRoutine(currentItemIcon));
  }

  private IEnumerator DropRoutine(ItemIcon droppedItem)
  {
    yield return (object) null;
    if (UIHandler.InventoryOpen)
    {
      Item obj = droppedItem.item.DeepCloneItem();
      Pickup.Spawn(Player.Instance.transform.position, obj, droppedItem.amount, pickupTime: 3f, spawnForce: 50f);
      droppedItem.RemoveItemIcon();
      this.inventory.UpdateInventory();
    }
  }

  public void OnPointerDown(PointerEventData eventData) => this.OnSubmit((BaseEventData) eventData);
}
