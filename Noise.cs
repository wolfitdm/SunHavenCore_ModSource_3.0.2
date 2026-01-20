// Decompiled with JetBrains decompiler
// Type: Noise
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;

#nullable disable
public static class Noise
{
  private static Noise.Grad[] grad3 = new Noise.Grad[12]
  {
    new Noise.Grad(1.0, 1.0, 0.0),
    new Noise.Grad(-1.0, 1.0, 0.0),
    new Noise.Grad(1.0, -1.0, 0.0),
    new Noise.Grad(-1.0, -1.0, 0.0),
    new Noise.Grad(1.0, 0.0, 1.0),
    new Noise.Grad(-1.0, 0.0, 1.0),
    new Noise.Grad(1.0, 0.0, -1.0),
    new Noise.Grad(-1.0, 0.0, -1.0),
    new Noise.Grad(0.0, 1.0, 1.0),
    new Noise.Grad(0.0, -1.0, 1.0),
    new Noise.Grad(0.0, 1.0, -1.0),
    new Noise.Grad(0.0, -1.0, -1.0)
  };
  private static short[] p = new short[256 /*0x0100*/]
  {
    (short) 151,
    (short) 160 /*0xA0*/,
    (short) 137,
    (short) 91,
    (short) 90,
    (short) 15,
    (short) 131,
    (short) 13,
    (short) 201,
    (short) 95,
    (short) 96 /*0x60*/,
    (short) 53,
    (short) 194,
    (short) 233,
    (short) 7,
    (short) 225,
    (short) 140,
    (short) 36,
    (short) 103,
    (short) 30,
    (short) 69,
    (short) 142,
    (short) 8,
    (short) 99,
    (short) 37,
    (short) 240 /*0xF0*/,
    (short) 21,
    (short) 10,
    (short) 23,
    (short) 190,
    (short) 6,
    (short) 148,
    (short) 247,
    (short) 120,
    (short) 234,
    (short) 75,
    (short) 0,
    (short) 26,
    (short) 197,
    (short) 62,
    (short) 94,
    (short) 252,
    (short) 219,
    (short) 203,
    (short) 117,
    (short) 35,
    (short) 11,
    (short) 32 /*0x20*/,
    (short) 57,
    (short) 177,
    (short) 33,
    (short) 88,
    (short) 237,
    (short) 149,
    (short) 56,
    (short) 87,
    (short) 174,
    (short) 20,
    (short) 125,
    (short) 136,
    (short) 171,
    (short) 168,
    (short) 68,
    (short) 175,
    (short) 74,
    (short) 165,
    (short) 71,
    (short) 134,
    (short) 139,
    (short) 48 /*0x30*/,
    (short) 27,
    (short) 166,
    (short) 77,
    (short) 146,
    (short) 158,
    (short) 231,
    (short) 83,
    (short) 111,
    (short) 229,
    (short) 122,
    (short) 60,
    (short) 211,
    (short) 133,
    (short) 230,
    (short) 220,
    (short) 105,
    (short) 92,
    (short) 41,
    (short) 55,
    (short) 46,
    (short) 245,
    (short) 40,
    (short) 244,
    (short) 102,
    (short) 143,
    (short) 54,
    (short) 65,
    (short) 25,
    (short) 63 /*0x3F*/,
    (short) 161,
    (short) 1,
    (short) 216,
    (short) 80 /*0x50*/,
    (short) 73,
    (short) 209,
    (short) 76,
    (short) 132,
    (short) 187,
    (short) 208 /*0xD0*/,
    (short) 89,
    (short) 18,
    (short) 169,
    (short) 200,
    (short) 196,
    (short) 135,
    (short) 130,
    (short) 116,
    (short) 188,
    (short) 159,
    (short) 86,
    (short) 164,
    (short) 100,
    (short) 109,
    (short) 198,
    (short) 173,
    (short) 186,
    (short) 3,
    (short) 64 /*0x40*/,
    (short) 52,
    (short) 217,
    (short) 226,
    (short) 250,
    (short) 124,
    (short) 123,
    (short) 5,
    (short) 202,
    (short) 38,
    (short) 147,
    (short) 118,
    (short) 126,
    (short) byte.MaxValue,
    (short) 82,
    (short) 85,
    (short) 212,
    (short) 207,
    (short) 206,
    (short) 59,
    (short) 227,
    (short) 47,
    (short) 16 /*0x10*/,
    (short) 58,
    (short) 17,
    (short) 182,
    (short) 189,
    (short) 28,
    (short) 42,
    (short) 223,
    (short) 183,
    (short) 170,
    (short) 213,
    (short) 119,
    (short) 248,
    (short) 152,
    (short) 2,
    (short) 44,
    (short) 154,
    (short) 163,
    (short) 70,
    (short) 221,
    (short) 153,
    (short) 101,
    (short) 155,
    (short) 167,
    (short) 43,
    (short) 172,
    (short) 9,
    (short) 129,
    (short) 22,
    (short) 39,
    (short) 253,
    (short) 19,
    (short) 98,
    (short) 108,
    (short) 110,
    (short) 79,
    (short) 113,
    (short) 224 /*0xE0*/,
    (short) 232,
    (short) 178,
    (short) 185,
    (short) 112 /*0x70*/,
    (short) 104,
    (short) 218,
    (short) 246,
    (short) 97,
    (short) 228,
    (short) 251,
    (short) 34,
    (short) 242,
    (short) 193,
    (short) 238,
    (short) 210,
    (short) 144 /*0x90*/,
    (short) 12,
    (short) 191,
    (short) 179,
    (short) 162,
    (short) 241,
    (short) 81,
    (short) 51,
    (short) 145,
    (short) 235,
    (short) 249,
    (short) 14,
    (short) 239,
    (short) 107,
    (short) 49,
    (short) 192 /*0xC0*/,
    (short) 214,
    (short) 31 /*0x1F*/,
    (short) 181,
    (short) 199,
    (short) 106,
    (short) 157,
    (short) 184,
    (short) 84,
    (short) 204,
    (short) 176 /*0xB0*/,
    (short) 115,
    (short) 121,
    (short) 50,
    (short) 45,
    (short) sbyte.MaxValue,
    (short) 4,
    (short) 150,
    (short) 254,
    (short) 138,
    (short) 236,
    (short) 205,
    (short) 93,
    (short) 222,
    (short) 114,
    (short) 67,
    (short) 29,
    (short) 24,
    (short) 72,
    (short) 243,
    (short) 141,
    (short) 128 /*0x80*/,
    (short) 195,
    (short) 78,
    (short) 66,
    (short) 215,
    (short) 61,
    (short) 156,
    (short) 180
  };
  private static short[] perm = new short[512 /*0x0200*/];
  private static short[] permMod12 = new short[512 /*0x0200*/];
  private static double F3 = 1.0 / 3.0;
  private static double G3 = 1.0 / 6.0;

  static Noise()
  {
    for (int index = 0; index < 512 /*0x0200*/; ++index)
    {
      Noise.perm[index] = Noise.p[index & (int) byte.MaxValue];
      Noise.permMod12[index] = (short) ((int) Noise.perm[index] % 12);
    }
  }

  private static int fastfloor(double x)
  {
    int num = (int) x;
    return x >= (double) num ? num : num - 1;
  }

  private static double dot(Noise.Grad g, double x, double y, double z)
  {
    return g.x * x + g.y * y + g.z * z;
  }

  public static float GetNoise(double xin, double yin, double zin)
  {
    double num1 = (xin + yin + zin) * Noise.F3;
    int num2 = Noise.fastfloor(xin + num1);
    int num3 = Noise.fastfloor(yin + num1);
    int num4 = Noise.fastfloor(zin + num1);
    double num5 = (double) (num2 + num3 + num4) * Noise.G3;
    double num6 = (double) num2 - num5;
    double num7 = (double) num3 - num5;
    double num8 = (double) num4 - num5;
    double x1 = xin - num6;
    double y1 = yin - num7;
    double z1 = zin - num8;
    int num9;
    int num10;
    int num11;
    int num12;
    int num13;
    int num14;
    if (x1 >= y1)
    {
      if (y1 >= z1)
      {
        num9 = 1;
        num10 = 0;
        num11 = 0;
        num12 = 1;
        num13 = 1;
        num14 = 0;
      }
      else if (x1 >= z1)
      {
        num9 = 1;
        num10 = 0;
        num11 = 0;
        num12 = 1;
        num13 = 0;
        num14 = 1;
      }
      else
      {
        num9 = 0;
        num10 = 0;
        num11 = 1;
        num12 = 1;
        num13 = 0;
        num14 = 1;
      }
    }
    else if (y1 < z1)
    {
      num9 = 0;
      num10 = 0;
      num11 = 1;
      num12 = 0;
      num13 = 1;
      num14 = 1;
    }
    else if (x1 < z1)
    {
      num9 = 0;
      num10 = 1;
      num11 = 0;
      num12 = 0;
      num13 = 1;
      num14 = 1;
    }
    else
    {
      num9 = 0;
      num10 = 1;
      num11 = 0;
      num12 = 1;
      num13 = 1;
      num14 = 0;
    }
    double x2 = x1 - (double) num9 + Noise.G3;
    double y2 = y1 - (double) num10 + Noise.G3;
    double z2 = z1 - (double) num11 + Noise.G3;
    double x3 = x1 - (double) num12 + 2.0 * Noise.G3;
    double y3 = y1 - (double) num13 + 2.0 * Noise.G3;
    double z3 = z1 - (double) num14 + 2.0 * Noise.G3;
    double x4 = x1 - 1.0 + 3.0 * Noise.G3;
    double y4 = y1 - 1.0 + 3.0 * Noise.G3;
    double z4 = z1 - 1.0 + 3.0 * Noise.G3;
    int num15 = num2 & (int) byte.MaxValue;
    int num16 = num3 & (int) byte.MaxValue;
    int index1 = num4 & (int) byte.MaxValue;
    int index2 = (int) Noise.permMod12[num15 + (int) Noise.perm[num16 + (int) Noise.perm[index1]]];
    int index3 = (int) Noise.permMod12[num15 + num9 + (int) Noise.perm[num16 + num10 + (int) Noise.perm[index1 + num11]]];
    int index4 = (int) Noise.permMod12[num15 + num12 + (int) Noise.perm[num16 + num13 + (int) Noise.perm[index1 + num14]]];
    int index5 = (int) Noise.permMod12[num15 + 1 + (int) Noise.perm[num16 + 1 + (int) Noise.perm[index1 + 1]]];
    double num17 = 0.6 - x1 * x1 - y1 * y1 - z1 * z1;
    double num18;
    if (num17 < 0.0)
    {
      num18 = 0.0;
    }
    else
    {
      double num19 = num17 * num17;
      num18 = num19 * num19 * Noise.dot(Noise.grad3[index2], x1, y1, z1);
    }
    double num20 = 0.6 - x2 * x2 - y2 * y2 - z2 * z2;
    double num21;
    if (num20 < 0.0)
    {
      num21 = 0.0;
    }
    else
    {
      double num22 = num20 * num20;
      num21 = num22 * num22 * Noise.dot(Noise.grad3[index3], x2, y2, z2);
    }
    double num23 = 0.6 - x3 * x3 - y3 * y3 - z3 * z3;
    double num24;
    if (num23 < 0.0)
    {
      num24 = 0.0;
    }
    else
    {
      double num25 = num23 * num23;
      num24 = num25 * num25 * Noise.dot(Noise.grad3[index4], x3, y3, z3);
    }
    double num26 = 0.6 - x4 * x4 - y4 * y4 - z4 * z4;
    double num27;
    if (num26 < 0.0)
    {
      num27 = 0.0;
    }
    else
    {
      double num28 = num26 * num26;
      num27 = num28 * num28 * Noise.dot(Noise.grad3[index5], x4, y4, z4);
    }
    return (float) (32.0 * (num18 + num21 + num24 + num27) + 1.0) * 0.5f;
  }

  public static float GetOctaveNoise(double pX, double pY, double pZ, int pOctaves)
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    for (int y = 0; y < pOctaves; ++y)
    {
      float num3 = (float) Math.Pow(0.5, (double) y);
      float num4 = (float) Math.Pow(2.0, (double) y);
      num1 += Noise.GetNoise(pX * (double) num4, pY * (double) num4, pZ) * num3;
      num2 += num3;
    }
    return num1 / num2;
  }

  private struct Grad(double x, double y, double z)
  {
    public double x = x;
    public double y = y;
    public double z = z;
    public double w = 0.0;
  }
}
