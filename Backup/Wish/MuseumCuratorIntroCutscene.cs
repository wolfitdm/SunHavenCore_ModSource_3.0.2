// Decompiled with JetBrains decompiler
// Type: Wish.MuseumCuratorIntroCutscene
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

public class MuseumCuratorIntroCutscene : Cutscene
{
  [SerializeField]
  private NPCAI covington;
  [SerializeField]
  private NPCAI artus;
  [SerializeField]
  private List<PathDescription> _artusPath;
  [SerializeField]
  private List<PathDescription> _covingtonPath;
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private CinematicCamera cinCam;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumCuratorIntroCutscene curatorIntroCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(curatorIntroCutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) curatorIntroCutscene).Continue));
    yield return (object) curatorIntroCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(curatorIntroCutscene._playerPath, 5f, new UnityAction(curatorIntroCutscene.\u003CSceneRoutine\u003Eb__7_1));
    yield return (object) curatorIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(" ");
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D1, false);
    Player.Instance.facingDirection = Direction.West;
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D2, false);
    curatorIntroCutscene.cinCam.CameraRoutine();
    yield return (object) new WaitForSeconds(3f);
    curatorIntroCutscene.artus.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_OfficiatorArtus);
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D3, false);
    curatorIntroCutscene.covington.FacingDirection = Direction.South;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Covington);
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D4, false);
    curatorIntroCutscene.artus.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.TNPCName_OfficiatorArtus);
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D5, false);
    curatorIntroCutscene.artus.SetFullPath(curatorIntroCutscene._artusPath, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Covington);
    yield return (object) curatorIntroCutscene.DialogueSingleNoResponse(ScriptLocalization.MuseumCuratorIntro_D6, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(curatorIntroCutscene.\u003CSceneRoutine\u003Eb__7_3), new UnityAction(((Cutscene) curatorIntroCutscene).Continue));
    yield return (object) curatorIntroCutscene.WaitForContinue();
    curatorIntroCutscene.Complete();
  }
}
