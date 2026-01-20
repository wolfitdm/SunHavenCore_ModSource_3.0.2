// Decompiled with JetBrains decompiler
// Type: Wish.WorldController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class WorldController : SingletonBehaviour<WorldController>
{
  public void SetupWorld() => this.StartCoroutine(this.SetupWorldRoutine());

  private IEnumerator SetupWorldRoutine()
  {
    while (!SingletonBehaviour<BackgroundLoadingManager>.Instance.IsSceneSettingsLoaded())
      yield return (object) null;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("setupworld", true);
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed = Random.Range(0, 1073741823 /*0x3FFFFFFF*/);
    Random.InitState(SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed);
    WorldController.SetPrePlacedDecorations();
    SingletonBehaviour<FoliageManager>.Instance.SpawnInitialForageables();
    SingletonBehaviour<FoliageManager>.Instance.SpawnInitialTrees();
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateTravelingMerchants();
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.SunHaven);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Nelvari);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Withergate);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Brinestone);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.GreatCity);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateWeeklyBarracksTasks();
    SingletonBehaviour<FoliageManager>.Instance.SpawnForageablesOvernight();
    DayCycle.RollForRain();
    DayCycle.RollForGloomy();
    DayCycle.RollForFog();
    DayCycle.RollForWindy();
    DayCycle.RollForHeatWave();
    DayCycle.RollForSeasonalParticle();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("setupworld", true);
    SingletonBehaviour<MailManager>.Instance.UpdateMailForDay();
    Debug.Log((object) "Setup World");
  }

  public static void SetPrePlacedDecorations()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      foreach (DecorationSpot placedDecoration in scene.Value.prePlacedDecorations)
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(placedDecoration.position.x, placedDecoration.position.y, placedDecoration.position.z), placedDecoration.size, placedDecoration.id, scene.Key, (byte[]) null);
      string str = scene.Value.version == 0 ? "" : scene.Value.version.ToString();
      WorldController.HandleExtraPreplacedData(scene.Value);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"Preplaced{scene.Key.ToString()}{str}", true);
    }
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      if (scene.Value.prePlacedDecorationsExtra != null && scene.Value.prePlacedDecorationsExtra.Count > 0)
      {
        string str = scene.Value.extraVersion == 0 ? "" : scene.Value.extraVersion.ToString();
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"PreplacedExtra{scene.Key.ToString()}{str}"))
        {
          foreach (DecorationSpot decorationSpot in scene.Value.prePlacedDecorationsExtra)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene.Key, (byte[]) null);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"PreplacedExtra{scene.Key.ToString()}{str}", true);
        }
        else
          continue;
      }
      if (scene.Value.prePlacedDecorationsExtra2 != null && scene.Value.prePlacedDecorationsExtra2.Count > 0)
      {
        string str = scene.Value.version == 0 ? "" : scene.Value.version.ToString();
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld($"PreplacedExtra2{scene.Key.ToString()}{str}"))
        {
          foreach (DecorationSpot decorationSpot in scene.Value.prePlacedDecorationsExtra2)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene.Key, (byte[]) null);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"PreplacedExtra2{scene.Key.ToString()}{str}", true);
        }
      }
    }
  }

  public static void SetPrePlacedDecorations(int scene)
  {
    SceneSettings scene1;
    if (!SceneSettingsManager.Instance.sceneDictionary.TryGetValue(scene, out scene1) || !(bool) (Object) scene1)
      return;
    foreach (DecorationSpot placedDecoration in scene1.prePlacedDecorations)
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(placedDecoration.position.x, placedDecoration.position.y, placedDecoration.position.z), placedDecoration.size, placedDecoration.id, scene, (byte[]) null);
    string str1 = scene1.version == 0 ? "" : scene1.version.ToString();
    WorldController.HandleExtraPreplacedData(scene1);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"Preplaced{scene.ToString()}{str1}", true);
    foreach (KeyValuePair<int, SceneSettings> scene2 in SceneSettingsManager.Instance.sceneDictionary)
    {
      int key;
      if (scene2.Value.prePlacedDecorationsExtra != null && scene2.Value.prePlacedDecorationsExtra.Count > 0)
      {
        string str2 = scene2.Value.version == 0 ? "" : scene2.Value.version.ToString();
        GameSave instance1 = SingletonBehaviour<GameSave>.Instance;
        key = scene2.Key;
        string progressID1 = $"PreplacedExtra{key.ToString()}{str2}";
        if (!instance1.GetProgressBoolWorld(progressID1))
        {
          foreach (DecorationSpot decorationSpot in scene2.Value.prePlacedDecorationsExtra)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene, (byte[]) null);
          GameSave instance2 = SingletonBehaviour<GameSave>.Instance;
          key = scene2.Key;
          string progressID2 = $"PreplacedExtra{key.ToString()}{str2}";
          instance2.SetProgressBoolWorld(progressID2, true);
        }
        else
          continue;
      }
      if (scene2.Value.prePlacedDecorationsExtra2 != null && scene2.Value.prePlacedDecorationsExtra2.Count > 0)
      {
        string str3 = scene2.Value.version == 0 ? "" : scene2.Value.version.ToString();
        GameSave instance3 = SingletonBehaviour<GameSave>.Instance;
        key = scene2.Key;
        string progressID3 = $"PreplacedExtra2{key.ToString()}{str3}";
        if (!instance3.GetProgressBoolWorld(progressID3))
        {
          foreach (DecorationSpot decorationSpot in scene2.Value.prePlacedDecorationsExtra2)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene, (byte[]) null);
          GameSave instance4 = SingletonBehaviour<GameSave>.Instance;
          key = scene2.Key;
          string progressID4 = $"PreplacedExtra2{key.ToString()}{str3}";
          instance4.SetProgressBoolWorld(progressID4, true);
        }
      }
    }
  }

  public static void SetPrePlacedDecorationsForMissingScenes()
  {
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      if (scene.Key >= 153 || scene.Value.version != 0)
      {
        string str1 = scene.Value.version == 0 ? "" : scene.Value.version.ToString();
        int key;
        string str2;
        if (scene.Key >= 10)
        {
          key = scene.Key;
          str2 = key.ToString() + str1;
        }
        else
        {
          key = scene.Key;
          str2 = $"00{key.ToString()}{str1}";
        }
        string str3 = str2;
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("Preplaced" + str3))
        {
          if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey((short) scene.Key))
            SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[(short) scene.Key].Clear();
          foreach (DecorationSpot placedDecoration in scene.Value.prePlacedDecorations)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(placedDecoration.position.x, placedDecoration.position.y, placedDecoration.position.z), placedDecoration.size, placedDecoration.id, scene.Key, (byte[]) null);
          WorldController.HandleExtraPreplacedData(scene.Value);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Preplaced" + str3, true);
        }
      }
    }
    foreach (KeyValuePair<int, SceneSettings> scene in SceneSettingsManager.Instance.sceneDictionary)
    {
      int key;
      if (scene.Value.prePlacedDecorationsExtra != null && scene.Value.prePlacedDecorationsExtra.Count > 0)
      {
        string str4 = scene.Value.version == 0 ? "" : scene.Value.version.ToString();
        string str5;
        if (scene.Key >= 10)
        {
          key = scene.Key;
          str5 = key.ToString() + str4;
        }
        else
        {
          key = scene.Key;
          str5 = $"00{key.ToString()}{str4}";
        }
        string str6 = str5;
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("PreplacedExtra" + str6))
        {
          foreach (DecorationSpot decorationSpot in scene.Value.prePlacedDecorationsExtra)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene.Key, (byte[]) null);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PreplacedExtra" + str6, true);
        }
        else
          continue;
      }
      if (scene.Value.prePlacedDecorationsExtra2 != null && scene.Value.prePlacedDecorationsExtra2.Count > 0)
      {
        string str7 = scene.Value.version == 0 ? "" : scene.Value.version.ToString();
        string str8;
        if (scene.Key >= 10)
        {
          key = scene.Key;
          str8 = key.ToString() + str7;
        }
        else
        {
          key = scene.Key;
          str8 = $"00{key.ToString()}{str7}";
        }
        string str9 = str8;
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("PreplacedExtra2" + str9))
        {
          foreach (DecorationSpot decorationSpot in scene.Value.prePlacedDecorationsExtra2)
            SingletonBehaviour<GameManager>.Instance.SetDecorationSubTileWithoutLoading(new Vector3Int(decorationSpot.position.x, decorationSpot.position.y, decorationSpot.position.z), decorationSpot.size, decorationSpot.id, scene.Key, (byte[]) null);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PreplacedExtra2" + str9, true);
        }
      }
    }
  }

  private static void HandleExtraPreplacedData(SceneSettings scene)
  {
    if (!scene.sceneName.Equals("NelvariFarm"))
      return;
    SingletonBehaviour<GameSave>.Instance.CurrentWorld.UpdateMeta(199, 602, 426, 0, ZeroFormatterSerializer.Serialize<ChestData>(new ChestData()
    {
      items = new Dictionary<short, InventoryItemData>()
      {
        {
          (short) 0,
          new InventoryItemData()
          {
            Item = (Item) new NormalItem(3200),
            Amount = 1
          }
        },
        {
          (short) 1,
          new InventoryItemData()
          {
            Item = (Item) new WateringCanItem(3500),
            Amount = 1
          }
        },
        {
          (short) 2,
          new InventoryItemData()
          {
            Item = (Item) new NormalItem(10684),
            Amount = 1
          }
        }
      }
    }));
  }

  public void UpdateWorldForOverNight()
  {
    Debug.Log((object) "Updating world overnight");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("UpdateNelvariFarmAnimals", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("CompleteArenaBoss", false);
    ArenaNPC.GetNewArenaBoss();
    for (short key = 21; key <= (short) 45; ++key)
    {
      if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey(key))
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[key].Clear();
    }
    for (short key = 153; key <= (short) 177; ++key)
    {
      if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey(key))
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[key].Clear();
    }
    for (short key = 289; key <= (short) 300; ++key)
    {
      if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey(key))
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[key].Clear();
    }
    for (short key = 304; key <= (short) 313; ++key)
    {
      if (SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations.ContainsKey(key))
        SingletonBehaviour<GameSave>.Instance.CurrentWorld.Decorations[key].Clear();
    }
    SingletonBehaviour<FoliageManager>.Instance.SpawnForageablesOvernight();
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateTravelingMerchants();
    this.UpdateReverseQuestsWorld();
    this.UpdateBossesForWorld();
    if ((bool) (Object) SingletonBehaviour<PlayerParticles>.Instance)
    {
      SingletonBehaviour<PlayerParticles>.Instance.ResetWeatherEffects();
      SingletonBehaviour<PlayerParticles>.Instance.DespawnAudio();
    }
    else
      Debug.LogError((object) "Missing particle manager");
    DayCycle.RollForRain();
    DayCycle.RollForGloomy();
    DayCycle.RollForFog();
    DayCycle.RollForWindy();
    DayCycle.RollForHeatWave();
    DayCycle.RollForSeasonalParticle();
    SingletonBehaviour<GameManager>.Instance.UpdateWaterOvernight();
    SingletonBehaviour<NPCManager>.Instance.UpdateAnimalsOvernight();
    SingletonBehaviour<GameManager>.Instance.UpdateDecorationsOvernight();
    SingletonBehaviour<NPCManager>.Instance.UpdateAnimalDrops();
    SingletonBehaviour<GameManager>.Instance.UpdateDecorationsOvernightLate();
    MineGenerator2.RemoveTempUnlocks();
    if (GameSave.Exploration.GetNode("Exploration8c"))
    {
      HashSet<int> intSet = new HashSet<int>();
      for (int index = 0; index < GameSave.Exploration.GetNodeAmount("Exploration8c"); ++index)
      {
        int num = Random.Range(1, 25);
        if (intSet.Contains(num))
          --index;
        else
          intSet.Add(num);
      }
      for (int index = 1; index <= 24; ++index)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GoldenPomegranate" + index.ToString(), intSet.Contains(index));
    }
    else
    {
      for (int index = 1; index <= 24; ++index)
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GoldenPomegranate" + index.ToString(), false);
    }
  }

  public void UpdateCharacterOvernight()
  {
    SingletonBehaviour<ProgressManager>.Instance.UpdateProgress();
    this.UpdateReverseQuests();
    this.UpdateAmbientAnimals();
    this.UpdateBossSpawns();
    this.UpdateLanternFest();
    this.UpdateWinterFest();
    this.UpdateMusicFestival();
    this.UpdateSummerBBQ();
    this.UpdateHalloween();
    this.UpdateRestoringSunHaven();
    this.UpdateProfessionCutscenes();
    this.UpdateDailyMineThemes();
    this.ResetBabyCare();
    this.UpdateGardenFestival();
    this.UpdatePetFestival();
    this.UpdateMushroomFestival();
    this.UpdateSnowFestival();
    this.UpdateFurnitureFestival();
    this.UpdateSnaccoonFestival();
    this.UpdateWitherball();
    SingletonBehaviour<GameManager>.Instance.UpdateDecorationsOvernightLocal();
    if (Player.Instance.QuestList.HasQuest("TheSunDragonsProtection8Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("TheSunDragonsProtection8Quest");
      quest.SetProgress("waitForElios", Mathf.Min(quest.GetProgress("waitForElios") + 1f, 2f));
    }
    if (Player.Instance.QuestList.HasQuest("NivarasLessonGrowth3Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("NivarasLessonGrowth3Quest");
      quest.SetProgress("wait", Mathf.Min(quest.GetProgress("wait") + 1f, 1f));
    }
    if (Player.Instance.QuestList.HasQuest("TheWorldDragon1Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("TheWorldDragon1Quest");
      quest.SetProgress("wait", Mathf.Min(quest.GetProgress("wait") + 1f, 2f));
    }
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate12Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("NewJourneyToWithergate12Quest");
      quest.SetProgress("meetLiam", Mathf.Min(quest.GetProgress("meetLiam") + 1f, 2f));
    }
    if (Player.Instance.QuestList.HasQuest("NewJourneyToWithergate16Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("NewJourneyToWithergate16Quest");
      quest.SetProgress("meetCatherine", Mathf.Min(quest.GetProgress("meetCatherine") + 1f, 2f));
    }
    if (Player.Instance.QuestList.HasQuest("DealingWithADragon8Quest"))
    {
      Player.Instance.QuestList.CompleteQuest("DealingWithADragon8Quest");
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection0Quest");
    }
    if (Player.Instance.QuestList.HasQuest("PlayerBirthdayQuest"))
      Player.Instance.QuestList.AbandonQuest("PlayerBirthdayQuest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PlayerBirthdaySummonsCutscene", false);
    if (Player.Instance.QuestList.HasQuest("DealingWithADragon4Quest"))
    {
      Quest quest = Player.Instance.QuestList.GetQuest("DealingWithADragon4Quest");
      quest.SetProgress("waitForDragonChow", Mathf.Min(quest.GetProgress("waitForDragonChow") + 1f, 2f));
    }
    if (Player.Instance.QuestList.HasQuest("TheKingsFavor5Quest"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarkness", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FriendsToNelvari7Cutscene"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTonya", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MirageDeal", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KarishHangout2Cutscene"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyKarishBrotherVisiting", true);
    foreach (QuestBundle questBundle in Player.Instance.QuestList.questLog.Values.ToList<QuestBundle>())
    {
      Quest quest = questBundle.quest;
      float progress = quest.GetProgress("Days");
      quest.SetProgress("Days", progress + 1f);
      if (quest.questAsset.daysToDo > 0 && (double) progress >= (double) quest.questAsset.daysToDo)
        Player.Instance.QuestList.AbandonQuest(quest.questAsset.name);
    }
    if (Player.Instance.HasGoldenEggRing && Random.Range(0, 100) < 10)
      Pickup.Spawn(Player.Instance.transform.position.x + 2f, Player.Instance.transform.position.y + 2.828427f, Player.Instance.transform.position.z, 3052);
    if (Player.Instance.HasHardwoodRing)
      Pickup.Spawn(Player.Instance.transform.position.x + 1f, Player.Instance.transform.position.y + 1.41421354f, Player.Instance.transform.position.z, 2007, 8);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BulletinBoardOpened", true);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.SunHaven);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Nelvari);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Withergate);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.Brinestone);
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateDailyTasks(BulletinBoardType.GreatCity);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FirstCatch", false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("EngagedToRNPC"))
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("BernardWeddingMail"), true);
    if (DayCycle.Day % 112 /*0x70*/ == 21)
    {
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("BernardLanternFestMail"), true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LanternFestivalCutscene2", false);
    }
    if (DayCycle.Day % 7 == 0)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedEliosWater", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedWishingwell", false);
      SingletonBehaviour<BulletinBoardManager>.Instance.GenerateWeeklyBarracksTasks();
    }
    if (DayCycle.Day % 7 == 3)
    {
      switch (GameSave.Farming.GetNodeAmount("Farming1c"))
      {
        case 1:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FlowerMailA"), true);
          break;
        case 2:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FlowerMailB"), true);
          break;
        case 3:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FlowerMailC"), true);
          break;
      }
    }
    if (DayCycle.Day % 7 == 1)
    {
      switch (GameSave.Farming.GetNodeAmount("Farming4d"))
      {
        case 1:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("AnimalFoodMailA"), true);
          break;
        case 2:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("AnimalFoodMailB"), true);
          break;
        case 3:
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("AnimalFoodMailC"), true);
          break;
      }
    }
    switch (GameSave.Farming.GetNodeAmount("Farming6d"))
    {
      case 1:
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailA"));
        break;
      case 2:
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailB"));
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailA"));
        break;
      case 3:
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailC"));
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailB"));
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonMailA"));
        break;
    }
    if (DayCycle.Day % 7 == 1 && GameSave.Exploration.GetNode("Exploration3d"))
    {
      int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("PenPal");
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("PenPalMail" + progressIntCharacter.ToString()));
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("PenPal", Mathf.Clamp(progressIntCharacter + 1, 1, 1 + 3 * GameSave.Exploration.GetNodeAmount("Exploration3d")));
    }
    SingletonBehaviour<MailManager>.Instance.UpdateMailForDay();
    SingletonBehaviour<SaleManager>.Instance.ResetShops();
    Player.Instance.QuestList.CompleteQuest("Intro3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingRoom", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FoughtDynus", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConsumedGoldenPomegranate", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FarmingSkillTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MiningSkillTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingSkillTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ExplorationSkillTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CombatSkillTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaTome", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Mining1d", 0);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Mining6d", 0);
    Player.Instance.FinishBuff(BuffType.Aftertaste);
    if (DayCycle.Day >= 7 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HouseUpgrades"))
      SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Tooltips_HouseUpgrades_Title, ScriptLocalization.Tooltips_HouseUpgrades_Text, new List<(Transform, Vector3, Direction)>(), 14, (UnityAction) (() => SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HouseUpgrades", true)));
    SingletonBehaviour<SaleManager>.Instance.ResetQuantityForAllShops();
  }

  private void UpdateReverseQuestsWorld()
  {
  }

  private void UpdateBossesForWorld()
  {
    if (DayCycle.Weekday == 1)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DizzyCanSpawn", true);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DizzyDefeated", false);
    }
    Season season = SingletonBehaviour<DayCycle>.Instance.Season;
    if (season == Season.Spring)
    {
      switch (DayCycle.MonthDay)
      {
        case 5:
          if (Settings.DisableSeasonalBosses)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilCanSpawn", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilDefeated", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", false);
          break;
        case 9:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilCanSpawn", false);
          Player.Instance.QuestList.AbandonQuest("ANeighborsAid1Quest");
          Player.Instance.QuestList.AbandonQuest("ANeighborsAid2Quest");
          if (Settings.DisableSeasonalBosses)
            return;
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WeedilDefeated"))
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossLeftCutscene", false);
          break;
        case 15:
          if (Settings.DisableSeasonalBosses)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyCanSpawn", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyDefeated", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", false);
          break;
        case 20:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyCanSpawn", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyRecruitLynn", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyRecruitNathaniel", false);
          Player.Instance.QuestList.AbandonQuest("PickaxePartner1Quest");
          Player.Instance.QuestList.AbandonQuest("BladeBuddy1Quest");
          Player.Instance.QuestList.AbandonQuest("PickaxePartner2Quest");
          Player.Instance.QuestList.AbandonQuest("BladeBuddy2Quest");
          Player.Instance.QuestList.AbandonQuest("PickaxePartner3Quest");
          Player.Instance.QuestList.AbandonQuest("BladeBuddy3Quest");
          if (Settings.DisableSeasonalBosses)
            return;
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("KrustyDefeated"))
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossLeftCutscene", false);
          break;
      }
    }
    if (season == Season.Summer)
    {
      switch (DayCycle.MonthDay)
      {
        case 15:
          if (Settings.DisableSeasonalBosses)
            return;
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HermanCanSpawn", true);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HermanDefeated", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", false);
          break;
        case 19:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HermanCanSpawn", false);
          if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("HermanDefeated"))
          {
            if (Settings.DisableSeasonalBosses)
              return;
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossHasLeft", true);
            SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossFishLeftCutscene", true);
          }
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("BossLeftCutscene", false);
          break;
      }
    }
    if (season != Season.Spring || DayCycle.MonthDay <= 4 && DayCycle.MonthDay >= 10)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilCanSpawn", false);
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid1Quest");
      Player.Instance.QuestList.AbandonQuest("ANeighborsAid2Quest");
    }
    if (season != Season.Spring || DayCycle.MonthDay <= 14 && DayCycle.MonthDay >= 21)
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyCanSpawn", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyRecruitLynn", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("KrustyRecruitNathaniel", false);
      Player.Instance.QuestList.AbandonQuest("PickaxePartner1Quest");
      Player.Instance.QuestList.AbandonQuest("BladeBuddy1Quest");
      Player.Instance.QuestList.AbandonQuest("PickaxePartner2Quest");
      Player.Instance.QuestList.AbandonQuest("BladeBuddy2Quest");
      Player.Instance.QuestList.AbandonQuest("PickaxePartner3Quest");
      Player.Instance.QuestList.AbandonQuest("BladeBuddy3Quest");
    }
    if (season != Season.Summer || DayCycle.MonthDay <= 2 && DayCycle.MonthDay >= 9)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HungrySlimeCanSpawn", false);
    if (season != Season.Summer || DayCycle.MonthDay <= 14 && DayCycle.MonthDay >= 20)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("HermanCanSpawn", false);
    if (season == Season.Winter)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BlockFarmSnaccoon", false);
  }

  private void UpdateReverseQuests()
  {
    if (DayCycle.Day % 28 == 10)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LostLetter", true);
    if (DayCycle.Day % 21 == 2)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadingGlasses", true);
    if (DayCycle.Day % 35 == 3)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SunHavenLibraryBook", true);
    if (DayCycle.Day % 28 == 1)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EasternBangle", false);
    if (DayCycle.Day % 35 == 21)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("InjuredFighter", true);
    if (DayCycle.Day % 14 == 12)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EmmasLostToy", true);
    if (DayCycle.Day > 14 && DayCycle.Day % 14 == 2)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BagOfKittenNip", true);
    if (DayCycle.Day > 14 && DayCycle.Day % 14 == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MedicalGlove", true);
    if (DayCycle.Day > 21 && DayCycle.Day % 7 == 3)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UpsidedownTortoise", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("SunHavenDogFed"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SunHavenDogFedAndSlept", true);
    if (DayCycle.Day % 21 == 0)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingWine", true);
    if (DayCycle.Day % 21 == 5)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingHelmet", true);
    if (DayCycle.Day % 21 == 10)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingCharm", true);
    if (DayCycle.Day % 21 == 15)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FishingLure", true);
    if (DayCycle.Day % 28 != 10)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EliosShadow", true);
  }

  private void UpdateAmbientAnimals()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Butterflies", DayCycle.Day % 8 == 3);
  }

  private void UpdateLanternFest()
  {
    int season = (int) SingletonBehaviour<DayCycle>.Instance.Season;
    if (season == 0)
    {
      if (DayCycle.MonthDay == 27)
        Player.Instance.QuestList.StartQuest("LanternFestival3Quest");
      if (DayCycle.MonthDay == 28)
        Player.Instance.QuestList.CompleteQuest("LanternFestival3Quest");
    }
    if (season != 1 || DayCycle.MonthDay != 1)
      return;
    Player.Instance.QuestList.AbandonQuest("LanternFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("LanternFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("LanternFestival3Quest");
    Player.Instance.QuestList.AbandonQuest("LanternFestival4Quest");
    Player.Instance.QuestList.AbandonQuest("LanternFestival5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LanternFestivalQuest1Complete", false);
  }

  private void UpdateWinterFest()
  {
    int season = (int) SingletonBehaviour<DayCycle>.Instance.Season;
    if (season == 3)
    {
      if (DayCycle.MonthDay == 27)
        Player.Instance.QuestList.StartQuest("WinterFestival1Quest");
      if (DayCycle.MonthDay == 28)
        Player.Instance.QuestList.CompleteQuest("WinterFestival1Quest");
    }
    if (season != 0 || DayCycle.MonthDay != 1)
      return;
    Player.Instance.QuestList.AbandonQuest("WinterFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("WinterFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("WinterFestival3Quest");
  }

  private void UpdateMusicFestival()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Summer)
      return;
    if (DayCycle.MonthDay == 7)
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("MusicFestivalDay7Mail"), true);
    if (DayCycle.MonthDay == 13)
    {
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("MusicFestivalDay13Mail"), true);
      Player.Instance.QuestList.StartQuest("MusicFestival1Quest");
    }
    if (DayCycle.MonthDay == 14)
      Player.Instance.QuestList.CompleteQuest("MusicFestival1Quest");
    if (DayCycle.MonthDay != 15)
      return;
    Player.Instance.QuestList.AbandonQuest("MusicFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("MusicFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("MusicFestival3Quest");
  }

  private void UpdateSummerBBQ()
  {
    int season = (int) SingletonBehaviour<DayCycle>.Instance.Season;
    if (season == 1)
    {
      if (DayCycle.MonthDay == 21)
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SummerBBQDay21Mail"), true);
      if (DayCycle.MonthDay == 27)
      {
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SummerBBQDay27Mail"), true);
        Player.Instance.QuestList.StartQuest("SummerBBQ1Quest");
      }
      if (DayCycle.MonthDay == 28)
        Player.Instance.QuestList.CompleteQuest("SummerBBQ1Quest");
    }
    if (season != 2 || DayCycle.MonthDay != 1)
      return;
    Player.Instance.QuestList.AbandonQuest("SummerBBQ1Quest");
    Player.Instance.QuestList.AbandonQuest("SummerBBQ2Quest");
    Player.Instance.QuestList.AbandonQuest("SummerBBQ3Quest");
  }

  private void UpdateHalloween()
  {
    int season = (int) SingletonBehaviour<DayCycle>.Instance.Season;
    if (season == 2)
    {
      if (DayCycle.MonthDay == 21)
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("HalloweenDay21Mail"), true);
      if (DayCycle.MonthDay == 27)
      {
        Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("Halloween27Mail"), true);
        Player.Instance.QuestList.StartQuest("Halloween1Quest");
      }
      if (DayCycle.MonthDay == 28)
        Player.Instance.QuestList.CompleteQuest("Halloween1Quest");
    }
    if (season != 3 || DayCycle.MonthDay != 1)
      return;
    Player.Instance.QuestList.AbandonQuest("Halloween1Quest");
    Player.Instance.QuestList.AbandonQuest("Halloween2Quest");
    Player.Instance.QuestList.AbandonQuest("Halloween3Quest");
  }

  private void UpdateGardenFestival()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring)
      return;
    if (DayCycle.MonthDay == 13)
      Player.Instance.QuestList.StartQuest("GardenFestival1Quest");
    if (DayCycle.MonthDay == 14)
    {
      Player.Instance.QuestList.CompleteQuest("GardenFestival1Quest");
      Player.Instance.QuestList.StartQuest("GardenFestival2Quest");
    }
    if (DayCycle.MonthDay != 15)
      return;
    Player.Instance.QuestList.AbandonQuest("GardenFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("GardenFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("GardenFestival3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GardenFestivalInviteCutscene", false);
  }

  private void UpdatePetFestival()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Summer)
      return;
    if (DayCycle.MonthDay == 6)
      Player.Instance.QuestList.StartQuest("PetFestival1Quest");
    if (DayCycle.MonthDay == 7)
    {
      Player.Instance.QuestList.CompleteQuest("PetFestival1Quest");
      Player.Instance.QuestList.StartQuest("PetFestival2Quest");
    }
    if (DayCycle.MonthDay != 8)
      return;
    Player.Instance.QuestList.AbandonQuest("PetFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("PetFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("PetFestival3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PetFestivalInviteCutscene", false);
  }

  private void UpdateMushroomFestival()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall)
      return;
    if (DayCycle.MonthDay == 13)
      Player.Instance.QuestList.StartQuest("MushroomFestival1Quest");
    if (DayCycle.MonthDay == 14)
    {
      Player.Instance.QuestList.CompleteQuest("MushroomFestival1Quest");
      Player.Instance.QuestList.StartQuest("MushroomFestival2Quest");
    }
    if (DayCycle.MonthDay != 15)
      return;
    Player.Instance.QuestList.AbandonQuest("MushroomFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("MushroomFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("MushroomFestival3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MushroomFestivalInviteCutscene", false);
  }

  private void UpdateSnowFestival()
  {
    if (SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter || DayCycle.MonthDay != 15)
      return;
    Player.Instance.QuestList.AbandonQuest("SnowFest1Quest");
    Player.Instance.QuestList.AbandonQuest("SnowFest2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnowFestivalInviteCutscene", false);
  }

  private void UpdateWitherball()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Apartment") || SingletonBehaviour<DayCycle>.Instance.Season != Season.Fall)
      return;
    if (DayCycle.MonthDay == 6)
    {
      Player.Instance.QuestList.CompleteQuest("Witherball0Quest");
      Player.Instance.QuestList.StartQuest("Witherball1Quest");
    }
    if (DayCycle.MonthDay == 7)
    {
      Player.Instance.QuestList.CompleteQuest("Witherball1Quest");
      Player.Instance.QuestList.StartQuest("Witherball2Quest");
    }
    if (DayCycle.MonthDay != 8)
      return;
    Player.Instance.QuestList.AbandonQuest("Witherball0Quest");
    Player.Instance.QuestList.AbandonQuest("Witherball1Quest");
    Player.Instance.QuestList.AbandonQuest("Witherball2Quest");
    Player.Instance.QuestList.AbandonQuest("Witherball3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WitherballInviteCutscene", false);
  }

  private void UpdateSnaccoonFestival()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NelvariFarm") || SingletonBehaviour<DayCycle>.Instance.Season != Season.Winter)
      return;
    if (DayCycle.MonthDay == 4)
      Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("SnaccoonFestivalMail"), true);
    if (DayCycle.MonthDay == 6)
    {
      Player.Instance.QuestList.CompleteQuest("SnaccoonFestival0Quest");
      Player.Instance.QuestList.StartQuest("SnaccoonFestival1Quest");
    }
    if (DayCycle.MonthDay == 7)
    {
      Player.Instance.QuestList.CompleteQuest("SnaccoonFestival1Quest");
      Player.Instance.QuestList.StartQuest("SnaccoonFestival2Quest");
    }
    if (DayCycle.MonthDay != 8)
      return;
    Player.Instance.QuestList.AbandonQuest("SnaccoonFestival0Quest");
    Player.Instance.QuestList.AbandonQuest("SnaccoonFestival1Quest");
    Player.Instance.QuestList.AbandonQuest("SnaccoonFestival2Quest");
    Player.Instance.QuestList.AbandonQuest("SnaccoonFestival3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnaccoonFestivalInviteCutscene", false);
  }

  private void UpdateFurnitureFestival()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        if (DayCycle.MonthDay == 20)
        {
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FurnFestSpringMail"), true);
          Player.Instance.QuestList.StartQuest("FurnFestSp1Quest");
        }
        if (DayCycle.MonthDay == 21)
        {
          Player.Instance.QuestList.CompleteQuest("FurnFestSp1Quest");
          Player.Instance.QuestList.StartQuest("FurnFestSp2Quest");
        }
        if (DayCycle.MonthDay != 22)
          break;
        Player.Instance.QuestList.AbandonQuest("FurnFestSp1Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestSp2Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestSp3Quest");
        break;
      case Season.Summer:
        if (DayCycle.MonthDay == 20)
        {
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FurnFestSummerMail"), true);
          Player.Instance.QuestList.StartQuest("FurnFestSum1Quest");
        }
        if (DayCycle.MonthDay == 21)
        {
          Player.Instance.QuestList.CompleteQuest("FurnFestSum1Quest");
          Player.Instance.QuestList.StartQuest("FurnFestSum2Quest");
        }
        if (DayCycle.MonthDay != 22)
          break;
        Player.Instance.QuestList.AbandonQuest("FurnFestSum1Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestSum2Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestSum3Quest");
        break;
      case Season.Fall:
        if (DayCycle.MonthDay == 20)
        {
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FurnFestFallMail"), true);
          Player.Instance.QuestList.StartQuest("FurnFestFall1Quest");
        }
        if (DayCycle.MonthDay == 21)
        {
          Player.Instance.QuestList.CompleteQuest("FurnFestFall1Quest");
          Player.Instance.QuestList.StartQuest("FurnFestFall2Quest");
        }
        if (DayCycle.MonthDay != 22)
          break;
        Player.Instance.QuestList.AbandonQuest("FurnFestFall1Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestFall2Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestFall3Quest");
        break;
      case Season.Winter:
        if (DayCycle.MonthDay == 20)
        {
          Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail("FurnFestWinterMail"), true);
          Player.Instance.QuestList.StartQuest("FurnFestWin1Quest");
        }
        if (DayCycle.MonthDay == 21)
        {
          Player.Instance.QuestList.CompleteQuest("FurnFestWin1Quest");
          Player.Instance.QuestList.StartQuest("FurnFestWin2Quest");
        }
        if (DayCycle.MonthDay != 22)
          break;
        Player.Instance.QuestList.AbandonQuest("FurnFestWin1Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestWin2Quest");
        Player.Instance.QuestList.AbandonQuest("FurnFestWin3Quest");
        break;
    }
  }

  private void UpdateBossSpawns()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WeedilMorningCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KrustyMorningCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HungrySlimeMorningCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HermanMorningCutscene", false);
    if (SingletonBehaviour<DayCycle>.Instance.Season == Season.Spring)
    {
      switch (DayCycle.MonthDay)
      {
        case 5:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilSoloJumpCutscene", false);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("WeedilHelpJumpCutscene", false);
          break;
        case 15:
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("KrustyIntroCutscene", false);
          break;
      }
    }
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompletedDungeonForTheDay", false);
  }

  private void UpdateRestoringSunHaven()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringOwlStatue") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredOwlStatue"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHOwlStatue") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHOwlStatue", num);
      if (num >= 3)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredOwlStatue", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringOwlStatue", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringDogHouse") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredDogHouse"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHDogHouse") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHDogHouse", num);
      if (num >= 3)
      {
        Utilities.UnlockAcheivement(73);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredDogHouse", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringDogHouse", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringCafe") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredCafe"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHCafe") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHCafe", num);
      if (num >= 2)
      {
        Utilities.UnlockAcheivement(77);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredCafe", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringCafe", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSalon") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSalon"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSalon") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHSalon", num);
      if (num >= 3)
      {
        Utilities.UnlockAcheivement(76);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredSalon", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSalon", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringClothingStore") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredClothingStore"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHClothingStore") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHClothingStore", num);
      if (num >= 3)
      {
        Utilities.UnlockAcheivement(74);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredClothingStore", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringClothingStore", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSaleStandOne") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSaleStandOne"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSaleStandOne") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHSaleStandOne", num);
      if (num >= 2)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredSaleStandOne", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSaleStandOne", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSaleStandTwo") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSaleStandTwo"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSaleStandTwo") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHSaleStandTwo", num);
      if (num >= 2)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredSaleStandTwo", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSaleStandTwo", false);
      }
    }
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSaleStandThree") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSaleStandThree"))
    {
      int num = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSaleStandThree") + 1;
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHSaleStandThree", num);
      if (num >= 2)
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredSaleStandThree", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSaleStandThree", false);
      }
    }
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoringSaleStandFour") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("RestoredSaleStandFour"))
      return;
    int num1 = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("RSHSaleStandFour") + 1;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("RSHSaleStandFour", num1);
    if (num1 < 2)
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoredSaleStandFour", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("RestoringSaleStandFour", false);
  }

  private void UpdateProfessionCutscenes()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CombatLevel50"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyCombat50Cutscene", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FishingLevel5"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyFishing5Cutscene", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FishingLevel50"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyFishing50Cutscene", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("FarmingLevel50"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyFarming50Cutscene", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ExplorationLevel50"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyExploration50Cutscene", true);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MiningLevel50"))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyMining50Cutscene", true);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("WantsKids"))
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyKidsCutscene", true);
  }

  private void UpdateDailyMineThemes()
  {
    int num1 = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("NVDailyMineTheme") + 1;
    if (num1 == 4)
      num1 = 0;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("NVDailyMineTheme", num1);
    int num2 = SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld("WGDailyMineTheme") + 1;
    if (num2 == 3)
      num2 = 0;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("WGDailyMineTheme", num2);
  }

  public void ResetKids()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasKids", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WantsKids", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasToddler", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ChildrenUnlockedCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ChildrenGrowingCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ReadyKidsCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BabyDailyQuest", 0);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompletedDailyQuest", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StartedDailyQuest", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasFedBaby", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasKissedBaby", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasChangedDiaper", false);
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily0Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily1Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily2Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily3Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily4Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily5Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily6Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily7Quest");
    Player.Instance.QuestList.AbandonQuest("GrowingAFamily8Quest");
    GameSave.CurrentCharacter.Relationships["Kid"] = Mathf.Max(0.0f, GameSave.CurrentCharacter.Relationships["Kid"]);
  }

  private void ResetBabyCare()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompletedDailyQuest", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasFedBaby", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasKissedBaby", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasChangedDiaper", false);
  }
}
