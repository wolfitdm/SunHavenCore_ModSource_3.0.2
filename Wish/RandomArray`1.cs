// Decompiled with JetBrains decompiler
// Type: Wish.RandomArray`1
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace Wish;

[Serializable]
public class RandomArray<T>
{
  public int Length;
  [SerializeField]
  private T[] items;
  [SerializeField]
  private float[] chances;
  [SerializeField]
  private Vector2Int[] amounts;
  private float totalProbability;

  public RandomArray(T[] items, float[] chances, Vector2Int[] amounts = null)
  {
    this.Length = items.Length;
    this.items = new T[this.Length];
    this.chances = new float[this.Length];
    this.amounts = new Vector2Int[this.Length];
    this.totalProbability = 0.0f;
    for (int index = 0; index < this.Length; ++index)
    {
      this.items[index] = items[index];
      this.chances[index] = chances[index];
      this.totalProbability += chances[index];
      this.amounts[index] = amounts != null ? amounts[index] : Vector2Int.one;
    }
  }

  public T RandomItem()
  {
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.Length; ++index)
    {
      num2 += this.chances[index];
      if ((double) num1 <= (double) num2)
        return this.items[index];
    }
    return this.items[this.Length - 1];
  }

  public T RandomItem(out int amount)
  {
    float num1 = UnityEngine.Random.Range(0.0f, this.totalProbability);
    float num2 = 0.0f;
    for (int index = 0; index < this.Length; ++index)
    {
      num2 += this.chances[index];
      if ((double) num1 <= (double) num2)
      {
        amount = UnityEngine.Random.Range(this.amounts[index].x, this.amounts[index].y + 1);
        return this.items[index];
      }
    }
    amount = UnityEngine.Random.Range(this.amounts[this.Length - 1].x, this.amounts[this.Length - 1].y + 1);
    return this.items[this.Length - 1];
  }
}
