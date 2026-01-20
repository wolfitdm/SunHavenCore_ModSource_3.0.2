// Decompiled with JetBrains decompiler
// Type: Wish.SlimeBoss
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class SlimeBoss : Boss
{
  [SerializeField]
  protected GameObject slimeSummonPrefab;
  [SerializeField]
  protected GameObject puddle;
  [SerializeField]
  private GameObject slowPuddle;
  private List<EnemyAI> slimes = new List<EnemyAI>();

  protected override float TimeBetweenAttacks
  {
    get
    {
      switch (this.phase)
      {
        case 1:
          return 7f;
        case 2:
        case 3:
          return 6.25f;
        default:
          return 8f;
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
        case 1:
          this.DoAttack(0, true);
          if (this.phase == 0)
          {
            this.attack = 0;
            break;
          }
          this.attack = 2;
          break;
        case 2:
          this.DoAttack(1, true);
          this.attack = 0;
          break;
        default:
          this.DoAttack(0, true);
          this.attack = 1;
          break;
      }
    }
    this.CheckForNextPhase();
  }

  public override void BossAttack(int attack, ref byte[] meta)
  {
    if (attack == 0 || attack != 1)
      this.ProjectileAttack(ref meta);
    else
      this.SpawnSlimesAttack(ref meta);
  }

  protected override void OnSpawnNewEnemy(ushort id, EnemyAI newSlime)
  {
    base.OnSpawnNewEnemy(id, newSlime);
    ParticleManager.Instance.InstantiateAnimation(this.puddle, newSlime.transform.position + new Vector3(0.0f, 0.5f));
    newSlime.SetAnimationState(6);
    newSlime.animator.SetInteger("Animation", 6);
    newSlime.onDie += (UnityAction) (() =>
    {
      GameObject newPuddle = UnityEngine.Object.Instantiate<GameObject>(this.slowPuddle, newSlime.transform.position + new Vector3(0.0f, 1f, 0.0f), Quaternion.identity);
      newPuddle.transform.DOScale(new Vector3(0.05f, 0.05f, 0.05f), 0.35f).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(12f).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() => DestroyUtilities.DestroyDebug((UnityEngine.Object) newPuddle.gameObject)));
    });
    this.slimes.Add(newSlime);
    DOVirtual.DelayedCall(1.4f, (TweenCallback) (() =>
    {
      newSlime.SetAnimationState(0);
      newSlime.animator.SetInteger("Animation", 0);
    }));
  }

  private void SpawnSlimesAttack(ref byte[] meta)
  {
    this.animator.SetTrigger("Attack2");
    List<SerializedVector2> positions = new List<SerializedVector2>();
    int num = this.phase * 3;
    if (meta == null)
    {
      for (int index = 0; index < num; ++index)
      {
        SerializedVector2 serializedVector2 = new SerializedVector2(UnityEngine.Random.Range(116f, 130f), (float) UnityEngine.Random.Range(90, 100));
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
    this.attackTweens.Add(DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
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
          this.attackTweens.Add(DOVirtual.DelayedCall(0.75f, (TweenCallback) (() => this.SpawnEnemy("Slime", pos))));
        })));
      }
    }), false));
  }

  private void ProjectileAttack(ref byte[] meta)
  {
    this.animator.SetTrigger("Attack1");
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
    for (int index = 0; index < 16 /*0x10*/; ++index)
      this.attackTweens.Add(DOVirtual.DelayedCall((float) (1.1000000238418579 + (double) index * 0.17000000178813934), (TweenCallback) (() => SingletonBehaviour<ProjectileManager>.Instance.SpawnProjectile(this.projectiles[0], 11f, (Vector2) (this.transform.position + new Vector3(0.0f, 1f, 0.0f)), (Vector2) (player.transform.position + new Vector3(UnityEngine.Random.Range(-3f, 3f), 0.0f, 0.0f))).GetComponent<DamageSource>().sender = this.transform), false));
  }

  public override void CheckForNextPhase()
  {
    if (!this.SameScene)
      return;
    if ((double) this.currentHealth <= (double) this.Health * 0.30000001192092896 && this.phase == 2)
      this.ChangePhase();
    else if ((double) this.currentHealth <= (double) this.Health * 0.60000002384185791 && this.phase == 1)
    {
      this.ChangePhase();
    }
    else
    {
      if ((double) this.currentHealth > (double) this.Health * 0.89999997615814209 || this.phase != 0)
        return;
      this.ChangePhase();
    }
  }

  public override void ChangePhase()
  {
    if (!this.SameScene || !this.inCombat)
      return;
    Player.Instance.partyState = (sbyte) -this.partyEventID;
    switch (this.phase)
    {
      case 0:
        this.ChangePhaseWithDialogue(ScriptLocalization.NPC_KingSlimius_Fight02);
        this.attack = 2;
        this.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
        break;
      case 1:
        this.ChangePhaseWithDialogue(ScriptLocalization.NPC_KingSlimius_Fight01);
        this.attack = 2;
        this.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
        break;
      case 2:
        this.ChangePhaseWithDialogue(ScriptLocalization.NPC_KingSlimius_Fight02);
        this.attack = 2;
        this.animator.Play(Animator.StringToHash("Base Layer.Start"), 0);
        break;
    }
  }

  protected override void HandleHealth(bool fromLocalPlayer = true)
  {
    this.currentHealth = Mathf.Clamp(this.currentHealth, 0.0f, 1E+07f);
    if ((double) this.currentHealth > 0.0)
      return;
    this.SetPassive();
    this.SetAnimationState(4);
    this.animator.SetInteger("Animation", 4);
    this.Die(true);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SlimeBossDefeated", true);
    this.EndFight();
  }

  public override void EndFight()
  {
    base.EndFight();
    this.DespawnEnemies();
    Utilities.UnlockAcheivement(8);
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    this.DespawnEnemies();
  }

  private void DespawnEnemies()
  {
    foreach (EnemyAI slime in this.slimes)
    {
      if ((UnityEngine.Object) slime != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) slime.gameObject);
    }
    this.enemies.Clear();
  }
}
