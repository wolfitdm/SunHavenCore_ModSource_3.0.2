// Decompiled with JetBrains decompiler
// Type: Wish.TreeDamageable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TreeDamageable : Entity, IDamageReceiver
{
  [SerializeField]
  private Tree tree;
  [SerializeField]
  private bool isCobweb;
  [SerializeField]
  private bool isDropNotSilk;
  [SerializeField]
  private ItemData drop;

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType != DamageType.Player || damageInfo.hitType != HitType.Normal && damageInfo.hitType != HitType.Scythe)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    this.DropSilk();
    return new DamageHit() { hit = true, damageTaken = 1f };
  }

  public void DropSilk()
  {
    if (!this.tree.data.cobweb)
      return;
    if (!this.isDropNotSilk)
    {
      Pickup.Spawn(this.transform.position.x + 0.25f, this.transform.position.y, this.transform.position.z, 2005, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1f, spawnForce: -75f);
      if (this.isCobweb && GameSave.Exploration.GetNode("Exploration3b") && Utilities.Chance((float) ((double) GameSave.Exploration.GetNodeAmount("Exploration3b") * 0.30000001192092896 + 0.10000000149011612)))
        Pickup.Spawn(this.transform.position.x + 0.35f, this.transform.position.y, this.transform.position.z, 2005, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1f, spawnForce: -75f);
    }
    else
    {
      Pickup.Spawn(this.transform.position.x + 0.25f, this.transform.position.y, this.transform.position.z, this.drop.id, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1f, spawnForce: -75f);
      if (this.isCobweb && GameSave.Exploration.GetNode("Exploration3b") && Utilities.Chance((float) ((double) GameSave.Exploration.GetNodeAmount("Exploration3b") * 0.30000001192092896 + 0.10000000149011612)))
        Pickup.Spawn(this.transform.position.x + 0.35f, this.transform.position.y, this.transform.position.z, this.drop.id, bounceAnimation: Pickup.BounceAnimation.Fall, pickupTime: 1f, spawnForce: -75f);
    }
    Player.Instance.AddEXP(ProfessionType.Exploration, 8f);
    this.tree.data.cobweb = false;
    this.tree.SaveMeta();
    this.tree.SendNewMeta(this.tree.meta);
    this.tree.SetupForageables();
  }

  public Vector3 HitPosition => this.transform.position + new Vector3(0.25f, 0.125f, -0.125f);
}
