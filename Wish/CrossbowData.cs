// Decompiled with JetBrains decompiler
// Type: Wish.CrossbowData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
public class CrossbowData
{
  [Index(0)]
  public virtual byte numArrows { get; set; }

  [Index(1)]
  public virtual byte arrowType { get; set; }

  [Index(2)]
  public virtual float arrowSpeed { get; set; }

  [Index(3)]
  public virtual byte useType { get; set; }

  [Index(4)]
  public virtual byte skillLevel { get; set; }
}
