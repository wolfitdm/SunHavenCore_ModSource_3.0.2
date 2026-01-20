// Decompiled with JetBrains decompiler
// Type: Wish.PetPanel
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class PetPanel : MonoBehaviour
{
  [HideInInspector]
  public PetIcon[] petIcons;

  private void Awake() => this.petIcons = this.GetComponentsInChildren<PetIcon>();

  private void OnEnable() => this.UpdatePetImages();

  public void UpdatePetImages()
  {
    foreach (PetIcon petIcon in this.petIcons)
      petIcon.UpdatePetImage();
  }
}
