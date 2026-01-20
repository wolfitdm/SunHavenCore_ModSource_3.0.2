// Decompiled with JetBrains decompiler
// Type: Wish.FishingNet
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using PSS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FishingNet : Decoration, IInteractable
{
  [SerializeField]
  private RandomArray fish;
  [SerializeField]
  private RandomArray oceanFish;
  [SerializeField]
  private RandomArray craftableItems;
  [SerializeField]
  private RandomArray smallFish;
  [SerializeField]
  private bool large;
  [SerializeField]
  private float craftSpeedMultiplier = 1f;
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
  private Coroutine openRoutine;

  public override bool Breakable => true;

  public Transform Transform => this.transform;

  protected bool Full
  {
    get => this.craftingData != null && this.craftingData.completeItems.Count > 0 && !this.opening;
  }

  protected override void Awake()
  {
    base.Awake();
    this.animator = this.GetComponent<Animator>();
  }

  private void Start()
  {
    if ((bool) (UnityEngine.Object) Player.Instance)
      this.Initialize();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.Initialize);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || !this.Full)
      return;
    this.openRoutine = this.StartCoroutine(this.OpenRoutine());
  }

  public void EndInteract(int interactType)
  {
  }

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
          "Pickup Fish"
        },
        canInteract = this.Full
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
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (FishingNet)))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_FishingNet_Title, "Your <color=#39CCFF>Fishing Net</color> will catch fish passively. Come back later and check for caught fish!\n\nHint: <color=#39CCFF>Fishing Nets</color> come in different sizes!", new List<(Transform, Vector3, Direction)>(), 10, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (FishingNet), true)));
    this.SetupCraftingQueue();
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
  }

  public void Initialize()
  {
  }

  public void Craft(ItemInfo output, float hoursToCraft, int amount = 1)
  {
    if (this.craftingData.items.Count <= 0)
      this.queueTime = 0.0f;
    if ((double) this.queueTime <= 0.0)
      this.craftingData.timeStart = Decoration.TimeFromDate(SingletonBehaviour<DayCycle>.Instance.Time);
    for (int index = 0; index < amount; ++index)
    {
      Item obj = !(output.item is FishData fishData) ? output.item.GenerateItem() : (Item) fishData.GenerateFish(useFishingSkill: false);
      float num = hoursToCraft * 60f / this.craftSpeedMultiplier;
      ItemCraftInfo itemCraftInfo = new ItemCraftInfo()
      {
        item = obj,
        craftTime = num,
        amount = output.amount,
        input = (IList<ItemAmount>) null
      };
      this.craftingData.items.Add(itemCraftInfo);
      this.queueTime += itemCraftInfo.craftTime;
    }
    this.SetupCraftingQueue();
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
      if (this.craftRoutine != null)
        this.StopCoroutine(craftRoutine);
    }
    this.craftingData.items.Clear();
    this.ResetCraftingTable();
    this.SaveMeta();
    this.SendNewMeta(this.meta);
  }

  public bool CanCraft(Recipe recipe, int amount, Inventory inventory)
  {
    foreach (SerializedItemDataNamedAmount itemDataNamedAmount in recipe.Input)
    {
      if (!inventory.HasEnough(itemDataNamedAmount.id, itemDataNamedAmount.amount * amount))
        return false;
    }
    return true;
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
    SingletonBehaviour<FarmAnimalHandler>.Instance?.RecalculateFishingNets();
    SingletonBehaviour<FarmAnimalHandler>.Instance?.SetupFishNetCapacity();
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    SingletonBehaviour<FarmAnimalHandler>.Instance?.RecalculateFishingNets();
  }

  private void OnDestroy()
  {
    SingletonBehaviour<FarmAnimalHandler>.Instance?.RecalculateFishingNets();
  }

  private IEnumerator DelayCraft(float delay, ItemCraftInfo itemCraftInfo)
  {
    Tween newTween = (Tween) null;
    if ((double) delay < 0.0)
    {
      this.craftingUI.worldProgressSlider.value = -delay / itemCraftInfo.craftTime;
      this.craftingUI.screenProgressSlider.value = -delay / itemCraftInfo.craftTime;
      newTween = DOVirtual.DelayedCall(itemCraftInfo.craftTime + delay, (TweenCallback) (() =>
      {
        this.queueTime -= itemCraftInfo.craftTime;
        this.FinishItem(itemCraftInfo);
        this.craftTweens.Remove(newTween);
      }), false).OnUpdate<Tween>((TweenCallback) (() =>
      {
        this.craftingUI.worldProgressSlider.gameObject.SetActive(true);
        this.craftingUI.worldProgressSlider.value += Time.deltaTime / itemCraftInfo.craftTime;
        this.craftingUI.screenProgressSlider.value += Time.deltaTime / itemCraftInfo.craftTime;
        if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
          return;
        this.animator.SetBool("Crafting", true);
      }));
      this.craftTweens.Add(newTween);
    }
    else
    {
      yield return (object) new WaitForSeconds(delay);
      newTween = DOVirtual.DelayedCall(itemCraftInfo.craftTime, (TweenCallback) (() =>
      {
        this.queueTime -= itemCraftInfo.craftTime;
        this.FinishItem(itemCraftInfo);
        this.craftTweens.Remove(newTween);
      }), false).OnUpdate<Tween>((TweenCallback) (() =>
      {
        this.craftingUI.worldProgressSlider.gameObject.SetActive(true);
        this.craftingUI.worldProgressSlider.value += Time.deltaTime / itemCraftInfo.craftTime;
        this.craftingUI.screenProgressSlider.value += Time.deltaTime / itemCraftInfo.craftTime;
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
    if (!((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
      return;
    this.animator.SetBool("Crafting", false);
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
    if ((this.craftingData.items == null || this.craftingData.items.Count <= 0) && (this.craftingData.completeItems == null || this.craftingData.completeItems.Count <= 0))
    {
      this.CraftNewItems();
    }
    else
    {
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
    }
    if (this.craftingData.completeItems.Count <= 0 || this.craftingData.items.Count > 0 || !((UnityEngine.Object) this.animator != (UnityEngine.Object) null))
      return;
    this.animator.SetTrigger("Finished");
  }

  private void CraftNewItems()
  {
    int amount1;
    ItemData itemData = this.GetFishArrayFromBiome().RandomItem(out amount1);
    this.Craft(new ItemInfo()
    {
      amount = amount1,
      item = itemData
    }, this.large ? (float) ((GameSave.Fishing.GetNode("Fishing9c") ? 24 : 48 /*0x30*/) + 29 - SingletonBehaviour<DayCycle>.Instance.Time.Hour) : (float) (29 - SingletonBehaviour<DayCycle>.Instance.Time.Hour));
    if (GameSave.Fishing.GetNode("Fishing6c") && Utilities.Chance((float) (0.05000000074505806 + 0.15000000596046448 * (double) GameSave.Fishing.GetNodeAmount("Fishing6c"))))
    {
      int amount2;
      this.Craft(new ItemInfo()
      {
        item = this.craftableItems.RandomItem(out amount2),
        amount = amount2
      }, 0.01f);
    }
    if (this.large && GameSave.Fishing.GetNode("Fishing8c") && Utilities.Chance((float) (0.05000000074505806 + 0.15000000596046448 * (double) GameSave.Fishing.GetNodeAmount("Fishing8c"))))
    {
      int amount3;
      this.Craft(new ItemInfo()
      {
        item = this.smallFish.RandomItem(out amount3),
        amount = amount3
      }, 0.01f);
    }
    if (!Utilities.Chance(this.large ? 0.05f * (float) GameSave.Fishing.GetNodeAmount("Fishing10c") : 0.0f))
      return;
    Database.GetData<ItemData>(18006, (Action<ItemData>) (data => this.Craft(new ItemInfo()
    {
      item = data,
      amount = 1
    }, 0.01f)));
  }

  private RandomArray GetFishArrayFromBiome()
  {
    return (double) this.transform.position.y > 80.0 ? this.fish : this.oceanFish;
  }

  private void DisableSliders()
  {
    this.craftingUI.worldProgressSlider.value = 0.0f;
    this.craftingUI.screenProgressSlider.value = 0.0f;
    this.craftingUI.worldProgressSlider.gameObject.SetActive(false);
  }

  protected IEnumerator OpenRoutine()
  {
    FishingNet fishingNet = this;
    fishingNet.opening = true;
    if ((UnityEngine.Object) fishingNet.animator != (UnityEngine.Object) null)
      fishingNet.animator.SetTrigger("Collect");
    fishingNet.ResetBubbles();
    List<ItemAmount> completeItems = fishingNet.craftingData.completeItems.ToList<ItemAmount>();
    fishingNet.craftingData.completeItems.Clear();
    fishingNet.SaveMeta();
    fishingNet.SendNewMeta(fishingNet.meta);
    if (GameSave.Fishing.GetNode("Fishing5c"))
      Player.Instance.AddMana((float) (1 + GameSave.Fishing.GetNodeAmount("Fishing5c")));
    if (Utilities.Chance((float) GameSave.Fishing.GetNodeAmount("Fishing4c") * 0.1f))
      Player.Instance.PlayerInventory.AddItem(18013, 1, 0, true);
    float amount = fishingNet.large ? 18f : 8f;
    if (GameSave.Fishing.GetNode("Fishing3c"))
      amount += (float) (3 * GameSave.Fishing.GetNodeAmount("Fishing3c"));
    Player.Instance.AddEXP(ProfessionType.Fishing, amount);
    for (int i = 0; i < completeItems.Count; ++i)
    {
      Item obj = completeItems[i].item.DeepCloneItem();
      Pickup.Spawn(Player.Instance.GraphicsPosition.x, Player.Instance.GraphicsPosition.y, Player.Instance.Graphics.position.z, obj, completeItems[i].amount, pickupTime: (float) (0.30000001192092896 + (double) (9 - i) * 0.15000000596046448), spawnForce: 350f);
      if (GameSave.Fishing.GetNode("Fishing2c"))
        Player.Instance.AddMoneyAndRegisterSource(3 * GameSave.Fishing.GetNodeAmount("Fishing2c"), 60101, 1, MoneySource.Exploration, false);
      yield return (object) new WaitForSeconds(0.125f);
    }
    Utilities.UnlockAcheivement(fishingNet.large ? 35 : 34);
    fishingNet.opening = false;
    fishingNet.CraftNewItems();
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
