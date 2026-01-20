// Decompiled with JetBrains decompiler
// Type: DG.Tweening.DOTweenCYInstruction
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace DG.Tweening;

public static class DOTweenCYInstruction
{
  public class WaitForCompletion : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active && !this.t.IsComplete();

    public WaitForCompletion(Tween tween) => this.t = tween;
  }

  public class WaitForRewind : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting
    {
      get
      {
        if (!this.t.active)
          return false;
        return !this.t.playedOnce || (double) this.t.position * (double) (this.t.CompletedLoops() + 1) > 0.0;
      }
    }

    public WaitForRewind(Tween tween) => this.t = tween;
  }

  public class WaitForKill : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active;

    public WaitForKill(Tween tween) => this.t = tween;
  }

  public class WaitForElapsedLoops : CustomYieldInstruction
  {
    private readonly Tween t;
    private readonly int elapsedLoops;

    public override bool keepWaiting
    {
      get => this.t.active && this.t.CompletedLoops() < this.elapsedLoops;
    }

    public WaitForElapsedLoops(Tween tween, int elapsedLoops)
    {
      this.t = tween;
      this.elapsedLoops = elapsedLoops;
    }
  }

  public class WaitForPosition : CustomYieldInstruction
  {
    private readonly Tween t;
    private readonly float position;

    public override bool keepWaiting
    {
      get
      {
        return this.t.active && (double) this.t.position * (double) (this.t.CompletedLoops() + 1) < (double) this.position;
      }
    }

    public WaitForPosition(Tween tween, float position)
    {
      this.t = tween;
      this.position = position;
    }
  }

  public class WaitForStart : CustomYieldInstruction
  {
    private readonly Tween t;

    public override bool keepWaiting => this.t.active && !this.t.playedOnce;

    public WaitForStart(Tween tween) => this.t = tween;
  }
}
