// Decompiled with JetBrains decompiler
// Type: Wish.MineGenerator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Tilemaps;

#nullable disable
namespace Wish;

public class MineGenerator : SingletonBehaviour<MineGenerator>
{
  public Vector2Int firstMineStart;
  public Rock rockTile;
  public Rock oreTile;
  public Rock bigOreTile;
  public TileBase groundTile;
  private Vector2Int _leftMostTile = Vector2Int.zero;

  public PortalSpot MineExit { get; private set; }

  private void Start()
  {
  }

  private void Update()
  {
  }

  private void GenerateFloor(Vector2Int offset, Vector2Int size)
  {
    float num1 = Random.Range(0.0f, 10000f);
    float num2 = Random.Range(0.0f, 10000f);
    float num3 = Random.Range(0.0f, 0.125f);
    float num4 = Random.Range(12f, 25f);
    float num5 = Random.Range(12f, 25f);
    float num6 = (float) size.x / 2f;
    float num7 = (float) size.y / 2f;
    for (int index1 = 0; index1 < size.x; ++index1)
    {
      for (int index2 = 0; index2 < size.y; ++index2)
      {
        if ((double) Mathf.PerlinNoise((float) index1 / num4 + num1, (float) index2 / num5 + num2) * 0.30000001192092896 + ((double) num6 - (double) Mathf.Abs(num6 - (float) index1)) / (double) num6 * (((double) num7 - (double) Mathf.Abs(num7 - (float) index2)) / (double) num7) > 13.0 / 16.0 + (double) num3)
          SingletonBehaviour<GameManager>.Instance.SetBottomTile(new Vector2Int(this.firstMineStart.x + offset.x + index1, this.firstMineStart.y + offset.y + index2), this.groundTile);
      }
    }
  }

  private void GenerateHallway(Vector2Int to, Vector2Int from)
  {
    Vector2Int vector2Int = from;
    string str1 = vector2Int.ToString();
    vector2Int = to;
    string str2 = vector2Int.ToString();
    Debug.Log((object) $"Generating Hallway from {str1} to {str2}");
    for (int x = from.x; x < to.x; ++x)
    {
      float num1 = (float) (x - from.x) / (float) (to.x - from.x);
      int num2 = (int) ((double) to.y * (double) num1 + (double) from.y * (1.0 - (double) num1));
      for (int index1 = -1; index1 <= 1; ++index1)
      {
        for (int index2 = -1; index2 <= 1; ++index2)
          SingletonBehaviour<GameManager>.Instance.SetBottomTile(new Vector2Int(x + index1 + this.firstMineStart.x, num2 + index2 + this.firstMineStart.y), this.groundTile);
      }
    }
  }

  private void GenerateMine()
  {
    for (int x = this.firstMineStart.x; x < this.firstMineStart.x + 256 /*0x0100*/; ++x)
    {
      for (int y = this.firstMineStart.y; y < this.firstMineStart.y + 256 /*0x0100*/; ++y)
      {
        if ((double) Random.value < 0.012500000186264515 && !SingletonBehaviour<GameManager>.Instance.HasObject(new Vector3Int(x, y, 0), this.bigOreTile.Size) && SingletonBehaviour<GameManager>.Instance.HasBottomTile(new Vector2Int(x, y), this.bigOreTile.Size))
          Object.Instantiate<Rock>(this.bigOreTile, new Vector3((float) x, (float) y * 1.41421354f, -0.01f), Quaternion.identity);
      }
    }
    float num1 = Random.Range(0.1f, 0.13f);
    for (int x = this.firstMineStart.x; x < this.firstMineStart.x + 256 /*0x0100*/; ++x)
    {
      for (int y = this.firstMineStart.y; y < this.firstMineStart.y + 256 /*0x0100*/; ++y)
      {
        if ((double) Random.value < (double) Mathf.PerlinNoise((float) x / 3f, (float) y / 3f) * (double) num1 && !SingletonBehaviour<GameManager>.Instance.HasObject(new Vector3Int(x, y, 0), this.oreTile.Size) && SingletonBehaviour<GameManager>.Instance.HasBottomTile(new Vector2Int(x, y), this.oreTile.Size))
          Object.Instantiate<Rock>(this.oreTile, new Vector3((float) x, (float) y * 1.41421354f, -0.01f), Quaternion.identity);
      }
    }
    float num2 = Random.Range(0.3f, 0.5f);
    for (int x = this.firstMineStart.x; x < this.firstMineStart.x + 256 /*0x0100*/; ++x)
    {
      for (int y = this.firstMineStart.y; y < this.firstMineStart.y + 256 /*0x0100*/; ++y)
      {
        if ((double) Random.value < (double) Mathf.PerlinNoise((float) x / 6f, (float) y / 6f) * (double) num2 && !SingletonBehaviour<GameManager>.Instance.HasObject(new Vector3Int(x, y, 0), this.rockTile.Size) && SingletonBehaviour<GameManager>.Instance.HasBottomTile(new Vector2Int(x, y), this.rockTile.Size))
          Object.Instantiate<Rock>(this.rockTile, new Vector3((float) x, (float) y * 1.41421354f, -0.01f), Quaternion.identity);
      }
    }
  }

  public Vector2Int LeftMostTile()
  {
    if (this._leftMostTile != Vector2Int.zero)
      return this._leftMostTile;
    for (int index1 = 0; index1 < 128 /*0x80*/; ++index1)
    {
      for (int index2 = 0; index2 < 128 /*0x80*/; ++index2)
      {
        Vector2Int position = new Vector2Int(this.firstMineStart.x + index1, this.firstMineStart.y + index2);
        if (SingletonBehaviour<GameManager>.Instance.HasBottomTile(position))
        {
          this._leftMostTile = position;
          return this._leftMostTile;
        }
      }
    }
    return Vector2Int.zero;
  }
}
