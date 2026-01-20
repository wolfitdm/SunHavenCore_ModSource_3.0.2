// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.NullablePlatformManager_PlatformsSupportedFormatter`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Wish;
using ZeroFormatter.Formatters;
using ZeroFormatter.Internal;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class NullablePlatformManager_PlatformsSupportedFormatter<TTypeResolver> : 
  Formatter<TTypeResolver, PlatformManager.PlatformsSupported?>
  where TTypeResolver : ITypeResolver, new()
{
  public virtual int? GetLength() => new int?(2);

  public override int Serialize(
    ref byte[] bytes,
    int offset,
    PlatformManager.PlatformsSupported? value)
  {
    BinaryUtil.WriteBoolean(ref bytes, offset, value.HasValue);
    if (value.HasValue)
      BinaryUtil.WriteByte(ref bytes, offset + 1, (byte) value.Value);
    else
      BinaryUtil.EnsureCapacity(ref bytes, offset, offset + 2);
    return 2;
  }

  public override PlatformManager.PlatformsSupported? Deserialize(
    ref byte[] bytes,
    int offset,
    DirtyTracker tracker,
    out int byteSize)
  {
    byteSize = 2;
    return !BinaryUtil.ReadBoolean(ref bytes, offset) ? new PlatformManager.PlatformsSupported?() : new PlatformManager.PlatformsSupported?((PlatformManager.PlatformsSupported) BinaryUtil.ReadByte(ref bytes, offset + 1));
  }
}
