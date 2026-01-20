// Decompiled with JetBrains decompiler
// Type: Wish.BossMiningShardAttack
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossMiningShardAttack : MonoBehaviour
{
  private Rigidbody2D rb;
  public float speed;
  public float horizontalDir;
  public float verticalDir;
  private Vector2 velocity;

  private void Start()
  {
    this.velocity = new Vector2(this.horizontalDir * this.speed, this.verticalDir * this.speed);
    this.rb = this.GetComponent<Rigidbody2D>();
    this.rb.velocity = this.velocity;
    DOVirtual.DelayedCall(8f, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)), false);
  }

  private void Update()
  {
  }

  private void DoDamageToPlayer(float amt)
  {
    Player.Instance.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Enemy,
      dodge = false,
      hitPoint = Player.Instance.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform
    });
  }

  private void OnTriggerEnter2D(Collider2D col)
  {
    if (!(bool) (Object) col.GetComponent<Player>())
      return;
    this.DoDamageToPlayer((float) Random.Range(25, 33));
    DestroyUtilities.DestroyDebug((Object) this.gameObject);
  }
}
