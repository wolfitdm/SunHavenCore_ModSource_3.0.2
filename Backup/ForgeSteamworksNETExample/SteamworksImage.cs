// Decompiled with JetBrains decompiler
// Type: ForgeSteamworksNETExample.SteamworksImage
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using UnityEngine;

#nullable disable
namespace ForgeSteamworksNETExample;

public struct SteamworksImage
{
  public uint Width;
  public uint Height;
  public byte[] imageData;

  public Color GetPixel(int x, int y)
  {
    if (x < 0 || (long) x >= (long) this.Width)
      throw new ArgumentOutOfRangeException(nameof (x), (object) x, "Out of range");
    if (y < 0 || (long) y >= (long) this.Height)
      throw new ArgumentOutOfRangeException(nameof (y), (object) y, "Out of range");
    Color pixel = new Color();
    long index = ((long) y * (long) this.Width + (long) x) * 4L;
    pixel.r = (float) this.imageData[index] / (float) byte.MaxValue;
    pixel.g = (float) this.imageData[index + 1L] / (float) byte.MaxValue;
    pixel.b = (float) this.imageData[index + 2L] / (float) byte.MaxValue;
    pixel.a = (float) this.imageData[index + 3L] / (float) byte.MaxValue;
    return pixel;
  }
}
