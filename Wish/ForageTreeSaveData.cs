// Decompiled with JetBrains decompiler
// Type: Wish.ForageTreeSaveData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
[Serializable]
public class ForageTreeSaveData
{
  [Index(0)]
  public virtual int stage { get; set; }

  [Index(1)]
  public virtual bool golden { get; set; }

  [Index(2)]
  public virtual bool spot1 { get; set; }

  [Index(3)]
  public virtual bool spot2 { get; set; }

  [Index(4)]
  public virtual bool spot3 { get; set; }
}
