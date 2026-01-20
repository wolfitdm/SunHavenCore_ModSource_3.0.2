// Decompiled with JetBrains decompiler
// Type: Wish.NormalItem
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
public class NormalItem : Item, IMemoryPackable<NormalItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Normal;

  public override int ID() => this.id;

  public override void GetToolTip(
  #nullable disable
  Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<ItemData>(this.id, (Action<ItemData>) (itemData =>
    {
      int input1 = this.SellPrice(amount);
      int input2 = this.TicketSellPrice(amount);
      int input3 = this.OrbSellPrice(amount);
      string str;
      if ((double) input2 > 0.5)
      {
        str = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
        input1 = input2;
      }
      else if ((double) input3 > 0.5)
      {
        str = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>";
        input1 = input3;
      }
      else
        str = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>";
      tooltip.SetText(itemData.FormattedTooltipName, itemData.FormattedDescription + (shop || input1 == 0 ? "" : str));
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
    ItemSellInfo allItemSellInfo = SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id];
    if (allItemSellInfo.isForageable && GameSave.Exploration.GetNode("Exploration9c"))
      num += 0.1f * (float) GameSave.Exploration.GetNodeAmount("Exploration9c");
    if (allItemSellInfo.isGem && GameSave.Mining.GetNode("Mining6a"))
      num += 0.15f * (float) GameSave.Mining.GetNodeAmount("Mining6a");
    if (allItemSellInfo.isAnimalProduct && GameSave.Farming.GetNode("Farming1d"))
      num += (float) (0.0099999997764825821 + 0.029999999329447746 * (double) GameSave.Farming.GetNodeAmount("Farming1d"));
    return (int) ((double) allItemSellInfo.sellPrice * (double) amount * (double) num);
  }

  public override int TicketSellPrice(int amount)
  {
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].ticketSellPrice * (double) amount);
  }

  public override int OrbSellPrice(int amount)
  {
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].orbSellPrice * (double) amount);
  }

  [Index(0)]
  public virtual int id { get; set; }

  public NormalItem()
  {
  }

  [MemoryPackConstructor]
  public NormalItem(int id) => this.id = id;

  static NormalItem() => NormalItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<NormalItem>())
      MemoryPackFormatterProvider.Register<NormalItem>((MemoryPackFormatter<NormalItem>) new NormalItem.NormalItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<NormalItem[]>())
      MemoryPackFormatterProvider.Register<NormalItem[]>((MemoryPackFormatter<NormalItem[]>) new ArrayFormatter<NormalItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref NormalItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 2, value.Type, value.id);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref NormalItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (NormalItem) null;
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
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (NormalItem), (byte) 2, memberCount);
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
        NormalItem normalItem = value;
      }
      value = new NormalItem(id);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class NormalItemFormatter : MemoryPackFormatter<NormalItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref NormalItem value)
    {
      NormalItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref NormalItem value)
    {
      NormalItem.Deserialize(ref reader, ref value);
    }
  }
}
