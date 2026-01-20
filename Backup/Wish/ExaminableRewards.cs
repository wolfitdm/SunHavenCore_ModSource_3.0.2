// Decompiled with JetBrains decompiler
// Type: Wish.ExaminableRewards
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class ExaminableRewards : Entity, IInteractable
{
  [SerializeField]
  private Progress progress;
  [SerializeField]
  private string inspectionText;
  [SerializeField]
  private string inspectionTextKey;
  [SerializeField]
  private bool canBeReset;
  [SerializeField]
  private int afterAmtOfDays = 7;
  private bool interacting;
  private int round;
  [SerializeField]
  private List<ExamineableInteraction> examinableInteractions;

  public void Start()
  {
    if (this.canBeReset)
    {
      if (!SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter(this.progress.progressID))
      {
        this.round = 0;
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(this.progress.name + "Count", this.round);
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter(this.progress.progressID, true);
      }
      else
        this.round = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(this.progress.name + "Count");
    }
    else
      this.round = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter(this.progress.name + "Count");
  }

  public void Interact(int interactType)
  {
    if (interactType != 0 || this.interacting)
      return;
    this.interacting = true;
    if (this.examinableInteractions[this.round].DoDamage)
      this.DoPlayerDmg((float) this.examinableInteractions[this.round].DamageAmt);
    if (this.examinableInteractions[this.round].PlaySound)
      AudioManager.Instance.PlayOneShot(this.examinableInteractions[this.round].SFX, this.transform.position, delayRange: 0.0f);
    if (this.examinableInteractions[this.round].GiveItem)
      this.StartCoroutine(this.DropItems());
    DialogueController.Instance.SetDefaultBox();
    DialogueController instance = DialogueController.Instance;
    DialogueNode dialogue = new DialogueNode();
    dialogue.dialogueText = new List<string>()
    {
      LocalizeText.TranslateText(this.examinableInteractions[this.round].TextDialogueKey, this.examinableInteractions[this.round].TextDialogue)
    };
    UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
    instance.PushDialogue(dialogue, onComplete);
    if (this.round >= this.examinableInteractions.Count - 1)
      return;
    ++this.round;
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter(this.progress.name + "Count", this.round);
  }

  public void EndInteract(int interactType)
  {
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
        interactionPoint = this.transform.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interacting ? "" : LocalizeText.TranslateText(this.inspectionTextKey, this.inspectionText)
        }
      };
    }
  }

  private IEnumerator DropItems()
  {
    for (int i = 0; i < this.examinableInteractions[this.round].Reward.Count; ++i)
    {
      ItemInfo itemInfo = this.examinableInteractions[this.round].Reward[i];
      ItemData itemData = itemInfo.item;
      int amount = itemInfo.amount;
      Player.Instance.Inventory.AddItem(itemData.id, amount, 0, true);
      yield return (object) new WaitForSeconds(0.15f);
    }
  }

  private void DoPlayerDmg(float amt)
  {
    Player.Instance.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Enemy,
      dodge = false,
      hitPoint = Player.Instance.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform,
      trueDamage = true
    });
  }
}
