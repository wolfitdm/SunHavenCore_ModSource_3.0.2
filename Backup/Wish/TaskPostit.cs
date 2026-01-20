// Decompiled with JetBrains decompiler
// Type: Wish.TaskPostit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class TaskPostit : 
  MonoBehaviour,
  ISelectHandler,
  IEventSystemHandler,
  ISubmitHandler,
  IPointerClickHandler,
  IDeselectHandler
{
  [SerializeField]
  public CanvasGroup canvasGroup;
  [SerializeField]
  private TextMeshProUGUI questNameTMP;
  [SerializeField]
  private TextMeshProUGUI questReceiverTMP;
  [SerializeField]
  private TextMeshProUGUI questPointsTMP;
  [SerializeField]
  private TextMeshProUGUI coinsTMP;
  [SerializeField]
  private Transform rewardsTMP;
  [SerializeField]
  private List<ItemImage> garuanteeRewardIcons;
  [SerializeField]
  private List<ItemImage> choiceRewardIcons;
  private BulletinBoard bulletinBoard;
  private QuestAsset quest;
  private int index;

  private void Awake()
  {
    foreach (ItemImage garuanteeRewardIcon in this.garuanteeRewardIcons)
      garuanteeRewardIcon.onPointerDown += (UnityAction) (() => this.OnSubmit((BaseEventData) null));
    foreach (ItemImage choiceRewardIcon in this.choiceRewardIcons)
      choiceRewardIcon.onPointerDown += (UnityAction) (() => this.OnSubmit((BaseEventData) null));
  }

  public void SetupPostit(
    QuestAsset quest,
    BulletinBoard bulletinBoard,
    bool active,
    int taskIndex)
  {
    if ((UnityEngine.Object) quest == (UnityEngine.Object) null)
    {
      this.gameObject.SetActive(false);
    }
    else
    {
      this.gameObject.SetActive(true);
      this.canvasGroup.interactable = active;
      this.canvasGroup.alpha = active ? 1f : 0.66f;
      this.questNameTMP.text = quest.LocalizedQuestName;
      this.questReceiverTMP.text = LocalizeText.TranslateText(quest.keyNPCToTurnInTo, quest.npcToTurnInTo);
      this.index = taskIndex;
      foreach (Component garuanteeRewardIcon in this.garuanteeRewardIcons)
        garuanteeRewardIcon.gameObject.SetActive(false);
      for (int index = 0; index < quest.guaranteeRewards2.Count; ++index)
      {
        SerializedItemDataAmount serializedItemDataAmount = quest.guaranteeRewards2[index];
        ItemImage itemIcon = this.garuanteeRewardIcons[index];
        itemIcon.gameObject.SetActive(true);
        Database.GetData<ItemData>(serializedItemDataAmount.id, (Action<ItemData>) (data =>
        {
          itemIcon.gameObject.SetActive(true);
          itemIcon.Initialize(data.GenerateItem());
        }));
        itemIcon.SetAmount(serializedItemDataAmount.amount > 0 ? serializedItemDataAmount.amount.ToString() : "", serializedItemDataAmount.amount);
      }
      foreach (Component choiceRewardIcon in this.choiceRewardIcons)
        choiceRewardIcon.gameObject.SetActive(false);
      for (int index = 0; index < quest.choiceRewards2.Count; ++index)
      {
        SerializedItemDataAmount serializedItemDataAmount = quest.choiceRewards2[index];
        ItemImage itemIcon = this.choiceRewardIcons[index];
        Database.GetData<ItemData>(serializedItemDataAmount.id, (Action<ItemData>) (data =>
        {
          itemIcon.gameObject.SetActive(true);
          itemIcon.Initialize(data.GenerateItem());
        }));
        itemIcon.SetAmount(serializedItemDataAmount.amount > 0 ? serializedItemDataAmount.amount.ToString() : "", serializedItemDataAmount.amount);
      }
      this.quest = quest;
      this.bulletinBoard = bulletinBoard;
    }
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    if (!this.canvasGroup.interactable)
      return;
    this.bulletinBoard.OpenTaskPopup(this.quest, this.index);
  }

  public void OnSelect(BaseEventData eventData)
  {
    this.GetComponent<Image>().color = new Color(1f, 1f, 0.0f, 1f);
  }

  public void OnDeselect(BaseEventData eventData)
  {
    this.GetComponent<Image>().color = new Color(1f, 1f, 1f, 1f);
  }

  public void OnSubmit(BaseEventData eventData)
  {
    if (!this.canvasGroup.interactable)
      return;
    this.bulletinBoard.OpenTaskPopup(this.quest, this.index);
  }
}
