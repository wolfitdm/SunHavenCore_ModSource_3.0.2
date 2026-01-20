// Decompiled with JetBrains decompiler
// Type: Wish.IntroKaiController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class IntroKaiController : MonoBehaviour, IInitializeOnSceneLoad, IInteractable
{
  [SerializeField]
  private KaiIntroCutscene kaiIntroCutscene;
  [SerializeField]
  private GameObject passedOutKai;
  [SerializeField]
  private Animator[] kaiAnimators;
  [SerializeField]
  private string inspectionText = "Inspect";
  private bool interacting;
  private bool ready;

  public int Order => 100;

  public void Initialize()
  {
    if (DayCycle.Year >= 1 && SingletonBehaviour<DayCycle>.Instance.Season != Season.Spring && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KaiIntroCutscene") || DayCycle.Year >= 2 && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("KaiIntroCutscene"))
      this.ready = true;
    this.passedOutKai.SetActive(this.ready);
  }

  public void WakeUp()
  {
    switch (SingletonBehaviour<DayCycle>.Instance.Season)
    {
      case Season.Spring:
        this.kaiAnimators[0].SetBool(nameof (WakeUp), true);
        break;
      case Season.Summer:
        this.kaiAnimators[1].SetBool(nameof (WakeUp), true);
        break;
      case Season.Fall:
        this.kaiAnimators[3].SetBool(nameof (WakeUp), true);
        break;
      case Season.Winter:
        this.kaiAnimators[2].SetBool(nameof (WakeUp), true);
        break;
    }
  }

  public void HidePassedOutKai() => this.passedOutKai.SetActive(false);

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      ScriptLocalization.KaiIntro_Inspect
    };
    UnityAction onComplete = (UnityAction) (() =>
    {
      this.EndInteract(0);
      this.kaiIntroCutscene.Begin();
    });
    instance.PushDialogue(dialogue, onComplete);
  }

  public void EndInteract(int interactType) => this.interacting = false;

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
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.inspectionText
        },
        canInteract = this.ready
      };
    }
  }
}
