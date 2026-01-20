// Decompiled with JetBrains decompiler
// Type: Wish.WishRenderer1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
public class WishRenderer1 : MonoBehaviour
{
  public bool angled;
  private SpriteRenderer spriteRenderer;

  private void Start()
  {
    if (!this.angled)
      return;
    this.GenerateSpriteMesh();
  }

  private void OnValidate()
  {
    int num = this.angled ? 1 : 0;
  }

  private void GenerateSpriteMesh()
  {
    this.spriteRenderer = this.GetComponent<SpriteRenderer>();
    Sprite sprite = this.spriteRenderer.sprite;
    List<Vector2> vector2List = new List<Vector2>();
    float num = Mathf.Sqrt(2f) / 2f;
    for (int index = 0; index < sprite.vertices.Length; ++index)
    {
      if (this.angled)
        vector2List.Add(new Vector2(sprite.vertices[index].x, sprite.vertices[index].y * num));
    }
    sprite.OverrideGeometry(vector2List.ToArray(), sprite.triangles);
  }
}
