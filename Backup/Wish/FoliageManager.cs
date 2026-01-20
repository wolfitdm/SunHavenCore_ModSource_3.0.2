// Decompiled with JetBrains decompiler
// Type: Wish.FoliageManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FoliageManager : SingletonBehaviour<FoliageManager>
{
  [SerializeField]
  private RandomArray _foliage;
  [SerializeField]
  private RandomArray _nelvariFoliage;
  [SerializeField]
  private RandomArray _withergateFoliage;
  [SerializeField]
  private RandomArray _initialOceanForageables;
  [SerializeField]
  private RandomArray _oceanForageables;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("FoliageManager.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("FoliageManager.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("FoliageManager.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("FoliageManager.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("FoliageManager.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("FoliageManager.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("FoliageManager.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("FoliageManager.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("FoliageManager.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("FoliageManager.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("FoliageManager.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("FoliageManager.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("FoliageManager.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("FoliageManager.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("FoliageManager.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("FoliageManager.Step16");

  public void SpawnInitialFoliage()
  {
    SceneSettings sceneSettings;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SetFoliage") || !SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || sceneSettings.mapType != MapType.Farm)
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      if ((PlatformManager.Instance.currentPlatform != PlatformManager.PlatformsSupported.Switch ? this._foliage.RandomItem().useItem : this._foliage.RandomItemSimplifiedForFarm().useItem) is Placeable placeable)
      {
        Vector3Int position = new Vector3Int(key.x * 6, key.y * 6, 0);
        if ((double) Random.Range(0.3f, 0.8f) < (double) Mathf.Max(Mathf.PerlinNoise((float) ((double) position.x / 96.0 + (double) num / 3.130000114440918), (float) position.y / 64f + num), Random.Range(0.0f, 0.6f)) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, placeable.Decoration.Size))
          SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, placeable._itemData.id, new byte[0], true, true, false, true);
      }
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SetFoliage", true);
  }

  public void SpawnInitialFoliageNelvari()
  {
    SceneSettings sceneSettings;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SetFoliageNelvari") || !SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || sceneSettings.mapType != MapType.Farm)
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      for (int index1 = 0; index1 < 6; ++index1)
      {
        for (int index2 = 0; index2 < 6; ++index2)
        {
          if ((PlatformManager.Instance.currentPlatform != PlatformManager.PlatformsSupported.Switch ? this._nelvariFoliage.RandomItem().useItem : this._nelvariFoliage.RandomItemSimplifiedForFarm().useItem) is Placeable placeable)
          {
            Vector3Int position = new Vector3Int(key.x * 6 + index1, key.y * 6 + index2, 0);
            if ((double) Random.Range(0.55f, 1.3f) < (double) Mathf.Max(Mathf.PerlinNoise((float) ((double) position.x / 96.0 + (double) num / 3.130000114440918), (float) position.y / 64f + num), Random.Range(0.0f, 0.63f)) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, placeable.Decoration.Size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, placeable._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SetFoliageNelvari", true);
  }

  public void SpawnInitialFoliageWithergateRooftop()
  {
    SceneSettings sceneSettings;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SetFoliageWithergateRooftop1") || !SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings) || sceneSettings.mapType != MapType.Farm)
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      for (int index1 = 0; index1 < 6; ++index1)
      {
        for (int index2 = 0; index2 < 6; ++index2)
        {
          if ((PlatformManager.Instance.currentPlatform != PlatformManager.PlatformsSupported.Switch ? this._withergateFoliage.RandomItem().useItem : this._withergateFoliage.RandomItemSimplifiedForFarm().useItem) is Placeable placeable)
          {
            Vector3Int position = new Vector3Int(key.x * 6 + index1, key.y * 6 + index2, 0);
            if ((double) Random.Range(0.55f, 1.3f) < (double) Mathf.Max(Mathf.PerlinNoise((float) ((double) position.x / 96.0 + (double) num / 3.130000114440918), (float) position.y / 64f + num), Random.Range(0.0f, 0.63f)) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, placeable.Decoration.Size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, placeable._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SetFoliageWithergateRooftop1", true);
  }

  public void SpawnInitialFoliageWithergateExploration()
  {
    SceneSettings sceneSettings;
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SetFoliageWithergateExploration") || !SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings))
      return;
    float num = Random.Range(-1000f, 1000f);
    foreach (Vector2Int key in sceneSettings.dataTileMapMain.Keys)
    {
      for (int index1 = 0; index1 < 6; ++index1)
      {
        for (int index2 = 0; index2 < 6; ++index2)
        {
          if (this._withergateFoliage.RandomItem().useItem is Placeable useItem)
          {
            Vector3Int position = new Vector3Int(key.x * 6 + index1, key.y * 6 + index2, 0);
            if ((double) Random.Range(0.55f, 1.3f) < (double) Mathf.Max(Mathf.PerlinNoise((float) ((double) position.x / 96.0 + (double) num / 3.130000114440918), (float) position.y / 64f + num), Random.Range(0.0f, 0.63f)) && SingletonBehaviour<GameManager>.Instance.CanPlaceFoliageSubTile(position, useItem.Decoration.Size))
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(position, useItem._itemData.id, new byte[0], true, true, false, true);
          }
        }
      }
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SetFoliageWithergateExploration", true);
  }

  private void UpdateDataTileOvernightForageables(
    Vector2Int position,
    SerializedDataTile2 dataTile,
    int scene,
    float seed,
    SceneSettings sceneSettings)
  {
    if (!(this._oceanForageables.RandomItem().useItem is Placeable useItem))
      return;
    Vector3Int vector3Int = new Vector3Int(position.x, position.y, 0);
    float num1 = GameManager.Multiplayer ? Mathf.Lerp(1f, 2.35f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f) : 1f;
    float num2 = GameManager.Multiplayer ? Mathf.Lerp(1f, 1.4f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f) : 1f;
    if (sceneSettings.sceneName.Equals("WithergateForest2A"))
      Debug.Log((object) ("Heavy Stone 0 " + dataTile.forageType.ToString()));
    switch (dataTile.forageType)
    {
      case ForageType.Ocean:
        if ((double) Random.value + 0.0074999998323619366 >= (double) num1 * 0.045000001788139343 * (double) Mathf.PerlinNoise((float) ((double) position.x / 32.0 + (double) seed / 3.130000114440918), (float) position.y / 32f + seed))
          break;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), useItem._itemData.id, scene, (byte[]) null, true, true, false, true);
        break;
      case ForageType.TreasureChest:
        if ((double) Random.value >= 0.070000000298023224 * (double) num2)
          break;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), 2105, scene, (byte[]) null, true, true, false, true);
        break;
      case ForageType.OceanTreasureChest:
        if ((double) Random.value >= 0.016000000759959221 * (double) num2)
          break;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), 2105, scene, (byte[]) null, true, true, false, true);
        break;
      case ForageType.HardWood:
        if ((double) Random.value >= 0.40000000596046448 * (double) num2)
          break;
        int id1 = 16212;
        switch (sceneSettings.townType)
        {
          case TownType.Withergate:
            id1 = 16214;
            break;
          case TownType.Nelvari:
            id1 = 16213;
            break;
        }
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), id1, scene, (byte[]) null, true, true, false, true);
        break;
      case ForageType.HeavyStone:
        if (sceneSettings.sceneName.Equals("WithergateForest2A"))
          Debug.Log((object) "Heavy Stone1");
        if ((double) Random.value >= 0.40000000596046448 * (double) num2)
          break;
        int id2 = 10850;
        switch (sceneSettings.townType)
        {
          case TownType.Withergate:
            id2 = 10871;
            break;
          case TownType.Nelvari:
            id2 = 10869;
            break;
        }
        if (sceneSettings.sceneName.Equals("WithergateForest2A"))
          Debug.Log((object) "Heavy Stone2");
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), id2, scene, (byte[]) null, true, true, false, true);
        break;
    }
  }

  private void UpdateDataTileOvernightTrees(
    Vector2Int position,
    SerializedDataTile2 dataTile,
    int scene,
    float seed,
    SceneSettings sceneSettings)
  {
    Vector3Int vector3Int = new Vector3Int(position.x, position.y, 0);
    float treeRespawnRate = sceneSettings.treeRespawnRate;
    if (GameManager.Multiplayer)
      treeRespawnRate *= Mathf.Lerp(1f, 2.35f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f);
    switch (dataTile.treeType)
    {
      case TreeType.NelvariTree:
        if ((double) Random.value >= (double) treeRespawnRate * (double) Mathf.PerlinNoise((float) ((double) vector3Int.x / 16.0 + (double) seed / 3.130000114440918), (float) vector3Int.y / 16f + seed) || SingletonBehaviour<TileManager>.Instance.HasTileOrFarmingTile(new Vector2Int(position.x, position.y), (short) (byte) scene))
          break;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), 16301, scene, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
        {
          fallen = false,
          cobweb = false,
          mushroom = false,
          stage = 3
        }), true, true, false, true);
        break;
      case TreeType.Oak:
        if ((double) Random.value >= (double) treeRespawnRate * (double) Mathf.PerlinNoise((float) ((double) vector3Int.x / 16.0 + (double) seed / 3.130000114440918), (float) vector3Int.y / 16f + seed) || SingletonBehaviour<TileManager>.Instance.HasTileOrFarmingTile(new Vector2Int(position.x, position.y), (short) (byte) scene))
          break;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), 16300, scene, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
        {
          fallen = false,
          cobweb = false,
          mushroom = false,
          stage = 3
        }), true, true, false, true);
        break;
      case TreeType.Withergate:
        if ((double) Random.value >= (double) treeRespawnRate * (double) Mathf.PerlinNoise((float) ((double) vector3Int.x / 16.0 + (double) seed / 3.130000114440918), (float) vector3Int.y / 16f + seed) || SingletonBehaviour<TileManager>.Instance.HasTileOrFarmingTile(new Vector2Int(position.x, position.y), (short) (byte) scene))
          break;
        int id = 10570;
        switch (Random.Range(0, 3))
        {
          case 0:
            id = 10570;
            break;
          case 1:
            id = 10572;
            break;
          case 2:
            id = 10573;
            break;
        }
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), id, scene, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
        {
          fallen = false,
          cobweb = false,
          mushroom = false,
          stage = 3
        }), true, true, false, true);
        break;
    }
  }

  private void InitalizeDataTile(
    Vector2Int position,
    SerializedDataTile2 dataTile,
    int scene,
    float seed,
    SceneSettings sceneSettings)
  {
  }

  private void UpdateDataTileOvernight(
    Vector2Int position,
    SerializedDataTile2 dataTile,
    int scene,
    float seed,
    SceneSettings sceneSettings)
  {
    if (!sceneSettings.hasOceanForageables)
      return;
    this.UpdateDataTileOvernightForageables(position, dataTile, scene, seed, sceneSettings);
  }

  public void SpawnForageablesOvernight()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      if (scene.Value.dataTileMapMain != null && (!scene.Value.sceneName.Equals("NelvariFarm") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("NelvariFarm")))
      {
        float seed = Random.Range(-1000f, 1000f);
        int num = 0;
        foreach (KeyValuePair<Vector2Int, SerializedDataTile2> keyValuePair in scene.Value.dataTileMapMain)
        {
          this.UpdateDataTileOvernight(keyValuePair.Key, keyValuePair.Value, scene.Key, seed, scene.Value);
          ++num;
        }
        if ((double) scene.Value.treeInitialSpawnRate > 0.0)
        {
          foreach (KeyValuePair<Vector2Int, SerializedDataTile2> keyValuePair in scene.Value.dataTileMapMain)
          {
            this.UpdateDataTileOvernightTrees(keyValuePair.Key, keyValuePair.Value, scene.Key, seed, scene.Value);
            ++num;
          }
        }
      }
    }
  }

  public void SpawnInitialForageables2()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      if (scene.Value.hasOceanForageables)
      {
        if (scene.Value.dataTileMapMain == null)
          break;
        float seed = Random.Range(-1000f, 1000f);
        foreach (KeyValuePair<Vector2Int, SerializedDataTile2> keyValuePair in scene.Value.dataTileMapMain)
          this.InitalizeDataTile(keyValuePair.Key, keyValuePair.Value, scene.Key, seed, scene.Value);
      }
    }
  }

  public void SpawnInitialForageables()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      if (scene.Value.hasOceanForageables)
      {
        float num = Random.Range(-1000f, 1000f);
        for (int x = 25; x < 333; ++x)
        {
          for (int y = 8; y < 333; ++y)
          {
            if (this._initialOceanForageables.RandomItem().useItem is Placeable useItem)
            {
              Vector3Int vector3Int = new Vector3Int(x, y, 0);
              if ((double) Random.value + 0.014999999664723873 < 0.22499999403953552 * (double) Mathf.PerlinNoise((float) ((double) x / 32.0 + (double) num / 3.130000114440918), (float) y / 32f + num) && SingletonBehaviour<GameManager>.Instance.CanSpawnForage(new Vector2Int(vector3Int.x, vector3Int.y), ForageType.Ocean, scene.Key))
                SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(vector3Int.x * 6, vector3Int.y * 6, vector3Int.z), useItem._itemData.id, scene.Key, (byte[]) null, true, true, false, true);
            }
          }
        }
      }
    }
  }

  public void InitializeFoliage()
  {
  }

  public void SpawnInitialTrees()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      float num = Random.Range(-1000f, 1000f);
      SceneSettings sceneSettings = scene.Value;
      int key = scene.Key;
      if ((double) sceneSettings.treeInitialSpawnRate > 0.0)
      {
        foreach (Vector2Int allTreeSpot in sceneSettings.allTreeSpots)
        {
          if (((double) sceneSettings.treeInitialSpawnRate >= 1.0 || allTreeSpot.x % 2 != 0 && allTreeSpot.x % 2 != 0) && ((double) sceneSettings.treeInitialSpawnRate >= 1.0 || (double) Random.value < (double) sceneSettings.treeInitialSpawnRate * (double) Mathf.PerlinNoise((float) ((double) allTreeSpot.x / 16.0 + (double) num / 3.130000114440918), (float) allTreeSpot.x / 16f + num)))
          {
            if (SingletonBehaviour<GameManager>.Instance.CanSpawnTree(new Vector2Int(allTreeSpot.x, allTreeSpot.y), TreeType.Oak, key))
            {
              SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(allTreeSpot.x * 6, allTreeSpot.y * 6, 0), 16300, key, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
              {
                fallen = false,
                cobweb = false,
                mushroom = false,
                stage = (double) sceneSettings.treeInitialSpawnRate >= 1.0 ? 7 : Mathf.Clamp(Random.Range(2, 12), 2, 7)
              }), true, true, false, true);
            }
            else
            {
              if (SingletonBehaviour<GameManager>.Instance.CanSpawnTree(new Vector2Int(allTreeSpot.x, allTreeSpot.y), TreeType.NelvariTree, key))
                SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(allTreeSpot.x * 6, allTreeSpot.y * 6, 0), 16301, key, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
                {
                  fallen = false,
                  cobweb = false,
                  mushroom = false,
                  stage = (double) sceneSettings.treeInitialSpawnRate >= 1.0 ? 7 : Mathf.Clamp(Random.Range(2, 12), 2, 7)
                }), true, true, false, true);
              if (SingletonBehaviour<GameManager>.Instance.CanSpawnTree(new Vector2Int(allTreeSpot.x, allTreeSpot.y), TreeType.Withergate, key))
              {
                int id = 10570;
                switch (Random.Range(0, 3))
                {
                  case 0:
                    id = 10570;
                    break;
                  case 1:
                    id = 10572;
                    break;
                  case 2:
                    id = 10573;
                    break;
                }
                SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(allTreeSpot.x * 6, allTreeSpot.y * 6, 0), id, key, ZeroFormatterSerializer.Serialize<TreeSaveData>(new TreeSaveData()
                {
                  fallen = false,
                  cobweb = false,
                  mushroom = false,
                  stage = (double) sceneSettings.treeInitialSpawnRate >= 1.0 ? 7 : Mathf.Clamp(Random.Range(2, 12), 2, 7)
                }), true, true, false, true);
              }
            }
          }
        }
      }
    }
  }
}
