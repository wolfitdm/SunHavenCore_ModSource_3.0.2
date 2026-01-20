// Decompiled with JetBrains decompiler
// Type: NoiseGen
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

#nullable disable
public class NoiseGen
{
  public double XScale = 0.02;
  public double YScale = 0.02;
  public double ZScale = 1.0;
  public byte Octaves = 1;

  public double Scale
  {
    set
    {
      this.XScale = value;
      this.YScale = value;
    }
  }

  public NoiseGen()
  {
  }

  public NoiseGen(double pScale, byte pOctaves)
  {
    this.XScale = pScale;
    this.YScale = pScale;
    this.Octaves = pOctaves;
  }

  public NoiseGen(double pXScale, double pYScale, byte pOctaves)
  {
    this.XScale = pXScale;
    this.YScale = pYScale;
    this.Octaves = pOctaves;
  }

  public float GetNoise(double x, double y, double z)
  {
    return this.Octaves > (byte) 1 ? Noise.GetOctaveNoise(x * this.XScale, y * this.YScale, z * this.ZScale, (int) this.Octaves) : Noise.GetNoise(x * this.XScale, y * this.YScale, z * this.ZScale);
  }
}
