// Decompiled with JetBrains decompiler
// Type: Wish.WishRenderer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class WishRenderer : MonoBehaviour
{
  public Sprite sprite;
  public bool angled;
  private MeshFilter meshFilter;

  private void Awake()
  {
  }

  private void OnValidate()
  {
  }

  private void GenerateSpriteMesh()
  {
    this.meshFilter = this.GetComponent<MeshFilter>();
    List<Vector3> vector3List = new List<Vector3>();
    List<Vector2> vector2List = new List<Vector2>();
    List<int> intList = new List<int>();
    float num = Camera.main.gameObject.GetComponent<CustomProjection>().enabled ? Mathf.Sqrt(2f) / 2f : 1f;
    for (int index = 0; index < this.sprite.vertices.Length; ++index)
    {
      if (this.angled)
        vector3List.Add(new Vector3(this.sprite.vertices[index].x, this.sprite.vertices[index].y * num, -this.sprite.vertices[index].y * this.transform.localScale.y * num));
      else
        vector3List.Add((Vector3) this.sprite.vertices[index]);
    }
    for (int index = 0; index < this.sprite.uv.Length; ++index)
    {
      Debug.Log((object) this.sprite.uv[index].ToString("F8"));
      vector2List.Add(this.sprite.uv[index]);
    }
    for (int index = 0; index < this.sprite.triangles.Length; ++index)
      intList.Add((int) this.sprite.triangles[index]);
    Object.DestroyImmediate((Object) this.meshFilter.sharedMesh);
    this.meshFilter.sharedMesh = new Mesh();
    this.meshFilter.sharedMesh.vertices = vector3List.ToArray();
    this.meshFilter.sharedMesh.uv = vector2List.ToArray();
    this.meshFilter.sharedMesh.triangles = intList.ToArray();
    this.meshFilter.sharedMesh.RecalculateNormals();
    this.GetComponent<MeshRenderer>().material.mainTexture = (Texture) this.sprite.texture;
  }
}
