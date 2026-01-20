// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters13Cutscene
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

public class DarkWaters13Cutscene : Cutscene
{
  private NPCAI karish;
  [Header("Other NPCs")]
  [SerializeField]
  private NPCAI guard01;
  [SerializeField]
  private NPCAI guard02;
  [SerializeField]
  private GameObject advisor;
  [Header("Cameras")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private CinematicCamera cinCamera02;
  [SerializeField]
  private CinematicCamera cinCamera03;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToKarish;
  [SerializeField]
  private List<PathDescription> playerPathToEscape;
  [SerializeField]
  private List<PathDescription> playerPathToCapture;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToCapture;
  [Header("Guard Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard01PathToCapture;
  [SerializeField]
  private List<PathDescription> guard02PathToCapture;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters13Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters13Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters13Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters14Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters13Cutscene waters13Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(true)), new UnityAction(((Cutscene) waters13Cutscene).Continue));
    yield return (object) waters13Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D01, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(waters13Cutscene.playerPathToKarish[0].location, "UnderwaterFactoryExterior", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToCapture[0].location);
      this.karish.FacingDirection = Direction.North;
      this.advisor.SetActive(true);
      this.guard01.gameObject.SetActive(true);
      this.guard02.gameObject.SetActive(true);
      this.guard01.FacingDirection = Direction.North;
      this.guard02.FacingDirection = Direction.North;
      Player.Instance.facingDirection = Direction.South;
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(true);
      this.Continue();
    }));
    yield return (object) waters13Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D02, false);
    waters13Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    DialogueController.Instance.SetDialogueBustVisuals(waters13Cutscene.karish.Bust, waters13Cutscene.karish._bustOffset, waters13Cutscene.karish.NPCName);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D03, false);
    waters13Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.25f);
    waters13Cutscene.karish.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D04, false);
    waters13Cutscene.karish.SetFullPath(waters13Cutscene.karishPathToCapture, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters13Cutscene.guard01.SetFullPath(waters13Cutscene.guard01PathToCapture, (UnityAction) (() =>
    {
      this.guard01.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters13Cutscene.guard02.SetFullPath(waters13Cutscene.guard02PathToCapture, (UnityAction) (() =>
    {
      this.guard02.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) waters13Cutscene.WaitForContinue();
    yield return (object) waters13Cutscene.WaitForContinue();
    yield return (object) waters13Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D05, false);
    Player.Instance.SetFullPath(waters13Cutscene.playerPathToEscape, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters13Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D06, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D07, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Enemy_Advisor);
    yield return (object) waters13Cutscene.DialogueSingle(ScriptLocalization.DarkWaters13_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters13_O08A, (UnityAction) null),
      (ScriptLocalization.DarkWaters13_O08B, (UnityAction) null)
    }, false);
    yield return (object) waters13Cutscene.DialogueSingle(ScriptLocalization.DarkWaters13_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ThreeEllipsis, (UnityAction) null)
    }, true);
    Player.Instance.SetFullPath(waters13Cutscene.playerPathToCapture, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) waters13Cutscene.WaitForContinue();
    yield return (object) waters13Cutscene.DialogueSingle(ScriptLocalization.DarkWaters13_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters13_O10, (UnityAction) null)
    }, false);
    yield return (object) waters13Cutscene.DialogueSingle(ScriptLocalization.DarkWaters13_D11, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters13_O11, (UnityAction) null)
    }, false);
    yield return (object) waters13Cutscene.DialogueSingle(ScriptLocalization.DarkWaters13_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters13_O12A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters13_O12B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D13, true);
        break;
      case 1:
        yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D14, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.advisor.SetActive(false);
      this.guard01.gameObject.SetActive(false);
      this.guard02.gameObject.SetActive(false);
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneWhirlpoolLocked", true);
    }), new UnityAction(((Cutscene) waters13Cutscene).Continue));
    yield return (object) waters13Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D15, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(370.58f, 73.36f, 0.0f), "2playerfarm", onLoad: (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.cinCamera03.gameObject.SetActive(false);
      Player.Instance.facingDirection = Direction.South;
      this.Continue();
    }));
    yield return (object) waters13Cutscene.WaitForContinue();
    yield return (object) waters13Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters13_D16, true);
    waters13Cutscene.Complete();
  }
}
