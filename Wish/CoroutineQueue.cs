// Decompiled with JetBrains decompiler
// Type: Wish.CoroutineQueue
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;

#nullable disable
namespace Wish;

public class CoroutineQueue
{
  private Queue<IEnumerator> coroutines;

  public CoroutineQueue() => this.coroutines = new Queue<IEnumerator>();

  public void EnqueueCoroutine(IEnumerator coroutine) => this.coroutines.Enqueue(coroutine);

  public IEnumerator ProcessCoroutines()
  {
    while (this.coroutines.Count > 0)
      yield return (object) this.coroutines.Dequeue();
  }
}
