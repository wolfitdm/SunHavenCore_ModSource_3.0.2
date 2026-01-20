// Decompiled with JetBrains decompiler
// Type: IsolateCanvasGroup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using Wish;

#nullable disable
public class IsolateCanvasGroup : MonoBehaviour
{
  [SerializeField]
  private List<CanvasGroup> myCanvasGroups;
  private static Dictionary<CanvasGroup, bool> canvasesStatus = new Dictionary<CanvasGroup, bool>();
  [SerializeField]
  private bool mustDisableOnce = true;
  private bool disabledOnce;

  public void OnEnable()
  {
    if (this.mustDisableOnce && !this.disabledOnce)
      return;
    this.DelayOneFrame((Action) (() =>
    {
      IsolateCanvasGroup.canvasesStatus.RemoveAll<CanvasGroup, bool>((Func<CanvasGroup, bool>) (x => (UnityEngine.Object) x == (UnityEngine.Object) null));
      foreach (CanvasGroup key in UnityEngine.Object.FindObjectsOfType<CanvasGroup>())
      {
        if (!this.myCanvasGroups.Contains(key))
        {
          if (!IsolateCanvasGroup.canvasesStatus.ContainsKey(key))
            IsolateCanvasGroup.canvasesStatus[key] = key.interactable;
          key.interactable = false;
        }
      }
    }));
  }

  public void OnDisable()
  {
    foreach (KeyValuePair<CanvasGroup, bool> canvasesStatu in IsolateCanvasGroup.canvasesStatus)
    {
      if ((bool) (UnityEngine.Object) canvasesStatu.Key)
        canvasesStatu.Key.interactable = canvasesStatu.Value;
    }
    this.disabledOnce = true;
  }
}
