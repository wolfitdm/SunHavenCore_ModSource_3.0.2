// Decompiled with JetBrains decompiler
// Type: Wish.RecordPlayerData
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using ZeroFormatter;

#nullable disable
namespace Wish;

[ZeroFormattable]
public class RecordPlayerData
{
  [Index(0)]
  public virtual bool on { get; set; }

  [Index(1)]
  public virtual int recordID { get; set; }
}
