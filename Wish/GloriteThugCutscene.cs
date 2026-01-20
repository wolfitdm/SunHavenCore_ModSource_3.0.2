// Decompiled with JetBrains decompiler
// Type: Wish.GloriteThugCutscene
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

public class GloriteThugCutscene : Cutscene
{
  [SerializeField]
  private PathDescription playerPath;
  [SerializeField]
  private NPCAI nathaniel;
  [SerializeField]
  private NPCAI roza;
  [SerializeField]
  private NPCAI gloriteThug;

  private void OnDisable()
  {
    if ((bool) (Object) this.nathaniel)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    if ((bool) (Object) this.roza)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
    if (!(bool) (Object) this.gloriteThug)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gloriteThug);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    if ((bool) (Object) this.nathaniel)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    if ((bool) (Object) this.roza)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
    if (!(bool) (Object) this.gloriteThug)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gloriteThug);
  }

  protected override IEnumerator SceneRoutine()
  {
    GloriteThugCutscene gloriteThugCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", new Vector3(140.25f, 185.0852f, 0.0f));
      this.nathaniel.FacingDirection = Direction.East;
      this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(140.1667f, 183.0228f, 0.0f));
      this.roza.FacingDirection = Direction.East;
      this.gloriteThug = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Stephen", new Vector3(144.4583f, 184.0245f, 0.0f));
      this.gloriteThug.FacingDirection = Direction.West;
      Player.Instance.SetPosition((Vector3) this.playerPath.location);
      Player.Instance.facingDirection = Direction.West;
    }), new UnityAction(((Cutscene) gloriteThugCutscene).Continue));
    yield return (object) gloriteThugCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(gloriteThugCutscene.gloriteThug.Bust, gloriteThugCutscene.gloriteThug.NPCName);
    DialogueController instance1 = DialogueController.Instance;
    DialogueNode dialogue1 = new DialogueNode();
    dialogue1.dialogueText = new List<string>()
    {
      ScriptLocalization.GloriteThug_D1
    };
    UnityAction onComplete1 = new UnityAction(((Cutscene) gloriteThugCutscene).Continue);
    instance1.PushDialogue(dialogue1, onComplete1);
    yield return (object) gloriteThugCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gloriteThugCutscene.roza.Bust, gloriteThugCutscene.roza.NPCName);
    DialogueController instance2 = DialogueController.Instance;
    DialogueNode dialogue2 = new DialogueNode();
    dialogue2.dialogueText = new List<string>()
    {
      ScriptLocalization.GloriteThug_D2
    };
    UnityAction onComplete2 = new UnityAction(((Cutscene) gloriteThugCutscene).Continue);
    instance2.PushDialogue(dialogue2, onComplete2);
    yield return (object) gloriteThugCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gloriteThugCutscene.nathaniel.Bust, gloriteThugCutscene.nathaniel._bustOffset, gloriteThugCutscene.nathaniel.NPCName);
    DialogueController instance3 = DialogueController.Instance;
    DialogueNode dialogue3 = new DialogueNode();
    dialogue3.dialogueText = new List<string>()
    {
      ScriptLocalization.GloriteThug_D3
    };
    UnityAction onComplete3 = new UnityAction(((Cutscene) gloriteThugCutscene).Continue);
    instance3.PushDialogue(dialogue3, onComplete3);
    yield return (object) gloriteThugCutscene.WaitForContinue();
    gloriteThugCutscene.gloriteThug.FacingDirection = Direction.East;
    int response = 0;
    DialogueController.Instance.SetDefaultBox();
    yield return (object) gloriteThugCutscene.DialogueSingle(ScriptLocalization.GloriteThug_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GloriteThug_O4A, (UnityAction) (() =>
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AcceptGloriteThug", true);
        Utilities.UnlockAcheivement(37);
        response = 0;
      })),
      (ScriptLocalization.GloriteThug_O4B, (UnityAction) (() =>
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AcceptGloriteThug", false);
        Utilities.UnlockAcheivement(38);
        response = 1;
      }))
    }, true);
    string str = "";
    string dialogueResponseRoza = "";
    switch (response)
    {
      case 0:
        str = ScriptLocalization.GloriteThug_D5;
        dialogueResponseRoza = ScriptLocalization.GloriteThug_D6;
        break;
      case 1:
        gloriteThugCutscene.nathaniel.FacingDirection = Direction.South;
        str = ScriptLocalization.GloriteThug_D7;
        dialogueResponseRoza = ScriptLocalization.GloriteThug_D8;
        break;
    }
    gloriteThugCutscene.gloriteThug.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(gloriteThugCutscene.nathaniel.Bust, gloriteThugCutscene.nathaniel._bustOffset, gloriteThugCutscene.nathaniel.NPCName);
    DialogueController instance4 = DialogueController.Instance;
    DialogueNode dialogue4 = new DialogueNode();
    dialogue4.dialogueText = new List<string>() { str };
    UnityAction onComplete4 = new UnityAction(((Cutscene) gloriteThugCutscene).Continue);
    instance4.PushDialogue(dialogue4, onComplete4);
    yield return (object) gloriteThugCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(gloriteThugCutscene.roza.Bust, gloriteThugCutscene.roza.NPCName);
    DialogueController instance5 = DialogueController.Instance;
    DialogueNode dialogue5 = new DialogueNode();
    dialogue5.dialogueText = new List<string>()
    {
      dialogueResponseRoza
    };
    UnityAction onComplete5 = new UnityAction(((Cutscene) gloriteThugCutscene).Continue);
    instance5.PushDialogue(dialogue5, onComplete5);
    yield return (object) gloriteThugCutscene.WaitForContinue();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) gloriteThugCutscene).Continue));
    yield return (object) gloriteThugCutscene.WaitForContinue();
    gloriteThugCutscene.Complete();
  }
}
