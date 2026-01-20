// Decompiled with JetBrains decompiler
// Type: Wish.CliveBrokenTaxi1Cutscene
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

public class CliveBrokenTaxi1Cutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.StartQuest("AWheelyBigProblemQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    CliveBrokenTaxi1Cutscene brokenTaxi1Cutscene = this;
    Player.Instance.Transform.position = (Vector3) brokenTaxi1Cutscene._playerPath[0].location;
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Clive);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O1A, (UnityAction) null),
      (ScriptLocalization.CliveBrokenTaxi1_O1B, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O2, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O3, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O4, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O5, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi1_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi1_O6, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi1Cutscene.DialogueSingleNoResponse(ScriptLocalization.CliveBrokenTaxi1_D7, true);
    brokenTaxi1Cutscene.Complete();
  }
}
