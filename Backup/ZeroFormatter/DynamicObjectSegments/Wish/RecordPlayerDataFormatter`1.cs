// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.RecordPlayerDataFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;
using ZeroFormatter.Segments;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class RecordPlayerDataFormatter<TTypeResolver> : Formatter<TTypeResolver, RecordPlayerData> where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?();

  public override int Serialize(ref byte[] bytes, int offset, RecordPlayerData value)
  {
    if (value is IZeroFormatterSegment formatterSegment)
      return formatterSegment.Serialize(ref bytes, offset);
    if (value == null)
    {
      BinaryUtil.WriteInt32(ref bytes, offset, -1);
      return 4;
    }
    int startOffset = offset;
    offset += 16 /*0x10*/;
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, bool>(ref bytes, startOffset, offset, 0, value.on);
    offset += ObjectSegmentHelper.SerializeFromFormatter<TTypeResolver, int>(ref bytes, startOffset, offset, 1, value.recordID);
    return ObjectSegmentHelper.WriteSize(ref bytes, startOffset, offset, 1);
  }

  public override RecordPlayerData Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = BinaryUtil.ReadInt32(ref bytes, offset);
    if (byteSize != -1)
      return (RecordPlayerData) new RecordPlayerDataObjectSegment<TTypeResolver>(tracker, new ArraySegment<byte>(bytes, offset, byteSize));
    byteSize = 4;
    return (RecordPlayerData) null;
  }
}
