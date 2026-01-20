// Decompiled with JetBrains decompiler
// Type: Wish.TreeBoss
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class TreeBoss : Boss
{
  public int difficulty;
  [SerializeField]
  protected GameObject bomb;
  [SerializeField]
  protected GameObject explosion;
  [SerializeField]
  protected GameObject explosionArea;
  [SerializeField]
  protected AudioClip throwBomb;
  [SerializeField]
  protected AudioClip bombInAir;
  [SerializeField]
  protected AudioClip bombExplode;
  [SerializeField]
  protected AudioClip footStep;
  [SerializeField]
  protected MeshGenerator meshGenerator;
  private bool chasing;
  private Vector3 prevPos;

  protected override float TimeBetweenAttacks
  {
    get
    {
      switch (this.difficulty)
      {
        case 1:
          return 3f;
        case 2:
          return 4.5f;
        case 3:
          return 5f;
        default:
          return 5f;
      }
    }
  }

  protected override void Update()
  {
    base.Update();
    this.animator.SetBool("Walking", this.chasing);
    Vector2 vector2 = (Vector2) (this.transform.position - this.prevPos);
    if ((double) vector2.x < -0.019999999552965164)
      this.meshGenerator.flip = true;
    else if ((double) vector2.x > 0.019999999552965164)
      this.meshGenerator.flip = false;
    this.prevPos = this.transform.position;
  }

  protected override void Attack()
  {
    if ((bool) (UnityEngine.Object) this._chaseTarget && this.chasing)
    {
      Vector2 normalized = this.GetPathfindingPath((Vector2) (this._chaseTarget.position - this.transform.position)).normalized;
      this.targetVelocity = (double) normalized.magnitude < 0.15000000596046448 ? Vector2.zero : normalized.normalized * this._chaseMoveSpeed;
    }
    else
      this.targetVelocity = Vector2.zero;
    if ((double) this.AIFSM.timeInState > (double) this.TimeBetweenAttacks)
    {
      this.ResetAttackState();
      switch (this.attack)
      {
        case 2:
          this.DoAttack(0, true);
          this.attackTweens.Add(DOVirtual.DelayedCall(1.4666667f / this.AttackSpeed(), (TweenCallback) (() =>
          {
            this.DoAttack(2, true);
            this.GetNewTarget();
          }), false));
          break;
        default:
          this.DoAttack(0, true);
          this.attackTweens.Add(DOVirtual.DelayedCall(1.4666667f / this.AttackSpeed(), (TweenCallback) (() =>
          {
            this.DoAttack(1, true);
            this.GetNewTarget();
          }), false));
          break;
      }
      this.attack = (this.attack + 1) % 3;
    }
    this.CheckForNextPhase();
  }

  private void GetNewTarget()
  {
    if (!GameManager.Multiplayer)
      return;
    List<KeyValuePair<int, NetworkGamePlayer>> list = NetworkLobbyManager.Instance.GamePlayers.Where<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair => (int) pair.Value.partyState == this.partyEventID)).ToList<KeyValuePair<int, NetworkGamePlayer>>();
    if (list.Count <= 0)
      return;
    this._chaseTarget = list.RandomItem<KeyValuePair<int, NetworkGamePlayer>>().Value.player.transform;
  }

  public override void BossAttack(int attack, ref byte[] meta)
  {
    this.ProjectileAttack(ref meta, attack);
  }

  private void ProjectileAttack(ref byte[] meta, int attack)
  {
    this.chasing = false;
    if (attack == 0)
    {
      this.chasing = false;
      DOVirtual.DelayedCall(1.66666663f / this.AttackSpeed(), (TweenCallback) (() => this.chasing = true));
      this.animator.Play("Attack1");
      AudioManager.Instance.PlayOneShot(this.throwBomb, this.transform.position + new Vector3(0.0f, 0.0f, 0.0f), 0.15f, pitchMin: 0.9f, maxRange: 22f);
    }
    else
    {
      List<SerializedVector2> positions = new List<SerializedVector2>();
      int num1 = attack == 2 ? 15 : 3;
      switch (this.difficulty)
      {
        case 1:
          num1 = attack == 2 ? 15 : 3;
          break;
        case 2:
          num1 = attack == 2 ? 20 : 4;
          break;
        case 3:
          num1 = attack == 2 ? 20 : 5;
          break;
      }
      if (GameManager.Multiplayer)
        num1 += NetworkLobbyManager.Instance.GamePlayers.Count - 1;
      if (meta == null)
      {
        for (int index = 0; index < num1; ++index)
        {
          if (index < 8)
          {
            Transform transform = Player.Instance.transform;
            if (GameManager.Multiplayer)
            {
              List<KeyValuePair<int, NetworkGamePlayer>> list = NetworkLobbyManager.Instance.GamePlayers.Where<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair => (int) pair.Value.partyState == this.partyEventID)).ToList<KeyValuePair<int, NetworkGamePlayer>>();
              if (list.Count > 0)
                transform = list.RandomItem<KeyValuePair<int, NetworkGamePlayer>>().Value.player.transform;
            }
            SerializedVector2 serializedVector2 = new SerializedVector2(UnityEngine.Random.Range(-6f, 6f) + transform.transform.position.x, UnityEngine.Random.Range(-5f, 5f) + transform.transform.position.y);
            positions.Add(serializedVector2);
          }
          else
          {
            SerializedVector2 serializedVector2 = new SerializedVector2(UnityEngine.Random.Range(138f, 160f), UnityEngine.Random.Range(261f, 276f));
            positions.Add(serializedVector2);
          }
        }
        meta = ZeroFormatterSerializer.Serialize<MinionSpawnMeta>(new MinionSpawnMeta()
        {
          positions = (IList<SerializedVector2>) positions
        });
      }
      else
      {
        MinionSpawnMeta data;
        if (Boss.DeserializeMeta<MinionSpawnMeta>(meta, out data))
          positions = data.positions.ToList<SerializedVector2>();
      }
      for (int index1 = 0; index1 < positions.Count; ++index1)
      {
        int index = index1;
        this.attackTweens.Add(DOVirtual.DelayedCall((float) index1 * (attack == 2 ? 0.02f : 0.1f) / this.AttackSpeed(), (TweenCallback) (() =>
        {
          AudioManager.Instance.PlayOneShot(this.bombInAir, this.transform.position, pitchMin: 0.9f, maxRange: 22f, maxPlays: 6);
          float num2 = attack == 2 ? (float) index * 0.05f : 0.0f;
          float num3 = (attack == 2 ? 0.75f : 0.9f) + num2;
          SerializedVector2 serializedVector2 = positions[index];
          GameObject slimeSummon = UnityEngine.Object.Instantiate<GameObject>(this.bomb, this.transform.position + new Vector3(0.0f, 1f, -0.5f), Quaternion.identity);
          Vector3 pos = (Vector3) serializedVector2.ToVector2();
          slimeSummon.transform.DOBlendableMoveBy(pos - slimeSummon.transform.position + new Vector3(0.0f, 0.0f, -0.5f), num3).OnComplete<Tweener>((TweenCallback) (() => DestroyUtilities.DestroyDebug((UnityEngine.Object) slimeSummon)));
          slimeSummon.transform.DOBlendableMoveBy(new Vector3(0.0f, (float) (4.0 + (double) num2 * 2.0), (float) (-4.0 - (double) num2 * 2.0)), num3 * 0.525f).SetEase<Tweener>(Ease.OutSine);
          slimeSummon.transform.DOBlendableMoveBy(new Vector3(0.0f, (float) (-4.0 - (double) num2 * 2.0), (float) (4.0 + (double) num2 * 2.0)), num3 * 0.475f).SetDelay<Tweener>(num3 * 0.525f).SetEase<Tweener>(Ease.InSine);
          GameObject gameObject1 = UnityEngine.Object.Instantiate<GameObject>(this.explosionArea, pos, Quaternion.identity);
          gameObject1.transform.localScale = Vector3.one * 1.25f;
          DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject1, num3);
          GameObject gameObject2 = UnityEngine.Object.Instantiate<GameObject>(this.explosionArea, pos, Quaternion.identity);
          gameObject2.transform.localScale = Vector3.zero;
          gameObject2.transform.DOScale(1.25f, num3).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InSine);
          DestroyUtilities.DestroyDebug((UnityEngine.Object) gameObject2, num3);
          this.attackTweens.Add(DOVirtual.DelayedCall(num3, (TweenCallback) (() =>
          {
            if (index == 0)
              Player.Instance.CameraController.ShakeCamera();
            AudioManager.Instance.PlayOneShot(this.bombExplode, pos, 0.3f, pitchMin: 0.9f, maxRange: 22f, maxPlays: 25);
            ParticleManager.Instance.InstantiateAnimation(this.explosion, pos).GetComponent<DamageSource>().sender = this.transform;
          })));
          if (index != positions.Count - 1)
            return;
          this.chasing = true;
        })));
      }
    }
  }

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, 0.0f, 1E+07f);
    if ((double) this.currentHealth > 0.0)
      return;
    this.SetPassive();
    this.SetAnimationState(4);
    this.animator.Play("Death");
    this.Die(true);
    this.EndFight();
  }

  public override void StartFight()
  {
    base.StartFight();
    this.animator.Play("Active");
    this.animator.SetFloat("AttackSpeed", this.AttackSpeed());
    this._moveSpeedMultiplier = this.MovementSpeed();
    this._chaseTarget = Player.Instance.transform;
    this.chasing = true;
  }

  public float AttackSpeed()
  {
    switch (this.difficulty)
    {
      case 1:
        return 1.5f;
      case 2:
        return 1.5f;
      case 3:
        return 1.1f;
      default:
        return 1f;
    }
  }

  public float MovementSpeed()
  {
    switch (this.difficulty)
    {
      case 1:
        return 1.2f;
      case 2:
        return 1.6f;
      case 3:
        return 2f;
      default:
        return 1.5f;
    }
  }

  public void PlayFootStep()
  {
    AudioManager.Instance.PlayOneShot(this.footStep, this.transform.position, 1f, pitchMin: 0.9f, maxRange: 22f);
  }
}
