// Decompiled with JetBrains decompiler
// Type: Wish.OverworkedLiamCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class OverworkedLiamCutscene : Cutscene
{
  [SerializeField]
  private GameObject kidsToys;
  [SerializeField]
  private GameObject cinCam;
  [Header("Liam")]
  private NPCAI liam;
  [SerializeField]
  private List<PathDescription> liamPath1;
  [Header("Emma")]
  private NPCAI emma;
  [SerializeField]
  private List<PathDescription> emmaPath;
  [Header("Elizabeth")]
  private NPCAI elizabeth;
  [SerializeField]
  private List<PathDescription> elizabethPath;
  [Header("Emmett")]
  [SerializeField]
  private NPCAI emmett;
  [SerializeField]
  private List<PathDescription> emmettPath;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 6 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (OverworkedLiamCutscene)))
      this.kidsToys.SetActive(true);
    else
      this.kidsToys.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    OverworkedLiamCutscene overworkedLiamCutscene = this;
    UIHandler.Instance.HideAllUI();
    overworkedLiamCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(overworkedLiamCutscene.\u003CSceneRoutine\u003Eb__13_0), new UnityAction(((Cutscene) overworkedLiamCutscene).Continue));
    yield return (object) overworkedLiamCutscene.WaitForContinue();
    yield return (object) overworkedLiamCutscene.WaitForContinue();
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D7, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D10, false);
    // ISSUE: reference to a compiler-generated method
    overworkedLiamCutscene.emmett.SetFullPath(overworkedLiamCutscene.emmettPath, new UnityAction(overworkedLiamCutscene.\u003CSceneRoutine\u003Eb__13_1), 0.0f, true);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D11, false);
    yield return (object) overworkedLiamCutscene.WaitForContinue();
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D13, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D14, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D15, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D16, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D18, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D19, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Jordan);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D20, false);
    overworkedLiamCutscene.liam.EmoteSurprised();
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D21, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D22, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emmett);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D24, false);
    overworkedLiamCutscene.liam.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.West;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(0.5f);
    overworkedLiamCutscene.liam.FacingDirection = Direction.South;
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDialogueBustVisuals(overworkedLiamCutscene.liam.Bust, overworkedLiamCutscene.liam.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) overworkedLiamCutscene.DialogueSingleNoResponse(ScriptLocalization.OverworkedLiam_D25, false);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(overworkedLiamCutscene.\u003CSceneRoutine\u003Eb__13_2));
    yield return (object) overworkedLiamCutscene.WaitForContinue();
    overworkedLiamCutscene.Complete();
  }

  private void InitializeNPCs()
  {
    this.liam = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam", (Vector3) this.liamPath1[0].location);
    this.liam.FacingDirection = Direction.East;
    this.emma = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Emma", (Vector3) this.emmaPath[0].location);
    this.emma.FacingDirection = Direction.South;
    this.elizabeth = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elizabeth", (Vector3) this.elizabethPath[0].location);
    this.elizabeth.FacingDirection = Direction.South;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.liam);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.emma);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.elizabeth);
  }
}
