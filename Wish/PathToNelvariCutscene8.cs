// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene8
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

public class PathToNelvariCutscene8 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene8 nelvariCutscene8 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene8).Continue));
    yield return (object) nelvariCutscene8.WaitForContinue();
    Player.Instance.SetPosition(new Vector3(274.5833f, 331.2f, 0.0f));
    Player.Instance.facingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Edwin);
    yield return (object) nelvariCutscene8.DialogueSingle(ScriptLocalization.PathToNelvari8_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari8_O01A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari8_O01B, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene8.DialogueSingle(ScriptLocalization.PathToNelvari8_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari8_O02A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari8_O02B, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene8.DialogueSingle(ScriptLocalization.PathToNelvari8_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari8_O03, (UnityAction) null)
    }, true);
    Player.Instance.QuestList.CompleteQuest("PathToNelvari19Quest", "Edwin", new UnityAction(((Cutscene) nelvariCutscene8).Continue));
    yield return (object) nelvariCutscene8.WaitForContinue();
    nelvariCutscene8.Complete();
  }
}
