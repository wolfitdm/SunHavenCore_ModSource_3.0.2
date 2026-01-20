// Decompiled with JetBrains decompiler
// Type: Wish.Cloud
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Cloud : Entity
{
  [SerializeField]
  private List<GameObject> cloudSizes;
  private float _timeStart;
  private const float _duration = 6f;
  private bool fromLocalPlayer;
  private int width;
  private HashSet<Vector2Int> wateredPositions = new HashSet<Vector2Int>();

  public void SetCloudPath(Direction direction, int skillLevel, bool fromLocalPlayer = true)
  {
    for (int index = 0; index < this.cloudSizes.Count; ++index)
      this.cloudSizes[index].SetActive(index == Mathf.Clamp(skillLevel - 1, 0, this.cloudSizes.Count - 1));
    int num1 = 10;
    float num2 = 1f;
    this.width = 5;
    this._timeStart = Time.time;
    this.transform.localScale = new Vector3(0.1f, 0.1f, 0.1f);
    this.transform.DOScale(new Vector3(num2, num2, num2), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutCubic);
    this.transform.DOScale(new Vector3(0.1f, 0.1f, 0.1f), 0.25f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InCubic).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(5.75f);
    this.transform.DOBlendableLocalMoveBy(Utilities.OffsetFromDirection(direction) * (float) num1, 6f).SetEase<Tweener>(Ease.Linear).OnComplete<Tweener>((TweenCallback) (() => DestroyUtilities.DestroyDebug((Object) this.gameObject)));
    Color treeColor = this.Renderer.material.GetColor("_Color");
    this.Renderer.material.SetColor("_Color", new Color(1f, 1f, 1f, 0.8f));
    DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => this.Renderer.material.SetColor("_Color", x)), 0.8f, 0.25f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear).From(0.1f);
    this.fromLocalPlayer = fromLocalPlayer;
    this.wateredPositions.Clear();
  }

  protected virtual void Update()
  {
    if (!this.fromLocalPlayer)
      return;
    for (int index1 = -this.width / 2; (double) index1 < (double) this.width / 2.0; ++index1)
    {
      for (int index2 = -this.width / 2; (double) index2 < (double) this.width / 2.0; ++index2)
      {
        if (Utilities.Chance(5f * Time.deltaTime * Mathf.Lerp(0.333f, 2f, (float) (((double) Time.time - (double) this._timeStart) / 4.0))))
        {
          Vector3 vector3 = new Vector3(this.transform.position.x + (float) index1, this.transform.position.y / 1.41421354f + (float) index2);
          Vector2Int position = new Vector2Int((int) vector3.x, (int) vector3.y);
          int cropID;
          if (SingletonBehaviour<TileManager>.Instance.IsWaterable(position) && !this.wateredPositions.Contains(position) && SingletonBehaviour<TileManager>.Instance.Water(position, ScenePortalManager.ActiveSceneIndex, out cropID))
          {
            Player.Instance.AddEXP(ProfessionType.Farming, 1f);
            UnityAction<int> onWater = WateringCan.onWater;
            if (onWater != null)
              onWater(cropID);
            this.wateredPositions.Add(position);
          }
        }
      }
    }
  }
}
