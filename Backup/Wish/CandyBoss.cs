// Decompiled with JetBrains decompiler
// Type: Wish.CandyBoss
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class CandyBoss : Boss
{
  [SerializeField]
  protected GameObject slimeSummonPrefab;
  [SerializeField]
  protected GameObject puddle;
  [SerializeField]
  protected AudioClip attackAudio;
  public int difficulty;

  protected override float TimeBetweenAttacks
  {
    get
    {
      int difficulty = this.difficulty;
      return 4.25f;
    }
  }

  protected override void Attack()
  {
    if ((double) this.AIFSM.timeInState > (double) this.TimeBetweenAttacks)
    {
      this.ResetAttackState();
      switch (this.attack)
      {
        case 1:
          this.DoAttack(0, true);
          break;
        case 2:
          this.DoAttack(1, true);
          this.AIFSM.timeInState = -4f;
          break;
        case 3:
          this.DoAttack(0, true);
          break;
        case 4:
          this.DoAttack(0, true);
          break;
        case 5:
          this.DoAttack(2, true);
          this.AIFSM.timeInState = -3f;
          break;
        default:
          this.DoAttack(0, true);
          break;
      }
      this.attack = (this.attack + 1) % 6;
    }
    this.CheckForNextPhase();
  }

  public override void BossAttack(int attack, ref byte[] meta)
  {
    switch (attack)
    {
      case 1:
        this.SpawnSlimesAttack(ref meta);
        break;
      case 2:
        this.ProjectileAttack(ref meta, true);
        break;
      default:
        this.ProjectileAttack(ref meta, false);
        break;
    }
  }

  private void ProjectileAttack(ref byte[] meta, bool triple)
  {
    if (triple)
      this.animator.Play("Attack3");
    else
      this.animator.Play("Attack2");
    Player player = Player.Instance;
    if (meta == null)
    {
      if (GameManager.Multiplayer)
      {
        List<KeyValuePair<int, NetworkGamePlayer>> list = NetworkLobbyManager.Instance.GamePlayers.Where<KeyValuePair<int, NetworkGamePlayer>>((Func<KeyValuePair<int, NetworkGamePlayer>, bool>) (pair => (int) pair.Value.partyState == this.partyEventID)).ToList<KeyValuePair<int, NetworkGamePlayer>>();
        if (list.Count > 0)
          player = list.RandomItem<KeyValuePair<int, NetworkGamePlayer>>().Value.player;
      }
      meta = ZeroFormatterSerializer.Serialize<PlayerAttackMeta>(new PlayerAttackMeta()
      {
        player = player.ID
      });
    }
    else
    {
      PlayerAttackMeta data;
      NetworkGamePlayer networkGamePlayer;
      if (Boss.DeserializeMeta<PlayerAttackMeta>(meta, out data) && NetworkLobbyManager.Instance.GamePlayers.TryGetValue(data.player, out networkGamePlayer))
        player = networkGamePlayer.player;
    }
    for (int index1 = 0; index1 < (triple ? 3 : 1); ++index1)
      this.attackTweens.Add(DOVirtual.DelayedCall((float) ((triple ? 0.40000000596046448 : 0.0) + 0.40000000596046448 * (double) index1), (TweenCallback) (() =>
      {
        AudioManager.Instance.PlayOneShot(this.attackAudio, this.transform.position, 0.26f);
        for (int index2 = 0; (double) index2 < 7.0 + (double) this.difficulty / 2.0; ++index2)
          this.attackTweens.Add(DOVirtual.DelayedCall((float) (1.0 + (double) index2 * 0.019999999552965164), (TweenCallback) (() =>
          {
            SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.projectiles[0], 14f, (Vector2) (this.transform.position + new Vector3(0.0f, 2f, 0.0f)), (Vector2) (player.transform.position + new Vector3(UnityEngine.Random.Range(-11f, 11f), 0.0f, 0.0f))).GetComponent<DamageSource>().sender = this.transform;
            Player.Instance.CameraController.ShakeCamera();
          }), false));
      })));
  }

  protected override void OnSpawnNewEnemy(ushort id, EnemyAI newSlime)
  {
    base.OnSpawnNewEnemy(id, newSlime);
    ParticleManager.Instance.InstantiateAnimation(this.puddle, newSlime.transform.position + new Vector3(0.0f, 0.5f));
    newSlime.SetHealth(145f * Mathf.Lerp(1f, this.Multiplier(), 0.5f));
    newSlime.GetComponentInChildren<DamageSource>(true).damageMultiplier = this.Multiplier();
    newSlime._powerLevel = this.Level;
    newSlime.defense = this.defense * 0.8f;
    newSlime.UpdateCanvas();
  }

  private void SpawnSlimesAttack(ref byte[] meta)
  {
    this.animator.Play("Attack2");
    List<SerializedVector2> positions = new List<SerializedVector2>();
    int num = 2;
    switch (this.difficulty)
    {
      case 1:
        num = 4;
        break;
      case 2:
        num = 5;
        break;
      case 3:
        num = 6;
        break;
    }
    if (meta == null)
    {
      for (int index = 0; index < num; ++index)
      {
        SerializedVector2 serializedVector2 = new SerializedVector2(UnityEngine.Random.Range(140f, 158f), UnityEngine.Random.Range(263f, 272f));
        positions.Add(serializedVector2);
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
    AudioManager.Instance.PlayOneShot(this.attackAudio, this.transform.position, 0.26f);
    this.attackTweens.Add(DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      Player.Instance.CameraController.ShakeCamera();
      for (int index1 = 0; index1 < positions.Count; ++index1)
      {
        int index = index1;
        this.attackTweens.Add(DOVirtual.DelayedCall((float) index1 * 0.3f, (TweenCallback) (() =>
        {
          SerializedVector2 serializedVector2 = positions[index];
          GameObject slimeSummon = UnityEngine.Object.Instantiate<GameObject>(this.slimeSummonPrefab, this.transform.position + new Vector3(0.0f, 1f, -0.5f), Quaternion.identity);
          Vector3 pos = (Vector3) serializedVector2.ToVector2();
          slimeSummon.transform.DOBlendableMoveBy(pos - slimeSummon.transform.position + new Vector3(0.0f, 0.0f, -0.5f), 0.75f).OnComplete<Tweener>((TweenCallback) (() => DestroyUtilities.DestroyDebug((UnityEngine.Object) slimeSummon)));
          slimeSummon.transform.DOBlendableMoveBy(new Vector3(0.0f, 5f, -5f), 0.375f).SetEase<Tweener>(Ease.OutSine);
          slimeSummon.transform.DOBlendableMoveBy(new Vector3(0.0f, -5f, 5f), 0.375f).SetDelay<Tweener>(0.375f).SetEase<Tweener>(Ease.InSine);
          if (!this.IsOwner)
            return;
          this.attackTweens.Add(DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => this.SpawnEnemy("CandySlime", pos))));
        })));
      }
    }), false));
  }

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, 0.0f, 1E+07f);
    if ((double) this.currentHealth > 0.0)
      return;
    this.SetPassive();
    this.EndFight();
    this.animator.Play("Death");
    this.Die(true);
  }

  public override void StartFight()
  {
    base.StartFight();
    this.animator.Play("Active");
    this.animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  public float AttackSpeed()
  {
    switch (this.difficulty)
    {
      case 1:
        return 1.1f;
      case 2:
        return 1.5f;
      case 3:
        return 1.35f;
      default:
        return 1f;
    }
  }

  public float Multiplier()
  {
    switch (this.difficulty)
    {
      case 1:
        return 1.33f;
      case 2:
        return 1.8f;
      case 3:
        return 2.5f;
      default:
        return 1f;
    }
  }
}
