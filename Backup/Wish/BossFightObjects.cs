// Decompiled with JetBrains decompiler
// Type: Wish.BossFightObjects
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossFightObjects : MonoBehaviour, IBossFightEvents
{
  [SerializeField]
  protected List<GameObject> objectsToDisableDuringFight;
  [SerializeField]
  protected List<GameObject> objectsToEnableDuringFight;

  public void StartFight(Boss boss)
  {
    foreach (GameObject gameObject in this.objectsToDisableDuringFight)
      gameObject?.SetActive(false);
    foreach (GameObject gameObject in this.objectsToEnableDuringFight)
      gameObject?.SetActive(true);
  }

  public void EndFight(Boss boss)
  {
    foreach (GameObject gameObject in this.objectsToDisableDuringFight)
      gameObject?.SetActive(true);
    foreach (GameObject gameObject in this.objectsToEnableDuringFight)
      gameObject?.SetActive(false);
  }
}
