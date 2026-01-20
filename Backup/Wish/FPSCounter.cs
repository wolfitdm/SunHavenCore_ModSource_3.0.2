// Decompiled with JetBrains decompiler
// Type: Wish.FPSCounter
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Wish;

public class FPSCounter : MonoBehaviour
{
  public TextMeshProUGUI gameFPS;
  private float fpsCounter;
  private float currentFpsTime;
  private float fpsShowPeriod = 1f;

  private void Awake() => this.gameFPS.text = "FPS: 0";

  private void Update()
  {
    this.currentFpsTime += Time.deltaTime;
    ++this.fpsCounter;
    if ((double) this.currentFpsTime <= (double) this.fpsShowPeriod)
      return;
    this.gameFPS.text = "FPS: " + this.fpsCounter.ToString();
    this.currentFpsTime = 0.0f;
    this.fpsCounter = 0.0f;
  }
}
