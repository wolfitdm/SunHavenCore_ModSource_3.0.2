// Decompiled with JetBrains decompiler
// Type: Wish.DestructibleDecoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;

#nullable disable
namespace Wish;

public class DestructibleDecoration : HealthDecoration
{
  [SerializeField]
  private Animator anim;
  [SerializeField]
  private float delay;
  [SerializeField]
  private BoxCollider2D bCol;
  [SerializeField]
  private Vector2 spawnOffset;

  public override void Die()
  {
    this.anim.Play("Explode");
    if ((bool) (Object) this.deathSound)
      AudioManager.Instance.PlayOneShot(this.deathSound, this.transform.position);
    this.AddHealthAndMana();
    Player.Instance.lastPickupTime = Time.time;
    this.bCol.enabled = false;
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    Player.Instance.AddEXP(ProfessionType.Exploration, 1f);
    if (this.drops != null && this.drops.Length > 0)
    {
      int amount;
      ItemData itemData = this.drops.RandomItem(out amount);
      if ((Object) itemData != (Object) null)
        Pickup.Spawn(this.transform.position.x + this.spawnOffset.x, this.transform.position.y + this.spawnOffset.y, this.transform.position.z, itemData.id, amount, true);
    }
    DOVirtual.DelayedCall(this.delay, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
  }

  protected void AddHealthAndMana()
  {
    int nodeAmount = GameSave.Exploration.GetNodeAmount("Exploration4c");
    if (nodeAmount <= 0)
      return;
    Player.Instance.Heal((float) nodeAmount);
    Player.Instance.AddMana((float) nodeAmount);
  }
}
