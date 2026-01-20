// Decompiled with JetBrains decompiler
// Type: Wish.SlimeBossCutscene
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

public class SlimeBossCutscene : Cutscene
{
  [SerializeField]
  private List<PathDescription> playerPath;
  public Boss slimeKing;
  public GameObject adventurer;
  [SerializeField]
  private Cutscene defeatCutscene;

  private void Awake()
  {
    foreach (Boss boss in Object.FindObjectsOfType<Boss>())
      this.OnSpawnBoss(boss);
    Boss.OnSpawnBoss += new UnityAction<Boss>(this.OnSpawnBoss);
  }

  private void OnDisable()
  {
    if (!GameManager.Multiplayer || !this.AnyOtherPlayersInThisCutscene(1))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossInProgress1", false);
    Player.Instance.partyState = (sbyte) 0;
    if (!(bool) (Object) this.slimeKing)
      return;
    this.slimeKing.OnDefeat = (UnityAction) null;
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SlimeBossDefeated"))
    {
      if ((bool) (Object) this.slimeKing)
        return;
      BossManager.Instance.SpawnBoss("Slime Boss", new Vector3(124.5417f, 102.8251f));
    }
    else
      this.adventurer.SetActive(false);
  }

  private void OnDestroy()
  {
    Boss.OnSpawnBoss -= new UnityAction<Boss>(this.OnSpawnBoss);
    if (GameManager.Multiplayer && this.AnyOtherPlayersInThisCutscene(1))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossInProgress1", false);
  }

  private void OnSpawnBoss(Boss arg0)
  {
    if ((bool) (Object) this.slimeKing || !arg0.EnemySpawnerName.Equals("Slime Boss"))
      return;
    this.slimeKing = arg0;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SlimeBossDefeated"))
    {
      this.slimeKing.gameObject.SetActive(false);
      this.adventurer.SetActive(false);
      this.slimeKing.OnDefeat = (UnityAction) null;
    }
    else
      this.slimeKing.OnDefeat = new UnityAction(this.OnDefeat);
  }

  private void OnDefeat()
  {
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() =>
    {
      this.adventurer.GetComponentInChildren<Animator>().Play(Animator.StringToHash("Base Layer.GetUp"), 0);
      this.adventurer.transform.DOMoveZ(0.0f, 0.6f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InQuad);
      this.defeatCutscene.Begin();
      Player.Instance.partyState = (sbyte) 0;
    }));
  }

  public override void Begin()
  {
    if (Cutscene.Active)
      return;
    this.slimeKing.gameObject.SetActive(true);
    this.adventurer.SetActive(true);
    this.slimeKing.OnDefeat = new UnityAction(this.OnDefeat);
    if (!GameManager.Multiplayer || !this.AnyOtherPlayersInThisCutscene(1))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossInProgress1", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossInProgress1"))
    {
      if (!(bool) (Object) this.slimeKing)
        return;
      Player.Instance.partyState = (sbyte) 1;
      this.slimeKing.StartFight();
    }
    else
    {
      Cutscene.Active = true;
      Player.Instance?.UnMount();
      this.transform.SetParent((Transform) null);
      DialogueController.Instance?.CancelDialogue(false);
      UIHandler.Instance?.HideAllUI(gameManagerUI: this.hideTimeUI);
      this._cutSceneRoutine = this.StartCoroutine(this.SceneRoutine());
      if (!GameManager.Multiplayer || this.AnyOtherPlayersInThisCutscene(1))
        return;
      NetworkLobbyManager.Instance.NetworkWorld.CmdStartPartyEvent(Player.Instance.ID, 1);
    }
  }

  public override void Complete()
  {
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SlimeBossMet", true);
  }

  protected override IEnumerator SceneRoutine()
  {
    SlimeBossCutscene slimeBossCutscene = this;
    Player.Instance.partyState = (sbyte) -1;
    Player.Instance.SetFullPath(slimeBossCutscene.playerPath, 2.75f, new UnityAction(((Cutscene) slimeBossCutscene).Continue));
    yield return (object) null;
    Object.FindObjectOfType<CameraZone>()?.SetZoomLevel(Player.Instance);
    yield return (object) slimeBossCutscene.WaitForContinue();
    slimeBossCutscene.slimeKing.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_KingSlimius);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SlimeBossMet"))
    {
      yield return (object) slimeBossCutscene.DialogueSingleNoResponse(ScriptLocalization.BossSlime_D1, false);
    }
    else
    {
      yield return (object) slimeBossCutscene.DialogueSingleNoResponse(ScriptLocalization.BossSlime_D2, false);
      slimeBossCutscene.slimeKing.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
      yield return (object) slimeBossCutscene.DialogueSingle(ScriptLocalization.BossSlime_D3, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSlime_O3A, (UnityAction) null),
        (ScriptLocalization.BossSlime_O3B, (UnityAction) null)
      }, false);
      yield return (object) slimeBossCutscene.DialogueSingle(ScriptLocalization.BossSlime_D4, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSlime_O4, (UnityAction) null)
      }, false);
      yield return (object) slimeBossCutscene.DialogueSingle(ScriptLocalization.BossSlime_D5, new List<(string, UnityAction)>()
      {
        (ScriptLocalization.BossSlime_O5, (UnityAction) null)
      }, false);
      slimeBossCutscene.slimeKing.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
      yield return (object) slimeBossCutscene.DialogueSingleNoResponse(ScriptLocalization.BossSlime_D1, true);
    }
    Player.Instance.partyState = (sbyte) 1;
    yield return (object) Cutscene.WaitForAllPlayersToBeReady(1);
    slimeBossCutscene.slimeKing.StartFight();
    slimeBossCutscene.Complete();
  }
}
