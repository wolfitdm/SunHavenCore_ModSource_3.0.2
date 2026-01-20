// Decompiled with JetBrains decompiler
// Type: Wish.UnwelcomeWelcomingCutscene1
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

public class UnwelcomeWelcomingCutscene1 : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath1;
  [SerializeField]
  private List<PathDescription> playerPath2;
  [SerializeField]
  private List<PathDescription> cordeliaPath1;
  [SerializeField]
  private List<PathDescription> cordeliaPath2;
  [SerializeField]
  private List<PathDescription> dariusPath1;
  [SerializeField]
  private List<PathDescription> dariusPath2;
  [SerializeField]
  private List<PathDescription> xylaPath1;
  [SerializeField]
  private List<PathDescription> xylaPath2;
  private NPCAI cordelia;
  private NPCAI darius;
  private NPCAI xyla;

  public override void Initialize()
  {
    if (Player.Instance.QuestList.HasQuest("UnwelcomeWelcoming1Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (UnwelcomeWelcomingCutscene1), false);
    else
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (UnwelcomeWelcomingCutscene1), true);
    base.Initialize();
  }

  private void OnDisable()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.cordelia);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.xyla);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.cordelia);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.darius);
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.xyla);
    Player.Instance.QuestList.CompleteQuest("UnwelcomeWelcoming1Quest");
    Player.Instance.QuestList.StartQuest("UnwelcomeWelcoming2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToCordelia", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToXyla", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToDarius", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    UnwelcomeWelcomingCutscene1 welcomingCutscene1 = this;
    Player.Instance.SetFullPath(welcomingCutscene1.playerPath1, 4f, (UnityAction) (() =>
    {
      this.Continue();
      Player.Instance.facingDirection = Direction.North;
    }));
    yield return (object) welcomingCutscene1.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Witherguard);
    yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming1_O01A, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D02, true);
    welcomingCutscene1.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", (Vector3) welcomingCutscene1.cordeliaPath1[0].location);
    welcomingCutscene1.cordelia.SetFullPath(welcomingCutscene1.cordeliaPath1, new UnityAction(((Cutscene) welcomingCutscene1).Continue), 0.0f, true);
    yield return (object) welcomingCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.cordelia.Bust, welcomingCutscene1.cordelia.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming1_O03A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming1_O03B, (UnityAction) (() => { }))
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene1.playerPath2[0].location, "Withergatecastletransition", onFade: (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      this.cordelia.transform.position = (Vector3) this.cordeliaPath2[0].location;
      this.cordelia.Scene = "Withergatecastletransition";
    }));
    yield return (object) welcomingCutscene1.WaitForContinue();
    welcomingCutscene1.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", (Vector3) welcomingCutscene1.dariusPath1[0].location);
    welcomingCutscene1.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", (Vector3) welcomingCutscene1.xylaPath1[0].location);
    Player.Instance.SetFullPath(welcomingCutscene1.playerPath2, welcomingCutscene1.cordelia._pathMoveSpeed);
    welcomingCutscene1.cordelia.SetFullPath(welcomingCutscene1.cordeliaPath2, (UnityAction) (() => this.cordelia.FacingDirection = Direction.North), 0.0f, true);
    welcomingCutscene1.darius.SetFullPath(welcomingCutscene1.dariusPath1, new UnityAction(((Cutscene) welcomingCutscene1).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    welcomingCutscene1.xyla.SetFullPath(welcomingCutscene1.xylaPath1);
    yield return (object) welcomingCutscene1.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming1_O04A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming1_O04B, (UnityAction) (() => { }))
    }, true);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.cordelia.Bust, welcomingCutscene1.cordelia.NPCName);
    welcomingCutscene1.cordelia.FacingDirection = Direction.West;
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D05, true);
    yield return (object) new WaitForSeconds(0.75f);
    welcomingCutscene1.cordelia.FacingDirection = Direction.North;
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming1_O07A, (UnityAction) (() => { })),
      (ScriptLocalization.UnwelcomeWelcoming1_O07B, (UnityAction) (() => { }))
    }, false);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.xyla.Bust, welcomingCutscene1.xyla._bustOffset, welcomingCutscene1.xyla.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.cordelia.Bust, welcomingCutscene1.cordelia.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D11, true);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.xyla.Bust, welcomingCutscene1.xyla._bustOffset, welcomingCutscene1.xyla.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D12, false);
    welcomingCutscene1.darius.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D13, false);
    welcomingCutscene1.darius.FacingDirection = Direction.South;
    int option = 0;
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NeedToSpeakToDynus, (UnityAction) (() => option = 0)),
      (ScriptLocalization.UnwelcomeWelcoming1_O14B, (UnityAction) (() => option = 1))
    }, false);
    if (option == 1)
    {
      yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D15, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.UnwelcomeWelcoming1_O15, (UnityAction) (() => option = 0))
      }, false);
      yield return (object) welcomingCutscene1.DialogueSingle(ScriptLocalization.UnwelcomeWelcoming1_D16, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.UnwelcomeWelcoming1_O16, (UnityAction) (() => option = 0))
      }, false);
    }
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.race == (byte) 6)
      yield return (object) welcomingCutscene1.DialogueSingleNoResponse(" <sprite=\"race_dialogue_demon_icon\" index=0>" + ScriptLocalization.UnwelcomeWelcoming1_D17, false);
    else
      yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D18, false);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.xyla.Bust, welcomingCutscene1.xyla._bustOffset, welcomingCutscene1.xyla.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D20, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.xyla.Bust, welcomingCutscene1.xyla._bustOffset, welcomingCutscene1.xyla.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D22, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.darius.Bust, welcomingCutscene1.darius._bustOffset, welcomingCutscene1.darius.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.cordelia.Bust, welcomingCutscene1.cordelia.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D24, false);
    DialogueController.Instance.SetDialogueBustVisuals(welcomingCutscene1.xyla.Bust, welcomingCutscene1.xyla._bustOffset, welcomingCutscene1.xyla.NPCName);
    yield return (object) welcomingCutscene1.DialogueSingleNoResponse(ScriptLocalization.UnwelcomeWelcoming1_D25, true);
    welcomingCutscene1.cordelia.FacingDirection = Direction.West;
    welcomingCutscene1.darius.SetFullPath(welcomingCutscene1.dariusPath2, new UnityAction(((Cutscene) welcomingCutscene1).Continue), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    welcomingCutscene1.xyla.SetFullPath(welcomingCutscene1.xylaPath2);
    yield return (object) welcomingCutscene1.WaitForContinue();
    yield return (object) new WaitForSeconds(0.75f);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(welcomingCutscene1.playerPath1[0].location, "WithergateOutskirts", new UnityAction(((Cutscene) welcomingCutscene1).Continue));
    yield return (object) welcomingCutscene1.WaitForContinue();
    welcomingCutscene1.Complete();
  }
}
