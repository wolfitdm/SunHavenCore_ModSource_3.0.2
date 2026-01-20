// Decompiled with JetBrains decompiler
// Type: Wish.WiltMinesInteract
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class WiltMinesInteract : Entity, IInteractable
{
  [SerializeField]
  private NPCAI wilt;
  [SerializeField]
  private WiltMinesCutscene wiltCutscene;
  private Vector2 interactionOffset = new Vector2(1f, 0.0f);
  private string interactionText = "Wilt";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.wilt.watchingPlayer = true;
    this.wiltCutscene.Begin();
    this.interacting = true;
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    UIHandler.Instance.ShowAllUI();
    Player.Instance.ShowPetGraphics();
    Cutscene.Active = false;
    this.wilt.watchingPlayer = false;
    this.wilt.FacingDirection = Direction.South;
    this.interacting = false;
    DialogueController.Instance.CancelDialogue();
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = (bool) (Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          this.interactionText
        }
      };
    }
  }
}
