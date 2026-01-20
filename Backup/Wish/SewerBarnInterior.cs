// Decompiled with JetBrains decompiler
// Type: Wish.SewerBarnInterior
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class SewerBarnInterior : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject[] barnObjects;

  public int Order => 100;

  public void Initialize()
  {
    foreach (GameObject barnObject in this.barnObjects)
      barnObject.SetActive(false);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
    {
      Debug.Log((object) ("Unlocked Sewer Barn 1: " + SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1").ToString()));
      this.barnObjects[0].SetActive(true);
    }
    else if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
    {
      Debug.Log((object) ("Unlock Sewer Barn 2: " + SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2").ToString()));
      this.barnObjects[1].SetActive(true);
    }
    else
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier1") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier2") || !SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3"))
        return;
      Debug.Log((object) ("Unlock Sewer Barn 3: " + SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("WithergateBarnTier3").ToString()));
      this.barnObjects[2].SetActive(true);
    }
  }
}
