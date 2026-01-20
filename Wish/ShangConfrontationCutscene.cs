// Decompiled with JetBrains decompiler
// Type: Wish.ShangConfrontationCutscene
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

public class ShangConfrontationCutscene : Cutscene
{
  private NPCAI shang;
  private NPCAI duizhang;
  private NPCAI lei;
  private NPCAI shirong;
  private NPCAI wen;
  private NPCAI rupert;
  [SerializeField]
  private CinematicCamera cinCam1;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToStart;
  [SerializeField]
  private List<PathDescription> playerPathFromShang;
  [Header("Shang Walk Paths")]
  [SerializeField]
  private List<PathDescription> shangPathToStart;
  [Header("Crew Walk Paths")]
  [SerializeField]
  private List<PathDescription> duizhangPathToStart;
  [SerializeField]
  private List<PathDescription> leiPathToStart;
  [SerializeField]
  private List<PathDescription> shirongPathToStart;
  [SerializeField]
  private List<PathDescription> wenPathToStart;
  [SerializeField]
  private List<PathDescription> rupertPathToStart;
  [Header("Other")]
  [SerializeField]
  private GameObject[] shangSwordGO;
  [SerializeField]
  private Animator[] shangSwordAnimators;
  private Animator shangSwordAnim;

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("ShangsLeavingQuest");
  }

  private void SeasonalShangSwordOut()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.shangSwordGO[0].SetActive(true);
        this.shangSwordAnim = this.shangSwordAnimators[0];
        break;
      case Season.Summer:
        this.shangSwordGO[1].SetActive(true);
        this.shangSwordAnim = this.shangSwordAnimators[1];
        break;
      case Season.Fall:
        this.shangSwordGO[2].SetActive(true);
        this.shangSwordAnim = this.shangSwordAnimators[2];
        break;
      case Season.Winter:
        this.shangSwordGO[3].SetActive(true);
        this.shangSwordAnim = this.shangSwordAnimators[3];
        break;
    }
    this.shang.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
  }

  private void SeasonalShangSwordOff()
  {
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    this.shang.FacingDirection = Direction.South;
    this.shang.transform.position = (Vector3) this.shangPathToStart[0].location;
    switch (season)
    {
      case Season.Spring:
        DOVirtual.DelayedCall(0.1f, (TweenCallback) (() => this.shangSwordGO[0].SetActive(false)));
        break;
      case Season.Summer:
        DOVirtual.DelayedCall(0.1f, (TweenCallback) (() => this.shangSwordGO[1].SetActive(false)));
        break;
      case Season.Fall:
        DOVirtual.DelayedCall(0.1f, (TweenCallback) (() => this.shangSwordGO[2].SetActive(false)));
        break;
      case Season.Winter:
        DOVirtual.DelayedCall(0.1f, (TweenCallback) (() => this.shangSwordGO[3].SetActive(false)));
        break;
    }
  }

  protected override IEnumerator SceneRoutine()
  {
    ShangConfrontationCutscene confrontationCutscene = this;
    UIHandler.Instance.HideAllUI();
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      this.shang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shang", (Vector3) this.shangPathToStart[0].location);
      this.shang.FacingDirection = Direction.South;
      this.duizhang = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Duizhang", (Vector3) this.duizhangPathToStart[0].location);
      this.duizhang.FacingDirection = Direction.North;
      this.lei = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Lei", (Vector3) this.leiPathToStart[0].location);
      this.lei.FacingDirection = Direction.West;
      this.shirong = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Shirong", (Vector3) this.shirongPathToStart[0].location);
      this.shirong.FacingDirection = Direction.West;
      this.wen = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Wen", (Vector3) this.wenPathToStart[0].location);
      this.wen.FacingDirection = Direction.West;
      this.rupert = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Rupert (Fisherman)", (Vector3) this.rupertPathToStart[0].location);
      this.rupert.FacingDirection = Direction.South;
      Player.Instance.transform.position = (Vector3) this.playerPathToStart[0].location;
      Player.Instance.facingDirection = Direction.South;
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.cinCam1.gameObject.SetActive(true);
    }), new UnityAction(((Cutscene) confrontationCutscene).Continue));
    yield return (object) confrontationCutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    int response = 0;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.shang.Bust, confrontationCutscene.shang._bustOffset, confrontationCutscene.shang.NPCName);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O01A, (UnityAction) null),
      (ScriptLocalization.ShangConfrontation_O01B, (UnityAction) null)
    }, false);
    confrontationCutscene.shang.FacingDirection = Direction.North;
    confrontationCutscene.duizhang.FacingDirection = Direction.North;
    confrontationCutscene.lei.FacingDirection = Direction.North;
    confrontationCutscene.shirong.FacingDirection = Direction.North;
    confrontationCutscene.wen.FacingDirection = Direction.North;
    Player.Instance.SetFullPath(confrontationCutscene.playerPathToStart, 5f, (UnityAction) (() =>
    {
      Player.Instance.facingDirection = Direction.West;
      this.Continue();
    }));
    yield return (object) confrontationCutscene.WaitForContinue();
    confrontationCutscene.shang.FacingDirection = Direction.East;
    confrontationCutscene.duizhang.FacingDirection = Direction.East;
    confrontationCutscene.lei.FacingDirection = Direction.West;
    confrontationCutscene.shirong.FacingDirection = Direction.West;
    confrontationCutscene.wen.FacingDirection = Direction.West;
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D02, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O02, (UnityAction) null)
    }, false);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D03, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O03A, (UnityAction) null),
      (ScriptLocalization.ShangConfrontation_O03B, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    confrontationCutscene.shang.FacingDirection = Direction.South;
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D04, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O04A, (UnityAction) null),
      (ScriptLocalization.ShangConfrontation_O04B, (UnityAction) null)
    }, false);
    confrontationCutscene.shang.FacingDirection = Direction.East;
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D05, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O05A, (UnityAction) null),
      (ScriptLocalization.ShangConfrontation_O05B, (UnityAction) null)
    }, false);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D06, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O06A, (UnityAction) null),
      (ScriptLocalization.ShangConfrontation_O06B, (UnityAction) null)
    }, false);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D07, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O07, (UnityAction) null)
    }, false);
    confrontationCutscene.shang.FacingDirection = Direction.South;
    confrontationCutscene.SeasonalShangSwordOut();
    confrontationCutscene.shangSwordAnim.Play("Shang_Sword_Prepare");
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D08, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Duizhang);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O09, (UnityAction) null)
    }, false);
    confrontationCutscene.shangSwordAnim.Play("Shang_Sword_Draw");
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.shang.Bust, confrontationCutscene.shang._bustOffset, confrontationCutscene.shang.NPCName);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D10, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O10A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.ShangConfrontation_O10B, (UnityAction) (() => response = 1))
    }, false);
    if (response == 1)
    {
      Player.Instance.SetFullPath(confrontationCutscene.playerPathFromShang, 2f, (UnityAction) (() =>
      {
        Player.Instance.facingDirection = Direction.West;
        this.Continue();
      }));
      yield return (object) confrontationCutscene.WaitForContinue();
    }
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.shang.Bust, confrontationCutscene.shang._bustOffset, confrontationCutscene.shang.NPCName, hideName: true, isRefreshBust: false);
    yield return (object) confrontationCutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O11, (UnityAction) null)
    }, false);
    DialogueController.Instance.Emote(EmoteType.Mad, false);
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.shang.Bust, confrontationCutscene.shang._bustOffset, confrontationCutscene.shang.NPCName, isRefreshBust: false);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D12, false);
    confrontationCutscene.shangSwordAnim.Play("Shang_Sword_Break");
    yield return (object) new WaitForSeconds(2f);
    Player.Instance.EmoteSurprised();
    confrontationCutscene.duizhang.EmoteSurprised();
    confrontationCutscene.lei.EmoteSurprised();
    confrontationCutscene.wen.EmoteSurprised();
    confrontationCutscene.shirong.EmoteSurprised();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Duizhang);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D13, false);
    confrontationCutscene.SeasonalShangSwordOff();
    DialogueController.Instance.SetDialogueBustVisuals(confrontationCutscene.shang.Bust, confrontationCutscene.shang._bustOffset, confrontationCutscene.shang.NPCName);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D14, false);
    confrontationCutscene.shang.FacingDirection = Direction.South;
    confrontationCutscene.duizhang.FacingDirection = Direction.North;
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D15, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Duizhang);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D16, false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Lei);
    yield return (object) confrontationCutscene.DialogueSingle(ScriptLocalization.ShangConfrontation_D17, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.ShangConfrontation_O17, (UnityAction) null)
    }, false);
    confrontationCutscene.cinCam1.CameraRoutine(new UnityAction(((Cutscene) confrontationCutscene).Continue));
    yield return (object) confrontationCutscene.WaitForContinue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Rupert);
    yield return (object) confrontationCutscene.DialogueSingleNoResponse(ScriptLocalization.ShangConfrontation_D18, true);
    yield return (object) new WaitForSeconds(0.5f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 80f, (UnityAction) (() =>
    {
      Player.Instance.transform.position = new Vector3(105.56f, 62.23f, 0.0f);
      Player.Instance.facingDirection = Direction.North;
      this.cinCam1.transform.position = Player.Instance.Camera.transform.position;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.shang);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.duizhang);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.lei);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.shirong);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.wen);
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.rupert);
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      this.cinCam1.gameObject.SetActive(false);
      this.Continue();
    }), (UnityAction) (() => { }));
    yield return (object) confrontationCutscene.WaitForContinue();
    confrontationCutscene.Complete();
  }
}
