// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene3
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

public class PathToNelvariCutscene3 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari8Quest", "Amanda");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene3 nelvariCutscene3 = this;
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) nelvariCutscene3).Continue));
    yield return (object) nelvariCutscene3.WaitForContinue();
    Player.Instance.SetPosition((Vector3) new Vector2(186.875f, 104.2393f));
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Amanda);
    yield return (object) nelvariCutscene3.DialogueSingleNoResponse(ScriptLocalization.PathToNelvari3_D01, true);
    SingletonBehaviour<BookHandler>.Instance.ReadBook($"<align=\"center\">{ScriptLocalization.PathToNelvari3_V01}\n{ScriptLocalization.PathToNelvari3_V02}\n{ScriptLocalization.PathToNelvari3_V03}\n{ScriptLocalization.PathToNelvari3_V04}");
    BookHandler.onCloseBook += new UnityAction(((Cutscene) nelvariCutscene3).Continue);
    yield return (object) nelvariCutscene3.WaitForContinue();
    yield return (object) nelvariCutscene3.DialogueSingle(ScriptLocalization.PathToNelvari3_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari3_O02, (UnityAction) null)
    }, true);
    nelvariCutscene3.Complete();
  }
}
