// Decompiled with JetBrains decompiler
// Type: Wish.Weapon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
namespace Wish;

public class Weapon : UseItem
{
  [Header("Weapon Settings")]
  [SerializeField]
  protected float _moveSpeedWhileAttacking = 1f;
  [SerializeField]
  protected float _jumpHeightWhileAttacking = 1f;
  [SerializeField]
  protected float _attackLockout = 0.5f;
  [SerializeField]
  protected WeaponType _weaponType;
  [SerializeField]
  protected bool _isMetalTool;
  [Space]
  [SerializeField]
  protected List<DamageSource> _damageSources = new List<DamageSource>();
  [Header("Animation Setttings")]
  [SerializeField]
  protected bool _useAnimation = true;
  [SerializeField]
  protected UnityEngine.AnimationClip _attackAnimation;
  [SerializeField]
  protected float _animationLength;
  [SerializeField]
  protected WeaponHold _weaponHold;
  [SerializeField]
  protected float _frameRate = 12f;
  [SerializeField]
  protected AudioClip _swingAudio;
  [SerializeField]
  protected float swingAudioVolume = 2f;
  [SerializeField]
  protected float _swingSoundDelay;
  [SerializeField]
  protected SwingAnimation _swingAnimation;
  protected bool _attacking;
  protected bool _canAttack = true;
  protected FloatRef speedFloatRef;
  protected FloatRef jumpFloatRef;
  protected Coroutine _attackAnimationRoutine;
  protected ToolData toolData;

  protected virtual float AttackLockout => this._attackLockout;

  protected virtual float AttackAnimationDuration
  {
    get
    {
      return (this._useAnimation ? this._attackAnimation.length : this._animationLength) / this.AttackSpeed();
    }
  }

  public WeaponHold WeaponHold => this._weaponHold;

  public SwingAnimation SwingAnimation => this._swingAnimation;

  public bool Attacking => this._attacking;

  public override bool Using => this.Attacking;

  public virtual float AttackSpeed()
  {
    if (!(bool) (UnityEngine.Object) this.player)
      return 1f;
    switch (this._weaponType)
    {
      case WeaponType.Sword:
      case WeaponType.Crossbow:
        return (float) ((double) this.player.GetStat(StatType.AttackSpeed) * (double) this._frameRate / 12.0) * this.MountAttackSpeed;
      case WeaponType.Spell:
        return (float) ((double) this.player.GetStat(StatType.SpellAttackSpeed) * (double) this._frameRate / 12.0);
      default:
        return (float) ((double) this.player.GetStat(StatType.AttackSpeed) * (double) this._frameRate / 12.0 * (double) this.MountAttackSpeed * (!this._isMetalTool || !GameSave.Mining.GetNode("Mining2b") ? 1.0 : 1.0099999904632568 + 0.029999999329447746 * (double) GameSave.Mining.GetNodeAmount("Mining2b")));
    }
  }

  public float MountAttackSpeed
  {
    get
    {
      if (!this.player.Mounted)
        return 1f;
      switch (GameSave.Exploration.GetNodeAmount("Exploration9a"))
      {
        case 1:
          return 0.7f;
        case 2:
          return 0.85f;
        default:
          return 1f;
      }
    }
  }

  public override void SetItemData(ItemData itemData)
  {
    if (!(itemData is ToolData toolData))
      return;
    this.toolData = toolData;
  }

  public override void SetPlayer(Player player)
  {
    base.SetPlayer(player);
    if (player.IsOwner)
      return;
    DamageSource component = this.GetComponent<DamageSource>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) component);
  }

  protected virtual void OnEnable()
  {
    if ((bool) (UnityEngine.Object) Player.Instance && this._damageSources != null)
    {
      foreach (DamageSource damageSource in this._damageSources)
        damageSource.SetStatUser((IStatUser) Player.Instance);
    }
    this._attacking = false;
  }

  protected virtual bool Attack(Vector2 offset, bool ignoreCanAttack = false)
  {
    if (!ignoreCanAttack && !this._canAttack || !this.isActiveAndEnabled)
      return false;
    if (this._attackAnimationRoutine != null)
    {
      this.StopCoroutine(this._attackAnimationRoutine);
      this.FinishAttackAnimation();
    }
    this._attackAnimationRoutine = this.StartCoroutine(this.AttackAnimationRoutine(this.GetAttackDirection(offset)));
    this.StartCoroutine(this.AttackLockoutRoutine());
    return true;
  }

  protected IEnumerator AttackLockoutRoutine()
  {
    this._canAttack = false;
    yield return (object) new WaitForSeconds(this.AttackLockout / this.AttackSpeed());
    this._canAttack = true;
  }

  protected IEnumerator AttackAnimationRoutine(Direction facingDirection)
  {
    Weapon weapon = this;
    weapon._attacking = true;
    if (weapon.player.Mounted && !GameSave.Exploration.GetNode("Exploration9a"))
      weapon.player.UnMount();
    weapon.player.overrideFacingDirection = true;
    weapon.player.facingDirection = facingDirection;
    weapon.speedFloatRef = new FloatRef()
    {
      value = weapon._moveSpeedWhileAttacking
    };
    weapon.jumpFloatRef = new FloatRef()
    {
      value = weapon._jumpHeightWhileAttacking
    };
    weapon.player.moveSpeedMultipliers.Add(weapon.speedFloatRef);
    weapon.player.jumpMultipliers.Add(weapon.jumpFloatRef);
    if ((bool) (UnityEngine.Object) weapon._swingAudio)
      weapon.PlaySwingAudio();
    if ((double) weapon.AttackAnimationDuration == -1.0)
    {
      while (true)
        yield return (object) null;
    }
    else
    {
      yield return (object) new WaitForSeconds(weapon.AttackAnimationDuration);
      weapon.FinishAttackAnimation();
    }
  }

  public void PlaySwingAudio()
  {
    DOVirtual.DelayedCall(this._swingSoundDelay / this.AttackSpeed(), (TweenCallback) (() => AudioManager.Instance.PlayOneShot(this._swingAudio, this.transform.position, this.swingAudioVolume, pitchMin: 0.9f)));
  }

  protected virtual void Update()
  {
    if (this.speedFloatRef != null)
      this.speedFloatRef.value = Mathf.Lerp(this.speedFloatRef.value, this.player.Grounded ? 0.0f : this._moveSpeedWhileAttacking, Time.deltaTime * 8f);
    if (this.jumpFloatRef == null)
      return;
    if (this.player.Grounded && (double) this._jumpHeightWhileAttacking <= 0.30000001192092896)
      this.jumpFloatRef.value = 0.0f;
    else
      this.jumpFloatRef.value = this._jumpHeightWhileAttacking;
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    this.Attack(mousePosition, true);
  }

  protected virtual void OnDisable()
  {
    if (!(bool) (UnityEngine.Object) this.player)
      return;
    this.player.overrideFacingDirection = false;
    this.player.moveSpeedMultipliers.Remove(this.speedFloatRef);
    this.player.jumpMultipliers.Remove(this.jumpFloatRef);
  }

  protected virtual Direction GetAttackDirection(Vector2 direction)
  {
    return (double) Mathf.Abs(direction.x) <= (double) Mathf.Abs(direction.y / 1.41421354f) ? ((double) Mathf.Sign(direction.y) == 1.0 ? Direction.North : Direction.South) : ((double) Mathf.Sign(direction.x) == 1.0 ? Direction.East : Direction.West);
  }

  protected void FinishAttackAnimation()
  {
    this.player.overrideFacingDirection = false;
    this._attacking = false;
    this.player.moveSpeedMultipliers.Remove(this.speedFloatRef);
    this.player.jumpMultipliers.Remove(this.jumpFloatRef);
  }

  public string TranslateProfession(string profession)
  {
    switch (profession)
    {
      case "Combat":
        return ScriptLocalization.Skills_Combat;
      case "Fishing":
        return ScriptLocalization.Skills_Fishing;
      case "Farming":
        return ScriptLocalization.Skills_Farming;
      case "Exploration":
        return ScriptLocalization.Skills_Exploration;
      case "Mining":
        return ScriptLocalization.Skills_Mining;
      default:
        return (string) null;
    }
  }

  protected bool AttemptToUseTool()
  {
    if (!(bool) (UnityEngine.Object) this.toolData || this.toolData.requiredLevel <= 0 || SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[this.toolData.profession].level >= this.toolData.requiredLevel)
      return true;
    SingletonBehaviour<NotificationStack>.Instance.SendNotification($"{ScriptLocalization.SkillLevelNotHighEnough.Replace("1111", this.TranslateProfession(this.toolData.profession.ToString()))} {this.toolData.FormattedName}!");
    return false;
  }

  protected Vector2 ModifyOffsetToFirstEnemy(Vector2 offset)
  {
    if (MouseVisualManager.UsingController)
    {
      List<EnemyAI> source = Utilities.EnemyCast(Utilities.MousePosition(5f), 6.5f);
      if (source.Count > 0)
        offset = (Vector2) (source.OrderBy<EnemyAI, float>((Func<EnemyAI, float>) (x => Vector2.Distance((Vector2) (this.player.Graphics.position + new Vector3(0.0f, 0.625f, -0.625f)), (Vector2) (x.transform.position + new Vector3(0.5f, 0.5f))))).ToList<EnemyAI>()[0].transform.position - this.player.Graphics.position);
    }
    return offset;
  }
}
