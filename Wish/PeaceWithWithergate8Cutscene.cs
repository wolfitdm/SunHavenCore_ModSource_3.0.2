// Decompiled with JetBrains decompiler
// Type: Wish.PeaceWithWithergate8Cutscene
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

public class PeaceWithWithergate8Cutscene : Cutscene
{
  private NPCAI lucia;
  private NPCAI darius;
  private NPCAI demonKing;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> _playerPathToKing;
  [SerializeField]
  private List<PathDescription> _playerPathToTownhall;
  [Header("Lucia Walk Paths")]
  [SerializeField]
  private List<PathDescription> _luciaPathToKing;
  [SerializeField]
  private List<PathDescription> _luciaPathToTownhall;
  private List<PathDescription> _dariusPathToPlayer;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
    Player.Instance.QuestList.CompleteQuest("PeaceWithWithergate8Quest");
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ManaGem"))
      return;
    Player.Instance.QuestList.StartQuest("FriendsToNelvari0Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    PeaceWithWithergate8Cutscene withergate8Cutscene = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergate8Cutscene._playerPathToKing[0].location, "ThroneRoom", onFade: (UnityAction) (() => { }), onLoad: new UnityAction(withergate8Cutscene.\u003CSceneRoutine\u003Eb__9_1), fadeType: SceneFadeType.Fade);
    yield return (object) withergate8Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    UIHandler.Instance.HideAllUI();
    withergate8Cutscene.lucia.SetLayer(2, true);
    yield return (object) new WaitForSeconds(0.5f);
    withergate8Cutscene.lucia.SetFullPath(withergate8Cutscene._luciaPathToKing, (UnityAction) (() => { }), 0.0f, false);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(withergate8Cutscene._playerPathToKing, withergate8Cutscene.lucia._pathMoveSpeed, new UnityAction(withergate8Cutscene.\u003CSceneRoutine\u003Eb__9_3));
    yield return (object) withergate8Cutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D01, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate8_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate8_O02A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate8_O02B, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate8_O02C, (UnityAction) null)
    }, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D03, true);
    withergate8Cutscene._dariusPathToPlayer = new List<PathDescription>()
    {
      new PathDescription()
      {
        location = new Vector2(19f, 21.773f)
      },
      new PathDescription()
      {
        location = new Vector2(19f, 20.773f)
      }
    };
    // ISSUE: reference to a compiler-generated method
    withergate8Cutscene.darius.SetFullPath(withergate8Cutscene._dariusPathToPlayer, new UnityAction(withergate8Cutscene.\u003CSceneRoutine\u003Eb__9_4), 0.0f, true);
    yield return (object) withergate8Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D04, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D05, true);
    withergate8Cutscene.lucia.FacingDirection = Direction.South;
    withergate8Cutscene.lucia.SetLayer(3, true);
    withergate8Cutscene.lucia.animator.SetBool("Unmask", true);
    yield return (object) new WaitForSeconds(3f);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D06, false);
    withergate8Cutscene.lucia.animator.SetBool("Unmask", false);
    withergate8Cutscene.lucia.FacingDirection = Direction.North;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D07, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D09, true);
    withergate8Cutscene.demonKing.GetComponent<AIAnimationTester>().animations[2].Test();
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D12, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse("...", false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D14, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D20, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.darius.Bust, withergate8Cutscene.darius.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingleNoResponse(ScriptLocalization.PeaceWithWithergate8_D24, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) withergate8Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate8_D25, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate8_O25, (UnityAction) null)
    }, true);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(withergate8Cutscene._playerPathToTownhall[0].location, "Townhall", onLoad: new UnityAction(withergate8Cutscene.\u003CSceneRoutine\u003Eb__9_5));
    yield return (object) withergate8Cutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(withergate8Cutscene.lucia.Bust, withergate8Cutscene.lucia.NPCName);
    yield return (object) withergate8Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate8_D26, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate8_O26A, (UnityAction) null)
    }, false);
    yield return (object) withergate8Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate8_D27, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate8_O27A, (UnityAction) null),
      (ScriptLocalization.PeaceWithWithergate8_O27B, (UnityAction) null)
    }, false);
    yield return (object) withergate8Cutscene.DialogueSingle(ScriptLocalization.PeaceWithWithergate8_D28, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.PeaceWithWithergate8_O28, (UnityAction) null)
    }, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(withergate8Cutscene.\u003CSceneRoutine\u003Eb__9_6), new UnityAction(((Cutscene) withergate8Cutscene).Continue));
    yield return (object) withergate8Cutscene.WaitForContinue();
    withergate8Cutscene.Complete();
  }
}
