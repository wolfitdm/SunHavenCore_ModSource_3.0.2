// Decompiled with JetBrains decompiler
// Type: Wish.HungryMonster
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class HungryMonster : Chest, IExternalUIHandler
{
  [Header("Settings")]
  public Progress progressTokenWhenFull;
  public BundleType bundleType;
  public ChestUI chestUI;
  public bool hasWakeUpAnimation = true;
  public bool hasWakeUpFade;
  public bool hasSetSeason;
  public Season setSeason;
  public List<ItemInfo> rewards;
  public List<SerializedItemDataAmount> rewards2;
  public GameObject completeObjects;
  private static readonly List<string> responses = new List<string>()
  {
    "This big fella looks like it wants something. What could it possibly be, though?",
    "This fluffy chonker might move if I bring it something it likes.",
    "How can I get it to move out of the way? Maybe if I bring it something it likes…",
    "This furry lump is in my way. Maybe it would move if I brought it something it likes…"
  };
  private static readonly List<string> keyResponses = new List<string>()
  {
    "Snaccoon.D1",
    "Snaccoon.D2",
    "Snaccoon.D3",
    "Snaccoon.D4"
  };
  private bool complete;

  protected override void Awake()
  {
    base.Awake();
    this.ui.SetActive(false);
    if (this.bundleType == BundleType.Snaccoon)
      this.animator = this.transform.Find("Graphics_WakeUp").GetComponent<Animator>();
    else
      this.animator = this.GetComponent<Animator>();
    this.sellingInventory.OnAddedItem += (UnityAction<int>) (x => this.SetupIconEvent());
  }

  public override void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.CheckForProgress();
    if (this.bundleType == BundleType.Snaccoon || this.bundleType == BundleType.MuseumBundle)
    {
      if (!this.interacting && !this.data.inUse)
      {
        DialogueController.Instance.SetDefaultBox();
        DialogueController instance = DialogueController.Instance;
        DialogueNode dialogue = new DialogueNode();
        dialogue.dialogueText = new List<string>()
        {
          this.GetResponseText()
        };
        UnityAction onComplete = (UnityAction) (() =>
        {
          if (!this.interacting && !this.data.inUse)
          {
            this.interacting = true;
            this.data.inUse = true;
            SingletonBehaviour<GameSave>.Instance.SavePlayerInventory();
            this.playerInventory.LoadInventory(SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Items);
            this.SetupIconEvent();
            UIHandler.Instance.OpenUI(this.ui, this.ui.transform.parent, animate: (bool) (Object) this);
            ItemIcon.PrimaryInventory = this.playerInventory;
            ItemIcon.ExternalInventory = this.sellingInventory;
            this.SaveMeta();
            this.SendNewMeta(this.meta);
          }
          else
          {
            AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
            SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_Chest, unique: true);
          }
        });
        instance.PushDialogue(dialogue, onComplete);
      }
      else
      {
        if (!this.data.inUse)
          return;
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.errorSound, 0.5f);
        SingletonBehaviour<NotificationStack>.Instance.SendNotification(ScriptLocalization.UI_Notifications_Chest, unique: true);
      }
    }
    else
      base.Interact(interactType);
  }

  public override void EndInteract(int interactType)
  {
    if (this.interacting)
    {
      this.interacting = false;
      UIHandler.Instance.CloseExternalUI(this.ui);
      UIHandler.Instance.ShowAllUI();
      if ((Object) this.animator != (Object) null)
        this.animator.SetTrigger("Close");
      this.SaveInventory();
      if (this.bundleType == BundleType.Snaccoon)
        AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.snaccoonCrunch, 0.35f);
    }
    this.UpdateFullness(true);
  }

  public override InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.bundleType == BundleType.DynusAltar ? ScriptLocalization.Altar : LocalizeText.TranslateText(this.interactTextKey, this.interactText)
        }
      };
    }
  }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if (this.CheckForProgress())
    {
      this.MonsterFull();
      if (this.bundleType != BundleType.Snaccoon)
        return;
      this.gameObject.SetActive(false);
      if (SingletonBehaviour<DayCycle>.Instance.Season == this.setSeason || !this.hasSetSeason)
        return;
      this.Reset();
    }
    else
    {
      if (this.bundleType == BundleType.Snaccoon && SingletonBehaviour<DayCycle>.Instance.Season != this.setSeason && this.hasSetSeason)
        this.gameObject.SetActive(false);
      if (this.bundleType != BundleType.DynusAltar && this.bundleType != BundleType.MuseumBundle || !(bool) (Object) this.completeObjects)
        return;
      this.completeObjects.SetActive(false);
    }
  }

  public override void ReceiveNewMeta(byte[] newMeta)
  {
    base.ReceiveNewMeta(newMeta);
    if (this.CheckIfMonsterFull() || this.CheckForProgress())
    {
      if (this.bundleType == BundleType.Snaccoon && !this.complete)
      {
        if (this.hasWakeUpAnimation)
        {
          this.transform.Find("Graphics").gameObject.SetActive(false);
          this.transform.Find("Graphics_WakeUp").gameObject.SetActive(true);
          DOVirtual.DelayedCall(12.5f, (TweenCallback) (() => this.gameObject.SetActive(false)));
          DOVirtual.DelayedCall(10f, (TweenCallback) (() =>
          {
            Color color = Color.white;
            DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.transform.Find("Graphics_WakeUp").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 2.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
          }));
          DOVirtual.DelayedCall(8f, (TweenCallback) (() => this.transform.DOBlendableMoveBy(new Vector3(0.0f, 10f, 0.0f), 10f)));
        }
        else
        {
          this.transform.Find("Graphics").gameObject.SetActive(false);
          this.transform.Find("Graphics_WakeUp").gameObject.SetActive(true);
          DOVirtual.DelayedCall(2f, (TweenCallback) (() => this.gameObject.SetActive(false)));
          Color color = Color.white;
          DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.transform.Find("Graphics_WakeUp").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 2f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
        }
        foreach (Behaviour componentsInChild in this.GetComponentsInChildren<Collider2D>())
          componentsInChild.enabled = false;
      }
      this.MonsterFull();
    }
    else
    {
      if (this.bundleType != BundleType.DynusAltar && this.bundleType != BundleType.MuseumBundle || !(bool) (Object) this.completeObjects)
        return;
      this.completeObjects.SetActive(false);
    }
  }

  public void UpdateFullness(bool animation = false)
  {
    if (this.CheckIfMonsterFull() || this.CheckForProgress())
    {
      if (this.bundleType == BundleType.Snaccoon & animation && !this.complete)
      {
        if (this.hasWakeUpAnimation)
        {
          this.transform.Find("Graphics").gameObject.SetActive(false);
          this.transform.Find("Graphics_WakeUp").gameObject.SetActive(true);
          DOVirtual.DelayedCall(12.5f, (TweenCallback) (() => this.gameObject.SetActive(false)));
          DOVirtual.DelayedCall(10f, (TweenCallback) (() =>
          {
            Color color = Color.white;
            DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.transform.Find("Graphics_WakeUp").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 2.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late);
          }));
          DOVirtual.DelayedCall(8f, (TweenCallback) (() => this.transform.DOBlendableMoveBy(new Vector3(0.0f, 10f, 0.0f), 10f)));
          this.MonsterFull();
        }
        else if (this.hasWakeUpFade)
        {
          this.transform.Find("Graphics").gameObject.SetActive(false);
          this.transform.Find("Graphics_WakeUp").gameObject.SetActive(true);
          PlayerInput.DisableInput("snaccoon");
          DOVirtual.DelayedCall(5.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
          {
            this.gameObject.SetActive(false);
            this.MonsterFull();
          }))));
        }
        else
        {
          PlayerInput.DisableInput("snaccoon");
          DOVirtual.DelayedCall(2f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
          {
            this.gameObject.SetActive(false);
            this.MonsterFull();
          }))));
        }
        foreach (Behaviour componentsInChild in this.GetComponentsInChildren<Collider2D>())
          componentsInChild.enabled = false;
      }
      else
        this.MonsterFull();
    }
    else
      this.MonsterHungry();
  }

  public void Reset()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressTokenWhenFull.progressID, false);
    this.sellingInventory.ClearInventory();
    this.UpdateFullness();
  }

  private bool CheckIfMonsterFull()
  {
    bool flag = true;
    int num = 0;
    foreach (SlotItemData slotItemData in this.sellingInventory.Items)
    {
      if (!this.sellingInventory.IsSlotFull(slotItemData.slotNumber))
        flag = false;
      else
        ++num;
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.progressTokenWhenFull.progressID + "complete", num);
    return flag;
  }

  public void ClearMonster()
  {
    foreach (SlotItemData slotItemData in this.sellingInventory.Items)
      this.sellingInventory.RemoveItemAt(slotItemData.slotNumber);
    this.UpdateFullness();
  }

  private bool CheckForProgress()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressTokenWhenFull.progressID))
      return false;
    if ((Object) this.chestUI != (Object) null)
      this.chestUI.Buttons.SetActive(false);
    return true;
  }

  public override void SetupIconEvent()
  {
    foreach (ItemIcon componentsInChild in this.ui.GetComponentsInChildren<ItemIcon>())
    {
      if (componentsInChild.item == null || componentsInChild.item.ID() == 60000 || componentsInChild.item.ID() == 60002)
        componentsInChild.Locked = true;
      componentsInChild.Contract();
    }
  }

  private void MonsterFull()
  {
    Debug.Log((object) "Monster is full");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progressTokenWhenFull.progressID))
      this.GiveReward();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressTokenWhenFull.progressID, true);
    if (this.progressTokenWhenFull.progressID == "NorthTownMonster")
    {
      if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate1Quest"))
      {
        Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate1Quest");
        Player.Instance.QuestList.StartQuest("NewJourneyToWithergate3Quest");
      }
      if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate2Quest"))
      {
        Player.Instance.QuestList.CompleteQuest("NewJourneyToWithergate2Quest");
        Player.Instance.QuestList.StartQuest("NewJourneyToWithergate3Quest");
      }
    }
    if (this.bundleType != BundleType.Snaccoon)
    {
      if (this.bundleType == BundleType.Slime)
      {
        Debug.Log((object) "Complete");
      }
      else
      {
        if ((bool) (Object) this.completeObjects)
          this.completeObjects.SetActive(true);
        if ((Object) this.animator != (Object) null)
          this.animator.SetTrigger("Complete");
      }
    }
    foreach (ItemIcon componentsInChild in this.sellingInventory.GetComponentsInChildren<ItemIcon>(true))
      componentsInChild.Locked = true;
    PlayerInput.EnableInput("snaccoon");
    this.complete = true;
  }

  private void GiveReward()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progressTokenWhenFull.progressID, true);
    if (this.bundleType == BundleType.DynusAltar)
    {
      foreach (SerializedItemDataAmount serializedItemDataAmount in this.rewards2)
        Pickup.Spawn(Player.Instance.transform.position, serializedItemDataAmount.id, serializedItemDataAmount.amount, true, 2f);
      Object.FindObjectOfType<AltarRoomRewardCutscene>()?.BeginCutscene(this.progressTokenWhenFull);
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.questCompleteSound, 0.3f);
    }
    else if (this.bundleType == BundleType.MuseumBundle)
    {
      foreach (SerializedItemDataAmount serializedItemDataAmount in this.rewards2)
        Pickup.Spawn(Player.Instance.transform.position, serializedItemDataAmount.id, serializedItemDataAmount.amount, true, 2f);
      AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.questCompleteSound, 0.3f);
    }
    else if (this.bundleType == BundleType.Slime)
    {
      Object.FindObjectOfType<BossCraftingBundleRewardCutscene>()?.BeginCutscene(this.progressTokenWhenFull);
    }
    else
    {
      if (this.bundleType != BundleType.Snaccoon)
        return;
      foreach (SerializedItemDataAmount serializedItemDataAmount in this.rewards2)
        Pickup.Spawn(Player.Instance.transform.position, serializedItemDataAmount.id, serializedItemDataAmount.amount, true, 2f);
    }
  }

  private void MonsterHungry()
  {
    Debug.Log((object) "Monster is hungry");
    foreach (Behaviour componentsInChild in this.GetComponentsInChildren<Collider2D>())
      componentsInChild.enabled = true;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressTokenWhenFull.progressID))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressTokenWhenFull.progressID, false);
    if (this.bundleType == BundleType.Snaccoon)
    {
      this.transform.Find("Graphics").gameObject.SetActive(true);
      this.transform.Find("Graphics_WakeUp").gameObject.SetActive(false);
    }
    else if ((this.bundleType == BundleType.DynusAltar || this.bundleType == BundleType.MuseumBundle) && (bool) (Object) this.completeObjects)
      this.completeObjects.SetActive(false);
    base.SetupIconEvent();
    this.complete = false;
  }

  private bool FinishedBundle()
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressTokenWhenFull.progressID);
  }

  private string GetResponseText()
  {
    if (this.bundleType != BundleType.MuseumBundle)
    {
      int index = Random.Range(0, HungryMonster.responses.Count);
      return LocalizeText.TranslateText(HungryMonster.keyResponses[index], HungryMonster.responses[index]);
    }
    if (!this.FinishedBundle())
      return ScriptLocalization.MuseumBundles_Finished;
    switch (this.progressTokenWhenFull.progressID)
    {
      case "AlchemyBundle":
        return ScriptLocalization.MuseumBundles_Alchemy;
      case "BarsBundle":
        return ScriptLocalization.MuseumBundles_Bars;
      case "CombatBundle":
        return ScriptLocalization.MuseumBundles_Combat;
      case "ExplorationBundle":
        return ScriptLocalization.MuseumBundles_Exploration;
      case "FallCropsBundle":
        return ScriptLocalization.MuseumBundles_Crops;
      case "FishingBundle":
        return ScriptLocalization.MuseumBundles_FishingRelics;
      case "FlowersBundle":
        return ScriptLocalization.MuseumBundles_Flowers;
      case "ForagingBundle":
        return ScriptLocalization.MuseumBundles_Foraging;
      case "GemBundle":
        return ScriptLocalization.MuseumBundles_Gems;
      case "ManaBundle":
        return ScriptLocalization.MuseumBundles_Mana;
      case "MoneyBundle":
        return ScriptLocalization.MuseumBundles_Money;
      case "MuseumAquariumBigTank":
      case "MuseumAquariumFall":
      case "MuseumAquariumNelvari":
      case "MuseumAquariumSpring":
      case "MuseumAquariumSummer":
      case "MuseumAquariumWinter":
      case "MuseumAquariumWithergate":
        return ScriptLocalization.MuseumBundles_Fishing;
      case "NelvariFarmingBundle":
        return ScriptLocalization.MuseumBundles_NVFarming;
      case "NelvariMinesBundle":
        return ScriptLocalization.MuseumBundles_NVMining;
      case "SpringCropsBundle":
        return ScriptLocalization.MuseumBundles_Crops;
      case "SummerCropsBundle":
        return ScriptLocalization.MuseumBundles_Crops;
      case "WinterCropsBundle":
        return ScriptLocalization.MuseumBundles_Crops;
      case "WithergateFarmingBundle":
        return ScriptLocalization.MuseumBundles_WGFarming;
      case "WithergateMinesBundle":
        return ScriptLocalization.MuseumBundles_WGMining;
      default:
        return ScriptLocalization.MuseumBundles_Golden;
    }
  }

  protected override void AddInventoryToChestManager()
  {
  }
}
