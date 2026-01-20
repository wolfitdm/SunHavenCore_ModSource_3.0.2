// Decompiled with JetBrains decompiler
// Type: Wish.Griffon
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class Griffon : Entity, IInteractable, IInitializeOnSceneLoad
{
  public bool sunHaven;
  public bool mines;
  private bool interacting;
  private Animator animator;
  private bool active;
  private bool unlocked;
  [HideInInspector]
  public bool canChangeActive = true;

  private void OnEnable()
  {
    DayCycle.OnHourChange += new UnityAction<int, int>(this.OnHourChange);
    this.animator = this.GetComponentInChildren<Animator>();
  }

  private void UpdateActive(int hour)
  {
    if (!this.canChangeActive)
      return;
    if (hour >= 20)
      this.active = false;
    else
      this.active = true;
  }

  private void OnDisable() => DayCycle.OnHourChange -= new UnityAction<int, int>(this.OnHourChange);

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox(ScriptLocalization.Griffon);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (Griffon)))
    {
      if (this.active)
      {
        if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("TalkedToMinesWilt"))
        {
          if (ScenePortalManager.ActiveSceneName.Equals("NelvariMinesEntrance"))
            DialogueController.Instance.PushDialogue(new DialogueNode()
            {
              dialogueText = new List<string>()
              {
                ScriptLocalization.Griffon_D1
              },
              responses = new Dictionary<int, Response>()
              {
                {
                  1,
                  new Response()
                  {
                    responseText = (StringFunction) (() => "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O1),
                    action = (UnityAction) (() =>
                    {
                      this.Feed();
                      Player.Instance.Inventory.RemoveItem(16500, 1);
                      DOVirtual.DelayedCall(1.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(295.5f, 143.7195f), "2playerfarm")));
                    }),
                    enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                  }
                },
                {
                  2,
                  new Response()
                  {
                    responseText = (StringFunction) (() => "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O2),
                    action = (UnityAction) (() =>
                    {
                      this.Feed();
                      Player.Instance.Inventory.RemoveItem(16500, 1);
                      DOVirtual.DelayedCall(1.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(130.9583f, 102.4126f), "NelvariFarm")));
                    }),
                    enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                  }
                },
                {
                  3,
                  new Response()
                  {
                    responseText = (StringFunction) (() => ScriptLocalization.Griffon_O4),
                    action = (UnityAction) null
                  }
                }
              }
            });
          else
            DialogueController.Instance.PushDialogue(new DialogueNode()
            {
              dialogueText = new List<string>()
              {
                ScriptLocalization.Griffon_D1
              },
              responses = new Dictionary<int, Response>()
              {
                {
                  1,
                  new Response()
                  {
                    responseText = (StringFunction) (() => this.sunHaven ? "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O2 : "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O1),
                    action = (UnityAction) (() =>
                    {
                      this.Feed();
                      Player.Instance.Inventory.RemoveItem(16500, 1);
                      DOVirtual.DelayedCall(1.25f, (TweenCallback) (() =>
                      {
                        if (!this.sunHaven)
                          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(295.5f, 143.7195f), "2playerfarm");
                        else
                          SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(130.9583f, 102.4126f), "NelvariFarm");
                      }));
                    }),
                    enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                  }
                },
                {
                  3,
                  new Response()
                  {
                    responseText = (StringFunction) (() => ScriptLocalization.Griffon_O4),
                    action = (UnityAction) null
                  }
                }
              }
            });
        }
        else if (ScenePortalManager.ActiveSceneName.Equals("NelvariMinesEntrance"))
          DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.Griffon_D1
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O1),
                  action = (UnityAction) (() =>
                  {
                    this.Feed();
                    Player.Instance.Inventory.RemoveItem(16500, 1);
                    DOVirtual.DelayedCall(1.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(295.5f, 143.7195f), "2playerfarm")));
                  }),
                  enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O2),
                  action = (UnityAction) (() =>
                  {
                    this.Feed();
                    Player.Instance.Inventory.RemoveItem(16500, 1);
                    DOVirtual.DelayedCall(1.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(130.9583f, 102.4126f), "NelvariFarm")));
                  }),
                  enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                }
              },
              {
                3,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.Griffon_O4),
                  action = (UnityAction) null
                }
              }
            }
          });
        else
          DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.Griffon_D1
            },
            responses = new Dictionary<int, Response>()
            {
              {
                1,
                new Response()
                {
                  responseText = (StringFunction) (() => this.sunHaven ? "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O2 : "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O1),
                  action = (UnityAction) (() =>
                  {
                    this.Feed();
                    Player.Instance.Inventory.RemoveItem(16500, 1);
                    DOVirtual.DelayedCall(1.25f, (TweenCallback) (() =>
                    {
                      if (!this.sunHaven)
                        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(295.5f, 143.7195f), "2playerfarm");
                      else
                        SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(130.9583f, 102.4126f), "NelvariFarm");
                    }));
                  }),
                  enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                }
              },
              {
                2,
                new Response()
                {
                  responseText = (StringFunction) (() => "(-1  <sprite=\"berry_icon\" index=0>) " + ScriptLocalization.Griffon_O3),
                  action = (UnityAction) (() =>
                  {
                    this.Feed();
                    Player.Instance.Inventory.RemoveItem(16500, 1);
                    DOVirtual.DelayedCall(1.25f, (TweenCallback) (() => SingletonBehaviour<ScenePortalManager>.Instance.ChangeScene(new Vector2(154.1667f, 157.2463f), "NelvariMinesEntrance")));
                  }),
                  enabled = Player.Instance.Inventory.HasEnough(16500, 1)
                }
              },
              {
                3,
                new Response()
                {
                  responseText = (StringFunction) (() => ScriptLocalization.Griffon_O4),
                  action = (UnityAction) null
                }
              }
            }
          });
      }
      else
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.Griffon_D2
          },
          responses = new Dictionary<int, Response>()
          {
            {
              2,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.Griffon_O5),
                action = (UnityAction) (() => this.Pet())
              }
            },
            {
              3,
              new Response()
              {
                responseText = (StringFunction) (() => ScriptLocalization.Griffon_O4),
                action = (UnityAction) null
              }
            }
          }
        });
    }
    else
      DialogueController.Instance.PushDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.Griffon_D2
        }
      });
  }

  public void Feed() => this.animator.SetTrigger("Eat");

  public void Pet() => this.animator.SetTrigger(nameof (Pet));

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
        interactionPoint = this.transform.position + new Vector3(2f, -0.005f, -0.005f) + new Vector3(0.0f, 0.8838835f, -0.8838835f),
        interactionText = new List<string>()
        {
          nameof (Griffon)
        }
      };
    }
  }

  public void Initialize()
  {
    this.unlocked = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(nameof (Griffon));
    if (this.sunHaven && !this.unlocked || this.mines && !this.unlocked)
      this.gameObject.SetActive(false);
    else
      this.gameObject.SetActive(true);
    if (!this.unlocked)
    {
      this.active = false;
      this.animator.SetTrigger("FastSitDown");
      this.canChangeActive = false;
    }
    else
    {
      this.CheckTimeToSetActive();
      if (!this.active)
        this.animator.SetTrigger("FastSitDown");
      else
        this.animator.SetTrigger("FastStandUp");
    }
  }

  public int Order => 150;

  public void SetActive(bool newActive)
  {
    bool active = this.active;
    this.active = newActive;
    if (!this.active && active != this.active)
    {
      this.animator.ResetTrigger("Pet");
      this.animator.ResetTrigger("Eat");
      this.animator.SetTrigger("SitDown");
    }
    else
    {
      if (!this.active || active == this.active)
        return;
      this.animator.ResetTrigger("Pet");
      this.animator.ResetTrigger("Eat");
      this.animator.SetTrigger("StandUp");
    }
  }

  public void CheckTimeToSetActive()
  {
    this.UpdateActive(SingletonBehaviour<DayCycle>.Instance.Time.Hour);
  }

  private void OnHourChange(int hour, int minute)
  {
    bool active = this.active;
    this.UpdateActive(hour);
    if (!this.active && active != this.active)
    {
      this.animator.SetTrigger("SitDown");
    }
    else
    {
      if (!this.active || active == this.active)
        return;
      this.animator.SetTrigger("StandUp");
    }
  }
}
