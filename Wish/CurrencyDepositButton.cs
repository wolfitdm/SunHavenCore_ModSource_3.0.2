// Decompiled with JetBrains decompiler
// Type: Wish.CurrencyDepositButton
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class CurrencyDepositButton : MonoBehaviour
{
  [SerializeField]
  private UnityEngine.UI.Button button;
  [SerializeField]
  private Slot slot;

  private void LateUpdate()
  {
    ItemIcon componentInChildren = this.transform.parent.GetComponentInChildren<ItemIcon>();
    int numberOfItemToAccept = this.slot.numberOfItemToAccept;
    int num = GameSave.Coins;
    switch (this.slot.serializedItemToAccept.id)
    {
      case 60001:
        num = GameSave.Orbs;
        break;
      case 60002:
        num = GameSave.Tickets;
        break;
    }
    if ((bool) (Object) componentInChildren)
    {
      int amount = componentInChildren.amount;
      this.button.interactable = num >= this.slot.numberOfItemToAccept && amount < numberOfItemToAccept;
    }
    else
      this.button.interactable = num >= this.slot.numberOfItemToAccept;
  }
}
