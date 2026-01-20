// Decompiled with JetBrains decompiler
// Type: Wish.Hoe
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Hoe : Tool
{
  [SerializeField]
  private ParticleSystem _hoeParticles;
  public static UnityAction onHoe;
  private float timeLastHoed;
  private List<Vector2Int> potentialHoeingSpots = new List<Vector2Int>();
  private Vector2Int currentSpot;
  private Vector2 playerPosition;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("Hoe.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("Hoe.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("Hoe.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("Hoe.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("Hoe.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("Hoe.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("Hoe.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("Hoe.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("Hoe.Step9");
  private static readonly ProfilerMarker s_Step10PerfMarker = new ProfilerMarker("Hoe.Step10");
  private static readonly ProfilerMarker s_Step11PerfMarker = new ProfilerMarker("Hoe.Step11");
  private static readonly ProfilerMarker s_Step12PerfMarker = new ProfilerMarker("Hoe.Step12");
  private static readonly ProfilerMarker s_Step13PerfMarker = new ProfilerMarker("Hoe.Step13");
  private static readonly ProfilerMarker s_Step14PerfMarker = new ProfilerMarker("Hoe.Step14");
  private static readonly ProfilerMarker s_Step15PerfMarker = new ProfilerMarker("Hoe.Step15");
  private static readonly ProfilerMarker s_Step16PerfMarker = new ProfilerMarker("Hoe.Step16");
  private static readonly ProfilerMarker s_Step17PerfMarker = new ProfilerMarker("Hoe.Step17");

  public override void Use2()
  {
    base.Use2();
    if (!this.AttemptToUseTool())
      return;
    Vector2 offset = this.GetOffset();
    if (!this.Attack(offset))
      return;
    UnityAction<Vector2, byte[]> useEvent = Player.useEvent;
    if (useEvent != null)
      useEvent(offset, (byte[]) null);
    Vector2Int mousePos = this.pos;
    DOVirtual.DelayedCall(this.ActionDelay / this.AttackSpeed(), (TweenCallback) (() => this.Action2(mousePos)));
  }

  protected void Action2(Vector2Int position)
  {
    base.Action(position);
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.hoeHit, this.transform.position);
    if (!SingletonBehaviour<TileManager>.Instance.IsFarmOrHoedOrWatered(position))
      return;
    SingletonBehaviour<TileManager>.Instance.DestroyFarmingTile(position, ScenePortalManager.ActiveSceneIndex);
    ParticleManager.Instance.InstantiateParticle(this._hoeParticles, new Vector3((float) position.x + 0.5f, (float) (((double) position.y + 0.5) * 1.4142099618911743)));
    UnityAction onHoe = Hoe.onHoe;
    if (onHoe == null)
      return;
    onHoe();
  }

  protected override void Action(Vector2Int position)
  {
    base.Action(position);
    Vector3 position1 = new Vector3((float) position.x + 0.5f, (float) (((double) position.y + 0.5) * 1.4142099618911743));
    if (SingletonBehaviour<TileManager>.Instance.IsHoeable(position))
    {
      SingletonBehaviour<TileManager>.Instance.HoeOrSetWateredIfRaining(position, ScenePortalManager.ActiveSceneIndex);
      ParticleManager.Instance.InstantiateParticle(this._hoeParticles, position1);
      Player.Instance.AddEXP(ProfessionType.Farming, 1f);
      UnityAction onHoe = Hoe.onHoe;
      if (onHoe != null)
        onHoe();
    }
    else if (SingletonBehaviour<TileManager>.Instance.IsFarmable(position))
    {
      SingletonBehaviour<TileManager>.Instance.Farm(position);
      SingletonBehaviour<TileManager>.Instance.HoeOrSetWateredIfRaining(position, ScenePortalManager.ActiveSceneIndex);
      ParticleManager.Instance.InstantiateParticle(this._hoeParticles, position1);
      if (Utilities.Chance(0.075f) && (double) Time.time - (double) PlayerFarmQuestManager.startTime > 30.0)
        Pickup.Spawn(position1.x, position1.y, position1.z, 60002);
      else if (Utilities.Chance(0.06f))
      {
        int id = 18020;
        switch (SingletonBehaviour<DayCycle>.Instance.Season)
        {
          case Season.Spring:
            id = 18020;
            break;
          case Season.Summer:
            id = 18021;
            break;
          case Season.Fall:
            id = 18023;
            break;
          case Season.Winter:
            id = 18022;
            break;
        }
        Pickup.Spawn(position1.x, position1.y, position1.z, id);
      }
      Player.Instance.AddEXP(ProfessionType.Farming, 1f);
      UnityAction onHoe = Hoe.onHoe;
      if (onHoe != null)
        onHoe();
    }
    AudioManager.Instance.PlayOneShot(SingletonBehaviour<Prefabs>.Instance.hoeHit, this.transform.position);
    (Utilities.OffsetFromDirection(this.player.facingDirection) * 1.2f + new Vector3(0.0f, 0.125f, 0.0f)).y /= 2f;
    this.timeLastHoed = Time.time;
  }

  protected override void LateUpdate() => this.HandleHoeEachFrame();

  private void HandleHoeEachFrame()
  {
    if (!((UnityEngine.Object) this.player != (UnityEngine.Object) null))
      return;
    if (this.player.IsOwner && !GameManager.SceneTransitioning)
    {
      base.LateUpdate();
      switch (Player.Instance.facingDirection)
      {
        case Direction.North:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.3333f);
          break;
        case Direction.South:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, -0.3333f);
          break;
        default:
          this.transform.localPosition = new Vector3(0.0f, 0.025f, 0.0f);
          break;
      }
      this.mousePosFloat = Utilities.MousePositionFloat();
      this.mousePosFloat.x = Mathf.Clamp(this.mousePosFloat.x, this.player.ExactGraphicsPosition.x - 1.5f, this.player.ExactGraphicsPosition.x + 1.5f);
      this.mousePosFloat.y = Mathf.Clamp(this.mousePosFloat.y, this.player.ExactGraphicsPosition.y - 1.5f, this.player.ExactGraphicsPosition.y + 1.5f);
      this.potentialHoeingSpots.Clear();
      for (int x = -1; x <= 1; ++x)
      {
        for (int y = -1; y <= 1; ++y)
        {
          Vector2 vector2 = this.mousePosFloat + new Vector2((float) x, (float) y);
          vector2.x = Mathf.Clamp(vector2.x, this.player.ExactGraphicsPosition.x - 1.5f, this.player.ExactGraphicsPosition.x + 1.5f);
          vector2.y = Mathf.Clamp(vector2.y, this.player.ExactGraphicsPosition.y - 1.5f, this.player.ExactGraphicsPosition.y + 1.5f);
          this.pos = new Vector2Int((int) vector2.x, (int) vector2.y);
          if (((double) Time.time - (double) this.timeLastHoed < 1.5 ? (SingletonBehaviour<GameManager>.Instance.IsFarmableDataTileAndNotHoed(this.pos) ? 1 : 0) : (SingletonBehaviour<GameManager>.Instance.IsFarmableDataTile(this.pos) ? 1 : 0)) != 0 && !this.potentialHoeingSpots.Contains(this.pos))
            this.potentialHoeingSpots.Add(this.pos);
        }
      }
      this.SelectCurrentHoeItemOLDGCALLOC();
    }
    this._animator.SetInteger("Direction", (int) this.player.facingDirection);
    this._animator.SetBool("Swinging", this.Attacking);
    this._animator.SetFloat("AttackSpeed", this.AttackSpeed());
  }

  private void SelectCurrentHoeItemOLDGCALLOC()
  {
    if (this.potentialHoeingSpots.Count > 0)
    {
      this.potentialHoeingSpots = this.potentialHoeingSpots.OrderBy<Vector2Int, float>((Func<Vector2Int, float>) (x => Vector2.Distance(this.mousePosFloat, (Vector2) x + new Vector2(0.5f, 0.5f)))).ToList<Vector2Int>();
      this.pos = this.potentialHoeingSpots[0];
      this.SetSelectionOnTile(this.pos);
    }
    else
      this._selection?.SetActive(false);
  }

  private void SelectCurrentHoeItem()
  {
    if (this.potentialHoeingSpots.Count > 0)
    {
      this.currentSpot = this.GetCurrentSpot();
      this.SetSelectionOnTile(this.currentSpot);
    }
    else
      this._selection?.SetActive(false);
  }

  private Vector2Int GetCurrentSpot()
  {
    Vector2Int currentSpot = new Vector2Int();
    float num1 = float.MaxValue;
    foreach (Vector2Int potentialHoeingSpot in this.potentialHoeingSpots)
    {
      Vector2 vector2 = new Vector2(0.5f, 0.5f);
      float num2;
      if (MouseVisualManager.UsingController && (UnityEngine.Object) Player.Instance != (UnityEngine.Object) null)
      {
        this.playerPosition.x = Player.Instance.transform.position.x;
        this.playerPosition.y = Player.Instance.transform.position.y;
        num2 = Vector2.Distance(this.playerPosition, (Vector2) potentialHoeingSpot + vector2);
      }
      else
        num2 = Vector2.Distance(this.mousePosFloat, (Vector2) potentialHoeingSpot + vector2);
      if ((double) num2 < (double) num1)
      {
        currentSpot = potentialHoeingSpot;
        num1 = num2;
      }
    }
    return currentSpot;
  }

  protected override void OnDisable()
  {
    base.OnDisable();
    if (GameManager.ApplicationQuitting || GameManager.SceneTransitioning)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this._selection);
  }
}
