// Decompiled with JetBrains decompiler
// Type: Wish.BossCraftingSpawnBlobs
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossCraftingSpawnBlobs : MonoBehaviour
{
  [SerializeField]
  private GameObject target;
  [SerializeField]
  protected List<Projectile> projectiles;
  protected List<Tween> spawnTweens = new List<Tween>();
  [SerializeField]
  private int spawnAmt;

  public void SpawnBlob()
  {
    float num = 0.1f;
    for (int index = 0; index < this.spawnAmt; ++index)
    {
      if (index > 0)
        num = 1.1f;
      this.spawnTweens.Add(DOVirtual.DelayedCall(num + (float) index * 0.17f, (TweenCallback) (() => SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.projectiles[0], 11f, (Vector2) (this.transform.position + new Vector3(0.0f, 1f, 0.0f)), (Vector2) (this.target.transform.position + new Vector3(Random.Range(-3f, 3f), 0.0f, 0.0f)))), false));
    }
  }
}
