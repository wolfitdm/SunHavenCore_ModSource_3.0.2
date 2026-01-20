// Decompiled with JetBrains decompiler
// Type: Wish.NathanielTrainingCampCutscene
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

public class NathanielTrainingCampCutscene : Cutscene
{
  [SerializeField]
  private GameObject disturbedDirt;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject tnpcs;
  private DateTime originalTime;
  [Header("Nathaniel")]
  private NPCAI nathaniel;
  [SerializeField]
  private List<PathDescription> nathanielPath;
  [Header("Roza")]
  private NPCAI roza;
  [SerializeField]
  private List<PathDescription> rozaPath;
  [Header("Soldiers")]
  private NPCAI pinto;
  private NPCAI sophie;
  private NPCAI calvin;
  private NPCAI lester;
  private NPCAI allison;
  [SerializeField]
  private GameObject soldiers;
  [SerializeField]
  private NewTownNorthEntranceQuestManager questManager;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    this.questManager.Initialize();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 3 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (NathanielTrainingCampCutscene)))
      this.disturbedDirt.SetActive(true);
    else
      this.disturbedDirt.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    NathanielTrainingCampCutscene trainingCampCutscene = this;
    UIHandler.Instance.HideAllUI();
    trainingCampCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(trainingCampCutscene.\u003CSceneRoutine\u003Eb__17_0), new UnityAction(((Cutscene) trainingCampCutscene).Continue));
    yield return (object) trainingCampCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(trainingCampCutscene.nathaniel.Bust, trainingCampCutscene.nathaniel.NPCName);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pinto);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainingCampCutscene.nathaniel.Bust, trainingCampCutscene.nathaniel.NPCName);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Calvin);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(trainingCampCutscene.nathaniel.Bust, trainingCampCutscene.nathaniel.NPCName);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D7, false);
    trainingCampCutscene.nathaniel._pathMoveSpeed = 3f;
    // ISSUE: reference to a compiler-generated method
    trainingCampCutscene.nathaniel.SetFullPath(trainingCampCutscene.nathanielPath, new UnityAction(trainingCampCutscene.\u003CSceneRoutine\u003Eb__17_1), 0.0f, true);
    yield return (object) new WaitForSeconds(0.25f);
    // ISSUE: reference to a compiler-generated method
    trainingCampCutscene.roza.SetFullPath(trainingCampCutscene.rozaPath, new UnityAction(trainingCampCutscene.\u003CSceneRoutine\u003Eb__17_2), 0.0f, true);
    yield return (object) trainingCampCutscene.WaitForContinue();
    yield return (object) trainingCampCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pinto);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Sophie);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Calvin);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pinto);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NathanielTrainingCamp_Soldiers);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Roza);
    yield return (object) trainingCampCutscene.DialogueSingleNoResponse(ScriptLocalization.NathanielTrainingCamp_D15, true);
    yield return (object) new WaitForSeconds(0.5f);
    trainingCampCutscene.DestroyNPCs();
    trainingCampCutscene.soldiers.SetActive(true);
    yield return (object) new WaitForSeconds(5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(trainingCampCutscene.\u003CSceneRoutine\u003Eb__17_3));
    yield return (object) trainingCampCutscene.WaitForContinue();
    trainingCampCutscene.Complete();
  }

  private void InitializeNPCs()
  {
    this.nathaniel = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Nathaniel", (Vector3) this.nathanielPath[0].location);
    this.nathaniel.FacingDirection = Direction.North;
    this.roza = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Roza", new Vector3(92.41f, 109.7f, 0.0f));
    this.roza.FacingDirection = Direction.North;
    this.pinto = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Pinto", new Vector3(96.77f, 113.86f, 0.0f));
    this.pinto.FacingDirection = Direction.South;
    this.sophie = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Sophie", new Vector3(98.95f, 114.3f, 0.0f));
    this.sophie.FacingDirection = Direction.South;
    this.calvin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Calvin", new Vector3(94.55f, 113.7f, 0.0f));
    this.calvin.FacingDirection = Direction.South;
    this.lester = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lester", new Vector3(90.43f, 114.3f, 0.0f));
    this.lester.FacingDirection = Direction.South;
    this.allison = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Allison", new Vector3(92.35f, 113.86f, 0.0f));
    this.allison.FacingDirection = Direction.South;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.nathaniel);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.roza);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.pinto);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.sophie);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.calvin);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lester);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.allison);
  }
}
