// Decompiled with JetBrains decompiler
// Type: Wish.TheFinalSceneController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class TheFinalSceneController : MonoBehaviour
{
  public GameObject BattleCollider;
  [SerializeField]
  private List<EnemySpawner> cutsceneEnemySpawners;
  [SerializeField]
  private Cutscene cutsceneOnEnemiesDefeated;
  [SerializeField]
  private float enemyCheckInterval = 0.25f;
  [SerializeField]
  private GameObject lowlyScrapper;
  private readonly List<EnemyAI> monitoredEnemies = new List<EnemyAI>();
  private bool monitoringEnemies;
  private bool cutsceneEnemiesSpawned;
  private bool defeatCutsceneTriggered;
  private float nextEnemyCheckTime;
  [SerializeField]
  protected MainMusic fightMusic;
  [SerializeField]
  protected MainMusic defaultMusic;
  private FloatRef mainMusicFadeRef = new FloatRef()
  {
    value = 1f
  };

  public void SpawnCutsceneEnemies(bool forceRespawn = false)
  {
    if (!forceRespawn && this.cutsceneEnemiesSpawned)
      return;
    this.ResetEnemyMonitoringState();
    if ((Object) EnemyManager.Instance == (Object) null || this.cutsceneEnemySpawners == null)
      return;
    foreach (EnemySpawner cutsceneEnemySpawner in this.cutsceneEnemySpawners)
    {
      if (!((Object) cutsceneEnemySpawner == (Object) null) && !string.IsNullOrEmpty(cutsceneEnemySpawner.enemy))
      {
        EnemyAI enemyAi = EnemyManager.Instance.SpawnEnemyBasic(cutsceneEnemySpawner.enemy, cutsceneEnemySpawner.transform.position);
        if ((Object) enemyAi != (Object) null)
          this.monitoredEnemies.Add(enemyAi);
      }
    }
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.DisableEnemyMovement()));
    this.cutsceneEnemiesSpawned = this.monitoredEnemies.Count > 0;
    this.monitoringEnemies = this.monitoredEnemies.Count > 0;
    this.nextEnemyCheckTime = Time.time + this.enemyCheckInterval;
  }

  private void Update()
  {
    if (!this.monitoringEnemies || this.defeatCutsceneTriggered || (Object) this.cutsceneOnEnemiesDefeated == (Object) null || (double) Time.time < (double) this.nextEnemyCheckTime)
      return;
    this.nextEnemyCheckTime = Time.time + this.enemyCheckInterval;
    this.RemoveDestroyedEnemies();
    if (this.monitoredEnemies.Count == 0)
    {
      this.monitoringEnemies = false;
    }
    else
    {
      foreach (EnemyAI monitoredEnemy in this.monitoredEnemies)
      {
        if (TheFinalSceneController.IsEnemyStillAlive(monitoredEnemy))
          return;
      }
      this.defeatCutsceneTriggered = true;
      this.monitoringEnemies = false;
      this.cutsceneOnEnemiesDefeated.Begin();
    }
  }

  public void EnableEnemyMovement()
  {
    foreach (EnemyAI monitoredEnemy in this.monitoredEnemies)
    {
      if (!((Object) monitoredEnemy == (Object) null))
      {
        monitoredEnemy.CanMove = true;
        if ((Object) Player.Instance != (Object) null)
        {
          monitoredEnemy.SetChaseTarget(Player.Instance.transform);
          monitoredEnemy.SetAIState(AIState.Chase);
        }
        else
          monitoredEnemy.SetAIState(AIState.Wander);
        TheFinalSceneController.FadeInBarkstagHealthBar(monitoredEnemy);
      }
    }
  }

  public void DisableEnemyMovement()
  {
    foreach (EnemyAI monitoredEnemy in this.monitoredEnemies)
    {
      monitoredEnemy.CanMove = false;
      monitoredEnemy.SetAIState(AIState.Still);
    }
  }

  private static void FadeInBarkstagHealthBar(EnemyAI enemy)
  {
    if (!(enemy is BarkstagBeetle barkstagBeetle))
      return;
    barkstagBeetle.ForceHealthBarFadeIn();
  }

  private void ResetEnemyMonitoringState()
  {
    this.monitoredEnemies.Clear();
    this.monitoringEnemies = false;
    this.defeatCutsceneTriggered = false;
    this.cutsceneEnemiesSpawned = false;
  }

  private void RemoveDestroyedEnemies()
  {
    for (int index = this.monitoredEnemies.Count - 1; index >= 0; --index)
    {
      if ((Object) this.monitoredEnemies[index] == (Object) null)
        this.monitoredEnemies.RemoveAt(index);
    }
  }

  private static bool IsEnemyStillAlive(EnemyAI enemy)
  {
    return !((Object) enemy == (Object) null) && enemy.gameObject.activeInHierarchy && (double) enemy.currentHealth > 0.0;
  }

  public void ToggleLowlyScrapper(bool isActive)
  {
    if ((Object) this.lowlyScrapper == (Object) null)
      return;
    this.lowlyScrapper.SetActive(isActive);
  }

  private void ChangeMusic(MainMusic music)
  {
    MainMusic.mainMusicMultipliers.Add(this.mainMusicFadeRef);
    DOVirtual.Float(1f, 0.0f, 1f, (TweenCallback<float>) (x => this.mainMusicFadeRef.value = x)).OnComplete<Tweener>((TweenCallback) (() =>
    {
      MainMusic.mainMusicMultipliers.Remove(this.mainMusicFadeRef);
      Object.Instantiate<MainMusic>(music);
    }));
  }

  public void ChangeMusicToDefault() => this.ChangeMusic(this.defaultMusic);

  public void ChangeMusicToFight() => this.ChangeMusic(this.fightMusic);
}
