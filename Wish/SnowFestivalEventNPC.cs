// Decompiled with JetBrains decompiler
// Type: Wish.SnowFestivalEventNPC
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections;
using UnityEngine;

#nullable disable
namespace Wish;

public class SnowFestivalEventNPC : Decoration, IDamageReceiver
{
  private Animator _animator;
  [Header("Snowball Fight")]
  [SerializeField]
  private int pointAmt;
  [SerializeField]
  private int distance;
  [SerializeField]
  private bool IsOnDariusTeam;
  [SerializeField]
  private bool IsOnLuciaTeam;
  [SerializeField]
  private bool IsOnPlayersTeam;
  private Coroutine _moveCoroutine;

  private void Start() => this._animator = this.GetComponentInChildren<Animator>();

  public void StartNPCMovement()
  {
    this.IsOnPlayersTeam = this.CheckTeam();
    if (!this.gameObject.activeInHierarchy)
      return;
    this._moveCoroutine = this.StartCoroutine(this.MoveNPC());
  }

  public void StopNPCMovement()
  {
    if (this._moveCoroutine != null)
      this.StopCoroutine(this._moveCoroutine);
    this._animator.Play("Idle");
  }

  private IEnumerator MoveNPC()
  {
    SnowFestivalEventNPC festivalEventNpc = this;
    while (true)
    {
      yield return (object) new WaitForSeconds(Random.Range(0.5f, 1.5f));
      float endValue1 = festivalEventNpc.transform.position.x + (float) festivalEventNpc.distance;
      if ((double) endValue1 > (double) festivalEventNpc.transform.position.x)
        festivalEventNpc._animator.Play("WalkEast");
      else
        festivalEventNpc._animator.Play("WalkWest");
      yield return (object) festivalEventNpc.transform.DOMoveX(endValue1, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).WaitForCompletion();
      festivalEventNpc._animator.Play("Throw");
      yield return (object) new WaitForSeconds(Random.Range(0.5f, 1.5f));
      float endValue2 = festivalEventNpc.transform.position.x - (float) festivalEventNpc.distance;
      if ((double) endValue2 > (double) festivalEventNpc.transform.position.x)
        festivalEventNpc._animator.Play("WalkEast");
      else
        festivalEventNpc._animator.Play("WalkWest");
      yield return (object) festivalEventNpc.transform.DOMoveX(endValue2, 0.5f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).WaitForCompletion();
      festivalEventNpc._animator.Play("Idle");
    }
  }

  public DamageHit ReceiveDamage(DamageInfo damageInfo)
  {
    if (this.IsOnPlayersTeam)
      return new DamageHit()
      {
        hit = false,
        damageTaken = 0.0f
      };
    FloatingTextManager.Instance.SpawnFloatingDamageText((int) damageInfo.damage, this.transform.position + new Vector3(Random.Range(-0.2f, 1f), 3f), DamageType.Player, damageInfo.crit);
    SnowFestivalSnowballFight.Instance.UpdateScore(this.pointAmt, false);
    return new DamageHit()
    {
      hit = true,
      damageTaken = damageInfo.damage
    };
  }

  private bool CheckTeam()
  {
    return this.IsOnDariusTeam && SnowFestivalController.Instance.IsOnDariusTeam || this.IsOnLuciaTeam && SnowFestivalController.Instance.IsOnLuciaTeam;
  }

  public new Vector3 HitPosition
  {
    get => this.transform.position + new Vector3(0.5f + Random.Range(0.0f, 1f), 3f);
  }
}
