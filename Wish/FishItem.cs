// Decompiled with JetBrains decompiler
// Type: Wish.FishItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using MemoryPack;
using MemoryPack.Formatters;
using PSS;
using System;
using System.Buffers;
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
[Serializable]
public class FishItem : Item, IMemoryPackable<FishItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Fish;

  public override int ID() => this.id;

  public override void GetToolTip(
  #nullable disable
  Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<FoodData>(this.id, (Action<FoodData>) (foodData =>
    {
      string str1 = foodData.FormattedDescription + "\n<line-height=70%>";
      bool flag = false;
      if (foodData.health > 0)
      {
        str1 = $"{str1} <sprite=\"restore_health_icon\" index=0> <size=90%>{foodData.health.ToString()}</size> {ScriptLocalization.Health}\n";
        flag = true;
      }
      if (foodData.mana > 0)
      {
        str1 = $"{str1} <sprite=\"restore_mana_icon\" index=0> <size=90%>{foodData.mana.ToString()}</size> {ScriptLocalization.Mana}\n";
        flag = true;
      }
      if (flag)
        str1 += "<line-height=-1%>\n</line-height>";
      string str2 = str1 + "</line-height>";
      int input1 = this.SellPrice(amount);
      int input2 = this.TicketSellPrice(amount);
      int input3 = this.OrbSellPrice(amount);
      string str3 = (double) input2 <= 0.5 ? ((double) input3 <= 0.5 ? $"{ScriptLocalization.Tooltips_SellPrice}: {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>" : $"{ScriptLocalization.Tooltips_SellPrice}: {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>") : $"{ScriptLocalization.Tooltips_SellPrice}: {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
      tooltip.SetText(foodData.FormattedTooltipName, $"{str2}<line-height=40%>\n</line-height>{(shop ? "" : str3)}", 60);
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
    float sellPrice = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].sellPrice;
    float num = 1f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
    {
      sellPrice += (float) (GameSave.Fishing.GetNodeAmount("Fishing1a") * 5);
      num += (float) GameSave.Fishing.GetNodeAmount("Fishing10a") * 0.15f;
    }
    return (int) ((double) sellPrice * (double) amount * (double) num);
  }

  public override int TicketSellPrice(int amount)
  {
    double ticketSellPrice = (double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].ticketSellPrice;
    float num1 = 1f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      num1 += (float) GameSave.Fishing.GetNodeAmount("Fishing10a") * 0.15f;
    double num2 = (double) amount;
    return (int) (ticketSellPrice * num2 * (double) num1);
  }

  public override int OrbSellPrice(int amount)
  {
    double orbSellPrice = (double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].orbSellPrice;
    float num1 = 1f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      num1 += (float) GameSave.Fishing.GetNodeAmount("Fishing10a") * 0.15f;
    double num2 = (double) amount;
    return (int) (orbSellPrice * num2 * (double) num1);
  }

  [Index(0)]
  public virtual int id { get; set; }

  public FishItem()
  {
  }

  [MemoryPackConstructor]
  public FishItem(int id) => this.id = id;

  public override bool Equals(object obj) => obj is FishItem fishItem && fishItem.ID() == this.ID();

  static FishItem() => FishItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<FishItem>())
      MemoryPackFormatterProvider.Register<FishItem>((MemoryPackFormatter<FishItem>) new FishItem.FishItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<FishItem[]>())
      MemoryPackFormatterProvider.Register<FishItem[]>((MemoryPackFormatter<FishItem[]>) new ArrayFormatter<FishItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref FishItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 2, value.Type, value.id);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref FishItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (FishItem) null;
    }
    else
    {
      int id;
      if (memberCount == (byte) 2)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int>(out ItemType _, out id);
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
        }
      }
      else
      {
        if (memberCount > (byte) 2)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (FishItem), (byte) 2, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
            reader.ReadUnmanaged<int>(out id);
        }
        FishItem fishItem = value;
      }
      value = new FishItem(id);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class FishItemFormatter : MemoryPackFormatter<FishItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref FishItem value)
    {
      FishItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref FishItem value)
    {
      FishItem.Deserialize(ref reader, ref value);
    }
  }
}
