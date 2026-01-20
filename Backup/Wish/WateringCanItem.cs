// Decompiled with JetBrains decompiler
// Type: Wish.WateringCanItem
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using MemoryPack;
using MemoryPack.Formatters;
using PSS;
using System;
using System.Buffers;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
[Serializable]
public class WateringCanItem : 
  ToolItem,
  IMemoryPackable<WateringCanItem>,
  IMemoryPackFormatterRegister
{
  private static readonly 
  #nullable disable
  Dictionary<int, int> wateringCanCapcities = new Dictionary<int, int>()
  {
    {
      3500,
      13
    },
    {
      3501,
      18
    },
    {
      3502,
      23
    },
    {
      3503,
      30
    },
    {
      3504,
      45
    },
    {
      3505,
      70
    },
    {
      3506,
      90
    },
    {
      30004,
      99999
    }
  };
  private Slider slider;

  public override ItemType Type => ItemType.WateringCan;

  public override int ID() => this.id;

  public override void GetToolTip(Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<WateringCanData>(this.id, (Action<WateringCanData>) (itemData =>
    {
      string str1 = "";
      if (itemData.requiredLevel > 0 && SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      {
        string str2 = ScriptLocalization.RequiresLevel.Replace("1111", Utilities.TranslateProfession(itemData.profession.ToString()));
        str1 = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[itemData.profession].level < itemData.requiredLevel ? str1 + $"\n<color=#C6281D>{str2} {itemData.requiredLevel}</color><line-height=40%>\n" : str1 + $"\n<color=#ADFFBD>{str2} {itemData.requiredLevel}</color><line-height=40%>\n";
      }
      tooltip.SetText(itemData.FormattedTooltipName, $"{itemData.FormattedDescription}{str1}\n{ScriptLocalization.Uses}: {this.WaterAmount.ToString()}/{itemData.waterCapacity.ToString()}\n\n{ScriptLocalization.Tooltips_SellPrice}: {this.SellPrice(amount).FormatWithCommas()} <sprite=\"gold_icon\" index=0>");
    }));
  }

  public override void Equip()
  {
  }

  public override void SetupItemIconExtra(Transform extra)
  {
    this.slider = UnityEngine.Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.wateringCanSlider, extra.transform).GetComponent<Slider>();
    this.slider.value = (float) this.WaterAmount / (float) WateringCanItem.wateringCanCapcities[this.id];
  }

  public override void UpdateItem()
  {
    if (!(bool) (UnityEngine.Object) this.slider)
      return;
    this.slider.value = (float) this.WaterAmount / (float) WateringCanItem.wateringCanCapcities[this.id];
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
  public new virtual int id { get; set; }

  [Index(1)]
  public virtual int WaterAmount { get; set; }

  public WateringCanItem()
  {
  }

  [MemoryPackConstructor]
  public WateringCanItem(int id)
  {
    this.id = id;
    this.WaterAmount = WateringCanItem.wateringCanCapcities[id];
  }

  static WateringCanItem() => WateringCanItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<WateringCanItem>())
      MemoryPackFormatterProvider.Register<WateringCanItem>((MemoryPackFormatter<WateringCanItem>) new WateringCanItem.WateringCanItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<WateringCanItem[]>())
      MemoryPackFormatterProvider.Register<WateringCanItem[]>((MemoryPackFormatter<WateringCanItem[]>) new ArrayFormatter<WateringCanItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref WateringCanItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int, int>((byte) 3, value.Type, value.id, value.WaterAmount);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref WateringCanItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (WateringCanItem) null;
    }
    else
    {
      int id;
      int num;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<ItemType, int, int>(out ItemType _, out id, out num);
        }
        else
        {
          ItemType type = value.Type;
          id = value.id;
          num = value.WaterAmount;
          reader.ReadUnmanaged<ItemType>(out type);
          reader.ReadUnmanaged<int>(out id);
          reader.ReadUnmanaged<int>(out num);
        }
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (WateringCanItem), (byte) 3, memberCount);
          return;
        }
        ItemType itemType;
        if (value == null)
        {
          itemType = ItemType.Normal;
          id = 0;
          num = 0;
        }
        else
        {
          itemType = value.Type;
          id = value.id;
          num = value.WaterAmount;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<ItemType>(out itemType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out id);
            if (memberCount != (byte) 2)
              reader.ReadUnmanaged<int>(out num);
          }
        }
        WateringCanItem wateringCanItem = value;
      }
      value = new WateringCanItem(id) { WaterAmount = num };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class WateringCanItemFormatter : MemoryPackFormatter<WateringCanItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref WateringCanItem value)
    {
      WateringCanItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref WateringCanItem value)
    {
      WateringCanItem.Deserialize(ref reader, ref value);
    }
  }
}
