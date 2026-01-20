// Decompiled with JetBrains decompiler
// Type: Wish.JunAndGiuseppePaintingCutscene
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

public class JunAndGiuseppePaintingCutscene : Cutscene
{
  [SerializeField]
  private GameObject paintBlobs;
  [SerializeField]
  private GameObject cinCam;
  [Header("Painting")]
  [SerializeField]
  private GameObject paintingGO;
  [SerializeField]
  private GameObject paintYellow;
  [SerializeField]
  private GameObject paintYellowTipped;
  [Header("Giuseppe")]
  private NPCAI giuseppe;
  [SerializeField]
  private List<PathDescription> giuseppePath;
  [Header("Jun")]
  private NPCAI jun;
  [SerializeField]
  private List<PathDescription> junPath;
  [Header("Topi")]
  private NPCAI topi;
  [SerializeField]
  private List<PathDescription> topiPath;
  [Header("Pod")]
  private NPCAI pod;
  [SerializeField]
  private List<PathDescription> podPath;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 23 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (JunAndGiuseppePaintingCutscene)))
      this.paintBlobs.SetActive(true);
    else
      this.paintBlobs.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    JunAndGiuseppePaintingCutscene paintingCutscene = this;
    UIHandler.Instance.HideAllUI();
    paintingCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(paintingCutscene.\u003CSceneRoutine\u003Eb__16_0), new UnityAction(((Cutscene) paintingCutscene).Continue));
    yield return (object) paintingCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    paintingCutscene.jun.SetFullPath(paintingCutscene.junPath, new UnityAction(paintingCutscene.\u003CSceneRoutine\u003Eb__16_1), 0.0f, true);
    yield return (object) paintingCutscene.WaitForContinue();
    paintingCutscene.jun.FacingDirection = Direction.North;
    paintingCutscene.giuseppe.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D7, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D9, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D10, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D13, false);
    paintingCutscene.topi._pathMoveSpeed = 5f;
    paintingCutscene.pod._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    paintingCutscene.topi.SetFullPath(paintingCutscene.topiPath, new UnityAction(paintingCutscene.\u003CSceneRoutine\u003Eb__16_2), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    paintingCutscene.pod.SetFullPath(paintingCutscene.podPath, new UnityAction(paintingCutscene.\u003CSceneRoutine\u003Eb__16_3), 0.0f, true);
    yield return (object) paintingCutscene.WaitForContinue();
    yield return (object) paintingCutscene.WaitForContinue();
    paintingCutscene.paintYellow.SetActive(false);
    paintingCutscene.paintYellowTipped.SetActive(true);
    paintingCutscene.topi.FacingDirection = Direction.West;
    paintingCutscene.giuseppe.FacingDirection = Direction.East;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Topi);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D14, false);
    paintingCutscene.giuseppe.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Giuseppe);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(paintingCutscene.jun.Bust, paintingCutscene.jun.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Happy, false);
    yield return (object) paintingCutscene.DialogueSingleNoResponse(ScriptLocalization.JunAndGiuseppePainting_D18, false);
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(paintingCutscene.\u003CSceneRoutine\u003Eb__16_4));
    yield return (object) paintingCutscene.WaitForContinue();
    paintingCutscene.Complete();
  }
}
