// Decompiled with JetBrains decompiler
// Type: Wish.MountIcon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace Wish;

public class MountIcon : MonoBehaviour
{
  public string pet;
  private Image petImage;
  private PetPanel petPanel;

  public bool Unlocked { get; private set; }

  private void Awake() => this.petPanel = this.GetComponentInParent<PetPanel>();

  public void SetPet()
  {
    if (!this.Unlocked)
      return;
    this.petPanel.UpdatePetImages();
  }

  public void NoPet()
  {
    SingletonBehaviour<PetManager>.Instance.DespawnPet(Player.Instance);
    this.petPanel.UpdatePetImages();
  }

  public void UpdatePetImage()
  {
    if (!(bool) (Object) this.petImage)
      this.petImage = this.GetComponent<Image>();
    this.Unlocked = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("petunlock" + this.pet) || this.pet == "";
    if (!this.Unlocked)
      this.petImage.color = Color.black;
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("pet").Equals(this.pet))
      this.petImage.color = Color.white;
    else
      this.petImage.color = new Color(1f, 1f, 1f, 0.4f);
  }
}
