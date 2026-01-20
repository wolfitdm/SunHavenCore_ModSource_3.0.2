// Decompiled with JetBrains decompiler
// Type: Wish.Stat
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Text.RegularExpressions;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
[Serializable]
public struct Stat(StatType statType, float value)
{
  [Index(0)]
  public StatType statType = statType;
  [Index(1)]
  public float value = value;

  public override string ToString()
  {
    string str1 = "";
    string str2;
    switch (this.statType)
    {
      case StatType.Health:
        str2 = $"{str1} <sprite=\"max_health_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.Health}\n";
        break;
      case StatType.Mana:
        str2 = $"{str1} <sprite=\"max_mana_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.Mana}\n";
        break;
      case StatType.AttackDamage:
        str2 = $"{str1} <sprite=\"attack_damage_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.Stats_AttackDamage}\n";
        break;
      case StatType.AttackSpeed:
        str2 = $"{str1} <sprite=\"attack_speed_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.AttackSpeed}\n";
        break;
      case StatType.HealthRegen:
        str2 = $"{str1} <sprite=\"health_regen_icon\" index=0> {$"{this.value:0.00}"} {ScriptLocalization.HPSec}\n";
        break;
      case StatType.ManaRegen:
        str2 = $"{str1} <sprite=\"mana_regen_icon\" index=0> {$"{this.value:0.00}"} {ScriptLocalization.ManaSec}\n";
        break;
      case StatType.Movespeed:
        str2 = $"{str1} <sprite=\"movement_speed_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Movespeed}\n";
        break;
      case StatType.Jump:
        str2 = $"{str1} <sprite=\"jump_height_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_JumpHeight}\n";
        break;
      case StatType.SpellDamage:
        str2 = $"{str1} <sprite=\"magic_damage_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.Stats_SpellDamage}\n";
        break;
      case StatType.MeleeLifesteal:
        str2 = $"{str1}{Mathf.RoundToInt(this.value).ToString()}% {ScriptLocalization.Lifesteal}\n";
        break;
      case StatType.Crit:
        str2 = $"{str1} <sprite=\"attack_damage_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_CriticalChance}\n";
        break;
      case StatType.DamageReduction:
        str2 = $"{str1} <sprite=\"max_defense_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.DamageReduction}\n";
        break;
      case StatType.GoldGain:
        str2 = $"{str1}{Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.IncreaseGoldOrbsTickets}\n";
        break;
      case StatType.FishingSkill:
        str2 = $"{str1} <sprite=\"fishing_bonus_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.FishingSkill}\n";
        break;
      case StatType.MiningSkill:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.MiningSkill}\n";
        break;
      case StatType.ExplorationSkill:
        str2 = $"{str1} <sprite=\"exploration_bonus_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.WoodcuttingSkill}\n";
        break;
      case StatType.Defense:
        str2 = $"{str1} <sprite=\"max_defense_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.Stats_Defense}\n";
        break;
      case StatType.FlatDamage:
        str2 = $"{str1} <sprite=\"flat_damage_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.DamageToAllAttacks}\n";
        break;
      case StatType.RomanceBonus:
        str2 = $"{str1} <sprite=\"romance_bonus_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.RomanceBonus}\n";
        break;
      case StatType.MoneyPerDay:
        str2 = $"{str1} <sprite=\"gold_per_day_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.GoldPerDay}\n";
        break;
      case StatType.BonusCombatEXP:
        str2 = $"{str1} <sprite=\"combat_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BonusCombatEXP}\n";
        break;
      case StatType.BonusFishingEXP:
        str2 = $"{str1} <sprite=\"fishing_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BonusFishingEXP}\n";
        break;
      case StatType.BonusMiningEXP:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BonusMiningEXP}\n";
        break;
      case StatType.BonusCraftingEXP:
        str2 = $"{str1}{Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.BonusCraftingEXP}\n";
        break;
      case StatType.BonusFarmingEXP:
        str2 = $"{str1} <sprite=\"farming_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BonusFarmingEXP}\n";
        break;
      case StatType.StunChance:
        str2 = $"{str1}{Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.ChanceToSun}\n";
        break;
      case StatType.Accuracy:
        str2 = $"{str1} <sprite=\"accuracy_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_Accuracy}\n";
        break;
      case StatType.FarmingSkill:
        str2 = $"{str1} <sprite=\"farming_bonus_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.FarmingSkill}\n";
        break;
      case StatType.GoldPerCraft:
        str2 = $"{str1} <sprite=\"gold_per_day_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.GoldPerCraft}\n";
        break;
      case StatType.SmithingSkill:
        str2 = $"{str1}{Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.SmithingSkill}\n";
        break;
      case StatType.BonusExperience:
        str2 = $"{str1}{Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BonusExperience}\n";
        break;
      case StatType.Dodge:
        str2 = $"{str1} <sprite=\"movement_speed_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.DodgeChance}\n";
        break;
      case StatType.FreeAirSkipChance:
        str2 = $"{str1}{Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.ChanceForAirskip}\n";
        break;
      case StatType.FishingMinigameSpeed:
        str2 = $"{str1} <sprite=\"fishing_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_ReducedFishingMinigameSpeed}\n";
        break;
      case StatType.EnemyGoldDrop:
        str2 = $"{str1} <sprite=\"combat_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.IncreaseMonsterGold}\n";
        break;
      case StatType.ExtraForageableChance:
        str2 = $"{str1} <sprite=\"exploration_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.ChanceForExtraForageable}\n";
        break;
      case StatType.MiningDamage:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_MiningDamage}\n";
        break;
      case StatType.FruitManaRestore:
        str2 = $"{str1}{Regex.Replace(ScriptLocalization.EatingFruitMana, "1111", Mathf.RoundToInt(this.value).ToString())}\n";
        break;
      case StatType.WoodcuttingDamage:
        str2 = $"{str1} <sprite=\"exploration_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_WoodcuttingDamage}\n";
        break;
      case StatType.TicketsPerDay:
        str2 = $"{str1} <sprite=\"ticket_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.TicketsPerDay}\n";
        break;
      case StatType.TripleGoldChance:
        str2 = $"{str1} <sprite=\"combat_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.TripleGoldChance}\n";
        break;
      case StatType.PickupRange:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.ExtraPickupRange}\n";
        break;
      case StatType.ExtraCropChance:
        str2 = $"{str1} <sprite=\"farming_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.ChanceForExtraCrop}\n";
        break;
      case StatType.FishingWinArea:
        str2 = $"{str1} <sprite=\"fishing_bonus_icon\" index=0> {Regex.Replace(ScriptLocalization.WinAreaLarger, "1111", Mathf.RoundToInt(this.value * 100f).ToString())}\n";
        break;
      case StatType.FishingSweetSpotArea:
        str2 = $"{str1} <sprite=\"fishing_bonus_icon\" index=0> {Regex.Replace(ScriptLocalization.SweetSpotLarger, "1111", Mathf.RoundToInt(this.value * 100f).ToString())}\n";
        break;
      case StatType.BlackGemDropChance:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.BlackRockGemChance}\n";
        break;
      case StatType.CraftingSpeed:
        str2 = $"{str1} {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.IncreasedCraftingSpeed}\n";
        break;
      case StatType.MiningDamageWithergate:
        str2 = $"{str1} <sprite=\"mining_bonus_icon\" index=0> {Mathf.RoundToInt(this.value * 100f).ToString()}% {ScriptLocalization.Stats_WithergateMiningDamage}\n";
        break;
      case StatType.OrbsPerDay:
        str2 = $"{str1} <sprite=\"orb_icon\" index=0> {Mathf.RoundToInt(this.value).ToString()} {ScriptLocalization.OrbsPerDay}\n";
        break;
      default:
        str2 = $"{str1}{Mathf.RoundToInt(this.value).ToString()} MISSING STAT NAME\n";
        break;
    }
    return str2;
  }

  public static Stat operator *(Stat stat, float c) => new Stat(stat.statType, stat.value * c);

  public static Stat operator +(Stat stat1, Stat stat2)
  {
    return new Stat(stat1.statType, stat1.value + stat2.value);
  }

  public static string GetStatString(StatType statType)
  {
    switch (statType)
    {
      case StatType.Health:
        return " <sprite=\"max_health_icon\" index=0>";
      case StatType.Mana:
        return " <sprite=\"max_mana_icon\" index=0>";
      case StatType.AttackDamage:
        return " <sprite=\"attack_damage_icon\" index=0>";
      case StatType.AttackSpeed:
        return " <sprite=\"attack_speed_icon\" index=0>";
      case StatType.HealthRegen:
        return " <sprite=\"health_regen_icon\" index=0>";
      case StatType.ManaRegen:
        return " <sprite=\"mana_regen_icon\" index=0>";
      case StatType.Movespeed:
        return " <sprite=\"movement_speed_icon\" index=0>";
      case StatType.SpellDamage:
        return " <sprite=\"magic_damage_icon\" index=0>";
      case StatType.Defense:
        return " <sprite=\"max_defense_icon\" index=0>";
      case StatType.MoneyPerDay:
        return " <sprite=\"gold_per_day_icon\" index=0>";
      case StatType.BonusCombatEXP:
        return "Bonus Combat EXP";
      case StatType.CritDamage:
        return "Crit Damage";
      case StatType.TicketsPerDay:
        return " <sprite=\"gold_per_day_icon\" index=0>";
      case StatType.OrbsPerDay:
        return " <sprite=\"gold_per_day_icon\" index=0>";
      default:
        return statType.ToString();
    }
  }
}
