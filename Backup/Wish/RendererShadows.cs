// Decompiled with JetBrains decompiler
// Type: Wish.RendererShadows
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
namespace Wish;

[ExecuteInEditMode]
public class RendererShadows : MonoBehaviour
{
  [SerializeField]
  public ShadowCastingMode shadowCastingMode = ShadowCastingMode.On;
  [SerializeField]
  public bool receiveShadows = true;

  private void OnEnable() => this.SetShadowMode();

  public void SetShadowMode()
  {
    this.GetComponent<Renderer>().shadowCastingMode = this.shadowCastingMode;
    this.GetComponent<Renderer>().receiveShadows = this.receiveShadows;
  }
}
