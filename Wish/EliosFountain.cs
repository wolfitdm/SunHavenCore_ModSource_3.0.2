// Decompiled with JetBrains decompiler
// Type: Wish.EliosFountain
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class EliosFountain : Entity, IInteractable
{
  public string interactionText = "Touch the water";
  public Progress progress;
  public int manaGain = 5;

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      SingletonBehaviour<GameSave>.Instance.CurrentSave.characterData.AddStatBonus(StatType.Mana, (float) this.manaGain);
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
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
        transform = this.transform,
        interactionPoint = this.graphics.position + new Vector3(3.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID)
      };
    }
  }
}
