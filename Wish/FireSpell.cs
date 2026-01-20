// Decompiled with JetBrains decompiler
// Type: Wish.FireSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class FireSpell : SpellUseItem
{
  private SpriteRenderer _spriteRenderer;
  [SerializeField]
  private Entity _fire;
  [SerializeField]
  private int _numFire = 16 /*0x10*/;
  [SerializeField]
  private int length = 50;
  [SerializeField]
  private float _timeBetweenFire = 0.05f;
  [SerializeField]
  private Sprite[] _midSectionFireSprites;
  [SerializeField]
  private Sprite[] _midSectionFireDecay1Sprites;
  [SerializeField]
  private Sprite[] _midSectionFireDecay2Sprites;
  [SerializeField]
  private Sprite[] _midSectionFireDecay3Sprites;
  [SerializeField]
  private Sprite[] _headFireSprites;
  [SerializeField]
  private ParticleSystem _fireParticles;
  [SerializeField]
  private Vector3 _originalPosition;
  private List<DamageSource> _connectedDamageSources = new List<DamageSource>();
  public static float castTime = -10f;
  private Vector3 startPos;
  private bool _casting;

  public static float Cooldown => 10f / Player.Instance.GetStat(StatType.SpellAttackSpeed);

  protected virtual void Awake()
  {
    this._spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
    this._spriteRenderer.gameObject.SetActive(false);
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this._originalPosition = this.transform.position;
  }

  protected virtual void LateUpdate()
  {
    if (!this._casting)
      return;
    this.transform.position = this.startPos + new Vector3(0.0f, 0.02f, -0.02f);
  }

  public override void UseDown1()
  {
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat7a");
    if ((double) FireSpell.castTime + (double) FireSpell.Cooldown > (double) Time.time || (double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(this.player.facingDirection, nodeAmount, true));
    Player.Instance.UseMana(this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)]);
    this.SpellEvent(offset, ZeroFormatterSerializer.Serialize<SpellData>(new SpellData()
    {
      skillLevel = (byte) nodeAmount
    }));
    FireSpell.castTime = Time.time;
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    byte skillLevel = 1;
    SpellData data;
    if (UseItem.DeserializeMeta<SpellData>(meta, out data))
      skillLevel = data.skillLevel;
    this.Attack(offset);
    this.StartCoroutine(this.Cast(this.player.facingDirection, (int) skillLevel, false));
  }

  public void CastSpell(Direction direction) => this.StartCoroutine(this.Cast(direction, -1, true));

  private IEnumerator Cast(Direction direction, int skillLevel, bool fromLocal)
  {
    FireSpell fireSpell1 = this;
    fireSpell1.Casting = true;
    fireSpell1._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / fireSpell1.AttackSpeed());
    fireSpell1._swingAnimation = SwingAnimation.SpellCast;
    fireSpell1._connectedDamageSources.Clear();
    Vector3 pos = (bool) (Object) fireSpell1.player ? fireSpell1.player.Graphics.position + new Vector3(0.0f, 0.625f, -0.625f) : fireSpell1._originalPosition + new Vector3(0.0f, 0.625f, -0.625f);
    switch (direction)
    {
      case Direction.North:
        pos += Vector3.up * 1.41421354f * 5f / 24f;
        break;
      case Direction.South:
        pos += Vector3.down * 1.41421354f * 5f / 24f;
        break;
      case Direction.East:
        pos += Vector3.right * 5f / 24f;
        break;
      case Direction.West:
        pos += Vector3.left * 5f / 24f;
        break;
    }
    fireSpell1.startPos = pos;
    WaitForSeconds waitTime = new WaitForSeconds(fireSpell1._timeBetweenFire);
    Entity prevEntity = (Entity) null;
    fireSpell1._spriteRenderer.gameObject.SetActive(true);
    // ISSUE: reference to a compiler-generated method
    DOVirtual.DelayedCall(fireSpell1._timeBetweenFire * (float) (fireSpell1.length + 2), new TweenCallback(fireSpell1.\u003CCast\u003Eb__24_0));
    fireSpell1.transform.rotation = Utilities.RotationFromDirection(direction);
    fireSpell1._spriteRenderer.transform.localScale = Utilities.ScaleFromDirection(direction);
    fireSpell1._casting = true;
    for (int i = 0; i < fireSpell1._numFire; ++i)
    {
      switch (direction)
      {
        case Direction.North:
          pos += Vector3.up * 1.41421354f;
          break;
        case Direction.South:
          pos += Vector3.down * 1.41421354f;
          break;
        case Direction.East:
          pos += Vector3.right;
          break;
        case Direction.West:
          pos += Vector3.left;
          break;
      }
      if ((Object) prevEntity != (Object) null)
      {
        FireSpell fireSpell = fireSpell1;
        Entity prevFireEntity = prevEntity;
        prevFireEntity.SpriteRenderer.sprite = fireSpell1._midSectionFireSprites[Random.Range(0, fireSpell1._midSectionFireSprites.Length)];
        Sequence mySequence = DOTween.Sequence();
        mySequence.Append(DOVirtual.DelayedCall(fireSpell1._timeBetweenFire * 2f, (TweenCallback) (() =>
        {
          if (!(bool) (Object) prevFireEntity.SpriteRenderer)
            return;
          prevFireEntity.SpriteRenderer.sprite = fireSpell._midSectionFireSprites[Random.Range(0, fireSpell._midSectionFireSprites.Length)];
        })));
        mySequence.SetLoops<Sequence>(-1);
        DOVirtual.DelayedCall(fireSpell1._timeBetweenFire * (float) fireSpell1.length, (TweenCallback) (() =>
        {
          mySequence.Kill();
          if (!(bool) (Object) prevFireEntity.SpriteRenderer)
            return;
          prevFireEntity.SpriteRenderer.sprite = fireSpell._midSectionFireDecay1Sprites[Random.Range(0, fireSpell._midSectionFireDecay1Sprites.Length)];
        }));
        DOVirtual.DelayedCall(fireSpell1._timeBetweenFire * (float) (fireSpell1.length + 1), (TweenCallback) (() =>
        {
          if (!(bool) (Object) prevFireEntity.SpriteRenderer)
            return;
          prevFireEntity.SpriteRenderer.sprite = fireSpell._midSectionFireDecay2Sprites[Random.Range(0, fireSpell._midSectionFireDecay2Sprites.Length)];
        }));
        DOVirtual.DelayedCall(fireSpell1._timeBetweenFire * (float) (fireSpell1.length + 2), (TweenCallback) (() =>
        {
          if (!(bool) (Object) prevFireEntity.SpriteRenderer)
            return;
          prevFireEntity.SpriteRenderer.sprite = fireSpell._midSectionFireDecay3Sprites[Random.Range(0, fireSpell._midSectionFireDecay3Sprites.Length)];
        }));
        prevEntity.GetComponentInChildren<Light>().enabled = false;
      }
      Entity component1 = SimplePool.Spawn(fireSpell1._fire.gameObject, pos, Quaternion.identity).GetComponent<Entity>();
      DamageSource component2 = component1.GetComponent<DamageSource>();
      component2.connectedDamageSources = fireSpell1._connectedDamageSources;
      if (skillLevel > 0)
      {
        if (fromLocal)
        {
          component2._damageRange = new Vector2((float) (skillLevel + 9), (float) (skillLevel + 9));
          component2.SetStatUser((IStatUser) Player.Instance);
        }
        else
          component2.SetupForNonLocalPlayer();
      }
      fireSpell1._connectedDamageSources.Add(component2);
      Transform transform = ParticleManager.Instance.InstantiateParticle(fireSpell1._fireParticles, pos, fireSpell1._timeBetweenFire * (float) (fireSpell1.length + 5)).transform;
      component1.transform.rotation = Utilities.RotationFromDirection(direction);
      component1.transform.localScale = Vector3.one;
      component1.Graphics.localScale = Utilities.ScaleFromDirection(direction);
      transform.rotation = Utilities.RotationFromDirection(direction);
      transform.localScale = new Vector3(1f, 1.41421354f, 1f);
      component1.SpriteRenderer.sprite = fireSpell1._headFireSprites[Random.Range(0, fireSpell1._headFireSprites.Length)];
      DestroyUtilities.DestroyDebug((Object) component1.gameObject, fireSpell1._timeBetweenFire * (float) (fireSpell1.length + 5));
      prevEntity = component1;
      yield return (object) waitTime;
    }
    fireSpell1._spriteRenderer.gameObject.SetActive(false);
    fireSpell1._casting = false;
    fireSpell1.Casting = false;
  }
}
