// Decompiled with JetBrains decompiler
// Type: Wish.SunHavenDog
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SunHavenDog : Entity, IInteractable, IInitializeOnSceneLoad
{
  [SerializeField]
  private SunHavenDog nextDog;
  [SerializeField]
  private int dogNumber;
  [SerializeField]
  private bool finalDog;
  private bool interacting;

  public void Feed()
  {
    this.GetComponent<Collider2D>().enabled = false;
    DestroyUtilities.DestroyDebug((Object) Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Heart, this.graphics.transform.position + new Vector3(0.0f, 1.41421354f, -1.41421354f), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
    Player.Instance.Inventory.RemoveItem(21005, 1);
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(nameof (SunHavenDog), this.dogNumber + 1);
    DOVirtual.DelayedCall(1f, (TweenCallback) (() =>
    {
      Color color = Color.white;
      DOTween.ToAlpha((DOGetter<Color>) (() => color), (DOSetter<Color>) (x => this.transform.Find("Graphics").GetComponent<Renderer>().material.SetColor("_Color", x)), 0.0f, 2.5f).SetEase<TweenerCore<Color, Color, ColorOptions>>(Ease.InQuad).SetUpdate<TweenerCore<Color, Color, ColorOptions>>(UpdateType.Late).OnComplete<TweenerCore<Color, Color, ColorOptions>>((TweenCallback) (() => this.gameObject.SetActive(false)));
    }));
    if (this.finalDog)
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("SunHavenDogFed", true);
    this.nextDog?.Initialize();
  }

  public void Pet()
  {
    DialogueController.Instance.ResetDialogueData();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "<i>The dog cowers and growls when you approach.</i>"
      },
      responses = this.GetResponses()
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
          responseText = (StringFunction) (() => "(-1  <sprite=\"icon_meat\" index=0>) Feed meat."),
          action = new UnityAction(this.Feed),
          enabled = Player.Instance.Inventory.HasEnough(21005, 1)
        }
      },
      {
        2,
        new Response()
        {
          responseText = (StringFunction) (() => "Pet."),
          action = new UnityAction(this.Pet)
        }
      },
      {
        3,
        new Response()
        {
          responseText = (StringFunction) (() => "See ya!"),
          action = (UnityAction) null
        }
      }
    };
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || DialogueController.Instance.DialogueOnGoing)
      return;
    this.interacting = true;
    DialogueController.Instance.CancelDialogue(false);
    DialogueController.Instance.SetDefaultBox("Stray Dog");
    Dictionary<int, Response> responses = this.GetResponses();
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        "<i>This dog seems to be a stray. You can see the ribs under its mangy skin.</i>"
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
        interactionPoint = this.transform.position + new Vector3(0.5f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>() { "Stray Dog" }
      };
    }
  }

  public void Initialize()
  {
    this.gameObject.SetActive(SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(nameof (SunHavenDog)) == this.dogNumber);
    this.GetComponent<Collider2D>().enabled = true;
  }

  public int Order => 1001;
}
