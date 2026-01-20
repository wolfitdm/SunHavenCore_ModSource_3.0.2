// Decompiled with JetBrains decompiler
// Type: Wish.CropItem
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
public class CropItem : Item, IMemoryPackable<CropItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Crop;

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
      string str = $"\n{ScriptLocalization.Tooltips_SellPrice}:";
      if ((double) input1 > 0.5)
        str = $"{str} {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>";
      if ((double) input2 > 0.5)
        str = $"{str} {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
      if ((double) input3 > 0.5)
        str = $"{str} {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>";
      tooltip.SetText(itemData.FormattedTooltipName, $"{itemData.FormattedDescription}<line-height=10%>\n</line-height>{(shop ? "" : str)}", 60);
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
    float num1 = 1f;
    double sellPrice = (double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].sellPrice;
    float num2 = 0.0f;
    if (sellPrice > 0.0)
    {
      int nodeAmount = GameSave.Farming.GetNodeAmount("Farming1a");
      if (nodeAmount > 0)
        num2 += (float) (1.0 + 3.0 * (double) nodeAmount) * (float) amount;
    }
    float num3 = 1f;
    return (int) (sellPrice * (double) amount * (double) num1 * (double) num3 + (double) num2);
  }

  public override int TicketSellPrice(int amount)
  {
    float num = 1f;
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].ticketSellPrice * (double) amount * (double) num);
  }

  public override int OrbSellPrice(int amount)
  {
    float num = 1f;
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].orbSellPrice * (double) amount * (double) num);
  }

  [Index(0)]
  public virtual int id { get; set; }

  public CropItem()
  {
  }

  [MemoryPackConstructor]
  public CropItem(int id) => this.id = id;

  public override bool Equals(object obj) => obj is CropItem cropItem && cropItem.ID() == this.ID();

  static CropItem() => CropItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<CropItem>())
      MemoryPackFormatterProvider.Register<CropItem>((MemoryPackFormatter<CropItem>) new CropItem.CropItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<CropItem[]>())
      MemoryPackFormatterProvider.Register<CropItem[]>((MemoryPackFormatter<CropItem[]>) new ArrayFormatter<CropItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref CropItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 2, value.Type, value.id);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref CropItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (CropItem) null;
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
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (CropItem), (byte) 2, memberCount);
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
        CropItem cropItem = value;
      }
      value = new CropItem(id);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class CropItemFormatter : MemoryPackFormatter<CropItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref CropItem value)
    {
      CropItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref CropItem value)
    {
      CropItem.Deserialize(ref reader, ref value);
    }
  }
}
