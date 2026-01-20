// Decompiled with JetBrains decompiler
// Type: Wish.ShiningSuniteDepositBox
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ShiningSuniteDepositBox : Entity, IInteractable
{
  protected bool interacting;
  [SerializeField]
  private int payAmount = 1500;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting || DialogueController.Instance.DialogueOnGoing || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedShiningSunite"))
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ShiningSuniteDepositBox
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => this.CheckPrice(this.payAmount, ScriptLocalization.BernardsTreasure_O11A + " ")),
            action = (UnityAction) (() => this.PayCollateral(this.payAmount))
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BernardsTreasure_O11B),
            action = (UnityAction) (() => this.EndInteract(0))
          }
        }
      }
    });
  }

  private string CheckPrice(int cost, string optionText)
  {
    string str = $"(-{cost.ToString()} <sprite=\"gold_icon\" index=0>)";
    if (GameSave.Coins < cost)
      optionText = $"<color=\"red\">{optionText} <b>{str}</b>.";
    else
      optionText = $"{optionText} <b>{str}</b>.";
    return optionText;
  }

  private void PayCollateral(int amount)
  {
    if (GameSave.Coins < amount)
      return;
    Player.Instance.AddMoneyAndRegisterSource(-amount, 60000, 1, MoneySource.Exploration, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedShiningSunite", true);
    Player.Instance.QuestList.CompleteQuest("BernardsTreasure02Quest");
    Player.Instance.QuestList.StartQuest("BrightLightBigCityQuest");
    Player.Instance.Inventory.AddItem(21153, 1, true);
    this.EndInteract(0);
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      InteractionInfo interactionPoint = new InteractionInfo();
      interactionPoint.transform = this.transform;
      interactionPoint.interactionPoint = this.transform.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f);
      List<string> stringList;
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CollectedShiningSunite"))
        stringList = new List<string>()
        {
          ScriptLocalization.Deposit
        };
      else
        stringList = new List<string>();
      interactionPoint.interactionText = stringList;
      return interactionPoint;
    }
  }
}
