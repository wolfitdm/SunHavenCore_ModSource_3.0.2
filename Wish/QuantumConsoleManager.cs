// Decompiled with JetBrains decompiler
// Type: Wish.QuantumConsoleManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using PSS;
using QFSW.QC;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[CommandPrefix("/")]
public class QuantumConsoleManager : MonoBehaviour
{
  [SerializeField]
  public QuantumConsole _quantumConsole;
  public bool god_mode;
  public bool no_clip;

  private void Awake()
  {
    this._quantumConsole.OnActivate += new Action(this.QuantumConsoleOnOnActivate);
    this._quantumConsole.OnDeactivate += new Action(this.QuantumConsoleOnOnDeactivate);
  }

  private void QuantumConsoleOnOnActivate()
  {
    PlayerInput.DisableInput("console");
    PlayerInput.AllowArrowKeys = false;
  }

  private void QuantumConsoleOnOnDeactivate()
  {
    PlayerInput.EnableInput("console");
    PlayerInput.AllowArrowKeys = true;
  }

  [Command("setarenaboss", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setarenaboss(string bossName)
  {
    UnityEngine.Object.FindObjectOfType<ArenaNPC>().SetBoss(bossName);
  }

  [Command("additem", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void additem(string item, int amount = 1)
  {
    int id = Database.GetID(item);
    if (!Application.isEditor)
    {
      ItemData itemData = (ItemData) null;
      Database.GetData<ItemData>(id, (Action<ItemData>) (data => itemData = data));
      if (itemData.isDLCItem)
        return;
    }
    Player.Instance.Inventory.AddItem(id, amount, true);
  }

  [Command("additembyid", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void additembyid(int id, int amount = 1)
  {
    if (!Database.ValidID(id))
    {
      Debug.LogWarning((object) $"additembyid: invalid item id {id}");
    }
    else
    {
      if (!Application.isEditor)
      {
        ItemData itemData = (ItemData) null;
        Database.GetData<ItemData>(id, (Action<ItemData>) (data => itemData = data));
        if ((UnityEngine.Object) itemData != (UnityEngine.Object) null && itemData.isDLCItem)
          return;
      }
      Player.Instance.Inventory.AddItem(id, amount, true);
    }
  }

  [Command("addrangeofitems", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void addrangeofitems(string item, int range, int amount = 1)
  {
    int id = Database.GetID(item);
    for (int index = 0; index < range; ++index)
      Player.Instance.Inventory.AddItem((id != -1 ? id : int.Parse(item)) + index, amount, true);
  }

  [Command("adddevitems", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void adddevitems()
  {
    Player.Instance.Inventory.AddItem(30003, 1, true);
    Player.Instance.Inventory.AddItem(30004, 1, true);
    Player.Instance.Inventory.AddItem(30005, 1, true);
    Player.Instance.Inventory.AddItem(30006, 1, true);
    Player.Instance.Inventory.AddItem(30007, 1, true);
  }

  [Command("addstat", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void addstat(string stat, float amount)
  {
    Player.Instance.Stats.Add((StatType) Enum.Parse(typeof (StatType), stat.RemoveWhitespace().ToLower(), true), amount);
  }

  [Command("addpermenentstatbonus", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void addpermenentstatbonus(string stat, float amount)
  {
    GameSave.CurrentCharacter.AddStatBonus((StatType) Enum.Parse(typeof (StatType), stat.RemoveWhitespace().ToLower(), true), amount);
  }

  [Command("resetpermanentstatbonuses", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void resetpermanentstatbonuses() => GameSave.CurrentCharacter.StatBonuses.Clear();

  [Command("setstat", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void setstat(string stat, float amount)
  {
    Player.Instance.Stats.Set((StatType) Enum.Parse(typeof (StatType), stat.RemoveWhitespace().ToLower(), true), amount);
  }

  [Command("getstat", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void getstat(string stat)
  {
    Debug.Log((object) Player.Instance.GetStat((StatType) Enum.Parse(typeof (StatType), stat.RemoveWhitespace().ToLower(), true)));
  }

  [Command("skipday", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skipday()
  {
    PlaySettingsManager.PlaySettings.skipEndOfDayScreen = true;
    SingletonBehaviour<DayCycle>.Instance.AddTime(1f);
    this.StartCoroutine(this.DelayInitializeScene());
  }

  private IEnumerator DelayInitializeScene()
  {
    yield return (object) null;
    yield return (object) SingletonBehaviour<ScenePortalManager>.Instance.InitializeScene();
    PlaySettingsManager.PlaySettings.skipEndOfDayScreen = false;
  }

  [Command("skipday", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skipday(int days)
  {
    PlaySettingsManager.PlaySettings.skipEndOfDayScreen = true;
    this.StartCoroutine(this.SkipDayRoutine(days));
  }

  private IEnumerator SkipDayRoutine(int days)
  {
    for (int i = 0; i < days; ++i)
    {
      SingletonBehaviour<DayCycle>.Instance.AddTime(1f);
      yield return (object) null;
      yield return (object) null;
    }
    yield return (object) SingletonBehaviour<ScenePortalManager>.Instance.InitializeScene();
    PlaySettingsManager.PlaySettings.skipEndOfDayScreen = false;
  }

  [Command("addtime", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void addtime(float time) => SingletonBehaviour<DayCycle>.Instance.AddTime(time);

  [Command("settime", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void settime(float hour)
  {
    DayCycle instance = SingletonBehaviour<DayCycle>.Instance;
    DateTime time = SingletonBehaviour<DayCycle>.Instance.Time;
    int year = time.Year;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int month = time.Month;
    time = SingletonBehaviour<DayCycle>.Instance.Time;
    int day = time.Day;
    int hour1 = Mathf.Clamp((int) hour, 6, 23);
    int minute = (int) (((double) hour - (double) (int) hour) * 60.0);
    DateTime dateTime = new DateTime(year, month, day, hour1, minute, 0, DateTimeKind.Utc);
    instance.Time = dateTime;
    SingletonBehaviour<NPCManager>.Instance.CheckForStartingNPCPaths();
  }

  [Command("pausetime", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void pausetime() => SingletonBehaviour<DayCycle>.Instance.IncrementTime = false;

  [Command("unpausetime", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void unpausetime() => SingletonBehaviour<DayCycle>.Instance.IncrementTime = true;

  [Command("setseason", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setseason(string season)
  {
    SingletonBehaviour<DayCycle>.Instance.SetSeason((Season) Enum.Parse(typeof (Season), season, true));
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCSeasonSprite();
    this.StartCoroutine(this.DelayInitializeScene());
  }

  [Command("brinestonedeepssaved", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void brinestonedeepssaved(bool isSaved)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BrinestoneDeepsSaved", isSaved);
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCSeasonSprite();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCQuestsAndCycles(true);
    this.StartCoroutine(this.DelayInitializeScene());
  }

  [Command("setday", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setday(int day)
  {
    SingletonBehaviour<DayCycle>.Instance.SetDay(day);
    this.StartCoroutine(this.DelayInitializeScene());
  }

  [Command("setdayspeed", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdayspeed(int speed)
  {
    Speed speed1 = Speed.x1;
    switch (speed)
    {
      case 0:
        speed1 = Speed.x0;
        break;
      case 1:
        speed1 = Speed.x1;
        break;
      case 10:
        speed1 = Speed.x10;
        break;
      case 100:
        speed1 = Speed.x100;
        break;
      case 1000:
        speed1 = Speed.x1000;
        break;
    }
    PlaySettingsManager.PlaySettings.DayCycleSpeed = speed1;
  }

  [Command("setbirthday", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setbirthday(string season, int day)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("BirthdaySeason", season);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BirthdayDay", day);
  }

  [Command("enabledaycycle", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void enabledaycycle(bool enable)
  {
    PlaySettingsManager.PlaySettings.enableDayCycle = enable;
  }

  [Command("teleport", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void teleport(string sceneName)
  {
    Vector2 destination;
    switch (sceneName.Trim().ToLower())
    {
      case "Tier1House0":
        destination = new Vector2(48f, 68f);
        break;
      case "forest":
        destination = new Vector2(21.67f, 7.5f);
        break;
      case "foresta":
        destination = new Vector2(284.7917f, 355.3212f);
        break;
      case "nelvari6":
        destination = new Vector2(320.3333f, 98.76098f);
        break;
      case "playerhouse1":
        destination = new Vector2(48f, 68f);
        break;
      case "portalroom":
        destination = new Vector2(23.5f, 14.14214f);
        break;
      case "shoppingcenter":
        destination = new Vector2(61.81f, 25f);
        break;
      case "throneroom":
        destination = new Vector2(21.36f, -2f);
        break;
      case "town":
        destination = new Vector2(67.41667f, 306.7076f);
        break;
      case "town1":
        destination = new Vector2(67.41667f, 306.7076f);
        break;
      case "town2":
        destination = new Vector2(67.41667f, 306.7076f);
        break;
      case "town5":
        destination = new Vector2(67.41667f, 306.7076f);
        break;
      case "wishingwell":
        destination = new Vector2(55f, 63f);
        break;
      case "withergaterooftopfarm":
        destination = new Vector2(126.125f, 83.6743f);
        break;
      default:
        destination = Vector2.zero;
        break;
    }
    SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(destination, sceneName, onLoad: (UnityAction) (() =>
    {
      if (!destination.Equals(Vector2.zero))
        return;
      ScenePortalSpot[] objectsOfType = UnityEngine.Object.FindObjectsOfType<ScenePortalSpot>();
      if (objectsOfType.Length == 0)
        return;
      float num = 0.0f;
      ScenePortalSpot scenePortalSpot1 = objectsOfType[0];
      foreach (ScenePortalSpot scenePortalSpot2 in objectsOfType)
      {
        if ((double) scenePortalSpot2.transform.position.x > (double) num)
        {
          num = scenePortalSpot2.transform.position.x;
          scenePortalSpot1 = scenePortalSpot2;
        }
      }
      BoxCollider2D component = scenePortalSpot1.GetComponent<BoxCollider2D>();
      if ((bool) (UnityEngine.Object) component)
      {
        Vector3 position = scenePortalSpot1.transform.position with
        {
          z = 0.0f
        };
        Player.Instance.SetPosition(position + ((double) component.size.x > (double) component.size.y ? Vector3.up * 2f : Vector3.left * 2f));
      }
      else
      {
        Vector3 position = scenePortalSpot1.transform.position with
        {
          z = 0.0f
        };
        Player.Instance.SetPosition(position + Vector3.up * 2f);
      }
    }));
  }

  [Command("addmoney", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void addmoney(int amount)
  {
    Player.Instance.AddMoneyAndRegisterSource(amount, 60101, 1, MoneySource.Exploration, showNotification: true);
  }

  [Command("resetmoney", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void resetmoney() => SingletonBehaviour<GameSave>.Instance.CurrentWorld.coins = 0;

  [Command("resetfoodstats", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetfoodstats()
  {
    Player.Instance.SetBaseStats();
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats = new Dictionary<int, int>();
  }

  [Command("setmaxfoodstats", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setmaxfoodstats(int amount)
  {
    try
    {
      Player.Instance.SetBaseStats();
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats = new Dictionary<int, int>();
      Player.Instance.GetStatByNumberEaten();
    }
    catch (Exception ex)
    {
      Debug.Log((object) ex);
      throw;
    }
  }

  [Command("resetalldecoration", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetalldecoration() => SingletonBehaviour<GameSave>.Instance.ResetDecorations();

  [Command("resetfarminginfo", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetfarminginfo() => SingletonBehaviour<GameSave>.Instance.ResetFarmingInfo();

  [Command("setuiactive", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setuiactive(bool active)
  {
    Wish.Utilities.FindObject(GameObject.Find("Player"), "ActionBar")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "ActionBar")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "ExpBars")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "ExpBars")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "QuestTracking")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "QuestTracking")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "QuestTracker")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "QuestTracker")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "HelpNotifications")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "HelpNotifications")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "NotificationStack")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "NotificationStack")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Manager"), "UI")?.SetActive(active);
    GameObject.Find("QuestTrackerVisibilityToggle")?.SetActive(active);
  }

  [Command("noclip", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void noclip(bool active)
  {
    Player.Instance.GetComponent<Collider2D>().isTrigger = active;
    this.no_clip = active;
  }

  [Command("godmode", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  public void godmode(bool active)
  {
    this.noclip(active);
    this.setstat("movespeed", active ? 4f : 1f);
    this.setstat("jump", active ? 1.75f : 1f);
    this.god_mode = active;
  }

  [Command("setuiactivebutactionbar", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setuiactivebutactionbar(bool active)
  {
    Wish.Utilities.FindObject(GameObject.Find("Player"), "ExpBars")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "ExpBars")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "QuestTracking")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "QuestTracking")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "HelpNotifications")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "HelpNotifications")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player"), "NotificationStack")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Player(Clone)"), "NotificationStack")?.SetActive(active);
    Wish.Utilities.FindObject(GameObject.Find("Manager"), "UI")?.SetActive(active);
    GameObject.Find("QuestTrackerVisibilityToggle")?.SetActive(active);
  }

  [Command("resetprogress", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetprogress()
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.progress = new Dictionary<int, byte[]>();
    SingletonBehaviour<GameSave>.Instance.CurrentSave.worldData.progress = new Dictionary<int, byte[]>();
    SingletonBehaviour<ScenePortalManager>.Instance.InitializeScene();
  }

  [Command("resetcharacterprogress", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetcharacterprogress(string progress)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(progress, false);
  }

  [Command("setcharacterprogress", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setcharacterprogress(string progress)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(progress, true);
  }

  [Command("unlockmines", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void unlockmines()
  {
    for (int index = 0; index < 55; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("minesUnlock" + index.ToString(), true);
    for (int index = 1; index < 5; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"minesUnlock{(index * 10).ToString()}A", true);
  }

  [Command("lockmines", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void lockmines()
  {
    for (int index = 0; index < 55; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("minesUnlock" + index.ToString(), false);
    for (int index = 1; index < 5; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld($"minesUnlock{(index * 10).ToString()}A", false);
  }

  [Command("resetworldprogress", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetworldprogress(string progress)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(progress, false);
  }

  [Command("setworldprogress", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setworldprogress(string progress)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(progress, true);
  }

  [Command("unlockteleport", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void unlockteleport(string teleport)
  {
    switch (teleport)
    {
      case "SH":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedSHTeleport", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
        break;
      case "WG":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWGTeleport", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
        break;
      case "NV":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedNVTeleport", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
        break;
      case "BSD":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedBSDTeleport", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
        break;
      case "GC":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedGCTeleport", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", true);
        break;
    }
  }

  [Command("lockteleport", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void lockteleport(string teleport)
  {
    switch (teleport)
    {
      case "SH":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedSHTeleport", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", false);
        break;
      case "WG":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWGTeleport", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", false);
        break;
      case "NV":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedNVTeleport", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", false);
        break;
      case "BSD":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedBSDTeleport", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", false);
        break;
      case "GC":
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedGCTeleport", false);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedTeleport", false);
        break;
    }
  }

  [Command("forceovernightcutscee", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void forceovernightcutscee()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ForceOvernightCutscene", true);
  }

  [Command("resetrelationships", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetrelationships()
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.relationships = new Dictionary<string, float>();
  }

  [Command("getrelationships", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void getrelationships()
  {
    foreach (KeyValuePair<string, float> relationship in SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.relationships)
      Debug.Log((object) $"{relationship.Key}: {relationship.Value.ToString()}");
  }

  [Command("setrelationship", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setrelationship(string npc, int amount)
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Relationships[npc] = (float) amount;
  }

  [Command("marryNPC", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void marryNPC(string npc)
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (!progressStringCharacter.IsNullOrWhitespace())
    {
      SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("MarriedWith", "");
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Married", false);
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + progressStringCharacter, false);
      GameSave.CurrentCharacter.Relationships[progressStringCharacter] = 40f;
      SingletonBehaviour<NPCManager>.Instance.GetRealNPC(progressStringCharacter).GenerateCycle();
    }
    NPCAI npcai;
    if (!SingletonBehaviour<NPCManager>.Instance._npcs.TryGetValue(npc, out npcai))
      return;
    this.setrelationship(npc, 100);
    npcai.MarryPlayer();
  }

  [Command("divorceNPC", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void divorceNPC(string npc)
  {
    string progressStringCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("MarriedWith");
    if (progressStringCharacter.IsNullOrWhitespace())
      return;
    SingletonBehaviour<GameSave>.Instance.SetProgressStringCharacter("MarriedWith", "");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Married", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("MarriedTo" + progressStringCharacter, false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(progressStringCharacter + "MarriedWalkPath", false);
    NPCAI realNpc = SingletonBehaviour<NPCManager>.Instance.GetRealNPC(progressStringCharacter);
    realNpc.GeneratePath();
    SingletonBehaviour<NPCManager>.Instance.StartNPCPath(realNpc);
    GameSave.CurrentCharacter.Relationships[progressStringCharacter] = 40f;
    SingletonBehaviour<NPCManager>.Instance.GetRealNPC(progressStringCharacter).GenerateCycle();
  }

  [Command("resetinventory", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetinventory() => Player.Instance.Inventory.ClearInventory();

  [Command("skipintro", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skipintro()
  {
    TrainIntroCutscene objectOfType1 = UnityEngine.Object.FindObjectOfType<TrainIntroCutscene>();
    if ((bool) (UnityEngine.Object) objectOfType1)
      objectOfType1.SkipCutScene();
    LuciaCutscene objectOfType2 = UnityEngine.Object.FindObjectOfType<LuciaCutscene>();
    if ((bool) (UnityEngine.Object) objectOfType2)
      objectOfType2.SkipCutScene();
    NewTrainIntroCutscene objectOfType3 = UnityEngine.Object.FindObjectOfType<NewTrainIntroCutscene>();
    if ((bool) (UnityEngine.Object) objectOfType3)
      objectOfType3.SkipCutScene();
    LynnsGoodbyeCutscene objectOfType4 = UnityEngine.Object.FindObjectOfType<LynnsGoodbyeCutscene>();
    if ((bool) (UnityEngine.Object) objectOfType4)
      objectOfType4.SkipCutScene();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Intro", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LuciaCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Slept", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("PlacedHouse", true);
    Player.Instance.Inventory.AddItem(30003, 1, 0, true);
    Player.Instance.Inventory.AddItem(30004, 1, 0, true);
    Player.Instance.Inventory.AddItem(30007, 1, 0, true);
    Player.Instance.Inventory.AddItem(30005, 1, 0, true);
    Player.Instance.Inventory.AddItem(30006, 1, 0, true);
    Player.Instance.Inventory.AddItem(12000, 15, 0, true);
    Player.Instance.Inventory.AddItem(10502, 1, 0, true);
    Player.Instance.AddMoneyAndRegisterSource(-200, 60101, 1, MoneySource.Exploration, showNotification: true);
    Cutscene.WithinMultipartCutscene = false;
  }

  [Command("skiptonpccycle", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skiptonpccycle(string npc, int cycle)
  {
    NPCAI npcai;
    if (!SingletonBehaviour<NPCManager>.Instance._npcs.TryGetValue(npc, out npcai))
      return;
    for (int index = 0; index < 16 /*0x10*/; ++index)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter($"{npc} Cycle {index.ToString()}", index < cycle);
    npcai.GenerateCycle(true);
  }

  [Command("skiptoworldquest", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skiptoworldquest(int breakpoint)
  {
    this.resetquests();
    if (breakpoint == 1)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection1Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection1Quest", breakpoint >= 2);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene1", breakpoint >= 2);
    if (breakpoint == 2)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection2Quest", breakpoint >= 3);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene2", breakpoint >= 3);
    if (breakpoint == 3)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection3Quest", breakpoint >= 4);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene1", breakpoint >= 4);
    if (breakpoint == 4)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection4Quest", breakpoint >= 5);
    if (breakpoint == 5)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection5Quest", breakpoint >= 6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene2", breakpoint >= 6);
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection6Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection6Quest", breakpoint >= 7);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene3", breakpoint >= 7);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", breakpoint >= 7);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CollectedGloriteCrystal", breakpoint >= 7);
    if (breakpoint == 7)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection7Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection7Quest", breakpoint >= 8);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene5", breakpoint >= 8);
    if (breakpoint != 8)
      return;
    Player.Instance.QuestList.StartQuest("TheSunDragonsProtection8Quest");
  }

  [Command("skiptoworldquestwithergate", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skiptoworldquestwithergate(int breakpoint)
  {
    this.skiptoworldquest(9);
    if (breakpoint == 1)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection8Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection8Quest", breakpoint >= 6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene1", breakpoint >= 6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene2", breakpoint >= 6);
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("ClearingTheRoad1Quest");
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("TheMysteryOfNelvari1Quest");
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("SunDragonsApprentice1Quest");
    if (breakpoint == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("NelvariTree", 0);
    if (breakpoint == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 0.ToString(), false);
    if (breakpoint == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 1.ToString(), false);
    if (breakpoint == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 2.ToString(), false);
    if (breakpoint == 6)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 3.ToString(), false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("NorthTownMonster", breakpoint >= 7);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoad1Quest", breakpoint >= 7);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene1", breakpoint >= 7);
    if (breakpoint == 7)
      Player.Instance.QuestList.StartQuest("ClearingTheRoad2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoad2Quest", breakpoint >= 8);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene2", breakpoint >= 8);
    if (breakpoint == 8)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate1Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate1Quest", breakpoint >= 9);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene1", breakpoint >= 9);
    if (breakpoint == 9)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate2Quest", breakpoint >= 10);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene2", breakpoint >= 10);
    if (breakpoint == 10)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate3Quest", breakpoint >= 11);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene3", breakpoint >= 11);
    if (breakpoint == 11)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate4Quest", breakpoint >= 12);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene4", breakpoint >= 12);
    if (breakpoint == 12)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Apartment", breakpoint >= 13);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate5Quest", breakpoint >= 13);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergateCutscene5", breakpoint >= 13);
    if (breakpoint == 13)
      Player.Instance.QuestList.StartQuest("JourneyToWithergate6Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToWithergate6Quest", breakpoint >= 14);
    if (breakpoint == 14)
      Player.Instance.QuestList.StartQuest("ConfrontingDynus1Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynus1Quest", breakpoint >= 15);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene1", breakpoint >= 15);
    if (breakpoint == 15)
      Player.Instance.QuestList.StartQuest("ConfrontingDynus2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynus2Quest", breakpoint >= 16 /*0x10*/);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene2", breakpoint >= 16 /*0x10*/);
    if (breakpoint == 16 /*0x10*/)
      Player.Instance.QuestList.StartQuest("ConfrontingDynus3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynus3Quest", breakpoint >= 17);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene3", breakpoint >= 17);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene4", breakpoint >= 17);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene5", breakpoint >= 17);
    if (breakpoint == 17)
      Player.Instance.QuestList.StartQuest("ConfrontingDynus4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynus4Quest", breakpoint >= 18);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusAltarCutscene", breakpoint >= 18);
    if (breakpoint == 18)
      Player.Instance.QuestList.StartQuest("ConfrontingDynus5Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynus5Quest", breakpoint >= 19);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusIntroCutscene", breakpoint >= 19);
    if (breakpoint != 19)
      return;
    Player.Instance.QuestList.StartQuest("ConfrontingDynus6Quest");
  }

  [Command("skiptoworldquestnelvari", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skiptoworldquestnelvari(int breakpoint)
  {
    this.resetquests();
    if (breakpoint == 0)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection1Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection1Quest", breakpoint >= 1);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene1", breakpoint >= 1);
    if (breakpoint == 1)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection2Quest", breakpoint >= 2);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("JourneyToDragonsMeetCutscene2", breakpoint >= 2);
    if (breakpoint == 2)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection3Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection3Quest", breakpoint >= 3);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene1", breakpoint >= 3);
    if (breakpoint == 3)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection4Quest", breakpoint >= 4);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene2", breakpoint >= 4);
    if (breakpoint == 4)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection4Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection3Quest", breakpoint >= 5);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene3", breakpoint >= 5);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", breakpoint >= 5);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene5", breakpoint >= 5);
    if (breakpoint == 5)
      Player.Instance.QuestList.StartQuest("TheSunDragonsProtection8Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtection8Quest", breakpoint >= 6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene1", breakpoint >= 6);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene2", breakpoint >= 6);
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("ClearingTheRoad1Quest");
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("TheMysteryOfNelvari1Quest");
    if (breakpoint == 6)
      Player.Instance.QuestList.StartQuest("SunDragonsApprentice1Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheMysteryOfNelvari1Quest", breakpoint >= 7);
    if (breakpoint == 7)
      Player.Instance.QuestList.StartQuest("TheMysteryOfNelvari2Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheMysteryOfNelvari2Quest", breakpoint >= 8);
    if (breakpoint == 8)
      Player.Instance.QuestList.StartQuest("TheMysteryOfNelvari3Quest");
    if (breakpoint <= 8)
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("NelvariTree", 0);
    if (breakpoint <= 8)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 0.ToString(), false);
    if (breakpoint <= 8)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 1.ToString(), false);
    if (breakpoint <= 8)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 2.ToString(), false);
    if (breakpoint <= 8)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompleteNelvariTree" + 3.ToString(), false);
    this.StartCoroutine(this.DelayInitializeScene());
  }

  [Command("skiptoworldepilogue", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void skiptoworldepilogue(int breakpoint)
  {
    this.resetquests();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewTrainIntroCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven2ACutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven2BCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven3Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven4Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHaven5Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("LeftHouseFirstTime", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NorthPassOpened", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Apartment", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Griffon", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charon", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedWithergate", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockedNelvari", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaInfusion", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AcceptGloriteThug", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AppeasedDynus", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("BeatDynus", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DelicateGloves", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GrapeSeeds", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SealOfSunHaven", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ANewHomeCutscene6", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusAltarCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DynusIntroCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearingTheRoadCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConfrontingDynusCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon1Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon2Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon5Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon6Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon7Cutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon8QuestComplete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("DealingWithADragon8QuestComplete", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("GloriteThugCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene6", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene7", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene8", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene9", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene10", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene11", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene12", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene13", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateCutscene14", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene6", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene7", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonCommonalityCutscene8", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonGrowthCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene6", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene7", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene8", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene9", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene10", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvariCutscene11", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ClearedDarkSigil", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeDefeated", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SnakeUseCatapault", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToRastus", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TalkedToLinus", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2A", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene2B", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene8", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene10", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorCutscene12", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorDarknessCutscene", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheKingsFavorMinosCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheSunDragonsProtectionCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene4", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TheWorldDragonCutscene5", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("TimeOfNeedCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnwelcomeWelcomingCutscene3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonPerspectiveCutscene1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NivarasLessonPerspectiveCutscene2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Charcoal", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ManaGem", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PathToNelvari3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StoneOfTongues", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest13Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest16Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest4Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NewJourneyToWithergateQuest9Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UnlockElvenForest", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("journeytodragonsmeet1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("journeyToDragonsMeet1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection1", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection2", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("theSunDragonsProtection3", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WindTunnel", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WelcomeToSunHavenQuest3Complete", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("NelvariFarm", true);
    Player.Instance.QuestList.StartQuest("ConfrontingDynus4Quest");
    Player.Instance.QuestList.CompleteQuest("ConfrontingDynus4Quest");
    Player.Instance.QuestList.StartQuest("TheWorldDragon7Quest");
    Player.Instance.QuestList.CompleteQuest("TheWorldDragon7Quest");
    Player.Instance.QuestList.AbandonQuest("TheWorldDragon8Quest");
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueStarted", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnLucia", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak1ACutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak1BCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Daybreak2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate7Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate8Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvariSummonsCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari1Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTrashCan", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari6Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvari7Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest1ACutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest1BCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest2Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest3Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest4Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvest5Cutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("AHerosHarvestTonyaFarmCutscene", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTonya", false);
    switch (breakpoint)
    {
      case 0:
        Player.Instance.QuestList.StartQuest("Daybreak1AQuest");
        break;
      case 1:
        Player.Instance.QuestList.StartQuest("Daybreak1BQuest");
        break;
      case 2:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate8Cutscene", true);
        break;
      case 3:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("PeaceWithWithergate8Cutscene", true);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FriendsToNelvariSummonsCutscene", true);
        Player.Instance.QuestList.StartQuest("FriendsToNelvari1Quest");
        break;
      case 4:
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("EpilogueSpawnTonya", true);
        Player.Instance.QuestList.StartQuest("AHerosHarvest1AQuest");
        break;
    }
    this.StartCoroutine(this.DelayInitializeScene());
  }

  [Command("addexp", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void addexp(string profession, float amount)
  {
    ProfessionType profession1 = (ProfessionType) Enum.Parse(typeof (ProfessionType), profession, true);
    Player.Instance.AddEXP(profession1, amount);
  }

  [Command("setexp", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setexp(string profession, float amount)
  {
    ProfessionType profession1 = (ProfessionType) Enum.Parse(typeof (ProfessionType), profession, true);
    Player.Instance.SetEXP(profession1, amount);
  }

  [Command("resetskills", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetskills()
  {
    foreach (ProfessionType professionType in (ProfessionType[]) Enum.GetValues(typeof (ProfessionType)))
    {
      Player.Instance.SetEXP(professionType, 0.0f);
      GameSave.CurrentCharacter.professions[professionType].nodes = new Dictionary<int, int>();
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(professionType.ToString() + "SkillPoints", 0);
    }
  }

  [Command("resetquests", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetquests()
  {
    try
    {
      GameSave.CurrentCharacter.questData = new Dictionary<string, Dictionary<string, byte[]>>();
      foreach (QuestAsset allQuest in SingletonBehaviour<QuestManager>.Instance.AllQuests)
      {
        if (SingletonBehaviour<GameSave>.Instance.TryGetProgressBoolCharacter(allQuest.name, out bool _))
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(allQuest.name, false);
      }
      foreach (string quest in Player.Instance.QuestList.questLog.Keys.ToList<string>())
        Player.Instance.QuestList.AbandonQuest(quest);
      SingletonBehaviour<QuestManager>.Instance.Initialize();
      foreach (NPCAI npcai in UnityEngine.Object.FindObjectsOfType<NPCAI>())
      {
        npcai.GenerateQuestAndCycle();
        npcai.GetDialogueTree();
      }
    }
    catch (Exception ex)
    {
      Debug.Log((object) ex);
      throw;
    }
  }

  [Command("spawnpet", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void spawnpet(string petname)
  {
    SingletonBehaviour<PetManager>.Instance.SpawnPet(petname, Player.Instance, (PetItem) null);
  }

  [Command("despawnpet", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void despawnpet() => SingletonBehaviour<PetManager>.Instance.DespawnPet(Player.Instance);

  [Command("hidePlayer", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void hidePlayer(bool isHidden)
  {
    if (isHidden)
      Player.Instance.HideGraphics();
    else
      Player.Instance.ShowGraphics();
  }

  [Command("setzoom", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setzoom(int zoomLevel)
  {
    float num;
    switch (zoomLevel)
    {
      case 1:
        num = 22.5f;
        break;
      case 2:
        num = 11.25f;
        break;
      case 3:
        num = 7.5f;
        break;
      case 4:
        num = 5.625f;
        break;
      default:
        num = 7.5f;
        break;
    }
    Player.Instance.CameraZoomLevel = num;
  }

  [Command("sethealth", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void sethealth(int health)
  {
    if ((double) health > (double) Player.Instance.GetStat(StatType.Mana))
      this.setstat(nameof (health), (float) health);
    Player.Instance.Heal((float) health - Player.Instance.Health);
  }

  [Command("setmana", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setmana(int mana)
  {
    if ((double) mana > (double) Player.Instance.GetStat(StatType.Mana))
      this.setstat(nameof (mana), (float) mana);
    Player.Instance.AddMana((float) mana - Player.Instance.Mana);
  }

  [Command("startquest", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void startquest(string questname) => Player.Instance.QuestList.StartQuest(questname);

  [Command("abandonquest", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void abandonquest(string questname) => Player.Instance.QuestList.AbandonQuest(questname);

  [Command("setbulletinboardquest", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setbulletinboardquest(string questname1, string questname2)
  {
    SingletonBehaviour<BulletinBoardManager>.Instance.GenerateSetDailyTasks(BulletinBoardType.SunHaven, questname1, questname2);
  }

  [Command("resetanimals", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetanimals() => SingletonBehaviour<NPCManager>.Instance.DeleteAnimals();

  [Command("setpreplaceddecorations", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setpreplaceddecorations()
  {
    foreach (KeyValuePair<Vector3Int, Decoration> keyValuePair in SingletonBehaviour<GameManager>.Instance.objects.ToList<KeyValuePair<Vector3Int, Decoration>>())
      SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(keyValuePair.Key);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld("MailboxesPlaced", 0);
    WorldController.SetPrePlacedDecorations();
  }

  [Command("setnpcquest", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setnpcquest(string npcName)
  {
    SingletonBehaviour<NPCManager>.Instance.GetNPC(npcName).GenerateRandomQuest(true);
  }

  [Command("sendmail", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void sendmail(string mailName)
  {
    if (!Application.isEditor)
    {
      switch (mailName)
      {
        case "CuteMountDLCMail":
          return;
        case "CutePetDLCMail":
          return;
        case "SpookyMountDLCMail":
          return;
        case "SpookyPetDLCMail":
          return;
        case "WithergateMaskMail1":
          return;
        case "SparklingSundressandArmorMail":
          return;
        case "BabyDragonMail":
          return;
        case "BabyTigerMail":
          return;
        case "GoldenRecordAndFiveCustomRecordsMail":
          return;
        case "OceanShoreDLCMail":
          return;
        case "MushyDLCMail":
          return;
        case "SeasideDLCMail":
          return;
        case "TrickOrTreatDLCMail":
          return;
        case "SpiritPetalDLCMail":
          return;
        case "RockNRollDLCMail":
          return;
        case "CyberpopDLCMail":
          return;
        case "FunkyMonkeyDLCMail":
          return;
        case "DreamyRamDLCMail":
          return;
        case "PopSensationDLCMail":
          return;
        case "StarlightDLCMail":
          return;
        case "ToyDLCMail":
          return;
        case "SnowDayDLCMail":
          return;
        case "TisTheSeasonDLCMail":
          return;
        case "SugarRushDLCMail":
          return;
        case "EmeraldEleganceDLCMail":
          return;
        case "SqueakyCleanDLCMail":
          return;
        case "FlamesAndAshesDLCMail":
          return;
        case "TeaTempleDLCMail":
          return;
        case "SnowYetiDLCMail":
          return;
      }
    }
    Player.Instance.SendMail(SingletonBehaviour<MailManager>.Instance.GetMail(mailName), true);
  }

  [Command("resetmail", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resetmail()
  {
    foreach (UnityEngine.Object @object in SingletonBehaviour<MailManager>.Instance.AllMail)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(@object.name, false);
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Mail.Clear();
  }

  [Command("resethelpnotifications", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void resethelpnotifications(string mailName)
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedWateringCan", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("UsedHoe", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("FilledUpWateringCan", false);
    UnityEngine.Object.FindObjectOfType<PlayerFarmQuestManager>()?.SendStartingNotifications();
  }

  [Command("setdaya", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdaya()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdayb", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdayb()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdayrain", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdayrain()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdaylightsnow", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdaylightsnow()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdaygloomyrain", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdaygloomyrain()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdayfoggy", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdayfoggy()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("setdaywindy", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdaywindy()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", false);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("FixPets", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void FixPets()
  {
    List<Pet> petList = new List<Pet>();
    List<Pet> list = ((IEnumerable<Pet>) UnityEngine.Object.FindObjectsOfType<Pet>()).ToList<Pet>();
    Transform transform = Player.Instance.transform;
    foreach (Pet pet in list)
    {
      if (pet.IsPetInCorrectScene)
      {
        Debug.Log((object) ("Pet is in correct scene" + pet.petItemData.Name));
        if ((double) (transform.transform.position - pet.GetComponent<Transform>().position).sqrMagnitude > 2.0)
          pet.GetComponent<Transform>().position = transform.transform.position;
      }
    }
  }

  [Command("setdayseasonalparticle", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void setdayseasonalparticle()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayA", true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("DayB", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Raining", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("LightSnow", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("GloomyRain", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Foggy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("Windy", false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SeasonalParticle", true);
    SingletonBehaviour<DayCycle>.Instance.SetRainingFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetLightSnowFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetGloomyRainFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetFoggyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetWindyFromSave();
    SingletonBehaviour<DayCycle>.Instance.SetSeasonalParticleFromSave();
    SingletonBehaviour<PlayerParticles>.Instance.Initialize();
    SingletonBehaviour<NPCManager>.Instance.GenerateNPCPaths(false);
  }

  [Command("SetCloathingGloves", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void SetCloathingGloves(string gloveName)
  {
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StyleData[(byte) 2] = gloveName;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.StyleData[(byte) 3] = gloveName;
    this._quantumConsole.LogToConsole("You may have to reload or visit the salon to test it");
  }

  [Command("TestPlaceAllDecorations", QFSW.QC.Platform.AllPlatforms, MonoTargetType.Single)]
  private void TestPlaceAllDecorations()
  {
    UnityEngine.Object.FindObjectOfType<CameraBounds>().enabled = false;
    int num = 0;
    int spawned = 0;
    HashSet<int> itemsSpawned = new HashSet<int>();
    foreach (int allDecoration in SingletonBehaviour<ItemInfoDatabase>.Instance.allDecorations)
    {
      int instanceAllItemSellInfo = allDecoration;
      int index = num;
      Database.GetData<ItemData>(instanceAllItemSellInfo, (Action<ItemData>) (data =>
      {
        if (!(data.useItem is Placeable))
          return;
        SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(new Vector3Int(index % 6 * 30, index / 6 * 30, 0), instanceAllItemSellInfo, (int) ScenePortalManager.ActiveSceneIndex, (byte[]) null, true, true, false, true, checkForOtherDecorations: false, onDecorPlaced: (Action<Decoration>) (x =>
        {
          itemsSpawned.Add(data.id);
          ++spawned;
        }));
      }));
      ++num;
    }
    DOVirtual.DelayedCall(20f, (TweenCallback) (() =>
    {
      Debug.Log((object) $"Spawned {spawned.ToString()} decorations");
      foreach (int allDecoration in SingletonBehaviour<ItemInfoDatabase>.Instance.allDecorations)
      {
        if (!itemsSpawned.Contains(allDecoration))
          Debug.Log((object) $"Missing {allDecoration}");
      }
    }));
  }
}
