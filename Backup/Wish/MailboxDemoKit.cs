// Decompiled with JetBrains decompiler
// Type: Wish.MailboxDemoKit
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MailboxDemoKit : Selectable<Mailbox>
{
  protected bool confirmDestroying;

  public override void UseDown1()
  {
    if (!(bool) (Object) this._currentDecoration || this.confirmDestroying)
      return;
    this.confirmDestroying = true;
    Player.Instance.AddPauseObject("demokit");
    this.canUpdateSelection = false;
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "Change me?"
    };
    dialogue.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => "Yes."),
          action = new UnityAction(this.DestroyHouse)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "No."),
          action = (UnityAction) null
        }
      }
    };
    UnityAction onComplete = (UnityAction) (() =>
    {
      Player.Instance.RemovePauseObject("demokit");
      this.canUpdateSelection = true;
      this.confirmDestroying = false;
    });
    instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
  }

  private void DestroyHouse()
  {
    int progressIntWorld = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("MailboxesPlaced");
    if (progressIntWorld > 0)
    {
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this._currentDecoration.Position, this._currentDecoration.Size, (int) this._currentDecoration.sceneID, true);
      Player.Instance.Inventory.RemoveItemAt(Player.Instance.ItemIndex, 1);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("MailboxesPlaced", progressIntWorld - 1);
      Debug.Log((object) ("Mailbox Count: " + SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("MailboxesPlaced").ToString()));
    }
    else
    {
      DialogueController.Instance.SetDefaultBox();
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.MailboxDemolitionKit_Warning
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "Okay."),
            action = (UnityAction) null
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() =>
      {
        Player.Instance.RemovePauseObject("demokit");
        this.canUpdateSelection = true;
        this.confirmDestroying = false;
      });
      instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
    }
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (!this.player.IsOwner)
      return;
    Player.Instance.RemovePauseObject("demokit");
  }
}
