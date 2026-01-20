// Decompiled with JetBrains decompiler
// Type: Wish.QuestRewards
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
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace Wish;

public class QuestRewards : SingletonBehaviour<QuestRewards>
{
  [SerializeField]
  private GameObject rewards;
  [SerializeField]
  private List<ItemImage> choiceRewards;
  [SerializeField]
  private List<ItemImage> guaranteedRewards;
  [SerializeField]
  private UnityEngine.UI.Button acceptButton;
  [SerializeField]
  private Transform glow;
  private ItemImage selectedImage;
  private UnityAction onAcceptRewards;
  private List<SerializedItemDataAmount> questChoiceRewards;
  private List<SerializedItemDataAmount> questGuaranteedRewards;
  public bool AcceptingRewards;
  private bool cancelClosingRewards;
  private Tween acceptingRewardsFalseTween;

  protected override void Awake()
  {
    this.acceptButton.onClick.AddListener(new UnityAction(this.AcceptRewards));
    this.DisableRewardsPopup();
    this.AcceptingRewards = false;
  }

  public void EnableRewardsPopup()
  {
    AudioManager.Instance.PlayAudio(SingletonBehaviour<Prefabs>.Instance.questCompleteSound, 0.4f);
    if ((this.questChoiceRewards == null || this.questChoiceRewards.Count <= 0) && (this.questGuaranteedRewards == null || this.questGuaranteedRewards.Count <= 0))
    {
      this.AcceptRewards();
    }
    else
    {
      this.acceptButton.gameObject.SetActive(false);
      if (this.rewards.gameObject.activeSelf)
        return;
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(true, this.transform);
      this.rewards.gameObject.SetActive(true);
      this.rewards.transform.DOUIFadeIn();
      this.glow.DORotate(new Vector3(0.0f, 0.0f, -180f), 6f, RotateMode.FastBeyond360).SetLoops<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(-1).SetEase<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(Ease.Linear).SetUpdate<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(true);
      Player.Instance?.AddPauseObject(nameof (QuestRewards));
      PlayerInput.DisableInput(nameof (QuestRewards));
      this.DelayOneFrame((Action) (() => UIHandler.Instance.HideActionBar(true)));
    }
  }

  public void DisableRewardsPopup()
  {
    if (!this.rewards.activeSelf)
      return;
    if ((bool) (UnityEngine.Object) SingletonBehaviour<MainUIManager>.Instance)
      SingletonBehaviour<MainUIManager>.Instance.SetBackgroundBlur(false, this.transform.transform);
    if ((bool) (UnityEngine.Object) UIHandler.Instance)
      UIHandler.Instance.ShowActionBar(true);
    this.rewards.gameObject.SetActive(false);
    this.glow.DOKill();
    Player.Instance?.RemovePauseObject(nameof (QuestRewards));
    PlayerInput.EnableInput(nameof (QuestRewards));
  }

  public void SetRewards(
    List<SerializedItemDataAmount> questChoiceRewards,
    List<SerializedItemDataAmount> questGuaranteedRewards,
    UnityAction onAccept)
  {
    this.questChoiceRewards = questChoiceRewards;
    this.questGuaranteedRewards = questGuaranteedRewards;
    this.onAcceptRewards = onAccept;
    this.SetSelectedItem((ItemImage) null);
    Tween rewardsFalseTween = this.acceptingRewardsFalseTween;
    if (rewardsFalseTween != null)
      rewardsFalseTween.Kill();
    this.AcceptingRewards = true;
    this.cancelClosingRewards = true;
    for (int index = 0; index < this.choiceRewards.Count; ++index)
    {
      ItemImage itemImage = this.choiceRewards[index];
      if (questChoiceRewards.Count > index)
      {
        SerializedItemDataAmount itemInfo = questChoiceRewards[index];
        Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
        {
          itemImage.Initialize(data.GetItem());
          itemImage.SetAmount(itemInfo.amount > 1 ? itemInfo.amount.ToString() : "", itemInfo.amount);
        }));
        itemImage.onPointerDown = (UnityAction) (() => this.SetSelectedItem(itemImage));
      }
      else
      {
        itemImage.Initialize((Item) null);
        itemImage.SetAmount("", 0);
      }
    }
    for (int index = 0; index < this.guaranteedRewards.Count; ++index)
    {
      ItemImage itemImage = this.guaranteedRewards[index];
      if (questGuaranteedRewards.Count > index)
      {
        SerializedItemDataAmount itemInfo = questGuaranteedRewards[index];
        Database.GetData<ItemData>(itemInfo.id, (Action<ItemData>) (data =>
        {
          itemImage.Initialize(data.GetItem());
          itemImage.SetAmount(itemInfo.amount > 1 ? itemInfo.amount.ToString() : "", itemInfo.amount);
        }));
      }
      else
      {
        itemImage.Initialize((Item) null);
        itemImage.SetAmount("", 0);
      }
    }
    EventSystem.current.SetSelectedGameObject((GameObject) null);
    EventSystem.current.SetSelectedGameObject(this.choiceRewards[0].gameObject);
  }

  public void AcceptRewards()
  {
    this.cancelClosingRewards = false;
    if (this.questGuaranteedRewards != null && this.questGuaranteedRewards.Count >= 0)
    {
      foreach (SerializedItemDataAmount guaranteedReward in this.questGuaranteedRewards)
      {
        SerializedItemDataAmount reward = guaranteedReward;
        if (!this.TryHandleTeleportReward(reward.id))
          Database.GetData<ItemData>(reward.id, (Action<ItemData>) (data => Player.Instance.Inventory.AddItem(data.GenerateItem(), reward.amount, true)));
      }
    }
    if ((UnityEngine.Object) this.selectedImage != (UnityEngine.Object) null)
    {
      int itemId = this.selectedImage.Item.ID();
      if (!this.TryHandleTeleportReward(itemId))
        Database.GetData<ItemData>(itemId, (Action<ItemData>) (data => Player.Instance.Inventory.AddItem(data.GenerateItem(), this.selectedImage.Amount, true)));
    }
    UnityAction onAcceptRewards = this.onAcceptRewards;
    if (onAcceptRewards != null)
      onAcceptRewards();
    if (this.cancelClosingRewards)
      return;
    this.acceptingRewardsFalseTween = DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.AcceptingRewards = false));
    this.DisableRewardsPopup();
    UIHandler.Instance.selector.DisableSelector();
  }

  public void SetSelectedItem(ItemImage item)
  {
    this.selectedImage = (ItemImage) null;
    if ((UnityEngine.Object) item != (UnityEngine.Object) null && item.Item != null && Database.ValidID(item.Item.ID()))
    {
      UIHandler.Instance.selector.SetSelectionOnImage(item.GetComponent<RectTransform>());
      this.selectedImage = item;
      if (this.acceptButton.gameObject.activeSelf)
        return;
      this.acceptButton.gameObject.SetActive(true);
      this.acceptButton.transform.DOLocalMoveY(-136f, 0.5f).From(-120f);
    }
    else
      UIHandler.Instance.selector.DisableSelector();
  }

  private bool TryHandleTeleportReward(int itemId)
  {
    switch (itemId)
    {
      case 358:
        return this.HandleTeleportRewardInternal("SHTeleportTooltip", "UnlockedSHTeleport", 66, ScriptLocalization.SunHavenTeleportation_Name, ScriptLocalization.Skills_SHTeleport);
      case 359:
        return this.HandleTeleportRewardInternal("NVTeleportTooltip", "UnlockedNVTeleport", 67, ScriptLocalization.NelVariTeleportation_Name, ScriptLocalization.Skills_NVTeleport);
      case 360:
        return this.HandleTeleportRewardInternal("WGTeleportTooltip", "UnlockedWGTeleport", 68, ScriptLocalization.WithergateTeleportation_Name, ScriptLocalization.Skills_WGTeleport);
      case 361:
        return this.HandleTeleportRewardInternal("BSDTeleportTooltip", "UnlockedBSDTeleport", 69, ScriptLocalization.BrinestoneTeleportation_Name, ScriptLocalization.Skills_BSDTeleport);
      case 362:
        return this.HandleTeleportRewardInternal("GCTeleportTooltip", "UnlockedGCTeleport", 72, ScriptLocalization.GreatCityTeleportation_Name, ScriptLocalization.Skills_GCTeleport);
      default:
        return false;
    }
  }

  private bool HandleTeleportRewardInternal(
    string tooltipProgressKey,
    string unlockProgressKey,
    int notificationId,
    string title,
    string body)
  {
    bool progressBoolCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(unlockProgressKey);
    if (!progressBoolCharacter)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(unlockProgressKey, true);
    this.ShowTeleportTooltip(tooltipProgressKey, unlockProgressKey, notificationId, title, body, !progressBoolCharacter);
    return true;
  }

  private void ShowTeleportTooltip(
    string tooltipProgressKey,
    string unlockProgressKey,
    int notificationId,
    string title,
    string body,
    bool force = false)
  {
    if (!force && (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(tooltipProgressKey) || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(unlockProgressKey)))
      return;
    if (Settings.SkipTutorials)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tooltipProgressKey, true);
    else
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(title, body, new List<(Transform, Vector3, Direction)>(), notificationId, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(tooltipProgressKey, true)));
  }
}
