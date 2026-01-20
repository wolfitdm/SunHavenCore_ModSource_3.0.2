// Decompiled with JetBrains decompiler
// Type: Wish.WaterSlime
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class WaterSlime : Decoration
{
  public Animator anim;

  public void Water()
  {
    this.anim.Play(nameof (Water));
    DOVirtual.DelayedCall(0.65f, (TweenCallback) (() => SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex)), false);
  }
}
