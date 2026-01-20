// Decompiled with JetBrains decompiler
// Type: Wish.BabyCribController
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class BabyCribController : Entity, IInteractable
{
  [SerializeField]
  private string interactionText;
  [SerializeField]
  private QuestAsset[] babyQuests;
  [SerializeField]
  private NPCQuestIcons questIcons;
  [SerializeField]
  private ChildrenGrowingCutscene childrenGrowingCutscene;
  private int pickResponse;
  [SerializeField]
  private int currentQuestIndex;
  [SerializeField]
  private bool completedDailyQuest;
  [SerializeField]
  private bool startedDailyQuest;
  private bool hasKissedBaby;
  private bool hasFedBaby;
  private bool hasChangedDiaper;
  private NPCAI kid;

  private void OnEnable()
  {
    this.kid = SingletonBehaviour<NPCManager>.Instance.GetRealNPC("Kid");
    this.interactionText = $"{ScriptLocalization.BabyCrib_Interact} {SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PlayerKidName")}";
    this.CheckQuestProgress();
  }

  private void Update() => this.CheckQuestProgress();

  public void Interact(int interactType)
  {
    if (interactType != 0)
      return;
    this.CheckQuestProgress();
    DialogueController.Instance.ResetDialogue();
    DialogueController.Instance.SetDefaultBox((string) null);
    for (int index = 0; index < this.babyQuests.Length; ++index)
    {
      if (Player.Instance.QuestList.HasQuestAndCompletedQuest(this.babyQuests[index].name))
      {
        SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BabyDailyQuest", index + 1);
        this.currentQuestIndex = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest");
        this.questIcons.NoQuest();
        this.completedDailyQuest = true;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("CompletedDailyQuest", this.completedDailyQuest);
        this.startedDailyQuest = false;
        SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StartedDailyQuest", this.startedDailyQuest);
        Player.Instance.QuestList.CompleteQuest(this.babyQuests[index].name);
        return;
      }
    }
    if (this.completedDailyQuest)
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        ScriptLocalization.BabyCrib_D01
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BabyCrib_O01),
            action = (UnityAction) (() =>
            {
              this.pickResponse = 1;
              this.InteractionAction();
            })
          }
        },
        {
          2,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BabyCrib_O02),
            action = (UnityAction) (() =>
            {
              this.pickResponse = 2;
              this.InteractionAction();
            })
          }
        },
        {
          3,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BabyCrib_O03),
            action = (UnityAction) (() =>
            {
              this.pickResponse = 3;
              this.InteractionAction();
            })
          }
        },
        {
          4,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BabyCrib_O04),
            action = (UnityAction) (() =>
            {
              this.pickResponse = 4;
              this.InteractionAction();
            })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else if (!this.startedDailyQuest)
    {
      if (this.currentQuestIndex >= 10)
        return;
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        this.babyQuests[SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest")].questDescription
      };
      dialogue.responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.BabyCrib_D02),
            action = (UnityAction) (() =>
            {
              Player.Instance.QuestList.StartQuest(this.babyQuests[this.currentQuestIndex].name);
              this.questIcons.NoQuest();
              this.startedDailyQuest = true;
              SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("StartedDailyQuest", this.startedDailyQuest);
            })
          }
        }
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
    else
    {
      DialogueController instance = DialogueController.Instance;
      DialogueNode dialogue = new DialogueNode();
      dialogue.dialogueText = new List<string>()
      {
        this.babyQuests[SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest")].questDescription
      };
      UnityAction onComplete = (UnityAction) (() => this.EndInteract(0));
      instance.PushDialogue(dialogue, onComplete);
    }
  }

  public virtual void InteractionAction()
  {
    DialogueController.Instance.CancelDialogue(false);
    switch (this.pickResponse)
    {
      case 1:
        if (!this.hasFedBaby)
        {
          this.FeedBaby();
          DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.BabyCrib_R01B
            }
          });
          break;
        }
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.BabyCrib_R01A
          }
        });
        break;
      case 2:
        this.KissBaby();
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.BabyCrib_R02
          }
        });
        break;
      case 3:
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            LocalizeText.TranslateText(this.babyQuests[SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest") - 1].keyEndTex, this.babyQuests[SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest") - 1].endTex)
          }
        });
        break;
      case 4:
        if (!this.hasChangedDiaper)
        {
          this.ChangeDiaper();
          DialogueController.Instance.PushDialogue(new DialogueNode()
          {
            dialogueText = new List<string>()
            {
              ScriptLocalization.BabyCrib_R03
            }
          });
          break;
        }
        DialogueController.Instance.PushDialogue(new DialogueNode()
        {
          dialogueText = new List<string>()
          {
            ScriptLocalization.BabyCrib_R04
          }
        });
        break;
    }
  }

  private void CheckQuestProgress()
  {
    this.currentQuestIndex = SingletonBehaviour<GameSave>.Instance.GetProgressIntCharacter("BabyDailyQuest");
    this.completedDailyQuest = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("CompletedDailyQuest");
    this.startedDailyQuest = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("StartedDailyQuest");
    this.hasKissedBaby = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasKissedBaby");
    this.hasFedBaby = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasFedBaby");
    this.hasChangedDiaper = SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("HasChangedDiaper");
    for (int index = 0; index < this.babyQuests.Length; ++index)
    {
      if (Player.Instance.QuestList.HasQuestAndCompletedQuest(this.babyQuests[index].name))
      {
        this.questIcons.QuestComplete();
        return;
      }
    }
    if (this.startedDailyQuest || this.completedDailyQuest)
      return;
    if (this.currentQuestIndex < 8)
      this.questIcons.QuestReady();
    else
      this.childrenGrowingCutscene.Begin();
  }

  private void FeedBaby()
  {
    this.Emote(true, 0.55f, 1.5f);
    this.kid.AddRelationship(1f);
    this.hasFedBaby = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasFedBaby", this.hasFedBaby);
  }

  private void KissBaby()
  {
    this.Emote(true, 0.55f, 1.5f);
    if (!this.hasKissedBaby)
    {
      this.kid.AddRelationship(1f);
      this.hasKissedBaby = true;
      SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasKissedBaby", this.hasKissedBaby);
    }
    else
      this.kid.AddRelationship(0.25f);
  }

  private void ChangeDiaper()
  {
    this.Emote(true, 0.55f, 1.5f);
    this.kid.AddRelationship(1f);
    this.DoPlayerDmg(5f);
    this.hasChangedDiaper = true;
    SingletonBehaviour<GameSave>.Instance.SetProgressBoolCharacter("HasChangedDiaper", this.hasChangedDiaper);
  }

  private void Emote(bool heart, float xOffset, float yOffset = 0.0f)
  {
    if (!heart)
      return;
    DestroyUtilities.DestroyDebug((Object) Object.Instantiate<GameObject>(SingletonBehaviour<Prefabs>.Instance.Heart, this.graphics.transform.position + new Vector3(xOffset, yOffset, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f), Quaternion.identity, this.graphics), SingletonBehaviour<Prefabs>.Instance.HeartAnimation.length);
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

  public void ResetQuestProgress()
  {
    SingletonBehaviour<GameSave>.Instance.SetProgressIntCharacter("BabyDailyQuest", 0);
  }

  public void EndInteract(int interactType)
  {
  }

  public void Target()
  {
    this.interactionText = $"{ScriptLocalization.BabyCrib_Interact} {SingletonBehaviour<GameSave>.Instance.GetProgressStringCharacter("PlayerKidName")}";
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
        interactionPoint = this.graphics.position + new Vector3(1f, -0.005f, -0.005f) + new Vector3(0.0f, 0.707106769f, -0.707106769f),
        interactionText = new List<string>()
        {
          this.interactionText
        },
        canInteract = true
      };
    }
  }
}
