// Decompiled with JetBrains decompiler
// Type: Wish.Decoration
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Sirenix.Utilities;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using ZeroFormatter;

#nullable disable
namespace Wish;

public class Decoration : Entity
{
  private Vector3Int _position = Vector3Int.zero;
  [Header("Decoration Settings")]
  public Vector2Int size = Vector2Int.one;
  public Vector2Int placementSize = Vector2Int.one;
  public Vector2Int offset = Vector2Int.zero;
  public bool placeableOnTables;
  public bool placeableOnWalls;
  public bool placeableAsRug;
  public bool placeableInWater;
  public bool fadeWhenBehind;
  public bool placed;
  public Placeable placeable;
  public bool pickaxeable = true;
  public bool axeable;
  public bool canBeDestroyedFromDecoration = true;
  public bool isMailbox;
  public bool localOnly;
  public string decorationName;
  protected bool prePlaced;
  protected Player player;
  protected Renderer[] renderers;
  protected byte fadeCount;
  protected HashSet<Collider2D> fadeObjects = new HashSet<Collider2D>();
  private Tween redTween;
  private bool setRedThisFrame;

  public Vector3Int Position
  {
    get => this._position;
    set
    {
      this._position = value;
      if (!this.prePlaced && this.Size.x > 0 && this.Size.y > 0)
        SingletonBehaviour<GameManager>.Instance?.SetObjectSubTile(this._position, this.VariationSize((int) this.variation), this);
      if (!(bool) (UnityEngine.Object) this.graphics)
        return;
      float num = (float) (-9.9999997473787516E-06 * ((double) this.transform.position.x + (double) this.transform.position.y / 2.0 % 13.0));
      if (this.placeableAsRug)
        this.graphics.localPosition = new Vector3(0.0f, num - 0.0045f, num - 0.0045f);
      else
        this.graphics.position += new Vector3(0.0f, num, num);
    }
  }

  public bool Placed => this.placed || this.sceneID != (short) 0;

  public virtual int UpdateOrder => 100;

  public virtual Vector2Int Size => this.size;

  public virtual Vector2Int PlacementSize => this.placementSize;

  [HideInInspector]
  public int id { get; set; } = -1;

  [HideInInspector]
  public short sceneID { get; set; }

  [HideInInspector]
  public byte[] meta { get; set; }

  [HideInInspector]
  public byte variation { get; set; }

  public virtual bool Pickaxeable => this.pickaxeable;

  public virtual bool Axeable => this.axeable;

  public virtual Vector2Int VariationSize(int variation) => this.Size;

  public virtual Vector2Int VariationPlacementSize(int variation) => this.PlacementSize;

  public Vector3 Center
  {
    get
    {
      return new Vector3(this.transform.position.x + (float) ((double) this.Size.x / 6.0 / 2.0), this.transform.position.y + (float) ((double) this.Size.y / 6.0 / 4.0), this.transform.position.z);
    }
  }

  public Vector3 RealCenter
  {
    get
    {
      return new Vector3(this.transform.position.x + (float) ((double) this.Size.x / 6.0 / 2.0), this.transform.position.y + (float) ((double) this.Size.y / 6.0 / 2.0 * 1.4142135381698608), this.transform.position.z);
    }
  }

  public Vector3 GetCenter(Vector3 position)
  {
    return new Vector3(position.x + (float) ((double) this.Size.x / 6.0 / 2.0), position.y + (float) ((double) this.Size.y / 6.0 / 2.0 * 1.4142135381698608), position.z);
  }

  public virtual bool Breakable => true;

  public virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Open" }
      };
    }
  }

  protected override void Awake()
  {
    base.Awake();
    this.prePlaced = (bool) (UnityEngine.Object) this.transform.parent && this.transform.parent.name.Equals("Pre-Placed");
    this.renderers = this.GetComponentsInChildren<Renderer>();
  }

  protected virtual void OnEnable()
  {
    if (!this.prePlaced)
      return;
    if ((bool) (UnityEngine.Object) SingletonBehaviour<GameManager>.Instance)
    {
      this.player = Player.Instance;
      if (!(this.Position == Vector3Int.zero))
        return;
      this.UpdatePosition();
    }
    else
      GameManager.onGameManagerInitialized += (UnityAction) (() =>
      {
        this.player = Player.Instance;
        if (!(this.Position == Vector3Int.zero))
          return;
        this.UpdatePosition();
      });
  }

  private IEnumerator DelayUpdatePosition()
  {
    Decoration decoration = this;
    yield return (object) null;
    if (decoration.isActiveAndEnabled)
    {
      decoration.player = Player.Instance;
      int num = decoration.Position == Vector3Int.zero ? 1 : 0;
    }
  }

  public void UpdatePosition()
  {
    this.player = Player.Instance;
    if (!(this.Position == Vector3Int.zero))
      return;
    this.Position = new Vector3Int((int) ((double) this.transform.position.x * 6.0 + 3.0 / 1000.0), (int) (((double) this.transform.position.y - (double) this.transform.position.z + 3.0 / 1000.0) * 6.0 / 1.4142135381698608), this.Position.z);
  }

  public void GetPosition()
  {
    this.Position = new Vector3Int((int) ((double) this.transform.position.x * 6.0 + 3.0 / 1000.0), (int) (((double) this.transform.position.y - (double) this.transform.position.z + 3.0 / 1000.0) * 6.0 / 1.4142135381698608), this.Position.z);
  }

  protected void SetTransformPosition()
  {
  }

  protected void SetColliderSize(int x, int y)
  {
    BoxCollider2D component = this.GetComponent<BoxCollider2D>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.size = new Vector2((float) x / 6f, (float) ((double) y / 6.0 * 1.4142135381698608));
    component.offset = component.size / 2f;
    component.isTrigger = false;
  }

  protected virtual void OnDisable()
  {
  }

  protected virtual void OnTriggerStay2D(Collider2D collider)
  {
    if (this.fadeObjects.Contains(collider) || (double) collider.transform.position.y - (double) this.transform.position.y < 1.0)
      return;
    EnemyAI component = collider.GetComponent<EnemyAI>();
    if (!this.fadeWhenBehind || !(bool) (UnityEngine.Object) collider.GetComponent<Player>() && (!(bool) (UnityEngine.Object) component || component is NPCAI))
      return;
    this.fadeObjects.Add(collider);
    ++this.fadeCount;
    if (this.fadeCount != (byte) 1)
      return;
    foreach (Renderer renderer in this.renderers)
    {
      Renderer rend = renderer;
      if (rend.material.HasProperty("_Color"))
      {
        Color treeColor = rend.material.GetColor("_Color");
        DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => rend.material.SetColor("_Color", x)), 0.4f, 0.33f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear);
      }
      if (rend.material.HasProperty("_Glow"))
        DOVirtual.Float(rend.material.GetFloat("_Glow"), 0.0f, 0.33f, (TweenCallback<float>) (x => rend.material.SetFloat("_Glow", x))).SetEase<Tweener>(Ease.Linear);
    }
  }

  protected virtual void OnTriggerExit2D(Collider2D collider)
  {
    if (!this.fadeObjects.Contains(collider))
      return;
    EnemyAI component = collider.GetComponent<EnemyAI>();
    if (!this.fadeWhenBehind || !(bool) (UnityEngine.Object) collider.GetComponent<Player>() && (!(bool) (UnityEngine.Object) component || component is NPCAI))
      return;
    this.fadeObjects.Remove(collider);
    --this.fadeCount;
    if (this.fadeCount > (byte) 0)
      return;
    foreach (Renderer renderer in this.renderers)
    {
      Renderer rend = renderer;
      if (rend.material.HasProperty("_Color"))
      {
        Color treeColor = rend.material.GetColor("_Color");
        DOTween.ToAlpha((DOGetter<Color>) (() => treeColor), (DOSetter<Color>) (x => rend.material.SetColor("_Color", x)), 1f, 0.33f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.Linear);
      }
      if (rend.material.HasProperty("_Glow"))
        DOVirtual.Float(rend.material.GetFloat("_Glow"), 1f, 0.33f, (TweenCallback<float>) (x => rend.material.SetFloat("_Glow", x))).SetEase<Tweener>(Ease.Linear);
    }
  }

  public void SetRed()
  {
    if (this.renderers == null || this.setRedThisFrame)
      return;
    Tween redTween = this.redTween;
    if (redTween != null)
      redTween.Kill();
    foreach (Renderer renderer in this.renderers)
    {
      Renderer rend = renderer;
      if ((bool) (UnityEngine.Object) rend && rend.material.HasProperty("_Color"))
      {
        rend.material.SetColor("_Color", Color.Lerp(Color.white, Color.red, 0.4f));
        this.redTween = (Tween) DOVirtual.Float(0.45f, 0.0f, 0.2f, (TweenCallback<float>) (x =>
        {
          if (!(bool) (UnityEngine.Object) rend)
            return;
          rend.material.SetColor("_Color", Color.Lerp(Color.white, Color.red, x));
        })).SetEase<Tweener>(Ease.Linear);
      }
    }
    this.setRedThisFrame = true;
    if (GameManager.SceneTransitioning || !(bool) (UnityEngine.Object) this || this.Equals((object) null) || !(bool) (UnityEngine.Object) this.gameObject || !this.isActiveAndEnabled)
      return;
    this.StartCoroutine(this.UnSetRedRoutine());
  }

  private IEnumerator UnSetRedRoutine()
  {
    yield return (object) null;
    this.setRedThisFrame = false;
  }

  public void CancelRed()
  {
    if (this.renderers == null)
      return;
    Tween redTween = this.redTween;
    if (redTween != null)
      redTween.Kill();
    foreach (Renderer renderer in this.renderers)
    {
      if (renderer.material.HasProperty("_Color"))
        renderer.material.SetColor("_Color", Color.white);
    }
  }

  public virtual void SetMeta(DecorationPositionData decorationData)
  {
    this.meta = decorationData.meta;
  }

  public virtual void OnPlaced()
  {
  }

  public virtual void OnDestroyed()
  {
    if (!this.decorationName.IsNullOrWhitespace())
      SingletonBehaviour<GameSave>.Instance.SetProgressIntWorld(this.decorationName + "sPlaced", SingletonBehaviour<GameSave>.Instance.GetProgressIntWorld(this.decorationName + "sPlaced") - 1);
    SingletonBehaviour<GameManager>.Instance.DeleteObjectSubTile(this.Position, this.VariationSize((int) this.variation), (int) ScenePortalManager.ActiveSceneIndex, true);
  }

  public virtual void SendNewMeta(byte[] newMeta)
  {
  }

  public virtual void ReceiveNewMeta(byte[] newMeta)
  {
  }

  public virtual void UpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
  }

  public virtual bool HasLocalMetaUpdate => false;

  public virtual void LateUpdateMetaOvernight(ref DecorationPositionData decorationData)
  {
  }

  [ContextMenu("Set Size")]
  protected virtual void SetSize()
  {
    this.size = new Vector2Int((int) ((double) this.GetComponentInChildren<MeshGenerator>().MaxX / 24.0 * 6.0), (int) ((double) this.GetComponentInChildren<MeshGenerator>().MaxY / 24.0 * 6.0));
    Vector3 position = this.transform.position;
    Vector2Int size = this.Size;
    double x = (double) size.x;
    size = this.Size;
    double y = (double) size.y;
    Vector3 vector3 = new Vector3((float) x, (float) y) / 6f / 2f;
    Wish.Utilities.DrawBox((Vector2) (position + vector3), (Vector2) (this.Size / 6), 0.0f, Vector2.zero, 0.0f);
  }

  public Vector3 HitPosition
  {
    get
    {
      Vector3 position = this.transform.position;
      Vector2Int size = this.Size;
      double x = (double) size.x / 6.0 / 2.0;
      size = this.Size;
      double y = (double) size.y / 6.0 / 2.0 / 1.4142135381698608;
      size = this.Size;
      double z = -(double) size.y / 6.0 / 2.0 / 1.4142135381698608;
      Vector3 vector3 = new Vector3((float) x, (float) y, (float) z);
      return position + vector3;
    }
  }

  public virtual void SaveMeta()
  {
  }

  protected static float TimeFromDate(DateTime date)
  {
    return (float) (date.Minute + date.Hour * 60 + date.Day * 24 * 60) + (float) date.Second / 60f + (float) (date.Year * 28 * 24 * 60);
  }

  public static bool DeserializeMeta<T>(byte[] meta, ref T data) where T : new()
  {
    if (meta != null)
    {
      if (meta.Length != 0)
      {
        try
        {
          data = ZeroFormatterSerializer.Deserialize<T>(meta);
        }
        catch (Exception ex)
        {
          Debug.Log((object) ex);
          data = new T();
          return false;
        }
        return (object) data != null;
      }
    }
    data = new T();
    return false;
  }
}
