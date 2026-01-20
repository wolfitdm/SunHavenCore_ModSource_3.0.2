// Decompiled with JetBrains decompiler
// Type: Wish.NelvariGate
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class NelvariGate : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private List<string> lockedText;
  [SerializeField]
  private List<string> unlockedText;
  private bool interacting;
  private float timeLastTried;

  private void Start()
  {
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    if (Player.Instance.QuestList.HasQuest("TheMysteryOfNelvari3Quest"))
    {
      Player.Instance.QuestList.CompleteQuest("TheMysteryOfNelvari3Quest");
      Player.Instance.QuestList.StartQuest("TheMysteryOfNelvari4Quest");
    }
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox();
    if ((double) Time.time - (double) this.timeLastTried < 60.0)
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          "The tree is not saying anything this time...[]Maybe I should figure out what he is trying to say and come back later."
        }
      });
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          this.GetText(0),
          this.GetText(1)
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => "Shed"),
              action = (UnityAction) (() => this.FailUnlock())
            }
          },
          {
            2,
            new Response()
            {
              responseText = (StringFunction) (() => "Dread"),
              action = (UnityAction) (() => this.FailUnlock())
            }
          },
          {
            3,
            new Response()
            {
              responseText = (StringFunction) (() => "Head"),
              action = (UnityAction) (() =>
              {
                DialogueController.Instance.CancelDialogue(false);
                DialogueController.Instance.PushDialogue(new DialogueNode()
                {
                  dialogueText = new List<string>()
                  {
                    this.GetText(2),
                    this.GetText(3)
                  },
                  responses = new Dictionary<int, Response>()
                  {
                    {
                      1,
                      new Response()
                      {
                        responseText = (StringFunction) (() => "Park"),
                        action = (UnityAction) (() => this.FailUnlock())
                      }
                    },
                    {
                      2,
                      new Response()
                      {
                        responseText = (StringFunction) (() => "Bark"),
                        action = (UnityAction) (() => this.Unlock())
                      }
                    },
                    {
                      3,
                      new Response()
                      {
                        responseText = (StringFunction) (() => "Spark"),
                        action = (UnityAction) (() => this.FailUnlock())
                      }
                    },
                    {
                      4,
                      new Response()
                      {
                        responseText = (StringFunction) (() => "Embark"),
                        action = (UnityAction) (() => this.FailUnlock())
                      }
                    }
                  }
                });
              })
            }
          },
          {
            4,
            new Response()
            {
              responseText = (StringFunction) (() => "Tread"),
              action = (UnityAction) (() => this.FailUnlock())
            }
          }
        }
      });
  }

  public void EndInteract(int interactType)
  {
    if (this.interacting)
      DialogueController.Instance.CancelDialogue();
    this.interacting = false;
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
        interactionPoint = this.transform.position + new Vector3(2f, -0.005f, -0.005f) + new Vector3(0.0f, 1.06066024f, -1.06066024f),
        interactionText = new List<string>()
        {
          "Investigate"
        }
      };
    }
  }

  private void Unlock()
  {
    this.gameObject.SetActive(false);
    Debug.Log((object) "Unlock nelvari gate");
    if (Player.Instance.QuestList.HasQuest("TheMysteryOfNelvari4Quest"))
    {
      Debug.Log((object) "Unlock nelvari gate: complete quest");
      Player.Instance.QuestList.CompleteQuest("TheMysteryOfNelvari4Quest");
    }
    this.EndInteract(0);
  }

  private void FailUnlock()
  {
    this.gameObject.SetActive(true);
    this.EndInteract(0);
    this.timeLastTried = Time.time;
  }

  private string GetText(int index)
  {
    return SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("NelvariTree") <= index ? this.lockedText[index] : this.unlockedText[index];
  }

  public void Initialize()
  {
    if (Player.Instance.QuestList.QuestComplete("TheMysteryOfNelvari4Quest"))
      this.Unlock();
    else
      this.FailUnlock();
    this.timeLastTried = -100f;
  }

  public int Order => 100;
}
