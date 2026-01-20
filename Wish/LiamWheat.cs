// Decompiled with JetBrains decompiler
// Type: Wish.LiamWheat
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class LiamWheat : Plant, IDamageReceiver
{
  public static UnityAction onCutLiamWheat;

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.cropHit, this.transform.position);
    DestroyUtilities.DestroyDebug((Object) this.gameObject);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("LiamWheatCutCount", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("LiamWheatCutCount") + 1);
    UnityAction onCutLiamWheat = LiamWheat.onCutLiamWheat;
    if (onCutLiamWheat != null)
      onCutLiamWheat();
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  public Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f, 0.353553385f, -0.353553385f);
  }
}
