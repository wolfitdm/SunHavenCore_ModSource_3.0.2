// Decompiled with JetBrains decompiler
// Type: Wish.TheSunDragonsProtectionCutscene1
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

public class TheSunDragonsProtectionCutscene1 : Cutscene
{
  private string currentScene;
  private Vector2 currentPosition;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.Invincible = false;
  }

  protected override IEnumerator SceneRoutine()
  {
    TheSunDragonsProtectionCutscene1 protectionCutscene1 = this;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Invincible = true;
    Player.Instance.facingDirection = Direction.South;
    protectionCutscene1.currentScene = ScenePortalManager.ActiveSceneName;
    protectionCutscene1.currentPosition = (Vector2) Player.Instance.transform.position;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.ListenToMyWords
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) protectionCutscene1).Continue);
    instance1.PushDialogue(dialogue1, onComplete1, false);
    yield return (object) protectionCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(114f, 112.9725f, 0.0f), "DragonsMeet", (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      Player.Instance.HideGraphics();
      Player.Instance.SetZoom(2f);
    }));
    yield return (object) protectionCutscene1.WaitForContinue();
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elios);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.TheSunDragonsProtection1_D2
    };
    dialogue2.responses = new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.OnMyWay),
          action = (UnityAction) (() => response = 0)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.TheSunDragonsProtection1_O2B),
          action = (UnityAction) (() => response = 1)
        }
      }
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) protectionCutscene1).Continue);
    instance2.PushDialogue(dialogue2, onComplete2, false);
    yield return (object) protectionCutscene1.WaitForContinue();
    string str = "";
    switch (response)
    {
      case 0:
        str = ScriptLocalization.TheSunDragonsProtection1_D3;
        break;
      case 1:
        str = ScriptLocalization.TheSunDragonsProtection1_D4;
        break;
    }
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>() { str };
    UnityAction onComplete3 = new UnityAction(((Cutscene) protectionCutscene1).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    Player.Instance.QuestList.CompleteQuest("TheSunDragonsProtection3Quest");
    Player.Instance.QuestList.StartQuest("TheSunDragonsProtection4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheSunDragonsProtectionCutscene1), true);
    yield return (object) protectionCutscene1.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(protectionCutscene1.currentPosition, protectionCutscene1.currentScene, (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      Player.Instance.ShowGraphics();
      Player.Instance.SetZoom((float) Settings.Zoom);
    }));
    yield return (object) protectionCutscene1.WaitForContinue();
    Player.Instance.LeftBed = false;
    protectionCutscene1.Complete();
  }
}
