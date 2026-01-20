// Decompiled with JetBrains decompiler
// Type: Wish.Vector2Short
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

public struct Vector2Short(short x, short y) : IEquatable<Vector2Short>
{
  private short m_X = x;
  private short m_Y = y;
  private static readonly Vector2Int s_Zero = new Vector2Int(0, 0);
  private static readonly Vector2Int s_One = new Vector2Int(1, 1);
  private static readonly Vector2Int s_Up = new Vector2Int(0, 1);
  private static readonly Vector2Int s_Down = new Vector2Int(0, -1);
  private static readonly Vector2Int s_Left = new Vector2Int(-1, 0);
  private static readonly Vector2Int s_Right = new Vector2Int(1, 0);

  public short x
  {
    get => this.m_X;
    set => this.m_X = value;
  }

  public short y
  {
    get => this.m_Y;
    set => this.m_Y = value;
  }

  public void Set(short x, short y)
  {
    this.m_X = x;
    this.m_Y = y;
  }

  public short this[int index]
  {
    get
    {
      if (index == 0)
        return this.x;
      if (index == 1)
        return this.y;
      throw new IndexOutOfRangeException($"Invalid Vector2Int index addressed: {index}!");
    }
    set
    {
      if (index != 0)
      {
        if (index != 1)
          throw new IndexOutOfRangeException($"Invalid Vector2Int index addressed: {index}!");
        this.y = value;
      }
      else
        this.x = value;
    }
  }

  public float magnitude
  {
    get => Mathf.Sqrt((float) ((int) this.x * (int) this.x + (int) this.y * (int) this.y));
  }

  public int sqrMagnitude => (int) this.x * (int) this.x + (int) this.y * (int) this.y;

  public static float Distance(Vector2Int a, Vector2Int b)
  {
    float num1 = (float) (a.x - b.x);
    float num2 = (float) (a.y - b.y);
    return (float) Math.Sqrt((double) num1 * (double) num1 + (double) num2 * (double) num2);
  }

  public static Vector2Int Min(Vector2Int lhs, Vector2Int rhs)
  {
    return new Vector2Int(Mathf.Min(lhs.x, rhs.x), Mathf.Min(lhs.y, rhs.y));
  }

  public static Vector2Int Max(Vector2Int lhs, Vector2Int rhs)
  {
    return new Vector2Int(Mathf.Max(lhs.x, rhs.x), Mathf.Max(lhs.y, rhs.y));
  }

  public static Vector2Int Scale(Vector2Int a, Vector2Int b)
  {
    return new Vector2Int(a.x * b.x, a.y * b.y);
  }

  public void Scale(Vector2Short scale)
  {
    this.x *= scale.x;
    this.y *= scale.y;
  }

  public void Clamp(Vector2Short min, Vector2Short max)
  {
    this.x = Math.Max(min.x, this.x);
    this.x = Math.Min(max.x, this.x);
    this.y = Math.Max(min.y, this.y);
    this.y = Math.Min(max.y, this.y);
  }

  public static Vector2Int FloorToInt(Vector2 v)
  {
    return new Vector2Int(Mathf.FloorToInt(v.x), Mathf.FloorToInt(v.y));
  }

  public static Vector2Int CeilToInt(Vector2 v)
  {
    return new Vector2Int(Mathf.CeilToInt(v.x), Mathf.CeilToInt(v.y));
  }

  public static Vector2Int RoundToInt(Vector2 v)
  {
    return new Vector2Int(Mathf.RoundToInt(v.x), Mathf.RoundToInt(v.y));
  }

  public static Vector2Int operator -(Vector2Short v) => new Vector2Int((int) -v.x, (int) -v.y);

  public static Vector2Int operator +(Vector2Short a, Vector2Int b)
  {
    return new Vector2Int((int) a.x + b.x, (int) a.y + b.y);
  }

  public static Vector2Int operator -(Vector2Short a, Vector2Int b)
  {
    return new Vector2Int((int) a.x - b.x, (int) a.y - b.y);
  }

  public static Vector2Int operator *(Vector2Int a, Vector2Short b)
  {
    return new Vector2Int(a.x * (int) b.x, a.y * (int) b.y);
  }

  public static Vector2Int operator *(int a, Vector2Short b)
  {
    return new Vector2Int(a * (int) b.x, a * (int) b.y);
  }

  public static Vector2Int operator *(Vector2Short a, int b)
  {
    return new Vector2Int((int) a.x * b, (int) a.y * b);
  }

  public static Vector2Int operator /(Vector2Short a, int b)
  {
    return new Vector2Int((int) a.x / b, (int) a.y / b);
  }

  public static bool operator ==(Vector2Short lhs, Vector2Short rhs)
  {
    return (int) lhs.x == (int) rhs.x && (int) lhs.y == (int) rhs.y;
  }

  public static bool operator !=(Vector2Short lhs, Vector2Short rhs) => !(lhs == rhs);

  public override bool Equals(object other) => other is Vector2Short other1 && this.Equals(other1);

  public bool Equals(Vector2Short other) => this.x.Equals(other.x) && this.y.Equals(other.y);

  public override int GetHashCode()
  {
    int num1 = (int) this.x;
    int hashCode = num1.GetHashCode();
    num1 = (int) this.y;
    int num2 = num1.GetHashCode() << 2;
    return hashCode ^ num2;
  }

  public static Vector2Int zero => Vector2Short.s_Zero;

  public static Vector2Int one => Vector2Short.s_One;

  public static Vector2Int up => Vector2Short.s_Up;

  public static Vector2Int down => Vector2Short.s_Down;

  public static Vector2Int left => Vector2Short.s_Left;

  public static Vector2Int right => Vector2Short.s_Right;
}
