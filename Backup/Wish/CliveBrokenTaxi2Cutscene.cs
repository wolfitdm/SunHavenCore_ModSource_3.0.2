// Decompiled with JetBrains decompiler
// Type: Wish.CliveBrokenTaxi2Cutscene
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

public class CliveBrokenTaxi2Cutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("WheelinNDealinQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    CliveBrokenTaxi2Cutscene brokenTaxi2Cutscene = this;
    Player.Instance.Transform.position = (Vector3) brokenTaxi2Cutscene._playerPath[0].location;
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Clive);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi2_O1A, (UnityAction) null),
      (ScriptLocalization.CliveBrokenTaxi2_O1B, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi2_O2, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.WhyNotExcited, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi2_O4, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi2_O5, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi2Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi2_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.OkayBeRightBack, (UnityAction) null),
      (ScriptLocalization.CliveBrokenTaxi2_O6B, (UnityAction) null)
    }, true);
    brokenTaxi2Cutscene.Complete();
  }
}
