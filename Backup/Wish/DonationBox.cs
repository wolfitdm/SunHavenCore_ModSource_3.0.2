// Decompiled with JetBrains decompiler
// Type: Wish.DonationBox
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class DonationBox : Entity, IInteractable
{
  protected bool interacting;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"Would you like to donate mana orbs  <sprite=\"orb_icon\" index=0> to the town of Nel'Vari? ({SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("OrbsDonated").ToString()} donated so far)"
      },
      responses = responses
    });
  }

  private Dictionary<int, Response> GetResponses()
  {
    return new Dictionary<int, Response>()
    {
      {
        1,
        new Response()
        {
          responseText = (StringFunction) (() => GameSave.Orbs < 1 ? "<color=\"red\">Donate 1 mana orb  <sprite=\"orb_icon\" index=0></color>" : "Donate 1 mana orb  <sprite=\"orb_icon\" index=0>"),
          action = (UnityAction) (() => this.DonateOrbs(1)),
          enabled = GameSave.Orbs >= 1
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => GameSave.Orbs < 10 ? "<color=\"red\">Donate 10 mana orbs  <sprite=\"orb_icon\" index=0></color>" : "Donate 10 mana orbs  <sprite=\"orb_icon\" index=0>"),
          action = (UnityAction) (() => this.DonateOrbs(10)),
          enabled = GameSave.Orbs >= 10
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => GameSave.Orbs < 100 ? "<color=\"red\">Donate 100 mana orbs  <sprite=\"orb_icon\" index=0></color>" : "Donate 100 mana orbs  <sprite=\"orb_icon\" index=0>"),
          action = (UnityAction) (() => this.DonateOrbs(100)),
          enabled = GameSave.Orbs >= 100
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => "See ya!"),
          action = (UnityAction) (() => this.EndInteract(0))
        }
      }
    };
  }

  private void RefreshDialogue()
  {
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.RefreshDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        $"Would you like to donate mana orbs  <sprite=\"orb_icon\" index=0> to the town of Nel'Vari? ({SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("OrbsDonated").ToString()} donated so far)"
      },
      responses = responses
    });
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
      DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true);
    this.interacting = false;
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
        interactionPoint = this.transform.position + new Vector3(1.25f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Donate" }
      };
    }
  }

  private void DonateOrbs(int amount)
  {
    if (GameSave.Orbs >= amount)
    {
      Player.Instance.AddOrbsAndRegisterSource(-amount, 60001, 1, MoneySource.Exploration, showNotification: true);
      SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("OrbsDonated", SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("OrbsDonated") + amount);
      if (Player.Instance.QuestList.HasQuest("NivarasLessonCommonality4Quest"))
      {
        Quest quest = Player.Instance.QuestList.GetQuest("NivarasLessonCommonality4Quest");
        quest.SetProgress("donate", quest.GetProgress("donate") + (float) amount);
      }
    }
    this.RefreshDialogue();
  }
}
