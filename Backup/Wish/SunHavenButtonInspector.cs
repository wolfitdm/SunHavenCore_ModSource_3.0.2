// Decompiled with JetBrains decompiler
// Type: Wish.SunHavenButtonInspector
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class SunHavenButtonInspector : MonoBehaviour
{
  public List<Selectable> selectOverridesOnUp = new List<Selectable>();
  public List<Selectable> selectOverridesOnDown = new List<Selectable>();
  public List<Selectable> selectOverridesOnLeft = new List<Selectable>();
  public List<Selectable> selectOverridesOnRight = new List<Selectable>();

  private void Awake()
  {
    SunHavenButton component = this.GetComponent<SunHavenButton>();
    if (!(bool) (Object) component)
      return;
    component.selectOverridesOnUp = this.selectOverridesOnUp;
    component.selectOverridesOnDown = this.selectOverridesOnDown;
    component.selectOverridesOnLeft = this.selectOverridesOnLeft;
    component.selectOverridesOnRight = this.selectOverridesOnRight;
  }
}
