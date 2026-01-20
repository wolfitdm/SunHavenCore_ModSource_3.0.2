// Decompiled with JetBrains decompiler
// Type: Wish.DamageCalculator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public static class DamageCalculator
{
  public static float CalculateFinalDamage(float damage, float defense, float damageReduction)
  {
    return Mathf.Max(0.0f, (damage - defense / 8f) * (float) (100.0 / (100.0 + (double) defense / 1.5)) * (1f - damageReduction));
  }
}
