// Decompiled with JetBrains decompiler
// Type: DecorationUpdater
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using PSS;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using Wish;
using ZeroFormatter;

#nullable disable
public static class DecorationUpdater
{
  private static Dictionary<DecorationUpdateType, Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>> decorationUpdateFunctions = new Dictionary<DecorationUpdateType, Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>>()
  {
    {
      DecorationUpdateType.Normal,
      new Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>()
    },
    {
      DecorationUpdateType.Late1,
      new Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>()
    },
    {
      DecorationUpdateType.Late2,
      new Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>()
    },
    {
      DecorationUpdateType.Local,
      new Dictionary<DecorationType, DecorationUpdater.DecorationUpdateDelegate>()
    }
  };
  private static PortalData portalData;
  public static CropSaveData cropData;
  public static TreeSaveData treeData;
  private const int NumTreeStages = 7;
  public static ForageTreeSaveData fruitTreeData;
  private static ForageableSaveData forageableSaveData;
  private static ChestData hopperData;
  private static BoolData animalFeederData;
  private static ChestData autoCollectorData;

  [RuntimeInitializeOnLoadMethod]
  private static void Awake() => DecorationUpdater.RegisterDecorationUpdateFunctions();

  private static void RegisterDecorationUpdateFunctions()
  {
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Normal][DecorationType.Crop] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.Crop_UpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Normal][DecorationType.Trees] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.Tree_UpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Normal][DecorationType.FruitTrees] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.FruitTree_UpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Normal][DecorationType.Forageables] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.Forageable_UpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Normal][DecorationType.AnimalFeeder] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.AnimalFeeder_UpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Local][DecorationType.SellingPortal] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.SellingPortal_UpdateLocalMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Late1][DecorationType.Hopper] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.Hopper_LateUpdateMetaOvernight);
    DecorationUpdater.decorationUpdateFunctions[DecorationUpdateType.Late2][DecorationType.AutoCollector] = new DecorationUpdater.DecorationUpdateDelegate(DecorationUpdater.AutoCollector_UpdateMetaOvernight);
  }

  public static bool RunUpdateFunction(
    DecorationUpdateType updateType,
    DecorationType decorationType,
    ref DecorationPositionData decorationData)
  {
    DecorationUpdater.DecorationUpdateDelegate decorationUpdateDelegate;
    if (!DecorationUpdater.decorationUpdateFunctions[updateType].TryGetValue(decorationType, out decorationUpdateDelegate))
      return false;
    decorationUpdateDelegate(ref decorationData);
    return true;
  }

  public static void SellingPortal_UpdateLocalMetaOvernight(
    ref DecorationPositionData decorationData)
  {
    if ((!LobbySettings.SharedMoney || GameManager.Host) && DecorationUpdater.DeserializeMeta<PortalData>(decorationData.meta, ref DecorationUpdater.portalData))
    {
      foreach (KeyValuePair<ulong, ChestData> chest in DecorationUpdater.portalData.chests)
      {
        if ((long) chest.Key == (long) LobbySettings.MySharedID)
        {
          foreach (KeyValuePair<short, InventoryItemData> keyValuePair in chest.Value.items)
          {
            if (Database.ValidID(keyValuePair.Value.Item.ID()))
            {
              Player.Instance.AddMoneyAndRegisterSource(keyValuePair.Value.Item.SellPrice(keyValuePair.Value.Amount), keyValuePair.Value.Item.ID(), keyValuePair.Value.Amount, MoneySource.ShippingPortal, false);
              if (keyValuePair.Value.Item is FoodItem foodItem)
              {
                ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[foodItem.id];
                if (allItemSellInfo.isMeal && GameSave.Farming.GetNode("Farming1b"))
                  SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(allItemSellInfo.name + "Sold", Mathf.Max(GameSave.Farming.GetNodeAmount("Farming1b") * 4, keyValuePair.Value.Amount + SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(allItemSellInfo.name + "Sold")));
              }
              Player.Instance.AddTicketsAndRegisterSource(keyValuePair.Value.Item.TicketSellPrice(keyValuePair.Value.Amount), keyValuePair.Value.Item.ID(), keyValuePair.Value.Amount, MoneySource.ShippingPortal, false);
              Player.Instance.AddOrbsAndRegisterSource(keyValuePair.Value.Item.OrbSellPrice(keyValuePair.Value.Amount), keyValuePair.Value.Item.ID(), keyValuePair.Value.Amount, MoneySource.ShippingPortal, false);
            }
          }
        }
      }
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<PortalData>(new PortalData());
  }

  public static void Crop_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<CropSaveData>(decorationData.meta, ref DecorationUpdater.cropData))
    {
      DecorationUpdater.cropData.scareCrowEffects = (IList<ScareCrowEffect>) new List<ScareCrowEffect>();
      DecorationUpdater.cropData.dayPlanted = DayCycle.Day;
      DecorationUpdater.cropData.stage = 0;
    }
    CropInfo cropInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.cropInfos[decorationData.id];
    if (!DecorationUpdater.cropData.watered)
      DecorationUpdater.cropData.watered = cropInfo.alwaysWatered || SingletonBehaviour<GameSave>.Instance.GetFarmingInfo(new Vector2Int((int) decorationData.x / 6, (int) decorationData.y / 6), decorationData.sceneID) == FarmingTileInfo.Watered;
    if (!DecorationUpdater.cropData.watered && !cropInfo.alwaysWatered || DecorationUpdater.cropData.frozen || DecorationUpdater.cropData.entangled || DecorationUpdater.cropData.onFire)
      ++DecorationUpdater.cropData.dayPlanted;
    if (DecorationUpdater.cropData.watered)
    {
      if (cropInfo.alwaysWatered)
        SingletonBehaviour<TileManager>.Instance.Water(new Vector2Int((int) decorationData.x / 6, (int) decorationData.y / 6), decorationData.sceneID);
      float chance = 0.0f;
      if (DecorationUpdater.cropData.scareCrowEffects != null && DecorationUpdater.cropData.scareCrowEffects.Count > 0)
        chance += (float) DecorationUpdater.cropData.scareCrowEffects.Count<ScareCrowEffect>((Func<ScareCrowEffect, bool>) (effect => effect == ScareCrowEffect.Water)) * 0.2f;
      if (DecorationUpdater.cropData.fertilizerType == FertilizerType.Sand)
        chance += 0.3f;
      if (DecorationUpdater.cropData.fertilizerType == FertilizerType.Water1 || DecorationUpdater.cropData.fertilizerType == FertilizerType.Magic1)
        chance += 0.6f;
      if (DecorationUpdater.cropData.fertilizerType == FertilizerType.Water2 || DecorationUpdater.cropData.fertilizerType == FertilizerType.Magic2 || DecorationUpdater.cropData.fertilizerType == FertilizerType.Slime)
        ++chance;
      if (Utilities.Chance(chance))
        SingletonBehaviour<TileManager>.Instance.Water(new Vector2Int((int) decorationData.x / 6, (int) decorationData.y / 6), decorationData.sceneID);
      if (cropInfo.neverWatered)
        DecorationUpdater.SetCropPositionToUnwatered(decorationData);
    }
    if (DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Royal))
      ++DecorationUpdater.cropData.daysGeneratingGold;
    if (!cropInfo.alwaysWatered)
      DecorationUpdater.cropData.watered = SingletonBehaviour<GameSave>.Instance.GetFarmingInfo(new Vector2Int((int) decorationData.x / 6, (int) decorationData.y / 6), decorationData.sceneID) == FarmingTileInfo.Watered;
    if (cropInfo.manaInfusable && !DecorationUpdater.cropData.manaInfused)
      DecorationUpdater.CropDie();
    string str = "";
    SceneSettings sceneSettings;
    if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) decorationData.sceneID, out sceneSettings))
    {
      switch (cropInfo.farmType)
      {
        case FarmType.Normal:
          if (sceneSettings.townType != TownType.SunHaven && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.SunHaven))
          {
            DecorationUpdater.CropDie();
            break;
          }
          break;
        case FarmType.Withergate:
          if (sceneSettings.townType != TownType.Withergate && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Withergate))
          {
            DecorationUpdater.CropDie();
            break;
          }
          break;
        case FarmType.Nelvari:
          if (sceneSettings.townType != TownType.Nelvari && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Nelvari))
          {
            DecorationUpdater.CropDie();
            break;
          }
          break;
      }
      str = sceneSettings.sceneName;
    }
    if (!cropInfo.isFlower && DecorationUpdater.StageFromTimePlanted(cropInfo) < cropInfo.cropStages.Length - 1)
    {
      bool flag1 = false;
      bool flag2 = false;
      if (str.Contains("GreenHouse"))
      {
        flag2 = true;
        if (str.Contains("Spring") && cropInfo.seasons.Contains(Season.Spring))
          flag1 = true;
        if (str.Contains("Summer") && cropInfo.seasons.Contains(Season.Summer))
          flag1 = true;
        if (str.Contains("Fall") && cropInfo.seasons.Contains(Season.Fall))
          flag1 = true;
        if (str.Contains("Winter") && cropInfo.seasons.Contains(Season.Winter))
          flag1 = true;
      }
      if (!flag2 && !cropInfo.seasons.Contains(SingletonBehaviour<DayCycle>.Instance.Season) || flag2 && !flag1)
        DecorationUpdater.CropDie();
      float chance = Settings.DisableSeasonalPests | flag2 ? 0.0f : 0.0166667f;
      switch (SingletonBehaviour<DayCycle>.Instance.Season)
      {
        case Season.Spring:
          if (Utilities.Chance(chance) && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.BasicSpring))
          {
            DecorationUpdater.cropData.stolen = true;
            break;
          }
          break;
        case Season.Summer:
          if (Utilities.Chance(chance) && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.BasicSummer))
            DecorationUpdater.cropData.stolen = true;
          if (Utilities.Chance(Settings.DisableSeasonalCropEffects ? 0.0f : (SingletonBehaviour<DayCycle>.Instance.Heatwave ? 0.6f : 0.125f)) && (!DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Summer) || Utilities.Chance(0.2f)) && !SingletonBehaviour<DayCycle>.Instance.WorldRaining)
          {
            DecorationUpdater.cropData.onFire = true;
            DecorationUpdater.cropData.watered = false;
            DecorationUpdater.SetCropPositionToUnwatered(decorationData);
            break;
          }
          break;
        case Season.Fall:
          if (Utilities.Chance(chance) && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.BasicFall))
            DecorationUpdater.cropData.stolen = true;
          if (Utilities.Chance(Settings.DisableSeasonalCropEffects ? 0.0f : 0.125f) && (!DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Fall) || Utilities.Chance(0.2f)))
          {
            DecorationUpdater.cropData.entangled = true;
            break;
          }
          break;
        case Season.Winter:
          if (Utilities.Chance(chance) && !DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.BasicWinter))
            DecorationUpdater.cropData.stolen = true;
          if (Utilities.Chance(Settings.DisableSeasonalCropEffects ? 0.0f : 0.15f) && (!DecorationUpdater.cropData.scareCrowEffects.Contains(ScareCrowEffect.Winter) || Utilities.Chance(0.2f)))
          {
            DecorationUpdater.cropData.frozen = true;
            break;
          }
          break;
      }
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<CropSaveData>(DecorationUpdater.cropData);
  }

  private static void CropDie()
  {
    DecorationUpdater.cropData.dead = true;
    DecorationUpdater.cropData.onFire = false;
    DecorationUpdater.cropData.entangled = false;
    DecorationUpdater.cropData.frozen = false;
  }

  private static void SetCropPositionToUnwatered(DecorationPositionData decorationData)
  {
    SingletonBehaviour<TileManager>.Instance.Hoe(new Vector2Int((int) decorationData.x / 6, (int) decorationData.y / 6), decorationData.sceneID);
  }

  private static int StageFromTimePlanted(CropInfo _seedItem)
  {
    int num = 0;
    if (_seedItem == null)
    {
      Debug.LogError((object) "Error: _seedItem is null");
      return num;
    }
    if (_seedItem.cropStages == null)
    {
      Debug.LogError((object) "Error: _seedItem.cropStages is null");
      return num;
    }
    for (int i = 0; i < _seedItem.cropStages.Length - 1 && DecorationUpdater.TimePassedSincePlanted() - DecorationUpdater.AdjustedDaysToGrow(_seedItem, i) >= 0; ++i)
      ++num;
    return Mathf.Clamp(num, 0, _seedItem.cropStages.Length - 1);
  }

  private static int TimePassedSincePlanted()
  {
    return DayCycle.Day - DecorationUpdater.cropData.dayPlanted;
  }

  private static int AdjustedDaysToGrow(CropInfo _seedItem, int i)
  {
    float cropStage = (float) _seedItem.cropStages[Mathf.Clamp(i + 1, 0, _seedItem.cropStages.Length - 1)];
    float num = 1f;
    if (DecorationUpdater.cropData != null)
    {
      if (DecorationUpdater.cropData.scareCrowEffects != null && DecorationUpdater.cropData.scareCrowEffects.Count > 0)
        num += (float) DecorationUpdater.cropData.scareCrowEffects.Count<ScareCrowEffect>((Func<ScareCrowEffect, bool>) (effect => effect == ScareCrowEffect.Fire)) * 0.15f;
      if (DecorationUpdater.cropData.fertilizerType == FertilizerType.Fire1 || DecorationUpdater.cropData.fertilizerType == FertilizerType.Magic1)
        num += 0.3f;
      else if (DecorationUpdater.cropData.fertilizerType == FertilizerType.Fire2 || DecorationUpdater.cropData.fertilizerType == FertilizerType.Magic2)
        num += 0.5f;
      cropStage /= num;
    }
    return Mathf.CeilToInt(cropStage);
  }

  public static bool FullyGrown => DecorationUpdater.treeData.stage == 7;

  public static void Tree_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<TreeSaveData>(decorationData.meta, ref DecorationUpdater.treeData))
    {
      DecorationUpdater.treeData.fallen = false;
      DecorationUpdater.treeData.mushroom = DecorationUpdater.treeData.mushroom || Utilities.Chance(0.04f);
      DecorationUpdater.treeData.cobweb = DecorationUpdater.treeData.cobweb || Utilities.Chance(0.025f);
      DecorationUpdater.treeData.stage = 1;
    }
    else if (DecorationUpdater.treeData.stage <= 2 || Utilities.Chance(0.52f))
      DecorationUpdater.treeData.stage = Mathf.Min(DecorationUpdater.treeData.stage + 1, 7);
    try
    {
      DecorationUpdater.treeData.fallen = DecorationUpdater.treeData.fallen;
      DecorationUpdater.treeData.mushroom = DecorationUpdater.treeData.mushroom;
      DecorationUpdater.treeData.cobweb = DecorationUpdater.treeData.cobweb;
      DecorationUpdater.treeData.stage = DecorationUpdater.treeData.stage;
    }
    catch (Exception ex)
    {
      DecorationUpdater.treeData = new TreeSaveData()
      {
        fallen = false,
        stage = 7
      };
    }
    SceneSettings sceneSettings;
    bool flag = SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) decorationData.sceneID, out sceneSettings) && sceneSettings.mapType != MapType.Farm;
    if (DecorationUpdater.treeData.fallen && flag)
      DecorationUpdater.treeData.fallen = Utilities.Chance(0.5f);
    if (!DecorationUpdater.treeData.fallen && DecorationUpdater.FullyGrown)
    {
      DecorationUpdater.treeData.mushroom = DecorationUpdater.treeData.mushroom || Utilities.Chance(flag ? 0.035f : 11f / 1000f);
      DecorationUpdater.treeData.cobweb = DecorationUpdater.treeData.cobweb || Utilities.Chance(flag ? 0.032f : 0.018f);
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<TreeSaveData>(DecorationUpdater.treeData);
  }

  public static bool FruitTreeFullyGrown => DecorationUpdater.fruitTreeData.stage == 7;

  public static void FruitTree_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<ForageTreeSaveData>(decorationData.meta, ref DecorationUpdater.fruitTreeData))
      DecorationUpdater.fruitTreeData = new ForageTreeSaveData()
      {
        spot1 = Utilities.Chance(0.33f),
        spot2 = Utilities.Chance(0.33f),
        spot3 = Utilities.Chance(0.33f),
        golden = false,
        stage = 7
      };
    else if (DecorationUpdater.fruitTreeData.stage <= 2 || Utilities.Chance(0.52f))
      DecorationUpdater.fruitTreeData.stage = Mathf.Min(DecorationUpdater.fruitTreeData.stage + 1, 7);
    try
    {
      if (DecorationUpdater.fruitTreeData.stage <= 2 || Utilities.Chance(0.52f))
        DecorationUpdater.fruitTreeData.stage = Mathf.Min(DecorationUpdater.fruitTreeData.stage + 1, 7);
      if (GameSave.Exploration.GetNode("Exploration10c") && !DecorationUpdater.fruitTreeData.spot1 && !DecorationUpdater.fruitTreeData.spot2 && !DecorationUpdater.fruitTreeData.spot3)
        DecorationUpdater.fruitTreeData.golden = DecorationUpdater.FruitTreeFullyGrown && GameSave.Exploration.GetNode("Exploration10c") && Utilities.Chance((float) (0.0099999997764825821 + (double) GameSave.Exploration.GetNodeAmount("Exploration10c") * 0.019999999552965164));
      DecorationUpdater.fruitTreeData.spot1 = DecorationUpdater.fruitTreeData.spot1 || DecorationUpdater.fruitTreeData.golden || DecorationUpdater.FruitTreeFullyGrown && Utilities.Chance(0.33f);
      DecorationUpdater.fruitTreeData.spot2 = DecorationUpdater.fruitTreeData.spot2 || DecorationUpdater.fruitTreeData.golden || DecorationUpdater.FruitTreeFullyGrown && Utilities.Chance(0.33f);
      DecorationUpdater.fruitTreeData.spot3 = DecorationUpdater.fruitTreeData.spot3 || DecorationUpdater.fruitTreeData.golden || DecorationUpdater.FruitTreeFullyGrown && Utilities.Chance(0.33f);
    }
    catch (Exception ex)
    {
      DecorationUpdater.fruitTreeData = new ForageTreeSaveData()
      {
        spot1 = Utilities.Chance(0.33f),
        spot2 = Utilities.Chance(0.33f),
        spot3 = Utilities.Chance(0.33f),
        golden = false,
        stage = 7
      };
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<ForageTreeSaveData>(DecorationUpdater.fruitTreeData);
  }

  public static void Forageable_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    ForageableInfo forageableInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.forageableInfos[decorationData.id];
    float respawnRate = forageableInfo.respawnRate;
    if (GameManager.Multiplayer)
      respawnRate *= Mathf.Lerp(1f, 2.35f, (float) NetworkLobbyManager.Instance.GamePlayers.Count / 8f);
    SceneSettings sceneSettings;
    if (forageableInfo.collectionType == ForageCollectType.Chest && GameSave.Mining.GetNode("Mining10d") && SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) decorationData.sceneID, out sceneSettings) && sceneSettings.mapType == MapType.Mine)
      respawnRate *= (float) (1 + GameSave.Mining.GetNodeAmount("Mining10d"));
    if (!DecorationUpdater.DeserializeMeta<ForageableSaveData>(decorationData.meta, ref DecorationUpdater.forageableSaveData))
      DecorationUpdater.forageableSaveData.active = Utilities.Chance(respawnRate);
    else if (DecorationUpdater.forageableSaveData.active)
    {
      if (Utilities.Chance(Mathf.Lerp(forageableInfo.respawnRate * 3f, 0.15f, 0.5f)))
        DecorationUpdater.forageableSaveData.active = false;
    }
    else if (Utilities.Chance(respawnRate))
      DecorationUpdater.forageableSaveData.active = true;
    decorationData.meta = ZeroFormatterSerializer.Serialize<ForageableSaveData>(DecorationUpdater.forageableSaveData);
  }

  private static void Hopper_LateUpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<ChestData>(decorationData.meta, ref DecorationUpdater.hopperData))
      return;
    int num1 = 0;
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in DecorationUpdater.hopperData.items)
    {
      if (keyValuePair.Value.Item.ID() == 13201)
        num1 += keyValuePair.Value.Amount;
    }
    int num2 = num1;
    foreach (KeyValuePair<DecorationKey, DecorationPositionData> keyValuePair in SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[decorationData.sceneID])
    {
      if (num2 > 0)
      {
        if (keyValuePair.Value.id == 10531)
        {
          BoolData data = (BoolData) null;
          if (DecorationUpdater.DeserializeMeta<BoolData>(keyValuePair.Value.meta, ref data) && !data.active)
          {
            data.active = true;
            byte[] meta = ZeroFormatterSerializer.Serialize<BoolData>(data);
            Vector3Int position = new Vector3Int((int) keyValuePair.Value.x, (int) keyValuePair.Value.y, (int) keyValuePair.Value.z);
            short sceneId = keyValuePair.Value.sceneID;
            keyValuePair.Value.meta = meta;
            UnityAction<Vector3Int, short, byte[]> decorationMetaUpdated = GameManager.onDecorationMetaUpdated;
            if (decorationMetaUpdated != null)
              decorationMetaUpdated(position, sceneId, meta);
            SingletonBehaviour<GameManager>.Instance.UpdateDecorationMetaFromRPC(position, (int) sceneId, meta);
            --num2;
          }
        }
      }
      else
        break;
    }
    int a = num1 - num2;
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in DecorationUpdater.hopperData.items)
    {
      if (keyValuePair.Value.Item.ID() == 13201)
      {
        int num3 = Mathf.Min(a, keyValuePair.Value.Amount);
        keyValuePair.Value.Amount -= num3;
        a -= num3;
        if (keyValuePair.Value.Amount <= 0)
          keyValuePair.Value.Item = (Item) new NormalItem();
      }
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<ChestData>(DecorationUpdater.hopperData);
  }

  private static void AnimalFeeder_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<BoolData>(decorationData.meta, ref DecorationUpdater.animalFeederData) || !DecorationUpdater.animalFeederData.active)
      return;
    foreach (KeyValuePair<AnimalPositionData, Animal> keyValuePair in (IEnumerable<KeyValuePair<AnimalPositionData, Animal>>) SingletonBehaviour<NPCManager>.Instance.animals.OrderBy<KeyValuePair<AnimalPositionData, Animal>, byte>((Func<KeyValuePair<AnimalPositionData, Animal>, byte>) (pair => pair.Key.hunger)))
    {
      if ((int) keyValuePair.Key.scene == (int) decorationData.sceneID && keyValuePair.Key.Hungry)
      {
        keyValuePair.Value.AutoFeedAnimal();
        DecorationUpdater.animalFeederData.active = false;
        decorationData.meta = ZeroFormatterSerializer.Serialize<BoolData>(DecorationUpdater.animalFeederData);
        break;
      }
    }
  }

  private static void AutoCollector_UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
    if (!DecorationUpdater.DeserializeMeta<ChestData>(decorationData.meta, ref DecorationUpdater.autoCollectorData))
      return;
    foreach (KeyValuePair<AnimalPositionData, Animal> animal in SingletonBehaviour<NPCManager>.Instance.animals)
    {
      if ((int) animal.Key.scene == (int) decorationData.sceneID)
      {
        if (!animal.Key.droppedItem)
        {
          try
          {
            List<SerializedItemDataAmount> items;
            animal.Value.GetDrops(out items);
            foreach (SerializedItemDataAmount serializedItemDataAmount in items)
            {
              ItemSellInfo itemData;
              if (SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos.TryGetValue(serializedItemDataAmount.id, out itemData))
              {
                Item obj;
                switch (itemData.itemType)
                {
                  case ItemType.Armor:
                    obj = (Item) new ArmorItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Food:
                    obj = (Item) new FoodItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Fish:
                    obj = (Item) new FishItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Crop:
                    obj = (Item) new CropItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.WateringCan:
                    obj = (Item) new WateringCanItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Animal:
                    obj = (Item) new AnimalItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Pet:
                    obj = (Item) new PetItem(serializedItemDataAmount.id);
                    break;
                  case ItemType.Tool:
                    obj = (Item) new ToolItem(serializedItemDataAmount.id);
                    break;
                  default:
                    obj = (Item) new NormalItem(serializedItemDataAmount.id);
                    break;
                }
                switch (obj.ID())
                {
                  case 60000:
                    Player.Instance.AddMoneyAndRegisterSource(serializedItemDataAmount.amount, obj.ID(), 1, MoneySource.Exploration);
                    continue;
                  case 60001:
                    Player.Instance.AddOrbsAndRegisterSource(serializedItemDataAmount.amount, obj.ID(), 1, MoneySource.Exploration);
                    continue;
                  case 60002:
                    Player.Instance.AddTicketsAndRegisterSource(serializedItemDataAmount.amount, obj.ID(), 1, MoneySource.Exploration);
                    continue;
                  default:
                    DecorationUpdater.AddItem(obj, itemData, serializedItemDataAmount.amount);
                    continue;
                }
              }
            }
          }
          catch (Exception ex)
          {
            Debug.LogError((object) ex);
          }
          animal.Key.droppedItem = true;
          animal.Value.UpdateAnimal();
          animal.Value.SetupAnimalCanvas();
        }
      }
    }
    decorationData.meta = ZeroFormatterSerializer.Serialize<ChestData>(DecorationUpdater.autoCollectorData);
  }

  private static void AddItem(Item item, ItemSellInfo itemData, int amount)
  {
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in DecorationUpdater.autoCollectorData.items)
    {
      if (item.Equals((object) keyValuePair.Value.Item))
      {
        int stackSize = itemData.stackSize;
        if (keyValuePair.Value.Amount < stackSize)
        {
          if (keyValuePair.Value.Amount + amount > stackSize)
          {
            int num = stackSize - keyValuePair.Value.Amount;
            int amount1 = amount - num;
            keyValuePair.Value.Amount = stackSize;
            DecorationUpdater.AddItem(item, itemData, amount1);
            return;
          }
          keyValuePair.Value.Amount += amount;
          return;
        }
      }
    }
    foreach (KeyValuePair<short, InventoryItemData> keyValuePair in DecorationUpdater.autoCollectorData.items)
    {
      if (keyValuePair.Value.Item.ID() == 0)
      {
        keyValuePair.Value.Item = item.DeepCloneItem();
        int stackSize = itemData.stackSize;
        if (keyValuePair.Value.Amount < stackSize)
        {
          if (keyValuePair.Value.Amount + amount > stackSize)
          {
            int num = stackSize - keyValuePair.Value.Amount;
            int amount2 = amount - num;
            keyValuePair.Value.Amount = stackSize;
            DecorationUpdater.AddItem(item, itemData, amount2);
            break;
          }
          keyValuePair.Value.Amount += amount;
          break;
        }
      }
    }
  }

  public static bool DeserializeMeta<T>(byte[] meta, ref T data) where T : new()
  {
    if (meta != null)
    {
      if (meta.Length != 0)
      {
        try
        {
          data = ZeroFormatterSerializer.Deserialize<T>(meta);
        }
        catch (Exception ex)
        {
          Debug.Log((object) ex);
          data = new T();
          return false;
        }
        return (object) data != null;
      }
    }
    data = new T();
    return false;
  }

  public delegate void DecorationUpdateDelegate(ref DecorationPositionData decorationData);
}
