// Decompiled with JetBrains decompiler
// Type: SunHaven.Performance.PerformanceManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace SunHaven.Performance;

public class PerformanceManager : MonoBehaviour
{
  public static PerformanceManager Instance;
  public bool showPerformanceOnscreen;
  [SerializeField]
  private GameObject fpsMonitorGameObject;

  private void Awake()
  {
    if (!(bool) (Object) PerformanceManager.Instance)
      PerformanceManager.Instance = this;
    if (this.showPerformanceOnscreen)
    {
      this.fpsMonitorGameObject.SetActive(true);
      FPSMonitor.instance.EnableFPSDisplay();
    }
    else
    {
      if ((Object) FPSMonitor.instance != (Object) null)
        FPSMonitor.instance.DisableFPSDisplay();
      this.fpsMonitorGameObject.SetActive(false);
    }
  }
}
