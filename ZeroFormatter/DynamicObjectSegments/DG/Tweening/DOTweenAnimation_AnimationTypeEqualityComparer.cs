// Decompiled with JetBrains decompiler
// Type: ZeroFormatter.DynamicObjectSegments.DG.Tweening.DOTweenAnimation_AnimationTypeEqualityComparer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;

#nullable disable
namespace ZeroFormatter.DynamicObjectSegments.DG.Tweening;

public class DOTweenAnimation_AnimationTypeEqualityComparer : 
  IEqualityComparer<DOTweenAnimation.AnimationType>
{
  public bool Equals(DOTweenAnimation.AnimationType x, DOTweenAnimation.AnimationType y) => x == y;

  public int GetHashCode(DOTweenAnimation.AnimationType x) => (int) x;
}
