// Decompiled with JetBrains decompiler
// Type: Wish.ToolItem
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
public class ToolItem : Item, IMemoryPackable<ToolItem>, IMemoryPackFormatterRegister
{
  public override ItemType Type => ItemType.Tool;

  public override int ID() => this.id;

  public override void GetToolTip(
  #nullable disable
  Tooltip tooltip, int amount, bool shop)
  {
    Database.GetData<ItemData>(this.id, (Action<ItemData>) (data =>
    {
      if (!(data is ToolData toolData2))
        return;
      string str1 = "";
      if (toolData2.requiredLevel > 0 && SingletonBehaviour<GameSave>.Instance.CurrentSave != null)
      {
        string str2 = ScriptLocalization.RequiresLevel.Replace("1111", Utilities.TranslateProfession(toolData2.profession.ToString()));
        str1 = SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[toolData2.profession].level < toolData2.requiredLevel ? str1 + $"\n<line-height=30%><color=#C6281D>{str2} {toolData2.requiredLevel}</color><line-height=40%>\n" : str1 + $"\n<line-height=30%><color=#ADFFBD>{str2} {toolData2.requiredLevel}</color><line-height=40%>\n";
      }
      int input1 = this.SellPrice(amount);
      int input2 = this.TicketSellPrice(amount);
      int input3 = this.OrbSellPrice(amount);
      string str3;
      if ((double) input2 > 0.5)
      {
        str3 = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input2.FormatWithCommas()} <sprite=\"ticket_icon\" index=0>";
        input1 = input2;
      }
      else if ((double) input3 > 0.5)
      {
        str3 = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input3.FormatWithCommas()} <sprite=\"orb_icon\" index=0>";
        input1 = input3;
      }
      else
        str3 = $"\n{ScriptLocalization.Tooltips_SellPrice}: {input1.FormatWithCommas()} <sprite=\"gold_icon\" index=0>";
      tooltip.SetText(toolData2.FormattedTooltipName, toolData2.FormattedDescription + str1 + (shop || input1 == 0 ? "" : str3));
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

  public ToolItem()
  {
  }

  [MemoryPackConstructor]
  public ToolItem(int id) => this.id = id;

  static ToolItem() => ToolItem.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public new static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ToolItem>())
      MemoryPackFormatterProvider.Register<ToolItem>((MemoryPackFormatter<ToolItem>) new ToolItem.ToolItemFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<ToolItem[]>())
      MemoryPackFormatterProvider.Register<ToolItem[]>((MemoryPackFormatter<ToolItem[]>) new ArrayFormatter<ToolItem>());
    if (MemoryPackFormatterProvider.IsRegistered<ItemType>())
      return;
    MemoryPackFormatterProvider.Register<ItemType>((MemoryPackFormatter<ItemType>) new UnmanagedFormatter<ItemType>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ToolItem? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<ItemType, int>((byte) 2, value.Type, value.id);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ToolItem? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ToolItem) null;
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
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ToolItem), (byte) 2, memberCount);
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
        ToolItem toolItem = value;
      }
      value = new ToolItem(id);
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ToolItemFormatter : MemoryPackFormatter<ToolItem>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ToolItem value)
    {
      ToolItem.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ToolItem value)
    {
      ToolItem.Deserialize(ref reader, ref value);
    }
  }
}
