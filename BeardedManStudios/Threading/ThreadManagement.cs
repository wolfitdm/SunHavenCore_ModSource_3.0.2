// Decompiled with JetBrains decompiler
// Type: BeardedManStudios.Threading.ThreadManagement
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Threading;

#nullable disable
namespace BeardedManStudios.Threading;

public static class ThreadManagement
{
  public static int MainThreadId { get; private set; }

  public static int GetCurrentThreadId() => Thread.CurrentThread.ManagedThreadId;

  public static void Initialize()
  {
    ThreadManagement.MainThreadId = ThreadManagement.GetCurrentThreadId();
  }

  public static bool IsMainThread
  {
    get => ThreadManagement.GetCurrentThreadId() == ThreadManagement.MainThreadId;
  }
}
