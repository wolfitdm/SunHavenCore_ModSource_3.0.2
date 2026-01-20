// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters12Cutscene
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

public class DarkWaters12Cutscene : Cutscene
{
  private NPCAI zaria;
  private NPCAI karish;
  [SerializeField]
  private NPCAI guard01;
  [SerializeField]
  private GameObject zariaCart;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [SerializeField]
  private CinematicCamera cinCamera04;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToOutsideFactory;
  [SerializeField]
  private List<PathDescription> playerPathToInsideFactory;
  [SerializeField]
  private List<PathDescription> playerPathToLadder;
  [SerializeField]
  private List<PathDescription> playerPathToTopFloor;
  [SerializeField]
  private List<PathDescription> playerPathToOffice;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToInsideFactory;
  [SerializeField]
  private List<PathDescription> karishPathToLadder;
  [SerializeField]
  private List<PathDescription> karishPathToTopFloor;
  [SerializeField]
  private List<PathDescription> karishPathToOffice;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [SerializeField]
  private List<PathDescription> zariaPathToOutsideFactory01;
  [SerializeField]
  private List<PathDescription> zariaPathToOutsideFactory02;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters12Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters12Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters12Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters13Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneFactoryUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters12Cutscene waters12Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_0), new UnityAction(((Cutscene) waters12Cutscene).Continue));
    yield return (object) waters12Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.karish.SetFullPath(waters12Cutscene.karishPathToPlayer, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_1), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D01, true);
    yield return (object) waters12Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.zaria.SetFullPath(waters12Cutscene.zariaPathToPlayer, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_2), 0.0f, true);
    Player.Instance.facingDirection = Direction.South;
    waters12Cutscene.karish.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D02, true);
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O03A, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O03B, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D05, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D06, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D08, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D09, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.LetsGo, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O10B, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D11, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters12Cutscene.playerPathToOutsideFactory[0].location, "UnderwaterFactoryExterior", onLoad: new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_3));
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D12, true);
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.zaria.SetFullPath(waters12Cutscene.zariaPathToOutsideFactory01, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_4), 0.0f, true);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D13, false);
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D14, false);
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.zaria.SetFullPath(waters12Cutscene.zariaPathToOutsideFactory02, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_5), 0.0f, true);
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.FactoryGuard);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.zaria.Bust, waters12Cutscene.zaria._bustOffset, waters12Cutscene.zaria.NPCName);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.FactoryGuard);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D17, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters12Cutscene.playerPathToInsideFactory[0].location, "UnderwaterFactoryInteriorBottomFloor", onLoad: new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_6));
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D19, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O19, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_7), new UnityAction(((Cutscene) waters12Cutscene).Continue));
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    waters12Cutscene.karish.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    waters12Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    waters12Cutscene.karish.FacingDirection = Direction.West;
    waters12Cutscene.karish.EmoteSurprised();
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D20, false);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D21, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.UnwelcomeWelcoming3_O26, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O21B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.karish.SetFullPath(waters12Cutscene.karishPathToLadder, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_8), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters12Cutscene.playerPathToLadder, 2f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_9));
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) waters12Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters12Cutscene.playerPathToTopFloor[0].location, "UnderwaterFactoryInteriorTopFloor", onLoad: new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_10));
    yield return (object) waters12Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.karish.SetFullPath(waters12Cutscene.karishPathToTopFloor, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_11), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters12Cutscene.playerPathToTopFloor, 2f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_12));
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(waters12Cutscene.karish.Bust, waters12Cutscene.karish._bustOffset, waters12Cutscene.karish.NPCName);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D22, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O22A, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O22B, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.West;
    waters12Cutscene.cinCamera04.transform.SetParent(waters12Cutscene.karish.transform);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D23, true);
    // ISSUE: reference to a compiler-generated method
    waters12Cutscene.karish.SetFullPath(waters12Cutscene.karishPathToOffice, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_13), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(waters12Cutscene.playerPathToOffice, 3f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_14));
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) waters12Cutscene.WaitForContinue();
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D24, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O24, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.FacingDirection = Direction.South;
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters07_O02, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O26A, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O26B, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) waters12Cutscene.DialogueSingle(ScriptLocalization.DarkWaters12_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters12_O27A, (UnityAction) null),
      (ScriptLocalization.DarkWaters12_O27B, (UnityAction) null)
    }, false);
    waters12Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D28, true);
    waters12Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_15), new UnityAction(((Cutscene) waters12Cutscene).Continue));
    yield return (object) waters12Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters12Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters12_D29, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(waters12Cutscene.\u003CSceneRoutine\u003Eb__24_16), new UnityAction(((Cutscene) waters12Cutscene).Continue));
    yield return (object) waters12Cutscene.WaitForContinue();
    waters12Cutscene.Complete();
  }
}
