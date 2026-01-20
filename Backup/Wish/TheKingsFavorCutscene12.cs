// Decompiled with JetBrains decompiler
// Type: Wish.TheKingsFavorCutscene12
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

public class TheKingsFavorCutscene12 : Cutscene
{
  private NPCAI darius;
  [SerializeField]
  private List<PathDescription> playerPathToStudy;
  [SerializeField]
  private List<PathDescription> playerPathToCouch;
  [SerializeField]
  private List<PathDescription> dariusPathToCouch;
  [SerializeField]
  private List<PathDescription> dariusPathToAway;
  [SerializeField]
  private List<PathDescription> dariusPathToPlayer;
  [SerializeField]
  private List<PathDescription> dariusPathToDoorway;
  [SerializeField]
  private List<PathDescription> dariusPathToExit;
  [SerializeField]
  private GameObject surprised;

  private void OnDisable()
  {
    if (!(bool) (Object) this.darius)
      return;
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!Player.Instance.QuestList.HasQuest("TheKingsFavor12Quest"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (TheKingsFavorCutscene12), false);
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    if ((bool) (Object) this.darius)
      SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.darius);
    Player.Instance.QuestList.CompleteQuest("TheKingsFavor12Quest");
    Player.Instance.QuestList.StartQuest("ConfrontingDynus4Quest");
  }

  protected override IEnumerator SceneRoutine()
  {
    TheKingsFavorCutscene12 kingsFavorCutscene12 = this;
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_0));
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene12.playerPathToStudy, 2.1f, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_1));
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    yield return (object) new WaitForSeconds(0.7f);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene12.darius.Bust, kingsFavorCutscene12.darius.NPCName);
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor12_D01, true);
    // ISSUE: reference to a compiler-generated method
    Player.Instance.SetFullPath(kingsFavorCutscene12.playerPathToCouch, 2.1f, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_2));
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    yield return (object) kingsFavorCutscene12.DialogueSingle(ScriptLocalization.TheKingsFavor12_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor12_O02, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene12.DialogueSingle(ScriptLocalization.TheKingsFavor12_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor12_O03, (UnityAction) null)
    }, false);
    kingsFavorCutscene12.surprised.SetActive(true);
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor12_D04, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor12_D05, false);
    kingsFavorCutscene12.surprised.SetActive(false);
    DialogueController.Instance.SetDialogueBustVisuals(kingsFavorCutscene12.darius.Bust, kingsFavorCutscene12.darius.NPCName);
    yield return (object) kingsFavorCutscene12.DialogueSingle(ScriptLocalization.TheKingsFavor12_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor12_O06, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor12_D07, true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene12.darius.SetFullPath(kingsFavorCutscene12.dariusPathToAway, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_3), 0.0f, true);
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse("...", true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene12.darius.SetFullPath(kingsFavorCutscene12.dariusPathToPlayer, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_4), 0.0f, true);
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    kingsFavorCutscene12.darius.FacingDirection = Direction.East;
    yield return (object) kingsFavorCutscene12.DialogueSingle(ScriptLocalization.TheKingsFavor12_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor12_O08, (UnityAction) null)
    }, false);
    yield return (object) kingsFavorCutscene12.DialogueSingleWithResponse(ScriptLocalization.TheKingsFavor12_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.TheKingsFavor12_O09A, (UnityAction) null),
      (ScriptLocalization.TheKingsFavor12_O09B, (UnityAction) null)
    }, new List<string>()
    {
      ScriptLocalization.TheKingsFavor12_D10,
      ScriptLocalization.TheKingsFavor12_D11
    }, true);
    // ISSUE: reference to a compiler-generated method
    kingsFavorCutscene12.darius.SetFullPath(kingsFavorCutscene12.dariusPathToDoorway, new UnityAction(kingsFavorCutscene12.\u003CSceneRoutine\u003Eb__12_5), 0.0f, true);
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    yield return (object) kingsFavorCutscene12.DialogueSingleNoResponse(ScriptLocalization.TheKingsFavor12_D12, true);
    kingsFavorCutscene12.darius.SetFullPath(kingsFavorCutscene12.dariusPathToExit, (UnityAction) (() => { }), 0.0f, true);
    yield return (object) new WaitForSeconds(1f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) kingsFavorCutscene12).Continue));
    yield return (object) kingsFavorCutscene12.WaitForContinue();
    kingsFavorCutscene12.Complete();
  }
}
