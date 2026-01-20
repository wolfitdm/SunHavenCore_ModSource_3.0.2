// Decompiled with JetBrains decompiler
// Type: Wish.Table
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class Table : Decoration
{
  [SerializeField]
  public Vector2Int tableOffset;
  [SerializeField]
  public Vector2Int tableSize;

  public virtual float Height(Vector3Int pos)
  {
    return (float) ((double) this.Renderer.GetComponent<MeshGenerator>().Squares[0].TopRight.z / 24.0 / 1.4142135381698608) - this.graphics.position.z;
  }

  public virtual bool CanPlaceDecoration(Vector3Int pos)
  {
    Vector2Int vector2Int = new Vector2Int(pos.x - this.Position.x, pos.y - this.Position.y);
    return vector2Int.x >= this.tableOffset.x && vector2Int.x < this.tableOffset.x + this.tableSize.x && vector2Int.y >= this.tableOffset.y && vector2Int.y < this.tableOffset.y + this.tableSize.y;
  }
}
