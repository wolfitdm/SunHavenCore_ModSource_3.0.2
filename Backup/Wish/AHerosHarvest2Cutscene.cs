// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest2Cutscene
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

public class AHerosHarvest2Cutscene : Cutscene
{
  private NPCAI wornhardt;
  [SerializeField]
  private List<PathDescription> _playerPathToLobby;
  [SerializeField]
  private List<PathDescription> _playerPathToExit;
  [SerializeField]
  private List<PathDescription> _wornhardtPathToPlayer;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest2Quest");
    Player.Instance.QuestList.StartQuest("AHerosHarvest3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvest2Cutscene harvest2Cutscene = this;
    UIHandler.Instance.HideAllUI();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) harvest2Cutscene).Continue));
    yield return (object) harvest2Cutscene.WaitForContinue();
    Player.Instance.SetFullPath(harvest2Cutscene._playerPathToLobby, 3f, (UnityAction) (() => { }));
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Bernard);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O1A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest2_O1B, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O2A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest2_O2B, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O3A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest2_O3B, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O4, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D5, new List<(string, UnityAction)>()
    {
      ("...", (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D6, true);
    yield return (object) new WaitForSeconds(0.75f);
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D7, true);
    yield return (object) new WaitForSeconds(1f);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D8, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O8, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D9, false);
    Player.Instance.facingDirection = Direction.South;
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D10, false);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D11, false);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(80.83334f, 65.58415f), "Hospital", onFade: new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_2), onLoad: new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_3));
    yield return (object) harvest2Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D12, false);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = true;
    yield return (object) new WaitForSeconds(0.15f);
    Player.Instance.EyesClosed = false;
    DialogueController.Instance.SetDialogueBustVisuals(harvest2Cutscene.wornhardt);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O13, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest2_D14, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O14, (UnityAction) null)
    }, false);
    yield return (object) harvest2Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest2_D15, false);
    // ISSUE: reference to a compiler-generated method
    harvest2Cutscene.wornhardt.SetFullPath(harvest2Cutscene._wornhardtPathToPlayer, new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_4), 0.0f, true);
    yield return (object) harvest2Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(harvest2Cutscene._playerPathToExit, 5f, new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_5));
    yield return (object) harvest2Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest2Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest2_O15A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest2_O15B, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest2Cutscene.\u003CSceneRoutine\u003Eb__7_6), new UnityAction(((Cutscene) harvest2Cutscene).Continue));
    yield return (object) harvest2Cutscene.WaitForContinue();
    harvest2Cutscene.Complete();
  }
}
