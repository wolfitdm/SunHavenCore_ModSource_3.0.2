// Decompiled with JetBrains decompiler
// Type: Wish.Crate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Crate : MonoBehaviour, IInitializeOnSceneLoad, IDamageReceiver
{
  public Progress progress;
  public int number = -1;
  [SerializeField]
  protected List<RandomArray> lootTable;
  [SerializeField]
  protected AudioClip pickupSound;

  private void Awake() => this.gameObject.SetActive(false);

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progress.progressID + (this.number >= 0 ? this.number.ToString() : "")))
      this.SetActive();
    else
      this.gameObject.SetActive(false);
  }

  public int Order => 50;

  private void SetActive() => this.gameObject.SetActive(true);

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType != DamageType.Player || damageInfo.hitType != HitType.Normal && damageInfo.hitType != HitType.Scythe)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    this.Break();
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  public void Break()
  {
    for (int index = 0; index < 1; ++index)
    {
      foreach (RandomArray randomArray in this.lootTable)
      {
        if (randomArray.Length > 0)
        {
          int amount;
          ItemData itemData = randomArray.RandomItem(out amount);
          if ((Object) itemData != (Object) null)
            Pickup.Spawn(this.HitPosition, itemData.id, amount);
        }
      }
    }
    AudioManager.Instance.PlayOneShot(this.pickupSound, this.HitPosition);
    this.gameObject.SetActive(false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progress.progressID, true);
  }

  public Vector3 HitPosition => this.transform.position + new Vector3(0.5f, 0.5f);
}
