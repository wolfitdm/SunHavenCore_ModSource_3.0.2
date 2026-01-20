// Decompiled with JetBrains decompiler
// Type: BossSpawner
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using Wish;

#nullable disable
public class BossSpawner : MonoBehaviour, IInitializeOnSceneLoad
{
  public string enemy;

  private void OnDrawGizmos() => Gizmos.DrawIcon(this.transform.position, this.enemy + ".png");

  public void SpawnGroup() => BossManager.Instance.SpawnBoss(this.enemy, this.transform.position);

  public void Initialize() => this.SpawnGroup();

  public int Order => 1000;
}
