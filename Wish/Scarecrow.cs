// Decompiled with JetBrains decompiler
// Type: Wish.Scarecrow
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Scarecrow : Decoration
{
  public int range;
  public int cropCapacity = 3;
  public ScareCrowEffect scareCrowEffect;

  public override int UpdateOrder => 1;

  public override void OnPlaced()
  {
    base.OnPlaced();
    this.CalculateScarecrowEffectsForNearbyCrops();
  }

  public override void OnDestroyed()
  {
    base.OnDestroyed();
    this.RemoveScarecrowEffectsForNearbyCrops();
  }

  public void CalculateScarecrowEffectsForNearbyCrops()
  {
    float x = (float) (this.range * 2) - 0.05f;
    foreach (RaycastHit2D raycastHit2D in Physics2D.BoxCastAll((Vector2) this.RealCenter, new Vector2(x, x * 1.41421354f), 0.0f, Vector2.zero))
      this.ApplyEffectsToCrop(raycastHit2D.transform.GetComponent<Crop>());
  }

  public void RemoveScarecrowEffectsForNearbyCrops()
  {
    float x = (float) (this.range * 2) - 0.05f;
    foreach (RaycastHit2D raycastHit2D in Physics2D.BoxCastAll((Vector2) this.RealCenter, new Vector2(x, x * 1.41421354f), 0.0f, Vector2.zero))
      this.RemoveEffectsFromCrop(raycastHit2D.transform.GetComponent<Crop>());
  }

  public void ApplyEffectsToCrop(Crop crop)
  {
    if (!this.ValidCrop(crop))
      return;
    if (crop.data.scareCrowEffects == null)
      crop.data.scareCrowEffects = (IList<ScareCrowEffect>) new List<ScareCrowEffect>();
    crop.data.scareCrowEffects.Add(this.scareCrowEffect);
    crop.SaveMeta();
    crop.SendNewMeta(crop.meta);
  }

  public void RemoveEffectsFromCrop(Crop crop)
  {
    if (!this.ValidCrop(crop) || crop.data.scareCrowEffects == null)
      return;
    crop.data.scareCrowEffects.Remove(this.scareCrowEffect);
    crop.SaveMeta();
    crop.SendNewMeta(crop.meta);
  }

  public bool ValidCrop(Crop crop)
  {
    return (Object) crop != (Object) null && crop.data != null && this.WithinRange(crop);
  }

  public bool WithinRange(Crop crop) => this.WithinRange(crop.Position);

  public bool WithinRange(Vector3Int position)
  {
    return (double) (Mathf.Abs(position.x - this.Position.x) / 6) < (double) this.range + 0.949999988079071 && (double) (Mathf.Abs(position.y - this.Position.y) / 6) < (double) this.range + 0.949999988079071;
  }
}
