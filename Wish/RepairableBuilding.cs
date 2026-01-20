// Decompiled with JetBrains decompiler
// Type: Wish.RepairableBuilding
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class RepairableBuilding : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Progress progressToken;
  [SerializeField]
  private GameObject lockedObjects;
  [SerializeField]
  private GameObject unlockedObjects;

  private void OnEnable()
  {
    GameSave.onSetProgressBoolWorld += new UnityAction<string, bool>(this.OnSetProgressBoolWorld);
  }

  private void OnDisable()
  {
    GameSave.onSetProgressBoolWorld -= new UnityAction<string, bool>(this.OnSetProgressBoolWorld);
  }

  private void OnSetProgressBoolWorld(string progress, bool value)
  {
    if (!progress.Equals(this.progressToken.progressID) || !value)
      return;
    this.lockedObjects.SetActive(false);
    this.unlockedObjects.SetActive(true);
  }

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressToken.progressID))
      this.Unlock();
    else
      this.Lock();
  }

  public int Order => 50;

  public void Unlock()
  {
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progressToken.progressID))
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressToken.progressID, true);
    this.lockedObjects.SetActive(false);
    this.unlockedObjects.SetActive(true);
  }

  public void Lock()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld(this.progressToken.progressID, false);
    this.lockedObjects.SetActive(true);
    this.unlockedObjects.SetActive(false);
  }
}
