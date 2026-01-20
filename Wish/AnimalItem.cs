// Decompiled with JetBrains decompiler
// Type: Wish.AnimalItem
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
public class AnimalItem : Item, IMemoryPackable<AnimalItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Animal;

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
      tooltip.SetText(this.animalData.name.IsNullOrWhitespace() ? itemData.FormattedTooltipName : this.animalData.FormattedTooltipName, itemData.FormattedDescription + (shop || input1 == 0 ? "" : str));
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
  public virtual AnimalPositionData animalData { get; set; }

  public AnimalItem()
  {
  }

  [MemoryPackConstructor]
  public AnimalItem(int id)
  {
    this.id = id;
    this.animalData = new AnimalPositionData()
    {
      x = 0.0f,
      y = 0.0f,
      id = (ushort) id,
      scene = ScenePortalManager.ActiveSceneIndex,
      uniqueID = UnityEngine.Random.Range(0, int.MaxValue),
      hunger = (byte) 2
    };
    Debug.Log((object) $"New pet animal unique id {this.animalData.uniqueID.ToString()} {ScenePortalManager.ActiveSceneIndex.ToString()}");
  }

  static AnimalItem() => AnimalItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<AnimalItem>())
      MemoryPackFormatterProvider.Register<AnimalItem>((MemoryPackFormatter<AnimalItem>) new AnimalItem.AnimalItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<AnimalItem[]>())
      MemoryPackFormatterProvider.Register<AnimalItem[]>((MemoryPackFormatter<AnimalItem[]>) new ArrayFormatter<AnimalItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref AnimalItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 3, value.Type, value.id);
      writer.WritePackable<AnimalPositionData>(value.animalData);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref AnimalItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (AnimalItem) null;
    }
    else
    {
      int id;
      AnimalPositionData animalPositionData;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int>(out ItemType _, out id);
          animalPositionData = reader.ReadPackable<AnimalPositionData>();
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          animalPositionData = value.animalData;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
          reader.ReadPackable<AnimalPositionData>(ref animalPositionData);
        }
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (AnimalItem), (byte) 3, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
          animalPositionData = (AnimalPositionData) null;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
          animalPositionData = value.animalData;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out id);
            if (memberCount != (byte) 2)
              reader.ReadPackable<AnimalPositionData>(ref animalPositionData);
          }
        }
        AnimalItem animalItem = value;
      }
      value = new AnimalItem(id)
      {
        animalData = animalPositionData
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class AnimalItemFormatter : MemoryPackFormatter<AnimalItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref AnimalItem value)
    {
      AnimalItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref AnimalItem value)
    {
      AnimalItem.Deserialize(ref reader, ref value);
    }
  }
}
