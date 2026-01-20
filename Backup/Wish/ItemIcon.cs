// Decompiled with JetBrains decompiler
// Type: Wish.ItemIcon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using PSS;
using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class ItemIcon : 
  PSS.UI.Selectable,
  ISubmitHandler,
  IEventSystemHandler,
  IPointerDownHandler,
  IOpenHandler,
  IQuickMoveHandler,
  IOpenHeldHandler
{
  private static ItemIcon _currentHoveredIcon;
  [Header("UI References")]
  [SerializeField]
  private Image _image;
  [SerializeField]
  private Image _rarityBackground;
  [SerializeField]
  private GameObject _amtTextGO;
  [SerializeField]
  private TextMeshProUGUI _amountTMP;
  [SerializeField]
  private Transform _extra;
  public Item item;
  public Slot slot;
  public int slotIndex;
  public int amount;
  public ItemData itemData;
  public bool droppedItemThisFrame;
  public UnityAction<Slot, int> onPointerDown;
  private bool _pointerHovering;
  private Tween expandTween;
  private float addItemTimer;
  private float addMultiplier = 1f;
  private bool openedThisFrame;
  private static Vector3 controllerMouseOffset;
  private UnityEngine.UI.Selectable selectable;

  public bool Dragging { get; private set; }

  public bool Locked { get; set; }

  public bool MoveToAndFromActionBar { get; set; } = true;

  public int MoveToAndFromIndex { get; set; } = 10;

  public static Inventory ExternalInventory { get; set; }

  public static Inventory PrimaryInventory { get; set; }

  private void LateUpdate()
  {
    if (this._pointerHovering && (UnityEngine.Object) ItemIcon._currentHoveredIcon == (UnityEngine.Object) this)
    {
      this.Expand();
      Tooltip.Instance.SetPosition(this.transform.position);
    }
    if (this._pointerHovering && (bool) (UnityEngine.Object) Inventory.CurrentItemIcon && (UnityEngine.Object) Inventory.CurrentItemIcon != (UnityEngine.Object) this && (PlayerInput.GetMouseButton(1) || this.openedThisFrame) && (double) this.addItemTimer <= 0.0 && Inventory.CurrentItemIcon.item.Equals((object) this.item))
    {
      Inventory.CurrentItemIcon.AddToIcon(1, this);
      this.addItemTimer = 0.075f * this.addMultiplier;
      this.addMultiplier = Mathf.Clamp(this.addMultiplier - Time.deltaTime * 2f, 0.05f, 1f);
    }
    if (this.Dragging)
    {
      this.transform.position = MouseVisualManager.mousePosition + new Vector3(-25f, 25f);
      ItemIcon._currentHoveredIcon = this;
      this._pointerHovering = true;
    }
    this.addItemTimer -= Time.unscaledDeltaTime;
    this.droppedItemThisFrame = false;
    this.openedThisFrame = false;
  }

  public override void OnDisable()
  {
    base.OnDisable();
    if ((UnityEngine.Object) ItemIcon._currentHoveredIcon == (UnityEngine.Object) this)
    {
      this._pointerHovering = false;
      Tooltip.Instance.gameObject.SetActive(false);
      ItemIcon._currentHoveredIcon = (ItemIcon) null;
    }
    this.Contract();
  }

  public override void Select()
  {
    this._pointerHovering = true;
    this.SetupTooltip();
  }

  public void SetupTooltip(bool overrideCurrentIcon = false)
  {
    if (!overrideCurrentIcon && ((UnityEngine.Object) ItemIcon._currentHoveredIcon != (UnityEngine.Object) null && (UnityEngine.Object) ItemIcon._currentHoveredIcon == (UnityEngine.Object) this || (UnityEngine.Object) Inventory.CurrentItemIcon != (UnityEngine.Object) null) || !Database.ValidID(this.item.ID()))
      return;
    Tooltip.Instance.gameObject.SetActive(true);
    this.item.GetToolTip(Tooltip.Instance, this.amount, false);
    Tooltip.Instance.transform.position = MouseVisualManager.mousePosition + new Vector3(20f, (float) (12.0 + (double) Tooltip.Instance.Size * 1.5), 0.0f);
    ItemIcon._currentHoveredIcon = this;
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (this.droppedItemThisFrame)
      return;
    this.ClickIcon(UIMoveType.Submit);
  }

  private void ClickIcon(UIMoveType uiMoveType)
  {
    if (this.droppedItemThisFrame)
      return;
    if (uiMoveType == UIMoveType.Open || uiMoveType == UIMoveType.Quickmove)
    {
      if (Settings.EnableCheats && Input.GetKey(KeyCode.LeftControl))
      {
        Player.Instance.AddMoneyAndRegisterSource(this.item.SellPrice(this.amount), this.item.ID(), this.amount, MoneySource.ShippingPortal);
        Player.Instance.AddTicketsAndRegisterSource(this.item.TicketSellPrice(this.amount), this.item.ID(), this.amount, MoneySource.ShippingPortal);
        Player.Instance.AddOrbsAndRegisterSource(this.item.OrbSellPrice(this.amount), this.item.ID(), this.amount, MoneySource.ShippingPortal);
        this.slot.inventory.RemoveItemAt(this.slotIndex);
        return;
      }
      UseItem useItem = this.itemData.useItem;
      if ((bool) (UnityEngine.Object) useItem && useItem.HasConsume && (UnityEngine.Object) ItemIcon.ExternalInventory == (UnityEngine.Object) null)
      {
        useItem.Consume(this.slotIndex);
        if (!((UnityEngine.Object) this.slot.GetComponentInChildren<ItemIcon>() == (UnityEngine.Object) null))
          return;
        EventSystem.current.SetSelectedGameObject(this.slot.gameObject);
        return;
      }
      if ((bool) (UnityEngine.Object) useItem && useItem.HasConsumeInActionBar && Player.Instance.CanUseUseItem && this.slotIndex >= 0 && this.slotIndex <= 10 && !UIHandler.InventoryOpen && PlayerInput.AllowChangeActionBarItem)
      {
        Player.Instance.PlayerInventory.SetActionBarSlot(this.slotIndex);
        Player.Instance.UseItem.UseDown1();
        return;
      }
      if (this.item is ArmorItem && this.MoveToAndFromActionBar && (UnityEngine.Object) ItemIcon.ExternalInventory == (UnityEngine.Object) null)
      {
        this.EquipItem();
        return;
      }
      if (!this.Locked)
      {
        if (this.Dragging)
          this.DropIcon();
        else if ((bool) (UnityEngine.Object) Inventory.CurrentItemIcon)
        {
          if (Inventory.CurrentItemIcon.item.Equals((object) this.item))
          {
            Inventory.CurrentItemIcon.AddToIcon(1, this);
            this.addItemTimer = 0.5f;
            this.addMultiplier = 1f;
          }
          else
            ItemIcon.SwapItemIcons(Inventory.CurrentItemIcon, this);
        }
        else
        {
          if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) || uiMoveType == UIMoveType.Quickmove)
          {
            this.MoveBetweenActionBar();
            return;
          }
          if (this.item is ArmorItem && this.MoveToAndFromActionBar && (UnityEngine.Object) ItemIcon.ExternalInventory == (UnityEngine.Object) null)
          {
            this.EquipItem();
            return;
          }
          this.PickupCopyOfIcon();
        }
      }
      this.droppedItemThisFrame = true;
    }
    else
    {
      if ((bool) (UnityEngine.Object) Inventory.CurrentItemIcon)
      {
        if (!((UnityEngine.Object) Inventory.CurrentItemIcon != (UnityEngine.Object) this))
          return;
        if (Inventory.CurrentItemIcon.item.Equals((object) this.item))
        {
          this.AddToIcon(Inventory.CurrentItemIcon.amount, Inventory.CurrentItemIcon);
          return;
        }
        ItemIcon.SwapItemIcons(Inventory.CurrentItemIcon, this);
        return;
      }
      if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        this.MoveBetweenActionBar();
      else if (!this.Locked)
      {
        if (this.Dragging)
          this.DropIcon();
        else
          this.PickupIcon();
      }
      this.droppedItemThisFrame = true;
    }
    UnityAction<Slot, int> onPointerDown = this.onPointerDown;
    if (onPointerDown == null)
      return;
    onPointerDown(this.slot, this.slotIndex);
  }

  private void EquipItem()
  {
    if (!(this.itemData is ArmorData itemData))
      return;
    ArmorType armorType = itemData.armorType;
    int slot1 = !itemData.hasQuality || !itemData.IsVisualArmor() ? PlayerInventory.GetVanityIndexByArmorType(armorType) : PlayerInventory.GetIndexByArmorType(armorType);
    if (slot1 == this.slotIndex || itemData.requiredLevel == 0 || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].level >= itemData.requiredLevel)
    {
      ItemIcon newIcon1;
      ItemIcon newIcon2;
      Player.Instance.Inventory.SwapItems(slot1, slot1 == this.slotIndex ? Player.Instance.Inventory.GetFirstEmptySlot() : this.slotIndex, out newIcon1, out newIcon2);
      if ((bool) (UnityEngine.Object) newIcon1 && (bool) (UnityEngine.Object) newIcon2)
        newIcon2.SetupTooltip(true);
    }
    if (itemData.id != 6202 && itemData.id != 6200 && itemData.id != 6201 && itemData.id != 6203)
      return;
    SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(2);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EquippedKeepsake", true);
  }

  private void MoveBetweenActionBar()
  {
    if (!this.Locked && !this.Dragging && (bool) (UnityEngine.Object) this.slot && (bool) (UnityEngine.Object) this.slot.inventory && (bool) (UnityEngine.Object) ItemIcon.ExternalInventory && (bool) (UnityEngine.Object) ItemIcon.PrimaryInventory)
    {
      if ((UnityEngine.Object) this.slot.inventory == (UnityEngine.Object) ItemIcon.ExternalInventory)
      {
        int amountToAccept;
        if (ItemIcon.PrimaryInventory.CanAcceptItem(this.item, this.amount, out amountToAccept))
        {
          ItemIcon.PrimaryInventory.AddItem(this.item, amountToAccept, 0, false);
          this.slot.inventory.RemoveItemAt(this.slotIndex, amountToAccept);
        }
      }
      else
      {
        int amountToAccept;
        if (ItemIcon.ExternalInventory.CanAcceptItem(this.item, this.amount, out amountToAccept))
        {
          ItemIcon.ExternalInventory.AddItem(this.item, amountToAccept, 0, false);
          this.slot.inventory.RemoveItemAt(this.slotIndex, amountToAccept);
        }
      }
    }
    else if (this.MoveToAndFromActionBar && !this.Locked && !this.Dragging && (bool) (UnityEngine.Object) this.slot && (bool) (UnityEngine.Object) this.slot.inventory)
    {
      if (this.slotIndex < this.MoveToAndFromIndex)
      {
        if (this.slot.inventory.AddItemToFirstOpenSlotIfPossible(this.item, this.amount, this.MoveToAndFromIndex, 10000))
          this.slot.inventory.RemoveItemAt(this.slotIndex);
      }
      else if (this.slotIndex >= this.MoveToAndFromIndex && this.slot.inventory.AddItemToFirstOpenSlotIfPossible(this.item, this.amount, 0, this.MoveToAndFromIndex))
        this.slot.inventory.RemoveItemAt(this.slotIndex);
    }
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  public override void Deselect()
  {
    this._pointerHovering = false;
    if (!((UnityEngine.Object) ItemIcon._currentHoveredIcon == (UnityEngine.Object) this) || this.Dragging)
      return;
    this._pointerHovering = false;
    Tooltip.Instance.gameObject.SetActive(false);
    ItemIcon._currentHoveredIcon = (ItemIcon) null;
    this.Contract();
  }

  public void Expand()
  {
    if (this.expandTween != null)
      return;
    this.expandTween = (Tween) this._image.transform.DOScale(new Vector3(1.15f, 1.15f * Mathf.Sign(this.transform.localScale.y)), 0.15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public void Contract()
  {
    Tween expandTween = this.expandTween;
    if (expandTween != null)
      expandTween.Kill();
    this.expandTween = (Tween) null;
    this._image.transform.DOScale(new Vector3(1f, 1f * Mathf.Sign(this.transform.localScale.y)), 0.15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
  }

  public void DropIcon()
  {
    if ((UnityEngine.Object) Inventory.CurrentItemIcon == (UnityEngine.Object) this)
    {
      Inventory.CurrentItemIcon = (ItemIcon) null;
      Tooltip.Instance.gameObject.SetActive(false);
    }
    this.Dragging = false;
    this.GetComponent<Image>().raycastTarget = true;
    UnityEngine.UI.Selectable component;
    if (this.TryGetComponent<UnityEngine.UI.Selectable>(out component))
      component.interactable = true;
    if ((bool) (UnityEngine.Object) this.slot)
    {
      this.transform.SetParent(this.slot.transform);
      this.transform.localPosition = Vector3.zero;
      this.slot.inventory.NeedToRecalculateAmounts(this.itemData.id);
      this.slot.inventory.UpdateInventory();
      this.slot.GetComponent<UnityEngine.UI.Selectable>().interactable = false;
    }
    this._pointerHovering = false;
    ItemIcon._currentHoveredIcon = (ItemIcon) null;
    this.droppedItemThisFrame = true;
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.gameObject);
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.dropItemSound);
  }

  public void PickupIcon(bool removeItemFromSlot = true, bool select = true)
  {
    if (this.Locked)
      return;
    Inventory.CurrentItemIcon = this;
    this.SetupTooltip(true);
    this.Dragging = true;
    this.transform.SetParent(UIHandler.Instance.itemIconsPanel.transform);
    if (removeItemFromSlot && (bool) (UnityEngine.Object) this.slot)
    {
      this.slot.inventory.NeedToRecalculateAmounts(this.itemData.id);
      this.slot.inventory.Items[this.slotIndex].RemoveItem();
    }
    if ((bool) (UnityEngine.Object) this.slot)
    {
      this.slot.GetComponent<UnityEngine.UI.Selectable>().interactable = true;
      this.slot.inventory.UpdateInventory();
    }
    if (select)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.slot?.gameObject);
    }
    this.slot = (Slot) null;
    this.slotIndex = -1;
    UnityEngine.UI.Selectable component;
    if (this.TryGetComponent<UnityEngine.UI.Selectable>(out component))
      component.interactable = false;
    this.GetComponent<Image>().raycastTarget = false;
    this.droppedItemThisFrame = true;
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  public void PlaceCopyOfIcon(int newAmount, Slot newSlot, int newSlotIndex)
  {
    newAmount = Mathf.Min(this.amount, newAmount);
    if (newAmount <= 0)
      return;
    ItemIcon itemIcon = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, UIHandler.Instance.itemIconsPanel.transform);
    this.droppedItemThisFrame = true;
    this.amount -= newAmount;
    this.UpdateOrDeleteIcon();
    if ((bool) (UnityEngine.Object) this.slot)
    {
      this.slot.inventory.NeedToRecalculateAmounts(this.itemData.id);
      this.slot.inventory.UpdateInventory();
    }
    itemIcon.Initialize(this.item, newAmount, newSlot, newSlotIndex);
    itemIcon.DropIcon();
    itemIcon.UpdateAmount(itemIcon.amount);
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.dropItemSound);
  }

  public void PickupCopyOfIcon(int amountTaken = 1)
  {
    amountTaken = Mathf.Clamp(amountTaken, 0, this.amount);
    this.Contract();
    this.amount -= amountTaken;
    this.UpdateOrDeleteIcon();
    this.droppedItemThisFrame = true;
    ItemIcon itemIcon = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, UIHandler.Instance.itemIconsPanel.transform);
    itemIcon.Initialize(this.item, amountTaken, (Slot) null, -1);
    itemIcon.UpdateAmount(itemIcon.amount);
    itemIcon.PickupIcon(false, false);
    itemIcon.addItemTimer = 0.5f;
    itemIcon.addMultiplier = 1f;
    this.addItemTimer = 0.5f;
    this.addMultiplier = 1f;
    if ((bool) (UnityEngine.Object) this.slot)
    {
      UnityAction inventoryUpdated = this.slot.inventory.OnInventoryUpdated;
      if (inventoryUpdated != null)
        inventoryUpdated();
    }
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  private void UpdateOrDeleteIcon()
  {
    if (this.amount <= 0)
    {
      this.RemoveItemIcon();
    }
    else
    {
      this.UpdateAmount(this.amount);
      this.SetupTooltip(true);
    }
  }

  public void AddToIcon(int amountToAdd, ItemIcon givingIcon)
  {
    amountToAdd = Mathf.Clamp(amountToAdd, 0, this.itemData.stackSize - this.amount);
    if ((bool) (UnityEngine.Object) this.slot)
      amountToAdd = this.slot.GetAddAmount(this.amount, amountToAdd);
    if (amountToAdd <= 0)
      return;
    this.amount += amountToAdd;
    this.UpdateAmount(this.amount);
    givingIcon.amount -= amountToAdd;
    givingIcon.Contract();
    this.SetupTooltip(true);
    if (givingIcon.amount <= 0)
    {
      givingIcon.RemoveItemIcon();
    }
    else
    {
      givingIcon.UpdateAmount(givingIcon.amount);
      if ((UnityEngine.Object) givingIcon == (UnityEngine.Object) Inventory.CurrentItemIcon)
      {
        this.Contract();
        givingIcon.Expand();
        givingIcon.SetupTooltip(true);
      }
    }
    if ((bool) (UnityEngine.Object) this.slot)
    {
      UnityAction inventoryUpdated = this.slot.inventory.OnInventoryUpdated;
      if (inventoryUpdated != null)
        inventoryUpdated();
    }
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  public static void SwapItemIcons(ItemIcon droppedItem, ItemIcon pickedUpIcon)
  {
    if ((bool) (UnityEngine.Object) pickedUpIcon.slot && !pickedUpIcon.slot.CanSwapIcons(droppedItem))
      return;
    Slot slot = pickedUpIcon.slot;
    int slotIndex = pickedUpIcon.slotIndex;
    pickedUpIcon.PickupIcon();
    droppedItem.slot = slot;
    droppedItem.slotIndex = slotIndex;
    droppedItem.slot.inventory.Items[slotIndex].item = droppedItem.item;
    droppedItem.slot.inventory.Items[slotIndex].amount = droppedItem.amount;
    droppedItem.slot.inventory.Items[slotIndex].id = droppedItem.item.ID();
    droppedItem.UpdateAmount(droppedItem.amount);
    droppedItem.droppedItemThisFrame = true;
    pickedUpIcon.droppedItemThisFrame = true;
    droppedItem.DropIcon();
    droppedItem.Contract();
    pickedUpIcon.Contract();
    pickedUpIcon.SetupTooltip(true);
    if ((bool) (UnityEngine.Object) droppedItem.slot)
      droppedItem.slot.inventory.UpdateInventory();
    if ((bool) (UnityEngine.Object) pickedUpIcon.slot)
      pickedUpIcon.slot.inventory.UpdateInventory();
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  public void RemoveItemIcon()
  {
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) this.gameObject && (bool) (UnityEngine.Object) this.slot)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(this.slot.gameObject);
    }
    if ((bool) (UnityEngine.Object) this.slot)
    {
      this.slot.GetComponent<UnityEngine.UI.Selectable>().interactable = true;
      UnityAction inventoryUpdated = this.slot.inventory.OnInventoryUpdated;
      if (inventoryUpdated != null)
        inventoryUpdated();
      this.slot.inventory.Items[this.slotIndex].RemoveItem();
      this.slot.inventory.Items[this.slotIndex].amount = 0;
    }
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
  }

  public void Initialize(SlotItemData slotItemData)
  {
    this.Initialize(slotItemData.item, slotItemData.amount, slotItemData.slot, slotItemData.slotNumber);
  }

  public void Initialize(Item item, int amount, Slot slot, int slotIndex)
  {
    this.item = item.DeepCloneItem();
    this.amount = amount;
    this.slot = slot;
    this.slotIndex = slotIndex;
    Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
    {
      if (!(bool) (UnityEngine.Object) itemData || !(bool) (UnityEngine.Object) this._image)
        return;
      this.itemData = itemData;
      this._image.enabled = true;
      this._image.sprite = itemData.icon;
      this._image.preserveAspect = true;
      foreach (Component component in this._extra.transform)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
      item.SetupItemIconExtra(this._extra);
      if ((bool) (UnityEngine.Object) slot)
      {
        this.transform.SetParent(slot.transform);
        this.transform.localPosition = Vector3.zero;
        UnityEngine.UI.Selectable component = slot.GetComponent<UnityEngine.UI.Selectable>();
        if ((bool) (UnityEngine.Object) component)
          component.interactable = false;
        else
          Debug.LogError((object) $"Missing selectable {slot.name}{slot.transform.parent.name}{slot.transform.parent.parent.name}{slot.transform.parent.parent.parent.parent.parent.parent.parent.name}");
      }
      this._amountTMP.text = amount == 1 ? "" : amount.ToString();
      switch (itemData.rarity)
      {
        case ItemRarity.Uncommon:
          this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.uncommonRarityBackground;
          break;
        case ItemRarity.Rare:
          this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.rareRarityBackground;
          break;
        case ItemRarity.Epic:
          this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.epicRarityBackground;
          break;
        case ItemRarity.Legendary:
          this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.legendaryRarityBackground;
          break;
        default:
          this._rarityBackground.sprite = SingletonBehaviour<Prefabs>.Instance.commonRarityBackground;
          break;
      }
      if (!(bool) (UnityEngine.Object) slot || !(bool) (UnityEngine.Object) slot.inventory)
        return;
      UnityAction<ItemIcon> itemIconInitialized = slot.inventory.onItemIconInitialized;
      if (itemIconInitialized == null)
        return;
      itemIconInitialized(this);
    }));
  }

  public void UpdateAmount(int amount)
  {
    this.amount = amount;
    this._amountTMP.text = amount == 1 ? "" : amount.ToString();
    if (!(bool) (UnityEngine.Object) this.slot)
      return;
    this.slot.inventory.Items[this.slotIndex].item = this.item;
    this.slot.inventory.Items[this.slotIndex].amount = amount;
  }

  private IEnumerator DelayToolTipRoutine()
  {
    yield return (object) null;
    this._pointerHovering = true;
  }

  private void SetRarity()
  {
  }

  public void OnPointerDown(PointerEventData eventData)
  {
    this.ClickIcon(Input.GetMouseButtonDown(1) ? UIMoveType.Open : UIMoveType.Submit);
  }

  public void OnOpen(BaseEventData eventData) => this.ClickIcon(UIMoveType.Open);

  public void OnQuickMove(BaseEventData eventData) => this.ClickIcon(UIMoveType.Quickmove);

  public void OnOpenHeld(BaseEventData eventData) => this.openedThisFrame = true;
}
