// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters8Cutscene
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

public class DarkWaters8Cutscene : Cutscene
{
  private NPCAI karish;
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
  private List<PathDescription> playerPathToLockjaw;
  [Header("Karish Walk Paths")]
  [SerializeField]
  private List<PathDescription> karishPathToPlayer;
  [SerializeField]
  private List<PathDescription> karishPathToLockjaw;

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("DarkWaters8Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters8Cutscene), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters8Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters9Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters8Cutscene darkWaters8Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.East;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera01.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) darkWaters8Cutscene).Continue));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    int response = 0;
    yield return (object) new WaitForSeconds(0.5f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters8Cutscene.karish.Bust, darkWaters8Cutscene.karish._bustOffset, darkWaters8Cutscene.karish.NPCName);
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O01, (UnityAction) null)
    }, false);
    darkWaters8Cutscene.cinCamera02.cameraSpots[0].location = darkWaters8Cutscene.cinCamera01.transform.position;
    darkWaters8Cutscene.cinCamera02.gameObject.SetActive(true);
    darkWaters8Cutscene.cinCamera01.gameObject.SetActive(false);
    darkWaters8Cutscene.cinCamera02.CameraRoutine();
    yield return (object) new WaitForSeconds(5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera02.gameObject.SetActive(false);
      this.cinCamera01.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) darkWaters8Cutscene).Continue));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O02A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters08_O02B, (UnityAction) (() => response = 1))
    }, false);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.25f);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.25f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    switch (response)
    {
      case 0:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D03, true);
        break;
      case 1:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D04, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToLockjaw[0].location);
      this.karish.FacingDirection = Direction.North;
      Player.Instance.transform.position = (Vector3) this.playerPathToLockjaw[0].location;
      Player.Instance.facingDirection = Direction.North;
      this.cinCamera01.gameObject.SetActive(false);
      this.cinCamera03.gameObject.SetActive(true);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) darkWaters8Cutscene).Continue));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    darkWaters8Cutscene.karish.SetFullPath(darkWaters8Cutscene.karishPathToLockjaw, (UnityAction) (() =>
    {
      this.karish.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    Player.Instance.SetFullPath(darkWaters8Cutscene.playerPathToLockjaw, 3f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.North;
      this.Continue();
    }));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lockjaw);
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O05A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters08_O05B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D06, true);
        break;
      case 1:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D07, true);
        break;
    }
    yield return (object) new WaitForSeconds(0.1f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters8Cutscene.karish.Bust, darkWaters8Cutscene.karish._bustOffset, darkWaters8Cutscene.karish.NPCName);
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D08, true);
    darkWaters8Cutscene.karish.FacingDirection = Direction.North;
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_Lockjaw);
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D09, true);
    yield return (object) new WaitForSeconds(0.1f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    Player.Instance.facingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters8Cutscene.karish.Bust, darkWaters8Cutscene.karish._bustOffset, darkWaters8Cutscene.karish.NPCName);
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D10, true);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters8Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O11A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters08_O11B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D12, true);
        break;
      case 1:
        yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D13, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.karish = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Karish", (Vector3) this.karishPathToPlayer[0].location);
      this.karish.FacingDirection = Direction.West;
      Player.Instance.transform.position = (Vector3) this.playerPathToKarish[0].location;
      Player.Instance.facingDirection = Direction.East;
      this.cinCamera01.gameObject.SetActive(true);
      this.cinCamera03.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
    }), new UnityAction(((Cutscene) darkWaters8Cutscene).Continue));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) darkWaters8Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O14, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDialogueBustVisuals(darkWaters8Cutscene.karish.Bust, darkWaters8Cutscene.karish._bustOffset, darkWaters8Cutscene.karish.NPCName);
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D15, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O15, (UnityAction) null)
    }, false);
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D16, false);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.25f);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.25f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O17A, (UnityAction) null),
      (ScriptLocalization.DarkWaters08_O17B, (UnityAction) null)
    }, false);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) new WaitForSeconds(1.25f);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    yield return (object) new WaitForSeconds(0.25f);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) darkWaters8Cutscene.DialogueSingle(ScriptLocalization.DarkWaters08_D18, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters08_O18, (UnityAction) null)
    }, false);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(8, Direction.South);
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D19, false);
    darkWaters8Cutscene.karish.SetAnimationStatePermanent(0, Direction.South);
    darkWaters8Cutscene.karish.FacingDirection = Direction.West;
    yield return (object) darkWaters8Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters08_D20, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.cinCamera01.gameObject.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.karish);
    }), new UnityAction(((Cutscene) darkWaters8Cutscene).Continue));
    yield return (object) darkWaters8Cutscene.WaitForContinue();
    darkWaters8Cutscene.Complete();
  }
}
