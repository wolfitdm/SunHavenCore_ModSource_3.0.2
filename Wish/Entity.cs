// Decompiled with JetBrains decompiler
// Type: Wish.Entity
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Entity : MonoBehaviour
{
  protected Transform graphics;
  protected SpriteRenderer _spriteRenderer;
  protected Renderer _renderer;

  public Transform Graphics => this.graphics;

  public virtual SpriteRenderer SpriteRenderer => this._spriteRenderer;

  public virtual Renderer Renderer => this._renderer;

  protected virtual void Awake() => this.GetGraphics();

  public void Flat()
  {
    this.GetGraphics();
    MeshGenerator componentInChildren = this.GetComponentInChildren<MeshGenerator>();
    if (!(bool) (Object) componentInChildren)
      return;
    foreach (Square square in componentInChildren.Squares)
    {
      square.BotLeft.z = 0.0f;
      square.BotRight.z = 0.0f;
      square.TopLeft.z = 0.0f;
      square.TopRight.z = 0.0f;
    }
    componentInChildren.GenerateMesh();
  }

  public void FlatAllChildren()
  {
    this.GetGraphics();
    foreach (MeshGenerator componentsInChild in this.GetComponentsInChildren<MeshGenerator>())
    {
      if (!(bool) (Object) componentsInChild)
        break;
      foreach (Square square in componentsInChild.Squares)
      {
        square.BotLeft.z = 0.0f;
        square.BotRight.z = 0.0f;
        square.TopLeft.z = 0.0f;
        square.TopRight.z = 0.0f;
      }
      componentsInChild.GenerateMesh();
    }
  }

  public void OutRandom()
  {
    this.GetGraphics();
    float num = -Random.Range(0.002025f, 0.004f);
    if (this.name.ToLower().Contains("top"))
      num = -Random.Range(0.004025f, 3f / 500f);
    if (this.name.ToLower().Contains("bottom") || this.name.ToLower().Contains("opaque"))
      num = -Random.Range(2.5E-05f, 1f / 500f);
    this.graphics.localPosition = new Vector3(0.0f, num, num);
  }

  private void GetGraphics()
  {
    if ((bool) (Object) this.graphics)
      return;
    this.graphics = this.transform.Find("Graphics");
    if (!(bool) (Object) this.graphics)
    {
      this._renderer = this.GetComponent<Renderer>();
      if ((bool) (Object) this._renderer)
        this.graphics = this.transform;
    }
    if (!(bool) (Object) this.graphics)
    {
      this._renderer = this.GetComponentInChildren<Renderer>();
      if ((bool) (Object) this._renderer)
        this.graphics = this._renderer.transform;
    }
    if (!(bool) (Object) this.graphics)
      return;
    this._spriteRenderer = this.graphics.GetComponent<SpriteRenderer>();
    this._renderer = this.graphics.GetComponent<Renderer>();
  }

  [ContextMenu("Setup Collider")]
  protected virtual void SetupCollider()
  {
    BoxCollider2D boxCollider2D1 = this.transform.GetChild(0).gameObject.AddComponent<BoxCollider2D>();
    BoxCollider2D boxCollider2D2 = this.gameObject.AddComponent<BoxCollider2D>();
    boxCollider2D2.size = boxCollider2D1.size * 0.75f;
    boxCollider2D2.offset = boxCollider2D1.offset;
    boxCollider2D2.isTrigger = true;
    Object.DestroyImmediate((Object) boxCollider2D1);
  }

  [ContextMenu("Setup Full Collider")]
  protected virtual void SetupFullCollider()
  {
    BoxCollider2D boxCollider2D1 = this.transform.GetChild(0).gameObject.AddComponent<BoxCollider2D>();
    BoxCollider2D boxCollider2D2 = this.gameObject.AddComponent<BoxCollider2D>();
    boxCollider2D2.size = boxCollider2D1.size;
    boxCollider2D2.offset = boxCollider2D1.offset;
    boxCollider2D2.isTrigger = false;
    Object.DestroyImmediate((Object) boxCollider2D1);
  }

  protected void FadeOut(Renderer renderer, float duration, UnityAction onComplete = null)
  {
    Color color = Color.white;
    DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => renderer.material.SetColor("_Color", x)), 0.0f, duration).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() =>
    {
      this.gameObject.SetActive(false);
      UnityAction unityAction = onComplete;
      if (unityAction == null)
        return;
      unityAction();
    }));
  }
}
