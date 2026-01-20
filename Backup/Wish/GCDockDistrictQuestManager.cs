// Decompiled with JetBrains decompiler
// Type: Wish.GCDockDistrictQuestManager
// Assembly: SunHaven.Core, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: 30196A4B-8AE4-48F1-B93D-D96D93EA13E1
// Assembly location: C:\Users\CdemyTeilnehmer\Desktop\Sun.Haven.Build.15974413\Sun.Haven.Build.15974413\Sun Haven_Data\Managed\SunHaven.Core.dll

using I2.Loc;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace Wish;

public class GCDockDistrictQuestManager : MonoBehaviour, IInitializeOnSceneLoad
{
  [Header("Elyssia Investigation Group")]
  [SerializeField]
  private GameObject elyssiaInvestigationGroup;
  public NPCAI Elyssia;
  [SerializeField]
  private GameObject elyssiaQuestMaker;
  public NPCAI Thorian;
  [SerializeField]
  private GameObject thorianQuestMaker;
  [Header("Elyssia Myraid Group")]
  [SerializeField]
  private GameObject elyssiaMyraidGroup;
  public NPCAI ElyssiaMyraid;
  [SerializeField]
  private GameObject elyssiaMyraidQuestMaker;
  [SerializeField]
  private GameObject mageCristusMyraidQuestMaker;
  [Header("Cutscene Triggers")]
  [SerializeField]
  private GameObject nowToBusinessCutsceneTrigger;
  [SerializeField]
  private GameObject returnToElyssiaCutsceneTrigger;
  [SerializeField]
  private GameObject teleportToThoriansVaultTrigger;
  [Header("NPCs")]
  [SerializeField]
  private GameObject TNPCs;
  [SerializeField]
  private GameObject questioningTheLocalsNPCs;

  private void Awake()
  {
    QuestInspect.OnOverallProgressComplete += new Action<string, string>(this.HandleOverallProgressComplete);
  }

  private void OnDestroy()
  {
    QuestInspect.OnOverallProgressComplete -= new Action<string, string>(this.HandleOverallProgressComplete);
  }

  public void Initialize() => this.UpdateQuestStates();

  public int Order => 1000;

  private void HandleOverallProgressComplete(string questName, string progressTrigger)
  {
    this.UpdateQuestStates();
  }

  public void UpdateQuestStates()
  {
    this.elyssiaInvestigationGroup.SetActive(Player.Instance.QuestList.HasQuest("NowToBusinessQuest") || Player.Instance.QuestList.HasQuest("QuestioningTheLocalsQuest") || Player.Instance.QuestList.HasQuest("ReturnToElyssiaQuest") || Player.Instance.QuestList.HasQuest("SmitherysPlightQuest") || Player.Instance.QuestList.HasQuest("AHelpingHammerQuest") || Player.Instance.QuestList.HasQuest("ForgingHammersQuest") || Player.Instance.QuestList.HasQuest("DeliveringHammersQuest"));
    if (Player.Instance.QuestList.HasQuest("NowToBusinessQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("NowToBusinessCutscene"))
    {
      this.Thorian.gameObject.transform.position = new Vector3(814.1667f, 215.4024f, -2.916816f);
      this.Thorian.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NowToBusiness_D15
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    }
    bool flag1 = Player.Instance.QuestList.HasQuestAndCompletedQuest("NowToBusinessQuest") || Player.Instance.QuestList.HasQuestAndCompletedQuest("ReturnToElyssiaQuest");
    if (!Cutscene.Active)
      this.elyssiaQuestMaker.SetActive(flag1);
    this.Elyssia.canInteract = !(Player.Instance.QuestList.HasQuest("NowToBusinessQuest") | Player.Instance.QuestList.HasQuest("ReturnToElyssiaQuest"));
    bool flag2 = Player.Instance.QuestList.HasQuestAndCompletedQuest("QuestioningTheLocalsQuest");
    if (!Cutscene.Active)
      this.thorianQuestMaker.SetActive(flag2);
    this.nowToBusinessCutsceneTrigger.SetActive(Player.Instance.QuestList.HasQuest("NowToBusinessQuest"));
    if (Player.Instance.QuestList.HasQuest("QuestioningTheLocalsQuest"))
      this.Elyssia.OverrideDialogue(new DialogueNode()
      {
        dialogueText = new List<string>()
        {
          ScriptLocalization.NowToBusiness_D14
        },
        responses = new Dictionary<int, Response>()
        {
          {
            1,
            new Response()
            {
              responseText = (StringFunction) (() => ScriptLocalization.BossCraftingBundleReward_O08),
              action = (UnityAction) (() => { })
            }
          }
        }
      });
    if (Player.Instance.QuestList.HasQuest("QuestioningTheLocalsQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DockLocalsQuestioned"))
    {
      this.Thorian.gameObject.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.TNPCs.SetActive(false);
      this.questioningTheLocalsNPCs.SetActive(true);
    }
    if (Player.Instance.QuestList.HasQuestAndCompletedQuest("QuestioningTheLocalsQuest") && SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("DockLocalsQuestioned"))
    {
      this.Thorian.gameObject.transform.position = new Vector3(783.625f, 197.931f, 0.0f);
      this.TNPCs.SetActive(true);
      this.questioningTheLocalsNPCs.SetActive(false);
    }
    if (Player.Instance.QuestList.HasQuest("ReturnToElyssiaQuest") && !SingletonBehaviour<GameSave>.Instance.GetProgressBoolCharacter("ReturnToElyssiaCutscene"))
    {
      this.Thorian.gameObject.transform.position = new Vector3(0.0f, 0.0f, 0.0f);
      this.returnToElyssiaCutsceneTrigger.SetActive(true);
    }
    if (Player.Instance.QuestList.HasQuest("SmitherysPlightQuest") || Player.Instance.QuestList.HasQuest("AHelpingHammerQuest") || Player.Instance.QuestList.HasQuest("ForgingHammersQuest") || Player.Instance.QuestList.HasQuest("DeliveringHammersQuest"))
      this.SetThorianAndElyssiaDialogue();
    this.elyssiaMyraidGroup.SetActive(Player.Instance.QuestList.HasQuest("ToElyssiaRightAwayQuest") || Player.Instance.QuestList.HasQuest("ThoriansVaultQuest") || Player.Instance.QuestList.HasQuest("GettingWarmerQuest"));
    if (!Cutscene.Active)
      this.mageCristusMyraidQuestMaker.SetActive(Player.Instance.QuestList.HasQuest("ThoriansVaultQuest"));
    this.teleportToThoriansVaultTrigger.SetActive(Player.Instance.QuestList.HasQuest("ThoriansVaultQuest") || Player.Instance.QuestList.HasQuest("GettingWarmerQuest"));
    if (!Player.Instance.QuestList.HasQuest("ThoriansVaultQuest") && !Player.Instance.QuestList.HasQuest("GettingWarmerQuest"))
      return;
    this.ElyssiaMyraid.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ThoriansVault_D13
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  public void SetThorianAndElyssiaDialogue()
  {
    this.Elyssia.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ReturnToElyssia_D13
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
    this.Thorian.OverrideDialogue(new DialogueNode()
    {
      dialogueText = new List<string>()
      {
        ScriptLocalization.ReturnToElyssia_D12
      },
      responses = new Dictionary<int, Response>()
      {
        {
          1,
          new Response()
          {
            responseText = (StringFunction) (() => ScriptLocalization.SeeYaExcited),
            action = (UnityAction) (() => { })
          }
        }
      }
    });
  }

  public void UpdateAfterReturnToElyssiaCutscene()
  {
    this.TurnOffElyssiaQuestMaker();
    this.TurnOffAllTriggers();
    this.SetThorianAndElyssiaDialogue();
    this.Elyssia.canInteract = true;
  }

  public void TurnOffElyssiaQuestMaker() => this.elyssiaQuestMaker.SetActive(false);

  public void TurnOffThorianQuestMaker() => this.thorianQuestMaker.SetActive(false);

  public void ToggleElyssiaInvestigationGroup(bool isActive)
  {
    this.elyssiaInvestigationGroup.SetActive(isActive);
  }

  public void TurnOffAllTriggers()
  {
    this.nowToBusinessCutsceneTrigger.SetActive(false);
    this.returnToElyssiaCutsceneTrigger.SetActive(false);
    this.teleportToThoriansVaultTrigger.SetActive(false);
  }

  public void TurnOffElyssiaMyraidQuestMaker() => this.elyssiaMyraidQuestMaker.SetActive(false);

  public void TurnOffMageCristusMyraidQuestMaker()
  {
    this.mageCristusMyraidQuestMaker.SetActive(false);
  }

  public void ToggleElyssiaMyraidGroup(bool isActive)
  {
    this.elyssiaMyraidGroup.SetActive(isActive);
  }
}
