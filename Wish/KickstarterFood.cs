// Decompiled with JetBrains decompiler
// Type: Wish.KickstarterFood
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

public class KickstarterFood : UseItem
{
  [SerializeField]
  private float _healthAdd;
  [SerializeField]
  private bool _autoplay;
  [SerializeField]
  private bool _startAtTop;
  private bool _eating;
  private Transform _itemGraphics;

  public bool Eating => this._eating;

  protected virtual void Awake()
  {
    this._itemGraphics = this.transform.Find("Graphics");
    if (!this._autoplay)
      return;
    this.UseDown1();
  }

  protected virtual void Start()
  {
    switch (this.player.facingDirection)
    {
      case Direction.North:
        this.transform.localPosition = new Vector3(0.0f, 0.0f, 0.01f);
        break;
      case Direction.South:
        this.transform.localPosition = new Vector3(0.0f, 0.0f, -0.01f);
        break;
      case Direction.East:
        this.transform.localPosition = new Vector3(0.5f, 0.0f, 0.0f);
        break;
      case Direction.West:
        this.transform.localPosition = new Vector3(-0.5f, 0.0f, 0.0f);
        break;
    }
  }

  public override void UseDown1()
  {
    if (this._eating)
      return;
    this.StartCoroutine(this.EatFoodRoutine());
  }

  protected virtual void Update()
  {
    if (this._eating)
    {
      this.transform.localPosition = new Vector3(0.0f, -0.1f, -0.01f);
    }
    else
    {
      switch (this.player.facingDirection)
      {
        case Direction.North:
          this.transform.localPosition = new Vector3(0.0f, -0.0833333358f, 0.01f);
          break;
        case Direction.South:
          this.transform.localPosition = new Vector3(0.0f, -0.0833333358f, -0.01f);
          break;
        case Direction.East:
          this.transform.localPosition = new Vector3(0.5416667f, -0.0833333358f, 0.0f);
          break;
        case Direction.West:
          this.transform.localPosition = new Vector3(-0.5416667f, -0.0833333358f, 0.0f);
          break;
      }
    }
  }

  private IEnumerator EatFoodRoutine()
  {
    this._eating = true;
    float z = this._itemGraphics.transform.localPosition.z;
    this._itemGraphics.transform.localPosition = new Vector3(this._itemGraphics.transform.localPosition.x, this._itemGraphics.transform.localPosition.y, -1f);
    if (this._startAtTop)
    {
      this._itemGraphics.DOLocalMoveX(0.4f, 0.3f).From<TweenerCore<Vector3, Vector3, VectorOptions>>().SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine);
      this._itemGraphics.DOLocalMoveZ(z, 0.3f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutSine);
      yield return (object) new WaitForSeconds(0.18f);
    }
    else
    {
      this._itemGraphics.DOLocalMoveY(0.75f, 1f).From<TweenerCore<Vector3, Vector3, VectorOptions>>();
      this._itemGraphics.DOLocalMoveZ(-2.15f, 0.4f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.OutQuad);
      this._itemGraphics.DOLocalMoveZ(z, 0.6f).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.InQuad).SetDelay<TweenerCore<Vector3, Vector3, VectorOptions>>(0.4f);
      yield return (object) new WaitForSeconds(0.9f);
    }
    this._eating = false;
  }

  public override void ReceiveUseEvent(Vector2 mousePosition, byte[] meta) => this.UseDown1();
}
