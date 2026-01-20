// Decompiled with JetBrains decompiler
// Type: Wish.Wood
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Wood : Decoration
{
  [Header("Rock Settings")]
  [SerializeField]
  protected float _health = 4f;
  [SerializeField]
  protected float _requiredPower;
  [SerializeField]
  protected float _experience = 1f;
  [SerializeField]
  protected ItemData _itemData;
  [SerializeField]
  protected Vector2 _dropRange = new Vector2(0.01f, 1.25f);
  [SerializeField]
  protected ParticleSystem _breakParticle;
  [SerializeField]
  private bool isHardwood;
  [SerializeField]
  private float regenRate;
  [SerializeField]
  protected ParticleSystem _regenParticle;
  private bool spawnRegenParticle;
  [SerializeField]
  protected AudioClip woodHitSound;
  [SerializeField]
  protected AudioClip _woodBreakSound;
  private Tween healTween;
  private Slider _healthSlider;
  private float _currentHealth;

  protected override void Awake()
  {
    base.Awake();
    this._currentHealth = this._health;
    this._healthSlider = this.GetComponentInChildren<Slider>();
    if (!(bool) (Object) this._healthSlider)
      return;
    this._healthSlider.value = 1f;
    this._healthSlider.gameObject.SetActive(false);
  }

  private void Update()
  {
    if (!this.isHardwood)
      return;
    this.RegenerateHealth();
  }

  private void RegenerateHealth()
  {
    Vector3 position = this.transform.position + new Vector3(1f, 0.75f, -1f);
    if ((double) this._currentHealth >= (double) this._health)
      return;
    this._currentHealth += this.regenRate * Time.deltaTime;
    this._currentHealth = Mathf.Min(this._currentHealth, this._health);
    this._healthSlider.DOValue(Mathf.Clamp(this._currentHealth / this._health, 0.0f, 1f), 0.125f);
    if (this.spawnRegenParticle)
      return;
    ParticleManager.Instance.InstantiateParticle(this._regenParticle, position, 2f);
    this.spawnRegenParticle = true;
    DOVirtual.DelayedCall(1f, (TweenCallback) (() => this.spawnRegenParticle = false));
  }

  public void Hit(float damage, float power, bool crit, bool hitFromLocalPlayer = true, bool homeIn = false)
  {
    Vector3 position = this.transform.position + new Vector3(0.5f, -0.15f, -1f);
    ParticleManager.Instance.InstantiateParticle(this._breakParticle, this.transform.position + new Vector3(0.5f, -0.15f, -1f));
    if ((double) power >= (double) this._requiredPower)
    {
      this.graphics.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
      Tween healTween = this.healTween;
      if (healTween != null)
        healTween.Kill();
      this._currentHealth -= damage;
      if (!hitFromLocalPlayer)
        FloatingTextManager.Instance.SpawnFloatingDamageText((int) Mathf.Min(damage, this._currentHealth), position, DamageType.Player, crit);
      else
        FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, position, DamageType.Player, crit);
      if ((bool) (Object) this._healthSlider)
      {
        this._healthSlider.gameObject.SetActive(true);
        this._healthSlider.DOValue(Mathf.Clamp(this._currentHealth / this._health, 0.0f, 1f), 0.125f);
      }
      this.healTween = DOVirtual.DelayedCall(20f, (TweenCallback) (() =>
      {
        if (!(bool) (Object) this._healthSlider)
          return;
        this._healthSlider.gameObject.SetActive(false);
      }));
      if (this.isHardwood & hitFromLocalPlayer && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Hardwood"))
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Hardwood_Name, ScriptLocalization.Tooltips_Hardwood_Text, new List<(Transform, Vector3, Direction)>(), 34, (UnityAction) (() =>
        {
          SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(34);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Hardwood", true);
        }));
    }
    if ((double) this._currentHealth <= 0.0)
    {
      this.Die(hitFromLocalPlayer, homeIn);
    }
    else
    {
      if (!(bool) (Object) this.woodHitSound)
        return;
      AudioManager.Instance.PlayOneShot(this.woodHitSound, this.transform.position);
    }
  }

  public void Die(bool hitFromLocalPlayer = true, bool homeIn = false)
  {
    if ((bool) (Object) this._woodBreakSound)
      AudioManager.Instance.PlayOneShot(this._woodBreakSound, this.transform.position);
    if (!hitFromLocalPlayer)
      return;
    this.HandleWoodDrop(homeIn);
  }

  protected virtual void HandleWoodDrop(bool homeIn)
  {
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex);
    Vector3 vector3 = new Vector3(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z);
    for (int index = 0; (double) index < (double) Random.Range(this._dropRange.x, this._dropRange.y); ++index)
      Pickup.Spawn(vector3.x, vector3.y, vector3.z, this._itemData.id, homeIn: homeIn);
    Player.Instance.AddEXP(ProfessionType.Exploration, this._experience);
  }
}
