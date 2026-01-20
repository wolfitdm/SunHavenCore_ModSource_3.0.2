// Decompiled with JetBrains decompiler
// Type: Wish.TreeData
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
public class TreeData : IMemoryPackable<TreeData>, IMemoryPackFormatterRegister
{
  [Index(0)]
  public virtual int x { get; set; }

  [Index(1)]
  public virtual int y { get; set; }

  [Index(2)]
  public virtual TreeState grown { get; set; }

  static TreeData() => TreeData.RegisterFormatter();

  [MemoryPack.Internal.Preserve]
  public static void RegisterFormatter()
  {
    if (!MemoryPackFormatterProvider.IsRegistered<TreeData>())
      MemoryPackFormatterProvider.Register<TreeData>((MemoryPackFormatter<TreeData>) new TreeData.TreeDataFormatter());
    if (!MemoryPackFormatterProvider.IsRegistered<TreeData[]>())
      MemoryPackFormatterProvider.Register<TreeData[]>((MemoryPackFormatter<TreeData[]>) new ArrayFormatter<TreeData>());
    if (MemoryPackFormatterProvider.IsRegistered<TreeState>())
      return;
    MemoryPackFormatterProvider.Register<TreeState>((MemoryPackFormatter<TreeState>) new UnmanagedFormatter<TreeState>());
  }

  [MemoryPack.Internal.Preserve]
  public static void Serialize<TBufferWriter>(
    ref MemoryPackWriter<TBufferWriter> writer,
    ref TreeData? value)
    where TBufferWriter : class, IBufferWriter<byte>
  {
    if (value == null)
      writer.WriteNullObjectHeader();
    else
      writer.WriteUnmanagedWithObjectHeader<int, int, TreeState>((byte) 3, value.x, value.y, value.grown);
  }

  [MemoryPack.Internal.Preserve]
  public static void Deserialize(ref MemoryPackReader reader, ref TreeData? value)
  {
    byte memberCount;
    if (!reader.TryReadObjectHeader(out memberCount))
    {
      value = (TreeData) null;
    }
    else
    {
      int num1;
      int num2;
      TreeState treeState;
      if (memberCount == (byte) 3)
      {
        if (value == null)
        {
          reader.ReadUnmanaged<int, int, TreeState>(out num1, out num2, out treeState);
          goto label_17;
        }
        num1 = value.x;
        num2 = value.y;
        treeState = value.grown;
        reader.ReadUnmanaged<int>(out num1);
        reader.ReadUnmanaged<int>(out num2);
        reader.ReadUnmanaged<TreeState>(out treeState);
      }
      else
      {
        if (memberCount > (byte) 3)
        {
          MemoryPackSerializationException.ThrowInvalidPropertyCount(typeof (TreeData), (byte) 3, memberCount);
          return;
        }
        if (value == null)
        {
          num1 = 0;
          num2 = 0;
          treeState = TreeState.None;
        }
        else
        {
          num1 = value.x;
          num2 = value.y;
          treeState = value.grown;
        }
        if (memberCount != (byte) 0)
        {
          reader.ReadUnmanaged<int>(out num1);
          if (memberCount != (byte) 1)
          {
            reader.ReadUnmanaged<int>(out num2);
            if (memberCount != (byte) 2)
              reader.ReadUnmanaged<TreeState>(out treeState);
          }
        }
        if (value == null)
          goto label_17;
      }
      value.x = num1;
      value.y = num2;
      value.grown = treeState;
      return;
label_17:
      value = new TreeData()
      {
        x = num1,
        y = num2,
        grown = treeState
      };
    }
  }

  [MemoryPack.Internal.Preserve]
  private sealed class TreeDataFormatter : MemoryPackFormatter<TreeData>
  {
    [MemoryPack.Internal.Preserve]
    public override void Serialize<TBufferWriter>(
      ref MemoryPackWriter<TBufferWriter> writer,
      ref TreeData value)
    {
      TreeData.Serialize<TBufferWriter>(ref writer, ref value);
    }

    [MemoryPack.Internal.Preserve]
    public override void Deserialize(ref MemoryPackReader reader, ref TreeData value)
    {
      TreeData.Deserialize(ref reader, ref value);
    }
  }
}
