// Decompiled with JetBrains decompiler
// Type: Wish.Bed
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

public class Bed : Decoration, IInteractable
{
  public Vector2 bedSleepOffset;
  public bool hasMarriageRequirement;
  public string NPC;
  public bool isMarriageBed;
  [SerializeField]
  private MarriageOvernightCutscene marriageOvernightCutscene;
  public bool isDoubleBed;
  private float offSet;

  public Vector3 SleepingSpot
  {
    get
    {
      Vector3 position = this.transform.position;
      Vector2Int size = this.Size;
      double x = (double) size.x / 2.0 / 6.0 + (double) this.bedSleepOffset.x + (double) this.offSet;
      size = this.Size;
      double y = (double) size.y / 2.0 / 6.0 + (double) this.bedSleepOffset.y;
      Vector3 vector3 = new Vector3((float) x, (float) y);
      return position + vector3;
    }
  }

  protected void OnTriggerEnter2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if ((bool) (Object) component && component.IsOwner)
    {
      int num = component.LeftBed ? 1 : 0;
    }
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    if ((double) component.transform.position.x >= (double) this.transform.position.x)
      Debug.Log((object) "Player is left of bed");
    else
      Debug.Log((object) "Player is right of bed");
  }

  protected override void OnTriggerExit2D(Collider2D col)
  {
    Player component = col.GetComponent<Player>();
    if (!(bool) (Object) component || !component.IsOwner)
      return;
    component.LeftBed = true;
    component.Sleeping = false;
  }

  public void FailAttemptToSleep()
  {
    DialogueController.Instance.SetDefaultBox();
    string str = Regex.Replace(ScriptLocalization.Spouse_Bed, "1111", SingletonBehaviour<NPCManager>.Instance.GetRealNPC(this.NPC).LocalizedActualNPCName) ?? "";
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>() { str },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.GotIt),
            action = (UnityAction) (() => DialogueController.Instance.CancelDialogue(true, (UnityAction) null, true))
          }
        }
      }
    });
    Player.Instance.Pause();
    Player.Instance.OnUnpausePlayer += (UnityAction) (() => DialogueController.Instance.CancelDialogue());
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    if (this.hasMarriageRequirement && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("MarriedTo" + this.NPC))
      this.FailAttemptToSleep();
    else if (!this.isMarriageBed)
      Player.Instance.RequestSleep(this);
    else
      Player.Instance.RequestSleep(this, this.isMarriageBed, this.marriageOvernightCutscene);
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

  public new virtual InteractionInfo InteractionPoint
  {
    get
    {
      return new InteractionInfo()
      {
        transform = this.transform,
        interactionPoint = this.transform.position + new Vector3((float) this.Size.x / 6f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          ScriptLocalization.Sleep
        }
      };
    }
  }
}
