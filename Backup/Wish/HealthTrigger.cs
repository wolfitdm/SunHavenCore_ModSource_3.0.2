// Decompiled with JetBrains decompiler
// Type: Wish.HealthTrigger
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class HealthTrigger : MonoBehaviour
{
  public string progressID;
  public Cutscene cutscene;
  public List<EnemyAI> enemies;

  private void Update()
  {
    if (!this.CheckProgress())
      return;
    this.cutscene.Begin();
    this.enabled = false;
  }

  private bool CheckProgress()
  {
    foreach (EnemyAI enemy in this.enemies)
    {
      if (!enemy.Invincible && enemy.Active)
        return false;
    }
    return true;
  }
}
