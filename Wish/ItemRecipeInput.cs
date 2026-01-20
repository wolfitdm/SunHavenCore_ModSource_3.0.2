// Decompiled with JetBrains decompiler
// Type: Wish.ItemRecipeInput
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using System.Collections.Generic;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class ItemRecipeInput : IMemoryPackable<ItemRecipeInput>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual 
  #nullable disable
  List<ItemAmount> input { get; set; }

  static ItemRecipeInput() => ItemRecipeInput.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<ItemRecipeInput>())
      MemoryPackFormatterProvider.Register<ItemRecipeInput>((MemoryPackFormatter<ItemRecipeInput>) new ItemRecipeInput.ItemRecipeInputFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<ItemRecipeInput[]>())
      MemoryPackFormatterProvider.Register<ItemRecipeInput[]>((MemoryPackFormatter<ItemRecipeInput[]>) new ArrayFormatter<ItemRecipeInput>());
    if (MemoryPackFormatterProvider.IsRegistered<List<ItemAmount>>())
      return;
    MemoryPackFormatterProvider.Register<List<ItemAmount>>((MemoryPackFormatter<List<ItemAmount>>) new ListFormatter<ItemAmount>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<
    #nullable enable
    TBufferWriter> writer,
    ref ItemRecipeInput? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
    {
      writer.WriteNullObjectHeader();
    }
    else
    {
      writer.WriteObjectHeader((byte) 1);
      ListFormatter.SerializePackable<ItemAmount, TBufferWriter>(ref writer, value.input);
    }
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref ItemRecipeInput? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (ItemRecipeInput) null;
    }
    else
    {
      List<ItemAmount> itemAmountList;
      if (memberCount == (byte) 1)
      {
        if (value == null)
        {
          itemAmountList = ListFormatter.DeserializePackable<ItemAmount>(ref reader);
          goto label_12;
        }
        itemAmountList = value.input;
        ListFormatter.DeserializePackable<ItemAmount>(ref reader, ref itemAmountList);
      }
      else
      {
        if (memberCount > (byte) 1)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (ItemRecipeInput), (byte) 1, memberCount);
          return;
        }
        itemAmountList = value != null ? value.input : (List<ItemAmount>) null;
        if (memberCount != (byte) 0)
          ListFormatter.DeserializePackable<ItemAmount>(ref reader, ref itemAmountList);
        if (value == null)
          goto label_12;
      }
      value.input = itemAmountList;
      return;
label_12:
      value = new ItemRecipeInput()
      {
        input = itemAmountList
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class ItemRecipeInputFormatter : MemoryPackFormatter<ItemRecipeInput>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref ItemRecipeInput value)
    {
      ItemRecipeInput.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref ItemRecipeInput value)
    {
      ItemRecipeInput.Deserialize(ref reader, ref value);
    }
  }
}
