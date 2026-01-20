// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene7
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

public class NivarasLessonCommonalityCutscene7 : Cutscene
{
  private NPCAI wesley;

  private void OnDisable()
  {
    if (!(bool) (Object) this.wesley)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.wesley);
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality7Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene7 commonalityCutscene7 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene7).Continue));
    yield return (object) commonalityCutscene7.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(50.08334f, 60.28085f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    commonalityCutscene7.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(50.08334f, 62.16647f, 0.0f));
    commonalityCutscene7.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(commonalityCutscene7.wesley);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O02, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality7_O03B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O04, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O05, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O06, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O07, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueTreeNormal(ScriptLocalization.NivarasLessonCommonality7_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O08A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality7_O08B, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality7_O08C, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.NivarasLessonCommonality7_D09,
      ScriptLocalization.NivarasLessonCommonality7_D10,
      ScriptLocalization.NivarasLessonCommonality7_D11
    }, new List<List<(string, UnityAction)>>()
    {
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonCommonality7_O11A, (UnityAction) null),
        (ScriptLocalization.NivarasLessonCommonality7_O11B, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonCommonality7_O11A, (UnityAction) null),
        (ScriptLocalization.NivarasLessonCommonality7_O11B, (UnityAction) null)
      },
      new List<(string, UnityAction)>()
      {
        (ScriptLocalization.NivarasLessonCommonality7_O11A, (UnityAction) null),
        (ScriptLocalization.NivarasLessonCommonality7_O11B, (UnityAction) null)
      }
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D12, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality7_O12A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality7_O12B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene7.DialogueSingle(ScriptLocalization.NivarasLessonCommonality7_D13, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DontMentionIt, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene7).Continue));
    yield return (object) commonalityCutscene7.WaitForContinue();
    commonalityCutscene7.Complete();
  }
}
