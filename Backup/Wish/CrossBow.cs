// Decompiled with JetBrains decompiler
// Type: Wish.CrossBow
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class CrossBow : Weapon
{
  [SerializeField]
  private Sprite[] _crossBowSprites;
  [Header("Arrow Settings")]
  [SerializeField]
  private GameObject _arrowPrefab;
  [SerializeField]
  private GameObject _fireArrowPrefab;
  [SerializeField]
  private GameObject _lightningArrowPrefab;
  [SerializeField]
  private float _arrowSpeed;
  [SerializeField]
  private float damage;
  [SerializeField]
  private float timeBetweenArrows = 0.05f;
  [SerializeField]
  private int bonusArrows;
  private SpriteRenderer _spriteRenderer;
  protected Animator _animator;

  protected virtual void Awake()
  {
    this._spriteRenderer = this.GetComponent<SpriteRenderer>();
    this._animator = this.GetComponent<Animator>();
    this.transform.DOScale(Vector3.one, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutBack).From<Vector3, Vector3, VectorOptions>(new Vector3(0.1f, 0.1f, 0.1f));
  }

  protected override void Update()
  {
    base.Update();
    this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    this._animator.SetBool("Swinging", this.Attacking);
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  public override void Use1()
  {
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    if (!this.Attack(offset))
      return;
    byte arrowType = this.GetArrowType();
    byte num = 1;
    float arrowSpeed = this.GetArrowSpeed();
    if (GameSave.Combat.GetNode("Combat2c"))
      ++num;
    if (GameSave.Combat.GetNode("Combat5c"))
      ++num;
    byte numArrows = (byte) ((uint) num + (uint) this.bonusArrows);
    this.ShootCrossbowArrows(offset, arrowType, numArrows, arrowSpeed, true);
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent == null)
      return;
    useEvent(offset, ZeroFormatterSerializer.Serialize<CrossbowData>(new CrossbowData()
    {
      numArrows = numArrows,
      arrowType = arrowType,
      arrowSpeed = arrowSpeed
    }));
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    byte numArrows = 0;
    byte arrowType = 0;
    float speed = 1f;
    byte num = 0;
    byte skillLevel = 1;
    CrossbowData data;
    if (UseItem.DeserializeMeta<CrossbowData>(meta, out data))
    {
      numArrows = data.numArrows;
      arrowType = data.arrowType;
      speed = data.arrowSpeed;
      num = data.useType;
      skillLevel = data.skillLevel;
    }
    this.Attack(offset, true);
    if (num == (byte) 0)
      this.ShootCrossbowArrows(offset, arrowType, numArrows, speed, false);
    else
      this.ArrowStorm(offset, speed, arrowType, (int) skillLevel, false);
  }

  private void ShootCrossbowArrows(
    Vector2 offset,
    byte arrowType,
    byte numArrows,
    float speed,
    bool fromLocalPlayer)
  {
    float angle = Utilities.AngleFromOffset(offset);
    float num = 0.15f;
    DOVirtual.DelayedCall(num / this.AttackSpeed(), (TweenCallback) (() => this.FireArrow(angle, arrowType, (int) numArrows, speed, 1f, fromLocalPlayer)));
    for (int index1 = 0; index1 < (int) numArrows - 1; ++index1)
    {
      int index = index1;
      DOVirtual.DelayedCall((num + (float) (1 + index) * this.timeBetweenArrows * Mathf.Clamp((float) (1.0 - (double) numArrows / 10.0), 0.0f, 1f)) / this.AttackSpeed(), (TweenCallback) (() => this.FireArrow(angle - (index % 2 == 0 ? 0.5f : -0.5f), arrowType, (int) numArrows, speed, 0.0f, fromLocalPlayer))).SetUpdate<Tween>(false);
    }
  }

  public override void UseDown2()
  {
    if (!this.AttemptToUseTool() || !GameSave.Combat.GetNode("Combat6c"))
      return;
    Vector2 offset = this.GetOffset(this.player.transform.position + Vector3.up * 1.25f);
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat6c");
    int mana = 9 + 3 * nodeAmount;
    if ((double) Player.Instance.Mana < (double) mana || !this.Attack(offset))
      return;
    byte arrowType = this.GetArrowType();
    float arrowSpeed = this.GetArrowSpeed();
    this.ArrowStorm(offset, arrowSpeed, arrowType, nodeAmount);
    Player.Instance.UseMana((float) mana);
  }

  public void FireArrow(
    float angle,
    byte arrowType,
    int numArrows,
    float speed,
    float knockback,
    bool localPlayer = true)
  {
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.crossbowShoot, this.transform.position, 0.3f, 0.025f);
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.GetArrowPrefab(arrowType), this.transform.position, Quaternion.Euler(0.0f, 0.0f, angle));
    gameObject.transform.GetChild(0).GetChild(0).gameObject.SetActive(false);
    gameObject.transform.localScale = new Vector3(Mathf.Lerp(1f, 1.41421354f, Mathf.Abs(Mathf.Sin(angle * ((float) Math.PI / 180f)))), Mathf.Lerp(1f, 1.41421354f, Mathf.Abs(Mathf.Cos(angle * ((float) Math.PI / 180f)))), 1f);
    Vector3 vector3 = (Vector3) new Vector2(speed * this._arrowSpeed * Mathf.Cos(angle * ((float) Math.PI / 180f)), speed * this._arrowSpeed * Mathf.Sin(angle * ((float) Math.PI / 180f)));
    gameObject.transform.position += vector3.normalized / 2f;
    gameObject.GetComponent<Rigidbody2D>().velocity = (Vector2) vector3;
    LightFlicker light = gameObject.GetComponentInChildren<LightFlicker>();
    if ((bool) (UnityEngine.Object) light)
      DOVirtual.Float(0.0f, 0.7f, 0.5f, (TweenCallback<float>) (value => light.baseIntensity = value));
    DamageSource component = gameObject.GetComponent<DamageSource>();
    if (localPlayer)
    {
      component._damageRange += new Vector2(this.damage, this.damage);
      if (arrowType == (byte) 1)
        component.fireDuration = (float) (GameSave.Combat.GetNodeAmount("Combat3c") + 1);
      component.SetStatUser((IStatUser) Player.Instance);
      component._knockBack *= knockback;
    }
    else
      component.SetupForNonLocalPlayer();
    float num;
    switch (numArrows)
    {
      case 2:
        num = 0.65f;
        break;
      case 3:
        num = 0.525f;
        break;
      case 4:
        num = 7f / 16f;
        break;
      case 5:
        num = 0.38f;
        break;
      default:
        num = 1f;
        break;
    }
    component.damageMultiplier = num;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject, 0.67f);
  }

  public void ArrowStorm(
    Vector2 offset,
    float speed,
    byte arrowType,
    int skillLevel,
    bool localPlayer = true)
  {
    this.StartCoroutine(this.ArrowSpellRoutine(offset, speed, skillLevel, arrowType, localPlayer));
  }

  private IEnumerator ArrowSpellRoutine(
    Vector2 offset,
    float speed,
    int skillLevel,
    byte arrowType,
    bool localPlayer = true)
  {
    CrossBow crossBow = this;
    int numArrows = 6 + skillLevel * 2;
    for (int i = 0; i < numArrows; ++i)
    {
      AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.crossbowShoot, crossBow.transform.position, 0.3f, 0.0f);
      float y = UnityEngine.Random.Range(2f, 3.5f);
      GameObject proj = UnityEngine.Object.Instantiate<GameObject>(crossBow.GetArrowPrefab(arrowType), crossBow.transform.position, Quaternion.identity);
      float num = UnityEngine.Random.Range(-0.01f, 0.0f);
      proj.transform.position += new Vector3(0.0f, num, num);
      Vector3 vector3 = proj.transform.position + new Vector3(UnityEngine.Random.Range(-1.25f, 1.25f), y);
      float z = Utilities.AngleFromOffset(offset);
      proj.transform.localScale = new Vector3(1f, 1.41421354f, 1f);
      Transform graphics = proj.transform.GetChild(0);
      graphics.rotation = Quaternion.Euler(0.0f, 0.0f, z);
      graphics.gameObject.SetActive(true);
      graphics.localScale = new Vector3(1f, 0.707106769f, 1f);
      Transform portal = graphics.GetChild(0);
      proj.GetComponentInChildren<Collider2D>().enabled = false;
      portal.gameObject.SetActive(true);
      portal.DOScale(Vector3.one, 0.25f);
      portal.DOScale(Vector3.zero, 0.4f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.4f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => portal.gameObject.SetActive(false)));
      Vector3 velocity = (Vector3) new Vector2((float) ((double) speed * (double) crossBow._arrowSpeed * (double) Mathf.Cos(z * ((float) Math.PI / 180f)) * 1.3300000429153442), (float) ((double) speed * (double) crossBow._arrowSpeed * (double) Mathf.Sin(z * ((float) Math.PI / 180f)) * 1.3300000429153442));
      proj.transform.position = vector3;
      proj.transform.position += velocity.normalized / 2f;
      proj.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
      DOVirtual.DelayedCall(0.25f, (TweenCallback) (() =>
      {
        graphics.DOScale(new Vector3(1f, 0.707106769f, 1f), 0.15f);
        proj.GetComponentInChildren<Collider2D>().enabled = true;
        DOVirtual.Float(0.15f, 1f, 0.55f, (TweenCallback<float>) (value => proj.GetComponent<Rigidbody2D>().velocity = (Vector2) (velocity * value))).SetEase<Tweener>(Ease.InQuint);
        LightFlicker lightFlicker = proj.GetComponentInChildren<LightFlicker>();
        if (!(bool) (UnityEngine.Object) lightFlicker)
          return;
        Light light = proj.GetComponentInChildren<Light>();
        Color originalColor = light.color;
        DOVirtual.Float(0.0f, 0.7f, 0.5f, (TweenCallback<float>) (value => lightFlicker.baseIntensity = value));
        DOVirtual.Float(0.0f, 1f, 1f, (TweenCallback<float>) (value => light.color = Color.Lerp(Color.blue, originalColor, value))).SetEase<Tweener>(Ease.InQuad);
      }));
      DamageSource component = proj.GetComponent<DamageSource>();
      if (localPlayer)
      {
        component._damageRange += new Vector2(crossBow.damage, crossBow.damage);
        component.SetStatUser((IStatUser) Player.Instance);
      }
      else
        component.SetupForNonLocalPlayer();
      component.SetStatUser((IStatUser) Player.Instance);
      component.damageMultiplier = 0.65f;
      DestroyUtilities.DestroyDebug((UnityEngine.Object) proj, 1f);
      yield return (object) new WaitForSeconds(0.065f);
    }
  }

  protected GameObject GetArrowPrefab(byte arrowType)
  {
    return arrowType == (byte) 1 ? this._fireArrowPrefab : this._arrowPrefab;
  }

  protected byte GetArrowType() => GameSave.Combat.GetNode("Combat3c") ? (byte) 1 : (byte) 0;

  protected float GetArrowSpeed()
  {
    float arrowSpeed = 1f;
    if (GameSave.Combat.GetNodeAmount("Combat2c") > 0)
      arrowSpeed += (float) GameSave.Combat.GetNodeAmount("Combat2c") * 0.1f;
    if (GameSave.Combat.GetNodeAmount("Combat5c") > 0)
      arrowSpeed += (float) GameSave.Combat.GetNodeAmount("Combat5c") * 0.1f;
    return arrowSpeed;
  }
}
