// Decompiled with JetBrains decompiler
// Type: Wish.Sword
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Sword : Weapon
{
  [SerializeField]
  private GameObject dashStrikeAnimation;
  [SerializeField]
  private AudioClip dashStrikeAudio;
  [SerializeField]
  private DamageSource dashDamageSource;
  [SerializeField]
  private DamageSource swordDamageSource;
  private Animator _animator;
  private static FloatRef dashFloatRef = new FloatRef()
  {
    value = 0.2f
  };

  protected virtual void Awake() => this._animator = this.GetComponent<Animator>();

  protected virtual void Start()
  {
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (!(bool) (Object) this.player)
      return;
    this.player.moveSpeedMultipliers.Remove(Sword.dashFloatRef);
  }

  protected virtual void LateUpdate()
  {
    if (!((Object) this.player != (Object) null))
      return;
    this._animator?.SetBool("Swinging", this.Attacking);
    this._animator?.SetInteger("Direction", (int) this.player.facingDirection);
  }

  public override void Use1()
  {
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    if (!this.Attack(offset))
      return;
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent == null)
      return;
    useEvent(offset, ZeroFormatterSerializer.Serialize<BoolData>(new BoolData()
    {
      active = false
    }));
  }

  public override void Use2()
  {
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    int nodeAmount = GameSave.Combat.GetNodeAmount("Combat6b");
    int mana = 22 - nodeAmount * 2;
    if (nodeAmount <= 0 || (double) Player.Instance.Mana < (double) mana || !this._canAttack || !this.isActiveAndEnabled)
      return;
    this.DashAttack(offset, nodeAmount, true);
    Player.Instance.UseMana((float) mana);
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent == null)
      return;
    useEvent(offset, ZeroFormatterSerializer.Serialize<BoolData>(new BoolData()
    {
      active = true
    }));
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta)
  {
    bool flag = true;
    BoolData data;
    if (UseItem.DeserializeMeta<BoolData>(meta, out data))
      flag = data.active;
    if (flag)
      this.DashAttack(mousePosition, 1, false);
    else
      this.Attack(mousePosition, true);
  }

  private void DashAttack(Vector2 offset, int skillLevel, bool fromLocal)
  {
    this.StartCoroutine(this.DashRoutine((Vector3) offset, skillLevel, fromLocal));
  }

  private IEnumerator DashRoutine(Vector3 offset, int skillLevel, bool fromLocal)
  {
    Sword sword = this;
    sword.StartCoroutine(sword.AttackLockoutRoutine());
    Vector2 target = (Vector2) (sword.player.transform.position + offset.normalized * 5f);
    Vector2 playerPosition = (Vector2) sword.player.transform.position;
    ParticleManager.Instance.InstantiateAnimation(sword.dashStrikeAnimation, sword.player.Graphics.position).transform.SetParent(sword.player.Graphics);
    sword.player.moveSpeedMultipliers.Add(Sword.dashFloatRef);
    AudioManager.Instance.PlayOneShot(sword.dashStrikeAudio, sword.transform.position, 0.5f);
    yield return (object) new WaitForSeconds(0.0899999961f);
    sword.player.HideGraphics();
    RaycastHit2D raycastHit2D = Physics2D.BoxCast((Vector2) Vector3.Lerp((Vector3) playerPosition, sword.player.transform.position, 0.01f), new Vector2(0.5f, 0.4f), 0.0f, (Vector2) offset, 4.98f, (int) SingletonBehaviour<Prefabs>.Instance.dash);
    sword.player.transform.position = (Vector3) ((bool) raycastHit2D ? raycastHit2D.point : target);
    DOVirtual.DelayedCall(0.3f, (TweenCallback) (() =>
    {
      if (fromLocal)
        this.SpawnDamage((Vector2) Vector3.Lerp((Vector3) playerPosition, this.player.transform.position, 0.8f), skillLevel);
      this.player.ShowGraphics();
      this.Attack((Vector2) offset, true);
      this.player.moveSpeedMultipliers.Remove(Sword.dashFloatRef);
    }));
  }

  private void SpawnDamage(Vector2 position, int skillLevel)
  {
    DamageSource dashDamage = Object.Instantiate<DamageSource>(this.dashDamageSource, (Vector3) position, Quaternion.identity);
    dashDamage._damageRange = this.swordDamageSource._damageRange * (float) (0.14000000059604645 + 0.019999999552965164 * (double) skillLevel);
    dashDamage.trueDamage = true;
    dashDamage.stun = true;
    dashDamage.SetStatUser((IStatUser) Player.Instance);
    DOVirtual.DelayedCall(0.04f, (TweenCallback) (() => dashDamage.stun = false));
    DOVirtual.DelayedCall(0.375f, (TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) dashDamage.gameObject)));
  }
}
