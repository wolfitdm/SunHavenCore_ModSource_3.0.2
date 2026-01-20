// Decompiled with JetBrains decompiler
// Type: BeardedManStudios.Threading.Task
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Threading;

#nullable disable
namespace BeardedManStudios.Threading;

public static class Task
{
  private static void QueueExpression(WaitCallback expression)
  {
    ThreadPool.QueueUserWorkItem(expression);
  }

  public static void Queue(Action expression, int delayOrSleep = 0)
  {
    Task.QueueExpression((WaitCallback) (state =>
    {
      if (delayOrSleep > 0)
        Thread.Sleep(delayOrSleep);
      expression();
    }));
  }

  public static void Sleep(int milliseconds) => Thread.Sleep(milliseconds);
}
