// Decompiled with JetBrains decompiler
// Type: Wish.Rock
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class Rock : Decoration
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
  protected ParticleSystem _breakParticle;
  [SerializeField]
  protected AudioClip _rockHitSound;
  [SerializeField]
  protected AudioClip _rockBreakSound;
  [SerializeField]
  private bool isHeavystone;
  [SerializeField]
  private float regenRate;
  [SerializeField]
  protected ParticleSystem _regenParticle;
  private bool spawnRegenParticle;
  [SerializeField]
  protected bool dropCoal = true;
  [SerializeField]
  protected float dropMultiplier = 1f;
  [SerializeField]
  protected Vector2 dropRange = new Vector2(1f, 2.25f);
  protected Animator _animator;
  public UnityAction onRockBreak;
  private Tween healTween;
  private Slider _healthSlider;
  private GameObject _sliderParent;
  private float _currentHealth;

  public bool Dying { get; private set; }

  public override void SetMeta(DecorationPositionData decorationData)
  {
    base.SetMeta(decorationData);
    if ((bool) (Object) MineGenerator2.Instance && MineGenerator2.Instance.tier < 60)
    {
      int num = MineGenerator2.Instance.tier / 10 * 10;
      this._health += (float) (int) Mathf.Pow((float) ((MineGenerator2.Instance.tier > 50 ? (double) (num + 15 + (num - 50) * 3) : (double) num) / 2.75 / 2.0), 1.6f);
    }
    this._currentHealth = this._health;
  }

  protected override void Awake()
  {
    base.Awake();
    this._animator = this.GetComponent<Animator>();
    this._currentHealth = this._health;
    this._healthSlider = this.GetComponentInChildren<Slider>();
    if ((bool) (Object) this._healthSlider)
    {
      this._healthSlider.value = 1f;
      this._sliderParent = this._healthSlider.transform.parent.gameObject;
      this._sliderParent.SetActive(false);
    }
    if (!(bool) (Object) this._animator)
      return;
    this.StartCoroutine(this.ShineRoutine());
  }

  private void Update()
  {
    if (!this.isHeavystone)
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

  public virtual void Hit(
    float damage,
    float power,
    bool crit,
    bool hitFromLocalPlayer = true,
    bool homeIn = false,
    float rustyKeyDropMultiplier = 1f,
    bool brokeUsingPickaxe = true)
  {
    Vector3 position = this.transform.position + new Vector3(0.5f, -0.15f, -1f);
    ParticleManager.Instance.InstantiateParticle(this._breakParticle, position);
    this.graphics.DOScale(new Vector3(1.1f, 0.9f, 1f), 0.35f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBounce);
    if ((double) power >= (double) this._requiredPower)
    {
      Tween healTween = this.healTween;
      if (healTween != null)
        healTween.Kill();
      this._currentHealth -= damage;
      if (!hitFromLocalPlayer)
        FloatingTextManager.Instance.SpawnFloatingDamageText((int) Mathf.Min(damage, this._currentHealth), position, DamageType.Player, crit);
      else
        FloatingTextManager.Instance.SpawnFloatingDamageText((int) damage, position, DamageType.Player, crit);
      if ((bool) (Object) this._sliderParent)
      {
        this._sliderParent.SetActive(true);
        this._healthSlider.DOValue(Mathf.Clamp(this._currentHealth / this._health, 0.0f, 1f), 0.125f);
      }
      this.healTween = DOVirtual.DelayedCall(20f, (TweenCallback) (() =>
      {
        if (!(bool) (Object) this._sliderParent)
          return;
        this._sliderParent.SetActive(false);
      }));
      if (this.isHeavystone & hitFromLocalPlayer && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Heavystone"))
        SingletonBehaviour<HelpTooltips>.Instance.SendNotification(ScriptLocalization.Heavystone_Name, ScriptLocalization.Tooltips_Heavystone_Text, new List<(Transform, Vector3, Direction)>(), 35, (UnityAction) (() =>
        {
          SingletonBehaviour<HelpTooltips>.Instance.CompleteNotification(35);
          SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("Heavystone", true);
        }));
    }
    if ((double) this._currentHealth <= 0.0)
    {
      this.Die(hitFromLocalPlayer, homeIn, rustyKeyDropMultiplier, brokeUsingPickaxe);
    }
    else
    {
      if (!(bool) (Object) this._rockHitSound)
        return;
      AudioManager.Instance.PlayOneShot(this._rockHitSound, this.transform.position);
    }
  }

  public void Die(
    bool hitFromLocalPlayer = true,
    bool homeIn = false,
    float rustyKeyDropMultiplier = 1f,
    bool brokeUsingPickaxe = true)
  {
    this.Dying = true;
    UnityAction onRockBreak = this.onRockBreak;
    if (onRockBreak != null)
      onRockBreak();
    if ((bool) (Object) this._rockBreakSound)
      AudioManager.Instance.PlayOneShot(this._rockBreakSound, this.transform.position);
    if (!hitFromLocalPlayer)
      return;
    this.HandleRockDrop(homeIn, rustyKeyDropMultiplier, brokeUsingPickaxe);
  }

  protected virtual void HandleRockDrop(
    bool homeIn,
    float rustyKeyDropMultiplier,
    bool brokeUsingPickaxe)
  {
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.Size, (int) ScenePortalManager.ActiveSceneIndex, sendEvent: !this.localOnly);
    Vector3 dropPosition = new Vector3(this.transform.position.x + 0.5f, this.transform.position.y + 0.707106769f, this.transform.position.z);
    float num1 = 0.0f;
    if (!((Object) this._itemData != (Object) null))
      return;
    if (this._itemData.id == 2001)
    {
      if (GameSave.Mining.GetNode("Mining1a") && Utilities.Chance(0.3f))
        num1 += (float) GameSave.Mining.GetNodeAmount("Mining1a");
      if (GameSave.Mining.GetNode("Mining5a") && Utilities.Chance(0.02f * (float) GameSave.Mining.GetNodeAmount("Mining5a")))
        Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, 1106, homeIn: homeIn);
      if (GameSave.Mining.GetNode("Mining1d") && Utilities.Chance(0.05f))
      {
        int progressIntCharacter = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("Mining1d");
        if (progressIntCharacter < 1 + GameSave.Mining.GetNodeAmount("Mining1d"))
        {
          Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, 1000, homeIn: homeIn);
          SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("Mining1d", progressIntCharacter + 1);
        }
      }
    }
    if (Utilities.Chance(3f / 1000f + Player.Instance.GetStat(StatType.BlackGemDropChance)))
      Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, 1005, homeIn: homeIn);
    if (GameSave.Mining.GetNode("Mining3a") && Utilities.Chance(0.1f * (float) GameSave.Mining.GetNodeAmount("Mining3a")))
      ++num1;
    float num2 = num1 + Random.Range(this.dropRange.x, this.dropRange.y) * this.dropMultiplier;
    if (this._itemData.id == 1107)
      num2 = 1f;
    for (int index = 1; (double) index <= (double) num2; ++index)
      Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, this._itemData.id, homeIn: homeIn);
    if (this.dropCoal)
    {
      if ((bool) (Object) MineGenerator2.Instance && MineGenerator2.Instance.tier > 50 && MineGenerator2.Instance.tier < 56 && Utilities.Chance(0.04f))
        Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, 1107, homeIn: homeIn);
      else if (Utilities.Chance(0.03f))
        Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, 1106, homeIn: homeIn);
    }
    if (GameSave.Mining.GetNode("Mining10a") && Utilities.Chance((float) (0.019999999552965164 + 0.019999999552965164 * (double) GameSave.Mining.GetNodeAmount("Mining10a"))))
    {
      for (int index = 0; index < 3; ++index)
        DOVirtual.DelayedCall((float) (0.20000000298023224 + 0.11999999731779099 * (double) index), (TweenCallback) (() => Pickup.Spawn(dropPosition.x, dropPosition.y, dropPosition.z, this._itemData.id)));
    }
    float mana = 0.0f;
    if (this._itemData.isGem && GameSave.Mining.GetNode("Mining9d"))
      mana += (float) (2 + 2 * GameSave.Mining.GetNodeAmount("Mining9d"));
    if (brokeUsingPickaxe && this._itemData.id == 2001 && GameSave.Mining.GetNode("Mining5d") || brokeUsingPickaxe && this._itemData.id == 2021 && GameSave.Mining.GetNode("Mining5d") || brokeUsingPickaxe && this._itemData.id == 2015 && GameSave.Mining.GetNode("Mining5d"))
      mana += (float) GameSave.Mining.GetNodeAmount("Mining5d");
    Player.Instance.AddMana(mana);
    Player.Instance.AddEXP(ProfessionType.Mining, this._experience);
    MineGenerator2.Instance?.AttemptToDropRustyKey(dropPosition, rustyKeyDropMultiplier);
    MineGenerator2.Instance?.AttemptToDropBook(dropPosition);
  }

  private IEnumerator ShineRoutine()
  {
    // ISSUE: reference to a compiler-generated field
    int num = this.\u003C\u003E1__state;
    Rock rock = this;
    if (num != 0)
    {
      if (num != 1)
        return false;
      // ISSUE: reference to a compiler-generated field
      this.\u003C\u003E1__state = -1;
      rock._animator.SetTrigger("Shine");
      rock.StartCoroutine(rock.ShineRoutine());
      return false;
    }
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = -1;
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E2__current = (object) new WaitForSeconds(Random.Range(2f, 12f));
    // ISSUE: reference to a compiler-generated field
    this.\u003C\u003E1__state = 1;
    return true;
  }
}
