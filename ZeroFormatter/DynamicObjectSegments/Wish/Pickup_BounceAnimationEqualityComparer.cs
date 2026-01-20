// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.Wish.Pickup_BounceAnimationEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using Wish;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.Wish;

public class Pickup_BounceAnimationEqualityComparer : IEqualityComparer<Pickup.BounceAnimation>
{
  public bool Equals(Pickup.BounceAnimation x, Pickup.BounceAnimation y) => x == y;

  public int GetHashCode(Pickup.BounceAnimation x) => (int) x;
}
