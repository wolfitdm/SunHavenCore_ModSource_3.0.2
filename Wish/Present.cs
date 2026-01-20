// Decompiled with JetBrains decompiler
// Type: Wish.Present
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class Present : Entity, IInteractable
{
  private bool _opened;

  protected void Start()
  {
    byte[] numArray;
    if (!SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.progress.TryGetValue("startPresent".GetStableHashCode(), out numArray) || !BitConverter.ToBoolean(numArray, 0))
      return;
    Debug.Log((object) "Already opened present!");
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this._opened)
      return;
    DialogueController.Instance.SetDefaultBox();
    DialogueController.Instance.CancelDialogue();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "You receive an <color=#39CCFF>Copper Axe</color> and a <color=#39CCFF>Copper Pickaxe</color>!"
      }
    });
    Player.Instance.Inventory.AddItem(3301, 1, true);
    Player.Instance.Inventory.AddItem(3101, 1, true);
    this._opened = true;
    SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.Progress["startPresent".GetStableHashCode()] = BitConverter.GetBytes(true);
  }

  public void EndInteract(int interactType)
  {
    if (!this._opened)
      return;
    DialogueController.Instance.CancelDialogue();
    DestroyUtilities.DestroyDebug((UnityEngine.Object) this.gameObject);
  }

  public void Target()
  {
  }

  public void UnTarget()
  {
  }

  public Transform Transform => this.transform;

  public InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position,
        interactionText = new List<string>() { "Open" }
      };
    }
  }
}
