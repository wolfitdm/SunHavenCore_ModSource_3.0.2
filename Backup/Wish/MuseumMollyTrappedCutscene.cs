// Decompiled with JetBrains decompiler
// Type: Wish.MuseumMollyTrappedCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using SunHaven.DataSystems;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class MuseumMollyTrappedCutscene : Cutscene
{
  [SerializeField]
  private NPCAI molly;
  [SerializeField]
  private GameObject mollyNPC;
  [SerializeField]
  private GameObject buriedMolly;
  [SerializeField]
  private GameObject roadBlock;
  [SerializeField]
  private CinematicCamera cinCam;
  [SerializeField]
  private TextAsset preComplete;
  [SerializeField]
  private TextAsset complete;
  [SerializeField]
  private DialogueDataType newPreComplete;
  [SerializeField]
  private DialogueDataType newComplete;

  public override void Initialize()
  {
    base.Initialize();
    this.mollyNPC.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (MuseumMollyTrappedCutscene)));
    this.buriedMolly.SetActive(!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (MuseumMollyTrappedCutscene)));
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("MuseumComplete"))
      this.molly._currentCycle = this.newPreComplete;
    else
      this.molly._currentCycle = this.newComplete;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumMollyTrappedCutscene mollyTrappedCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(mollyTrappedCutscene.\u003CSceneRoutine\u003Eb__11_0), new UnityAction(((Cutscene) mollyTrappedCutscene).Continue));
    yield return (object) mollyTrappedCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox("?");
    yield return (object) mollyTrappedCutscene.DialogueSingle(ScriptLocalization.MuseumMollyTrapped_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyTrapped_O1, (UnityAction) null)
    }, false);
    mollyTrappedCutscene.cinCam.CameraRoutine();
    yield return (object) new WaitForSeconds(3f);
    yield return (object) mollyTrappedCutscene.DialogueSingle(ScriptLocalization.MuseumMollyTrapped_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyTrapped_O2A, (UnityAction) null),
      (ScriptLocalization.MuseumMollyTrapped_O2B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(mollyTrappedCutscene.\u003CSceneRoutine\u003Eb__11_1), new UnityAction(((Cutscene) mollyTrappedCutscene).Continue));
    yield return (object) mollyTrappedCutscene.WaitForContinue();
    mollyTrappedCutscene.roadBlock.SetActive(true);
    mollyTrappedCutscene.Complete();
  }
}
