// Decompiled with JetBrains decompiler
// Type: Wish.HouseData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
public class HouseData
{
  [Index(0)]
  public virtual int playerNumber { get; set; }

  [Index(1)]
  public virtual int tier { get; set; }

  [Index(2)]
  public virtual int roof { get; set; }

  [Index(3)]
  public virtual int roofColor { get; set; }

  [Index(4)]
  public virtual int windows { get; set; }

  [Index(5)]
  public virtual int windowsColor { get; set; }

  [Index(6)]
  public virtual int lanterns { get; set; }

  [Index(7)]
  public virtual int lanternsColor { get; set; }

  [Index(8)]
  public virtual int door { get; set; }

  [Index(9)]
  public virtual int doorColor { get; set; }

  [Index(10)]
  public virtual int trim { get; set; }

  [Index(11)]
  public virtual int trimColor { get; set; }

  [Index(12)]
  public virtual int wall { get; set; }

  [Index(13)]
  public virtual int wallColor { get; set; }

  [Index(14)]
  public virtual ulong playerID { get; set; }

  [Index(15)]
  public virtual string marriedNPC { get; set; }

  [Index(16 /*0x10*/)]
  public virtual int patio { get; set; }

  [Index(17)]
  public virtual int patioColor { get; set; }
}
