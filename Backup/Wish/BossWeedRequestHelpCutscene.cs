// Decompiled with JetBrains decompiler
// Type: Wish.BossWeedRequestHelpCutscene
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

public class BossWeedRequestHelpCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> _playerPath;
  [SerializeField]
  private List<PathDescription> _liamPath;
  [SerializeField]
  private PathDescription _girlsSpawn;
  [SerializeField]
  private List<PathDescription> _emmaPath;
  [SerializeField]
  private List<PathDescription> _elizabethPath;
  private NPCAI liamAi;
  private NPCAI emmaAi;
  private NPCAI elizabethAi;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Liam");
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Emma");
    SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC("Elizabeth");
  }

  protected override IEnumerator SceneRoutine()
  {
    BossWeedRequestHelpCutscene requestHelpCutscene = this;
    requestHelpCutscene.liamAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Liam");
    requestHelpCutscene.liamAi.transform.position = (Vector3) requestHelpCutscene._liamPath[0].location;
    requestHelpCutscene.liamAi.FacingDirection = Direction.South;
    requestHelpCutscene.emmaAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Emma");
    requestHelpCutscene.emmaAi.transform.position = (Vector3) requestHelpCutscene._girlsSpawn.location;
    requestHelpCutscene.emmaAi.FacingDirection = Direction.South;
    requestHelpCutscene.emmaAi._pathMoveSpeed = 5f;
    requestHelpCutscene.elizabethAi = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Elizabeth");
    requestHelpCutscene.elizabethAi.transform.position = (Vector3) requestHelpCutscene._girlsSpawn.location;
    requestHelpCutscene.elizabethAi.FacingDirection = Direction.South;
    requestHelpCutscene.elizabethAi._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(requestHelpCutscene._playerPath, 6.5f, new UnityAction(requestHelpCutscene.\u003CSceneRoutine\u003Eb__9_0));
    yield return (object) requestHelpCutscene.WaitForContinue();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.RNPCName_Liam);
    DialogueController.Instance.SetDialogueBustVisuals(requestHelpCutscene.liamAi.Bust, requestHelpCutscene.liamAi.NPCName);
    yield return (object) requestHelpCutscene.DialogueSingle(ScriptLocalization.BossWeedRequestHelp_D1, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedRequestHelp_O1, (UnityAction) (() => { }))
    }, false);
    yield return (object) requestHelpCutscene.DialogueSingle(ScriptLocalization.BossWeedRequestHelp_D2, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedRequestHelp_O2, (UnityAction) (() => { }))
    }, false);
    yield return (object) requestHelpCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedRequestHelp_D3, true);
    requestHelpCutscene.emmaAi.transform.position = (Vector3) requestHelpCutscene._emmaPath[0].location;
    // ISSUE: reference to a compiler-generated method
    requestHelpCutscene.emmaAi.SetFullPath(requestHelpCutscene._emmaPath, new UnityAction(requestHelpCutscene.\u003CSceneRoutine\u003Eb__9_1), 0.0f, true);
    yield return (object) new WaitForSeconds(0.75f);
    requestHelpCutscene.elizabethAi.transform.position = (Vector3) requestHelpCutscene._elizabethPath[0].location;
    // ISSUE: reference to a compiler-generated method
    requestHelpCutscene.elizabethAi.SetFullPath(requestHelpCutscene._elizabethPath, new UnityAction(requestHelpCutscene.\u003CSceneRoutine\u003Eb__9_2), 0.0f, true);
    yield return (object) requestHelpCutscene.WaitForContinue();
    requestHelpCutscene.liamAi.FacingDirection = Direction.East;
    Player.Instance.facingDirection = Direction.East;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Emma);
    yield return (object) requestHelpCutscene.DialogueSingleNoResponse(ScriptLocalization.BossWeedRequestHelp_D4, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Elizabeth);
    yield return (object) requestHelpCutscene.DialogueSingle(ScriptLocalization.BossWeedRequestHelp_D5, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.BossWeedRequestHelp_O5, (UnityAction) (() => { }))
    }, false);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilRequestHelp", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilHasHelp", true);
    Player.Instance.QuestList.CompleteQuest("ANeighborsAid2Quest");
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(102.9583f, 99.054f, 0.0f), "WeedBoss", onFade: new UnityAction(requestHelpCutscene.\u003CSceneRoutine\u003Eb__9_3));
  }
}
