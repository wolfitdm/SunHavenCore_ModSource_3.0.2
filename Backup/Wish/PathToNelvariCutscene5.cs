// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene5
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

public class PathToNelvariCutscene5 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari14Quest", "Edwin");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene5 nelvariCutscene5 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene5).Continue));
    yield return (object) nelvariCutscene5.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(274.5833f, 331.2f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Edwin);
    yield return (object) nelvariCutscene5.DialogueSingle(ScriptLocalization.PathToNelvari5_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari5_O01, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene5.DialogueSingle(ScriptLocalization.PathToNelvari5_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari5_O02, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene5.DialogueSingle(ScriptLocalization.PathToNelvari5_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari5_O03, (UnityAction) null)
    }, true);
    nelvariCutscene5.Complete();
  }
}
