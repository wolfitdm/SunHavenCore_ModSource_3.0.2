// Decompiled with JetBrains decompiler
// Type: Wish.SetScreenResolution
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class SetScreenResolution : MonoBehaviour
{
  private void OnPreRender() => Camera.main.rect = new Rect(0.0f, 0.0f, 0.25f, 0.25f);

  private void OnRenderImage(RenderTexture src, RenderTexture dest)
  {
    RenderTexture temporary = RenderTexture.GetTemporary(src.width * 4, src.height * 4, src.depth);
    temporary.filterMode = FilterMode.Point;
    src.filterMode = FilterMode.Point;
    Graphics.Blit((Texture) src, temporary);
    Graphics.Blit((Texture) temporary, dest);
  }

  private void OnPostRender() => Camera.main.rect = new Rect(0.0f, 0.0f, 1f, 1f);
}
