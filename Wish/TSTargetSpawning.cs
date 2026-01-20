// Decompiled with JetBrains decompiler
// Type: Wish.TSTargetSpawning
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class TSTargetSpawning : MonoBehaviour
{
  private List<GameObject> targetGroup;
  [SerializeField]
  private List<GameObject> Targets;

  public void Start()
  {
  }

  public void SpawnTargets() => this.StartCoroutine("Spawn");

  public void StopTargets() => this.StopCoroutine("Spawn");

  private IEnumerator Spawn()
  {
    TSTargetSpawning tsTargetSpawning = this;
    tsTargetSpawning.targetGroup = new List<GameObject>();
    tsTargetSpawning.Targets.Shuffle<GameObject>();
    for (int j = 0; j < tsTargetSpawning.Targets.Count; ++j)
    {
      GameObject gameObject = Object.Instantiate<GameObject>(tsTargetSpawning.Targets[j], tsTargetSpawning.transform.position, Quaternion.identity);
      tsTargetSpawning.targetGroup.Add(gameObject);
      yield return (object) new WaitForSeconds(Random.Range(0.75f, 1f));
    }
  }

  public void DestroyTargets()
  {
    this.StopCoroutine(this.Spawn());
    foreach (Object @object in this.targetGroup)
      DestroyUtilities.DestroyDebug(@object);
  }
}
