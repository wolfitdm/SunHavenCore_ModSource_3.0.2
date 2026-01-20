// Decompiled with JetBrains decompiler
// Type: Wish.EnemySpawner
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class EnemySpawner : MonoBehaviour
{
  public string enemy;
  public float spawnChance = 100f;
  public bool hasSeasonalSprites;

  public ushort ID { get; set; }

  public EnemyAI CurrentEnemy { get; set; }

  private void OnDrawGizmos() => Gizmos.DrawIcon(this.transform.position, this.enemy + ".png");
}
