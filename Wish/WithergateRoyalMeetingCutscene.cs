// Decompiled with JetBrains decompiler
// Type: Wish.WithergateRoyalMeetingCutscene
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

public class WithergateRoyalMeetingCutscene : Cutscene
{
  [SerializeField]
  private GameObject scroll;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private NPCAI minos;
  private NPCAI xyla;
  private NPCAI darius;
  private NPCAI cordelia;
  private NPCAI rastus;
  [SerializeField]
  private List<PathDescription> rastusPath1;
  [SerializeField]
  private NPCAI kruck;
  [SerializeField]
  private GameObject kruckLight;
  [SerializeField]
  private GameObject rastusGO;
  [SerializeField]
  private Animator trapDoorAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (WithergateRoyalMeetingCutscene)) && Player.Instance.QuestList.HasQuestOrCompletedQuest("TheKingsFavor2Quest"))
      this.scroll.SetActive(true);
    else
      this.scroll.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    WithergateRoyalMeetingCutscene royalMeetingCutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D1, false);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, new UnityAction(royalMeetingCutscene.\u003CSceneRoutine\u003Eb__14_0), new UnityAction(((Cutscene) royalMeetingCutscene).Continue));
    yield return (object) royalMeetingCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D2, false);
    DialogueController.Instance.SetDialogueBustVisuals(royalMeetingCutscene.xyla.Bust, royalMeetingCutscene.xyla.NPCName);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D3, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D4, false);
    DialogueController.Instance.SetDialogueBustVisuals(royalMeetingCutscene.xyla.Bust, royalMeetingCutscene.xyla.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D5, false);
    DialogueController.Instance.SetDialogueBustVisuals(royalMeetingCutscene.darius.Bust, royalMeetingCutscene.darius.NPCName);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D6, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D7, false);
    AIAnimationTester minosAI = royalMeetingCutscene.minos.GetComponent<AIAnimationTester>();
    minosAI.animations[2].Test();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Cordelia);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D8, false);
    DialogueController.Instance.SetDialogueBustVisuals(royalMeetingCutscene.xyla.Bust, royalMeetingCutscene.xyla.NPCName);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D9, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D10, false);
    royalMeetingCutscene.rastus._pathMoveSpeed = 5f;
    // ISSUE: reference to a compiler-generated method
    royalMeetingCutscene.rastus.SetFullPath(royalMeetingCutscene.rastusPath1, new UnityAction(royalMeetingCutscene.\u003CSceneRoutine\u003Eb__14_1), 0.0f, true);
    yield return (object) royalMeetingCutscene.WaitForContinue();
    royalMeetingCutscene.xyla.FacingDirection = Direction.West;
    royalMeetingCutscene.darius.FacingDirection = Direction.East;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingMinos);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D13, false);
    royalMeetingCutscene.kruckLight.SetActive(true);
    royalMeetingCutscene.kruck.SetLayer(1, true);
    royalMeetingCutscene.kruck.animator.Play("OpenTrapDoor");
    royalMeetingCutscene.rastusGO.SetActive(true);
    royalMeetingCutscene.rastus.gameObject.SetActive(false);
    yield return (object) new WaitForSeconds(2.5f);
    royalMeetingCutscene.trapDoorAnim.Play("TrapDoorOpen");
    yield return (object) new WaitForSeconds(0.2f);
    royalMeetingCutscene.rastusGO.transform.DOMove(new Vector3(21.41667f, 18.79899f, 0.0f), 1f);
    minosAI.animations[2].Test(true);
    royalMeetingCutscene.cordelia.SetAnimationStatePermanent(8, Direction.South);
    royalMeetingCutscene.darius.SetAnimationStatePermanent(8, Direction.South);
    royalMeetingCutscene.xyla.SetAnimationStatePermanent(8, Direction.South);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rastus);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D14, false);
    yield return (object) new WaitForSeconds(1.5f);
    royalMeetingCutscene.kruck.animator.Play("IdleSouth_PreOpen");
    royalMeetingCutscene.trapDoorAnim.Play("TrapDoorClosed");
    royalMeetingCutscene.kruckLight.SetActive(false);
    yield return (object) new WaitForSeconds(0.5f);
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(royalMeetingCutscene.\u003CSceneRoutine\u003Eb__14_2));
    yield return (object) royalMeetingCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) royalMeetingCutscene.DialogueSingleNoResponse(ScriptLocalization.WithergateRoyalMeeting_D15, true);
    royalMeetingCutscene.Complete();
  }

  private void SpawnNPCs()
  {
    this.xyla = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Xyla", new Vector3(24f, 19.5f, 0.0f));
    this.xyla.FacingDirection = Direction.North;
    this.darius = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Darius", new Vector3(19f, 19.5f, 0.0f));
    this.darius.FacingDirection = Direction.North;
    this.cordelia = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Cordelia", new Vector3(18.75f, 22.68634f, 0.0f));
    this.cordelia.FacingDirection = Direction.South;
    this.rastus = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Rastus", new Vector3(0.0f, 0.0f, 0.0f));
    this.rastus.FacingDirection = Direction.South;
  }
}
