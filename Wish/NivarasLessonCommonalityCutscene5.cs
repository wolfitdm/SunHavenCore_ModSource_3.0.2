// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene5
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

public class NivarasLessonCommonalityCutscene5 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality5Quest", "Amanda");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene5 commonalityCutscene5 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene5).Continue));
    yield return (object) commonalityCutscene5.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O02, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality5_O03B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O04, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle("No.", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O05, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle("No!", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O06, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D07, new List<(string, UnityAction)>()
    {
      ("Why not?", (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O08, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O09, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality5_O10, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D11, new List<(string, UnityAction)>()
    {
      ("How do I do that?", (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene5.DialogueSingle(ScriptLocalization.NivarasLessonCommonality5_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OkayBeRightBack, (UnityAction) null)
    }, true);
    commonalityCutscene5.Complete();
  }
}
