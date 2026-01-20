// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene3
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

public class NivarasLessonCommonalityCutscene3 : Cutscene
{
  private NPCAI gorwin;

  private void OnDisable()
  {
    if (!(bool) (Object) this.gorwin)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.gorwin)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.gorwin);
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality3Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene3 commonalityCutscene3 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene3).Continue));
    yield return (object) commonalityCutscene3.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(59.5f, 64.05209f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    commonalityCutscene3.gorwin = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Gorwin", new Vector3(56.25f, 64.05209f, 0.0f));
    commonalityCutscene3.gorwin.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(commonalityCutscene3.gorwin);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O02A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality3_O02B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality3_O03B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O04, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O05, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene3.DialogueSingle(ScriptLocalization.NivarasLessonCommonality3_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality3_O06, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene3).Continue));
    yield return (object) commonalityCutscene3.WaitForContinue();
    commonalityCutscene3.Complete();
  }
}
