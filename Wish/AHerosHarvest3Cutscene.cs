// Decompiled with JetBrains decompiler
// Type: Wish.AHerosHarvest3Cutscene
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

public class AHerosHarvest3Cutscene : Cutscene
{
  private NPCAI pod;
  [SerializeField]
  private List<PathDescription> _playerPathToStart;
  [SerializeField]
  private List<PathDescription> _podPathToPlayer;
  [SerializeField]
  private List<PathDescription> _podPathToExit;
  [SerializeField]
  private GameObject mailSack;

  public override void Initialize() => base.Initialize();

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("AHerosHarvest3Quest");
    Player.Instance.QuestList.StartQuest("AHerosHarvest4Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    AHerosHarvest3Cutscene harvest3Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest3Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest3_D1, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest3Cutscene.\u003CSceneRoutine\u003Eb__7_0), new UnityAction(((Cutscene) harvest3Cutscene).Continue));
    yield return (object) harvest3Cutscene.WaitForContinue();
    yield return (object) harvest3Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest3_D2, true);
    Player.Instance.Inventory.AddItem(21125);
    yield return (object) new WaitForSeconds(1.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest3Cutscene.\u003CSceneRoutine\u003Eb__7_1), new UnityAction(((Cutscene) harvest3Cutscene).Continue));
    yield return (object) harvest3Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) harvest3Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest3_D3, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest3_O3, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    harvest3Cutscene.pod.SetFullPath(harvest3Cutscene._podPathToPlayer, new UnityAction(harvest3Cutscene.\u003CSceneRoutine\u003Eb__7_2), 0.0f, true);
    yield return (object) harvest3Cutscene.WaitForContinue();
    yield return (object) harvest3Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest3_D4, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest3_O4, (UnityAction) null)
    }, false);
    yield return (object) harvest3Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest3_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest3_O5A, (UnityAction) null),
      (ScriptLocalization.AHerosHarvest3_O5B, (UnityAction) null)
    }, false);
    yield return (object) harvest3Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest3_D6, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest3_O6, (UnityAction) null)
    }, false);
    yield return (object) harvest3Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest3_D7, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) harvest3Cutscene.DialogueSingleNoResponse(ScriptLocalization.AHerosHarvest3_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Pod);
    yield return (object) harvest3Cutscene.DialogueSingle(ScriptLocalization.AHerosHarvest3_D9, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.AHerosHarvest3_D10, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    harvest3Cutscene.pod.SetFullPath(harvest3Cutscene._podPathToExit, new UnityAction(harvest3Cutscene.\u003CSceneRoutine\u003Eb__7_3), 0.0f, true);
    yield return (object) harvest3Cutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(harvest3Cutscene.\u003CSceneRoutine\u003Eb__7_4), new UnityAction(((Cutscene) harvest3Cutscene).Continue));
    yield return (object) harvest3Cutscene.WaitForContinue();
    harvest3Cutscene.Complete();
  }
}
