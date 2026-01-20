// Decompiled with JetBrains decompiler
// Type: Wish.GoldenPomegranatePickup
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class GoldenPomegranatePickup : PickupDecoration, IInitializeOnSceneLoad
{
  [SerializeField]
  private Progress progress;

  public new void Initialize()
  {
    this.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progress.progressID) && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ConsumedGoldenPomegranate"));
    this.meshGenerator.sprite = this.itemData.icon;
    this.meshGenerator.enabled = true;
    this.meshGenerator.GenerateMesh();
  }

  public new int Order => 1001;

  public override void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    Player.Instance.Pickup(this.itemData.id);
    this.gameObject.SetActive(false);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("ConsumedGoldenPomegranate", true);
    foreach (Component component in Object.FindObjectsOfType<GoldenPomegranatePickup>())
      component.gameObject.SetActive(false);
  }
}
