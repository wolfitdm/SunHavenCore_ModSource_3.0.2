// Decompiled with JetBrains decompiler
// Type: Wish.BossRockRecruitDmg
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using DG.Tweening;
using SunHaven.DataSystems;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace Wish;

public class BossRockRecruitDmg : MonoBehaviour, IInteractable
{
  private Animator anim;
  [SerializeField]
  private GameObject hitParticle;
  [SerializeField]
  private int dmgAmt;
  [Header("Dialogue")]
  [SerializeField]
  private string _npcName;
  private string currentCycle;
  [SerializeField]
  private DialogueDataType[] cyclesDialogueDataType;
  [Header("Sounds")]
  public AudioClip SFX_Attack;

  private void Start()
  {
    this.anim = this.GetComponent<Animator>();
    this.anim.Play("Attack");
  }

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.PickDialogue();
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
        interactionPoint = this.transform.position + new Vector3(0.75f, -1f, -1f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this._npcName
        }
      };
    }
  }

  private void PickDialogue()
  {
    int index = Random.Range(0, this.cyclesDialogueDataType.Length);
    this.currentCycle = LocalizeText.TranslateText(this.cyclesDialogueDataType[index].keyOpening, this.cyclesDialogueDataType[index].opening);
    DialogueController.Instance.ResetDialogue();
    if (this._npcName == "Lynn")
      DialogueController.Instance.SetDialogueBustVisuals(BossRockController.Instance.lynnAi.Bust, BossRockController.Instance.lynnAi._bustOffset, BossRockController.Instance.lynnAi.NPCName);
    else if (this._npcName == "Nathaniel")
      DialogueController.Instance.SetDialogueBustVisuals(BossRockController.Instance.nathanielAi.Bust, BossRockController.Instance.nathanielAi._bustOffset, BossRockController.Instance.nathanielAi.NPCName);
    DialogueController.Instance.PushDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        this.currentCycle
      }
    });
  }

  private void Attack()
  {
    if (BossRockController.Instance.isDead)
    {
      this.anim.Play("Idle");
    }
    else
    {
      this.DoDamageToBoss((float) this.dmgAmt);
      this.anim.Play(nameof (Attack));
      this.hitParticle.SetActive(true);
    }
  }

  private void HitParticleOff()
  {
    if (this._npcName == "Lynn")
      AudioManager.Instance.PlayAudio(this.SFX_Attack, BossRockController.Instance.Vol);
    else if (this._npcName == "Nathaniel")
      DOVirtual.DelayedCall(0.2f, (TweenCallback) (() => AudioManager.Instance.PlayAudio(this.SFX_Attack, BossRockController.Instance.Vol)), false);
    this.hitParticle.SetActive(false);
  }

  private void DoDamageToBoss(float amt)
  {
    BossRockController.Instance.HitPointPos = this.transform;
    BossRockController.Instance.ReceiveDamage(new DamageInfo()
    {
      damage = amt,
      crit = false,
      damageType = DamageType.Player,
      dodge = false,
      hitPoint = this.transform.position,
      hitType = HitType.Normal,
      knockBack = 0.0f,
      sender = this.transform
    });
  }
}
