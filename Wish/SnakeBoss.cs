// Decompiled with JetBrains decompiler
// Type: Wish.SnakeBoss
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

public class SnakeBoss : Boss
{
  public AudioClip shootSound;
  public int difficulty;

  protected override float TimeBetweenAttacks
  {
    get
    {
      switch (this.difficulty)
      {
        case 1:
          return 2f;
        case 2:
          return 1.4f;
        case 3:
          return 1.5f;
        case 4:
          return 1.2f;
        default:
          return 2f;
      }
    }
  }

  protected override void Attack()
  {
    if ((double) this.AIFSM.timeInState > (double) this.TimeBetweenAttacks)
    {
      this.ResetAttackState();
      switch (this.attack)
      {
        case 2:
          this.DoAttack(1, true);
          break;
        case 3:
        case 4:
          this.DoAttack(0, true);
          break;
        case 5:
          this.DoAttack(2, true);
          break;
        case 6:
        case 7:
          this.DoAttack(0, true);
          break;
        case 8:
          this.DoAttack(2, true);
          break;
        default:
          this.DoAttack(0, true);
          break;
      }
      this.attack = (this.attack + 1) % 9;
    }
    this.CheckForNextPhase();
  }

  public override void BossAttack(int attack, ref byte[] meta)
  {
    this.ProjectileAttack(ref meta, attack);
  }

  private void ProjectileAttack(ref byte[] meta, int attack)
  {
    int projAmount = 1;
    switch (attack)
    {
      case 1:
        switch (this.difficulty)
        {
          case 1:
            projAmount = 6;
            break;
          case 2:
            projAmount = 4;
            break;
          case 3:
            projAmount = 2;
            break;
          case 4:
            projAmount = 4;
            break;
          default:
            projAmount = 3;
            break;
        }
        break;
      case 2:
        switch (this.difficulty)
        {
          case 1:
            projAmount = 8;
            break;
          case 2:
            projAmount = 6;
            break;
          case 3:
            projAmount = 4;
            break;
          case 4:
            projAmount = 10;
            break;
          default:
            projAmount = 4;
            break;
        }
        break;
      default:
        switch (this.difficulty)
        {
          case 1:
            projAmount = 3;
            break;
          case 2:
            projAmount = 2;
            break;
          case 3:
            projAmount = 1;
            break;
          case 4:
            projAmount = 2;
            break;
          default:
            projAmount = 1;
            break;
        }
        break;
    }
    float projSpeed = 17f;
    switch (this.difficulty)
    {
      case 1:
        projSpeed = 15f;
        break;
      case 2:
        projSpeed = 17f;
        break;
      case 3:
        projSpeed = 20f;
        break;
      case 4:
        projSpeed = 21f;
        break;
    }
    this.animator.Play($"Attack{(attack == 2 ? 1 : projAmount)}");
    AudioManager.Instance.PlayOneShot(this.shootSound, this.transform.position + new Vector3(0.0f, -2f, 0.0f), pitchMin: 0.9f, maxRange: 22f);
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
    for (int index1 = 0; index1 < projAmount; ++index1)
    {
      float index = (float) index1;
      this.attackTweens.Add(DOVirtual.DelayedCall((float) (0.77499997615814209 + (double) index1 * 0.20000000298023224 * (attack == 2 ? 0.029999999329447746 : 1.0)) / this.AttackSpeed(), (TweenCallback) (() => SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.projectiles[0], projSpeed, (Vector2) (this.transform.position + new Vector3(0.0f, 5.25f, 0.0f)), (Vector2) (player.transform.position + new Vector3(attack == 2 ? Mathf.Lerp((float) -projAmount * 1.6f, (float) projAmount * 1.6f, index / (float) projAmount) : (attack == 1 ? UnityEngine.Random.Range(-2f, 2f) : 0.0f), 0.0f, 0.0f))).GetComponent<DamageSource>().sender = this.transform), false));
    }
  }

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, 0.0f, 1E+07f);
    if ((double) this.currentHealth > 0.0)
      return;
    this.SetPassive();
    this.EndFight();
    this.SetAnimationState(4);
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
      case 2:
        return 1.6f;
      case 4:
        return 1.4f;
      default:
        return 1f;
    }
  }
}
