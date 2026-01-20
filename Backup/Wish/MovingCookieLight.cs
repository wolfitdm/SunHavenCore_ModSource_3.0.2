// Decompiled with JetBrains decompiler
// Type: Wish.MovingCookieLight
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class MovingCookieLight : MonoBehaviour
{
  public float xScroll = 1f;
  public float yScroll = 1f;
  private Vector3 originalPosition;

  private void Start() => this.originalPosition = this.transform.position;

  private void Update()
  {
    this.transform.position = this.originalPosition + new Vector3(Time.time * this.xScroll, Time.time * this.yScroll);
  }
}
