// Decompiled with JetBrains decompiler
// Type: Wish.TileManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Tilemaps;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class TileManager : SingletonBehaviour<TileManager>, IInitializeOnSceneLoad
{
  public List<TileBase> farmableTiles;
  public List<TileBase> summerFarmableTiles;
  public List<TileBase> fallFarmableTiles;
  public List<TileBase> winterFarmableTiles;
  public List<TileBase> withergatefarmableTiles;
  public List<TileBase> nelvarifarmableTiles;
  public List<TileBase> hoedTiles;
  public List<TileBase> wateredTiles;
  public List<List<TileBase>> tiles;
  public Dictionary<Vector2Int, FarmingTileInfo> farmingData = new Dictionary<Vector2Int, FarmingTileInfo>();
  public Dictionary<Vector2Int, TileInfo> tileData = new Dictionary<Vector2Int, TileInfo>();
  public static UnityAction<Vector2Int, short, byte> onFarm;
  public static UnityAction<Vector2Int, short, byte> onPlaceTile;
  public static FarmType farmType;
  private Tilemap hoeTileMap;
  private Tilemap waterTileMap;
  private Tilemap farmingTileMap;
  private Tilemap tilesTileMap;
  private static FarmingTileInfo[] farmingChecks = new FarmingTileInfo[3]
  {
    FarmingTileInfo.Farmable,
    FarmingTileInfo.Hoed,
    FarmingTileInfo.Watered
  };

  public void Initialize()
  {
    this.hoeTileMap = GameObject.Find("BottomLayer: 0 -Hoe")?.GetComponent<Tilemap>();
    this.waterTileMap = GameObject.Find("BottomLayer: 0 -Water")?.GetComponent<Tilemap>();
    this.farmingTileMap = GameObject.Find("BottomLayer: 0 -Farm")?.GetComponent<Tilemap>();
    this.tilesTileMap = GameObject.Find("BottomLayer: 0 -Tiles")?.GetComponent<Tilemap>();
    switch (ScenePortalManager.ActiveSceneName)
    {
      case "WithergateRooftopFarm":
        TileManager.farmType = FarmType.Withergate;
        break;
      case "NelvariFarm":
        TileManager.farmType = FarmType.Nelvari;
        break;
      default:
        TileManager.farmType = FarmType.Normal;
        break;
    }
  }

  public int Order { get; }

  public bool IsHoed(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    return SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(position) && this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Hoed;
  }

  public bool IsHoedOrWatered(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    if (!this.farmingData.TryGetValue(position, out farmingTileInfo))
      return false;
    return farmingTileInfo == FarmingTileInfo.Hoed || farmingTileInfo == FarmingTileInfo.Watered;
  }

  public bool IsFarmOrHoedOrWatered(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    if (!this.farmingData.TryGetValue(position, out farmingTileInfo))
      return false;
    return farmingTileInfo == FarmingTileInfo.Farmable || farmingTileInfo == FarmingTileInfo.Watered || farmingTileInfo == FarmingTileInfo.Hoed;
  }

  public bool IsFarmOrHoed(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    if (!this.farmingData.TryGetValue(position, out farmingTileInfo))
      return false;
    return farmingTileInfo == FarmingTileInfo.Farmable || farmingTileInfo == FarmingTileInfo.Hoed;
  }

  public bool IsFarmingInfo(Vector2Int position, FarmingTileInfo[] farmingInfoToCheck)
  {
    FarmingTileInfo info;
    return this.farmingData.TryGetValue(position, out info) && ((IEnumerable<FarmingTileInfo>) farmingInfoToCheck).Any<FarmingTileInfo>((Func<FarmingTileInfo, bool>) (farmingTileInfo => info == farmingTileInfo));
  }

  public bool IsWaterable(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    return this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Hoed;
  }

  public bool IsWaterable(Vector2Int position, short scene)
  {
    byte num;
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.farmingInfo[scene].TryGetValue(new KeyTuple<ushort, ushort>((ushort) position.x, (ushort) position.y), out num) && num == (byte) 2)
      return true;
    FarmingTileInfo farmingTileInfo;
    return this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Hoed;
  }

  public bool Water(Vector2Int position, short scene)
  {
    int num = this.IsWatered(position) ? 1 : 0;
    bool flag = true;
    Crop crop;
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex && SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Crop>(new Vector3Int(position.x * 6, position.y * 6, 0), out crop))
    {
      if (crop.IsOnFire)
      {
        crop.PutOutFire();
        flag = false;
      }
      else
        crop.Water();
    }
    if (flag)
    {
      this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Watered);
      UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
      if (onFarm != null)
        onFarm(position, scene, (byte) 3);
    }
    return num == 0;
  }

  public bool Water(Vector2Int position, short scene, out int cropID)
  {
    int num = this.IsWatered(position) ? 1 : 0;
    cropID = 0;
    bool flag = true;
    Crop crop;
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex && SingletonBehaviour<GameManager>.Instance.TryGetObjectSubTile<Crop>(new Vector3Int(position.x * 6, position.y * 6, 0), out crop))
    {
      if (crop.IsOnFire)
      {
        crop.PutOutFire();
      }
      else
      {
        this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Watered);
        UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
        if (onFarm != null)
          onFarm(position, scene, (byte) 3);
        crop.Water();
      }
      cropID = crop.id;
      flag = false;
    }
    if (flag)
    {
      this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Watered);
      UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
      if (onFarm != null)
        onFarm(position, scene, (byte) 3);
    }
    return num == 0;
  }

  public bool IsWatered(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    return this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Watered;
  }

  public void UpdateWaterVisual(Vector2Int position, bool updateNeighbors)
  {
    if (!(bool) (UnityEngine.Object) this.waterTileMap)
      return;
    FarmingTileInfo farmingTileInfo;
    if (this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Watered)
    {
      int index = (this.IsWatered(position + new Vector2Int(1, 0)) ? 1 : 0) + (this.IsWatered(position + new Vector2Int(-1, 0)) ? 2 : 0) + (this.IsWatered(position + new Vector2Int(0, 1)) ? 4 : 0) + (this.IsWatered(position + new Vector2Int(0, -1)) ? 8 : 0);
      this.waterTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), this.wateredTiles[index]);
    }
    else
      this.waterTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), (TileBase) null);
    this.waterTileMap.SetTileFlags(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), TileFlags.None);
    float num = SingletonBehaviour<GameManager>.Instance.Depth(new Vector2((float) position.x + 0.5f, (float) position.y * 1.41421354f), true);
    this.waterTileMap.SetTransformMatrix(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), Matrix4x4.TRS(new Vector3(0.0f, (float) (((double) num - 0.00800000037997961) / 1.4142135381698608), num - 0.008f), Quaternion.identity, Vector3.one));
    if (!updateNeighbors)
      return;
    this.UpdateWaterVisual(position + new Vector2Int(1, 0), false);
    this.UpdateWaterVisual(position + new Vector2Int(-1, 0), false);
    this.UpdateWaterVisual(position + new Vector2Int(0, 1), false);
    this.UpdateWaterVisual(position + new Vector2Int(0, -1), false);
  }

  public void DestroyFarmingTile(Vector2Int position, short scene)
  {
    this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Blank);
    Crop crop;
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex && SingletonBehaviour<GameManager>.Instance.TryGetObject<Crop>(new Vector3Int(position.x, position.y, 0), out crop))
    {
      crop.DropSeeds();
      crop.DestroyCrop();
    }
    SingletonBehaviour<GameSave>.Instance.SaveFarmingInfo(position, (short) (byte) ScenePortalManager.ActiveSceneIndex, FarmingTileInfo.Blank);
    UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
    if (onFarm == null)
      return;
    onFarm(position, scene, (byte) 0);
  }

  public void DecayFarmingTile(Vector2Int position, short scene)
  {
    this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Blank);
    SingletonBehaviour<GameSave>.Instance.SaveFarmingInfo(position, (short) (byte) ScenePortalManager.ActiveSceneIndex, FarmingTileInfo.Blank);
    UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
    if (onFarm == null)
      return;
    onFarm(position, scene, (byte) 0);
  }

  public bool IsFarmable(Vector2Int position)
  {
    if (!SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(position))
      return false;
    FarmingTileInfo farmingTileInfo;
    return !this.farmingData.TryGetValue(position, out farmingTileInfo) || farmingTileInfo == FarmingTileInfo.Blank;
  }

  public void Farm(Vector2Int position)
  {
    this.farmingData[position] = FarmingTileInfo.Farmable;
    this.UpdateHoeVisual(position, true);
    this.UpdateWaterVisual(position, true);
    this.UpdateFarmVisual(position, true);
    SingletonBehaviour<GameSave>.Instance.SaveFarmingInfo(position, (short) (byte) ScenePortalManager.ActiveSceneIndex, FarmingTileInfo.Farmable);
    UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
    if (onFarm == null)
      return;
    onFarm(position, ScenePortalManager.ActiveSceneIndex, (byte) 1);
  }

  public void UpdateFarmVisual(Vector2Int position, bool updateNeighbors)
  {
    if (!(bool) (UnityEngine.Object) this.farmingTileMap)
      return;
    FarmingTileInfo farmingTileInfo;
    if (this.farmingData.TryGetValue(position, out farmingTileInfo) && (farmingTileInfo == FarmingTileInfo.Hoed || farmingTileInfo == FarmingTileInfo.Watered || farmingTileInfo == FarmingTileInfo.Farmable))
    {
      int neighbors = (this.IsFarmOrHoedOrWatered(position + new Vector2Int(1, 0)) ? 1 : 0) + (this.IsFarmOrHoedOrWatered(position + new Vector2Int(-1, 0)) ? 2 : 0) + (this.IsFarmOrHoedOrWatered(position + new Vector2Int(0, 1)) ? 4 : 0) + (this.IsFarmOrHoedOrWatered(position + new Vector2Int(0, -1)) ? 8 : 0);
      this.farmingTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), this.GetFarmableTile(neighbors));
    }
    else
      this.farmingTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), (TileBase) null);
    this.farmingTileMap.SetTileFlags(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), TileFlags.None);
    float num = SingletonBehaviour<GameManager>.Instance.Depth(new Vector2((float) position.x + 0.5f, (float) position.y * 1.41421354f), true);
    this.farmingTileMap.SetTransformMatrix(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), Matrix4x4.TRS(new Vector3(0.0f, (float) (((double) -((position.x + position.y * 2) % 8) * 0.00025000001187436283 + (double) num - 0.0070000002160668373) / 1.4142135381698608), (float) ((double) -((position.x + position.y * 2) % 8) * 0.00025000001187436283 + (double) num - 0.0070000002160668373)), Quaternion.identity, Vector3.one));
    if (!updateNeighbors)
      return;
    this.UpdateFarmVisual(position + new Vector2Int(1, 0), false);
    this.UpdateFarmVisual(position + new Vector2Int(-1, 0), false);
    this.UpdateFarmVisual(position + new Vector2Int(0, 1), false);
    this.UpdateFarmVisual(position + new Vector2Int(0, -1), false);
  }

  private TileBase GetFarmableTile(int neighbors)
  {
    switch (TileManager.farmType)
    {
      case FarmType.Withergate:
        return this.withergatefarmableTiles[neighbors];
      case FarmType.Nelvari:
        return this.nelvarifarmableTiles[neighbors];
      default:
        Season season = SingletonBehaviour<DayCycle>.Instance.Season;
        if ((bool) (UnityEngine.Object) SceneSettingsManager.Instance.GetCurrentSceneSettings)
        {
          string sceneName = SceneSettingsManager.Instance.GetCurrentSceneSettings.sceneName;
          if (sceneName.Contains("GreenHouse"))
          {
            if (sceneName.Contains("Spring"))
              season = Season.Spring;
            if (sceneName.Contains("Summer"))
              season = Season.Summer;
            if (sceneName.Contains("Fall"))
              season = Season.Fall;
            if (sceneName.Contains("Winter"))
              season = Season.Winter;
          }
        }
        switch (season)
        {
          case Season.Summer:
            return this.summerFarmableTiles[neighbors];
          case Season.Fall:
            return this.fallFarmableTiles[neighbors];
          case Season.Winter:
            return this.winterFarmableTiles[neighbors];
          default:
            return this.farmableTiles[neighbors];
        }
    }
  }

  public bool IsHoeable(Vector2Int position)
  {
    FarmingTileInfo farmingTileInfo;
    return SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(position) && this.farmingData.TryGetValue(position, out farmingTileInfo) && farmingTileInfo == FarmingTileInfo.Farmable;
  }

  public void Hoe(Vector2Int position, short scene, bool sendEvent = true)
  {
    this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Hoed);
    if (!sendEvent)
      return;
    UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
    if (onFarm == null)
      return;
    onFarm(position, scene, (byte) 2);
  }

  public void HoeOrSetWateredIfRaining(Vector2Int position, short scene, bool sendEvent = true)
  {
    this.SetFarmTileFromRPC(position, scene, FarmingTileInfo.Hoed);
    if (sendEvent)
    {
      UnityAction<Vector2Int, short, byte> onFarm = TileManager.onFarm;
      if (onFarm != null)
        onFarm(position, scene, (byte) 2);
    }
    if (!SingletonBehaviour<DayCycle>.Instance.WorldRaining)
      return;
    this.Water(position, scene);
  }

  public void SetFarmTileFromRPC(Vector2Int position, short scene, FarmingTileInfo farmTileType)
  {
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex)
    {
      this.farmingData[position] = farmTileType;
      this.UpdateFarmVisual(position, true);
      this.UpdateHoeVisual(position, true);
      this.UpdateWaterVisual(position, true);
    }
    SingletonBehaviour<GameSave>.Instance.SaveFarmingInfo(position, scene, farmTileType);
  }

  public void SetTileFromRPC(Vector2Int position, short scene, TileInfo farmTileType)
  {
    this.SetTile(position, scene, farmTileType, false);
  }

  public void UpdateHoeVisual(Vector2Int position, bool updateNeighbors)
  {
    if (!(bool) (UnityEngine.Object) this.hoeTileMap)
      return;
    FarmingTileInfo farmingTileInfo;
    if (this.farmingData.TryGetValue(position, out farmingTileInfo) && (farmingTileInfo == FarmingTileInfo.Hoed || farmingTileInfo == FarmingTileInfo.Watered))
    {
      int index = (this.IsHoedOrWatered(position + new Vector2Int(1, 0)) ? 1 : 0) + (this.IsHoedOrWatered(position + new Vector2Int(-1, 0)) ? 2 : 0) + (this.IsHoedOrWatered(position + new Vector2Int(0, 1)) ? 4 : 0) + (this.IsHoedOrWatered(position + new Vector2Int(0, -1)) ? 8 : 0);
      this.hoeTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), this.hoedTiles[index]);
    }
    else
      this.hoeTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), (TileBase) null);
    this.hoeTileMap.SetTileFlags(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), TileFlags.None);
    float num = SingletonBehaviour<GameManager>.Instance.Depth(new Vector2((float) position.x + 0.5f, (float) position.y * 1.41421354f), true);
    this.hoeTileMap.SetTransformMatrix(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), Matrix4x4.TRS(new Vector3(0.0f, (float) (((double) num - 0.00800000037997961) / 1.4142135381698608), num - 0.008f), Quaternion.identity, Vector3.one));
    if (!updateNeighbors)
      return;
    this.UpdateHoeVisual(position + new Vector2Int(1, 0), false);
    this.UpdateHoeVisual(position + new Vector2Int(-1, 0), false);
    this.UpdateHoeVisual(position + new Vector2Int(0, 1), false);
    this.UpdateHoeVisual(position + new Vector2Int(0, -1), false);
  }

  public bool IsTileInfo(Vector2Int position, TileInfo tileInfo)
  {
    TileInfo tileInfo1;
    return this.tileData.TryGetValue(position, out tileInfo1) && tileInfo1 == tileInfo;
  }

  public void UpdateTileInfo(Vector2Int position, TileInfo tileInfo, bool updateNeighbors)
  {
    if (!(bool) (UnityEngine.Object) this.tilesTileMap)
      return;
    TileInfo tileInfo1;
    if (tileInfo != TileInfo.Blank && this.tileData.TryGetValue(position, out tileInfo1) && tileInfo1 == tileInfo)
    {
      int neighbors = (this.IsTileInfo(position + new Vector2Int(1, 0), tileInfo) ? 1 : 0) + (this.IsTileInfo(position + new Vector2Int(-1, 0), tileInfo) ? 2 : 0) + (this.IsTileInfo(position + new Vector2Int(0, 1), tileInfo) ? 4 : 0) + (this.IsTileInfo(position + new Vector2Int(0, -1), tileInfo) ? 8 : 0);
      this.tilesTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), this.tiles[(int) (tileInfo - 1)][this.NeighborsToTile(neighbors)]);
    }
    else
      this.tilesTileMap.SetTile(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), (TileBase) null);
    this.tilesTileMap.SetTileFlags(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), TileFlags.None);
    float num = SingletonBehaviour<GameManager>.Instance.Depth(new Vector2((float) position.x + 0.5f, (float) position.y * 1.41421354f), true);
    this.tilesTileMap.SetTransformMatrix(new Vector3Int(position.x - (int) this.waterTileMap.transform.position.x, position.y, 0), Matrix4x4.TRS(new Vector3(0.0f, (float) (((double) num - 0.0054999999701976776) / 1.4142135381698608), num - 0.0055f), Quaternion.identity, Vector3.one));
    if (!updateNeighbors)
      return;
    this.UpdateTileInfo(position + new Vector2Int(1, 0), this.GetTileInfo(position + new Vector2Int(1, 0)), false);
    this.UpdateTileInfo(position + new Vector2Int(-1, 0), this.GetTileInfo(position + new Vector2Int(-1, 0)), false);
    this.UpdateTileInfo(position + new Vector2Int(0, 1), this.GetTileInfo(position + new Vector2Int(0, 1)), false);
    this.UpdateTileInfo(position + new Vector2Int(0, -1), this.GetTileInfo(position + new Vector2Int(0, -1)), false);
  }

  private int NeighborsToTile(int neighbors)
  {
    switch (neighbors)
    {
      case 1:
        return 12;
      case 2:
        return 14;
      case 3:
        return 13;
      case 4:
        return 11;
      case 5:
        return 8;
      case 6:
        return 10;
      case 7:
        return 9;
      case 8:
        return 3;
      case 9:
        return 0;
      case 10:
        return 2;
      case 11:
        return 1;
      case 12:
        return 7;
      case 13:
        return 4;
      case 14:
        return 6;
      case 15:
        return 5;
      default:
        return 15;
    }
  }

  public void SetTile(Vector2Int position, short scene, TileInfo tileInfo, bool fromLocal = true)
  {
    if ((int) scene == (int) ScenePortalManager.ActiveSceneIndex)
    {
      this.tileData[position] = tileInfo;
      this.UpdateTileInfo(position, tileInfo, true);
    }
    SingletonBehaviour<GameSave>.Instance.SaveTileInfo(position, tileInfo, scene);
    if (!fromLocal)
      return;
    UnityAction<Vector2Int, short, byte> onPlaceTile = TileManager.onPlaceTile;
    if (onPlaceTile == null)
      return;
    onPlaceTile(position, scene, (byte) tileInfo);
  }

  public TileInfo GetTileInfo(Vector2Int position)
  {
    TileInfo tileInfo;
    return !this.tileData.TryGetValue(position, out tileInfo) ? TileInfo.Blank : tileInfo;
  }

  public FootstepType GetFootstepType(Vector2Int position)
  {
    if (!(bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance.CurrentTilemap)
      return FootstepType.Dirt;
    SunHavenTile tile = SingletonBehaviour<GameManager>.Instance.CurrentTilemap.GetTile<SunHavenTile>((Vector3Int) position);
    return !(bool) (UnityEngine.Object) tile ? FootstepType.Dirt : tile.footstepType;
  }

  public bool HasFarmingTile(Vector2Int position, short scene)
  {
    return SingletonBehaviour<GameSave>.Instance.GetFarmingInfo(position, scene) != 0;
  }

  public bool HasTile(Vector2Int position, short scene)
  {
    return SingletonBehaviour<GameSave>.Instance.GetTileInfo(position, scene) != 0;
  }

  public bool HasTileOrFarmingTile(Vector2Int position, short scene)
  {
    return this.HasFarmingTile(position, scene) || this.HasTile(position, scene);
  }
}
