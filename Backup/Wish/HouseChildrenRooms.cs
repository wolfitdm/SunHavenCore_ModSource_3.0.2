// Decompiled with JetBrains decompiler
// Type: Wish.HouseChildrenRooms
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using Sirenix.OdinInspector;
using UnityEngine;

#nullable disable
namespace Wish;

public class HouseChildrenRooms : SerializedMonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject nurseryGameObjects;
  [SerializeField]
  private GameObject kidsGameObjects;
  [SerializeField]
  private GameObject noChildrenObjects;

  public int Order => 5;

  public void Initialize()
  {
    this.nurseryGameObjects.SetActive(false);
    this.kidsGameObjects.SetActive(false);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasKids"))
      this.noChildrenObjects.SetActive(true);
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasToddler"))
    {
      this.kidsGameObjects.SetActive(true);
    }
    else
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasKids"))
        return;
      this.noChildrenObjects.SetActive(false);
      this.nurseryGameObjects.SetActive(true);
    }
  }
}
