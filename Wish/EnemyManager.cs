// Decompiled with JetBrains decompiler
// Type: Wish.EnemyManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EnemyManager : 
  SingletonBehaviour<EnemyManager>,
  IInitializeOnSceneLoad,
  IDisableOnSceneUnload
{
  public static EnemyManager Instance;
  [SerializeField]
  private List<EnemyAI> enemies;
  public Dictionary<string, EnemyAI> enemiesDictionary = new Dictionary<string, EnemyAI>();
  public Dictionary<EnemyAI, Sprite> enemyIconDictionary = new Dictionary<EnemyAI, Sprite>();
  [NonSerialized]
  public Dictionary<int, EnemyAI> currentEnemyDictionary = new Dictionary<int, EnemyAI>();
  public static Action<EnemyAI> OnSpawnEnemy;
  private List<EnemySpawnGroup> _enemySpawners = new List<EnemySpawnGroup>();
  private int spawnLimit;
  private int numEnemies;
  private Coroutine _spawnRoutine;

  public List<EnemySpawnGroup> CurrentEnemySpawnGroups => this._enemySpawners;

  private new void Awake()
  {
    if (!(bool) (UnityEngine.Object) EnemyManager.Instance)
      EnemyManager.Instance = this;
    foreach (EnemyAI enemy in this.enemies)
      this.enemiesDictionary[enemy.EnemySpawnerName] = enemy;
    if (!(bool) (UnityEngine.Object) NetworkManager.singleton)
      return;
    AI.onAIInitialized += new UnityAction<ushort, AI>(this.RegisterAI);
    Debug.Log((object) (this.gameObject.name + "enemy mmanager"));
  }

  public void RegisterAI(ushort id, AI ai)
  {
    if (id == (ushort) 9999 || !(ai is EnemyAI enemyAi1))
      return;
    EnemyAI enemyAi2;
    if (this.currentEnemyDictionary.TryGetValue((int) id, out enemyAi2) && (UnityEngine.Object) enemyAi2 != (UnityEngine.Object) null)
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) enemyAi1.gameObject);
    }
    else
    {
      this.currentEnemyDictionary[(int) id] = enemyAi1;
      enemyAi1.SetHomePosition();
    }
  }

  private void Update()
  {
    Input.GetKeyDown(KeyCode.F1);
    Input.GetKeyDown(KeyCode.F2);
    Input.GetKeyDown(KeyCode.F3);
  }

  public Sprite GetEnemyIcon(EnemyAI enemyAI)
  {
    Sprite enemyIcon;
    this.enemyIconDictionary.TryGetValue(enemyAI, out enemyIcon);
    return enemyIcon;
  }

  public void SpawnEnemy(string enemyName, Vector3 position, ushort spawnerID)
  {
    if (GameManager.Multiplayer)
      NetworkLobbyManager.Instance.NetworkWorld.CmdSpawnEnemy(enemyName, position, spawnerID, ScenePortalManager.ActiveSceneIndex);
    else
      this.SpawnEnemyLocal(enemyName, position, spawnerID);
  }

  public EnemyAI SpawnEnemyLocal(string fishName, Vector3 position, ushort spawnerID)
  {
    EnemyAI original;
    if (!PlaySettingsManager.PlaySettings.spawnFish || !this.enemiesDictionary.TryGetValue(fishName, out original))
      return (EnemyAI) null;
    EnemyAI enemyAi = UnityEngine.Object.Instantiate<EnemyAI>(original, position, Quaternion.identity);
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.monsterSpawnParticles, position + new Vector3(0.0f, 0.0f, -0.3f));
    enemyAi.Scene = ScenePortalManager.ActiveSceneName;
    enemyAi.SetID(spawnerID);
    this.currentEnemyDictionary[(int) spawnerID] = enemyAi;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) enemyAi.gameObject);
    return enemyAi;
  }

  public EnemyAI SpawnEnemyBasic(string fishName, Vector3 position)
  {
    EnemyAI original;
    if (!this.enemiesDictionary.TryGetValue(fishName, out original))
      return (EnemyAI) null;
    EnemyAI enemyAi = UnityEngine.Object.Instantiate<EnemyAI>(original, position, Quaternion.identity);
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.monsterSpawnParticles, position + new Vector3(0.0f, 0.0f, -0.3f));
    enemyAi.Scene = ScenePortalManager.ActiveSceneName;
    return enemyAi;
  }

  public EnemyAI SpawnEnemyOnServer(
    string enemyName,
    Vector3 position,
    ushort spawnerID,
    short scene)
  {
    EnemyAI original;
    if (!this.enemiesDictionary.TryGetValue(enemyName, out original))
      return (EnemyAI) null;
    EnemyAI enemyAi = UnityEngine.Object.Instantiate<EnemyAI>(original, position, Quaternion.identity);
    ParticleManager.Instance.InstantiateParticle(SingletonBehaviour<Prefabs>.Instance.monsterSpawnParticles, position + new Vector3(0.0f, 0.0f, -0.3f));
    NetworkEnemy component = enemyAi.GetComponent<NetworkEnemy>();
    component.Networkid = spawnerID;
    component.Networkscene = scene;
    if (SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) scene))
      enemyAi.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) scene].sceneName;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) enemyAi.gameObject);
    return enemyAi;
  }

  public void RegisterEnemySpawnGroup(EnemySpawnGroup enemySpawnGroup)
  {
    if (this._enemySpawners.Contains(enemySpawnGroup))
      return;
    this._enemySpawners.Add(enemySpawnGroup);
  }

  public void Initialize()
  {
    this._enemySpawners.Clear();
    this.ResetCurrentEnemyDictionary();
    this.DelayOneFrame((Action) (() =>
    {
      for (int index1 = 0; index1 < this._enemySpawners.Count; ++index1)
      {
        EnemySpawnGroup enemySpawner = this._enemySpawners[index1];
        for (int index2 = 0; index2 < enemySpawner.spawners.Count; ++index2)
        {
          EnemySpawner spawner = enemySpawner.spawners[index2];
          spawner.ID = (ushort) (index2 + index1 * 10 + (int) ScenePortalManager.ActiveSceneIndex * 100);
          EnemyAI enemyAi;
          if (this.currentEnemyDictionary.TryGetValue((int) spawner.ID, out enemyAi))
            spawner.CurrentEnemy = enemyAi;
        }
      }
      foreach (EnemySpawnGroup enemySpawner in this._enemySpawners)
      {
        if (enemySpawner.ReadyToSpawn(true))
        {
          Debug.Log((object) "Ready to spawn");
          enemySpawner.SpawnGroup();
        }
      }
      this._spawnRoutine = this.StartCoroutine(this.SpawnRoutine());
    }));
  }

  public void Disable()
  {
    if (this._spawnRoutine == null)
      return;
    this.StopCoroutine(this._spawnRoutine);
  }

  public int Order => 1;

  private IEnumerator SpawnRoutine()
  {
    if (this._enemySpawners.Count > 0)
    {
      while (true)
      {
        this.ResetCurrentEnemyDictionary();
        foreach (EnemySpawnGroup enemySpawner in this._enemySpawners)
        {
          if (enemySpawner.ReadyToSpawn(false))
            enemySpawner.SpawnGroup();
        }
        yield return (object) new WaitForSeconds(1f);
      }
    }
  }

  private void ResetCurrentEnemyDictionary()
  {
    this.numEnemies = 0;
    foreach (int key in this.currentEnemyDictionary.Keys.ToList<int>())
    {
      EnemyAI enemyAi;
      if (this.currentEnemyDictionary.TryGetValue(key, out enemyAi))
      {
        if ((UnityEngine.Object) enemyAi == (UnityEngine.Object) null)
          this.currentEnemyDictionary.Remove(key);
        else if (enemyAi.Scene.Equals(ScenePortalManager.ActiveSceneName))
          ++this.numEnemies;
      }
    }
  }
}
