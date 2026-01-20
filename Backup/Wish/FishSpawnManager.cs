// Decompiled with JetBrains decompiler
// Type: Wish.FishSpawnManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class FishSpawnManager : SingletonBehaviour<FishSpawnManager>, IInitializeOnSceneLoad
{
  private const float fishSpawnChance = 0.03f;
  public static float fishSpawnGlobalMultiplier = 1f;
  public static bool CanSpawnFish = true;
  [SerializeField]
  private List<Fish> _fish;
  private Dictionary<string, Fish> _fishDictionary = new Dictionary<string, Fish>();
  private Dictionary<int, Fish> currentFishDictionary = new Dictionary<int, Fish>();
  private FishSpawner[] _fishSpawners;
  private int spawnLimit = 5;
  private int numFish;
  private Coroutine _spawnRoutine;

  private void Start()
  {
    foreach (Fish fish in this._fish)
      this._fishDictionary[fish.name] = fish;
    AI.onAIInitialized += new UnityAction<ushort, AI>(this.RegisterFish);
  }

  public void RegisterFish(ushort id, AI ai)
  {
    if (!(ai is Fish fish1))
      return;
    Fish fish2;
    if (this.currentFishDictionary.TryGetValue((int) id, out fish2) && (Object) fish2 != (Object) null)
    {
      DestroyUtilities.DestroyDebug((Object) fish1.gameObject);
    }
    else
    {
      this.currentFishDictionary[(int) id] = fish1;
      fish1.SetHomePosition();
    }
  }

  public void Initialize()
  {
    if (this._spawnRoutine != null)
      this.StopCoroutine(this._spawnRoutine);
    this._fishSpawners = Object.FindObjectsOfType<FishSpawner>();
    for (int index = 0; index < this._fishSpawners.Length; ++index)
    {
      FishSpawner fishSpawner = this._fishSpawners[index];
      fishSpawner.ID = (ushort) (index + (int) ScenePortalManager.ActiveSceneIndex * 100);
      Fish fish;
      if (this.currentFishDictionary.TryGetValue((int) fishSpawner.ID, out fish))
        fishSpawner.CurrentFish = fish;
    }
    this._spawnRoutine = this.StartCoroutine(this.SpawnRoutine());
  }

  public int Order => 1;

  public void SpawnFish(string fishName, Vector3 position, ushort spawnerID)
  {
    this.SpawnFishLocal(fishName, position, spawnerID);
  }

  public Fish SpawnFishLocal(string fishName, Vector3 position, ushort spawnerID)
  {
    Fish original;
    if (!PlaySettingsManager.PlaySettings.spawnFish || !this._fishDictionary.TryGetValue(fishName, out original))
      return (Fish) null;
    Fish fish = Object.Instantiate<Fish>(original, position, Quaternion.identity);
    fish.Scene = ScenePortalManager.ActiveSceneName;
    this.currentFishDictionary[(int) spawnerID] = fish;
    fish.SetID(spawnerID);
    Object.DontDestroyOnLoad((Object) fish.gameObject);
    return fish;
  }

  private IEnumerator SpawnRoutine()
  {
    while (true)
    {
      this.ResetCurrentFishDictionary();
      if (this._fishSpawners.Length != 0)
      {
        float fishSpawnMultiplier = 1f;
        if (GameSave.Fishing.GetNode("Fishing9b"))
          fishSpawnMultiplier = (float) (1.0499999523162842 + 0.05000000074505806 * (double) GameSave.Fishing.GetNodeAmount("Fishing9b"));
        if (this.numFish < this.spawnLimit)
        {
          List<int> list = Enumerable.Range(0, this._fishSpawners.Length).ToList<int>();
          list.Shuffle<int>();
          foreach (int index in list)
          {
            if (index >= 0 && index < this._fishSpawners.Length)
            {
              FishSpawner fishSpawner = this._fishSpawners[index];
              if (!((Object) fishSpawner == (Object) null))
              {
                float num1 = 0.03f * fishSpawnMultiplier * FishSpawnManager.fishSpawnGlobalMultiplier;
                if ((bool) (Object) Player.Instance)
                {
                  FishingRod fishingRod = Player.Instance.FishingRod;
                  if ((bool) (Object) fishingRod)
                  {
                    switch (fishingRod.fishingRodType)
                    {
                      case FishingRodType.Nelvari:
                        if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari)
                        {
                          num1 *= 1.15f;
                          break;
                        }
                        break;
                      case FishingRodType.Withergate:
                        if ((Object) SceneSettingsManager.Instance.GetCurrentSceneSettings != (Object) null && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Withergate)
                        {
                          num1 *= 1.15f;
                          break;
                        }
                        break;
                    }
                  }
                }
                float num2 = this.numFish == 0 ? 1.25f : 1f / (float) this.numFish;
                Fish fish1;
                if (FishSpawnManager.CanSpawnFish && (Object) fishSpawner.CurrentFish == (Object) null && (!this.currentFishDictionary.TryGetValue((int) fishSpawner.ID, out fish1) || (Object) fish1 == (Object) null) && (double) Random.value < (double) num1 * (double) num2)
                {
                  FishData fish2 = fishSpawner.GetFish();
                  if ((bool) (Object) fish2)
                  {
                    Vector3 position = fishSpawner.transform.position;
                    this.SpawnFish(fish2.name, position, fishSpawner.ID);
                  }
                }
                if ((bool) (Object) fishSpawner.CurrentFish)
                  ++this.numFish;
              }
              else
                continue;
            }
            yield return (object) new WaitForSeconds(0.25f);
          }
        }
      }
      yield return (object) new WaitForSeconds(0.25f);
    }
  }

  private void ResetCurrentFishDictionary()
  {
    this.numFish = 0;
    foreach (int key in this.currentFishDictionary.Keys.ToList<int>())
    {
      Fish fish;
      if (this.currentFishDictionary.TryGetValue(key, out fish))
      {
        if ((Object) fish == (Object) null)
          this.currentFishDictionary.Remove(key);
        else if (fish.Scene.Equals(ScenePortalManager.ActiveSceneName))
          ++this.numFish;
      }
    }
  }
}
