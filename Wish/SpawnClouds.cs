// Decompiled with JetBrains decompiler
// Type: Wish.SpawnClouds
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class SpawnClouds : MonoBehaviour
{
  private List<GameObject> targetGroup;
  [SerializeField]
  private List<GameObject> Clouds;
  [SerializeField]
  private int amount = 100;
  [SerializeField]
  private int duration = 167;
  [SerializeField]
  private int minSpawnPoint = -5;
  [SerializeField]
  private int maxSpanwPoint = 18;

  public void Start() => this.StartSpawn();

  public void StartSpawn() => this.StartCoroutine("Spawn");

  private IEnumerator Spawn()
  {
    SpawnClouds spawnClouds = this;
    while (true)
    {
      spawnClouds.targetGroup = new List<GameObject>();
      int num = Random.Range(spawnClouds.minSpawnPoint, spawnClouds.maxSpanwPoint);
      Vector3 position = new Vector3(spawnClouds.transform.position.x, spawnClouds.transform.position.y + (float) num, spawnClouds.transform.position.z);
      int index = Random.Range(0, spawnClouds.Clouds.Count);
      GameObject gameObject = Object.Instantiate<GameObject>(spawnClouds.Clouds[index], position, Quaternion.identity);
      CloudsMoving component = gameObject.GetComponent(typeof (CloudsMoving)) as CloudsMoving;
      component.amount = (float) spawnClouds.amount;
      component.duration = (float) spawnClouds.duration;
      spawnClouds.targetGroup.Add(gameObject);
      yield return (object) new WaitForSeconds((float) Random.Range(10, 30));
    }
  }

  public void DestroyTargets()
  {
    this.StopCoroutine(this.Spawn());
    foreach (Object @object in this.targetGroup)
      DestroyUtilities.DestroyDebug(@object);
  }
}
