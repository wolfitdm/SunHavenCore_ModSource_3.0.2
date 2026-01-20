// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.StatFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class StatFormatter<TTypeResolver> : Formatter<TTypeResolver, Stat> where TTypeResolver : ITypeResolver, new()
{
  private readonly Formatter<TTypeResolver, StatType> formatter0;
  private readonly Formatter<TTypeResolver, float> formatter1;

  public override bool NoUseDirtyTracker
  {
    get => this.formatter0.NoUseDirtyTracker && this.formatter1.NoUseDirtyTracker;
  }

  public StatFormatter()
  {
    this.formatter0 = Formatter<TTypeResolver, StatType>.Default;
    this.formatter1 = Formatter<TTypeResolver, float>.Default;
  }

  public virtual int? GetLength() => new int?(8);

  public override int Serialize(ref byte[] bytes, int offset, Stat value)
  {
    BinaryUtil.EnsureCapacity(ref bytes, offset, 8);
    int num = offset;
    offset += this.formatter0.Serialize(ref bytes, offset, value.statType);
    offset += this.formatter1.Serialize(ref bytes, offset, value.value);
    return offset - num;
  }

  public override Stat Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 0;
    int byteSize1;
    int num1 = (int) this.formatter0.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    float num2 = this.formatter1.Deserialize(ref bytes, offset, tracker, out byteSize1);
    offset += byteSize1;
    byteSize += byteSize1;
    double num3 = (double) num2;
    return new Stat((StatType) num1, (float) num3);
  }
}
