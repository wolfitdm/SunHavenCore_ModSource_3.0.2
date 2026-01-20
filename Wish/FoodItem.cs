// Decompiled with JetBrains decompiler
// Type: Wish.FoodItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using MemoryPack;
using MemoryPack.Formatters;
using PSS;
using System;
using System.Buffers;
using System.Text.RegularExpressions;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
[Serializable]
public class FoodItem : Item, IMemoryPackable<FoodItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Food;

  public override int ID() => this.id;

  public override void GetToolTip(
  #nullable disable
  Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<FoodData>(this.id, (Action<FoodData>) (foodData =>
    {
      string str1 = this.Leftovers ? "<i>(Leftovers)</i>\n" : "";
      string str2 = foodData.FormattedDescription + "\n<line-height=70%>";
      bool flag1 = SingletonBehaviour<GameSave>.Instance.CurrentSave != null;
      int num1;
      int num2 = flag1 ? (foodData.foodStat.increase == StatIncrease.None || !SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.foodStats.TryGetValue(this.id, out num1) ? 0 : num1) : 0;
      string str3;
      if (num2 <= 0)
        str3 = "";
      else
        str3 = $"({num2.ToString()} {ScriptLocalization.Eaten})\n";
      string str4 = str3;
      bool flag2 = false;
      float mana = (float) foodData.mana;
      if (flag1 && foodData.isMeal && GameSave.Farming.GetNode("Farming7b"))
        mana += (float) (GameSave.Farming.GetNodeAmount("Farming7b") * 5);
      if (foodData.health > 0)
      {
        str2 = $"{str2} <sprite=\"restore_health_icon\" index=0> <size=90%>{foodData.health.ToString()}</size> {ScriptLocalization.Health}{((double) mana > 0.0 ? "\n" : "")}";
        flag2 = true;
      }
      if ((double) mana > 0.0)
      {
        str2 = $"{str2} <sprite=\"restore_mana_icon\" index=0> <size=90%>{mana.ToString()}</size> {ScriptLocalization.Mana}";
        flag2 = true;
      }
      if (flag2)
        str2 += "<line-height=80%>\n</line-height>";
      int nodeAmount = flag1 ? GameSave.Farming.GetNodeAmount("Farming4c") : 0;
      float num3 = (float) (1.0 + (nodeAmount == 0 ? 0.0 : 0.10000000149011612 + (double) nodeAmount * 0.10000000149011612));
      if (foodData.exps != null && foodData.exps.Count > 0)
      {
        foreach (ProfessionEXP exp in foodData.exps)
        {
          if ((double) exp.amount > 0.0)
          {
            string professionIcon = FoodItem.GetProfessionIcon(exp);
            str2 = $"{str2}{professionIcon} <size=90%>{$"{(ValueType) (float) ((double) exp.amount * (double) num3):0}"}</size> {exp.profession.ToString()} EXP\n";
          }
        }
      }
      if (foodData.maxStats != null && foodData.maxStats.Count > 0)
      {
        foreach (Stat maxStat in foodData.maxStats)
        {
          if ((double) maxStat.value > 0.0)
          {
            string replacement = maxStat.value.ToString();
            switch (maxStat.statType)
            {
              case StatType.Movespeed:
                replacement = $"{(ValueType) (float) ((double) maxStat.value * 100.0):0.0}" + "%";
                break;
              case StatType.FishingMinigameSpeed:
              case StatType.MiningDamage:
              case StatType.WoodcuttingDamage:
              case StatType.MiningDamageWithergate:
                replacement = $"{(ValueType) (float) ((double) maxStat.value * 100.0):0}" + "%";
                break;
            }
            string str5 = Regex.Replace(Regex.Replace(ScriptLocalization.ProvidesStatPermanently, "1111", replacement), "2222", this.MaxStatString(maxStat.statType));
            str2 = $"{str2}<color=#BBEAFF>{str5}</color>\n";
          }
        }
      }
      string str6 = str2 + "</line-height>";
      if (foodData.foodStat.increase != StatIncrease.None)
      {
        string str7 = Regex.Replace(Regex.Replace(ScriptLocalization.FoodStatProvide, "1111", this.StatIncreaseString(foodData.foodStat.increase)), "2222", this.MaxStatString(foodData.foodStat.stat));
        str6 = $"{str6}<line-height=65%><color=#BBEAFF>{str7}</color></line-height>\n";
      }
      int input1 = this.SellPrice(amount);
      int input2 = this.TicketSellPrice(amount);
      int input3 = this.OrbSellPrice(amount);
      string str8 = (double) input2 <= 0.5 ? ((double) input3 <= 0.5 ? $"{ScriptLocalization.Tooltips_SellPrice}: {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>" : $"{ScriptLocalization.Tooltips_SellPrice}: {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>") : $"{ScriptLocalization.Tooltips_SellPrice}: {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
      tooltip.SetText(foodData.FormattedTooltipName, $"{str1}{str6}{str4}<line-height=10%>\n</line-height>{str8}", 60);
    }));
  }

  private static string GetProfessionIcon(ProfessionEXP professionExp)
  {
    string professionIcon = "";
    switch (professionExp.profession)
    {
      case ProfessionType.Combat:
        professionIcon = " <sprite=\"combat_bonus_icon\" index=0>";
        break;
      case ProfessionType.Farming:
        professionIcon = " <sprite=\"farming_bonus_icon\" index=0>";
        break;
      case ProfessionType.Fishing:
        professionIcon = " <sprite=\"fishing_bonus_icon\" index=0>";
        break;
      case ProfessionType.Mining:
        professionIcon = " <sprite=\"mining_bonus_icon\" index=0>";
        break;
      case ProfessionType.Exploration:
        professionIcon = " <sprite=\"exploration_bonus_icon\" index=0>";
        break;
    }
    return professionIcon;
  }

  public string StatIncreaseString(StatIncrease increase)
  {
    switch (increase)
    {
      case StatIncrease.Small:
        return ScriptLocalization.Small;
      case StatIncrease.Moderate:
        return ScriptLocalization.Moderate;
      case StatIncrease.Large:
        return ScriptLocalization.Large;
      case StatIncrease.Huge:
        return ScriptLocalization.Huge;
      default:
        return ScriptLocalization.VerySmall;
    }
  }

  public string MaxStatString(StatType stat)
  {
    switch (stat)
    {
      case StatType.Health:
        return $" <sprite=\"max_health_icon\" index=0> <color=#FFC332>{ScriptLocalization.Health}</color>";
      case StatType.Mana:
        return $" <sprite=\"max_mana_icon\" index=0> <color=#FFC332>{ScriptLocalization.Mana}</color>";
      case StatType.AttackDamage:
        return $" <sprite=\"attack_damage_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_AttackDamage}</color>";
      case StatType.HealthRegen:
        return $" <sprite=\"health_regen_icon\" index=0> <color=#FFC332>{ScriptLocalization.UI_Stats_HPRegen}</color>";
      case StatType.ManaRegen:
        return $" <sprite=\"mana_regen_icon\" index=0> <color=#FFC332>{ScriptLocalization.UI_Stats_ManaRegen}</color>";
      case StatType.Movespeed:
        return $" <sprite=\"movement_speed_icon\" index=0> <color=#FFC332> {ScriptLocalization.Stats_MovementSpeed} </color>";
      case StatType.SpellDamage:
        return $" <sprite=\"magic_damage_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_SpellDamage}</color>";
      case StatType.Crit:
        return $" <sprite=\"attack_damage_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_CriticalChance}</color>";
      case StatType.FishingSkill:
        return $" <sprite=\"fishing_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.FishingSkill}</color>";
      case StatType.MiningSkill:
        return $" <sprite=\"mining_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.MiningSkill}</color>";
      case StatType.ExplorationSkill:
        return $" <sprite=\"exploration_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.WoodcuttingSkill}</color>";
      case StatType.Defense:
        return $" <sprite=\"max_defense_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_Defense}</color>";
      case StatType.FarmingSkill:
        return $" <sprite=\"farming_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.FarmingSkill}</color>";
      case StatType.SmithingSkill:
        return $" <sprite=\"mining_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.SmithingSkill}</color>";
      case StatType.FishingMinigameSpeed:
        return $" <sprite=\"fishing_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_ReducedFishingMinigameSpeed}</color>";
      case StatType.MiningDamage:
        return $" <sprite=\"mining_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_MiningDamage}</color>";
      case StatType.WoodcuttingDamage:
        return $" <sprite=\"exploration_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_WoodcuttingDamage}</color>";
      case StatType.MiningDamageWithergate:
        return $" <sprite=\"mining_bonus_icon\" index=0> <color=#FFC332>{ScriptLocalization.Stats_WithergateMiningDamage}</color>";
      default:
        return "max " + stat.ToString().ToLower();
    }
  }

  public override void Equip()
  {
  }

  public override void SetupItemIconExtra(Transform extra)
  {
  }

  public override void UpdateItem()
  {
  }

  public override int SellPrice(int amount)
  {
    ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id];
    float num1 = 1f;
    float num2 = 0.0f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
    {
      if (allItemSellInfo.isFruit && GameSave.Exploration.GetNode("Exploration5c"))
        num1 += 0.2f * (float) GameSave.Exploration.GetNodeAmount("Exploration5c");
      if (allItemSellInfo.isAnimalProduct && GameSave.Farming.GetNode("Farming1d"))
        num1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Farming.GetNodeAmount("Farming1d"));
      if (this.Leftovers)
        num1 *= 0.5f;
      if (allItemSellInfo.isForageable && GameSave.Exploration.GetNode("Exploration9c"))
        num1 += 0.1f * (float) GameSave.Exploration.GetNodeAmount("Exploration9c");
      if (allItemSellInfo.isMeal && GameSave.Farming.GetNode("Farming1b"))
      {
        int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(allItemSellInfo.name + "Sold");
        int num3 = 4 * GameSave.Farming.GetNodeAmount("Farming1b");
        if (progressIntCharacter < num3)
          num2 += allItemSellInfo.sellPrice * 0.2f * (float) Mathf.Min(num3 - progressIntCharacter, amount);
      }
    }
    return (int) ((double) allItemSellInfo.sellPrice * (double) amount * (double) num1 + (double) num2);
  }

  public override int TicketSellPrice(int amount)
  {
    ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id];
    float num1 = 1f;
    float num2 = 0.0f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
    {
      if (allItemSellInfo.isFruit && GameSave.Exploration.GetNode("Exploration5c"))
        num1 += 0.2f * (float) GameSave.Exploration.GetNodeAmount("Exploration5c");
      if (allItemSellInfo.isAnimalProduct && GameSave.Farming.GetNode("Farming1d"))
        num1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Farming.GetNodeAmount("Farming1d"));
      if (this.Leftovers)
        num1 *= 0.5f;
      if (allItemSellInfo.isForageable && GameSave.Exploration.GetNode("Exploration9c"))
        num1 += 0.1f * (float) GameSave.Exploration.GetNodeAmount("Exploration9c");
      if (allItemSellInfo.isMeal && GameSave.Farming.GetNode("Farming1b"))
      {
        int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(allItemSellInfo.name + "Sold");
        int num3 = 4 * GameSave.Farming.GetNodeAmount("Farming1b");
        if (progressIntCharacter < num3)
          num2 += allItemSellInfo.ticketSellPrice * 0.2f * (float) Mathf.Min(num3 - progressIntCharacter, amount);
      }
    }
    return (int) ((double) allItemSellInfo.ticketSellPrice * (double) amount * (double) num1 + (double) num2);
  }

  public override int OrbSellPrice(int amount)
  {
    ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id];
    float num1 = 1f;
    float num2 = 0.0f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
    {
      if (allItemSellInfo.isFruit && GameSave.Exploration.GetNode("Exploration5c"))
        num1 += 0.2f * (float) GameSave.Exploration.GetNodeAmount("Exploration5c");
      if (allItemSellInfo.isAnimalProduct && GameSave.Farming.GetNode("Farming1d"))
        num1 += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Farming.GetNodeAmount("Farming1d"));
      if (this.Leftovers)
        num1 *= 0.5f;
      if (allItemSellInfo.isForageable && GameSave.Exploration.GetNode("Exploration9c"))
        num1 += 0.1f * (float) GameSave.Exploration.GetNodeAmount("Exploration9c");
      if (allItemSellInfo.isMeal && GameSave.Farming.GetNode("Farming1b"))
      {
        int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(allItemSellInfo.name + "Sold");
        int num3 = 4 * GameSave.Farming.GetNodeAmount("Farming1b");
        if (progressIntCharacter < num3)
          num2 += allItemSellInfo.orbSellPrice * 0.2f * (float) Mathf.Min(num3 - progressIntCharacter, amount);
      }
    }
    return (int) ((double) allItemSellInfo.orbSellPrice * (double) amount * (double) num1 + (double) num2);
  }

  [Index(0)]
  public virtual int id { get; set; }

  [Index(2)]
  public virtual bool Leftovers { get; set; }

  public FoodItem()
  {
  }

  [MemoryPackConstructor]
  public FoodItem(int id)
  {
    this.id = id;
    this.Leftovers = false;
  }

  public override bool Equals(object obj) => obj is FoodItem foodItem && foodItem.ID() == this.ID();

  static FoodItem() => FoodItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<FoodItem>())
      MemoryPackFormatterProvider.Register<FoodItem>((MemoryPackFormatter<FoodItem>) new FoodItem.FoodItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<FoodItem[]>())
      MemoryPackFormatterProvider.Register<FoodItem[]>((MemoryPackFormatter<FoodItem[]>) new ArrayFormatter<FoodItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref FoodItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int, bool>((byte) 3, value.Type, value.id, value.Leftovers);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref FoodItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (FoodItem) null;
    }
    else
    {
      int id;
      bool flag;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int, bool>(out ItemType _, out id, out flag);
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          flag = value.Leftovers;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
          reader.ReadUnmanaged<bool>(out flag);
        }
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (FoodItem), (byte) 3, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
          flag = false;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
          flag = value.Leftovers;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out id);
            if (memberCount != (byte) 2)
              reader.ReadUnmanaged<bool>(out flag);
          }
        }
        FoodItem foodItem = value;
      }
      value = new FoodItem(id) { Leftovers = flag };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class FoodItemFormatter : MemoryPackFormatter<FoodItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref FoodItem value)
    {
      FoodItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref FoodItem value)
    {
      FoodItem.Deserialize(ref reader, ref value);
    }
  }
}
