// Decompiled with JetBrains decompiler
// Type: Wish.WelcomeToSunHaven5Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class WelcomeToSunHaven5Cutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> emmettPath1;
  [SerializeField]
  private List<PathDescription> emmettPath2;
  [SerializeField]
  private NPCAI emmett;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.emmett.FacingDirection = Direction.South;
    this.emmett.canInteract = true;
    DOVirtual.DelayedCall(3f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("GeneralStore"))
        return;
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.GeneralStoreGoodsTitle, ScriptLocalization.GeneralStoreGoodsInfo, new List<(Transform, Vector3, Direction)>(), 29, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GeneralStore", true)));
    }));
  }

  protected override IEnumerator SceneRoutine()
  {
    WelcomeToSunHaven5Cutscene sunHaven5Cutscene = this;
    Player.Instance.SetFullPath(sunHaven5Cutscene.playerPath, 2.75f, new UnityAction(((Cutscene) sunHaven5Cutscene).Continue));
    sunHaven5Cutscene.emmett.transform.position = (Vector3) sunHaven5Cutscene.emmettPath1[0].location;
    sunHaven5Cutscene.emmett.FacingDirection = Direction.West;
    sunHaven5Cutscene.emmett.canInteract = false;
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.West;
    // ISSUE: reference to a compiler-generated method
    sunHaven5Cutscene.emmett.SetFullPath(sunHaven5Cutscene.emmettPath1, new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_0), 0.0f, true);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(sunHaven5Cutscene.emmett.Bust, sunHaven5Cutscene.emmett.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D1
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) sunHaven5Cutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    sunHaven5Cutscene.emmett.SetFullPath(sunHaven5Cutscene.emmettPath2, new UnityAction(((Cutscene) sunHaven5Cutscene).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(0.6f);
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.SetFullPath(sunHaven5Cutscene.playerPath2, 2.75f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North));
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    sunHaven5Cutscene.emmett.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(sunHaven5Cutscene.emmett.Bust, sunHaven5Cutscene.emmett.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven5_O2A)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete2 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_2);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D3
    };
    dialogue3.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven5_O3A)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete3 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_3);
    instance3.PushDialogue(dialogue3, onComplete3, false);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D4
    };
    dialogue4.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven5_O4A)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete4 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_4);
    instance4.PushDialogue(dialogue4, onComplete4, false);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D5
    };
    dialogue5.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven5_O5A)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete5 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_5);
    instance5.PushDialogue(dialogue5, onComplete5, false);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController instance6 = DialogueController.Instance;
    DialogueNode dialogue6 = new DialogueNode();
    dialogue6.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D6
    };
    dialogue6.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.SureLoveTo)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.WelcomeToSunHaven5_O6B)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete6 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_6);
    instance6.PushDialogue(dialogue6, onComplete6, false);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    DialogueController instance7 = DialogueController.Instance;
    DialogueNode dialogue7 = new DialogueNode();
    dialogue7.dialogueText = new List<string>()
    {
      ScriptLocalization.WelcomeToSunHaven5_D7
    };
    dialogue7.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.Alright)
        }
      }
    };
    // ISSUE: reference to a compiler-generated method
    UnityAction onComplete7 = new UnityAction(sunHaven5Cutscene.\u003CSceneRoutine\u003Eb__6_7);
    instance7.PushDialogue(dialogue7, onComplete7);
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    Player.Instance.Inventory.AddItem(21050);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => { }), new UnityAction(((Cutscene) sunHaven5Cutscene).Continue));
    yield return (object) sunHaven5Cutscene.WaitForContinue();
    Player.Instance.QuestList.CompleteQuest("WelcomeToSunHaven5Quest");
    Player.Instance.QuestList.StartQuest("QuarryOrderQuest");
    yield return (object) new WaitForSeconds(0.5f);
    sunHaven5Cutscene.Complete();
  }
}
