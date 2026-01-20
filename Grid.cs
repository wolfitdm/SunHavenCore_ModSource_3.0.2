// Decompiled with JetBrains decompiler
// Type: Grid
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using Wish;

#nullable disable
public class Grid : MonoBehaviour, IInitializeOnSceneLoad
{
  public bool displayGridGizmos;
  public LayerMask unwalkableMask;
  public Vector2Int gridWorldSize;
  public Vector2Int gridOffset;
  public float nodeRadius;
  private Node[,] grid;
  private float nodeDiameter;
  private int gridSizeX;
  private int gridSizeY;
  public UnityAction onInitialize;
  private bool initialized;

  public void Initialize()
  {
    this.nodeDiameter = this.nodeRadius * 2f;
    this.gridSizeX = Mathf.RoundToInt((float) this.gridWorldSize.x / this.nodeDiameter);
    this.gridSizeY = Mathf.RoundToInt((float) this.gridWorldSize.y / this.nodeDiameter);
    this.CreateGrid();
    GameManager.onDecorationDeleted += new UnityAction<Vector3Int, Vector2Int, short>(this.DeleteDecoration);
    GameManager.onDecorationCreated += new UnityAction<Vector3Int, Vector2Int, short>(this.CreateDecoration);
    this.initialized = true;
    UnityAction onInitialize = this.onInitialize;
    if (onInitialize == null)
      return;
    onInitialize();
  }

  private void OnDisable()
  {
    if (!this.initialized)
      return;
    GameManager.onDecorationDeleted -= new UnityAction<Vector3Int, Vector2Int, short>(this.DeleteDecoration);
    GameManager.onDecorationCreated -= new UnityAction<Vector3Int, Vector2Int, short>(this.CreateDecoration);
  }

  private void CreateDecoration(Vector3Int pos, Vector2Int size, short scene)
  {
    this.UpdateDecoration(pos, size, scene, false);
  }

  private void DeleteDecoration(Vector3Int pos, Vector2Int size, short scene)
  {
    this.UpdateDecoration(pos, size, scene, true);
  }

  private void UpdateDecoration(Vector3Int pos, Vector2Int size, short scene, bool delete)
  {
    if ((int) scene != (int) ScenePortalManager.ActiveSceneIndex)
      return;
    this.DelayOneFrame((Action) (() =>
    {
      float num1 = (float) size.x / 6f / this.nodeRadius;
      float num2 = (float) size.y / 6f / this.nodeRadius;
      for (int index1 = -2; (double) index1 <= (double) num1 + 2.0; ++index1)
      {
        for (int index2 = -2; (double) index2 <= (double) num2 + 2.0; ++index2)
        {
          Vector2 vector2 = new Vector2((float) ((double) pos.x / 6.0 + (double) index1 * (double) this.nodeRadius), (float) ((double) pos.y / 6.0 * 1.4142135381698608 + (double) index2 * (double) this.nodeRadius * 1.4142135381698608));
          bool flag = (UnityEngine.Object) Physics2D.OverlapBox(vector2, new Vector2(this.nodeDiameter * 1.125f, (float) ((double) this.nodeDiameter * 1.125 * 1.4142135381698608)), 0.0f, (int) this.unwalkableMask) == (UnityEngine.Object) null;
          this.NodeFromWorldPoint(vector2).walkable = flag;
        }
      }
    }));
  }

  public int Order => 10000;

  public int MaxSize
  {
    get
    {
      return Mathf.RoundToInt((float) this.gridWorldSize.x / (this.nodeRadius * 2f)) * Mathf.RoundToInt((float) this.gridWorldSize.y / this.nodeDiameter);
    }
  }

  private void CreateGrid()
  {
    this.grid = new Node[this.gridSizeX, this.gridSizeY];
    Vector2 vector2_1 = (Vector2) this.transform.position - Vector2.right * ((float) this.gridWorldSize.x / 2f - this.nodeRadius) - Vector2.up * ((float) this.gridWorldSize.y / 2f - this.nodeRadius) * 1.41421354f + new Vector2((float) this.gridOffset.x, (float) this.gridOffset.y * 1.41421354f);
    for (int _gridX = 0; _gridX < this.gridSizeX; ++_gridX)
    {
      for (int _gridY = 0; _gridY < this.gridSizeY; ++_gridY)
      {
        Vector2 vector2_2 = vector2_1 + Vector2.right * ((float) _gridX * this.nodeDiameter) + Vector2.up * ((float) _gridY * this.nodeDiameter) * 1.41421354f;
        bool _walkable = (UnityEngine.Object) Physics2D.OverlapBox(vector2_2, new Vector2(this.nodeDiameter * 1.125f, (float) ((double) this.nodeDiameter * 1.125 * 1.4142135381698608)), 0.0f, (int) this.unwalkableMask) == (UnityEngine.Object) null;
        this.grid[_gridX, _gridY] = new Node(_walkable, vector2_2, _gridX, _gridY);
      }
    }
  }

  private void UpdateWalkable()
  {
  }

  public List<Node> GetNeighbours(Node node, int depth = 1)
  {
    List<Node> neighbours = new List<Node>();
    for (int index1 = -depth; index1 <= depth; ++index1)
    {
      for (int index2 = -depth; index2 <= depth; ++index2)
      {
        if (index1 != 0 || index2 != 0)
        {
          int index3 = node.gridX + index1;
          int index4 = node.gridY + index2;
          if (index3 >= 0 && index3 < this.gridSizeX && index4 >= 0 && index4 < this.gridSizeY)
            neighbours.Add(this.grid[index3, index4]);
        }
      }
    }
    return neighbours;
  }

  public Node NodeFromWorldPoint(Vector2 worldPosition)
  {
    float num1 = (worldPosition.x + ((float) this.gridWorldSize.x / 2f + this.nodeRadius) - (float) this.gridOffset.x) / (float) this.gridWorldSize.x;
    float num2 = (float) (((double) worldPosition.y + ((double) this.gridWorldSize.y / 2.0 + (double) this.nodeRadius) * 1.4142135381698608 - (double) this.gridOffset.y * 1.4142135381698608) / ((double) this.gridWorldSize.y * 1.4142135381698608));
    float num3 = Mathf.Clamp01(num1);
    float num4 = Mathf.Clamp01(num2);
    return this.grid[Mathf.RoundToInt((float) (this.gridSizeX - 1) * num3), Mathf.RoundToInt((float) (this.gridSizeY - 1) * num4)];
  }

  public Node ClosestWalkableNode(Node node)
  {
    int num = Mathf.Max(this.gridSizeX, this.gridSizeY) / 2;
    for (int radius = 1; radius < num; ++radius)
    {
      Node walkableInRadius = this.FindWalkableInRadius(node.gridX, node.gridY, radius);
      if (walkableInRadius != null)
        return walkableInRadius;
    }
    return (Node) null;
  }

  private Node FindWalkableInRadius(int centreX, int centreY, int radius)
  {
    for (int index = -radius; index <= radius; ++index)
    {
      int x = index + centreX;
      int y = index + centreY;
      if (this.InBounds(x, centreY + radius) && this.grid[x, centreY + radius].walkable)
        return this.grid[x, centreY + radius];
      if (this.InBounds(x, centreY - radius) && this.grid[x, centreY - radius].walkable)
        return this.grid[x, centreY - radius];
      if (this.InBounds(centreY + radius, y) && this.grid[centreX + radius, y].walkable)
        return this.grid[centreX + radius, y];
      if (this.InBounds(centreY - radius, y) && this.grid[centreX - radius, y].walkable)
        return this.grid[centreX - radius, y];
    }
    return (Node) null;
  }

  private bool InBounds(int x, int y)
  {
    return x >= 0 && x < this.gridSizeX && y >= 0 && y < this.gridSizeY;
  }

  private void OnDrawGizmos()
  {
    Gizmos.DrawWireCube(this.transform.position + new Vector3((float) this.gridOffset.x, (float) this.gridOffset.y * 1.41421354f), (Vector3) new Vector2((float) this.gridWorldSize.x, (float) this.gridWorldSize.y * 1.41421354f));
    if (this.grid == null || !this.displayGridGizmos)
      return;
    Node[,] grid = this.grid;
    int upperBound1 = grid.GetUpperBound(0);
    int upperBound2 = grid.GetUpperBound(1);
    for (int lowerBound1 = grid.GetLowerBound(0); lowerBound1 <= upperBound1; ++lowerBound1)
    {
      for (int lowerBound2 = grid.GetLowerBound(1); lowerBound2 <= upperBound2; ++lowerBound2)
      {
        Node node = grid[lowerBound1, lowerBound2];
        Gizmos.color = new Color(1f, 0.0f, 0.0f, 0.33f);
        if (node.walkable)
          Gizmos.color = new Color(1f, 1f, 1f, 0.33f);
        Gizmos.DrawCube((Vector3) node.worldPosition, new Vector3(1f, 1.41421354f, 0.01f) * (this.nodeDiameter - 0.01f));
      }
    }
  }
}
