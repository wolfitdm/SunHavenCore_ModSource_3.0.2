// Decompiled with JetBrains decompiler
// Type: Wish.CliveBrokenTaxi3Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class CliveBrokenTaxi3Cutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private GameObject fixedCart;
  [SerializeField]
  private GameObject brokeCart;
  [SerializeField]
  private Animator fixedAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("WheelRepairQuest");
  }

  protected override IEnumerator SceneRoutine()
  {
    CliveBrokenTaxi3Cutscene brokenTaxi3Cutscene = this;
    Player.Instance.Transform.position = (Vector3) brokenTaxi3Cutscene._playerPath[0].location;
    Player.Instance.facingDirection = Direction.North;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Clive);
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O01A, (UnityAction) null),
      (ScriptLocalization.CliveBrokenTaxi3_O01B, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O02, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi3Cutscene.DialogueSingleNoResponse(ScriptLocalization.CliveBrokenTaxi3_D03, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 100f, (UnityAction) (() =>
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WildernessTaxi", true);
      this.fixedCart.SetActive(true);
      this.brokeCart.SetActive(false);
      this.fixedAnim.Play("SHTaxi_IdleSouth");
    }), new UnityAction(((Cutscene) brokenTaxi3Cutscene).Continue));
    yield return (object) brokenTaxi3Cutscene.WaitForContinue();
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O04, (UnityAction) null)
    }, false);
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O05, (UnityAction) null)
    }, false);
    int response1 = 0;
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O06A, (UnityAction) (() => response1 = 0)),
      (ScriptLocalization.CliveBrokenTaxi3_O06B, (UnityAction) (() => response1 = 1))
    }, false);
    if (response1 == 0)
      yield return (object) brokenTaxi3Cutscene.DialogueSingleNoResponse(ScriptLocalization.UhHuh, false);
    else
      yield return (object) brokenTaxi3Cutscene.DialogueSingleNoResponse(ScriptLocalization.CliveBrokenTaxi3_D08, false);
    int response2 = 0;
    yield return (object) brokenTaxi3Cutscene.DialogueSingle(ScriptLocalization.CliveBrokenTaxi3_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.CliveBrokenTaxi3_O09A, (UnityAction) (() => response2 = 0)),
      (ScriptLocalization.Quest_NotRightNow, (UnityAction) (() => response2 = 1))
    }, false);
    if (response2 == 0)
    {
      yield return (object) brokenTaxi3Cutscene.DialogueSingleNoResponse(ScriptLocalization.CliveBrokenTaxi3_D10, true);
      DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(266.6114f, 219.1894f), "Town10")));
    }
    else
    {
      yield return (object) brokenTaxi3Cutscene.DialogueSingleNoResponse(ScriptLocalization.CliveBrokenTaxi3_D11, false);
      brokenTaxi3Cutscene.fixedAnim.Play("SHTaxi_IdleWest");
    }
    brokenTaxi3Cutscene.Complete();
  }
}
