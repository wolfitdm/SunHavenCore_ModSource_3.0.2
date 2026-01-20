// Decompiled with JetBrains decompiler
// Type: Wish.PetItem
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
using UnityEngine;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
[Serializable]
public class PetItem : Item, IMemoryPackable<PetItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Pet;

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
      tooltip.SetText(this.petData.name.IsNullOrWhitespace() ? itemData.FormattedTooltipName : this.petData.FormattedTooltipName, itemData.FormattedDescription + (shop || input1 == 0 ? "" : str));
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
    return (int) ((double) SingletonBehaviour<ItemInfoDatabase>.Instance.allItemSellInfos[this.id].sellPrice * (double) amount);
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

  [Index(1)]
  public virtual PetPositionData petData { get; set; }

  public PetItem()
  {
  }

  [MemoryPackConstructor]
  public PetItem(int id)
  {
    this.id = id;
    this.petData = new PetPositionData()
    {
      x = 0.0f,
      y = 0.0f,
      id = (ushort) id,
      scene = ScenePortalManager.ActiveSceneIndex,
      uniqueID = UnityEngine.Random.Range(0, int.MaxValue),
      hunger = (byte) 5
    };
  }

  static PetItem() => PetItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<PetItem>())
      MemoryPackFormatterProvider.Register<PetItem>((MemoryPackFormatter<PetItem>) new PetItem.PetItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<PetItem[]>())
      MemoryPackFormatterProvider.Register<PetItem[]>((MemoryPackFormatter<PetItem[]>) new ArrayFormatter<PetItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref PetItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 3, value.Type, value.id);
      writer.WritePackable<PetPositionData>(value.petData);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref PetItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (PetItem) null;
    }
    else
    {
      int id;
      PetPositionData petPositionData;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int>(out ItemType _, out id);
          petPositionData = reader.ReadPackable<PetPositionData>();
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          petPositionData = value.petData;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
          reader.ReadPackable<PetPositionData>(ref petPositionData);
        }
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (PetItem), (byte) 3, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
          petPositionData = (PetPositionData) null;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
          petPositionData = value.petData;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out id);
            if (memberCount != (byte) 2)
              reader.ReadPackable<PetPositionData>(ref petPositionData);
          }
        }
        PetItem petItem = value;
      }
      value = new PetItem(id) { petData = petPositionData };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class PetItemFormatter : MemoryPackFormatter<PetItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref PetItem value)
    {
      PetItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref PetItem value)
    {
      PetItem.Deserialize(ref reader, ref value);
    }
  }
}
