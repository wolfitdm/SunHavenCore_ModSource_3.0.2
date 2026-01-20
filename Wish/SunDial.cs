// Decompiled with JetBrains decompiler
// Type: Wish.SunDial
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class SunDial : MonoBehaviour
{
  public List<SunDialTime> sunDialTimes;

  private void Update()
  {
    foreach (SunDialTime sunDialTime in this.sunDialTimes)
      sunDialTime.visual.SetActive(SingletonBehaviour<DayCycle>.Instance.Time.Hour == sunDialTime.hour);
  }
}
