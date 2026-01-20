// Decompiled with JetBrains decompiler
// Type: TMPro.SetPropertyUtility
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace TMPro;

internal static class SetPropertyUtility
{
  public static bool SetColor(ref Color currentValue, Color newValue)
  {
    if ((double) currentValue.r == (double) newValue.r && (double) currentValue.g == (double) newValue.g && (double) currentValue.b == (double) newValue.b && (double) currentValue.a == (double) newValue.a)
      return false;
    currentValue = newValue;
    return true;
  }

  public static bool SetEquatableStruct<T>(ref T currentValue, T newValue) where T : IEquatable<T>
  {
    if (currentValue.Equals(newValue))
      return false;
    currentValue = newValue;
    return true;
  }

  public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
  {
    if (currentValue.Equals((object) newValue))
      return false;
    currentValue = newValue;
    return true;
  }

  public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
  {
    if ((object) currentValue == null && (object) newValue == null || (object) currentValue != null && currentValue.Equals((object) newValue))
      return false;
    currentValue = newValue;
    return true;
  }
}
