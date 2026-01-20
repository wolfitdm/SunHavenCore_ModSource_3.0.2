// Decompiled with JetBrains decompiler
// Type: Wish.CurrencySource
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using MemoryPack;
using MemoryPack.Formatters;
using System.Buffers;
using ZeroFormatter;

#nullable enable
namespace Wish;

[ZeroFormattable]
[MemoryPackable(GenerateType.Object)]
public class CurrencySource : IMemoryPackable<CurrencySource>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual GoldType goldType { get; set; }

  [Index(1)]
  public virtual int currencyAmount { get; set; }

  [Index(2)]
  public virtual int item { get; set; }

  [Index(3)]
  public virtual int itemInStack { get; set; }

  [Index(4)]
  public virtual MoneySource source { get; set; }

  static CurrencySource() => CurrencySource.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<CurrencySource>())
      MemoryPackFormatterProvider.Register<CurrencySource>((MemoryPackFormatter<CurrencySource>) new CurrencySource.CurrencySourceFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<CurrencySource[]>())
      MemoryPackFormatterProvider.Register<CurrencySource[]>((MemoryPackFormatter<CurrencySource[]>) new ArrayFormatter<CurrencySource>());
    if (!MemoryPackFormatterProvider.IsRegistered<GoldType>())
      MemoryPackFormatterProvider.Register<GoldType>((MemoryPackFormatter<GoldType>) new UnmanagedFormatter<GoldType>());
    if (MemoryPackFormatterProvider.IsRegistered<MoneySource>())
      return;
    MemoryPackFormatterProvider.Register<MoneySource>((MemoryPackFormatter<MoneySource>) new UnmanagedFormatter<MoneySource>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref CurrencySource? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<GoldType, int, int, int, MoneySource>((byte) 5, value.goldType, value.currencyAmount, value.item, value.itemInStack, value.source);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref CurrencySource? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (CurrencySource) null;
    }
    else
    {
      GoldType goldType;
      int num1;
      int num2;
      int num3;
      MoneySource moneySource;
      if (memberCount == (byte) 5)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<GoldType, int, int, int, MoneySource>(out goldType, out num1, out num2, out num3, out moneySource);
          goto label_19;
        }
        goldType = value.goldType;
        num1 = value.currencyAmount;
        num2 = value.item;
        num3 = value.itemInStack;
        moneySource = value.source;
        reader.ReadUnmanaged<GoldType>(out goldType);
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadUnmanaged<int>(out num3);
        reader.ReadUnmanaged<MoneySource>(out moneySource);
      }
      else
      {
        if (memberCount > (byte) 5)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (CurrencySource), (byte) 5, memberCount);
          return;
        }
        if (value == null)
        {
          goldType = GoldType.Gold;
          num1 = 0;
          num2 = 0;
          num3 = 0;
          moneySource = MoneySource.ShippingPortal;
        }
        else
        {
          goldType = value.goldType;
          num1 = value.currencyAmount;
          num2 = value.item;
          num3 = value.itemInStack;
          moneySource = value.source;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<GoldType>(out goldType);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out num1);
            if (memberCount != (byte) 2)
            {
              reader.ReadUnmanaged<int>(out num2);
              if (memberCount != (byte) 3)
              {
                reader.ReadUnmanaged<int>(out num3);
                if (memberCount != (byte) 4)
                  reader.ReadUnmanaged<MoneySource>(out moneySource);
              }
            }
          }
        }
        if (value == null)
          goto label_19;
      }
      value.goldType = goldType;
      value.currencyAmount = num1;
      value.item = num2;
      value.itemInStack = num3;
      value.source = moneySource;
      return;
label_19:
      value = new CurrencySource()
      {
        goldType = goldType,
        currencyAmount = num1,
        item = num2,
        itemInStack = num3,
        source = moneySource
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class CurrencySourceFormatter : MemoryPackFormatter<CurrencySource>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref CurrencySource value)
    {
      CurrencySource.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref CurrencySource value)
    {
      CurrencySource.Deserialize(ref reader, ref value);
    }
  }
}
