// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.SerializedVector4IntFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class SerializedVector4IntFormatter<TTypeResolver> : 
  Formatter<TTypeResolver, SerializedVector4Int>
  where TTypeResolver : ITypeResolver, new()
{
  private readonly Formatter<TTypeResolver, int> formatter0;
  private readonly Formatter<TTypeResolver, int> formatter1;
  private readonly Formatter<TTypeResolver, int> formatter2;
  private readonly Formatter<TTypeResolver, int> formatter3;

  public override bool NoUseDirtyTracker
  {
    get
    {
      return this.formatter0.NoUseDirtyTracker && this.formatter1.NoUseDirtyTracker && this.formatter2.NoUseDirtyTracker && this.formatter3.NoUseDirtyTracker;
    }
  }

  public SerializedVector4IntFormatter()
  {
    this.formatter0 = Formatter<TTypeResolver, int>.Default;
    this.formatter1 = Formatter<TTypeResolver, int>.Default;
    this.formatter2 = Formatter<TTypeResolver, int>.Default;
    this.formatter3 = Formatter<TTypeResolver, int>.Default;
  }

  public virtual int? GetLength() => new int?(16 /*0x10*/);

  public override int Serialize(ref byte[] bytes, int offset, SerializedVector4Int value)
  {
    BinaryUtil.EnsureCapacity(ref bytes, offset, 16 /*0x10*/);
    int num = offset;
    offset += this.formatter0.Serialize(ref bytes, offset, value.x);
    offset += this.formatter1.Serialize(ref bytes, offset, value.y);
    offset += this.formatter2.Serialize(ref bytes, offset, value.z);
    offset += this.formatter3.Serialize(ref bytes, offset, value.w);
    return offset - num;
  }

  public override SerializedVector4Int Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 0;
    int byteSize1;
    int x = this.formatter0.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    int num1 = this.formatter1.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    int num2 = this.formatter2.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    int num3 = this.formatter3.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    int y = num1;
    int z = num2;
    int w = num3;
    return new SerializedVector4Int(x, y, z, w);
  }
}
