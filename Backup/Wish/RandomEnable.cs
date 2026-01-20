// Decompiled with JetBrains decompiler
// Type: Wish.RandomEnable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class RandomEnable : MonoBehaviour
{
  [SerializeField]
  private float chance;

  private void Awake()
  {
    bool flag = Utilities.Chance(this.chance);
    foreach (Component component in this.transform)
      component.gameObject.SetActive(flag);
  }
}
