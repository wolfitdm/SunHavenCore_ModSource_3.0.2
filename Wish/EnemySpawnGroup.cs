// Decompiled with JetBrains decompiler
// Type: Wish.EnemySpawnGroup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EnemySpawnGroup : MonoBehaviour, IInitializeOnSceneLoad
{
  private float spawnTime = 18f;
  public List<EnemySpawner> spawners;
  private Tween spawnTween;
  private bool readyForSpawn = true;

  private void Awake()
  {
    if ((bool) (Object) Player.Instance)
      this.SetupSpawnTime();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.SetupSpawnTime);
  }

  private void OnDestroy()
  {
    Tween spawnTween = this.spawnTween;
    if (spawnTween == null)
      return;
    spawnTween.Kill();
  }

  private void SetupSpawnTime()
  {
    if ((bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && (SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Mine || SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Dungeon))
      this.spawnTime = 99999f;
    else
      this.spawnTime = 18f;
  }

  public bool ReadyToSpawn(bool firstSpawn)
  {
    if (this.spawnTween != null)
      return this.readyForSpawn;
    foreach (EnemySpawner spawner in this.spawners)
    {
      if (this.SpawnerHasEnemy(spawner))
        return false;
    }
    if (firstSpawn)
      return true;
    this.spawnTween = DOVirtual.DelayedCall(this.spawnTime, (TweenCallback) (() => this.readyForSpawn = true), false);
    this.readyForSpawn = false;
    return this.readyForSpawn;
  }

  private bool SpawnerHasEnemy(EnemySpawner spawner)
  {
    if ((Object) spawner.CurrentEnemy != (Object) null)
      return true;
    EnemyAI enemyAi;
    return EnemyManager.Instance.currentEnemyDictionary.TryGetValue((int) spawner.ID, out enemyAi) && (Object) enemyAi != (Object) null;
  }

  public void SpawnGroup()
  {
    this.readyForSpawn = false;
    this.spawnTween = (Tween) null;
    foreach (EnemySpawner spawner in this.spawners)
    {
      if (!this.SpawnerHasEnemy(spawner) && (bool) (Object) spawner)
      {
        string enemyName = spawner.enemy;
        bool flag = false;
        if (Utilities.Chance(0.04f) && EnemyManager.Instance.enemiesDictionary.ContainsKey("Elite" + enemyName))
        {
          enemyName = "Elite" + enemyName;
          flag = true;
        }
        if (Utilities.Chance(spawner.spawnChance))
        {
          if (!flag && spawner.hasSeasonalSprites)
          {
            switch (SingletonBehaviour<DayCycle>.Instance.Season)
            {
              case Season.Spring:
                enemyName += "_Spring";
                break;
              case Season.Summer:
                enemyName += "_Summer";
                break;
              case Season.Fall:
                enemyName += "_Fall";
                break;
              case Season.Winter:
                enemyName += "_Winter";
                break;
            }
          }
          EnemyManager.Instance.SpawnEnemy(enemyName, spawner.transform.position, spawner.ID);
        }
      }
    }
  }

  private void GetEnemies()
  {
    this.spawners = ((IEnumerable<EnemySpawner>) this.GetComponentsInChildren<EnemySpawner>()).ToList<EnemySpawner>();
  }

  public void Initialize() => EnemyManager.Instance.RegisterEnemySpawnGroup(this);

  public void OnEnable()
  {
    if (!(bool) (Object) EnemyManager.Instance)
      return;
    EnemyManager.Instance.RegisterEnemySpawnGroup(this);
  }

  public int Order => 100000;
}
