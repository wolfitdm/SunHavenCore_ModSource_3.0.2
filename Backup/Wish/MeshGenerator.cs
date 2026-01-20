// Decompiled with JetBrains decompiler
// Type: Wish.MeshGenerator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

[RequireComponent(typeof (MeshFilter))]
[RequireComponent(typeof (MeshRenderer))]
[DefaultExecutionOrder(10000)]
public class MeshGenerator : MonoBehaviour
{
  [SerializeField]
  public Material shader;
  [SerializeField]
  public Sprite sprite;
  [SerializeField]
  public bool animated;
  [SerializeField]
  public bool flip;
  [SerializeField]
  public bool reverse;
  [SerializeField]
  public bool rotate;
  [SerializeField]
  private List<Square> _squares = new List<Square>();
  public bool editing = true;
  [HideInInspector]
  public Vector3 position;
  public UnityAction OnMeshGenerated;
  private int[] _triangles;
  private float _minXUV;
  private float _maxXUV;
  private float _minYUV;
  private float _maxYUV;
  private float _minXvert;
  private float _maxXvert;
  private float _minYvert;
  private float _maxYvert;
  [SerializeField]
  [HideInInspector]
  private MeshCollider _meshCollider;
  private MeshFilter _meshFilter;
  private MeshRenderer _meshRenderer;
  private Sprite _prevSprite;
  private bool _prevFlip;
  private bool firstPassComplete;
  private Material prevMaterial;
  private Vector3[] vertices;
  private Vector3[] normals;
  private int frameSeed;
  private bool inRange = true;
  public bool alwaysInRange;
  private bool usingBakedMesh;
  private static readonly ProfilerMarker s_Step1PerfMarker = new ProfilerMarker("MeshGenerator.Step1");
  private static readonly ProfilerMarker s_Step2PerfMarker = new ProfilerMarker("MeshGenerator.Step2");
  private static readonly ProfilerMarker s_Step3PerfMarker = new ProfilerMarker("MeshGenerator.Step3");
  private static readonly ProfilerMarker s_Step4PerfMarker = new ProfilerMarker("MeshGenerator.Step4");
  private static readonly ProfilerMarker s_Step5PerfMarker = new ProfilerMarker("MeshGenerator.Step5");
  private static readonly ProfilerMarker s_Step6PerfMarker = new ProfilerMarker("MeshGenerator.Step6");
  private static readonly ProfilerMarker s_Step7PerfMarker = new ProfilerMarker("MeshGenerator.Step7");
  private static readonly ProfilerMarker s_Step8PerfMarker = new ProfilerMarker("MeshGenerator.Step8");
  private static readonly ProfilerMarker s_Step9PerfMarker = new ProfilerMarker("MeshGenerator.Step9");
  private static Dictionary<string, (Vector2[], Vector2[])> sprites = new Dictionary<string, (Vector2[], Vector2[])>();
  private Square square = new Square();

  public int MaxX => Mathf.RoundToInt(this._maxXvert * 24f);

  public int MinX => Mathf.RoundToInt(this._minXvert * 24f);

  public int MaxY => Mathf.RoundToInt(this._maxYvert * 24f);

  public int MinY => Mathf.RoundToInt(this._minYvert * 24f);

  public List<Square> Squares
  {
    get => this._squares;
    set => this._squares = value;
  }

  private void Start()
  {
    this.GetComponentReferences();
    if (!this.animated && ((bool) (UnityEngine.Object) this.GetComponent<Animator>() || (bool) (UnityEngine.Object) this.GetComponentInParent<Animator>()))
      this.animated = true;
    if ((UnityEngine.Object) this._meshFilter.sharedMesh != (UnityEngine.Object) null && !this.animated)
    {
      this.usingBakedMesh = true;
      if ((UnityEngine.Object) this._meshCollider != (UnityEngine.Object) null && (bool) (UnityEngine.Object) this._meshCollider && !this.gameObject.isStatic)
        this._meshCollider.sharedMesh = this._meshFilter.sharedMesh;
      this.enabled = false;
    }
    else
    {
      this._prevSprite = this.sprite;
      this._prevFlip = this.flip;
      this.frameSeed = UnityEngine.Random.Range(1, 11);
      this._triangles = new int[this._squares.Count * 6];
      this.GenerateMesh();
      if (this.animated)
        return;
      this.enabled = false;
    }
  }

  private void GetComponentReferences()
  {
    if (!(bool) (UnityEngine.Object) this._meshCollider)
      this._meshCollider = this.GetComponent<MeshCollider>();
    if (!(bool) (UnityEngine.Object) this._meshFilter)
      this._meshFilter = this.GetComponent<MeshFilter>();
    if ((bool) (UnityEngine.Object) this._meshRenderer)
      return;
    this._meshRenderer = this.GetComponent<MeshRenderer>();
  }

  private void LateUpdate()
  {
    if (this.gameObject.isStatic)
      this.enabled = false;
    if ((bool) (UnityEngine.Object) Player.Instance && !this.alwaysInRange)
    {
      if ((Time.frameCount + this.frameSeed) % 10 == 0)
        this.inRange = (double) (this.transform.position - Player.Instance.Graphics.position).magnitude < 40.0;
      if (!this.inRange)
        return;
    }
    if (!(bool) (UnityEngine.Object) this.sprite)
    {
      this._meshRenderer.enabled = false;
    }
    else
    {
      this._meshRenderer.enabled = true;
      if (!((UnityEngine.Object) this._prevSprite != (UnityEngine.Object) this.sprite) && this._prevFlip == this.flip)
        return;
      this.ChangeSprite();
      this._prevSprite = this.sprite;
      this._prevFlip = this.flip;
    }
  }

  private void OnEnable() => this.GenerateMesh();

  public void ChangeSprite()
  {
    if (!Application.isPlaying)
      this.GetComponentReferences();
    if (!(bool) (UnityEngine.Object) this._meshFilter || !(bool) (UnityEngine.Object) this._meshRenderer)
      return;
    if (!(bool) (UnityEngine.Object) this.sprite)
    {
      this._meshRenderer.enabled = false;
    }
    else
    {
      if (!Application.isPlaying)
        this.firstPassComplete = false;
      if (!this.firstPassComplete || (UnityEngine.Object) this._meshRenderer.sharedMaterial == (UnityEngine.Object) null || (UnityEngine.Object) this._meshRenderer.sharedMaterial.shader != (UnityEngine.Object) this.shader.shader || (UnityEngine.Object) this.prevMaterial != (UnityEngine.Object) this.shader)
      {
        if (Application.isPlaying && (UnityEngine.Object) this._meshRenderer.sharedMaterial != (UnityEngine.Object) null)
          DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshRenderer.sharedMaterial);
        this._meshRenderer.sharedMaterial = new Material(this.shader)
        {
          mainTexture = (Texture) this.sprite.texture
        };
        this.prevMaterial = this.shader;
        this.firstPassComplete = false;
      }
      else
        this._meshRenderer.sharedMaterial.mainTexture = (Texture) this.sprite.texture;
      this.CacheSpriteData();
      Vector2[] vector2Array1 = MeshGenerator.sprites[this.sprite.name].Item1;
      this._minXUV = vector2Array1[0].x;
      this._maxXUV = vector2Array1[1].x;
      this._minYUV = vector2Array1[2].y;
      this._maxYUV = vector2Array1[1].y;
      Vector2[] vector2Array2 = MeshGenerator.sprites[this.sprite.name].Item2;
      this._minXvert = vector2Array2[0].x;
      this._maxXvert = vector2Array2[1].x * (this.rotate ? 1.41421354f : 1f);
      this._minYvert = vector2Array2[2].y;
      this._maxYvert = vector2Array2[1].y;
      this.vertices = new Vector3[this._squares.Count * 4];
      this.normals = new Vector3[this._squares.Count * 4];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        this.vertices[index * 4] = new Vector3((float) ((double) this._squares[index].BotLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 1] = new Vector3((float) ((double) this._squares[index].BotRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 2] = new Vector3((float) ((double) this._squares[index].TopRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 3] = new Vector3((float) ((double) this._squares[index].TopLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608));
        if (this.reverse)
        {
          this.vertices[index * 4] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].BotRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 1] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].BotLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 2] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].TopLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 3] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].TopRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608));
        }
        this.normals[index * 4] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 1] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 2] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 3] = new Vector3(0.0f, -1f, -1f);
      }
      if (this._triangles == null || this._triangles.Length != this._squares.Count * 6)
        this._triangles = new int[this._squares.Count * 6];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        this._triangles[index * 6] = index * 4 + 2;
        this._triangles[index * 6 + 1] = index * 4 + 1;
        this._triangles[index * 6 + 2] = index * 4;
        this._triangles[index * 6 + 3] = index * 4 + 2;
        this._triangles[index * 6 + 4] = index * 4;
        this._triangles[index * 6 + 5] = index * 4 + 3;
      }
      Vector2[] vector2Array3 = new Vector2[this._squares.Count * 4];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        if (!this.flip)
        {
          vector2Array3[index * 4] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 1] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 1].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 2] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 2].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 3] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 3].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
        }
        else
        {
          vector2Array3[index * 4 + 1] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 1].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 3] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 2].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 2] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 3].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
        }
        if (this.reverse)
        {
          vector2Array3[index * 4].x = this._maxXUV - vector2Array3[index * 4].x + this._minXUV;
          vector2Array3[index * 4 + 1].x = this._maxXUV - vector2Array3[index * 4 + 1].x + this._minXUV;
          vector2Array3[index * 4 + 2].x = this._maxXUV - vector2Array3[index * 4 + 2].x + this._minXUV;
          vector2Array3[index * 4 + 3].x = this._maxXUV - vector2Array3[index * 4 + 3].x + this._minXUV;
        }
      }
      if ((UnityEngine.Object) this._meshFilter.sharedMesh == (UnityEngine.Object) null)
      {
        if (Application.isPlaying && (UnityEngine.Object) this._meshFilter.sharedMesh != (UnityEngine.Object) null)
          DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshFilter.sharedMesh);
        this._meshFilter.sharedMesh = new Mesh()
        {
          vertices = this.vertices,
          triangles = this._triangles,
          uv = vector2Array3,
          normals = this.normals
        };
        if ((UnityEngine.Object) this._meshCollider != (UnityEngine.Object) null && (bool) (UnityEngine.Object) this._meshCollider)
          this._meshCollider.sharedMesh = this._meshFilter.sharedMesh;
      }
      else
      {
        this._meshFilter.sharedMesh.SetVertices(this.vertices);
        this._meshFilter.sharedMesh.SetTriangles(this._triangles, 0);
        this._meshFilter.sharedMesh.uv = vector2Array3;
        this._meshFilter.sharedMesh.normals = this.normals;
      }
      this.editing = true;
      UnityAction onMeshGenerated = this.OnMeshGenerated;
      if (onMeshGenerated != null)
        onMeshGenerated();
      if (!Application.isPlaying)
        return;
      this.firstPassComplete = true;
    }
  }

  public void GenerateMesh()
  {
    if (!Application.isPlaying)
      this.GetComponentReferences();
    if (!(bool) (UnityEngine.Object) this._meshFilter || !(bool) (UnityEngine.Object) this._meshRenderer)
      return;
    if (!(bool) (UnityEngine.Object) this.sprite)
    {
      this._meshRenderer.enabled = false;
    }
    else
    {
      if (!Application.isPlaying)
        this.firstPassComplete = false;
      if (!this.firstPassComplete || (UnityEngine.Object) this._meshRenderer.sharedMaterial == (UnityEngine.Object) null || (UnityEngine.Object) this._meshRenderer.sharedMaterial.shader != (UnityEngine.Object) this.shader.shader || (UnityEngine.Object) this.prevMaterial != (UnityEngine.Object) this.shader)
      {
        if (Application.isPlaying)
        {
          if ((UnityEngine.Object) this._meshRenderer.sharedMaterial != (UnityEngine.Object) null)
          {
            try
            {
              DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshRenderer.sharedMaterial);
            }
            catch (Exception ex)
            {
              Debug.LogError((object) $"{this.name} {this.transform.parent.name}");
              throw;
            }
          }
        }
        this._meshRenderer.sharedMaterial = new Material(this.shader)
        {
          mainTexture = (Texture) this.sprite.texture
        };
        this.prevMaterial = this.shader;
        this.firstPassComplete = false;
      }
      else
        this._meshRenderer.sharedMaterial.mainTexture = (Texture) this.sprite.texture;
      this.CacheSpriteData();
      Vector2[] vector2Array1 = MeshGenerator.sprites[this.sprite.name].Item1;
      this._minXUV = vector2Array1[0].x;
      this._maxXUV = vector2Array1[1].x;
      this._minYUV = vector2Array1[2].y;
      this._maxYUV = vector2Array1[1].y;
      Vector2[] vector2Array2 = MeshGenerator.sprites[this.sprite.name].Item2;
      this._minXvert = vector2Array2[0].x;
      this._maxXvert = vector2Array2[1].x * (this.rotate ? 1.41421354f : 1f);
      this._minYvert = vector2Array2[2].y;
      this._maxYvert = vector2Array2[1].y;
      this.vertices = new Vector3[this._squares.Count * 4];
      this.normals = new Vector3[this._squares.Count * 4];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        this.vertices[index * 4] = new Vector3((float) ((double) this._squares[index].BotLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 1] = new Vector3((float) ((double) this._squares[index].BotRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 2] = new Vector3((float) ((double) this._squares[index].TopRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608));
        this.vertices[index * 4 + 3] = new Vector3((float) ((double) this._squares[index].TopLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608));
        if (this.reverse)
        {
          this.vertices[index * 4] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].BotRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotRight.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 1] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].BotLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].BotLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].BotLeft.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 2] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].TopLeft.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopLeft.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopLeft.z / 24.0 / 1.4142135381698608));
          this.vertices[index * 4 + 3] = new Vector3(this._maxXvert - (float) ((double) this._squares[index].TopRight.x / 24.0 * (this.rotate ? 1.4142135381698608 : 1.0)), (float) ((double) this._squares[index].TopRight.y / 24.0 * (this.rotate ? 1.0 : 1.4142135381698608) - (double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608), (float) (-(double) this._squares[index].TopRight.z / 24.0 / 1.4142135381698608));
        }
        this.normals[index * 4] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 1] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 2] = new Vector3(0.0f, -1f, -1f);
        this.normals[index * 4 + 3] = new Vector3(0.0f, -1f, -1f);
      }
      if (this._triangles == null || this._triangles.Length != this._squares.Count * 6)
        this._triangles = new int[this._squares.Count * 6];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        this._triangles[index * 6] = index * 4 + 2;
        this._triangles[index * 6 + 1] = index * 4 + 1;
        this._triangles[index * 6 + 2] = index * 4;
        this._triangles[index * 6 + 3] = index * 4 + 2;
        this._triangles[index * 6 + 4] = index * 4;
        this._triangles[index * 6 + 5] = index * 4 + 3;
      }
      Vector2[] vector2Array3 = new Vector2[this._squares.Count * 4];
      for (int index = 0; index < this._squares.Count; ++index)
      {
        if (!this.flip)
        {
          vector2Array3[index * 4] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 1] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 1].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 2] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 2].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 3] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 3].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
        }
        else
        {
          vector2Array3[index * 4 + 1] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 1].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].BotRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 3] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 2].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopRight.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
          vector2Array3[index * 4 + 2] = new Vector2(Mathf.LerpUnclamped(this._minXUV, this._maxXUV, (float) (((double) this.vertices[index * 4 + 3].x - (double) this._minXvert) / ((double) this._maxXvert - (double) this._minXvert))), Mathf.LerpUnclamped(this._minYUV, this._maxYUV, (float) (((double) this._squares[index].TopLeft.y / 24.0 - (double) this._minYvert) / ((double) this._maxYvert - (double) this._minYvert))));
        }
        if (this.reverse)
        {
          vector2Array3[index * 4].x = this._maxXUV - vector2Array3[index * 4].x + this._minXUV;
          vector2Array3[index * 4 + 1].x = this._maxXUV - vector2Array3[index * 4 + 1].x + this._minXUV;
          vector2Array3[index * 4 + 2].x = this._maxXUV - vector2Array3[index * 4 + 2].x + this._minXUV;
          vector2Array3[index * 4 + 3].x = this._maxXUV - vector2Array3[index * 4 + 3].x + this._minXUV;
        }
      }
      if (Application.isPlaying && (UnityEngine.Object) this._meshFilter.sharedMesh != (UnityEngine.Object) null)
        DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshFilter.sharedMesh);
      this._meshFilter.sharedMesh = new Mesh()
      {
        vertices = this.vertices,
        triangles = this._triangles,
        uv = vector2Array3,
        normals = this.normals
      };
      if ((UnityEngine.Object) this._meshCollider != (UnityEngine.Object) null && (bool) (UnityEngine.Object) this._meshCollider)
        this._meshCollider.sharedMesh = this._meshFilter.sharedMesh;
      this.editing = true;
      UnityAction onMeshGenerated = this.OnMeshGenerated;
      if (onMeshGenerated != null)
        onMeshGenerated();
      if (!Application.isPlaying)
        return;
      this.firstPassComplete = true;
    }
  }

  private void CacheSpriteData()
  {
    if (MeshGenerator.sprites.ContainsKey(this.sprite.name) && Application.isPlaying)
      return;
    Vector2[] uv = this.sprite.uv;
    Vector2[] vertices = this.sprite.vertices;
    MeshGenerator.sprites[this.sprite.name] = (uv, vertices);
  }

  public void SetDefault()
  {
    if ((bool) (UnityEngine.Object) this.sprite)
    {
      this.CacheSpriteData();
      Vector2[] vector2Array1 = MeshGenerator.sprites[this.sprite.name].Item1;
      this._minXUV = vector2Array1[0].x;
      this._maxXUV = vector2Array1[1].x;
      this._minYUV = vector2Array1[2].y;
      this._maxYUV = vector2Array1[1].y;
      Vector2[] vector2Array2 = MeshGenerator.sprites[this.sprite.name].Item2;
      this._minXvert = vector2Array2[0].x;
      this._maxXvert = vector2Array2[1].x * (this.rotate ? 1.41421354f : 1f);
      this._minYvert = vector2Array2[2].y;
      this._maxYvert = vector2Array2[1].y;
    }
    this.square.BotLeft.x = this._minXvert * 24f;
    this.square.BotLeft.y = this._minYvert * 24f;
    this.square.BotLeft.z = this._minYvert * 24f;
    this.square.BotRight.x = this._maxXvert * 24f;
    this.square.BotRight.y = this._minYvert * 24f;
    this.square.BotRight.z = this._minYvert * 24f;
    this.square.TopRight.x = this._maxXvert * 24f;
    this.square.TopRight.y = this._maxYvert * 24f;
    this.square.TopRight.z = this._maxYvert * 24f;
    this.square.TopLeft.x = this._minXvert * 24f;
    this.square.TopLeft.y = this._maxYvert * 24f;
    this.square.TopLeft.z = this._maxYvert * 24f;
    if (this._squares.Count <= 0)
      this._squares = new List<Square>() { this.square };
    else
      this._squares[0] = this.square;
    this.GenerateMesh();
  }

  public void Offset(int x, int y, int z = 12)
  {
    Vector3Int vector3Int = new Vector3Int(x, y, z);
    foreach (Square square in this._squares)
    {
      square.BotLeft += (Vector3) vector3Int;
      square.BotRight += (Vector3) vector3Int;
      square.TopLeft += (Vector3) vector3Int;
      square.TopRight += (Vector3) vector3Int;
    }
    this.GenerateMesh();
  }

  public void Table(int y)
  {
    this._squares.Clear();
    this._squares.Add(new Square()
    {
      BotLeft = new Vector3(this._minXvert * 24f, this._minYvert * 24f, this._minYvert * 24f),
      BotRight = new Vector3(this._maxXvert * 24f, this._minYvert * 24f, this._minYvert * 24f),
      TopRight = new Vector3(this._maxXvert * 24f, (float) y, (float) y),
      TopLeft = new Vector3(this._minXvert * 24f, (float) y, (float) y)
    });
    this._squares.Add(new Square()
    {
      BotLeft = new Vector3(this._minXvert * 24f, (float) y, (float) y),
      BotRight = new Vector3(this._maxXvert * 24f, (float) y, (float) y),
      TopRight = new Vector3(this._maxXvert * 24f, this._maxYvert * 24f, (float) y),
      TopLeft = new Vector3(this._minXvert * 24f, this._maxYvert * 24f, (float) y)
    });
    this.GenerateMesh();
  }

  public void Flatten(bool setEditting)
  {
    foreach (Square square in this._squares.ToArray())
    {
      this._squares.Add(new Square()
      {
        BotLeft = square.TopLeft,
        BotRight = square.TopRight,
        TopRight = new Vector3(square.TopRight.x, (float) this.MaxY, square.TopRight.z),
        TopLeft = new Vector3(square.TopLeft.x, (float) this.MaxY, square.TopLeft.z)
      });
      this._squares[this._squares.Count - 1].GenerateRandomColor();
      if (setEditting)
        this._squares[this._squares.Count - 1].editing = true;
    }
  }

  private void AddNewSquare()
  {
  }

  public void ResetEditing()
  {
    foreach (Square square in this._squares)
      square.editing = false;
  }

  private void OnDrawGizmos()
  {
    foreach (Square square in this._squares)
    {
      if (square.editing)
      {
        Debug.DrawLine(this.transform.TransformPoint(this.VertexFromPoint(square.BotLeft)), this.transform.TransformPoint(this.VertexFromPoint(square.BotRight)), square.color);
        Debug.DrawLine(this.transform.TransformPoint(this.VertexFromPoint(square.BotRight)), this.transform.TransformPoint(this.VertexFromPoint(square.TopRight)), square.color);
        Debug.DrawLine(this.transform.TransformPoint(this.VertexFromPoint(square.TopRight)), this.transform.TransformPoint(this.VertexFromPoint(square.TopLeft)), square.color);
        Debug.DrawLine(this.transform.TransformPoint(this.VertexFromPoint(square.TopLeft)), this.transform.TransformPoint(this.VertexFromPoint(square.BotLeft)), square.color);
      }
      else
        square.editing = false;
    }
  }

  private void OnDestroy()
  {
    if (!Application.isPlaying || this.usingBakedMesh)
      return;
    if ((bool) (UnityEngine.Object) this._meshFilter && (bool) (UnityEngine.Object) this._meshFilter.sharedMesh)
    {
      DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshFilter.sharedMesh);
      this._meshFilter.sharedMesh = (Mesh) null;
    }
    if (!(bool) (UnityEngine.Object) this._meshRenderer || !(bool) (UnityEngine.Object) this._meshRenderer.sharedMaterial)
      return;
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this._meshRenderer.sharedMaterial);
    this._meshRenderer.sharedMaterial = (Material) null;
  }

  private Vector3 VertexFromPoint(Vector3 point)
  {
    return new Vector3(point.x / 24f, (float) ((double) point.y / 24.0 * 1.4142135381698608 - (double) point.z / 24.0 / 1.4142135381698608), (float) (-(double) point.z / 24.0 / 1.4142135381698608));
  }

  public static Square EditingSquare { get; set; }
}
