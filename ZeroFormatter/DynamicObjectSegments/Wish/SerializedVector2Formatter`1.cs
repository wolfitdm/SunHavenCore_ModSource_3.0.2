// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.SerializedVector2Formatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class SerializedVector2Formatter<TTypeResolver> : Formatter<TTypeResolver, SerializedVector2> where TTypeResolver : ITypeResolver, new()
{
  private readonly Formatter<TTypeResolver, float> formatter0;
  private readonly Formatter<TTypeResolver, float> formatter1;

  public override bool NoUseDirtyTracker
  {
    get => this.formatter0.NoUseDirtyTracker && this.formatter1.NoUseDirtyTracker;
  }

  public SerializedVector2Formatter()
  {
    this.formatter0 = Formatter<TTypeResolver, float>.Default;
    this.formatter1 = Formatter<TTypeResolver, float>.Default;
  }

  public virtual int? GetLength() => new int?(8);

  public override int Serialize(ref byte[] bytes, int offset, SerializedVector2 value)
  {
    BinaryUtil.EnsureCapacity(ref bytes, offset, 8);
    int num = offset;
    offset += this.formatter0.Serialize(ref bytes, offset, value.x);
    offset += this.formatter1.Serialize(ref bytes, offset, value.y);
    return offset - num;
  }

  public override SerializedVector2 Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 0;
    int byteSize1;
    double x = (double) this.formatter0.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    float num = this.formatter1.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    double y = (double) num;
    return new SerializedVector2((float) x, (float) y);
  }
}
