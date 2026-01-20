// Decompiled with JetBrains decompiler
// Type: Wish.EnableAtTime
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class EnableAtTime : MonoBehaviour, IInitializeOnSceneLoad
{
  public int hour = 19;
  public bool enable = true;
  public List<GameObject> objectsToEnable;
  public MeshGenerator imageRender;
  public Sprite sprite;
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
    if (this.enable)
    {
      foreach (GameObject gameObject in this.objectsToEnable)
        gameObject.SetActive(dayHour >= this.hour);
      if (!((Object) this.imageRender != (Object) null) || dayHour < this.hour)
        return;
      this.imageRender.sprite = this.sprite;
      this.imageRender.GenerateMesh();
    }
    else
    {
      if ((Object) this.imageRender != (Object) null && dayHour < this.hour)
      {
        this.imageRender.sprite = this.sprite;
        this.imageRender.GenerateMesh();
      }
      foreach (GameObject gameObject in this.objectsToEnable)
        gameObject.SetActive(dayHour < this.hour);
    }
  }

  public void Initialize()
  {
    if (this.initialized || !(bool) (Object) SingletonBehaviour<DayCycle>.Instance)
      return;
    this.CheckToEnable(SingletonBehaviour<DayCycle>.Instance.Time.Hour, SingletonBehaviour<DayCycle>.Instance.Time.Minute);
    this.initialized = true;
  }

  public int Order => 50;
}
