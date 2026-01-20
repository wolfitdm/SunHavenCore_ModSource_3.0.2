// Decompiled with JetBrains decompiler
// Type: Wish.EnableAtTimeOptimized
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EnableAtTimeOptimized : MonoBehaviour, IInitializeOnSceneLoad
{
  public int hour = 19;
  public List<GameObject> objectsToEnable = new List<GameObject>();
  public GameObject BuildingLit;
  public GameObject BuildingUnlit;
  private bool initialized;

  private void OnEnable()
  {
    this.Initialize();
    DayCycle.OnHourChange += new UnityAction<int, int>(this.CheckToEnable);
  }

  private void OnDisable()
  {
    DayCycle.OnHourChange -= new UnityAction<int, int>(this.CheckToEnable);
  }

  private void CheckToEnable(int dayHour, int minute)
  {
    bool flag1 = dayHour >= this.hour;
    foreach (GameObject gameObject in this.objectsToEnable)
    {
      if (gameObject.activeSelf != flag1)
        gameObject.SetActive(flag1);
    }
    bool flag2 = flag1;
    bool flag3 = !flag2;
    if (this.BuildingLit.activeSelf != flag2)
      this.BuildingLit.SetActive(flag2);
    if (this.BuildingUnlit.activeSelf == flag3)
      return;
    this.BuildingUnlit.SetActive(flag3);
  }

  public void Initialize()
  {
    if (this.initialized || !(bool) (Object) SingletonBehaviour<DayCycle>.Instance)
      return;
    this.CheckToEnable(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute);
    this.initialized = true;
  }

  public int Order => 50;

  private void Reset()
  {
    EnableAtTime[] components = this.GetComponents<EnableAtTime>();
    if (components == null)
      return;
    this.objectsToEnable.Clear();
    foreach (EnableAtTime enableAtTime in components)
    {
      if (enableAtTime.enable)
      {
        foreach (GameObject gameObject in enableAtTime.objectsToEnable)
        {
          if ((Object) gameObject != (Object) null)
            this.objectsToEnable.Add(gameObject);
        }
      }
      enableAtTime.enabled = false;
    }
  }
}
