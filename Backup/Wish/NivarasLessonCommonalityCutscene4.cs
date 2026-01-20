// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene4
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

public class NivarasLessonCommonalityCutscene4 : Cutscene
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
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene4 commonalityCutscene4 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene4).Continue));
    yield return (object) commonalityCutscene4.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    commonalityCutscene4.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", Player.Instance.transform.position + new Vector3(0.0f, -2f, 0.0f));
    commonalityCutscene4.wesley.FacingDirection = Direction.North;
    DialogueController.Instance.SetDialogueBustVisuals(commonalityCutscene4.wesley);
    yield return (object) commonalityCutscene4.DialogueSingle(ScriptLocalization.NivarasLessonCommonality4_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality4_O01, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene4.DialogueSingle(ScriptLocalization.NivarasLessonCommonality4_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality4_O02, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene4.DialogueSingle(ScriptLocalization.NivarasLessonCommonality4_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality4_O03A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality4_O03B, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene4.DialogueSingle(ScriptLocalization.NivarasLessonCommonality4_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality4_O04, (UnityAction) null)
    }, false);
    yield return (object) commonalityCutscene4.DialogueSingle(ScriptLocalization.NivarasLessonCommonality4_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality4_O05A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality4_O05B, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene4).Continue));
    yield return (object) commonalityCutscene4.WaitForContinue();
    if ((bool) (Object) commonalityCutscene4.wesley)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(commonalityCutscene4.wesley);
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality4Quest", new UnityAction(((Cutscene) commonalityCutscene4).Continue));
    yield return (object) commonalityCutscene4.WaitForContinue();
    commonalityCutscene4.Complete();
  }
}
