// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters1Cutscene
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

public class DarkWaters1Cutscene : Cutscene
{
  private NPCAI karish;
  private NPCAI rob;
  private NPCAI steve;
  private NPCAI olJimbo;
  private NPCAI odie;
  private NPCAI muffy;
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToTown;
  [SerializeField]
  private List<PathDescription> playerPathToConfused;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathFromPlayer;
  [Header("Rob Walk Paths")]
  [SerializeField]
  private List<PathDescription> robPathToPlayer;
  [Header("Steve Walk Paths")]
  [SerializeField]
  private List<PathDescription> stevePathToPlayer;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters1Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters1Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters1Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneThroneRoomUnlocked", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestonePalaceUnlocked", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters1Cutscene darkWaters1Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_0), new UnityAction(((Cutscene) darkWaters1Cutscene).Continue));
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Steve);
    yield return (object) darkWaters1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters01_D01, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rob);
    yield return (object) darkWaters1Cutscene.DialogueSingle(ScriptLocalization.DarkWaters01_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters01_O02, (UnityAction) null)
    }, false);
    darkWaters1Cutscene.rob.FacingDirection = Direction.North;
    darkWaters1Cutscene.steve.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    darkWaters1Cutscene.cinCamera01.cameraSpots[0].location = Player.Instance.CameraController.transform.position;
    darkWaters1Cutscene.cinCamera01.gameObject.SetActive(true);
    darkWaters1Cutscene.cinCamera01.CameraRoutine();
    yield return (object) new WaitForSeconds(6f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.SteveAndRob);
    yield return (object) darkWaters1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters01_D03, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_1), new UnityAction(((Cutscene) darkWaters1Cutscene).Continue));
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters1Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters01_O04, (UnityAction) null)
    }, false);
    Player.Instance.EmoteSurprised();
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.25f);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(darkWaters1Cutscene.playerPathToConfused, 3f, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_2));
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    yield return (object) darkWaters1Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters01_O05A, (UnityAction) null),
      (ScriptLocalization.DarkWaters01_O05B, (UnityAction) null)
    }, false);
    darkWaters1Cutscene.karish._pathMoveSpeed = 3f;
    // ISSUE: reference to a compiler-generated method
    darkWaters1Cutscene.karish.SetFullPath(darkWaters1Cutscene.karishPathToPlayer, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_3), 0.0f, true);
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters1Cutscene.karish.Bust, darkWaters1Cutscene.karish._bustOffset, darkWaters1Cutscene.karish.NPCName);
    yield return (object) darkWaters1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters01_D06, false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KarishBlownCover"))
      yield return (object) darkWaters1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters01_D07, false);
    else
      yield return (object) darkWaters1Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters01_D08, false);
    yield return (object) darkWaters1Cutscene.DialogueSingle(ScriptLocalization.DarkWaters01_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters01_O09A, (UnityAction) null),
      (ScriptLocalization.DarkWaters01_O09B, (UnityAction) null)
    }, false);
    yield return (object) darkWaters1Cutscene.DialogueSingle(ScriptLocalization.DarkWaters01_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters01_O10A, (UnityAction) null),
      (ScriptLocalization.DarkWaters01_O10B, (UnityAction) null)
    }, false);
    yield return (object) darkWaters1Cutscene.DialogueSingle(ScriptLocalization.DarkWaters01_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Quest_CatherinesPlan_FarewellText_00, (UnityAction) null),
      (ScriptLocalization.DarkWaters01_O11B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    darkWaters1Cutscene.karish.SetFullPath(darkWaters1Cutscene.karishPathFromPlayer, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_4), 0.0f, true);
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(darkWaters1Cutscene.\u003CSceneRoutine\u003Eb__16_5), new UnityAction(((Cutscene) darkWaters1Cutscene).Continue));
    yield return (object) darkWaters1Cutscene.WaitForContinue();
    darkWaters1Cutscene.Complete();
  }
}
