// Decompiled with JetBrains decompiler
// Type: Node
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
public class Node : IHeapItem<Node>, IComparable<Node>
{
  public bool walkable;
  public Vector2 worldPosition;
  public int gridX;
  public int gridY;
  public int gCost;
  public int hCost;
  public Node parent;
  private int heapIndex;

  public Node(bool _walkable, Vector2 _worldPos, int _gridX, int _gridY)
  {
    this.walkable = _walkable;
    this.worldPosition = _worldPos;
    this.gridX = _gridX;
    this.gridY = _gridY;
  }

  public int fCost => this.gCost + this.hCost;

  public int HeapIndex
  {
    get => this.heapIndex;
    set => this.heapIndex = value;
  }

  public int CompareTo(Node nodeToCompare)
  {
    int num = this.fCost.CompareTo(nodeToCompare.fCost);
    if (num == 0)
      num = this.hCost.CompareTo(nodeToCompare.hCost);
    return -num;
  }
}
