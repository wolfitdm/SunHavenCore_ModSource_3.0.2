// Decompiled with JetBrains decompiler
// Type: Wish.MuseumFinalCutscene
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

public class MuseumFinalCutscene : Cutscene
{
  [SerializeField]
  private NPCAI covington;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private MuseumCurator museumCurator;

  public override void Initialize()
  {
    base.Initialize();
    this.museumCurator.GetTotalMuseumProgress();
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumFinalCutscene museumFinalCutscene = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => Player.Instance.facingDirection = Direction.North), new UnityAction(((Cutscene) museumFinalCutscene).Continue));
    yield return (object) museumFinalCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Covington);
    yield return (object) museumFinalCutscene.DialogueSingle(ScriptLocalization.MuseumFinal_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumFinal_O1, (UnityAction) null)
    }, false);
    yield return (object) museumFinalCutscene.DialogueSingle(ScriptLocalization.MuseumFinal_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumFinal_O2A, (UnityAction) null),
      (ScriptLocalization.MuseumFinal_O2B, (UnityAction) null)
    }, false);
    museumFinalCutscene.covington.FacingDirection = Direction.North;
    yield return (object) museumFinalCutscene.DialogueSingle(ScriptLocalization.MuseumFinal_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AreYouAlright, (UnityAction) null)
    }, false);
    museumFinalCutscene.covington.FacingDirection = Direction.South;
    yield return (object) museumFinalCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumFinal_D4, false);
    yield return (object) museumFinalCutscene.DialogueSingle(ScriptLocalization.MuseumFinal_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ItWasMyPleasure, (UnityAction) null),
      (ScriptLocalization.DontMentionItPeriod, (UnityAction) null)
    }, false);
    yield return (object) museumFinalCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumFinal_D6, false);
    Player.Instance.Inventory.AddItem(13137);
    yield return (object) museumFinalCutscene.DialogueSingle(ScriptLocalization.MuseumFinal_D7, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumFinal_O7A, (UnityAction) null),
      (ScriptLocalization.ThanksExcited, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(museumFinalCutscene.\u003CSceneRoutine\u003Eb__5_1), new UnityAction(((Cutscene) museumFinalCutscene).Continue));
    yield return (object) museumFinalCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) museumFinalCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumFinal_D8, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(museumFinalCutscene.\u003CSceneRoutine\u003Eb__5_2), new UnityAction(((Cutscene) museumFinalCutscene).Continue));
    yield return (object) museumFinalCutscene.WaitForContinue();
    museumFinalCutscene.Complete();
  }
}
