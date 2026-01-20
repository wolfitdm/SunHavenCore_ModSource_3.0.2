// Decompiled with JetBrains decompiler
// Type: Wish.TaskPopup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class TaskPopup : MonoBehaviour
{
  [SerializeField]
  private TextMeshProUGUI questNameTMP;
  [SerializeField]
  private TextMeshProUGUI questDecriptionTMP;
  [SerializeField]
  private Image npcImage;
  [SerializeField]
  private TextMeshProUGUI questReceiverTMP;
  [SerializeField]
  private UnityEngine.UI.Button button;
  [SerializeField]
  private List<ItemImage> garuanteeRewardIcons;
  [SerializeField]
  private List<ItemImage> choiceRewardIcons;
  [SerializeField]
  private Transform rewardsTMP;
  private BulletinBoard bulletinBoard;
  private QuestAsset quest;
  private int index;
  private BulletinBoardType boardType;

  public void SetupPostit(
    QuestAsset quest,
    BulletinBoard bulletinBoard,
    int taskIndex,
    BulletinBoardType boardType)
  {
    this.questNameTMP.text = quest.LocalizedQuestName;
    this.questDecriptionTMP.text = $"{LocalizeText.TranslateText(quest.keyBulletinBoardDescription, quest.bulletinBoardDescription)}\n{quest.bulletinBoardSignOff}{LocalizeText.TranslateText(quest.keyBulletinBoadNPC, quest.bulletinBoardNPC)}\n{LocalizeText.TranslateText(quest.keyBulletinBoardPS, quest.bulletinBoardPS)}";
    this.questReceiverTMP.text = LocalizeText.TranslateText(quest.keyNPCToTurnInTo, quest.npcToTurnInTo);
    this.index = taskIndex;
    this.boardType = boardType;
    Sprite sprite;
    if (SingletonBehaviour<NPCManager>.Instance.npcImages.TryGetValue(quest.npcToTurnInTo, out sprite))
    {
      this.npcImage.enabled = true;
      this.npcImage.sprite = sprite;
      this.npcImage.SetNativeSize();
    }
    else
      this.npcImage.enabled = false;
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
    this.button.interactable = !Player.Instance.QuestList.HasQuest(quest.name) && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter($"Accepted{boardType.ToString()}Task{this.index.ToString()}");
    this.quest = quest;
    this.bulletinBoard = bulletinBoard;
  }

  public void AcceptQuest()
  {
    Player.Instance.QuestList.StartQuest(this.quest);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"Accepted{this.boardType.ToString()}Task{this.index.ToString()}", true);
    this.bulletinBoard.CloseTaskPopup();
    this.bulletinBoard.Initialize();
  }

  public void ClosePopup() => this.bulletinBoard.CloseTaskPopup();
}
