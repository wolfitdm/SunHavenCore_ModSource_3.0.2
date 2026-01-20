// Decompiled with JetBrains decompiler
// Type: Wish.Slot
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class Slot : 
  MonoBehaviour,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  ISelectHandler,
  IDeselectHandler
{
  public Inventory inventory;
  public int slotNumber;
  public bool onlyAcceptSingleItem;
  public bool onlyAcceptSpecificItem;
  public ItemData itemToAccept;
  public SerializedItemData serializedItemToAccept;
  public int numberOfItemToAccept;
  public bool requireArmorType;
  public ArmorType acceptableArmorType;
  public GameObject armorImg;
  public bool removeQuality;
  public bool requireFood;
  public bool requireEquipment;
  public NavigationElement navElement;

  public void LateUpdate()
  {
    if (!((Object) this.armorImg != (Object) null) || this.inventory.Items == null)
      return;
    if (this.inventory.Items[this.slotNumber].item.ID() == 0)
      this.armorImg.SetActive(true);
    else
      this.armorImg.SetActive(false);
  }

  public void OnSubmit(BaseEventData eventData)
  {
    ItemIcon currentItemIcon = Inventory.CurrentItemIcon;
    if ((Object) currentItemIcon == (Object) null || currentItemIcon.droppedItemThisFrame)
      return;
    if (currentItemIcon.slotIndex == this.slotNumber)
    {
      currentItemIcon.Initialize(this.inventory.Items[this.slotNumber]);
      currentItemIcon.DropIcon();
    }
    else
    {
      this.ModifyItemQuality(currentItemIcon);
      if (!this.ValidateItem(currentItemIcon))
        return;
      if (this.onlyAcceptSingleItem)
      {
        if (this.inventory.Items[this.slotNumber].item.ID() == 0)
          currentItemIcon.PlaceCopyOfIcon(1, this, this.slotNumber);
      }
      else if (this.onlyAcceptSpecificItem)
      {
        if (this.inventory.Items[this.slotNumber].item.ID() == 0)
          currentItemIcon.PlaceCopyOfIcon(this.numberOfItemToAccept, this, this.slotNumber);
      }
      else if (this.inventory.Items[this.slotNumber].item.ID() == 0)
      {
        this.inventory.Items[this.slotNumber].item = currentItemIcon.item;
        this.inventory.Items[this.slotNumber].amount = currentItemIcon.amount;
        this.inventory.Items[this.slotNumber].id = currentItemIcon.item.ID();
        Debug.Log((object) "Drop");
        currentItemIcon.Initialize(this.inventory.Items[this.slotNumber]);
        currentItemIcon.DropIcon();
        currentItemIcon.SetupTooltip(true);
      }
      if ((Object) this.armorImg != (Object) null)
        this.armorImg.SetActive(false);
      this.inventory.UpdateInventory();
    }
  }

  public void ModifyItemQuality(ItemIcon droppedItem) => this.ModifyItemQuality(droppedItem.item);

  public void ModifyItemQuality(Item item)
  {
  }

  public bool ValidateItem(ItemIcon droppedItem) => this.ValidateItem(droppedItem.item.ID());

  public bool ValidateItem(int id)
  {
    ArmorInfo armorInfo;
    return (!this.requireArmorType || SingletonBehaviour<ItemInfoDatabase>.Instance.allArmorInfos.TryGetValue(id, out armorInfo) && armorInfo != null && armorInfo.armorType == this.acceptableArmorType && (armorInfo.requiredLevel <= 0 || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].level >= armorInfo.requiredLevel)) && (!this.onlyAcceptSpecificItem || id == this.serializedItemToAccept.id);
  }

  public int GetAddAmount(int currentAmount, int amountAttemptingToAdd)
  {
    if (this.onlyAcceptSingleItem)
      amountAttemptingToAdd = Mathf.Clamp(amountAttemptingToAdd, 0, 1 - currentAmount);
    if (this.onlyAcceptSpecificItem)
      amountAttemptingToAdd = Mathf.Clamp(amountAttemptingToAdd, 0, this.numberOfItemToAccept - currentAmount);
    return amountAttemptingToAdd;
  }

  public bool CanSwapIcons(ItemIcon droppedItem)
  {
    if (this.onlyAcceptSingleItem || this.onlyAcceptSpecificItem)
      return false;
    this.ModifyItemQuality(droppedItem);
    return this.ValidateItem(droppedItem);
  }

  public void OnPointerDown(PointerEventData eventData) => this.OnSubmit((BaseEventData) eventData);

  public void OnSelect(BaseEventData eventData)
  {
    ItemRequirement componentInChildren = this.GetComponentInChildren<ItemRequirement>(true);
    if (!((Object) componentInChildren != (Object) null))
      return;
    componentInChildren.OnPointerEnter((PointerEventData) null);
  }

  public void OnDeselect(BaseEventData eventData)
  {
    ItemRequirement componentInChildren = this.GetComponentInChildren<ItemRequirement>(true);
    if (!((Object) componentInChildren != (Object) null))
      return;
    componentInChildren.OnPointerExit((PointerEventData) null);
  }
}
