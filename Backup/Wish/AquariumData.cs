// Decompiled with JetBrains decompiler
// Type: Wish.AquariumData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
public class AquariumData
{
  [Index(0)]
  public virtual List<FishItem> fish { get; set; } = new List<FishItem>();
}
