// Decompiled with JetBrains decompiler
// Type: Wish.PathToNelvariCutscene4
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

public class PathToNelvariCutscene4 : Cutscene
{
  public override void Complete()
  {
    base.Complete();
    Player.Instance.QuestList.CompleteQuest("PathToNelvari10Quest", "Mari");
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    PathToNelvariCutscene4 nelvariCutscene4 = this;
    Player instance = Player.Instance;
    List<PathDescription> path = new List<PathDescription>();
    path.Add(new PathDescription()
    {
      location = new Vector2(276.375f, 335.2f)
    });
    path.Add(new PathDescription()
    {
      location = new Vector2(276.375f, 337.2f)
    });
    UnityAction onComplete = new UnityAction(((Cutscene) nelvariCutscene4).Continue);
    instance.SetFullPath(path, 2.5f, onComplete);
    yield return (object) nelvariCutscene4.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Mari);
    yield return (object) nelvariCutscene4.DialogueSingle(ScriptLocalization.PathToNelvari4_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari4_O01A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari4_O01B, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene4.DialogueSingle(ScriptLocalization.PathToNelvari4_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari4_O02A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari4_O02B, (UnityAction) null)
    }, false);
    yield return (object) nelvariCutscene4.DialogueSingle(ScriptLocalization.PathToNelvari4_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PathToNelvari4_O03A, (UnityAction) null),
      (ScriptLocalization.PathToNelvari4_O03B, (UnityAction) null)
    }, true);
    nelvariCutscene4.Complete();
  }
}
