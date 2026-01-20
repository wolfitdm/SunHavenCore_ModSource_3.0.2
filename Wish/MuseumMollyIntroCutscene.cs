// Decompiled with JetBrains decompiler
// Type: Wish.MuseumMollyIntroCutscene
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

public class MuseumMollyIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private GameObject mollyNPC;
  [SerializeField]
  private GameObject buriedMolly;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    MuseumMollyIntroCutscene mollyIntroCutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(mollyIntroCutscene.\u003CSceneRoutine\u003Eb__4_0), new UnityAction(((Cutscene) mollyIntroCutscene).Continue));
    yield return (object) mollyIntroCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Molly);
    yield return (object) mollyIntroCutscene.DialogueSingle(ScriptLocalization.MuseumMollyIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyIntro_O1A, (UnityAction) null),
      (ScriptLocalization.MuseumMollyIntro_O1B, (UnityAction) null)
    }, false);
    yield return (object) mollyIntroCutscene.DialogueSingle(ScriptLocalization.MuseumMollyIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyIntro_O2, (UnityAction) null)
    }, false);
    yield return (object) mollyIntroCutscene.DialogueSingle(ScriptLocalization.MuseumMollyIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyIntro_O3, (UnityAction) null)
    }, false);
    yield return (object) mollyIntroCutscene.DialogueSingle(ScriptLocalization.MuseumMollyIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.MuseumMollyIntro_O4, (UnityAction) null)
    }, false);
    yield return (object) mollyIntroCutscene.DialogueSingle(ScriptLocalization.MuseumMollyIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ExcitedGotIt, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => { }), new UnityAction(((Cutscene) mollyIntroCutscene).Continue));
    yield return (object) mollyIntroCutscene.WaitForContinue();
    mollyIntroCutscene.Complete();
  }
}
