// Decompiled with JetBrains decompiler
// Type: ShuffleList.ExtensionsClass
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace ShuffleList;

internal static class ExtensionsClass
{
  private static Random rng = new Random();

  public static void Shuffle<T>(this IList<T> list)
  {
    int count = list.Count;
    while (count > 1)
    {
      --count;
      int index = ExtensionsClass.rng.Next(count + 1);
      T obj = list[index];
      list[index] = list[count];
      list[count] = obj;
    }
  }
}
