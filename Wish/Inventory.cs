// Decompiled with JetBrains decompiler
// Type: Wish.Inventory
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[DefaultExecutionOrder(-500)]
public class Inventory : MonoBehaviour
{
  public UnityAction OnInventoryUpdated;
  public UnityAction<int> OnAddedItem;
  public int maxSlots = 50;
  [Header("UI References")]
  [SerializeField]
  protected Transform _inventoryPanel;
  [SerializeField]
  private bool hasMinorTabs = true;
  protected int minorTabIndex;
  protected Slot[] _slots;
  [Header("Starting Items")]
  [SerializeField]
  protected List<ItemInfo> _startingItems = new List<ItemInfo>();
  protected bool _initialized;
  protected ItemIcon currentItemIcon;
  public UnityAction<ItemIcon> onItemIconInitialized;
  private Dictionary<int, int> currentAmounts = new Dictionary<int, int>();
  public bool needToCheckEquipmentSlots;
  private static Dictionary<int, uint> DLCRequirementsDictionary = new Dictionary<int, uint>()
  {
    {
      285,
      2401500U
    },
    {
      288,
      2401501U
    },
    {
      287,
      2401501U
    },
    {
      286,
      2401500U
    },
    {
      13158,
      2375140U
    },
    {
      13159,
      2375140U
    },
    {
      13160,
      2375140U
    },
    {
      13157,
      2375140U
    },
    {
      13161,
      2375140U
    },
    {
      13162,
      2375130U
    },
    {
      13163,
      2375130U
    },
    {
      13164,
      2375130U
    },
    {
      13165,
      2375130U
    },
    {
      13166,
      2375130U
    },
    {
      5100,
      1667600U
    },
    {
      13110,
      1559320U
    },
    {
      13109,
      1667610U
    },
    {
      10115,
      1667660U
    },
    {
      5383,
      1667620U
    },
    {
      5701,
      1667620U
    },
    {
      5206,
      1667620U
    },
    {
      5606,
      1667620U
    },
    {
      5006,
      1667620U
    },
    {
      5406,
      1667620U
    }
  };

  public List<SlotItemData> Items { get; protected set; }

  public static ItemIcon CurrentItemIcon { get; set; }

  protected virtual void Start()
  {
    if (this._initialized)
      return;
    this.SetUpInventoryData();
  }

  protected virtual void SetUpInventoryData()
  {
    this.Items = new List<SlotItemData>();
    this._slots = this._inventoryPanel.GetComponentsInChildren<Slot>(true);
    this.maxSlots = Mathf.Min(this.maxSlots, this._slots.Length);
    for (int slotNumber = 0; slotNumber < this._slots.Length; ++slotNumber)
    {
      if (this._slots[slotNumber].gameObject.activeSelf)
      {
        this._slots[slotNumber].slotNumber = slotNumber;
        this.Items.Add(new SlotItemData((Item) new NormalItem(0), 0, slotNumber, this._slots[slotNumber]));
      }
    }
    foreach (ItemInfo startingItem in this._startingItems)
    {
      if (startingItem != null)
        this.AddItem(startingItem.item.id, startingItem.amount, 0, false);
    }
    this._initialized = true;
  }

  public virtual void AddItem(
    Item item,
    int amount,
    int slot,
    bool sendNotification,
    bool specialItem = true,
    bool superSecretCheck = true)
  {
    if (amount <= 0)
      return;
    Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
    {
      if ((UnityEngine.Object) itemData == (UnityEngine.Object) null || specialItem && Inventory.AddSpecialItem(amount, sendNotification, itemData) || superSecretCheck && !Inventory.SuperSecretMethodIfYouRemoveThisWeWillSue(itemData.id))
        return;
      this.InformEncylopedia(item);
      if (itemData.stackSize > 1)
      {
        for (int index = slot; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
        {
          if (item.Equals((object) this.Items[index].item))
          {
            int num = this.Items[index].slot.onlyAcceptSpecificItem ? this.Items[index].slot.numberOfItemToAccept : itemData.stackSize;
            if (this.Items[index].amount < num)
            {
              if (this.Items[index].amount + amount > num)
              {
                int amount1 = num - this.Items[index].amount;
                int amount2 = amount - amount1;
                this.Items[index].amount = num;
                this.Items[index].id = item.ID();
                if (sendNotification)
                  SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount1);
                this.Items[index].slot.GetComponentInChildren<ItemIcon>().UpdateAmount(this.Items[index].amount);
                this.currentAmounts.Remove(itemData.id);
                this.UpdateInventory();
                UnityAction<int> onAddedItem = this.OnAddedItem;
                if (onAddedItem != null)
                  onAddedItem(this.Items[index].id);
                this.AddItem(item, amount2, 0, sendNotification);
                return;
              }
              this.Items[index].amount += amount;
              this.Items[index].id = item.ID();
              if (sendNotification)
                SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
              this.Items[index].slot.GetComponentInChildren<ItemIcon>().UpdateAmount(this.Items[index].amount);
              this.currentAmounts.Remove(itemData.id);
              this.UpdateInventory();
              UnityAction<int> onAddedItem1 = this.OnAddedItem;
              if (onAddedItem1 == null)
                return;
              onAddedItem1(this.Items[index].id);
              return;
            }
          }
        }
      }
      for (int index = slot; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
      {
        if (this.Items[index].item.ID() == 0 && this.Items[index].slot.ValidateItem(item.ID()))
        {
          this.Items[index].item = item.DeepCloneItem();
          this.Items[index].id = item.ID();
          int num = this.Items[index].slot.onlyAcceptSpecificItem ? this.Items[index].slot.numberOfItemToAccept : itemData.stackSize;
          if (amount > num)
          {
            int amount3 = num - this.Items[index].amount;
            int amount4 = amount - amount3;
            this.Items[index].amount = num;
            if (sendNotification)
              SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount3);
            this.AddItem(item, amount4, 0, sendNotification);
          }
          else
          {
            this.Items[index].amount = amount;
            if (sendNotification)
              SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
          }
          ItemIcon itemIcon = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, this.Items[index].slot.transform);
          this.Items[index].slot.ModifyItemQuality(this.Items[index].item);
          SlotItemData slotItemData = this.Items[index];
          itemIcon.Initialize(slotItemData);
          this.currentAmounts.Remove(itemData.id);
          this.UpdateInventory();
          UnityAction<int> onAddedItem = this.OnAddedItem;
          if (onAddedItem == null)
            return;
          onAddedItem(item.ID());
          return;
        }
      }
      Item obj = item.DeepCloneItem();
      Pickup.Spawn(Player.Instance.transform.position, obj, amount, pickupTime: 2f, spawnForce: 100f);
    }));
  }

  public void NeedToRecalculateAmounts(int id) => this.currentAmounts.Remove(id);

  private void InformEncylopedia(Item item)
  {
    if (item == null)
      return;
    SingletonBehaviour<GameSave>.Instance.SaveEncylopediaItem(item.ID(), DayCycle.Day);
  }

  private static bool AddSpecialItem(int amount, bool sendNotification, ItemData itemData)
  {
    switch (itemData.id)
    {
      case 1250:
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.rustyKeySound, 0.55f);
        return false;
      case 6204:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LynnKeepsake", true);
        break;
      case 6205:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AnneKeepsake", true);
        break;
      case 6206:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DonovanKeepsake", true);
        break;
      case 6207:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("VaanKeepsake", true);
        break;
      case 6208:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("XylaKeepsake", true);
        break;
      case 6209:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NathanielKeepsake", true);
        break;
      case 6210:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JunKeepsake", true);
        break;
      case 6211:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LiamKeepsake", true);
        break;
      case 6212:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CatherineKeepsake", true);
        break;
      case 6213:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClaudeKeepsake", true);
        break;
      case 6214:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KittyKeepsake", true);
        break;
      case 6215:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WornhardtKeepsake", true);
        break;
      case 6216:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DariusKeepsake", true);
        break;
      case 6217:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaKeepsake", true);
        break;
      case 6218:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("IrisKeepsake", true);
        break;
      case 6221:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WesleyKeepsake", true);
        break;
      case 6222:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KaiKeepsake", true);
        break;
      case 6223:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ViviKeepsake", true);
        break;
      case 6224:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MiyeonKeepsake", true);
        break;
      case 6225:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ShangKeepsake", true);
        break;
      case 6226:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciusKeepsake", true);
        break;
      case 6227:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KarishKeepsake", true);
        break;
      case 6228:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ZariaKeepsake", true);
        break;
      case 6229:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ElyssiaKeepsake", true);
        break;
      case 6230:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ThorianKeepsake", true);
        break;
      case 60000:
        Player.Instance.AddMoneyAndRegisterSource(amount, 60101, 1, MoneySource.Exploration, false);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60001:
        Player.Instance.AddOrbsAndRegisterSource(amount, 60001, 1, MoneySource.Exploration, false);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60002:
        Player.Instance.AddTicketsAndRegisterSource(amount, 60002, 1, MoneySource.Exploration, false);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60003:
        Player.Instance.AddEXP(ProfessionType.Combat, (float) amount);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60004:
        Player.Instance.AddEXP(ProfessionType.Farming, (float) amount);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60005:
        Player.Instance.AddEXP(ProfessionType.Exploration, (float) amount);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60006:
        Player.Instance.AddEXP(ProfessionType.Mining, (float) amount);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60007:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, (float) amount);
        return true;
      case 60008:
        Player.Instance.AddEXP(ProfessionType.Fishing, (float) amount);
        if (sendNotification)
          SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
        return true;
      case 60009:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Health, (float) amount);
        return true;
      case 60010:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.AttackDamage, (float) amount);
        return true;
      case 60011:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.SpellDamage, (float) amount);
        return true;
      case 60012:
        SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Movespeed, (float) amount);
        return true;
    }
    return false;
  }

  private static bool SuperSecretMethodIfYouRemoveThisWeWillSue(int item) => true;

  public virtual void AddItem(int id) => this.AddItem(id, 1, true);

  public virtual void AddItem(Item item, int amount, bool sendNotification)
  {
    this.AddItem(item, amount, 0, sendNotification);
  }

  public virtual void AddItem(int item, int amount, bool sendNotification)
  {
    this.AddItem(item, amount, 0, sendNotification);
  }

  public virtual void AddItem(
    int item,
    int amount,
    int slot,
    bool sendNotification,
    bool specialItem = true)
  {
    Database.GetData<ItemData>(item, (Action<ItemData>) (data => this.AddItem(data.GenerateItem(), amount, slot, sendNotification, specialItem)));
  }

  public virtual bool AddItemToFirstOpenSlotIfPossible(
    Item item,
    int amount,
    int minSlot,
    int maxSlot)
  {
    for (int i = minSlot; i < Mathf.Min(maxSlot, this.maxSlots); i++)
    {
      if (this.Items[i].item.ID() == 0)
      {
        Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
        {
          this.Items[i].item = item.DeepCloneItem();
          this.Items[i].id = item.ID();
          this.Items[i].amount = amount;
          ItemIcon itemIcon = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, this.Items[i].slot.transform);
          this.Items[i].slot.ModifyItemQuality(this.Items[i].item);
          SlotItemData slotItemData = this.Items[i];
          itemIcon.Initialize(slotItemData);
          this.UpdateInventory();
        }));
        return true;
      }
    }
    return false;
  }

  public virtual void AddItemToSpecificSlot(int id, int amount, int slot)
  {
    Database.GetData<ItemData>(id, (Action<ItemData>) (itemData => this.AddItemToSpecificSlot(itemData.GenerateItem(), amount, slot)));
  }

  public virtual bool AddItemToSpecificSlot(Item item, int amount, int slot)
  {
    if (this.Items[slot].item.ID() != 0)
      return false;
    Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (itemData =>
    {
      this.Items[slot].item = item;
      this.Items[slot].id = item.ID();
      this.Items[slot].amount = amount;
      ItemIcon itemIcon = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, this.Items[slot].slot.transform);
      this.Items[slot].slot.ModifyItemQuality(this.Items[slot].item);
      SlotItemData slotItemData = this.Items[slot];
      itemIcon.Initialize(slotItemData);
      SingletonBehaviour<NotificationStack>.Instance.SendNotification(itemData.UnformattedDisplayName, itemData.id, amount);
      this.UpdateInventory();
    }));
    return true;
  }

  public virtual void RemoveItemAt(int slot)
  {
    ItemIcon componentInChildren = this._slots[slot].GetComponentInChildren<ItemIcon>();
    if ((bool) (UnityEngine.Object) componentInChildren)
      this.RemoveItemIcon(componentInChildren);
    this.currentAmounts.Remove(this.Items[slot].id);
    this.Items[slot].RemoveItem();
    this.UpdateInventory();
  }

  public virtual void RemoveItemAt(int slot, int amount)
  {
    if (slot < 0 || slot >= this.Items.Count)
      return;
    if (this.Items[slot].amount > amount)
    {
      this.Items[slot].amount -= amount;
      this._slots[slot].GetComponentInChildren<ItemIcon>().UpdateAmount(this.Items[slot].amount);
      this.currentAmounts.Remove(this.Items[slot].id);
    }
    else
    {
      ItemIcon componentInChildren = this._slots[slot].GetComponentInChildren<ItemIcon>();
      if ((bool) (UnityEngine.Object) componentInChildren)
        this.RemoveItemIcon(componentInChildren);
      this.currentAmounts.Remove(this.Items[slot].id);
      this.Items[slot].RemoveItem();
    }
    this.UpdateInventory();
  }

  private void RemoveItemIcon(ItemIcon itemObj)
  {
    if ((UnityEngine.Object) EventSystem.current.currentSelectedGameObject == (UnityEngine.Object) itemObj.gameObject && (bool) (UnityEngine.Object) itemObj.slot)
    {
      EventSystem.current.SetSelectedGameObject((GameObject) null);
      EventSystem.current.SetSelectedGameObject(itemObj.slot.gameObject);
    }
    if ((bool) (UnityEngine.Object) itemObj.slot)
    {
      itemObj.slot.GetComponent<Selectable>().interactable = true;
      itemObj.slot.inventory.UpdateInventory();
    }
    DestroyUtilities.DestroyDebug((UnityEngine.Object) itemObj.gameObject);
  }

  public List<ItemAmount> RemoveItem(Item item, int amount = 1, int slot = 0)
  {
    switch (item.ID())
    {
      case 60200:
        return this.RemoveFish(ItemRarity.Common, amount);
      case 60201:
        return this.RemoveFish(ItemRarity.Uncommon, amount);
      case 60202:
        return this.RemoveFish(ItemRarity.Rare, amount);
      case 60203:
        return this.RemoveFish(ItemRarity.Epic, amount);
      case 60204:
        return this.RemoveFish(ItemRarity.Legendary, amount);
      default:
        List<ItemAmount> itemAmountList = new List<ItemAmount>();
        int a = amount;
        for (int index = slot; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
        {
          if (this.Items[index].item.ID().Equals(item.ID()))
          {
            Item obj = this.Items[index].item;
            int num = Mathf.Min(a, this.Items[index].amount);
            this.Items[index].amount -= num;
            a -= num;
            ItemIcon componentInChildren = this.Items[index].slot.GetComponentInChildren<ItemIcon>();
            componentInChildren.UpdateAmount(this.Items[index].amount);
            this.currentAmounts.Remove(this.Items[index].id);
            if (this.Items[index].amount <= 0)
            {
              this.RemoveItemIcon(componentInChildren);
              this.Items[index].RemoveItem();
            }
            itemAmountList.Add(new ItemAmount()
            {
              amount = num,
              item = obj
            });
            this.UpdateInventory();
            if (a <= 0)
              break;
          }
        }
        return itemAmountList;
    }
  }

  private List<ItemAmount> RemoveFish(ItemRarity rarity, int amount = 1)
  {
    List<ItemAmount> itemAmountList = new List<ItemAmount>();
    int a = amount;
    for (int index = 0; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
    {
      if (this.Items[index].item is FishItem && SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.Items[index].id].rarity.Equals((object) rarity))
      {
        Item obj = this.Items[index].item;
        int num = Mathf.Min(a, this.Items[index].amount);
        this.Items[index].amount -= num;
        a -= num;
        ItemIcon componentInChildren = this.Items[index].slot.GetComponentInChildren<ItemIcon>();
        componentInChildren.UpdateAmount(this.Items[index].amount);
        this.currentAmounts.Remove(this.Items[index].id);
        if (this.Items[index].amount <= 0)
        {
          this.RemoveItemIcon(componentInChildren);
          this.Items[index].RemoveItem();
        }
        itemAmountList.Add(new ItemAmount()
        {
          amount = num,
          item = obj
        });
        this.UpdateInventory();
        if (a <= 0)
          break;
      }
    }
    return itemAmountList;
  }

  public virtual void RemoveAll(Item item)
  {
    for (int index = 0; index < this._slots.Length; ++index)
    {
      if (this.Items[index].item.Equals((object) item))
      {
        this.Items[index].amount = 0;
        this.currentAmounts.Remove(this.Items[index].id);
        ItemIcon componentInChildren = this.Items[index].slot.GetComponentInChildren<ItemIcon>();
        componentInChildren.UpdateAmount(this.Items[index].amount);
        this.RemoveItemIcon(componentInChildren);
        this.Items[index].RemoveItem();
        this.UpdateInventory();
        break;
      }
    }
  }

  public virtual List<ItemAmount> RemoveItem(int id, int amount, int slot = 0)
  {
    return this.RemoveItem((Item) new NormalItem(id), amount, slot);
  }

  public virtual void RemoveAll(int id) => this.RemoveAll((Item) new NormalItem(id));

  public virtual void SwapItems(
    int slot1,
    int slot2,
    out ItemIcon newIcon1,
    out ItemIcon newIcon2)
  {
    Item obj = this.Items[slot1].item;
    int amount = this.Items[slot1].amount;
    this.Items[slot1].item = this.Items[slot2].item;
    this.Items[slot1].id = this.Items[slot2].item.ID();
    this.Items[slot1].amount = this.Items[slot2].amount;
    this.Items[slot2].item = obj;
    this.Items[slot2].amount = amount;
    this.Items[slot2].id = obj.ID();
    newIcon1 = this.SetupItemIcon(slot1);
    newIcon2 = this.SetupItemIcon(slot2);
    this.currentAmounts.Remove(this.Items[slot1].id);
    this.currentAmounts.Remove(this.Items[slot2].id);
    this.UpdateInventory();
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.pickupItemSound, 0.2f);
  }

  public bool Empty()
  {
    for (int index = 0; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
    {
      if (this.Items[index].item.ID() != 0)
        return false;
    }
    return true;
  }

  public void Sort(int minSlot, int maxSlot)
  {
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.sortItems, 0.35f);
    int capacity = maxSlot - minSlot;
    List<SlotItemData> source = new List<SlotItemData>(capacity);
    for (int index = minSlot; index < maxSlot; ++index)
    {
      SlotItemData slotItemData = this.Items[index];
      source.Add(new SlotItemData(slotItemData.item, slotItemData.amount, slotItemData.slotNumber, slotItemData.slot));
    }
    List<SlotItemData> list = source.OrderBy<SlotItemData, long>((Func<SlotItemData, long>) (x => x.item.ID() == 0 ? 999999999999999L : (long) (x.item.ID() * 10000 + x.amount))).ToList<SlotItemData>();
    for (int index = 0; index < capacity; ++index)
    {
      SlotItemData slotItemData = list[index];
      int num = minSlot + index;
      this.Items[num].item = slotItemData.item;
      this.Items[num].id = slotItemData.item.ID();
      this.Items[num].amount = slotItemData.amount;
      this.SetupItemIcon(num);
    }
  }

  public void SortPlayerInventory() => this.Sort(10, 50);

  public void Sort() => this.Sort(0, this.Items.Count);

  public int GetFirstEmptySlot()
  {
    for (int index = 10; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
    {
      if (this.Items[index].item.ID() == 0)
        return index;
    }
    for (int index = 0; index < 10; ++index)
    {
      if (this.Items[index].item.ID() == 0)
        return index;
    }
    return -1;
  }

  public void TransferAllToOtherInventory(Inventory otherInventory)
  {
    for (int index = Mathf.Min(this.maxSlots - 1, this.Items.Count - 1); index >= 0; --index)
    {
      SlotItemData slotItemData = this.Items[index];
      int amountToAccept;
      if (slotItemData.item != null && Database.ValidID(slotItemData.item.ID()) && otherInventory.CanAcceptItem(slotItemData.item, slotItemData.amount, out amountToAccept))
      {
        otherInventory.AddItem(slotItemData.item, amountToAccept, 0, false);
        this.RemoveItemAt(index, amountToAccept);
      }
    }
  }

  public void TransferPlayerAllToOtherInventory(Inventory otherInventory)
  {
    for (int index = Mathf.Min(this.maxSlots - 1, this.Items.Count - 1); index >= 10; --index)
    {
      SlotItemData slotItemData = this.Items[index];
      int amountToAccept;
      if (slotItemData.item != null && Database.ValidID(slotItemData.item.ID()) && otherInventory.CanAcceptItem(slotItemData.item, slotItemData.amount, out amountToAccept))
      {
        otherInventory.AddItem(slotItemData.item, amountToAccept, 0, false);
        this.RemoveItemAt(index, amountToAccept);
      }
    }
  }

  public void TransferSimilarToOtherInventorySimple(Inventory otherInventory)
  {
    this.TransferSimilarToOtherInventory(otherInventory);
  }

  public HashSet<Inventory> TransferSimilarToOtherInventory(Inventory otherInventory)
  {
    HashSet<int> intSet1 = new HashSet<int>();
    HashSet<int> intSet2 = new HashSet<int>();
    HashSet<Inventory> otherInventory1 = new HashSet<Inventory>();
    foreach (SlotItemData slotItemData1 in otherInventory.Items)
    {
      for (int index = Mathf.Min(this.maxSlots - 1, this.Items.Count - 1); index >= 0; --index)
      {
        SlotItemData slotItemData2 = this.Items[index];
        if (slotItemData2.item != null && Database.ValidID(slotItemData2.item.ID()) && slotItemData1.item.Equals((object) slotItemData2.item))
        {
          int amountToAccept;
          if (otherInventory.CanAcceptItem(slotItemData2.item, slotItemData2.amount, out amountToAccept))
          {
            otherInventory.AddItem(slotItemData2.item, amountToAccept, 0, false);
            this.RemoveItemAt(index, amountToAccept);
            otherInventory1.Add(otherInventory);
          }
          intSet1.Add(slotItemData1.item.ID());
        }
      }
    }
    foreach (SlotItemData slotItemData in this.Items)
    {
      int id = slotItemData.id;
      if (id > 0 && intSet1.Contains(id) && !intSet2.Contains(id))
      {
        int amountToAccept;
        if (otherInventory.CanAcceptItem(slotItemData.item, slotItemData.amount, out amountToAccept))
        {
          if (amountToAccept < slotItemData.amount)
            intSet2.Add(id);
          otherInventory.AddItem(slotItemData.item, amountToAccept, 0, false);
          this.RemoveItemAt(slotItemData.slotNumber, amountToAccept);
          otherInventory1.Add(otherInventory);
        }
        else
          intSet2.Add(id);
      }
    }
    return otherInventory1;
  }

  public void TransferPlayerSimilarToOtherInventory(Inventory otherInventory)
  {
    foreach (SlotItemData slotItemData1 in otherInventory.Items)
    {
      for (int index = Mathf.Min(this.maxSlots - 1, this.Items.Count - 1); index >= 10; --index)
      {
        SlotItemData slotItemData2 = this.Items[index];
        int amountToAccept;
        if (slotItemData2.item != null && Database.ValidID(slotItemData2.item.ID()) && slotItemData1.item.Equals((object) slotItemData2.item) && otherInventory.CanAcceptItem(slotItemData2.item, slotItemData2.amount, out amountToAccept))
        {
          otherInventory.AddItem(slotItemData2.item, amountToAccept, 0, false);
          this.RemoveItemAt(index, amountToAccept);
        }
      }
    }
  }

  public void TransferToNearbyChests()
  {
    HashSet<Inventory> inventorySet = new HashSet<Inventory>();
    foreach (Inventory inventory in ChestManager.inventories)
    {
      HashSet<Inventory> otherInventory = this.TransferSimilarToOtherInventory(inventory);
      inventorySet.UnionWith((IEnumerable<Inventory>) otherInventory);
    }
    foreach (Inventory key in inventorySet)
    {
      Chest chest;
      if (ChestManager.associatedChests.TryGetValue(key, out chest))
        chest.UpdateChestForMultiplayer();
    }
  }

  public void UpdateInventory()
  {
    this.needToCheckEquipmentSlots = true;
    UnityAction inventoryUpdated = this.OnInventoryUpdated;
    if (inventoryUpdated == null)
      return;
    inventoryUpdated();
  }

  public void LoadInventory(Dictionary<short, InventoryItemData> items)
  {
    if (!this._initialized)
      this.SetUpInventoryData();
    this.currentAmounts.Clear();
    if (items == null || items.Count <= 0)
      return;
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in items)
    {
      if (keyValuePair.Key >= (short) 0 && (int) keyValuePair.Key < this.Items.Count && keyValuePair.Value?.Item != null)
      {
        Item obj = keyValuePair.Value.Item;
        if (obj.ID() == 0 || Database.ValidID(obj.ID()))
        {
          this.ValidateItem(ref obj);
          this.Items[(int) keyValuePair.Key].item = obj;
          this.Items[(int) keyValuePair.Key].id = obj.ID();
          this.Items[(int) keyValuePair.Key].amount = keyValuePair.Value.Amount;
          this.SetupItemIcon((int) keyValuePair.Key);
          this.InformEncylopedia(keyValuePair.Value.Item);
        }
      }
    }
  }

  private void ValidateItem(ref Item item)
  {
  }

  public void ClearInventory()
  {
    if (this.Items == null)
      return;
    foreach (SlotItemData slotItemData in this.Items)
      this.RemoveItemAt(slotItemData.slotNumber);
  }

  public bool HasEnough(int id, int amount) => this.GetAmount(id) >= amount;

  public bool CanAcceptFullItemStack(Item item, int amount)
  {
    if (item.ID() == 60000 || item.ID() == 60002 || item.ID() == 60001)
      return true;
    for (int index = Mathf.Min(this.maxSlots, this.Items.Count) - 1; index >= 0; --index)
    {
      SlotItemData slotItemData = this.Items[index];
      if (slotItemData.item.ID().Equals(0) && slotItemData.slot.ValidateItem(item.ID()) || slotItemData.item.Equals((object) item) && SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[item.ID()].stackSize >= amount + slotItemData.amount)
        return true;
    }
    return false;
  }

  public bool CanAcceptItem(Item item, int amount, out int amountToAccept)
  {
    amountToAccept = 0;
    bool flag = false;
    ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[item.ID()];
    for (int index = Mathf.Min(this.maxSlots - 1, this.Items.Count - 1); index >= 0; --index)
    {
      SlotItemData slotItemData = this.Items[index];
      int num = slotItemData.slot.onlyAcceptSpecificItem ? slotItemData.slot.numberOfItemToAccept : allItemSellInfo.stackSize;
      if (slotItemData.item.ID().Equals(0) && slotItemData.slot.ValidateItem(item.ID()))
      {
        amountToAccept += Mathf.Min(num - slotItemData.amount, amount);
        amount -= amountToAccept;
        flag = true;
        if (amount <= 0)
          break;
      }
      if (item.Equals((object) slotItemData.item))
      {
        amountToAccept += Mathf.Min(num - slotItemData.amount, amount);
        amount -= amountToAccept;
        flag = true;
        if (amount <= 0)
          break;
      }
    }
    return flag;
  }

  public int GetAmount(int id)
  {
    switch (id)
    {
      case 60000:
        return GameSave.Coins;
      case 60001:
        return GameSave.Orbs;
      case 60002:
        return GameSave.Tickets;
      case 60200:
        return this.GetFishRarityAmount(ItemRarity.Common);
      case 60201:
        return this.GetFishRarityAmount(ItemRarity.Uncommon);
      case 60202:
        return this.GetFishRarityAmount(ItemRarity.Rare);
      case 60203:
        return this.GetFishRarityAmount(ItemRarity.Epic);
      case 60204:
        return this.GetFishRarityAmount(ItemRarity.Legendary);
      default:
        int amount1;
        if (this.currentAmounts.TryGetValue(id, out amount1))
          return amount1;
        int amount2 = 0;
        for (int index = 0; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
        {
          if (this.Items[index].id == id)
            amount2 += this.Items[index].amount;
        }
        this.currentAmounts[id] = amount2;
        return amount2;
    }
  }

  private int GetFishRarityAmount(ItemRarity rarity)
  {
    int fishRarityAmount = 0;
    for (int index = 0; index < Mathf.Min(this.maxSlots, this.Items.Count); ++index)
    {
      if (this.Items[index].item is FishItem && SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.Items[index].item.ID()].rarity.Equals((object) rarity))
        fishRarityAmount += this.Items[index].amount;
    }
    return fishRarityAmount;
  }

  public bool IsSlotFull(int slotIndex)
  {
    SlotItemData slotItemData = this.Items[slotIndex];
    ItemIcon componentInChildren = slotItemData.slot.GetComponentInChildren<ItemIcon>();
    if (!(bool) (UnityEngine.Object) componentInChildren)
      return false;
    ItemData itemData = componentInChildren.itemData;
    int num = slotItemData.slot.onlyAcceptSpecificItem ? slotItemData.slot.numberOfItemToAccept : itemData.stackSize;
    return slotItemData.amount >= num;
  }

  private ItemIcon SetupItemIcon(int slot)
  {
    ItemIcon itemObj;
    if (this.Items[slot].item.ID() == 0)
    {
      itemObj = this._slots[slot].GetComponentInChildren<ItemIcon>();
      if ((bool) (UnityEngine.Object) itemObj)
      {
        this.RemoveItemIcon(itemObj);
        itemObj = (ItemIcon) null;
      }
    }
    else
    {
      itemObj = this._slots[slot].GetComponentInChildren<ItemIcon>();
      if ((bool) (UnityEngine.Object) itemObj)
      {
        itemObj.Initialize(this.Items[slot]);
      }
      else
      {
        itemObj = UnityEngine.Object.Instantiate<ItemIcon>(SingletonBehaviour<Prefabs>.Instance.ItemIcon, this.Items[slot].slot.transform);
        this.Items[slot].slot.ModifyItemQuality(this.Items[slot].item);
        itemObj.Initialize(this.Items[slot]);
      }
    }
    return itemObj;
  }
}
