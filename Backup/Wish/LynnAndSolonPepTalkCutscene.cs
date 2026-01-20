// Decompiled with JetBrains decompiler
// Type: Wish.LynnAndSolonPepTalkCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LynnAndSolonPepTalkCutscene : Cutscene
{
  [SerializeField]
  private GameObject fineHelmet;
  [SerializeField]
  private GameObject cinCam;
  [SerializeField]
  private GameObject armorMerchant;
  [SerializeField]
  private Animator armorMerchantAnimator;
  [Header("Solon")]
  private NPCAI solon;
  [SerializeField]
  private List<PathDescription> solonPath1;
  [SerializeField]
  private List<PathDescription> solonPath2;
  [SerializeField]
  private List<PathDescription> solonPath3;
  [Header("Lynn")]
  private NPCAI lynn;
  [SerializeField]
  private List<PathDescription> lynnPath;
  private DateTime originalTime;
  private string currentScene;
  private Vector2 currentPosition;
  public static bool hasPlayed;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  public override void Initialize()
  {
    base.Initialize();
    if (DayCycle.Day > 14 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (LynnAndSolonPepTalkCutscene)) && !LynnAndSolonPepTalkCutscene.hasPlayed)
      this.fineHelmet.SetActive(true);
    else
      this.fineHelmet.SetActive(false);
  }

  protected override IEnumerator SceneRoutine()
  {
    LynnAndSolonPepTalkCutscene solonPepTalkCutscene = this;
    UIHandler.Instance.HideAllUI();
    solonPepTalkCutscene.originalTime = SingletonBehaviour<DayCycle>.Instance.Time;
    solonPepTalkCutscene.currentScene = ScenePortalManager.ActiveSceneName;
    solonPepTalkCutscene.currentPosition = (Vector2) Player.Instance.transform.position;
    LynnAndSolonPepTalkCutscene.hasPlayed = true;
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D1, false);
    solonPepTalkCutscene.TeleportToBlacksmith();
    yield return (object) solonPepTalkCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D2, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D3, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D4, false);
    solonPepTalkCutscene.armorMerchantAnimator.Play("idle_south");
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D5, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D6, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    solonPepTalkCutscene.armorMerchantAnimator.Play("idle_north");
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D7, false);
    // ISSUE: reference to a compiler-generated method
    solonPepTalkCutscene.solon.SetFullPath(solonPepTalkCutscene.solonPath1, new UnityAction(solonPepTalkCutscene.\u003CSceneRoutine\u003Eb__16_0), 0.0f, true);
    yield return (object) solonPepTalkCutscene.WaitForContinue();
    solonPepTalkCutscene.armorMerchant.transform.DOMove(new Vector3(61.75f, 54.5f, 0.0f), 0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D8, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D9, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D10, false);
    // ISSUE: reference to a compiler-generated method
    solonPepTalkCutscene.solon.SetFullPath(solonPepTalkCutscene.solonPath2, new UnityAction(solonPepTalkCutscene.\u003CSceneRoutine\u003Eb__16_1), 0.0f, true);
    yield return (object) solonPepTalkCutscene.WaitForContinue();
    solonPepTalkCutscene.armorMerchant.transform.DOMove(new Vector3(61.75f, 53.5f, 0.0f), 0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D11, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D12, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D13, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Shop_ArmorMerhcant);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D14, false);
    solonPepTalkCutscene.armorMerchantAnimator.Play("walk_south");
    solonPepTalkCutscene.armorMerchant.transform.DOMove(new Vector3(61.75f, 46f, 0.0f), 2f);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D15, false);
    // ISSUE: reference to a compiler-generated method
    solonPepTalkCutscene.solon.SetFullPath(solonPepTalkCutscene.solonPath3, new UnityAction(solonPepTalkCutscene.\u003CSceneRoutine\u003Eb__16_2), 0.0f, true);
    yield return (object) solonPepTalkCutscene.WaitForContinue();
    solonPepTalkCutscene.solon.FacingDirection = Direction.East;
    solonPepTalkCutscene.lynn.FacingDirection = Direction.West;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D16, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Sad, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D17, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D18, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.ThreeEllipsis, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D19, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) null;
    yield return (object) null;
    yield return (object) null;
    DialogueController.Instance.Emote(EmoteType.Embarrassed, false);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D20, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D21, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D22, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D23, false);
    DialogueController.Instance.SetDialogueBustVisuals(solonPepTalkCutscene.lynn.Bust, solonPepTalkCutscene.lynn.NPCName);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D24, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Solon);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D25, false);
    yield return (object) new WaitForSeconds(1f);
    // ISSUE: reference to a compiler-generated method
    // ISSUE: reference to a compiler-generated method
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(solonPepTalkCutscene.currentPosition, solonPepTalkCutscene.currentScene, new UnityAction(solonPepTalkCutscene.\u003CSceneRoutine\u003Eb__16_3), onLoad: new UnityAction(solonPepTalkCutscene.\u003CSceneRoutine\u003Eb__16_4));
    yield return (object) solonPepTalkCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.5f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) solonPepTalkCutscene.DialogueSingleNoResponse(ScriptLocalization.LynnAndSolonPepTalk_D26, false);
    Player.Instance.Inventory.AddItem(5000);
    solonPepTalkCutscene.Complete();
  }

  private void InitializeNPCs()
  {
    this.solon = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Solon", (Vector3) this.solonPath1[0].location);
    this.solon.FacingDirection = Direction.South;
    this.lynn = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lynn", (Vector3) this.lynnPath[0].location);
    this.lynn.FacingDirection = Direction.South;
  }

  private void DestroyNPCs()
  {
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.solon);
    SingletonBehaviour<NPCManager>.Instance?.DestroyTemporaryNPC(this.lynn);
  }

  private void TeleportToBlacksmith()
  {
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene((Vector2) new Vector3(63.25f, 54.80078f, 0.0f), "BlackSmith", (UnityAction) (() => this.Continue()), onLoad: (UnityAction) (() =>
    {
      DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
      DateTime dateTime1 = SingletonBehaviour<DayCycle>.Instance.Time;
      dateTime1 = dateTime1.Date;
      DateTime dateTime2 = new DateTime(dateTime1.Ticks + new TimeSpan(15, 0, 0).Ticks, DateTimeKind.Utc);
      instance.Time = dateTime2;
      SingletonBehaviour<PlayerParticles>.Instance.FlashbackParticles(true);
      this.armorMerchant.SetActive(true);
      this.fineHelmet.SetActive(false);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.InitializeNPCs();
      Player.Instance.HideGraphics();
      this.cinCam.SetActive(true);
    }));
  }
}
