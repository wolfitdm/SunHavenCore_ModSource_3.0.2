// Decompiled with JetBrains decompiler
// Type: Pathfinding
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
public class Pathfinding : MonoBehaviour
{
  public Grid grid;
  private static Pathfinding instance;
  private Heap<Node> openSet;
  private HashSet<Node> closedSet = new HashSet<Node>();

  private void Awake()
  {
    this.grid = this.GetComponent<Grid>();
    this.grid.onInitialize += (UnityAction) (() =>
    {
      Pathfinding.instance = this;
      this.openSet = new Heap<Node>(this.grid.MaxSize);
      this.closedSet = new HashSet<Node>();
    });
  }

  public static bool IsAvailable() => (UnityEngine.Object) Pathfinding.instance != (UnityEngine.Object) null;

  public static Vector2[] RequestPath(Vector2 from, Vector2 to)
  {
    return Pathfinding.instance.FindPath(from, to);
  }

  private Vector2[] FindPath(Vector2 from, Vector2 to)
  {
    Stopwatch stopwatch = new Stopwatch();
    stopwatch.Start();
    Vector2[] path = new Vector2[0];
    bool flag = false;
    Node node1 = this.grid.NodeFromWorldPoint(from);
    Node node2 = this.grid.NodeFromWorldPoint(to);
    node1.parent = node1;
    if (!node1.walkable)
      node1 = this.grid.ClosestWalkableNode(node1);
    if (!node2.walkable)
      node2 = this.grid.ClosestWalkableNode(node2);
    if (node1.walkable && node2.walkable)
    {
      this.openSet.Clear();
      this.closedSet.Clear();
      this.openSet.Add(node1);
      while (this.openSet.Count > 0)
      {
        Node node3 = this.openSet.RemoveFirst();
        this.closedSet.Add(node3);
        if (node3 == node2)
        {
          stopwatch.Stop();
          flag = true;
          break;
        }
        foreach (Node neighbour in this.grid.GetNeighbours(node3))
        {
          if (neighbour.walkable && !this.closedSet.Contains(neighbour))
          {
            int num = node3.gCost + this.GetDistance(node3, neighbour) + this.TurningCost(node3, neighbour);
            if (num < neighbour.gCost || !this.openSet.Contains(neighbour))
            {
              neighbour.gCost = num;
              neighbour.hCost = this.GetDistance(neighbour, node2);
              neighbour.parent = node3;
              if (!this.openSet.Contains(neighbour))
                this.openSet.Add(neighbour);
              else
                this.openSet.UpdateItem(neighbour);
            }
          }
        }
      }
    }
    if (flag)
      path = this.RetracePath(node1, node2);
    return path;
  }

  private int TurningCost(Node from, Node to) => 0;

  private Vector2[] RetracePath(Node startNode, Node endNode)
  {
    List<Node> path = new List<Node>();
    for (Node node = endNode; node != startNode; node = node.parent)
      path.Add(node);
    Vector2[] vector2Array = this.SimplifyPath(path);
    Array.Reverse<Vector2>(vector2Array);
    return vector2Array;
  }

  private Vector2[] SimplifyPath(List<Node> path)
  {
    List<Vector2> vector2List = new List<Vector2>();
    Vector2 vector2 = new Vector2(9.9f, 2.1254f);
    for (int index = 1; index < path.Count; ++index)
      vector2List.Add(path[index].worldPosition);
    return vector2List.ToArray();
  }

  private int GetDistance(Node nodeA, Node nodeB)
  {
    int num1 = Mathf.Abs(nodeA.gridX - nodeB.gridX);
    int num2 = Mathf.Abs(nodeA.gridY - nodeB.gridY);
    return num1 > num2 ? 14 * num2 + 10 * (num1 - num2) : 14 * num1 + 10 * (num2 - num1);
  }
}
