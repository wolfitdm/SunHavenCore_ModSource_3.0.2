// Decompiled with JetBrains decompiler
// Type: BeardedManStudios.Source.Threading.IThreadRunner
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;

#nullable disable
namespace BeardedManStudios.Source.Threading;

public interface IThreadRunner
{
  void Execute(Action action);
}
