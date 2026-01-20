// Decompiled with JetBrains decompiler
// Type: AssignCorrectPlayerImage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
public class AssignCorrectPlayerImage : MonoBehaviour
{
  public RenderTexture playerNonCC;
  public RenderTexture playerCC;

  private void Start() => Debug.Log((object) "Assigning non cc");

  public void AssignCC()
  {
    this.GetComponent<Camera>().targetTexture = this.playerCC;
    this.GetComponent<Camera>().orthographicSize = 1.25f;
  }

  public void UnassignCC()
  {
    this.GetComponent<Camera>().targetTexture = this.playerNonCC;
    this.GetComponent<Camera>().orthographicSize = 1.25f;
  }
}
