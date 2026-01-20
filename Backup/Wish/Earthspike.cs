// Decompiled with JetBrains decompiler
// Type: Wish.Earthspike
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class Earthspike : Entity
{
  [SerializeField]
  private Animator animator;

  public void Initialize(Vector2Int position, Direction direction, bool fromLocalPlayer = true)
  {
    this.animator.SetInteger("Direction", (int) direction);
    if (fromLocalPlayer)
      DOVirtual.DelayedCall(0.15f, (TweenCallback) (() =>
      {
        if (SingletonBehaviour<TileManager>.Instance.HasTile(position, ScenePortalManager.ActiveSceneIndex))
          return;
        SingletonBehaviour<TileManager>.Instance.HoeOrSetWateredIfRaining(position, ScenePortalManager.ActiveSceneIndex);
      }));
    DestroyUtilities.DestroyDebug((Object) this.gameObject, 1.25f);
  }
}
