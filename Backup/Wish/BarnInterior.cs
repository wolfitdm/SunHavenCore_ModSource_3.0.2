// Decompiled with JetBrains decompiler
// Type: Wish.BarnInterior
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace Wish;

public class BarnInterior : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject[] barnObjects;

  public int Order => 5;

  public void Initialize()
  {
    foreach (GameObject barnObject in this.barnObjects)
      barnObject.SetActive(false);
    this.barnObjects[BarnInterior.GetCurrentBarnTier() - 1].SetActive(true);
  }

  public static int GetCurrentBarnTier()
  {
    return Barn.currentBarnData == null ? 1 : Barn.currentBarnData.tier;
  }
}
