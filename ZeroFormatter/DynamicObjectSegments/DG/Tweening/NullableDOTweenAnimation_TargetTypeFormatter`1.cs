// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.DG.Tweening.NullableDOTweenAnimation_TargetTypeFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.DG.Tweening;

public class NullableDOTweenAnimation_TargetTypeFormatter<TTypeResolver> : 
  Formatter<TTypeResolver, DOTweenAnimation.TargetType?>
  where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?(5);

  public override int Serialize(ref byte[] bytes, int offset, DOTweenAnimation.TargetType? value)
  {
    BinaryUtil.WriteBoolean(ref bytes, offset, value.HasValue);
    if (value.HasValue)
      BinaryUtil.WriteInt32(ref bytes, offset + 1, (int) value.Value);
    else
      BinaryUtil.EnsureCapacity(ref bytes, offset, offset + 5);
    return 5;
  }

  public override DOTweenAnimation.TargetType? Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 5;
    return !BinaryUtil.ReadBoolean(ref bytes, offset) ? new DOTweenAnimation.TargetType?() : new DOTweenAnimation.TargetType?((DOTweenAnimation.TargetType) BinaryUtil.ReadInt32(ref bytes, offset + 1));
  }
}
