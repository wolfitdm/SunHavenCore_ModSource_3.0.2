// Decompiled with JetBrains decompiler
// Type: Wish.PetFestNPCPet
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using UnityEngine;

#nullable disable
namespace Wish;

public class PetFestNPCPet : MonoBehaviour
{
  public static PetFestNPCPet Instance;
  [SerializeField]
  private string racer;
  private Animator anim;
  private MeshGenerator mGen;
  public float duration;
  private bool raceStarted;

  private void Awake()
  {
    PetFestNPCPet.Instance = this;
    this.anim = this.GetComponentInChildren<Animator>();
    this.mGen = this.GetComponentInChildren<MeshGenerator>();
  }

  public void SetNPCPet(RuntimeAnimatorController petAnimatorController, float time)
  {
    this.anim.runtimeAnimatorController = petAnimatorController;
    this.mGen.SetDefault();
    this.mGen.GenerateMesh();
    this.duration = time;
  }

  private void Update()
  {
    if (!PetFestPetRace.Instance.IsRaceStarted || this.raceStarted)
      return;
    DOVirtual.DelayedCall(0.5f, (TweenCallback) (() => this.StartPetMovement()));
    this.raceStarted = true;
  }

  private void StartPetMovement()
  {
    this.anim.Play("Walk");
    this.transform.DOMoveX(229f, this.duration).SetEase<TweenerCore<Vector3, Vector3, VectorOptions>>(Ease.Linear).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.anim.Play("Idle");
      switch (this.racer)
      {
        case "Anne":
          PetFestController.Instance.AnneCompletedRace = true;
          break;
        case "Jun":
          PetFestController.Instance.JunCompletedRace = true;
          break;
        case "Lucia":
          PetFestController.Instance.LuciaCompletedRace = true;
          break;
      }
    }));
  }
}
