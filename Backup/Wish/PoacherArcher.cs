// Decompiled with JetBrains decompiler
// Type: Wish.PoacherArcher
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PoacherArcher : MonoBehaviour
{
  [SerializeField]
  private Poacher bandit;

  public void ShootArrow()
  {
    Transform transform = Player.Instance.transform;
    if (!(bool) (Object) this.bandit.overrideProjectile)
      return;
    SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.bandit.overrideProjectile, this.bandit.projSpeed, this.transform, transform.GetComponent<Entity>(), Vector2.zero);
  }
}
