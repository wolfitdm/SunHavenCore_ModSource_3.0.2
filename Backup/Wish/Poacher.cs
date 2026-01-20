// Decompiled with JetBrains decompiler
// Type: Wish.Poacher
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Poacher : NPCAI
{
  public bool IsArcher;
  public bool IsBSDGuard;
  public GameObject damageGO;
  private float microStunTime;

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, 10f, 10000f);
    if ((double) this.currentHealth > 10.0)
      return;
    this.Invincible = true;
    this.SetAIState(AIState.Still);
    this.FacingDirection = Direction.South;
    this.SetLayer(1, true);
    if (this.IsBSDGuard)
      this.animator.SetBool("KnockOut", true);
    this.damageGO.SetActive(false);
  }

  public override DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (damageInfo.damageType == DamageType.Enemy || this._dead || this.Invincible)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    float damage = damageInfo.damage;
    this._chaseTarget = damageInfo.sender;
    float knockBack = damageInfo.knockBack;
    damageInfo.knockBack = knockBack;
    if (this._aiState == AIState.Wander || this._aiState == AIState.Attack)
    {
      this.animation = 0;
      this.SetAIState(AIState.Chase);
    }
    this.SendDamage(damageInfo.damage, damageInfo.hitPoint, damageInfo.direction, knockBack, damageInfo.damageType, damageInfo.stun, damageInfo.crit, true);
    UnityAction<DamageInfo> onReceiveDamage = this.onReceiveDamage;
    if (onReceiveDamage != null)
      onReceiveDamage(damageInfo);
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f), DamageType.Player, damageInfo.crit);
    return new DamageHit()
    {
      hit = true,
      damageTaken = damage
    };
  }

  public void SendDamage(
    float damage,
    Vector3 hitPoint,
    Vector3 direction,
    float knockBack,
    DamageType damageType,
    bool stun,
    bool crit,
    bool fromLocalPlayer = true)
  {
    this.currentHealth -= damage;
    if ((double) this.currentHealth <= 10.0)
      this.currentHealth = 10f;
    if ((bool) (Object) this.enemyCanvas)
    {
      Tween healTween = this.healTween;
      if (healTween != null)
        healTween.Kill();
      this.enemyCanvas.healthSlider.DOValue(Mathf.Clamp(this.currentHealth / this._health, 0.0f, 1f), 0.125f);
      if ((bool) (Object) this.enemyCanvas.health)
        this.enemyCanvas.health.text = $"{((int) this.currentHealth).ToString()} / {this._health.ToString()}";
    }
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, this.DamageTextPosition, damageType, crit);
    knockBack = Mathf.Lerp(0.0f, knockBack, damage * 12f / this._health);
    switch (damageType)
    {
      case DamageType.Player:
      case DamageType.Enemy:
      case DamageType.Heal:
        if (this.ReceiveKnockback && this.CanMove)
        {
          if ((double) this._chaseMoveSpeed > 0.0)
            this._rigidBody.velocity = (Vector2) ((direction + this.transform.position - new Vector3(hitPoint.x, hitPoint.y - hitPoint.z) + new Vector3(0.0f, (float) (-(double) this.graphics.localPosition.z / 1.4142135381698608))).normalized * 6f * knockBack / this.knockbackResistance);
          if (this.alwaysMicroStun | stun || (double) knockBack >= 0.25 && (double) this.microStunTime < (double) Time.time - 2.5)
          {
            this.canChangeDirection = true;
            this._attacking = false;
            this.SetAnimationState(3, stun ? 1f : 0.25f);
            float num = stun ? 1f : 0.25f;
            this._hurtTimer.UpdateValue(num, true);
            ParticleManager.Instance.InstantiateAnimation(SingletonBehaviour<Prefabs>.Instance.stunParticles, this.enemyCanvas.transform.position + new Vector3(0.0f, -0.25f, 0.2f), num);
            this.microStunTime = Time.time;
          }
        }
        if (this._hitAudioClips != null && this._hitAudioClips.Count > 0)
        {
          AudioClipWithVolume audioClipWithVolume = this._hitAudioClips.RandomItem<AudioClipWithVolume>();
          AudioManager.Instance.PlayOneShot(audioClipWithVolume.audioClip, this.graphics.transform.position, audioClipWithVolume.volume);
          break;
        }
        break;
    }
    this.HandleHealth(fromLocalPlayer);
  }
}
