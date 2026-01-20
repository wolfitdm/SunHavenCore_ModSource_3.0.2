// Decompiled with JetBrains decompiler
// Type: Wish.CraftingTable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class CraftingTable : Decoration, IInteractable
{
  public bool HasTabs;
  private bool hasMats;
  private string filter;
  private string tabFilter;
  private bool useNearbyChests = true;
  private List<Recipe> _saveCraftingRecipes = new List<Recipe>();
  private List<Recipe> _reversedSavedCraftingRecipes = new List<Recipe>();
  private Tween filterTween;
  [SerializeField]
  private float craftSpeedMultiplier = 1f;
  [SerializeField]
  protected bool requireRelationship;
  [SerializeField]
  private string interactText = "Craft";
  [SerializeField]
  private string interactTextKey;
  [SerializeField]
  private GameObject ui;
  [SerializeField]
  private List<Recipe> _craftingRecipes = new List<Recipe>();
  [SerializeField]
  private RecipeList recipeList;
  private Dictionary<Recipe, CraftingPanel> craftingPanels = new Dictionary<Recipe, CraftingPanel>();
  [SerializeField]
  private CraftingPanel _craftingPanelPrefab;
  [SerializeField]
  private CraftingPanel _skillTomeCraftingPanel;
  [SerializeField]
  private CraftingUI craftingUI;
  [SerializeField]
  private CraftingNotificationBubble _notificationBubblePrefab;
  private Dictionary<int, CraftingNotificationBubble> _bubbles = new Dictionary<int, CraftingNotificationBubble>();
  private Coroutine craftRoutine;
  private List<Coroutine> craftRoutines = new List<Coroutine>();
  protected CraftingTableData craftingData;
  protected bool opening;
  protected Animator animator;
  private float queueTime;
  private HashSet<Tween> craftTweens = new HashSet<Tween>();
  private List<CraftingPanel> craftingPanelsList = new List<CraftingPanel>();
  [SerializeField]
  private AudioClip craftSound;
  [SerializeField]
  private float craftSoundVol = 0.65f;
  private Coroutine openRoutine;
  private Coroutine initializePanelsRoutine;
  private bool needsRefresh;

  private void InitializeSortFilterUI()
  {
    this._saveCraftingRecipes = this._craftingRecipes;
    this._reversedSavedCraftingRecipes = new List<Recipe>();
    for (int index = this._craftingRecipes.Count - 1; index >= 0; --index)
      this._reversedSavedCraftingRecipes.Add(this._craftingRecipes[index]);
    this.craftingUI.sortHasMats.onValueChanged.AddListener((UnityAction<bool>) (x => this.ToggleHasMats(x)));
    this.craftingUI.sortUseNearbyChests.onValueChanged.AddListener((UnityAction<bool>) (x => this.ToggleUseNearbyChests(x)));
    this.craftingUI.sortUseNearbyChests.SetIsOnWithoutNotify(this.useNearbyChests);
    this.craftingUI.sortLowToHighPriceToggle.onValueChanged.AddListener((UnityAction<bool>) (x => this.TogglePriceSorting(!x)));
    this.craftingUI.sortLowToHighRarityToggle.onValueChanged.AddListener((UnityAction<bool>) (x => this.ToggleRaritySorting(x)));
    this.craftingUI.sortByInput.onValueChanged.AddListener((UnityAction<string>) (_param1 => this.Filter(this.craftingUI.sortByInput.text)));
  }

  public void ResetSorting()
  {
    this._craftingRecipes = this._saveCraftingRecipes;
    foreach (KeyValuePair<Recipe, CraftingPanel> craftingPanel in this.craftingPanels)
      craftingPanel.Value.gameObject.SetActive(true);
    this.Initialize();
  }

  public void ResetFiltersAndSorting()
  {
    this.filter = "";
    this.tabFilter = "";
    this._craftingRecipes = this._saveCraftingRecipes;
  }

  public void ToggleHasMats(bool active)
  {
    this.hasMats = active;
    this.Initialize(false);
  }

  public void ToggleUseNearbyChests(bool active)
  {
    this.useNearbyChests = active;
    this.Initialize(false);
  }

  private void TogglePriceSorting(bool rarity)
  {
    this._craftingRecipes = this.SortList(2, rarity);
    this.Initialize(false);
  }

  private void ToggleRaritySorting(bool rarity)
  {
    this._craftingRecipes = this.SortList(1, rarity);
    this.Initialize(false);
  }

  public List<Recipe> SortList(int sortBy, bool dir)
  {
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.sortItems, 0.35f);
    switch (sortBy)
    {
      case 1:
        return !dir ? this._reversedSavedCraftingRecipes : this._saveCraftingRecipes;
      case 2:
        return !dir ? this._craftingRecipes.OrderBy<Recipe, float>((Func<Recipe, float>) (recipe => SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[recipe.output2.id].sellPrice * (float) recipe.output2.amount)).ToList<Recipe>() : this._craftingRecipes.OrderByDescending<Recipe, float>((Func<Recipe, float>) (recipe => SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[recipe.output2.id].sellPrice * (float) recipe.output2.amount)).ToList<Recipe>();
      case 3:
        return !dir ? this._craftingRecipes.OrderBy<Recipe, ItemRarity>((Func<Recipe, ItemRarity>) (recipe => SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[recipe.output2.id].rarity)).ToList<Recipe>() : this._craftingRecipes.OrderByDescending<Recipe, ItemRarity>((Func<Recipe, ItemRarity>) (recipe => SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[recipe.output2.id].rarity)).ToList<Recipe>();
      default:
        return new List<Recipe>();
    }
  }

  public void Filter(string filterBy)
  {
    Tween filterTween = this.filterTween;
    if (filterTween != null)
      filterTween.Kill();
    this.filterTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      this.filter = filterBy;
      this.Initialize(false);
    }));
  }

  public void FilterTab(string filterBy)
  {
    Tween filterTween = this.filterTween;
    if (filterTween != null)
      filterTween.Kill();
    this.tabFilter = filterBy;
    this.Initialize(false);
  }

  public void SelectTab(Image tab)
  {
    foreach (Image tab1 in this.craftingUI.tabs)
    {
      if ((UnityEngine.Object) tab1 == (UnityEngine.Object) tab)
      {
        tab1.transform.DOLocalMoveY(0.0f, 0.25f);
        DOTweenModuleUI.DOColor(tab1, Color.white, 0.25f);
      }
      else
      {
        tab1.transform.DOLocalMoveY(-2f, 0.25f);
        DOTweenModuleUI.DOColor(tab1, new Color(0.5f, 0.5f, 0.5f, 1f), 0.25f);
      }
    }
  }

  private float CraftSpeedMultiplier
  {
    get
    {
      return this.craftSpeedMultiplier * (Player.Instance.GetStat(StatType.CraftingSpeed) + (GameSave.CurrentCharacter.race == (byte) 0 ? 1.2f : 1f));
    }
  }

  public override bool Breakable
  {
    get
    {
      if (this.craftingData == null)
        return true;
      return this.craftingData.completeItems.Count == 0 && this.craftingData.items.Count == 0;
    }
  }

  public Transform Transform => this.transform;

  protected bool Full
  {
    get => this.craftingData != null && this.craftingData.completeItems.Count > 0 && !this.opening;
  }

  public List<Inventory> allInventories
  {
    get
    {
      List<Inventory> allInventories = new List<Inventory>()
      {
        Player.Instance.Inventory
      };
      if (this.useNearbyChests)
        allInventories.AddRange((IEnumerable<Inventory>) ChestManager.inventories);
      return allInventories;
    }
  }

  protected override void Awake()
  {
    base.Awake();
    if ((bool) (UnityEngine.Object) this.recipeList)
      this._craftingRecipes = this.recipeList.craftingRecipes;
    this.animator = this.GetComponent<Animator>();
    this.ui.SetActive(false);
    this.DisableSliders();
    this.craftingUI.cancelButton.onClick.AddListener(new UnityAction(this.CancelCrafting));
    this.craftingUI.closeButton.onClick.AddListener(new UnityAction(this.CloseUI));
    this.InitializeSortFilterUI();
  }

  private void Start()
  {
    for (int index1 = 0; index1 < this.craftingUI.craftingQueueCancelButtons.Count; ++index1)
    {
      UnityEngine.UI.Button queueCancelButton = this.craftingUI.craftingQueueCancelButtons[index1];
      int index = index1;
      queueCancelButton.onClick.AddListener((UnityAction) (() => this.CancelCraft(index)));
    }
    foreach (Recipe craftingRecipe in this._craftingRecipes)
    {
      foreach (SerializedItemData serializedItemData in craftingRecipe.Input)
        Database.GetData<ItemData>(serializedItemData.id, (Action<ItemData>) null);
      Database.GetData<ItemData>(craftingRecipe.output2.id, (Action<ItemData>) null);
    }
  }

  private void LateUpdate()
  {
    if (!this.needsRefresh)
      return;
    this.Refresh();
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.requireRelationship && (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships.ContainsKey("Lynn") || (double) SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships["Lynn"] < 15.0))
    {
      Player.Instance.AddPauseObject("crafting");
      DialogueController.Instance.SetDefaultBox();
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Examinable_LynnAnvil_01
        }
      }, (UnityAction) (() => Player.Instance.RemovePauseObject("crafting")), ignoreDialogueOnGoing: true);
    }
    else if (this.Full)
      this.openRoutine = this.StartCoroutine(this.OpenRoutine());
    else
      this.OpenUI();
  }

  public void EndInteract(int interactType) => this.CloseUI();

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public new InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.Full ? ScriptLocalization.PickupItems : LocalizeText.TranslateText(this.interactTextKey, this.interactText)
        }
      };
    }
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (!Decoration.DeserializeMeta<CraftingTableData>(decorationData.meta, ref this.craftingData))
    {
      this.craftingData.items = (IList<ItemCraftInfo>) new List<ItemCraftInfo>();
      this.craftingData.completeItems = (IList<ItemAmount>) new List<ItemAmount>();
    }
    this.SetupCraftingQueue();
  }

  public virtual void CloseUI()
  {
    if (this.ui.activeSelf && (bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.ui.transform.GetChild(0));
    UIHandler.Instance.CloseExternalUI(this.ui);
    Player.Instance.Inventory.OnInventoryUpdated -= new UnityAction(this.NeedsRefresh);
    ChestManager.OnChangedInventories -= new Action(this.NeedsRefresh);
    GlobalEvents.OnCoinsChanged -= new Action(this.NeedsRefresh);
    GlobalEvents.OnOrbsChanged -= new Action(this.NeedsRefresh);
    GlobalEvents.OnTicketsChanged -= new Action(this.NeedsRefresh);
    this.craftingUI.sortByInput.text = "";
    this.hasMats = false;
    this.craftingUI.sortHasMats.SetIsOnWithoutNotify(false);
    this.craftingUI.sortLowToHighPriceToggle.SetIsOnWithoutNotify(false);
    this.craftingUI.sortHighToLowPriceToggle.SetIsOnWithoutNotify(false);
    this.craftingUI.sortLowToHighRarityToggle.SetIsOnWithoutNotify(true);
    this.craftingUI.sortHighToLowRarityToggle.SetIsOnWithoutNotify(false);
  }

  public override void SaveMeta()
  {
    this.meta = ZeroFormatterSerializer.Serialize<CraftingTableData>(this.craftingData);
  }

  public override void SendNewMeta(byte[] newMeta)
  {
    UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
    if (decorationMetaUpdated == null)
      return;
    decorationMetaUpdated(this.Position, this.sceneID, newMeta);
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    if (!Decoration.DeserializeMeta<CraftingTableData>(newMeta, ref this.craftingData))
    {
      this.craftingData.items = (IList<ItemCraftInfo>) new List<ItemCraftInfo>();
      this.craftingData.completeItems = (IList<ItemAmount>) new List<ItemAmount>();
    }
    this.SaveMeta();
    this.ResetCraftingTable();
    this.SetupCraftingQueue();
  }

  private void ResetCraftingTable()
  {
    if ((UnityEngine.Object) this.animator != (UnityEngine.Object) null)
      this.animator.SetBool("Crafting", false);
    this.ResetBubbles();
    foreach (Tween craftTween in this.craftTweens)
    {
      if (craftTween != null)
        craftTween.Kill();
    }
    this.craftTweens.Clear();
    this.DisableSliders();
    this.SetCraftingQueueImages();
  }

  private void SetCraftingQueueImages()
  {
    foreach (ItemImage craftingQueueImage in this.craftingUI.craftingQueueImages)
    {
      craftingQueueImage.Initialize((Item) null);
      craftingQueueImage.gameObject.SetActive(false);
      craftingQueueImage.SetAmount("", 0);
    }
    int index1 = 0;
    for (int index2 = 0; index2 < this.craftingData.items.Count; ++index2)
    {
      if (index1 < this.craftingUI.craftingQueueImages.Count)
      {
        ItemImage craftingQueueImage1 = this.craftingUI.craftingQueueImages[index1];
        ItemImage craftingQueueImage2 = this.craftingUI.craftingQueueImages[Mathf.Max(0, index1 - 1)];
        ItemCraftInfo itemCraftInfo = this.craftingData.items[index2];
        if (index1 < this.craftingUI.craftingQueueImages.Count)
        {
          if (craftingQueueImage2.Item != null && craftingQueueImage2.Item.EquivalentItem((object) itemCraftInfo.item))
          {
            int amount = craftingQueueImage2.Amount + itemCraftInfo.amount;
            craftingQueueImage2.SetAmount(amount.ToString(), amount);
          }
          else
          {
            craftingQueueImage1.Initialize(itemCraftInfo.item, false);
            craftingQueueImage1.SetAmount(itemCraftInfo.amount.ToString(), itemCraftInfo.amount);
            craftingQueueImage1.gameObject.SetActive(true);
            ++index1;
          }
        }
      }
    }
  }

  public void Initialize(bool selectNavElement = true)
  {
    this.craftingUI.titleText.text = LocalizeText.TranslateText(this.interactTextKey, this.interactText);
    if (this.initializePanelsRoutine != null)
      this.StopCoroutine(this.initializePanelsRoutine);
    this.craftingPanels.Clear();
    foreach (Component component in this.craftingUI.craftingPane)
      DestroyUtilities.DestroyDebug((UnityEngine.Object) component.gameObject);
    this.initializePanelsRoutine = this.StartCoroutine(this.InitializeCraftingPanelsRoutine(selectNavElement));
  }

  public void CancelInitialize() => this.StopCoroutine(this.initializePanelsRoutine);

  private IEnumerator InitializeCraftingPanelsRoutine(bool selectNavElement)
  {
    CraftingTable craftingTable = this;
    int j = 0;
    craftingTable.craftingPanelsList.Clear();
    for (int i = 0; i < craftingTable._craftingRecipes.Count; ++i)
    {
      Recipe craftingRecipe = craftingTable._craftingRecipes[i];
      foreach (Progress characterProgressToken in craftingRecipe.characterProgressTokens)
      {
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(characterProgressToken.progressID))
          goto label_36;
      }
      foreach (Progress worldProgressToken in craftingRecipe.worldProgressTokens)
      {
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(worldProgressToken.progressID))
          goto label_36;
      }
      foreach (QuestAsset questProgressToken in craftingRecipe.questProgressTokens)
      {
        if (!Player.Instance.QuestList.QuestComplete(questProgressToken.name))
          goto label_36;
      }
      CraftingPanel craftingPanel;
      if (!craftingTable.hasMats || craftingTable.CanCraft(craftingRecipe, 1))
      {
        bool flag = false;
        if (craftingRecipe is SkillTomeRecipe skillTomeRecipe)
        {
          flag = true;
          if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(skillTomeRecipe.progress.progressID))
            goto label_36;
        }
        if (!craftingTable.filter.IsNullOrWhitespace())
        {
          foreach (SerializedItemDataNamedAmount itemDataNamedAmount in craftingRecipe.Input)
          {
            if (itemDataNamedAmount.name.IndexOf(craftingTable.filter, StringComparison.OrdinalIgnoreCase) >= 0)
              goto label_27;
          }
          if (craftingRecipe.output2.name.IndexOf(craftingTable.filter, StringComparison.OrdinalIgnoreCase) < 0 && !craftingTable.filter.IsNullOrWhitespace())
            goto label_36;
        }
        else if (!craftingTable.tabFilter.IsNullOrWhitespace() && !craftingRecipe.tabFilter.Equals(craftingTable.tabFilter))
          goto label_36;
label_27:
        craftingPanel = UnityEngine.Object.Instantiate<CraftingPanel>(flag ? craftingTable._skillTomeCraftingPanel : craftingTable._craftingPanelPrefab, craftingTable.craftingUI.craftingPane);
        float time = Time.realtimeSinceStartup;
        CanvasGroup component = craftingPanel.transform.GetChild(0).GetComponent<CanvasGroup>();
        if ((bool) (UnityEngine.Object) component)
          component.alpha = 0.0f;
        bool loaded = false;
        craftingPanel.Initialize(craftingTable, craftingRecipe, craftingTable.CraftSpeedMultiplier, (Action) (() => loaded = true));
        while (!loaded)
          yield return (object) null;
        craftingTable.craftingPanels.Add(craftingRecipe, craftingPanel);
        craftingPanel.transform.GetChild(0).DOUIFadeIn(30f);
        if (i == 0)
          craftingPanel.buyButton.gameObject.AddComponent<SelectUIOnEnable>();
        ++j;
        yield return (object) new WaitForSecondsRealtime((float) (0.02500000037252903 - ((double) Time.realtimeSinceStartup - (double) time)));
      }
label_36:
      craftingRecipe = (Recipe) null;
      craftingPanel = (CraftingPanel) null;
    }
  }

  public void NeedsRefresh() => this.needsRefresh = true;

  public void Refresh()
  {
    foreach (KeyValuePair<Recipe, CraftingPanel> craftingPanel in this.craftingPanels)
      craftingPanel.Value.Initialize(this, craftingPanel.Key, this.CraftSpeedMultiplier);
    this.needsRefresh = false;
  }

  public void Craft(Recipe recipe, int amount = 1)
  {
    if (!this.CanCraft(recipe, amount))
      return;
    if (this.craftingData.items.Count <= 0)
      this.queueTime = 0.0f;
    if ((double) this.queueTime <= 0.0)
      this.craftingData.timeStart = Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time);
    for (int index = 0; index < amount; ++index)
    {
      List<ItemAmount> allRemovedItems = new List<ItemAmount>();
      foreach (SerializedItemDataNamedAmount itemDataNamedAmount in recipe.Input)
      {
        int amount1 = recipe.ModifiedAmount(itemDataNamedAmount.amount, itemDataNamedAmount.id, recipe.output2.id, recipe.isFood);
        if (itemDataNamedAmount.name == "Mana")
        {
          int mana = amount1;
          Player.Instance.UseMana((float) mana);
        }
        else if (itemDataNamedAmount.name == "Health")
        {
          int num = amount1;
          Player.Instance.Health -= (float) num;
        }
        else
        {
          switch (itemDataNamedAmount.id)
          {
            case 60000:
              Player.Instance.AddMoneyAndRegisterSource(-amount1, 60101, 1, MoneySource.Exploration, showNotification: true);
              allRemovedItems.Add(new ItemAmount()
              {
                item = (Item) new NormalItem(itemDataNamedAmount.id),
                amount = amount1
              });
              continue;
            case 60001:
              Player.Instance.AddOrbsAndRegisterSource(-amount1, 60101, 1, MoneySource.Exploration, showNotification: true);
              allRemovedItems.Add(new ItemAmount()
              {
                item = (Item) new NormalItem(itemDataNamedAmount.id),
                amount = amount1
              });
              continue;
            case 60002:
              Player.Instance.AddTicketsAndRegisterSource(-amount1, 60101, 1, MoneySource.Exploration, showNotification: true);
              allRemovedItems.Add(new ItemAmount()
              {
                item = (Item) new NormalItem(itemDataNamedAmount.id),
                amount = amount1
              });
              continue;
            default:
              using (List<Inventory>.Enumerator enumerator = this.allInventories.GetEnumerator())
              {
                while (enumerator.MoveNext())
                {
                  Inventory current = enumerator.Current;
                  List<ItemAmount> collection = current.RemoveItem(itemDataNamedAmount.id, amount1);
                  Chest chest;
                  if (collection.Count > 0 && GameManager.Multiplayer && ChestManager.associatedChests.TryGetValue(current, out chest))
                    chest.UpdateChestForMultiplayer();
                  allRemovedItems.AddRange((IEnumerable<ItemAmount>) collection);
                  foreach (ItemAmount itemAmount in collection)
                    amount1 -= itemAmount.amount;
                  if (amount1 <= 0)
                    break;
                }
                continue;
              }
          }
        }
      }
      Database.GetData<ItemData>(recipe.output2.id, (Action<ItemData>) (data =>
      {
        Item obj = data.GenerateItem(allRemovedItems);
        float num = recipe.GetHoursToCraft(this.CraftSpeedMultiplier) * Settings.DaySpeedMultiplier;
        ItemCraftInfo itemCraftInfo = new ItemCraftInfo()
        {
          item = obj,
          craftTime = num,
          amount = recipe.output2.amount,
          input = (IList<ItemAmount>) allRemovedItems
        };
        this.craftingData.items.Add(itemCraftInfo);
        this.queueTime += itemCraftInfo.craftTime;
      }));
    }
    recipe.Craft();
    this.SetupCraftingQueue();
    if (recipe is SkillTomeRecipe)
      this.Initialize();
    else
      this.Refresh();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void CancelCrafting()
  {
    foreach (ItemCraftInfo itemCraftInfo in (IEnumerable<ItemCraftInfo>) this.craftingData.items)
    {
      if (itemCraftInfo.input != null && itemCraftInfo.input.Count > 0)
      {
        foreach (ItemAmount itemAmount in (IEnumerable<ItemAmount>) itemCraftInfo.input)
          Player.Instance.Inventory.AddItem(itemAmount.item, itemAmount.amount, 0, true);
      }
    }
    foreach (Coroutine craftRoutine in this.craftRoutines)
    {
      if (craftRoutine != null)
        this.StopCoroutine(craftRoutine);
    }
    this.craftingData.items.Clear();
    this.ResetCraftingTable();
    this.SetupCraftingQueue();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public void CancelCraft(int index)
  {
    Item obj = this.craftingUI.craftingQueueImages[index].Item;
    List<ItemCraftInfo> list = this.craftingData.items.ToList<ItemCraftInfo>();
    for (int index1 = 0; index1 < list.Count; ++index1)
    {
      ItemCraftInfo itemCraftInfo = list[index1];
      if (itemCraftInfo.item.EquivalentItem((object) obj))
      {
        foreach (ItemAmount itemAmount in (IEnumerable<ItemAmount>) itemCraftInfo.input)
          Player.Instance.Inventory.AddItem(itemAmount.item, itemAmount.amount, 0, true);
        this.craftingData.items.RemoveAt(this.craftingData.items.IndexOf(itemCraftInfo));
      }
    }
    foreach (Coroutine craftRoutine in this.craftRoutines)
    {
      if (craftRoutine != null)
        this.StopCoroutine(craftRoutine);
    }
    this.SetupCraftingQueue();
    if (this.craftingData.items.Count <= 0 && (UnityEngine.Object) this.animator != (UnityEngine.Object) null)
      this.animator.SetBool("Crafting", false);
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public bool CanCraft(Recipe recipe, int amount)
  {
    using (List<SerializedItemDataNamedAmount>.Enumerator enumerator1 = recipe.Input.GetEnumerator())
    {
label_18:
      while (enumerator1.MoveNext())
      {
        SerializedItemDataNamedAmount current1 = enumerator1.Current;
        if (current1.name == "Mana")
        {
          int num = recipe.ModifiedAmount(current1.amount, current1.id, recipe.output2.id, recipe.isFood) * amount;
          if ((double) Player.Instance.Mana <= (double) num)
            return false;
        }
        else if (current1.name == "Health")
        {
          int num = recipe.ModifiedAmount(current1.amount, current1.id, recipe.output2.id, recipe.isFood) * amount;
          if ((double) Player.Instance.Health <= (double) num)
            return false;
        }
        else
        {
          int num1 = 0;
          int num2 = recipe.ModifiedAmount(current1.amount, current1.id, recipe.output2.id, recipe.isFood) * amount;
          switch (current1.id)
          {
            case 60000:
              if (num1 + GameSave.Coins < num2)
                break;
              continue;
            case 60001:
              if (num1 + GameSave.Orbs < num2)
                break;
              continue;
            case 60002:
              if (num1 + GameSave.Tickets < num2)
                break;
              continue;
            default:
              using (List<Inventory>.Enumerator enumerator2 = this.allInventories.GetEnumerator())
              {
                while (enumerator2.MoveNext())
                {
                  Inventory current2 = enumerator2.Current;
                  num1 += current2.GetAmount(current1.id);
                  if (num1 >= num2)
                    goto label_18;
                }
                break;
              }
          }
          return false;
        }
      }
    }
    return true;
  }

  public void PlaySound()
  {
    AudioManager.Instance.PlayOneShot(this.craftSound, this.transform.position, this.craftSoundVol);
  }

  protected void OpenUI()
  {
    this.ResetFiltersAndSorting();
    UIHandler.Instance.OpenUI(this.ui, this.transform);
    Player.Instance.Inventory.OnInventoryUpdated += new UnityAction(this.NeedsRefresh);
    ChestManager.OnChangedInventories += new Action(this.NeedsRefresh);
    GlobalEvents.OnCoinsChanged += new Action(this.NeedsRefresh);
    GlobalEvents.OnOrbsChanged += new Action(this.NeedsRefresh);
    GlobalEvents.OnTicketsChanged += new Action(this.NeedsRefresh);
    this.Refresh();
    this.SelectTab(this.craftingUI.tabs[0]);
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.ui.transform.GetChild(0));
    this.Initialize();
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.StopAllCoroutines();
    foreach (Tween craftTween in this.craftTweens)
    {
      if (craftTween != null)
        craftTween.Kill();
    }
    this.craftTweens.Clear();
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      return;
    SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.ui.transform.GetChild(0));
  }

  private IEnumerator DelayCraft(float delay, ItemCraftInfo itemCraftInfo)
  {
    Tween newTween = (Tween) null;
    if ((double) delay < 0.0)
    {
      this.craftingUI.value = -delay / itemCraftInfo.craftTime;
      this.craftingUI.worldProgressSlider.value = this.craftingUI.value;
      this.craftingUI.screenProgressSlider.value = this.craftingUI.value;
      newTween = DOVirtual.DelayedCall(itemCraftInfo.craftTime + delay, (TweenCallback) (() =>
      {
        this.queueTime -= itemCraftInfo.craftTime;
        this.FinishItem(itemCraftInfo);
        this.craftTweens.Remove(newTween);
      }), false).OnUpdate<Tween>((TweenCallback) (() =>
      {
        this.craftingUI.worldProgressSlider.gameObject.SetActive(true);
        this.craftingUI.value += Time.deltaTime / itemCraftInfo.craftTime;
        if ((double) this.craftingUI.value - (double) this.craftingUI.worldProgressSlider.value > 0.02500000037252903)
        {
          this.craftingUI.worldProgressSlider.value = this.craftingUI.value;
          this.craftingUI.screenProgressSlider.value = this.craftingUI.value;
        }
        if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
          return;
        this.animator.SetBool("Crafting", true);
      }));
      this.craftTweens.Add(newTween);
    }
    else
    {
      yield return (object) new WaitForSeconds(delay);
      this.craftingUI.value = 0.0f;
      this.craftingUI.worldProgressSlider.value = this.craftingUI.value;
      this.craftingUI.screenProgressSlider.value = this.craftingUI.value;
      newTween = DOVirtual.DelayedCall(itemCraftInfo.craftTime, (TweenCallback) (() =>
      {
        this.queueTime -= itemCraftInfo.craftTime;
        this.FinishItem(itemCraftInfo);
        this.craftTweens.Remove(newTween);
      }), false).OnUpdate<Tween>((TweenCallback) (() =>
      {
        this.craftingUI.worldProgressSlider.gameObject.SetActive(true);
        this.craftingUI.value += Time.deltaTime / itemCraftInfo.craftTime;
        if ((double) this.craftingUI.value - (double) this.craftingUI.worldProgressSlider.value > 0.02500000037252903)
        {
          this.craftingUI.worldProgressSlider.value = this.craftingUI.value;
          this.craftingUI.screenProgressSlider.value = this.craftingUI.value;
        }
        if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
          return;
        this.animator.SetBool("Crafting", true);
      }));
      this.craftTweens.Add(newTween);
    }
  }

  private void FinishItem(ItemCraftInfo item)
  {
    this.craftingData.timeStart = Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time);
    this.craftingData.completeItems.Add(new ItemAmount()
    {
      item = item.item,
      amount = item.amount
    });
    this.craftingData.items.Remove(item);
    this.SetNotificationBubble(item.item, item.amount);
    this.craftingUI.worldProgressSlider.value = 0.0f;
    this.craftingUI.screenProgressSlider.value = 0.0f;
    this.craftingUI.worldProgressSlider.gameObject.SetActive(false);
    if ((UnityEngine.Object) this.animator != (UnityEngine.Object) null)
      this.animator.SetBool("Crafting", false);
    this.SetCraftingQueueImages();
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.finishCrafting, this.transform.position);
  }

  private void SetNotificationBubble(Item item, int amount)
  {
    CraftingNotificationBubble notificationBubble;
    CraftingNotificationBubble craftingBubble;
    if (this._bubbles.TryGetValue(item.ID(), out notificationBubble))
    {
      craftingBubble = notificationBubble;
      RectTransform component = craftingBubble.GetComponent<RectTransform>();
      component.DOScale(new Vector3(0.6666667f, 0.6666667f, 0.6666667f) * 1.125f, 0.125f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine);
      component.DOScale(new Vector3(0.6666667f, 0.6666667f, 0.6666667f), 0.125f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.125f);
    }
    else
    {
      craftingBubble = UnityEngine.Object.Instantiate<CraftingNotificationBubble>(this._notificationBubblePrefab, this.craftingUI.notificationContainer.transform.position, this.craftingUI.notificationContainer.rotation, this.craftingUI.notificationContainer);
      this._bubbles[item.ID()] = craftingBubble;
      craftingBubble.gameObject.SetActive(false);
      Database.GetData<ItemData>(item.ID(), (Action<ItemData>) (data =>
      {
        craftingBubble.gameObject.SetActive(true);
        RectTransform component = craftingBubble.GetComponent<RectTransform>();
        component.anchoredPosition = new Vector2(0.0f, 0.75f * (float) this._bubbles.Count);
        component.anchorMax = new Vector2(0.5f, 0.0f);
        component.anchorMin = new Vector2(0.5f, 0.0f);
        component.pivot = new Vector2(0.5f, 0.0f);
        component.localScale = new Vector3(0.25f, 0.25f, 0.25f);
        component.DOScale(new Vector3(0.6666667f, 0.6666667f, 0.6666667f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack);
        craftingBubble.transform.SetAsFirstSibling();
        craftingBubble.notificationImage.sprite = data.icon;
        craftingBubble.notificationImage.preserveAspect = true;
      }));
    }
    int num = 0;
    foreach (ItemAmount completeItem in (IEnumerable<ItemAmount>) this.craftingData.completeItems)
    {
      if (completeItem.item.ID() == item.ID())
        num += completeItem.amount;
    }
    craftingBubble.notificationText.text = "x" + num.ToString();
  }

  private void SetupCraftingQueue()
  {
    foreach (Coroutine craftRoutine in this.craftRoutines)
    {
      if (craftRoutine != null)
        this.StopCoroutine(craftRoutine);
    }
    foreach (Tween craftTween in this.craftTweens)
    {
      if (craftTween != null)
        craftTween.Kill();
    }
    this.craftTweens.Clear();
    this.DisableSliders();
    float num1 = Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time) - this.craftingData.timeStart;
    float timeStart = this.craftingData.timeStart;
    float num2 = 0.0f;
    foreach (ItemAmount completeItem in (IEnumerable<ItemAmount>) this.craftingData.completeItems)
      this.SetNotificationBubble(completeItem.item, completeItem.amount);
    foreach (ItemCraftInfo itemCraftInfo in this.craftingData.items.ToList<ItemCraftInfo>())
    {
      num2 += itemCraftInfo.craftTime;
      if ((double) num1 > (double) num2)
      {
        this.FinishItem(itemCraftInfo);
      }
      else
      {
        this.craftingData.timeStart = timeStart + num2 - itemCraftInfo.craftTime;
        break;
      }
    }
    this.queueTime = 0.0f;
    float num3 = Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time) - this.craftingData.timeStart;
    foreach (ItemCraftInfo itemCraftInfo in this.craftingData.items.ToList<ItemCraftInfo>())
    {
      this.craftRoutines.Add(this.StartCoroutine(this.DelayCraft(this.queueTime - num3, itemCraftInfo)));
      this.queueTime += itemCraftInfo.craftTime;
    }
    if (this.craftingData.completeItems.Count > 0 && this.craftingData.items.Count <= 0 && (UnityEngine.Object) this.animator != (UnityEngine.Object) null)
      this.animator.SetTrigger("Finished");
    this.SetCraftingQueueImages();
  }

  private void DisableSliders()
  {
    this.craftingUI.worldProgressSlider.value = 0.0f;
    this.craftingUI.screenProgressSlider.value = 0.0f;
    this.craftingUI.worldProgressSlider.gameObject.SetActive(false);
  }

  protected IEnumerator OpenRoutine()
  {
    CraftingTable craftingTable = this;
    craftingTable.opening = true;
    if ((UnityEngine.Object) craftingTable.animator != (UnityEngine.Object) null)
      craftingTable.animator.SetTrigger("Collect");
    craftingTable.ResetBubbles();
    List<ItemAmount> completeItems = craftingTable.craftingData.completeItems.ToList<ItemAmount>();
    craftingTable.craftingData.completeItems.Clear();
    craftingTable.SetCraftingQueueImages();
    craftingTable.SaveMeta();
    craftingTable.SendNewMeta(craftingTable.meta);
    for (int i = 0; i < completeItems.Count; ++i)
    {
      Item item = completeItems[i].item.DeepCloneItem();
      Pickup.Spawn((float) ((double) craftingTable.transform.position.x + (double) craftingTable.Size.x / 2.0 / 6.0 - 0.125), craftingTable.transform.position.y, craftingTable.transform.position.z, item, completeItems[i].amount, pickupTime: (float) (0.30000001192092896 + (double) (9 - i) * 0.15000000596046448), spawnForce: 350f);
      Player.Instance.AddMoneyAndRegisterSource((int) Player.Instance.GetStat(StatType.GoldPerCraft), 60101, 1, MoneySource.Exploration, false, true);
      int stat = (int) Player.Instance.GetStat(StatType.ManaPerCraft);
      if (stat > 0 && Wish.Utilities.Chance(0.5f))
        Player.Instance.AddMana((float) stat);
      try
      {
        FoodItem foodItem = (FoodItem) item;
        if (foodItem != null)
          Database.GetData<FoodData>(foodItem.id, (Action<FoodData>) (foodData =>
          {
            Vector2Int size;
            if (foodData.isMeal && Wish.Utilities.Chance((float) GameSave.Farming.GetNodeAmount("Farming4b") * 0.05f))
            {
              FoodItem foodItem1 = new FoodItem(foodItem.ID());
              double x = (double) this.transform.position.x;
              size = this.Size;
              double num = (double) size.x / 2.0 / 6.0;
              Pickup.Spawn((float) (x + num - 0.125), this.transform.position.y, this.transform.position.z, (Item) foodItem1, pickupTime: (float) (0.30000001192092896 + (double) (9 - i) * 0.15000000596046448), spawnForce: 350f);
            }
            if (!foodData.isArtisanryItem || !Wish.Utilities.Chance((float) GameSave.Farming.GetNodeAmount("Farming9c") * 0.05f))
              return;
            FoodItem foodItem2 = new FoodItem(foodItem.ID());
            double x1 = (double) this.transform.position.x;
            size = this.Size;
            double num1 = (double) size.x / 2.0 / 6.0;
            Pickup.Spawn((float) (x1 + num1 - 0.125), this.transform.position.y, this.transform.position.z, (Item) foodItem2, pickupTime: (float) (0.30000001192092896 + (double) (9 - i) * 0.15000000596046448), spawnForce: 350f);
          }));
      }
      catch (Exception ex)
      {
      }
      try
      {
        int seedmakerSkill = GameSave.Farming.GetNodeAmount("Farming4a");
        if (seedmakerSkill > 1)
          Database.GetData<SeedData>(item.ID(), (Action<SeedData>) (seedData =>
          {
            if (!((UnityEngine.Object) seedData != (UnityEngine.Object) null) || !Wish.Utilities.Chance((float) (seedmakerSkill - 1) * 0.5f))
              return;
            Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.125), this.transform.position.y, this.transform.position.z, item, completeItems[i].amount, pickupTime: (float) (0.32499998807907104 + ((double) (9 - i) + 0.3333333432674408) * 0.15000000596046448), spawnForce: 350f);
          }));
      }
      catch (Exception ex)
      {
      }
      switch (item.ID())
      {
        case 1200:
        case 1201:
        case 1202:
        case 1203:
        case 1204:
        case 1205:
        case 1206:
          if (Wish.Utilities.Chance(0.04f * (float) GameSave.Mining.GetNodeAmount("Mining3b")))
          {
            Pickup.Spawn((float) ((double) craftingTable.transform.position.x + (double) craftingTable.Size.x / 2.0 / 6.0 - 0.125), craftingTable.transform.position.y, craftingTable.transform.position.z, item, completeItems[i].amount, pickupTime: (float) (0.30000001192092896 + (double) (9 - i) * 0.15000000596046448), spawnForce: 350f);
            break;
          }
          break;
      }
      yield return (object) new WaitForSeconds(0.125f);
    }
    craftingTable.opening = false;
  }

  private void ResetBubbles()
  {
    foreach (KeyValuePair<int, CraftingNotificationBubble> keyValuePair in this._bubbles.ToList<KeyValuePair<int, CraftingNotificationBubble>>())
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) keyValuePair.Value.gameObject);
      this._bubbles.Remove(keyValuePair.Key);
    }
  }
}
