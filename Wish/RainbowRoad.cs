// Decompiled with JetBrains decompiler
// Type: Wish.RainbowRoad
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class RainbowRoad : MonoBehaviour
{
  public GameObject DarkTile;
  public GameObject LightTile;

  private void Start() => this.Invoke("LightOff", 0.2f);

  private void OnTriggerEnter2D(Collider2D other) => this.LightOn();

  private void OnTriggerExit2D(Collider2D other) => this.Invoke("LightOff", 0.25f);

  private void LightOn()
  {
    this.LightTile.SetActive(true);
    this.DarkTile.SetActive(false);
  }

  private void LightOff()
  {
    this.LightTile.SetActive(false);
    this.DarkTile.SetActive(true);
  }
}
