// Decompiled with JetBrains decompiler
// Type: BossManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Mirror;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class BossManager : SerializedMonoBehaviour
{
  public static BossManager Instance;
  [SerializeField]
  private List<Boss> bosses;
  public Dictionary<string, Boss> bossDictionary = new Dictionary<string, Boss>();
  [NonSerialized]
  public Dictionary<int, Boss> currentBossDictionary = new Dictionary<int, Boss>();
  private BossSpawner[] bossSpawners;
  private int numBosses;

  private void Awake()
  {
    if (!(bool) (UnityEngine.Object) BossManager.Instance)
      BossManager.Instance = this;
    foreach (Boss boss in this.bosses)
      this.bossDictionary[boss.EnemySpawnerName] = boss;
    if (!(bool) (UnityEngine.Object) NetworkManager.singleton)
      return;
    AI.onAIInitialized += new UnityAction<ushort, AI>(this.RegisterAI);
  }

  public void RegisterAI(ushort id, AI ai)
  {
    if (!(ai is Boss boss1))
      return;
    Boss boss2;
    if (this.currentBossDictionary.TryGetValue((int) id, out boss2) && (UnityEngine.Object) boss2 != (UnityEngine.Object) null)
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) boss1.gameObject);
    }
    else
    {
      this.currentBossDictionary[(int) id] = boss1;
      boss1.SetHomePosition();
    }
  }

  public void SpawnBoss(string enemyName, Vector3 position)
  {
    if (GameManager.Multiplayer)
      NetworkLobbyManager.Instance.NetworkWorld.CmdSpawnBoss(enemyName, position, ScenePortalManager.ActiveSceneIndex);
    else
      this.SpawnBossLocal(enemyName, position);
  }

  public Boss SpawnBossOnServer(string enemyName, Vector3 position, short scene)
  {
    Boss original;
    if (!this.bossDictionary.TryGetValue(enemyName, out original))
      return (Boss) null;
    Boss boss = UnityEngine.Object.Instantiate<Boss>(original, position, Quaternion.identity);
    boss.GetComponent<NetworkBoss>().Networkscene = scene;
    if (SceneSettingsManager.Instance.sceneDictionary.ContainsKey((int) scene))
      boss.Scene = SceneSettingsManager.Instance.sceneDictionary[(int) scene].sceneName;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) boss.gameObject);
    return boss;
  }

  public Boss SpawnBossLocal(string fishName, Vector3 position)
  {
    Boss original;
    if (!this.bossDictionary.TryGetValue(fishName, out original))
      return (Boss) null;
    Boss boss = UnityEngine.Object.Instantiate<Boss>(original, position, Quaternion.identity);
    boss.Scene = ScenePortalManager.ActiveSceneName;
    this.currentBossDictionary[boss.partyEventID] = boss;
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) boss.gameObject);
    return boss;
  }

  public int Order => 1;
}
