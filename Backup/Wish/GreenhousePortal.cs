// Decompiled with JetBrains decompiler
// Type: Wish.GreenhousePortal
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class GreenhousePortal : ScenePortalSpot
{
  protected override float UseTime => 0.9f;

  protected override void OnChangescene()
  {
    base.OnChangescene();
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.teleport, Player.Instance.transform.position, 1f);
    DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
    {
      GameObject gameObject = ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.greenhouseTeleportation, Player.Instance.Graphics.position);
      gameObject.transform.parent = Player.Instance.Graphics;
      gameObject.transform.localPosition = Vector3.zero + new Vector3(0.0416666679f, -1.53206468f);
    }));
    DOVirtual.DelayedCall(0.3f, (TweenCallback) (() => Player.Instance.HideGraphics()));
    DOVirtual.DelayedCall(this.UseTime + 1f, (TweenCallback) (() => Player.Instance.ShowGraphics()));
  }
}
