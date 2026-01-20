// Decompiled with JetBrains decompiler
// Type: Wish.BoolTimer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BoolTimer : MonoBehaviour
{
  private bool baseValue;

  public bool Value { get; protected set; }

  public float TimeSet { get; protected set; }

  public BoolTimer Constructor(bool value)
  {
    this.Value = value;
    this.baseValue = value;
    this.hideFlags = HideFlags.HideInInspector;
    return this;
  }

  public void ResetValue()
  {
    this.StopAllCoroutines();
    this.Value = this.baseValue;
  }

  public void UpdateValue(
    float time,
    bool newValue,
    UnityAction beforeAction = null,
    UnityAction afterAction = null)
  {
    this.TimeSet = Time.time;
    this.StopAllCoroutines();
    this.StartCoroutine(this.UpdateValueCoroutine(time, newValue, beforeAction, afterAction));
  }

  private IEnumerator UpdateValueCoroutine(
    float time,
    bool newValue,
    UnityAction beforeAction,
    UnityAction afterAction)
  {
    this.Value = newValue;
    UnityAction unityAction1 = beforeAction;
    if (unityAction1 != null)
      unityAction1();
    yield return (object) new WaitForSeconds(time);
    this.Value = this.baseValue;
    UnityAction unityAction2 = afterAction;
    if (unityAction2 != null)
      unityAction2();
  }
}
