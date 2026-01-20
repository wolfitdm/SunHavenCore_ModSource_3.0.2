// Decompiled with JetBrains decompiler
// Type: Wish.TrainController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using UnityEngine;

#nullable disable
namespace Wish;

public class TrainController : MonoBehaviour, IInitializeOnSceneLoad
{
  [SerializeField]
  private GameObject fog;
  [SerializeField]
  private Animator trainAnim;
  [SerializeField]
  private GameObject conductor;

  public virtual void Initialize()
  {
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Daybreak1ACutscene") || SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("Daybreak1BCutscene"))
      this.fog.SetActive(false);
    else
      this.fog.SetActive(true);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NewTrainIntroCutscene"))
      this.trainAnim.Play("dragon_train_offScreen");
    else
      this.trainAnim.Play("dragon_train_idle");
  }

  public int Order => 1000;

  public void MoveTrain() => this.trainAnim.Play("dragon_train_move");

  public void ToggleConductor(bool isActive) => this.conductor.SetActive(isActive);
}
