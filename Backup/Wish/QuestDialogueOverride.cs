// Decompiled with JetBrains decompiler
// Type: Wish.QuestDialogueOverride
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.Utilities;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class QuestDialogueOverride : MonoBehaviour, IQuestItem
{
  [SerializeField]
  private QuestAsset quest;
  [SerializeField]
  private string progressTrigger;
  [SerializeField]
  private NPCAI npc;
  [SerializeField]
  private string overrideText;
  [SerializeField]
  private ItemInfo itemToGive;

  public QuestAsset Quest => this.quest;

  public GameObject GameObject => this.gameObject;

  public bool DeactivateOnComplete => false;

  private void OnEnable()
  {
    QuestList.OnAcceptQuest += new UnityAction<Wish.Quest>(this.CheckQuestForDialogueOverride);
  }

  private void OnDisable()
  {
    QuestList.OnAcceptQuest -= new UnityAction<Wish.Quest>(this.CheckQuestForDialogueOverride);
  }

  public void LoadQuest(Wish.Quest questToLoad) => this.CheckQuestForDialogueOverride(questToLoad);

  private void CheckQuestForDialogueOverride(Wish.Quest questToLoad)
  {
    if (!questToLoad.questAsset.questName.Equals(this.Quest.questName) || this.progressTrigger.IsNullOrWhitespace() || (double) questToLoad.GetProgress(this.progressTrigger) >= 1.0)
      return;
    this.npc.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.overrideText
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "Thanks."),
            action = new UnityAction(this.CompleteProgress)
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => "See ya!"),
            action = new UnityAction(this.CompleteProgress)
          }
        }
      }
    });
  }

  public void CompleteProgress()
  {
    Player.Instance.QuestList.GetQuest(this.quest.name).SetProgress(this.progressTrigger, 1f);
    if (this.itemToGive != null && (Object) this.itemToGive.item != (Object) null)
      Player.Instance.Inventory.AddItem(this.itemToGive.item.id, this.itemToGive.amount, true);
    this.npc.CancelDialogueOverride();
  }
}
