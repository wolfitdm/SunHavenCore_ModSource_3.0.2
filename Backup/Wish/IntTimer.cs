// Decompiled with JetBrains decompiler
// Type: Wish.IntTimer
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class IntTimer : MonoBehaviour
{
  private int baseValue;

  public int Value { get; protected set; }

  public float TimeSet { get; protected set; }

  public IntTimer Constructor(int value)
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
    int newValue,
    UnityAction beforeAction = null,
    UnityAction afterAction = null)
  {
    if (beforeAction != null)
      beforeAction();
    this.TimeSet = Time.time;
    this.StopAllCoroutines();
    this.StartCoroutine(this.UpdateValueCoroutine(time, newValue));
  }

  private IEnumerator UpdateValueCoroutine(float time, int newValue)
  {
    this.Value = newValue;
    yield return (object) new WaitForSeconds(time);
    this.Value = this.baseValue;
  }
}
