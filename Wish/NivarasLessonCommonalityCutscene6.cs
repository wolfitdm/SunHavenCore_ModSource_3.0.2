// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene6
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

public class NivarasLessonCommonalityCutscene6 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality6Quest", "Amanda");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene6 commonalityCutscene6 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene6).Continue));
    yield return (object) commonalityCutscene6.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) commonalityCutscene6.DialogueSingle(ScriptLocalization.NivarasLessonCommonality6_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality6_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene6.DialogueSingle(ScriptLocalization.NivarasLessonCommonality6_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality6_O02, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene6.DialogueSingle(ScriptLocalization.NivarasLessonCommonality6_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality6_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality6_O03B, (UnityAction) null)
    }, true);
    commonalityCutscene6.Complete();
  }
}
