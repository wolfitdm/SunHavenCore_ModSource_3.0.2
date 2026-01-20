// Decompiled with JetBrains decompiler
// Type: Wish.ArenaBossStartCutscene
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ArenaBossStartCutscene : Cutscene
{
  public string bossToSpawn;
  public bool start = true;
  public ArenaNPC raimi;
  public Animator animator;
  private Boss boss;

  private void OnDisable()
  {
    if (!GameManager.Multiplayer || !this.AnyOtherPlayersInThisCutscene(2))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossInProgress2", false);
    Player.Instance.partyState = (sbyte) 0;
    if (!(bool) (Object) this.boss)
      return;
    this.boss.OnDefeat = (UnityAction) null;
  }

  public override void Initialize()
  {
    base.Initialize();
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossInProgress2"))
      return;
    this.boss = Object.FindObjectOfType<Boss>();
    if (!(bool) (Object) this.boss)
      return;
    Player.Instance.partyState = (sbyte) 2;
    this.boss.OnDefeat = new UnityAction(this.OnDefeat);
    this.boss.StartFight();
  }

  public override void Begin()
  {
    if (!GameManager.Multiplayer || !this.AnyOtherPlayersInThisCutscene(2))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossInProgress2", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("BossInProgress2"))
    {
      this.boss = Object.FindObjectOfType<Boss>();
      if (!(bool) (Object) this.boss)
        return;
      Player.Instance.partyState = (sbyte) 2;
      this.boss.OnDefeat = new UnityAction(this.OnDefeat);
      this.boss.StartFight();
    }
    else
    {
      Cutscene.Active = true;
      Player.Instance?.UnMount();
      this.transform.SetParent((Transform) null);
      DialogueController.Instance?.CancelDialogue(false);
      UIHandler.Instance?.HideAllUI(gameManagerUI: this.hideTimeUI);
      this._cutSceneRoutine = this.StartCoroutine(this.SceneRoutine());
      if (!GameManager.Multiplayer || this.AnyOtherPlayersInThisCutscene(2))
        return;
      NetworkLobbyManager.Instance.NetworkWorld.CmdStartPartyEvent(Player.Instance.ID, 2);
    }
  }

  public override void Complete()
  {
    this.ExitCutscene();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    Player.Instance.partyState = (sbyte) -2;
    if (this.start)
      yield return (object) this.StartFightRoutine();
    else
      yield return (object) this.EndFightRoutine();
  }

  private IEnumerator StartFightRoutine()
  {
    ArenaBossStartCutscene bossStartCutscene = this;
    bossStartCutscene.animator.Play("Jump");
    bossStartCutscene.raimi.transform.DOMove(new Vector3(149.4167f, 254.3522f, -0.6187184f), 1f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) bossStartCutscene.DialogueSingleNoResponse(ScriptLocalization.ArenaBossStart_D1, true);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 40f, new UnityAction(((Cutscene) bossStartCutscene).Continue));
    yield return (object) bossStartCutscene.WaitForContinue();
    BossManager.Instance.SpawnBoss(bossStartCutscene.bossToSpawn, new Vector3(149.25f, 274.2f));
    Player.Instance.SetPosition(new Vector3(149.25f, 266.2f));
    bossStartCutscene.raimi.transform.DOKill();
    bossStartCutscene.raimi.transform.position = new Vector3(146.25f, 281.3696f, -1.355288f);
    string opener = "";
    if (bossStartCutscene.bossToSpawn.Contains("SnakeBoss"))
      opener = ScriptLocalization.ArenaBossStart_D2;
    else if (bossStartCutscene.bossToSpawn.Contains("CandyBoss"))
      opener = ScriptLocalization.ArenaBossStart_D3;
    if (bossStartCutscene.bossToSpawn.Contains("TreeBoss"))
      opener = ScriptLocalization.ArenaBossStart_D4;
    yield return (object) bossStartCutscene.DialogueSingleNoResponse(opener, true);
    yield return (object) new WaitForSeconds(1f);
    bossStartCutscene.Complete();
    Player.Instance.partyState = (sbyte) 2;
    yield return (object) Cutscene.WaitForAllPlayersToBeReady(2);
    bossStartCutscene.boss = Object.FindObjectOfType<Boss>();
    bossStartCutscene.boss.OnDefeat = new UnityAction(bossStartCutscene.OnDefeat);
    bossStartCutscene.boss.StartFight();
  }

  private IEnumerator EndFightRoutine()
  {
    ArenaBossStartCutscene bossStartCutscene = this;
    yield return (object) new WaitForSeconds(1.5f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.NPCName_Raimi);
    yield return (object) bossStartCutscene.DialogueSingleNoResponse(ScriptLocalization.ArenaBossStart_D5, true);
    Player.Instance.partyState = (sbyte) 2;
    yield return (object) Cutscene.WaitForAllPlayersToBeReady(2);
    SingletonBehaviour<ScenePortalManager>.Instance.ScreenFadeInOut(Color.black, 60f, new UnityAction(((Cutscene) bossStartCutscene).Continue));
    yield return (object) bossStartCutscene.WaitForContinue();
    bossStartCutscene.raimi.transform.position = new Vector3(149.25f, 272.1754f, 0.0f);
    bossStartCutscene.raimi.SetLeaveDialogue();
    Player.Instance.SetPosition(new Vector3(149.25f, 265.1754f));
    if ((Object) Cutscene.GetFirstPlayerInState(2) == (Object) Player.Instance)
    {
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(889, 1135, 0), 10878, new byte[0], true, animation: false, ignoreDataLayerPlacement: true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("CompleteArenaBoss", true);
    }
    bossStartCutscene.Complete();
  }

  private void OnDefeat()
  {
    Debug.Log((object) "Defeat");
    if ((bool) (Object) this.transform)
      this.transform.SetParent((Transform) null);
    this.start = false;
    Cutscene.Active = true;
    DialogueController.Instance?.CancelDialogue(false);
    UIHandler.Instance?.HideAllUI(gameManagerUI: this.hideTimeUI);
    this._cutSceneRoutine = this.StartCoroutine(this.SceneRoutine());
  }
}
