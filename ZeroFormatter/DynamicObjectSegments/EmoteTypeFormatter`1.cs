// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.EmoteTypeFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments;

public class EmoteTypeFormatter<TTypeResolver> : Formatter<TTypeResolver, EmoteType> where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?(4);

  public override int Serialize(ref byte[] bytes, int offset, EmoteType value)
  {
    return BinaryUtil.WriteInt32(ref bytes, offset, (int) value);
  }

  public override EmoteType Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 4;
    return (EmoteType) BinaryUtil.ReadInt32(ref bytes, offset);
  }
}
