// Decompiled with JetBrains decompiler
// Type: Wish.ProgressEnable
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class ProgressEnable : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private Progress progress;
  private bool hasProgress;
  [SerializeField]
  private bool isWorldProgress;
  [SerializeField]
  private bool _pollForProgress;
  [SerializeField]
  private GameObject objectsToEnable;
  [SerializeField]
  private GameObject objectsToDisable;

  protected virtual void Update()
  {
    if (!this._pollForProgress)
      return;
    this.Initialize();
  }

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.CurrentWorld == null)
      return;
    this.hasProgress = this.isWorldProgress ? SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld(this.progress.progressID) : SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID);
    if ((Object) this.objectsToEnable != (Object) null)
      this.objectsToEnable.SetActive(this.hasProgress);
    if (!((Object) this.objectsToDisable != (Object) null))
      return;
    this.objectsToDisable.SetActive(!this.hasProgress);
  }

  public int Order => 1000;
}
