// Decompiled with JetBrains decompiler
// Type: Wish.AmbientAnimal
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class AmbientAnimal : MonoBehaviour, IInitializeOnSceneLoad
{
  public Progress progress;
  public int number = -1;

  private void Awake() => this.gameObject.SetActive(false);

  public void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID + (this.number >= 0 ? this.number.ToString() : "")))
      this.SetActive();
    else
      this.gameObject.SetActive(false);
  }

  public int Order => 50;

  private void SetActive() => this.gameObject.SetActive(true);
}
