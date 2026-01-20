// Decompiled with JetBrains decompiler
// Type: Wish.IntroCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class IntroCutscene : Cutscene
{
  [SerializeField]
  private Cart _minecart;

  private void OnEnable()
  {
    ScenePortalManager.onLoadedWorld += new UnityAction(((Cutscene) this).Begin);
  }

  private void OnDisable()
  {
    ScenePortalManager.onLoadedWorld -= new UnityAction(((Cutscene) this).Begin);
  }

  public override void Complete()
  {
    base.Complete();
    DialogueController.Instance.CancelDialogue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(396.7917f, 296.5135f), "2playerfarm", onFade: (UnityAction) (() =>
    {
      SingletonBehaviour<DayCycle>.Instance.Time = new DateTime(1, 2, 1, 21, 0, 0, DateTimeKind.Utc).ToUniversalTime();
      this._minecart.UnParentCart();
      UIHandler.Instance.ShowAllUI();
      Player.Instance.facingDirection = Direction.South;
    }), fadeType: SceneFadeType.Fade);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLucia", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToAnne", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToNathaniel", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("intro", true);
    Cutscene.InInstancedCustcene = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    IntroCutscene introCutscene = this;
    Cutscene.WithinMultipartCutscene = true;
    Cutscene.InInstancedCustcene = true;
    SingletonBehaviour<DayCycle>.Instance.Time = new DateTime(1, 2, 1, 6, 0, 0, DateTimeKind.Utc).ToUniversalTime();
    DialogueController.Instance.CancelDialogue();
    UIHandler.Instance.HideAllUI(true);
    introCutscene._minecart.Ride((Vector2) (introCutscene._minecart.transform.position + new Vector3(-0.33f, 0.0f)), (Vector2) (introCutscene._minecart.transform.position + new Vector3(-0.33f, 1E+07f)), MinecartRide.Constant);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) new WaitForSeconds(3f);
    int response = 0;
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "Lookin' like clear skies ahead, which is good news for us. Full moon gives good visibility, and that means no unwelcome surprises on the road.[]I'm sure you've heard the same rumors I have. Monsters and the like."
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "Yes I have."),
            action = (UnityAction) (() =>
            {
              response = 0;
              this.Continue();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => "No, I haven't. Are we safe?"),
            action = (UnityAction) (() =>
            {
              response = 1;
              this.Continue();
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => "I don't care to talk about it."),
            action = (UnityAction) (() =>
            {
              response = 2;
              this.Continue();
            })
          }
        }
      }
    }, animateOnComplete: false);
    string dialogueResponse = "";
    switch (response)
    {
      case 0:
        dialogueResponse = "I wouldn't worry much. In my experience, monsters mind themselves so long as you do the same.[]Not everyone would agree, though. You'll see the military is holed up in Sun Haven now. Better safe than sorry, I s'pose.";
        break;
      case 1:
        dialogueResponse = "I don' mean to worry you, friend. We're plenty safe. Just nice havin' the moon to see by is all.";
        break;
      case 2:
        dialogueResponse = "That's prob'ly for the best. Rumors and hearsay don't do nobody no good.";
        break;
    }
    yield return (object) introCutscene.WaitForContinue();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        dialogueResponse,
        "Not long before we hit Sun Haven now. Not much traffic goin' this way these days.[]Must be somethin' out here for you, eh? Say, what's important enough to get you this far out in the country?"
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "A farm."),
            action = (UnityAction) (() =>
            {
              response = 0;
              this.Continue();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => "Community."),
            action = (UnityAction) (() =>
            {
              response = 1;
              this.Continue();
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => "Solitude."),
            action = (UnityAction) (() =>
            {
              response = 2;
              this.Continue();
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => "A new beginning."),
            action = (UnityAction) (() =>
            {
              response = 3;
              this.Continue();
            })
          }
        }
      }
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    switch (response)
    {
      case 0:
        dialogueResponse = "Farm life is simple livin'. Livin' off your own sweat is a respectable lifestyle.";
        break;
      case 1:
        dialogueResponse = "People need each other, so I understand. Livin' alone ain't no way to live at all.";
        break;
      case 2:
        dialogueResponse = "All the time I spend in this wagon, I know a thing or two about solitude. There's a lot you can learn just by spendin' time alone.";
        break;
      case 3:
        dialogueResponse = "A passenger once told me that every moment is a new beginning. Or somethin' like that.";
        break;
    }
    yield return (object) introCutscene.WaitForContinue();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        dialogueResponse,
        "Oh! See that shootin' star? Now's yer chance - make a wish! But hold yer breath and blow it to the sky, otherwise it won' come true."
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => "[Wish for Romance]"),
            action = (UnityAction) (() =>
            {
              Player.Instance.Inventory.AddItem(6202, 1, 0, true);
              response = 0;
              this.Continue();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => "[Wish for Riches]"),
            action = (UnityAction) (() =>
            {
              Player.Instance.Inventory.AddItem(6201, 1, 0, true);
              response = 1;
              this.Continue();
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => "[Wish for Adventure]"),
            action = (UnityAction) (() =>
            {
              Player.Instance.Inventory.AddItem(6200, 1, 0, true);
              response = 2;
              this.Continue();
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => "[Wish for Peace]"),
            action = (UnityAction) (() =>
            {
              Player.Instance.Inventory.AddItem(6203, 1, 0, true);
              response = 3;
              this.Continue();
            })
          }
        }
      }
    }, animateOnComplete: false, ignoreDialogueOnGoing: true);
    yield return (object) introCutscene.WaitForContinue();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      "*GASP* I - couldn't think of a wish in time... nearly blacked out! Well I hope you got yer wish out. And lookit that, we're here! Guess I'll be the first to welcome you. XX. Welcome to Sun Haven!"
    };
    UnityAction onComplete = new UnityAction(((Cutscene) introCutscene).Continue);
    instance.PushDialogue(dialogue, onComplete, ignoreDialogueOnGoing: true);
    yield return (object) introCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    introCutscene.Complete();
  }
}
