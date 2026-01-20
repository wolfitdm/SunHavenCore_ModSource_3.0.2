// Decompiled with JetBrains decompiler
// Type: Wish.SunHavenButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

[RequireComponent(typeof (SunHavenButtonInspector))]
public class SunHavenButton : UnityEngine.UI.Button
{
  public List<Selectable> selectOverridesOnUp = new List<Selectable>();
  public List<Selectable> selectOverridesOnDown = new List<Selectable>();
  public List<Selectable> selectOverridesOnLeft = new List<Selectable>();
  public List<Selectable> selectOverridesOnRight = new List<Selectable>();

  public override Selectable FindSelectableOnUp()
  {
    return this.FindNextActiveSelectable(this.selectOverridesOnUp, (Func<Selectable, Selectable>) (s => s.FindSelectableOnUp()), (Func<Selectable, Selectable>) (s => base.FindSelectableOnUp()));
  }

  public override Selectable FindSelectableOnDown()
  {
    return this.FindNextActiveSelectable(this.selectOverridesOnDown, (Func<Selectable, Selectable>) (s => s.FindSelectableOnDown()), (Func<Selectable, Selectable>) (s => base.FindSelectableOnDown()));
  }

  public override Selectable FindSelectableOnLeft()
  {
    return this.FindNextActiveSelectable(this.selectOverridesOnLeft, (Func<Selectable, Selectable>) (s => s.FindSelectableOnLeft()), (Func<Selectable, Selectable>) (s => base.FindSelectableOnLeft()));
  }

  public override Selectable FindSelectableOnRight()
  {
    return this.FindNextActiveSelectable(this.selectOverridesOnRight, (Func<Selectable, Selectable>) (s => s.FindSelectableOnRight()), (Func<Selectable, Selectable>) (s => base.FindSelectableOnRight()));
  }

  private Selectable FindNextActiveSelectable(
    List<Selectable> selectables,
    Func<Selectable, Selectable> findNextFunc,
    Func<Selectable, Selectable> defaultFindSelectable)
  {
    if (selectables == null)
      return defaultFindSelectable((Selectable) this);
    foreach (Selectable selectable in selectables)
    {
      if ((UnityEngine.Object) selectable != (UnityEngine.Object) null)
      {
        if (!selectable.gameObject.activeSelf)
        {
          Selectable activeSelectable = findNextFunc(selectable);
          if ((UnityEngine.Object) activeSelectable != (UnityEngine.Object) null && activeSelectable.gameObject.activeInHierarchy)
          {
            Debug.Log((object) ("Found next selectable: " + activeSelectable.name));
            return activeSelectable;
          }
        }
        else if (selectable.gameObject.activeInHierarchy)
        {
          Debug.Log((object) ("Found selectable: " + selectable.name));
          return selectable;
        }
      }
    }
    Debug.Log((object) "Defaulting to defaultFindSelectable");
    return defaultFindSelectable((Selectable) this);
  }
}
