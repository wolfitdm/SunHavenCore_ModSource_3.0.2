// Decompiled with JetBrains decompiler
// Type: Wish.GreatCityElevator
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class GreatCityElevator : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private float elevatorSpeed;
  [SerializeField]
  private float elevatorDistance;
  [SerializeField]
  private Animator leverAnim;
  [SerializeField]
  private GameObject grandMetroStationPortal;
  [SerializeField]
  private GameObject trainPlatformPortal;
  [SerializeField]
  private GameObject elevatorLoop;
  [SerializeField]
  private Vector2 interactionOffset;
  private bool elevatorInUse;
  private bool toGrandMetroStation;
  private const string GRAND_METRO_SCENE = "GCInteriorGrandMetro";
  private const string TRAIN_PLATFORM_SCENE = "GCMainTrainStationTransition";
  private const float ELEVATOR_TOP_BOUND = 240f;
  private const float ELEVATOR_BOTTOM_BOUND = 40f;

  public int Order => 100;

  public void Initialize()
  {
    this.DeactivateDestinationPortals();
    this.toGrandMetroStation = SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PreviousScene") == "GCInteriorGrandMetro";
    this.trainPlatformPortal.SetActive(this.toGrandMetroStation);
    this.grandMetroStationPortal.SetActive(!this.toGrandMetroStation);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.leverAnim.Play("LeverRight");
    this.elevatorInUse = true;
    this.MoveElevatorLoop();
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        canInteract = !this.elevatorInUse,
        transform = this.transform,
        interactionPoint = this.CalculateInteractionPoint(),
        interactionText = new List<string>()
        {
          this.GetInteractionText()
        }
      };
    }
  }

  private void MoveElevatorLoop()
  {
    this.DeactivateDestinationPortals();
    float num = this.toGrandMetroStation ? -this.elevatorDistance : this.elevatorDistance;
    float endValue = this.elevatorLoop.transform.localPosition.y + num;
    if ((double) endValue > 240.0)
    {
      this.elevatorLoop.transform.localPosition = new Vector3(this.elevatorLoop.transform.localPosition.x, 40f, this.elevatorLoop.transform.localPosition.z);
      endValue = 40f + num;
    }
    else if ((double) endValue < 40.0)
    {
      this.elevatorLoop.transform.localPosition = new Vector3(this.elevatorLoop.transform.localPosition.x, 240f, this.elevatorLoop.transform.localPosition.z);
      endValue = 240f + num;
    }
    this.elevatorLoop.transform.DOLocalMoveY(endValue, this.elevatorSpeed).OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>((TweenCallback) (() =>
    {
      this.ActivateDestinationPortal();
      this.leverAnim.Play("LeverLeft");
      this.elevatorInUse = false;
      this.toGrandMetroStation = !this.toGrandMetroStation;
    }));
  }

  private Vector3 CalculateInteractionPoint()
  {
    return this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f);
  }

  private void DeactivateDestinationPortals()
  {
    this.grandMetroStationPortal.SetActive(false);
    this.trainPlatformPortal.SetActive(false);
  }

  private void ActivateDestinationPortal()
  {
    this.DeactivateDestinationPortals();
    (this.toGrandMetroStation ? this.grandMetroStationPortal : this.trainPlatformPortal).SetActive(true);
  }

  private string GetInteractionText()
  {
    return !this.toGrandMetroStation ? ScriptLocalization.Elevator_GC_GrandMetroStation : ScriptLocalization.Elevator_GC_TrainPlatform;
  }
}
