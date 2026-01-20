// Decompiled with JetBrains decompiler
// Type: Wish.DarkWaters21ACutscene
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

public class DarkWaters21ACutscene : Cutscene
{
  [SerializeField]
  private List<NPCAI> bandits;
  [SerializeField]
  private GameObject bossHealthBarGO;
  [SerializeField]
  private EnemyCanvas bossHealthBar;
  [SerializeField]
  private GameObject shells;
  [SerializeField]
  private NPCAI guard01;
  [SerializeField]
  private NPCAI guard02;
  [SerializeField]
  private GameObject barrier;

  public override void Initialize()
  {
    base.Initialize();
    this.bossHealthBarGO.SetActive(false);
    this.shells.SetActive(false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DarkWaters21BCutscene"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(nameof (DarkWaters21ACutscene), false);
    if (Player.Instance.QuestList.HasQuest("DarkWaters21Quest"))
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (DarkWaters21ACutscene)))
        this.HideGuard();
    }
    else
      this.HideGuard();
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
    foreach (AI bandit in this.bandits)
      bandit.Scene = ScenePortalManager.ActiveSceneName;
  }

  public override void Complete()
  {
    base.Complete();
    UIHandler.Instance.ShowAllUI();
  }

  protected override IEnumerator SceneRoutine()
  {
    DarkWaters21ACutscene waters21Acutscene = this;
    UIHandler.Instance.HideAllUI();
    Cutscene.WithinMultipartCutscene = true;
    Cutscene.InInstancedCustcene = true;
    Player.Instance.facingDirection = Direction.North;
    yield return (object) new WaitForSeconds(0.25f);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.BrinestoneGuard);
    yield return (object) waters21Acutscene.DialogueSingle(ScriptLocalization.DarkWaters21A_D01, new List<(string, UnityAction)>()
    {
      (ScriptLocalization.DarkWaters21A_O01, (UnityAction) null)
    }, false);
    foreach (NPCAI bandit in waters21Acutscene.bandits)
    {
      bandit.CanMove = true;
      bandit.SetChaseTarget(Player.Instance.transform);
      bandit.SetAIState(AIState.Chase);
      waters21Acutscene.bossHealthBarGO.SetActive(true);
      waters21Acutscene.bossHealthBar.FadeInHealthBar();
    }
    waters21Acutscene.barrier.SetActive(true);
    waters21Acutscene.Complete();
  }

  private void HideGuard()
  {
    foreach (Component bandit in this.bandits)
      bandit.gameObject.SetActive(false);
    this.shells.SetActive(true);
  }
}
