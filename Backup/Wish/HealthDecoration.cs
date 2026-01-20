// Decompiled with JetBrains decompiler
// Type: Wish.HealthDecoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class HealthDecoration : Decoration, IDamageReceiver
{
  [Header("Health Settings")]
  public float health;
  public float exp = 1.5f;
  [SerializeField]
  protected bool doubleDamageFromScythe;
  [SerializeField]
  protected AudioClip hitSound;
  [SerializeField]
  protected AudioClip deathSound;
  [SerializeField]
  protected RandomArray drops;
  protected Slider _healthSlider;
  private GameObject _sliderParent;
  protected float _currentHealth;
  protected Tween healTween;
  [SerializeField]
  private ParticleSystem hitParticles;

  protected override void Awake()
  {
    base.Awake();
    this._currentHealth = this.health;
    this._healthSlider = this.GetComponentInChildren<Slider>();
    if (!(bool) (Object) this._healthSlider)
      return;
    this._healthSlider.value = 1f;
    this._sliderParent = this._healthSlider.transform.parent.gameObject;
    this._sliderParent.SetActive(false);
  }

  public virtual void Hit(float damage)
  {
    Tween healTween = this.healTween;
    if (healTween != null)
      healTween.Kill();
    this._currentHealth -= damage;
    if ((bool) (Object) this._healthSlider)
    {
      this._sliderParent.SetActive(true);
      this._healthSlider.DOValue(Mathf.Clamp(this._currentHealth / this.health, 0.0f, 1f), 0.2f).SetEase<TweenerCore<float, float, FloatOptions>>(Ease.OutQuad);
    }
    if ((bool) (Object) this.hitSound)
      AudioManager.Instance.PlayOneShot(this.hitSound, this.transform.position);
    if ((Object) this.hitParticles != (Object) null)
      this.hitParticles.Play();
    if ((double) this._currentHealth <= 0.0)
      this.Die();
    else
      this.healTween = DOVirtual.DelayedCall(10f, (TweenCallback) (() =>
      {
        if (!(bool) (Object) this._sliderParent)
          return;
        this._sliderParent.SetActive(false);
      }));
  }

  public virtual void Die()
  {
    if ((bool) (Object) this.deathSound)
      AudioManager.Instance.PlayOneShot(this.deathSound, this.transform.position);
    Player.Instance.AddEXP(ProfessionType.Farming, this.exp);
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    if (this.drops == null || this.drops.Length <= 0)
      return;
    int amount;
    ItemData itemData = this.drops.RandomItem(out amount);
    if (!((Object) itemData != (Object) null))
      return;
    Pickup.Spawn((float) ((double) this.transform.position.x + (double) this.Size.x / 2.0 / 6.0 - 0.5), this.transform.position.y, this.transform.position.z, itemData.id, amount);
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    float damage = Mathf.Max(damageInfo.damage / 10f, 1f);
    switch (damageInfo.hitType)
    {
      case HitType.Projectile:
        return new DamageHit()
        {
          hit = false,
          damageTaken = 0.0f
        };
      case HitType.Scythe:
        damage = this.doubleDamageFromScythe ? damage * 2f : damage;
        break;
    }
    this.Hit(damage);
    return new DamageHit()
    {
      hit = true,
      damageTaken = damage
    };
  }

  public Transform Transform => this.transform;
}
