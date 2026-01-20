// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.PlatformManager_PlatformsSupportedEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using Wish;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class PlatformManager_PlatformsSupportedEqualityComparer : 
  IEqualityComparer<PlatformManager.PlatformsSupported>
{
  public bool Equals(PlatformManager.PlatformsSupported x, PlatformManager.PlatformsSupported y)
  {
    return x == y;
  }

  public int GetHashCode(PlatformManager.PlatformsSupported x) => (int) x;
}
