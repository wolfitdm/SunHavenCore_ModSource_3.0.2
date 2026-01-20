// Decompiled with JetBrains decompiler
// Type: Wish.QuestAsset
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using SunHaven.DataSystems;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[CreateAssetMenu(fileName = "Quest", menuName = "Quest", order = 1)]
[Serializable]
public class QuestAsset : ScriptableObject
{
  [Header("Name")]
  public string questName;
  public string keyQuestName;
  [Header("Importance")]
  public QuestType questType;
  public int importance;
  public bool hidden;
  public bool repeatable;
  [Header("NPC")]
  public string npcToTurnInTo;
  public string keyNPCToTurnInTo;
  public string overrideTurnInText;
  public string keyOverrideTurnInText;
  public bool showTurnInOnMap;
  public string turnInMap;
  public Vector2 turnInLocation;
  [Header("Requirements")]
  public QuestRequirementEnum questRequirements;
  public List<ItemCollectionQuestRequirement> itemRequirements;
  public List<QuestProgressRequirement> questProgressRequirements;
  public List<QuestKillRequirement> killRequirements;
  public int daysToDo = -1;
  public List<Progress> characterProgressRequirements;
  public List<Progress> worldProgressRequirements;
  [Header("Accept Quest Items")]
  public List<ItemInfo> acceptQuestItems;
  public List<SerializedItemDataAmount> acceptQuestItems2;
  [Header("Remove Items On Complete")]
  public List<ItemInfo> removeItemsOnComplete;
  public List<SerializedItemDataAmount> removeItemsOnComplete2;
  [Header("Give Items On Complete")]
  public List<ItemInfo> giveItemsOnComplete;
  public List<SerializedItemDataAmount> giveItemsOnComplete2;
  [Header("Rewards")]
  public List<ItemInfo> guaranteeRewards;
  public List<SerializedItemDataAmount> guaranteeRewards2;
  public List<ItemInfo> choiceRewards;
  public List<SerializedItemDataAmount> choiceRewards2;
  public string characterProgress;
  public string characterProgress2;
  public string characterProgress3;
  public string worldProgress;
  [Header("Text")]
  public List<FarewellMessage> farewellMessages = new List<FarewellMessage>()
  {
    new FarewellMessage()
    {
      farewellText = "No problem.",
      keyFarewellText = "NoProblem"
    },
    new FarewellMessage()
    {
      farewellText = "See ya!",
      keyFarewellText = "SeeYaExcited"
    }
  };
  [TextArea(10, 10)]
  public string endTex;
  public string keyEndTex;
  [TextArea(10, 10)]
  public string questDescription;
  public string keyQuestDescription;
  [TextArea(10, 10)]
  public string bulletinBoardDescription;
  public string keyBulletinBoardDescription;
  public string bulletinBoardSignOff = "-";
  public string bulletinBoardNPC;
  public string keyBulletinBoadNPC;
  public string bulletinBoardPS;
  public string keyBulletinBoardPS;
  public TextAsset questDialogueText;
  public DialogueDataType dialogueDataType;
  public QuestAsset nextQuest;
  public float randomNumber;

  public string LocalizedQuestName => LocalizeText.TranslateText(this.keyQuestName, this.questName);

  public Quest GenerateQuest(Dictionary<string, byte[]> progress)
  {
    Quest quest = new Quest()
    {
      name = this.name,
      progress = progress,
      questAsset = this
    };
    if (quest.progress == null)
      quest.progress = new Dictionary<string, byte[]>();
    return quest;
  }

  private void GetRandomNumber() => this.randomNumber = UnityEngine.Random.Range(0.0f, 1f);

  private void DebugProgress()
  {
    Debug.Log((object) this.characterProgress);
    Debug.Log((object) this.characterProgress2);
    Debug.Log((object) this.worldProgress);
  }
}
