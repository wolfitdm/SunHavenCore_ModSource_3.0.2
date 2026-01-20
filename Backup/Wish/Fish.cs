// Decompiled with JetBrains decompiler
// Type: Wish.Fish
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Fish : AI, IDisableOnSceneUnload
{
  [Header("Fish Settings")]
  [SerializeField]
  public FishData fishData;
  protected Bobber _targetBobber;
  protected Tween _goToBobberTween;
  protected bool canBite = true;
  protected Coroutine biteRoutine;
  public UnityAction onFishCaught;
  public UnityAction onTargetBobber;
  private Tween fishRunAwayTween;

  public bool Caught { get; private set; }

  protected void Start()
  {
    if ((this.fishData.rarity == ItemRarity.Rare || this.fishData.rarity == ItemRarity.Epic || this.fishData.rarity == ItemRarity.Legendary) && GameSave.Fishing.GetNode("Fishing8b"))
      Object.Instantiate<ParticleSystem>(SingletonBehaviour<Prefabs>.Instance.fishShineParticles, this.transform.position + new Vector3(0.0f, -1f, -1f), Quaternion.identity, this.transform);
    this.Caught = false;
  }

  private void OnTriggerExit2D(Collider2D collider)
  {
    if (!(collider.name == "Bobber"))
      return;
    Bobber component = collider.GetComponent<Bobber>();
    if (!(bool) (Object) component || !((Object) component.FishingRod.Player == (Object) Player.Instance))
      return;
    this.Flee();
  }

  public override void Pathing()
  {
    Vector2 vector2 = this._pathingLocation + new Vector2(0.0f, 0.375f) - new Vector2(this.transform.position.x, this.transform.position.y);
    vector2.x *= 2f;
    if ((double) vector2.sqrMagnitude > 0.22499999403953552)
    {
      this.targetVelocity = vector2.normalized * this._interpolatedPathSpeed;
    }
    else
    {
      this._rigidBody.velocity = Vector2.zero;
      this.targetVelocity = Vector2.zero;
      UnityAction destinationReached = this.onDestinationReached;
      if (destinationReached != null)
        destinationReached();
      this.onDestinationReached = (UnityAction) null;
      this.SetAIState(AIState.Still);
    }
  }

  public void Catch()
  {
    this.Caught = true;
    UnityAction onFishCaught = this.onFishCaught;
    if (onFishCaught == null)
      return;
    onFishCaught();
  }

  public void Flee()
  {
    if (!(bool) (Object) this._targetBobber && this.biteRoutine != null)
    {
      this.StopCoroutine(this.biteRoutine);
      this.biteRoutine = (Coroutine) null;
    }
    if ((bool) (Object) this._targetBobber && ((Object) this._targetBobber.FishingRod.CurrentFish == (Object) this || (Object) this._targetBobber.FishingRod.TargetFish == (Object) this))
    {
      int num = (Object) this._targetBobber.FishingRod.CurrentFish == (Object) this ? 1 : 0;
      if ((Object) this._targetBobber != (Object) null)
      {
        this._targetBobber.FishingRod.CurrentFish = (Fish) null;
        this._targetBobber.FishingRod.TargetFish = (Fish) null;
      }
    }
    this.onDestinationReached = (UnityAction) null;
    this._targetBobber = (Bobber) null;
    this.SetAIState(AIState.Wander);
    Tween goToBobberTween = this._goToBobberTween;
    if (goToBobberTween == null)
      return;
    goToBobberTween.Kill();
  }

  private void OnTriggerStay2D(Collider2D collider)
  {
    if ((Object) this._targetBobber != (Object) null || !this.canBite || !(collider.name == "Bobber"))
      return;
    Bobber component = collider.GetComponent<Bobber>();
    if (!(bool) (Object) component || !((Object) component.FishingRod.Player == (Object) Player.Instance) || !component.FishingRod.ReadyForFish || !((Object) component.FishingRod.TargetFish == (Object) null))
      return;
    this.TargetBobber(collider, component);
  }

  private void TargetBobber(Collider2D collider, Bobber bobber)
  {
    if (GameManager.Multiplayer)
    {
      UnityAction onTargetBobber = this.onTargetBobber;
      if (onTargetBobber != null)
        onTargetBobber();
    }
    float minInclusive = 1.25f;
    float maxInclusive = 4.75f;
    float num = 1f;
    this._pathMoveSpeed = 1.25f;
    if (SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Professions[ProfessionType.Fishing].GetNode("Fishing1b"))
    {
      float t = (float) ((8.0 - (double) (collider.transform.position - bobber.transform.position).magnitude) / 8.0);
      num = Mathf.Lerp(1f, 0.4f, t);
      this._pathMoveSpeed = Mathf.Lerp(1.25f, 1.6f, t);
    }
    this._targetBobber = bobber;
    bobber.FishingRod.TargetFish = this;
    this._goToBobberTween = DOVirtual.DelayedCall(Random.Range(minInclusive, maxInclusive) / (float) bobber.FishingRod.fishAttractionRate * num, (TweenCallback) (() => this.SetTarget((Vector2) collider.transform.position, 1f)));
    this.onDestinationReached = this.onDestinationReached + (UnityAction) (() => this.biteRoutine = this.StartCoroutine(this.BiteRoutine()));
  }

  private IEnumerator BiteRoutine()
  {
    Fish fish = this;
    if (fish.isActiveAndEnabled)
    {
      yield return (object) new WaitForSeconds(Random.Range(0.1f, 0.2f));
      if (Utilities.Chance(0.65f))
      {
        fish._targetBobber.SmallBite();
        float num = Random.Range(1f, 2f);
        switch (fish.FacingDirection)
        {
          case Direction.North:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, -0.35f, 0.0f), num);
            break;
          case Direction.South:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.35f, 0.0f), num);
            break;
          case Direction.East:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(-0.35f, 0.0f, 0.0f), num);
            break;
          case Direction.West:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.35f, 0.0f, 0.0f), num);
            break;
        }
        yield return (object) new WaitForSeconds(num);
        switch (fish.FacingDirection)
        {
          case Direction.North:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.35f, 0.0f), 0.275f);
            break;
          case Direction.South:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, -0.35f, 0.0f), 0.275f);
            break;
          case Direction.East:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.35f, 0.0f, 0.0f), 0.275f);
            break;
          case Direction.West:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(-0.35f, 0.0f, 0.0f), 0.275f);
            break;
        }
        yield return (object) new WaitForSeconds(0.275f);
      }
      if (Utilities.Chance(0.4f))
      {
        fish._targetBobber.SmallBite();
        float num = Random.Range(0.7f, 2.6f);
        switch (fish.FacingDirection)
        {
          case Direction.North:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, -0.35f, 0.0f), num);
            break;
          case Direction.South:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.35f, 0.0f), num);
            break;
          case Direction.East:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(-0.35f, 0.0f, 0.0f), num);
            break;
          case Direction.West:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.35f, 0.0f, 0.0f), num);
            break;
        }
        yield return (object) new WaitForSeconds(num);
        switch (fish.FacingDirection)
        {
          case Direction.North:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, 0.35f, 0.0f), 0.275f);
            break;
          case Direction.South:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.0f, -0.35f, 0.0f), 0.275f);
            break;
          case Direction.East:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(0.35f, 0.0f, 0.0f), 0.275f);
            break;
          case Direction.West:
            fish.graphics.DOBlendableLocalMoveBy(new Vector3(-0.35f, 0.0f, 0.0f), 0.275f);
            break;
        }
        yield return (object) new WaitForSeconds(0.275f);
      }
      fish._targetBobber.Bite();
      fish._targetBobber.FishingRod.HasFish(fish);
      // ISSUE: reference to a compiler-generated method
      fish.fishRunAwayTween = DOVirtual.DelayedCall(1f, new TweenCallback(fish.\u003CBiteRoutine\u003Eb__19_0));
    }
  }

  public void StartMinigame()
  {
    Tween fishRunAwayTween = this.fishRunAwayTween;
    if (fishRunAwayTween == null)
      return;
    fishRunAwayTween.Kill();
  }

  public void Disable()
  {
    if (!this.despawnOffScene || !this.Scene.Equals(ScenePortalManager.ActiveSceneName))
      return;
    if (GameManager.Multiplayer && this.IsOwner)
    {
      UnityAction onDisable = this.onDisable;
      if (onDisable == null)
        return;
      onDisable();
    }
    else
      DestroyUtilities.DestroyDebug((Object) this.gameObject);
  }

  public int Order => 50;
}
