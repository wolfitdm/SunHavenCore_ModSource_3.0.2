// Decompiled with JetBrains decompiler
// Type: Wish.NPCPathState
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NPCPathState
{
  public List<PathDescription> currentpath = new List<PathDescription>();
  public List<PathDescription> queuedPath = new List<PathDescription>();
  public UnityAction onFinishedQueuedPath;
  public UnityAction onDestinationReached;
  public UnityAction onFinishedPath;
}
