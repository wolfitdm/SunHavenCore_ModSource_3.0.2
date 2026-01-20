// Decompiled with JetBrains decompiler
// Type: Wish.PlayerInventory
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class PlayerInventory : Inventory, IPlayerOwnerInitialized
{
  public const int HAT_INDEX = 50;
  public const int HAT_VANITY_INDEX = 51;
  public const int CHEST_INDEX = 52;
  public const int CHEST_VANITY_INDEX = 53;
  public const int GLOVES_INDEX = 54;
  public const int GLOVES_VANITY_INDEX = 55;
  public const int PANTS_INDEX = 56;
  public const int PANTS_VANITY_INDEX = 57;
  public const int BACK_INDEX = 58;
  public const int BACK_VANITY_INDEX = 59;
  public const int KEEPSAKE_INDEX = 60;
  public const int AMULET_INDEX = 61;
  public const int RING1_INDEX = 62;
  public const int RING2_INDEX = 63 /*0x3F*/;
  public const int GIFT_INDEX = 64 /*0x40*/;
  public const int SELL_INDEX = 65;
  [Header("Panel References")]
  [SerializeField]
  protected List<Transform> _panels;
  [Header("Action Bar References")]
  [SerializeField]
  protected Transform _actionBarPanel;
  [SerializeField]
  protected GameObject _actionBarHighlight;
  [SerializeField]
  protected List<ActionBarIcon> _actionBarIcons;
  [SerializeField]
  protected List<Transform> _inventoryMajorTabs;
  [SerializeField]
  protected List<VisibilityToggle> visibilityToggles;
  [SerializeField]
  protected TextMeshProUGUI _statTMP;
  [SerializeField]
  protected TextMeshProUGUI _nameTMP;
  [SerializeField]
  protected TextMeshProUGUI _raceTMP;
  [SerializeField]
  protected TextMeshProUGUI _totalLevelTMP;
  [SerializeField]
  protected ItemImage spell1Image;
  [SerializeField]
  protected ItemImage spell2Image;
  [SerializeField]
  protected ItemImage spell3Image;
  [SerializeField]
  protected ItemImage spell4Image;
  [SerializeField]
  protected Image spell1Cooldown;
  [SerializeField]
  protected Image spell2Cooldown;
  [SerializeField]
  protected Image spell3Cooldown;
  [SerializeField]
  protected Image spell4Cooldown;
  [SerializeField]
  protected GameObject equipmentPanel;
  [SerializeField]
  protected GameObject giftingPanel;
  [SerializeField]
  protected GameObject sellingPanel;
  [SerializeField]
  private List<RectTransform> currencyRect;
  [SerializeField]
  private List<GameObject> currencyText;
  [SerializeField]
  private List<Image> tabs;
  [SerializeField]
  public List<NavigationElement> _downNavElements;
  protected Player _player;
  protected int _index;
  public static int CurrentSlot;
  protected int _prevIndex = -1;
  protected int _item;
  public int majorTabIndex;
  private int cachedExplorationLevel = -1;
  private int cachedFarmingLevel = -1;
  private int cachedMiningLevel = -1;
  private int cachedCombatLevel = -1;
  private int cachedFishingLevel = -1;
  private string cachedLevelString = "";
  private float bumper;
  private bool canChangeBumberValue;
  private List<int> equipSlots = new List<int>()
  {
    52,
    50,
    56,
    54
  };
  public UnityAction<int> playerUpdatedUseItem;
  private UnityAction<Wish.Item> _onGiveGift;
  private UnityAction<Wish.Item> _onSellItem;
  private Dictionary<(ArmorType, int), ArmorData> currentArmor = new Dictionary<(ArmorType, int), ArmorData>();
  private Dictionary<(ArmorType, int), ArmorData> currentRealArmor = new Dictionary<(ArmorType, int), ArmorData>();
  private Dictionary<(ArmorType, int), ArmorData> currentArmorPrevious = new Dictionary<(ArmorType, int), ArmorData>();
  private Dictionary<(ArmorType, int), ArmorData> currentRealArmorPrevious = new Dictionary<(ArmorType, int), ArmorData>();
  private Dictionary<ArmorType, bool> visualStatusPrevious = new Dictionary<ArmorType, bool>();

  public bool GiftMode { get; private set; }

  public bool SellMode { get; private set; }

  public bool SetOfArmorEquiped { get; private set; }

  public Transform ActionBar => this._actionBarPanel;

  public int Item => this._item;

  public bool HasHelmet
  {
    get
    {
      ArmorData armorData = this.currentArmor[(ArmorType.Hat, 0)];
      return (bool) (UnityEngine.Object) armorData && armorData.clothingLayerData.HatHair == HatType.Helmet;
    }
  }

  public bool HasHat
  {
    get
    {
      ArmorData armorData = this.currentArmor[(ArmorType.Hat, 0)];
      return (bool) (UnityEngine.Object) armorData && armorData.clothingLayerData.HatHair == HatType.Hat;
    }
  }

  protected virtual void Awake() => this._player = this.GetComponentInParent<Player>();

  protected void LockIcons(bool locked)
  {
    foreach (ItemIcon componentsInChild in this.GetComponentsInChildren<ItemIcon>(true))
    {
      componentsInChild.Locked = locked;
      componentsInChild.onPointerDown = !locked ? (UnityAction<Slot, int>) null : new UnityAction<Slot, int>(this.SetIndexOnClick);
    }
    foreach (ItemIcon componentsInChild in this.ActionBar.GetComponentsInChildren<ItemIcon>(true))
    {
      componentsInChild.Locked = locked;
      componentsInChild.onPointerDown = !locked ? (UnityAction<Slot, int>) null : new UnityAction<Slot, int>(this.SetIndexOnClick);
    }
  }

  public void SetIndexOnClick(Slot slot, int slotIndex)
  {
    if (slotIndex < 0 || slotIndex > 9 || !PlayerInput.AllowChangeActionBarItem)
      return;
    this._index = slotIndex;
  }

  private void UpdateActionBar()
  {
    if (!UIHandler.InventoryOpen)
      this.LockIcons(true);
    else
      this.LockIcons(false);
  }

  protected void Update()
  {
    if (!(bool) (UnityEngine.Object) this._player || !this._player.IsOwner)
      return;
    if (PlayerInput.AllowInput && !PlayerInput.DisabledButtons.ContainsKey(Button.SwapActionbar) && PlayerInput.AllowChangeActionBarItem)
    {
      this.UpdateBumberValue();
      if ((bool) (UnityEngine.Object) EventSystem.current && !EventSystem.current.IsPointerOverGameObject() && !UIHandler.InventoryOpen && (double) Input.GetAxis("Mouse ScrollWheel") > 0.0 || PlayerInput.GetButtonDown("ChangeToolLeft"))
      {
        this._index = this._index < 0 ? 9 : Utilities.Mod(this._index - 1, 10);
        this.PlayScrollSound();
      }
      if ((bool) (UnityEngine.Object) EventSystem.current && !EventSystem.current.IsPointerOverGameObject() && !UIHandler.InventoryOpen && (double) Input.GetAxis("Mouse ScrollWheel") < 0.0 || PlayerInput.GetButtonDown("ChangeToolRight"))
      {
        this._index = this._index < 0 ? 0 : Utilities.Mod(this._index + 1, 10);
        this.PlayScrollSound();
      }
      if (PlayerInput.GetButtonDown("InventorySlot1") && this._index != 0)
        this._index = 0;
      if (PlayerInput.GetButtonDown("InventorySlot2") && this._index != 1)
        this._index = 1;
      if (PlayerInput.GetButtonDown("InventorySlot3") && this._index != 2)
        this._index = 2;
      if (PlayerInput.GetButtonDown("InventorySlot4") && this._index != 3)
        this._index = 3;
      if (PlayerInput.GetButtonDown("InventorySlot5") && this._index != 4)
        this._index = 4;
      if (PlayerInput.GetButtonDown("InventorySlot6") && this._index != 5)
        this._index = 5;
      if (PlayerInput.GetButtonDown("InventorySlot7") && this._index != 6)
        this._index = 6;
      if (PlayerInput.GetButtonDown("InventorySlot8") && this._index != 7)
        this._index = 7;
      if (PlayerInput.GetButtonDown("InventorySlot9") && this._index != 8)
        this._index = 8;
      if (PlayerInput.GetButtonDown("InventorySlot10") && this._index != 9)
        this._index = 9;
    }
    PlayerInventory.CurrentSlot = this._index;
    switch (this._index)
    {
      case -4:
        this._actionBarHighlight.transform.position = this.spell4Image.transform.position;
        break;
      case -3:
        this._actionBarHighlight.transform.position = this.spell3Image.transform.position;
        break;
      case -2:
        this._actionBarHighlight.transform.position = this.spell2Image.transform.position;
        break;
      case -1:
        this._actionBarHighlight.transform.position = this.spell1Image.transform.position;
        break;
      default:
        this._actionBarHighlight.transform.position = this._actionBarIcons[this._index].transform.position;
        if ((UnityEngine.Object) this._actionBarIcons[this._index].ItemImage != (UnityEngine.Object) null)
        {
          this._actionBarIcons[this._index].ItemImage.Expand();
          break;
        }
        break;
    }
    if (this._statTMP.gameObject.activeInHierarchy)
    {
      this._statTMP.text = $"{((int) Player.Instance.GetStat(StatType.Health)).FormatWithCommas()}\n{((int) Player.Instance.GetStat(StatType.Mana)).FormatWithCommas()}\n{((int) Player.Instance.GetStat(StatType.Defense)).FormatWithCommas()}\n{((int) Player.Instance.GetStat(StatType.AttackDamage)).FormatWithCommas()}\n{((int) Player.Instance.GetStat(StatType.SpellDamage)).FormatWithCommas()}\n";
      this._nameTMP.text = GameSave.CurrentCharacter.characterName;
      string str = ((Race) GameSave.CurrentCharacter.race).ToString();
      this._raceTMP.text = LocalizeText.TranslateText(str, str);
    }
    if (GameSave.Exploration.level == this.cachedExplorationLevel && GameSave.Farming.level == this.cachedFarmingLevel && GameSave.Mining.level == this.cachedMiningLevel && GameSave.Combat.level == this.cachedCombatLevel && GameSave.Fishing.level == this.cachedFishingLevel && !SetLanguage.LanguageChangedThisFrame)
      return;
    this.cachedExplorationLevel = GameSave.Exploration.level;
    this.cachedFarmingLevel = GameSave.Farming.level;
    this.cachedMiningLevel = GameSave.Mining.level;
    this.cachedCombatLevel = GameSave.Combat.level;
    this.cachedFishingLevel = GameSave.Fishing.level;
    this.cachedLevelString = $"{ScriptLocalization.Lv} {(GameSave.Exploration.level + GameSave.Farming.level + GameSave.Mining.level + GameSave.Combat.level + GameSave.Fishing.level).ToString()}";
    this._totalLevelTMP.text = this.cachedLevelString;
  }

  private void UpdateBumberValue()
  {
    float axis = PlayerInput.GetAxis("Scroll");
    this.canChangeBumberValue = this.canChangeBumberValue || (double) Mathf.Abs(axis) <= 0.20000000298023224;
    this.bumper = !this.canChangeBumberValue || (double) Mathf.Abs(axis) <= 0.40000000596046448 ? 0.0f : axis;
    if ((double) this.bumper == 0.0)
      return;
    this.canChangeBumberValue = false;
  }

  private void PlayScrollSound()
  {
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.actionBarScroll, 1f);
  }

  private void LateUpdate()
  {
    if (!(bool) (UnityEngine.Object) this._player || !this._player.IsOwner)
      return;
    if (this._prevIndex != this._index)
      this.UpdateUseItem();
    if (this._index >= 0 && this.Items[this._index].item.ID() != this._item)
      this.UpdateUseItem();
    this.HandleAllArmor();
    this.HandleAllSpellCooldowns();
  }

  private void HandleAllArmor()
  {
    if (this.needToCheckEquipmentSlots || this.hasArmorChanged(ArmorType.Hat, 0, this.visibilityToggles[0].Visible))
      this.EquipArmor(50, this.visibilityToggles[0].Visible ? 51 : 50, this.visibilityToggles[0].Visible, ArmorType.Hat);
    if (this.needToCheckEquipmentSlots || this.hasArmorChanged(ArmorType.Chest, 0, this.visibilityToggles[1].Visible))
      this.EquipArmor(52, this.visibilityToggles[1].Visible ? 53 : 52, this.visibilityToggles[1].Visible, ArmorType.Chest);
    if (this.needToCheckEquipmentSlots || this.hasArmorChanged(ArmorType.Gloves, 0, this.visibilityToggles[2].Visible))
      this.EquipArmor(54, this.visibilityToggles[2].Visible ? 55 : 54, this.visibilityToggles[2].Visible, ArmorType.Gloves);
    if (this.needToCheckEquipmentSlots || this.hasArmorChanged(ArmorType.Pants, 0, this.visibilityToggles[3].Visible))
      this.EquipArmor(56, this.visibilityToggles[3].Visible ? 57 : 56, this.visibilityToggles[3].Visible, ArmorType.Pants);
    if (this.needToCheckEquipmentSlots || this.hasArmorChanged(ArmorType.Back, 0, this.visibilityToggles[4].Visible))
      this.EquipArmor(58, this.visibilityToggles[4].Visible ? 59 : 58, this.visibilityToggles[4].Visible, ArmorType.Back);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Hat, 0))
      this.EquipNonVisualArmor(50, ArmorType.Hat);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Chest, 0))
      this.EquipNonVisualArmor(52, ArmorType.Chest);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Gloves, 0))
      this.EquipNonVisualArmor(54, ArmorType.Gloves);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Pants, 0))
      this.EquipNonVisualArmor(56, ArmorType.Pants);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Back, 0))
      this.EquipNonVisualArmor(58, ArmorType.Back);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Ring, 0))
      this.EquipNonVisualArmor(62, ArmorType.Ring);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Ring, 1))
      this.EquipNonVisualArmor(63 /*0x3F*/, ArmorType.Ring, 1);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Amulet, 0))
      this.EquipNonVisualArmor(61, ArmorType.Amulet);
    if (this.needToCheckEquipmentSlots || this.hasRealArmorChanged(ArmorType.Keepsake, 0))
      this.EquipNonVisualArmor(60, ArmorType.Keepsake);
    this.CheckForFullSetOfArmor();
    if (!this.needToCheckEquipmentSlots)
      return;
    this.needToCheckEquipmentSlots = false;
  }

  private void HandleAllSpellCooldowns()
  {
    this.UpdateSpellCooldowns(Player.Instance.Spell1Item, this.spell1Cooldown);
    this.UpdateSpellCooldowns(Player.Instance.Spell2Item, this.spell2Cooldown);
    this.UpdateSpellCooldowns(Player.Instance.Spell3Item, this.spell3Cooldown);
    this.UpdateSpellCooldowns(Player.Instance.Spell4Item, this.spell4Cooldown);
  }

  private void UpdateSpellCooldowns(int spell, Image spellImage)
  {
    switch (spell)
    {
      case 301:
        spellImage.fillAmount = (FireSpell.castTime + FireSpell.Cooldown - Time.time) / FireSpell.Cooldown;
        break;
      case 310:
        spellImage.fillAmount = (Cataclysm.castTime + Cataclysm.Cooldown - Time.time) / Cataclysm.Cooldown;
        break;
      case 350:
        spellImage.fillAmount = (DemonicRushSpell.castTime + DemonicRushSpell.Cooldown - Time.time) / DemonicRushSpell.Cooldown;
        break;
      case 351:
        spellImage.fillAmount = (RestoreSpell.angelCastTime + RestoreSpell.AngelCooldown - Time.time) / RestoreSpell.AngelCooldown;
        break;
      case 352:
        spellImage.fillAmount = (RestoreSpell.elementalCastTime + RestoreSpell.ElementalCooldown - Time.time) / RestoreSpell.ElementalCooldown;
        break;
      default:
        spellImage.fillAmount = 0.0f;
        break;
    }
  }

  private void CheckForFullSetOfArmor()
  {
    ArmorSet armorSet = ArmorSet.None;
    foreach (int equipSlot in this.equipSlots)
    {
      if (this.Items[equipSlot].item is ArmorItem armorItem)
      {
        ArmorInfo armorInfo;
        if (SingletonBehaviour<ItemInfoDatabase>.Instance.allArmorInfos.TryGetValue(armorItem.id, out armorInfo))
        {
          if (armorInfo == null)
          {
            this.SetOfArmorEquiped = false;
            return;
          }
          switch (armorInfo.armorType)
          {
            case ArmorType.Chest:
            case ArmorType.Pants:
            case ArmorType.Gloves:
            case ArmorType.Hat:
              if (armorInfo.armorSet == ArmorSet.None)
              {
                this.SetOfArmorEquiped = false;
                return;
              }
              if (armorSet == ArmorSet.None)
              {
                armorSet = armorInfo.armorSet;
                continue;
              }
              if (armorInfo.armorSet != armorSet)
              {
                this.SetOfArmorEquiped = false;
                return;
              }
              continue;
            default:
              continue;
          }
        }
        else
        {
          this.SetOfArmorEquiped = false;
          return;
        }
      }
      else
      {
        this.SetOfArmorEquiped = false;
        return;
      }
    }
    this.SetOfArmorEquiped = true;
  }

  public void SetActionBarSlot(int index)
  {
    this._index = index;
    this.UpdateUseItem();
  }

  protected override void SetUpInventoryData()
  {
    this.Items = new List<SlotItemData>();
    List<Slot> slotList = new List<Slot>();
    slotList.AddRange((IEnumerable<Slot>) ((IEnumerable<Slot>) this._actionBarPanel.GetComponentsInChildren<Slot>(true)).ToList<Slot>());
    slotList.AddRange((IEnumerable<Slot>) ((IEnumerable<Slot>) this._inventoryPanel.GetComponentsInChildren<Slot>(true)).ToList<Slot>());
    this._slots = slotList.ToArray();
    for (int slotNumber = 0; slotNumber < this._slots.Length; ++slotNumber)
    {
      this._slots[slotNumber].slotNumber = slotNumber;
      this.Items.Add(new SlotItemData((Wish.Item) new NormalItem(0), 0, slotNumber, this._slots[slotNumber]));
    }
    foreach (ItemInfo startingItem in this._startingItems)
    {
      if (startingItem != null)
        this.AddItem(startingItem.item.id, startingItem.amount, 0, false);
    }
    this._initialized = true;
    foreach (VisibilityToggle visibilityToggle in this.visibilityToggles)
      visibilityToggle.Intialize();
  }

  private void UpdateUseItem()
  {
    if (this._index < 0)
    {
      this._item = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Spell" + (-this._index).ToString());
      this._player.SetUseItem((ushort) this._item, this._index);
      if (this._player.IsOwner)
      {
        UnityAction<int> playerUpdatedUseItem = this.playerUpdatedUseItem;
        if (playerUpdatedUseItem != null)
          playerUpdatedUseItem(this.Items[this._index].item.ID());
      }
    }
    else
    {
      if (this._prevIndex == this._index && this.Items[this._index].item.ID() == this._item)
        return;
      if (this._prevIndex >= 0 && this._prevIndex < this._actionBarIcons.Count && (UnityEngine.Object) this._actionBarIcons[this._prevIndex].ItemImage != (UnityEngine.Object) null)
        this._actionBarIcons[this._prevIndex].ItemImage.Contract();
      if (this._index >= 0 && this._index < this._actionBarIcons.Count && (UnityEngine.Object) this._actionBarIcons[this._index].ItemImage != (UnityEngine.Object) null)
        this._actionBarIcons[this._index].ItemImage.Expand();
      this._player.SetUseItem((ushort) this.Items[this._index].item.ID(), this._index);
      if (this._player.IsOwner)
      {
        UnityAction<int> playerUpdatedUseItem = this.playerUpdatedUseItem;
        if (playerUpdatedUseItem != null)
          playerUpdatedUseItem(this.Items[this._index].item.ID());
      }
      this._item = this.Items[this._index].item.ID();
    }
    this._prevIndex = this._index;
  }

  public void SetIndex(int index)
  {
    if (!PlayerInput.AllowChangeActionBarItem)
      return;
    this._index = index;
  }

  public void SetGiftingMode(bool active, UnityAction<Wish.Item> onGiveGift = null)
  {
    this.equipmentPanel.SetActive(!active);
    this.giftingPanel.SetActive(active);
    this._onGiveGift = onGiveGift;
    if (!this.GiftMode & active)
      UIHandler.OnInventoryClosed += new UnityAction(this.GiveGift);
    this.GiftMode = active;
  }

  private void GiveGift()
  {
    UnityAction<Wish.Item> onGiveGift = this._onGiveGift;
    if (onGiveGift != null)
      onGiveGift(this.Items[64 /*0x40*/].item);
    this.RemoveItemAt(64 /*0x40*/);
    UIHandler.OnInventoryClosed -= new UnityAction(this.GiveGift);
    this.SetGiftingMode(false);
  }

  public void SetSellingMode(bool active, UnityAction<Wish.Item> onSellItem = null)
  {
    this.equipmentPanel.SetActive(!active);
    this.sellingPanel.SetActive(active);
    this._onSellItem = onSellItem;
    if (!this.SellMode & active)
      UIHandler.OnInventoryClosed += new UnityAction(this.SellItem);
    this.SellMode = active;
  }

  private void SellItem()
  {
    UnityAction<Wish.Item> onSellItem = this._onSellItem;
    if (onSellItem != null)
      onSellItem(this.Items[65].item);
    this.RemoveItemAt(65);
    UIHandler.OnInventoryClosed -= new UnityAction(this.SellItem);
    this.SetSellingMode(false);
  }

  public float GetStat(StatType stat)
  {
    return 0.0f + this.GetStatValueFromSlot(ArmorType.Hat, 50, 0, stat) + this.GetStatValueFromSlot(ArmorType.Chest, 52, 0, stat) + this.GetStatValueFromSlot(ArmorType.Pants, 56, 0, stat) + this.GetStatValueFromSlot(ArmorType.Gloves, 54, 0, stat) + this.GetStatValueFromSlot(ArmorType.Back, 58, 0, stat) + this.GetStatValueFromSlot(ArmorType.Amulet, 61, 0, stat) + this.GetStatValueFromSlot(ArmorType.Ring, 62, 0, stat) + this.GetStatValueFromSlot(ArmorType.Ring, 63 /*0x3F*/, 1, stat) + this.GetStatValueFromSlot(ArmorType.Keepsake, 60, 0, stat);
  }

  public float GetStatValueFromSlot(
    ArmorType armorType,
    int slotIndex,
    int slotOffset,
    StatType stat)
  {
    float statValueFromSlot = 0.0f;
    ArmorData armorData;
    if (this.Items[slotIndex].item is ArmorItem armorItem && this.currentRealArmor.TryGetValue((armorType, slotOffset), out armorData))
    {
      if ((UnityEngine.Object) armorData != (UnityEngine.Object) null && armorData.stats != null && armorData.stats.Count > 0)
      {
        for (int index = 0; index < armorData.stats.Count; ++index)
        {
          Stat stat1 = armorData.stats[index];
          if (stat1.statType == stat)
          {
            bool node = GameSave.Exploration.GetNode("Exploration10d");
            if (((armorData.id == 6108 || armorData.id >= 6132 && armorData.id <= 6146 ? 1 : (armorData.id < 6150 ? 0 : (armorData.id <= 6157 ? 1 : 0))) & (node ? 1 : 0)) != 0)
            {
              statValueFromSlot += stat1.value * (float) (1.0 + 0.20000000298023224 * (double) GameSave.Exploration.GetNodeAmount("Exploration10d"));
              break;
            }
            statValueFromSlot += stat1.value;
            break;
          }
        }
      }
      if (armorItem.BonusStats != null && armorItem.BonusStats.Count > 0)
      {
        foreach (Stat bonusStat in armorItem.BonusStats)
        {
          if (bonusStat.statType == stat)
            statValueFromSlot += bonusStat.value;
        }
      }
    }
    return statValueFromSlot;
  }

  public void LoadPlayerInventory()
  {
    this.LoadInventory(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Items);
    this.LockIcons(true);
  }

  public void SavePlayerInventory() => SingletonBehaviour<GameSave>.Instance.SavePlayerInventory();

  public static int GetIndexByArmorType(ArmorType armorType)
  {
    switch (armorType)
    {
      case ArmorType.Chest:
        return 52;
      case ArmorType.Pants:
        return 56;
      case ArmorType.Gloves:
        return 54;
      case ArmorType.Hat:
        return 50;
      case ArmorType.Back:
        return 58;
      case ArmorType.Ring:
        return 62;
      case ArmorType.Amulet:
        return 61;
      case ArmorType.Keepsake:
        return 60;
      default:
        return -1;
    }
  }

  public static int GetVanityIndexByArmorType(ArmorType armorType)
  {
    switch (armorType)
    {
      case ArmorType.Chest:
        return 53;
      case ArmorType.Pants:
        return 57;
      case ArmorType.Gloves:
        return 55;
      case ArmorType.Hat:
        return 51;
      case ArmorType.Back:
        return 59;
      case ArmorType.Ring:
        return 62;
      case ArmorType.Amulet:
        return 61;
      case ArmorType.Keepsake:
        return 60;
      default:
        return -1;
    }
  }

  public void SetHatAndBackHiddenTemporarily()
  {
    this.visibilityToggles[0].SetVisible(false, false);
    this.visibilityToggles[4].SetVisible(false, false);
  }

  public void ResetHatAndBackVisiblity()
  {
    this.visibilityToggles[0].Intialize();
    this.visibilityToggles[4].Intialize();
  }

  public void SetHatEnabledTemporarily() => this.visibilityToggles[0].SetVisible(true);

  public void SetHatDisableTemporarily() => this.visibilityToggles[0].SetVisible(false);

  public void ResetHatVisiblity() => this.visibilityToggles[0].Intialize();

  public ushort GetArmorID(ArmorType armorType)
  {
    switch (armorType)
    {
      case ArmorType.Chest:
        if (!this.visibilityToggles[1].Visible)
          return 0;
        break;
      case ArmorType.Pants:
        if (!this.visibilityToggles[3].Visible)
          return 0;
        break;
      case ArmorType.Gloves:
        if (!this.visibilityToggles[2].Visible)
          return 0;
        break;
      case ArmorType.Hat:
        if (!this.visibilityToggles[0].Visible)
          return 0;
        break;
      case ArmorType.Back:
        if (!this.visibilityToggles[4].Visible)
          return 0;
        break;
    }
    int indexByArmorType1 = PlayerInventory.GetIndexByArmorType(armorType);
    int indexByArmorType2 = PlayerInventory.GetVanityIndexByArmorType(armorType);
    return this.Items[indexByArmorType2].item.ID() != 0 ? (ushort) this.Items[indexByArmorType2].item.ID() : (ushort) this.Items[indexByArmorType1].item.ID();
  }

  private void EquipArmor(int index, int vanityIndex, bool visible, ArmorType armorType)
  {
    if (!visible)
    {
      ArmorData armorData;
      if (this.currentArmor.TryGetValue((armorType, 0), out armorData))
      {
        if ((UnityEngine.Object) armorData != (UnityEngine.Object) null)
          this._player.AnimationLayers.UnequipArmor(armorType);
      }
      else
        this._player.AnimationLayers.UnequipArmor(armorType);
      this.currentArmor[(armorType, 0)] = (ArmorData) null;
    }
    else
    {
      int num = this.Items[vanityIndex].item.ID() != 0 ? 1 : 0;
      Wish.Item obj1 = this.Items[vanityIndex].item;
      Wish.Item obj2 = this.Items[index].item;
      Wish.Item obj3 = num != 0 ? obj1 : obj2;
      if (obj3.ID() > 0)
      {
        Action<ArmorData> armorDataNormal = this.GetArmorDataNormal(armorType);
        Database.GetData<ArmorData>(obj3.ID(), armorDataNormal);
      }
      else
      {
        ArmorData armorData;
        if (this.currentArmor.TryGetValue((armorType, 0), out armorData))
        {
          if ((UnityEngine.Object) armorData != (UnityEngine.Object) null)
            this._player.AnimationLayers.UnequipArmor(armorType);
        }
        else
          this._player.AnimationLayers.UnequipArmor(armorType);
        this.currentArmor[(armorType, 0)] = (ArmorData) null;
      }
    }
  }

  private Action<ArmorData> GetArmorDataNormal(ArmorType armorType)
  {
    return (Action<ArmorData>) (armorData =>
    {
      ArmorData armorData1;
      if (this.currentArmor.TryGetValue((armorType, 0), out armorData1))
      {
        if (!((UnityEngine.Object) armorData1 != (UnityEngine.Object) armorData))
          return;
        this._player.AnimationLayers.EquipArmor(armorData);
        this.currentArmor[(armorData.armorType, 0)] = armorData;
      }
      else
      {
        this._player.AnimationLayers.EquipArmor(armorData);
        this.currentArmor[(armorData.armorType, 0)] = armorData;
      }
    });
  }

  private void EquipNonVisualArmor(int index, ArmorType armorType, int count = 0)
  {
    Action<ArmorData> armorDataNonVisual = this.GetArmorDataNonVisual(armorType, count);
    Database.GetData<ArmorData>(this.Items[index].item.ID(), armorDataNonVisual);
  }

  private Action<ArmorData> GetArmorDataNonVisual(ArmorType armorType, int count)
  {
    return (Action<ArmorData>) (armorData =>
    {
      ArmorData armorData1;
      if (this.currentRealArmor.TryGetValue((armorType, count), out armorData1))
      {
        if (!((UnityEngine.Object) armorData1 != (UnityEngine.Object) armorData))
          return;
        armorData1?.UnequipArmor(this._player, false);
        armorData?.EquipArmor(this._player, false);
        this.currentRealArmor[(armorType, count)] = armorData;
      }
      else
      {
        if (!(bool) (UnityEngine.Object) armorData)
          return;
        armorData.EquipArmor(this._player, false);
        this.currentRealArmor[(armorType, count)] = armorData;
      }
    });
  }

  private bool hasArmorChanged(ArmorType armorType, int count, bool currentVisualStatus)
  {
    bool flag1 = false;
    ArmorData armorData1;
    int num = this.currentArmor.TryGetValue((armorType, count), out armorData1) ? 1 : 0;
    ArmorData armorData2;
    bool flag2 = this.currentArmorPrevious.TryGetValue((armorType, count), out armorData2);
    if (num != 0)
    {
      if (!flag2)
        flag1 = true;
      else if ((UnityEngine.Object) armorData1 != (UnityEngine.Object) armorData2)
        flag1 = true;
    }
    else
      flag1 = flag2 || true;
    bool flag3;
    if (this.visualStatusPrevious.TryGetValue(armorType, out flag3))
    {
      if (flag3 != currentVisualStatus)
      {
        this.visualStatusPrevious[armorType] = currentVisualStatus;
        flag1 = true;
      }
    }
    else
    {
      this.visualStatusPrevious.Add(armorType, currentVisualStatus);
      flag1 = true;
    }
    if (flag1)
    {
      if (this.currentArmorPrevious.ContainsKey((armorType, count)))
        this.currentArmorPrevious[(armorType, count)] = armorData1;
      else
        this.currentArmorPrevious.Add((armorType, count), armorData1);
    }
    return flag1;
  }

  private bool hasRealArmorChanged(ArmorType armorType, int count)
  {
    bool flag1 = false;
    ArmorData armorData1;
    int num = this.currentRealArmor.TryGetValue((armorType, count), out armorData1) ? 1 : 0;
    ArmorData armorData2;
    bool flag2 = this.currentRealArmorPrevious.TryGetValue((armorType, count), out armorData2);
    if (num != 0)
    {
      if (!flag2)
        flag1 = true;
      else if ((UnityEngine.Object) armorData1 != (UnityEngine.Object) armorData2)
        flag1 = true;
    }
    else
      flag1 = flag2 || true;
    if (flag1)
    {
      if (this.currentRealArmorPrevious.ContainsKey((armorType, count)))
        this.currentRealArmorPrevious[(armorType, count)] = armorData1;
      else
        this.currentRealArmorPrevious.Add((armorType, count), armorData1);
    }
    return flag1;
  }

  private void SetActionBarHotKeys()
  {
    for (int index = 0; index < this._actionBarIcons.Count; ++index)
    {
      switch (index)
      {
        case 0:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot1"));
          break;
        case 1:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot2"));
          break;
        case 2:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot3"));
          break;
        case 3:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot4"));
          break;
        case 4:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot5"));
          break;
        case 5:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot6"));
          break;
        case 6:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot7"));
          break;
        case 7:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot8"));
          break;
        case 8:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot9"));
          break;
        case 9:
          this._actionBarIcons[index].SetActionBarHotKey(PlayerInput.GetKeybind("InventorySlot10"));
          break;
        default:
          this._actionBarIcons[index].SetActionBarHotKey(string.Empty);
          break;
      }
    }
  }

  public void Initialize()
  {
    this._player = Player.Instance;
    UIHandler.OnInventoryOpened += (UnityAction) (() => this.LockIcons(false));
    UIHandler.OnInventoryClosed += (UnityAction) (() => this.LockIcons(true));
    if (!this._initialized)
      this.SetUpInventoryData();
    this.OnInventoryUpdated = this.OnInventoryUpdated + new UnityAction(this.UpdateActionBar);
    this.OnInventoryUpdated = this.OnInventoryUpdated + new UnityAction(this.UpdateUseItem);
    this.OnAddedItem = this.OnAddedItem + (UnityAction<int>) (x =>
    {
      switch (x)
      {
        case 201:
        case 202:
        case 203:
        case 204:
        case 205:
        case 4000:
        case 4001:
        case 4002:
        case 4003:
        case 4004:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ObtainedWeapon", true);
          UnityAction onObtainedWeapon = Player.OnObtainedWeapon;
          if (onObtainedWeapon == null)
            break;
          onObtainedWeapon();
          break;
      }
    });
    this._actionBarHighlight.transform.position = this._actionBarIcons[this._index].transform.position;
    this.UpdateActionBar();
    this._index = 0;
    this._prevIndex = -1;
    this.SetActionBarHotKeys();
    this.UpdateUseItem();
    this.OpenMajorPanel(0);
    this.RefreshSpellImages();
    JoystickGlyphs.OnChangedControllerType += new Action(this.SetActionBarHotKeys);
  }

  public void RefreshSpellImages()
  {
    if (!this._initialized)
      return;
    this.spell1Image.Initialize(Player.Instance.Spell1Item);
    this.spell2Image.Initialize(Player.Instance.Spell2Item);
    this.spell3Image.Initialize(Player.Instance.Spell3Item);
    this.spell4Image.Initialize(Player.Instance.Spell4Item);
  }

  public void EnableInventory(int majorPanel = 0)
  {
    this.OpenMajorPanel(majorPanel);
    this.SetGiftingMode(false);
  }

  public void OpenMajorPanel(int panelIndex)
  {
    for (int index = 0; index < this._panels.Count; ++index)
      this._panels[index].gameObject.SetActive(index == panelIndex);
    this.majorTabIndex = panelIndex;
    if (panelIndex == 0)
      this.OpenCurrencies();
    else
      this.CloseCurrencies();
    this.SelectTab(this.tabs[panelIndex], panelIndex);
  }

  public void SelectTab(Image tab, int index)
  {
    foreach (Image tab1 in this.tabs)
    {
      if ((UnityEngine.Object) tab1 == (UnityEngine.Object) tab)
      {
        tab1.transform.DOLocalMoveY(6f, 0.25f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
        DOTweenModuleUI.DOColor(tab1, Color.white, 0.25f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
        EventSystem.current.SetSelectedGameObject((GameObject) null);
        EventSystem.current.SetSelectedGameObject(tab1.gameObject);
      }
      else
      {
        tab1.transform.DOLocalMoveY(-1f, 0.25f).SetUpdate<TweenerCore<Vector3, Vector3, VectorOptions>>(true);
        DOTweenModuleUI.DOColor(tab1, new Color(0.5f, 0.5f, 0.5f, 1f), 0.25f).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(true);
      }
    }
  }

  public void PlaySound()
  {
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.changeTabsSound, 0.3f, immediately: true);
  }

  public bool IsMapOpen() => this._panels[4].gameObject.activeInHierarchy;

  public bool IsSkillTreeOpen() => this._panels[1].gameObject.activeInHierarchy;

  public bool IsRelationshipPanelOpen() => this._panels[2].gameObject.activeInHierarchy;

  public bool IsQuestLogOpen() => this._panels[3].gameObject.activeInHierarchy;

  public bool IsEncylopediaOpen() => this._panels[6].gameObject.activeInHierarchy;

  public bool IsSettingsOpen() => this._panels[7].gameObject.activeInHierarchy;

  public void OpenCurrencies()
  {
    for (int index = 0; index < this.currencyRect.Count; ++index)
    {
      this.currencyRect[index].sizeDelta = new Vector2(36f, 26f);
      this.currencyText[index].SetActive(false);
    }
    this.DelayOneFrame((Action) (() =>
    {
      for (int index1 = 0; index1 < this.currencyRect.Count; ++index1)
      {
        RectTransform target = this.currencyRect[index1];
        int index = index1;
        target.DOKill();
        target.DOSizeDelta(new Vector2(100f, 26f), 0.4f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.OutBack).SetDelay<TweenerCore<Vector2, Vector2, VectorOptions>>((float) ((double) index1 * 0.039999999105930328 + 0.15000000596046448)).OnStart<TweenerCore<Vector2, Vector2, VectorOptions>>((TweenCallback) (() => this.currencyText[index].SetActive(true))).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
      }
    }));
  }

  public void CloseCurrencies()
  {
    this.DelayOneFrame((Action) (() =>
    {
      for (int index1 = 0; index1 < this.currencyRect.Count; ++index1)
      {
        RectTransform target = this.currencyRect[index1];
        int index = index1;
        target.DOKill();
        target.DOSizeDelta(new Vector2(36f, 26f), 0.4f).SetEase<TweenerCore<Vector2, Vector2, VectorOptions>>(Ease.InBack).SetDelay<TweenerCore<Vector2, Vector2, VectorOptions>>((float) ((double) (this.currencyRect.Count - index1 - 1) * 0.039999999105930328 + 0.15000000596046448)).OnComplete<TweenerCore<Vector2, Vector2, VectorOptions>>((TweenCallback) (() => this.currencyText[index].SetActive(false))).SetUpdate<TweenerCore<Vector2, Vector2, VectorOptions>>(true);
      }
    }));
  }
}
