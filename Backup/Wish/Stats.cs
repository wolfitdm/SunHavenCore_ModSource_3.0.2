// Decompiled with JetBrains decompiler
// Type: Wish.Stats
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;

#nullable disable
namespace Wish;

[Serializable]
public class Stats
{
  public Dictionary<StatType, float> stats;

  public Stats()
  {
    this.stats = new Dictionary<StatType, float>((IEqualityComparer<StatType>) new StatComparer());
  }

  public Stats(List<Stat> stats)
  {
    this.stats = new Dictionary<StatType, float>((IEqualityComparer<StatType>) new StatComparer());
    this.Add(stats);
  }

  public void Clear() => this.stats.Clear();

  public void Set(StatType statType, float statAmount)
  {
    if (this.stats.ContainsKey(statType))
      this.stats[statType] = statAmount;
    else
      this.stats.Add(statType, statAmount);
  }

  public void Set(Stat stat) => this.Set(stat.statType, stat.value);

  public void Add(StatType statType, float statAmount)
  {
    if (this.stats.ContainsKey(statType))
      this.stats[statType] += statAmount;
    else
      this.stats.Add(statType, statAmount);
  }

  public void Add(Stat stat) => this.Add(stat.statType, stat.value);

  public void Add(List<Stat> stats) => stats.ForEach((Action<Stat>) (x => this.Add(x)));

  public void Add(Stats newStats)
  {
    foreach (KeyValuePair<StatType, float> stat in newStats.stats)
      this.Add(stat.Key, stat.Value);
  }

  public void Remove(StatType statType, float statAmount)
  {
    if (!this.stats.ContainsKey(statType))
      return;
    this.stats[statType] -= statAmount;
  }

  public void Remove(Stat stat) => this.Remove(stat.statType, stat.value);

  public void Remove(List<Stat> stats) => stats.ForEach((Action<Stat>) (x => this.Remove(x)));

  public float GetStat(StatType statType)
  {
    float stat;
    this.stats.TryGetValue(statType, out stat);
    return stat;
  }
}
