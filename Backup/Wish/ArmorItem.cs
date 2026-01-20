// Decompiled with JetBrains decompiler
// Type: Wish.ArmorItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using MemoryPack;
using MemoryPack.Formatters;
using PSS;
using Sirenix.Utilities;
using System;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
[Serializable]
public class ArmorItem : Item, IMemoryPackable<ArmorItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Armor;

  public override int ID() => this.id;

  public override void GetToolTip(
  #nullable disable
  Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<ItemData>(this.id, (Action<ItemData>) (data =>
    {
      if (!(data is ArmorData armorData2))
        return;
      string str1 = "";
      string formattedDescription = armorData2.FormattedDescription;
      string str2 = formattedDescription.IsNullOrWhitespace() ? "" : formattedDescription + "\n";
      Stat stat1;
      foreach (Stat stat2 in armorData2.stats)
      {
        if ((armorData2.id == 6108 || armorData2.id >= 6132 && armorData2.id <= 6146 || armorData2.id >= 6150 && armorData2.id <= 6159) && GameSave.Exploration.GetNode("Exploration10d"))
        {
          Stat stat3 = new Stat(stat2.statType, stat2.value * (float) (1.0 + 0.20000000298023224 * (double) GameSave.Exploration.GetNodeAmount("Exploration10d")));
          string str3 = str2;
          stat1 = stat3;
          string str4 = stat1.ToString();
          str2 = str3 + str4;
        }
        else
        {
          Stat stat4 = new Stat(stat2.statType, stat2.value);
          string str5 = str2;
          stat1 = stat4;
          string str6 = stat1.ToString();
          str2 = str5 + str6;
        }
      }
      if (this.BonusStats != null)
      {
        foreach (Stat bonusStat in this.BonusStats)
        {
          Stat stat5 = new Stat(bonusStat.statType, bonusStat.value);
          str2 = $"{str2}<size=75%><color=#56FF87>+ {stat5.ToString()}</color></size>";
        }
      }
      if (armorData2.requiredLevel > 0 && SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      {
        if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Combat].level >= armorData2.requiredLevel)
          str1 = $"{str1}<color=#ADFFBD>{ScriptLocalization.RequiresCombatLevel}{armorData2.requiredLevel.ToString()}</color><line-height=40%>\n\n\n";
        else
          str1 = $"{str1}<color=#C6281D>{ScriptLocalization.RequiresCombatLevel}{armorData2.requiredLevel.ToString()} </color><line-height=40%>\n\n\n";
      }
      string str7 = $"{str1}<line-height=-20%><align=left>{Wish.Utilities.TranslateArmorType(armorData2.armorType.ToString())}";
      int input1 = this.SellPrice(amount);
      int input2 = this.TicketSellPrice(amount);
      int input3 = this.OrbSellPrice(amount);
      string str8;
      if ((double) input2 > 0.5)
        str8 = $"\n<align=right>{ScriptLocalization.Tooltips_SellPrice}: {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
      else if ((double) input3 > 0.5)
        str8 = $"\n<align=right>{ScriptLocalization.Tooltips_SellPrice}: {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>";
      else
        str8 = $"\n<align=right>{ScriptLocalization.Tooltips_SellPrice}: {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>";
      tooltip.SetText(armorData2.FormattedTooltipName, str2 + str7 + str8);
    }));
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
    float num = 1f;
    if (GameSave.Mining.GetNode("Mining6b"))
      num += 0.05f * (float) GameSave.Mining.GetNodeAmount("Mining6b");
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].sellPrice * (double) amount * (double) num);
  }

  public override int TicketSellPrice(int amount)
  {
    float num = 1f;
    if (GameSave.Mining.GetNode("Mining6b"))
      num += 0.05f * (float) GameSave.Mining.GetNodeAmount("Mining6b");
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].ticketSellPrice * (double) amount * (double) num);
  }

  public override int OrbSellPrice(int amount)
  {
    float num = 1f;
    if (GameSave.Mining.GetNode("Mining6b"))
      num += 0.05f * (float) GameSave.Mining.GetNodeAmount("Mining6b");
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].orbSellPrice * (double) amount * (double) num);
  }

  public override bool Equals(object obj) => false;

  public override bool EquivalentItem(object obj)
  {
    return obj is ArmorItem armorItem && armorItem.ID() == this.ID();
  }

  [Index(0)]
  public virtual int id { get; set; }

  [Index(3)]
  public virtual List<Stat> BonusStats { get; set; }

  public ArmorItem()
  {
  }

  [MemoryPackConstructor]
  public ArmorItem(int id)
  {
    this.id = id;
    this.BonusStats = new List<Stat>();
  }

  static ArmorItem() => ArmorItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ArmorItem>())
      MemoryPackFormatterProvider.Register<ArmorItem>((MemoryPackFormatter<ArmorItem>) new ArmorItem.ArmorItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<ArmorItem[]>())
      MemoryPackFormatterProvider.Register<ArmorItem[]>((MemoryPackFormatter<ArmorItem[]>) new ArrayFormatter<ArmorItem>());
    if (!MemoryPackFormatterProvider.IsRegistered<ItemType>())
      MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
    if (MemoryPackFormatterProvider.IsRegistered<List<Stat>>())
      return;
    MemoryPackFormatterProvider.Register<List<Stat>>((MemoryPackFormatter<List<Stat>>) new ListFormatter<Stat>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ArmorItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 3, value.Type, value.id);
      writer.WriteValue<List<Stat>>(value.BonusStats);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ArmorItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ArmorItem) null;
    }
    else
    {
      int id;
      List<Stat> statList;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int>(out ItemType _, out id);
          statList = reader.ReadValue<List<Stat>>();
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          statList = value.BonusStats;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
          reader.ReadValue<List<Stat>>(ref statList);
        }
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ArmorItem), (byte) 3, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
          statList = (List<Stat>) null;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
          statList = value.BonusStats;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out id);
            if (memberCount != (byte) 2)
              reader.ReadValue<List<Stat>>(ref statList);
          }
        }
        ArmorItem armorItem = value;
      }
      value = new ArmorItem(id) { BonusStats = statList };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ArmorItemFormatter : MemoryPackFormatter<ArmorItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ArmorItem value)
    {
      ArmorItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ArmorItem value)
    {
      ArmorItem.Deserialize(ref reader, ref value);
    }
  }
}
