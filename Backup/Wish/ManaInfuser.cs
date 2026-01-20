// Decompiled with JetBrains decompiler
// Type: Wish.ManaInfuser
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ManaInfuser : Entity, IInteractable
{
  [SerializeField]
  protected GameObject infuseParticles;
  [SerializeField]
  protected string progress = "infuser";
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
        ScriptLocalization.ManaInfuser_D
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
          responseText = (StringFunction) (() => (double) Player.Instance.Mana < 10.0 ? $"<color=\"red\">{ScriptLocalization.ManaInfuser_R1}</color>" : ScriptLocalization.ManaInfuser_R1),
          action = (UnityAction) (() => this.InfuseMana(10)),
          enabled = (double) Player.Instance.Mana >= 10.0
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => (double) Player.Instance.Mana < 100.0 ? $"<color=\"red\">{ScriptLocalization.ManaInfuser_R2}</color>" : ScriptLocalization.ManaInfuser_R2),
          action = (UnityAction) (() => this.InfuseMana(100)),
          enabled = (double) Player.Instance.Mana >= 100.0
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => Regex.Replace(ScriptLocalization.ManaInfuser_R3, "1111", ((int) ((double) Player.Instance.Mana / 10.0)).ToString()) ?? ""),
          action = (UnityAction) (() => this.InfuseMana((int) Player.Instance.Mana)),
          enabled = (double) Player.Instance.Mana >= 10.0
        }
      },
      {
        4,
        new Response()
        {
          responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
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
        ScriptLocalization.ManaInfuser_D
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
        interactionPoint = this.transform.position + new Vector3(0.875f, -0.005f, -0.005f) + new Vector3(0.0f, 1.06066024f, -1.06066024f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Infuse
        }
      };
    }
  }

  private void InfuseMana(int amount)
  {
    if ((double) Player.Instance.Mana >= (double) amount)
    {
      Player.Instance.UseMana((float) amount);
      Player.Instance.Inventory.AddItem(60001, amount / 10, true);
      ParticleManager.Instance.InstantiateAnimation(this.infuseParticles, this.transform.position + new Vector3(0.9166718f, 1.384751f, -1.443676f));
      if (Player.Instance.QuestList.HasQuest("NivarasLessonPerspective3Quest"))
      {
        Quest quest = Player.Instance.QuestList.GetQuest("NivarasLessonPerspective3Quest");
        if ((double) quest.GetProgress(this.progress) < 1.0)
        {
          float progress = quest.GetProgress("infused");
          quest.SetProgress("infused", progress + 1f);
          quest.SetProgress(this.progress, 1f);
        }
      }
    }
    this.RefreshDialogue();
  }
}
