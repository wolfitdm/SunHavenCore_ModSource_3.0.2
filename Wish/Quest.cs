// Decompiled with JetBrains decompiler
// Type: Wish.Quest
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[Serializable]
public class Quest
{
  public string name;
  public QuestAsset questAsset;
  public Dictionary<string, byte[]> progress;

  public void StartQuest()
  {
    foreach (SerializedItemDataAmount serializedItemDataAmount in this.questAsset.acceptQuestItems2)
      Player.Instance.Inventory.AddItem(serializedItemDataAmount.id, serializedItemDataAmount.amount, true);
    foreach (QuestKillRequirement killRequirement in this.questAsset.killRequirements)
      this.SetProgress(killRequirement.enemy, SingletonBehaviour<GameSave>.Instance.GetProgressFloatCharacter(killRequirement.enemy + "killed"));
    this.SetProgress("start", (float) DayCycle.Day);
  }

  public void StartQuestFromSave()
  {
  }

  public bool CheckForCompletion(QuestPanel questPanel)
  {
    bool flag = true;
    if ((bool) (UnityEngine.Object) questPanel)
      questPanel.questProgress.text = "";
    int num1 = 0;
    int num2 = 0;
    foreach (QuestRequirement progressRequirement in this.questAsset.questProgressRequirements)
    {
      if (!progressRequirement.CheckForCompletion(this, (bool) (UnityEngine.Object) questPanel ? questPanel.questProgress : (TextMeshProUGUI) null))
        flag = false;
      else
        ++num2;
      ++num1;
    }
    foreach (QuestRequirement itemRequirement in this.questAsset.itemRequirements)
    {
      if (!itemRequirement.CheckForCompletion(this, (bool) (UnityEngine.Object) questPanel ? questPanel.questProgress : (TextMeshProUGUI) null))
        flag = false;
      else
        ++num2;
      ++num1;
    }
    foreach (QuestRequirement killRequirement in this.questAsset.killRequirements)
    {
      if (!killRequirement.CheckForCompletion(this, (bool) (UnityEngine.Object) questPanel ? questPanel.questProgress : (TextMeshProUGUI) null))
        flag = false;
      else
        ++num2;
      ++num1;
    }
    if ((bool) (UnityEngine.Object) questPanel)
    {
      if (flag)
      {
        string str1 = "";
        NPCAI npc = SingletonBehaviour<NPCManager>.Instance.GetNPC(this.questAsset.npcToTurnInTo);
        if ((bool) (UnityEngine.Object) npc && !npc.questLocation.IsNullOrWhitespace())
          str1 = npc.questLocation;
        if (!this.questAsset.overrideTurnInText.IsNullOrWhitespace())
        {
          string str2 = LocalizeText.TranslateText(this.questAsset.keyOverrideTurnInText, this.questAsset.overrideTurnInText);
          questPanel.questProgress.text = $"<color=#92FF86> - {str2}</color>\n";
        }
        else
          questPanel.questProgress.text = $"<color=#92FF86> - {ScriptLocalization.TurnInTo} {LocalizeText.TranslateText(this.questAsset.keyNPCToTurnInTo, this.questAsset.npcToTurnInTo)} {str1}</color>\n";
      }
      if (num1 == 0)
      {
        num2 = 1;
        num1 = 1;
      }
      questPanel.questCompleteTMP.text = $"{num2.ToString()}/{num1.ToString()}";
    }
    return flag;
  }

  public void CompleteQuest(Player player, UnityAction onAccept)
  {
    SingletonBehaviour<QuestRewards>.Instance.SetRewards(this.questAsset.choiceRewards2, this.questAsset.guaranteeRewards2, (UnityAction) (() =>
    {
      this.TurnInQuest(player);
      UnityAction unityAction = onAccept;
      if (unityAction == null)
        return;
      unityAction();
    }));
    SingletonBehaviour<QuestRewards>.Instance.EnableRewardsPopup();
    SingletonBehaviour<QuestTracker>.Instance?.SetVisible(false);
    SingletonBehaviour<QuestTracker>.Instance?.SetVisible(true);
  }

  private void TurnInQuest(Player player)
  {
    foreach (ItemCollectionQuestRequirement itemRequirement in this.questAsset.itemRequirements)
    {
      if (itemRequirement.takeItems)
      {
        foreach (SerializedItemDataAmount serializedItemDataAmount in itemRequirement.items2)
        {
          if (serializedItemDataAmount.id == 60000)
            Player.Instance.AddMoneyAndRegisterSource(-serializedItemDataAmount.amount, 60100, 1, MoneySource.Exploration, showNotification: true);
          else if (serializedItemDataAmount.id == 60002)
            Player.Instance.AddTicketsAndRegisterSource(-serializedItemDataAmount.amount, 60002, 1, MoneySource.Exploration, showNotification: true);
          else if (serializedItemDataAmount.id == 60001)
            Player.Instance.AddOrbsAndRegisterSource(-serializedItemDataAmount.amount, 60001, 1, MoneySource.Exploration, showNotification: true);
          else
            player.Inventory.RemoveItem(serializedItemDataAmount.id, serializedItemDataAmount.amount);
        }
      }
    }
    if (!this.questAsset.worldProgress.IsNullOrWhitespace())
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.questAsset.worldProgress, true);
    if (!this.questAsset.characterProgress.IsNullOrWhitespace())
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.questAsset.characterProgress, true);
    if (!this.questAsset.characterProgress2.IsNullOrWhitespace())
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.questAsset.characterProgress2, true);
    if (!this.questAsset.characterProgress3.IsNullOrWhitespace())
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.questAsset.characterProgress3, true);
    if ((UnityEngine.Object) this.questAsset.nextQuest != (UnityEngine.Object) null)
      Player.Instance.QuestList.StartQuest(this.questAsset.nextQuest);
    foreach (SerializedItemDataAmount serializedItemDataAmount in this.questAsset.removeItemsOnComplete2)
    {
      if (serializedItemDataAmount.id == 60000)
        Player.Instance.AddMoneyAndRegisterSource(-serializedItemDataAmount.amount, 60100, 1, MoneySource.Exploration, showNotification: true);
      else if (serializedItemDataAmount.id == 60002)
        Player.Instance.AddTicketsAndRegisterSource(-serializedItemDataAmount.amount, 60002, 1, MoneySource.Exploration, showNotification: true);
      else if (serializedItemDataAmount.id == 60001)
        Player.Instance.AddOrbsAndRegisterSource(-serializedItemDataAmount.amount, 60001, 1, MoneySource.Exploration, showNotification: true);
      else
        player.Inventory.RemoveItem(serializedItemDataAmount.id, serializedItemDataAmount.amount);
    }
    foreach (SerializedItemDataAmount serializedItemDataAmount in this.questAsset.giveItemsOnComplete2)
    {
      if (serializedItemDataAmount.id == 60000)
        Player.Instance.AddMoneyAndRegisterSource(serializedItemDataAmount.amount, 60100, 1, MoneySource.Exploration, showNotification: true);
      else if (serializedItemDataAmount.id == 60002)
        Player.Instance.AddTicketsAndRegisterSource(serializedItemDataAmount.amount, 60002, 1, MoneySource.Exploration, showNotification: true);
      else if (serializedItemDataAmount.id == 60001)
        Player.Instance.AddOrbsAndRegisterSource(serializedItemDataAmount.amount, 60001, 1, MoneySource.Exploration, showNotification: true);
      else
        player.Inventory.AddItem(serializedItemDataAmount.id, serializedItemDataAmount.amount, 0, true);
    }
    if (this.questAsset.questType == QuestType.BulletinBoard)
    {
      if (GameSave.Exploration.GetNode("Exploration1d"))
        player.Inventory.AddItem(18013, GameSave.Exploration.GetNodeAmount("Exploration1d", 2), true);
      Profession.AddSkillNodeStat("Exploration2d", StatType.Mana, 0, 10, 1f);
      Profession.AddSkillNodeStat("Exploration7d", StatType.MoneyPerDay, 5, 15, 10f);
      if (GameSave.Exploration.GetNode("Exploration6d"))
        Player.Instance.AddEXP(ProfessionType.Exploration, (float) (25 * GameSave.Exploration.GetNodeAmount("Exploration6d", 2)));
    }
    SingletonBehaviour<GameSave>.Instance.AddProgressIntCharacter("QuestsComplete", 1);
  }

  public float GetProgress(string progressCheck)
  {
    byte[] numArray;
    return this.progress.TryGetValue(progressCheck, out numArray) && numArray != null ? BitConverter.ToSingle(numArray, 0) : 0.0f;
  }

  public void SetProgress(string progressCheck, float value)
  {
    this.progress[progressCheck] = BitConverter.GetBytes(value);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.QuestData[this.questAsset.name][progressCheck] = BitConverter.GetBytes(value);
  }
}
