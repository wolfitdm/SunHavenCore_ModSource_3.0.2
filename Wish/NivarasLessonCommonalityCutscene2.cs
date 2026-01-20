// Decompiled with JetBrains decompiler
// Type: Wish.NivarasLessonCommonalityCutscene2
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

public class NivarasLessonCommonalityCutscene2 : Cutscene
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
    Player.Instance.QuestList.CompleteQuest("NivarasLessonCommonality2Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    NivarasLessonCommonalityCutscene2 commonalityCutscene2 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene2).Continue));
    yield return (object) commonalityCutscene2.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(50.08334f, 60.28085f, 0.0f));
    Player.Instance.facingDirection = Direction.North;
    commonalityCutscene2.wesley = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wesley", new Vector3(50.08334f, 62.16647f, 0.0f));
    commonalityCutscene2.wesley.FacingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(commonalityCutscene2.wesley);
    yield return (object) commonalityCutscene2.DialogueSingle(ScriptLocalization.NivarasLessonCommonality2_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.NivarasLessonCommonality2_O01A, (UnityAction) null),
      (ScriptLocalization.NivarasLessonCommonality2_O01B, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox();
    yield return (object) commonalityCutscene2.DialogueSingle(ScriptLocalization.NivarasLessonCommonality2_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.Hmm, (UnityAction) null)
    }, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) commonalityCutscene2).Continue));
    yield return (object) commonalityCutscene2.WaitForContinue();
    commonalityCutscene2.Complete();
  }
}
