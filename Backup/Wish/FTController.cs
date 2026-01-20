// Decompiled with JetBrains decompiler
// Type: Wish.FTController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FTController : Cutscene
{
  [Header("Game Objects")]
  public ItemData[] Rewards;
  private string NPC;
  private NPCAI npcScript;
  private bool isInteractable;
  private int cost;

  private void Start()
  {
    this.npcScript = this.GetComponent<NPCAI>();
    this.isInteractable = true;
    this.NPC = ScriptLocalization.NPCName_Sombasu;
    this.cost = 15;
  }

  public void InteractWithBooth()
  {
    if (!this.isInteractable)
      return;
    this.StartIntro();
  }

  private void StartIntro() => this.StartCoroutine(this.IntroDialogue());

  private IEnumerator IntroDialogue()
  {
    FTController ftController = this;
    ftController.isInteractable = false;
    ftController.npcScript.canInteract = false;
    DialogueController.Instance.SetDefaultBox(ftController.NPC);
    bool hasEnough = false;
    bool play = false;
    string str;
    if (GameSave.Tickets < ftController.cost)
    {
      str = $"<color=\"red\"><b>(-{ftController.cost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {ScriptLocalization.Carnival_FortuneTeller_R2a}</color>";
      hasEnough = false;
    }
    else
    {
      str = $"<b>(-{ftController.cost.ToString()} <sprite=\"ticket_icon\" index=0>)</b> {ScriptLocalization.Carnival_FortuneTeller_R2a}";
      hasEnough = true;
    }
    yield return (object) ftController.DialogueTreeNormal(ScriptLocalization.Carnival_FortuneTeller_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Carnival_FortuneTeller_R1, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.Carnival_FortuneTeller_D2
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (str, (UnityAction) (() =>
        {
          if (hasEnough)
            play = true;
          else
            this.StartCoroutine(this.NotEnoughTickets());
        })),
        (ScriptLocalization.Carnival_FortuneTeller_R2b, (UnityAction) (() => { }))
      }
    }, true);
    if (play)
    {
      ftController.StartCoroutine(ftController.FortuneDialogue());
    }
    else
    {
      yield return (object) ftController.DialogueSingleNoResponse(ScriptLocalization.Carnival_FortuneTeller_D3, true);
      ftController.EnablePlayer();
    }
  }

  private IEnumerator NotEnoughTickets()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FTController ftController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    DialogueController.Instance.SetDefaultBox(ftController.NPC);
    // ISSUE: reference to a compiler-generated field
    // ISSUE: reference to a compiler-generated method
    this.\u003C\u003E2__current = (object) ftController.DialogueSingle(ScriptLocalization.Carnival_FortuneTeller_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.SeeYaExcited, new UnityAction(ftController.\u003CNotEnoughTickets\u003Eb__9_0))
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private IEnumerator FortuneDialogue()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    FTController ftController = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      ftController.EnablePlayer();
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    Player.Instance.AddTicketsAndRegisterSource(-ftController.cost, 60002, 1, MoneySource.Exploration, showNotification: true);
    DialogueController.Instance.SetDefaultBox(ftController.NPC);
    Vector3 dropPosition = new Vector3(ftController.transform.position.x, ftController.transform.position.y - 1.41421354f, ftController.transform.position.z);
    ItemData itemData = ftController.Rewards[Random.Range(0, ftController.Rewards.Length)];
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) ftController.DialogueSingleWithResponse(ScriptLocalization.Carnival_FortuneTeller_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Carnival_FortuneTeller_R5a, (UnityAction) (() => Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, itemData.id))),
      (ScriptLocalization.Carnival_FortuneTeller_R5b, (UnityAction) (() => Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, itemData.id)))
    }, new List<string>()
    {
      ScriptLocalization.Carnival_FortuneTeller_D6,
      ScriptLocalization.Carnival_FortuneTeller_D7
    }, true);
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }

  private void EnablePlayer()
  {
    this.isInteractable = true;
    this.npcScript.canInteract = true;
  }
}
