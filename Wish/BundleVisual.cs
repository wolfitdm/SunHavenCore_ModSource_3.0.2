// Decompiled with JetBrains decompiler
// Type: Wish.BundleVisual
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BundleVisual : MonoBehaviour
{
  [SerializeField]
  protected HungryMonster bundle;

  private void OnEnable()
  {
    HungryMonster bundle = this.bundle;
    bundle.onSaveInventory = bundle.onSaveInventory + new UnityAction(this.OnSaveInventory);
  }

  private void OnDisable()
  {
    HungryMonster bundle = this.bundle;
    bundle.onSaveInventory = bundle.onSaveInventory - new UnityAction(this.OnSaveInventory);
  }

  protected virtual void OnSaveInventory()
  {
  }
}
