// Decompiled with JetBrains decompiler
// Type: Wish.StoplightController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class StoplightController : MonoBehaviour
{
  public Stoplight stoplight1;
  public Stoplight stoplight2;

  private void Start()
  {
    this.stoplight1.TurnRed();
    Debug.Log((object) ("Stoplight 1 state: " + this.stoplight1.GetState().ToString()));
    this.stoplight2.TurnGreen();
    Debug.Log((object) ("Stoplight 2 state: " + this.stoplight2.GetState().ToString()));
  }

  public void TurnAllToRed()
  {
    this.stoplight1.TurnRed();
    this.stoplight2.TurnRed();
  }

  public void TurnAllToGreen()
  {
    this.stoplight1.TurnGreen();
    this.stoplight2.TurnGreen();
  }
}
