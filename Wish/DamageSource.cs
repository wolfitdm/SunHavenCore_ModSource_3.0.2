// Decompiled with JetBrains decompiler
// Type: Wish.DamageSource
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Serialization;

#nullable disable
namespace Wish;

public class DamageSource : MonoBehaviour
{
  [SerializeField]
  public Vector2 _damageRange = new Vector2(5f, 10f);
  [SerializeField]
  protected DamageType _damageType;
  [SerializeField]
  protected HitType _hitType;
  [SerializeField]
  protected WeaponType _weaponType;
  [SerializeField]
  protected float _hitCooldown = 0.1f;
  [SerializeField]
  public float _knockBack = 1f;
  public bool stun;
  public bool trueDamage;
  [SerializeField]
  protected AudioClip _hitAudioClip;
  [SerializeField]
  protected List<GameObject> _hitParticles;
  [HideInInspector]
  public float damageMultiplier = 1f;
  [FormerlySerializedAs("attackDamageRatio")]
  public float damageRatio = 1f;
  [SerializeField]
  public bool fire;
  [SerializeField]
  public float fireDuration = 2.3f;
  public Transform sender;
  protected bool fromLocalPlayer = true;
  protected IStatUser _statUser;
  protected List<ReceiverHitCooldown> _enemiesHit = new List<ReceiverHitCooldown>();
  public List<DamageSource> connectedDamageSources = new List<DamageSource>();

  protected virtual void Update()
  {
    for (int index = 0; index < this._enemiesHit.Count; ++index)
    {
      this._enemiesHit[index].cooldown -= Time.deltaTime;
      if ((double) this._enemiesHit[index].cooldown <= 0.0 || this._enemiesHit[index].damageReceiver == null)
        this._enemiesHit.RemoveAt(index);
    }
  }

  protected virtual void OnEnable() => this._enemiesHit.Clear();

  protected void OnTriggerEnter2D(Collider2D collision) => this.OnTriggerStay2D(collision);

  protected virtual void OnTriggerStay2D(Collider2D collision)
  {
    if (!this.enabled)
      return;
    this.HitCharacter((UnityEngine.Object) collision.attachedRigidbody != (UnityEngine.Object) null ? collision.attachedRigidbody.gameObject : collision.gameObject);
  }

  protected virtual void HitCharacter(GameObject enemy)
  {
    IDamageReceiver hitCharacter = enemy.GetComponent<IDamageReceiver>();
    if (hitCharacter == null)
      return;
    if (this._weaponType == WeaponType.Spell)
      this._statUser = (IStatUser) Player.Instance;
    DamageHit damageHit = (DamageHit) null;
    if (this.fromLocalPlayer)
    {
      if (this._enemiesHit.Any<ReceiverHitCooldown>((Func<ReceiverHitCooldown, bool>) (x => x.damageReceiver == hitCharacter)))
        return;
      foreach (DamageSource connectedDamageSource in this.connectedDamageSources)
      {
        if (connectedDamageSource._enemiesHit.Any<ReceiverHitCooldown>((Func<ReceiverHitCooldown, bool>) (x => x.damageReceiver == hitCharacter)))
          return;
      }
      if (this._statUser != null && this.fromLocalPlayer)
      {
        bool flag1 = (double) this._statUser.GetStat(StatType.Crit) > (double) UnityEngine.Random.value;
        bool flag2 = (double) this._statUser.GetStat(StatType.StunChance) > (double) UnityEngine.Random.value;
        float num1 = this.damageMultiplier * (1f + this._statUser.GetStat(StatType.Power));
        float num2 = UnityEngine.Random.Range(Mathf.Lerp(this._damageRange.x, this._damageRange.y, this._statUser.GetStat(StatType.Accuracy)), this._damageRange.y);
        float num3 = this._weaponType != WeaponType.Spell ? num2 + this._statUser.GetStat(StatType.AttackDamage) * this.damageRatio : num2 + this._statUser.GetStat(StatType.SpellDamage) * this.damageRatio;
        switch (this._weaponType)
        {
          case WeaponType.Sword:
            num1 *= 1f + this._statUser.GetStat(StatType.SwordPower);
            break;
          case WeaponType.Crossbow:
            num1 *= 1f + this._statUser.GetStat(StatType.CrossbowPower);
            break;
          case WeaponType.Spell:
            num1 *= 1f + this._statUser.GetStat(StatType.SpellPower);
            break;
        }
        DamageInfo damageInfo = new DamageInfo()
        {
          damage = (float) (((double) num3 * (double) num1 + (double) this._statUser.GetStat(StatType.FlatDamage)) * (flag1 ? 1.5 + (double) this._statUser.GetStat(StatType.CritDamage) : 1.0)),
          damageType = this._damageType,
          hitType = this._hitType,
          hitPoint = this.transform.position,
          knockBack = this._knockBack * (1f + this._statUser.GetStat(StatType.Knockback)),
          sender = Player.Instance.transform,
          crit = flag1,
          stun = flag2 || this.stun,
          weaponType = this._weaponType,
          trueDamage = this.trueDamage,
          direction = this._weaponType == WeaponType.Sword ? Utilities.OffsetFromDirection(Player.Instance.facingDirection) : Utilities.OffsetFromDirection(Player.Instance.facingDirection) / 2f
        };
        if ((UnityEngine.Object) this._statUser == (UnityEngine.Object) Player.Instance)
        {
          this.ModifyDamageSourceFromSkills(damageInfo, hitCharacter);
          if (hitCharacter is IBuffReceiver buffReceiver)
            this.ApplyDebuffs(damageInfo, buffReceiver, enemy.GetComponent<Entity>());
          Player.Instance.PreHit(damageInfo, hitCharacter);
        }
        damageHit = hitCharacter.ReceiveDamage(damageInfo);
        if ((UnityEngine.Object) this._statUser == (UnityEngine.Object) Player.Instance && hitCharacter is EnemyAI)
        {
          Player.Instance.Hit(Time.time, damageInfo, hitCharacter);
          if (Utilities.Chance(0.05f))
          {
            switch (this._weaponType)
            {
              case WeaponType.Sword:
                Player.Instance.Heal(this._statUser.GetStat(StatType.MeleeLifesteal));
                break;
              case WeaponType.Crossbow:
              case WeaponType.Spell:
                Player.Instance.Heal(this._statUser.GetStat(StatType.RangedLifeSteal));
                break;
            }
          }
          if (GameSave.CurrentCharacter.race == (byte) 2 && Utilities.Chance(this._weaponType == WeaponType.Sword ? 0.06f : 0.03f))
            Player.Instance.Heal(1f);
        }
      }
      else
        damageHit = hitCharacter.ReceiveDamage(new DamageInfo()
        {
          damage = UnityEngine.Random.Range(this._damageRange.x, this._damageRange.y) * this.damageMultiplier,
          damageType = this._damageType,
          hitType = this._hitType,
          hitPoint = this.transform.position,
          knockBack = this._knockBack,
          sender = (UnityEngine.Object) this.sender == (UnityEngine.Object) null ? this.transform : this.sender,
          crit = false,
          stun = this.stun,
          weaponType = this._weaponType,
          trueDamage = this.trueDamage
        });
      if (hitCharacter is Player player && (UnityEngine.Object) player == (UnityEngine.Object) Player.Instance && this._damageType == DamageType.Enemy && this.gameObject.layer == LayerMask.NameToLayer("EnemyDamageSource"))
        Player.Instance.Hit(Time.time);
      this._enemiesHit.Add(new ReceiverHitCooldown()
      {
        cooldown = this._hitCooldown,
        damageReceiver = hitCharacter
      });
    }
    if ((bool) (UnityEngine.Object) this._hitAudioClip && (damageHit == null || damageHit.hit))
      AudioManager.Instance.PlayOneShot(this._hitAudioClip, this.transform.position, 0.035f, pitchMin: 0.85f);
    if ((damageHit == null || damageHit.hit) && this._hitParticles != null && this._hitParticles.Count > 0)
    {
      Vector2 vector2 = new Vector2(UnityEngine.Random.Range(-0.25f, 0.25f), UnityEngine.Random.Range(-0.125f, 0.125f));
      ParticleManager.Instance.InstantiateAnimation(this._hitParticles[UnityEngine.Random.Range(0, this._hitParticles.Count)], hitCharacter.HitPosition + new Vector3(vector2.x, vector2.y - 0.25f, -0.25f - vector2.y));
    }
    if (damageHit != null && !damageHit.hit)
      return;
    this.OnSuccesfulHit();
  }

  public void SetStatUser(IStatUser statUser)
  {
    this._statUser = statUser;
    if (!(this._statUser is Player statUser1) || statUser1.IsOwner)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
  }

  public void SetupForNonLocalPlayer() => this.fromLocalPlayer = false;

  public virtual void OnSuccesfulHit()
  {
  }

  public void AddEnemyHit(IDamageReceiver receiver)
  {
    this._enemiesHit.Add(new ReceiverHitCooldown()
    {
      cooldown = this._hitCooldown,
      damageReceiver = receiver
    });
  }

  private void ModifyDamageSourceFromSkills(DamageInfo damageInfo, IDamageReceiver receiver)
  {
    if (!damageInfo.crit)
      return;
    if (damageInfo.weaponType == WeaponType.Spell && GameSave.Combat.GetNode("Combat9a"))
      damageInfo.damage *= (float) ((1.5 + 0.10000000149011612 * (double) GameSave.Combat.GetNodeAmount("Combat9a")) / 1.5);
    if (damageInfo.weaponType != WeaponType.Sword || !GameSave.Combat.GetNode("Combat9b"))
      return;
    damageInfo.damage *= (float) ((1.5 + 0.10000000149011612 * (double) GameSave.Combat.GetNodeAmount("Combat9b")) / 1.5);
  }

  private void ApplyDebuffs(DamageInfo damageInfo, IBuffReceiver buffReceiver, Entity entity)
  {
    float num = 1f;
    if (this.fire)
    {
      DamageInfo damageInfo1 = new DamageInfo()
      {
        damage = damageInfo.damage * 0.075f,
        damageType = DamageType.PlayerBleed,
        sender = damageInfo.sender,
        trueDamage = true,
        canReflect = false
      };
      IBuffReceiver buffReceiver1 = buffReceiver;
      BurnBuff burnBuff = new BurnBuff();
      burnBuff.damageInfo = damageInfo1;
      burnBuff.entity = entity;
      burnBuff.timeBetweenBleeds = 0.98f;
      burnBuff.duration = this.fireDuration;
      buffReceiver1.ReceiveBuff(BuffType.Burn, (Buff) burnBuff);
    }
    damageInfo.damage *= num;
  }

  public void SetDamageType(DamageType damageType) => this._damageType = damageType;
}
