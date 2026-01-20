// Decompiled with JetBrains decompiler
// Type: Wish.LightningSpell
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class LightningSpell : SpellUseItem
{
  private SpriteRenderer _spriteRenderer;
  [SerializeField]
  private Entity _fire;
  [SerializeField]
  private int _numFire = 16 /*0x10*/;
  [SerializeField]
  private float _timeBetweenFire = 0.05f;
  [SerializeField]
  private Sprite[] _midSectionFireSprites;
  [SerializeField]
  private Sprite[] _midSectionTopGlowSprites;
  [SerializeField]
  private Sprite[] _midSectionBottomGlowSprites;
  [SerializeField]
  private Sprite[] _headFireSprites;
  [SerializeField]
  private Sprite[] _headTopGlowSprites;
  [SerializeField]
  private Sprite[] _headBottomGlowSprites;
  [SerializeField]
  private ParticleSystem _fireParticles;
  private Vector3 startPos;
  private bool _casting;
  private const int length = 16 /*0x10*/;
  private HashSet<Transform> _enemiesHit = new HashSet<Transform>();
  private HashSet<DamageSource> _lightningDamageSources = new HashSet<DamageSource>();

  protected virtual void Awake()
  {
    this._spriteRenderer = this.GetComponentInChildren<SpriteRenderer>();
    this._spriteRenderer.gameObject.SetActive(false);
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
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat5a");
    if ((double) Player.Instance.Mana < (double) this.manaCost[Mathf.Clamp(nodeAmount - 1, 0, this.manaCost.Count - 1)] || !this.Attack(offset))
      return;
    this.StartCoroutine(this.Cast(this.player.facingDirection, nodeAmount));
    this.SpellEvent(offset);
  }

  public override void ReceiveUseEvent(Vector2 offset, byte[] meta)
  {
    LightningSpell.LightningSpellData data;
    if (UseItem.DeserializeMeta<LightningSpell.LightningSpellData>(meta, out data))
    {
      SerializedVector3 serializedVector3 = data.from;
      Vector3 vector3_1 = serializedVector3.ToVector3();
      serializedVector3 = data.to;
      Vector3 vector3_2 = serializedVector3.ToVector3();
      this.StartCoroutine(this.Segment(vector3_1, vector3_2, 0, 1, fromLocalPlayer: false));
    }
    else
    {
      this.Attack(offset);
      this.StartCoroutine(this.Cast(this.player.facingDirection, 1, false));
    }
  }

  public void Cast(Vector3 from, Vector3 to)
  {
    this.StartCoroutine(this.Segment(from, to, 0, -1, fromLocalPlayer: false));
  }

  private IEnumerator Cast(Direction direction, int skillLevel, bool fromLocalPlayer = true)
  {
    LightningSpell lightningSpell = this;
    lightningSpell.Casting = true;
    Vector3 pos = lightningSpell.player.Graphics.position + new Vector3(0.0f, 0.625f, -0.625f);
    List<EnemyAI> enemies = new List<EnemyAI>();
    if (fromLocalPlayer)
    {
      enemies = Utilities.EnemyCast(Utilities.MousePosition(5f), 6.5f);
      enemies = enemies.OrderBy<EnemyAI, float>((Func<EnemyAI, float>) (x => Vector2.Distance((Vector2) pos, (Vector2) (x.transform.position + new Vector3(0.5f, 0.5f))))).ToList<EnemyAI>();
      if (enemies.Count <= 0)
      {
        lightningSpell.FinishAttackAnimation();
        lightningSpell.Casting = false;
        yield break;
      }
      Player.Instance.UseMana(lightningSpell.manaCost[Mathf.Clamp(skillLevel - 1, 0, lightningSpell.manaCost.Count - 1)]);
    }
    lightningSpell._swingAnimation = SwingAnimation.SpellCharge;
    yield return (object) new WaitForSeconds(0.3f / lightningSpell.AttackSpeed());
    lightningSpell._swingAnimation = SwingAnimation.SpellCast;
    DOVirtual.DelayedCall(lightningSpell._timeBetweenFire * 18f, (TweenCallback) (() => this._spriteRenderer.gameObject.SetActive(false)));
    lightningSpell._enemiesHit.Clear();
    lightningSpell._lightningDamageSources.Clear();
    lightningSpell.transform.rotation = Utilities.RotationFromDirection(direction);
    lightningSpell._spriteRenderer.transform.localScale = Utilities.ScaleFromDirection(direction);
    lightningSpell._casting = true;
    if (fromLocalPlayer)
    {
      Transform transform = enemies[0].transform;
      lightningSpell.StartCoroutine(lightningSpell.SegmentCast(pos, transform, 0, skillLevel));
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
      lightningSpell.startPos = pos;
    }
    yield return (object) new WaitForSeconds(0.3f / lightningSpell.AttackSpeed());
    lightningSpell._spriteRenderer.gameObject.SetActive(false);
    lightningSpell._casting = false;
    lightningSpell.Casting = false;
  }

  private IEnumerator Segment(
    Vector3 from,
    Vector3 to,
    int segmentCount,
    int skillLevel,
    Transform target = null,
    bool fromLocalPlayer = true)
  {
    LightningSpell lightningSpell1 = this;
    if (fromLocalPlayer)
      lightningSpell1.SpellEvent(lightningSpell1.GetOffset(), ZeroFormatterSerializer.Serialize<LightningSpell.LightningSpellData>(new LightningSpell.LightningSpellData()
      {
        from = new SerializedVector3(from.x, from.y, from.z),
        to = new SerializedVector3(to.x, to.y, to.z)
      }));
    WaitForSeconds waitTime = new WaitForSeconds(lightningSpell1._timeBetweenFire);
    Entity prevEntity = (Entity) null;
    yield return (object) waitTime;
    for (int i = 0; i < lightningSpell1._numFire; ++i)
    {
      float z = Utilities.Angle((Vector2) to, (Vector2) from);
      from += new Vector3(Mathf.Cos(z * ((float) Math.PI / 180f)), Mathf.Sin(z * ((float) Math.PI / 180f)) * 1.41421354f) * 24.05f / 24f;
      if ((UnityEngine.Object) prevEntity != (UnityEngine.Object) null)
      {
        LightningSpell lightningSpell = lightningSpell1;
        Entity prevFireEntity = prevEntity;
        SpriteRenderer prevGlow = prevFireEntity.transform.Find("Glow").GetComponent<SpriteRenderer>();
        SpriteRenderer prevBottomGlow = prevFireEntity.transform.Find("BottomGlow").GetComponent<SpriteRenderer>();
        int index1 = UnityEngine.Random.Range(0, lightningSpell1._midSectionFireSprites.Length);
        prevFireEntity.SpriteRenderer.sprite = lightningSpell1._midSectionFireSprites[index1];
        prevGlow.sprite = lightningSpell1._midSectionTopGlowSprites[index1];
        prevBottomGlow.sprite = lightningSpell1._midSectionBottomGlowSprites[index1];
        prevFireEntity.GetComponentInChildren<Light>().enabled = false;
        Sequence mySequence = DOTween.Sequence();
        mySequence.Append(DOVirtual.DelayedCall(lightningSpell1._timeBetweenFire * 4f, (TweenCallback) (() =>
        {
          int index2 = UnityEngine.Random.Range(0, lightningSpell._midSectionFireSprites.Length);
          if (!(bool) (UnityEngine.Object) prevFireEntity || !(bool) (UnityEngine.Object) prevFireEntity.SpriteRenderer)
          {
            mySequence.Kill();
          }
          else
          {
            prevFireEntity.SpriteRenderer.sprite = lightningSpell._midSectionFireSprites[index2];
            prevGlow.sprite = lightningSpell._midSectionTopGlowSprites[index2];
            prevBottomGlow.sprite = lightningSpell._midSectionBottomGlowSprites[index2];
          }
        })));
        mySequence.SetLoops<Sequence>(32 /*0x20*/);
        prevEntity.GetComponentInChildren<Light>().enabled = false;
      }
      Entity entity = UnityEngine.Object.Instantiate<Entity>(lightningSpell1._fire, from, Quaternion.identity);
      DamageSource component1 = entity.GetComponent<DamageSource>();
      if (skillLevel > 0)
        component1._damageRange = new Vector2((float) (35 + skillLevel * 5), (float) (35 + skillLevel * 5));
      component1.damageMultiplier = (float) (1.0 / ((double) (segmentCount * segmentCount) / 2.0 + 1.0));
      if (!fromLocalPlayer)
        component1.SetupForNonLocalPlayer();
      lightningSpell1._lightningDamageSources.Add(component1);
      foreach (DamageSource lightningDamageSource in lightningSpell1._lightningDamageSources)
      {
        lightningDamageSource.connectedDamageSources.Add(component1);
        component1.connectedDamageSources.Add(lightningDamageSource);
      }
      Transform transform = ParticleManager.Instance.InstantiateParticle(lightningSpell1._fireParticles, from, lightningSpell1._timeBetweenFire * 21f).transform;
      SpriteRenderer component2 = entity.transform.Find("Glow").GetComponent<SpriteRenderer>();
      SpriteRenderer component3 = entity.transform.Find("BottomGlow").GetComponent<SpriteRenderer>();
      entity.Graphics.transform.rotation = Quaternion.Euler(0.0f, 0.0f, z);
      component2.transform.rotation = Quaternion.Euler(0.0f, 0.0f, z);
      component3.transform.rotation = Quaternion.Euler(0.0f, 0.0f, z);
      entity.transform.localScale = Constants.SCALE;
      transform.transform.SetPositionAndRotation(component2.transform.position, component2.transform.rotation);
      int index = UnityEngine.Random.Range(0, lightningSpell1._headFireSprites.Length);
      entity.SpriteRenderer.sprite = lightningSpell1._headFireSprites[index];
      component2.sprite = lightningSpell1._headTopGlowSprites[index];
      component3.sprite = lightningSpell1._headBottomGlowSprites[index];
      DestroyUtilities.DestroyDebug((UnityEngine.Object) entity.gameObject, lightningSpell1._timeBetweenFire * 21f);
      prevEntity = entity;
      if ((double) (new Vector2(from.x, from.y) - new Vector2(to.x, to.y)).magnitude < 1.0099999904632568)
      {
        if (fromLocalPlayer && (UnityEngine.Object) target != (UnityEngine.Object) null)
        {
          foreach (EnemyAI enemyAi in Utilities.EnemyCast((Vector2) from, 8f))
          {
            if (!((UnityEngine.Object) enemyAi.transform == (UnityEngine.Object) target) && !lightningSpell1._enemiesHit.Contains(enemyAi.transform))
            {
              Vector3 vector3 = from - to;
              lightningSpell1._enemiesHit.Add(enemyAi.transform);
              if (lightningSpell1._enemiesHit.Count <= 4)
                lightningSpell1.StartCoroutine(lightningSpell1.SegmentCast(from + vector3.normalized * 0.125f, enemyAi.transform, segmentCount + 1, skillLevel));
            }
          }
        }
        i = lightningSpell1._numFire;
        break;
      }
      yield return (object) waitTime;
    }
  }

  private IEnumerator SegmentCast(
    Vector3 from,
    Transform target,
    int segmentCount,
    int skillLevel,
    bool fromLocalPlayer = true)
  {
    this._enemiesHit.Add(target);
    yield return (object) this.Segment(from, target.position, segmentCount, skillLevel, target, fromLocalPlayer);
  }

  [ZeroFormattable]
  public class LightningSpellData
  {
    [Index(0)]
    public virtual SerializedVector3 to { get; set; }

    [Index(1)]
    public virtual SerializedVector3 from { get; set; }
  }
}
