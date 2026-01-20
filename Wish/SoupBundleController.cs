// Decompiled with JetBrains decompiler
// Type: Wish.SoupBundleController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class SoupBundleController : Entity, IInteractable
{
  public Vector2 interactionOffset = new Vector2(1f, 0.0f);
  public string interactionText = "Examine";
  public string dialogueName = "";
  protected bool interacting;
  [SerializeField]
  protected Transform inspectionPoint;
  public HungryMonster soupBundle;

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    this.StartCoroutine(this.GetSoupPotRoutine());
  }

  private IEnumerator GetSoupPotRoutine()
  {
    SoupBundleController bundleController = this;
    yield return (object) bundleController.GrabBundles();
    DialogueController.Instance.SetDefaultBox(bundleController.dialogueName);
    if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SoupBundle"))
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_SoupPot_D1
      };
      // ISSUE: reference to a compiler-generated method
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_SoupPot_O1A),
            action = new UnityAction(bundleController.\u003CGetSoupPotRoutine\u003Eb__7_3)
          }
        },
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.MaybeLater)
          }
        }
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(bundleController.\u003CGetSoupPotRoutine\u003Eb__7_0);
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.WinterFest_SoupPot_D2
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          0,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.WinterFest_SoupPot_O2A),
            action = (UnityAction) (() => { })
          }
        }
      };
      // ISSUE: reference to a compiler-generated method
      UnityAction onComplete = new UnityAction(bundleController.\u003CGetSoupPotRoutine\u003Eb__7_1);
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public void EndInteract(int interactType)
  {
    if (!this.interacting)
      return;
    this.interacting = false;
    DialogueController.Instance.CancelDialogue();
    this.EndInteractionAction();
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
        transform = (bool) (UnityEngine.Object) this.inspectionPoint ? this.inspectionPoint.transform : this.transform,
        interactionPoint = this.transform.position + new Vector3(this.interactionOffset.x, this.interactionOffset.y - 0.005f, -0.005f - this.interactionOffset.y) + new Vector3(0.0f, 0.353553385f, -0.353553385f),
        interactionText = new List<string>()
        {
          this.interactionText
        }
      };
    }
  }

  public virtual void InteractionAction() => this.OpenBundle();

  public virtual void EndInteractionAction()
  {
  }

  private IEnumerator GrabBundles()
  {
    SoupBundleController bundleController = this;
    foreach (HungryMonster componentsInChild in GameManager.DecorationContainer.GetComponentsInChildren<HungryMonster>(true))
    {
      if (!componentsInChild.transform.parent.name.Equals("Pre-Placed") && componentsInChild.progressTokenWhenFull.progressID.Equals("SoupBundle"))
        bundleController.soupBundle = componentsInChild;
    }
    if ((UnityEngine.Object) bundleController.soupBundle == (UnityEngine.Object) null)
    {
      // ISSUE: reference to a compiler-generated method
      SingletonBehaviour<GameManager>.Instance.SetDecorationSubTile(Vector3Int.zero, 10863, (byte[]) null, true, true, false, true, onDecorationPlaced: new Action<Decoration>(bundleController.\u003CGrabBundles\u003Eb__15_0));
    }
    // ISSUE: reference to a compiler-generated method
    yield return (object) new WaitUntil(new Func<bool>(bundleController.\u003CGrabBundles\u003Eb__15_1));
  }

  private void OpenBundle()
  {
    this.EndInteract(0);
    if (SingletonBehaviour<GameSave>.Instance.GetProgressBoolWorld("SoupBundle"))
      return;
    UIHandler.Instance.HideAllUI();
    Player.Instance.Interactions.AddInteractable((IInteractable) this.soupBundle);
    this.soupBundle.Interact(0);
  }

  public void ResetBundles()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolWorld("SoupBundle", false);
    this.soupBundle.ClearMonster();
  }
}
