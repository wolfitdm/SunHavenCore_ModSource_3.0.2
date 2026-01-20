// Decompiled with JetBrains decompiler
// Type: Wish.TravelingMerchants
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TravelingMerchants : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject rexObjects;
  [SerializeField]
  private GameObject scottObjects;
  [SerializeField]
  private GameObject romanaObjects;
  [SerializeField]
  private GameObject kelseyObjects;

  public void Initialize()
  {
    int num = DayCycle.MonthDay - 1;
    this.rexObjects.SetActive(num / 14 == 0);
    this.scottObjects.SetActive(num / 14 == 0);
    this.romanaObjects.SetActive(num / 14 == 1);
    this.kelseyObjects.SetActive(num / 14 == 1);
  }

  public int Order => 200;
}
