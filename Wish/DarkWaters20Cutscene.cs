// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters20Cutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DarkWaters20Cutscene : Cutscene
{
  private NPCAI zaria;
  [Header("Guards")]
  [SerializeField]
  private NPCAI guard01;
  [SerializeField]
  private NPCAI guard02;
  [SerializeField]
  private NPCAI guard03;
  [SerializeField]
  private NPCAI guard04;
  [SerializeField]
  private NPCAI guard05;
  [Header("GameObjects")]
  [SerializeField]
  private CinematicCamera cinCamera01;
  [SerializeField]
  private GameObject gateOpen;
  [SerializeField]
  private GameObject gateClose;
  [SerializeField]
  private GameObject shellCannonAmmo;
  [SerializeField]
  private GameObject shellCannonHit;
  [SerializeField]
  private AudioClip sfx_Cannon;
  [SerializeField]
  private AudioClip sfx_Hit;
  [SerializeField]
  private AudioClip sfx_GateOpen;
  [Header("Player Walk Paths")]
  [SerializeField]
  private List<PathDescription> playerPathToGates;
  [Header("Zaria Walk Paths")]
  [SerializeField]
  private List<PathDescription> zariaPathToPlayer;
  [Header("Guard Walk Paths")]
  [SerializeField]
  private List<PathDescription> guard01PathToEscape;
  [SerializeField]
  private List<PathDescription> guard02PathToEscape;
  [SerializeField]
  private List<PathDescription> guard03PathToEscape;
  [SerializeField]
  private List<PathDescription> guard04PathToEscape;
  [SerializeField]
  private List<PathDescription> guard05PathToEscape;

  public override void Initialize()
  {
    base.Initialize();
    if (Player.Instance.QuestList.HasQuest("DarkWaters20Quest"))
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters20Cutscene), false);
      this.gateOpen.SetActive(false);
      this.gateClose.SetActive(true);
    }
    else
    {
      this.gateOpen.SetActive(true);
      this.gateClose.SetActive(false);
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("BrinestoneHideGateGuards"))
    {
      this.guard01.gameObject.SetActive(false);
      this.guard02.gameObject.SetActive(false);
    }
    else
    {
      this.guard01.gameObject.SetActive(true);
      this.guard02.gameObject.SetActive(true);
    }
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
    Player.Instance.QuestList.CompleteQuest("DarkWaters20Quest");
    Player.Instance.QuestList.StartQuest("DarkWaters21Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneHideGateGuards", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneThroneRoomUnlocked", false);
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters20Cutscene waters20Cutscene = this;
    UIHandler.Instance.HideAllUI();
    yield return (object) new WaitForSeconds(0.25f);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = false;
      this.guard01.gameObject.SetActive(true);
      this.guard02.gameObject.SetActive(true);
      this.guard03.gameObject.SetActive(true);
      this.guard04.gameObject.SetActive(true);
      this.guard05.gameObject.SetActive(true);
      this.zaria = SingletonBehaviour<NPCManager>.Instance.InstantiateTemporaryNPC("Zaria", new Vector3(0.0f, 0.0f, 0.0f));
      Player.Instance.transform.position = (Vector3) this.playerPathToGates[0].location;
      Player.Instance.facingDirection = Direction.North;
    }), new UnityAction(((Cutscene) waters20Cutscene).Continue));
    yield return (object) waters20Cutscene.WaitForContinue();
    int response = 0;
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrainSluggedGuard);
    yield return (object) waters20Cutscene.DialogueSingle(ScriptLocalization.DarkWaters20_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters20_O01A, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters20_O01B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D02, false);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D03, true);
        break;
      case 1:
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D04, false);
        DialogueController.Instance.SetDefaultBox((string) null);
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D05, true);
        break;
    }
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    waters20Cutscene.shellCannonAmmo.SetActive(true);
    waters20Cutscene.shellCannonAmmo.gameObject.transform.DOLocalMoveY(16f, 1f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).SetRelative<TweenerCore<Vector3, Vector3, VectorOptions>>().OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => this.Continue()));
    yield return (object) waters20Cutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    waters20Cutscene.shellCannonHit.gameObject.SetActive(true);
    yield return (object) new WaitForSeconds(0.3f);
    waters20Cutscene.shellCannonAmmo.gameObject.SetActive(false);
    yield return (object) new WaitForSeconds(0.5f);
    yield return (object) waters20Cutscene.DialogueSingle("   ", new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters20_O06, (UnityAction) null)
    }, false);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      this.cinCamera01.gameObject.SetActive(true);
      this.gateOpen.SetActive(true);
      this.gateClose.SetActive(false);
    }), new UnityAction(((Cutscene) waters20Cutscene).Continue));
    yield return (object) waters20Cutscene.WaitForContinue();
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Cannon, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_Hit, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(0.2f);
    AudioManager.Instance.PlayOneShot(waters20Cutscene.sfx_GateOpen, Player.Instance.transform.position, 1f);
    yield return (object) new WaitForSeconds(1f);
    DialogueController.Instance.SetDefaultBox((string) null);
    yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D06, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() => this.cinCamera01.gameObject.SetActive(false)), new UnityAction(((Cutscene) waters20Cutscene).Continue));
    yield return (object) waters20Cutscene.WaitForContinue();
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrainSluggedGuard);
    yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D07, true);
    waters20Cutscene.guard01._pathMoveSpeed = 4f;
    waters20Cutscene.guard02._pathMoveSpeed = 4f;
    waters20Cutscene.guard03._pathMoveSpeed = 4f;
    waters20Cutscene.guard04._pathMoveSpeed = 4f;
    waters20Cutscene.guard05._pathMoveSpeed = 4f;
    waters20Cutscene.guard01.SetFullPath(waters20Cutscene.guard01PathToEscape, (UnityAction) (() =>
    {
      this.guard01.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters20Cutscene.guard02.SetFullPath(waters20Cutscene.guard02PathToEscape, (UnityAction) (() =>
    {
      this.guard02.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters20Cutscene.guard03.SetFullPath(waters20Cutscene.guard03PathToEscape, (UnityAction) (() =>
    {
      this.guard03.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters20Cutscene.guard04.SetFullPath(waters20Cutscene.guard04PathToEscape, (UnityAction) (() =>
    {
      this.guard04.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    waters20Cutscene.guard05.SetFullPath(waters20Cutscene.guard05PathToEscape, (UnityAction) (() =>
    {
      this.guard05.FacingDirection = Direction.South;
      this.Continue();
    }), 0.0f, true);
    yield return (object) waters20Cutscene.WaitForContinue();
    yield return (object) waters20Cutscene.WaitForContinue();
    yield return (object) waters20Cutscene.WaitForContinue();
    yield return (object) waters20Cutscene.WaitForContinue();
    yield return (object) waters20Cutscene.WaitForContinue();
    waters20Cutscene.zaria.SetFullPath(waters20Cutscene.zariaPathToPlayer, (UnityAction) (() =>
    {
      this.zaria.FacingDirection = Direction.North;
      this.Continue();
    }), 0.0f, true);
    yield return (object) waters20Cutscene.WaitForContinue();
    Player.Instance.facingDirection = Direction.South;
    DialogueController.Instance.SetDialogueBustVisuals(waters20Cutscene.zaria.Bust, waters20Cutscene.zaria._bustOffset, waters20Cutscene.zaria.NPCName);
    yield return (object) waters20Cutscene.DialogueSingle(ScriptLocalization.DarkWaters20_D08, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters20_O08, (UnityAction) null)
    }, false);
    yield return (object) waters20Cutscene.DialogueSingle(ScriptLocalization.DarkWaters20_D09, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.GotIt, (UnityAction) (() => response = 0)),
      (ScriptLocalization.DarkWaters20_O09B, (UnityAction) (() => response = 1))
    }, false);
    switch (response)
    {
      case 0:
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D10, true);
        break;
      case 1:
        yield return (object) waters20Cutscene.DialogueSingleNoResponse(ScriptLocalization.DarkWaters20_D11, true);
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, (UnityAction) (() =>
    {
      SingletonBehaviour<NPCManager>.Instance.ShowNPCs = true;
      SingletonBehaviour<NPCManager>.Instance.DestroyTemporaryNPC(this.zaria);
    }), new UnityAction(((Cutscene) waters20Cutscene).Continue));
    yield return (object) waters20Cutscene.WaitForContinue();
    waters20Cutscene.Complete();
  }
}
