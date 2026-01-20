// Decompiled with JetBrains decompiler
// Type: Wish.TrashSlot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class TrashSlot : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, ISubmitHandler
{
  public Inventory inventory;

  public void OnSubmit(BaseEventData eventData)
  {
    ItemIcon currentItemIcon = Inventory.CurrentItemIcon;
    if ((Object) currentItemIcon == (Object) null || !currentItemIcon.itemData.canTrash)
      return;
    currentItemIcon.RemoveItemIcon();
    this.inventory.UpdateInventory();
  }

  public void OnPointerDown(PointerEventData eventData) => this.OnSubmit((BaseEventData) eventData);
}
