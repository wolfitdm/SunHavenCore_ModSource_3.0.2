// Decompiled with JetBrains decompiler
// Type: Wish.SkillStats
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SkillStats : MonoBehaviour
{
  [SerializeField]
  private Cutscene fairyGodMotherCutscene;
  private float nearbyCropRegen;
  private float nearbyTreeRegen;
  private float nearbyEnemyDefense;
  private float lastSwordHitTimer = -999f;
  private float lastJumpTimer = -999f;
  private float lastCritTimer = -999f;
  private int nearbyEnemies;
  private bool initialized;
  private int critDamageStacks;
  private int cachedCombat9c = -1;
  private int cachedCombat3b = -1;
  private int cachedCombat2b = -1;
  private int cachedarmorGained = -1;
  private List<KeyValuePair<IDamageReceiver, int>> toBeRemovedFromHitCounts = new List<KeyValuePair<IDamageReceiver, int>>();
  private int farming10bValue;
  private int exploration8dValue;
  private int farming10dValue;
  private float playerMana = -1f;
  private float accumulatedMana;
  private static StatBuff dayStartBuff;
  private static StatBuff mineBuff;
  private Dictionary<IDamageReceiver, int> hitCounts = new Dictionary<IDamageReceiver, int>();
  private Dictionary<IDamageReceiver, int> hitStacks = new Dictionary<IDamageReceiver, int>();

  private void Awake()
  {
    if ((bool) (Object) Player.Instance)
      this.SetupEvents();
    else
      Player.OnPlayerInitializedAsOwner += new UnityAction(this.SetupEvents);
    this.fairyGodMotherCutscene.gameObject.SetActive(false);
  }

  private void Update()
  {
    if (!(bool) (Object) Player.Instance || Cutscene.Active || !(bool) (Object) SingletonBehaviour<BuffIconManager>.Instance)
      return;
    if (GameSave.Combat.GetNode("Combat9c"))
    {
      if ((double) Time.time > (double) this.lastCritTimer + 30.0)
        this.critDamageStacks = 0;
      if (this.critDamageStacks > 0)
      {
        BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(BuffType.Ferocity);
        if (this.cachedCombat9c != GameSave.Combat.GetNodeAmount("Combat9c"))
        {
          this.cachedCombat9c = GameSave.Combat.GetNodeAmount("Combat9c");
          buffIcon.buffTMP.text = this.critDamageStacks.ToString();
          buffIcon.popup.text = "Ferocity";
          buffIcon.popup.description = $"Increase critical strike damage by {(this.critDamageStacks * (1 + 2 * GameSave.Combat.GetNodeAmount("Combat9c"))).ToString()}%";
          buffIcon.timer.fillAmount = (float) (((double) Time.time - (double) this.lastCritTimer) / 30.0);
        }
      }
      else
        SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(BuffType.Ferocity);
    }
    if (GameSave.Combat.GetNode("Combat3b"))
    {
      if ((double) Time.time <= (double) this.lastJumpTimer + 2.0)
      {
        BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(BuffType.LungingStrikes);
        if (this.cachedCombat3b != GameSave.Combat.GetNodeAmount("Combat3b"))
        {
          this.cachedCombat3b = GameSave.Combat.GetNodeAmount("Combat3b");
          buffIcon.popup.text = "Lunging Strikes";
          buffIcon.popup.description = $"Increase damage dealt by swords and crossbows by {((float) GameSave.Combat.GetNodeAmount("Combat3b") * 5f).ToString()}%";
          buffIcon.timer.fillAmount = (double) Time.time > (double) this.lastJumpTimer + 1.0 ? (float) ((double) Time.time - (double) this.lastJumpTimer - 1.0) : 0.0f;
        }
      }
      else
        SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(BuffType.LungingStrikes);
    }
    if (GameSave.Combat.GetNode("Combat2b"))
    {
      if ((double) Time.time <= (double) this.lastSwordHitTimer + 6.0)
      {
        BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(BuffType.ExpertSwordsman);
        if (this.cachedCombat2b != GameSave.Combat.GetNodeAmount("Combat2b"))
        {
          this.cachedCombat2b = GameSave.Combat.GetNodeAmount("Combat2b");
          buffIcon.popup.text = "Expert Swordsman";
          buffIcon.popup.description = "Increase defense by " + (GameSave.Combat.GetNodeAmount("Combat2b") * 2).ToString();
          buffIcon.timer.fillAmount = (float) (((double) Time.time - (double) this.lastSwordHitTimer) / 6.0);
        }
      }
      else
        SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(BuffType.ExpertSwordsman);
    }
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].GetNode("Combat6d"))
    {
      if (this.nearbyEnemies > 0)
      {
        BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(BuffType.Fortified);
        int num = this.nearbyEnemies * 3;
        if (this.cachedarmorGained != num)
        {
          this.cachedarmorGained = num;
          buffIcon.buffTMP.text = num.ToString();
          buffIcon.popup.text = "Fortified";
          buffIcon.popup.description = "Increase defense by " + num.ToString();
          buffIcon.timer.fillAmount = 0.0f;
        }
      }
      else
        SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(BuffType.Fortified);
    }
    if ((bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.BrinestoneDeeps)
    {
      BuffIcon buffIcon = SingletonBehaviour<BuffIconManager>.Instance.SetBuffIcon(BuffType.DiverHelmet);
      buffIcon.popup.text = ScriptLocalization.BreathStone_Name;
      buffIcon.popup.description = ScriptLocalization.BreathStone_Description;
      buffIcon.timer.fillAmount = 1f;
    }
    else
      SingletonBehaviour<BuffIconManager>.Instance.RemoveBuffIcon(BuffType.DiverHelmet);
    this.toBeRemovedFromHitCounts.Clear();
    foreach (KeyValuePair<IDamageReceiver, int> hitCount in this.hitCounts)
    {
      if (hitCount.Key.Equals((object) null))
        this.toBeRemovedFromHitCounts.Add(hitCount);
    }
    foreach (KeyValuePair<IDamageReceiver, int> removedFromHitCount in this.toBeRemovedFromHitCounts)
      this.hitCounts.Remove(removedFromHitCount.Key);
    int nodeAmount1 = GameSave.Farming.GetNodeAmount("Farming10b");
    if (nodeAmount1 != this.farming10bValue)
    {
      Player.Instance.GetStatByNumberEaten();
      this.farming10bValue = nodeAmount1;
    }
    int nodeAmount2 = GameSave.Exploration.GetNodeAmount("Exploration8d");
    if (nodeAmount2 != this.exploration8dValue)
    {
      Player.Instance.GetRelationshipStats();
      this.exploration8dValue = nodeAmount2;
    }
    int nodeAmount3 = GameSave.Farming.GetNodeAmount("Farming10d");
    if (nodeAmount3 == this.farming10dValue)
      return;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.fairyGodMotherCutscene.Progress.progressID))
        return;
      this.fairyGodMotherCutscene.gameObject.SetActive(true);
      this.fairyGodMotherCutscene.Begin();
    }));
    this.farming10dValue = nodeAmount3;
  }

  private void LateUpdate()
  {
    if (!this.initialized || !GameSave.Mining.GetNode("Mining6c"))
      return;
    if ((double) this.playerMana == -1.0)
      this.playerMana = Player.Instance.Mana;
    if ((double) Player.Instance.Mana > (double) this.playerMana)
    {
      this.accumulatedMana += Player.Instance.Mana - this.playerMana;
      for (int index = 40 - 10 * GameSave.Mining.GetNodeAmount("Mining6c"); index > 0 && (double) this.accumulatedMana > (double) index; this.accumulatedMana -= (float) index)
        Player.Instance.AddMoneyAndRegisterSource(Mathf.RoundToInt((float) (3.0099999904632568 * (1.0 + (double) GameSave.Mining.GetNodeAmount("Mining6c") * 0.10000000149011612))), 60101, 1, MoneySource.Exploration, false);
    }
    this.playerMana = Player.Instance.Mana;
  }

  private void SetupEvents()
  {
    if (this.initialized)
      return;
    Player.Instance.onHit += new UnityAction<DamageInfo, IDamageReceiver>(this.OnHit);
    Player.Instance.onPreHit += new UnityAction<DamageInfo, IDamageReceiver>(this.OnPreHit);
    Player.Instance.OnJump += new UnityAction(this.OnJump);
    Player.onAirSkip += new UnityAction(this.OnJump);
    DayCycle.OnDayStart += new UnityAction(this.OnDayStart);
    this.initialized = true;
  }

  private void OnDestroy()
  {
    if (!this.initialized)
      return;
    if ((bool) (Object) Player.Instance)
    {
      Player.Instance.onHit -= new UnityAction<DamageInfo, IDamageReceiver>(this.OnHit);
      Player.Instance.onPreHit -= new UnityAction<DamageInfo, IDamageReceiver>(this.OnPreHit);
      Player.Instance.OnJump -= new UnityAction(this.OnJump);
    }
    DayCycle.OnDayStart -= new UnityAction(this.OnDayStart);
    Player.onAirSkip -= new UnityAction(this.OnJump);
    this.initialized = false;
  }

  private void OnJump() => this.lastJumpTimer = Time.time;

  private void OnDayStart()
  {
    SkillStats.dayStartBuff.entity = (Entity) Player.Instance;
    Player.Instance.FinishBuff(BuffType.WellRested);
    if (GameSave.Exploration.GetNode("Exploration4a"))
    {
      switch (Utilities.SeededRandomRange(DayCycle.Day + SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed, 0, 7))
      {
        case 0:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.BonusTreeDamage, 0.2f)
          };
          SkillStats.dayStartBuff.buffDescription = "Bonus 20% damage to trees.";
          break;
        case 1:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.AttackDamage, 10f)
          };
          SkillStats.dayStartBuff.buffDescription = "Increase Attack Damage by 10";
          break;
        case 2:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.FishingMinigameSpeed, 0.2f)
          };
          SkillStats.dayStartBuff.buffDescription = "20% slower slider speed while catching a fish.";
          break;
        case 3:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.MiningDamage, 0.2f)
          };
          SkillStats.dayStartBuff.buffDescription = "Bonus 20% damage to rocks.";
          break;
        case 4:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.BonusFarmingEXP, 0.15f)
          };
          SkillStats.dayStartBuff.buffDescription = "15% bonus farming experience.";
          break;
        case 5:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.ExtraForageableChance, 0.2f)
          };
          SkillStats.dayStartBuff.buffDescription = "20% bonus chance for gaining an extra forageable.";
          break;
        case 6:
          SkillStats.dayStartBuff.stats = new List<Stat>()
          {
            new Stat(StatType.Movespeed, 0.08f)
          };
          SkillStats.dayStartBuff.buffDescription = "8% bonus movement speed.";
          break;
      }
      int nodeAmount = GameSave.Exploration.GetNodeAmount("Exploration4a");
      SkillStats.dayStartBuff.duration = nodeAmount == 3 ? 1E+08f : (float) (nodeAmount * 60 * 6) / Settings.DaySpeedMultiplier;
      Player.Instance.ReceiveBuff(BuffType.WellRested, (Buff) SkillStats.dayStartBuff);
    }
    SkillStats.mineBuff.entity = (Entity) Player.Instance;
    Player.Instance.FinishBuff(BuffType.MinersLuck);
    if (!GameSave.Mining.GetNode("Mining8d"))
      return;
    int num1 = Utilities.SeededRandomRange(DayCycle.Day + SingletonBehaviour<GameSave>.Instance.CurrentWorld.seed, 0, 5);
    float num2 = (float) (0.5 + 0.5 * (double) GameSave.Mining.GetNodeAmount("Mining8d"));
    switch (num1)
    {
      case 0:
        SkillStats.mineBuff.stats = new List<Stat>()
        {
          new Stat(StatType.MiningDamage, 0.08f * num2)
        };
        SkillStats.mineBuff.buffDescription = $"Bonus {((int) (8.0 * (double) num2)).ToString()}% pickaxe damage to rocks while in the mines.";
        break;
      case 1:
        SkillStats.mineBuff.stats = new List<Stat>()
        {
          new Stat(StatType.FallDamageReduction, 0.5f * num2)
        };
        SkillStats.mineBuff.buffDescription = ((int) (50.0 * (double) num2)).ToString() + "% less damage taken from falling while in the mines.";
        break;
      case 2:
        SkillStats.mineBuff.stats = new List<Stat>()
        {
          new Stat(StatType.Jump, 0.1f * num2)
        };
        SkillStats.mineBuff.buffDescription = ((int) (10.0 * (double) num2)).ToString() + "% increased jump height while in the mines.";
        break;
      case 3:
        SkillStats.mineBuff.stats = new List<Stat>()
        {
          new Stat(StatType.MovementSpeedAfterRock, 0.12f * num2)
        };
        SkillStats.mineBuff.buffDescription = ((int) (12.0 * (double) num2)).ToString() + "% increased movement speed for 2.5 seconds after breaking a rock node while in the mines.";
        break;
      case 4:
        SkillStats.mineBuff.stats = new List<Stat>()
        {
          new Stat(StatType.AttackDamage, 6f * num2)
        };
        SkillStats.mineBuff.buffDescription = ((int) (6.0 * (double) num2)).ToString() + " bonus attack damage while in the mines.";
        break;
    }
    SkillStats.mineBuff.duration = 1E+08f;
    Player.Instance.ReceiveBuff(BuffType.MinersLuck, (Buff) SkillStats.mineBuff);
  }

  private void OnPreHit(DamageInfo damageInfo, IDamageReceiver damageReceiver)
  {
    if (damageInfo.weaponType == WeaponType.Sword && GameSave.Combat.GetNode("Combat10b"))
    {
      if (this.hitCounts.ContainsKey(damageReceiver))
        this.hitCounts[damageReceiver]++;
      else
        this.hitCounts[damageReceiver] = 0;
      this.hitCounts[damageReceiver] = Mathf.Clamp(this.hitCounts[damageReceiver], 0, 5);
      damageInfo.damage += (float) (GameSave.Combat.GetNodeAmount("Combat10b", 2) * this.hitCounts[damageReceiver]);
    }
    if (damageInfo.weaponType == WeaponType.Crossbow && GameSave.Combat.GetNode("Combat10c"))
    {
      if (this.hitStacks.ContainsKey(damageReceiver))
        this.hitStacks[damageReceiver]++;
      else
        this.hitStacks[damageReceiver] = 0;
      if (this.hitStacks[damageReceiver] >= 6)
      {
        damageReceiver.ReceiveDamage(new DamageInfo()
        {
          canReflect = false,
          crit = false,
          damage = (float) (10 + 5 * GameSave.Combat.GetNodeAmount("Combat10c")),
          damageType = DamageType.Player,
          dodge = false,
          hitPoint = damageInfo.hitPoint,
          hitType = HitType.Normal,
          knockBack = 0.0f
        });
        this.hitStacks[damageReceiver] = 0;
      }
    }
    if (damageInfo.weaponType != WeaponType.Crossbow || !GameSave.Combat.GetNode("Combat3c"))
      return;
    damageInfo.damage += (float) (GameSave.Combat.GetNodeAmount("Combat3c") - 1);
  }

  private void OnHit(DamageInfo damageInfo, IDamageReceiver damageReceiver)
  {
    if (damageInfo.weaponType == WeaponType.Sword)
      this.lastSwordHitTimer = Time.time;
    if (damageInfo.crit)
    {
      this.lastCritTimer = Time.time;
      this.critDamageStacks = Mathf.Clamp(this.critDamageStacks + 1, 0, 6);
    }
    if (!GameSave.Combat.GetNode("Combat5b"))
      return;
    DOVirtual.DelayedCall(0.12f, (TweenCallback) (() =>
    {
      if (damageReceiver.Equals((object) null))
        return;
      DamageInfo damageInfo1 = damageInfo;
      if (damageInfo.weaponType == WeaponType.Sword)
        damageInfo1.damage *= (float) (0.059999998658895493 + (double) GameSave.Combat.GetNodeAmount("Combat5b") * 0.039999999105930328);
      else
        damageInfo1.damage *= (float) (0.029999999329447746 + (double) GameSave.Combat.GetNodeAmount("Combat5b") * 0.019999999552965164);
      damageInfo1.knockBack = 0.0f;
      damageInfo1.trueDamage = true;
      damageReceiver.ReceiveDamage(damageInfo1);
    }));
  }

  public float GetStat(StatType stat, float currentAmount)
  {
    float stat1 = 0.0f;
    switch (stat)
    {
      case StatType.Mana:
        if (GameSave.Combat.GetNode("Combat6a"))
          stat1 += (float) (((double) currentAmount + (double) stat1) * 0.019999999552965164) * (float) GameSave.Combat.GetNodeAmount("Combat6a");
        if (GameSave.Combat.GetNode("Combat4a"))
        {
          stat1 += (float) (5.0 + 5.0 * (double) GameSave.Combat.GetNodeAmount("Combat4a"));
          break;
        }
        break;
      case StatType.AttackSpeed:
        if (GameSave.Combat.GetNode("Combat1b"))
        {
          stat1 += 0.04f;
          break;
        }
        break;
      case StatType.HealthRegen:
        if (GameSave.Combat.GetNode("Combat2d"))
        {
          stat1 += (float) (0.05000000074505806 + 0.05000000074505806 * (double) GameSave.Combat.GetNodeAmount("Combat2d"));
          break;
        }
        break;
      case StatType.ManaRegen:
        if (GameSave.Exploration.GetNode("Exploration7a") && (bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && (SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Forest || SceneSettingsManager.Instance.GetCurrentSceneSettings.townType == TownType.Nelvari))
          stat1 += (float) GameSave.Exploration.GetNodeAmount("Exploration7a") * 0.1f;
        if (GameSave.Farming.GetNode("Farming9a") && (bool) (Object) SceneSettingsManager.Instance.GetCurrentSceneSettings && SceneSettingsManager.Instance.GetCurrentSceneSettings.mapType == MapType.Farm)
        {
          stat1 += (float) (0.05000000074505806 + (double) GameSave.Farming.GetNodeAmount("Farming9a") * 0.05000000074505806);
          break;
        }
        break;
      case StatType.Movespeed:
        if (GameSave.Exploration.GetNode("Exploration2a"))
          stat1 += (float) (0.019999999552965164 + 0.019999999552965164 * (double) GameSave.Exploration.GetNodeAmount("Exploration2a"));
        if (Player.Instance.Mounted && GameSave.Exploration.GetNode("Exploration8a"))
          stat1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Exploration.GetNodeAmount("Exploration8a"));
        if ((Object) Player.Instance.PlayerPet != (Object) null && GameSave.Farming.GetNode("Farming7d"))
          stat1 += (float) (0.019999999552965164 * (double) GameSave.Farming.GetNodeAmount("Farming7d") - 0.0099999997764825821);
        if (GameSave.Exploration.GetNode("Exploration5a") && SingletonBehaviour<TileManager>.Instance.GetTileInfo(Player.Instance.Position) != TileInfo.Blank)
          stat1 += (float) (0.05000000074505806 + 0.05000000074505806 * (double) GameSave.Exploration.GetNodeAmount("Exploration5a"));
        if (GameSave.Exploration.GetNode("Exploration6a") && (double) Time.time < (double) Player.Instance.lastPickupTime + 4.5)
          stat1 += 0.1f * (float) GameSave.Exploration.GetNodeAmount("Exploration6a");
        if ((double) Time.time < (double) Player.Instance.lastPickaxeTime + 2.5)
          stat1 += Player.Instance.MiningStats.GetStat(StatType.MovementSpeedAfterRock);
        SceneSettings sceneSettings1;
        if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings1) && sceneSettings1.townType == TownType.BrinestoneDeeps)
        {
          stat1 -= 0.22f;
          break;
        }
        break;
      case StatType.Jump:
        stat1 += 0.08f * (float) GameSave.Exploration.GetNodeAmount("Exploration3a");
        SceneSettings sceneSettings2;
        if (SceneSettingsManager.Instance.sceneDictionary.TryGetValue((int) ScenePortalManager.ActiveSceneIndex, out sceneSettings2) && sceneSettings2.townType == TownType.BrinestoneDeeps)
        {
          stat1 += 1.1f;
          break;
        }
        break;
      case StatType.SpellDamage:
        if (GameSave.Combat.GetNode("Combat2a"))
        {
          stat1 += Mathf.Min(40f, (float) ((0.5 + 0.5 * (double) GameSave.Combat.GetNodeAmount("Combat2a")) * (double) Player.Instance.MaxMana / 10.0));
          break;
        }
        break;
      case StatType.MeleeLifesteal:
        if (GameSave.Combat.GetNode("Combat7b"))
        {
          stat1 += (float) (2 * GameSave.Combat.GetNodeAmount("Combat7b"));
          break;
        }
        break;
      case StatType.RangedLifeSteal:
        if (GameSave.Combat.GetNode("Combat7b"))
        {
          stat1 += (float) GameSave.Combat.GetNodeAmount("Combat7b");
          break;
        }
        break;
      case StatType.Crit:
        if (GameSave.Combat.GetNode("Combat7c"))
        {
          stat1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Combat.GetNodeAmount("Combat7c"));
          break;
        }
        break;
      case StatType.DamageReduction:
        if (GameSave.Combat.GetNode("Combat3d"))
        {
          stat1 += 0.06f * (float) GameSave.Combat.GetNodeAmount("Combat3d");
          break;
        }
        break;
      case StatType.Defense:
        if (GameSave.Combat.GetNode("Combat2b") && (double) Time.time <= (double) this.lastSwordHitTimer + 6.0)
          stat1 += (float) (2 * GameSave.Combat.GetNodeAmount("Combat2b"));
        if (GameSave.Combat.GetNode("Combat1d"))
          stat1 += 2f * (float) GameSave.Combat.GetNodeAmount("Combat1d");
        if (GameSave.Combat.GetNode("Combat6d"))
        {
          float num = stat1 + 3f;
          if (Time.frameCount % 60 == 30)
          {
            this.nearbyEnemies = 0;
            HashSet<EnemyAI> enemyAiSet = new HashSet<EnemyAI>();
            foreach (RaycastHit2D raycastHit2D in Physics2D.CircleCastAll((Vector2) Player.Instance.transform.position, 3.75f, Vector2.zero))
            {
              EnemyAI component = raycastHit2D.transform.GetComponent<EnemyAI>();
              if ((Object) component != (Object) null && !(component is NPCAI) && !enemyAiSet.Contains(component))
              {
                ++this.nearbyEnemies;
                enemyAiSet.Add(component);
              }
            }
            this.nearbyEnemyDefense = (float) (this.nearbyEnemies * GameSave.Combat.GetNodeAmount("Combat6d"));
          }
          stat1 = num + this.nearbyEnemyDefense;
          break;
        }
        break;
      case StatType.FlatDamage:
        if (GameSave.Combat.GetNode("Combat1c"))
          stat1 += 1f * (float) GameSave.Combat.GetNodeAmount("Combat1c");
        if (GameSave.Combat.GetNode("Combat8c"))
        {
          stat1 += 1f + (float) (2 * GameSave.Combat.GetNodeAmount("Combat8c", 2));
          break;
        }
        break;
      case StatType.MoneyPerDay:
        if (GameSave.Mining.GetNode("Mining1c"))
        {
          stat1 += (float) (40 * GameSave.Mining.GetNodeAmount("Mining1c")) * (float) (1.0 + (double) GameSave.Mining.GetNodeAmount("Mining8c") * 0.10000000149011612);
          break;
        }
        break;
      case StatType.Accuracy:
        if (GameSave.Combat.GetNode("Combat7c"))
        {
          stat1 += (float) (0.05000000074505806 + 0.05000000074505806 * (double) GameSave.Combat.GetNodeAmount("Combat7c"));
          break;
        }
        break;
      case StatType.GoldPerCraft:
        if (GameSave.Mining.GetNode("Mining2c"))
        {
          stat1 += (float) (2 + 2 * GameSave.Mining.GetNodeAmount("Mining2c")) * (float) (1.0 + (double) GameSave.Mining.GetNodeAmount("Mining8c") * 0.10000000149011612);
          break;
        }
        break;
      case StatType.MiningCrit:
        if (GameSave.Mining.GetNode("Mining9a"))
        {
          stat1 += 0.05f * (float) GameSave.Mining.GetNodeAmount("Mining9a");
          break;
        }
        break;
      case StatType.WoodcuttingCrit:
        if (GameSave.Exploration.GetNode("Exploration6b"))
        {
          stat1 += 0.05f * (float) GameSave.Exploration.GetNodeAmount("Exploration6b");
          break;
        }
        break;
      case StatType.SwordPower:
        if (GameSave.Combat.GetNode("Combat2b"))
          stat1 += 0.05f * (float) GameSave.Combat.GetNodeAmount("Combat2b");
        if (GameSave.Combat.GetNode("Combat3b") && (double) Time.time <= (double) this.lastJumpTimer + 2.0)
        {
          stat1 += (float) GameSave.Combat.GetNodeAmount("Combat3b") * 0.05f;
          break;
        }
        break;
      case StatType.CrossbowPower:
        if (GameSave.Combat.GetNode("Combat3b") && (double) Time.time <= (double) this.lastJumpTimer + 2.0)
          stat1 += (float) GameSave.Combat.GetNodeAmount("Combat3b") * 0.05f;
        if (GameSave.CurrentCharacter.race == (byte) 1)
        {
          stat1 += 0.15f;
          break;
        }
        break;
      case StatType.CritDamage:
        if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].GetNode("Combat9c"))
        {
          stat1 += (float) (0.0099999997764825821 + 0.019999999552965164 * (double) GameSave.Combat.GetNodeAmount("Combat9c")) * (float) this.critDamageStacks;
          break;
        }
        break;
      case StatType.Dodge:
        stat1 += 0.05f * (float) GameSave.Combat.GetNodeAmount("Combat7d");
        break;
      case StatType.MiningDamage:
        if (GameSave.Mining.GetNode("Mining2a"))
        {
          stat1 += 0.05f * (float) GameSave.Mining.GetNodeAmount("Mining2a");
          break;
        }
        break;
      case StatType.SpellAttackSpeed:
        if (GameSave.Combat.GetNode("Combat8a"))
        {
          stat1 += (float) (0.05000000074505806 + 0.05000000074505806 * (double) GameSave.Combat.GetNodeAmount("Combat8a"));
          break;
        }
        break;
      case StatType.Power:
        if (GameSave.Combat.GetNode("Combat8b"))
          stat1 += Mathf.Lerp(0.1f, 0.0f, (float) (((double) Player.Instance.HealthPercentage - 0.30000001192092896) / 0.699999988079071)) * (float) GameSave.Combat.GetNodeAmount("Combat8b");
        if (GameSave.Mining.GetNode("Mining2d") && (bool) (Object) MineGenerator2.Instance)
          stat1 += (float) (0.05000000074505806 + (double) GameSave.Combat.GetNodeAmount("Mining2d") * 0.05000000074505806);
        if (Player.Instance.PlayerInventory.SetOfArmorEquiped && GameSave.Mining.GetNode("Mining10b"))
        {
          stat1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Mining.GetNodeAmount("Mining10b"));
          break;
        }
        break;
      case StatType.WoodcuttingDamage:
        if (GameSave.Exploration.GetNode("Exploration1b"))
        {
          stat1 += 0.05f * (float) GameSave.Exploration.GetNodeAmount("Exploration1b");
          break;
        }
        break;
      case StatType.CommunityTokenPerDay:
        if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("PenPalQuill"))
        {
          stat1 += 2f;
          break;
        }
        break;
      case StatType.FishingWinArea:
        if (GameSave.CurrentCharacter.race == (byte) 3)
        {
          stat1 += 0.25f;
          break;
        }
        break;
      case StatType.ManaPerCraft:
        if (GameSave.Farming.GetNode("Farming10c"))
        {
          stat1 += (float) GameSave.Farming.GetNodeAmount("Farming10c");
          break;
        }
        break;
    }
    return stat1;
  }

  static SkillStats()
  {
    StatBuff statBuff1 = new StatBuff();
    statBuff1.entity = (Entity) Player.Instance;
    statBuff1.duration = 6000000f;
    statBuff1.buffType = BuffType.WellRested;
    statBuff1.buffName = "Well Rested";
    statBuff1.buffDescription = "Gives exp over time";
    SkillStats.dayStartBuff = statBuff1;
    StatBuff statBuff2 = new StatBuff();
    statBuff2.entity = (Entity) Player.Instance;
    statBuff2.duration = 6000000f;
    statBuff2.buffType = BuffType.MinersLuck;
    statBuff2.buffName = "Miner's Luck";
    statBuff2.buffDescription = "Gives exp over time";
    statBuff2.miningOnly = true;
    SkillStats.mineBuff = statBuff2;
  }
}
