// Decompiled with JetBrains decompiler
// Type: Wish.DrWornhardtPatientKaraCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DrWornhardtPatientKaraCutscene : Cutscene
{
  [SerializeField]
  private GameObject footprints;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject tnpcs;
  [SerializeField]
  private GameObject wornhardtAndKara;
  [SerializeField]
  private Animator wornhardtAndKaraAnimator;
  [SerializeField]
  private RuntimeAnimatorController[] wornhardtAndKaraSeasonal;
  [Header("Wornhardt")]
  private NPCAI wornhardt;
  [SerializeField]
  private List<PathDescription> wornhardtPath1;
  [SerializeField]
  private List<PathDescription> wornhardtPath2;
  [SerializeField]
  private List<PathDescription> wornhardtPath3;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 12 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (DrWornhardtPatientKaraCutscene)))
      this.footprints.SetActive(true);
    else
      this.footprints.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    DrWornhardtPatientKaraCutscene patientKaraCutscene = this;
    UIHandler.Instance.HideAllUI();
    patientKaraCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(patientKaraCutscene.\u003CSceneRoutine\u003Eb__13_0), new UnityAction(((Cutscene) patientKaraCutscene).Continue));
    yield return (object) patientKaraCutscene.WaitForContinue();
    patientKaraCutscene.wornhardtAndKaraAnimator.Play("Walk");
    patientKaraCutscene.wornhardtAndKara.transform.DOMove((Vector3) patientKaraCutscene.wornhardtPath1[1].location, 6f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) patientKaraCutscene).Continue));
    yield return (object) patientKaraCutscene.WaitForContinue();
    patientKaraCutscene.wornhardtAndKaraAnimator.Play("Idle");
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D3, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D5, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D7, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D9, false);
    patientKaraCutscene.wornhardtAndKaraAnimator.Play("Walk");
    patientKaraCutscene.wornhardtAndKara.transform.DOMove((Vector3) patientKaraCutscene.wornhardtPath2[1].location, 6f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(new TweenCallback(((Cutscene) patientKaraCutscene).Continue));
    yield return (object) patientKaraCutscene.WaitForContinue();
    patientKaraCutscene.wornhardtAndKaraAnimator.Play("Collapse");
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D17, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(patientKaraCutscene.wornhardt.Bust, patientKaraCutscene.wornhardt.NPCName);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D19, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Kara);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D20, true);
    patientKaraCutscene.cinCam.transform.SetParent(patientKaraCutscene.transform);
    patientKaraCutscene.wornhardtAndKaraAnimator.Play("Walk");
    patientKaraCutscene.wornhardtAndKara.transform.DOMove((Vector3) patientKaraCutscene.wornhardtPath3[1].location, 15f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear);
    yield return (object) new WaitForSeconds(5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(patientKaraCutscene.\u003CSceneRoutine\u003Eb__13_1));
    yield return (object) patientKaraCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) patientKaraCutscene.DialogueSingleNoResponse(ScriptLocalization.DrWornhardtPatientKara_D22, false);
    patientKaraCutscene.Complete();
  }

  private void SetSeasonalAnimation()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.wornhardtAndKaraAnimator.runtimeAnimatorController = this.wornhardtAndKaraSeasonal[0];
        break;
      case Season.Summer:
        this.wornhardtAndKaraAnimator.runtimeAnimatorController = this.wornhardtAndKaraSeasonal[1];
        break;
      case Season.Fall:
        this.wornhardtAndKaraAnimator.runtimeAnimatorController = this.wornhardtAndKaraSeasonal[2];
        break;
      case Season.Winter:
        this.wornhardtAndKaraAnimator.runtimeAnimatorController = this.wornhardtAndKaraSeasonal[3];
        break;
    }
  }
}
