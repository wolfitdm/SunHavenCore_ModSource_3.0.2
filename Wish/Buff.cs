// Decompiled with JetBrains decompiler
// Type: Wish.Buff
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
namespace Wish;

public abstract class Buff
{
  public Entity entity;

  public abstract void StartBuff();

  public abstract void UpdateBuff();

  public abstract void RefreshBuff();

  public abstract void FinishBuff();

  public abstract bool Complete();
}
