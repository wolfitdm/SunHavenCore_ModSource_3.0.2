// Decompiled with JetBrains decompiler
// Type: Wish.WindTunnel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class WindTunnel : ScenePortalSpot
{
  protected override float UseTime => 0.5f;

  protected override void OnChangescene()
  {
    base.OnChangescene();
    this.UseWindTunnel();
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("WindTunnelOrb", false);
    Player.Instance.facingDirection = Direction.South;
  }

  public void UseWindTunnel() => this.GetComponentInChildren<Animator>().SetTrigger("Use");
}
