// Decompiled with JetBrains decompiler
// Type: Wish.NoiseLocalPosition
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class NoiseLocalPosition : MonoBehaviour
{
  public float scale = 1f;
  public float smoothness = 3f;
  public bool z;
  private Vector3 originalPosition;
  private float randomOffset;

  private void Start()
  {
    this.originalPosition = this.transform.localPosition;
    this.randomOffset = Random.Range(0.0f, 10f);
  }

  private void Update()
  {
    float num = Mathf.PerlinNoise((float) ((double) Time.time / (double) this.smoothness + 2.125), 13.23f + this.randomOffset) * this.scale;
    this.transform.localPosition = new Vector3(this.originalPosition.x + Mathf.PerlinNoise(Time.time / this.smoothness, this.randomOffset) * this.scale, this.originalPosition.y + (this.z ? 0.0f : num), this.originalPosition.z - (this.z ? num : 0.0f));
  }
}
