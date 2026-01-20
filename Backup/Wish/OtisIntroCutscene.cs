// Decompiled with JetBrains decompiler
// Type: Wish.OtisIntroCutscene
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

public class OtisIntroCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    OtisIntroCutscene otisIntroCutscene = this;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(otisIntroCutscene._playerPath, 5f, new UnityAction(otisIntroCutscene.\u003CSceneRoutine\u003Eb__2_0));
    yield return (object) otisIntroCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Otis);
    yield return (object) otisIntroCutscene.DialogueSingle(ScriptLocalization.OtisIntro_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhoAreYou, (UnityAction) null)
    }, false);
    yield return (object) otisIntroCutscene.DialogueSingle(ScriptLocalization.OtisIntro_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OtisIntro_O2, (UnityAction) null)
    }, false);
    yield return (object) otisIntroCutscene.DialogueSingle(ScriptLocalization.OtisIntro_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OtisIntro_O3A, (UnityAction) null),
      (ScriptLocalization.OtisIntro_O3B, (UnityAction) null)
    }, false);
    yield return (object) otisIntroCutscene.DialogueSingle(ScriptLocalization.OtisIntro_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OtisIntro_O4, (UnityAction) null)
    }, false);
    yield return (object) otisIntroCutscene.DialogueSingle(ScriptLocalization.OtisIntro_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AlrightTrailOff, (UnityAction) null)
    }, true);
    otisIntroCutscene.Complete();
  }
}
