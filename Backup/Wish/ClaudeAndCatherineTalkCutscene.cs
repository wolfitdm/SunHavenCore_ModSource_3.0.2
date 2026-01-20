// Decompiled with JetBrains decompiler
// Type: Wish.ClaudeAndCatherineTalkCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ClaudeAndCatherineTalkCutscene : Cutscene
{
  [SerializeField]
  private GameObject wateringCan;
  [SerializeField]
  private GameObject thrownWateringCan;
  [SerializeField]
  private GameObject cinCam;
  [Header("Claude")]
  private NPCAI claude;
  [SerializeField]
  private List<PathDescription> claudePath1;
  [SerializeField]
  private List<PathDescription> claudePath2;
  [SerializeField]
  private List<PathDescription> claudePath3;
  [Header("Catherine")]
  private NPCAI catherine;
  [SerializeField]
  private List<PathDescription> catherinePath1;
  [SerializeField]
  private List<PathDescription> catherinePath2;
  private DateTime originalTime;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 7 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (ClaudeAndCatherineTalkCutscene)))
      this.wateringCan.SetActive(true);
    else
      this.wateringCan.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    ClaudeAndCatherineTalkCutscene catherineTalkCutscene = this;
    UIHandler.Instance.HideAllUI();
    catherineTalkCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_0), new UnityAction(((Cutscene) catherineTalkCutscene).Continue));
    yield return (object) catherineTalkCutscene.WaitForContinue();
    // ISSUE: reference to a compiler-generated method
    catherineTalkCutscene.claude.SetFullPath(catherineTalkCutscene.claudePath1, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_1), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    catherineTalkCutscene.catherine.SetFullPath(catherineTalkCutscene.catherinePath1, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_2), 0.0f, true);
    yield return (object) catherineTalkCutscene.WaitForContinue();
    yield return (object) catherineTalkCutscene.WaitForContinue();
    catherineTalkCutscene.claude.FacingDirection = Direction.West;
    catherineTalkCutscene.catherine.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.Hm, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D7, true);
    // ISSUE: reference to a compiler-generated method
    catherineTalkCutscene.claude.SetFullPath(catherineTalkCutscene.claudePath2, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_3), 0.0f, true);
    // ISSUE: reference to a compiler-generated method
    catherineTalkCutscene.catherine.SetFullPath(catherineTalkCutscene.catherinePath2, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_4), 0.0f, true);
    yield return (object) catherineTalkCutscene.WaitForContinue();
    yield return (object) catherineTalkCutscene.WaitForContinue();
    catherineTalkCutscene.catherine.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    catherineTalkCutscene.catherine.FacingDirection = Direction.East;
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D9, false);
    catherineTalkCutscene.catherine.FacingDirection = Direction.West;
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D10, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D11, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D12, false);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D13, false);
    catherineTalkCutscene.thrownWateringCan.SetActive(true);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D14, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D15, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D16, true);
    DialogueController.Instance.ResetDialogue();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D17, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.claude.Bust, catherineTalkCutscene.claude.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D19, true);
    catherineTalkCutscene.claude._pathMoveSpeed = 3f;
    // ISSUE: reference to a compiler-generated method
    catherineTalkCutscene.claude.SetFullPath(catherineTalkCutscene.claudePath3, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_5), 0.0f, true);
    yield return (object) catherineTalkCutscene.WaitForContinue();
    DialogueController.Instance.SetDialogueBustVisuals(catherineTalkCutscene.catherine.Bust, catherineTalkCutscene.catherine.NPCName);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D20, true);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(catherineTalkCutscene.\u003CSceneRoutine\u003Eb__13_6));
    yield return (object) catherineTalkCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) catherineTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ClaudeAndCatherineTalk_D21, true);
    Player.Instance.Inventory.AddItem(3501);
    catherineTalkCutscene.Complete();
  }
}
